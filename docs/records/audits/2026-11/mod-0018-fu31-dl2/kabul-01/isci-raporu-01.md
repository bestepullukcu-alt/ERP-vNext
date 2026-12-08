# AUTH-FU31-DL2 — işçi raporu (SOP §22)

Prompt PSS-AUTH-FU31-DL2-P v1.2 · prompt-sha256 `65951241cc856467770c58194daa531614b596658254ac6a7a51067fc8065b3a` (worker `git show b3706bf22:…` ile ölçtü, eşit) · 2026-11-19

## Agent Verdict

**TAMAM — dur koşulu oluşmadı.**

- DL-2'nin bütün kapsamı yazıldı ve yerel olarak commit'lendi: D-1…D-9, AC-18…AC-20, AC-26 (iv).
- Tasarım kaydı 02'nin test tablosundaki her vakanın testi var.
- 21 sabotajın 21'i adı verilen testi kırmızı yaptı. Her dosya geri yazıldı; sha256 sabotaj öncesiyle aynı.
- Son durumda iki takım da yeşil: DOĞRULA 1 = 1603 / 0, DOĞRULA 2 = 3065 / 0, atlanan 0. Release derlemesi 0 hata verdi.
- Push, PR ve merge yapılmadı.

## Branch / HEAD

| | Değer |
|---|---|
| Dal | `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner` (değiştirilmedi) |
| Expected HEAD (başlangıç) | `e2c008d09b9556267475e06632a56a4c1da646e4` (ölçüldü, eşit; ağaç temizdi) |
| Son HEAD | `ca1094e5d3bddeb6954354d790aa2eb837b94ad0` |
| Commit | `ca1094e5d` feat(auth): MOD-0018-FU31 DL-2 — q10a Viewer outbound-read retraction runner (design record 02) |

Yalnız açık dosya yollarıyla stage edildi. Stash, reset, rebase, push ya da PR yok.

## Worktree status

- Commit sonrası `git status --short` boş. `TestResults/` git tarafından yok sayılıyor.
- **Ek worktree (CT notu üzerine):** `git worktree add --detach …/scratchpad/base-e2c008d09 e2c008d09` ile açıldı.
  - Tam yol: `<CT geçici çalışma alanı>`.
  - Bu worktree temiz DOĞRULA 2 tabanı içindir. Kaldırılmadı ve `rm` kullanılmadı; kaldırma kararı CT'nindir (`git worktree remove`).

## Changed files (AC-17)

`git diff --name-only e2c008d09..HEAD` → 9 dosya. Hepsi İzinli yollarda. `git diff --check` temiz.

| Dosya | İzinli mi | Değişiklik |
|---|---|---|
| `src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs` | evet | D-1. Dört varsayılanlı `Definition` alanı: `TargetRoleName = Admin`, `RetractionPolicy = EntitlementAware`, `CandidateModuleCode = null`, `Audit = PerDecision`. `Grant` alanları `SourceModuleCode` ve `AssignedAt`. `IsCandidate` (ASCII duyarsız / ASCII dışı ordinal). `Plan`'a AlwaysRevoke dalı ve isteğe bağlı aday işlevi |
| `src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs` | evet (yeni) | D-2 tanımı |
| `src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs` | evet | Koşucu: D-3…D-8 |
| `src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs` | evet | Üçüncü tanım; recorder kapsamdan alınır; özet satırı rol adını ve Clean'i söyler |
| `src/Diten.AuthService.Application/Common/Interfaces/IRolePermissionRepository.cs` | evet (sahip kaydı 10) | `TryRemoveByIdAsync(id, tenantId, assignedAt, ct)` |
| `src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs` | evet (sahip kaydı 10) | Süzgeç `IsDeleted = false` ve `AssignedAt = ömür` alır |
| `src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` | evet (sahip kaydı 10) | Tek satır: çağrı yeri `grant.AssignedAt`'ı geçirir |
| `tests/…/Roles/EntitlementPermissionSyncServiceTests.cs` | evet (sahip kaydı 10, "sahte depolar") | Tek satır: sahte deponun imzası; davranış aynı |
| `tests/…/Authorization/Q10aViewerOutboundReadRetractionTests.cs` | evet (yeni) | 6 saf test ve 17 gerçek Mongo testi (23) |

