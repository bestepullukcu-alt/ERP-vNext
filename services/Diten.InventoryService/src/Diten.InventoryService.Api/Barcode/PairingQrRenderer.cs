using System.Buffers.Binary;
using System.IO.Compression;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// The device pairing QR (pack §8.2; owner decision Q-6 = ZXing.Net, Apache-2.0): ZXing.Net encodes the content into a QR module matrix and
/// this class writes the matrix as an 8-bit greyscale PNG — no drawing library and no second package. The content carries the one-time
/// pairing code: it is not logged, cached or kept; the bytes exist only in the answer that carries them.
/// </summary>
public sealed class PairingQrRenderer : IPairingQrRenderer
{
    private const int Size = 320;
    private const int QuietZoneModules = 4;

    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly uint[] CrcTable = BuildCrcTable();

    public byte[] Png(string content)
    {
        var hints = new Dictionary<EncodeHintType, object>
        {
            [EncodeHintType.ERROR_CORRECTION] = ErrorCorrectionLevel.M,
            [EncodeHintType.MARGIN] = QuietZoneModules,
            [EncodeHintType.CHARACTER_SET] = "UTF-8"
        };
        return Encode(new QRCodeWriter().encode(content, BarcodeFormat.QR_CODE, Size, Size, hints));
    }

    private static byte[] Encode(BitMatrix matrix)
    {
        var width = matrix.Width;
        var height = matrix.Height;

        // one filter byte (0 = none) + one grey byte per pixel, per row
        var raw = new byte[height * (width + 1)];
        for (var y = 0; y < height; y++)
        {
            var row = y * (width + 1);
            for (var x = 0; x < width; x++) raw[row + 1 + x] = matrix[x, y] ? (byte)0x00 : (byte)0xFF;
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
