// Compiled by Add-Type inside Windows PowerShell 5.1: C# 5 syntax only.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Diten.Release
{
    /// <summary>An expected stop: a stable code and a message for the operator.</summary>
    public sealed class ReleaseException : Exception
    {
        public string Code { get; private set; }
        public ReleaseException(string code, string message) : base(message) { Code = code; }
    }

    public static class PathTools
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetFinalPathNameByHandle(SafeFileHandle file, StringBuilder path, uint length, uint flags);

        /// <summary>The path Windows really opens: "..", letter case, 8.3 names, junctions, symbolic links and subst drives
        /// are resolved. The part that does not exist yet is added to the resolved part that does.</summary>
        public static string FinalPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ReleaseException("PATH_NOT_ALLOWED", "Bos yol.");
            // UNC, \\?\ and \\.\ forms skip the normalisation this check depends on.
            if (path.StartsWith("\\\\") || path.StartsWith("//") || !Path.IsPathRooted(path) || path.Length < 3 || path[1] != ':' || path.IndexOf(':', 2) >= 0)
                throw new ReleaseException("PATH_NOT_ALLOWED", "Yalniz surucu harfiyle baslayan tam yol kabul edilir: " + path);
            string full = Path.GetFullPath(path);
            var rest = new Stack<string>();
            string probe = full;
            while (!File.Exists(probe) && !Directory.Exists(probe))
            {
                string parent = Path.GetDirectoryName(probe);
                if (parent == null) return full.TrimEnd('\\');
                // A link whose target is gone does not "exist": its real place cannot be known, so it is refused.
                rest.Push(Path.GetFileName(probe));
                probe = parent;
            }
            string result = Open(probe);
            while (rest.Count > 0) result = Path.Combine(result, rest.Pop());
            return result.Length > 3 ? result.TrimEnd('\\') : result;
        }

        private static string Open(string existing)
        {
            // FILE_FLAG_BACKUP_SEMANTICS: a directory can be opened too. No access right is asked for.
            using (SafeFileHandle handle = CreateFile(existing, 0, 7, IntPtr.Zero, 3, 0x02000000, IntPtr.Zero))
            {
                if (handle.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error(), "Yol acilamadi: " + existing);
                var buffer = new StringBuilder(4096);
                uint length = GetFinalPathNameByHandle(handle, buffer, (uint)buffer.Capacity, 0);
                if (length == 0 || length >= buffer.Capacity) throw new Win32Exception(Marshal.GetLastWin32Error(), "Yol cozulemedi: " + existing);
                string final = buffer.ToString();
                if (final.StartsWith("\\\\?\\UNC\\")) return "\\\\" + final.Substring(8);
                return final.StartsWith("\\\\?\\") ? final.Substring(4) : final;
            }
        }

        public static bool IsSameOrInside(string path, string root)
        {
            string a = path.TrimEnd('\\'), b = root.TrimEnd('\\');
            return a.Equals(b, StringComparison.OrdinalIgnoreCase) || a.StartsWith(b + "\\", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsLink(string path)
        {
            var info = new DirectoryInfo(path);
            return info.Exists && (info.Attributes & FileAttributes.ReparsePoint) != 0;
        }

        /// <summary>Deletes a folder; a link inside it is removed as a link, its target is never entered.</summary>
        public static void DeleteTree(string path)
        {
            if (IsLink(path)) { Directory.Delete(path, false); return; }
            foreach (string directory in Directory.GetDirectories(path)) DeleteTree(directory);
            foreach (string file in Directory.GetFiles(path))
            {
                FileAttributes attributes = File.GetAttributes(file);
                if ((attributes & FileAttributes.ReadOnly) != 0) File.SetAttributes(file, attributes & ~FileAttributes.ReadOnly);
                File.Delete(file);
            }
            Directory.Delete(path, false);
        }
    }

    /// <summary>Which processes have a file open (Windows Restart Manager). It proves that a service runs from its new
    /// folder, and that the old process has really ended.</summary>
    public static class FileUsers
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct RM_UNIQUE_PROCESS { public int ProcessId; public System.Runtime.InteropServices.ComTypes.FILETIME StartTime; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct RM_PROCESS_INFO
        {
            public RM_UNIQUE_PROCESS Process;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string AppName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string ServiceShortName;
            public int ApplicationType;
            public uint AppStatus;
            public uint TSSessionId;
            [MarshalAs(UnmanagedType.Bool)] public bool Restartable;
        }

        [DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
        private static extern int RmStartSession(out uint handle, int flags, StringBuilder key);
        [DllImport("rstrtmgr.dll")]
        private static extern int RmEndSession(uint handle);
        [DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
        private static extern int RmRegisterResources(uint handle, uint files, string[] names, uint apps, IntPtr applications, uint services, string[] serviceNames);
        [DllImport("rstrtmgr.dll")]
        private static extern int RmGetList(uint handle, out uint needed, ref uint count, [In, Out] RM_PROCESS_INFO[] info, ref uint reasons);

        public static int[] Of(string path)
        {
            uint session;
            Check(RmStartSession(out session, 0, new StringBuilder(64)));
            try
            {
                Check(RmRegisterResources(session, 1, new[] { path }, 0, IntPtr.Zero, 0, null));
                uint needed, count = 0, reasons = 0;
                RM_PROCESS_INFO[] info = null;
                int result = RmGetList(session, out needed, ref count, info, ref reasons);
                while (result == 234) // ERROR_MORE_DATA
                {
                    info = new RM_PROCESS_INFO[needed + 4];
                    count = (uint)info.Length;
                    result = RmGetList(session, out needed, ref count, info, ref reasons);
                }
                Check(result);
                var ids = new List<int>();
                for (int i = 0; i < count; i++) ids.Add(info[i].Process.ProcessId);
                return ids.ToArray();
            }
            finally { RmEndSession(session); }
        }

        private static void Check(int result) { if (result != 0) throw new Win32Exception(result, "Dosyayi kullanan surecler okunamadi."); }
    }
}
