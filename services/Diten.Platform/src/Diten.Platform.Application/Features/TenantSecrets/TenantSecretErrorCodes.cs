namespace Diten.Platform.Application.Features.TenantSecrets;

/// <summary>MOD-0012-FU01 §8.7 — the reason codes of the internal tenant-secret endpoints. Technical, never shown to a user.</summary>
public static class TenantSecretErrorCodes
{
    public const string ValidationFailed = "SECRET_VALIDATION_FAILED";
    public const string ConsumerNotAllowed = "SECRET_CONSUMER_NOT_ALLOWED";
    public const string DelegatedPermissionMissing = "SECRET_DELEGATED_PERMISSION_MISSING";
    public const string DelegatedTenantMismatch = "SECRET_DELEGATED_TENANT_MISMATCH";
    public const string NotFound = "SECRET_NOT_FOUND";
    public const string AlreadyExists = "SECRET_ALREADY_EXISTS";
    public const string VersionConflict = "SECRET_VERSION_CONFLICT";
    public const string Revoked = "SECRET_REVOKED";
    public const string Expired = "SECRET_EXPIRED";
    public const string IdempotencyKeyReused = "IDEMPOTENCY_KEY_REUSED";
    public const string NameNotAllowed = "SECRET_NAME_NOT_ALLOWED";
    public const string LegalEntityRequired = "SECRET_LEGAL_ENTITY_REQUIRED";
    public const string LegalEntityForbidden = "SECRET_LEGAL_ENTITY_FORBIDDEN";
    public const string GraceNotAllowed = "SECRET_GRACE_NOT_ALLOWED";
    public const string IntegrityFailed = "SECRET_INTEGRITY_FAILED";
    public const string KeyUnavailable = "SECRET_KEY_UNAVAILABLE";
    public const string AuditUnavailable = "SECRET_AUDIT_UNAVAILABLE";

    /// <summary>The ONE message of a 404, so a foreign tenant's / module's row answers byte-equal to a row that does not exist.</summary>
    public const string NotFoundMessage = "The tenant secret was not found.";
}
