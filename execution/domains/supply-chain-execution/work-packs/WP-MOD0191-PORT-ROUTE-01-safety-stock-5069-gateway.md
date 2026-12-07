# WP-MOD0191-PORT-ROUTE-01 — SafetyStock 5069: AGENTS.md §3 port satırı + Gateway rotası + DL-2 canlı turu

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: (a) port satırı — CT / merkez belge işi;
(b) rota ve gateway testleri — **integration-agent** (`.antigravity/agents/integration-agent.md`); (d) canlı tur — CT
Durum: **HAZIR (ready-for-dev) — CT 2026-12-07; sahip kararları CCC-48…CCC-51, CCC-54. Dal `feature/scp/mod-0191-port-route-01` origin/main `b30aa12b2`'dan (CT açar). Canlı tur (S-3) ayrı adım: zaman dilimi ve hesaplar Beste'den.**

- **Modül:** MOD-0191 Safety Stock Optimization (supply-chain-execution), servis `Diten.SafetyStockService`, MVP-4, kiracı modülü.
- **Karar:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` **CCC-5** (satır 15): "SafetyStock (5069) AGENTS.md §3 port
  tablosuna eklenir ve Gateway rotası açılır. §3 değişikliği AGENTS.md'de yapılıp `sync_adapters.py` ile üretilir; `ocelot.json` yalnız
  integration-agent ile. Ardından DL-2 canlı turu."
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md` r7, LF sha256 `588c451e7757fba6…`
  (CT ölçümü 2026-12-07, `origin/main` @ `84b0713e4`). Bu iş paketin **X-1** ve **X-2** maddeleridir (paket §15 satır 426-427, §23.11 satır
  880-881). Paket kendisi `ocelot.json`'a, AGENTS.md'ye ve `ports.md`'ye yazmaz (satır 206, 212, 429) — bu yüzden ayrı iş notu.
- **Yetki sırası:** paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

Bu belge kod, commit, push, PR ya da dağıtım izni değildir.

## 0. Ölçümler (CT, 2026-12-07)

Kaynak: `origin/main` `84b0713e4`; DL-2 dalı `feature/scp/mod-0191-dl2-activation-migration` @ `50f3a9c20` (geliştirici ucu `4eb67cd8d`);
MVP-1 hattı (ana checkout) `ee02dfe11`.

