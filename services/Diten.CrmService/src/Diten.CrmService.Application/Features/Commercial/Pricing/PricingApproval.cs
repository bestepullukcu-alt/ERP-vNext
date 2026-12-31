using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Approvals;
using Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Application.Features.Knowledge.Path.Review;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.CrmService.Application.Features.Commercial.Pricing;

// WP-VW-W6 W6-BE-b — MOD-0156 §4.4 (D13, "pricing approvals"): publishing a price list and changing a rule (create / revise /
// retire) go through ONE MOD-0023 round at a time, on the SAME machinery as the W3 authoring approvals (WorkflowApprovalFlow:
// the caller's token, the round / decision shapes, the outcome event inbox routed by ObjectType, reconcile-on-read). What is
// MOD-0156's own: the template code (Commercial:Pricing:Workflow:TemplateCode = COM-PRICING-PUBLISH, created live by W6-CFG),
// the deep links, and what an approval DOES — checked again when it lands (separation of duties, one active list per
// (legal entity, country, first day), no overlapping active rule), else the record goes back to draft with the reason.
// MOD-0156-FU04 adds to a list's checks: everyone who entered a price, the owner's distributor, and the items as sent.

/// <summary>Workflow configuration of MOD-0156 (template code, reconcile window).</summary>
public interface IPricingApprovalSettings
{
    string TemplateCode { get; }
    int ReconcileAfterSeconds { get; }
}

public static class PricingApprovalDefaults
{
    public const string TemplateCode = "COM-PRICING-PUBLISH";
    public const int ReconcileAfterSeconds = 120;
}

public static class PricingApprovalKinds
{
    public static readonly WorkflowApprovalKind PriceList = new(
        "commercial.price-list", "COMMERCIAL_PRICE_LIST", id => $"/Commercial/Pricing/PriceLists/Details/{id:D}");

    public static readonly WorkflowApprovalKind PricingRule = new(
        "commercial.pricing-rule", "COMMERCIAL_PRICING_RULE", id => $"/Commercial/Pricing/PricingRules/Details/{id:D}");
}

/// <summary>
/// The ONE place a round's outcome changes a price list or a rule (event consumer, reconcile-on-read, and the decision
/// endpoint itself — which applies at once, so a decision taken here never waits for the event bus). Safe to repeat: an
/// outcome lands only on a record IN REVIEW, on its OPEN round whose workflow instance id matches.
/// </summary>
public sealed class PricingApprovalOutcomeApplier
{
    private readonly IPriceListRepository _lists;
    private readonly IPriceListItemRepository _items;
    private readonly IPricingRuleRepository _rules;
    private readonly PricingChangeLogWriter _log;
    private readonly SellerResolver _sellers;
    private readonly ILogger<PricingApprovalOutcomeApplier> _logger;

    public PricingApprovalOutcomeApplier(IPriceListRepository lists, IPriceListItemRepository items, IPricingRuleRepository rules,
        PricingChangeLogWriter log, SellerResolver sellers, ILogger<PricingApprovalOutcomeApplier>? logger = null)
    {
        _sellers = sellers;
        _lists = lists;
        _items = items;
        _rules = rules;
        _log = log;
        _logger = logger ?? NullLogger<PricingApprovalOutcomeApplier>.Instance;
    }

    public static bool Handles(string? objectType)
        => objectType == PricingApprovalKinds.PriceList.ObjectType || objectType == PricingApprovalKinds.PricingRule.ObjectType;

    public IWorkflowApprovalStore<PriceList> Lists => new PriceListStore(_lists, _items);
    public IWorkflowApprovalStore<PricingRule> Rules => new PricingRuleStore(_rules);

