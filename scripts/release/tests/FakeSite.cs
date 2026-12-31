// Test sitesi: kendi klasöründen çalışan küçük bir süreç. C# 5.
//   uygulama:  FakeSite.exe app <port>     her istekte kendi klasöründeki saglik.txt'yi (kod) ve surum.txt'yi okur
//   GitHub:    FakeSite.exe hub <port> <klasör>    rota.txt satırı: yol|durum|dosya; durum 302, "yarim", "yavas" da olur
//   mongodump: FakeSite.exe --config=... --archive=<dosya>   hiç bitmez
//   dış giriş: FakeSite.exe router <port> <dosya>   dosyada "BAKIM" yazıyorsa 503, port yazıyorsa o porta sorar
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public static class FakeSite
{
    public static int Main(string[] args)
    {
        if (args[0].StartsWith("--config=", StringComparison.Ordinal)) return Dump(args);
        if (args[0] == "client") { using (var held = new TcpClient("127.0.0.1", int.Parse(args[1]))) Thread.Sleep(Timeout.Infinite); return 0; }
        var listener = new TcpListener(IPAddress.Loopback, int.Parse(args[1]));
        listener.Start();
        string home = AppDomain.CurrentDomain.BaseDirectory;
        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    using (client)
                    {
                        NetworkStream stream = client.GetStream();
                        if (args[0] == "smtp") { Mail(stream, args[2]); return; }
                        var reader = new StreamReader(stream, Encoding.ASCII);
                        string first = reader.ReadLine();
                        string line = first;
                        bool authorized = false;
                        while (!string.IsNullOrEmpty(line)) { line = reader.ReadLine(); if (line != null && line.StartsWith("Authorization:", StringComparison.OrdinalIgnoreCase)) authorized = true; }
                        string path = first == null ? "/" : first.Split(' ')[1];
                        int code; string body;
                        if (args[0] == "hub") { Hub(stream, args[2], path, authorized); return; }
                        if (args[0] == "router") Route(args[2], path, out code, out body); else Answer(home, path, out code, out body);
                        byte[] payload = Encoding.UTF8.GetBytes(body);
                        byte[] head = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + " X\r\nContent-Length: " + payload.Length + "\r\nConnection: close\r\n\r\n");
                        stream.Write(head, 0, head.Length); stream.Write(payload, 0, payload.Length); stream.Flush();
                    }
                }
                catch (IOException) { }
                catch (SocketException) { }
            });
        }
    }

    // Bitmeyen mongodump: arşivi yavaş yavaş büyütür. Ayar dosyasının yanındaki izin.txt'ye o dosyanın izinlerini yazar.
    private static int Dump(string[] args)
    {
        string config = args[0].Substring(9), archive = null;
        foreach (string arg in args) if (arg.StartsWith("--archive=", StringComparison.Ordinal)) archive = arg.Substring(10);
        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "izin.txt"), File.GetAccessControl(config).GetSecurityDescriptorSddlForm(System.Security.AccessControl.AccessControlSections.Access));
        while (true) { File.AppendAllText(archive, "yarim"); Thread.Sleep(100); }
    }

    private static void Mail(Stream stream, string folder)
    {
        var reader = new StreamReader(stream, new UTF8Encoding(false));
        Action<string> say = delegate(string text) { byte[] bytes = Encoding.ASCII.GetBytes(text + "\r\n"); stream.Write(bytes, 0, bytes.Length); stream.Flush(); };
        var mail = new StringBuilder();
        say("220 ornek");
        for (string line = reader.ReadLine(); line != null; line = reader.ReadLine())
        {
            mail.Append(line).Append("\r\n");
            if (line == "DATA")
            {
                say("354 yaz");
                do { line = reader.ReadLine(); mail.Append(line).Append("\r\n"); } while (line != null && line != ".");
                File.WriteAllText(Path.Combine(folder, "posta.txt"), mail.ToString(), new UTF8Encoding(false));
            }
            say(line == "QUIT" ? "221 hoscakal" : "250 tamam");
        }
    }

    private static void Hub(Stream stream, string folder, string path, bool authorized)
    {
        string plain = path.Split('?')[0];
        lock (typeof(FakeSite)) File.AppendAllText(Path.Combine(folder, "istekler.log"), plain + (authorized ? " yetkili\n" : " yetkisiz\n"));
        foreach (string row in File.ReadAllLines(Path.Combine(folder, "rota.txt")))
        {
            string[] parts = row.Split('|');
            if (parts.Length != 3 || parts[0] != plain) continue;
            if (parts[1] == "302") { Send(stream, "302 X\r\nLocation: " + parts[2], new byte[0], 0); return; }
            if (parts[1] == "yavas") Thread.Sleep(4000);
            byte[] payload = File.ReadAllBytes(Path.Combine(folder, parts[2]));
            int status; if (!int.TryParse(parts[1], out status)) status = 200;
            Send(stream, status + " X", payload, parts[1] == "yarim" ? payload.Length / 2 : payload.Length);
            return;
        }
        Send(stream, "404 X", new byte[0], 0);
    }

    private static void Send(Stream stream, string status, byte[] payload, int count)
    {
        byte[] head = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Length: " + payload.Length + "\r\nConnection: close\r\n\r\n");
        stream.Write(head, 0, head.Length); stream.Write(payload, 0, count); stream.Flush();
    }

    private static void Answer(string home, string path, out int code, out string body)
    {
        string health = Path.Combine(home, "saglik.txt"), version = Path.Combine(home, "surum.txt");
        code = File.Exists(health) ? int.Parse(File.ReadAllText(health).Trim()) : 200;
        body = File.Exists(version) ? File.ReadAllText(version).Trim() : "?";
        // "yol.txt": yalnız bu yolun kodu değişir ("/health/ready 503").
        string rules = Path.Combine(home, "yol.txt");
        if (File.Exists(rules))
            foreach (string rule in File.ReadAllLines(rules)) { string[] parts = rule.Split(' '); if (parts.Length == 2 && parts[0] == path) code = int.Parse(parts[1]); }
    }

    private static void Route(string file, string path, out int code, out string body)
    {
        string target = File.ReadAllText(file).Trim();
        if (target == "BAKIM") { code = 503; body = "bakim"; return; }
        try
        {
            using (var client = new WebClient()) { client.Proxy = null; body = client.DownloadString("http://127.0.0.1:" + target + path); code = 200; }
        }
        catch (WebException e)
        {
            var response = e.Response as HttpWebResponse;
            code = response == null ? 502 : (int)response.StatusCode; body = "";
        }
    }
}
