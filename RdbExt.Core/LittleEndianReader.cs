using System.Buffers.Binary;

namespace RdbExt.Core;

public static class LittleEndianReader
{
    public static uint ReadUInt32(Stream s)
    {
        Span<byte> buf = stackalloc byte[4];
        int read = s.Read(buf);
        if (read != 4) throw new EndOfStreamException("Unexpected EOF while reading UInt32");
        return BinaryPrimitives.ReadUInt32LittleEndian(buf);
    }

    public static string ReadString(Stream s, int size, bool swap = true)
    {
        byte[] buf = new byte[size];
        int read = s.Read(buf, 0, size);
        if (read != size) throw new EndOfStreamException("Unexpected EOF while reading string");
        if (swap)
        {
            Array.Reverse(buf);
        }
        return System.Text.Encoding.Latin1.GetString(buf);
    }
}