    public Task<ClaimReviewApplyResult> ApplyAsync(Guid tenantId, string objectType, Guid id, Guid workflowInstanceId, string outcome,
        string? completedBy, string? reasonCode, DateTimeOffset completedAt, CancellationToken ct)
        => objectType == PricingApprovalKinds.PriceList.ObjectType
            ? ApplyAsync(Lists, tenantId, id, workflowInstanceId, outcome, completedBy, reasonCode, completedAt,
                PriceListStatuses.InReview, PriceListStatuses.Draft, ListRefusalAsync, PublishListAsync, PricingChangeEntityTypes.PriceList, ct)
            : objectType == PricingApprovalKinds.PricingRule.ObjectType
                ? ApplyAsync(Rules, tenantId, id, workflowInstanceId, outcome, completedBy, reasonCode, completedAt,
                    PricingRuleStatuses.InReview, PricingRuleStatuses.Draft, RuleRefusalAsync, ActivateRuleAsync, PricingChangeEntityTypes.PricingRule, ct)
                : Task.FromResult(ClaimReviewApplyResult.NotFound);

    // ── what is checked again when an approval lands ─────────────────────────────────────────────────────────────

    /// <summary>The refusal of a list's approval (SoD, overlap, empty, then the owner's distributor and the items as sent), else
    /// null. <see cref="PricingErrors.AccountDataUnavailable"/> = it cannot be decided now.</summary>
    public async Task<string?> ListRefusalAsync(PriceList list, string approver, CancellationToken ct)
    {
        if (IsOwn(list, approver))
        {
            return PricingErrors.PriceListSod;
        }

        if (await ListOverlapAsync(list, ct))
        {
            return PricingErrors.PriceListOverlap;
        }

        if (await _items.CountAsync(list.TenantId, list.Id, ct) == 0)
        {
            return PricingErrors.PriceListEmpty;
        }

        return await SellerRefusalAsync(list, ct) ?? (await ItemsChangedAsync(list, ct) ? PricingErrors.PriceListItemsChanged : null);
    }

    /// <summary>MOD-0156-FU04 §4.1 — nobody who touched the prices decides: the author, the last editor, the submitter (the shared
    /// rule) and everyone recorded on the list.</summary>
    public static bool IsOwn(PriceList list, string? actor)
        => WorkflowApprovalRules.IsOwn(list, actor)
           || list.ContributorIds?.Any(id => KnowledgePathReviewRules.SamePerson(actor, id)) == true;

    /// <summary>Another published list of the same owner begins the same day (§4.1.2, 409 price_list_overlap).</summary>
    public async Task<bool> ListOverlapAsync(PriceList list, CancellationToken ct)
        => (await _lists.ListPublishedAsync(list.TenantId, list.LegalEntityId, list.CountryCode, list.SellerAccountId, ct))
            .Any(other => other.Id != list.Id && other.IsPublished() && other.SharesKeyWith(list) && other.ValidFrom == list.ValidFrom);

    /// <summary>MOD-0156-FU04 §4.1 — the owner's distributor today is the one stored on the list; else why not. Null = fine, or
    /// our company's list.</summary>
    public async Task<string?> SellerRefusalAsync(PriceList list, CancellationToken ct)
    {
        if (list.SellerAccountId is not { } sellerId)
        {
            return null;
        }

        var seller = await _sellers.ResolveAsync(list.TenantId, sellerId, ct);
        return seller.Outcome switch
        {
            SellerResolutionOutcome.Unavailable => PricingErrors.AccountDataUnavailable,
            SellerResolutionOutcome.NotFound => PricingErrors.PriceListSellerInvalid,
            _ => seller.DistributorAccountId == list.DistributorAccountId ? null : PricingErrors.PriceListSellerChanged
        };
    }

    /// <summary>MOD-0156-FU04 §4.1 — the items are not the ones sent in the open round. A list sent before FU04 has no digest and is
    /// not compared.</summary>
    public async Task<bool> ItemsChangedAsync(PriceList list, CancellationToken ct)
        => list.SubmittedItems is { } sent
           && (sent.RoundNo != (list.OpenRound() ?? list.CurrentRound())?.RoundNo
               || sent.Hash != await PriceListItemsDigest.ComputeAsync(_items, list, ct));

