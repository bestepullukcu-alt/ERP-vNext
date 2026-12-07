# WP-0147-ROUTE-01 — MOD-0147 Supplier Performance: Gateway rotası `/api/supplier-performance/{everything}` → SupplyChain 5066

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** (MM-1) · Yürüten: rota ve Gateway testleri — **integration-agent**
(`.antigravity/agents/integration-agent.md`); canlı kanıt (EA-7) — CT, WP-0147-DL3 §7 ile
Durum: **BELGE HAZIR — KOD KAPALI.** Başlama kapısı R-K2 (paket §0.0 etkinleştirme kapıları = WP-0147-DL3 K-5) **açık**; kod sırası CCC-70'te
0147 DL-3'ün yeri (6.). Bu iş notu CCC-71 ("MOD-0147 DL-3 iş notu + Gateway rota iş notu") ile yazıldı.

- **Modül:** MOD-0147 Supplier Performance & Risk, servis `Diten.SupplyChainService` — **5066** (`AGENTS.md:80`, §3 tablosu; port uydurulmaz).
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` **D-17e**, LF sha256
  `7d7ce0505e25d7290b49874f2c5c539f84599aaffc817d9be46647625408395a` (CT ölçümü 2026-12-07: `origin/main` @ `971652cb7`, 1229 satır; CT zinciri
  HEAD `22934b08d`'de aynı bayt). Onay `origin/main` `execution/approvals/approvals.tsv` **satır 155** (`approve`, HIGH, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP`, 2026-12-04) — bu yolun son satırı. CT zinciri HEAD'inde satır 155 **yok** (zincir `main`'in 70+ commit
  gerisinde); onay için `origin/main` esastır.
