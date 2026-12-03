using System.Buffers.Binary;
using System.IO.Compression;
using ZXing.Common;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// A ZXing module matrix written as an 8-bit greyscale PNG (black modules, white background) — no drawing library and no second package.
/// Shared by the pairing QR (DL-1) and the shelf label's Code 128 (DL-4). A one-row 1D matrix is stretched to <c>rowHeight</c> pixels;
/// every module is <c>moduleWidth</c> pixels wide, so the bars stay whole pixels (a scanner sees crisp edges).
/// </summary>
public static class BarcodePng
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly uint[] CrcTable = BuildCrcTable();

    /// <summary>The matrix as it is (one pixel per matrix cell).</summary>
    public static byte[] FromMatrix(BitMatrix matrix) => Write(matrix.Width, matrix.Height, (x, y) => matrix[x, y]);

    /// <summary>A 1D symbol: the matrix's first row, each module <paramref name="moduleWidth"/> pixels wide and <paramref name="rowHeight"/> pixels tall.</summary>
    public static byte[] FromRow(BitMatrix matrix, int moduleWidth, int rowHeight)
        => Write(matrix.Width * moduleWidth, rowHeight, (x, _) => matrix[x / moduleWidth, 0]);

    private static byte[] Write(int width, int height, Func<int, int, bool> dark)
    {
        // one filter byte (0 = none) + one grey byte per pixel, per row
        var raw = new byte[height * (width + 1)];
        for (var y = 0; y < height; y++)
        {
            var row = y * (width + 1);
            for (var x = 0; x < width; x++) raw[row + 1 + x] = dark(x, y) ? (byte)0x00 : (byte)0xFF;
        }

        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true))
        {
            zlib.Write(raw, 0, raw.Length);
        }

        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0, 4), width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4, 4), height);
        header[8] = 8; // bit depth
        header[9] = 0; // colour type: greyscale
        // compression, filter and interlace methods stay 0

        using var png = new MemoryStream();
        png.Write(Signature);
        Chunk(png, "IHDR"u8, header);
        Chunk(png, "IDAT"u8, compressed.ToArray());
        Chunk(png, "IEND"u8, []);
        return png.ToArray();
    }

    private static void Chunk(Stream png, ReadOnlySpan<byte> type, byte[] data)
    {
        Span<byte> number = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        png.Write(number);
        png.Write(type);
        png.Write(data);
        var crc = Crc(Crc(0xFFFFFFFF, type), data) ^ 0xFFFFFFFF;
        BinaryPrimitives.WriteUInt32BigEndian(number, crc);
        png.Write(number);
    }

    private static uint Crc(uint crc, ReadOnlySpan<byte> bytes)
    {
        foreach (var b in bytes) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc;
    }

    private static uint[] BuildCrcTable()
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            var c = n;
            for (var k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
            table[n] = c;
        }

        return table;
    }
}