    /// <summary>The response of a refusal found when a list is sent or decided (§4.6.2): 409 and the code; 503 when the accounts
    /// cannot be read.</summary>
    public static Response<T> Refused<T>(string code) => code switch
    {
        PricingErrors.AccountDataUnavailable => PricingCommon.AccountsUnavailable<T>(),
        PricingErrors.PriceListOverlap => PricingCommon.Fail<T>(code, "A published list of the same owner already begins on this day.", 409),
        PricingErrors.PriceListSellerChanged => PricingCommon.Fail<T>(code,
            "The distributor of the list's owner has changed; save the draft again. A list still in review is returned to draft first.", 409),
        PricingErrors.PriceListSellerInvalid => PricingCommon.Fail<T>(code,
            "The owner of the list is not a usable distributor or depot account.", 409),
        PricingErrors.PriceListItemsChanged => PricingCommon.Fail<T>(code,
            "The items changed after the list was sent for approval; return it to draft and send it again.", 409),
        PricingErrors.PriceListEmpty => PricingCommon.Fail<T>(code, "A list without items cannot be published.", 409),
        _ => PricingCommon.Fail<T>(code, "The approval was not applied; the list is a draft again.", 409)
    };

    public async Task<string?> RuleRefusalAsync(PricingRule rule, string approver, CancellationToken ct)
    {
        if (WorkflowApprovalRules.IsOwn(rule, approver))
        {
            return PricingErrors.RuleSod;
        }

        return await RuleOverlapAsync(rule, ct) ? PricingErrors.RuleOverlap : null;
    }

    /// <summary>An ACTIVE rule of another key with the same (legal entity, SKU, segment) and specificity intersects this
    /// one's period (§4.3, 409 pricing_rule_overlap). A retirement never overlaps.</summary>
    public async Task<bool> RuleOverlapAsync(PricingRule rule, CancellationToken ct)
    {
        if (rule.ChangeKind == PricingRuleChangeKinds.Retire)
        {
            return false;
        }

        var active = await _rules.ListActiveAsync(rule.TenantId, rule.LegalEntityId, new[] { rule.SkuId }, ct);
        return active.Any(other => other.RuleKey != rule.RuleKey && other.TenantId == rule.TenantId && RuleSpecificity.Overlaps(rule, other));
    }

    // ── what an approval does ────────────────────────────────────────────────────────────────────────────────────

    private Task PublishListAsync(PriceList list, string by, DateTimeOffset at, CancellationToken ct)
    {
        list.Status = PriceListStatuses.Published;
        list.PublishedAt = at;
        list.PublishedBy = by;
        return Task.CompletedTask;
    }

    private async Task ActivateRuleAsync(PricingRule rule, string by, DateTimeOffset at, CancellationToken ct)
    {
        rule.ActivatedAt = at;
        rule.ActivatedBy = by;
        rule.Status = rule.ChangeKind == PricingRuleChangeKinds.Retire ? PricingRuleStatuses.Retired : PricingRuleStatuses.Active;
        await Task.CompletedTask;
    }

    /// <summary>After an approved rule version is stored: its previous active versions become superseded (a revision) or
    /// retired (a retirement). Each is its own write; one that does not land never doubles a rule — the evaluation counts a
    /// rule key once, at its highest active version.</summary>
    private async Task CloseEarlierVersionsAsync(PricingRule approved, string by, CancellationToken ct)
    {
        var versions = await _rules.ListByRuleKeyAsync(approved.TenantId, approved.RuleKey, ct);
        foreach (var earlier in versions.Where(v => v.Id != approved.Id && v.TenantId == approved.TenantId && v.IsActive()))
        {
            var target = approved.ChangeKind == PricingRuleChangeKinds.Retire ? PricingRuleStatuses.Retired : PricingRuleStatuses.Superseded;
            var before = earlier.Status;
            earlier.Status = target;
            earlier.UpdatedAt = DateTimeOffset.UtcNow;
            if (await _rules.ReplaceAsync(earlier, earlier.Version, ct))
            {
                await _log.WriteAsync(earlier.TenantId, PricingChangeEntityTypes.PricingRule, earlier.Id, earlier.Version, earlier.RuleKey,
                    target == PricingRuleStatuses.Retired ? PricingChangeActions.Retired : PricingChangeActions.Superseded, by,
                    PricingChangeLogWriter.Diff(("status", before, target)), ct);
            }
            else
            {
                _logger.LogWarning("pricing.rule.close_earlier_conflict RuleKey={RuleKey} Id={Id}", approved.RuleKey, earlier.Id);
            }
        }
    }

