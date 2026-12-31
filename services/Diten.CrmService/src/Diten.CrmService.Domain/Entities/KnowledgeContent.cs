namespace Diten.CrmService.Domain.Entities;

/// <summary>
/// MOD-0162 FU02 — KnowledgeContent. Answers <b>one</b> question: "what is this piece of content, what does it teach /
/// present, for which subject-topic-audience, which version is valid, and when?" It deliberately does NOT answer
/// "in which order?" (MOD-0162-FU01A KnowledgePath), "across which visits?" (MOD-0162-FU01B EngagementJourney),
/// "which concept chain?" (MOD-0162-FU01C — only referenced by id here), "how often to visit?" (MOD-0165/0167),
/// "who/when to visit?" (MOD-0155) or "may we contact them?" (MOD-0164).
/// <para>
/// Content is NOT modelled as Brand/Product content — Brand/Product are optional <b>references</b> (MOD-0290 / MDM is
/// the master; nothing is copied here). Non-pharma subjects (language courses, QMS/SOP training, onboarding) are
/// first-class. A binary file is never stored here: <see cref="FileRef"/> points at a MOD-0028/0029 document.
/// </para>
/// <para>
/// <see cref="EntityBase.Id"/> is the ContentId and <see cref="ContentCode"/> is the stable business key (rename is done
/// through <see cref="ContentTitle"/> only). The business version is <see cref="ContentVersion"/> — <c>Version</c> on
/// <see cref="EntityBase"/> is the technical concurrency token, never a business field. Closing content is the soft
/// <see cref="ArchivedAt"/> lifecycle; there is no hard delete, and archived content accepts no update.
/// </para>
/// </summary>
public sealed class KnowledgeContent : EntityBase
{
    /// <summary>Stable business key, shared across the versions of one logical content, unique per tenant among
    /// non-archived rows. Never renamed.</summary>
    public string ContentCode { get; set; } = string.Empty;

    public string ContentTitle { get; set; } = string.Empty;

    /// <summary><see cref="KnowledgeContentTypes"/> — in-domain (structural) vocabulary.</summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary><see cref="KnowledgeContentStatuses"/> — draft / review / approved / published / inactive / archived.</summary>
    public string ContentStatus { get; set; } = KnowledgeContentStatuses.Draft;

    /// <summary>Required MOD-0162 subject classification. Archived subject accepts no new content.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Optional MOD-0162 topic classification. When supplied it must belong to <see cref="SubjectId"/>.</summary>
    public Guid? TopicId { get; set; }

    /// <summary>Optional generic audience profile. Absent means the content is general — no profile is invented.</summary>
    public Guid? AudienceProfileId { get; set; }

    /// <summary>Optional MOD-0162-FU01C concept node reference — format level only. No concept graph is traversed here.</summary>
    public Guid? ConceptNodeId { get; set; }

    /// <summary>Optional MOD-0290 brand reference. Absent for non-pharma content, which stays fully valid.</summary>
    public Guid? BrandId { get; set; }

    /// <summary>Optional MOD-0290 product reference.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Optional MOD-0165 campaign metadata. Campaign runtime is never mutated from here.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Optional MOD-0167 segment metadata.</summary>
    public Guid? SegmentId { get; set; }

    /// <summary>Content language. Several languages may share one <see cref="ContentCode"/>.</summary>
    public string LanguageCode { get; set; } = string.Empty;

    public string? Summary { get; set; }

    /// <summary>Pointer to a structured body (e.g. an HTML/markdown record key). A pointer, never inline content.</summary>
    public string? ContentBodyRef { get; set; }

    /// <summary>Pointer to a rendered asset. A pointer, never a stored binary.</summary>
    public string? ContentAssetRef { get; set; }

    /// <summary>MOD-0029 controlled document id (a GUID, <c>D</c> form) — the document only, never a version: the version
    /// this content serves is <see cref="PinnedFile"/>. An older row may carry free text. The document store is not opened here.</summary>
    public string? FileRef { get; set; }

