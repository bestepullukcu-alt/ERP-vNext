using Diten.Platform.Domain.Enums;

namespace Diten.Platform.Application.Features.Audit;

public static class TrustedSourceAuditIntentOperationMap
{
    private static readonly IReadOnlyDictionary<(string AggregateType, string Operation), (string EntityType, AuditOperation Operation)> Mappings =
        new Dictionary<(string, string), (string, AuditOperation)>
        {
            [("ProductAbbreviation", "ProductAbbreviationAllocationRequested")] = ("ProductAbbreviation", AuditOperation.Create),
            [("ProductAbbreviation", "ProductAbbreviationAllocationApproved")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationAllocationRejected")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationAllocationCancelled")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationCorrectionRequested")] = ("ProductAbbreviation", AuditOperation.Create),
            [("ProductAbbreviation", "ProductAbbreviationCorrectionApproved")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationCorrectionRejected")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationCorrectionCancelled")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationRetirementRequested")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("ProductAbbreviation", "ProductAbbreviationRetirementApproved")] = ("ProductAbbreviation", AuditOperation.Deactivate),
            [("ProductAbbreviation", "ProductAbbreviationRetirementRejected")] = ("ProductAbbreviation", AuditOperation.LifecycleTransition),
            [("CodeReservation", "CodeReserved")] = ("CodeReservation", AuditOperation.Create),
            [("CodeReservation", "CodeConsumed")] = ("CodeReservation", AuditOperation.Update),
            [("CodeReservation", "CodeBindingConfirmed")] = ("CodeReservation", AuditOperation.Update),
            [("CodeReservation", "CodeBurned")] = ("CodeReservation", AuditOperation.Deactivate),
            [("GlobalProduct", "GlobalProductDraftCreated")] = ("GlobalProduct", AuditOperation.Create),
            [("GlobalProduct", "GlobalProductDraftUpdated")] = ("GlobalProduct", AuditOperation.Update),
            [("GlobalProduct", "GlobalProductIdentitySubmitted")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductIdentityApproved")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductIdentityRejected")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductIdentityApprovalWithdrawn")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductIdentityRetired")] = ("GlobalProduct", AuditOperation.Deactivate),
            [("GlobalProduct", "GlobalProductCorrectionRequested")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductCorrectionApplied")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductCorrectionRejected")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductCorrectionManualReconciliationRequired")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductRetirementRequested")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductRetirementRejected")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductRetirementManualReconciliationRequired")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            // MDM BL-552 (additions only): a correction / retirement request that ENDED (its lock given back), and an
            // identity approval closed without an applicable decision (the product a draft again).
            [("GlobalProduct", "GlobalProductCorrectionEnded")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductRetirementEnded")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            [("GlobalProduct", "GlobalProductIdentityDecisionNotApplicable")] = ("GlobalProduct", AuditOperation.LifecycleTransition),
            // MDM MOD-0290-FU05 slice 2 (XMC-001, owner-approved 2026-10-15): an approved Global Product's brand changed.
            [("GlobalProduct", "GlobalProductBrandChanged")] = ("GlobalProduct", AuditOperation.Update),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionDraftCreated")] = ("ProductDefinitionRevision", AuditOperation.Create),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentitySubmitted")] = ("ProductDefinitionRevision", AuditOperation.LifecycleTransition),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentityApproved")] = ("ProductDefinitionRevision", AuditOperation.LifecycleTransition),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentityRejected")] = ("ProductDefinitionRevision", AuditOperation.LifecycleTransition),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentityApprovalWithdrawn")] = ("ProductDefinitionRevision", AuditOperation.LifecycleTransition),
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentityRetired")] = ("ProductDefinitionRevision", AuditOperation.Deactivate),
            [("Gsku", "GskuDraftCreated")] = ("Gsku", AuditOperation.Create),
            [("Gsku", "GskuDraftUpdated")] = ("Gsku", AuditOperation.Update),
            [("Gsku", "GskuIdentitySubmitted")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuIdentityApproved")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuIdentityRejected")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuIdentityApprovalWithdrawn")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuCorrectionRequested")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuCorrectionApplied")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuCorrectionRejected")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuCorrectionManualReconciliationRequired")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuRetirementRequested")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuRetirementRejected")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuRetirementManualReconciliationRequired")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuIdentityRetired")] = ("Gsku", AuditOperation.Deactivate),
            // WP-MDM-GSKU-ACCEPT-01 FIX1: the engine approved the pair and MDM could not apply it (back to draft).
            [("ProductDefinitionRevision", "ProductDefinitionRevisionIdentityDecisionNotApplicable")] = ("ProductDefinitionRevision", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuIdentityDecisionNotApplicable")] = ("Gsku", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodDraftCreated")] = ("FinishedGood", AuditOperation.Create),
            [("FinishedGood", "FinishedGoodIdentitySubmitted")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodIdentityApproved")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodIdentityRejected")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodIdentityRetired")] = ("FinishedGood", AuditOperation.Deactivate),
            [("FinishedGood", "FinishedGoodDraftCancelled")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodIdentityApprovalWithdrawn")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodRetirementRequested")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodRetirementRejected")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("FinishedGood", "FinishedGoodRetirementCancelled")] = ("FinishedGood", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuDraftCreated")] = ("Lsku", AuditOperation.Create),
            [("Lsku", "LskuIdentitySubmitted")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuIdentityApproved")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuIdentityRejected")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuIdentityRetired")] = ("Lsku", AuditOperation.Deactivate),
            [("Lsku", "LskuIdentityApprovalWithdrawn")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuRetirementRequested")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuRetirementRejected")] = ("Lsku", AuditOperation.LifecycleTransition),
            // WP-MDM-LSKU-ACCEPT-01 FIX1: the LSKU's new ends (a draft cancelled, a submit abandoned before any start, a
            // decision not applicable, a retirement request ended with its lock given back) and the operator repair
            // of a leaked GSKU child-creation admission.
            [("Lsku", "LskuDraftCancelled")] = ("Lsku", AuditOperation.Delete),
            [("Lsku", "LskuIdentitySubmitAbandoned")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuIdentityDecisionNotApplicable")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Lsku", "LskuRetirementManualReconciliationRequired")] = ("Lsku", AuditOperation.LifecycleTransition),
            [("Gsku", "GskuChildCreationAdmissionReleased")] = ("Gsku", AuditOperation.Update),
            [("ProductLegalEntityScopePolicy", "ProductLegalEntityScopePolicyCreated")] = ("ProductLegalEntityScopePolicy", AuditOperation.Create),
            [("ProductLegalEntityScopePolicy", "ProductLegalEntityScopePolicyReplaced")] = ("ProductLegalEntityScopePolicy", AuditOperation.Update),
            [("ProductLegalEntityScopePolicy", "ProductLegalEntityScopePolicyEnded")] = ("ProductLegalEntityScopePolicy", AuditOperation.Deactivate),
            [("ProductLegalEntityScopeRolloutState", "ProductLegalEntityScopeEnforcementActivated")] = ("ProductLegalEntityScopeRolloutState", AuditOperation.Activate),
            // MOD-0289 DL-1 (P-12, D142/D143): bank / branch master
            [("Bank", "BankCreated")] = ("Bank", AuditOperation.Create),
            [("Bank", "BankUpdated")] = ("Bank", AuditOperation.Update),
            [("Bank", "BankActivated")] = ("Bank", AuditOperation.Activate),
            [("Bank", "BankDeactivated")] = ("Bank", AuditOperation.Deactivate),
            [("Bank", "BankDeleted")] = ("Bank", AuditOperation.Delete),
            [("BankBranch", "BankBranchCreated")] = ("BankBranch", AuditOperation.Create),
            [("BankBranch", "BankBranchUpdated")] = ("BankBranch", AuditOperation.Update),
            [("BankBranch", "BankBranchActivated")] = ("BankBranch", AuditOperation.Activate),
            [("BankBranch", "BankBranchDeactivated")] = ("BankBranch", AuditOperation.Deactivate),
            [("BankBranch", "BankBranchDeleted")] = ("BankBranch", AuditOperation.Delete),
            [("ProductLegalEntityScopeRolloutState", "ProductLegalEntityScopeEnforcementSuspended")] = ("ProductLegalEntityScopeRolloutState", AuditOperation.Suspend)
        };

    /// <summary>Every source operation name this map accepts, whatever its aggregate — what the cross-service guard
    /// (<c>TrustedSourceAuditOperationCoverageTests</c>) holds MDM's own operation list against.</summary>
    public static IReadOnlySet<string> MappedOperationNames { get; } =
        Mappings.Keys.Select(key => key.Operation).ToHashSet(StringComparer.Ordinal);

    public static bool TryMap(
        string aggregateType,
        string operation,
        out string entityType,
        out AuditOperation mappedOperation)
    {
        if (Mappings.TryGetValue((aggregateType, operation), out var mapping))
        {
            entityType = mapping.EntityType;
            mappedOperation = mapping.Operation;
            return true;
        }

        entityType = string.Empty;
        mappedOperation = AuditOperation.Unknown;
        return false;
    }
}
