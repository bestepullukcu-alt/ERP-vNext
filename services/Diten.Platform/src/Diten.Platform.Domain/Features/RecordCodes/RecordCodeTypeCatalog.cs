using Diten.Platform.Domain.Enums.RecordCodes;

namespace Diten.Platform.Domain.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 §4.4 (K-12 b) — the record types the shared service issues: every AUTOMATIC row of RCS-001 §3 (with
/// <c>AGR</c> in place of <c>CTR</c>, K-7), <c>PLN</c> (§5.3) and, from DL-3 (Q-8 A), <c>TTY</c> — the İKİSİ DE type the
/// engine is measured with. A test pins every row and its class to the rule file. Anything else — the KALSIN types, the
/// İKİSİ DE types no slice has bound yet (<c>PFL</c>, <c>PRG</c>, <c>PRJ</c>, <c>INI</c>, <c>INV</c>), the old <c>CTR</c>,
/// WMS types not yet in §3 — is unknown (422).
///
/// <para><see cref="RecordCodeTypeDefinition.AllowedCaller"/> is the audit source-service name of the only consumer that
/// may ask for the type. <c>ORG</c> / <c>POS</c> (DL-2, A-8 = LegalEntity, K-15) are asked for by <c>Diten.Platform</c>
/// itself through the in-process port only: no HTTP credential binding carries them, so the internal endpoint still
/// answers 403 (contract 1.0.0 §6). <c>PLN</c> has no tenant caller (403); from DL-4 its
/// <see cref="RecordCodeTypeDefinition.PlatformBinding"/> opens the tenant-less Platform arm to the in-process port only. <c>TTY</c> (DL-3, Group only) is asked for by
/// <c>Diten.Platform</c> through the İKİSİ DE engine's in-process port only; over HTTP it is 403 as well.</para>
/// </summary>
public static class RecordCodeTypeCatalog
{
    private const string FinanceTreasury = "Diten.FinanceTreasuryService";
    private const string Mdm = "Diten.MdmService";
    private const string Platform = "Diten.Platform";

    public static IReadOnlyList<RecordCodeTypeDefinition> All { get; } =
    [
        new("ORG", "Organizasyon Birimi", "OTOMATİK", "MOD-0288", [RecordCodePrefixScope.LegalEntity], Platform,
            "platform.organization-units.create"),
        new("POS", "Pozisyon (kadro)", "OTOMATİK", "MOD-0288", [RecordCodePrefixScope.LegalEntity], Platform,
            "platform.positions.create"),
        new("PAY", "Ödeme Partisi", "OTOMATİK", "MOD-0126", [RecordCodePrefixScope.LegalEntity], FinanceTreasury,
            "finance-treasury.payment-batches.create"),
        new("APD", "AP Belgesi", "OTOMATİK", "MOD-0119", [RecordCodePrefixScope.LegalEntity], FinanceTreasury,
            "finance-treasury.ap-invoices.create"),
        new("ARI", "AR Alacak Faturası", "OTOMATİK", "MOD-0120", [RecordCodePrefixScope.LegalEntity], FinanceTreasury,
            "finance-treasury.receivable-invoices.create"),
        new("CPS", "Nakit Pozisyonu Anlık Görüntüsü", "OTOMATİK", "MOD-0124", [RecordCodePrefixScope.LegalEntity], FinanceTreasury,
            "finance-treasury.cash-positions.create"),
        new("CTP", "Nakit Eşik Politikası", "OTOMATİK", "MOD-0124", [RecordCodePrefixScope.LegalEntity], FinanceTreasury,
            "finance-treasury.cash-position-threshold-policies.create"),
        new("BNK", "Banka", "OTOMATİK", "MOD-0289", [RecordCodePrefixScope.Group], Mdm, "mdm.banks.create"),
        new("BAC", "Banka Hesabı", "OTOMATİK", "MOD-0289", [RecordCodePrefixScope.LegalEntity, RecordCodePrefixScope.Group], Mdm,
            "mdm.bank-accounts.create"),
        new("AGR", "Sözleşme", "OTOMATİK", "MOD-0217", [RecordCodePrefixScope.LegalEntity], Mdm, "mdm.contracts.create"),
        new("BPT", "İş Ortağı", "OTOMATİK", "MOD-0049-FU01", [RecordCodePrefixScope.Group], Mdm, "mdm.business-partners.create"),
        new("PLN", "Abonelik Planı", "İKİSİ DE", "Platform", [RecordCodePrefixScope.Platform], null, null,
            new RecordCodePlatformBinding(Platform, "platform.subscription-plans.create")),
        new("TTY", "Görev Türü", "İKİSİ DE", "MOD-0024", [RecordCodePrefixScope.Group], Platform,
            "platform.tasks.task-types.manage")
    ];

    private static readonly IReadOnlyDictionary<string, RecordCodeTypeDefinition> ByType =
        All.ToDictionary(definition => definition.RecordType, StringComparer.Ordinal);

    public static bool TryGet(string recordType, out RecordCodeTypeDefinition definition)
    {
        if (recordType is not null && ByType.TryGetValue(recordType, out var found))
        {
            definition = found;
            return true;
        }

        definition = null!;
        return false;
    }
}

public sealed record RecordCodeTypeDefinition(
    string RecordType,
    string Name,
    string Class,
    string OwnerModule,
    IReadOnlyList<RecordCodePrefixScope> AllowedScopes,
    string? AllowedCaller,
    string? RequiredPermission,
    RecordCodePlatformBinding? PlatformBinding = null)
{
    public bool Allows(RecordCodePrefixScope scope) => AllowedScopes.Contains(scope);
}

/// <summary>
/// DL-4 §4.4 (Q-18 A, Q-19 A) — the tenant-less Platform arm of a type: the only in-process caller and the key of the consumer
/// action that creates the record. Filled for <c>PLN</c> alone; <see cref="RecordCodeTypeDefinition.AllowedCaller"/> and
/// <see cref="RecordCodeTypeDefinition.RequiredPermission"/> stay <c>null</c> there, so no tenant caller and no HTTP
/// credential ever reaches the type.
/// </summary>
public sealed record RecordCodePlatformBinding(string Caller, string RequiredPermission);
