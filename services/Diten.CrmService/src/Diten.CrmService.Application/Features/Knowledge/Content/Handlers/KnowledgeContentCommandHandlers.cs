using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Knowledge.Concept;
using Diten.CrmService.Application.Features.Knowledge.Content.Commands;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Knowledge.Content.Handlers;

/// <summary>Shared FU02 content write-path validation. TenantId is always the claim-resolved value; vocabulary is
/// validated in-domain (structural). Nothing here deletes content.</summary>
internal static class KnowledgeContentWrite
{
    public static (string? Error, int StatusCode) ValidateStructural(
        string contentTitle,
        string contentType,
        string? contentStatus,
        Guid subjectId,
        string languageCode,
        string contentVersion,
        DateTimeOffset effectiveFrom,
        DateTimeOffset? effectiveTo,
        string? source,
        string? bodyRef,
        string? assetRef,
        string? fileRef,
        string? url,
        Guid? topicId,
        Guid? audienceProfileId,
        Guid? conceptNodeId,
        Guid? brandId,
        Guid? productId,
        Guid? campaignId,
        Guid? segmentId,
        IReadOnlyList<KnowledgeExternalReferenceInput>? externalReferences)
    {
        var error = KnowledgeValidation.ValidateContentTitle(contentTitle)
            ?? KnowledgeValidation.ValidateContentType(contentType)
            ?? KnowledgeValidation.ValidateContentStatus(contentStatus)
            ?? KnowledgeValidation.ValidateRequiredSubject(subjectId)
            ?? KnowledgeValidation.ValidateLanguageCode(languageCode)
            ?? KnowledgeValidation.ValidateContentVersion(contentVersion)
            ?? KnowledgeValidation.ValidateEffectiveFrom(effectiveFrom)
            ?? KnowledgeValidation.ValidateEffectiveRange(effectiveFrom, effectiveTo)
            ?? KnowledgeValidation.ValidateSource(source)
            ?? KnowledgeValidation.ValidateContentPointers(bodyRef, assetRef, fileRef, url)
            // Format-level only: MOD-0290 / MOD-0162-FU01C have no runtime, so there is no master to resolve against.
            ?? KnowledgeValidation.ValidateOptionalReference(topicId, "TopicId")
            ?? KnowledgeValidation.ValidateOptionalReference(audienceProfileId, "AudienceProfileId")
            ?? KnowledgeValidation.ValidateOptionalReference(conceptNodeId, "ConceptNodeId")
            ?? KnowledgeValidation.ValidateOptionalReference(brandId, "BrandId")
            ?? KnowledgeValidation.ValidateOptionalReference(productId, "ProductId")
            ?? KnowledgeValidation.ValidateOptionalReference(campaignId, "CampaignId")
            ?? KnowledgeValidation.ValidateOptionalReference(segmentId, "SegmentId");

        if (error is not null)
        {
            return (error, 400);
        }

        var (referenceError, isConflict) = KnowledgeValidation.ValidateExternalReferences(externalReferences);
        return referenceError is null ? (null, 0) : (referenceError, isConflict ? 409 : 400);
    }

    /// <summary>The write path's one "did this text change" measure: trimmed, blank = absent, ordinal.</summary>
    public static bool SameText(string? a, string? b)
        => string.Equals(KnowledgeValidation.Trim(a), KnowledgeValidation.Trim(b), StringComparison.Ordinal);

    public static Response<T> InvalidHcpFacing<T>() => Response<T>.Fail(new[]
    {
        KnowledgeReasonCodes.HcpFacingInvalid,
        $"HcpFacingSetting must be one of: {string.Join(", ", KnowledgeHcpFacingSettings.All)}."
    }, 400);

