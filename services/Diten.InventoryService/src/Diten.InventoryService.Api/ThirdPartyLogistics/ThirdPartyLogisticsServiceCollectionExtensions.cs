using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.InventoryService.Api.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 wiring — one call from <c>Program.cs</c> (the <c>AddWarehouse</c> / <c>AddCycleCount</c> / <c>AddWavePlanning</c> /
/// <c>AddBarcode</c> pattern; pack §5). MediatR handlers and validators are picked up by the Application assembly scan. DL-1: the 3PL
/// store, the Find-only view of the LOCATION warehouses, the own clock, the request language, the command support and checks, and the
/// fail-closed index gate.
/// <para>Two ports have no real implementation yet (CT decisions B-2, B-3): the MOD-0049-FU01 business-partner directory (DL-4) is
/// registered as "unavailable" — linking answers 503 <c>TPL_MDM_UNAVAILABLE</c>, never an invented partner — and the secret resolver
/// (DL-5) resolves nothing, so every channel answers <c>isSet = false</c>.</para>
/// </summary>
public static class ThirdPartyLogisticsServiceCollectionExtensions
{
    public static IServiceCollection AddThirdPartyLogistics(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.TryAddSingleton(new ThirdPartyTime(TimeProvider.System));
        services.AddScoped<IThirdPartyRequestLanguage, ThirdPartyRequestLanguage>();
        services.AddScoped<IThirdPartyRepository, ThirdPartyRepository>();
        services.AddScoped<IThirdPartyWarehouseReader, ThirdPartyWarehouseReader>();
        services.AddScoped<ThirdPartySupport>();
        services.AddScoped<ThirdPartyChecks>();
        services.TryAddSingleton<IBusinessPartnerDirectory, UnavailableBusinessPartnerDirectory>();
        services.TryAddSingleton<IThirdPartySecretResolver, UnresolvedThirdPartySecretResolver>();

        // Index gate (fail-closed): the unique indexes carry "one active partner per warehouse", the mapping uniqueness and the request keys.
        services.AddHostedService<ThirdPartyIndexInitializerHostedService>();
        return services;
    }
}