    /// <summary>MOD-0162-FU06 — the document version bound to this content when it was saved (its bytes are what a reader
    /// downloads). Null when <see cref="FileRef"/> is not a document id, and on a row not saved since FU06.</summary>
    public KnowledgeContentFilePin? PinnedFile { get; set; }

    /// <summary>MOD-0162-FU06 — when <see cref="FileRef"/> last changed on an existing row. Written by Update only and
    /// never cleared, not even when the old value comes back (a pre-FU06 MLR revision keeps no document id to compare).</summary>
    public DateTimeOffset? FileRefChangedAt { get; set; }

    /// <summary>MOD-0162-FU06 — the same mark for <see cref="Url"/>.</summary>
    public DateTimeOffset? UrlChangedAt { get; set; }

    /// <summary>MOD-0162-FU06 — <see cref="KnowledgeHcpFacingSettings"/>: may this content be shown to a doctor. A row
    /// written before FU06 lacks the field and reads <c>auto</c>.</summary>
    public string HcpFacingSetting { get; set; } = KnowledgeHcpFacingSettings.Auto;

    /// <summary>External URL. One of Body/Asset/File/Url must be present.</summary>
    public string? Url { get; set; }

    /// <summary>Business version. NOT <see cref="EntityBase.Version"/> (that is the concurrency token).</summary>
    public string ContentVersion { get; set; } = string.Empty;

    public DateTimeOffset EffectiveFrom { get; set; }

    /// <summary>Open-ended when null.</summary>
    public DateTimeOffset? EffectiveTo { get; set; }

    /// <summary><see cref="KnowledgeContentSources"/> — provenance of how this content was authored.</summary>
    public string Source { get; set; } = KnowledgeContentSources.Manual;

    /// <summary>Free tags. Never a substitute for the subject/topic taxonomy.</summary>
    public List<string> Tags { get; set; } = new();

    public List<KnowledgeExternalReference> ExternalReferences { get; set; } = new();

    // ---- SCMM-13 (docx §13) language-variant linkage --------------------------------------------------------------
    // "Source and target language variants are distinct versioned records under a shared logical component." The
    // logical component is <see cref="ContentSetId"/>; source + every target translation share it. Each variant stays a
    // distinct record (own Id / ContentCode / LanguageCode / ContentVersion). Exactly one variant per set is the source
    // and at most one active (non-archived) variant exists per language. This is an ADDITIVE extension of the FU02
    // component (D02c reuse) — no new aggregate.

    /// <summary>Logical component this variant belongs to (source + its translations share it). A legacy row (this
    /// field unset / <see cref="Guid.Empty"/>) is its own single-language component — see <see cref="EnsureVariantDefaults"/>.</summary>
    public Guid ContentSetId { get; set; }

    /// <summary>True on the one source-language variant of the set; false on a translation target.</summary>
    public bool IsSourceLanguage { get; set; }

    /// <summary><see cref="ContentTranslationStatuses"/> — <c>current</c> on the source and on an up-to-date target;
    /// <c>needs_assessment</c> on a target after the source's governed body changed (docx: "a source edit opens
    /// translation assessment").</summary>
    public string TranslationStatus { get; set; } = ContentTranslationStatuses.Current;

    // ---- WP-CL-BE-6 (claims v2, D4) — the claims this content uses --------------------------------------------------
    /// <summary>Claims this content uses (at most <see cref="KnowledgeContentClaimRef.MaxPerContent"/>). A
    /// country-specific content binds a claim COUNTRY VERSION; a global/core content binds the core claim only. A
    /// pre-BE-6 document lacks the field and reads back empty — and an empty list means "no claim gate", exactly the
    /// old behaviour.</summary>
    public List<KnowledgeContentClaimRef> ClaimRefs { get; set; } = new();

    /// <summary>WP-SB-2 — set only on the assembled presentation a Content Studio release produced (provenance). Null
    /// on every other content, and on documents written before WP-SB-2.</summary>
    public KnowledgeStudioOrigin? StudioOrigin { get; set; }

    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public string? ArchivedBy { get; set; }

    public bool IsArchived() => ArchivedAt is not null;

