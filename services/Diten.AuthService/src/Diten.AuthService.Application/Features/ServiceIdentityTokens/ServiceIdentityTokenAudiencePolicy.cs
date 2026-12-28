namespace Diten.AuthService.Application.Features.ServiceIdentityTokens;

public static class ServiceIdentityTokenAudiencePolicy
{
    public const string MdmServiceName = "Diten.MDM";
    // MOD-0033-FU03 DL-1 (decisions 02 #5): the clients that read MDM reference data on their own authority.
    public const string ManufacturingServiceName = "Diten.Manufacturing";
    public const string SupplyChainServiceName = "Diten.SupplyChain";
    public const string GoalServiceName = "Diten.GOAL";
    // MOD-0033-FU05 DL-1: Platform reads MDM reference data; WHICH data is limited by MDM's allow list, not here.
    public const string PlatformServiceName = "Diten.Platform";

    public const string TrustedAuditSourceIngest = "TRUSTED_AUDIT_SOURCE_INGEST";
    public const string TrustedWorkflowConsumer = "TRUSTED_WORKFLOW_CONSUMER";
    public const string TrustedReferenceDataConsumer = "TRUSTED_REFERENCE_DATA_CONSUMER";
    // MOD-0033-FU03 DL-1: the first audience whose receiver is MDM (one audience = one receiver).
    public const string TrustedMdmReferenceConsumer = "TRUSTED_MDM_REFERENCE_CONSUMER";
    // MOD-0033-FU04 DL-1 (decisions 02 K-1, 03 K-2): the audience whose receiver is Procurement; only Diten.SupplyChain.
    public const string TrustedSupplierEligibilityConsumer = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";

    public static bool IsAllowedAudience(string audience) =>
        string.Equals(audience, TrustedAuditSourceIngest, StringComparison.Ordinal)
        || string.Equals(audience, TrustedWorkflowConsumer, StringComparison.Ordinal)
        || string.Equals(audience, TrustedReferenceDataConsumer, StringComparison.Ordinal)
        || string.Equals(audience, TrustedMdmReferenceConsumer, StringComparison.Ordinal)
        || string.Equals(audience, TrustedSupplierEligibilityConsumer, StringComparison.Ordinal);

    /// <summary>
    /// The closed, exact pair table: no wildcard, prefix, case folding or configuration-driven extension. Adding a
    /// client is a code change with its own approval (MOD-0033-FU03 D-5).
    /// </summary>
    public static bool IsAllowedPair(string serviceName, string audience) =>
        IsPair(serviceName, audience, MdmServiceName, TrustedAuditSourceIngest)
        || IsPair(serviceName, audience, MdmServiceName, TrustedWorkflowConsumer)
        || IsPair(serviceName, audience, MdmServiceName, TrustedReferenceDataConsumer)
        || IsPair(serviceName, audience, ManufacturingServiceName, TrustedMdmReferenceConsumer)
        || IsPair(serviceName, audience, SupplyChainServiceName, TrustedMdmReferenceConsumer)
        || IsPair(serviceName, audience, GoalServiceName, TrustedMdmReferenceConsumer)
        || IsPair(serviceName, audience, SupplyChainServiceName, TrustedSupplierEligibilityConsumer)
        || IsPair(serviceName, audience, PlatformServiceName, TrustedMdmReferenceConsumer);

    public static bool TryResolveIdentityAudience(string? persistedAudience, out string audience)
    {
        if (string.IsNullOrEmpty(persistedAudience))
        {
            audience = TrustedAuditSourceIngest;
            return true;
        }

        if (IsAllowedAudience(persistedAudience))
        {
            audience = persistedAudience;
            return true;
        }

        audience = string.Empty;
        return false;
    }

    private static bool IsPair(string serviceName, string audience, string allowedService, string allowedAudience) =>
        string.Equals(serviceName, allowedService, StringComparison.Ordinal)
        && string.Equals(audience, allowedAudience, StringComparison.Ordinal);
}
