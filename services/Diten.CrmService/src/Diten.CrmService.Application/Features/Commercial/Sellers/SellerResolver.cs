using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using AccountEntity = Diten.CrmService.Domain.Entities.Account;
using RelationshipEntity = Diten.CrmService.Domain.Entities.AccountRelationship;

namespace Diten.CrmService.Application.Features.Commercial.Sellers;

public enum SellerResolutionOutcome
{
    /// <summary>The account and the distributor that sells through it are known.</summary>
    Found,

    /// <summary>No such live distributor / depot account in this tenant, or its parents do not end (a cycle). The caller answers
    /// with its own "invalid account" code.</summary>
    NotFound,

    /// <summary>The accounts or their relationships could not be read: 503, never "no parent" or "no link".</summary>
    Unavailable
}

/// <summary>What the resolver found for one account. <see cref="Distributor"/> = <see cref="Account"/> when it sells itself; when
/// it is another account, <see cref="Account"/> is one of its depots.</summary>
public sealed record SellerResolution(SellerResolutionOutcome Outcome, AccountEntity? Account = null, AccountEntity? Distributor = null)
{
    public static readonly SellerResolution NotFound = new(SellerResolutionOutcome.NotFound);
    public static readonly SellerResolution Unavailable = new(SellerResolutionOutcome.Unavailable);

    public bool IsFound => Outcome == SellerResolutionOutcome.Found;

    /// <summary>The distributor's account id; null unless found.</summary>
    public Guid? DistributorAccountId => Distributor?.Id;
}

/// <summary>MOD-0156-FU04 §4.3 — the accounts whose price lists an order through the asked account may use, in order: the account, its
/// distributor when it is a depot, the main distributor as a fallback. Empty unless <see cref="Seller"/> is found: the caller refuses
/// the account then, it does not evaluate with no candidate.</summary>
/// <param name="MainDistributor">The account behind the fallback candidate; null without one.</param>
public sealed record SellerCandidateResolution(SellerResolution Seller, IReadOnlyList<SellerCandidate> Candidates, AccountEntity? MainDistributor = null);

/// <summary>
/// MOD-0156-FU04 §4.1.1 — the ONE answer to "who sells through this account" (price lists, pricing rules, pre-orders, the
/// distributor portal). From the account up through its parents while the parent is a live distributor / wholesaler of the
/// tenant; an account with an active <see cref="SubDistributorRelationship"/> link sells in its own name, so the climb stops
/// there whatever its parent is (and whatever the link's target is). At most <see cref="MaxSteps"/> steps: a cycle ends there.
/// </summary>
public sealed class SellerResolver
{
    /// <summary>MOD-0150 relationship type (tenant reference data): sub-distributor (source) → its main distributor (target).</summary>
    public const string SubDistributorRelationship = "sub-distributor-of";

    public const int MaxSteps = 10;

    private const string ActiveStatus = "active";

    private readonly IAccountRepository _accounts;
    private readonly IAccountRelationshipRepository _relationships;
    private readonly TimeProvider _clock;
    private readonly ILogger<SellerResolver> _logger;

    public SellerResolver(IAccountRepository accounts, IAccountRelationshipRepository relationships, TimeProvider? clock = null,
        ILogger<SellerResolver>? logger = null)
    {
        _accounts = accounts;
        _relationships = relationships;
        _clock = clock ?? TimeProvider.System;
        _logger = logger ?? NullLogger<SellerResolver>.Instance;
    }

