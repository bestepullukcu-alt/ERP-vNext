# MOD-0188 DL-3 — bağlı koşu (bound-run 1.0.0) üretici kanıtları — 2026-12-07

İş notu: `WP-MOD0188-DL3-BOUND-RUN-PRODUCER-EVIDENCE.md` (CT zinciri `c15e283ff`). Paket r4
(`5619413d…5e4`, `approvals.tsv` satır 123, QQ-1). Dal `feature/sce/mod-0188-dl3-bound-run-producer`, taban `origin/main` `108e6137e`.
Bu belge kabul kaydı değildir; kabul CT'nindir.

## Yeni türler (MOD-0189 DL-2 brifi için)

| Tür | Dosya |
|---|---|
| Seam `IBoundRunBindingReader`, `BoundRunBinding`, `BoundRunDemandIntegrity`, `BoundRunBindingLookup(Outcome)`, `BoundRunReadActor` (`User` / `System`), `IInternalBoundRunDemandReader`, `BoundRunReadOutcome`, `BoundRunDemandPage` | `src/Diten.PlanningService.Application/Features/DemandPlanning/InternalBoundRunReadContracts.cs` |
| Üretim kaydı (CCC-26, her zaman `NotBound`) `UnconfiguredBoundRunBindingReader` | `src/Diten.PlanningService.Infrastructure/Features/DemandPlanning/UnconfiguredBoundRunBindingReader.cs` |
| Bağlı tarihsel okuyucu `BoundRunDemandReader` | `src/Diten.PlanningService.Persistence/Features/DemandPlanning/BoundRunDemandReader.cs` |
| DI | `DemandPlanningServiceCollectionExtensions.cs` (2 satır) |