| # | Ölçüm | Sonuç | Kanıt |
|---|---|---|---|
| M-1 | Servisin gerçek portu | **5069** — `"Urls": "http://127.0.0.1:5069"`; `launchSettings.json` yok (servis yalnız `appsettings.json` ile bağlanır) | `services/Diten.SafetyStockService/src/Diten.SafetyStockService.Api/appsettings.json:2` (`origin/main` ve DL-2 ucu aynı); `git ls-tree` — `Properties/launchSettings.json` yok |
| M-2 | Paket künyesi | `service_port: 5069` | paket satır 6 |
| M-3 | AGENTS.md §3 tablosunda 5069 | **yok**; tablo 5068 Planning, 5070 Manufacturing | `AGENTS.md:82-83` |
| M-4 | Tarihli not | "5068 ve 5069 boş kalır" (2026-10-12 notu, tarihsel) | `.antigravity/AGENTS-REFERENCE.md:70` |
| M-5 | `ports.md` | 5069 yok; bant 5011–5071 (5069 bant içinde) | `.antigravity/rules/ports.md` "Port Bandları" maddesi |
| M-6 | 5069'un başka kullanımı (`origin/main`, kod/config: `*.json *.cs *.ps1 *.sh *.js *.yml`) | yalnız üç yer, üçü de SafetyStock'un kendisi ya da tüketicisi: SafetyStock `appsettings.json:2`; PlanningService `appsettings.json:23` (`Upstream:SafetyStockBaseUrl` = `http://127.0.0.1:5069/`); PlanningService `DemandPlanningServiceCollectionExtensions.cs:142` (aynı varsayılan). **Çakışma yok.** | `git grep -E "\b5069\b" origin/main` (kanıt `.trx` / sha listeleri ayıklandı) |
| M-7 | Tüm uzak dallar (544 ref) | yalnız M-6'daki üç dosya (aynı içerik) — başka servis 5069 istemiyor | `git grep -l` tüm `refs/remotes/origin` + `refs/heads` (ölçüm sonucu §7'de) |
| M-8 | `ocelot.json`'da 5069 / `safety` | **yok**; `/api/v1/safety-stock` önekiyle çakışan upstream yok; kök ya da `/api/v1/{everything}` catch-all **yok** | `gateway/Diten.ApiGateway/ocelot.json` (`origin/main`, 6968 satır, 375 upstream şablonu) |
| M-9 | Gateway testinin bilinen port kümesi | 5069 **yok** → yeni rota bugün `EveryRoute_DownstreamPortIsInKnownServiceSet`'i kırmızı yapar | `gateway/Diten.ApiGateway.Tests/OcelotConfigurationTests.cs:42` (küme), `:126-147` (test) |
| M-10 | Servisin uçları (hepsi tek önek) | `[Route("api/v1/safety-stock/policies")]` üç denetleyicide; `origin/main`'de 13 uç (4 GET okuma + 1 GET effective + 5 POST politika + 3 POST manuel miktar); DL-2'de +1 `POST …/manual-quantities/{quantityId}/activate` | `…Api/Controllers/SafetyStockReadController.cs:9,16,21,26,31`; `SafetyStockCommandController.cs:13,20,26,32,38,44`; `ManualQuantityController.cs` (`origin/main` `:18,25,33,41`; DL-2 `:17,20,27,35,45,60`) |
| M-11 | Yöntemler | yalnız `GET` ve `POST`; `PUT` / `PATCH` / `DELETE` yok | M-10 satırları |
| M-12 | Yetki (servis tarafı) | sınıf düzeyi `[Authorize]`; eylem düzeyi `[Authorize(Policy = "safety-stock.…")]`, DL-2 etkinleştirmede `[HasPermission("safety-stock.quantities.activate")]` | DL-2 `ManualQuantityController.cs:16,21,28,36,46,61`; `SafetyStockCommandController.cs:12,21,27,33,39,45`; `SafetyStockReadController.cs:8,17,22,27,32` |
| M-13 | `/health` | `app.MapGet("/health", …).AllowAnonymous()` — `/api/v1/safety-stock` öneki **dışında**; Gateway'den geçmez (rota kapsamı dışı) | DL-2 `Program.cs:117-126` |
| M-14 | Gateway kimlik profili (mevcut desen) | 375 rotadan yalnız 2'sinde `AuthenticationOptions` (`/api/v1/uploads`, `…/{everything}`); Inventory 5067, Planning 5068, Manufacturing 5070 rotaları Gateway'de kimlik doğrulamaz, `Authorization` başlığını olduğu gibi geçirir, doğrulama serviste | `ocelot.json` `:2683`, `:2710`; Planning `:3-18`; Manufacturing `:809-848`; geçiş kanıtı emsali `Mod0181CycleCountRouteTests.cs` `Mod0181CycleCountForwardingTests` |
| M-15 | Emsal rota deseni | Planning (5068): taban + `/{everything}` çifti, `"Host": "localhost"`, `DownstreamScheme: http`, `UpstreamScheme: http`; servis `127.0.0.1:5068`'e bağlı, rota `localhost:5068` | `ocelot.json:3-18`; `services/Diten.PlanningService/src/Diten.PlanningService.Api/appsettings.json` `Urls` |
| M-16 | Emsal §3 satırı | PvgService 5011: yalnız `AGENTS.md` değişti (3 satır), üretilmiş kopya değişmedi | `f6b84ab93` (2026-10-27) `--stat`; Planning 5068 satırı `c79889ef6` (AGENTS.md + ocelot + `OcelotConfigurationTests.cs` aynı commit) |
| M-17 | `sync_adapters.py` etkisi | AGENTS.md'den üretilen tek kopya `.claude/rules/agents-core.md`; özeti **yalnız Çekirdek bloğundan** hesaplanır (`sha256:3358e7bb081b` = Çekirdek bloğu; tüm dosya `6aa0e1f5c122`). §3 Çekirdek dışında → **üretilen kopya değişmemeli** | `.ees/adapters.json:229-241` (`agents-core`, `extract: core`); `.antigravity/scripts/sync_adapters.py:896-897,1164-1167` |
| M-18 | AGENTS.md bütçesi | LF **21877 bayt** (`origin/main`); sınır 24000, uyarı 22000 (`.ees/adapters.json:16-18`). Bir satır (~110 bayt) → ~21990, uyarı eşiğinin hemen altı [Ç] | `git show origin/main:AGENTS.md \| wc -c` |
| M-19 | Web (5001) tarafında SafetyStock çağrısı | **yok** — `frontend/Diten.Web/**` kaynak/test dosyalarında `safety-stock`, `SafetyStock`, `:5069` yalnız `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs:196` ("ekran işi (AC-S09) bekleniyor" bekleme kaydı). Ölçülen ref'ler: `origin/main`, DL-2 ucu, MVP-1 hattı `ee02dfe11` (`:198`), `origin/feature/sce/mod-0191-*` (3 dal), `origin/feature/sce/mod-0189-0191-nav-phase1-fix`. Ekranlar DL-6 / DL-7'dir (paket satır 310, 465) | `git grep` |
| M-20 | Bugünkü dinleyici | 5000 dinliyor (filo Gateway'i, PID 52604); 5068 ve 5069 **dinlemiyor** | `netstat -ano` 2026-12-07 |
| M-21 | Filo Gateway'inin kodu | ana checkout `C:/Users/Ali/erp-vnext` @ `ee02dfe11` (MVP-1 hattı); bu kodda DL-2 ve SafetyStock rotası yok [Ç: filo bu checkout'tan koşuyor — bellek notu "Fleet watch locks main checkout"] | `git worktree list` |