    /// <summary>The controlled document <see cref="FileRef"/> names, or null (empty, or free text on an older row).</summary>
    public Guid? DocumentId() => DocumentIdOf(FileRef);

    public static Guid? DocumentIdOf(string? fileRef) => Guid.TryParse(fileRef, out var id) ? id : null;

    /// <summary>SCMM-13 READ-TIME MIGRATION (idempotent). A row written before variant linkage existed has no
    /// <see cref="ContentSetId"/> (deserializes to <see cref="Guid.Empty"/>): it is its own single-language component,
    /// so it becomes its own source (<c>ContentSetId = Id</c>, <c>IsSourceLanguage = true</c>, <c>TranslationStatus =
    /// current</c>). Also normalises a blank translation status to <c>current</c>. Applied at the read boundary
    /// (repository), never rewriting history until the row is next saved. Safe to call repeatedly.</summary>
    public void EnsureVariantDefaults()
    {
        if (ContentSetId == Guid.Empty)
        {
            ContentSetId = Id;
            IsSourceLanguage = true;
            TranslationStatus = ContentTranslationStatuses.Current;
            return;
        }

        if (string.IsNullOrWhiteSpace(TranslationStatus))
        {
            TranslationStatus = ContentTranslationStatuses.Current;
        }
    }

    /// <summary>Available for consumption: published status AND effective at the instant. Read-only helper; this class
    /// draws no visit/route/recommendation conclusion.</summary>
    public bool IsConsumableAt(DateTimeOffset at)
        => string.Equals(ContentStatus, KnowledgeContentStatuses.Published, StringComparison.OrdinalIgnoreCase)
           && !IsArchived()
           && EffectiveFrom <= at
           && (EffectiveTo is null || at <= EffectiveTo);
}

/// <summary>
/// MOD-0162-FU06 — a pointer to ONE controlled document version plus that version's immutable facts (name, type, size,
/// digest), copied when the author saved the content. Platform never overwrites a version, so the copy cannot go stale.
/// No bytes are stored here.
/// </summary>
public sealed class KnowledgeContentFilePin
{
    public Guid DocumentId { get; set; }
    public Guid VersionId { get; set; }
    public int VersionNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public long ByteSize { get; set; }

    /// <summary>Lower-case hexadecimal SHA-256 of the version's bytes.</summary>
    public string Checksum { get; set; } = string.Empty;

    public DateTimeOffset UploadedAt { get; set; }
    public DateTimeOffset PinnedAt { get; set; }
    public string PinnedBy { get; set; } = string.Empty;
}

/// <summary>MOD-0162-FU06 — the author's setting for "may be shown to a doctor". <c>auto</c> follows the MLR approval.</summary>
public static class KnowledgeHcpFacingSettings
{
    public const string Auto = "auto";
    public const string Yes = "yes";
    public const string No = "no";

    public static readonly IReadOnlyList<string> All = new[] { Auto, Yes, No };

    public static bool IsValid(string? value)
        => value is not null && All.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <summary>A blank or missing value is <see cref="Auto"/> (also the read-time default of an older row).</summary>
    public static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? Auto : value.Trim().ToLowerInvariant();
}

/// <summary>
/// External / legacy identity carried by a knowledge aggregate. Same six-field contract as the Campaign / Consent /
/// Brand-Product external reference (<c>SourceSystem</c> · <c>ExternalId</c> · <c>ExternalCode</c> · <c>ExternalName</c>
/// · <c>ImportedAt</c> · <c>IsPrimary</c>). Declared separately on purpose — coupling modules through a shared value
/// object would force edits across features; unifying the declarations is a documented follow-up.
/// </summary>
public sealed class KnowledgeExternalReference
{
    public string SourceSystem { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string? ExternalCode { get; set; }
    public string? ExternalName { get; set; }
    public DateTimeOffset? ImportedAt { get; set; }
    public bool IsPrimary { get; set; }
}

/// <summary>
/// WP-CL-BE-6 — one claim a <see cref="KnowledgeContent"/> uses. <see cref="ClaimCode"/> is the logical claim (stable
/// across versions; the usage read keys on it), <see cref="ClaimId"/> the claim RECORD bound at save time. When
/// <see cref="CountryVersionId"/> is set the content is country-specific and binds that
/// <see cref="ClaimCountryVersion"/> (<see cref="CountryCode"/> is then that version's country); when it is empty the
/// content is global and binds the core claim. A reference only — no claim wording is copied here.
/// </summary>
public sealed class KnowledgeContentClaimRef
{
    public const int MaxPerContent = 20;

