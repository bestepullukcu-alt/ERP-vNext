using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;

/// <summary>
/// The pure rules of a channel (pack §4.2, §8.2, §12): the name, the v1.0 type gate, the state machine Open ⇄ Closed, the API settings
/// (timeout, the outbound URL and its SSRF shape check) and which secret names a channel may reference. No I/O — the DNS check of the
/// outbound host belongs to the sender (DL-5).
/// </summary>
public static partial class ThirdPartyChannelRules
{
    public const int MinNameLength = 2;
    public const int MaxNameLength = 80;
    public const int MinTimeoutSeconds = 5;
    public const int MaxTimeoutSeconds = 120;
    public const int MaxUrlLength = 500;
    public const int InboundKeyIdLength = 26;

    /// <summary>Crockford base32 (no I, L, O, U) — the alphabet of the server-generated inbound key id.</summary>
    public const string InboundKeyIdAlphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    public const string SecretApiKey = "ApiKey";
    public const string SecretOAuthClientSecret = "OAuthClientSecret";
    public const string SecretInboundSigningSecret = "InboundSigningSecret";

    /// <summary>The trimmed name when it is 2..80 characters; otherwise null.</summary>
    public static string? Name(string? raw)
    {
        var trimmed = raw?.Trim();
        return trimmed is { Length: >= MinNameLength and <= MaxNameLength } ? trimmed : null;
    }

    /// <summary>v1.0 creates API channels only (pack §2.1, F-11): File is DL-10, Edi is DL-11.</summary>
    public static bool IsEnabled(ThirdPartyChannelType type) => type == ThirdPartyChannelType.Api;

    public static bool CanClose(ThirdPartyChannelStatus status) => status == ThirdPartyChannelStatus.Open;

    public static bool CanOpen(ThirdPartyChannelStatus status) => status == ThirdPartyChannelStatus.Closed;

    public static bool IsTimeout(int seconds) => seconds is >= MinTimeoutSeconds and <= MaxTimeoutSeconds;

    public static bool IsInboundKeyId(string? value) => value is not null && InboundKeyId().IsMatch(value);

    /// <summary>The secret names a channel of this type and authentication may reference (pack §4.2), in display order.</summary>
    public static IReadOnlyList<string> SecretNames(ThirdPartyChannelType type, ThirdPartyAuthType? authType)
        => type != ThirdPartyChannelType.Api || authType is null ? []
            : authType == ThirdPartyAuthType.ApiKey ? [SecretApiKey, SecretInboundSigningSecret]
            : [SecretOAuthClientSecret, SecretInboundSigningSecret];

    /// <summary>
    /// null = an acceptable outbound base URL; otherwise what is wrong. Accepted: an absolute <c>https://</c> URL without user info, whose
    /// host is neither <c>localhost</c> nor a literal private / local IP address (loopback, RFC 1918, link-local, CGNAT, unique-local, the
    /// unspecified address). A host NAME is not resolved here.
    /// </summary>
    public static string? OutboundUrlError(string? raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value)) return "outboundBaseUrl is required.";
        if (value.Length > MaxUrlLength) return $"outboundBaseUrl must be at most {MaxUrlLength} characters.";
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            || !value.StartsWith("https://", StringComparison.Ordinal))
            return "outboundBaseUrl must be an absolute https:// URL.";
        if (!string.IsNullOrEmpty(uri.UserInfo)) return "outboundBaseUrl must not carry user information.";
        if (!string.IsNullOrEmpty(uri.Fragment)) return "outboundBaseUrl must not carry a fragment.";
        return IsLocalHost(uri) ? "outboundBaseUrl must not point to a private or local address." : null;
    }

    private static bool IsLocalHost(Uri uri)
    {
        var host = uri.IdnHost.TrimEnd('.');
        if (host.Length == 0) return true;
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase)) return true;
        if (uri.HostNameType is not (UriHostNameType.IPv4 or UriHostNameType.IPv6)) return false;
        return !IPAddress.TryParse(host.Trim('[', ']'), out var address) || IsPrivate(address);
    }

    /// <summary>Is the literal address one a tenant must not make the service call?</summary>
    public static bool IsPrivate(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        if (IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) || address.Equals(IPAddress.Broadcast)) return true;
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var b = address.GetAddressBytes();
            return b[0] == 10 || b[0] == 0 || (b[0] == 172 && b[1] is >= 16 and <= 31) || (b[0] == 192 && b[1] == 168) || (b[0] == 169 && b[1] == 254)
                   || (b[0] == 100 && b[1] is >= 64 and <= 127) || b[0] >= 224;
        }

        if (address.AddressFamily != AddressFamily.InterNetworkV6) return true;
        var v6 = address.GetAddressBytes();
        return address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6Multicast || (v6[0] & 0xFE) == 0xFC;
    }

    [GeneratedRegex("^[0-9A-HJKMNP-TV-Z]{26}$")]
    private static partial Regex InboundKeyId();
}

/// <summary>The pure rules of a mapping (pack §4.3, §12): the partner value, the fixed stock-status list and the state machine.</summary>
public static class ThirdPartyMappingRules
{
    public const int MinPartnerValueLength = 1;
    public const int MaxPartnerValueLength = 64;

    /// <summary>Our stock statuses a StockStatus mapping may name (the ledger's own list).</summary>
    public static readonly IReadOnlyList<string> StockStatuses = Enum.GetNames<StockStatus>();

    /// <summary>The trimmed partner value when it is 1..64 characters; otherwise null.</summary>
    public static string? PartnerValue(string? raw)
    {
        var trimmed = raw?.Trim();
        return trimmed is { Length: >= MinPartnerValueLength and <= MaxPartnerValueLength } ? trimmed : null;
    }

    public static bool IsStockStatus(string? value) => value is not null && StockStatuses.Contains(value, StringComparer.Ordinal);

    /// <summary>Only an active mapping can be edited or deactivated; Inactive is final.</summary>
    public static bool CanChange(ThirdPartyMappingStatus status) => status == ThirdPartyMappingStatus.Active;
}