## 1. Başlama kapıları (fail-closed)

| # | Kapı | Durum |
|---|---|---|
| P-1 | CCC-5 karar kaydı main'de ya da CT zincirinde okunur | **karşılandı** (CT zinciri, `ct-owner-decisions-2026-12-07-01.md:15`) |
| P-2 | Paket sha `588c451e…` + `approvals.tsv` son satırı `approve` (WP-MOD0191-DL1-TEST-GAPS T-1 ile aynı ölçüm) | **karşılandı** (`origin/main` `84b0713e4` sha yeniden ölçüldü) |
| P-3 | **`.antigravity/**` kapsamı (S-1).** CCC-5 yalnız AGENTS.md §3'ü adlandırır; paket X-2 (satır 427, 881) `.antigravity/rules/ports.md` kaydını da ister; `AGENTS-REFERENCE.md:70` "5069 boş kalır" der. `.antigravity/**` değişikliği Çekirdek 6 / AGENTS.md §4 gereği **Beste'nin açık onayını** ister. Onay yoksa bu iş yalnız `AGENTS.md`'ye yazar ve `.antigravity/**`'e **hiç dokunmaz**; `sync_adapters.py` bir `.antigravity/**` ya da beklenmeyen dosya üretirse **dur**, CT'ye yaz | **KARŞILANDI — CCC-48:** Beste `.antigravity/rules/ports.md` 5069 satırını ve `.antigravity/AGENTS-REFERENCE.md:70` için tarihli düzeltme notunu onayladı (yalnız bu iki ek). `sync_adapters.py` başka `.antigravity/**` ya da beklenmeyen dosya üretirse yine **dur** |
| P-4 | **Dal tabanı (S-2)** — CT dalı açar; integration-agent dal açmaz | **KARŞILANDI — CCC-49:** `origin/main` `b30aa12b2`'dan kısa dal `feature/scp/mod-0191-port-route-01` |
| P-5 | Ortam: derleme / test **ayrık LF worktree**'de (`git -c core.autocrlf=false worktree add --detach …`); ana checkout'ta derleme / test yok (filo kilidi). Gateway testleri `GatewayProgramHost` ile aynı süreçte gerçek Program'ı açar (`GatewayPipelineCorrelationTests.cs:62,72`) — aynı anda tek gateway test koşusu | koşulur |
| P-6 | Dilim başı taban koşusu (§5.3) koşulmadan değişiklik yok; taban kırmızıları adıyla rapora | koşulur |

## 2. Kapsam

### 2.1 (a) Port satırı — AGENTS.md §3 (CT / merkez belge işi; integration-agent değil)

1. `AGENTS.md` §3 tablosunda Planning (5068) ile Manufacturing (5070) satırları arasına **tek satır** (sıra port sırası):
   `| SafetyStock Service (geçici — MOD-0191) | 5069 | `services/Diten.SafetyStockService/src/Diten.SafetyStockService.Api` |`
   - "geçici" paketin kararıdır (paket satır 248: "ayrı geçici Diten.SafetyStockService"). Parantez içinde `—` bulunması bilinçlidir:
     `scripts/pack_readiness.py` `agents_ports` parantez içeriğini yalnız `[\w. ]+` ise takma ad sayar (`origin/main` `:815-818`); "geçici"
     tek başına takma ad olarak 5069'a bağlanmasın.
   - §3 altındaki "Güncel durum" notu ve "Kural" satırı **değişmez**.
