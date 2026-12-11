namespace Diten.MdmService.Infrastructure.Workflow;

/// <summary>
/// Single source of truth for the delegated maker token size budget shared by the two sides that must agree:
/// <see cref="HttpContextProductIdentityDelegatedTokenAccessor"/> (reads the caller's session token) and
/// <see cref="PlatformProductIdentityWorkflowClient"/> (forwards it to Platform). Keeping one constant stops the two
/// limits from silently diverging.
///
/// <para>48 KB: a live Admin session token is ~31 KB; Platform and MDM accept up to 64 KB of header bytes in total,
/// so 48 KB leaves room for the service token and the other headers. Platform imposes no separate limit of its own.</para>
/// </summary>
public static class ProductIdentityDelegatedTokenLimits
{
    public const int MaxTokenBytes = 48 * 1024;
}