    public async Task<SellerResolution> ResolveAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken)
        => await ResolveManyAsync(tenantId, new[] { accountId }, cancellationToken) is { } found
            ? found[accountId]
            : SellerResolution.Unavailable;

    /// <summary>The same for many accounts, one read per step for all of them. Every asked id has an entry; null = the accounts or
    /// the relationships could not be read.</summary>
    public async Task<IReadOnlyDictionary<Guid, SellerResolution>?> ResolveManyAsync(Guid tenantId, IReadOnlyCollection<Guid> accountIds,
        CancellationToken cancellationToken)
    {
        try
        {
            return await ClimbAsync(tenantId, accountIds.Distinct().ToList(), cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "commercial.seller.unavailable Accounts={Count}", accountIds.Count);
            return null;
        }
    }

    /// <summary>Who sells through the account, and the price list candidates of an order through it.</summary>
    public async Task<SellerCandidateResolution> ResolveCandidatesAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken)
    {
        try
        {
            var seller = (await ClimbAsync(tenantId, new[] { accountId }, cancellationToken))[accountId];
            if (seller is not { Account: { } account, Distributor: { } distributor })
            {
                return new SellerCandidateResolution(seller, Array.Empty<SellerCandidate>());
            }

            var candidates = new List<SellerCandidate> { new(account.Id, distributor.Id) };
            if (account.Id != distributor.Id)
            {
                candidates.Add(new SellerCandidate(distributor.Id, distributor.Id));
            }

            if (await MainDistributorAsync(tenantId, distributor.Id, cancellationToken) is { Account: { } main, Distributor: { } sellsForMain })
            {
                candidates.Add(new SellerCandidate(main.Id, sellsForMain.Id, Fallback: true));
                return new SellerCandidateResolution(seller, candidates, main);
            }

            return new SellerCandidateResolution(seller, candidates);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "commercial.seller.unavailable Accounts={Count}", 1);
            return new SellerCandidateResolution(SellerResolution.Unavailable, Array.Empty<SellerCandidate>());
        }
    }

    /// <summary>The one live distributor / wholesaler the account's active links name (one step, never the main of the main), with who
    /// sells through it. Null = none, or more than one: then none of them is used.</summary>
    private async Task<SellerResolution?> MainDistributorAsync(Guid tenantId, Guid distributorId, CancellationToken ct)
    {
        var targets = (await ActiveLinksAsync(tenantId, new[] { distributorId }, ct))
            .Where(l => l.SourceAccountId == distributorId)
            .Select(l => l.TargetAccountId).Distinct().ToList();
        var mains = (await ClimbAsync(tenantId, targets, ct)).Values.Where(r => r.IsFound).ToList();
        if (mains.Count > 1)
        {
            _logger.LogWarning("commercial.seller.many_main_distributors AccountId={AccountId} Count={Count}", distributorId, mains.Count);
            return null;
        }

        return mains.FirstOrDefault();
    }

    private async Task<IReadOnlyDictionary<Guid, SellerResolution>> ClimbAsync(Guid tenantId, IReadOnlyList<Guid> ids, CancellationToken ct)
    {
        var result = new Dictionary<Guid, SellerResolution>();
        var read = await ReadSellersAsync(tenantId, ids, ct);
        // start account → the account the climb stands on
        var climbing = new Dictionary<Guid, AccountEntity>();
        foreach (var id in ids)
        {
            if (read.TryGetValue(id, out var account))
            {
                climbing[id] = account;
            }
            else
            {
                NotResolved(result, id, "not_a_live_seller");
            }
        }

        for (var step = 0; climbing.Count > 0; step++)
        {
            var standing = climbing.Values.DistinctBy(a => a.Id).ToList();
            var linked = await LinkedAsync(tenantId, standing.Where(a => a.ParentAccountId is not null).Select(a => a.Id).ToList(), ct);
            var parents = await ReadSellersAsync(tenantId,
                standing.Where(a => a.ParentAccountId is not null && !linked.Contains(a.Id)).Select(a => a.ParentAccountId!.Value).Distinct().ToList(), ct);
            foreach (var (start, current) in climbing.ToList())
            {
                if (current.ParentAccountId is not { } parentId || linked.Contains(current.Id) || !parents.TryGetValue(parentId, out var parent))
                {
                    result[start] = new SellerResolution(SellerResolutionOutcome.Found, read[start], current);
                    climbing.Remove(start);
                }
                else if (step == MaxSteps)
                {
                    NotResolved(result, start, "too_many_parents");
                    climbing.Remove(start);
                }
                else
                {
                    climbing[start] = parent;
                }
            }
        }

        return result;
    }

    private void NotResolved(Dictionary<Guid, SellerResolution> result, Guid accountId, string reason)
    {
        _logger.LogWarning("commercial.seller.not_found AccountId={AccountId} reason={Reason}", accountId, reason);
        result[accountId] = SellerResolution.NotFound;
    }

    /// <summary>The live distributor / wholesaler accounts of the tenant among these ids.</summary>
    private async Task<Dictionary<Guid, AccountEntity>> ReadSellersAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => ids.Count == 0
            ? new Dictionary<Guid, AccountEntity>()
            : (await _accounts.ListByIdsAsync(tenantId, ids, ct))
                .Where(a => a.TenantId == tenantId && !a.IsDeleted && PreOrderAccountTypes.IsDepot(a.AccountType))
                .DistinctBy(a => a.Id)
                .ToDictionary(a => a.Id);

    /// <summary>The accounts among these that have an active sub-distributor link today.</summary>
    private async Task<HashSet<Guid>> LinkedAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => (await ActiveLinksAsync(tenantId, ids, ct)).Select(r => r.SourceAccountId).ToHashSet();

    /// <summary>The sub-distributor links active today that start at one of these accounts.</summary>
    private async Task<IReadOnlyList<RelationshipEntity>> ActiveLinksAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<RelationshipEntity>();
        }

        var now = _clock.GetUtcNow();
        return (await _relationships.ListBySourceAccountIdsAsync(tenantId, ids, SubDistributorRelationship, ct))
            .Where(r => r.TenantId == tenantId && !r.IsDeleted && IsActive(r, now) && ids.Contains(r.SourceAccountId)
                        && string.Equals(r.RelationshipType?.Trim(), SubDistributorRelationship, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static bool IsActive(RelationshipEntity link, DateTimeOffset now)
        => string.Equals(link.Status?.Trim(), ActiveStatus, StringComparison.OrdinalIgnoreCase)
           && (link.ValidFrom is null || link.ValidFrom <= now)
           && (link.ValidTo is null || link.ValidTo > now);
}