    private async Task<ClaimReviewApplyResult> ApplyAsync<T>(IWorkflowApprovalStore<T> store, Guid tenantId, Guid id, Guid workflowInstanceId,
        string outcome, string? completedBy, string? reasonCode, DateTimeOffset completedAt, string inReviewStatus, string draftStatus,
        Func<T, string, CancellationToken, Task<string?>> refusal, Func<T, string, DateTimeOffset, CancellationToken, Task> approve,
        string entityType, CancellationToken ct) where T : EntityBase, IWorkflowApprovable
    {
        if (!ClaimReviewOutcomes.IsValid(outcome))
        {
            return ClaimReviewApplyResult.UnknownOutcome;
        }

        if (outcome == ClaimReviewOutcomes.Approved && string.IsNullOrWhiteSpace(completedBy))
        {
            // the SoD needs the approver: the completion event (which names it) applies the approval
            _logger.LogInformation("pricing.approval.outcome_deferred Id={Id} Instance={Instance} reason=approver_unknown", id, workflowInstanceId);
            return ClaimReviewApplyResult.NoMatchingOpenRound;
        }

        string? storeRefusal = null; // the unique index refused the publication: the next write returns the record to draft
        for (var attempts = 2; attempts > 0; attempts--)
        {
            var record = await store.GetAsync(tenantId, id, ct);
            if (record is null || record.TenantId != tenantId)
            {
                return ClaimReviewApplyResult.NotFound;
            }

            var round = record.OpenRound();
            if (round is null || round.WorkflowInstanceId != workflowInstanceId || record.Status != inReviewStatus)
            {
                return ClaimReviewApplyResult.NoMatchingOpenRound;
            }

            // judged on the record as it is stored, before the round is closed
            var refused = outcome == ClaimReviewOutcomes.Approved ? storeRefusal ?? await refusal(record, completedBy!, ct) : null;
            if (refused == PricingErrors.AccountDataUnavailable)
            {
                // neither published nor returned: the round stays open and the reconcile-on-read applies the outcome later
                _logger.LogWarning("pricing.approval.outcome_deferred Id={Id} Instance={Instance} reason=accounts_unavailable", id, workflowInstanceId);
                return ClaimReviewApplyResult.NoMatchingOpenRound;
            }

            round.Outcome = outcome;
            round.ClosedAt = completedAt;
            round.CompletedBy = completedBy;
            round.ReasonCode = WorkflowApprovalNotes.Clean(reasonCode);
            var decision = outcome switch
            {
                ClaimReviewOutcomes.Approved => WorkflowApprovalDecisions.Approve,
                ClaimReviewOutcomes.Rejected => WorkflowApprovalDecisions.Return,
                _ => null
            };
            if (decision is not null && record.Decisions.All(d => d.RoundNo != round.RoundNo))
            {
                record.Decisions.Add(new RegulatoryTextDecision { RoundNo = round.RoundNo, By = completedBy, Outcome = decision, At = completedAt });
            }

            record.UpdatedAt = DateTimeOffset.UtcNow;
            string action;
            if (refused is not null)
            {
                round.ReasonCode = refused;
                record.Status = draftStatus;
                action = PricingChangeActions.Refused;
                _logger.LogWarning("pricing.approval.outcome_refused Id={Id} Instance={Instance} reason={Reason}", id, workflowInstanceId, refused);
            }
            else if (outcome == ClaimReviewOutcomes.Approved)
            {
                await approve(record, completedBy!, completedAt, ct);
                action = record.Status == PricingRuleStatuses.Retired ? PricingChangeActions.Retired : PricingChangeActions.Published;
            }
            else
            {
                record.Status = draftStatus;
                action = outcome == ClaimReviewOutcomes.Rejected ? PricingChangeActions.Returned : PricingChangeActions.Withdrawn;
            }

            try
            {
                if (!await store.ReplaceAsync(record, record.Version, ct))
                {
                    continue;
                }
            }
            catch (PriceListAlreadyPublishedException ex) when (storeRefusal is null)
            {
                // MOD-0156-FU04 §4.6 — two approvals at the same moment: the event inbox never retries, so it is answered here
                _logger.LogWarning(ex, "pricing.approval.duplicate_key Id={Id} Instance={Instance}", id, workflowInstanceId);
                storeRefusal = PricingErrors.PriceListOverlap;
                attempts = 3;
                continue;
            }

            await _log.WriteAsync(record.TenantId, entityType, record.Id, record.Version,
                record is PricingRule r ? r.RuleKey : (record as PriceList)?.FamilyId, action, completedBy,
                PricingChangeLogWriter.Diff(("status", PriceListStatuses.InReview, record.Status), ("reason", null, round.ReasonCode)), ct);
            if (record is PricingRule activated && activated.Status is PricingRuleStatuses.Active or PricingRuleStatuses.Retired)
            {
                await CloseEarlierVersionsAsync(activated, completedBy!, ct);
            }

            return ClaimReviewApplyResult.Applied;
        }

        _logger.LogWarning("pricing.approval.apply_conflict Id={Id}", id);
        return ClaimReviewApplyResult.NoMatchingOpenRound;
    }

