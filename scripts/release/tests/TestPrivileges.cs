using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

/// <summary>Removes privileges from this process for good; child processes start without them. Returns what the token had before.</summary>
public static class TestPrivileges
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct Privilege { public uint Count; public long Luid; public uint Attributes; }

    [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
    [DllImport("advapi32.dll", SetLastError = true)] private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)] private static extern bool LookupPrivilegeValue(string system, string name, out long luid);
    [DllImport("advapi32.dll", SetLastError = true)] private static extern bool AdjustTokenPrivileges(IntPtr token, bool disableAll, ref Privilege state, uint length, out Privilege previous, out uint needed);

    public static string Remove(string[] names)
    {
        string before = "";
        IntPtr token;
        if (!OpenProcessToken(GetCurrentProcess(), 0x28, out token)) throw new Win32Exception(); // TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY
        try
        {
            foreach (string name in names)
            {
                long luid;
                if (!LookupPrivilegeValue(null, name, out luid)) throw new Win32Exception();
                // Disabling first tells what it was: the previous state is only filled when something changed.
                Privilege had;
                bool held = Adjust(token, luid, 0, out had);
                before += (before == "" ? "" : ", ") + name + "=" + (!held ? "none" : had.Count > 0 ? "enabled" : "disabled");
                Adjust(token, luid, 4, out had); // SE_PRIVILEGE_REMOVED
            }
        }
        finally { CloseHandle(token); }
        return before;
    }

    private static bool Adjust(IntPtr token, long luid, uint attributes, out Privilege previous)
    {
        Privilege state = new Privilege { Count = 1, Luid = luid, Attributes = attributes };
        uint needed;
        bool done = AdjustTokenPrivileges(token, false, ref state, (uint)Marshal.SizeOf(typeof(Privilege)), out previous, out needed);
        int error = Marshal.GetLastWin32Error();
        if (!done || (error != 0 && error != 1300)) throw new Win32Exception(error);
        return error == 0; // 1300: the token does not have it
    }
}

/// <summary>Reads the access list exactly as it is stored. The .NET and icacls readers first guess which entries were inherited.</summary>
public static class TestAccess
{
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)] private static extern bool GetFileSecurity(string path, uint parts, byte[] buffer, uint length, out uint needed);

    public static string Read(string path)
    {
        uint needed;
        GetFileSecurity(path, 5, null, 0, out needed); // OWNER | DACL
        byte[] buffer = new byte[needed];
        if (!GetFileSecurity(path, 5, buffer, needed, out needed)) throw new Win32Exception();
        return new RawSecurityDescriptor(buffer, 0).GetSddlForm(AccessControlSections.Owner | AccessControlSections.Access);
    }
}
