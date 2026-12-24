using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.BuildingBlocks.CentralAudit;

public static class CentralAuditCoreServiceCollectionExtensions
{
    /// <summary>
    /// MOD-0021-FU03 DL-1 — the central-audit core WITHOUT a MediatR pipeline behavior, for a service that does not use
    /// MediatR: it wraps its marked commands in <see cref="ICentralAuditCommandRunner.RunAsync{T}"/>.
    /// <code>builder.Services.AddCentralAuditCore&lt;MyCentralAuditScope&gt;(builder.Configuration, "Diten.MyService");</code>
    /// Registers the request-scoped recorder (also the <see cref="ICentralAuditTransaction"/> repositories enlist through)
    /// and the runner over it, the Mongo outbox store over the service's own scoped <c>IMongoDatabase</c>, the Platform
    /// client, the dispatcher and the health check. A MediatR service calls <c>AddCentralAudit</c> instead (this + the
    /// pipeline behavior).
    /// </summary>
    /// <typeparam name="TScope">The service's adapter over its own scoped tenant context.</typeparam>
    /// <param name="configure">Service-level choices that are code, not configuration (<see cref="CentralAuditOptions.RequireEnlistment"/>).</param>
    public static IServiceCollection AddCentralAuditCore<TScope>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sourceService,
        Action<CentralAuditOptions>? configure = null)
        where TScope : class, ICentralAuditScope
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceService);

        services.AddOptions<CentralAuditOptions>().Configure(options =>
        {
            configuration.GetSection(CentralAuditOptions.TuningSection).Bind(options);
            options.PlatformBaseUrl = configuration[$"{CentralAuditOptions.PlatformSection}:BaseUrl"];
            options.InternalApiKey = configuration[$"{CentralAuditOptions.PlatformSection}:InternalApiKey"];
            configure?.Invoke(options);
        });

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(new CentralAuditSource(sourceService));
        services.AddScoped<ICentralAuditScope, TScope>();
        services.AddScoped<ICentralAuditOutboxStore, MongoCentralAuditOutboxStore>();
        services.AddScoped<CentralAuditRecorder>();
        services.AddScoped<ICentralAuditTransaction>(sp => sp.GetRequiredService<CentralAuditRecorder>());
        // DL-2: the service registers its ICentralAuditEventCatalog (none registered = every set empty).
        services.AddScoped<CentralAuditEventCatalogGuard>();
        services.AddScoped<ICentralAuditCommandRunner, CentralAuditCommandRunner>();
        // DL-4: the single-entity read record (write-first, closed-fail).
        services.AddScoped<ICentralAuditReadRecorder, CentralAuditReadRecorder>();

        services.AddHttpClient(PlatformCentralAuditClient.HttpClientName, client => client.Timeout = TimeSpan.FromSeconds(15));
        services.AddSingleton<ICentralAuditPlatformClient, PlatformCentralAuditClient>();
        services.AddSingleton<CentralAuditDispatcher>();
        // Before the dispatcher and before the host serves requests: the outbox exists before any command's transaction.
        services.AddHostedService<CentralAuditOutboxInitializerHostedService>();
        if (configuration.GetValue($"{CentralAuditOptions.TuningSection}:{nameof(CentralAuditOptions.DispatcherEnabled)}", true))
        {
            services.AddHostedService<CentralAuditDispatcherHostedService>();
        }

        services.AddHealthChecks().AddCheck<CentralAuditHealthCheck>(CentralAuditHealthCheck.Name);
        return services;
    }
}
