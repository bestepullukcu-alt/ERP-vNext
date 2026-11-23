using System.Collections.Concurrent;
using Diten.MdmService.Application.Contracts.ReferenceData;
using Diten.MdmService.Application.Contracts.RecordCodes;
using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;

namespace Diten.MdmService.Application.Tests.BusinessPartners;

/// <summary>
/// MOD-0049-FU01 — the in-memory store the handler tests run on. It keeps WHAT THE HANDLER HANDED IT, whole: an edit's
/// proposed partner replaces the stored one field for field (Code and Roles included). The production store writes only
/// the editable fields; this one deliberately does not, so a handler that changes a code or a role is seen here.
/// </summary>
internal sealed class InMemoryBusinessPartnerRepository : IBusinessPartnerRepository, IBusinessPartnerHistoryRepository
{
    public Guid TenantId { get; } = Guid.NewGuid();
    public List<BusinessPartner> Partners { get; } = [];
    public List<BusinessPartnerHistoryEntry> History { get; } = [];
    public BusinessPartnerWriteOutcome? ForcedOutcome { get; set; }

    public Task<BusinessPartner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Partners.FirstOrDefault(x => x.Id == id));

    public Task<bool> ExistsByShortNameAsync(string shortNameNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(Partners.Any(x => x.ShortNameNormalized == shortNameNormalized && x.Id != excludeId));

    public Task<bool> ExistsByTaxNumberAsync(
        string countryCode, string taxNumberNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(Partners.Any(x =>
            x.Address.CountryCode == countryCode && x.TaxNumberNormalized == taxNumberNormalized && x.Id != excludeId));

    public Task<BusinessPartnerPage> ListAsync(
        BusinessPartnerListCriteria criteria, int skip, int take, CancellationToken cancellationToken = default)
    {
        var matching = Partners
            .Where(x => criteria.Status is null || x.Status == criteria.Status)
            .Where(x => criteria.Role is null || x.Roles.Any(role => role.Role == criteria.Role))
            .ToList();
        return Task.FromResult(new BusinessPartnerPage(matching.Skip(skip).Take(take).ToList(), matching.Count));
    }

    public Task<BusinessPartnerWriteOutcome> CreateWithHistoryAsync(
        BusinessPartner partner, BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        if (ForcedOutcome is { } forced) return Task.FromResult(forced);
        partner.TenantId = TenantId;
        Partners.Add(partner);
        history.BusinessPartnerId = partner.Id;
        History.Add(history);
        return Task.FromResult(BusinessPartnerWriteOutcome.Written);
    }

    public Task<BusinessPartnerWriteOutcome> UpdateWithHistoryAsync(
        BusinessPartner proposed, int expectedVersion, BusinessPartnerContactChanges contacts,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        if (ForcedOutcome is { } forced) return Task.FromResult(forced);
        var index = Partners.FindIndex(x => x.Id == proposed.Id && x.Version == expectedVersion);
        if (index < 0) return Task.FromResult(BusinessPartnerWriteOutcome.Stale);
        proposed.TenantId = TenantId;
        proposed.Version = expectedVersion + 1;
        Partners[index] = proposed;
        LastContactChanges = contacts;
        history.BusinessPartnerId = proposed.Id;
        History.Add(history);
        return Task.FromResult(BusinessPartnerWriteOutcome.Written);
    }

    public BusinessPartnerContactChanges? LastContactChanges { get; private set; }

    public Task<BusinessPartnerWriteOutcome> ChangeStatusWithHistoryAsync(
        Guid id, int expectedVersion, string fromStatus, string toStatus, string reason, string? actor,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        if (ForcedOutcome is { } forced) return Task.FromResult(forced);
        var partner = Partners.FirstOrDefault(x => x.Id == id && x.Version == expectedVersion && x.Status == fromStatus);
        if (partner is null) return Task.FromResult(BusinessPartnerWriteOutcome.Stale);
        partner.Status = toStatus;
        partner.StatusReason = reason;
        partner.StatusChangedBy = actor;
        partner.Version++;
        history.BusinessPartnerId = id;
        History.Add(history);
        return Task.FromResult(BusinessPartnerWriteOutcome.Written);
    }

    public Task AppendAsync(BusinessPartnerHistoryEntry entry, CancellationToken cancellationToken = default)
    {
        History.Add(entry);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<BusinessPartnerHistoryEntry>> GetByBusinessPartnerAsync(
        Guid businessPartnerId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<BusinessPartnerHistoryEntry>>(
            History.Where(x => x.BusinessPartnerId == businessPartnerId).OrderByDescending(x => x.ResultVersion).ToList());
}

/// <summary>The record-code port as a test drives it: what it was asked, and the answer it gives next.</summary>
internal sealed class FakeRecordCodeAllocator : IRecordCodeAllocator
{
    private int _sequence;

    public ConcurrentQueue<(RecordCodePrefixScope Scope, Guid? LegalEntityId, string RecordType, string IdempotencyKey)> Calls { get; } = new();

    /// <summary>Null = allocate <c>GMG-BPT-00000n</c>.</summary>
    public Func<RecordCodeAllocationResult>? Answer { get; set; }

    public Task<RecordCodeAllocationResult> AllocateAsync(
        RecordCodePrefixScope prefixScope, Guid? legalEntityId, string recordType, string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        Calls.Enqueue((prefixScope, legalEntityId, recordType, idempotencyKey));
        if (Answer is { } answer) return Task.FromResult(answer());
        var number = Interlocked.Increment(ref _sequence);
        return Task.FromResult(RecordCodeAllocationResult.Allocated($"GMG-BPT-{number:D6}", number));
    }
}

internal sealed class FixedPermissions(params string[] held) : IMdmPermissionContext
{
    public bool Has(string permission) => held.Contains(permission, StringComparer.OrdinalIgnoreCase);
}

internal static class BusinessPartnerTestData
{
    public const string LegalName = "Kuzey Lojistik Anonim Şirketi";
    public const string ShortName = "Kuzey Lojistik";
    public const string TaxNumber = "61401234521";
    public const string ContactName = "Deniz Yılmaz";
    public const string ContactEmail = "deniz.yilmaz@kuzey.example";
    public const string ContactPhone = "+90 212 555 01 01";
    public const string AddressLine = "Liman Caddesi No 14";
    public const string PostalCode = "ZQ34 9XK";
    public const string District = "Tuzla";

    public static CreateBusinessPartnerRequest CreateRequest(
        string? shortName = ShortName, string? legalName = LegalName, string? taxNumber = TaxNumber,
        IReadOnlyList<string?>? roles = null, bool withRoles = true,
        IReadOnlyList<BusinessPartnerContactDto>? contacts = null, string? countryCode = "TR") => new()
    {
        LegalName = legalName,
        ShortName = shortName,
        TaxNumber = taxNumber,
        Address = new BusinessPartnerAddressDto(countryCode, "İstanbul", District, AddressLine, PostalCode),
        Contacts = contacts ?? [new BusinessPartnerContactDto(null, nameof(BusinessPartnerContactType.Operations), ContactName, ContactEmail, ContactPhone)],
        Roles = withRoles ? roles ?? [nameof(BusinessPartnerRole.ThirdPartyLogistics)] : null
    };

    public static BusinessPartnerWriteRequest UpdateRequest(
        int? expectedVersion, string? shortName = ShortName, string? legalName = LegalName, string? taxNumber = TaxNumber,
        IReadOnlyList<BusinessPartnerContactDto>? contacts = null, string city = "İstanbul") => new()
    {
        LegalName = legalName,
        ShortName = shortName,
        TaxNumber = taxNumber,
        Address = new BusinessPartnerAddressDto("TR", city, District, AddressLine, PostalCode),
        Contacts = contacts,
        ExpectedVersion = expectedVersion
    };

    /// <summary>The personal values no trail may hold (AUD-001 §3).</summary>
    public static readonly string[] PersonalValues = [TaxNumber, ContactName, ContactEmail, ContactPhone, AddressLine, PostalCode, District];
}