- **Paketin bu işe bağladığı yerler:** §15 (satır 613-619: "a separate `integration-agent` WP"; D-17: rota DL-3 kapısı), §22.2 **EN-6** (satır 778:
  Upstream `/api/supplier-performance/{everything}` → aynı yol, SupplyChain 5066, **GET, POST, OPTIONS**), §22.6 **EA-5** (satır 878:
  `OcelotConfigurationTests` rotayı, yöntemleri ve 5066'yı ölçer; sabotaj "rotayı silmek kırmızı"), §22.8 (satır 926-928: Gateway dosyaları yalnız
  `integration-agent` iş paketiyle), künye satır 32-33 ("no enabling change (manifest provider, permission definition, **Gateway route**) before
  the §0.0 enabling gates").
- **Kararlar:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` CCC-70 (kod kuyruğu), CCC-71 (bu iş notu), CCC-72 (iş başına kısa
  dal) — üçü de yalnız CT zincirinde (`22934b08d`); `origin/main`'deki aynı dosya CCC-58'de biter. MM-1 (`…-12-03-08.md`), NN-7 B (`…-12-03-09.md`:
  "kod enabling kapıları kapanınca"), NN-6.
- **Yetki sırası:** paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. `integration-agent` şablonu "yeni modül = iki rota, PUT/PATCH/DELETE
  dahil bütün yöntemler" der (`integration-agent.md` "Yeni Modül İçin Zorunlu Rota Şablonu"; `.antigravity/rules/routes.md:127-129`); paket daha
  dardır ve **paket geçerlidir**: tek rota, üç yöntem. WP ile paket çelişirse paket geçerlidir; çelişkiyi CT'ye yaz.

Bu belge kod, commit, push, PR ya da dağıtım izni değildir.

## 0. Ölçümler (CT, 2026-12-07)

Kaynak: `origin/main` `971652cb7` (oturum içinde `abfc43f0f`'den ilerledi; ölçümler yeni uçta tekrarlandı); MVP-1 hattı
`feature/sce/mod-0173-inventory-ledger-valuation` @ `ee02dfe11`; CT zinciri `22934b08d`.

| # | Ölçüm | Sonuç | Kanıt |
|---|---|---|---|
| M-1 | Servis portu | **5066** — `"Urls": "http://127.0.0.1:5066"`; `Properties/launchSettings.json` yok | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/appsettings.json:2`; `AGENTS.md:80` |
| M-2 | Gateway testinin bilinen port kümesi | 5066 **var** → küme değişmez | `gateway/Diten.ApiGateway.Tests/OcelotConfigurationTests.cs:42` (yorum `:39`) |
| M-3 | `ocelot.json`'da `supplier-performance` | **yok** (375 rota, 6968 satır). Yakın önek `/api/suppliers` + `/api/suppliers/{everything}` → **5065** Procurement (`:610-638`); `suppliers` ≠ `supplier-performance` segmenti, çakışma yok. Kök ya da `/api/{everything}` catch-all **yok** | `git grep supplier-performance origin/main -- gateway/` boş; JSON okuması |
| M-4 | 5066'daki bugünkü rotalar | 23 açık (explicit) rota: `/api/shipment-bundle/*` 13, `/api/supply-chain/*` 10; hepsinde `OPTIONS`, hiçbirinde `AuthenticationOptions` yok | `ocelot.json:6524-6895`; `Mvp6ExplicitRoutesTests.cs:18-45` |
| M-5 | 5066 için catch-all yasağı var mı | `Mvp6ExplicitRoutesTests` (OD-7, 2026-10-18) yalnız `/api/shipment-bundle` ve `/api/supply-chain` öneklerini sayar ve orada catch-all'ı yasaklar; `/api/supplier-performance` bu iki testin dışında → yeni rota onları değiştirmez | `Mvp6ExplicitRoutesTests.cs:7-11`, `:47-80` |
| M-6 | Kimlik profili | 375 rotadan yalnız 2'sinde `AuthenticationOptions`; SupplyChain rotaları Gateway'de kimlik doğrulamaz, `Authorization`'ı geçirir, doğrulama serviste | JSON okuması |
| M-7 | Servisin uçları | `[Authorize, Route("api/supplier-performance")]`; altı işlem: `GET evaluations`, `POST evaluations`, `GET evaluations/{evaluationId}`, `POST evaluations/{evaluationId}/submit`, `GET scorecards`, `GET scorecards/{scorecardId}`. Yöntemler yalnız GET, POST | `origin/main` `…Api/Features/SupplierPerformance/SupplierPerformanceController.cs:17,20,25,29,33,37,42`; MVP-1 hattı `:19,22,27,31,35,39,44` (ev `[HasPermission]` deseni, `5b855c675`); üretim host'unda beş rota deseni `T/SupplierPerformance/SupplierPerformanceCompositionTests.cs:34-36` |
| M-8 | Sözleşme | `docs/analysis/contracts/supplier-performance.openapi.yaml` **1.0.0 FROZEN** (`:17-18`), `servers.url: /api/supplier-performance` (`:26-27`), `x-owner: [MOD-0147, MOD-0148]` (`:20`), LF sha256 `e311cd102bed0041…`. 15 işlem: v1'de sunulan 6'sı + `/risks` 3 (risk kısmı, MOD-0216 sonrası) + `/portal/*` 5 (MOD-0148). Kökte (`/api/supplier-performance`) işlem **yok** → taban rota gerekmez. Halef **1.1.0 (XX-2)** `main`'de **yok** (dosyanın geçmişi iki commit, `4a8d4d4b3`, `eb1306590`; ikisi de 1.0.0) — DL-4 işidir ve yeni yol eklemez [Ç: paket §22.5 E-1…E-9 yalnız sorgu parametresi / alan ekler] | `git show origin/main:<yol>`, `git log origin/main -- <yol>` |
| M-9 | Servis ara katmanının istediği başlıklar | `X-Correlation-Id`, `X-Tenant-Id`, `X-Legal-Entity-Id` (UUID); komutlarda `Idempotency-Key`; gönderimde `If-Match`; yanlışsa 400 | `…/SupplierPerformanceContextMiddleware.cs:9-11`, `:60-86` |
| M-10 | Gateway korelasyonu | Kenar, çağıranın `X-Correlation-Id`'sini benimsemez (INTX FIX2); kendi değerini `CorrelationPropagationDelegatingHandler` ile aşağı geçirir. Geliştirmede `CorrelationSigningKey` boşsa uyarı: "SupplyChain transitions, returns and claims fail through the gateway" | `gateway/Diten.ApiGateway/Program.cs:95-104`, `:123-125` |
| M-11 | Web (5001) tarafında çağrı | **yok** — `frontend/Diten.Web/**`'da `supplier-performance` geçmiyor; ekranlar DL-4'tür | `git grep -i supplier-performance origin/main -- frontend/Diten.Web` boş |
| M-12 | Emsal test dosyaları | `Mod0181CycleCountRouteTests.cs` (uç listesi üretim kaynağından; `Mod0181CycleCountForwardingTests` `:84-85`, `[Collection(GatewayProgramCollection.Name)]`); `Mvp6ExplicitRoutesTests.AssertRouteSet` (`:83-97`) | `gateway/Diten.ApiGateway.Tests/` |
| M-13 | Etkinleştirme kapıları (R-K2) | SUPPLIER 1.4.0 FROZEN **karşılandı** (`supplier.openapi.yaml:30-31`); MOD-0140 uygunluk ucu `main`'de **karşılandı** (`SuppliersController.cs:51`); Gateway üzerinden canlı 200 / 404 `UNKNOWN_SUPPLIER` / 403 kaydı **AÇIK** (kayıt bulunamadı: `docs/records/**` canlı tur / acceptance taraması); MOD-0140 DL-4 `main`'de **AÇIK** (`git grep -c LEGAL_ENTITY_LOOKUP_FORBIDDEN origin/main -- services/Diten.ProcurementService/src` → 0; DL-4 dalı ya da iş notu bulunmadı); değerlendiren rolde `mdm.legal-entities.read` — **ölçülmedi** (çalışma zamanı verisi) | ayrıntı WP-0147-DL3 K-5 |

## 1. Başlama kapıları (fail-closed — biri tutmazsa `ocelot.json`'a yazılmaz)

| # | Kapı | Durum (2026-12-07) |
|---|---|---|
| R-K1 | Paket sha `7d7ce050…` ve `approvals.tsv`'de bu yolun son satırı `approve` (bugün 155). Dilim başında `git show <taban>:<paket> \| tr -d '\r' \| sha256sum` ve satır yeniden okunur; sonradan aynı yol için satır yazılmışsa **dur** | **karşılandı** (`origin/main` `971652cb7`) |
| R-K2 | **Paket §0.0 etkinleştirme kapıları** (künye satır 32-33; §0.0 satır 77-99 "Still gates for enabling v1 (the enabling change: manifest provider, permission definition, Gateway route)"; EN-8; 22.10). Rota etkinleştirme değişikliğinin parçasıdır; kapılar kapanmadan rota yazılmaz | **AÇIK** — M-13: canlı üçlü kaydı ve MOD-0140 DL-4 yok |
| R-K3 | **Kod sırası (CCC-70):** DL1-TG → 0181 DL-7 → P4 → 0190 DL-4 → 0182 DL-3 → **0147 DL-3** (bu rota dahil) → … "Kod işleri tek sırada" | **sıra yeri belli (6.)**; önündeki beş iş bitmeden başlamaz. CT "başla" der |
| R-K4 | **Dal (CCC-72):** iş başına kısa dal, `origin/main`'den. Rota yalnız `gateway/**`'a dokunur; Gateway testleri servis koduna bağlanmaz, uç listesi `main`'deki denetleyiciden okunur (M-7) → MVP-1 hattına (`5b855c675`) bağlı değildir. **Önerilen ad:** `feature/sce/mod-0147-route-01`, taban CT'nin açtığı andaki `origin/main` (bugün `971652cb7`). Dalı CT açar; integration-agent dal açmaz | öneri; CT açınca kesinleşir |
| R-K5 | Ortam: derleme / test **ayrık LF worktree**'de (`git -c core.autocrlf=false worktree add --detach …`); ana checkout'ta (`C:/Users/Ali/erp-vnext`, filo `dotnet watch`) derleme / test yok. Gateway testleri `GatewayProgramHost` ile aynı süreçte gerçek Program'ı açar — aynı anda tek Gateway test koşusu | koşulur |
| R-K6 | Dilim başı taban koşusu (§5.3) koşulmadan değişiklik yok; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır | koşulur |

## 2. Kapsam

### 2.1 Rota — yalnız integration-agent (`ocelot.json` korunur, AGENTS.md §4)

| # | Upstream | Downstream | Yöntem | Not |
|---|---|---|---|---|
| R-1 | `/api/supplier-performance/{everything}` | `/api/supplier-performance/{everything}` → `"Host": "localhost"`, `"Port": 5066`, `DownstreamScheme: http` | `GET`, `POST`, `OPTIONS` | EN-6 birebir; `UpstreamScheme: http` |

- **Tek rota.** Taban `/api/supplier-performance` rotası **eklenmez**: paket yazmaz, sözleşmede kökte işlem yok (M-8). Eklemek paket dışı genişletmedir.
- **Yöntem listesi dar:** `PUT`, `PATCH`, `DELETE` **yok** (EN-6; M-7). `integration-agent` şablonu ve NET-001 örnekleri izlenmez (paket üstündür).
- **Kimlik:** `AuthenticationOptions` **yok** — 5066 deseni (M-4, M-6). `AddHeadersToRequest`, `DownstreamHeaderTransform`, `UpstreamHeaderTransform`
  **yok**: `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `Idempotency-Key`, `If-Match` dokunulmadan geçer (`integration-agent` demir kuralı 3);
  `X-Correlation-Id` Gateway'in kendi kuralıyla (M-10) — değişmez.
- **Yer:** 5066 bloğunun sonuna, son `/api/supply-chain/capacity-plans/{capacityPlanId}/evaluations/{evaluationId}` rotasından (`:6883-6896`) sonra;
  dosyanın girinti düzeni korunur. Başka rota, `Program.cs`, `GlobalConfiguration` **değişmez**.
- **`localhost` ↔ `127.0.0.1`:** servis `127.0.0.1:5066`'ya bağlanır (M-1), rota `localhost:5066` yazar — 5066'nın 23 rotasıyla aynı eşleşme (M-4).

### 2.2 Gateway testleri (integration-agent; yeni dosya, var olan testler değişmez)

`OcelotConfigurationTests.cs` **değişmez** (5066 kümede, M-2); dilim başı ve sonunda koşulup adıyla raporlanır. Yeni dosya
`gateway/Diten.ApiGateway.Tests/Mod0147SupplierPerformanceRouteTests.cs` (emsal M-12; uç listesi elle yazılmaz, üretim kaynağından okunur):

| # | Test | İddia |
|---|---|---|
| RT-1 | Uçlar kaynaktan | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SupplierPerformance/SupplierPerformanceController.cs` sınıf `[Route]` + eylem `[HttpGet/HttpPost("…")]` okunur (yalnız okuma). Boş değil; hepsi `/api/supplier-performance/` ile başlar; yöntemler ⊆ {GET, POST}; sayı mesaja yazılır (sabit sayı yazılmaz — DL-4 yeni yol eklemez ama sayı kilitlenmez) |
| RT-2 | Tek rota | RT-1'deki her uç bütün rotalar arasında **tam bir** rotayla eşleşir: R-1; hedef `("localhost", 5066)`, `http`; aşağı yol = yukarı yol; uç yöntemi rotada |
| RT-3 | Yöntem sınırı | R-1'in yöntem kümesi **tam** `{GET, POST, OPTIONS}` (küme eşitliği; fazlası da kırmızı); `/api/supplier-performance` önekiyle başka rota **yok** (taban rota ya da ikinci rota kırmızı) |
| RT-4 | Başlık şeffaflığı | R-1'de `AuthenticationOptions` yok (ya da boş `AuthenticationProviderKey`); `AddHeadersToRequest`, `DownstreamHeaderTransform`, `UpstreamHeaderTransform` boş (emsal `OcelotConfigurationTests.cs:16` `Abb_routes_preserve_exact_methods_destination_and_transparent_headers`) |
| RT-5 | Gerçek Gateway ile geçiş | `[Collection(GatewayProgramCollection.Name)]`, `GatewayProgramHost`: RT-1'deki her uç örnek GUID'lerle gönderilir → aşağı akış `http://localhost:5066<aynı yol>`'a aynı yöntemle ulaşır; `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `Idempotency-Key`, `If-Match` **gönderildiği gibi**; `X-Correlation-Id` aşağı akışta **var** ve UUID (değeri Gateway'in kuralıdır — emsal `EdgeCorrelationTests.cs`; çağıranın değeri iddia edilmez) |
| RT-6 | Negatif | Gerçek Gateway'de aşağı akışa **ulaşmaz**: `PUT` / `PATCH` / `DELETE /api/supplier-performance/evaluations/{id}`; `/api/supplier-performances/evaluations` (yazım hatası); `/api/supplier-performance-x/evaluations`. **Komşu korunur:** `GET /api/suppliers/{id}` hâlâ `localhost:5065`'e gider (M-3) |
| RT-7 | Var olanlar yeşil kalır | `OcelotConfigurationTests` (özellikle `EveryRoute_DownstreamPortIsInKnownServiceSet` `:127`, `NoTwoRoutes_ShareTheSameUpstreamTemplateAndHttpMethod` `:150`, `EveryRoute_HasRequiredFieldsPopulated` `:76`), `Mvp6ExplicitRoutesTests` (iki test) — yeni test yazılmaz, taban / son koşuda adıyla |