    public string ClaimCode { get; set; } = string.Empty;
    public Guid ClaimId { get; set; }
    public Guid? CountryVersionId { get; set; }

    /// <summary>A <c>COUNTRY_CODES</c> value (upper case); set exactly when <see cref="CountryVersionId"/> is.</summary>
    public string? CountryCode { get; set; }
}

/// <summary>WP-CL-BE-6 — coded failures of the content ↔ claim link (rendered as the <c>[code, message]</c> error pair,
/// like the claims v2 surface).</summary>
public static class KnowledgeContentClaimErrors
{
    public const string ClaimRefsTooMany = "claim_refs_too_many";
    public const string ClaimRefInvalid = "claim_ref_invalid";
    public const string ClaimRefDuplicate = "claim_ref_duplicate";
    public const string ClaimNotFound = "claim_not_found";
    public const string ClaimRefMismatch = "claim_ref_mismatch";
    public const string CountryVersionNotFound = "claim_country_version_not_found";
    public const string ClaimProductMismatch = "claim_product_mismatch";
    public const string ClaimNotApproved = "claim_not_approved";
    public const string ClaimLanguageMismatch = "claim_language_mismatch";
    public const string DependencyUnavailable = "dependency_unavailable";
}

/// <summary>What kind of content this is. In-domain (structural) vocabulary — validated here rather than through MOD-0048,
/// so the runtime never fails open on an unpublished set. Surfaced on the contract so an authoring UI needs no hardcoded
/// list. MOD-0048 publish is a separate operator follow-up (F-RD).</summary>
public static class KnowledgeContentTypes
{
    public const string Presentation = "presentation";
    public const string Brochure = "brochure";
    public const string Lesson = "lesson";
    public const string Faq = "faq";
    public const string ClinicalSummary = "clinical-summary";
    public const string ObjectionHandling = "objection-handling";
    public const string Quiz = "quiz";
    public const string Video = "video";
    public const string Pdf = "pdf";
    public const string HtmlDetail = "html-detail";
    public const string Sop = "sop";
    public const string TrainingMaterial = "training-material";
    public const string MessageScript = "message-script";
    public const string KnowledgeArticle = "knowledge-article";

    /// <summary>WP-SB-2 — the single presentation a Content Studio release assembles from a content set (the rendered
    /// PDF is its asset).</summary>
    public const string AssembledPresentation = "assembled-presentation";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Presentation, Brochure, Lesson, Faq, ClinicalSummary, ObjectionHandling, Quiz, Video, Pdf, HtmlDetail, Sop,
        TrainingMaterial, MessageScript, KnowledgeArticle, AssembledPresentation
    };

    public static bool IsValid(string? value)
        => !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string? value) => value?.Trim().ToLowerInvariant() ?? string.Empty;
}

/// <summary>Content lifecycle. Hard delete does not exist. In-domain (structural). <c>review</c>/<c>approved</c> are
/// future-ready metadata only — no workflow is opened in FU02.</summary>
public static class KnowledgeContentStatuses
{
    public const string Draft = "draft";
    public const string Review = "review";
    public const string Approved = "approved";
    public const string Published = "published";
    public const string Inactive = "inactive";
    public const string Archived = "archived";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Draft, Review, Approved, Published, Inactive, Archived
    };

    public static bool IsValid(string? value)
        => !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? Draft : value.Trim().ToLowerInvariant();
}

/// <summary>SCMM-13 translation status of a language variant. In-domain (structural) — validated here, never through an
/// unpublished reference set. <c>current</c>: up to date with its source (and the source itself). <c>needs_assessment</c>:
/// a target whose source's governed body changed after it was translated (docx: "a source edit opens translation
/// assessment"). There is no auto-translation and no silent state change; the transition back to <c>current</c> is the
/// explicit mark-assessed command.</summary>
public static class ContentTranslationStatuses
{
    public const string Current = "current";
    public const string NeedsAssessment = "needs_assessment";

