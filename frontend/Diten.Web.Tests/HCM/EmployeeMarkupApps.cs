using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Tests.HCM;

/// <summary>
/// The applications the drawn pages are asked of: one for each value of the setting, opened once and shared by the tests
/// of a class. Every open application holds file watchers of the machine, the tests of the project run side by side, and
/// an application for each call runs the machine out of them.
/// </summary>
public sealed class EmployeeMarkupApps : IDisposable
{
    private readonly WebApplicationFactory<Program> _root = new();
    private readonly Dictionary<string, WebApplicationFactory<Program>> _apps = new();

    public WebApplicationFactory<Program> For(bool? shown)
    {
        var key = shown?.ToString() ?? "unset";
        if (!_apps.TryGetValue(key, out var app))
        {
            app = _apps[key] = _root.WithWebHostBuilder(builder =>
            {
                // No settings file changes while a test runs, so none is watched.
                builder.UseSetting("hostBuilder:reloadConfigOnChange", "false");
                if (shown is not null)
                {
                    builder.UseSetting("FeatureFlags:ShowPendingEmployeeFields", shown.Value ? "true" : "false");
                }

                builder.ConfigureTestServices(services => services.AddSingleton<IStringLocalizerFactory, EmployeeFormMarkupTests.Keys>());
            });
        }

        return app;
    }

    /// <summary>Closes the applications too: they were opened from this one.</summary>
    public void Dispose() => _root.Dispose();
}
