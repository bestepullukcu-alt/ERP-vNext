# Denetim defteri — Diten.Platform

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001) · Ölçen test: `AuditTrailStandardTests`

Bu dosyada yalnız **bildirim** durur; bir komutun denetlenip denetlenmediği buradan değil, `services/Diten.Platform/src` altındaki
üretim kodundan okunur. Biçim ve bölümlerin anlamı: [README.md](README.md).

## İzler

| iz | yol | tür | belirteç |
|---|---|---|---|
| platform-merkezi | a | işaret | IAuditableCommand+IAuditMetadataProvider+!IAuditExcludedRequest+!ITransactionOwnedAuditCommand |
| platform-meta-denetim | a | yazıcı | IAuditMetaAuditWriter.WriteAsync |
| gorev-etkinlik-akisi | c | yazıcı | TaskItem.Declare |
| is-akisi-gecis-gunlugu | c | yazıcı | IWorkflowTransitionLogRepository.CreateAsync/IWorkflowTransitionLogRepository.AppendAsync/WorkflowTaskTransitionSupport.TransitionAsync/WorkflowTaskTransitionSupport.DelegateAsync/WorkflowTaskTransitionSupport.RequestInfoAsync/WorkflowTaskTransitionSupport.CancelAsync |
| platform-islem-ici | a | yazıcı | PhysicalEntitlementAuditIntent.EnqueueAsync/TenantSubscriptionTransactionWriter.UpdateAsync/TenantSubscriptionCommandSupport.CreateAsync/IGlobalApplicabilityTransactionCoordinator.ExecuteAsync/IGlobalApplicabilityTransactionCoordinator.ExecuteBatchAsync/RecordCodeAuditIntent.EnqueueAsync/RecordCodeAuditIntent.EnqueueRefusalAsync/RecordCodeAuditIntent.EnqueueGroupPrefixAlignedAsync/RecordCodeAuditIntent.EnqueueGroupPrefixAlignRefusalAsync/RecordCodeAuditIntent.EnqueueClaimedAsync/RecordCodeAuditIntent.EnqueueChangedAsync/RecordCodeAuditIntent.EnqueueLockedAsync/RecordCodeAuditIntent.EnqueueAssignmentRefusalAsync/TenantSecretAuditIntent.EnqueueAsync/TenantSecretAuditIntent.EnqueueRefusalAsync |
| arayuz-kayit-sink | aday | yazıcı | IInterfaceRegistryAuditSink.EmitAsync |
| esign-islem-ici-denetim | a | yazıcı | ESignatureAuditIntent.EnqueueAsync |

Ölçüm notları (2026-10-02; `yol = aday` kabul edilmemiş demektir ve o ize giden komut borçta kalır):

