using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Commands;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>MOD-0156-FU03 DL-1 — the pricing world with the write gate, the published countries and distributor accounts.</summary>
internal sealed class RuleScopeWorld : IDisposable
{
    public static readonly Guid Tenant = PricingWorld.Tenant;
    private int _code;

    public RuleScopeWorld(bool writes = true, Action<IServiceCollection>? configure = null)
    {
        Gate.ScopedRuleWritesEnabled = writes;
        P = new PricingWorld(services =>
        {
            services.AddSingleton<IReferenceDataValidator>(Countries);
            services.AddSingleton<IPricingScopedRuleSettings>(Gate);
            configure?.Invoke(services);
        });
    }

    public PricingWorld P { get; }
    public SwitchGate Gate { get; } = new();
    public FakeCountries Countries { get; } = new();
    public DateOnly Today => P.Today;
    public List<PricingRule> Store => P.Rules.Store;

    public void Dispose() => P.Dispose();

    // ── accounts ─────────────────────────────────────────────────────────────────────────────────────────────────

    public Guid Account(string type = "distributor", Guid? parent = null, string? name = null, Guid? tenant = null, bool deleted = false)
    {
        var account = new AccountRow
        {
            TenantId = tenant ?? Tenant, AccountCode = $"ACC-{++_code:D4}", AccountName = name ?? $"Account {_code}", AccountType = type,
            ParentAccountId = parent, CountryRef = "AZ", Status = "active", IsDeleted = deleted
        };
        P.Accounts.Items.Add(account);
        return account.Id;
    }

    public void Link(Guid sub, Guid main) => P.Relationships.Items.Add(new AccountRelationship
    {
        TenantId = Tenant, SourceAccountId = sub, TargetAccountId = main, RelationshipType = SellerResolver.SubDistributorRelationship, Status = "active"
    });

    // ── rules through the pipeline ───────────────────────────────────────────────────────────────────────────────

    public static PricingRuleInput Rule(string? country = null, Guid? distributor = null, string? bearer = null, decimal? soft = 10, decimal? hard = 15,
        DateOnly? from = null, DateOnly? to = null)
        => new(PricingWorld.LeTr, PricingWorld.Sku("TUT"), null, from, to, new PricingPctLimitInput(soft, hard), null, null, null, null, country, distributor, bearer);

    /// <summary>A body as a client that does not know the new fields sends it.</summary>
    public static PricingRuleInput Edit(string? country = null, Guid? distributor = null, string? bearer = null, decimal hard = 20)
        => Rule(country, distributor, bearer, hard: hard) with { LegalEntityId = null, SkuId = null };

    public Task<Response<PricingRuleDto>> Create(PricingRuleInput input) => P.Send(new CreatePricingRuleCommand(input), PricingWorld.Marketing);

    public async Task<PricingRuleDto> Draft(PricingRuleInput input) => Ok(await Create(input));

    public Task<Response<PricingRuleDto>> Update(Guid id, PricingRuleInput input, bool revision = false)
        => P.Send(new UpdatePricingRuleCommand(id, input, revision), PricingWorld.Marketing);

    public Task<Response<PricingRuleDto>> Submit(Guid id) => P.Send(new SubmitPricingRuleCommand(id, null), PricingWorld.Marketing);

    public Task<Response<PricingRuleDto>> Decide(Guid id) => P.Send(new DecidePricingRuleCommand(id, new PricingRuleDecisionInput("approve", null)), PricingWorld.SalesOps);

    public async Task<PricingRuleDto> Approve(Guid id)
    {
        Ok(await Submit(id));
        return Ok(await Decide(id));
    }

    public async Task<PricingRuleDto> Active(PricingRuleInput input) => await Approve((await Draft(input)).Id);

    // ── rules written straight into the store ────────────────────────────────────────────────────────────────────