İzinsiz / kimliksiz davranış (401 / 403 / 404) **servisin** davranışıdır; Gateway testinde iddia edilmez (Gateway geçirir). Canlıda EA-7 ile
ölçülür (§5).

### 2.3 Kapsam dışı

DL-3 kodu (sağlayıcı, `AddSingleton`, `KnownWithoutProvider`, resx — WP-0147-DL3); DL-4 ekranları ve Web adaptörleri; MOD-0148 `/portal/*`
rotası (MOD-0148 DL-1'in işi; O-R-1); `/risks` (risk kısmı, MOD-0216 sonrası); AGENTS.md / `.antigravity/**` (5066 zaten §3'te).

## 3. İzinli dosyalar

| Dosya | Değişiklik | Kim |
|---|---|---|
| `gateway/Diten.ApiGateway/ocelot.json` | yalnız R-1 (bir rota nesnesi) | **integration-agent** |
| `gateway/Diten.ApiGateway.Tests/Mod0147SupplierPerformanceRouteTests.cs` (yeni) | RT-1…RT-6 | integration-agent |

**Değişmez (bağlayıcı):** `OcelotConfigurationTests.cs`, `Mvp6ExplicitRoutesTests.cs` ve bütün öteki Gateway testleri; `gateway/Diten.ApiGateway/Program.cs`;
var olan rotalar; `services/**` (SupplyChain denetleyicisi ve ara katmanı dahil — RT-1 yalnız okur); `frontend/**`; sözleşmeler; paket ve
`approvals.tsv`; `AGENTS.md`; `.antigravity/**`; `_Layout.cshtml`.

