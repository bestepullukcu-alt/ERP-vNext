using Diten.InventoryService.Domain.Barcode.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// MOD-0182 indexes of DL-1 and DL-4 (pack §4.10 — tenant + company first). The unique ones are load-bearing: the device number (tenant-wide),
/// one registration per installation and company, a name among the devices that are not blocked, an unused pairing code, the scan's request
/// key (per user), one override per scan, one PIN per user, one setting per company, the command request key — and (DL-4) a template name per
/// company, ONE default template per kind (partial: <c>IsDefault = true</c>, which only an active template holds) and the print-job number
/// (tenant-wide) — and (DL-3) ONE binding per session and company (one session, one confirmation; the concurrency rule of AC-43). The SSCC and
/// trace indexes of §4.10 come with their slices. Other modules' collections get no index from here.
/// </summary>
public static class BarcodeIndexConfiguration
{
    public const string DeviceNumberIndex = "ux_wms_barcode_device_number";
    public const string DeviceInstallationIndex = "ux_wms_barcode_device_installation";
    public const string DeviceNameIndex = "ux_wms_barcode_device_name";
    public const string DevicePairingIndex = "ux_wms_barcode_device_pairing";
    public const string ScanKeyIndex = "ux_wms_barcode_scan_key";
    public const string OverrideScanIndex = "ux_wms_barcode_override_scan";
    public const string PinUserIndex = "ux_wms_barcode_pin_user";
    public const string SettingsCompanyIndex = "ux_wms_barcode_settings_company";
    public const string CommandRequestIndex = "ux_wms_barcode_command_request";
    public const string LabelTemplateNameIndex = "ux_wms_barcode_label_template_name";
    public const string LabelTemplateDefaultIndex = "ux_wms_barcode_label_template_default";
    public const string LabelPrintNumberIndex = "ux_wms_barcode_label_print_number";
    public const string SessionBindingIndex = "ux_wms_barcode_session_binding";

    public static readonly IReadOnlyList<string> UniqueIndexes =
    [
        DeviceNumberIndex, DeviceInstallationIndex, DeviceNameIndex, DevicePairingIndex, ScanKeyIndex, OverrideScanIndex, PinUserIndex,
        SettingsCompanyIndex, CommandRequestIndex, LabelTemplateNameIndex, LabelTemplateDefaultIndex, LabelPrintNumberIndex, SessionBindingIndex
    ];

    private static BsonDocument IsString(string field) => new(field, new BsonDocument("$type", "string"));

