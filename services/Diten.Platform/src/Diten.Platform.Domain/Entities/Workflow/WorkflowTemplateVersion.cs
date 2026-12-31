using Diten.Platform.Common.Persistence;
using Diten.Platform.Domain.Enums.Workflow;

namespace Diten.Platform.Domain.Entities.Workflow;

public sealed class WorkflowTemplateVersion : TenantScopedEntity
{
    public required Guid TemplateId { get; set; }
    public required int VersionNumber { get; set; }
    public required string DefinitionJson { get; set; }
    public required string SchemaVersion { get; set; }
    public required string ExpressionVersion { get; set; }
    public WorkflowTemplateVersionStatus Status { get; set; } = WorkflowTemplateVersionStatus.Draft;
    public bool IsImmutable { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? PublishedBy { get; set; }
    public string? PublishReason { get; set; }

    /// <summary>
    /// MOD-0023-FU06 (DL-2) — the fixed list of reason codes a restricted template's approvals may carry (the only text a
    /// decision on it can name). Written once with the version, from the product catalog entry; empty for every version of
    /// a template that is not restricted and for every version written before the field existed.
    /// </summary>
    public List<string> ReasonCodes { get; init; } = [];
    public string? ConcurrencyToken { get; set; } = Guid.NewGuid().ToString("N");
    public DateTimeOffset? DeletedAt { get; set; }
}