    public static readonly IReadOnlyList<string> All = new[] { Current, NeedsAssessment };

    public static bool IsValid(string? value)
        => !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? Current : value.Trim().ToLowerInvariant();
}

/// <summary>How the content was authored. In-domain (structural).</summary>
public static class KnowledgeContentSources
{
    public const string Manual = "manual";
    public const string Campaign = "campaign";
    public const string LegacyImport = "legacy-import";
    public const string Training = "training";
    public const string External = "external";
    public const string Other = "other";

    /// <summary>WP-SB-2 — produced by a Content Studio set release.</summary>
    public const string ContentStudio = "content-studio";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Manual, Campaign, LegacyImport, Training, External, Other, ContentStudio
    };

    public static bool IsValid(string? value)
        => !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? Manual : value.Trim().ToLowerInvariant();
}

/// <summary>
/// Canonical FU02 reason codes surfaced on write outcomes and audit. Nothing in this feature is silent.
/// </summary>
public static class KnowledgeReasonCodes
{
    public const string ContentCreated = "knowledge_content_created";
    public const string ContentUpdated = "knowledge_content_updated";

    /// <summary>WP-E2E-FIX-2 — an update lost the optimistic race (the row changed since the handler read it): 409,
    /// rendered as the <c>[code, message]</c> pair.</summary>
    public const string ContentConcurrencyConflict = "knowledge_content_concurrency_conflict";
    public const string ContentArchived = "knowledge_content_archived";
    public const string ContentDuplicateCode = "knowledge_content_duplicate_code";

    // SCMM-13 language-variant lifecycle.
    public const string ContentVariantCreated = "knowledge_content_variant_created";
    public const string ContentTranslationAssessmentOpened = "knowledge_content_translation_assessment_opened";
    public const string ContentTranslationAssessed = "knowledge_content_translation_assessed";

    // WP-CL-BE-6 — the content's claim references changed (ids and counts only, never wording).
    public const string ContentClaimRefsChanged = "knowledge_content_claim_refs_changed";

    // MOD-0162-FU06 — the content's file: serving it, and binding it on save.
    public const string FileNotAvailable = "knowledge_file_not_available";
    public const string FileVersionNotPinned = "knowledge_file_version_not_pinned";
    public const string FileUnavailable = "knowledge_file_unavailable";
    public const string FileIntegrityMismatch = "knowledge_file_integrity_mismatch";
    public const string FileDependencyUnavailable = "knowledge_file_dependency_unavailable";
    public const string FileDocumentNotFound = "knowledge_file_document_not_found";
    public const string FileDownloadNotPermitted = "knowledge_file_download_not_permitted";
    public const string HcpFacingInvalid = "knowledge_hcp_facing_invalid";

    public const string SubjectCreated = "knowledge_subject_created";
    public const string SubjectUpdated = "knowledge_subject_updated";
    public const string SubjectArchived = "knowledge_subject_archived";
    public const string SubjectDuplicateCode = "knowledge_subject_duplicate_code";

    public const string TopicCreated = "knowledge_topic_created";
    public const string TopicUpdated = "knowledge_topic_updated";
    public const string TopicArchived = "knowledge_topic_archived";
    public const string TopicDuplicateCode = "knowledge_topic_duplicate_code";
    public const string TopicCrossSubjectParent = "knowledge_topic_cross_subject_parent";
    public const string TopicParentCycle = "knowledge_topic_parent_cycle";

    public const string AudienceProfileCreated = "knowledge_audience_profile_created";
    public const string AudienceProfileUpdated = "knowledge_audience_profile_updated";
    public const string AudienceProfileArchived = "knowledge_audience_profile_archived";
    public const string AudienceProfileDuplicateCode = "knowledge_audience_profile_duplicate_code";

    public const string ArchivedNoMutation = "knowledge_archived_no_mutation";
    public const string ReferenceArchived = "knowledge_reference_archived";
}