**XMC-001:** başka modülün rotasında kırmızı ya da değişiklik gerekirse (ör. `/api/suppliers` 5065) **dur**, CT'ye yaz.

## 4. Sabotaj (üretim dosyalarına; ayrık worktree; her biri geri alınır, LF sha256 önce = sonra, `git status` temiz)

Test kopyasını bozmak sabotaj sayılmaz (Çekirdek 10). Satır numaraları seçilen tabanda yeniden ölçülür.

| # | Üretim yeri | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| SP-S1 | `ocelot.json` R-1 | `"Port": 5066` → `5065` | RT-2, RT-5 (`EveryRoute_DownstreamPortIsInKnownServiceSet` **yeşil kalır** — 5065 bilinen; beklenen, rapora) |
| SP-S2 | `ocelot.json` R-1 | `"Port": 5066` → `5072` | `EveryRoute_DownstreamPortIsInKnownServiceSet` + RT-2 |
| SP-S3 | `ocelot.json` R-1 | `POST` silinir | RT-2 (POST uçları), RT-3, RT-5 |
| SP-S4 | `ocelot.json` R-1 | `PUT` eklenir | RT-3, RT-6 |
| SP-S5 | `ocelot.json` R-1 | `OPTIONS` silinir | RT-3 |
| SP-S6 | `ocelot.json` R-1 | upstream `/api/supplier-performances/{everything}` | RT-2, RT-5 |
| SP-S7 | `ocelot.json` R-1 | rota silinir (EA-5 sabotajı) | RT-2, RT-3, RT-5 |
| SP-S8 | `ocelot.json` R-1 | `"AddHeadersToRequest": { "X-Tenant-Id": "…" }` | RT-4 |
| SP-S9 | `ocelot.json` | R-1'in aynısı ikinci kez | `NoTwoRoutes_ShareTheSameUpstreamTemplateAndHttpMethod`, RT-3 |
| SP-S10 | `ocelot.json` | taban rota `/api/supplier-performance` (GET, OPTIONS) eklenir | RT-3 |
| SP-S11 | `SupplierPerformanceController.cs` (yalnız worktree, geri alınır) | `[Route("api/supplier-performance")]` → `"api/supplierperformance"` | RT-1 (önek iddiası) — uç listesinin gerçekten kaynaktan okunduğunun kanıtı |