    /// <summary>MOD-0156-FU04 §4.1 — the write that puts a list in review stores, in the same document, the digest of the items it is
    /// sent with; once per round (the decision's own record passes here too, while the list is in review, and keeps it).</summary>
    private sealed class PriceListStore(IPriceListRepository repository, IPriceListItemRepository items) : IWorkflowApprovalStore<PriceList>
    {
        public Task<PriceList?> GetAsync(Guid tenantId, Guid id, CancellationToken ct) => repository.GetByIdAsync(tenantId, id, ct);

        public async Task<bool> ReplaceAsync(PriceList record, int expectedVersion, CancellationToken ct)
        {
            if (record.Status == PriceListStatuses.InReview && record.OpenRound() is { } round && record.SubmittedItems?.RoundNo != round.RoundNo
                && record.Decisions.All(d => d.RoundNo != round.RoundNo))
            {
                record.SubmittedItems = new PriceListSubmittedItems
                {
                    RoundNo = round.RoundNo, Hash = await PriceListItemsDigest.ComputeAsync(items, record, ct)
                };
            }

            return await repository.ReplaceAsync(record, expectedVersion, ct);
        }
    }

    private sealed class PricingRuleStore(IPricingRuleRepository repository) : IWorkflowApprovalStore<PricingRule>
    {
        public Task<PricingRule?> GetAsync(Guid tenantId, Guid id, CancellationToken ct) => repository.GetByIdAsync(tenantId, id, ct);
        public Task<bool> ReplaceAsync(PricingRule record, int expectedVersion, CancellationToken ct) => repository.ReplaceAsync(record, expectedVersion, ct);
    }
}

