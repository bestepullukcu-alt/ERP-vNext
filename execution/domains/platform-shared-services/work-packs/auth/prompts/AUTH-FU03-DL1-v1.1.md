@[.antigravity/agents/backend-architect.md]
WP: AUTH-FU03-DL1 · Prompt PSS-AUTH-FU03-DL1-P v1.1
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/pss/mod-0033-fu03-service-identity-reference-read-audience-dl1 · Expected HEAD: 6fa866346a3b780fc38a29a20f7e365c91dec8c2 · Worktree: /private/tmp/claude-501/-Users-alitufanoglu-ERP-vNext/4ae208ce-bd3d-4be2-8a41-adbda964c44c/scratchpad/wt/auth-fu03-dl1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md
İzinli yollar: services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenIssueTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenMongoTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceClientOperationalProvisioningRunnerTests.cs, services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs, services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryReconcilerTests.cs, services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceIdentityTokenAuditMongoTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, tests/architecture/**, services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Validators/IssueServiceIdentityTokenValidator.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryValidator.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryReconciler.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Operational/ServiceClientOperationalProvisioningService.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/ServiceClientTenantGrantRepository.cs (geçici sabotaj istisnası: NASIL), services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudit.cs, services/Diten.AuthService/src/Diten.AuthService.Api/appsettings*, services/Diten.AuthService/tools/**, scripts/dev/setup-service-trust.sh, services/Diten.MdmService/**, services/Diten.Platform/**, services/Diten.ManufacturingService/**, services/Diten.SupplyChainService/**, services/Diten.ProcurementService/**, gateway/**, frontend/**
Kapsanan dilim: DL-1

Önce oku (sırayla):
1. execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md — DL-1 bölümleri: Repo Scope "DL-1 — Auth pair policy (core)", Protected Paths, Runtime Constraints "DL-1 policy" ve "Security", Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria AC-1…AC-12, Test Expectations, Audited Events, Teslim dilimleri
2. docs/records/decisions/2026-11/mod-0033-fu03-decisions-02.md — sahip kararları: D-1 hedef kitle adı, D-2 MOD-0033 onaylayanı, D-3 istemci kodları ve servis adları, D-9 hedef tarih
3. docs/records/decisions/2026-11/mod-0033-fu03-decisions-01.md — seçenek A (yeni, hedefini adlandıran ortak hedef kitle; istemciler Manufacturing, SupplyChain, GOAL)
4. docs/records/decisions/2026-12/mod-0033-fu04-decisions-02.md — K-4: ortak politika dosyasına önce FU03 DL-1 girer (FU04 bu dilimden sonra açılır)
5. execution/approvals/approvals.tsv — satır 146, paket onayı (sha256 ad07e820…, HIGH, main'de)
6. AGENTS.md
7. .antigravity/rules/multi-tenancy.md
8. .antigravity/rules/security-jwt.md
9. .antigravity/rules/git-safety.md
10. .antigravity/rules/cross-module-change-consent.md
11. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs — bugünkü kapalı liste (üç hedef kitle, yalnız Diten.MDM çiftleri)
12. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs — çift ve kimlik hedef kitlesi denetimi (:77-82), kiracı izni (:84-89), denetim satırları (:128, :146-148, :156)
13. services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs — derinlemesine savunma (:24-28)
14. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryValidator.cs — beyan denetimi (:41-44)
15. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Operational/ServiceClientOperationalProvisioningService.cs — işletim sözleşmesi (:184, :235-236)
16. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/Validators/IssueServiceIdentityTokenValidator.cs — istek doğrulayıcısı (:13-14)
17. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs — doğrulayıcı teorileri ve güvenlik sözleşmesi deseni
18. tests/architecture/audit-ledger/Diten.AuthService.md — İ5 istisnası (:26)

Sözleşme yüzeyleri:
- API: «Token contract, unchanged from FU02: `POST /api/internal/v1/auth/service-tokens/issue`; headers `X-Service-Client-Id`,» (execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md:228)
- İzin: «tenant. No new permission key; `Modules.*` / `Platform.*` formats do not apply.» (execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md:309)
- Test: «AC-1 (zorunlu) — Pair table: the policy returns true for exactly the three existing `Diten.MDM` pairs» (execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md:326)
- Sabotaj: «Sabotage: policy back to "MDM only" or to "any service × any allowed audience" turns the matrix test red.» (execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md:326)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/mod-0033-fu03-dl1/DISCOVERY.txt@c016b3b84 · sha256 8e8f70a21e6840546ae6de2559549f0db2ab8e4c7cc9c21aeea7465e067d668f
Keşif kararı 1: parent — kayıt satırı MOD-0033-FU03 bu işin kendi kimliğidir; bu iş paketin DL-1 dilimidir, yeni modül açılmaz
Keşif kararı 2: parent — paket MOD-0033-FU03-service-identity-reference-read-audience bu işin yetki paketidir (sha256 ad07e820…, main'de onaylı); öteki ref'lerdeki kopyalar aynı paketin dallardaki sürümleridir, ayrı iş değildir

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.AuthService (Application) · test projeleri services/Diten.AuthService/tests/Diten.AuthService.Application.Tests ve services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests
- Aggregate / alanlar: entity değişmez; yalnız statik politika sınıfı (hedef kitle sabiti, servis adı sabitleri, kapalı çift tablosu)
- Komut / sorgu listesi: yeni komut, sorgu ve uç yok; IssueServiceIdentityTokenCommand değişmez, yalnız yeni çiftleri tanır
- Neden kodları: yeni kod yok; mevcut 400 / 401 / 403 / 409 / 503 cevapları aynen
- Doğrulayıcı kuralları: IsAllowedAudience kapalı listesine TRUSTED_MDM_REFERENCE_CONSUMER eklenir; IsAllowedPair kapalı, sıralı (ordinal), birebir tablo olur
- İzin anahtarları: yeni anahtar yok
- Response<T> ve CustomBaseController: değişmez (uç yok)
- Alt ajan yönlendirmesi: kullanıcıya görünen metin yok; l10n gerekmez

NE: MOD-0033-FU03 DL-1 — paketin Teslim dilimleri tablosundaki DL-1 satırı: ServiceIdentityTokenAudiencePolicy.cs tek üretim dosyasıdır. (1) Kapalı hedef kitle listesine TRUSTED_MDM_REFERENCE_CONSUMER eklenir (dört hedef kitle). (2) IsAllowedPair kapalı, sıralı, birebir bir çift tablosu olur: mevcut üç Diten.MDM çifti aynen; artı TRUSTED_MDM_REFERENCE_CONSUMER × Diten.Manufacturing, Diten.SupplyChain, Diten.GOAL. Diten.MDM yeni hedef kitleyi alamaz; yeni üç servis mevcut üç hedef kitleden hiçbirini alamaz. Joker, önek eşleşmesi, harf katlama ya da yapılandırmadan genişleme yok. (3) TryResolveIdentityAudience değişmez: boş değer TRUSTED_AUDIT_SOURCE_INGEST'e çözülür (AC-5, AC-11). (4) Yeni test dosyası ServiceIdentityTokenAudiencePolicyTests.cs (AC-1 matrisi) ve paketin Test Expectations tablosundaki sekiz mevcut test dosyasına yeni istemci vakaları. Kabul: AC-1…AC-12.
NEDEN: MDM'nin referans verisini okuyacak servisler (Manufacturing, SupplyChain, GOAL) bugün kullanıcının jetonunu iletir; MOD-0290-FU08 (MDM, main'de onaylı) bunun yerine Auth'un verdiği, hedefini adlandıran servis jetonunu kabul edecek. FU08'in D-1'i bu çift politikasıdır. Sahip paketi 2026-11-30'da onayladı (approvals.tsv:146, ad07e820, HIGH; D-1, D-2, D-3, D-9 kayıt 02'de kapandı) ve 2026-12-03'te kod başlangıcına «Evet, başlasın» dedi (CT · Destek'in aktardığı söz). FU08'in onayı main'de olduğundan D-1 ve D-3'teki "MDM sahibinin onayı" koşulu karşılandı. FU04 kayıt 02 K-4 gereği bu ortak politika dosyasına ilk bu dilim girer.
NASIL:
- Makine yükü: her dotnet build / test komutundan önce uptime koş; 1 dakikalık yük 12'den büyükse 60 saniye bekle ve yeniden ölç; 12'nin altına inmeden derleme başlatma. Testleri proje proje ve filtreyle koş; çözüm genelinde dotnet test yok.
- Önce taban çizgisi (değişiklik yapmadan): DOĞRULA 1 ve 2'nin filtreleri ve DOĞRULA 3'ün tam iki takımı; geçen / kalan / atlanan sayıları yaz. Bilinen kararsız test: ServiceIdentityTokens altındaki boru / FIFO testleri bazen SECRET_OUTPUT_UNSUPPORTED_PLATFORM ile kırmızı olur (FU31 DL-1 kabulünde kayıtlı); tabanda görülürse adıyla yaz, düzeltme.
- Sahipli Mongo: Mongo testleri DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod ve DITEN_REQUIRE_OWNED_MONGO=1 ile koşar; test atlanmaz, mongod yoksa kırmızı verir. Uygulama portu 27017 yasak. Mevcut Mongo test dosyalarının kendi veritabanı adları kullanılır; yeni veritabanı adı açılmaz.
- Sıra (önerilen): (a) politika dosyası + yeni matris testi (AC-1); (b) doğrulayıcı teorilerine yeni hedef kitle satırları (AC-6); (c) veren ve işleyici testleri (AC-2, AC-4, AC-5, AC-7, AC-10, AC-11); (d) kayıt doğrulayıcı / uzlaştırıcı ve işletim testleri (AC-8, AC-9); (e) gerçek Mongo testleri (AC-3, AC-11 denetim satırı); (f) sabotajlar; (g) tam takımlar ve Release derlemesi.
- Sabitler: servis adları ve hedef kitle politika sınıfında public const olarak durur (Diten.Manufacturing, Diten.SupplyChain, Diten.GOAL, TRUSTED_MDM_REFERENCE_CONSUMER); karşılaştırmalar StringComparison.Ordinal. İstemci kodları (svc-manufacturing, svc-supplychain, svc-goal) yalnız testlerde kullanılır; sub değeri ServiceClientIdentityIds.FromClientCode(clientCode) ile hesaplanır.
- Çağıranlar (doğrulayıcı, işleyici, veren, kayıt doğrulayıcı ve uzlaştırıcı, işletim servisi) kalıcı olarak değişmez; davranışları politikadan gelir. Bir test bunlardan birinin değişmesini gerektiriyorsa dilim durur (paket Repo Scope).
- Geçici sabotaj düzenlemeleri (kalıcı farkta görünmez, her biri geri alınır): IssueServiceIdentityTokenValidator.cs :14 (AC-6), IssueServiceIdentityTokenHandler.cs :77-82 (AC-4), :146-148 (AC-7), :156 ve :128 (AC-11), ServiceIdentityTokenIssuer.cs :24-28 (AC-10), ServiceClientRegistryValidator.cs :43-44 (AC-8), ServiceClientOperationalProvisioningService.cs :235-236 (AC-9), ServiceClientTenantGrantRepository.cs grant okumasının kiracı yüklemi (:19, AC-3). Bu dosyalar başka bir amaçla değiştirilmez. AC-1, AC-2 ve AC-5'in sabotajları izinli politika dosyasındadır ve onlar da geri alınır.
- AC-9 testi ServiceClientOperationalProvisioningRunnerTests.cs içinde gerçek ServiceClientOperationalProvisioningService'i sahte depolarla kurar (kurucusu yalnız arayüz alır; istek doğrulaması depo erişiminden önce çalışır). Dosyadaki RunnerHarness servisi taklit eder; AC-9 testi harness'e yazılmaz, yoksa :235-236 sabotajı yeşil kalır.
- AC-6 sabotajında yalnız `.Must(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience)` çağrısı kaldırılır; ifadenin `;`'ü :13'te kalır (derleme hatası kırmızı sayılmaz).
- Sabotaj kuralı: her sabotaj üretim kodunu bozar, test sahtesini değil; geçici uygulanır, adı verilen test kırmızı görülür, geri alınır, yeşil görülür. Derleme hatası kırmızı sayılmaz.
- Gizli bilgi: ham sır ve jeton hiçbir günlüğe, denetim satırına, hata metnine, test çıktısına ya da rapora yazılmaz. Testlerdeki sabit sırlar yalnız test sahtesidir.
- AC-12 (süreç): git diff --name-only 6fa866346a3b780fc38a29a20f7e365c91dec8c2..HEAD yalnız İzinli yolları gösterir; çıktıyı rapora koy. Taban Expected HEAD'dir; Expected HEAD'in main'e göre taşıdığı iki CT dosyası (keşif raporu, kuyruk) DL-1 farkı değildir ve CT'nin işidir.
- Tam takım kapsamı: AC-11'in "full AuthService suites" ifadesi bu işte DOĞRULA 2 ve 3'teki iki takımdır (Application.Tests, ServiceClientRegistry.Tests). AccountKindAcceptanceHost.Tests koşulmaz: politika sınıfına doğrudan başvurmaz, servis jetonu yolunu sınamaz ve CI'da macOS işinde koşar; raporda bunu yaz.
- Paket onayı: python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md --ref HEAD → çıkış 0; çıktıyı rapora koy.
- Commit ve teslim: kendi dalında yerel commit(ler); push ve PR yok; bitince dur ve CT'ye dal adı, HEAD sha'sı ve test sonuçlarını bildir.
YAPMA:
- İzinli yollar dışında kalıcı değişiklik; özellikle çağıranlar, appsettings, tools, dev güven betiği, MDM, Platform, istemci servisleri, gateway, frontend, docs, execution.
- Yeni hedef kitle (TRUSTED_MDM_REFERENCE_CONSUMER dışında), yeni servis adı (üçü dışında), Diten.Procurement çifti (D-5 açık), joker ya da yapılandırmadan okunan çift.
- Yeni izin anahtarı, uç, rota, komut, şema, koleksiyon ya da dizin; kimlik, sır ya da kiracı izni yaratan kod.
- TryResolveIdentityAudience'ın boş değer davranışını değiştirmek.
- Mevcut testlerin beklenen değerlerini kendi kodunu geçirmek için değiştirmek (yeni vakalar eklenir; mevcut Diten.MDM beklentileri aynen kalır).
- Platform'un TrustedServiceTokenValidationTests'ini düzenlemek (yalnız koşulur).
- Push, PR, merge, dal değiştirme, stash, reset, rebase, force.
DOĞRULA: (komutlar worktree kökünde; her dotnet komutundan önce uptime; Mongo testleri NASIL'daki iki değişkenle)
1. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~ServiceIdentityTokens" --logger "trx;LogFileName=fu03-dl1-app.trx" → 0 failed; NotExecuted 0; sayı = taban + yeni testler.
2. dotnet test services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/Diten.AuthService.ServiceClientRegistry.Tests.csproj -c Debug --logger "trx;LogFileName=fu03-dl1-registry.trx" → 0 failed; NotExecuted 0.
3. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --logger "trx;LogFileName=fu03-dl1-app-full.trx" → tam takım; tabandaki kırmızılar dışında yeni kırmızı yok (adıyla karşılaştır).
4. dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~TrustedServiceTokenValidation" → 0 failed (dosya düzenlenmez).
5. dotnet build services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj -c Release → 0 hata.
6. AC başına kanıt: AC-1…AC-11 için test adı ve sonucu; AC-12 için diff çıktısı.
Sabotajlar (her biri geçici; kırmızı test adlarını raporla):
7. Paketin AC-1…AC-11 sabotajları (Acceptance Criteria ve Test Expectations tablosu) — "boz, kırmızı, geri koy, yeşil". AC-1 için iki sabotaj (tablo "yalnız MDM"e daraltılır; "her servis × her hedef kitle"ye genişletilir); AC-5 için iki sabotaj (TryResolveIdentityAudience'ta boş değer TRUSTED_MDM_REFERENCE_CONSUMER'a çözülür — imza değişmez; Diten.Manufacturing × TRUSTED_AUDIT_SOURCE_INGEST tabloya eklenir); AC-11 için iki sabotaj (:156 ve :128).
8. git diff --check temiz; AC-12 diff yalnız İzinli yollar.
Durma koşulları:
- Worktree HEAD Expected HEAD'den farklı, dal farklı ya da başlangıçta kirli dosya → DUR.
- Tabanda DOĞRULA 1 ya da 2'de kırmızı veya atlanan test (bilinen boru / FIFO kararsızlığı dışında) → değişiklik yapmadan DUR ve adıyla raporla.
- İş İzinli yolların dışında kalıcı değişiklik gerektiriyorsa (bir çağıran, Platform, MDM) → DUR ve adıyla raporla (XMC-001).
- Paket, sahip kayıtları ya da kod arasında çözülmeyen çelişki → DUR.
- Mevcut bir Diten.MDM beklentisi değişmek zorunda kalırsa → DUR.
- Bir sabotaj adı verilen testi kırmızı yapmıyorsa ya da geri alma sonrası yeşile dönmüyorsa → DUR ve raporla.
- Değişiklik sonrası mevcut bir test kırılırsa → testi düzeltmeden DUR ve adıyla raporla.
- Mongo testleri atlanıyorsa ya da sahipli mongod başlamıyorsa → DUR.
- 1 dakikalık yük 15 dakika boyunca 12'nin altına inmiyorsa → DUR ve uptime çıktılarıyla raporla.
- pack_approval.py check çıkış 0 vermezse → DUR ve çıktıyı raporla.
- DOĞRULA 3'te tam takım tabanında olmayan bir kırmızı çıkarsa → düzeltmeden DUR ve adıyla raporla.
- Commit dışında push, PR, merge gerekirse → DUR.
Rapor formatı: SOP §22 yapılandırılmış rapor (Agent Verdict · Branch / HEAD · Worktree status · Changed files · Contract flow · Failure paths · Tests (taban ve son sayılar) · Persistence evidence (gerçek Mongo koştu, atlanmadı) · Security/RBAC/Tenant evidence (sır ve jeton sızıntısı yok) · Sabotaj başına kırmızı test adı · AC başına durum · pack_approval check çıktısı · AC-12 diff çıktısı).
