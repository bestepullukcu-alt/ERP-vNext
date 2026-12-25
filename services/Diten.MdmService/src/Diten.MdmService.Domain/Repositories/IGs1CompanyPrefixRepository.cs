using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Domain.Repositories;

/// <summary>MOD-0290-FU07 DL-1 — the tenant's GS1 company prefixes (mdm_gs1_company_prefixes), tenant-wide.</summary>
public interface IGs1CompanyPrefixRepository
{
    bool Ready { get; }

    /// <summary>Every live prefix of the tenant, active and retired (the caller picks what it counts).</summary>
    Task<IReadOnlyList<Gs1CompanyPrefix>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Gs1CompanyPrefix?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>The prefix an add with this operation id created — its replay.</summary>
    Task<Gs1CompanyPrefix?> GetByAddOperationAsync(Guid operationId, CancellationToken cancellationToken = default);

    /// <summary>GtinConflict when the tenant already holds the same prefix (the unique index); nothing written then.</summary>
    Task<Gs1CompanyPrefixWriteResult> InsertAsync(Gs1CompanyPrefix prefix, CancellationToken cancellationToken = default);

    Task<Gs1CompanyPrefixWriteResult> RetireAsync(Guid id, int expectedVersion, ProductIdentifierCommandMark mark,
        DateTimeOffset atUtc, CancellationToken cancellationToken = default);
}

public sealed record Gs1CompanyPrefixWriteResult(ProductIdentifierWriteOutcome Outcome, Gs1CompanyPrefix? Prefix = null);
