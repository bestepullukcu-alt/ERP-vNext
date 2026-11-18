using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the in-process defence and the permission verdict of the İKİSİ DE engine. The rule is the DL-2
/// port's (<c>InProcessRecordCodeAllocator</c>, §8.14) on purpose and this file does not reach for it: DL-3 production code
/// stands on DL-1 alone (§2.5); one table proves both give the same verdict (AC-73), and FU-RCS-21 folds them into one.
/// </summary>
public static class RecordCodeInProcessGuard
{
    /// <summary>The audit source service of every in-process assignment — already in the door's closed set.</summary>
    public const string CallerService = "Diten.Platform";

    private const string TenantUserActorType = "tenant_user";

    /// <summary>
    /// The tenant the code belongs to must be the token's tenant, and the actor a tenant user with a subject; otherwise
    /// <c>null</c> — the port answers 403 <c>RECORD_CODE_FORBIDDEN</c> without sending anything (no refusal row: there is no
    /// verified tenant + person pair to file it under).
    /// </summary>
    public static Guid? Defend(ITenantContext tenantContext, ITenantAuthorizationContext authorization)
    {
        ArgumentNullException.ThrowIfNull(tenantContext);
        ArgumentNullException.ThrowIfNull(authorization);
        var tenantId = tenantContext.IsResolved ? tenantContext.TenantId : Guid.Empty;
        if (tenantId == Guid.Empty
            || tenantContext.IsPlatformContext
            || tenantId != authorization.TenantId
            || authorization.UserId == Guid.Empty
            || !string.Equals(authorization.ActorType, TenantUserActorType, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return tenantId;
    }

    /// <summary>
    /// Step 4's verdict: the catalogue key, asked of the evaluator the controllers' <c>[HasPermission]</c> uses. A blank key is
    /// CLOSED — <see cref="IActorPermissionContext.Has"/> answers true for it, and an in-process type must not become an open door.
    /// </summary>
    public static bool HoldsRequiredPermission(string? key, IActorPermissionContext permissions)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        return !string.IsNullOrWhiteSpace(key) && permissions.Has(key);
    }

    private const string PlatformAdminActorType = "platform_admin";

    /// <summary>
    /// DL-4 §8.18 item 2 — the Platform arm's defence: the request runs in the platform context (the middleware sets it for
    /// <c>/api/platform/*</c>) and the actor is a platform administrator with a subject. Otherwise the port answers 403
    /// <c>RECORD_CODE_FORBIDDEN</c> without sending anything (no refusal row). The tenant defence above is unchanged.
    /// </summary>
    public static bool DefendPlatform(ITenantContext tenantContext, ITenantAuthorizationContext authorization)
    {
        ArgumentNullException.ThrowIfNull(tenantContext);
        ArgumentNullException.ThrowIfNull(authorization);
        return tenantContext.IsPlatformContext
               && authorization.UserId != Guid.Empty
               && IsPlatformAdministrator(authorization);
    }

    /// <summary>Whether the actor is a platform administrator — the port's choice of arm (the tenant arm serves everyone else).</summary>
    public static bool IsPlatformAdministrator(ITenantAuthorizationContext authorization)
    {
        ArgumentNullException.ThrowIfNull(authorization);
        return string.Equals(authorization.ActorType, PlatformAdminActorType, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// DL-4 — step 4's verdict on the Platform arm: the binding's key, asked of the same evaluator. A blank key is CLOSED here
    /// too. (A platform actor passes every key — the protection is <see cref="DefendPlatform"/>, pack §14.)
    /// </summary>
    public static bool HoldsPlatformPermission(RecordCodePlatformBinding? binding, IActorPermissionContext permissions) =>
        HoldsRequiredPermission(binding?.RequiredPermission, permissions);

    /// <summary>The types this caller may ask for: the one requested, when the catalogue names <see cref="CallerService"/> for it.</summary>
    public static IReadOnlySet<string> AllowedRecordTypes(string? recordType, out RecordCodeTypeDefinition? definition)
    {
        definition = recordType is not null && RecordCodeTypeCatalog.TryGet(recordType, out var found) ? found : null;
        return definition is not null && string.Equals(definition.AllowedCaller, CallerService, StringComparison.Ordinal)
            ? new HashSet<string>(StringComparer.Ordinal) { definition.RecordType }
            : new HashSet<string>(StringComparer.Ordinal);
    }
}

/// <summary>One refusal of the İKİSİ DE engine: what it answers, how its row is filed (§21.2), at which step (§8.17).</summary>
internal sealed record RecordCodeAssignmentVerdict(int StatusCode, string ReasonCode, AuditOutcome Outcome, int Step, Guid? RecordTenantId = null);

/// <summary>What a refusal row of one request names (Table H).</summary>
internal sealed record RecordCodeAssignmentRequestInfo(
    Guid TenantId,
    string CallerService,
    string RequestType,
    AuditOperation Operation,
    string RecordType,
    Guid RecordId,
    string CorrelationId);

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the steps every engine request shares (1 tenant Active, 2 catalogue, 3 caller, 4 permission,
/// 5 class İKİSİ DE) and the one refusal path: the answer in the envelope and, for the three write commands, Table H in its
/// own short transaction (best effort — a row that cannot be written is logged and never changes the answer, K-10).
/// </summary>
internal static class RecordCodeAssignmentSteps
{
    public const string BothClass = "İKİSİ DE";

    /// <param name="hasRequiredPermission"><c>null</c> = the request has no step 4 (the lock).</param>
    public static async Task<(RecordCodeTypeDefinition? Definition, RecordCodeAssignmentVerdict? Refusal)> CommonAsync(
        ITenantRegistryRepository tenants,
        Guid tenantId,
        string? recordType,
        IReadOnlySet<string> allowedRecordTypes,
        bool? hasRequiredPermission,
        CancellationToken cancellationToken)
    {
        // Step 1 — the tenant is Active (DL-1 step 4's rule; an absent or deleted tenant reads as null).
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null || tenant.Status != TenantStatus.Active)
        {
            return (null, new RecordCodeAssignmentVerdict(403, RecordCodeReasonCodes.TenantNotActive, AuditOutcome.Denied, 1,
                tenant is null ? AuditTenantIds.PlatformSystemTenantId : tenantId));
        }

        // Step 2 — the catalogue.
        if (recordType is null || !RecordCodeTypeCatalog.TryGet(recordType, out var definition))
        {
            return (null, new RecordCodeAssignmentVerdict(422, RecordCodeReasonCodes.RecordTypeUnknown, AuditOutcome.Failed, 2));
        }

        // Step 3 — the type is one this caller may ask for.
        if (!allowedRecordTypes.Contains(recordType))
        {
            return (definition, new RecordCodeAssignmentVerdict(403, RecordCodeReasonCodes.Forbidden, AuditOutcome.Denied, 3));
        }

        // Step 4 — the user holds the type's key (not for the lock).
        if (hasRequiredPermission == false)
        {
            return (definition, new RecordCodeAssignmentVerdict(403, RecordCodeReasonCodes.PermissionMissing, AuditOutcome.Denied, 4));
        }

        // Step 5 — only an İKİSİ DE type is claimed, changed or locked here; an OTOMATİK code never is (RCS-001 §6).
        if (!string.Equals(definition.Class, BothClass, StringComparison.Ordinal))
        {
            return (definition, new RecordCodeAssignmentVerdict(409, RecordCodeReasonCodes.Immutable, AuditOutcome.Failed, 5));
        }

        return (definition, null);
    }

    public static async Task<Response<T>> RefuseAsync<T>(
        ITransactionalAuditRefusalWriter? refusalWriter,
        IPlatformTransactionExecutor transactions,
        ILogger logger,
        RecordCodeAssignmentRequestInfo request,
        RecordCodeAssignmentVerdict verdict,
        string? attemptedCode,
        CancellationToken cancellationToken)
    {
        logger.LogWarning(
            "Record-code {RequestType} refused: {ReasonCode} at step {Step}; tenant {TenantId}, correlation {CorrelationId}.",
            request.RequestType, verdict.ReasonCode, verdict.Step, request.TenantId, request.CorrelationId);
        if (refusalWriter is not null)
        {
            try
            {
                var written = await RecordCodeAuditIntent.EnqueueAssignmentRefusalAsync(
                    refusalWriter,
                    transactions,
                    new RecordCodeAssignmentRefusal(
                        verdict.RecordTenantId ?? request.TenantId,
                        request.TenantId,
                        request.CallerService,
                        verdict.Outcome,
                        request.RequestType,
                        request.Operation,
                        verdict.ReasonCode,
                        verdict.Step,
                        verdict.Step > 2 ? request.RecordType : null,
                        request.RecordId == Guid.Empty ? null : request.RecordId,
                        verdict.Step > 11 ? attemptedCode : null,
                        request.CorrelationId),
                    cancellationToken);
                if (!written)
                {
                    logger.LogWarning("Record-code refusal record ({ReasonCode}) was not inserted.", verdict.ReasonCode);
                }
            }
            catch (Exception exception) when (exception is TransactionOwnedAuditRefusedException or PlatformTransactionUnavailableException)
            {
                logger.LogWarning(exception, "Record-code refusal record ({ReasonCode}) could not be written; the answer stands.", verdict.ReasonCode);
            }
        }

        return Response<T>.Fail(Describe(verdict.ReasonCode), verdict.StatusCode, verdict.ReasonCode, request.CorrelationId);
    }

    public static string Describe(string reasonCode) => $"The record code was not assigned: {reasonCode}.";
}