- `Q358ShipmentGrantRetractionTests.cs` ve `G7SandopCapacityGrantRetractionTests.cs` hiç değişmedi; kurucu çağrısı da gerekmedi.
- Korunan yollara dokunulmadı: DI dosyaları, appsettings, `Q358ShipmentGrantRetraction.cs`, `DefaultRolePermissionTemplate.cs`, profil, recorder dosyaları, `RoleAuditEvents.cs`, envanter testi, DL-1 Mongo testi, InventoryService / Platform / gateway / frontend.
- Geçici sabotaj düzenlemeleri (`EntitlementSyncConsumer.cs`, `RoleAuditEvents.cs`) kalıcı farkta yok.

## Contract flow

**Hosted service.** `Q10aViewerRetraction:Mode` okunur; yoksa `Off` (`ParseMode`). DryRun ya da Apply ise `RunAsync(db, Q10a, mode, readEntitlement, logger, ct, recorder: scope.GetService<IRoleAuditRecorder>())` çağrılır. Özet satırı: `{Retraction} … finished, clean {Clean}: {Roles} {RoleName} role(s), planned, converted, soft-deleted, not applied, withdrawn, repaired, unknown, failed`.

**Runner, q10a yolu.**
1. `Off` → hiçbir okuma yapılmadan dönülür.
2. Kip Apply, şema RowLifetime ve recorder yok → `InvalidOperationException`.
3. İzinler okunur. Hedef roller: `Name = Viewer`, `IsSystem`, `!IsDeleted`, `TenantId ≠ Empty`. Bunların canlı satırları okunur.
4. Kiracılar gezilir:
   - Apply + RowLifetime: rolü olan bütün kiracılar.
   - Öbür durumlar: satırı olan kiracılar. Aday yoksa ve tamamlama yoksa kiracı atlanır.
5. AlwaysRevoke'ta hak okunmaz → `Plan` (hepsi SoftDelete).
6. Plandaki her satır için:
   - `[AfterPlan]`;
   - nesil seçimi (1024 üst sınır);
   - `recorder.RecordOnceAsync(Revoked(L,k), role_permission_revoked, gövde)`;
   - `[AfterAudit]`, ardından mevcut `hook`;
   - tek `rpCol.UpdateOneAsync`. Süzgeç: Id, TenantId, `!IsDeleted`, AssignedAt; kaynak koşulu yalnız tanımdan: `Or(System|alan yok, Module ∧ ^kaçışlı-kod$ /i)`;
   - silme olduysa: `[AfterDelete]`, sonra hızlı kontrol: geri çekme varsa `Revoked(L,k+1)` recorder ile, `recordedLate`;
   - silme olmadıysa: `ownRow` ve izin katalogdan kalkmışsa yalnız yerel geri çekme (`InsertOnceAsync`).
7. Plandan sonra K-C, sonra K-D (yalnız Apply + RowLifetime, kiracının try bloğunda).
8. Sürüm artışı iç `finally`'de; `changedAny` iç bloğun dışında tanımlı.

**Q358 / G7 yolu.** Bugünkü `AuditId`, `InsertOnceAsync`, süzgeç, gövde ve kendi `…_not_applied` satırları aynen kalır. Tek fark NASIL'daki iç `finally`'dir. `AC19` ve Q358/G7 testleri değişmeden yeşil.

## Failure paths

| Durum | Davranış | Test |
|---|---|---|
| Kanca fırlatır (her nokta) | Kiracının `catch`'i yakalar; o kiracının işi durur (plan, K-C, K-D), kiracı `FailedTenants`'a girer, öbürleri sürer | D-4a, D-5b, Sürüm |
| Silmeden sonra hata | Sürüm yine artar (iç `finally`) | `Version_…` |
| recorder yok + Apply | Fırlatır; hiçbir şey yazılmaz. DryRun ve Off recorder'sız koşar | `Apply_without_the_recorder_…` |
| Yerel yazım hatası (adım 2) | Silme yapılmaz, kiracı başarısız (RecordOnceAsync yerel hatayı yutmaz) | tasarım gereği (DL-1 recorder sözleşmesi) |
| Süzgeç planlanan satırı reddeder | `0` döner; F-3 kuralı uygulanır; K-C geri çeker | D-4d (kabul edilen sınır D-4/tur 4 bulgu 5: o satırın "revoked" kaydı iletilmiş olarak kalır) |
| İzin katalogda yok | Erken dönüş, onarım yok | tasarım gereği (bugünkü satır 81) |
| `IncrementAsync` hatası | Dış `catch`; öbür kiracılar sürer | tasarım gereği |

## Tests

