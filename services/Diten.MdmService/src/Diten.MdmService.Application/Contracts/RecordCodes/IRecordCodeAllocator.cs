namespace Diten.MdmService.Application.Contracts.RecordCodes;

/// <summary>
/// RCS-001 — MdmService's ONE port to the shared record-code service (RECORD-CODE-ALLOCATE,
/// <c>POST /api/internal/record-codes/allocate</c> on Platform). Opened by MOD-0049-FU01 DL-1 with the single signature
/// MOD-0289 fixed (decision D95/1): <c>AllocateAsync(prefixScope, legalEntityId, recordType, idempotencyKey)</c>.
/// MOD-0289 (BNK / BAC) and MOD-0217 (AGR) consume this port; there is no second port, no local counter, no fallback
/// code and no use of the product family's CodeReservation for these types.
///
/// <para>The consumer rule (D59/1): anything but a successful result means the create fails — no record without a
/// code, no code made up locally. The result carries the service's status and reason code so each consumer maps them
/// to its own answer (e.g. 403 RECORD_CODE_PERMISSION_MISSING → the create's 403).</para>
/// </summary>
public interface IRecordCodeAllocator
{
    /// <param name="prefixScope">Whose prefix the code carries.</param>
    /// <param name="legalEntityId">Required for <see cref="RecordCodePrefixScope.LegalEntity"/>; null otherwise.</param>
    /// <param name="recordType">The three-letter type (<c>^[A-Z]{3}$</c>), e.g. <c>BPT</c>.</param>
    /// <param name="idempotencyKey">1–200 printable ASCII characters; the same key always returns the same code.</param>
    Task<RecordCodeAllocation> AllocateAsync(
        RecordCodePrefixScope prefixScope,
        Guid? legalEntityId,
        string recordType,
        string idempotencyKey,
        CancellationToken cancellationToken = default);
}

/// <summary>RECORD-CODE-ALLOCATE §6. Sent by NAME.</summary>
public enum RecordCodePrefixScope
{
    LegalEntity,
    Group,
    Platform
}

/// <summary>
/// The service's answer. <see cref="Code"/> is set only when <see cref="IsSuccessful"/>; otherwise
/// <see cref="StatusCode"/> is the service's HTTP status (0 when it could not be reached, timed out, or the port is not
/// configured) and <see cref="ReasonCode"/> its <c>reason_code</c> when it sent one.
/// </summary>
public sealed record RecordCodeAllocation(bool IsSuccessful, string? Code, int StatusCode, string? ReasonCode)
{
    public const string PermissionMissing = "RECORD_CODE_PERMISSION_MISSING";
    public const string LegalEntityReadPermissionMissing = "LEGAL_ENTITY_READ_PERMISSION_MISSING";
    public const string LegalEntityNotFound = "LEGAL_ENTITY_NOT_FOUND";

    public static RecordCodeAllocation Allocated(string code) => new(true, code, 200, null);

    public static RecordCodeAllocation Refused(int statusCode, string? reasonCode) => new(false, null, statusCode, reasonCode);

    /// <summary>Not reached, timed out, not configured, or an answer that could not be read.</summary>
    public static RecordCodeAllocation Unreachable { get; } = new(false, null, 0, null);
}
