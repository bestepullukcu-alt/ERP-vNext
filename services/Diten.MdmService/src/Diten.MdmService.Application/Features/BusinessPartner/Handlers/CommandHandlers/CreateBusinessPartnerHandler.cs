using System.Text.RegularExpressions;
using Diten.MdmService.Application.Contracts.RecordCodes;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.CommandHandlers;

public sealed class CreateBusinessPartnerHandler : IRequestHandler<Commands.CreateBusinessPartnerCommand, Response<Guid>>
{
    /// <summary>RCS-001: a group-prefixed BPT code (AC-3). Anything else is not a code this service may store.</summary>
    public static readonly Regex CodeShape = new(@"^[A-Z]{2,5}-BPT-\d{6,}$", RegexOptions.CultureInvariant);

    /// <summary>
    /// The one refusal that is the create's 403 (AC-3). INT-MAIN-SYNC-01 (Beste 2026-11-23): the port's result type is
    /// MOD-0289's <see cref="RecordCodeAllocationResult"/>; a business partner keeps its own mapping — only this reason is
    /// a 403, every other outcome (LEGAL_ENTITY_READ_PERMISSION_MISSING and LEGAL_ENTITY_NOT_FOUND included) is a 503.
    /// </summary>
    private const string RecordCodePermissionMissing = "RECORD_CODE_PERMISSION_MISSING";

    private readonly IBusinessPartnerRepository _repository;
    private readonly IRecordCodeAllocator _codes;
    private readonly ILogger<CreateBusinessPartnerHandler> _logger;

    public CreateBusinessPartnerHandler(
        IBusinessPartnerRepository repository, IRecordCodeAllocator codes, ILogger<CreateBusinessPartnerHandler> logger)
    {
        _repository = repository;
        _codes = codes;
        _logger = logger;
    }

    public async Task<Response<Guid>> Handle(Commands.CreateBusinessPartnerCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;
        var now = DateTimeOffset.UtcNow;

        // The tenant is NOT read here: the repository stamps it from the tenant context, so nothing a caller sends can
        // choose it (AC-2).
        var entity = new Domain.Entities.BusinessPartner
        {
            Status = nameof(BusinessPartnerStatus.Active),
            CreatedBy = request.Actor,
            UpdatedBy = request.Actor
        };
        BusinessPartnerMappings.Apply(entity, r);
        entity.Contacts = (r.Contacts ?? []).Select(x => BusinessPartnerMappings.ToContact(x, Guid.NewGuid())).ToList();
        entity.Roles = r.Roles!
            .Select(role => new BusinessPartnerRoleAssignment { Role = role!, AssignedAt = now, AssignedBy = request.Actor })
            .ToList();

        // §12 pre-checks; the unique indexes have the last word for two requests that pass them together.
        if (await _repository.ExistsByShortNameAsync(entity.ShortNameNormalized, cancellationToken: cancellationToken))
        {
            return BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.ShortNameDuplicate);
        }

        if (entity.TaxNumberNormalized is { } taxNumber
            && await _repository.ExistsByTaxNumberAsync(entity.Address.CountryCode, taxNumber, cancellationToken: cancellationToken))
        {
            return BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.TaxNumberDuplicate);
        }

        // §8.3 — the code comes from the shared service, group prefix, keyed by the new record's id. No code, no record:
        // there is no fallback code and no local counter (RCS-001 §6).
        var allocation = await AllocateAsync(entity.Id, cancellationToken);
        if (allocation.Outcome != RecordCodeAllocationOutcome.Allocated || allocation.Code is null || !CodeShape.IsMatch(allocation.Code))
        {
            return allocation is { Outcome: RecordCodeAllocationOutcome.PermissionMissing, ReasonCode: RecordCodePermissionMissing }
                ? BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.RecordCodePermissionMissing)
                : BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.RecordCodeUnavailable);
        }

        entity.Code = allocation.Code;

        var history = BusinessPartnerHistory.Entry(BusinessPartnerHistoryEntry.EventCreated, request.Actor, request.CorrelationId);
        history.ChangedFields = FilledFields(entity);
        history.ValuesAfter = new Dictionary<string, string?>
        {
            ["LegalName"] = entity.LegalName,
            ["ShortName"] = entity.ShortName,
            ["CountryCode"] = entity.Address.CountryCode,
            ["City"] = entity.Address.City,
            ["Status"] = entity.Status,
            ["Role"] = string.Join(",", entity.Roles.Select(x => x.Role))
        };

        // §21 — the central record: the code, country, city, roles and status as values; the names and every personal
        // field only as "filled" (their NAMES).
        request.AuditDetails.Created("Code", entity.Code);
        request.AuditDetails.Created("CountryCode", entity.Address.CountryCode);
        request.AuditDetails.Created("City", entity.Address.City);
        request.AuditDetails.Created("Roles", entity.Roles.Select(x => x.Role).ToArray());
        request.AuditDetails.Created("Status", entity.Status);
        request.AuditDetails.Set("FilledFields", NameOnlyFilledFields(entity));

        var outcome = await _repository.CreateWithHistoryAsync(entity, history, cancellationToken);
        return outcome switch
        {
            BusinessPartnerWriteOutcome.Written => Response<Guid>.Success(entity.Id, 201),
            BusinessPartnerWriteOutcome.DuplicateShortName => BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.ShortNameDuplicate),
            BusinessPartnerWriteOutcome.DuplicateTaxNumber => BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.TaxNumberDuplicate),
            // A code another partner already carries is not a code: the service's answer is unusable.
            BusinessPartnerWriteOutcome.DuplicateCode => BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.RecordCodeUnavailable),
            _ => BusinessPartnerRefusal.Fail<Guid>(BusinessPartnerErrorCodes.StoreUnavailable)
        };
    }

    private async Task<RecordCodeAllocationResult> AllocateAsync(Guid partnerId, CancellationToken cancellationToken)
    {
        try
        {
            return await _codes.AllocateAsync(
                RecordCodePrefixScope.Group, null, BusinessPartnerAudit.RecordType, partnerId.ToString("D"), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            // A timeout, a broken connection, a port that is not wired: all "no code" (§8.3).
            _logger.LogWarning(exception, "Record code allocation for a business partner failed; nothing was created.");
            return RecordCodeAllocationResult.Unavailable("RECORD_CODE_UNREACHABLE");
        }
    }

    private static List<string> FilledFields(Domain.Entities.BusinessPartner entity)
    {
        var filled = new List<string> { "Code", "LegalName", "ShortName", "Address.CountryCode", "Address.City", "Roles", "Status" };
        filled.AddRange(NameOnlyFilledFields(entity).Where(x => x is not ("LegalName" or "ShortName")));
        return filled;
    }

    private static string[] NameOnlyFilledFields(Domain.Entities.BusinessPartner entity)
    {
        var filled = new List<string> { "LegalName", "ShortName" };
        if (entity.TaxNumber is not null) filled.Add("TaxNumber");
        if (entity.Contacts.Count > 0) filled.Add("Contacts");
        if (entity.Address.AddressLine is not null) filled.Add("Address.AddressLine");
        if (entity.Address.PostalCode is not null) filled.Add("Address.PostalCode");
        if (entity.Address.District is not null) filled.Add("Address.District");
        return [.. filled];
    }
}
