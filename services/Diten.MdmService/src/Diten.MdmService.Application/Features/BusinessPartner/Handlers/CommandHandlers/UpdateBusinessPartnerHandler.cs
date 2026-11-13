using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.CommandHandlers;

public sealed class UpdateBusinessPartnerHandler : IRequestHandler<Commands.UpdateBusinessPartnerCommand, Response<NoContent>>
{
    private readonly IBusinessPartnerRepository _repository;

    public UpdateBusinessPartnerHandler(IBusinessPartnerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<NoContent>> Handle(Commands.UpdateBusinessPartnerCommand request, CancellationToken cancellationToken)
    {
        var stored = await _repository.GetByIdAsync(request.BusinessPartnerId, cancellationToken);
        if (stored is null)
        {
            // The repository is tenant-scoped: "not mine" and "not there" are the same 404 (AC-9).
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.NotFound);
        }

        // Q-6 — an inactive partner is read-only; only activate works on it.
        if (!stored.IsActive)
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.Inactive);
        }

        var r = request.Request;
        var expectedVersion = r.ExpectedVersion!.Value;
        if (stored.Version != expectedVersion)
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.VersionConflict);
        }

        // The proposed state: the stored partner with ONLY the shared write fields applied. Code, Roles, Status, the
        // creator and the tenant are carried over untouched — an edit has no way to name them (AC-3, AC-7).
        var proposed = new Domain.Entities.BusinessPartner
        {
            Id = stored.Id,
            Code = stored.Code,
            Roles = stored.Roles,
            Status = stored.Status,
            CreatedBy = stored.CreatedBy,
            Version = stored.Version,
            UpdatedBy = request.Actor
        };
        BusinessPartnerMappings.Apply(proposed, r);
        var contacts = DiffContacts(stored.Contacts, r.Contacts ?? [], out var proposedContacts);
        proposed.Contacts = proposedContacts;

        if (!string.Equals(proposed.ShortNameNormalized, stored.ShortNameNormalized, StringComparison.Ordinal)
            && await _repository.ExistsByShortNameAsync(proposed.ShortNameNormalized, stored.Id, cancellationToken))
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.ShortNameDuplicate);
        }

        if (proposed.TaxNumberNormalized is { } taxNumber
            && (!string.Equals(taxNumber, stored.TaxNumberNormalized, StringComparison.Ordinal)
                || !string.Equals(proposed.Address.CountryCode, stored.Address.CountryCode, StringComparison.Ordinal))
            && await _repository.ExistsByTaxNumberAsync(proposed.Address.CountryCode, taxNumber, stored.Id, cancellationToken))
        {
            return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.TaxNumberDuplicate);
        }

        var changed = BusinessPartnerHistory.ChangedFields(stored, proposed, contacts.Any);
        var history = BusinessPartnerHistory.Entry(BusinessPartnerHistoryEntry.EventUpdated, request.Actor, request.CorrelationId);
        history.ChangedFields = changed;
        // §4.4 — values only for the fields the trail may hold; everything else changed is a NAME.
        Record(history, changed, "LegalName", "LegalName", stored.LegalName, proposed.LegalName);
        Record(history, changed, "ShortName", "ShortName", stored.ShortName, proposed.ShortName);
        Record(history, changed, "Address.CountryCode", "CountryCode", stored.Address.CountryCode, proposed.Address.CountryCode);
        Record(history, changed, "Address.City", "City", stored.Address.City, proposed.Address.City);

        // §21 — the central record: the changed field NAMES; before / after only for country and city (F-11).
        request.AuditDetails.Set("ChangedFields", changed.ToArray());
        if (changed.Contains("Address.CountryCode"))
            request.AuditDetails.Change("CountryCode", stored.Address.CountryCode, proposed.Address.CountryCode);
        if (changed.Contains("Address.City"))
            request.AuditDetails.Change("City", stored.Address.City, proposed.Address.City);

        var outcome = await _repository.UpdateWithHistoryAsync(proposed, expectedVersion, contacts, history, cancellationToken);
        switch (outcome)
        {
            case BusinessPartnerWriteOutcome.Written:
                return Response<NoContent>.SuccessWithoutData(204);
            case BusinessPartnerWriteOutcome.DuplicateShortName:
                return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.ShortNameDuplicate);
            case BusinessPartnerWriteOutcome.DuplicateTaxNumber:
                return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.TaxNumberDuplicate);
            case BusinessPartnerWriteOutcome.Stale:
                // The conditional write lost: gone stays 404; deactivated meanwhile is read-only; otherwise it changed.
                var current = await _repository.GetByIdAsync(request.BusinessPartnerId, cancellationToken);
                if (current is null) return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.NotFound);
                return BusinessPartnerRefusal.Fail<NoContent>(
                    current.IsActive ? BusinessPartnerErrorCodes.VersionConflict : BusinessPartnerErrorCodes.Inactive);
            default:
                return BusinessPartnerRefusal.Fail<NoContent>(BusinessPartnerErrorCodes.StoreUnavailable);
        }
    }

    private static void Record(
        BusinessPartnerHistoryEntry history, List<string> changed, string field, string key, string? before, string? after)
    {
        if (!changed.Contains(field)) return;
        history.ValuesBefore[key] = before;
        history.ValuesAfter[key] = after;
    }

    /// <summary>
    /// What the edit does to the contact list, contact by contact: a request contact that names a stored ContactId edits
    /// it (only when a field differs), one without a known id is new (the server gives the id), a stored contact the
    /// request does not carry is removed — for good (§4.6).
    /// </summary>
    private static BusinessPartnerContactChanges DiffContacts(
        IReadOnlyList<BusinessPartnerContact> stored, IReadOnlyList<BusinessPartnerContactDto> requested,
        out List<BusinessPartnerContact> proposed)
    {
        var byId = stored.ToDictionary(x => x.ContactId);
        var kept = new HashSet<Guid>();
        var changed = new List<BusinessPartnerContact>();
        var added = new List<BusinessPartnerContact>();
        proposed = [];
        foreach (var dto in requested)
        {
            if (dto.ContactId is { } id && byId.TryGetValue(id, out var existing) && kept.Add(id))
            {
                var contact = BusinessPartnerMappings.ToContact(dto, id);
                proposed.Add(contact);
                if (contact.Type != existing.Type || contact.Name != existing.Name
                    || contact.Email != existing.Email || contact.Phone != existing.Phone)
                {
                    changed.Add(contact);
                }
            }
            else
            {
                var contact = BusinessPartnerMappings.ToContact(dto, Guid.NewGuid());
                proposed.Add(contact);
                added.Add(contact);
            }
        }

        var removed = stored.Where(x => !kept.Contains(x.ContactId)).Select(x => x.ContactId).ToList();
        return new BusinessPartnerContactChanges(removed, changed, added);
    }
}
