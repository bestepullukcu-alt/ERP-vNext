using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Domain.Repositories;

/// <summary>
/// MOD-0049-FU01 §4.4 — the partner trail: APPEND and READ only. There is deliberately no member that changes or removes
/// an entry (an architecture test holds that). Entries written with a partner go through
/// <see cref="IBusinessPartnerRepository"/>, in the partner's own transaction.
/// </summary>
public interface IBusinessPartnerHistoryRepository
{
    Task AppendAsync(BusinessPartnerHistoryEntry entry, CancellationToken cancellationToken = default);

    /// <summary>The tenant's entries of one partner, newest first.</summary>
    Task<IReadOnlyList<BusinessPartnerHistoryEntry>> GetByBusinessPartnerAsync(
        Guid businessPartnerId, CancellationToken cancellationToken = default);
}