## 5. AC eşlemesi ve canlı kanıt

| AC (paket 22.6) | Bu iş | Kanıt |
|---|---|---|
| EA-5 | `OcelotConfigurationTests` + RT-1…RT-6: rota, yöntemler (GET, POST, OPTIONS), 5066; "rotayı silmek kırmızı" = SP-S7 | Gateway takımı başta / sonda; sabotaj tablosu |
| EA-7 (E4, Gateway 5000) | **Bu WP koşmaz.** DL-3 (WP-0147-DL3) ve bu rota aynı ortamda olunca CT canlı turda: MOD-0147 atanmış kiracıda `.read`'li kullanıcı `GET /api/supplier-performance/scorecards` → 200, `.read`'siz → 403; menüde MOD-0147 girdisi yok; §0.0 Natig P2 üçlüsü ayrıca kayıtlı | canlı tur kaydı (yer: `docs/records/audits/<yyyy-aa>/mod-0147-dl3/`, CT önerisi) |

Canlı tur ön şartı (ölçüm, kod değil): Gateway'in `CorrelationSigningKey`'i ortam değişkeniyle verilmiş olmalı (M-10, `Program.cs:123-125`);
değer rapora yazılmaz, yalnız adı. Komut uçları (`POST`) `Idempotency-Key`, gönderim `If-Match` ister (M-9).