    public static async Task ApplyAsync(IMongoDatabase database, CancellationToken ct = default)
    {
        var devices = Builders<ScanDevice>.IndexKeys;
        await database.GetCollection<ScanDevice>(BarcodeCollections.Devices).Indexes.CreateManyAsync(
        [
            new(devices.Ascending(x => x.TenantId).Ascending(x => x.Number), new CreateIndexOptions { Name = DeviceNumberIndex, Unique = true }),
            new(devices.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.InstallationId),
                new CreateIndexOptions { Name = DeviceInstallationIndex, Unique = true }),
            new(devices.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Name),
                new CreateIndexOptions<ScanDevice>
                    { Name = DeviceNameIndex, Unique = true, PartialFilterExpression = new BsonDocument(nameof(ScanDevice.NameReserved), true) }),
            new(devices.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PairingCodeHash),
                new CreateIndexOptions<ScanDevice>
                    { Name = DevicePairingIndex, Unique = true, PartialFilterExpression = IsString(nameof(ScanDevice.PairingCodeHash)) }),
            new(devices.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Status).Ascending(x => x.Number),
                new CreateIndexOptions { Name = "ix_wms_barcode_device_status_number" })
        ], ct);

        var scans = Builders<ScanEvent>.IndexKeys;
        await database.GetCollection<ScanEvent>(BarcodeCollections.ScanEvents).Indexes.CreateManyAsync(
        [
            new(scans.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.WarehouseId).Descending(x => x.ReceivedAt),
                new CreateIndexOptions { Name = "ix_wms_barcode_scan_warehouse_received" }),
            new(scans.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.UserId).Ascending(x => x.IdempotencyKey),
                new CreateIndexOptions { Name = ScanKeyIndex, Unique = true }),
            new(scans.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.SessionId),
                new CreateIndexOptions<ScanEvent> { Name = "ix_wms_barcode_scan_session", PartialFilterExpression = IsString(nameof(ScanEvent.SessionId)) })
        ], ct);

        var overrides = Builders<ScanOverride>.IndexKeys;
        await database.GetCollection<ScanOverride>(BarcodeCollections.ScanOverrides).Indexes.CreateManyAsync(
        [
            new(overrides.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ScanId),
                new CreateIndexOptions { Name = OverrideScanIndex, Unique = true })
        ], ct);

        var pins = Builders<SupervisorPin>.IndexKeys;
        await database.GetCollection<SupervisorPin>(BarcodeCollections.SupervisorPins).Indexes.CreateManyAsync(
        [
            new(pins.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.UserId),
                new CreateIndexOptions { Name = PinUserIndex, Unique = true })
        ], ct);

        var settings = Builders<BarcodeSettings>.IndexKeys;
        await database.GetCollection<BarcodeSettings>(BarcodeCollections.Settings).Indexes.CreateManyAsync(
        [
            new(settings.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId), new CreateIndexOptions { Name = SettingsCompanyIndex, Unique = true })
        ], ct);

        var requests = Builders<BarcodeCommandRequest>.IndexKeys;
        await database.GetCollection<BarcodeCommandRequest>(BarcodeCollections.CommandRequests).Indexes.CreateManyAsync(
        [
            new(requests.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ActorUserId).Ascending(x => x.RequestOp)
                    .Ascending(x => x.IdempotencyKey),
                new CreateIndexOptions { Name = CommandRequestIndex, Unique = true })
        ], ct);

        var attempts = Builders<ScanOverrideAttempt>.IndexKeys;
        await database.GetCollection<ScanOverrideAttempt>(BarcodeCollections.OverrideAttempts).Indexes.CreateManyAsync(
        [
            new(attempts.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ScanId).Ascending(x => x.At),
                new CreateIndexOptions { Name = "ix_wms_barcode_attempt_scan_at" }),
            new(attempts.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.DeviceId).Descending(x => x.At),
                new CreateIndexOptions { Name = "ix_wms_barcode_attempt_device_at" }),
            new(attempts.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.SupervisorUserId).Descending(x => x.At),
                new CreateIndexOptions { Name = "ix_wms_barcode_attempt_supervisor_at" })
        ], ct);

        var templates = Builders<LabelTemplate>.IndexKeys;
        await database.GetCollection<LabelTemplate>(BarcodeCollections.LabelTemplates).Indexes.CreateManyAsync(
        [
            new(templates.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.NameNormalized),
                new CreateIndexOptions { Name = LabelTemplateNameIndex, Unique = true }),
            // one default per kind: only an ACTIVE template holds IsDefault (deactivation clears it), so the flag alone is the filter
            new(templates.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.LabelType),
                new CreateIndexOptions<LabelTemplate>
                    { Name = LabelTemplateDefaultIndex, Unique = true, PartialFilterExpression = new BsonDocument(nameof(LabelTemplate.IsDefault), true) }),
            new(templates.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.LabelType).Ascending(x => x.Name),
                new CreateIndexOptions { Name = "ix_wms_barcode_label_template_type_name" })
        ], ct);

        var prints = Builders<LabelPrintJob>.IndexKeys;
        await database.GetCollection<LabelPrintJob>(BarcodeCollections.LabelPrints).Indexes.CreateManyAsync(
        [
            new(prints.Ascending(x => x.TenantId).Ascending(x => x.Number), new CreateIndexOptions { Name = LabelPrintNumberIndex, Unique = true }),
            new(prints.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_wms_barcode_label_print_created" })
        ], ct);

        // DL-3 (pack §4.10): one session, one confirmation — the unique index IS the rule of two concurrent confirmations (AC-43, S-43)
        var bindings = Builders<ScanSessionBinding>.IndexKeys;
        await database.GetCollection<ScanSessionBinding>(BarcodeCollections.SessionBindings).Indexes.CreateManyAsync(
        [
            new(bindings.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.SessionId),
                new CreateIndexOptions { Name = SessionBindingIndex, Unique = true })
        ], ct);

        var files = Builders<LabelFile>.IndexKeys;
        await database.GetCollection<LabelFile>(BarcodeCollections.LabelFiles).Indexes.CreateManyAsync(
        [
            new(files.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.JobId),
                new CreateIndexOptions { Name = "ix_wms_barcode_label_file_job" })
        ], ct);
    }
}

/// <summary>
/// Startup gate of the MOD-0182 indexes (fail-closed, the MOD-0178 / MOD-0181 / MOD-0180 rule): the unique indexes carry the device identity,
/// the request keys and "one override per scan", so the host refuses to start without them. Its own hosted service; the shared index files
/// stay untouched.
/// </summary>
public sealed class BarcodeIndexInitializerHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BarcodeIndexInitializerHostedService> _logger;

    public BarcodeIndexInitializerHostedService(IServiceScopeFactory scopeFactory, ILogger<BarcodeIndexInitializerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        try
        {
            await BarcodeIndexConfiguration.ApplyAsync(database, cancellationToken);
            _logger.LogInformation("MOD-0182 Mongo indexes ensured on database {Database}.", database.DatabaseNamespace.DatabaseName);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogCritical(ex, "MOD-0182 index gate failed; refusing to start.");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