2. `python3 .antigravity/scripts/sync_adapters.py` koşulur, ardından `python3 .antigravity/scripts/sync_adapters.py --check` → temiz.
   **Beklenen:** üretilen dosya değişikliği **yok** (M-17). `git status --short` çıktısı rapora; AGENTS.md dışında bir dosya değiştiyse
   (özellikle `.claude/rules/agents-core.md` ya da `.antigravity/**`) — o dosyalar **commit'e girer** (CCC-5), ama `.antigravity/**` altındaysa
   P-3 onayı olmadan commit edilmez; CT'ye yazılır.
3. **Yalnız S-1 onayıyla** (`.antigravity/**`):
   - `.antigravity/rules/ports.md` "Aktif Kullanımlar" tablosuna `Diten.SafetyStockService.Api | 5069 | MOD-0191 Safety Stock (geçici ayrı servis)`.
   - `.antigravity/AGENTS-REFERENCE.md` §3'e **yeni tarihli not** (eski not `:70` değiştirilmez, tarihseldir):
     "Not (2026-12-07, sahip kararı CCC-5): `SafetyStock Service` (MOD-0191, geçici ayrı servis, MVP-4) **5069**; ölçüm: …" — bu WP'nin M-6/M-7
     sonuçlarıyla.
   - Ardından `sync_adapters.py --check` yeniden; `AGENTS-REFERENCE.md` bütünlük denetimi (`.ees/adapters.json:222-227` `link_check`,
     `about_sections`) temiz.
4. Ölçüm: `python3 scripts/pack_readiness.py execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md --base <dal>`
   → paket satır 881'in beklediği gibi **R5 port uyarısı kalkar** (`SafetyStockService` artık §3'te). Önce/sonra çıktısı rapora.

### 2.2 (b) Gateway rotası — **yalnız integration-agent** (`ocelot.json` korunur, AGENTS.md §4)

Paket X-1 (satır 426) bağlayıcıdır; mevcut desen M-14 / M-15.

| # | Upstream | Downstream | Yöntem | Not |
|---|---|---|---|---|
| R-1 | `/api/v1/safety-stock` | `/api/v1/safety-stock` → `localhost:5069`, `http` | `GET`, `POST`, `OPTIONS` | taban; bugün bu yolda uç yok, paket iki rotayı birlikte ister |
| R-2 | `/api/v1/safety-stock/{everything}` | `/api/v1/safety-stock/{everything}` → `localhost:5069`, `http` | `GET`, `POST`, `OPTIONS` | M-10'daki 13 (+1 DL-2) ucun hepsini taşır |

- **Yöntem listesi paketle dardır:** `PUT`, `PATCH`, `DELETE` **yok** (paket satır 426; M-11). Emsal Planning rotası altı yöntem taşır
  (`ocelot.json:8,16`) — paket daha üst yetkidir, Planning deseni burada izlenmez.