## 6. Kurallar ve ölçüm

### 6.1 Kurallar

- **Port (Çekirdek 5):** 5066 `AGENTS.md:80`'den; başka port önerilmez.
- **Korunan yollar (Çekirdek 6):** `ocelot.json` yalnız integration-agent; `.antigravity/**`, `_Layout.cshtml`, Archive dokunulmaz.
- **Kiracı / yetki (Çekirdek 2-3):** Gateway kiracı ya da izin kararı vermez; servis verir (M-9). Rota başlık eklemez / silmez.
- **Git (GIT-002):** `main`'e commit / push yok; stage yalnız açık dosya yoluyla (`git add gateway/Diten.ApiGateway/ocelot.json gateway/Diten.ApiGateway.Tests/Mod0147SupplierPerformanceRouteTests.cs`);
  hook / imza atlanmaz. Yerel commit: `feat(gateway): MOD-0147 supplier-performance route to 5066 (EN-6, EA-5)`. **Push / PR yok** — Beste'nin
  açık onayıyla; öncesinde `origin/main` birleştirilir (merge commit) ve R-K1 / R-K2 yeniden ölçülür.

### 6.2 Ölçüm komutları (filtresiz; başta + sonda)

- `dotnet test gateway/Diten.ApiGateway.Tests` (`--logger trx`; çıktı dosyaya, boruya verilmez).
- Kapsam kanıtı: `git diff --name-only <taban>..<son>` ⊆ §3 tablosu; `git diff --stat <taban>..<son> -- services frontend docs AGENTS.md .antigravity` **boş**.
- `git diff <taban>..<son> -- gateway/Diten.ApiGateway/ocelot.json` yalnız R-1 nesnesi (+ bir ayırıcı virgül).

