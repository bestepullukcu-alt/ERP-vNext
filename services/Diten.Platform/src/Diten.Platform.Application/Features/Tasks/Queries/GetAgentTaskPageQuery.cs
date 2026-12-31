using System.Buffers.Binary;
using System.Security.Cryptography;
using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Queries;

/// <summary>MOD-0024-FU04 — one page of the tasks the caller created, in id order.</summary>
public sealed record GetAgentTaskPageQuery(int PageSize, Guid? AfterId, AgentTaskFilter Filter)
    : IRequest<Response<AgentTaskPageDto>>;

/// <summary>What the caller asks for. Null = not asked. Both hold on the values the answer itself carries.</summary>
public sealed record AgentTaskFilter(IReadOnlySet<string>? States = null, DateTimeOffset? ChangedSince = null)
{
    public static readonly AgentTaskFilter None = new();

    /// <summary>
    /// How much older than <see cref="ChangedSince"/> a change may be and still come. A change gets its time in the process
    /// that writes it, BEFORE it is saved: a list read in between carries a later <c>as_of</c> and does not show the change,
    /// and without this allowance the next list would leave it out for good. Ten seconds is far more than one save takes
    /// (a new task also asks AuthService in between) and little enough that few items come twice, which §8 allows. A save
    /// that takes longer than this can still be missed. Fixed, so every page of one list is filtered alike.
    /// </summary>
    public static readonly TimeSpan LateSaveAllowance = TimeSpan.FromSeconds(10);

    /// <summary>The time is compared as a difference: subtracting from the earliest possible time would overflow.</summary>
    public bool Matches(AgentTaskSummaryDto item)
        => (States is null || States.Contains(item.State))
            && (ChangedSince is not { } since || since - item.UpdatedAt <= LateSaveAllowance);

    /// <summary>The same filter gives the same bytes, whatever the order of the states or the offset of the time.</summary>
    internal byte[] Digest()
    {
        var states = States is null ? "*" : string.Join(',', States.Order(StringComparer.Ordinal));
        var text = FormattableString.Invariant($"{states}|{ChangedSince?.UtcTicks}");
        return SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text));
    }
}

/// <summary>
/// The cursor of <see cref="GetAgentTaskPageQuery"/>: a version byte, the id of the last item read and a digest of the
/// filter, base64url. The same item and filter always give the same cursor. Anything this class did not write is refused,
/// and so is the cursor of another filter: going on with it would skip items without a word.
/// </summary>
public static class AgentTaskCursor
{
    private const byte Version = 2;
    private const int IdEnd = 1 + 16;
    private const int Length = IdEnd + sizeof(ulong);

    public static string Write(Guid lastId, AgentTaskFilter filter)
    {
        Span<byte> bytes = stackalloc byte[Length];
        bytes[0] = Version;
        lastId.TryWriteBytes(bytes[1..IdEnd], bigEndian: true, out _);
        BinaryPrimitives.WriteUInt64BigEndian(bytes[IdEnd..], BinaryPrimitives.ReadUInt64BigEndian(filter.Digest()));
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static bool TryRead(string cursor, AgentTaskFilter filter, out Guid lastId)
    {
        lastId = Guid.Empty;
        Span<byte> bytes = stackalloc byte[Length + 2];
        var base64 = cursor.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight((base64.Length + 3) / 4 * 4, '=');
        if (!Convert.TryFromBase64String(base64, bytes, out var written) || written != Length || bytes[0] != Version)
        {
            return false;
        }

        lastId = new Guid(bytes[1..IdEnd], bigEndian: true);

        // One spelling per cursor and one filter per cursor: writing it again must give the very same text.
        return string.Equals(Write(lastId, filter), cursor, StringComparison.Ordinal);
    }
}
