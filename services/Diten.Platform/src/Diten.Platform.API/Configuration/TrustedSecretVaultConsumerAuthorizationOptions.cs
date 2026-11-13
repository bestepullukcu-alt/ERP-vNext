namespace Diten.Platform.API.Configuration;

/// <summary>
/// MOD-0012-FU01 §8.3 — the CLOSED list of tenant secret vault consumers. Each entry is checked at start-up against a set
/// fixed in code (<c>TrustedSecretVaultConsumerAuthorizationOptionsValidator.AllowedConsumers</c>); configuration alone can
/// never add a consumer or a name. An empty list is valid: the surface then refuses every caller (403) and the Platform
/// starts without a KEK.
/// <para>No secret lives here: only the Auth-issued client id (the service token's <c>sub</c>).</para>
/// </summary>
public sealed class TrustedSecretVaultConsumerAuthorizationOptions
{
    public const string SectionName = "TrustedSecretVaultConsumerAuthorization";
    public const int MaximumEntries = 16;

    public List<TrustedSecretVaultConsumerEntry> Entries { get; set; } = [];
}

/// <summary>One consumer module's entry. One entry per module, one module per client id.</summary>
public sealed class TrustedSecretVaultConsumerEntry
{
    public string ConsumerModule { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public List<string> AllowedNames { get; set; } = [];

    /// <summary><c>Required</c> or <c>Forbidden</c>.</summary>
    public string LegalEntity { get; set; } = string.Empty;

    public string DelegatedPermission { get; set; } = string.Empty;
    public List<string> VerificationGraceNames { get; set; } = [];
}