/// <summary>MOD-0156-FU04 §4.1 — SHA-256 of the live items' ids and versions, in id order. Every write of an item raises its version,
/// so an added, a changed or a removed item changes the digest.</summary>
public static class PriceListItemsDigest
{
    public static async Task<string> ComputeAsync(IPriceListItemRepository items, PriceList list, CancellationToken ct)
        => Of((await items.ListAllAsync(list.TenantId, list.Id, ct)).Where(i => i.TenantId == list.TenantId && !i.IsDeleted));

    public static string Of(IEnumerable<PriceListItem> items)
    {
        var text = new StringBuilder();
        foreach (var item in items.OrderBy(i => i.Id))
        {
            text.Append(item.Id.ToString("N")).Append(':').Append(item.Version.ToString(CultureInfo.InvariantCulture)).Append(';');
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }
}

/// <summary>Reconcile-on-read (the W3 pattern): an open round older than the window is checked against MOD-0023 (caller's
/// token); a finished one is applied through <see cref="PricingApprovalOutcomeApplier"/>. A MOD-0023 problem never breaks a read.</summary>
public sealed class PricingApprovalReconciler
{
    private readonly IClaimWorkflowClient _client;
    private readonly PricingApprovalOutcomeApplier _applier;
    private readonly IPricingApprovalSettings? _settings;
    private readonly TimeProvider _clock;
    private readonly ILogger<PricingApprovalReconciler> _logger;

    public PricingApprovalReconciler(IClaimWorkflowClient client, PricingApprovalOutcomeApplier applier, IPricingApprovalSettings? settings = null,
        TimeProvider? clock = null, ILogger<PricingApprovalReconciler>? logger = null)
    {
        _client = client;
        _applier = applier;
        _settings = settings;
        _clock = clock ?? TimeProvider.System;
        _logger = logger ?? NullLogger<PricingApprovalReconciler>.Instance;
    }

    public async Task<int> ReconcileAsync(Guid tenantId, WorkflowApprovalKind kind, IEnumerable<IWorkflowApprovable> records, CancellationToken ct)
    {
        var cutoff = _clock.GetUtcNow().AddSeconds(-(_settings?.ReconcileAfterSeconds ?? PricingApprovalDefaults.ReconcileAfterSeconds));
        var due = records.Where(r => r.OpenRound() is { } round && round.SubmittedAt <= cutoff).ToList();
        if (due.Count == 0)
        {
            return 0;
        }

        try
        {
            var applied = 0;
            foreach (var chunk in due.Chunk(100))
            {
                var states = await _client.GetInstancesByObjectsAsync(kind.ObjectType, chunk.Select(r => r.Id.ToString("D")).ToList(), ct);
                if (states is null)
                {
                    return applied;
                }

                foreach (var record in chunk)
                {
                    var round = record.OpenRound()!;
                    var state = states.TryGetValue(record.Id.ToString("D"), out var instances)
                        ? instances.FirstOrDefault(i => i.WorkflowInstanceId == round.WorkflowInstanceId)
                        : null;
                    if (state?.Outcome is not { } outcome || !ClaimReviewOutcomes.IsValid(outcome))
                    {
                        continue;
                    }

                    string? approver = null;
                    if (outcome == ClaimReviewOutcomes.Approved)
                    {
                        var tasks = await _client.GetTasksAsync([round.WorkflowInstanceId], ct);
                        approver = tasks?.Where(t => t.WorkflowInstanceId == round.WorkflowInstanceId && !string.IsNullOrWhiteSpace(t.ActionedBy))
                            .OrderByDescending(t => t.CompletedAt ?? DateTimeOffset.MinValue).Select(t => t.ActionedBy).FirstOrDefault();
                    }

                    if (await _applier.ApplyAsync(tenantId, kind.ObjectType, record.Id, round.WorkflowInstanceId, outcome, approver, null,
                            state.CompletedAt ?? _clock.GetUtcNow(), ct) == ClaimReviewApplyResult.Applied)
                    {
                        applied++;
                    }
                }
            }

            return applied;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "pricing.approval.reconcile_failed Kind={Kind}", kind.ObjectType);
            return 0;
        }
    }
}
