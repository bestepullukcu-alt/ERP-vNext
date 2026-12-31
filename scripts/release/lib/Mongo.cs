// Compiled by Add-Type inside Windows PowerShell 5.1: C# 5 syntax only.
// A READ-ONLY MongoDB client (the server has no mongosh) and a reader for mongodump archives.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace Diten.Release
{
    /// <summary>The few BSON types these readers meet; every other type is skipped by its length.</summary>
    public static class Bson
    {
        public static byte[] Write(IEnumerable<KeyValuePair<string, object>> fields)
        {
            var body = new MemoryStream();
            var writer = new BinaryWriter(body);
            writer.Write(0);
            foreach (var field in fields)
            {
                object value = field.Value;
                byte type = value is string ? (byte)2 : value is byte[] ? (byte)5 : value is bool ? (byte)8 : value is int ? (byte)16 : (byte)3;
                writer.Write(type);
                writer.Write(Encoding.UTF8.GetBytes(field.Key)); writer.Write((byte)0);
                if (value is string) { byte[] text = Encoding.UTF8.GetBytes((string)value); writer.Write(text.Length + 1); writer.Write(text); writer.Write((byte)0); }
                else if (value is byte[]) { var data = (byte[])value; writer.Write(data.Length); writer.Write((byte)0); writer.Write(data); }
                else if (value is bool) writer.Write((bool)value);
                else if (value is int) writer.Write((int)value);
                else writer.Write(Write((IEnumerable<KeyValuePair<string, object>>)value));
            }
            writer.Write((byte)0);
            byte[] bytes = body.ToArray();
            BitConverter.GetBytes(bytes.Length).CopyTo(bytes, 0);
            return bytes;
        }

        public static Dictionary<string, object> Read(byte[] data) { int at = 0; return Document(data, ref at); }

        private static Dictionary<string, object> Document(byte[] data, ref int at)
        {
            int end = at + BitConverter.ToInt32(data, at) - 1;
            at += 4;
            var result = new Dictionary<string, object>(StringComparer.Ordinal);
            while (at < end)
            {
                byte type = data[at++];
                int zero = Array.IndexOf(data, (byte)0, at);
                string name = Encoding.UTF8.GetString(data, at, zero - at);
                at = zero + 1;
                result[name] = Value(data, type, ref at);
            }
            at = end + 1;
            return result;
        }

        private static object Value(byte[] data, byte type, ref int at)
        {
            int length;
            switch (type)
            {
                case 1: at += 8; return BitConverter.ToDouble(data, at - 8);
                case 2: case 13: case 14: length = BitConverter.ToInt32(data, at); at += 4 + length; return Encoding.UTF8.GetString(data, at - length, length - 1);
                case 3: return Document(data, ref at);
                case 4: return new List<object>(Document(data, ref at).Values);
                case 5: length = BitConverter.ToInt32(data, at); at += 5 + length; var bytes = new byte[length]; Array.Copy(data, at - length, bytes, 0, length); return bytes;
                case 6: case 10: case 255: case 127: return null;
                case 7: at += 12; return null;
                case 8: at += 1; return data[at - 1] != 0;
                case 9: case 17: case 18: at += 8; return BitConverter.ToInt64(data, at - 8);
                case 11: for (int i = 0; i < 2; i++) at = Array.IndexOf(data, (byte)0, at) + 1; return null;
                case 12: length = BitConverter.ToInt32(data, at); at += 4 + length + 12; return null;
                case 15: at += BitConverter.ToInt32(data, at); return null;
                case 16: at += 4; return BitConverter.ToInt32(data, at - 4);
                case 19: at += 16; return null;
                default: throw new InvalidDataException("BSON turu taninmiyor: " + type);
            }
        }
    }

    public sealed class MongoReader : IDisposable
    {
        // The whole of what this client can ask. None of them writes (AC-26: the tool never writes to a database).
        private static readonly HashSet<string> Allowed = new HashSet<string>(StringComparer.Ordinal) { "hello", "saslStart", "saslContinue", "listDatabases", "listCollections", "count" };

        private readonly TcpClient client;
        private readonly NetworkStream stream;
        private int requests;

        public string Host { get; private set; }
        public int Port { get; private set; }

        public static KeyValuePair<string, int> Address(string uri)
        {
            Uri parsed = Parse(uri);
            return new KeyValuePair<string, int>(parsed.Host, parsed.Port > 0 ? parsed.Port : 27017);
        }

        private static Uri Parse(string uri)
        {
            if (uri == null || !uri.StartsWith("mongodb://", StringComparison.Ordinal) || uri.IndexOf(',') >= 0) throw new ReleaseException("SETTINGS_INVALID", "Mongo adresi tek sunuculu mongodb:// biciminde olmali.");
            return new Uri("http://" + uri.Substring(10));
        }

        public MongoReader(string uri, string password)
        {
            Uri parsed = Parse(uri);
            if (parsed.Query.IndexOf("tls=true", StringComparison.Ordinal) >= 0 || parsed.Query.IndexOf("ssl=true", StringComparison.Ordinal) >= 0) throw new ReleaseException("SETTINGS_INVALID", "TLS'li Mongo adresi desteklenmiyor.");
            KeyValuePair<string, int> address = Address(uri);
            Host = address.Key; Port = address.Value;
            client = new TcpClient();
            try
            {
                IAsyncResult connecting = client.BeginConnect(Host, Port, null, null);
                if (!connecting.AsyncWaitHandle.WaitOne(10000)) throw new IOException("Mongo sunucusu yanit vermiyor.");
                client.EndConnect(connecting);
                client.ReceiveTimeout = 120000; client.SendTimeout = 30000;
                stream = client.GetStream();
                if (parsed.UserInfo.Length > 0)
                {
                    string source = "admin";
                    foreach (string part in parsed.Query.TrimStart('?').Split('&')) if (part.StartsWith("authSource=", StringComparison.Ordinal)) source = Uri.UnescapeDataString(part.Substring(11));
                    string user = Uri.UnescapeDataString(parsed.UserInfo.Split(':')[0]);
                    Authenticate(source, user, password ?? "");
                }
            }
            catch { client.Close(); throw; }
        }

        public void Dispose() { client.Close(); }

        private static List<KeyValuePair<string, object>> Fields(params object[] pairs)
        {
            var fields = new List<KeyValuePair<string, object>>();
            for (int i = 0; i < pairs.Length; i += 2) fields.Add(new KeyValuePair<string, object>((string)pairs[i], pairs[i + 1]));
            return fields;
        }

        private Dictionary<string, object> Run(string database, params object[] pairs)
        {
            if (!Allowed.Contains((string)pairs[0])) throw new InvalidOperationException("Izinli olmayan komut: " + pairs[0]);
            List<KeyValuePair<string, object>> fields = Fields(pairs);
            fields.Add(new KeyValuePair<string, object>("$db", database));
            byte[] body = Bson.Write(fields);
            var message = new MemoryStream();
            var writer = new BinaryWriter(message);
            writer.Write(21 + body.Length); writer.Write(++requests); writer.Write(0); writer.Write(2013); writer.Write(0); writer.Write((byte)0); writer.Write(body);
            stream.Write(message.GetBuffer(), 0, (int)message.Length);
            byte[] answer = Take(BitConverter.ToInt32(Take(4), 0) - 4);
            var document = new byte[answer.Length - 17];
            Array.Copy(answer, 17, document, 0, document.Length);
            Dictionary<string, object> result = Bson.Read(document);
            if (Convert.ToDouble(result["ok"]) != 1) throw new IOException("Mongo reddetti (" + pairs[0] + "): " + (result.ContainsKey("errmsg") ? result["errmsg"] : ""));
            return result;
        }

        private byte[] Take(int count)
        {
            var buffer = new byte[count];
            int have = 0;
            while (have < count) { int read = stream.Read(buffer, have, count - have); if (read <= 0) throw new IOException("Mongo baglantisi koptu."); have += read; }
            return buffer;
        }

        /// <summary>A replica set keeps an oplog; a standalone server does not.</summary>
        public bool HasOplog() { return Run("admin", "hello", 1).ContainsKey("setName"); }

        public string[] Databases()
        {
            var names = new List<string>();
            foreach (object item in (List<object>)Run("admin", "listDatabases", 1, "nameOnly", true)["databases"]) names.Add((string)((Dictionary<string, object>)item)["name"]);
            return names.ToArray();
        }

        /// <summary>What the databases take on disk, without "local": mongodump does not copy it.</summary>
        public long DatabaseBytes()
        {
            double total = 0;
            foreach (object item in (List<object>)Run("admin", "listDatabases", 1)["databases"]) { var entry = (Dictionary<string, object>)item; if ((string)entry["name"] != "local") total += Convert.ToDouble(entry["sizeOnDisk"]); }
            return (long)total;
        }

        /// <summary>The collections of a database without views and without the server's own "system." ones.</summary>
        public string[] Collections(string database)
        {
            var names = new List<string>();
            var cursor = (Dictionary<string, object>)Run(database, "listCollections", 1, "nameOnly", true, "cursor", Fields("batchSize", 100000))["cursor"];
            if (Convert.ToInt64(cursor["id"]) != 0) throw new IOException("Koleksiyon listesi tek yanita sigmadi: " + database);
            foreach (object item in (List<object>)cursor["firstBatch"])
            {
                var entry = (Dictionary<string, object>)item;
                var name = (string)entry["name"];
                if ((string)entry["type"] != "view" && !name.StartsWith("system.", StringComparison.Ordinal)) names.Add(name);
            }
            return names.ToArray();
        }

        /// <summary>Counted, not estimated: an empty query object makes the server scan.</summary>
        public long Count(string database, string collection) { return Convert.ToInt64(Run(database, "count", collection, "query", Fields("_id", Fields("$exists", true)))["n"]); }

        private void Authenticate(string source, string user, string password)
        {
            var random = new byte[24];
            using (var generator = RandomNumberGenerator.Create()) generator.GetBytes(random);
            string bare = "n=" + user.Replace("=", "=3D").Replace(",", "=2C") + ",r=" + Convert.ToBase64String(random);
            bool sha256 = true;
            Dictionary<string, object> first;
            try { first = Run(source, "saslStart", 1, "mechanism", "SCRAM-SHA-256", "payload", Encoding.UTF8.GetBytes("n,," + bare)); }
            catch (IOException) { sha256 = false; first = Run(source, "saslStart", 1, "mechanism", "SCRAM-SHA-1", "payload", Encoding.UTF8.GetBytes("n,," + bare)); }
            string answer = Encoding.UTF8.GetString((byte[])first["payload"]);
            var parts = new Dictionary<string, string>();
            foreach (string part in answer.Split(',')) parts[part.Substring(0, 1)] = part.Substring(2);
            if (!parts["r"].StartsWith(Convert.ToBase64String(random), StringComparison.Ordinal)) throw new IOException("Mongo kimlik yaniti gecersiz.");
            if (!sha256) using (MD5 md5 = MD5.Create()) password = BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(user + ":mongo:" + password))).Replace("-", "").ToLowerInvariant();
            byte[] salted = Derive(sha256, Encoding.UTF8.GetBytes(password), Convert.FromBase64String(parts["s"]), int.Parse(parts["i"]));
            byte[] clientKey = Mac(sha256, salted, "Client Key");
            byte[] stored; using (HashAlgorithm hash = sha256 ? (HashAlgorithm)SHA256.Create() : SHA1.Create()) stored = hash.ComputeHash(clientKey);
            string without = "c=biws,r=" + parts["r"], signed = bare + "," + answer + "," + without;
            byte[] proof = Mac(sha256, stored, signed);
            for (int i = 0; i < proof.Length; i++) proof[i] ^= clientKey[i];
            Dictionary<string, object> second = Run(source, "saslContinue", 1, "conversationId", Convert.ToInt32(first["conversationId"]), "payload", Encoding.UTF8.GetBytes(without + ",p=" + Convert.ToBase64String(proof)));
            string expected = "v=" + Convert.ToBase64String(Mac(sha256, Mac(sha256, salted, "Server Key"), signed));
            if (Encoding.UTF8.GetString((byte[])second["payload"]) != expected) throw new IOException("Mongo sunucusunun kimligi dogrulanamadi.");
            while (!(bool)second["done"]) second = Run(source, "saslContinue", 1, "conversationId", Convert.ToInt32(first["conversationId"]), "payload", new byte[0]);
        }

        private static byte[] Mac(bool sha256, byte[] key, string text) { using (HMAC mac = sha256 ? (HMAC)new HMACSHA256(key) : new HMACSHA1(key)) return mac.ComputeHash(Encoding.UTF8.GetBytes(text)); }

        private static byte[] Derive(bool sha256, byte[] password, byte[] salt, int rounds)
        {
            using (HMAC mac = sha256 ? (HMAC)new HMACSHA256(password) : new HMACSHA1(password))
            {
                var first = new byte[salt.Length + 4];
                salt.CopyTo(first, 0); first[first.Length - 1] = 1;
                byte[] block = mac.ComputeHash(first), result = (byte[])block.Clone();
                for (int i = 1; i < rounds; i++) { block = mac.ComputeHash(block); for (int j = 0; j < result.Length; j++) result[j] ^= block[j]; }
                return result;
            }
        }
    }

    /// <summary>What a mongodump archive holds, read to its last byte.</summary>
    public sealed class ArchiveContent
    {
        public readonly SortedDictionary<string, long> Collections = new SortedDictionary<string, long>(StringComparer.Ordinal);
        public readonly SortedDictionary<string, long> Inserted = new SortedDictionary<string, long>(StringComparer.Ordinal);
        public readonly SortedDictionary<string, long> Deleted = new SortedDictionary<string, long>(StringComparer.Ordinal);
        public bool HasOplog;

        private static readonly ulong[] Table = BuildTable();
        private readonly Dictionary<string, ulong> sums = new Dictionary<string, ulong>(StringComparer.Ordinal);

        /// <summary>Reads the file to its end. A missing end, a wrong checksum or an unclosed collection is an error.</summary>
        public static ArchiveContent Read(string path)
        {
            var content = new ArchiveContent();
            using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan))
            using (var zip = new GZipStream(file, CompressionMode.Decompress))
            using (var stream = new BufferedStream(zip, 1 << 20))
            {
                byte[] magic = Take(stream, 4, false);
                if (BitConverter.ToUInt32(magic, 0) != 0x8199e26d) throw new InvalidDataException("mongodump arsivi degil.");
                if (Next(stream) == null) throw new InvalidDataException("Arsiv basligi yok.");
                var open = new HashSet<string>(StringComparer.Ordinal);
                for (byte[] entry = Next(stream); entry != null; entry = Next(stream))
                {
                    Dictionary<string, object> metadata = Bson.Read(entry);
                    string name = metadata["db"] + "." + metadata["collection"];
                    object type;
                    if (metadata.TryGetValue("type", out type) && (string)type == "view") continue;
                    open.Add(name);
                    // The oplog is listed like a collection, but it is not one: mongorestore replays it and leaves nothing to count.
                    if (name == ".oplog") content.HasOplog = true; else content.Collections[name] = 0;
                }
                var closed = new HashSet<string>(StringComparer.Ordinal);
                while (true)
                {
                    byte[] length = Take(stream, 4, true);
                    if (length == null) break;
                    Dictionary<string, object> header = Bson.Read(Rest(stream, length));
                    string name = header["db"] + "." + header["collection"];
                    if ((bool)header["EOF"])
                    {
                        ulong sum; content.sums.TryGetValue(name, out sum);
                        if (unchecked((ulong)Convert.ToInt64(header["CRC"])) != sum) throw new InvalidDataException("Saglama toplami tutmuyor: " + name);
                        closed.Add(name); open.Remove(name);
                        if (Next(stream) != null) throw new InvalidDataException("Arsiv bozuk: " + name);
                        continue;
                    }
                    open.Add(name);
                    for (byte[] document = Next(stream); document != null; document = Next(stream)) content.Add(name, document);
                }
                if (open.Count > 0) throw new InvalidDataException("Arsiv yarim; kapanmayan koleksiyon sayisi: " + open.Count);
            }
            return content;
        }

        private void Add(string name, byte[] document)
        {
            ulong sum; sums.TryGetValue(name, out sum);
            sums[name] = Update(sum, document);
            if (name == ".oplog") { HasOplog = true; Operation(Bson.Read(document)); return; }
            long count; Collections.TryGetValue(name, out count);
            Collections[name] = count + 1;
        }

        // What the oplog adds to or takes from a collection after its own copy: the restored count lies between the two.
        private void Operation(Dictionary<string, object> entry)
        {
            object operation, space, body, list;
            if (!entry.TryGetValue("op", out operation) || !entry.TryGetValue("ns", out space)) return;
            var target = (string)operation == "i" ? Inserted : (string)operation == "d" ? Deleted : null;
            if (target != null) { long count; target.TryGetValue((string)space, out count); target[(string)space] = count + 1; return; }
            if ((string)operation != "c" || !entry.TryGetValue("o", out body) || !(body is Dictionary<string, object>)) return;
            if (((Dictionary<string, object>)body).TryGetValue("applyOps", out list) && list is List<object>)
                foreach (object inner in (List<object>)list) if (inner is Dictionary<string, object>) Operation((Dictionary<string, object>)inner);
        }

        // null = the terminator that closes a block.
        private static byte[] Next(Stream stream)
        {
            byte[] length = Take(stream, 4, false);
            return BitConverter.ToInt32(length, 0) == -1 ? null : Rest(stream, length);
        }

        private static byte[] Rest(Stream stream, byte[] length)
        {
            int size = BitConverter.ToInt32(length, 0);
            if (size < 5 || size > 64 * 1024 * 1024) throw new InvalidDataException("Arsiv bozuk: belge boyu " + size);
            var document = new byte[size];
            length.CopyTo(document, 0);
            Fill(stream, document, 4, size - 4);
            return document;
        }

        private static byte[] Take(Stream stream, int count, bool endAllowed)
        {
            var buffer = new byte[count];
            int first = stream.Read(buffer, 0, count);
            if (first <= 0) { if (endAllowed) return null; throw new EndOfStreamException("Arsivin sonu eksik."); }
            Fill(stream, buffer, first, count - first);
            return buffer;
        }

        private static void Fill(Stream stream, byte[] buffer, int at, int count)
        {
            while (count > 0) { int read = stream.Read(buffer, at, count); if (read <= 0) throw new EndOfStreamException("Arsivin sonu eksik."); at += read; count -= read; }
        }

        // CRC-64/ECMA as Go's hash/crc64 computes it.
        private static ulong[] BuildTable()
        {
            var table = new ulong[256];
            for (int i = 0; i < 256; i++) { ulong value = (ulong)i; for (int j = 0; j < 8; j++) value = (value & 1) == 1 ? (value >> 1) ^ 0xC96C5795D7870F42UL : value >> 1; table[i] = value; }
            return table;
        }

        private static ulong Update(ulong sum, byte[] data)
        {
            sum = ~sum;
            foreach (byte item in data) sum = Table[(byte)sum ^ item] ^ (sum >> 8);
            return ~sum;
        }
    }
}