    /// <summary>Subject (required) and Topic (optional) must exist, be non-archived and — for Topic — belong to the
    /// subject. New content may never be attached to an archived classification (existing content stays attached).</summary>
    public static async Task<(string? Error, int StatusCode)> ValidateClassificationAsync(
        ISubjectRepository subjects,
        ITopicRepository topics,
        Guid tenantId,
        Guid subjectId,
        Guid? topicId,
        Guid? audienceProfileId,
        IAudienceProfileRepository profiles,
        CancellationToken cancellationToken)
    {
        var subject = await subjects.GetByIdAsync(tenantId, subjectId, cancellationToken);
        if (subject is null)
        {
            return ("SubjectId does not reference an existing subject.", 400);
        }

        if (subject.IsArchived())
        {
            return ("New content cannot be attached to an archived subject.", 409);
        }

        if (topicId is { } tid && tid != Guid.Empty)
        {
            var topic = await topics.GetByIdAsync(tenantId, tid, cancellationToken);
            if (topic is null)
            {
                return ("TopicId does not reference an existing topic.", 400);
            }

            if (topic.SubjectId != subjectId)
            {
                return ("TopicId must belong to the same SubjectId.", 400);
            }

            if (topic.IsArchived())
            {
                return ("New content cannot be attached to an archived topic.", 409);
            }
        }

        if (audienceProfileId is { } pid && pid != Guid.Empty)
        {
            var profile = await profiles.GetByIdAsync(tenantId, pid, cancellationToken);
            if (profile is null)
            {
                return ("AudienceProfileId does not reference an existing profile.", 400);
            }

            if (profile.IsArchived())
            {
                return ("New content cannot be attached to an archived audience profile.", 409);
            }
        }

        return (null, 0);
    }

    /// <summary>MOD-0162 FU03 V17 — resolve <c>KnowledgeContent.ConceptNodeId</c> to a live, non-archived, same-tenant
    /// concept node. An empty value is a no-op (the reference is optional). Callers gate this with a dirty-check so an
    /// untouched legacy value never trips a 400 on save.</summary>
    public static async Task<(string? Error, int StatusCode)> ValidateConceptNodeAsync(
        IConceptNodeRepository conceptNodes, Guid tenantId, Guid? conceptNodeId, CancellationToken cancellationToken)
    {
        if (conceptNodeId is not { } id || id == Guid.Empty)
        {
            return (null, 0);
        }

        var node = await conceptNodes.GetByIdAsync(tenantId, id, cancellationToken);
        if (node is null)
        {
            return ("ConceptNodeId does not reference a live concept node in this tenant.", 400);
        }

        if (node.IsArchived())
        {
            return ("ConceptNodeId cannot reference an archived concept node.", 400);
        }

        return (null, 0);
    }
}

public sealed class CreateKnowledgeContentHandler : IRequestHandler<CreateKnowledgeContentCommand, Response<Guid>>
{
    private readonly ITenantContext _tenant;
    private readonly IActorContext _actor;
    private readonly IKnowledgeContentRepository _repository;
    private readonly ISubjectRepository _subjects;
    private readonly ITopicRepository _topics;
    private readonly IAudienceProfileRepository _profiles;
    private readonly IConceptNodeRepository _conceptNodes;
    private readonly IClaimRepository? _claims;
    private readonly IClaimCountryVersionRepository? _claimVersions;
    private readonly IKnowledgeConceptAuditPublisher? _audit;
    private readonly IKnowledgeFileVersionResolver? _files;

    public CreateKnowledgeContentHandler(
        ITenantContext tenant,
        IActorContext actor,
        IKnowledgeContentRepository repository,
        ISubjectRepository subjects,
        ITopicRepository topics,
        IAudienceProfileRepository profiles,
        IConceptNodeRepository conceptNodes,
        IClaimRepository? claims = null,
        IClaimCountryVersionRepository? claimVersions = null,
        IKnowledgeConceptAuditPublisher? audit = null,
        IKnowledgeFileVersionResolver? files = null)
    {
        _tenant = tenant;
        _actor = actor;
        _repository = repository;
        _subjects = subjects;
        _topics = topics;
        _profiles = profiles;
        _conceptNodes = conceptNodes;
        _claims = claims;
        _claimVersions = claimVersions;
        _audit = audit;
        _files = files;
    }

    public async Task<Response<Guid>> Handle(CreateKnowledgeContentCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<Guid>.Fail("Tenant context is required.", 400);
        }

