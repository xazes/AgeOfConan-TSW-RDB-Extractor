using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace RdbExt.Core;

public sealed class RdbDataExtractor
{
    private const int RdbFileCount = 30;

    // Backwards-compatible overload
    public Task ExtractAllAsync(
        string rdbRoot,
        string outputDir,
        Header header,
        IReadOnlyList<TypId> records,
        IProgress<string>? progress = null,
        CancellationToken ct = default)
        => ExtractAllAsync(rdbRoot, outputDir, header, records, new ExtractionOptions { OutputDir = outputDir }, progress, ct);

    public async Task ExtractAllAsync(
        string rdbRoot,
        string outputDir,
        Header header,
        IReadOnlyList<TypId> records,
        ExtractionOptions options,
        IProgress<string>? progress = null,
        CancellationToken ct = default,
        int maxDegreeOfParallelism = 0)
    {
        Directory.CreateDirectory(outputDir);
        if (maxDegreeOfParallelism <= 0) maxDegreeOfParallelism = Environment.ProcessorCount;

        var po = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism, CancellationToken = ct };

        await Parallel.ForEachAsync(records.Select((rec, idx) => (rec, idx)), po, async (item, token) =>
        {
            var (rec, idx) = item;

            int rdbnr = (int)(rec.Unk0 & 0xff);
            if (rdbnr < 0 || rdbnr >= RdbFileCount)
                return;

            string rdbFile = Path.Combine(rdbRoot, $"{rdbnr:00}.rdbdata");
            if (!File.Exists(rdbFile))
            {
                progress?.Report($"Fehlt: {rdbFile}");
                return;
            }

            var map = TypeDirectoryMap.Get(rec.Type, options);
            if (!map.Enabled)
                return;

            string baseDir = outputDir;
            if (map.IsUnknown)
                baseDir = Path.Combine(baseDir, "unknown", rec.Type.ToString("D7"));
            else
                baseDir = Path.Combine(baseDir, map.Dir1, map.Dir2);
            Directory.CreateDirectory(baseDir);

            string fileExt = map.Extension;
            int skipWords = map.SkipWords;

            await using var rdb = File.Open(rdbFile, FileMode.Open, FileAccess.Read, FileShare.Read);
            rdb.Seek(rec.Offset, SeekOrigin.Begin);

            if ((Types)rec.Type == Types.FCTX1)
            {
                var magic = new byte[4];
                int read = rdb.Read(magic, 0, 4);
                if (read > 0) rdb.Seek(-read, SeekOrigin.Current);

                var magic2 = new byte[4];
                long curPos = rdb.Position;
                rdb.Seek(12, SeekOrigin.Current);
                int read2 = rdb.Read(magic2, 0, 4);
                rdb.Seek(curPos, SeekOrigin.Begin);

                bool isFCTX = read >= 4 && magic[0] == (byte)'F' && magic[1] == (byte)'C' && magic[2] == (byte)'T' && magic[3] == (byte)'X';
                bool isDDS  = read >= 4 && magic[0] == (byte)'D' && magic[1] == (byte)'D' && magic[2] == (byte)'S' && magic[3] == (byte)' ';
                bool isDDS2 = read2 >= 4 && magic2[0] == (byte)'D' && magic2[1] == (byte)'D' && magic2[2] == (byte)'S' && magic2[3] == (byte)' ';
                bool looksTga = read >= 3 && magic[0] == 0x00 && magic[1] < 10 && magic[2] < 12;
                bool isPng = read >= 4 && magic[0] == 0x89 && magic[1] == 0x50 && magic[2] == 0x4E && magic[3] == 0x47;

                if (isFCTX) { }
                else if (isDDS) { fileExt = ".dds"; }
                else if (isDDS2) { fileExt = ".dds"; skipWords = 3; }
                else if (looksTga) { fileExt = ".tga"; }
                else if (isPng) { fileExt = ".png"; }
                else { fileExt = ".dat"; }
            }

            // If we detected FBX, override directory to a dedicated fbx/fbx path
            if (string.Equals(fileExt, ".fbx", StringComparison.OrdinalIgnoreCase))
            {
                baseDir = Path.Combine(outputDir, "fbx", "fbx");
                Directory.CreateDirectory(baseDir);
            }

            string outName = Path.Combine(baseDir, $"RDB{rdbnr:00}_{idx:0000000000}{fileExt}");

            // Extension-level include filter
            if (!ShouldInclude(options, fileExt, map.IsUnknown))
            {
                return;
            }

            for (int sk = 0; sk < skipWords; sk++)
                rdb.Seek(4, SeekOrigin.Current);

            long toCopy = rec.Size - (skipWords * 4L);
            if (toCopy < 0) toCopy = 0;

            await using var outStream = File.Create(outName);
            await CopyFixedAsync(rdb, outStream, toCopy, token);

            progress?.Report($"OK: {outName}");
        });
    }

    private static async Task CopyFixedAsync(Stream input, Stream output, long bytes, CancellationToken ct)
    {
        byte[] buffer = new byte[1024 * 1024];
        long remaining = bytes;
        while (remaining > 0)
        {
            int read = await input.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, remaining)), ct);
            if (read <= 0) break;
            await output.WriteAsync(buffer.AsMemory(0, read), ct);
            remaining -= read;
        }
    }

    private static bool ShouldInclude(ExtractionOptions options, string ext, bool isUnknown)
    {
        switch (ext.ToLowerInvariant())
        {
            case ".png": return options.IncludePNG;
            case ".dds": return options.IncludeDDS;
            case ".ogg": return options.IncludeOGG;
            case ".jpg": return options.IncludeJPEG;
            case ".jpeg": return options.IncludeJPEG;
            case ".tiff": return options.IncludeTIFF;
            case ".xml": return options.IncludeXML;
            case ".mpeg": return options.IncludeMPEG;
            case ".lip": return options.IncludeLIP;
            case ".fctx": return options.IncludeFCTX;
            case ".fbx": return options.IncludeFBX;
            case ".tga": return options.IncludeTGA;
            case ".dat": return isUnknown ? (options.IncludeDAT && options.Unknown) : options.IncludeDAT;
            default:
                // Unbekannte Endungen behandeln wie DAT
                return isUnknown ? (options.IncludeDAT && options.Unknown) : options.IncludeDAT;
        }
    }

    private static bool Matches(byte[] buffer, byte[] signature)
    {
        if (buffer.Length < signature.Length) return false;
        for (int i = 0; i < signature.Length; i++)
            if (buffer[i] != signature[i]) return false;
        return true;
    }
}
