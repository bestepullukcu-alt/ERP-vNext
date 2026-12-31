using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace Diten.Web.Tests.TestInfrastructure;

/// <summary>T-2 counts the inotify instances of the whole process, so no other test may run next to this collection.</summary>
[CollectionDefinition("inotify-guard", DisableParallelization = true)]
public sealed class InotifyGuardCollection
{
}

/// <summary>A fact that is skipped where there is no inotify to count.</summary>
public sealed class LinuxOnlyFactAttribute : FactAttribute
{
    public LinuxOnlyFactAttribute()
    {
        if (!OperatingSystem.IsLinux()) Skip = "inotify yalnız Linux'ta";
    }
}

/// <summary>
/// WEB-TEST-IZLEME-01: guards <see cref="PollingFileWatcherSetup"/>. T-1 checks that the setting reaches both file
/// providers of a test host; T-2 checks that open hosts, watching their content root and web root, take no inotify
/// instance of their own.
/// </summary>
[Collection("inotify-guard")]
public sealed class FileWatcherGuardTests
{
    private const int HostCount = 10;

    [Fact]
    public void Test_host_file_providers_poll_instead_of_watching()
    {
        var factory = new WebApplicationFactory<Program>();
        try
        {
            using var client = factory.CreateClient();
            var environment = factory.Services.GetRequiredService<IWebHostEnvironment>();

            // Both roots are looked at before asserting, so a failure names every root that does not poll.
            var notPolling = new List<string>();
            if (!Polls("content root", environment.ContentRootFileProvider)) notPolling.Add("content root");
            if (!Polls("web root", environment.WebRootFileProvider)) notPolling.Add("web root");

            Assert.True(notPolling.Count == 0, $"A file provider does not poll: {string.Join(", ", notPolling)}.");
        }
        finally
        {
            factory.Dispose();
        }
    }

    [LinuxOnlyFact]
    public void Open_test_hosts_take_no_inotify_instance_of_their_own()
    {
        var factories = new List<WebApplicationFactory<Program>>();
        try
        {
            var before = CountInotifyInstances();

            for (var i = 0; i < HostCount; i++)
            {
                var factory = new WebApplicationFactory<Program>();
                factories.Add(factory);
                factory.CreateClient();
                // What asp-append-version does for a view, without drawing one: the web root provider starts watching.
                factory.Services.GetRequiredService<IFileVersionProvider>()
                    .AddFileVersionToPath(PathString.Empty, "/inotify-guard-probe.js");
            }

            var whileOpen = CountInotifyInstances();
            var counts = $"{HostCount} open test hosts: {before} inotify instances before, {whileOpen} while open.";

            Assert.True(whileOpen - before <= 1, counts);
            Assert.True(whileOpen <= 1, counts);
        }
        finally
        {
            foreach (var factory in factories) factory.Dispose();
        }
    }

    private static bool Polls(string name, IFileProvider provider)
    {
        var physical = PhysicalProviders(provider).ToList();

        Assert.True(physical.Count > 0, $"The {name} has no PhysicalFileProvider to check.");
        // Only UseActivePolling is read: once a provider has built its watcher, UsePollingFileWatcher returns false (PhysicalFileProvider.cs:91-94).
        return physical.All(p => p.UseActivePolling);
    }

    private static IEnumerable<PhysicalFileProvider> PhysicalProviders(IFileProvider provider) => provider switch
    {
        PhysicalFileProvider physical => new[] { physical },
        CompositeFileProvider composite => composite.FileProviders.SelectMany(PhysicalProviders),
        _ => Enumerable.Empty<PhysicalFileProvider>()
    };

    private static int CountInotifyInstances()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        return new DirectoryInfo("/proc/self/fd")
            .EnumerateFileSystemInfos()
            .Count(descriptor => descriptor.LinkTarget == "anon_inode:inotify");
    }
}
