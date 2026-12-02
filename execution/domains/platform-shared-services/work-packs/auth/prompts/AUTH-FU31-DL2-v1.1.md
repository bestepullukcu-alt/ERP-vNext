@[.antigravity/agents/backend-architect.md]
WP: AUTH-FU31-DL2 · Prompt PSS-AUTH-FU31-DL2-P v1.1
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner · Expected HEAD: e2c008d09b9556267475e06632a56a4c1da646e4 · Worktree: /private/tmp/claude-501/-Users-alitufanoglu-ERP-vNext/4ae208ce-bd3d-4be2-8a41-adbda964c44c/scratchpad/wt/auth-fu31-dl2
Risk: HIGH · §9.1 sinyalleri: yetki, kiracı, silme, denetim
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md
İzinli yollar: services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs, services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q10aViewerOutboundReadRetractionTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q358ShipmentGrantRetractionTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/G7SandopCapacityGrantRetractionTests.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRolePermissionRepository.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, services/Diten.AuthService/src/Diten.AuthService.Persistence/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Application/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q358ShipmentGrantRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RbacAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRoleAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IAuthAuditService.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/AuthAuditService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/ExportGrantBackfillRunner.cs, services/Diten.AuthService/src/Diten.AuthService.Api/appsettings*, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs, services/Diten.InventoryService/**, services/Diten.Platform/**, gateway/**, frontend/**
Kapsanan dilim: DL-2

Önce oku (sırayla):
1. docs/records/decisions/2026-11/mod-0018-fu31-dl2-design-02.md — DL-2 için bağlayıcı tasarım (D-1…D-9, test tablosu); sahip kayıtları 10 ve 11 ile birlikte pakete ve tasarım kaydı 01'e göre önceliği kaydın kendi öncelik cümlesindedir
2. docs/records/decisions/2026-11/mod-0018-fu31-decisions-11.md — D-6 (koşucunun revoked kayıtları recorder ile iletilir) ve D-4/1 (koşucu granted yazmaz)
3. docs/records/decisions/2026-11/mod-0018-fu31-decisions-10.md — D-9: DL-1'in TryRemoveByIdAsync'i ömre bağlanır; eklenen üç dosya ve sahte depo
4. execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md — DL-2 bölümleri: Repo Scope "DL-2 — Auth üretim kodu" ve "DL-2 — Auth testleri", Runtime Constraints "DL-2 — Viewer geri alma koşucusu (Q358 deseni)", yazıcı envanteri notları, AC-18…AC-20, Audited Events, Teslim dilimleri
5. docs/records/decisions/2026-11/mod-0018-fu31-dl1-design-01.md — K-A…K-E, F-3 (dört silme yolunda geçerli; tasarım kaydı 02 DL-2 için uygular)
6. docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md — K-4, K-5 (c), K-17 tanımı
7. docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md — yerel kesin, merkezi en iyi çaba; MOD-0178 ölçümü (a)–(c)
8. docs/records/decisions/2026-11/mod-0018-fu31-decisions-08.md — AuthAuditService okuma üyeleri (ExistsAsync, ListByEventAsync), kiracı sınırlı
9. docs/records/decisions/2026-11/mod-0018-fu31-decisions-07.md — paket onayı («onayla», 2026-11-16) ve koddan önceki kapılar; kapı 1 ("onay satırı main'de") S-115 dal onayıyla okunur: S-115 ayrı bir sahip kararıdır (2026-11-01, dal onayı paketi); emsal DL-1 kabul kaydının "dal onayı okuması" (docs/records/audits/2026-11/mod-0018-fu31-dl1/kabul-01/KABUL.md)
10. execution/approvals/approvals.tsv — 07db3711… onay satırı (--deferred)
11. docs/records/audits/2026-11/mod-0018-fu31-dl1/kabul-01/KABUL.md — DL-1 kabulü; açık kalan N1 (DL-2 test tablosunda)
12. AGENTS.md
13. .antigravity/rules/multi-tenancy.md
14. .antigravity/rules/security-jwt.md
15. .antigravity/rules/git-safety.md
16. .antigravity/rules/cross-module-change-consent.md
17. services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs — bugünkü koşucu
18. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q358ShipmentGrantRetractionTests.cs — plan + gerçek Mongo test deseni, kanca kullanımı
19. services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs — DL-1'in nesil seçimi (MaxRevocationGenerations), K-C / K-D ve geri çekme gövdesi (salt okunur desen; yalnız TryRemoveByIdAsync çağrı yeri değişir)
20. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs — kapalı yazıcı envanteri ve "otorite yazıcısı değil" listesi (salt okunur)

Sözleşme yüzeyleri:
- API: «**Yetkisiz aktör:** bu paket uç açmaz.» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:601)
- İzin: «Tanım: rol `Viewer` (sistem rolü, `TenantId ≠ Guid.Empty`), tek anahtar `warehouse.outbound-shipments.read`, ilke `AlwaysRevoke`:» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:421)
- Test: «AC-18 (zorunlu) — Viewer geri alma koşucusu (DL-2, gerçek Mongo)» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:722)
- Sabotaj: «Sabotaj: tanımın rol adı `Admin` bırakılınca (genelleşme yapılmamış gibi) Viewer satırları kalır, Admin satırı silinir ve test kırmızıya döner.» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:722)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/mod-0018-fu31-dl2/DISCOVERY.txt@d25d5ba3d · sha256 398bb27adba4c1dcf07830712e38d0634642071d6926e4358ccf95d2ffd595d4
Keşif kararı 1: parent — kayıt satırı MOD-0018-FU31 bu işin kendi kimliğidir; bu iş paketin DL-2 dilimidir, yeni modül açılmaz
Keşif kararı 2: parent — paket MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion bu işin yetki paketidir (sha256 07db3711…, onaylı, S-115 dal onayı); ikinci ref DL-1'in kabul edilmiş işçi dalıdır (kule dalına birleşti)
Keşif kararı 3: yeni — gateway 'warehouse' → 5067 InventoryService'in rota ailesidir; bu iş uç açmaz ve gateway'e dokunmaz
Keşif kararı 4: yeni — Q34 (MVP-6) Returns and Claims UI kapsam onayı, kapanmış; yalnız kelime benzerliği, bu işle yol paylaşmaz
Keşif kararı 5: yeni — Q399 (MVP-6) Returns'ün Q357 geçici izin genişlemesine tarihli bağımlılığı; supplychain.shipments.* anahtarlarıdır, warehouse.* değil; bu iş ona dokunmaz
Keşif kararı 6: yeni — Q416 (MVP-6) Loads'ın aynı Q357 bağımlılığı; aynı gerekçe, bu iş ona dokunmaz
Keşif kararı 7: parent — WMS-MVP5-DL4 MOD-0178 DL-4 outbound backend'idir; bu işin tüketicisidir (MOD-0178 AC-76), InventoryService'e dokunulmaz

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.AuthService (Domain, Application, Persistence, Infrastructure) · test projesi services/Diten.AuthService/tests/Diten.AuthService.Application.Tests
- Aggregate / alanlar: entity değişmez; BaselineGrantRetraction.Definition'a dört isteğe bağlı alan (hedef rol adı, ilke, aday kaynak kümesi, denetim şeması); Grant'a iki isteğe bağlı alan (SourceModuleCode, AssignedAt); yeni tanım Q10aViewerOutboundReadRetraction
- Komut / sorgu listesi: yeni komut ve uç yok; barındırılan servis başlangıç koşusu (Off / DryRun / Apply)
- Neden kodları: yeni kod yok
- Doğrulayıcı kuralları: IsCandidate (tek aday koşulu) ve koşullu güncelleme süzgeci (tanımın aday kümesiyle sınırlı)
- İzin anahtarları: yeni anahtar yok; tek hedef anahtar warehouse.outbound-shipments.read
- Response<T> ve CustomBaseController: değişmez (uç yok)
- Alt ajan yönlendirmesi: kullanıcıya görünen metin yok; l10n gerekmez

NE: MOD-0018-FU31 DL-2 — paketin Teslim dilimleri tablosundaki DL-2 satırı ve DL-2 tasarım kaydı 02'nin tamamı: (1) BaselineGrantRetraction genelleşir (D-1): Definition'a hedef rol adı, ilke (EntitlementAware / AlwaysRevoke), aday kaynak kümesi ve denetim şeması (PerDecision / RowLifetime), hepsi varsayılanlı isteğe bağlı; Grant'a SourceModuleCode ve AssignedAt; tek aday koşulu IsCandidate. Q358 ve G7 bayt bayt aynı davranır. (2) Yeni q10a tanımı (D-2). (3) Koşucu: hedef rol tanımdan; AlwaysRevoke'ta hak okunmaz; RowLifetime için D-3 kimlikleri (PutawayPickingPackingAuditIds), D-4 silme sırası (granted yazılmaz; revoked recorder ile; tanıma bağlı koşullu yumuşak silme; hızlı kontrol; F-3 katalog kuralı; geri çekme yalnız yerel), D-5 tamamlama (rolü olan her kiracıda, önce K-C sonra K-D), sürüm artışı iç try/finally'de, adlandırılmış ikinci kanca (D-7). (4) Barındırılan servis üçüncü tanımı ekler, IRoleAuditRecorder'ı kapsamından koşucuya verir, özet satırında rol adı ve Clean. (5) D-9: DL-1'in TryRemoveByIdAsync'i ömre bağlanır (IsDeleted = false, AssignedAt). Kabul: AC-18, AC-19, AC-20 ve tasarım kaydı 02'nin test tablosu (E-5, D-4a, D-4b, D-4d, D-5a, D-5b, D-5c, D-6, D-9a, D-9b, D-9c, N1, T-4, Sürüm, Envanter); ayrıca DL-1'den kalan AC-26 (iv).
NEDEN: Viewer'da şablondan kalan System satırı (paket K-4) ve olay gelmeyen kiracıdaki eski Module + putaway-picking-packing satırı (K-5 (c)) sevkiyat okumasını Viewer'da bırakır; MOD-0178 AC-76 (Q-10a) bu okumanın Viewer'a gitmemesini ister. Paket 2026-11-16'da «onayla» ile onaylandı (S-115 dal onayı; onay satırı modül PR'ıyla main'e gider). DL-1 2026-11-17'de kabul edildi ve kule dalına birleşti (kabul kaydı 01). Tasarım kaydı 01'in kuralları dört silme yolunda geçerlidir; tasarım kaydı 02 onları DL-2 koşucusu için uygular ve üç kör inceleme turundan geçti. Sahip kaydı 10 D-9'u, sahip kaydı 11 D-6 ve D-4/1'i kabul etti. DL-2 dosyaları paketin inceleme bulgusu F-1'in (şablon satırı her kiracıda kalır) kapanışıdır.
NASIL:
- Makine yükü: her dotnet build / test komutundan önce uptime koş; 1 dakikalık yük 12'den büyükse 60 saniye bekle ve yeniden ölç; 12'nin altına inmeden derleme başlatma. Testleri proje proje ve filtreyle koş; çözüm genelinde dotnet test yok.
- Önce taban çizgisi (değişiklik yapmadan): DOĞRULA 1'in filtresi ve DOĞRULA 2'nin tam Auth takımı; geçen / kalan / atlanan sayıları yaz. auth-app takımının tests/known-failures.tsv'de satırı yoktur; tabanda kırmızı varsa adıyla yaz.
- Sahipli Mongo: Mongo testleri DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod ve DITEN_REQUIRE_OWNED_MONGO=1 ile koşar (services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Persistence/DisposableAuthMongoReplicaSet.cs); test atlanmaz, mongod yoksa kırmızı verir. Uygulama portu 27017 yasak. Yeni gerçek Mongo testi veritabanı adı diten_auth_fu31_dl2_itest.
- Sıra (önerilen): (a) BaselineGrantRetraction genelleşmesi + q10a tanımı + saf birim testleri (Plan, IsCandidate, AC-20 birim); (b) Q358 / G7 testleri yalnız gerekiyorsa kurucu çağrısıyla yeşil (Grant alanları isteğe bağlı olduğu için çoğu çağrı değişmez); (c) koşucu: hedef rol, AlwaysRevoke, RowLifetime yolu (D-3, D-4), tamamlama (D-5), kanca (D-7), sürüm; (d) barındırılan servis; (e) D-9 (üç DL-1 dosyası + sahte depo yalnız imza); (f) gerçek Mongo testleri; (g) sabotajlar.
- Tasarım kaydı 02 bağlayıcıdır. Öne çıkanlar:
  - Koşullu güncelleme süzgeci her planlanan satırda (okunan kaynak ne olursa olsun, Manual okunsa da) denenir: Id, TenantId, IsDeleted = false, AssignedAt okunan değer ve kaynak kısmı okunan değerden bağımsız, yalnız tanımdan: Or(SystemCümlesi, ModuleCümlesi). SystemCümlesi = Or(Eq(GrantSource, System), Exists(GrantSource, false)); ModuleCümlesi = Eq(GrantSource, Module) ve SourceModuleCode için tanımın kodundan kurulmuş kaçışlı, iki ucu bağlı (^…$), i seçenekli düzenli ifade.
  - IsCandidate SourceModuleCode'u yalnız ASCII harflerde büyük/küçük harf duyarsız karşılaştırır (ASCII dışı karakterde sıradan eşitlik); rol koşulu koşucunun rol sorgusundadır.
  - Aday seam'i: isteğe bağlı, yalnız test için candidateOverride (Func<Definition, Grant, bool>?, üretimde null); yalnız Plan'a ve kiracı atlama koşuluna IsCandidate yerine geçer; süzgece, K-C ve K-D'ye hiç geçmez. D-4d bunu kullanır.
  - revoked ve K-D onarımları IRoleAuditRecorder.RecordOnceAsync ile; geri çekmeler mevcut InsertOnceAsync yardımcısıyla, yalnız yerel. Koşucunun yeni parametresinin türü IRoleAuditRecorder? (arayüz); somut tür envanteri kırar. RowLifetime tanımında bu parametre boşsa koşu fırlatır.
  - Varlık ve liste okumaları new AuthAuditService(database).ExistsAsync / ListByEventAsync ile (kiracı sınırlı); K-D gövdeyi TryGetProperty ile ayrıştırır, eksik alanlı kaydı sessizce geçer.
  - Nesil üst sınırı 1024 (DL-1'in MaxRevocationGenerations değeri).
  - Gövde alanları D-4/2, D-4/5 ve D-5'te yazılıdır; geri çekme gövdesi before.grantSource / before.sourceModuleCode da taşır.
  - Tamamlama (K-C, K-D) yalnız RowLifetime + Apply'da ve tanımın rolünde sistem rolü olan her kiracıda, kiracının try bloğunda çalışır; K-C plan sonrası bütün canlı outbound satırlarını tarar.
  - Mevcut hook parametresi ve yeri değişmez; yeni, isteğe bağlı, adlandırılmış noktalı ikinci kanca eklenir (plan sonrası / denetim sonrası / silme sonrası).
  - Kanca istisnasını kiracının catch'i yakalar: o kiracının işi durur, kiracı başarısız sayılır; çökme fikstürleri tek kiracılıdır.
  - D-9 testlerinde L1 (ve D-9a'da L2) saklanan belgeden okunur; elle kurulmuş Unspecified DateTime kullanılmaz; D-9a ve E-5'te canlanma en az 1 ms sonradır ve L2 ≠ L1 iddia edilir.
  - Kanca istisnası, sürüm artışı (dış try/catch içindeki iç try/finally) ve K-C okuma süzgeci tasarım kaydı 02'deki gibidir.
- Q358 ve G7 tanımlarına, Q358ShipmentGrantRetraction.cs dosyasına ve onların test beklentilerine dokunulmaz; iki test dosyasında yalnız derleme için gereken kurucu çağrısı değişebilir.
- Geçici sabotaj düzenlemeleri (kalıcı farkta görünmez, her biri geri alınır): EntitlementSyncConsumer.cs ve EntitlementPermissionSyncService.cs (AC-26 (iv) (a), (b)); RoleAuditEvents.cs (yalnız T-4 sabotajı: geri çekme olayını Operations'a geçici ekleme). Bu dosyalar başka bir amaçla değiştirilmez. E-5 sabotajı koşucunun çağrı yerinde yapılır (ör. Revoked'a satırın AssignedAt'ı yerine sabit bir değer geçirilir); PutawayPickingPackingEntitlementGrantProfile.cs'ye dokunulmaz.
- Sabotaj kuralı: her sabotaj üretim kodunu bozar, test sahtesini değil; geçici uygulanır, adı verilen test kırmızı görülür, geri alınır, yeşil görülür. Derleme hatası kırmızı sayılmaz. D-4d'de seam yalnız fikstürü kurar (adayları bozar); sabotaj üretim süzgecinin kaynak kısmını okunan değere bağlar ya da kaldırır.
- AC-16 (süreç): `python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md --ref HEAD --deferred` → çıkış 0; çıktıyı rapora koy. AC-16'nın sabotajı CT'nin kabul adımıdır.
- AC-26 (iv) (DL-1 kabulünde DL-2'ye bırakıldı; paket metni AC-26 (iv)): depo hakkı olmayan B kiracısında koşucu Apply ile koşar → B'de üç depo rolünden hiçbiri oluşmaz (rol sayısı önce / sonra eşit, gerçek Mongo); aynı testte depo hakkı olan A'da (DL-1 eşitlemesiyle) üç rol oluşur. Paketin iki sabotajı (a) tüketicinin `grantedModule is null` dalı katalogdan GrantModuleAsync yapar, (b) RevokeModuleAsync'in depo dalında createMissing: true — geçici üretim kodu sabotajıdır, kalıcı değişiklik değildir (EntitlementSyncConsumer.cs İzinli yollar dışındadır; yalnız sabotaj için geçici düzenlenir ve geri alınır). Test yeni q10a test dosyasındadır ve paketin AC-26 çerçevesini aynı testte sırayla kurar: B için (ii) EntitlementSyncConsumer'ın depo Grant olayı (kesin okuma depoyu listelemez; EntitlementSyncConsumerTests.cs'teki FU31_AC26_ii deseni), (iii) B'de daraltma adımı ve RevokeModuleAsync, sonra (iv) koşucu Apply; B'nin rol sayısı her adımdan önce ve sonra ölçülür. Sabotaj (a) (ii) adımında, (b) (iii) adımında B'de rol yaratır ve test kırmızıya döner. Koşucu rol yaratmaz; (iv)'ün kanıtı Apply öncesi / sonrası rol sayısı iddiasıdır ve ayrı bir sabotajı yoktur (paket AC-26'nın iki sabotajı (a), (b) bu testte (ii) / (iii) adımlarını kırmızıya döndürür).
- Dev DryRun sayımı CT'nin kabul adımıdır; worker ortam değişkeni koymaz, dev servisini başlatmaz. AC-16 ve AC-17'nin sabotajları da CT'nin kabul adımıdır.
- Keşif satırındaki özet, raporun kendi rapor-sha256 satırıdır (DISCOVERY.txt satır 1014), dosyanın sha256'sı değildir.
- D-4'ün süzgeç ve sıra kuralları, D-5 ve geri çekme / onarım yazımı yalnız RowLifetime (q10a) içindir; Q358 ve G7 bugünkü süzgeci (koşucu :140-144), kimlikleri ve gövdeleriyle aynen koşar. Sürüm artışının iç try/finally yapısı tek IncrementAsync yeri yüzünden bütün tanımlarda geçerlidir; Q358 / G7 için tek fark, bir değişiklikten sonra fırlayan kiracıda da sürümün artmasıdır; Q358 / G7 test beklentileri değişmez.
- Result ve barındırılan servisin özet satırı ayrıca yazılan geri çekmeleri (plan + K-C) ve K-D onarımlarını sayar; özet satırı Clean durumunu söyler.
- RowLifetime tanımında recorder parametresi boşsa koşu yalnız Apply kipinde fırlatır; Off ve DryRun recorder'sız da koşar (hiçbir şey yazmaz).
- Commit ve teslim: kendi dalında yerel commit(ler); push ve PR yok; bitince dur ve CT'ye dal adı, HEAD sha'sı ve test sonuçlarını bildir.
YAPMA:
- İzinli yollar dışında dosya; özellikle DI dosyaları, appsettings, RoleAuditRecorder / RbacAuditRecorder / AuthAuditService / RoleAuditEvents, PutawayPickingPackingEntitlementGrantProfile.cs, DL-1'in Mongo test dosyası, yazıcı envanteri test dosyası, InventoryService, Platform, gateway, frontend.
- EntitlementPermissionSyncService.cs'de TryRemoveByIdAsync çağrı yerinin ömür geçirmesi dışında değişiklik.
- Yeni izin anahtarı, uç, rota, dizin, koleksiyon ya da şema; RoleAuditEvents.Operations'a olay; koşucu dosyasında yeni otorite yazma çağrı yeri (ikinci UpdateOneAsync, ikinci InsertOneAsync, ikinci IncrementAsync).
- Q358 / G7 davranışını, kimliklerini ya da test beklentilerini değiştirmek.
- Mevcut testlerin beklenen değerlerini kendi kodunu geçirmek için değiştirmek.
- Push, PR, merge, dal değiştirme, stash, reset, rebase, force.
DOĞRULA: (komutlar worktree kökünde; her dotnet komutundan önce uptime; Mongo testleri NASIL'daki iki değişkenle)
1. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~Authorization|FullyQualifiedName~Roles|FullyQualifiedName~Operational" --logger "trx;LogFileName=fu31-dl2-auth.trx" → 0 failed; NotExecuted 0; sayı = taban + yeni testler.
2. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --logger "trx;LogFileName=fu31-dl2-auth-full.trx" → tam takım; tabandaki kırmızılar dışında yeni kırmızı yok (adıyla karşılaştır).
3. dotnet build services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj -c Release → 0 hata.
4. AC başına kanıt: AC-18 (i)–(iv), AC-19, AC-20, AC-26 (iv) için test adı ve sonucu; tasarım kaydı 02'nin test tablosundaki her vaka için test adı ve sonucu.
Sabotajlar (her biri geçici; kırmızı test adlarını raporla):
5. Paketin AC-18, AC-19, AC-20 ve AC-26 (iv) (a), (b) sabotajları — "boz, kırmızı, geri koy, yeşil".
6. Tasarım kaydı 02'nin test tablosundaki her sabotaj: E-5, D-4a, D-4b, D-4d (i) ve (ii), D-5a, D-5b (iki sabotaj), D-5c, D-6, D-9a, D-9b, N1, T-4, Sürüm, Envanter. D-9c olumlu kontroldür; sabotajı yoktur.
7. git diff --check temiz; git diff --name-only e2c008d09b9556267475e06632a56a4c1da646e4..HEAD yalnız İzinli yolları gösterir (AC-17).
Durma koşulları:
- Worktree HEAD Expected HEAD'den farklı, dal farklı ya da başlangıçta kirli dosya → DUR.
- Tabanda DOĞRULA 1 filtresinde kırmızı veya atlanan test → değişiklik yapmadan DUR ve adıyla raporla.
- İş İzinli yolların dışında değişiklik gerektiriyorsa → DUR ve adıyla raporla (XMC-001).
- Paket, tasarım kaydı 02, sahip kayıtları 10 / 11 ya da kod arasında çözülmeyen çelişki → DUR.
- Kapalı yazıcı envanteri testi kırmızıya dönerse → envanter dosyasını değiştirmeden DUR ve raporla.
- Q358 ya da G7 testlerinde bir beklenti değişmesi gerekirse → DUR.
- Bir sabotaj adı verilen testi kırmızı yapmıyorsa ya da geri alma sonrası yeşile dönmüyorsa → DUR ve raporla.
- Değişiklik sonrası mevcut bir test kırılırsa → testi düzeltmeden DUR ve adıyla raporla.
- Mongo testleri atlanıyorsa ya da sahipli mongod başlamıyorsa → DUR.
- 1 dakikalık yük 15 dakika boyunca 12'nin altına inmiyorsa → DUR ve uptime çıktılarıyla raporla.
- pack_approval.py check --deferred (AC-16) çıkış 0 vermezse → DUR ve çıktıyı raporla.
- DOĞRULA 2'de tam takım tabanında olmayan bir kırmızı çıkarsa → düzeltmeden DUR ve adıyla raporla.
- Commit dışında push, PR, merge gerekirse → DUR.
Rapor formatı: SOP §22 yapılandırılmış rapor (Agent Verdict · Branch / HEAD · Worktree status · Changed files · Contract flow · Failure paths · Tests (taban ve son sayılar) · Persistence evidence (gerçek Mongo koştu, atlanmadı) · Security/RBAC/Tenant evidence · Sabotaj başına kırmızı test adı · AC başına durum · Tasarım kaydı 02 vakaları · pack_approval check --deferred çıktısı · kapalı yazıcı envanteri sonucu).
