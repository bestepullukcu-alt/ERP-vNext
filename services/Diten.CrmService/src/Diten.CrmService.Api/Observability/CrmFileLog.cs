using Serilog;
using Serilog.Debugging;
using Serilog.Events;

namespace Diten.CrmService.Api.Observability;

/// <summary>
/// Gives the CRM host its log outputs. <c>CreateEmptyBuilder</c> registers no logging provider, so without this every
/// <c>ILogger</c> line - unhandled exceptions included - is lost.
/// <list type="bullet">
/// <item>Console: Information and above.</item>
/// <item>File (every environment except Development and Testing; <c>FileLog:Enabled</c> overrides): warnings and errors, one JSON
/// object per line, at most <c>MaxFiles</c> files of <c>MaxFileMegabytes</c> each - the oldest is deleted.</item>
/// </list>
/// </summary>
public static class CrmFileLog
{
    public const string StartedProperty = "CrmStarted";
    private const string FileName = "crm-.jsonl";

    public static WebApplicationBuilder AddCrmLogging(this WebApplicationBuilder builder)
    {
        // a sink that fails (no write permission, disk full) never stops a request; the reason goes to standard error
        SelfLog.Enable(TextWriter.Synchronized(Console.Error));
        builder.Logging.AddSerilog(Build(builder.Configuration, builder.Environment), dispose: true);
        return builder;
    }

    /// <summary>One line per start: it shows, right after a release, that the file can be written.</summary>
    public static void LogCrmStarted(this WebApplication app) =>
        app.Lifetime.ApplicationStarted.Register(() => app.Logger.LogInformation(
            "CRM started in {Environment} ({" + StartedProperty + "})", app.Environment.EnvironmentName, true));

    public static Serilog.Core.Logger Build(IConfiguration configuration, IHostEnvironment environment)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.With(new CrmRequestLogEnricher(new HttpContextAccessor()))
            .WriteTo.Console(new CrmLogFormatter());

        var section = configuration.GetSection("FileLog");
        var enabled = section.GetValue<bool?>("Enabled")
                      ?? !(environment.IsDevelopment() || environment.IsEnvironment("Testing"));
        if (enabled)
        {
            var directory = section["Directory"];
            directory = Path.Combine(environment.ContentRootPath, string.IsNullOrWhiteSpace(directory) ? "logs" : directory.Trim());
            var megabytes = Math.Clamp(section.GetValue<int?>("MaxFileMegabytes") ?? 10, 1, 100);
            var files = Math.Clamp(section.GetValue<int?>("MaxFiles") ?? 20, 2, 100);

            logger.WriteTo.Logger(file => file
                .Filter.ByIncludingOnly(e => e.Level >= LogEventLevel.Warning || e.Properties.ContainsKey(StartedProperty))
                .WriteTo.File(new CrmLogFormatter(), Path.Combine(directory, FileName),
                    fileSizeLimitBytes: megabytes * 1024L * 1024L,
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    retainedFileCountLimit: files));
        }

        return logger.CreateLogger();
    }
}
