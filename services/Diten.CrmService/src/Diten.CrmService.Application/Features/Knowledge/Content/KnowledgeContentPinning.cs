using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Application.Features.Knowledge.Content;

/// <summary>MOD-0162-FU06 — which file version a saved content carries. Nothing is written when it cannot be resolved.</summary>
internal static class KnowledgeContentPinning
{
    /// <param name="stored">The row being updated; null on a new row.</param>
    /// <returns>The pin to store (null = the content names no document), or the failure code.</returns>
    public static async Task<(KnowledgeContentFilePin? Pin, string? ErrorCode)> ResolveAsync(
        IKnowledgeFileVersionResolver? resolver, string? fileRef, KnowledgeContent? stored, bool repin, string? actor,
        CancellationToken cancellationToken)
    {
        if (KnowledgeContent.DocumentIdOf(fileRef) is not { } documentId)
        {
            return (null, null);
        }

        if (stored?.PinnedFile is { } current && !repin && Handlers.KnowledgeContentWrite.SameText(stored.FileRef, fileRef))
        {
            return (current, null);
        }

        if (resolver is null)
        {
            return (null, KnowledgeReasonCodes.FileDependencyUnavailable);
        }

        var resolution = await resolver.ResolveCurrentAsync(documentId, cancellationToken);
        if (resolution.Version is not { } version)
        {
            return (null, resolution.ErrorCode ?? KnowledgeReasonCodes.FileDependencyUnavailable);
        }

        version.PinnedAt = DateTimeOffset.UtcNow;
        version.PinnedBy = actor ?? string.Empty;
        return (version, null);
    }
}
