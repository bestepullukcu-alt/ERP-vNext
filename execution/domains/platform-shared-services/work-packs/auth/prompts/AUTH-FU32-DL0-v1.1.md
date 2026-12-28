@[.antigravity/agents/backend-architect.md]
WP: AUTH-FU32-DL0 · Prompt PSS-AUTH-FU32-DL0-P v1.1
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/pss/mod-0018-fu32-role-grants-dl0 · Expected HEAD: fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895 · Worktree: /private/tmp/claude-501/-Users-alitufanoglu-ERP-vNext/4ae208ce-bd3d-4be2-8a41-adbda964c44c/scratchpad/wt/auth-fu32-dl0
Risk: HIGH · §9.1 sinyalleri: yetki, kiracı
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md
İzinli yollar: services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, tests/architecture/**, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/ProductIdentityLifecycleEntitlementGrantProfile.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/**, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q358ShipmentGrantRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleProvisioningService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/FullCatalogPermissionGrantService.cs, services/Diten.AuthService/src/Diten.AuthService.Api/appsettings*, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingEntitlementGrantProfileTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs, services/Diten.Platform/**, services/Diten.CrmService/**, services/Diten.InventoryService/**, services/Diten.MdmService/**, gateway/**, frontend/**
Kapsanan dilim: DL-0

Önce oku (sırayla):
1. execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md — DL-0 bölümleri: Module Summary DL-0 satırı, Ownership and Boundaries, Owned Objects DL-0 satırı, Repo Scope "DL-0 — Auth", Protected Paths, Dependencies ship-to satırı, Runtime Constraints "Görüntüleyici dışlaması" ve "Canlı yayın kapısı" ve "FU31 dokunuş sınırı", Validation Rules Görüntüleyici satırı, Authorization Convention, Acceptance Criteria AC-12, AC-13, AC-30, AC-31, Test Expectations DL-0 satırı, Teslim dilimleri ("DL-0 yolu"), Açık kararlar K-7 ve K-15
2. docs/records/decisions/2026-12/mod-0018-fu32-decisions-17.md — sahip onayı (karar 19) ve kabul koşulları; DL-0'a değenler 3, 6 ve 9
3. docs/records/decisions/2026-12/mod-0018-fu32-decisions-10.md — K-7 (a): anahtar Viewer'a gitmez, iki Viewer dışlama listesine girer
4. docs/records/decisions/2026-12/mod-0018-fu32-decisions-11.md — karar 13: Viewer dışlaması ilk dilimdir
5. docs/records/decisions/2026-12/mod-0018-fu32-decisions-15.md — karar 17: canlı yayın kapısı
6. docs/records/decisions/2026-12/mod-0018-fu32-decisions-16.md — karar 18: FU31 testlerinde yalnız bu değişikliğin gerektirdiği beklenen değerler güncellenir
7. execution/approvals/approvals.tsv — satır 156, paket onayı (sha256 43130db8…, HIGH, main'de)
8. AGENTS.md
9. .antigravity/rules/multi-tenancy.md
10. .antigravity/rules/security-jwt.md
11. .antigravity/rules/permission-key-standard.md
12. .antigravity/rules/git-safety.md
13. .antigravity/rules/cross-module-change-consent.md
14. services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs — AdminModules (:66), EntitlementOnlyViewerPermissions (:120-172), ViewerAutoGrantExcludedPermissions ve özet yorumu (:174-184), SelectFor (:191-233)
15. services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs — GrantModuleWithKeysAsync (:184), SyncTenantModulesWithKeysAsync (:556), SelectForRole Viewer dalı (:663-672); salt okunur
16. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs — kesin liste iddiası (:338 çevresi), FU31 AC-1 testleri (:353-389)
17. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs — AC24 testi (:3011-3022, kesin dizi iddiası :3020), GrantModuleWithKeysAsync ve SyncTenantModulesWithKeysAsync kullanan testler (ör. :2990-3008)
18. services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs — CRM anahtarları (:66-91); salt okunur, yalnız test fikstürü için

Sözleşme yüzeyleri:
- API: N/A — DL-0 yeni uç, rota, komut ya da olay getirmez; yalnız iki sabit listeye bir anahtar ekler (paket Repo Scope "DL-0 — Auth")
- İzin: «Görüntüleyici listelerine yalnız DL-0'ın tek anahtarı girer (K-7 (a)).» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md:722)
- Test: «(iii) `EntitlementOnlyViewerPermissions` 44 öğedir ve iki anahtarı içerir» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md:886)
- Sabotaj: «Sabotaj (üretim kodunda, ikisi ayrı ayrı): anahtar `EntitlementOnlyViewerPermissions`'tan çıkarılınca (i) kırmızıya döner» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md:886)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/mod-0018-fu32-dl0/DISCOVERY.txt@268c23a22 · sha256 c207fb8beab6da312b15c3883f81f71b094003048535ce97b0b514f12d28bbdf
Keşif kararı 1: parent — kayıt satırı MOD-0018-FU32 bu işin kendi kimliğidir; bu iş paketin DL-0 dilimidir, yeni modül açılmaz
Keşif kararı 2: yeni — MOD-0177-FU01 (Recall customer identity from CRM) SupplyChain'in geri çağırma modülüdür; FU32 yalnız DL-4'te onun rol hibelerini yazar, DL-0 ona dokunmaz, mükerrer iş yok
Keşif kararı 3: parent — paket MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants bu işin yetki paketidir (rev 4.2, sha256 43130db8…, main'de onaylı); öteki ref'lerdeki kopyalar aynı paketin dallardaki sürümleridir, ayrı iş değildir
Keşif kararı 4: yeni — MOD-0177-FU01 paketi SupplyChain alanının paketidir; DL-0 onun dosyalarına ve davranışına dokunmaz, çakışma yok
Keşif kararı 5: yeni — 'crm' gateway kaynağı CRM servisinin (5061) var olan rotasıdır; DL-0 rota ya da uç eklemez, gateway'e dokunmaz, çakışma yok
Keşif kararı 6: yeni — 'recall' gateway kaynağı Envanter servisinin (5067) var olan rotasıdır; DL-0 rota ya da uç eklemez, gateway'e dokunmaz, çakışma yok
Keşif kararı 7: yeni — 'roles' gateway kaynağı Auth servisinin (5056) var olan rol uçlarıdır; DL-0 yeni uç açmaz, rol uçlarını değiştirmez, gateway'e dokunmaz
Keşif kararı 8: yeni — 'warehouse' gateway kaynağı Envanter servisinin (5067) var olan rotasıdır; DL-0 rota ya da uç eklemez, gateway'e dokunmaz, çakışma yok

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.AuthService (Domain) · test projesi services/Diten.AuthService/tests/Diten.AuthService.Application.Tests
- Aggregate / alanlar: entity değişmez; yalnız statik iki küme (EntitlementOnlyViewerPermissions, ViewerAutoGrantExcludedPermissions) ve özet yorumu
- Komut / sorgu listesi: yeni komut, sorgu ve uç yok
- Neden kodları: yeni kod yok
- Doğrulayıcı kuralları: yok
- İzin anahtarları: yeni anahtar yok; var olan crm.account-ship-to.read (CRM manifesti, Platform'da) iki Viewer dışlama listesine girer
- Response<T> ve CustomBaseController: değişmez (uç yok)
- Alt ajan yönlendirmesi: kullanıcıya görünen metin yok; l10n gerekmez

NE: MOD-0018-FU32 DL-0 — paketin Teslim dilimleri tablosundaki DL-0 satırı (Görüntüleyici dışlaması, K-7 (a)). (1) DefaultRolePermissionTemplate.cs'te crm.account-ship-to.read iki listeye girer: EntitlementOnlyViewerPermissions (43 → 44) ve ViewerAutoGrantExcludedPermissions (1 → 2: warehouse.outbound-shipments.read, crm.account-ship-to.read); her birinin yanına kaynak yorumu (MOD-0018-FU32 DL-0, K-7 (a): sevk adresi kişisel veridir). ViewerAutoGrantExcludedPermissions özet yorumundaki "Keep this list EXACT: one key" (:176) iki anahtara göre düzeltilir. SelectFor, AdminModules ve öteki listeler değişmez. (2) DefaultRolePermissionTemplateTests.cs: kesin liste iddiasına (:338 çevresindeki sıralı liste) anahtar eklenir, :368 sayısı 43 → 44, :375 tek anahtarlı dizi → iki anahtar; AC-30 (i) ve (iii) için yeni testler. (3) EntitlementPermissionSyncServiceTests.cs: :3020 kesin dizi iddiası iki anahtara; AC-30 (ii) için yeni test (CRM hak eşitlemesinde Viewer anahtarı almaz, Admin alır, Viewer öteki crm.*.read anahtarlarını alır; GrantModuleWithKeysAsync ve SyncTenantModulesWithKeysAsync iki yolu da). Kabul: AC-30, AC-31, AC-12, AC-13; gerekli kanıt E3.
NEDEN: crm.account-ship-to.read (#476 ile main'de, CrmManifestProvider.cs:70) müşterinin sevk adını ve adresini, yani kişisel veriyi okur. Bugünkü Auth kodunda bu anahtar Viewer'a iki yoldan gider: yeni kiracı şablonu (SelectFor Viewer dalı, read eylemi) ve CRM hak eşitlemesi (SelectForRole Viewer dalı). MVP-1 sahibi "Viewer almıyor" dedi, MOD-0018 sahibi "Viewer almaz, çünkü adres kişisel veridir" dedi (kayıt 10, K-7 (a)); Viewer dışlaması ilk dilimdir (kayıt 11 karar 13). DL-0 Viewer'ın yetkisini daraltır, genişletmez. Sahip rev 4.2'yi 2026-12-03'te onayladı (kayıt 17 karar 19; approvals.tsv:156, 43130db8, HIGH; PR #493, main fa6b5d517). Canlı yayın kapısı (kayıt 15 karar 17): DL-0'lı Auth canlıya çıkana kadar main'den Platform canlı yayını yapılmaz; bu yüzden DL-0 öteki dilimleri beklemeden, main'den açılan kendi dalında ve kendi PR'ıyla gider.
NASIL:
- Çalıştıran oturum: Claude Opus 5.5 · effort medium (CT seçimi: üç dosya, FU31 Q-10a deseniyle aynı yöntem; HIGH riskin güvencesi CT'nin kabulde sabotajları bağımsız yeniden uygulamasıdır). Kendi effort'unu yükseltme ya da modeli değiştirme gerekmez; gerekirse dur ve sor.
- Makine yükü: her dotnet build / test komutundan önce uptime koş; 1 dakikalık yük 12'den büyükse 60 saniye bekle ve yeniden ölç; 12'nin altına inmeden derleme başlatma. Testleri proje proje ve filtreyle koş; çözüm genelinde dotnet test yok.
- Yollar: bütün komutlar worktree kökünden ve depo köküne göre göreli yollarla koşulur; rapora mutlak yol yazma (derleme çıktısındaki yolları rapora koymadan önce worktree köküne göre göreliye çevir).
- Önce taban çizgisi (değişiklik yapmadan): DOĞRULA 1, 2 ve 3; geçen / kalan / atlanan sayıları yaz. Bilinen kararsız test: ServiceIdentityTokens altındaki boru / FIFO testleri (ServiceClientOperationalProvisioning*, ServiceClientSecretOutputSinkUnixTests) bazen SECRET_OUTPUT_UNSUPPORTED_PLATFORM ile kırmızı olur; tabanda ya da sonda görülürse adıyla yaz, düzeltme.
- Sahipli Mongo: DOĞRULA 2 ve tam takım (DOĞRULA 3) Mongo testleri içerir; DITEN_TEST_MONGOD="$(command -v mongod)" ve DITEN_REQUIRE_OWNED_MONGO=1 ile koşar; test atlanmaz, mongod yoksa kırmızı verir. Uygulama portu 27017 yasak. Yeni veritabanı adı açılmaz.
- Sıra (önerilen): (a) iki liste satırı, kaynak yorumları ve :176 özet yorumu; (b) FU31 testlerindeki dört beklenen değer (:338 çevresi, :368, :375, EntitlementPermissionSyncServiceTests :3020) — kayıt 16 karar 18 dayanağıyla, yalnız bu değişikliğin gerektirdiği değerler; (c) AC-30 (i) ve (iii) testleri DefaultRolePermissionTemplateTests.cs'e; (d) AC-30 (ii) testi EntitlementPermissionSyncServiceTests.cs'e; (e) iki sabotaj; (f) tam takım ve Release derlemesi.
- AC-30 (i) fikstürü: crm.account-ship-to.read (Module "crm", Scope Tenant, eylem read) ve en az bir öteki crm.*.read anahtarı içeren katalog. SelectFor(Viewer, katalog) ship-to'yu içermez ama öteki crm.*.read anahtarını içerir; SelectFor(Admin, katalog) ship-to'yu bugünkü gibi içermez (AdminModules :66 "crm" içermez — davranış değişmez, test bunu sabitler). Anahtar adlarını CrmManifestProvider.cs'ten oku; Platform projesine başvuru ekleme, anahtarları testte düz metin yaz.
- AC-30 (ii) testinin yeri: EntitlementPermissionSyncServiceTests.cs'teki iki sınıftan biri (AC24'ün yanı, PutawayPickingPackingEntitlementSyncTests, doğaldır); DOĞRULA 1'in süzgeci ikisini de koşar. Raporda testin tam adını (sınıf dahil) yaz.
- AC-30 (ii) fikstürü: dosyadaki var olan dünya / sahte depo yardımcılarıyla (ör. WarehouseWorld.Generic ya da dosyanın kendi deseni) "crm" modülü, ship-to ve en az bir öteki crm.*.read ile crm.*.create anahtarı; kesin liste yolunda GrantModuleWithKeysAsync ve SyncTenantModulesWithKeysAsync (Theory ya da iki Fact). Beklenen: Viewer'da ship-to satırı yok, öteki crm.*.read var; Admin'de ship-to satırı GrantSource Module, SourceModuleCode crm. Yeni yardımcı gerekiyorsa yalnız bu test dosyasında yazılır.
- Kesin dizi iddiaları: iki anahtarlı kümeyi karşılaştırırken sırayı sabitle (OrderBy(k => k, StringComparer.Ordinal)); HashSet sırasına güvenme.
- Geçici sabotaj düzenlemeleri (yalnız izinli üretim dosyasında, her biri geri alınır, kalıcı farkta görünmez): S1 — crm.account-ship-to.read EntitlementOnlyViewerPermissions'tan çıkarılır → AC-30 (i) testi kırmızı; S2 — crm.account-ship-to.read ViewerAutoGrantExcludedPermissions'tan çıkarılır (EntitlementOnlyViewerPermissions'ta kalır) → AC-30 (ii) testi kırmızı. İkisi ayrı ayrı uygulanır. Her sabotaj DOĞRULA 1'in komutu ve süzgeciyle aynen koşulur (başka süzgeç kullanılmaz); ret çıktısındaki kırmızı test adlarını yaz, geri koy, aynı komut yeşil.
- Sabotaj kuralı: her sabotaj üretim kodunu bozar, test sahtesini değil; geçici uygulanır, adı verilen test kırmızı görülür, geri alınır, yeşil görülür. Derleme hatası kırmızı sayılmaz. Geri koyduktan sonra dosyanın sha256'sı sabotaj öncesiyle aynı olmalı.
- Var olan Viewer satırları: DL-0 hiçbir satırı silmez ya da IsDeleted yapmaz (K-15). Silme ya da geri alma kodu yazma.
- AC-13 / AC-31 (süreç): git diff --name-only fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895..HEAD tam olarak İzinli yollardaki üç dosyayı gösterir (eksik ya da fazla yok); git diff -U0 fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895..HEAD -- services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs yalnız iki liste satırını, kaynak yorumlarını ve :176 özet yorumunu gösterir. İki çıktıyı rapora koy.
- Paket onayı (AC-12): python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md --ref HEAD → çıkış 0 ve «onaylı — HIGH»; çıktıyı rapora koy (komut iki dakikadan uzun sürebilir).
- Stage kuralı (GIT-002): yalnız açık dosya yoluyla git add (üç izinli dosya); git add -A ve git add . yok.
- Commit ve teslim: kendi dalında yerel commit(ler); push ve PR yok; bitince dur ve CT'ye dal adı, HEAD sha'sı ve test sonuçlarını bildir. Şunlar CT'nin kabul işidir, senin değil: AC-12'nin boşlukla değiştirilmiş paket kopyası sabotajı ve paket sha256'sının kabul kaydına yazılması; AC-13 ve AC-31'in süreç sabotajları (listede olmayan bir dosya, ayrıca EntitlementPermissionSyncService.cs'e bir satır eklenmiş sarkık dalda ad listesi farkı); DL-0'ın main'e giriş commit'i; MVP-1 sahibine canlı kapı bildirimi; K-15 ortam sayımı. Sen yalnız pack_approval check çıktısını (paket sha256'sı içinde) rapora koyarsın.
YAPMA:
- İzinli yollar dışında kalıcı değişiklik; özellikle EntitlementPermissionSyncService.cs, iki hak profili dosyası, FU31 profil testleri, koşucu ve Seed dosyaları, DependencyInjection dosyaları, appsettings, Platform, CRM, Envanter, MDM, gateway, frontend, docs, execution.
- DefaultRolePermissionTemplate.cs'te iki liste satırı, kaynak yorumları ve :176 özet yorumu dışında değişiklik: SelectFor, AdminModules, TenantSelfServicePermissions, DefaultSignerPermissions, ExplicitGrantOnlyPermissions ve öteki listeler değişmez; SelectFor gövdesine ViewerAutoGrantExcludedPermissions adı girmez.
- crm.account-ship-to.read dışında bir anahtarı iki Viewer listesine eklemek ya da çıkarmak; joker, önek eşleşmesi ya da yapılandırmadan okunan liste.
- Yeni izin anahtarı, uç, rota, komut, şema, koleksiyon, dizin, denetim olayı ya da rol.
- Var olan Viewer satırlarını silen ya da geri alan kod (K-15).
- FU31 testlerinde bu değişikliğin gerektirdiği dört beklenen değer dışında bir değişiklik; FU31 testlerini kendi kodunu geçirmek için gevşetmek.
- Push, PR, merge, dal değiştirme, stash, reset, rebase, force.
DOĞRULA: (komutlar worktree kökünde; her dotnet komutundan önce uptime; DOĞRULA 2 ve 3 NASIL'daki iki Mongo değişkeniyle)
1. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~DefaultRolePermissionTemplateTests|FullyQualifiedName~EntitlementPermissionSyncServiceTests|FullyQualifiedName~PutawayPickingPackingEntitlementSyncTests" --logger "trx;LogFileName=fu32-dl0-roles.trx" → 0 failed; NotExecuted 0; sayı = taban + yeni testler. Süzgeç EntitlementPermissionSyncServiceTests.cs içindeki iki sınıfı da (EntitlementPermissionSyncServiceTests :13 ve PutawayPickingPackingEntitlementSyncTests :2612; AC24 ve :3020 ikincisindedir) ve DefaultRolePermissionTemplateTests'i koşar.
2. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~PutawayPickingPacking|FullyQualifiedName~EntitlementSyncConsumerTests|FullyQualifiedName~ProductIdentity" --logger "trx;LogFileName=fu32-dl0-fu31-regression.trx" → 0 failed; NotExecuted 0 (FU31 ve ürün profili gerilemesi; Mongo testleri içerir, NASIL'daki iki sahipli Mongo değişkeniyle koşulur; bu dosyalar düzenlenmez).
3. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --logger "trx;LogFileName=fu32-dl0-app-full.trx" → tam takım; tabandaki kırmızılar dışında yeni kırmızı yok (adıyla karşılaştır); atlanan 0.
4. dotnet build services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj -c Release → 0 hata.
5. AC başına kanıt: AC-30 (i), (ii), (iii) için test adı ve sonucu; AC-31 ve AC-13 için iki diff çıktısı; AC-12 için pack_approval çıktısı.
Sabotajlar (her biri geçici; kırmızı test adlarını raporla):
6. S1 ve S2 (NASIL) — "boz, kırmızı, geri koy, yeşil", ayrı ayrı.
7. git diff --check fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895..HEAD temiz; AC-31 diff tam olarak üç dosya.
Durma koşulları:
- Worktree HEAD Expected HEAD'den farklı, dal farklı ya da başlangıçta kirli dosya → DUR.
- Tabanda DOĞRULA 1 ya da 2'de kırmızı ya da atlanan test → değişiklik yapmadan DUR ve adıyla raporla.
- İş İzinli yolların dışında kalıcı değişiklik gerektiriyorsa (eşitleme servisi, hak profilleri, FU31 profil testleri, Platform, CRM) → DUR ve adıyla raporla (XMC-001).
- Paket, sahip kayıtları ya da kod arasında çözülmeyen çelişki → DUR.
- FU31 testlerinde dört beklenen değer dışında bir iddianın değişmesi gerekirse → DUR.
- Bir sabotaj adı verilen testi kırmızı yapmıyorsa ya da geri alma sonrası yeşile dönmüyorsa → DUR ve raporla.
- Değişiklik sonrası mevcut bir test kırılırsa (bilinen boru / FIFO ailesi dışında) → testi düzeltmeden DUR ve adıyla raporla.
- Mongo testleri atlanıyorsa ya da sahipli mongod başlamıyorsa → DUR.
- 1 dakikalık yük 15 dakika boyunca 12'nin altına inmiyorsa → DUR ve uptime çıktılarıyla raporla.
- pack_approval.py check çıkış 0 vermezse → DUR ve çıktıyı raporla.
- Release derlemesi (DOĞRULA 4) hata verirse → DUR ve hatayı raporla.
- Commit dışında push, PR, merge gerekirse → DUR.
Rapor formatı: SOP §22 yapılandırılmış rapor (Agent Verdict · Branch / HEAD · Worktree status · Changed files · Contract flow · Failure paths · Tests (taban ve son sayılar) · Persistence evidence (tam takımda gerçek Mongo koştu, atlanmadı) · Security/RBAC/Tenant evidence (Viewer ship-to almıyor, Admin yolu değişmedi, silme yok) · Sabotaj başına kırmızı test adı · AC başına durum · pack_approval check çıktısı · AC-13 / AC-31 diff çıktıları); bütün yollar göreli.
