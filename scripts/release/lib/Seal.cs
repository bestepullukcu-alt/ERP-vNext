// Compiled by Add-Type inside Windows PowerShell 5.1: C# 5 syntax only.
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Diten.Release
{
    /// <summary>Encrypts what leaves the server with a public key; the private key is never on the server (AC-19).
    /// File: magic, wrapped key length, RSA-OAEP(SHA-256) wrapped [AES key + HMAC key], IV, AES-256-CBC data, HMAC-SHA256
    /// of everything before it.</summary>
    public sealed class SealedWriter : Stream
    {
        internal static readonly byte[] Magic = Encoding.ASCII.GetBytes("DITEN-YEDEK-1\n");
        private readonly FileStream file;
        private readonly CryptoStream signed, data;
        private readonly HMACSHA256 mac;
        private long written;

        public SealedWriter(string path, string certificatePath)
        {
            var keys = new byte[64]; var iv = new byte[16]; byte[] wrapped;
            using (var generator = RandomNumberGenerator.Create()) { generator.GetBytes(keys); generator.GetBytes(iv); }
            var certificate = new X509Certificate2(certificatePath);
            if (certificate.HasPrivateKey) throw new ReleaseException("BACKUP_KEY_ON_SERVER", "Yedek sertifikasinda ozel anahtar var; sunucuda yalniz acik anahtar (.cer) durur.");
            using (RSA rsa = certificate.GetRSAPublicKey())
            {
                if (rsa == null || rsa.KeySize < 2048) throw new ReleaseException("BACKUP_KEY_INVALID", "Yedek sertifikasi en az 2048 bit RSA olmali.");
                wrapped = rsa.Encrypt(keys, RSAEncryptionPadding.OaepSHA256);
            }
            byte[] key = new byte[32], macKey = new byte[32];
            Array.Copy(keys, 0, key, 0, 32); Array.Copy(keys, 32, macKey, 0, 32);
            file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 20);
            mac = new HMACSHA256(macKey);
            signed = new CryptoStream(file, mac, CryptoStreamMode.Write);
            signed.Write(Magic, 0, Magic.Length); signed.Write(BitConverter.GetBytes(wrapped.Length), 0, 4); signed.Write(wrapped, 0, wrapped.Length); signed.Write(iv, 0, 16);
            Aes aes = Aes.Create();
            data = new CryptoStream(signed, aes.CreateEncryptor(key, iv), CryptoStreamMode.Write);
        }

        public override void Write(byte[] buffer, int offset, int count) { data.Write(buffer, offset, count); written += count; }
        public override void Flush() { }

        /// <summary>Writes the seal. Without this call the file cannot be opened: a half-written copy is never accepted.</summary>
        public void Complete()
        {
            data.FlushFinalBlock();
            if (!signed.HasFlushedFinalBlock) signed.FlushFinalBlock();
            file.Write(mac.Hash, 0, 32);
            file.Flush(true);
        }

        protected override void Dispose(bool disposing) { if (disposing) file.Dispose(); base.Dispose(disposing); }
        public override bool CanRead { get { return false; } }
        public override bool CanSeek { get { return false; } }
        public override bool CanWrite { get { return true; } }
        public override long Length { get { return written; } }
        public override long Position { get { return written; } set { throw new NotSupportedException(); } }
        public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
        public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
        public override void SetLength(long value) { throw new NotSupportedException(); }

        public static void SealFile(string source, string target, string certificatePath)
        {
            using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20))
            using (var output = new SealedWriter(target, certificatePath)) { input.CopyTo(output, 1 << 20); output.Complete(); }
        }

        /// <summary>The seal is checked over the whole file first; only then is anything decrypted.</summary>
        public static void OpenFile(string source, string target, X509Certificate2 certificate)
        {
            using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20))
            {
                var reader = new BinaryReader(input);
                byte[] magic = reader.ReadBytes(Magic.Length);
                if (Convert.ToBase64String(magic) != Convert.ToBase64String(Magic)) throw new InvalidDataException("Sifreli yedek dosyasi degil.");
                byte[] wrapped = reader.ReadBytes(reader.ReadInt32()), keys, iv = reader.ReadBytes(16);
                using (RSA rsa = certificate.GetRSAPrivateKey()) keys = rsa.Decrypt(wrapped, RSAEncryptionPadding.OaepSHA256);
                byte[] key = new byte[32], macKey = new byte[32];
                Array.Copy(keys, 0, key, 0, 32); Array.Copy(keys, 32, macKey, 0, 32);
                long start = input.Position, end = input.Length - 32;
                if (end < start) throw new InvalidDataException("Sifreli yedek yarim.");
                input.Position = 0;
                using (var mac = new HMACSHA256(macKey))
                {
                    byte[] actual = mac.ComputeHash(new Slice(input, end));
                    byte[] expected = reader.ReadBytes(32);
                    int difference = expected.Length ^ 32;
                    for (int i = 0; i < expected.Length; i++) difference |= expected[i] ^ actual[i];
                    if (difference != 0) throw new InvalidDataException("Sifreli yedek degismis ya da yarim.");
                }
                input.Position = start;
                using (Aes aes = Aes.Create())
                using (var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 20))
                using (var plain = new CryptoStream(new Slice(input, end), aes.CreateDecryptor(key, iv), CryptoStreamMode.Read)) plain.CopyTo(output, 1 << 20);
            }
        }

        /// <summary>The stream up to a fixed position.</summary>
        private sealed class Slice : Stream
        {
            private readonly Stream inner; private readonly long end;
            public Slice(Stream inner, long end) { this.inner = inner; this.end = end; }
            public override int Read(byte[] buffer, int offset, int count) { return inner.Read(buffer, offset, (int)Math.Min(count, end - inner.Position)); }
            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return false; } }
            public override long Length { get { throw new NotSupportedException(); } }
            public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
            public override void Flush() { }
            public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
            public override void SetLength(long value) { throw new NotSupportedException(); }
            public override void Write(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
        }
    }
}
