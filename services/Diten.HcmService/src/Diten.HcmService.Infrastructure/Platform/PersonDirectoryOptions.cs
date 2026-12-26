using Microsoft.Extensions.Configuration;

namespace Diten.HcmService.Infrastructure.Platform;

/// <summary>
/// How the service asks the organisation directory, from the section <c>PersonDirectory</c> and the Platform address. The
/// secrets come from the environment; nothing of them is in the code.
/// </summary>
public sealed record PersonDirectoryOptions(
    string? PlatformBaseUrl,
    string? SearchPath,
    string? Audience,
    string? ServiceName,
    string? AuthBaseUrl,
    string? ExpectedIssuer,
    string? ClientId,
    string? ActiveClientSecret,
    string? PreviousClientSecret,
    DateTimeOffset? PreviousClientSecretValidUntilUtc,
    int RefreshSkewSeconds)
{
    public const string Section = "PersonDirectory";

    public static PersonDirectoryOptions From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var section = configuration.GetSection(Section);
        return new PersonDirectoryOptions(
            configuration["PlatformService:BaseUrl"],
            section["SearchPath"],
            section["Audience"],
            section["ServiceName"],
            section["AuthBaseUrl"],
            section["ExpectedIssuer"],
            section["ClientId"],
            section["ActiveClientSecret"],
            section["PreviousClientSecret"],
            section.GetValue<DateTimeOffset?>("PreviousClientSecretValidUntilUtc"),
            section.GetValue("RefreshSkewSeconds", 30));
    }

    /// <summary>Whether the token service can be asked at all.</summary>
    public bool CanAskForToken
        => Root(AuthBaseUrl) && Present(Audience) && Present(ServiceName) && Present(ExpectedIssuer) && Present(ClientId)
           && Present(ActiveClientSecret) && RefreshSkewSeconds is >= 1 and <= 120
           && (PreviousClientSecret is null) == (PreviousClientSecretValidUntilUtc is null);

    public bool CanSearch => Root(PlatformBaseUrl) && Present(SearchPath);

    private static bool Present(string? value) => !string.IsNullOrWhiteSpace(value);

    private static bool Root(string? value)
        => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" && uri.AbsolutePath == "/"
           && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.UserInfo);
}