        if (KnowledgeValidation.ValidateContentCode(request.ContentCode) is { } codeError)
        {
            return Response<Guid>.Fail(codeError, 400);
        }

        var (error, statusCode) = KnowledgeContentWrite.ValidateStructural(
            request.ContentTitle, request.ContentType, request.ContentStatus, request.SubjectId, request.LanguageCode,
            request.ContentVersion, request.EffectiveFrom, request.EffectiveTo, request.Source, request.ContentBodyRef,
            request.ContentAssetRef, request.FileRef, request.Url, request.TopicId, request.AudienceProfileId,
            request.ConceptNodeId, request.BrandId, request.ProductId, request.CampaignId, request.SegmentId,
            request.ExternalReferences);
        if (error is not null)
        {
            return Response<Guid>.Fail(error, statusCode);
        }

        if (!string.IsNullOrWhiteSpace(request.HcpFacingSetting) && !KnowledgeHcpFacingSettings.IsValid(request.HcpFacingSetting))
        {
            return KnowledgeContentWrite.InvalidHcpFacing<Guid>();
        }

        var contentCode = request.ContentCode.Trim();
        if (await _repository.GetActiveByCodeAsync(tenantId, contentCode, cancellationToken) is { } duplicate)
        {
            return Response<Guid>.Fail(
                $"A non-archived content already uses ContentCode '{contentCode}' (contentId={duplicate.Id}).", 409);
        }

        var (classError, classStatus) = await KnowledgeContentWrite.ValidateClassificationAsync(
            _subjects, _topics, tenantId, request.SubjectId, request.TopicId, request.AudienceProfileId, _profiles,
            cancellationToken);
        if (classError is not null)
        {
            return Response<Guid>.Fail(classError, classStatus);
        }

        // MOD-0162 FU03 V17 — a supplied ConceptNodeId must resolve to a live, non-archived, same-tenant node.
        var (nodeError, nodeStatus) = await KnowledgeContentWrite.ValidateConceptNodeAsync(
            _conceptNodes, tenantId, request.ConceptNodeId, cancellationToken);
        if (nodeError is not null)
        {
            return Response<Guid>.Fail(nodeError, nodeStatus);
        }

        // WP-CL-BE-6 — claim refs (optional): validated on save; a create straight into "published" passes the gate.
        var (claimRefs, claimFailure) = await KnowledgeContentClaimLinks.ResolveAsync(
            request.ClaimRefs ?? Array.Empty<KnowledgeContentClaimRefInput>(), tenantId, request.ProductId, _claims,
            _claimVersions, cancellationToken);
        if (claimFailure is not null)
        {
            return claimFailure.To<Guid>();
        }

        if (KnowledgeContentStatuses.Normalize(request.ContentStatus) == KnowledgeContentStatuses.Published
            && await KnowledgeContentClaimLinks.CheckPublishAsync(
                claimRefs!, request.LanguageCode, tenantId, _claims, _claimVersions, cancellationToken) is { } gate)
        {
            return gate.To<Guid>();
        }

        // MOD-0162-FU06 — the last gate before the write: the document's current version, proved with the author's token.
        var (pin, pinError) = await KnowledgeContentPinning.ResolveAsync(
            _files, request.FileRef, stored: null, repin: false, _actor.ActorName, cancellationToken);
        if (pinError is not null)
        {
            return KnowledgeFileFailures.To<Guid>(pinError);
        }

