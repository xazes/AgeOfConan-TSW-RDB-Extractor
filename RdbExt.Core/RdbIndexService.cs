using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RdbExt.Core;

public sealed class RdbIndexService
{
    private readonly LeIdxReader _reader = new();

    public async Task<(Header header, List<TypId> records)> LoadIndexAsync(string rdbRoot)
    {
        var idxPath = Path.Combine(rdbRoot, "le.idx");
        if (!File.Exists(idxPath))
            throw new FileNotFoundException("le.idx nicht gefunden", idxPath);

        await using var fs = File.OpenRead(idxPath);
        var header = _reader.ReadHeader(fs);
        if (header.Version != 5 && header.Version != 7)
            throw new InvalidDataException($"Nicht unterstützte Version: {header.Version}");
        var records = _reader.ReadRecords(fs, header);
        return (header, records);
    }
}
