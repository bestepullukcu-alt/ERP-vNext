using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Domain.Barcode.Repositories;

public sealed record ScanDeviceQuery(IReadOnlyCollection<ScanDeviceStatus> Statuses, IReadOnlyCollection<ScanDeviceType> Types, Guid? WarehouseId,
    string? Search, int Page, int PageSize);

public sealed record ScanDevicePage(IReadOnlyList<ScanDevice> Items, long Total);

public sealed record ScanEventQuery(Guid WarehouseId, DateTimeOffset From, DateTimeOffset To, Guid? UserId, Guid? DeviceId,
    IReadOnlyCollection<ScanOutcome> Outcomes, IReadOnlyCollection<ScanContextKind> ContextKinds, bool? Overridden, bool? Manual, int Page, int PageSize);

public sealed record ScanEventPage(IReadOnlyList<ScanEvent> Items, long Total);

/// <summary>The read-time counters of the scan monitor's cards (pack §8.14): nothing of it is stored.</summary>
public sealed record ScanEventCounters(long ScanCount, long RejectedCount, long ManualCount, string? TopRejectReason);

/// <summary>The heartbeat members (pack §8.2): what a heartbeat and every scan write, never raising the device's version.</summary>
public sealed record ScanDeviceHeartbeat(DateTimeOffset SeenAt, Guid UserId, string UserName, string? AppVersion, int? BatteryPercent);

public sealed record LabelTemplateQuery(IReadOnlyCollection<LabelType> Types, IReadOnlyCollection<LabelTemplateStatus> Statuses, string? Search, int Page,
    int PageSize);

public sealed record LabelTemplatePage(IReadOnlyList<LabelTemplate> Items, long Total);

public sealed record LabelPrintJobQuery(IReadOnlyCollection<LabelType> Types, bool? Reprint, string? Search, int Page, int PageSize);

public sealed record LabelPrintJobPage(IReadOnlyList<LabelPrintJob> Items, long Total);

/// <summary>What a write transaction did: how many records it changed and the entity the central record names.</summary>
public sealed record BarcodeWriteOutcome(int Affected, Guid? EntityId);

/// <summary>The unique indexes a MOD-0182 write can hit (pack §4.10).</summary>
public enum BarcodeUniqueIndex
{
    DeviceNumber,
    DeviceInstallation,
    DeviceName,
    DevicePairingCode,
    ScanKey,
    Override,
    Pin,
    Settings,
    CommandRequest,
    LabelTemplateName,
    LabelTemplateDefault,
    LabelPrintNumber
}

public sealed class BarcodeDuplicateException(BarcodeUniqueIndex index, Exception? inner = null) : Exception($"Duplicate on {index}.", inner)
{
    public BarcodeUniqueIndex Index { get; } = index;
}