| Ölçüm | Taban (e2c008d09) | Son (ca1094e5d) | Fark |
|---|---|---|---|
| DOĞRULA 1 — filtre `Authorization\|Roles\|Operational` | 1580 geçti / 0 kaldı / 0 atlandı (11:19 uptime 10.24) | **1603 / 0 / 0** (12:23 uptime 6.70) | +23 = yeni q10a testleri |
| DOĞRULA 2 — tam Auth takımı | 3042 / 0 / 0 (11:42 uptime 11.27; **ayrık worktree**) | **3065 / 0 / 0** (12:29 uptime 3.57) | +23; tabandaki kırmızı yok, yeni kırmızı yok |
| DOĞRULA 3 — `dotnet build …Api.csproj -c Release` | — | **Oluşturma başarılı, 0 hata**, 5 uyarı (12:41 uptime 7.77) | uyarılar değişmeyen dosyalarda: TenantPasswordLink CS8604, Persistence/DependencyInjection CS0618, ServiceClientIdentityRepository CS8619, ServiceClientOperationalPersistenceRegistration CS0618 |

**DOĞRULA 2 tabanı — CT notuna göre seçilen yol: ayrık worktree.**
- İlk tam taban koşusunda derleme benim ilk düzenlememden önce bitmişti. Ama test aşaması düzenlemelerle çakıştı; kaynak okuyan guard testleri bu yüzden kirlenebilirdi.
- O koşu durduruldu ve sayıları kullanılmadı.
- DOĞRULA 2, `e2c008d09` üzerindeki ayrık worktree'de yeniden koşuldu (yukarıdaki yol).
- DOĞRULA 1 tabanı temizdir: 11:19–11:27 koştu; ağaçtaki ilk değişiklik ondan sonra yapıldı (taslaklar o sırada scratchpad'deydi).

**Test adı karşılaştırması (taban TRX ↔ son TRX):**
- Eksik test yok.
- Yalnız 7 teori vakasının görünen adı değişti: zaman damgası ya da rastgele token taşıyorlar (`Permission { CreatedAt = … }`, `token: "…"`). Hepsi iki koşuda da geçti.
- Son koşuda `Passed` dışında sonuç yok.

## Persistence evidence

- Gerçek, sahipli Mongo kullanıldı:
  - `DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod`, `DITEN_REQUIRE_OWNED_MONGO=1`;
  - fikstür `DisposableAuthMongoReplicaSet` (loopback, 27017 değil);
  - yeni veritabanı `diten_auth_fu31_dl2_itest`. Her test bu DB'yi düşürüp yeniden kurar, çünkü koşucu bütün kiracıları okur.
- Üretim dizinleri `MongoDbIndexConfigurations.EnsurePermissionOnboardingIndexesAsync` ile kuruldu (benzersiz `(RoleId, PermissionId, TenantId)`; canlanma bu dizine dayanır).
- Üretim recorder zinciri kullanıldı (`RoleAuditRecorder → RbacAuditRecorder → AuthAuditService`). Yalnız Platform ucu kayıt tutan bir sahtedir; iletimleri sayar.
- 17 Mongo testi koştu, her biri yaklaşık 0,4–1,3 sn. Atlanan 0, NotExecuted 0.
- AC-18 (i), Off kipinde Mongo komut izleyicisiyle (`MongoCommandProbe`) "sıfır komut" iddia eder.

## Security / RBAC / Tenant evidence

- **Kiracı:**
  - Satırlar kiracıya göre gruplanır; rolüyle kiracısı uyuşmayan satır yalnız günlüğe yazılır.
  - Silme süzgeci `TenantId`'yi okunan değerle bağlar. K-C okuması `TenantId = rolün kiracısı` ile süzer. K-D satırı `Id + TenantId` ile okur.
  - Denetim okumaları kiracı sınırlıdır (`ExistsAsync` / `ListByEventAsync`).
  - N1: aday olmayan kiracı aynen kalır (içerik karşılaştırması). Kiracı başına hata öbürünü durdurmaz.
- **RBAC:**
  - Yeni uç, izin anahtarı, rota, dizin, koleksiyon ya da şema yok.
  - Koşucu yalnız tanımın sistem rolünü (Viewer) ve tek anahtarı okur.
  - `Manual` ve başka modül satırı iki korumayla korunur: `IsCandidate` ve tanımdan kurulan süzgeç (D-4d, AC-20, N1).
- **Denetim:**
  - Önce kayıt, sonra silme (AC-18 kanca iddiası).
  - "revoked" kaydı recorder ile yazılır ve yalnız yazan çağrı iletir (D-6, D-4a).
  - Granted kaydı yazılmaz (D-4b). Geri çekme yalnız yereldir (T-4).
- **Günlük:** Satır günlüğü kiracı ve rol kimliği, anahtar ve eylemden ibarettir; kişisel veri yok.

## Sabotaj başına kırmızı test adı

Tam tablo: `auth-fu31-dl2-sabotage-table.md`. Yamalar ve koşu öncesi uptime: `auth-fu31-dl2-sabotage-diffs.md`. Kısa liste (adı verilen kırmızı test):

| Sabotaj | Adı verilen kırmızı test |
|---|---|
| AC-18 (rol adı Admin) | `AC18_off_reads_nothing_dryrun_writes_nothing_apply_retracts_the_viewer_rows_audit_first_and_a_replay_is_a_no_op` (+13) |
| AC-19 (Plan ilkeyi yok sayar) | `Entitled_converts_a_normalized_code_counts_unknown_skips` (+4 Q358/G7) |
| AC-20 (IsCandidate kaynak modül koşulu yok) | `AC20_the_plan_and_IsCandidate_take_only_the_putaway_sourced_module_grant`, `AC20_a_tenant_with_only_the_putaway_module_row_is_retracted_other_sources_get_no_audit_row`, `D1_…` |
| AC-26 (iv) (a) tüketici katalogdan verir | `AC26_iv_no_depot_role_appears_in_a_tenant_without_the_entitlement_through_sync_consumer_revoke_and_runner` |
| AC-26 (iv) (b) Revoke depo dalı `createMissing: true` | `AC26_iv_…` |
| E-5 (kimlikten AssignedAt çıkar) | `E5_a_row_revived_as_manual_keeps_the_old_lifetimes_record_and_is_neither_recorded_nor_touched` (+8) |
| D-4a ("yazılmışsa k+1") | `D4a_a_run_stopped_after_the_record_finishes_with_the_same_record_forwarded_once`, `D5c_…` |
| D-4b (eksik granted adımı) | `D4b_a_module_row_and_a_system_row_each_get_one_revoked_record_forwarded_once_and_no_granted_record` (+5) |
| D-4d (i) süzgeç okunan değere bağlı | `D4d_the_soft_delete_filter_refuses_a_manual_row_and_another_modules_row_that_a_broken_plan_takes`, `AC18_…` |
| D-4d (ii) süzgeçte kaynak koşulu yok | `D4d_…` |
| D-5a (K-C yok) | `D5a_T4_kc_withdraws_the_dangling_record_of_a_live_row_locally_and_forwards_nothing` |
| D-5b (1) K-D yalnız q10a kaynağı | `D5b_kd_repairs_a_withdrawn_record_whose_row_is_gone_in_a_tenant_without_live_rows` |
| D-5b (2) tamamlama yalnız canlı satırlı kiracıda | `D5b_…` |
| D-5c (q10a kimliği → Q358 AuditId) | `D5c_the_record_the_depot_sync_wrote_for_the_same_lifetime_stays_the_only_one` (+7) |
| D-6 (revoked InsertOnceAsync ile) | `D6_the_runner_forwards_its_revoked_record_once_when_the_depot_sync_loses_the_race` (+5) |
| D-9a (süzgeçte AssignedAt yok) | `D9a_a_row_revived_with_a_new_lifetime_is_not_removed_by_the_old_lifetime` |
| D-9b (süzgeçte IsDeleted yok) | `D9b_a_soft_deleted_row_is_not_removed` |
| N1 (Manual aday ve süzgeçte) | `N1_a_tenant_with_only_non_candidate_rows_stays_exactly_as_it_was` (+7) |
| T-4 (geri çekme recorder + Operations) | `D5a_T4_…`, `RoleAuditEventNamingTests.The_forwarded_vocabulary_is_exactly_the_five_role_events_and_the_skip` |
| Sürüm (artış finally dışında) | `Version_a_tenant_that_fails_after_a_delete_still_has_its_role_assignment_version_bumped` |
| Envanter (ikinci `rpCol.UpdateOneAsync`) | `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` |

**Yöntem:**
- Her sabotaj tek üretim kodu yamasıdır ve ayrı bir yük kapılı derleme + test koşusunda denendi. Derleme hatası olan koşu yok.
- Geri alma dosya içeriğini aynen geri yazar; sha256 her seferinde aynı çıktı (21/21).
- "Yeşil" kanıtı: geri alınmış kod `ca1094e5d` ile bayt bayt aynıdır ve son DOĞRULA 1 / 2 koşuları bu kodda yeşildir.

**D-9c ve T-4 notları:**
- D-9c olumlu kontroldür; sabotajı yoktur ve yeşildir.
- T-4 sabotajında DL-1'in kendi T-4 testi yeşil kaldı. Sabotaj yalnız koşucunun geri çekmesini yönlendirir; DL-1'in yolu değişmedi.

## AC başına durum

| AC | Durum | Kanıt |
|---|---|---|
| AC-16 | geçti (işçi adımı) | `pack_approval check --deferred` çıkış 0 (aşağıda). Sabotajı CT adımı |
| AC-17 | geçti | 9 dosya, hepsi İzinli yollarda; `git diff --check` temiz. Sabotajı CT adımı |
| AC-18 (i)–(iv) | geçti | `AC18_off_reads_nothing_dryrun_writes_nothing_apply_retracts_the_viewer_rows_audit_first_and_a_replay_is_a_no_op` |
| AC-19 | geçti | `AC19_q358_and_g7_stay_admin_entitlement_aware_system_only_and_the_host_runs_three_definitions`; Q358 ve G7 testleri değişmeden yeşil (DOĞRULA 1 içinde) |
| AC-20 (Mongo + birim) | geçti | `AC20_a_tenant_with_only_the_putaway_module_row_is_retracted_other_sources_get_no_audit_row`, `AC20_the_plan_and_IsCandidate_take_only_the_putaway_sourced_module_grant` |
| AC-26 (iv) | geçti | `AC26_iv_no_depot_role_appears_in_a_tenant_without_the_entitlement_through_sync_consumer_revoke_and_runner`: B'de sırayla (i) senkron, (ii) tüketici Grant olayı, (iii) RevokeModuleAsync, (iv) Apply; her adımın öncesinde ve sonrasında B'nin rol sayısı eşit. A'da DL-1 eşitlemesiyle 3 rol oluşur |

## Tasarım kaydı 02 vakaları

| Vaka | Test | Sonuç |
|---|---|---|
| D-1 / D-2 (tanım, IsCandidate, ilke, seam) | `D2_q10a_is_the_viewer_outbound_read_always_revoked_with_lifetime_ids`, `D1_IsCandidate_ignores_ascii_case_only_and_takes_system_but_never_another_key`, `AlwaysRevoke_soft_deletes_every_candidate_whatever_the_entitlement_says`, `D7_the_candidate_seam_replaces_IsCandidate_in_the_plan` | geçti |
| E-5 | `E5_a_row_revived_as_manual_keeps_the_old_lifetimes_record_and_is_neither_recorded_nor_touched` (canlanma ≥ 1 ms sonra; `L2 ≠ L1` iddia edilir) | geçti |
| D-4a | `D4a_a_run_stopped_after_the_record_finishes_with_the_same_record_forwarded_once` | geçti |
| D-4b | `D4b_a_module_row_and_a_system_row_each_get_one_revoked_record_forwarded_once_and_no_granted_record` | geçti |
| D-4d (i), (ii) | `D4d_the_soft_delete_filter_refuses_a_manual_row_and_another_modules_row_that_a_broken_plan_takes` | geçti |
| D-5a | `D5a_T4_kc_withdraws_the_dangling_record_of_a_live_row_locally_and_forwards_nothing` | geçti |
| D-5b | `D5b_kd_repairs_a_withdrawn_record_whose_row_is_gone_in_a_tenant_without_live_rows` | geçti |
| D-5c | `D5c_the_record_the_depot_sync_wrote_for_the_same_lifetime_stays_the_only_one` | geçti |
| D-6 | `D6_the_runner_forwards_its_revoked_record_once_when_the_depot_sync_loses_the_race` | geçti |
| D-9a / D-9b / D-9c | `D9a_a_row_revived_with_a_new_lifetime_is_not_removed_by_the_old_lifetime`, `D9b_a_soft_deleted_row_is_not_removed`, `D9c_a_live_row_of_the_same_lifetime_is_removed` (L1 / L2 saklanan belgeden okunur) | geçti |
| N1 | `N1_a_tenant_with_only_non_candidate_rows_stays_exactly_as_it_was` (IsDeleted, DeletedAt, UpdatedAt, UpdatedBy, GrantSource, SourceModuleCode, AssignedAt + roller; denetim, iletim ve sürüm yok) | geçti |
| T-4 | `D5a_T4_…` (sıfır iletim; olay `Operations`'ta yok); DL-1 T-4 ve `Operations` sabitleme testi yeşil | geçti |
| Sürüm | `Version_a_tenant_that_fails_after_a_delete_still_has_its_role_assignment_version_bumped` | geçti |
| Envanter | `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` değişmeden yeşil | geçti |
| Recorder zorunluluğu (D-6) | `Apply_without_the_recorder_refuses_to_run_dryrun_and_off_do_not_need_it` | geçti |
| T-3 | tasarım kaydı 02 gereği kaldırıldı ("canlı ama değişmemiş" dal yazılmadı) | — |

## pack_approval check --deferred (AC-16)

`python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md --ref HEAD --deferred`

```text
PACK-APPROVAL v1 — execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md @ HEAD · dal onayı okuması (S-115)
hesaplanan risk: HIGH
  - ilk onay — paketin onaylı bir önceki sürümü yok
inceleme (CT-APR-02): gerekli — onaylı önceki sürüm yok (ilk onay ya da iptal sonrası)
  - başka sürümlere 3 inceleme (UYGUN DEĞİL: 0) — bu sürüm için sayılmaz
  - dal onayı (S-115): 1 inceleme satırı henüz main'de değil — insan adımı modül PR'ında ölçülür
  - bu sürüm için 1 inceleme: claude KOŞULLU
insan adımı: beklemede — modül PR'ı başka bir kişi tarafından birleştirilince ölçülür (dal onayı, S-115)
sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-11-16 · dal onayı: insan adımı beklemede, modül PR'ında ölçülür (S-115)
çıkış: 0
```

(Koşuldu: HEAD `e2c008d09` iken, kod değişmeden önce. Paket bu işte değişmedi.)

## Kapalı yazıcı envanteri

- `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` envanter dosyası değişmeden **yeşil** (DOĞRULA 1 ve 2).
- Koşucunun otorite çağrı yerleri aynı kaldı: tek `rpCol.UpdateOneAsync`, tek `collection.InsertOneAsync` (yardımcı), tek `versions.IncrementAsync`.
- Recorder alıcısı `IRoleAuditRecorder?` / `IRoleAuditRecorder` türüyle bildirildi; "otorite yazıcısı değil" listesine düşer.
- `new AuthAuditService(database)` üzerinde yalnız `ExistsAsync` / `ListByEventAsync` çağrılır; ikisi de mutasyon biçiminde değil.
- `RolePermissionRepository` ve `EntitlementPermissionSyncService` çağrı sayıları da değişmedi.
- Sabotajda ikinci `rpCol.UpdateOneAsync` testi kırmızıya çevirdi.

## Uygulama notları ve kayda geçecek ayrıntılar (karar değil, ölçüm)

- **Ad değişikliği:** `Result.AdminRolesScanned` → `RolesScanned`, çünkü hedef rol artık tanımdan geliyor. Tek kullanıcısı barındırılan servisti ve güncellendi. `Result`'a varsayılanlı `Withdrawn` ve `Repaired` eklendi.
- **Parametre adı:** `Plan`'ın parametresi `adminGrants` → `grants` oldu. Konumsal çağrılar etkilenmedi.
- **Recorder çözümü:** Barındırılan servis recorder'ı `GetService` ile alır. Recorder yoksa q10a Apply fırlatır ve "could not run" olarak günlüğe yazılır. Q358 / G7 etkilenmez.
- **K-C geri çekmesinin `before` alanı:** canlı satırın o anki gerçek kaynağını yazar. D-5a fikstüründe bu `Manual`'dır (fikstür kaynağı aynı ömürde değiştiriyor; üretimde bu yol yok).
- **K-D onarımının `before` alanı:** geri çekme kaydından gelir. DL-1 gövdesinde `before` olmadığı için onarımda boş kalır (tasarım D-5).
- **Kabul edilen sınır:** D-4d testinde bozuk seam'in planladığı iki satır için "revoked" kaydı iletilir, sonra K-C onu yerelde geri çeker. Tasarımdaki sınırın (tur 4 bulgu 5) gerçek Mongo'daki görünümü budur; üretim seam'i `null`'dır.
- **CT'ye kalan adımlar:** dev DryRun sayımı, AC-16 / AC-17 sabotajları ve kayıtlı kanıt koşusu CT adımlarıdır; worker ortam değişkeni koymadı ve dev servisini başlatmadı. `Apply` hiçbir ortamda açılmadı.
