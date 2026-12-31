using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Domain.Repositories;

/// <summary>
/// WP-KP-2 — knowledge path revisions (<c>knowledge_path_revisions</c>). Tenant scoped; no delete (a revision is history).
/// Every update is a single-document replace guarded by the optimistic <see cref="EntityBase.Version"/> token; the
/// (tenant, path, revision number) pair is unique in the store, so two concurrent submissions cannot share a number.
/// </summary>
public interface IKnowledgePathRevisionRepository
{
    Task<KnowledgePathRevision?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>The revisions of one path version, oldest first (RevisionNumber).</summary>
    Task<IReadOnlyList<KnowledgePathRevision>> ListByPathAsync(Guid tenantId, Guid pathId, CancellationToken cancellationToken);

    /// <summary>MOD-0162-FU06 — of every approved revision that has a release state (released AND withdrawn: a withdrawal
    /// keeps the revision and rewrites the state), what its steps carried and when. One query for the tenant.</summary>
    Task<IReadOnlyList<KnowledgePathReleaseStepFiles>> ListReleaseStateStepFilesAsync(
        Guid tenantId, CancellationToken cancellationToken);

    Task InsertAsync(KnowledgePathRevision entity, CancellationToken cancellationToken);

    /// <summary>Replaces the revision when its stored Version equals <paramref name="expectedVersion"/>; bumps it.</summary>
    Task<bool> ReplaceAsync(KnowledgePathRevision entity, int expectedVersion, CancellationToken cancellationToken);
}

/// <summary>MOD-0162-FU06 — one approved revision's release state and the material of its steps.</summary>
/// <param name="State">A <see cref="KnowledgePathReleaseStates"/> value.</param>
/// <param name="StateAt">When it was released, or withdrawn.</param>
/// <param name="SubmittedAt">When the revision was sent to MLR.</param>
public sealed record KnowledgePathReleaseStepFiles(
    Guid PathId,
    string State,
    DateTimeOffset StateAt,
    DateTimeOffset SubmittedAt,
    IReadOnlyList<KnowledgePathReleaseStepFile> Steps);

public sealed record KnowledgePathReleaseStepFile(
    Guid ContentId,
    Guid? FileVersionId,
    bool FileVersionRecorded,
    string? Url,
    string? FileRef);
