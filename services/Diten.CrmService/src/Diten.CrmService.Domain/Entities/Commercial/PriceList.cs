namespace Diten.CrmService.Domain.Entities.Commercial;

/// <summary>
/// WP-VW-W6 W6-BE-b — MOD-0156 §4.1: a price list of one selling legal entity × country × currency. Its items live in their
/// own collection (<see cref="PriceListItem"/>). Approved through ONE MOD-0023 round at a time (four eyes, D13); once
/// <c>published</c> neither the list nor its items change — a change is a new version (a new draft).
/// <para>The phase of a published list (planned / in force / past) is DERIVED at read time from the day and the other
/// published lists of the same (legal entity, country): no scheduler, no write when a list comes into force (§4.1.2).</para>
/// <para>MOD-0156-FU04 — a list belongs to our company (<see cref="SellerAccountId"/> null) or to a distributor / depot
/// account. The FU04 members are stored only when they have a value: the class maps are strict, an older service version
/// could not read a document that carries them.</para>
/// </summary>
public sealed class PriceList : EntityBase, IWorkflowApprovable
{
    public string Name { get; set; } = string.Empty;

    /// <summary>The selling legal entity (MDM) and its snapshot at creation.</summary>
    public Guid LegalEntityId { get; set; }
    public string? LegalEntityName { get; set; }
    public string? LegalEntityCode { get; set; }

    /// <summary>MOD-0156-FU04 §4.1 — the owner of the list: null = our company, else the distributor / depot account. Fixed
    /// after the creation.</summary>
    public Guid? SellerAccountId { get; set; }

    /// <summary>The owner's name and code at the creation.</summary>
    public string? SellerAccountName { get; set; }
    public string? SellerAccountCode { get; set; }

    /// <summary>The distributor that sells through <see cref="SellerAccountId"/> (itself, or the depot's distributor). Found by
    /// the server at every write of the draft, fixed by the publication; never read from a request.</summary>
    public Guid? DistributorAccountId { get; set; }

    /// <summary><see cref="PriceListEntryOrigins"/>: whose side entered the prices. Null (an older list) = own team.</summary>
    public string? EntryOrigin { get; set; }

    /// <summary>Everyone who entered, changed or removed a price of this list: none of them decides on it. Null (an older
    /// list) = only the author, the last editor and the submitter are known.</summary>
    public List<string>? ContributorIds { get; set; }

    /// <summary>What was sent for approval; null = sent before MOD-0156-FU04 (not compared).</summary>
    public PriceListSubmittedItems? SubmittedItems { get; set; }

    /// <summary>The legal entity's country (MDM <c>LegalEntity.CountryCode</c>), or the owner account's country
    /// (MOD-0156-FU04 §4.2); never chosen by hand.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>ISO 4217.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary><see cref="PriceListKinds"/>.</summary>
    public string Kind { get; set; } = PriceListKinds.Company;

    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }

    /// <summary><see cref="PriceListStatuses"/>.</summary>
    public string Status { get; set; } = PriceListStatuses.Draft;

    /// <summary>The list family (the first version's id): versions 1, 2, … share it.</summary>
    public Guid FamilyId { get; set; }
    public int ListVersion { get; set; } = 1;
    public Guid? PreviousPriceListId { get; set; }
    public Guid? SourceImportId { get; set; }
    public int ItemCount { get; set; }

    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public string? PublishedBy { get; set; }

    public List<ClaimReviewRound> ReviewRounds { get; set; } = new();
    public List<RegulatoryTextDecision> Decisions { get; set; } = new();

    public bool IsDraft() => Status == PriceListStatuses.Draft;
    public bool IsPublished() => Status == PriceListStatuses.Published;

    /// <summary>Whether two lists compete for the same days (§4.3): our company's lists by (legal entity, country); an
    /// account's lists by (legal entity, owner, distributor) — the country is not part of it, and a depot that moved to
    /// another distributor starts a new series.</summary>
    public bool SharesKeyWith(PriceList other)
        => TenantId == other.TenantId && LegalEntityId == other.LegalEntityId && SellerAccountId == other.SellerAccountId
           && (SellerAccountId is null ? CountryCode == other.CountryCode : DistributorAccountId == other.DistributorAccountId);

    /// <summary>Records the person who saves an existing draft. A draft from before the field existed first gets its last editor
    /// (else its author), whom this save would otherwise erase; a script is not a person. Call before UpdatedBy is set.</summary>
    public void AddEditor(string? userId)
    {
        if (ContributorIds is null)
        {
            var last = string.IsNullOrWhiteSpace(UpdatedBy) ? CreatedBy : UpdatedBy;
            if (last?.TrimStart().StartsWith("script:", StringComparison.OrdinalIgnoreCase) != true)
            {
                AddContributor(last);
            }
        }

        AddContributor(userId);
    }

    /// <summary>Records a person who touched the prices (once).</summary>
    public void AddContributor(string? userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        ContributorIds ??= new List<string>();
        if (!ContributorIds.Contains(userId.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            ContributorIds.Add(userId.Trim());
        }
    }
}

/// <summary>MOD-0156-FU04 §4.1 — the items as they were sent in one approval round: a digest of their ids and versions.</summary>
public sealed class PriceListSubmittedItems
{
    public int RoundNo { get; set; }
    public string Hash { get; set; } = string.Empty;
}

/// <summary>MOD-0156-FU04 §4.1 — which side entered the prices of a list.</summary>
public static class PriceListEntryOrigins
{
    public const string OwnTeam = "own-team";

    /// <summary>Written only by the publication step of MOD-0156-FU05.</summary>
    public const string Seller = "seller";
}

public static class PriceListKinds
{
    public const string Official = "official";
    public const string Company = "company";

    public static readonly IReadOnlyList<string> All = new[] { Official, Company };
}

public static class PriceListStatuses
{
    public const string Draft = "draft";
    public const string InReview = "in_review";
    public const string Published = "published";
    public const string Discarded = "discarded";

    public static readonly IReadOnlyList<string> All = new[] { Draft, InReview, Published, Discarded };
}

/// <summary>The derived phase of a published list (§4.1.1); the badges of screen D.</summary>
public static class PriceListPhases
{
    public const string Planned = "planned";
    public const string InForce = "in-force";
    public const string Past = "past";

    /// <summary>MOD-0156-FU04 §4.3 — an account's last started list whose own end has passed: it is used until a newer one starts.</summary>
    public const string ExpiredInUse = "expired-in-use";

    /// <summary>MOD-0156-FU04 §4.3 — the owner's distributor is no longer the one the list was published for: not used.</summary>
    public const string SellerChanged = "seller-changed";

    public static readonly IReadOnlyList<string> All = new[] { Planned, InForce, Past, ExpiredInUse, SellerChanged };
}

/// <summary>The price tiers (§4.1, D11): depot, pharmacist purchase (the default), public.</summary>
public static class PriceTiers
{
    public const string Depot = "depot";
    public const string PharmacistPurchase = "pharmacist-purchase";
    public const string Public = "public";

    public static readonly IReadOnlyList<string> All = new[] { Depot, PharmacistPurchase, Public };
}