/// <summary>The store could not be read or written (pack §8.3, AC-30): the request answers 503 and nothing is written.</summary>
public sealed class BarcodeStoreUnavailableException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// MOD-0182 devices, scan events, overrides, attempts, PINs, the company setting and the command idempotency records (pack §3, §4). Every
/// member is bound to the caller's resolved Tenant + LegalEntity — another company's or tenant's record does not exist here (404; for a device
/// key: 403). Scan events and overrides are INSERT-ONLY: this interface has no member that updates or deletes one (AC-8). Multi-document
/// changes go through <see cref="InTransactionAsync"/>; the heartbeat, the PIN counter and the attempt trail are single-document atomic writes
/// outside any transaction (pack §8.2, §8.5).
/// </summary>
public interface IBarcodeRepository
{
    // ── devices ──
    Task<ScanDevice?> FindDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);

    Task<ScanDevice?> FindDeviceByInstallationAsync(string installationId, CancellationToken cancellationToken = default);

    Task<ScanDevice?> FindDeviceByPairingHashAsync(string pairingCodeHash, CancellationToken cancellationToken = default);

    /// <summary>Is the name held by another device of the company that is not blocked?</summary>
    Task<bool> DeviceNameTakenAsync(string name, Guid? exceptDeviceId, CancellationToken cancellationToken = default);

    Task<ScanDevicePage> ListDevicesAsync(ScanDeviceQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// The heartbeat write (pack §8.2; AC-20): ONE atomic <c>$set</c> of the heartbeat members on one document — no transaction, no version
    /// change, no If-Match. Returns the device after the write; null = no such device in the company.
    /// </summary>
    Task<ScanDevice?> TouchDeviceAsync(Guid deviceId, ScanDeviceHeartbeat heartbeat, CancellationToken cancellationToken = default);

    // ── scan events (read + insert only) ──
    Task<ScanEvent?> FindScanAsync(Guid scanId, CancellationToken cancellationToken = default);

    Task<ScanEvent?> FindScanByKeyAsync(Guid userId, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Does the session hold an event of ANOTHER user (pack §8.3 step 4)?</summary>
    Task<bool> SessionHasOtherUserAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Was this serial already scanned (and counted) in the session (pack §8.4 SERIAL_DUPLICATE)?</summary>
    Task<bool> SerialSeenInSessionAsync(Guid sessionId, string serial, CancellationToken cancellationToken = default);

    Task<ScanEventPage> ListScansAsync(ScanEventQuery query, CancellationToken cancellationToken = default);

    Task<ScanEventCounters> CountScansAsync(Guid warehouseId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default);

    // ── overrides and attempts ──
    Task<ScanOverride?> FindOverrideAsync(Guid scanId, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, ScanOverride>> OverridesAsync(IReadOnlyCollection<Guid> scanIds, CancellationToken cancellationToken = default);

    /// <summary>The attempts of one scan event, oldest first.</summary>
    Task<IReadOnlyList<ScanOverrideAttempt>> AttemptsOfScanAsync(Guid scanId, CancellationToken cancellationToken = default);

    /// <summary>The latest attempts made from one device, newest first.</summary>
    Task<IReadOnlyList<ScanOverrideAttempt>> AttemptsOfDeviceAsync(Guid deviceId, int take, CancellationToken cancellationToken = default);

    /// <summary>Per device: when an attempt from it last SET a lock, at or after <paramref name="since"/> (a device without one is absent).</summary>
    Task<IReadOnlyDictionary<Guid, DateTimeOffset>> LastLockSetAsync(IReadOnlyCollection<Guid> deviceIds, DateTimeOffset since,
        CancellationToken cancellationToken = default);

    /// <summary>The attempt trail's single-document insert, outside any transaction (pack §8.5): it stays although the command fails.</summary>
    Task InsertAttemptAsync(ScanOverrideAttempt attempt, CancellationToken cancellationToken = default);

    // ── supervisor PIN ──
    Task<SupervisorPin?> FindPinAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The end of the lock that was set LAST on this supervisor's PIN in this company (pack §8.5, <c>lastLockedUntil</c>): the
    /// <c>LockedUntil</c> of the newest <c>LockSet</c> trail row whose supervisor is <paramref name="supervisorUserId"/>. The trail is
    /// insert-only, so the value outlives the lock and a new PIN. Null when no lock was ever set. A read (<c>Find</c>) only.
    /// </summary>
    Task<DateTimeOffset?> LastPinLockSetAsync(Guid supervisorUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// RESERVES one PIN try BEFORE the PIN is looked at (pack §8.5, r3 F-10; CT FIX-01 O-1): ONE conditional atomic <c>$inc</c> on the
    /// supervisor's record — it matches only while the record is not locked AND the counter is below <paramref name="maxAttempts"/>. The
    /// counter after the write is returned; null = no try is left (locked, or every try is taken by requests in flight). So N concurrent
    /// requests get at most <paramref name="maxAttempts"/> evaluations, whatever each of them read before. Outside any transaction, no
    /// version change.
    /// </summary>
    Task<int?> ReservePinAttemptAsync(Guid userId, int maxAttempts, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the lock when the counter reached the limit (pack §8.5): a conditional atomic write (<c>FailedAttempts &gt;= maxAttempts</c>) that
    /// writes <c>LockedUntil</c> and resets the counter. True = this call set the lock.
    /// </summary>
    Task<bool> LockPinAsync(Guid userId, int maxAttempts, DateTimeOffset lockedUntil, CancellationToken cancellationToken = default);

    // ── setting ──
    Task<BarcodeSettings?> FindSettingsAsync(CancellationToken cancellationToken = default);

    // ── label templates and print jobs (DL-4) ──
    Task<LabelTemplate?> FindLabelTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);

    /// <summary>Is the (normalized) name held by another template of the company — any status?</summary>
    Task<bool> LabelTemplateNameTakenAsync(string nameNormalized, Guid? exceptTemplateId, CancellationToken cancellationToken = default);

    Task<LabelTemplatePage> ListLabelTemplatesAsync(LabelTemplateQuery query, CancellationToken cancellationToken = default);

    Task<LabelPrintJob?> FindLabelPrintJobAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<LabelPrintJobPage> ListLabelPrintJobsAsync(LabelPrintJobQuery query, CancellationToken cancellationToken = default);

    /// <summary>The stored PDF of a job of the company (insert-only); null = none.</summary>
    Task<LabelFile?> FindLabelFileAsync(Guid fileId, CancellationToken cancellationToken = default);

    // ── command idempotency ──
    Task<BarcodeCommandRequest?> FindRequestAsync(Guid actorUserId, string requestOp, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs <paramref name="work"/> in ONE multi-document transaction; the central-audit event is enlisted only when the work changed a record
    /// (<see cref="BarcodeWriteOutcome.Affected"/> &gt; 0). A unique-index refusal surfaces as <see cref="BarcodeDuplicateException"/>.
    /// </summary>
    Task<BarcodeWriteOutcome> InTransactionAsync(Func<IBarcodeWriteSession, CancellationToken, Task<BarcodeWriteOutcome>> work,
        CancellationToken cancellationToken = default);
}

/// <summary>The writes of one MOD-0182 transaction. Scan events, overrides, label print jobs and label files can only be inserted.</summary>
public interface IBarcodeWriteSession
{
    Task InsertDeviceAsync(ScanDevice device, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the device's OWN members (name, warehouse, note, state, block and key / pairing members) with its new version if the stored
    /// version is still <paramref name="expectedVersion"/>; false = 0 records. The heartbeat members are never written here.
    /// </summary>
    Task<bool> UpdateDeviceAsync(ScanDevice device, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>
    /// Consumes a pairing code (pack §8.2): ONE atomic find-and-update whose filter is the code hash, an unexpired code, the installation id and
    /// a device that is not blocked; it writes the new key hash, clears the code and stamps <c>PairedAt</c>. Null = nothing matched (used,
    /// expired, another installation or blocked — the caller tells them apart by a plain read). The version is not raised.
    /// </summary>
    Task<ScanDevice?> ConsumePairingAsync(string pairingCodeHash, string installationId, string newKeyHash, DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task InsertScanEventAsync(ScanEvent scan, CancellationToken cancellationToken = default);

    Task InsertOverrideAsync(ScanOverride scanOverride, CancellationToken cancellationToken = default);

    /// <summary>
    /// A right PIN, inside the override's transaction (CT FIX-01 O-1): clears the supervisor's counter ONLY while the record is still not
    /// locked. False = a lock was set since the try was reserved — the override must not be written.
    /// </summary>
    Task<bool> ClearPinAttemptsIfUnlockedAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>The caller's PIN record: created, or its hash / dates replaced and its counter and lock cleared.</summary>
    Task SavePinAsync(SupervisorPin pin, CancellationToken cancellationToken = default);

    Task InsertSettingsAsync(BarcodeSettings settings, CancellationToken cancellationToken = default);

    Task<bool> UpdateSettingsAsync(BarcodeSettings settings, int expectedVersion, CancellationToken cancellationToken = default);

    Task InsertRequestAsync(BarcodeCommandRequest request, CancellationToken cancellationToken = default);

    // ── labels (DL-4) ──
    Task InsertLabelTemplateAsync(LabelTemplate template, CancellationToken cancellationToken = default);

    /// <summary>Writes the template's own members with its new version if the stored version is still <paramref name="expectedVersion"/>; false = 0 records.</summary>
    Task<bool> UpdateLabelTemplateAsync(LabelTemplate template, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>
    /// The default handover (pack §4.6, AC-47): every OTHER template of the kind that is the default stops being it (its version is raised), in the
    /// caller's transaction — so that the template made default next is the only one. Returns how many templates changed.
    /// </summary>
    Task<int> ClearLabelDefaultAsync(LabelType type, Guid exceptTemplateId, DateTimeOffset at, Guid by, CancellationToken cancellationToken = default);

    Task InsertLabelPrintJobAsync(LabelPrintJob job, CancellationToken cancellationToken = default);

    Task InsertLabelFileAsync(LabelFile file, CancellationToken cancellationToken = default);
}
