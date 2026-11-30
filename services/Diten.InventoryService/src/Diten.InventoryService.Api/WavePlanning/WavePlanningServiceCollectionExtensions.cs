using Diten.InventoryService.Application.Features.OutboundShipments.Services;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Infrastructure.WavePlanning;
using Diten.InventoryService.Persistence.WavePlanning;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Api.WavePlanning;

/// <summary>
/// MOD-0180 DL-1 wiring — one call from <c>Program.cs</c> (the <c>AddWarehouse</c> / <c>AddCycleCount</c> pattern; pack §5 "kompozisyon kökü").
/// MediatR handlers and validators are picked up by the Application assembly scan. DL-1: the wave store, the read-only view of MOD-0178's
/// outbounds and of LOCATION, the own clock, the form / number checks (the number from MOD-0178's temporary counter, type WAV — Q-4 = A; its
/// registration is MOD-0178's <c>AddWarehouse</c>), the responsible-user port over the existing AUTH adapter, the fail-closed index gate and the
/// maintenance service (it sends no command in DL-1).
/// </summary>
public static class WavePlanningServiceCollectionExtensions
{
    public static IServiceCollection AddWavePlanning(this IServiceCollection services)
    {
        WaveSeamBsonMappings.Register(); // DL-2: the seam members are not stored while null (AC-18)
        services.TryAddSingleton(new WaveTime(TimeProvider.System));
        services.AddScoped<WaveSupport>();
        services.AddScoped<IWaveRepository, WaveRepository>();
        services.AddScoped<IWaveInventoryReader, WaveInventoryReader>();
        services.AddScoped<IWaveResponsibleDirectory, WaveResponsibleDirectory>();
        services.AddScoped<WaveChecks>();

        // DL-2 — the MOD-0178 seam (pack §5.1 X-4, X-11): MOD-0180's policy IS the service's IPickIssuancePolicy (the warehouse's wave
        // setting decides; without it MOD-0178 falls back to its own Immediate default), and MOD-0178's own issuance service is the port
        // MOD-0180 calls.
        services.AddScoped<IPickIssuancePolicy, WavePickIssuancePolicy>();
        services.AddScoped<IWavePickIssuance, WavePickIssuanceService>();

        // DL-2 — the release: its settings (checked at start), the engine the request and the recovery share, and the recovery scan.
        services.AddOptions<WaveOptions>().BindConfiguration(WaveOptions.SectionName).ValidateOnStart();
        services.AddSingleton<IValidateOptions<WaveOptions>, WaveOptionsValidator>();
        services.AddScoped<WaveReleaseEngine>();
        // B2 (owner decision 2026-11-14): MOD-0178's planner counts the planned bins of DEFERRED outbounds as taken — deferral exists only
        // with wave planning, so the reader is registered here (the planner's dependency is optional)
        Diten.InventoryService.Persistence.Warehouse.DeferredPickPlanRegistration.AddDeferredPickPlanReader(services);
        services.AddScoped<WaveFacts>(); // DL-3: the wave facts read from MOD-0178 (progress, risk, reconcile)
        services.AddScoped<WaveKpiReader>(); // DL-5: the one read behind the performance page and its CSV (nothing stored)

        // DL-2 — switching wave management off (pack §8.19): the engine (its counters, cursor and gauges live in one process-wide memory).
        services.AddSingleton<WavePendingReleaseMemory>();
        services.AddScoped<PendingOrderReleaseEngine>();
        services.AddScoped<IWaveMaintenanceScan, WaveMaintenanceScan>();

        // Index gate (fail-closed): the unique indexes carry the number, the request keys and "an order in one active wave" (D-8).
        services.AddHostedService<WaveIndexInitializerHostedService>();

        // Maintenance (pack §8.8): registered once, resolvable by the tests, started by the host.
        services.AddSingleton<WaveMaintenanceHostedService>();
        services.AddHostedService(sp => sp.GetRequiredService<WaveMaintenanceHostedService>());
        return services;
    }
}