        var now = DateTimeOffset.UtcNow;
        var content = new KnowledgeContent
        {
            TenantId = tenantId,
            ContentCode = contentCode,
            ContentTitle = request.ContentTitle.Trim(),
            ContentType = KnowledgeContentTypes.Normalize(request.ContentType),
            ContentStatus = KnowledgeContentStatuses.Normalize(request.ContentStatus),
            SubjectId = request.SubjectId,
            TopicId = request.TopicId,
            AudienceProfileId = request.AudienceProfileId,
            ConceptNodeId = request.ConceptNodeId,
            BrandId = request.BrandId,
            ProductId = request.ProductId,
            CampaignId = request.CampaignId,
            SegmentId = request.SegmentId,
            LanguageCode = request.LanguageCode.Trim(),
            Summary = KnowledgeValidation.Trim(request.Summary),
            ContentBodyRef = KnowledgeValidation.Trim(request.ContentBodyRef),
            ContentAssetRef = KnowledgeValidation.Trim(request.ContentAssetRef),
            FileRef = KnowledgeValidation.Trim(request.FileRef),
            Url = KnowledgeValidation.Trim(request.Url),
            ContentVersion = request.ContentVersion.Trim(),
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo,
            Source = KnowledgeContentSources.Normalize(request.Source),
            Tags = KnowledgeMapper.CleanTags(request.Tags),
            ExternalReferences = KnowledgeMapper.ToEntities(request.ExternalReferences, now),
            ClaimRefs = claimRefs!,
            StudioOrigin = request.StudioOrigin,
            PinnedFile = pin,
            HcpFacingSetting = KnowledgeHcpFacingSettings.Normalize(request.HcpFacingSetting),
            CreatedAt = now,
            CreatedBy = _actor.ActorName
        };

        // SCMM-13: a plainly-created content is its own single-language component (its own source), matching what the
        // read-time migration would derive for a legacy row.
        content.ContentSetId = content.Id;
        content.IsSourceLanguage = true;
        content.TranslationStatus = ContentTranslationStatuses.Current;

        await _repository.InsertAsync(content, cancellationToken);

        if (content.ClaimRefs.Count > 0 && _audit is not null)
        {
            await _audit.PublishAsync(KnowledgeReasonCodes.ContentClaimRefsChanged, tenantId,
                KnowledgeConceptAuditEntities.KnowledgeContent, content.Id, content.Version,
                KnowledgeContentClaimLinks.AuditDetail(content.ContentCode, Array.Empty<KnowledgeContentClaimRef>(),
                    content.ClaimRefs),
                cancellationToken);
        }

        return Response<Guid>.Success(content.Id, 201);
    }
}

public sealed class UpdateKnowledgeContentHandler : IRequestHandler<UpdateKnowledgeContentCommand, Response<bool>>
{
    private readonly ITenantContext _tenant;
    private readonly IActorContext _actor;
    private readonly IKnowledgeContentRepository _repository;
    private readonly ISubjectRepository _subjects;
    private readonly ITopicRepository _topics;
    private readonly IAudienceProfileRepository _profiles;
    private readonly IConceptNodeRepository _conceptNodes;
    private readonly IKnowledgeConceptAuditPublisher? _audit;
    private readonly IClaimRepository? _claims;
    private readonly IClaimCountryVersionRepository? _claimVersions;
    private readonly IKnowledgeFileVersionResolver? _files;

    public UpdateKnowledgeContentHandler(
        ITenantContext tenant,
        IActorContext actor,
        IKnowledgeContentRepository repository,
        ISubjectRepository subjects,
        ITopicRepository topics,
        IAudienceProfileRepository profiles,
        IConceptNodeRepository conceptNodes,
        IKnowledgeConceptAuditPublisher? audit = null,
        IClaimRepository? claims = null,
        IClaimCountryVersionRepository? claimVersions = null,
        IKnowledgeFileVersionResolver? files = null)
    {
        _tenant = tenant;
        _actor = actor;
        _repository = repository;
        _subjects = subjects;
        _topics = topics;
        _profiles = profiles;
        _conceptNodes = conceptNodes;
        _audit = audit;
        _claims = claims;
        _claimVersions = claimVersions;
        _files = files;
    }

    public async Task<Response<bool>> Handle(UpdateKnowledgeContentCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<bool>.Fail("Tenant context is required.", 400);
        }

        var content = await _repository.GetByIdAsync(tenantId, request.ContentId, cancellationToken);
        if (content is null)
        {
            return Response<bool>.Fail("Knowledge content not found.", 404);
        }

        var expectedVersion = content.Version;

        if (content.IsArchived())
        {
            return Response<bool>.Fail(
                "Archived content cannot be updated. Archived content is read-only history.", 409);
        }

