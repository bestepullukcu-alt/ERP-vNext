using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.CommandHandlers;

/// <summary>
/// MOD-0360-FU01 DL-1 — binds a person to a supplier (pack §12, §13, §21).
///
/// <para>Order, and why: (1) the local refusals that need no outside call (the e-mail is a tenant account; the active
/// binding exists); (2) the eligibility read — nothing is written unless MOD-0140 answered 200 and all three conditions
/// hold (closed on every other answer); (3) the ATTEMPT audit row — if it cannot be written the command stops with 503
/// and no account, no binding exists (K2); (4) ONE transaction: the account (when new), the binding and the outcome
/// audit rows; (5) the invitation mail, after the commit.</para>
///
/// <para>SQ-13: a supplier account takes NO seat of the tenant's user quota — this handler never asks
/// <c>IUserQuotaClient</c>. The invitation is today's tenant invitation (<see cref="ITenantUserInvitationEmailService"/>,
/// 7 days) and the password is set on today's anonymous set-password page. The link and its token are never logged,
/// never audited and never part of the answer.</para>
/// </summary>
public sealed class CreateSupplierActorBindingHandler
    : IRequestHandler<CreateSupplierActorBindingCommand, Response<CreateSupplierActorBindingResult>>
{
    // The same lifetime as a tenant user invitation (CreateUserCommandHandler).
    private static readonly TimeSpan InvitationTokenLifetime = TimeSpan.FromDays(7);

    private const int MaxWriteAttempts = 4;

    private readonly ISupplierActorBindingRepository _bindings;
    private readonly ISupplierEligibilityClient _eligibility;
    private readonly ISupplierAccessAuditWriter _audit;
    private readonly ISupplierAccessAuditReader _auditReader;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly ITenantUserInvitationEmailService _invitationEmailService;
    private readonly ILogger<CreateSupplierActorBindingHandler> _logger;

    public CreateSupplierActorBindingHandler(
        ISupplierActorBindingRepository bindings,
        ISupplierEligibilityClient eligibility,
        ISupplierAccessAuditWriter audit,
        ISupplierAccessAuditReader auditReader,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        ITenantUserInvitationEmailService invitationEmailService,
        ILogger<CreateSupplierActorBindingHandler> logger)
    {
        _bindings = bindings;
        _eligibility = eligibility;
        _audit = audit;
        _auditReader = auditReader;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _invitationEmailService = invitationEmailService;
        _logger = logger;
    }

    public async Task<Response<CreateSupplierActorBindingResult>> Handle(CreateSupplierActorBindingCommand request, CancellationToken ct)
    {
        var tenantId = request.TenantId;
        var email = request.Email.Trim().ToLowerInvariant();
        var requestedCode = request.SupplierCode.Trim();

        // (1) Local refusals — no outside call, nothing written.
        var account = await _bindings.FindAccountByEmailAsync(tenantId, email, ct);
        var localRefusal = await LocalRefusalAsync(tenantId, request.LegalEntityId, account, ct);
        if (localRefusal is not null) return localRefusal;

        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();
        if (account is null && (firstName.Length == 0 || lastName.Length == 0))
        {
            return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                SupplierBindingErrorCodes.AccountNameRequired,
                "FirstName and LastName are required to open the supplier account.", 400);
        }

        // (2) Eligibility — closed on everything but a complete 200 whose three conditions hold.
        var reading = await _eligibility.GetAsync(request.LegalEntityId, requestedCode, ct);
        var eligibilityRefusal = SupplierBindingEligibilityRule.Refusal<CreateSupplierActorBindingResult>(reading);
        if (eligibilityRefusal is not null) return eligibilityRefusal;
        var facts = reading.Facts!;

        // (3) The attempt row, BEFORE any business write. No row, no write (K2).
        var bindingId = Guid.NewGuid();
        var attemptId = Guid.NewGuid();
        var attempt = new SupplierAccessAuditEntry(
            attemptId, attemptId, SupplierAccessAuditEvents.BindingCreated, tenantId, request.ActorUserId,
            SupplierAccessAuditEvents.BindingEntityType, bindingId, bindingId,
            new Dictionary<string, object?>
            {
                ["legalEntityId"] = request.LegalEntityId,
                ["requestedSupplierCode"] = requestedCode,
                ["supplierCode"] = facts.SupplierId,
                ["opensAccount"] = account is null
            });
        try
        {
            await _audit.WriteAttemptOnceAsync(attempt, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            _logger.LogError(exception,
                "Supplier binding create stopped: the attempt audit row could not be written. TenantId={TenantId} AttemptId={AttemptId}",
                tenantId, attemptId);
            return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
        }

        // (4) One transaction: account (when new) + binding + outcome rows.
        var now = DateTime.UtcNow;
        string? setupToken = null;
        User? newAccount = null;
        if (account is null)
        {
            (newAccount, setupToken) = await NewSupplierAccountAsync(email, firstName, lastName, tenantId, ct);
        }

        var bindingOutcomeId = Guid.NewGuid();
        for (var attemptNumber = 1; ; attemptNumber++)
        {
            var userId = account?.Id ?? newAccount!.Id;
            // The stored code is the eligibility answer's canonical code — never the code the administrator typed (M2).
            var binding = new SupplierActorBinding(
                bindingId, tenantId, request.LegalEntityId, userId, facts.SupplierId, facts.SupplierMasterId, request.ActorUserId, now);

            var outcomes = new List<SupplierAccessAuditEntry>
            {
                new(bindingOutcomeId, attemptId, SupplierAccessAuditEvents.BindingCreated, tenantId, request.ActorUserId,
                    SupplierAccessAuditEvents.BindingEntityType, bindingId, bindingId,
                    new Dictionary<string, object?>
                    {
                        ["legalEntityId"] = binding.LegalEntityId,
                        ["userId"] = binding.UserId,
                        ["supplierCode"] = binding.SupplierCode,
                        ["supplierMasterId"] = binding.SupplierMasterId,
                        ["status"] = binding.Status.ToString(),
                        ["revision"] = binding.Revision,
                        ["requestedSupplierCode"] = requestedCode
                    })
            };
            if (newAccount is not null)
            {
                outcomes.Add(new SupplierAccessAuditEntry(
                    Guid.NewGuid(), attemptId, SupplierAccessAuditEvents.AccountCreated, tenantId, request.ActorUserId,
                    SupplierAccessAuditEvents.AccountEntityType, newAccount.Id, bindingId,
                    new Dictionary<string, object?>
                    {
                        ["userId"] = newAccount.Id,
                        ["email"] = newAccount.Email,
                        ["accountKind"] = newAccount.AccountKind.ToString()
                    }));
            }

            SupplierBindingWriteOutcome written;
            try
            {
                written = await _bindings.CreateAsync(binding, newAccount, outcomes, ct);
            }
            catch (SupplierAccessAuditUnavailableException exception)
            {
                // The outcome row could not be written: the transaction did not commit, nothing exists (K2).
                _logger.LogError(exception,
                    "Supplier binding create rolled back: the outcome audit row could not be written. TenantId={TenantId} AttemptId={AttemptId}",
                    tenantId, attemptId);
                return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                    SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
            }

            switch (written)
            {
                case SupplierBindingWriteOutcome.Written:
                    return await CompletedAsync(binding, account ?? newAccount!, newAccount is not null, setupToken, ct);

                case SupplierBindingWriteOutcome.CommitUnknown:
                    // Never a second write: the outcome row either is there (the transaction committed) or is not.
                    if (await OutcomeIsRecordedAsync(tenantId, bindingOutcomeId, ct))
                    {
                        return await CompletedAsync(binding, account ?? newAccount!, newAccount is not null, setupToken, ct);
                    }

                    return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                        SupplierBindingErrorCodes.CommitUnconfirmed,
                        "The write could not be confirmed. Read the binding list before trying again.", 503);

                case SupplierBindingWriteOutcome.DuplicateActiveBinding:
                    return await RefusedAsync(attempt, SupplierBindingErrorCodes.Exists,
                        "An active binding already exists for this person in this legal entity.", 409, ct);

                case SupplierBindingWriteOutcome.EmailTaken:
                {
                    // The address was taken between the probe and the insert (the users e-mail index is the last word).
                    var taken = await _bindings.FindAccountByEmailAsync(tenantId, email, ct);
                    return taken is { IsSupplierAccount: true }
                        ? await RefusedAsync(attempt, SupplierBindingErrorCodes.Exists,
                            "The supplier account was opened by a concurrent request; read the binding list and try again.", 409, ct)
                        : await RefusedAsync(attempt, SupplierBindingErrorCodes.EmailIsTenantAccount,
                            "The e-mail belongs to an account of this tenant that is not a supplier account.", 409, ct);
                }

                default:
                {
                    // A concurrent transaction touched the same keys and this one was aborted before commit: nothing was
                    // written. Look again — what the other one committed decides.
                    account = await _bindings.FindAccountByEmailAsync(tenantId, email, ct);
                    if (account is { IsSupplierAccount: false })
                    {
                        return await RefusedAsync(attempt, SupplierBindingErrorCodes.EmailIsTenantAccount,
                            "The e-mail belongs to an account of this tenant that is not a supplier account.", 409, ct);
                    }

                    if (account is not null)
                    {
                        newAccount = null;
                        setupToken = null;
                        if (await _bindings.GetActiveAsync(tenantId, request.LegalEntityId, account.Id, ct) is not null)
                        {
                            return await RefusedAsync(attempt, SupplierBindingErrorCodes.Exists,
                                "An active binding already exists for this person in this legal entity.", 409, ct);
                        }
                    }

                    if (attemptNumber >= MaxWriteAttempts)
                    {
                        return await RefusedAsync(attempt, SupplierBindingErrorCodes.ConcurrentWrite,
                            "A concurrent change kept the binding from being written; nothing was changed.", 409, ct);
                    }

                    await Task.Delay(TimeSpan.FromMilliseconds(40 * attemptNumber), ct);
                    break;
                }
            }
        }
    }

    private async Task<Response<CreateSupplierActorBindingResult>?> LocalRefusalAsync(
        Guid tenantId, Guid legalEntityId, User? account, CancellationToken ct)
    {
        if (account is null) return null;

        // AC-6 — an address that is a tenant (or platform) account of this tenant is never bound.
        if (!account.IsSupplierAccount)
        {
            return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                SupplierBindingErrorCodes.EmailIsTenantAccount,
                "The e-mail belongs to an account of this tenant that is not a supplier account.", 409);
        }

        if (await _bindings.GetActiveAsync(tenantId, legalEntityId, account.Id, ct) is not null)
        {
            return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(
                SupplierBindingErrorCodes.Exists,
                "An active binding already exists for this person in this legal entity.", 409);
        }

        return null;
    }

    // The supplier account: an invited account (placeholder hash, inactive until the set-password link is redeemed),
    // classified Supplier at birth (SQ-1). No quota seat (SQ-13).
    private async Task<(User Account, string SetupToken)> NewSupplierAccountAsync(
        string email, string firstName, string lastName, Guid tenantId, CancellationToken ct)
    {
        var placeholderHash = await _passwordHasher.HashAsync(_tokenService.GenerateRefreshToken(), ct);
        var user = new User(email, placeholderHash, firstName, lastName, tenantId);
        var setupToken = _tokenService.GenerateRefreshToken();
        user.SetPasswordResetToken(_refreshTokenHasher.Hash(setupToken), DateTime.UtcNow.Add(InvitationTokenLifetime));
        user.Deactivate();
        user.RequirePasswordChange(null);
        user.SetAccountKind(AccountKind.Supplier);
        return (user, setupToken);
    }

    private async Task<Response<CreateSupplierActorBindingResult>> CompletedAsync(
        SupplierActorBinding binding, User account, bool accountCreated, string? setupToken, CancellationToken ct)
    {
        var invitationSent = false;
        if (accountCreated && setupToken is not null)
        {
            try
            {
                await _invitationEmailService.SendTenantUserInvitationAsync(account.Email, setupToken, ct);
                invitationSent = true;
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
            {
                // The binding and the account are committed; the mail is not part of that transaction. The administrator
                // sees invitationSent = false and re-invites. No address, no link, no token in the log.
                _logger.LogWarning(
                    "Supplier account invitation could not be sent ({ExceptionType}). TenantId={TenantId} UserId={UserId} BindingId={BindingId}",
                    exception.GetType().Name, binding.TenantId, account.Id, binding.Id);
            }
        }

        _logger.LogInformation(
            "Supplier binding created. TenantId={TenantId} BindingId={BindingId} UserId={UserId} AccountCreated={AccountCreated} InvitationSent={InvitationSent}",
            binding.TenantId, binding.Id, binding.UserId, accountCreated, invitationSent);

        return Response<CreateSupplierActorBindingResult>.Success(
            new CreateSupplierActorBindingResult(SupplierActorBindingDto.From(binding, account), accountCreated, invitationSent), 201);
    }

    private async Task<bool> OutcomeIsRecordedAsync(Guid tenantId, Guid outcomeAuditId, CancellationToken ct)
    {
        try
        {
            return await _auditReader.OutcomeRecordedAsync(tenantId, outcomeAuditId, ct);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _logger.LogError(exception, "Supplier binding create: the outcome audit row could not be read. TenantId={TenantId}", tenantId);
            return false;
        }
    }

    // The attempt changed nothing: say so in the history (best effort — the attempt row already stands, and reads as
    // Unresolved if this row cannot be written).
    private async Task<Response<CreateSupplierActorBindingResult>> RefusedAsync(
        SupplierAccessAuditEntry attempt, string code, string message, int statusCode, CancellationToken ct)
    {
        try
        {
            await _audit.WriteRefusalAsync(attempt with
            {
                AuditId = Guid.NewGuid(),
                Details = new Dictionary<string, object?> { ["code"] = code }
            }, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            _logger.LogWarning(exception, "Supplier binding create: the refusal row could not be written. AttemptId={AttemptId}", attempt.AttemptId);
        }

        return SupplierBindingErrorCodes.Refuse<CreateSupplierActorBindingResult>(code, message, statusCode);
    }
}