MOD-0189 DL-2 yalnız `IBoundRunBindingReader` kaydını kalıcı bağı okuyan Mongo uygulamasıyla değiştirir; okuyucu seam'in her
alanını anlık görüntüye karşı yeniden doğrular (seam'e körü körüne güvenmez).

## AC → test → sonuç (gerçek geçici Mongo `rs-mod0188`, 127.0.0.1:32188)

| AC | Test | Sonuç |
|---|---|---|
| AC-D30 | `BoundRun_SupersededContent_OnlyThroughVerifiedBindingForItsOwnSeries`, `BoundRun_BindingFieldsAreReverifiedAgainstTheSnapshot`, `V2ReadHttp_ThirdConsumerSop_PublishedOnlyAndNoSupersededContent` (`runId` vb. parametreyle 409, satır yok), `DemandV2Http_HasNoBoundRunEndpointAndEveryActionNeedsUserPermission`, mevcut `Read_SupersededAndInvalidatedAreNotNormalPlanningReads` | yeşil |
| AC-D31 | `BoundRun_PageSizeCursorAndExpectedRowCountGuards`, `BoundRun_CursorCannotCrossSeriesOrSnapshotReader`, `V2ReadHttp_RowAndAuditPageDefaultsAndLimits` (varsayılan 200 / 100, 501 / 201 → 409), mevcut `Read_TamperedAndExpiredCursorFailClosed`, `V2ReadApi_SupersededAndInvalidated_StatusOnly_SeparateAudit` | yeşil |
| AC-D32 | `EventSchema_ReasonCategoryVocabulary_EqualsApiImpactCodes`, `Outbox_Invalidated_UsesApiVocabularyAndKeepsImpactOnRecordOnly`, `Outbox_PublishedAndInvalidated_ConformToOwnedDraftSchema` (güncellendi) | yeşil |
| AC-D33 | `Invalidate_WithoutVerifiedBusinessImpact_LeavesNoDecisionOrEvent` (mevcut), `Outbox_Invalidated_UsesApiVocabularyAndKeepsImpactOnRecordOnly` | yeşil |
| AC-D34 | `BoundRun_NonUuidProducerWarehouse_FailsClosed`, `BoundRun_DigestUsesProducerBytesWithoutWarehouseReformatting` | yeşil |
| AC-D35 | Ölçüm kaydı `docs/records/audits/2026-12/mod0188-q6-warehouseid-uuid-count-2026-12-07.md` (sıfır değil → metin kalır); `ProducerDigest_FixedSnapshot_IsPinned` | yeşil (paylaşılan veri sayımı canlı tur, QQ-3) |
| AC-D36 | `BoundRun_UserReaderNeedsPermissionScopeAndSeries_SystemReaderOnlyBoundSeries`, `DemandV2Http_HasNoBoundRunEndpointAndEveryActionNeedsUserPermission`, mevcut `V2ReadHttp_JwtRoutingPermissionsTenantAndJson_AreEnforced` (403 / 404) | yeşil |
| AC-D37 (a) | `BoundRun_SupersededContent_…`, `BoundRun_SeamIsAskedBeforeEveryPage` (6 sayfa = 6 seam çağrısı; sayfa arasında iptal → içerik yok) | yeşil |
| AC-D37 (b) | Yarış: `Publish_ConcurrentSameRequest_LeavesOneEventAndOneSnapshot`, `Publish_ConcurrentCyclesForOnePeriod_KeepOneCurrentBaseline`, `PublishedAndSuperseded_DirectVersionRacesCannotChangeContentOrAudit`; rollback: `Publish_OutboxFailure_RollsBackEveryWrite`, `Publish_AuditFailure_RollsBackStateSnapshotSlotAndOutbox`, `Publish_Superseded{Outbox,Audit}Failure_…`; yeniden başlatma (yeni): `BoundRun_AfterRestartEquivalent_SnapshotAndPendingEventSurvive`; özet bozulması: `PublishedSnapshot_CorruptRowCannotBeReadPartially`, `V2ReadHttp_CursorScopeLossAndCorruptSnapshot_FailClosed`; olay kaybı: `V2Outbox_BrokerFailure_RetriesWithoutLosingIntent` | yeşil |
| AC-D38 | `V2ReadHttp_ThirdConsumerSop_PublishedOnlyAndNoSupersededContent` (süreç içi HTTP host, QQ-4); Gateway 5000 kolu canlı turda (CCC-28 (b)) | yeşil / Gateway kolu açık |

"Yeniden başlatma" vakası süreç içi eşdeğerdir (yeni context / okuyucu / outbox işleyicisi); gerçek süreç yeniden başlatması değildir.

## Sabotaj (ayrık LF worktree `erp-vnext-wt-0188-dl3-sab` @ `dd88d7f49`; hedefli 58 test; geri alma sha256 eşit, `git status` temiz)

| S | Değişiklik | Kırmızı test(ler) |
|---|---|---|
| S-1 | seam yanıtında bağ nesnesi varsa sonuç ne olursa olsun "bağ var" | `BoundRun_SupersededContent_…`, `BoundRun_SeamIsAskedBeforeEveryPage` |
| S-2 | `PublishedSnapshotPageReader` durum kapısı kaldırıldı | `Read_SupersededAndInvalidated…`, `V2ReadHttp_ThirdConsumerSop_…`, `V2ReadHttp_ScopeOutage…`, `V2ReadApi_SupersededAndInvalidated…`, `Invalidate_CurrentPublished_…` |
| S-3a/b/c | satır sınırı 501 / denetim sınırı 201 / bağlı sınır 501 | `V2ReadHttp_RowAndAuditPageDefaultsAndLimits` (+ `V2ReadApi_Superseded…`) / `BoundRun_PageSizeCursor…` |
| S-4a/b | cursor `runId` bağı / süre denetimi kaldırıldı | `BoundRun_PageSizeCursorAndExpectedRowCountGuards` |
| S-5 | `demandExpectedRowCount` denetimi kaldırıldı | `BoundRun_PageSizeCursorAndExpectedRowCountGuards` |
| S-6 | outbox `ContentIntegrity` → eski ad | `Outbox_Invalidated_UsesApiVocabulary…`, `Outbox_PublishedAndInvalidated_…` |
| S-7 | `InvalidationMongoStore` iş etkisi boşluk koşulu kaldırıldı | `Invalidate_WithoutVerifiedBusinessImpact_…` |
| S-8 | özet hesabında depo kimliği UUID "D" biçimine çevrildi | `BoundRun_DigestUsesProducerBytes…`, `ProducerDigest_FixedSnapshot_IsPinned` |
| S-9 | uygulanmadı (Q-6 sıfır olmayan kol) | — |
| S-10 | sistem aktörünün seri sınırı kaldırıldı | `BoundRun_SupersededContent_…`, `BoundRun_UserReader…_SystemReaderOnlyBoundSeries` |
| S-11 | `status` ucundan `[HasPermission]` kaldırıldı | `DemandV2Http_HasNoBoundRunEndpoint…`, `V2ReadHttp_JwtRouting…`, `V2ReadHttp_ThirdConsumerSop_…`, `V2ReadApi_RoutesPermissionsAndWireEnums_AreDistinct` |
| S-12 | seam yalnız ilk sayfada soruldu (önbellek) | `BoundRun_SeamIsAskedBeforeEveryPage` |

Geri alma sonrası yeşil: 58/58.

## Takım (filtresiz, `MOD0188_TEST_MONGO_URI` ile)

| Koşu | Toplam | Geçen | Kırmızı | Atlanan |
|---|---|---|---|---|
| Dilim başı (`108e6137e` = `origin/main`) | 411 | 410 | 1 | 0 |
| Dilim sonu | 426 | 425 | 1 | 0 |

Tek kırmızı iki uçta da `RabbitMqOptIn_ConsumesCommittedOutboxEventAndMatchesMongoReceipt` (RabbitMQ yok; taban kırmızısı).

## Kapsam ölçümü

`git diff 108e6137e..HEAD -- gateway/ docs/analysis/contracts/demand.openapi.yaml services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml RevisionReadController.cs` boş.
`ocelot.json:3-17` demand rotaları aynı (`localhost:5068`, genel rota); yeni HTTP ucu eklenmediği için bağlı okuma dışarı açılmaz.
Olay şeması sha256 (LF): önce `6ae5f336…69a`, sonra `bc359025…aea`. Demand v2 DRAFT kalır.
