using System.Runtime.CompilerServices;

namespace Diten.Web.Tests.TestInfrastructure;

/// <summary>
/// WEB-TEST-IZLEME-01: file providers in this test process poll instead of taking inotify instances.
/// On Linux every file watcher takes one inotify instance and the per-user limit (fs.inotify.max_user_instances)
/// is small. Each test host watches its content root (appsettings reload) and, once a view uses
/// asp-append-version, its web root. The setting has to be in place before the first host is built.
/// </summary>
internal static class PollingFileWatcherSetup
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // Process scope only (the default target): nothing is written to the user or machine environment.
        Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "1");
    }
}
