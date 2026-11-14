using Diten.InventoryService.Domain.Entities;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

/// <summary>
/// The idempotency record of a MOD-0179 management write (pack §3, §4.8, §8.1). Insert-only, written in the command's own transaction: a
/// failed command leaves none. It carries NO secret: v1.0 requests never contain a secret value, and <see cref="ResponseBody"/> is the
/// answer's stored shape, which has no member for one.
/// </summary>
public sealed class ThirdPartyCommandRequest : EntityBase
{
    /// <summary>The 3PL-BUNDLE operationId (e.g. <c>createThirdPartyPartner</c>).</summary>
    public string RequestOp { get; set; } = string.Empty;

    public Guid ActorUserId { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    public string RequestFingerprint { get; set; } = string.Empty;

    public Guid? TargetId { get; set; }

    public int ResponseStatus { get; set; }

    public string ResponseBody { get; set; } = string.Empty;
}