> **platform-merkezi** — `AuditBehavior` → `IAuditService` → `audit_outbox` → `audit_events`.
> **platform-meta-denetim** — Denetim modülünün kendi yazma/okuma işlemleri; `IsMetaAudit=true` ile merkezi günlüğe.
> **gorev-etkinlik-akisi** — Belirteç yazma üyesidir: handler `task.Declare(tür, aktör)` çağırır, depo aynı yazımda `task_transitions` satırını üretir. `task_transitions`: kim (ActorUserId) · ne (Kind + alan değişiklikleri) · ne zaman; depo arayüzünde güncelleme/silme yok; görev etkinlik akışında okunur. CT onayı: 2026-10-02.
> **is-akisi-gecis-gunlugu** — Belirteç yazma üyeleridir: günlüğe doğrudan `CreateAsync` / `AppendAsync`, ya da her geçişte günlüğe yazan `WorkflowTaskTransitionSupport` metotları. `workflow_transition_logs`: aktör, eylem, önceki/sonraki durum, korelasyon; arayüzde güncelleme/silme yok; `…/instances/{id}/history` ile okunur. CT onayı: 2026-10-02.
> **platform-islem-ici** — Kayıt, handler'ın iş verisiyle AYNI işlemde yazdığı `audit_outbox` satırıdır (K2: kayıt yoksa işlem yok). Belirteç bir ÇAĞRIDIR: handler işlem içi kapıya giden yazma üyelerinden birini çağırır — yetkilendirme `PhysicalEntitlementAuditIntent.EnqueueAsync`, abonelik `TenantSubscriptionTransactionWriter.UpdateAsync` / `TenantSubscriptionCommandSupport.CreateAsync`, modül kataloğu · abonelik planı · manifest kaydı `IGlobalApplicabilityTransactionCoordinator.ExecuteAsync` / `ExecuteBatchAsync`; üçü de tek girişten (`CanonicalTransactionalAuditOutboxWriter`) geçer. İşaret (`ITransactionOwnedAuditCommand`) yalnız komutu merkezi borudan çıkarır, not vermez: işareti taşıyıp bu üyelerden birini çağırmayan komut hiçbir ize gitmez ve test kırmızıdır. **Kanıt 2026-10-02 (WP-PLATFORM-AUDIT-INTX-01):** gerçek HTTP → gerçek işlem → `audit_outbox` → üretimdeki `AuditOutboxProcessor` → `audit_events`; üç çağıranın her biri için aktör + kategori + varlık + işlem + önceki/sonraki dolu tek satır, ikinci işleme çift satır üretmiyor, adı konamayan aktörde ret ve iş verisi değişmiyor (`TenantModulesScreenHttpMongoTests` K1_*, `TenantSubscriptionEndpointsHttpMongoTests`, `TransactionOwnedAuditDeliveryMongoTests`). Önceki durum (dev, salt-okunur, aynı gün): bu yoldan gelen 7 satırın 7'si `DeadLetter`, teslim edilmiş satır yok; sekiz abonelik komutu `AuditBehavior`'ın izin listesinde olmadığı için handler'a hiç ulaşmıyordu. 25 komut borçtan çıktı. Dev ve canlıdaki eski `DeadLetter` satırlarına dokunulmadı (ayrı karar).
> **arayuz-kayit-sink** — Kayıtlı uygulama `NullInterfaceRegistryAuditSink` (hiçbir şey yazmaz).
> **esign-islem-ici-denetim** — MOD-0022 e-imza komutları merkezi denetim niyetini İŞ İŞLEMİNİN İÇİNDE yazar: `ESignatureAuditIntent.EnqueueAsync` → `ITransactionalAuditOutboxWriter` → `audit_outbox` → `audit_events` (yük `AuditService.BuildPayload` anahtarlarını taşır). CT kararı 2026-10-14 (WP-MVP1-AUDIT1, `CT-DECISIONS.md`): iz olarak kabul edildi; yol `a` işareti (`AuditBehavior`) EKLENMEZ — çift kayıt olur ve en iyi çaba yazar (AUD-001 §4.4). Uçtan uca sondada (BL-501) `esign.actions.registered` 3/3 `audit_events`'e düştü.
> **MOD-0022 düzeltmesi 2026-11-02 (CI 41420079683).** (1) MOD-0029-FU23 belge imzası komutlarıyla aynı adı taşıyan beş MOD-0022 komutu yeniden adlandırıldı — defter komutları tür adıyla ayırır: `VerifyESignatureCommand`, `InvalidateESignatureCommand`, `CreateESignatureRequestCommand`, `RejectESignatureRequestCommand`, `CancelESignatureRequestCommand`. Rota, izin anahtarı ve sözleşme değişmedi. Aşağıdaki `## K2 borcu` satırları (`VerifySignatureCommand`, `InvalidateSignatureCommand`, `CreateSignatureRequestCommand`, `RejectSignatureRequestCommand`, `CancelSignatureRequestCommand`) MOD-0029-FU23 komutlarıdır, değişmedi. (2) Bu izden yazmayan iki MOD-0022 komutu **platform-merkezi** (yol `a`) ile denetlenir: `VerifyESignatureCommand` (hiçbir kaydı değiştirmez; her çalıştırma, 404 ret dahil, bir olaydır) ve `RegisterSignableActionsCommand` (kiracısız küresel katalog, `IsPlatformGlobal`; işlem içi niyet yazacak kiracı işlemi yok). İkisi de handler'da doğrudan `IAuditService.AppendAsync` çağırıyordu; Register'da çağrı kaldırıldı — çift kayıt yok. Yukarıdaki "yol `a` işareti eklenmez" kararı bu izi yazan komutlar içindir; bu iki komut o izi hiç kullanmadı.
> **MOD-0040-FU02 kayıt kodu servisi — sahip kararı A-10 (Beste, 2026-11-03).** `AllocateRecordCodeCommand` ve `AlignRecordCodeGroupPrefixCommand` **platform-islem-ici** izi ile denetlenir: işleyici kaydı iş verisiyle aynı işlemde `RecordCodeAuditIntent.EnqueueAsync` / `EnqueueGroupPrefixAlignedAsync` ile yazar, reddi kendi kısa işleminde `EnqueueRefusalAsync` / `EnqueueGroupPrefixAlignRefusalAsync` ile (ret yazıcısı `ITransactionalAuditRefusalWriter`); dördü de tek girişten (`CanonicalTransactionalAuditOutboxWriter`) geçer. Karar metnindeki "platform-merkezi" ifadesinden sapma, aynı gün sahip kararıyla: platform-merkezi bir işaret izidir (`AuditBehavior`, işlem dışı); komutlara `IAuditableCommand` vermek çift kayıt üretir (AUD-001 §4.4, paket K2). Merkezi günlük yine aynıdır: kapı → `audit_outbox` → `audit_events`. Kanıt: `RecordCodeAuditDeliveryMongoTests`, `TenantRecordCodeGroupPrefixHttpTests` (gerçek HTTP → gerçek işlem → üretimdeki `AuditOutboxProcessor`).
> **Doğrulamanın sonucu (PR #348 incelemesi, 2026-11-02).** `AuditBehavior` istek anında çalışır, doğrulamanın kararını görmez. Kural: **bir doğrulama = bir "denendi" + en çok bir "sonuç"**, ikisi de aynı merkezi günlükte (`IAuditService` → `audit_outbox` → `audit_events`), aynı istek korelasyonuyla. (1) "Denendi": platform-merkezi işareti, `RequestType = VerifyESignatureCommand`, her çalıştırmada, ret (404 → `Failed`) dahil. (2) "Sonuç": karar hesaplandığında handler bir kez `IAuditService.AppendAsync` ile `esign.signature.verified` yazar; metadata yalnız `status`, `imageIntact`, `digestIntact` (özet, hash ya da görüntü baytı yok). Ret olan çalıştırmada sonuç kaydı yoktur. Bu ikinci kayıt bir **iz değildir** ve izler tablosuna girmez: komut denetimini platform-merkezi'den alır, sonuç kaydı onun tamamlayıcısıdır. **İstisna değildir:** denetlenen komut `## İstisnalar`'a yazılamaz (`Exceptions_NameARealUnauditedCommand_…` kırmızı olur). **İşlem içi kapı (`esign-islem-ici-denetim`) kullanılmadı:** o kapının ad listesi `TransactionOwnedAuditPayloadExemptions` sahip kararıyla 18 olaya sabittir (BL-634) ve `esign.signature.verified`'ı açıkça reddeder; doğrulama hiçbir iş verisi yazmadığından kaydı birlikte yazılacak bir işlem de yoktur. Sabit sayıların hiçbiri değişmedi.
> **MOD-0040-FU02 DL-3 İKİSİ DE motoru — CT kararı A-20 (kabul, 2026-11-13).** `ClaimRecordCodeCommand`, `ChangeRecordCodeCommand` ve `LockRecordCodeCommand` **platform-islem-ici** izi ile denetlenir: işleyici başarı kaydını (Tablo E / F / G) sahiplik satırıyla aynı işlemde `RecordCodeAuditIntent.EnqueueClaimedAsync` / `EnqueueChangedAsync` / `EnqueueLockedAsync` ile, reddi (Tablo H) kendi kısa işleminde `EnqueueAssignmentRefusalAsync` ile (ret yazıcısı `ITransactionalAuditRefusalWriter`) yazar; dördü de tek girişten (`CanonicalTransactionalAuditOutboxWriter`) geçer. Komutlar `IAuditableCommand` / `ITransactionOwnedAuditCommand` değildir (çift kayıt yok, AUD-001 §4.4). A-10 emsali; defter satırı ve `AcceptedTrails` sabiti DL-3 koduyla aynı commit'te (WP-0040-FU02-DL3 §2).
> **MOD-0012-FU01 kiracı sır kasası — CT kararı Q-5 / X-2 (2026-11-13).** `WriteTenantSecretCommand`, `RotateTenantSecretCommand` ve `RevokeTenantSecretCommand` **platform-islem-ici** izi ile denetlenir: işleyici kaydı sır belgesiyle AYNI işlemde `TenantSecretAuditIntent.EnqueueAsync` ile yazar (kayıt yazılamazsa işlem geri alınır, 503 `SECRET_AUDIT_UNAVAILABLE`), reddi kendi kısa işleminde `TenantSecretAuditIntent.EnqueueRefusalAsync` ile (ret yazıcısı `ITransactionalAuditRefusalWriter`; kapıdaki 403'ler `TrustedSecretVaultConsumerRequestExecutor`'dan aynı üyeyle); ikisi de tek girişten (`CanonicalTransactionalAuditOutboxWriter`) geçer. Üç komut `ITransactionOwnedAuditCommand` taşır ve `TransactionOwnedAuditCommands.Authorized` kümesindedir (X-3); işleyiciler `ITransactionalAuditOutboxWriter`'ı kurucularında tutar. Kayıtta değer, şifreli metin, sarılı DEK, nonce, etiket ve idempotency HMAC'i yoktur. Okuma (meta sorgusu) denetlenmez (sahip kararı Q-8). A-10 emsali; defter satırı ve `AcceptedTrails` sabiti DL-1 koduyla aynı commit'te (WP-0012-FU01-DL1 §2). Kanıt: `TenantSecretAuditDeliveryMongoTests` (gerçek HTTP → gerçek işlem → üretimdeki `AuditOutboxProcessor`).

## İstisnalar

| komut | sınıf | gerekçe |
|---|---|---|
| CreateSavedViewCommand | İ1 | Kullanıcının yalnız kendi liste görünümünü kaydeder; başka kimsenin verisini ya da yetkisini değiştirmez. |
| UpdateSavedViewCommand | İ1 | Kullanıcının yalnız kendi liste görünümünü günceller; başka kimsenin verisini ya da yetkisini değiştirmez. |
| DeleteSavedViewCommand | İ1 | Kullanıcının yalnız kendi liste görünümünü siler; başka kimsenin verisini ya da yetkisini değiştirmez. |
| MarkMyNotificationReadCommand | İ1 | Kullanıcının yalnız kendi bildiriminin okundu işaretini değiştirir; iş kaydı değişmez. |
| MarkAllMyNotificationsReadCommand | İ1 | Kullanıcının yalnız kendi bildirimlerinin okundu işaretini değiştirir; iş kaydı değişmez. |

## Dolaylı

| komut | iz | üzerinden |
|---|---|---|
| StartTrustedWorkflowInstanceCommand | is-akisi-gecis-gunlugu | IWorkflowInstanceStartCoordinator |
| CancelTrustedWorkflowInstanceCommand | is-akisi-gecis-gunlugu | ITrustedWorkflowCancellationCoordinator |
| RunWorkflowEscalationsCommand | is-akisi-gecis-gunlugu | WorkflowTerminalTransitionWriter |

## Bilinen borç

Bu liste **yalnız küçülür**. Satır eklemek yasaktır; denetlenen ya da silinen komutun satırı çıkarılır (test bunu zorlar).

- ActivateModulePageDescriptorCommand
- ActivateTenantAdminUserCommand
- ActivateWorkingCalendarCommand
- AddAgendaItemCommand
- AddChecklistItemCommand
- AddMeetingAttendeesCommand
- AddTaskCommentCommand
- AddTaskDependencyCommand
- AddTaskPersonalNoteCommand
- ApplyGovernancePolicyPackCommand
- ApplyWorkingCalendarImportCommand
- ArchiveCollectionInstanceCommand
- ArchiveNotificationEventCommand
- ArchiveWorkingCalendarCommand
- ArchiveWorkingCalendarDayCommand
- BulkDeleteTaskFieldDefinitionCommand
- BulkDeleteTaskItemCommand
- CancelMeetingCommand
- ConfirmInterfaceDiffItemRequest
- ConfirmInterfaceDiscoveryBatchRequest
- CorrectPublishedMinutesCommand
- CreateChecklistTemplateCommand
- CreateControlledDocumentRegistrationCommand
- CreateEvidenceLinkCommand
- CreateMeetingCommand
- CreateMeetingSeriesCommand
- CreateMeetingTypeCommand
- CreateModuleDomainCommand
- CreateModulePageActionDescriptorCommand
- CreateModulePageDescriptorCommand
- CreateModuleServiceCommand
- CreateSlaEscalationRuleCommand
- CreateTaskFieldDefinitionCommand
- CreateTaskFromMeetingCommand
- CreateTaskItemFromTemplateCommand
- CreateTaskRecurrenceRuleCommand
- CreateTaskTemplateCommand
- CreateTaskTypeCommand
- CreateWorkflowDefinitionCommand
- CreateWorkingCalendarCommand
- DeactivateModulePageDescriptorCommand
- DecideWorkingCalendarImportBatchCommand
- DecideWorkingCalendarImportCandidateCommand
- DeleteAgendaItemCommand
- DeleteChecklistTemplateCommand
- DeleteMeetingSeriesCommand
- DeleteMeetingTypeCommand
- DeleteModuleDomainCommand
- DeleteModulePageActionDescriptorCommand
- DeleteModulePageDescriptorCommand
- DeleteModuleServiceCommand
- DeleteTaskFieldDefinitionCommand
- DeleteTaskItemCommand
- DeleteTaskPersonalNoteCommand
- DeleteTaskRecurrenceRuleCommand
- DeleteTaskTemplateCommand
- DeprecateInterfaceRequest
- DiscardWorkingCalendarImportCommand
- DispatchNotificationByEventCodeCommand
- DryRunAccessProfileTemplatesCommand
- DryRunDocumentRegisterImportCommand
- DryRunFolderShareCommand
- DryRunInstantiationCommand
- DryRunQmsBaselineImportCommand
- EnsureVerifiedGskuTenantAssignmentsCommand
- ExecuteInstantiationCommand
- GenerateDueMeetingSeriesCommand
- GenerateDueRecurringTasksCommand
- ImportInterfaceManifestRequest
- IngestDocumentMasterRegisterCommand
- InvitePlatformAdministratorCommand
- InviteTenantAdminUserCommand
- LinkExistingTaskCommand
- ProvisionCorporateCollectionInstanceCommand
- PublishMinutesCommand
- PublishWorkflowDefinitionCommand
- ReassignMeetingOrganizerCommand
- ReconciliationDryRunCommand
- RefreshTenantModuleEntitlementProjectionCommand
- RejectInterfaceDiffItemRequest
- RejectInterfaceDiscoveryBatchRequest
- RemoveChecklistItemCommand
- RemoveEvidenceLinkCommand
- RemoveMeetingAttendeeCommand
- RemoveTaskDependencyCommand
- ReorderAgendaCommand
- ReorderChecklistCommand
- ReplaceTenantNavPreferencesCommand
- ResendPlatformAdministratorInviteCommand
- RespondToInvitationCommand
- RestoreCollectionInstanceCommand
- RetryControlledDocumentRegistrationCommand
- RetryCorporateCollectionProvisioningCommand
- RetryInstantiationCommand
- RunAllGovernanceSweepsCommand
- RunDowntimeTemporaryIssueSweepCommand
- RunExternalDocumentSweepCommand
- RunLegalHoldScopeSweepCommand
- RunPeriodicReviewSweepCommand
- RunQualityCapaSweepCommand
- RunRetentionEligibilitySweepCommand
- RunSignatureRequestSweepCommand
- RunTemporaryInstructionSweepCommand
- SaveMinutesDraftCommand
- ScheduleFollowUpMeetingCommand
- ScheduleReviewMeetingForTaskCommand
- SendDueSoonRemindersCommand
- SetChecklistItemStateCommand
- SetTaskPinnedCommand
- SetTaskSnoozeCommand
- SetTaskTypeActiveCommand
- StartWorkingCalendarImportCommand
- SuspendPlatformAdministratorCommand
- SuspendTenantCommand
- SyncNotificationEventsFromManifestCommand
- ToggleControlledDocumentFavoriteCommand
- UpdateAgendaItemCommand
- UpdateChecklistItemCommand
- UpdateChecklistTemplateCommand
- UpdateMeetingCommand
- UpdateMeetingSeriesCommand
- UpdateMeetingTypeCommand
- UpdateModuleDomainCommand
- UpdateModulePageActionDescriptorCommand
- UpdateModulePageDescriptorCommand
- UpdateModuleServiceCommand
- UpdateNotificationEventCommand
- UpdateTaskCommentCommand
- UpdateTaskFieldDefinitionCommand
- UpdateTaskRecurrenceRuleCommand
- UpdateTaskTemplateCommand
- UpdateTaskTypeCommand
- UpdateTenantBrandingCommand
- UpdateTenantSettingsCommand
- UpdateWorkingCalendarCommand
- UpsertWorkingCalendarDayCommand
- ValidateBusinessReferenceDataVersionCommand
- ValidateQmsBaselineDraftCommand
- WithdrawTaskCommentCommand

## K2 borcu

Sahip kararı (2026-10-02, kural §4.3): kimlik · yetki · kiracı durumu · GxP kaydı · KVKK-özel veri değiştiren komutta kayıt
yazılamazsa işlem DURUR. Aşağıdaki komutlar denetleniyor ama bugün kayıt yazılamasa da tamamlanıyor (en iyi çaba).
Bu liste de **yalnız küçülür**: komut kapalı-başarısız yola geçince satırı çıkarılır.

Liste nasıl çıkarıldı (özellik klasörüne göre, komut tek tek okunmadı): `PlatformAdministrators`, `PlatformAccount` (kimlik) · `Tenants` (kiracı durumu) · `DocumentManagement*`, `DocumentRepository` (GxP). Hepsi yol `a`: `AuditBehavior` yazma hatasında devam eder. `TenantOrganization`, `SubscriptionFeatures`, `Quotas`, `BusinessReferenceData`, `TimeEntry`, `Tasks`, `Workflow`, `Notifications` K2 sınıfı SAYILMADI — sınır Control Tower'ın; genişletmek bu listeye satır eklemektir ve sabit sayıyı yükseltir.

- AcceptDeviationCommand
- ActivateGDocPCorrectionPolicyCommand
- ActivateLegalHoldCommand
- ActivateRetentionPolicyCommand
- ActivateSignaturePolicyCommand
- AddLegalHoldSubjectCommand
- AddManualTrainingRequirementCommand
- AllocateCodeCommand
- AllocateIdentifiersCommand
- AllocateUidCommand
- AllowTemporaryEnglishMasterCommand
- ApplyAccessProfileTemplatesCommand
- ApproveDispositionRequestCommand
- ApprovePeriodicReviewExtensionCommand
- ApproveQmsBaselineCommand
- ApproveRepositoryAssessmentCommand
- ApproveRetirementCommand
- ApproveSuspensionCommand
- ApproveTemporaryControlledIssueCommand
- ArchiveExternalDocumentCommand
- AssignPlatformAdministratorRolesCommand
- AssignTrainingCommand
- BridgeQualityEventFromExternalImpactCommand
- BridgeQualityEventFromGDocPCorrectionCommand
- BridgeQualityEventFromObsoleteCopyFindingCommand
- BridgeQualityEventFromSourceCommand
- BridgeQualityEventFromTemporaryIssueCommand
- BulkDeleteDocumentAccessPolicyCommand
- BulkDeletePlatformAdministratorsCommand
- BulkDeleteTemplateMasterCommand
- BulkDeleteTenantsCommand
- CancelCAPAActionCommand
- CancelDocumentDeviationCommand
- CancelDocumentQualityEventCommand
- CancelIdentifierCommand
- CancelSignatureRequestCommand
- CancelTemporaryControlledIssueCommand
- CloseCAPAActionCommand
- CloseDocumentDeviationCommand
- CloseDocumentQualityEventCommand
- CloseExternalDocumentInternalLinkCommand
- CloseRepositoryDowntimeEventCommand
- CloseSuspensionCaseCommand
- CloseTemporaryInstructionCommand
- CommitDocumentRegisterImportCommand
- CommitQmsBaselineImportCommand
- CompensateRepositoryObjectCommand
- CompleteCAPAActionCommand
- CompleteExternalDocumentImpactAssessmentCommand
- CompletePeriodicReviewCommand
- CompleteTrainingCommand
- CompleteWithdrawalPlanCommand
- CopyControlledDocumentCommand
- CopyTemplateCommand
- CreateControlledDocumentCommand
- CreateControlledDocumentVersionCommand
- CreateDispositionRequestCommand
- CreateDocumentAccessPolicyCommand
- CreateDocumentCAPAActionCommand
- CreateDocumentDeviationCommand
- CreateDocumentQualityEventCommand
- CreateExternalDocumentImpactAssessmentCommand
- CreateExternalDocumentRegisterEntryCommand
- CreateGDocPCorrectionPolicyCommand
- CreateLegalHoldCommand
- CreateManualQmsBaselineCommand
- CreateMasterRegisterEntryCommand
- CreateQmsBaselineDefinitionCommand
- CreateRepositoryAssessmentCommand
- CreateRetentionPolicyCommand
- CreateSignaturePolicyCommand
- CreateSignatureRequestCommand
- CreateTemplateDocumentCommand
- CreateTemplateMasterCommand
- CreateTemplateVariantCommand
- CreateTemplateVersionCommand
- CreateTenantAdminUserCommand
- DeleteControlledDocumentCommand
- DeleteDocumentAccessPolicyCommand
- DeletePlatformAdministratorCommand
- DeleteQmsBaselineDefinitionCommand
- DeleteTemplateMasterCommand
- DeleteTenantAdminUserCommand
- DeleteTenantCommand
- DeprecateTemplateMasterCommand
- EditControlledDocumentCommand
- EscalateSuspensionCaseCommand
- EvaluateDowntimeEscalationCommand
- EvaluateObsoleteCopyReconciliationCommand
- EvaluatePeriodicReviewOverdueCommand
- EvaluateReleaseGatesCommand
- EvaluateRepositoryAssessmentCommand
- EvaluateRetentionSubjectCommand
- EvaluateTemporaryInstructionExpiryCommand
- EvaluateTemporaryIssueOverdueCommand
- EvaluateVariantParentChangeCommand
- ExecuteDispositionMarkerCommand
- ExecuteFolderShareCommand
- ExecuteRetirementCommand
- ExecuteSuspensionCommand
- GenerateWithdrawalPlanCommand
- InitiatePeriodicReviewCommand
- InvalidateSignatureCommand
- IssueTemporaryControlledCopyCommand
- LinkControlledDocumentToRegisterEntryCommand
- LinkExternalDocumentToInternalRegisterEntryCommand
- LinkQualityEventSourceCommand
- LinkRepositoryAssessmentToRegisterEntryCommand
- MarkControlledCopyMissingCommand
- MarkControlledCopyObsoleteCommand
- MarkEffectiveQmsBaselineCommand
- MarkExternalDocumentSupersededCommand
- MarkPermissionsAppliedCommand
- MarkQaVerifiedCommand
- MarkRepositoryRestoredCommand
- MoveControlledDocumentCommand
- MoveQmsBaselineDefinitionCommand
- OpenDocumentDeviationCommand
- OpenDocumentQualityEventCommand
- OpenRepositoryDowntimeEventCommand
- OpenSuspensionCaseCommand
- PublishQmsBaselineCommand
- PublishTemplateMasterVersionCommand
- ReactivatePlatformAdministratorCommand
- ReactivateTenantCommand
- RebaseTemplateVariantCommand
- ReconcileControlledCopyCommand
- ReconcileTemporaryControlledIssueCommand
- ReconciliationApplyFindingsCommand
- RecordApprovalEvidenceCommand
- RecordBilingualReviewEvidenceCommand
- RecordCAPAEffectivenessCommand
- RecordDeviationInvestigationCommand
- RecordExternalDocumentMonitoringCheckCommand
- RecordGDocPCorrectionCommand
- RecordLocalApprovalEvidenceCommand
- RecordReleaseGateEvidenceCommand
- RecordTrainingEffectivenessCommand
- RegisterControlledCopyCommand
- RegisterTenantCommand
- RejectApprovalCommand
- RejectBilingualReviewCommand
- RejectDispositionRequestCommand
- RejectGDocPCorrectionCommand
- RejectLocalApprovalCommand
- RejectPeriodicReviewExtensionCommand
- RejectRepositoryAssessmentCommand
- RejectRetirementCommand
- RejectSignatureRequestCommand
- RejectSuspensionCommand
- ReleaseLegalHoldCommand
- RequestPeriodicReviewExtensionCommand
- RequestRetirementCommand
- RequestTemporaryControlledIssueCommand
- RequireBilingualReviewCommand
- RequireCAPAForDeviationCommand
- RequireLocalApprovalCommand
- ReserveIdentifierCommand
- ResolveApprovalRouteCommand
- ResolveDeviationCommand
- ResolveObsoleteCopyFindingCommand
- ResolveTrainingMatrixCommand
- RestrictTrainingCommand
- RetireGDocPCorrectionPolicyCommand
- RetireRetentionPolicyCommand
- RetireSignaturePolicyCommand
- ReviewGDocPCorrectionCommand
- RevokeTemporaryEnglishMasterCommand
- ShareControlledDocumentCommand
- ShareTemplateCommand
- SignDocumentSubjectCommand
- StartCAPAActionCommand
- StartTemporaryInstructionControlCommand
- StoreRepositoryObjectCommand
- SubmitDispositionRequestCommand
- TransitionDocumentLifecycleCommand
- UpdateDocumentAccessPolicyCommand
- UpdateExternalDocumentRegisterEntryCommand
- UpdateMasterRegisterMetadataCommand
- UpdatePlatformAccountSettingsCommand
- UpdatePlatformAdministratorCommand
- UpdateQmsBaselineDefinitionCommand
- UpdateRepositoryAssessmentCommand
- UpdateRetentionPolicyCommand
- UpdateTenantAdminUserCommand
- UpdateTenantCommand
- UpdateTenantLoginSettingsCommand
- UpsertFolderDocumentAccessCommand
- UpsertProvisioningEvidenceCommand
- UpsertVariantLocalizationProfileCommand
- VerifySignatureCommand
- WithdrawControlledCopyCommand

## Yazan sorgular

Sorgu olarak adlandırılmış ama işleyicisi depoya yazan istekler (ölçüm 2026-10-02). Sorgu kuralı bunları her komut listesinden
gizler ve `AuditBehavior` sorguyu denetlemez — yani bu yazmaların HİÇBİR kaydı yok. Bu liste **yalnız küçülür**: yazma bir komuta
taşınınca satır çıkarılır; yeni bir yazan sorgu kabul edilmez.

- GetTenantAdminUsersQuery
- GetTenantLoginSettingsQuery
- GetTenantUsersSummaryQuery
