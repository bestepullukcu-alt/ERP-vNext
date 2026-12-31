using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

/// <summary>Removes privileges from this process for good; child processes start without them. One the token does not have is left alone.</summary>
public static class TestPrivileges
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct Privilege { public uint Count; public long Luid; public uint Attributes; }

    [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
    [DllImport("advapi32.dll", SetLastError = true)] private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)] private static extern bool LookupPrivilegeValue(string system, string name, out long luid);
    [DllImport("advapi32.dll", SetLastError = true)] private static extern bool AdjustTokenPrivileges(IntPtr token, bool disableAll, ref Privilege state, uint length, IntPtr previous, IntPtr needed);

    public static void Remove(string[] names)
    {
        IntPtr token;
        if (!OpenProcessToken(GetCurrentProcess(), 0x28, out token)) throw new Win32Exception(); // TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY
        try
        {
            foreach (string name in names)
            {
                Privilege state = new Privilege { Count = 1, Attributes = 4 }; // SE_PRIVILEGE_REMOVED
                if (!LookupPrivilegeValue(null, name, out state.Luid)) throw new Win32Exception();
                bool done = AdjustTokenPrivileges(token, false, ref state, 0, IntPtr.Zero, IntPtr.Zero);
                int error = Marshal.GetLastWin32Error();
                if (!done || (error != 0 && error != 1300)) throw new Win32Exception(error); // 1300: the token does not have it
            }
        }
        finally { CloseHandle(token); }
    }
}
