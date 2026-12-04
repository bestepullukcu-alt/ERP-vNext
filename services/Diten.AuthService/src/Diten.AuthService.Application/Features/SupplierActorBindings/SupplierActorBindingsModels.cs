using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Features.SupplierActorBindings;

/// <summary>
/// MOD-0360-FU01 — the stable refusal codes of the supplier binding endpoints (pack §13, §14). Language-independent;
/// the message beside a code is technical English (v1 has no screen).
/// </summary>
public static class SupplierBindingErrorCodes
{
    public const string NotFound = "SUPPLIER_BINDING_NOT_FOUND";
    public const string Exists = "SUPPLIER_BINDING_EXISTS";
    public const string EmailIsTenantAccount = "SUPPLIER_BINDING_EMAIL_IS_TENANT_ACCOUNT";
    public const string NotEligible = "SUPPLIER_NOT_ELIGIBLE";
    public const string SupplierUnknown = "SUPPLIER_BINDING_SUPPLIER_UNKNOWN";
    public const string EligibilityForbidden = "SUPPLIER_BINDING_ELIGIBILITY_FORBIDDEN";
    public const string EligibilityUnavailable = "SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE";
    public const string RevisionConflict = "SUPPLIER_BINDING_REVISION_CONFLICT";
    public const string CodeUnchanged = "SUPPLIER_BINDING_CODE_UNCHANGED";
    public const string AuditUnavailable = "SUPPLIER_BINDING_AUDIT_UNAVAILABLE";
    public const string AccountNameRequired = "SUPPLIER_BINDING_ACCOUNT_NAME_REQUIRED";
    public const string ActorNotTenantUser = "SUPPLIER_BINDING_ACTOR_FORBIDDEN";

    /// <summary>A concurrent write of the same binding kept this one from committing; nothing was written.</summary>
    public const string ConcurrentWrite = "SUPPLIER_BINDING_CONCURRENT_WRITE";

    /// <summary>The commit's result is unknown and the outcome audit row is not readable: not confirmed, not repeated.</summary>
    public const string CommitUnconfirmed = "SUPPLIER_BINDING_COMMIT_UNCONFIRMED";

    /// <summary>The history was read but the read could not be recorded in the central audit log (meta-audit).</summary>
    public const string HistoryAuditUnavailable = "SUPPLIER_BINDING_HISTORY_AUDIT_UNAVAILABLE";

    /// <summary>AC-26 — a tenant role cannot be assigned to a supplier account.</summary>
    public const string SupplierAccountRoleForbidden = "SUPPLIER_ACCOUNT_ROLE_FORBIDDEN";

    public const string ReasonParameter = "reason";

    public static Response<T> Refuse<T>(string code, string message, int statusCode) =>
        Response<T>.Fail(message, [new ResponseError(code)], statusCode);

    public static Response<T> NotFoundRefusal<T>() => Refuse<T>(NotFound, "Supplier binding not found.", 404);
}

/// <summary>
/// MOD-0360-FU01 (owner decision F-5) — when may a person be bound to a supplier. All three must hold; a null is "not
/// eligible". The first condition that fails names the reason. <c>eligibleForTransactions</c> does not account for
/// onboarding approval or <c>purchasingEnabled</c> (contract 1.3.0), so both are checked here as well.
/// </summary>
public static class SupplierBindingEligibilityRule
{
    public const string NotActive = "NOT_ACTIVE";
    public const string OnboardingNotApproved = "ONBOARDING_NOT_APPROVED";
    public const string PurchasingDisabled = "PURCHASING_DISABLED";
    public const string ApprovedOnboardingStatus = "Approved";

    /// <returns>Null when the supplier may be bound; otherwise the reason of the first failing condition.</returns>
    public static string? FirstFailingReason(SupplierEligibilityFacts facts)
    {
        if (!facts.EligibleForTransactions) return NotActive;
        if (!string.Equals(facts.OnboardingStatus, ApprovedOnboardingStatus, StringComparison.Ordinal)) return OnboardingNotApproved;
        if (facts.PurchasingEnabled != true) return PurchasingDisabled;
        return null;
    }