        if (string.Equals(request.ContentStatus?.Trim(), KnowledgeContentStatuses.Archived,
                StringComparison.OrdinalIgnoreCase))
        {
            return Response<bool>.Fail(
                "Use the archive endpoint to archive content; update cannot set status=archived.", 400);
        }

        var (error, statusCode) = KnowledgeContentWrite.ValidateStructural(
            request.ContentTitle, request.ContentType, request.ContentStatus, request.SubjectId, request.LanguageCode,
            request.ContentVersion, request.EffectiveFrom, request.EffectiveTo, request.Source, request.ContentBodyRef,
            request.ContentAssetRef, request.FileRef, request.Url, request.TopicId, request.AudienceProfileId,
            request.ConceptNodeId, request.BrandId, request.ProductId, request.CampaignId, request.SegmentId,
            request.ExternalReferences);
        if (error is not null)
        {
            return Response<bool>.Fail(error, statusCode);
        }

        if (!string.IsNullOrWhiteSpace(request.HcpFacingSetting) && !KnowledgeHcpFacingSettings.IsValid(request.HcpFacingSetting))
        {
            return KnowledgeContentWrite.InvalidHcpFacing<bool>();
        }

        var (classError, classStatus) = await KnowledgeContentWrite.ValidateClassificationAsync(
            _subjects, _topics, tenantId, request.SubjectId, request.TopicId, request.AudienceProfileId, _profiles,
            cancellationToken);
        if (classError is not null)
        {
            return Response<bool>.Fail(classError, classStatus);
        }

        // MOD-0162 FU03 V17 — dirty-check: resolve ConceptNodeId ONLY when the value actually changed (or is being set).
        // An untouched legacy value never trips a 400, so editing another field and saving does not fail on dangling data.
        if (request.ConceptNodeId != content.ConceptNodeId)
        {
            var (nodeError, nodeStatus) = await KnowledgeContentWrite.ValidateConceptNodeAsync(
                _conceptNodes, tenantId, request.ConceptNodeId, cancellationToken);
            if (nodeError is not null)
            {
                return Response<bool>.Fail(nodeError, nodeStatus);
            }
        }

        // WP-CL-BE-6 — claim refs. A null ClaimRefs keeps the stored refs (older clients never send them); the effective
        // list is re-validated whenever it is non-empty, because a ProductId change can break an existing ref. The
        // publish gate runs when the content ENTERS "published" or its refs change while published — an edit of an
        // already-published content with untouched refs is not re-gated.
        var previousRefs = content.ClaimRefs.ToList();
        (List<KnowledgeContentClaimRef>? Refs, ContentClaimFailure? Failure) resolved =
            request.ClaimRefs is null && previousRefs.Count == 0
            ? (previousRefs, null)
            : await KnowledgeContentClaimLinks.ResolveAsync(
                request.ClaimRefs ?? previousRefs.Select(r =>
                    new KnowledgeContentClaimRefInput(r.ClaimCode, r.ClaimId, r.CountryVersionId, r.CountryCode)).ToList(),
                tenantId, request.ProductId, _claims, _claimVersions, cancellationToken);
        if (resolved.Failure is { } claimFailure)
        {
            return claimFailure.To<bool>();
        }

        var claimRefs = resolved.Refs!;

        var refsChanged = !KnowledgeContentClaimLinks.SameRefs(previousRefs, claimRefs);
        var wasPublished = string.Equals(
            content.ContentStatus, KnowledgeContentStatuses.Published, StringComparison.OrdinalIgnoreCase);
        var willBePublished = KnowledgeContentStatuses.Normalize(request.ContentStatus ?? content.ContentStatus)
            == KnowledgeContentStatuses.Published;
        var languageChanged = !string.Equals(
            content.LanguageCode, request.LanguageCode.Trim(), StringComparison.OrdinalIgnoreCase);
        if (willBePublished && (!wasPublished || refsChanged || languageChanged)
            && await KnowledgeContentClaimLinks.CheckPublishAsync(
                claimRefs, request.LanguageCode, tenantId, _claims, _claimVersions, cancellationToken) is { } gate)
        {
            return gate.To<bool>();
        }

