using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 SMALL-01 (CCC-7 b): the owned mongod directory cleanup, measured under a test-owned root (never the real
/// %TEMP% residue) and at fixed instants (the sweep takes "now" as an argument).
/// </summary>
public sealed class OwnedMongoDirectoryCleanupTests : IDisposable
{
    private static readonly DateTime Now = new(2031, 5, 17, 8, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan MinAge = TimeSpan.FromHours(1);
    private readonly string _root = Directory.CreateDirectory(
        Path.Combine(Path.GetTempPath(), $"mod0191-cleanup-tests-{Guid.NewGuid():N}")).FullName;

    [Fact]
    public void Sweep_a_DeletesAnOldOwnedDirectory()
    {
        var old = Make("mod0191-mongo-x", Now.AddHours(-2));

        var deleted = OwnedMongoDirectories.Sweep(_root, MinAge, Now, TextWriter.Null);

        Assert.False(Directory.Exists(old));
        Assert.Equal(old, Assert.Single(deleted));
    }

    [Fact]
    public void Sweep_b_KeepsAnOwnedDirectoryYoungerThanTheMinimumAge()
    {
        var young = Make("mod0191-mongo-young", Now.AddMinutes(-30));

        Assert.Empty(OwnedMongoDirectories.Sweep(_root, MinAge, Now, TextWriter.Null));
        Assert.True(Directory.Exists(young));
        Assert.True(File.Exists(Path.Combine(young, "WiredTiger.wt")));
    }

    [Fact]
    public void Sweep_c_NeverTouchesADirectoryWithAnotherPrefix()
    {
        var other = Make("other-prefix-x", Now.AddHours(-2));
        var platform = Make("diten-platform-owned-mongo-x", Now.AddHours(-2));

        Assert.Empty(OwnedMongoDirectories.Sweep(_root, MinAge, Now, TextWriter.Null));
        Assert.True(File.Exists(Path.Combine(other, "WiredTiger.wt")));
        Assert.True(File.Exists(Path.Combine(platform, "WiredTiger.wt")));
    }

    [Fact]
    public void DeleteWithRetry_d_SucceedsOnceTheLockIsReleased()
    {
        var locked = Make("mod0191-mongo-locked", Now);
        var holder = new FileStream(Path.Combine(locked, "mongod.lock"), FileMode.Create, FileAccess.ReadWrite, FileShare.None);
        // A dedicated thread, not the thread pool: the full Read run keeps the pool busy, and the release must come
        // ~300 ms in, well inside the 10 x 200 ms retry window.
        var release = new Thread(() =>
        {
            Thread.Sleep(300);
            holder.Dispose();
        }) { IsBackground = true };
        var error = new StringWriter();
        try
        {
            release.Start();
            OwnedMongoDirectories.DeleteWithRetry(locked, attempts: 10, TimeSpan.FromMilliseconds(200), error);
        }
        finally
        {
            release.Join();
            holder.Dispose();
        }

        Assert.False(Directory.Exists(locked));
        Assert.Equal(string.Empty, error.ToString());
    }

    [Fact]
    public void DeleteWithRetry_e_ReportsAndRethrowsWhenTheLockIsNeverReleased()
    {
        var locked = Make("mod0191-mongo-held", Now);
        var error = new StringWriter();
        using (new FileStream(Path.Combine(locked, "mongod.lock"), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        {
            Assert.Throws<IOException>(() =>
                OwnedMongoDirectories.DeleteWithRetry(locked, attempts: 3, TimeSpan.FromMilliseconds(50), error));
        }

        Assert.Contains(locked, error.ToString());
        Assert.Contains("3 attempt", error.ToString());
        Assert.True(Directory.Exists(locked));
    }

    [Fact]
    public void Sweep_f_SkipsAnOldDirectoryWhoseMongodLockIsHeld()
    {
        var running = Make("mod0191-mongo-running", Now.AddHours(-2));
        using (new FileStream(Path.Combine(running, "mongod.lock"), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        {
            Assert.Empty(OwnedMongoDirectories.Sweep(_root, MinAge, Now, TextWriter.Null));
        }
        // The probe runs before any delete: nothing inside the held directory is touched.
        Assert.True(File.Exists(Path.Combine(running, "WiredTiger.wt")));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    private string Make(string name, DateTime touchedUtc)
    {
        var directory = Directory.CreateDirectory(Path.Combine(_root, name)).FullName;
        File.WriteAllText(Path.Combine(directory, "WiredTiger.wt"), "data");
        Directory.SetCreationTimeUtc(directory, touchedUtc);
        Directory.SetLastWriteTimeUtc(directory, touchedUtc);
        return directory;
    }
}
