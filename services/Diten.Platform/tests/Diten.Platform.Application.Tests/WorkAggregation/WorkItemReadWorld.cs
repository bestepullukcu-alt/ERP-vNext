using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Infrastructure.Authorization;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>
/// The Task Center's reads as production wires them (<c>AddApplication</c>: pipeline, validators, handlers, collector,
/// the three in-process providers), over the REAL repositories on a real MongoDB. Only who is asking, their permission
/// claims, the names directory and the audit writer are doubles.
/// </summary>
internal static class WorkItemReadWorld
{
    public static Task<MongoIntegrationHarness> StoreAsync() => MongoIntegrationHarness.CreateAsync(
        SchemaProfile.WorkflowWorkCenter, SchemaProfile.Organization, SchemaProfile.Meetings, SchemaProfile.TimeEntry);

    public static ServiceProvider Container(MongoIntegrationHarness harness, Guid me)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddMemoryCache();
        services.AddApplication();

        services.AddSingleton(harness.DbContext);
        services.AddSingleton<ITenantContext>(harness.TenantContext);
        services.AddSingleton<ICurrentUserContext>(new FakeCurrentUserContext(me));
        services.AddSingleton<IActorPermissionContext>(TaskActors.None());
        services.AddSingleton<IUserDisplayNameResolver>(new FakeUserDisplayNameResolver((me, "Deneme Kullanıcısı")));
        services.AddSingleton<IAuditOutboxWriter>(new InMemoryAuditOutbox());
        services.AddScoped<ITenantAuthorizationContext, JwtTenantAuthorizationContext>();
        services.AddSingleton<ITaskNotificationRecipientResolver>(new FakeTaskNotificationRecipientResolver());
        services.AddScoped<IDataScopeResolver>(_ => new FakeDataScopeResolver());

        // The rest of what AddInfrastructure would register — the repositories and the few adapters the pipeline reaches —
        // interface → class, over the harness's database. Discovered rather than listed, so the world cannot miss one a
        // provider starts to read; nothing that is already registered above is replaced.
        services.AddHttpClient();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        foreach (var type in typeof(PlatformDbContext).Assembly.GetTypes()
                     .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }))
        {
            foreach (var contract in type.GetInterfaces()
                         .Where(i => i.Namespace?.StartsWith("Diten.Platform.", StringComparison.Ordinal) == true))
            {
                services.TryAddScoped(contract, type);
            }
        }

        return services.BuildServiceProvider();
    }
}