        // MOD-0162-FU06 — which file version the saved row carries; a document that cannot be resolved writes nothing.
        var (pin, pinError) = await KnowledgeContentPinning.ResolveAsync(
            _files, request.FileRef, content, request.RepinFileVersion, _actor.ActorName, cancellationToken);
        if (pinError is not null)
        {
            return KnowledgeFileFailures.To<bool>(pinError);
        }

        // The first pin of an older row and a repin to the same version show the reader the same bytes: not a change.
        var fileRefChanged = !KnowledgeContentWrite.SameText(content.FileRef, request.FileRef);
        var urlChanged = !KnowledgeContentWrite.SameText(content.Url, request.Url);
        var fileVersionMoved = content.PinnedFile is { } previousPin && pin is not null && pin.VersionId != previousPin.VersionId;

        // SCMM-13: decide BEFORE mutation whether the source's governed BODY changed. Content-affecting = the wording /
        // body / references (Summary, ContentBodyRef, ContentAssetRef, FileRef, Url). A metadata-only edit — title
        // rename, tags, classification, effective window, status, version — deliberately does NOT open translation
        // assessment (docx: "a source edit opens translation assessment"; a rename is not a source edit of the body).
        // A repin replaces the file while FileRef stays the same, so the pinned version counts too (MOD-0162-FU06).
        var bodyChanged = ContentBodyChanged(content, request) || fileVersionMoved;

        // ContentCode is immutable — renaming goes through ContentTitle.
        var now = DateTimeOffset.UtcNow;
        content.ContentTitle = request.ContentTitle.Trim();
        content.ContentType = KnowledgeContentTypes.Normalize(request.ContentType);
        content.ContentStatus = KnowledgeContentStatuses.Normalize(request.ContentStatus ?? content.ContentStatus);
        content.SubjectId = request.SubjectId;
        content.TopicId = request.TopicId;
        content.AudienceProfileId = request.AudienceProfileId;
        content.ConceptNodeId = request.ConceptNodeId;
        content.BrandId = request.BrandId;
        content.ProductId = request.ProductId;
        content.CampaignId = request.CampaignId;
        content.SegmentId = request.SegmentId;
        content.LanguageCode = request.LanguageCode.Trim();
        content.Summary = KnowledgeValidation.Trim(request.Summary);
        content.ContentBodyRef = KnowledgeValidation.Trim(request.ContentBodyRef);
        content.ContentAssetRef = KnowledgeValidation.Trim(request.ContentAssetRef);
        content.FileRef = KnowledgeValidation.Trim(request.FileRef);
        content.Url = KnowledgeValidation.Trim(request.Url);
        content.ContentVersion = request.ContentVersion.Trim();
        content.EffectiveFrom = request.EffectiveFrom;
        content.EffectiveTo = request.EffectiveTo;
        content.Source = KnowledgeContentSources.Normalize(request.Source ?? content.Source);
        content.Tags = KnowledgeMapper.CleanTags(request.Tags);
        content.ExternalReferences = KnowledgeMapper.ToEntities(request.ExternalReferences, now);
        content.ClaimRefs = claimRefs;
        content.PinnedFile = pin;
        content.HcpFacingSetting = KnowledgeHcpFacing.ResolveForUpdate(
            request.HcpFacingSetting, content.HcpFacingSetting, fileRefChanged || urlChanged || fileVersionMoved);
        content.FileRefChangedAt = fileRefChanged ? now : content.FileRefChangedAt;
        content.UrlChangedAt = urlChanged ? now : content.UrlChangedAt;
        content.UpdatedAt = now;
        content.UpdatedBy = _actor.ActorName;

        // WP-E2E-FIX-2 — every update is a new technical version, written only against the version this handler read
        // (the command carries no version; the Web / mobile contract is unchanged). A concurrent writer in between →
        // 409, nothing is overwritten.
        content.Version = expectedVersion + 1;
        if (!await _repository.ReplaceAsync(content, expectedVersion, cancellationToken))
        {
            return Response<bool>.Fail(new[]
            {
                KnowledgeReasonCodes.ContentConcurrencyConflict,
                "The content was modified by another writer; reload and retry."
            }, 409);
        }

