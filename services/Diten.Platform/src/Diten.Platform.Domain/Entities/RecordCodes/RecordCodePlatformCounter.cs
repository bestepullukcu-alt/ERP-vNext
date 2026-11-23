using Diten.Platform.Common.Persistence;

namespace Diten.Platform.Domain.Entities.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 §4.6 (Q-18 A) — the counter of one tenant-less (Platform) record type, e.g. <c>PLN</c>. A
/// <see cref="GlobalEntity"/>: the document has NO tenant field, so no tenant-scoped read can see it. Only ever incremented
/// by one with <c>$inc</c>, inside the consumer's transaction (an abort takes the increment back); never decremented, never
/// reset. No delete path.
/// </summary>
public sealed class RecordCodePlatformCounter : GlobalEntity
{
    public required string RecordType { get; init; }
    public long LastNumber { get; init; }
}
