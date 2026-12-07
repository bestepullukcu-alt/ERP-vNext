# WP-MOD0191-DL1-TG — Emniyet stoku: DL-1 kabulünün test boşlukları (AC-S01, AC-S02, AC-S05, AC-S06, AC-S11), yalnız test

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-4)
Durum: **HAZIR (ready-for-dev) — CT 2026-12-07 (CCC-68): T-3 kapandı (DL-2 CT kabul `618402ef2` + canlı tur 01 `5017a05e1` + SMALL-01 kabul `08f5a0e77`); T-4 dal `feature/scp/mod-0191-dl1-test-gaps` @ `dac914c91` (SMALL-01 kabul edilen ucu), worktree `C:/Users/Ali/erp-vnext-wt-0191-tg` (LF); T-1 yeniden ölçüldü (`origin/main` paket `588c451e…`, onay satır 116). Eski durum:** TASLAK — tek açık başlama kapısı T-3. T-4 ve T-5 KARARLANDI
(2026-12-07, CCC-10 / CCC-11). Kod yok**

**Güncelleme 2026-12-07 (CT, sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`):** CCC-10 (satır 20) —
"DL-2 kodunun üzerine yazılır; PR DL-2 main'e girince" → S-1 = (a), T-4 kararlandı. CCC-11 (satır 21) — "İki taraf birden; XMC-001 onayı:
MOD-0189 test klasörüne yalnız bir yeni test dosyası, üretim kodu değişmez" → S-2 = (b), T-5 kararlandı. Paket sha `origin/main` @ `84b0713e4`'te
yeniden ölçüldü: `588c451e…` (değişmedi). Sıra notu §7.

- **Modül:** MOD-0191 Safety Stock Optimization (supply-chain-execution), servis `Diten.SafetyStockService`, geçici servis **5069** (paket
  künyesi `service_port`), kiracı modülü, MVP-4. Gateway ve `ocelot.json` bu WP'nin kapsamında **değildir**.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md` **r7**, LF sha256
  `588c451e7757fba6153f3c40c7bb51c2a3297d889d8d8586be394629e97ee14a` (CT ölçümü 2026-12-07: `origin/main` @ `fa6b5d517`, 916 satır).
- **Onay:** `origin/main` `execution/approvals/approvals.tsv` **satır 116** — sha `588c451e…ee14a`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP`, 2026-11-27 (bu yolun tek satırı). Not hücresi "onay bekliyor — Ali (GMG-ERP) …" der; satırın
  eylemi `approve`'dur ve WP-MOD0191-DL2 G-2 bunu onay saydı (aynı okuma burada da geçerli; düzeltme gerekip gerekmediği S-5).
- **Kararlar:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-11.md` **PP-1** (DL-1 koşullu kabul; beş test boşluğu);
  `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md` **XX-3** ("Ayrı küçük test işi (yalnız test); DL-2 bu haliyle CT kabulüne
  gider. İş notunu CT yazar."). İkisi de `main`'de. DL-1 kabul kaydı: `docs/records/acceptance-reports/2026-12/mvp4-mod0191-dl1-01/CT-DISPOSITION.md`
  (yalnız CT zincirinde, `main`'de değil) — "Koşullar" 1-5 ve kabul tablosunun "Açık parça" sütunu bu WP'nin kaynağıdır.
- **Kapsam özeti:** PP-1'in beş koşulunu kapatan **testler**; üretim kodu değişmez. AC-S07 / S08 / S09 kapsam dışıdır (DL-1'de ölçülemez, paket
  §18 B). AC-S02'nin "kapsam daralınca" parçası ve AC-S11'in "sözleşme onayı" parçası da kapsam dışıdır (gerçek Platform yetkili şirket kümesi ve
  sözleşme onayı ister — CT-DISPOSITION "Sonraki dilimlere bağlı").
- **Kanıt seviyesi:** E4 (gerçek loopback replica set; paket §22 DL-1 satırı).
- **Yetki sırası:** paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

Bu belge kod, commit, push, PR ya da dağıtım izni değildir.

Önek: `S = services/Diten.SafetyStockService/src/Diten.SafetyStockService.`, `R = services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Read.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

CT ölçümü 2026-12-07; `origin/main` @ `fa6b5d517`; DL-2 dalı `feature/scp/mod-0191-dl2-activation-migration` @ `4eb67cd8d` (taban `600d5ec27`).

1. **T-1 — Paket sha'sı ve onay satırı.** `git show HEAD:<paket> | tr -d '\r' | sha256sum` → `588c451e…ee14a`; `approvals.tsv`'de bu yolun son
   satırı aynı sha + `approve`. Farklıysa **dur**. CT ölçümü (`origin/main`): **karşılandı**.
2. **T-2 — Kararlar.** PP-1 ve XX-3 `main`'de. **Karşılandı.**
3. **T-3 — MOD-0191 DL-2 CT kabulü** yazılmış olmalı (kabul kaydının yolu CT tarafından verilir). Bugün DL-2 kodu teslim edildi
   (`8c3717457` üretim, `4eb67cd8d` test), CT kabulü **ayrı bir oturumda sürüyor** — **açık**. Gerekçe: bu iş DL-2'nin değiştirdiği dosyaların
   (`S Persistence/ManualQuantityMongoStore.cs` +623/−87, `R ManualQuantityMongoTests.cs`, `R PolicyMutationMongoTests.cs`, `R WriteHttpTests.cs`,
   `R ManualQuantityHttpTests.cs`) davranışını ölçer; kabul edilmemiş bir tabana test yazılmaz.
   **Ölçüm 2026-12-07 (bu WP yazılırken):** DL-2 dalında CT kabul kaydı commit'i görüldü — `50f3a9c20` (2026-12-07 10:05,
   `docs/records/audits/2026-12/mod-0191-dl2/ct-kabul-01.md`, **KABUL — KOŞULLU**; Calculation 34/0, PolicyState 18/0, Read 88/0, atlanan 0;
   mimari 232/0; koşullar: canlı tur ölçülemez, WP-MOD0191-DL2 §1 kabul kapıları). Kayıt bu CT zincirinde değil, yalnız DL-2 dalında. CT kapıyı,
   kaydı teyit edip tabanı (S-1, S-3) yazarak kapatır; o zamana dek T-3 **açık** sayılır.
   **Durum 2026-12-07 (güncelleme):** DL-2 CT kabulü başka bir CT oturumunda şu an ölçülüyor — **açık**. **Kabul kaydı gelince** CT: (1) kaydın
   yolunu ve commit'ini buraya yazar, (2) kabulün getirdiği düzeltme commit'i varsa tabanı o commit yapar (S-3), (3) T-3'ü kapatır. O zamana dek kod yok.
4. **T-4 — Dal tabanı (S-1).** **KARARLANDI (CCC-10, 2026-12-07):** taban **DL-2 kodu** — DL-2 dalının CT'nin kabul ettiği ucu
   (bugün `4eb67cd8d` geliştirici ucu / `50f3a9c20` CT kayıt commit'i; kabulle düzeltme commit'i gelirse o, S-3). CT, T-3 kapanınca
   `feature/scp/mod-0191-dl1-test-gaps` dalını bu uçtan açar; geliştirici dal açmaz. **PR, DL-2 PR'ı `main`'e girdikten sonra** açılır
   (push / PR yine Beste'nin açık onayıyla). §7 sıra notundaki öneri kabul edilirse taban, WP-MOD0191-SMALL-01'in kabul edilen ucu olur
   (o da DL-2 üzerindedir; CCC-10 ile çelişmez).
5. **T-5 — AC-S11 tüketici yarısı (S-2, XMC-001).** **KARARLANDI (CCC-11, 2026-12-07):** **iki taraf birden** (seçenek b). XMC-001 onayı yalnız
   şudur: MOD-0189 (PlanningService) test klasörü `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/` altına **tek yeni
   test dosyası** — `SafetyStockReadContractConsumerTests.cs` (ad bağlayıcı değil, ama tek dosya bağlayıcıdır; `origin/main` `84b0713e4`'te bu
   klasörde `safety` geçen dosya yok, ölçüldü). Test edilen tüketici `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/SafetyStockQuantityReader.cs:9`
   (`public sealed class SafetyStockQuantityReader`); emsal `…Cycles.Tests/MrpUpstreamReaderTests.cs:104-165`
   (`SafetyStockReader_ForwardsScopeAndReadsVersionedEffectiveQuantity`, `:105`). **Üretim kodu değişmez** (PlanningService `src/**`, var olan
   testler, `.csproj` — csproj'a dokunmak gerekirse **dur**, CT'ye yaz; XMC onayı yalnız tek yeni dosyadır).
6. **T-6 — Ortam.** Ana checkout'ta (`C:\Users\Ali\erp-vnext`) derleme / test **yok**; derleme, test ve sabotaj **ayrık LF worktree**'de
   (`git -c core.autocrlf=false worktree add --detach …`; kanıt `git ls-files --eol` örneğinde `w/lf`). Gerçek Mongo: `MOD0191_TEST_MONGO_URI`
   boşsa takım `DITEN_TEST_MONGOD` (`C:\Program Files\MongoDB\Server\9.0\bin\mongod.exe`) ile kendi `rs-mod0191` replica set'ini açar
   (`R PolicyMutationMongoTests.cs:13-30`; DL-2'de bağlantı `127.0.0.1`, port 27022–49151 iddiası — `4eb67cd8d` `:191-192`). **27017–27021 kullanılmaz**;
   paylaşılan geliştirme Mongo'suna hiçbir test bağlanmaz. `WebApplicationFactory<Program>` kullanan her yeni test, istek göndermeden önce servisin
   gerçekten bu test replica set'ine bağlandığını iddia eder (bağlantı dizesi loopback + port aralığı); boş ya da başka adres → test **kırmızı**
   (atlanmaz). Aynı anda tek test koşusu.
7. **T-7 — Dilim başı taban koşusu** (§4.3) koşulmadan test yazılmaz; taban kırmızıları adıyla rapora, aynı gün tabanda ölçülerek ayrılır.
8. **T-8 — Oku (satır numaralarıyla):** paket §16 AC-S01…AC-S11 (satır 433-443), §18 B (554-562), §22 DL-1 satırı; CT-DISPOSITION kabul tablosu
   ve "Koşullar"; WP-MOD0191-DL2 §1, §2 (DL-2'nin değiştirdiği davranış: etkinleştirme, K1 geçişi, effective okumada `Active` ve geçiş belgesi).

## 1. Kapsam — yalnız test

### 1.1 İşler (PP-1 koşulları 1-5)

| # | AC | Boşluk (CT-DISPOSITION) | Bu işte yazılacak test |
|---|---|---|---|
| G-1 | AC-S01 | contract testi yok; tarama (K-3) koşulmadı | **Yabancı yazıcı yok sözleşme testi:** (a) gerçek replica set'te r1 + DL-2 komutlarının hepsi (oluştur, revize, gönder, onayla, reddet; manuel miktar oluştur / gönder / onayla; etkinleştir) koşulur; ardından veritabanındaki koleksiyon adları **izinli küme**ye eşit ya da altkümesidir — küme `S Persistence/SafetyStockMongoContext.cs`'teki sekiz ad (`4eb67cd8d` `:17-24`: altı `mod0191_*` + `safety_stock_migrations`, `manual_quantity_migration_holds`), testte sabit liste olarak değil, bağlamın `IMongoCollection` özelliklerinden **yansıtmayla** okunur; (b) aynı koşuda servisin bütün dış HTTP istemcileri kayıt tutan bir işleyiciyle sarılır: giden istekler yalnız `GET` ve yalnız MDM şirket doğrulayıcısı ile Product Master birim okuyucusuna gider (`S Api/Program.cs` `4eb67cd8d` `:100-112`); stok bakiyesi, tahmin, MRP önerisi, satın alma siparişi adresine hiçbir istek ve hiçbir yazma fiili (`POST/PUT/PATCH/DELETE`) yoktur. Inventory istemcisi bugün yoktur; bu durumda paketin "inventory erişimi yalnız availability read" cümlesi "hiç inventory isteği yok" olarak ölçülür ve rapora öyle yazılır |
| G-2 | AC-S02 | işleyici düzeyi (taklit depo) ve tek şirketli Mongo testi var; gerçek depoda iki kiracı yok | **İki kiracı × iki şirket, gerçek depo:** dört kapsamda (T1/LE1, T1/LE2, T2/LE1, T2/LE2 — LE kimlikleri iki kiracıda aynı GUID'le de denenir) politika, revision ve manuel miktar tohumlanır (komutlarla, doğrudan belge yazmadan); her kapsamdan öteki üçünün kaydına okuma (liste / tekil / effective) → 404 ya da boş, yazma (gönder / onayla / etkinleştir) → 404 ve **sıfır etki** (kayıt, iz, alındı belge sayısı önce = sonra). Okuma ve yazma, mağaza düzeyinde (gerçek `ManualQuantityMongoStore`, `MongoPolicyMutationStore`, `MongoPolicyReadStore`) ve en az bir okuma + bir yazma HTTP üzerinden (T-6 korumalı host) |
| G-3 | AC-S05 | gerekçe zorunluluğu kodda (`main` `ManualQuantityMongoStore.cs:21`; DL-2'de `:33`), testi yok | **Gerekçesiz manuel miktar:** `Reason` = `null`, `""`, `"   "` için oluşturma → ret (HTTP'de paketin/uçun bugünkü kodu; mağazada `Invalid`); manuel miktar, iz ve alındı koleksiyonlarında belge sayısı önce = sonra. Ayrıca gerekçeli oluşturmanın izinde gerekçe, aktör, zaman ve revision alanlarının dolu olduğu (paket AC-S05 "görünür" cümlesinin veri yarısı; ekran yarısı DL-6) |
| G-4 | AC-S06 | depo düzeyi Conflict ve eşzamanlı oluşturma var; uçtan uca HTTP 409 yok | **Uçtan uca 409 (T-6 korumalı host + gerçek replica set):** (a) politika revizyonu bayat `ExpectedVersion` ile → **409**; (b) manuel miktar gönder / onayla bayat sürümle → **409**; (c) aynı kaydı iki istemci aynı sürümle eşzamanlı onaylar → tam biri 200, öteki 409; her vakada iş kaydı, iz ve alındı belge sayıları ile kaydın `Version`'ı önce = sonra (kaybeden için); (d) iş sürümü (`revision` numarası) ile teknik `Version`'ın ayrı ilerlediği bir vaka (409 sonrası iş sürümü değişmez) |
| G-5 | AC-S11 | üretici tarafı effective okuma var; iki taraflı test yok | **Üretici yarısı (her iki seçenekte):** gerçek replica set'te `Active` kayıt için effective ucun **gerçek** yanıtı `services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.1.openapi.yaml` şemasına karşı doğrulanır (alan adları, tipler, zorunlular; `source = Manual`); `Approved`-yalnız → 404, bütünlüğü bozuk → 503 (DL-2 semantiği). **Tüketici yarısı (CCC-11: bu işte, seçenek b):** (a) seçeneği artık yok; MOD-0189 test klasörüne tek yeni dosya: aynı yaml'daki örnek yanıt `SafetyStockQuantityReader`'a verilir → `Found`, 404 → `NotFound`, 503 → `Unavailable` (emsal `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/MrpUpstreamReaderTests.cs:104-165`, `main` `fa6b5d517`); örnek tek kaynaktan (yaml) okunur, iki tarafta kopyası tutulmaz |

### 1.2 İzinli dosyalar

- `R` altında **yalnız yeni** test dosyaları (önerilen adlar, bağlamaz): `ForeignWriterContractTests.cs` (G-1), `TwoTenantIsolationMongoTests.cs` (G-2),
  `ManualQuantityReasonRequiredTests.cs` (G-3), `ConflictEndToEndHttpTests.cs` (G-4), `EffectiveReadProducerContractTests.cs` (G-5).
  Ortak yardımcı gerekiyorsa yalnız yeni bir dosyada (ör. `Dl1GapTestHost.cs`).
- Read.Tests `.csproj`'una yalnız gerekiyorsa YAML / şema doğrulama için **test** paketi referansı (sürüm sabit, depoda başka projede kullanılan
  bir paket tercih edilir) — eklenirse gerekçe rapora.
- S-2 = (b) **kararlandı (CCC-11)**: `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/` altında **tek yeni** dosya
  (`SafetyStockReadContractConsumerTests.cs`), T-5.

**Değişmez (bağlayıcı):** `services/Diten.SafetyStockService/src/**` (üretim kodu tamamen); var olan test dosyaları (`R ManualQuantityMongoTests.cs`,
`PolicyMutationMongoTests.cs`, `WriteHttpTests.cs`, `ManualQuantityHttpTests.cs`, `ManualQuantityK1TestKit.cs`, DL-2'nin yeni test dosyaları —
yeni testler onların yardımcılarını **kullanabilir**, değiştiremez); sözleşme taslakları (`contracts/drafts/**`); PlanningService üretim kodu ve
var olan testleri; `tests/architecture/**`; `frontend/**`; `gateway/**`, `ocelot.json`; `.antigravity/**`; Building.Blocks.

**Üretim hatası:** bir test üretim hatası gösterirse iş **durur**, kanıtla CT'ye yazılır; bu işte üretim kodu düzeltilmez.
**XMC-001:** MOD-0189 (PlanningService) için yalnız tek yeni test dosyası — onay CCC-11 (2026-12-07), T-5.

### 1.3 Kapsam dışı

AC-S07, AC-S08, AC-S09 (paket §18 B); AC-S02 "kapsam daralınca" (gerçek Platform yetkili şirket kümesi; bugün `MdmOnlyLegalEntityScopeReader`);
AC-S11 sözleşme onayı ve canlı entegrasyon (§18 B dördüncü madde); BL-501; DL-3…DL-8 işleri; ekran; dev'e dağıtım.

## 2. Sabotaj (hepsi **üretim koduna**; ayrık worktree; commit'e girmez)

Her biri: değişiklik → kırmızı test adı + çıktı özeti → **bayt-eşit geri al** (dosyanın LF sha256'sı önce = sonra) → yeşil; `git status` temiz.
Satır numaraları DL-2 ucu `4eb67cd8d`'dendir; seçilen tabanda **yeniden ölçülür**. Testin kendi kopyasını bozmak sabotaj sayılmaz (Çekirdek 10).

| # | Üretim yeri | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| TG-S1 | `S Persistence/ManualQuantityMongoStore.cs` (oluşturma işlemi) | aynı işlemde yeni bir `inventory_balances` koleksiyonuna belge | G-1 (a) |
| TG-S2 | `S Persistence/SafetyStockMongoContext.cs:17-24` | yeni dokuzuncu koleksiyon özelliği (ör. `mrp_proposals`) ve bir komutta ona yazım | G-1 (a) |
| TG-S3 | bir komut işleyicisi | Product Master istemcisiyle aynı adrese `POST` | G-1 (b) |
| TG-S4 | `ManualQuantityMongoStore.cs:67-68` | politika aramasından `TenantId` koşulu çıkarılır | G-2 |
| TG-S5 | aynı yer | `LegalEntityId` koşulu çıkarılır | G-2 |
| TG-S6 | politika okuma deposu (`MongoPolicyReadStore`) liste süzgeci | `TenantId` koşulu çıkarılır | G-2 (okuma kolu) |
| TG-S7 | `ManualQuantityMongoStore.cs:33` | `string.IsNullOrWhiteSpace(command.Reason)` koşulu çıkarılır (gerekçe başka bir katmanda da reddediliyorsa — doğrulayıcı / sözleşme — o katman da **ayrı** sabotajla ölçülür ve rapora yazılır) | G-3 |
| TG-S8 | `ManualQuantityMongoStore.cs:151-152` (ve `:307-308`) | `p.Version == policy.Version` koşulu çıkarılır | G-4 (c) |
| TG-S9 | `S Api/Controllers/ManualQuantityController.cs:95` | `Conflict` → `Ok` eşlemesi | G-4 (b) |
| TG-S10 | `S Api/Controllers/SafetyStockCommandController.cs:71` | `Conflict` → `StatusCode(500)` | G-4 (a) |
| TG-S11 | effective yanıt modeli | `recordVersion` alanı `version` olarak yeniden adlandırılır | G-5 üretici yarısı ve tüketici yarısı (CCC-11) |

## 3. AC → kanıt

| AC | Kanıt |
|---|---|
| AC-S01 (PP-1 koşul 1) | G-1 yeşil; TG-S1…TG-S3 kırmızı → geri al → yeşil |
| AC-S02 (koşul 2) | G-2 yeşil (dört kapsam, okuma + yazma, mağaza + HTTP); TG-S4…TG-S6 |
| AC-S05 (koşul 3) | G-3 yeşil (üç boş gerekçe biçimi, sıfır etki); TG-S7 |
| AC-S06 (koşul 4) | G-4 (a)…(d) yeşil; TG-S8…TG-S10 |
| AC-S11 (koşul 5) | G-5 üretici yeşil + tüketici yarısı yeşil (CCC-11: iki taraf); TG-S11 her iki yarıda kırmızı |

## 4. Kurallar ve ölçüm

### 4.1 Kurallar

- **Kiracı (Çekirdek 2):** her test kendi rastgele kiracı / şirket kimlikleriyle; kiracılar arası erişim 404. Sabit kiracı yok.
- **Yetki / dil / ekran / denetim:** değişmez (yalnız test). Testler var olan izin anahtarlarıyla JWT üretir (emsal `R WriteHttpTests.cs:20` `TestJwtSecret`).
- **Saat:** zamana bağlı vakalarda DL-2'nin `ManualClock`'u (`R ManualQuantityK1TestKit.cs:12`) ya da `TimeProvider`; gerçek saate bağlı test yok.
- **Git (GIT-002):** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; hook / imza atlanmaz; yıkıcı komut yok. Yerel commit serbest,
  ileti `test(sce): MOD-0191 DL-1 gaps — …`. **Push ve PR yok** — Beste'nin açık onayıyla; push öncesi tabanın son hali birleştirilir (merge commit).
- **Commit sırası (öneri):** G-3 → G-4 → G-2 → G-1 → G-5 (küçükten büyüğe); her commit derlenir, takım yeni kırmızısız.

### 4.2 Teslim raporu

1. T-1 (sha + satır), seçilen taban (S-1) ve `git merge-base --is-ancestor <DL-2 kabul edilen commit> HEAD` çıktısı; dal adı.
2. Ortam: mongod yolu / sürümü, port, replica set adı, değişken adları (değer değil), worktree yolları ve LF kanıtı.
3. Commit listesi (SHA + ileti); `git diff --stat <taban>..<son>` (yalnız §1.2 dosyaları).
4. Takım sayıları başta / sonda: Calculation, PolicyState, Read ve PlanningService Cycles (CCC-11) — geçen / kalan / **atlanan** (atlanan Mongo testiyle kabul yok).
5. AC tablosu (§3) test adlarıyla; G-1 (b)'de görülen giden isteklerin listesi (yöntem + hedef).
6. Sabotaj tablosu TG-S1…TG-S11 (+ TG-S7'nin ek katmanları): dosya:satır, değişiklik, kırmızı test + çıktı özeti, geri alma sha256, yeşil.
7. Üretim hatası gözlemi, XMC-001 bulguları, açık sorular.

### 4.3 Ölçüm komutları (filtresiz; en fazla 2 tam koşu: başta + sonda)

- `dotnet test services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Calculation.Tests`, `…PolicyState.Tests`, `…Read.Tests`
  (`--logger trx`; çıktı dosyaya, boruya verilmez). CT'nin DL-1 tabanı: 34 / 18 / 46 (`9ecce653c`); DL-2 CT kabulü `4eb67cd8d`'de 34 / 18 / 88, atlanan 0 (`50f3a9c20` kaydı) — başta yeniden ölçülür.
- CCC-11 gereği ayrıca `dotnet test services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests` başta ve sonda (yalnız yeni dosya eklendiği
  için öteki sayılar aynı kalmalı; `MOD0188_TEST_MONGO_URI` tarifi WP-MOD0188-DL3 §0 K-6).
- Kapsam kanıtı: `git diff --name-only <taban>..<son>`; `git diff --stat <taban>..<son> -- services/Diten.SafetyStockService/src` **boş**.

## 5. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| S-1 | **Dal tabanı.** (a) DL-2 dalının CT'nin kabul ettiği ucundan (`4eb67cd8d` ya da kabulle gelen düzeltme commit'i) yığılmış kısa dal; PR, DL-2 PR'ı `main`'e girdikten sonra açılır. (b) `origin/main`'den kısa dal (AA-12 deseni), bugün. (c) DL-2 `main`'e girene kadar beklemek, sonra `origin/main`'den | Beste | **KARARLANDI — (a)** (CCC-10, 2026-12-07; T-4). Önceki CT gerekçesi: testlerin ölçtüğü davranış DL-2'de değişti (effective okuma `Active` + geçiş belgesi; onay anı çakışma denetimi kalktı; gerekçe denetimi `:21` → `:33`; iki yeni koleksiyon). (b)'de testler r1 davranışına yazılır, DL-2 birleşince kırılır ve yeniden yazılır; üstelik DL-2'nin değiştirdiği dosyalarla çakışma riski. (c) güvenli ama DL-2'nin push / PR / birleştirme turunu bekler (gün değil hafta ölçeği olabilir). Önerilen dal adı `feature/scp/mod-0191-dl1-test-gaps` |
| S-2 | **AC-S11'in tüketici yarısı.** (a) Bu işte yalnız üretici yarısı; tüketici yarısı DL-4'te (AC-S33, v1.2 iki taraflı testi — paket zaten orada planlıyor); PP-1 koşul 5 DL-4'e kadar açık kalır. (b) Bu işte iki yarı: MOD-0189'un (PlanningService) test klasörüne tek yeni dosya — XMC-001, MOD-0189 paketinde insan sahip "TBD" | Beste | **KARARLANDI — (b)** (CCC-11, 2026-12-07; T-5; dosya `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/SafetyStockReadContractConsumerTests.cs`). Önceki CT gerekçesi: XX-3 bu işi beş koşulu kapatmak için açtı; maliyet tek yeni test dosyası, üretim kodu yok; MOD-0189 DL-2 ile dosya çakışması yok (yeni dosya). Onay XMC-001 kaydı olarak yazılır |
| S-3 | DL-2 CT kabulü bir düzeltme commit'i getirirse taban o commit olur mu? | CT | evet — T-3 kapanırken CT tabanı yazar |
| S-4 | Push / PR: kim açar, birleştirme kimde (merge commit) | Beste; birleştiren Ali (GMG-ERP) | **TBD** — RR-3 deseni önerisi |
| S-5 | `approvals.tsv:116` not hücresi "onay bekliyor" diyor, eylem `approve` | CT / Ali | bu işi bekletmez (DL-2 G-2 aynı okumayı yaptı); not düzeltmesi ayrı kayıt işi |

## 6. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Test / kanıt:** `status-reporting-and-evidence`, `dev-runbook`; sözleşme: `api-conventions` (yalnız okunur).

**Tahmini boyut:** 5 yeni test dosyası (+ isteğe bağlı 1 yardımcı, + 1 PlanningService dosyası — CCC-11); ~600–900 satır test; 1,5–2 gün
(G-2 ve G-4 gerçek replica set + HTTP host kurulumu işin çoğu; 11+ sabotaj).

## 7. Sıra notu — MOD-0191'in üç açık işi (CT kod kuyruğu tek)

CT kod kuyruğu tektir: aynı anda tek geliştirme işi, tek test koşusu (Read takımı ve Gateway takımı aynı makinede sırayla). Önerilen sıra
(CT önerisi, 2026-12-07; Beste değiştirebilir):

| Sıra | İş | Taban | Neden bu sırada |
|---|---|---|---|
| 1 | `WP-MOD0191-PORT-ROUTE-01-safety-stock-5069-gateway.md` (a) §3 satırı + (b) rota + (c) gateway testleri | `origin/main` (öneri, o WP S-2) | T-3'e bağlı değil; SafetyStock kodu değişmez, ayrı proje (Gateway) — Read takımıyla çakışmaz; DL-2 kabulünün tek ölçülemeyen koşulunu (canlı tur) açar. (d) canlı turu DL-2 kodu + rota birlikte çalışınca, o WP S-3 kararına göre |
| 2 | `WP-MOD0191-SMALL-01-timeprovider-and-temp-residue.md` | DL-2'nin kabul edilen ucu (öneri, o WP S-1) | En küçük iş (~0,5 gün). (b) parçası `%TEMP%` kalıntısını (bugün 30 dizin, 7,3 GB) kapatır — bu iş çok sayıda Mongo koşusu yapacağı için önce o düzelmeli; (a) parçası `MongoPolicyMutationStore`'a saat verir, G-2 / G-4 testleri bu depoyu kullanır |
| 3 | Bu WP (DL-1 test boşlukları) | SMALL-01'in kabul edilen ucu (DL-2 üzerinde; CCC-10 ile uyumlu); SMALL-01 gecikirse DL-2'nin kabul edilen ucu | En büyük iş (1,5–2 gün); T-3 kapanmadan başlayamaz. Yeni testler SMALL-01'in saat parametresini kullanabilir |

2 ve 3 ikisi de **T-3'e (DL-2 CT kabul kaydı)** bağlıdır; kayıt gelene kadar yalnız 1 ilerler. PR sırası: DL-2 → SMALL-01 → bu WP (her biri
`main`'e girdikten sonra bir sonrakinin PR'ı); port/rota PR'ı bunlardan bağımsızdır. Push / PR her adımda Beste'nin açık onayıyla.
