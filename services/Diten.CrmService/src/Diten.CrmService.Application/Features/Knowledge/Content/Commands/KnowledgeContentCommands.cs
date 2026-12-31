using Diten.BuildingBlocks.CentralAudit;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using MediatR;

namespace Diten.CrmService.Application.Features.Knowledge.Content.Commands;

/// <summary>
/// MOD-0162 FU02 knowledge content write surface. <c>TenantId</c> is NEVER accepted from the payload (server-resolved
/// from the JWT claim). There is deliberately NO delete command — closing content is
/// <see cref="ArchiveKnowledgeContentCommand"/> (soft lifecycle), so content history stays readable.
/// </summary>
public sealed record CreateKnowledgeContentCommand(
    string ContentCode,
    string ContentTitle,
    string ContentType,
    Guid SubjectId,
    string LanguageCode,
    string ContentVersion,
    DateTimeOffset EffectiveFrom,
    string? ContentStatus = null,
    Guid? TopicId = null,
    Guid? AudienceProfileId = null,
    Guid? ConceptNodeId = null,
    Guid? BrandId = null,
    Guid? ProductId = null,
    Guid? CampaignId = null,
    Guid? SegmentId = null,
    string? Summary = null,
    string? ContentBodyRef = null,
    string? ContentAssetRef = null,
    string? FileRef = null,
    string? Url = null,
    DateTimeOffset? EffectiveTo = null,
    string? Source = null,
    IReadOnlyList<string>? Tags = null,
    IReadOnlyList<KnowledgeExternalReferenceInput>? ExternalReferences = null,
    IReadOnlyList<KnowledgeContentClaimRefInput>? ClaimRefs = null,
    // WP-SB-2: set only by the Content Studio release (server-side provenance; never from an API payload).
    Diten.CrmService.Domain.Entities.KnowledgeStudioOrigin? StudioOrigin = null,
    // MOD-0162-FU06: auto / yes / no; blank = auto.
    string? HcpFacingSetting = null) : IRequest<Response<Guid>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => CrmCentralAudit.Create("KnowledgeContent");
    public Guid? CentralAuditEntityId(object? response) => CrmCentralAudit.IdFrom<Guid>(response, id => id);
}

/// <summary>Full replace of the mutable fields of content. <c>ContentCode</c> is immutable (rename goes through
/// <c>ContentTitle</c>). Archived content cannot be updated.</summary>
public sealed record UpdateKnowledgeContentCommand(
    Guid ContentId,
    string ContentTitle,
    string ContentType,
    Guid SubjectId,
    string LanguageCode,
    string ContentVersion,
    DateTimeOffset EffectiveFrom,
    string? ContentStatus = null,
    Guid? TopicId = null,
    Guid? AudienceProfileId = null,
    Guid? ConceptNodeId = null,
    Guid? BrandId = null,
    Guid? ProductId = null,
    Guid? CampaignId = null,
    Guid? SegmentId = null,
    string? Summary = null,
    string? ContentBodyRef = null,
    string? ContentAssetRef = null,
    string? FileRef = null,
    string? Url = null,
    DateTimeOffset? EffectiveTo = null,
    string? Source = null,
    IReadOnlyList<string>? Tags = null,
    IReadOnlyList<KnowledgeExternalReferenceInput>? ExternalReferences = null,
    // WP-CL-BE-6: null keeps the stored claim refs (an older client that never sends them wipes nothing); an empty
    // list clears them.
    IReadOnlyList<KnowledgeContentClaimRefInput>? ClaimRefs = null,
    // MOD-0162-FU06: a value sent is always written; blank keeps the stored one (a stored "yes" falls to "auto" when the
    // material changes). RepinFileVersion moves the pinned file to the document's current version.
    string? HcpFacingSetting = null,
    bool RepinFileVersion = false) : IRequest<Response<bool>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => CrmCentralAudit.Update("KnowledgeContent");
    public Guid? CentralAuditEntityId(object? response) => ContentId;
}

/// <summary>Archives content (ArchivedAt/By stamped, status → archived). Still readable; accepts no update afterwards.</summary>
public sealed record ArchiveKnowledgeContentCommand(Guid ContentId) : IRequest<Response<bool>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => CrmCentralAudit.Lifecycle("KnowledgeContent");
    public Guid? CentralAuditEntityId(object? response) => ContentId;
}