        if (refsChanged && _audit is not null)
        {
            await _audit.PublishAsync(KnowledgeReasonCodes.ContentClaimRefsChanged, tenantId,
                KnowledgeConceptAuditEntities.KnowledgeContent, content.Id, content.Version,
                KnowledgeContentClaimLinks.AuditDetail(content.ContentCode, previousRefs, content.ClaimRefs),
                cancellationToken);
        }

        // SCMM-13 source-edit trigger: a content-affecting edit to the SOURCE variant opens translation assessment on
        // every non-archived target of the same logical component. Fires only when the edited row is the source and the
        // body actually changed; a legacy self-source row has no targets, so this is a no-op there.
        if (content.IsSourceLanguage && bodyChanged)
        {
            await OpenTranslationAssessmentAsync(tenantId, content, now, cancellationToken);
        }

        return Response<bool>.Success(true);
    }

    // The five content-affecting (governed-body) fields. Compared trimmed/ordinal against the stored row.
    private static bool ContentBodyChanged(KnowledgeContent current, UpdateKnowledgeContentCommand request)
        => !KnowledgeContentWrite.SameText(current.Summary, request.Summary)
           || !KnowledgeContentWrite.SameText(current.ContentBodyRef, request.ContentBodyRef)
           || !KnowledgeContentWrite.SameText(current.ContentAssetRef, request.ContentAssetRef)
           || !KnowledgeContentWrite.SameText(current.FileRef, request.FileRef)
           || !KnowledgeContentWrite.SameText(current.Url, request.Url);

    private async Task OpenTranslationAssessmentAsync(
        Guid tenantId, KnowledgeContent source, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var siblings = await _repository.ListAsync(tenantId, cancellationToken);
        foreach (var target in siblings.Where(c =>
            c.ContentSetId == source.ContentSetId
            && c.Id != source.Id
            && !c.IsSourceLanguage
            && !c.IsArchived()
            && !string.Equals(c.TranslationStatus, ContentTranslationStatuses.NeedsAssessment, StringComparison.Ordinal)))
        {
            target.TranslationStatus = ContentTranslationStatuses.NeedsAssessment;
            target.UpdatedAt = now;
            target.UpdatedBy = _actor.ActorName;
            await _repository.UpdateAsync(target, cancellationToken);

            if (_audit is not null)
            {
                await _audit.PublishAsync(KnowledgeReasonCodes.ContentTranslationAssessmentOpened, tenantId,
                    KnowledgeConceptAuditEntities.KnowledgeContent, target.Id, target.Version, target.ContentCode,
                    cancellationToken);
            }
        }
    }
}

public sealed class ArchiveKnowledgeContentHandler : IRequestHandler<ArchiveKnowledgeContentCommand, Response<bool>>
{
    private readonly ITenantContext _tenant;
    private readonly IActorContext _actor;
    private readonly IKnowledgeContentRepository _repository;

    public ArchiveKnowledgeContentHandler(
        ITenantContext tenant, IActorContext actor, IKnowledgeContentRepository repository)
    {
        _tenant = tenant;
        _actor = actor;
        _repository = repository;
    }

    public async Task<Response<bool>> Handle(ArchiveKnowledgeContentCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<bool>.Fail("Tenant context is required.", 400);
        }

        var content = await _repository.GetByIdAsync(tenantId, request.ContentId, cancellationToken);
        if (content is null)
        {
            return Response<bool>.Fail("Knowledge content not found.", 404);
        }

        if (content.IsArchived())
        {
            return Response<bool>.Success(true); // idempotent
        }

        var now = DateTimeOffset.UtcNow;
        content.ContentStatus = KnowledgeContentStatuses.Archived;
        content.ArchivedAt = now;
        content.ArchivedBy = _actor.ActorName;
        content.UpdatedAt = now;
        content.UpdatedBy = _actor.ActorName;

        await _repository.UpdateAsync(content, cancellationToken);
        return Response<bool>.Success(true);
    }
}
