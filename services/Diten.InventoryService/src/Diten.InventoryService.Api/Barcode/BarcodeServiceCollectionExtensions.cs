using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Persistence.Barcode;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// MOD-0182 DL-1 wiring — one call from <c>Program.cs</c> (the <c>AddWarehouse</c> / <c>AddCycleCount</c> / <c>AddWavePlanning</c> pattern;
/// pack §5 "kompozisyon kökü"). MediatR handlers and validators are picked up by the Application assembly scan. DL-1: the barcode store, the
/// read-only view of MOD-0178 / MOD-0181 / LOCATION / lots / balances, the own clock, the request language, the device identity gate, the
/// scan verifier (it calls MOD-0178's <c>PutawayChecks</c> read-only — registered by <c>AddWarehouse</c>), the registration checks (the
/// device number from MOD-0178's temporary counter, type DVC), the pairing QR renderer and the fail-closed index gate. DL-4: the label
/// source reader, the label composer and the label renderer (the job number from the same counter, type LBL).
/// </summary>
public static class BarcodeServiceCollectionExtensions
{
    public static IServiceCollection AddBarcode(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.TryAddSingleton(new BarcodeTime(TimeProvider.System));
        services.AddScoped<IBarcodeRequestLanguage, BarcodeRequestLanguage>();
        services.AddScoped<BarcodeSupport>();
        services.AddScoped<IBarcodeRepository, BarcodeRepository>();
        services.AddScoped<IScanContextReader, ScanContextReader>();
        services.AddScoped<DeviceGate>();
        services.AddScoped<BarcodeChecks>();
        services.AddScoped<ScanVerifier>();
        services.AddSingleton<IPairingQrRenderer, PairingQrRenderer>();

        // DL-3: the scan-session gate of the MOD-0178 / MOD-0181 confirmations (X-2 / X-3) — scoped: the held claim lives for one request
        services.AddScoped<IScanSessionGate, ScanSessionGate>();

        // DL-4: the labels — the Find-only reader of LOCATION and MOD-0178's location roles, the shared composer and the renderer (draws only)
        services.AddScoped<ILabelSourceReader, LabelSourceReader>();
        services.AddScoped<LabelComposer>();
        services.AddSingleton<ILabelRenderer, LabelRenderer>();

        // Index gate (fail-closed): the unique indexes carry the device identity, the request keys and "one override per scan".
        services.AddHostedService<BarcodeIndexInitializerHostedService>();
        return services;
    }
}
