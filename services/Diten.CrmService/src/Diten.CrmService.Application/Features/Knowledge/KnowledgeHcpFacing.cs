using Diten.CrmService.Application.Features.Knowledge.Content.Handlers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;

namespace Diten.CrmService.Application.Features.Knowledge;

public static class KnowledgeHcpFacingSources
{
    public const string Manual = "manual";
    public const string Mlr = "mlr";
    public const string None = "none";
}

/// <summary>
/// MOD-0162-FU06 — the ONE place that decides whether a content may be shown to a doctor. The effective value is never
/// stored: the author's setting wins; <c>auto</c> follows the MLR approval (<see cref="KnowledgeMlrApprovals"/>). The
/// content type is never a hint.
/// </summary>
public static class KnowledgeHcpFacing
{
    public static (bool HcpFacing, string Source) Evaluate(string? setting, bool mlrMatch)
        => KnowledgeHcpFacingSettings.Normalize(setting) switch
        {
            KnowledgeHcpFacingSettings.Yes => (true, KnowledgeHcpFacingSources.Manual),
            KnowledgeHcpFacingSettings.No => (false, KnowledgeHcpFacingSources.Manual),
            _ => mlrMatch ? (true, KnowledgeHcpFacingSources.Mlr) : (false, KnowledgeHcpFacingSources.None)
        };

    /// <summary>What Update stores. A value the caller sent is always written; nothing sent keeps the stored value, except
    /// a stored <c>yes</c> whose material changed: the author confirmed THAT material, so it falls back to <c>auto</c>.</summary>
    public static string ResolveForUpdate(string? sent, string? stored, bool materialChanged)
    {
        if (!string.IsNullOrWhiteSpace(sent))
        {
            return KnowledgeHcpFacingSettings.Normalize(sent);
        }

        var current = KnowledgeHcpFacingSettings.Normalize(stored);
        return current == KnowledgeHcpFacingSettings.Yes && materialChanged ? KnowledgeHcpFacingSettings.Auto : current;
    }
}

/// <summary>
/// MOD-0162-FU06 — the MLR approvals of a tenant's contents, read once per request (two queries, never one per row): the
/// released / withdrawn revisions and the paths they belong to.
/// </summary>
public sealed class KnowledgeMlrApprovals
{
    public static readonly KnowledgeMlrApprovals None = new([], new Dictionary<Guid, KnowledgePath>());

    private readonly ILookup<Guid, (KnowledgePathReleaseStepFiles Revision, KnowledgePathReleaseStepFile Step)> _byContent;
    private readonly IReadOnlyDictionary<Guid, KnowledgePath> _paths;

    private KnowledgeMlrApprovals(
        IReadOnlyList<KnowledgePathReleaseStepFiles> revisions, IReadOnlyDictionary<Guid, KnowledgePath> paths)
    {
        _byContent = revisions.SelectMany(r => r.Steps.Select(s => (Revision: r, Step: s))).ToLookup(x => x.Step.ContentId);
        _paths = paths;
    }

    public static async Task<KnowledgeMlrApprovals> LoadAsync(
        Guid tenantId, IKnowledgePathRevisionRepository? revisions, IKnowledgePathRepository? paths,
        CancellationToken cancellationToken)
    {
        if (revisions is null || paths is null)
        {
            return None;
        }

        var rows = await revisions.ListReleaseStateStepFilesAsync(tenantId, cancellationToken);
        return rows.Count == 0
            ? None
            : new KnowledgeMlrApprovals(rows,
                (await paths.ListAsync(tenantId, cancellationToken)).ToDictionary(p => p.Id));
    }

    /// <summary>Is this content, with the material it carries NOW, a step of a released revision whose path is published
    /// today? (A new version leaves the old revision "released" but makes its path inactive.)</summary>
    public bool Covers(KnowledgeContent content)
        => _byContent[content.Id].Any(x => x.Revision.State == KnowledgePathReleaseStates.Released
            && _paths.TryGetValue(x.Revision.PathId, out var path)
            && !path.IsArchived()
            && string.Equals(path.PathStatus, KnowledgePathStatuses.Published, StringComparison.Ordinal)
            && SameMaterial(content, x.Revision, x.Step));

    /// <summary>When the MLR state of this content last changed: a release, a withdrawal, or the path's own change
    /// (a new version made it inactive, it was archived). Null when no such revision carries the content.</summary>
    public DateTimeOffset? ChangedAt(Guid contentId)
        => _byContent[contentId]
            .SelectMany(x => _paths.TryGetValue(x.Revision.PathId, out var path)
                ? new DateTimeOffset?[] { x.Revision.StateAt, path.UpdatedAt, path.ArchivedAt }
                : [x.Revision.StateAt])
            .Max();

    private static bool SameMaterial(
        KnowledgeContent content, KnowledgePathReleaseStepFiles revision, KnowledgePathReleaseStepFile step)
    {
        // A document whose version is not known is never "approved": null == null must not match here.
        if (content.DocumentId() is not null && content.PinnedFile is null)
        {
            return false;
        }

        if (step.FileVersionRecorded)
        {
            return step.FileVersionId == content.PinnedFile?.VersionId
                && KnowledgeContentWrite.SameText(step.FileRef, content.FileRef)
                && KnowledgeContentWrite.SameText(step.Url, content.Url);
        }

        // A revision sent before FU06 kept no material. The change marks say the content was pointed elsewhere since; a
        // file uploaded after the submission was not the one under review (the upload makes a version current at once).
        return content.UrlChangedAt is null
            && content.FileRefChangedAt is null
            && (content.PinnedFile is null || content.PinnedFile.UploadedAt <= revision.SubmittedAt);
    }
}
