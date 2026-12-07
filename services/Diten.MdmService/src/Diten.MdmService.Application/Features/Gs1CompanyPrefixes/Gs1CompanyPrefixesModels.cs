using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes;

/// <summary>MOD-0290-FU07 DL-1 — a GS1 company prefix as the screen and the contract read it.</summary>
public sealed record Gs1CompanyPrefixView(
    Guid Id, string Prefix, string Status, DateTimeOffset ValidFrom, DateTimeOffset? RetiredAt, int Version, bool IsReplay)
{
    public static Gs1CompanyPrefixView Of(Gs1CompanyPrefix prefix, bool replay = false) => new(
        prefix.Id, prefix.Prefix, prefix.Status.ToString(), prefix.ValidFrom, prefix.RetiredAt, prefix.Version, replay);
}

public sealed record AddGs1CompanyPrefixRequest(string? Prefix);

public sealed record RetireGs1CompanyPrefixRequest(int? ExpectedVersion);