- **Kimlik:** `AuthenticationOptions` **yok** — Inventory / Planning / Manufacturing deseni (M-14): Gateway `Authorization`'ı olduğu gibi
  geçirir, servis `[Authorize]` ile 401 / 403 döner. Paketin "diğer kiracı rotalarıyla aynı Bearer profili" cümlesi ölçülen desenle budur.
  `AddHeadersToRequest` / `DownstreamHeaderTransform` **yok** (`Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `Idempotency-Key`,
  `X-Correlation-Id` dokunulmadan geçer; Gateway'in kendi kenar korelasyonu — `Program.cs:95` "INTX FIX2" — değişmez).
- **Yer:** iki rota bitişik, `ocelot.json`'un kendi bölüm düzenine göre (Planning 5068 rotalarının yanı önerilir). MVP-1 hattı `ocelot.json`'a
  `:4195` civarına 35 satır ekliyor (`/api/mdm/business-partners`, `git diff origin/main ee02dfe11`); oraya yazılmaz, birleşme çakışması
  önlenir [Ç].
- **`localhost` ↔ `127.0.0.1`:** servis `127.0.0.1:5069`'a bağlanır (M-1), rota `localhost:5069` yazar — Planning'de aynı eşleşme kullanılıyor
  (M-15). Canlı turda ölçülür (§2.4 C-2); 502 görülürse rota değil servis bağlanma adresi konuşulur (servis kodu bu işin dışında; CT'ye yaz).
- Gateway `Program.cs`, başka rota, catch-all **değişmez**.

### 2.3 (c) Gateway testleri (integration-agent; yeni dosya + tek satırlık küme değişikliği)

1. `gateway/Diten.ApiGateway.Tests/OcelotConfigurationTests.cs:42` `KnownDownstreamPorts` kümesine **5069**, `:40` desenindeki yorum satırıyla
   ("safety-stock(5069 — MOD-0191, geçici; CCC-5 2026-12-07)"). Bu, var olan bir test dosyasında **tek** değişikliktir; başka satır değişmez.
2. Yeni dosya `gateway/Diten.ApiGateway.Tests/Mod0191SafetyStockRouteTests.cs` (emsal `Mod0181CycleCountRouteTests.cs` — uç listesi elle
   yazılmaz, üretim kaynağından okunur):
   - **RT-1 Uçlar kaynaktan:** `services/Diten.SafetyStockService/src/Diten.SafetyStockService.Api/Controllers/*.cs` içindeki sınıf `[Route]` +
     eylem `[HttpGet/HttpPost("…")]` okunur (yalnız okuma; SafetyStock kodu değişmez). Beklenen sayı tabana göre: `origin/main` 13, DL-2 sonrası 14 —
     test sabit sayı yazmaz; "boş değil" + "hepsi `/api/v1/safety-stock/` ile başlar" + "yöntemler ⊆ {GET, POST}" iddia eder ve sayıyı mesaja yazar.
   - **RT-2 Tek rota:** her uç `/api/v1/safety-stock/{everything}` rotasıyla **tam bir kez** eşleşir; hedef `("localhost", 5069)`, `http`; yöntemi
     rotada; aşağı yol = yukarı yol.
   - **RT-3 Yöntem sınırı:** R-1 ve R-2'nin yöntem kümesi **tam** `{GET, OPTIONS, POST}` (sıralı eşitlik; fazlası da kırmızı).
   - **RT-4 Başlık şeffaflığı:** iki rotada `AddHeadersToRequest`, `DownstreamHeaderTransform`, `UpstreamHeaderTransform` boş; `AuthenticationOptions` yok
     (emsal `OcelotConfigurationTests.cs:16-28` `Abb_routes_preserve_exact_methods…`).
   - **RT-5 Gerçek gateway ile geçiş** (`[Collection(GatewayProgramCollection.Name)]`, `GatewayProgramHost`): RT-1'deki her uç örnek GUID'lerle
     gönderilir → aşağı akış `http://localhost:5069<aynı yol>`'a aynı yöntemle ve `Authorization` başlığı **gönderildiği gibi** ulaşır;
     `X-Legal-Entity-Id` ve `Idempotency-Key` de aynen (emsal `Mod0181CycleCountForwardingTests`).
   - **RT-6 Negatif:** `PUT` / `PATCH` / `DELETE /api/v1/safety-stock/policies/{id}` gerçek gateway'de aşağı akışa **ulaşmaz**
     (`gateway.Downstream.TakeAll()` boş; Gateway yanıtı 404 — Ocelot eşleşmeyen yöntem) ; `/api/v1/safety-stocks/…` (yazım hatası) ve
     `/api/v1/safety-stock-x` aşağı akışa ulaşmaz.
   - **RT-7 Çakışma:** `NoTwoRoutes_ShareTheSameUpstreamTemplateAndHttpMethod` (`OcelotConfigurationTests.cs:150`) yeşil kalır (yeni test yazılmaz,
     taban/son koşuda adıyla raporlanır).
3. İzinsiz/kimliksiz davranış (401/403) **servisin** davranışıdır; Gateway testinde iddia edilmez (Gateway geçirir). Canlı turda ölçülür (C-3, C-4).

### 2.4 (d) Canlı tur — MOD-0191 DL-2, Gateway 5000 üzerinden (CT; S-3 ortam kararından sonra)

**Ekran yok:** MOD-0191'in ekranı DL-6 / DL-7'dir (M-19); bu tur **API turudur**: Gateway 5000'e Bearer ile istek, servis 5069 DL-2 kodu
(`4eb67cd8d` ya da kabul edilen uç). Tarayıcıdan 5069'a ya da 5000'e doğrudan JS çağrısı yoktur (kural Web içindir; tur bir CT HTTP istemcisiyle
yapılır). DL-2 CT kabulü `docs/records/audits/2026-12/mod-0191-dl2/ct-kabul-01.md` §6 "Canlı tur ölçülemez" maddesini kapatır.

Ön koşullar: SafetyStock yapılandırması ortam değişkeni / gizli sağlayıcıyla (`JwtSettings:Secret` ≥ 32 bayt, `Mongo:ConnectionString`,
`Mdm:LegalEntitiesUrl`, `Mdm:ProductMasterUrl`, `PlatformRegistration:*` — DL-2 `Program.cs:16-21,80-112`; değerler rapora yazılmaz, yalnız ad);
test kullanıcısının rolünde `safety-stock.*` izinleri (manifest `SafetyStockManifestProvider.cs:25-32`; rol ataması sahibin belirlediği hesapla —
[Ç] PKS-001 §4 satırı, paket X-3, açık olabilir; o zaman C-4/C-5 izin adımı CT'ye yazılır, tur durmaz); geliştirme Mongo'su (CCC-6: gerçek veri
yok, kayıtlar sentetik ve tur sonunda soft delete yoktur — sentetik kiracı kullanılır).

| # | Adım (hepsi `http://localhost:5000` üzerinden, aksi yazılmadıkça) | Beklenen |
|---|---|---|
| C-1 | `GET http://127.0.0.1:5069/health` (doğrudan — `/health` Gateway kapsamında değil, M-13; operasyon kontrolü) | 200; `migrationK1.state` ∈ {`NotCompleted`, `Completed`, `CompletedWithHeldSeries`}; gerçek veri yok → `Completed` beklenir [Ç] |
| C-2 | Kimliksiz `GET /api/v1/safety-stock/policies` | **401** (404 değil — paket X-1 kabulü); 502/504 → rota/bağlanma sorunu, tur durur |
| C-3 | Geçerli jeton, izinsiz kullanıcı, aynı uç | **403**; yanıtta sayfa iskeleti/yönlendirme yok (UAS-001) |
| C-4 | İzinli: politika oluştur → revizyon gönder → **ikinci kullanıcıyla** onayla; manuel miktar oluştur → gönder → ikinci kullanıcıyla onayla | 201 / 200 zinciri; görev ayrılığı ihlalinde 409/403 (paketin kodu) |
| C-5 | `POST /api/v1/safety-stock/policies/{p}/manual-quantities/{q}/activate` (DL-2) — onaylayan ≠ etkinleştiren | 200, durum `Active`; onaylayanla deneme → ret (AC-S14) |
| C-6 | `GET /api/v1/safety-stock/policies/manual-quantities/effective?…` | `Active` kayıt döner, `source = Manual`; yalnız `Approved` kayıt için 404 (DL-2 semantiği) |
| C-7 | Kiracı yalıtımı: ikinci kiracının jetonuyla C-6'daki kaydın kimliği | **404** |
| C-8 | `OPTIONS /api/v1/safety-stock/policies` (ön uçuş, `Origin: http://localhost:5001`) | Gateway geçer; `PUT /api/v1/safety-stock/policies/{p}` → 404 (rota yok) |
| C-9 | `/health` yeniden | servis ayakta; göç durumu değişmedi |

Kanıt: her adım için yöntem, yol (kimlikler kısaltılmış), durum kodu, yanıt gövdesinin ilk 300 karakteri (jeton yok, kişisel veri yok);
servis ve Gateway günlüklerinden ilgili satırlar. Kayıt yeri `docs/records/audits/2026-12/mod-0191-dl2/` altında yeni dosya
(`canli-tur-01.md`; `docs/` köküne dosya yok).

## 3. İzinli dosyalar

| Parça | Dosya | Kim |
|---|---|---|
| (a) | `AGENTS.md` (§3 tablosu, tek satır) | CT / merkez belge işi |
| (a) | `sync_adapters.py`'nin ürettiği dosyalar (beklenen: yok, M-17) | yalnız üretim çıktısı; elle düzenleme yok |
| (a) S-1 onayıyla | `.antigravity/rules/ports.md`, `.antigravity/AGENTS-REFERENCE.md` (§3 yeni tarihli not) | CT, Beste onayıyla |
| (b) | `gateway/Diten.ApiGateway/ocelot.json` (R-1, R-2) | **integration-agent** |
| (c) | `gateway/Diten.ApiGateway.Tests/OcelotConfigurationTests.cs` (yalnız `:40-42` küme + yorum), yeni `gateway/Diten.ApiGateway.Tests/Mod0191SafetyStockRouteTests.cs` | integration-agent |
| (d) | `docs/records/audits/2026-12/mod-0191-dl2/canli-tur-01.md` (yeni) | CT |

**Değişmez (bağlayıcı):** `services/**` (SafetyStock dahil — port, `Urls`, `/health`, denetleyiciler); PlanningService `Upstream:SafetyStockBaseUrl`
(servis içi çağrı doğrudan 5069 kalır — paket satır 428); `gateway/Diten.ApiGateway/Program.cs`; mevcut rotalar; `frontend/**`; paket ve
`approvals.tsv`; AGENTS.md'nin §3 dışı (Çekirdek bloğu dahil); S-1 onayı yoksa `.antigravity/**` tamamen.

## 4. Sabotaj (üretim dosyalarına; ayrık worktree; her biri geri alınır, LF sha256 önce = sonra, `git status` temiz)

Test kopyasını bozmak sabotaj sayılmaz (Çekirdek 10). Satır numaraları seçilen tabanda yeniden ölçülür.

| # | Üretim yeri | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| PR-S1 | `ocelot.json` R-2 | `"Port": 5069` → `5068` | RT-2, RT-5; `EveryRoute_DownstreamPortIsInKnownServiceSet` **yeşil kalır** (5068 bilinen) — beklenen, rapora |
| PR-S2 | `ocelot.json` R-2 | `"Port": 5069` → `5072` | `EveryRoute_DownstreamPortIsInKnownServiceSet` + RT-2 |
| PR-S3 | `ocelot.json` R-2 | `POST` silinir | RT-2 (POST uçları), RT-3, RT-5 |
| PR-S4 | `ocelot.json` R-2 | `PUT` eklenir | RT-3, RT-6 |
| PR-S5 | `ocelot.json` R-2 | `OPTIONS` silinir | RT-3 |
| PR-S6 | `ocelot.json` R-2 | upstream `/api/v1/safety-stocks/{everything}` | RT-2, RT-5 |
| PR-S7 | `ocelot.json` R-1 | rota silinir | RT-3 (taban rota yok) |
| PR-S8 | `ocelot.json` R-2 | `"AddHeadersToRequest": { "X-Tenant-Id": "…" }` | RT-4 |
| PR-S9 | `ocelot.json` R-2 | aynı upstream + aynı yöntemle ikinci rota | `NoTwoRoutes_ShareTheSameUpstreamTemplateAndHttpMethod` |
| PR-S10 | `AGENTS.md` §3 | 5069 satırı silinir | `pack_readiness.py` R5 uyarısı geri gelir (ölçüm, test değil — rapora "guard değil, ölçüm" diye yazılır) |
| PR-S11 | SafetyStock denetleyicisi (yalnız worktree, geri alınır) | `[Route("api/v1/safety-stock/policies")]` → `"api/v1/safetystock/policies"` | RT-1 (önek iddiası) — uç listesinin gerçekten kaynaktan okunduğunun kanıtı |

## 5. Kurallar ve ölçüm

### 5.1 Kurallar

- **Port (Çekirdek 5):** port uydurulmaz; 5069 M-1/M-2'den gelir, tahsis CCC-5'tir. Başka port önerilmez.
- **Korunan yollar (Çekirdek 6):** `ocelot.json` yalnız integration-agent; `.antigravity/**` yalnız S-1 onayıyla; `_Layout.cshtml`, Archive dokunulmaz.
- **XMC-001:** SafetyStock ve PlanningService kodu okunur, değişmez.
- **Git (GIT-002):** `main`'e commit / push yok; stage yalnız açık dosya yoluyla (`git add AGENTS.md gateway/…`; `-A` / `.` yok); hook / imza
  atlanmaz. Yerel commit serbest: (a) `docs(agents): §3 SafetyStock 5069 (MOD-0191, CCC-5)`, (b)+(c) `feat(gateway): MOD-0191 SafetyStock routes 5069 (X-1, CCC-5)`.
  **Push / PR yok** — Beste'nin açık onayıyla; öncesinde `origin/main` birleştirilir (merge commit).

### 5.2 Teslim raporu

1. Taban (S-2) ve dal adı; P-2 sha.
2. (a) AGENTS.md farkı; `sync_adapters.py` + `--check` çıktısı; `git status --short` (üretilen dosya listesi — beklenen boş); S-1 onayıyla yapılanlar; LF bayt sayısı önce/sonra; `pack_readiness.py` R5 önce/sonra.
3. (b) `ocelot.json` farkı (yalnız R-1, R-2).
4. (c) Gateway takımı başta / sonda: geçen / kalan / atlanan; yeni testlerin adları; RT-1'in okuduğu uç sayısı.
5. Sabotaj tablosu PR-S1…PR-S11: dosya:satır, değişiklik, kırmızı test + çıktı özeti, geri alma sha256.
6. (d) canlı tur kaydı yolu ve C-1…C-9 sonuçları.

### 5.3 Ölçüm komutları (filtresiz; başta + sonda)

- `dotnet test gateway/Diten.ApiGateway.Tests` (`--logger trx`; çıktı dosyaya, boruya verilmez).
- `python3 .antigravity/scripts/sync_adapters.py --check`; `python3 scripts/pack_readiness.py <paket> --base <dal>`.
- Kapsam kanıtı: `git diff --name-only <taban>..<son>` ⊆ §3 tablosu; `git diff --stat <taban>..<son> -- services frontend` **boş**.

## 6. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| S-1 | **`.antigravity/**` iki dosya:** (1) `.antigravity/rules/ports.md`'ye 5069 satırı (paket X-2 bunu da ister); (2) `.antigravity/AGENTS-REFERENCE.md` §3'e 2026-12-07 tarihli not ("5069 boş kalır" notu tarihsel kalır). | Beste | **TBD** — CT önerisi: **ikisine de evet**, aynı commit'te. Gerekçe: §3 tablosu ile `ports.md` ayrışırsa "tek kaynak" ilkesi (`ports.md` başlığı "Single Source of Truth") ikinci kez kırılır; tarihli not olmadan `AGENTS-REFERENCE.md:70` "5069 boş" diye okunmaya devam eder. Hayır ise yalnız AGENTS.md değişir ve bu fark rapora açık madde olarak yazılır |
| S-2 | **Dal tabanı.** (a) `origin/main`'den kısa dal (DL-2 emsali, AA-12); (b) MVP-1 hattından | Beste | **TBD** — CT önerisi **(a)** `feature/scp/mod-0191-port-route-5069`: SafetyStock servisi ve denetleyicileri `main`'de (M-10); MOD-0191 MVP-4'tür, MVP-1 hattının PR'ına binmemeli; hattın `ocelot.json` eki farklı bölgede (`:4195`) |
| S-3 | **Canlı tur ortamı.** Filo Gateway'i (5000) ana checkout'taki MVP-1 hattından (`ee02dfe11`) koşuyor; orada ne rota ne DL-2 var (M-20, M-21). (a) Bekle: rota PR'ı ve DL-2 `main`'e, hat `main`'e girince filo `main` koduyla yeniden başlar, tur o zaman. (b) Geçici: ayrık bir worktree'de DL-2 ucu + rota dalı yerel birleştirilir (commit edilmez), filo Gateway'i kısa bir zaman diliminde durdurulup bu worktree'den 5000'de, SafetyStock 5069'da başlatılır; tur sonunda filo Gateway'i eski haline döner | Beste | **TBD** — CT önerisi **(b)**, Beste'nin vereceği bir zaman diliminde: CCC-5 "ardından DL-2 canlı turu" diyor; (a) iki push/PR/merge turunu bekler (hafta ölçeği olabilir). (b) servis başlatıp durdurmayı içerdiği için ayrıca "başlat" onayı ister |
| S-4 | Canlı turda izinli ve ikinci (onaylayan) kullanıcı hesabı; `safety-stock.*` izinlerinin role verilmesi | Beste | **TBD** — CCC-17 emsali (hesap adı sohbette; kayda e-posta yazılmaz) |
| S-5 | Push / PR: kim açar, birleştirme kimde | Beste; birleştiren Ali (GMG-ERP) | **TBD** — iki küçük commit tek PR önerilir |

## 7. Ek ölçüm notu (M-7)

Tüm uzak dallarda (`refs/remotes/origin`, 544 ref) ve yerel dallarda `localhost:5069` / `127.0.0.1:5069` / `"Port": 5069` aranması: yalnız
M-6'daki üç dosya çıktı (SafetyStock `appsettings.json`, PlanningService `appsettings.json` ve `DemandPlanningServiceCollectionExtensions.cs`);
başka bir servisin 5069'u kendine ayırdığı dal yok. (CT ölçümü 2026-12-07; dal listesi değişirse integration-agent dilim başında `git grep`'i
`origin/main` ve kendi tabanında yeniler.)

## 8. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Bu iş:** `ports.md`, `routes.md` (NET-001; OPTIONS zorunlu, header standardı), `status-reporting-and-evidence`, `dev-runbook`.

**Tahmini boyut:** AGENTS.md 1 satır (+ S-1 ile 2 dosyada 1'er satır/not); `ocelot.json` ~20 satır; 1 test dosyası (~150 satır) + 1 satır küme;
0,5 gün + canlı tur 0,5 gün.
