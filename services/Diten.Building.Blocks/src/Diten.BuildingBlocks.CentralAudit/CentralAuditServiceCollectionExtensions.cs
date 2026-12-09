using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.BuildingBlocks.CentralAudit;

public static class CentralAuditServiceCollectionExtensions
{
    /// <summary>
    /// BL-501 — the one line a service adds to <c>Program.cs</c>, AFTER its own MediatR registration:
    /// <code>builder.Services.AddCentralAudit&lt;MyCentralAuditScope&gt;(builder.Configuration, "Diten.MyService");</code>
    /// Registers the central-audit core (<see cref="CentralAuditCoreServiceCollectionExtensions.AddCentralAuditCore{TScope}"/>:
    /// the request-scoped recorder — also the <see cref="ICentralAuditTransaction"/> repositories enlist through — the
    /// runner, the Mongo outbox store over the service's own scoped <c>IMongoDatabase</c>, the Platform client, the
    /// dispatcher and the health check) and <see cref="CentralAuditBehavior{TRequest,TResponse}"/> (innermost).
    /// </summary>
    /// <typeparam name="TScope">The service's adapter over its own scoped tenant context.</typeparam>
    /// <param name="configure">Service-level choices that are code, not configuration (<see cref="CentralAuditOptions.RequireEnlistment"/>).</param>
    public static IServiceCollection AddCentralAudit<TScope>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sourceService,
        Action<CentralAuditOptions>? configure = null)
        where TScope : class, ICentralAuditScope
    {
        services.AddCentralAuditCore<TScope>(configuration, sourceService, configure);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CentralAuditBehavior<,>));
        return services;
    }
}