    /// <summary>
    /// Maps a reading that is not a usable "eligible" answer to its refusal (pack §13). Null = the supplier may be bound.
    /// </summary>
    public static Response<T>? Refusal<T>(SupplierEligibilityReading reading)
    {
        switch (reading.Outcome)
        {
            case SupplierEligibilityOutcome.Found when reading.Facts is not null:
                var reason = FirstFailingReason(reading.Facts);
                return reason is null
                    ? null
                    : Response<T>.Fail(
                        "The supplier is not eligible for a portal binding.",
                        [new ResponseError(SupplierBindingErrorCodes.NotEligible,
                            new Dictionary<string, string> { [SupplierBindingErrorCodes.ReasonParameter] = reason })],
                        422);
            case SupplierEligibilityOutcome.UnknownSupplier:
                return SupplierBindingErrorCodes.Refuse<T>(SupplierBindingErrorCodes.SupplierUnknown,
                    "The supplier is unknown in this legal entity.", 422);
            case SupplierEligibilityOutcome.Forbidden:
                return SupplierBindingErrorCodes.Refuse<T>(SupplierBindingErrorCodes.EligibilityForbidden,
                    "The caller may not read the supplier's eligibility.", 403);
            default:
                return SupplierBindingErrorCodes.Refuse<T>(SupplierBindingErrorCodes.EligibilityUnavailable,
                    "The supplier's eligibility could not be read.", 503);
        }
    }
}

/// <summary>MOD-0360-FU01 §21 — the event names of the supplier access history (DL-1 part).</summary>
public static class SupplierAccessAuditEvents
{
    public const string BindingCreated = "auth.supplier-binding.created";
    public const string AccountCreated = "auth.supplier-account.created";
    public const string BindingRevoked = "auth.supplier-binding.revoked";
    public const string BindingCodeCorrected = "auth.supplier-binding.code-corrected";

    public const string BindingEntityType = "SupplierActorBinding";
    public const string AccountEntityType = "User";

    public const string PhaseAttempt = "attempt";
    public const string PhaseOutcome = "outcome";
    public const string PhaseRefusal = "refusal";

    /// <summary>The request type of the meta-audit row a history read leaves in the central audit log.</summary>
    public const string HistoryReadRequestType = "auth.supplier-binding.history-read";
}

public sealed record SupplierActorBindingDto(
    Guid Id,
    Guid LegalEntityId,
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string SupplierCode,
    Guid? SupplierMasterId,
    string Status,
    int Revision,
    DateTime BoundAt,
    Guid BoundBy,
    DateTime? RevokedAt,
    Guid? RevokedBy,
    string? RevokeReason)
{
    public static SupplierActorBindingDto From(SupplierActorBinding binding, User? account) => new(
        binding.Id,
        binding.LegalEntityId,
        binding.UserId,
        account?.Email ?? string.Empty,
        account?.FirstName ?? string.Empty,
        account?.LastName ?? string.Empty,
        binding.SupplierCode,
        binding.SupplierMasterId,
        binding.Status.ToString(),
        binding.Revision,
        binding.BoundAt,
        binding.BoundBy,
        binding.RevokedAt,
        binding.RevokedBy,
        binding.RevokeReason);
}

/// <param name="AccountCreated">True when this command opened the supplier account.</param>
/// <param name="InvitationSent">True when the invitation mail of a newly opened account left. The link itself is never
/// part of any answer.</param>
public sealed record CreateSupplierActorBindingResult(SupplierActorBindingDto Binding, bool AccountCreated, bool InvitationSent);

public sealed record SupplierActorBindingListResult(
    IReadOnlyList<SupplierActorBindingDto> Items,
    long Total,
    int Page,
    int PageSize);

/// <summary>
/// One attempt and how it ended. <see cref="Outcome"/> is <c>Succeeded</c>, <c>Refused</c>, or <c>Unresolved</c> — an
/// attempt whose outcome row was never written (the write failed or was rolled back).
/// </summary>
public sealed record SupplierActorBindingHistoryEntryDto(
    Guid AttemptId,
    string EventName,
    Guid ActorUserId,
    DateTimeOffset AttemptedAt,
    string Outcome,
    DateTimeOffset? CompletedAt,
    IReadOnlyDictionary<string, object?> Attempt,
    IReadOnlyList<SupplierActorBindingHistoryRowDto> Results);

public sealed record SupplierActorBindingHistoryRowDto(
    Guid AuditId,
    string EventName,
    string Phase,
    string EntityType,
    Guid EntityId,
    DateTimeOffset OccurredAt,
    IReadOnlyDictionary<string, object?> Details);

public static class SupplierBindingHistoryOutcomes
{
    public const string Succeeded = "Succeeded";
    public const string Refused = "Refused";
    public const string Unresolved = "Unresolved";
}

/// <param name="CurrentCode">The canonical code MOD-0140 answers today; null when it no longer knows the supplier.</param>
public sealed record SupplierActorBindingDriftDto(
    Guid BindingId,
    Guid LegalEntityId,
    Guid UserId,
    string StoredCode,
    string? CurrentCode,
    int Revision);