    /// <summary>An active rule whose key is <paramref name="key"/> (the lower key wins a tie) and whose hard discount limit names it.</summary>
    public PricingRule Seed(int key, decimal hard, string? country = null, Guid? distributor = null, DateOnly? from = null, DateOnly? to = null, string? bearer = null)
    {
        var rule = Entity(key, hard, country, distributor, from, to, bearer);
        Store.Add(rule);
        return rule;
    }

    public static PricingRule Entity(int key, decimal hard, string? country = null, Guid? distributor = null, DateOnly? from = null, DateOnly? to = null,
        string? bearer = null, Guid? tenant = null, string status = PricingRuleStatuses.Active)
        => new()
        {
            TenantId = tenant ?? Tenant, RuleKey = Key(key), RuleVersion = 1, LegalEntityId = PricingWorld.LeTr, SkuId = PricingWorld.Sku("TUT"), SkuCode = "LS-TUT",
            DestinationCountryCode = country, DistributorAccountId = distributor, CostBearer = bearer, ValidFrom = from, ValidTo = to, Status = status,
            MaxDiscountPct = new PricingPctLimit { Hard = hard }, CreatedBy = PricingWorld.Marketing, ActivatedBy = PricingWorld.SalesOps
        };

    public static Guid Key(int n) => new(n, 0, 0, new byte[8]);

    public void SeedPrices() => P.SeedPublishedList(PricingWorld.LeTr, "TR", "TRY", Today.AddDays(-30), PricingWorld.TrPrices, 10m);

    public static EvaluationRequest Request(DateOnly day, string? destination, Guid? distributor, decimal discount = 12m, int quantity = 20)
        => new(Tenant, PricingWorld.LeTr, "TR", day, PriceTiers.PharmacistPurchase, null,
            [new EvaluationLine(1, PricingWorld.Sku("TUT"), quantity, new MfInput(10, 2), discount)], destination, distributor);

    public async Task<EvaluatedLine> Evaluate(string? destination, Guid? distributor, decimal discount = 12m)
        => Assert.Single((await P.Get<IPricingEvaluator>().EvaluateAsync(Request(Today, destination, distributor, discount))).Lines);

    /// <summary>The key number of the rule applied to an order of this destination and distributor; null = no rule.</summary>
    public async Task<int?> Applied(string? destination, Guid? distributor)
        => (await Evaluate(destination, distributor)).Rule is { } rule ? BitConverter.ToInt32(rule.RuleKey.ToByteArray(), 0) : null;

    // ── answers ──────────────────────────────────────────────────────────────────────────────────────────────────

    public static (string, int) Answer<T>(Response<T> response) => (response.Errors?.FirstOrDefault() ?? string.Empty, response.StatusCode);

    public static T Ok<T>(Response<T> response)
    {
        Assert.True(response.IsSuccessful, string.Join(" | ", response.Errors ?? []));
        return response.Data!;
    }

    public void NothingWritten()
    {
        Assert.Empty(Store);
        Assert.Empty(P.Log.Store);
        Assert.Empty(P.Audit.Bodies);
    }

    public IReadOnlyList<PricingFieldChange> Changes(Guid id, string action) => P.Log.Store.Single(e => e.EntityId == id && e.Action == action).Changes;
}

internal sealed class SwitchGate : IPricingScopedRuleSettings
{
    public bool ScopedRuleWritesEnabled { get; set; }
}

/// <summary>The published BRD set <c>country</c> as the Gateway reader answers it: case-insensitive, SetMissing when it cannot be read.</summary>
internal sealed class FakeCountries : IReferenceDataValidator
{
    public HashSet<string> Published { get; } = new(StringComparer.OrdinalIgnoreCase) { "az", "tr", "kz" };
    public bool Missing { get; set; }

    public Task<ReferenceValidationResult> ValidateAsync(string setCode, string value, CancellationToken cancellationToken)
        => Task.FromResult(new ReferenceValidationResult(setCode != "country" || Missing ? ReferenceValidationStatus.SetMissing
            : Published.Contains(value) ? ReferenceValidationStatus.Valid : ReferenceValidationStatus.InvalidValue, setCode, value));
}
