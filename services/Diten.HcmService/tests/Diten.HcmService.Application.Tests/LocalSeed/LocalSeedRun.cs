using System.Diagnostics;

namespace Diten.HcmService.Application.Tests.LocalSeed;

/// <summary>Runs the real tool as its own process, with nothing but the environment variables given here.</summary>
internal sealed record LocalSeedRun(int ExitCode, string Output, string Errors)
{
    public static async Task<LocalSeedRun> StartAsync(string connectionString, string database, IReadOnlyDictionary<string, string?> keys, params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Diten.HcmService.LocalSeed.dll"));
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        foreach (var (key, value) in keys.Append(new("Mongo:ConnectionString", connectionString)).Append(new("Mongo:DatabaseName", database)))
        {
            start.Environment[key.Replace(":", "__", StringComparison.Ordinal)] = value;
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("The tool did not start.");
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await process.WaitForExitAsync(limit.Token);
        return new LocalSeedRun(process.ExitCode, await output, await errors);
    }
}
