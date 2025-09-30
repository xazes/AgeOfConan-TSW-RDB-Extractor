using System;
using System.Collections.Generic;
using System.IO;

namespace RdbExt.Core;

public sealed class LeIdxReader
{
    public Header ReadHeader(Stream s)
    {
        var magic = LittleEndianReader.ReadString(s, 4, swap: true);
        var version = LittleEndianReader.ReadUInt32(s);
        var hash1 = LittleEndianReader.ReadUInt32(s);
        var hash2 = LittleEndianReader.ReadUInt32(s);
        var hash3 = LittleEndianReader.ReadUInt32(s);
        var hash4 = LittleEndianReader.ReadUInt32(s);
        var recordCount = LittleEndianReader.ReadUInt32(s);
        return new Header(magic, version, hash1, hash2, hash3, hash4, recordCount);
    }

    public List<TypId> ReadRecords(Stream s, Header hdr)
    {
        if (hdr.RecordCount == 0)
            throw new InvalidDataException("RecordCount == 0");

        var list = new List<TypId>((int)Math.Min(hdr.RecordCount, 1_000_000));

        var types = new uint[hdr.RecordCount];
        var idxs = new uint[hdr.RecordCount];

        for (var i = 0u; i < hdr.RecordCount; i++)
        {
            types[i] = LittleEndianReader.ReadUInt32(s);
            idxs[i] = LittleEndianReader.ReadUInt32(s);
        }

        for (var i = 0u; i < hdr.RecordCount; i++)
        {
            uint unk0 = LittleEndianReader.ReadUInt32(s);
            uint offset = LittleEndianReader.ReadUInt32(s);
            uint size = LittleEndianReader.ReadUInt32(s);
            uint unk3 = LittleEndianReader.ReadUInt32(s);
            uint unk4 = LittleEndianReader.ReadUInt32(s);
            uint unk5 = LittleEndianReader.ReadUInt32(s);
            uint unk6 = LittleEndianReader.ReadUInt32(s);

            uint unk7 = 0, unk8 = 0, unk9 = 0, unk10 = 0;
            if (hdr.Version == 5)
            {
                unk7 = LittleEndianReader.ReadUInt32(s);
                unk8 = LittleEndianReader.ReadUInt32(s);
                unk9 = LittleEndianReader.ReadUInt32(s);
                unk10 = LittleEndianReader.ReadUInt32(s);
            }

            list.Add(new TypId(
                Idx: idxs[i],
                Type: types[i],
                Unk0: unk0,
                Offset: offset,
                Size: size,
                Unk3: unk3,
                Unk4: unk4,
                Unk5: unk5,
                Unk6: unk6,
                Unk7: unk7,
                Unk8: unk8,
                Unk9: unk9,
                Unk10: unk10
            ));
        }

        return list;
    }
}
