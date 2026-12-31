using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Queries;

/// <summary>MOD-0024-FU04 — one page of the tasks the caller created, in id order.</summary>
public sealed record GetAgentTaskPageQuery(int PageSize, Guid? AfterId) : IRequest<Response<AgentTaskPageDto>>;

/// <summary>
/// The cursor of <see cref="GetAgentTaskPageQuery"/>: a version byte and the id of the last item read, base64url. The
/// same item always gives the same cursor. Anything this class did not write is refused, never guessed at.
/// </summary>
public static class AgentTaskCursor
{
    private const byte Version = 1;
    private const int Length = 1 + 16;

    public static string Write(Guid lastId)
    {
        Span<byte> bytes = stackalloc byte[Length];
        bytes[0] = Version;
        lastId.TryWriteBytes(bytes[1..], bigEndian: true, out _);
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static bool TryRead(string cursor, out Guid lastId)
    {
        lastId = Guid.Empty;
        Span<byte> bytes = stackalloc byte[Length + 2];
        var base64 = cursor.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight((base64.Length + 3) / 4 * 4, '=');
        if (!Convert.TryFromBase64String(base64, bytes, out var written) || written != Length || bytes[0] != Version)
        {
            return false;
        }

        lastId = new Guid(bytes[1..Length], bigEndian: true);

        // One spelling per cursor: padding, spaces and stray trailing bits do not survive the round trip.
        return string.Equals(Write(lastId), cursor, StringComparison.Ordinal);
    }
}
