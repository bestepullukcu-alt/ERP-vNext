// Test yardımcısı: mongodump arşiv biçiminde küçük dosya yazar. Sağlama toplamını burada ayrıca hesaplar. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

public static class TestArchive
{
    private static KeyValuePair<string, object> F(string name, object value) { return new KeyValuePair<string, object>(name, value); }

    // Kendi BSON yazıcısı: okuyucuyu kendi eşiyle ölçmemek için.
    private static byte[] Document(KeyValuePair<string, object>[] fields)
    {
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(0);
        foreach (var field in fields)
        {
            writer.Write(field.Value is string ? (byte)2 : field.Value is bool ? (byte)8 : (byte)16);
            writer.Write(System.Text.Encoding.UTF8.GetBytes(field.Key)); writer.Write((byte)0);
            if (field.Value is string) { byte[] text = System.Text.Encoding.UTF8.GetBytes((string)field.Value); writer.Write(text.Length + 1); writer.Write(text); writer.Write((byte)0); }
            else if (field.Value is bool) writer.Write((bool)field.Value);
            else writer.Write((int)field.Value);
        }
        writer.Write((byte)0);
        byte[] bytes = stream.ToArray();
        BitConverter.GetBytes(bytes.Length).CopyTo(bytes, 0);
        return bytes;
    }

    // Deneme sunucusuna yazan komut (yalnız test): PowerShell'in [ordered] nesnesi BSON'a çevrilir.
    private static byte[] Any(IEnumerable<KeyValuePair<string, object>> fields)
    {
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(0);
        foreach (var field in fields)
        {
            var dictionary = field.Value as IDictionary; var list = field.Value as IList;
            if (dictionary == null && list == null) { byte[] one = Document(new[] { field }); writer.Write(one, 4, one.Length - 5); continue; }
            writer.Write(dictionary != null ? (byte)3 : (byte)4);
            writer.Write(System.Text.Encoding.UTF8.GetBytes(field.Key)); writer.Write((byte)0);
            writer.Write(Any(dictionary != null ? Pairs(dictionary) : Items(list)));
        }
        writer.Write((byte)0);
        byte[] bytes = stream.ToArray();
        BitConverter.GetBytes(bytes.Length).CopyTo(bytes, 0);
        return bytes;
    }
    private static IEnumerable<KeyValuePair<string, object>> Pairs(IDictionary source) { foreach (DictionaryEntry entry in source) yield return F((string)entry.Key, Plain(entry.Value)); }
    private static IEnumerable<KeyValuePair<string, object>> Items(IList source) { for (int i = 0; i < source.Count; i++) yield return F(i.ToString(), Plain(source[i])); }
    private static object Plain(object value) { var wrapped = value as System.Management.Automation.PSObject; return wrapped == null ? value : wrapped.BaseObject; }

    public static byte[] Command(int port, string database, IDictionary command)
    {
        var fields = new List<KeyValuePair<string, object>>(Pairs(command)); fields.Add(F("$db", database));
        byte[] body = Any(fields);
        using (var client = new System.Net.Sockets.TcpClient("127.0.0.1", port))
        {
            Stream stream = client.GetStream();
            var writer = new BinaryWriter(stream);
            writer.Write(21 + body.Length); writer.Write(1); writer.Write(0); writer.Write(2013); writer.Write(0); writer.Write((byte)0); writer.Write(body); writer.Flush();
            var reader = new BinaryReader(stream);
            byte[] answer = reader.ReadBytes(reader.ReadInt32() - 4), document = new byte[answer.Length - 17];
            Array.Copy(answer, 17, document, 0, document.Length);
            return document;
        }
    }

    private static ulong Crc(ulong sum, byte[] data)
    {
        sum = ~sum;
        foreach (byte item in data) { sum ^= item; for (int i = 0; i < 8; i++) sum = (sum & 1) == 1 ? (sum >> 1) ^ 0xC96C5795D7870F42UL : sum >> 1; }
        return ~sum;
    }

    // Uzun tamsayıyı tarih türüyle değil int64 olarak yazmak için: gövde elle kurulur.
    private static byte[] Header(string db, string collection, bool end, ulong sum)
    {
        byte[] start = Document(new[] { F("db", db), F("collection", collection), F("EOF", end) });
        var stream = new MemoryStream();
        stream.Write(start, 0, start.Length - 1);
        stream.WriteByte(18); stream.Write(new byte[] { 67, 82, 67, 0 }, 0, 4); stream.Write(BitConverter.GetBytes(sum), 0, 8); stream.WriteByte(0);
        byte[] bytes = stream.ToArray();
        BitConverter.GetBytes(bytes.Length).CopyTo(bytes, 0);
        return bytes;
    }

    public static void Write(string path, Dictionary<string, int> data, bool oplog) { Write(path, data, oplog, null); }

    public static void Write(string path, Dictionary<string, int> data, bool oplog, string withoutEnd)
    {
        using (var file = File.Create(path))
        using (var zip = new GZipStream(file, CompressionMode.Compress))
        {
            Action<byte[]> put = delegate(byte[] bytes) { zip.Write(bytes, 0, bytes.Length); };
            byte[] terminator = { 255, 255, 255, 255 };
            put(BitConverter.GetBytes(0x8199e26d));
            put(Document(new[] { F("concurrent_collections", 1), F("version", "0.1") }));
            var names = new List<string>(data.Keys);
            if (oplog) names.Add(".oplog");
            foreach (string name in names) { int dot = name.IndexOf('.'); put(Document(new[] { F("db", name.Substring(0, dot)), F("collection", name.Substring(dot + 1)), F("metadata", ""), F("size", 0), F("type", "collection") })); }
            put(terminator);
            foreach (string name in names)
            {
                int dot = name.IndexOf('.'); string db = name.Substring(0, dot), collection = name.Substring(dot + 1);
                ulong sum = 0;
                put(Header(db, collection, false, 0));
                for (int i = 0; i < (oplog && dot == 0 ? 1 : data[name]); i++)
                {
                    byte[] document = dot == 0 ? Document(new[] { F("op", "i"), F("ns", names[0]) }) : Document(new[] { F("_id", i), F("ad", "belge") });
                    put(document); sum = Crc(sum, document);
                }
                put(terminator);
                if (name == withoutEnd) continue;
                if ("!" + name == withoutEnd) sum++;
                put(Header(db, collection, true, sum)); put(terminator);
            }
        }
    }
}
