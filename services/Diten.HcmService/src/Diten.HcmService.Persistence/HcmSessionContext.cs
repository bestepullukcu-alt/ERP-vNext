using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

/// <summary>The transaction of the running command, shared by the repositories of one scope.</summary>
public sealed class HcmSessionContext
{
    /// <summary>The open session; nothing outside a unit of work.</summary>
    public IClientSessionHandle? Session { get; internal set; }

    /// <summary>For a write: it is refused outside a unit of work instead of being stored without its history.</summary>
    public IClientSessionHandle RequireSession()
        => Session ?? throw new InvalidOperationException("An HCM write needs a unit of work.");
}