### 6.3 Teslim raporu

1. Taban, dal adı; R-K1 sha ve onay satırı; R-K2'nin dilim başı yeniden ölçümü (kapanış kanıtları).
2. `ocelot.json` farkı.
3. Gateway takımı başta / sonda: geçen / kalan / atlanan; yeni testlerin adları; RT-1'in okuduğu uç sayısı.
4. Sabotaj tablosu SP-S1…SP-S11: dosya:satır, değişiklik, kırmızı test + çıktı özeti, geri alma sha256.
5. XMC-001 gözlemleri; açık noktalar.

## 7. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| O-R-1 | **Catch-all mı, açık rotalar mı?** Paket EN-6 tek `{everything}` rotası der; 5066'da OD-7 (2026-10-18) `shipment-bundle` catch-all'ını açık rotalara çevirmişti (M-5). Catch-all, sözleşmenin sunulmayan `/risks` ve MOD-0148 `/portal/*` yollarını da 5066'ya geçirir (serviste o yollar için denetleyici yok; ara katman `/api/supplier-performance` önekinin tamamını işler — `SupplierPerformanceContextMiddleware.cs:19`; yanıt kodu **ölçülmedi**) | Beste | **TBD — CT önerisi: paketin catch-all'ı** (paket üstündür; açık altı rota paket revizyonu ister). MOD-0148 DL-1 iş notu `/portal/*` rotasını bu rotaya göre ölçer (aynı önek, aynı servis) |
| O-R-2 | **Birleştirme sırası.** Rota `main`'e DL-3'ten önce girerse uçlar Gateway'de açılır, anahtarlar katalogda olmaz (kimse izin alamaz) — yine de künye satır 32-33 "etkinleştirme kapılarından önce rota yok" der | Beste | **TBD — CT önerisi:** rota dalı R-K2 kapanınca yazılır; PR'ı DL-3 PR'ıyla aynı gün ya da hemen ardından; DL-3 kabulü EA-5'i bu dalın son koşusundan alır |
| O-R-3 | Push / PR: kim açar, birleştirme kimde | Beste; birleştiren Ali (GMG-ERP) | **TBD** — RR-3 deseni önerilir (yazar açar, Ali merge commit ile birleştirir) |

## 8. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Bu iş:** `routes.md` (NET-001; OPTIONS zorunlu, başlık standardı), `ports.md`, `status-reporting-and-evidence`, `dev-runbook`.

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.

**Tahmini boyut:** `ocelot.json` ~16 satır; 1 test dosyası (~150 satır); 0,5 gün (sabotajlar ve iki tam Gateway koşusu dahil).
