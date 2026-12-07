# WP-0182-DL3 — MOD-0182 Barkod / RFID DL-3: WMS işlemlerine okutma bağı (`scanRef` kapısı)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Künye: **HAZIR** · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-5)
Durum: **HAZIR — sahip kararları VERİLDİ (2026-12-07, `ct-owner-decisions-2026-12-07-01.md` CCC-33…CCC-39, CCC-69, CCC-72); sözleşme ek
sürümleri CT tarafından donduruldu: dondurma commit B `0b96f7b0c` (dal `docs/ct/wms-count-contract-freeze-01`, A `b0e7ea18e` üstünde).
G-8 KAPALI (CCC-78: dondurma hatta `584b66be2`; 0181 DL-7 de hatta `b47e216bf`). Kuyruk: CCC-81 (aynı anda iki kod işi, farklı servis) ile 0190 DL-4 SupplyChain'de P4 ile çakıştığı için **0182 DL-3 öne alındı** (CT, 2026-12-07). Dal hattın ucundan `b47e216bf` kesilir. Öneksiz `scanRef` (okutma zorunlu depo) → 422 `BARCODE_SESSION_INVALID` (CCC-79).** Bu WP
kod, commit, push, PR ya da `.antigravity/**` değişikliği izni değildir.

**Sahip kararları (Beste, 2026-12-07 — tümü CT önerisiyle):** G-3 / X-2 → onay, `PutawayPostingEngine` isteğe bağlı portu dahil (CCC-33);
G-4 / X-3 → onay, r9 metniyle (CCC-34); G-5 / X-14 → (a) "barkod modülünden ödünç" bölümü, sözleşme testleri genişler, dondurma CT'de dilimden
önce (CCC-35); sürüm numarası → (a) önce donan sıradakini alır (CCC-36) — **sayım tarafı CCC-69 ile düzeltildi: WMS-COUNT-BUNDLE 1.3.0 MOD-0181
D-26'nındır (dondurma commit A `b0e7ea18e`), MOD-0182 DL-3'ün sayım tarafı 1.4.0; WMS-BUNDLE 1.4.0 aynı**; Web → (a) + (b), 7 dil (CCC-37);
sıra → DL-3, DL-5'ten önce (CCC-38); X-5 → onay (CCC-39); dal → iş başına kısa dal (CCC-72). XMC-001 onayı bu kararlarla MOD-0178 / MOD-0181
dosyaları için verilmiştir (§4 tablosu).

- Modül: **MOD-0182 — Barcode/RFID**, servis `Diten.InventoryService` (5067); Web 5001 yalnız Gateway 5000 üzerinden; kiracı modülü (7 dil).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0182-barcode-rfid.md` **r9**, LF sha256
  `6838d3973246347770f424dd7fc3d75b476dc19f0ea5b00a43cc9403eef0d05d` (CT ölçümü 2026-12-07: MVP-1 hattı `ee02dfe11` ve bu CT zinciri aynı).
  r9 onay satırı `origin/main:execution/approvals/approvals.tsv:110` (onaylayan Ali / `GMG-ERP`, 2026-11-14).
- **Neden DL-3:** paket sırası `DL-1 → DL-2 ve DL-4 → DL-5 (FU07 kapısı) → DL-3 → DL-6 → DL-7; DL-8 her an` (paket `:2096`). DL-1, DL-2, DL-4
  (+ FIX-01) bitti (`CT-QUEUE.tsv:19`; `ct-owner-decisions-2026-12-04-02.md:18`). DL-5'in kapısı MOD-0290-FU07 DL-1'in `main`'de olmasıdır
  (paket `:2091`); CT ölçümü 2026-12-07: PR #498 (`b30aa12b2`, `chore/ct/mdm-ct-02`, MDM-FU07-DL1 — `Gs1CompanyPrefixesController`,
  `ProductIdentifiersController`) **`main`'e birleşti**, ama MVP-1 hattında (`ee02dfe11`) ve dondurma dalında **yok** — DL-5 kapısı `main` tarafında
  kapandı, hatta henüz değil. DL-3 GTIN'e bağlı değildir: paket `:2089` "öneri: DL-5'ten sonra" der, ama r9 F-5 (GTIN'siz SKU uyarısı geçerli
  adım, paket `:830-836`) DL-3'ü DL-5'siz çalışır kılar → sahip DL-3'ü DL-5'ten önce başlattı (CCC-38).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

`INV` = `services/Diten.InventoryService/src/Diten.InventoryService.`, `INVT` = `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`.
Kod satırları MVP-1 hattı `ee02dfe11`'de ölçüldü (2026-12-07); çıkarımlar **[Ç]** ile işaretli.

## 0. Başlamadan

1. **Dal (CCC-72 — iş başına kısa dal).** `feature/sce/mod-0182-dl3-scan-binding`, dondurma dalı `docs/ct/wms-count-contract-freeze-01`'in
   ucundan (bugün `0b96f7b0c`; o tarihte CT başka bir uç verdiyse o uç). Ana checkout'u `dotnet watch` filosu kilitler — ayrık worktree:
   `git -c core.autocrlf=false worktree add -b feature/sce/mod-0182-dl3-scan-binding ..\erp-vnext-wt-0182-dl3 docs/ct/wms-count-contract-freeze-01`,
   ardından `git config core.autocrlf false`. Doğrula: `git merge-base --is-ancestor 0b96f7b0c HEAD` → 0 (B); değilse **dur**. Kuyrukta önce gelen
   0181 DL-7 (CCC-70) aynı dondurma dalından ayrı dal açar; DL-3 başlarken DL-7'nin hatta girip girmediği CT'ye sorulur (paylaşılan dosya yok [Ç]).
2. **Paket sha'sı:** `tr -d '\r' < <paket> | sha256sum` → `6838d397…05d`; raporun ilk satırı. Farklıysa **dur**.
3. **Başlama kapıları:**

   | # | Kapı | Durum (CT, 2026-12-07) |
   |---|---|---|
   | G-1 | Paket onayı r9 `main`'de | **kapalı** — `approvals.tsv:110` |
   | G-2 | Q-9 (okutma zorunluluğu depo başına, varsayılan kapalı) | **kapalı** — karar 03 (paket `:398`) |
   | G-3 | **X-2** sahip onayı, **r9 metniyle** (MOD-0178 onay davranışı) | **kapalı** — CCC-33 (`ct-owner-decisions-2026-12-07-01.md:43`), `PutawayPostingEngine` portu dahil |
   | G-4 | **X-3** sahip onayı, r9 metniyle (MOD-0181 sayım girişi / bulunan satır) | **kapalı** — CCC-34 (`:44`) |
   | G-5 | **X-14** sahip onayı + **CT dondurma adımı** (WMS-BUNDLE / WMS-COUNT-BUNDLE ek sürümleri) **dilim başından önce** commit'te | **kapalı** — onay CCC-35 / CCC-36 / CCC-69 (`:45`, `:46`, `:79`); **dondurma commit B `0b96f7b0c`** (WMS-BUNDLE 1.3.0 → 1.4.0, WMS-COUNT-BUNDLE 1.3.0 → 1.4.0; §3) |
   | G-6 | D-1 (sürüm numarası), D-2 (Web kapsamı), D-3 (DL-5'ten önce başlama) | **kapalı** — D-1 CCC-36 + CCC-69 (WMS 1.4.0, COUNT 1.4.0), D-2 = (a) + (b) CCC-37, D-3 CCC-38 (§7) |
   | G-7 | X-6, X-12 | **değişmez** — DL-3 0182 komutu ve servis ucu eklemez (paket `:2089` seam sütunu) |
   | G-8 | Dondurma dalı (A `b0e7ea18e` + B `0b96f7b0c`) hatta / `main`'de; kuyruk sırası | **kapalı** — hat `584b66be2` (CCC-78); sıra CCC-81 |

4. **`<dilim-başı>`** = dondurma commit B `0b96f7b0c`'den **sonraki** ilk commit (G-5). AC-41'in `git diff` aralığı bu commit'ten başlar (§3 son madde).
5. **Dilim başında ölçülecek sayaçlar** (değişmemeleri beklenir; satırın kendisine atıf):

   | Sayaç | Dosya / satır (`ee02dfe11`) | Bugün | DL-3 |
   |---|---|---|---|
   | Gateway uç sayısı (X-12) | `gateway/Diten.ApiGateway.Tests/Mod0178WarehouseRouteTests.cs:139` `Assert.Equal(141, endpoints.Count)` | 141 | **0** |
   | Merkezi denetim yazma komutu (X-6 (a)) | `INVT/CentralAudit/CentralAuditDeclarationTests.cs:76` `Assert.Equal(156, WriteCommands.Length)` | 156 | **0** |
   | İşlem çağrı yeri (X-6 (b)) | aynı dosya `:159` `Assert.Equal(17, seen)` | 17 | **0** — bağlama 0178 / 0181'in kendi işlemine katılır; yeni `WithTransactionAsync(` açılırsa **dur** |
   | 0182 koleksiyon listesi (X-5) | `INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs` 0182 vakası | 10 ad | + `wms_barcode_session_bindings` — **X-5 teyit edildi (CCC-39, `:49`)** |

6. **Ortam:** aynı anda tek InventoryService takımı; `INVENTORY_TEST_MONGO` boş, 27017 yok, `DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"`;
   `dotnet test` çıktısını boruya verme (dosyaya yönlendir).
7. **Paketi oku (özet yetmez):** §2.3 (`:238-257`), §3 `ScanSessionBinding` (`:270`, `:289`), §4.4 (`:389-400`), §4.5 (`:402-404`), §4.10 oturum
   index'i (`:432`), §5.1 X-2 / X-3 / X-14 (`:493`, `:494`, `:506`) ve bekçi kuralı (`:508-511`), §8.3 F-4 (`:692-699`), §8.4 (`:704-717`),
   **§8.7 bütünüyle (`:814-857`)**, §8.15 (`:953-969`), §13 DL-3 satırları (`:1110-1151`), §16 DL-3 bloğu (`:1434-1506`), §17 (`:1604-1610`,
   `:1634`), §21 (`:2044`), §24 DL-3 satırı (`:2089`). Taslak `docs/analysis/contracts/drafts/scan-bundle-v1-proposal.md:278-280` (ayar eki),
   `:681` (DL-3 kablo eki).

## 1. Kapsam

### 1.1 Paket DL-3 satırı — birebir (paket `:2068`)
"WMS işlemlerine bağlama: MOD-0178 yerleştirme / toplama onayı ve MOD-0181 sayım girişi için `scanRef` kapısı, okutma zorunluluğu ayarı; r9:
`Count` uyarısından sonra `LOT_DATA_MISMATCH` / `SERIAL_DUPLICATE` düzeltmesi (F-4) ve kapıda `PRODUCT_NOT_VERIFIABLE` uyarı istisnası (F-5)".
Kapsadığı bölümler: WMS işlemlerine bağlama, ScanSessionBinding, Okutma olayı ve sunucu doğrulaması, XMC-001, Hata kodları, Failure Path to
Verify, Audited Events. Kanıt seviyesi **L3 + E5**.

### 1.2 Hangi WMS işlemleri etkilenir

| İşlem | Sahip | İşleyici (`ee02dfe11`) | Kapı | Onayın bin'i (bin eşitliği, paket `:836-841`) |
|---|---|---|---|---|
| Yerleştirme onayı (`confirmPutawayTask`) | MOD-0178 | `INV/Application/Features/PutawayTasks/Handlers/CommandHandlers/ConfirmPutawayTaskHandler.cs` (`scanRef` `:37`; gerekçe kuralı `:64`; hedef `:94`) | **evet** + sunucu `deviationReason`'ı (aşılmış `WRONG_LOCATION`) | isteğin `toLocationId`'si |
| Toplama onayı (`confirmPickTask`) | MOD-0178 | `…/PickTasks/Handlers/CommandHandlers/PickTaskCommandHandlers.cs` `ConfirmPickTaskHandler` (`:80`, `scanRef` `:93`) | **evet** (aşım yok — Q-3) | görevin kaynağı `task.FromLocationId` (`:165`) |
| Sayım girişi (`recordCycleCountLine`) | MOD-0181 | `…/CycleCounts/Handlers/CommandHandlers/RecordCountLineHandler.cs` (`scanRef` `:31`; `LocationId` `:56`; işlem `:75`) | **evet**; kör sayım cevabı değişmez | satırın `LocationId`'si |
| Bulunan satır (`addCycleCountLine`) | MOD-0181 | `…/AddCountLineHandler.cs` (`scanRef` `:51`; `input.LocationId` `:56`, `:63`, `:102`) | **evet** | isteğin `locationId`'si — paketin `:93` atfı kaymış, dilim başında yeniden ölçülür |
| **Paketleme** | MOD-0178 | — | **hayır** — 0178 koli uçları `scanRef` almaz; `Pack` bağlamı v1'de yalnız kayıt (paket `:709`); `ScanSessionBinding.TargetKind`'ta paketleme yok (`:402-404`) | — |

### 1.3 Yapılacaklar

**A. 0182'nin kendi kodu:**
- **Ayar (paket §4.4 `:397-398`):** `BarcodeSettings.ScanRequiredWarehouseIds` (uuid[], varsayılan boş, her biri şirketin deposu — değilse 422
  `UNKNOWN_LOCATION`) — bugün kodda yok (`git grep ScanRequired ee02dfe11 -- services` boş). Taslağın DL-3 eki bağlayıcı yapılır: isteğe bağlı
  istek üyesi, gönderilmezse mevcut değer korunur (`scan-bundle-v1-proposal.md:278-280`); ayrı commit, koddan önce; `FROZEN` yok.
- **Kapı portu:** `INV/Application/Features/Barcode/Ports/IScanSessionGate.cs` (paket `:459`) — `ConsumeAsync(sessionId, target{kind, refId,
  lineRef, locationId}, user, session, tx)`; uygulama `INV/Persistence/Barcode/`, oturum okuması `(TenantId, LegalEntityId, SessionId)` kısmi index'i
  (`:432`), yalnız `Find`. Kurallar §8.7 (`:826-845`): onaylayanın kendi olayları; adımların son olayı `Accepted` / aşılmış; **istisna üç kod**
  (`Count`'ta `Warning` `LOT_EXPIRED` / `LOT_RECALLED`; her bağlamda `Warning` `PRODUCT_NOT_VERIFIABLE`); bin eşitliği; `ScanSessionMaxMinutes`;
  harcanmamış. Uygunsa `ScanSessionBinding` (`wms_barcode_session_bindings`, insert-only, `SessionId` tekil) **çağıranın işleminde**.
- **Sunucu gerekçe metni:** "Sorumlu onayı — {sorumlu adı}, {ApprovedAt, UTC}" — `INV/Application/Features/Barcode/Resources/BarcodeText.{en,tr,fr,es,zh,ar,ru}.resx`,
  `Accept-Language`'a göre, 10..1000.
- **F-4 düzeltmesi (paket `:692-699`):** `INV/Application/Features/Barcode/Services/ScanVerifier.cs:148` `Count` uyarısında erken dönüş kaldırılır;
  `LOT_DATA_MISMATCH` (`INV/Domain/Barcode/Rules/ScanContextRules.cs:90`) ve `SERIAL_DUPLICATE` (`ScanVerifier.cs:151-152`) uyarıdan sonra da
  çalışır; `foundStock` yalnız sonuç uyarı ya da `Accepted` ise. 0182'nin kendi kodudur, XMC değil (paket `:2089`).
- **Kayıt (paket `:2044`):** bağlama 0182 komutu değildir; 0178 / 0181 onay komutunun merkezi kaydına enlist olur. Yeni denetim olayı yok.

**B. XMC-001 dokunuşları (G-3 / G-4 / G-5 kapalı — CCC-33…CCC-35; §4):** 0178 / 0181 işleyicilerinde kapı çağrısı; 0178 işleminde bağlama
yeri. Sözleşme ek sürümleri **CT'nin dondurma commit B `0b96f7b0c`'sinde yazıldı** — geliştirici sözleşmelere, fikstürlere ve iki sözleşme test
dosyasına dokunmaz.

**A'ya ek (0182'nin kendi üretim kodu, B'nin bıraktığı iş):** `INV/Domain/Barcode/…/BarcodeErrorCodes.cs`'e (dosya yolu dilim başında ölçülür)
`BARCODE_SESSION_REQUIRED` ve `BARCODE_SESSION_CONSUMED` sabitleri eklenir — B'de yalnız `SessionInvalid` (`BARCODE_SESSION_INVALID`) vardı. İki
sözleşme testindeki `The_borrowed_barcode_codes_are_MOD_0182_codes_and_are_not_copied` bu iki kodu `BarcodeDl3Pending` listesiyle bugün de kabul
eder; sabitler gelince test değişmeden yeşil kalır (test dosyasına dokunulmaz — AC-41). Kodlar `WarehouseErrorCodes` / `CycleCountErrorCodes`'a
**eklenmez** (CCC-35 a; B'nin sabotajı S-B3 bunu kırmızıyla bekler).

**C. Web (D-2 = (a) + (b), CCC-37):** ayar ekranına "okutma zorunlu depolar" alanı — paket §25 `BARCODESETTINGS` "Step1..2 (eşikleri ayarla, okutma zorunlu
depoları seç)" der (`:2109`), ama DL-2'de Step2 "PIN kurallarını ayarlayın" olarak yazıldı (`frontend/Diten.Web/Resources/PageHelpResource.tr.resx:3195-3199`)
ve alan yok (`frontend/Diten.Web/Controllers/BarcodeSettingsController.cs:26` yalnız `scanSessionMaxMinutes`). Ayrıca okutma zorunlu depoda Web'den
okutmasız onay 422 `BARCODE_SESSION_REQUIRED` alır; Web ekranları bilinmeyen kodu genel hatayla gösterir
(`wwwroot/assets/js/Warehouse/PutawayTasks/index.js:218` `Warehouse.Error.Generic` düşüşü) [Ç].

### 1.4 Kapsam dışı
DL-5 (GTIN, SSCC, "Bu nedir?" GTIN yolu), DL-6 (RFID), DL-7 (iz + kanıt paketi), DL-8 (`Mod0182BarcodeRouteTests`). Seri kontrollü SKU'da kısmi
yerleştirme (FU-0178-SERIAL-01, paket `:857`). Paketleme / koli bağlaması. Mobil istemci (mobil ekip, §8.16). Yeni servis ucu, yeni komut, `ocelot.json`.

## 2. X-2 / X-3 / X-14 — ne, neden sahip onayı, CT önerisi

Paket kuralı: "dilim başlamadan sahibinden onay … X-2 / X-3 / X-14 onayı **r9 metniyle**" (`:2081-2083`; `:481` notu "r6 metniyle onay istenmişse
r9 farkıyla yeniden istenir"). Üçünün sahibi merkezdir (MOD-0178, MOD-0181 = Beste). Neden onay: üçü de **başka modülün çalışan davranışını ya da
donmuş sözleşmesini** değiştirir (XMC-001; Çekirdek 9).

### 2.1 X-2 — MOD-0178 yerleştirme / toplama onayı (paket `:493`)
- **Ne:** bugün `scanRef` opak, ≤ 200, doğrulanmaz (`INV/Api/Warehouse/WarehouseRequestReader.cs:318`, `:340` üye listeleri; paketteki `:285`, `:305`
  atfı kaymış). DL-3 sonrası: (1) depo okutma zorunluysa **ya da** `scanRef` `scan-session:` önekliyse (depo ayarından bağımsız) kapı çalışır →
  422 `BARCODE_SESSION_REQUIRED` / `_INVALID` / `_CONSUMED`, onay yazılmaz; (2) ayar kapalı ve önek yoksa bugünkü gibi; (3) yerleştirmede aşılmış
  `WRONG_LOCATION` oturumunda istemci `deviationReason`'ı **yok sayılır**, sunucu metni yazılır; (4) bin eşitliği — okunmayan bine onay 422, ve
  bu 422 400 `REASON_REQUIRED`'dan önce döner; (5) `Warning` `PRODUCT_NOT_VERIFIABLE` geçerli adım.
- **Neden onay:** 0178'in yayımlanmış davranışı değişir (yeni 422'ler, istemci alanının yok sayılması, hata sırası).
- **CT bulgusu (pakette yok):** yerleştirme / toplama onayının yazıldığı işlem işleyicide değil `INV/Application/Features/PutawayTasks/Services/PutawayPostingEngine.cs:367-379`
  `SaveAsync` içindedir (`_tasks.InTransactionAsync`, `:371`). "Bağlama onayla **aynı işlemde**" (AC-42) için bu dosyaya da isteğe bağlı bir port
  eklemek gerekir — 0178'in kendi emsali `IPickTaskCompletion? pickCompletion` (`:80`, `:83`, `:377-378`). X-2 satırı yalnız "onay işleyicileri" der.
- **CT önerisi:** **onay — r9 metniyle, `PutawayPostingEngine.cs`'in eklemeli isteğe bağlı port parametresi adıyla eklenerek.** Gerekçe: kural
  metni r5–r9 boyunca beş kez bağımsız incelendi; davranış yalnız okutma zorunlu depoda ya da önekli `scanRef`'te devreye girer (bugün hiçbir
  istemci bu öneki kullanmıyor, 0178 testleri `"SCAN-0001"` gönderir — paket `:819-821`), yani mevcut kullanıcı akışı değişmez; port deseni 0178'in kendi
  emsalidir ve port verilmezse davranış bugünküyle bayt-eşittir.

### 2.2 X-3 — MOD-0181 sayım girişi ve bulunan satır (paket `:494`)
- **Ne:** X-2'nin (1), (2), (4) kuralları; sapma gerekçesi yok; kör sayım cevabı değişmez. Ek olarak sayım kapısında **süresi geçmiş / geri
  çağrılmış lot uyarısıyla giriş 200** (sayım rafta olanı sayar — r8), GTIN'siz SKU uyarısı geçerli, ama uyarıdan sonra `LOT_DATA_MISMATCH` /
  `SERIAL_DUPLICATE` doğmuşsa 422 (r9 F-4).
- **Neden onay:** 0181'in sayım girişi ve bulunan satır uçları yeni 422'ler döndürür; stok düzeltmesi (COUNT_GAIN / COUNT_LOSS) üreten modüle
  giden girişlerin kuralı değişir.
- **Bağlama yeri:** `RecordCountLineHandler.cs:75` `Repository.InTransactionAsync` lambdası — işleyici dosyasının içinde; ek dosya gerekmez [Ç;
  `AddCountLineHandler`'ın işlem yeri dilim başında ölçülür].
- **CT önerisi:** **onay — r9 metniyle.** Gerekçe: r6 metni `Count` uyarı istisnasını içermiyordu (`:494` sonu); r9 metni sahibin 2026-11-14
  kararlarını (F-4, F-5; `mvp5-wms-ct-owner-decisions-2026-11-13.md:80-83`) birebir taşır; davranış yine yalnız okutma zorunlu depoda / önekli
  `scanRef`'te çalışır.

### 2.3 X-14 — sözleşme ek sürümleri (paket `:506`)
- **Ne:** WMS-BUNDLE ve WMS-COUNT-BUNDLE'a **yalnız eklemeli** yeni sürüm (§3). Yeni istek alanı yok; `scanRef`'in açıklaması, hata kodları ve
  beş kural metni eklenir.
- **Neden onay:** iki dosya da `x-status: FROZEN`, sahibi MOD-0178 / MOD-0181 (`wms-bundle.openapi.yaml:112-114`; `wms-count-bundle.openapi.yaml:91-92`);
  dondurulmuş sözleşmeyi değiştirmek sahip + CT adımıdır. Mobil ekipler bu metne göre istemci yazar.
- **CT bulgusu (pakette yok):** paket "1.1.0" / "1.0.0" der (`:506`) — hat `ee02dfe11`'de **WMS-BUNDLE 1.3.0**, **WMS-COUNT-BUNDLE 1.2.0**
  donmuştu; dondurma dalında artık COUNT 1.3.0 (A `b0e7ea18e`, MOD-0181 D-26) ve **WMS 1.4.0 + COUNT 1.4.0 (B `0b96f7b0c`, bu dilim)**. Dondurma, önceki emsallerde (`2a1ce1c85` WMS 1.3.0; `26e99b0ea` COUNT 1.2.0) şu dosyalara da dokundu: önceki sürümün bayt-eşit
  fikstürü (`INVT/Contract/Fixtures/`), `INVT/Warehouse/WmsBundleContractTests.cs` (`:99` sürüm, `:145-149` fikstür, `:305-311` eklemeli fark),
  `INVT/CycleCount/WmsCountBundleContractTests.cs` (`:82-87`, `:179-184`), `gateway/Diten.ApiGateway.Tests/Mod0181CycleCountRouteTests.cs:120`
  (`ContractVersion = "1.2.0"`), `docs/analysis/contracts/README.md`. Ayrıca katalog testleri kod sabitleriyle **iki yönlü** eşittir:
  WMS `WmsBundleContractTests.cs:535-540` (katalog = `WarehouseErrorCodes.All`), COUNT `WmsCountBundleContractTests.cs:324-331` (katalog = `CycleCountErrorCodes`;
  başka kod yalnız `InventoryErrorCodes`'tan "reused"). `BARCODE_SESSION_*` ikisinde de yoktur → dondurma adımında test ya da sabit değişir.
- **CT önerisi:** **onay — r9 metniyle; kodlar her iki sözleşmede `reused` grubuna "SCAN-BUNDLE (MOD-0182)" kaynağıyla yazılır, iki katalog testi
  bu grubu `BarcodeErrorCodes`'a karşı doğrulayacak biçimde genişletilir; 0178 / 0181 üretim sabitlerine kod eklenmez.** Gerekçe: kod 0182'nindir
  (§8.15), 0178 / 0181'e kopyalamak iki kaynak yaratır; WMS sözleşmesinde `reused` grubu zaten var (`wms-bundle.openapi.yaml:2388-2389`);
  test değişiklikleri dondurma commit'inde ve `<dilim-başı>`'ndan **önce** olduğu için AC-41'in "0178 / 0181 test dizinleri boş diff" kanıtı
  dilim aralığında bozulmaz.
- **Karar ve uygulama:** CCC-35 (a) ile onaylandı; B'de **ayrı ödünç grupları** olarak yazıldı (mevcut `reused` grubuna karıştırılmadı): WMS
  kataloğunda `reused-barcode` (status 422, `source: MOD-0182`, `reused-s2`'den önce), COUNT'ta `components.x-reused-barcode-error-codes` (dosya sonu).

## 3. Sözleşme ek sürümleri (CT tek yazıcı adımı — G-5, **YAPILDI: dondurma commit B `0b96f7b0c`**)

**Kim dondurdu:** CT (merkez, `x-authored-by: control-tower`; emsal `2a1ce1c85`, `26e99b0ea`). **Ne zaman:** X-14 onayından (CCC-35) sonra,
DL-3 `<dilim-başı>`'ndan önce, ayrı commit (paket `:2089` "DL-3 başlamadan önce yazılır ve dondurulur") — 2026-12-07, dal
`docs/ct/wms-count-contract-freeze-01`, taban MVP-1 hattı `ee02dfe11` → A `b0e7ea18e` (COUNT 1.2.0 → 1.3.0, MOD-0181 D-26) → **B `0b96f7b0c`**.
Geliştirici bu dosyalara dokunmaz. Aşağıdaki tablo adımın planıdır; "B'de" sütunu uygulanan biçimi verir.

**B'nin dosyaları:** iki sözleşme; fikstürler `INVT/Contract/Fixtures/wms-bundle-v1.3.0.openapi.yaml` (LF sha256 `5bec13fb…`) ve
`INVT/Contract/Fixtures/wms-count-bundle-v1.3.0.openapi.yaml` (LF sha256 `1a5457d5…`); `INVT/Warehouse/WmsBundleContractTests.cs` (başlık 1.4.0,
1.3.0 fikstür bayt testi, `The_1_4_0_change_is_additive_over_1_3_0`, `The_borrowed_barcode_codes_are_MOD_0182_codes_and_are_not_copied`);
`INVT/CycleCount/WmsCountBundleContractTests.cs` (başlık 1.4.0, 1.3.0 fikstür bayt testi,
`The_1_4_0_change_is_additive_only_the_MOD_0182_DL3_scan_session_gate`, ödünç grup testi, katalog testi ödünç grubu kabul eder);
`gateway/Diten.ApiGateway.Tests/Mod0181CycleCountRouteTests.cs` `ContractVersion = "1.4.0"` (integration-agent rolünde; `ocelot.json` değişmedi);
`docs/analysis/contracts/README.md` iki satır. CT koşuları B'de: sözleşme testleri 36 / 36, Gateway 477 / 477, `Diten.Web.Tests` (filtre
`Diten.Web.Tests.Warehouse`) 646 / 646; InventoryService filtresiz **ölçülmedi**. Sabotajlar: S-B1 (`confirmPutawayTask`'tan `_CONSUMED`'ı çıkar →
WMS 1.4.0 testi kırmızı), S-B2 (`recordCycleCountLine`'dan `_REQUIRED`'ı çıkar → COUNT 1.4.0 testi kırmızı), S-B3 (üretim `CycleCountErrorCodes.cs`'e
`BARCODE_SESSION_REQUIRED` ekle → ödünç grup ve katalog testleri kırmızı); hepsi bayt-eşit geri alındı.

| Sözleşme | Önce | Yeni (D-1, CCC-36 / CCC-69) | Eklenen (hepsi eklemeli; var olan hiçbir yol, parametre, üye, tip, `required`, durum kodu, enum değeri değişmez) |
|---|---|---|---|
| WMS-BUNDLE (`docs/analysis/contracts/wms-bundle.openapi.yaml`, sahip MOD-0178) | **1.3.0** FROZEN | **1.4.0** (B) | (1) `confirmPutawayTask` ve `confirmPickTask` `x-error-codes` + `BARCODE_SESSION_REQUIRED`, `BARCODE_SESSION_INVALID`, `BARCODE_SESSION_CONSUMED` (422, sona eklendi); katalogda **ödünç grubu `reused-barcode`** (`source: MOD-0182`; `WarehouseErrorCodes`'a kopyalanmadı). (2) `TaskConfirmation` istek şemasındaki `scanRef` (`:1663`) ve cevaptaki `scanRef` (`:1352`) açıklaması: `scan-session:` öneki MOD-0182'ye ayrılmıştır; önekli değer depo ayarından bağımsız oturum kapısına gider; öneksiz değer opak kalır; istemciler öneki başka amaçla kullanmaz. (3) `confirmPutawayTask` açıklaması: aşılmış `WRONG_LOCATION` oturumunda `deviationReason` sunucu metnidir, istemci değeri yok sayılır; aşım yoksa bugünkü kural (400 `REASON_REQUIRED`). (4) bin eşitliği 422'si (yerleştirme `toLocationId`, toplama görev kaynağı) ve 400'den önce dönüşü. (5) geçerli sayılan uyarı: her onayda `Warning` `PRODUCT_NOT_VERIFIABLE`; diğer aşılmamış `Warning` 422. `x-changelog` satırı; 1.3.0'ın bayt-eşit fikstürü `INVT/Contract/Fixtures/wms-bundle-v1.3.0.openapi.yaml`. **Sürüm sırası (CCC-36):** MVP-6 Item adımı WMS-BUNDLE 1.5.0 + WAREHOUSE-OUTBOUND 1.2.0'a kaydı; `x-superset-of` değişmedi. |
| WMS-COUNT-BUNDLE (`docs/analysis/contracts/wms-count-bundle.openapi.yaml`, sahip MOD-0181) | **1.3.0** FROZEN (A `b0e7ea18e`, MOD-0181 D-26) | **1.4.0** (B; CCC-69) | (1) `recordCycleCountLine` ve `addCycleCountLine` `x-error-codes` + üç kod (sona eklendi); `recordCycleCountLine` cevaplarına `'422': CountError` (addCycleCountLine'da zaten vardı); **ödünç bölümü `components.x-reused-barcode-error-codes`** (`source: MOD-0182`; `CycleCountErrorCodes`'a kopyalanmadı); `x-source-pack` + `; MOD-0182 r9 (sha256 6838d397…)`. (2) `RecordCycleCountLineRequest.scanRef`, `AddCycleCountLineRequest.scanRef` ve satır cevabındaki `scanRef` (önek "opaque (Q-12 = A)" korunarak) açıklamasına önek kuralı. (3) bin eşitliği (sayım satırının / isteğin lokasyonu). (4) sayım kapısında `Warning` `LOT_EXPIRED` / `LOT_RECALLED` ve `PRODUCT_NOT_VERIFIABLE` 200; bu uyarıdan sonra `LOT_DATA_MISMATCH` / `SERIAL_DUPLICATE` son olayı 422. `x-changelog`; **1.3.0** fikstürü `INVT/Contract/Fixtures/wms-count-bundle-v1.3.0.openapi.yaml` (1.2.0 fikstürü A'nındır). 25 operasyon, 27 `COUNT_*` kodu değişmedi. |

Sözleşme testleri ve Gateway testi dondurma commit'inde yeşildi (yukarıdaki sayılar). **SCAN-BUNDLE** taslağı (`drafts/scan-bundle-v1-proposal.md`) 0182'nindir;
DL-3 satırları (`scanRequiredWarehouseIds`) dilimin ilk commit'inde geliştirici tarafından bağlayıcı yapılır, dondurulmaz.

## 4. XMC-001 — başka modül dosyaları ve kime sorulur

| # | Dosya | Değişiklik (yalnız eklemeli) | Sahip / sorulacak | Onay | Ne zaman |
|---|---|---|---|---|---|
| X-2 | `INV/Application/Features/PutawayTasks/Handlers/CommandHandlers/ConfirmPutawayTaskHandler.cs`, `…/PickTasks/Handlers/CommandHandlers/PickTaskCommandHandlers.cs` (`ConfirmPickTaskHandler`) | kapı çağrısı (gerekçe denetiminden **önce**), sunucu gerekçesi | MOD-0178 — **Beste** | **onaylı** CCC-33 | dilim |
| X-2 ek | `INV/Application/Features/PutawayTasks/Services/PutawayPostingEngine.cs` (`SaveAsync` `:367-379`) | isteğe bağlı port parametresi; port yoksa bayt-eşit davranış | MOD-0178 — **Beste** | **onaylı** CCC-33 (port adıyla) | dilim |
| X-3 | `INV/Application/Features/CycleCounts/Handlers/CommandHandlers/RecordCountLineHandler.cs`, `AddCountLineHandler.cs` | kapı çağrısı işlem lambdasında | MOD-0181 — **Beste** | **onaylı** CCC-34 | dilim |
| X-14 | iki sözleşme + fikstürler + `INVT/Warehouse/WmsBundleContractTests.cs` + `INVT/CycleCount/WmsCountBundleContractTests.cs` + `README.md` | §3 | MOD-0178 / MOD-0181 — **Beste**; yazan CT | **onaylı** CCC-35 / CCC-36 / CCC-69 | **yapıldı** — dondurma commit B `0b96f7b0c` |
| X-14 ek | `gateway/Diten.ApiGateway.Tests/Mod0181CycleCountRouteTests.cs:120` | sürüm sabiti `1.4.0` (A'da 1.3.0) | integration-agent; rota ailesi MOD-0181 — **Beste** | **onaylı** (G-5) | **yapıldı** — A `b0e7ea18e`, B `0b96f7b0c` |
| X-5 | `INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs` 0182 vakası | + `wms_barcode_session_bindings` | MOD-0173 — **Beste** | **onaylı** CCC-39 | koleksiyon sabiti commit'i |
| (D-2 b) | `frontend/Diten.Web/Resources/Views/Warehouse/{PutawayTasks/PutawayTasksIndex,PickTasks/PickTasksIndex,CycleCounts/CountSheet}.{7}.resx` | `…Error.BARCODE_SESSION_REQUIRED` metni (7 dil) | MOD-0178 / MOD-0181 Web — **Beste** | **onaylı** CCC-37 (b) | Web commit'i |

**Değişmez (bağlayıcı):** `<dilim-başı>..<dilim-sonu>` aralığında `INVT/Warehouse/**`, `INVT/CycleCount/**` hiçbir satırı (AC-41; paket `:508-511`);
0178 / 0181'in başka üretim dosyaları; `WarehouseRequestReader.cs`, `CycleCountContract.cs` (yeni istek alanı yok); `Mod0178WarehouseRouteTests.cs`
(uç eklenmez); `CentralAuditDeclarationTests.cs`; `InventoryLedgerManifestCompletenessTests`; `ocelot.json`; `.antigravity/**`; csproj'lar;
`No_Model_B_Product_type_is_used` ve `TraceArchitectureTests` istisna listeleri (paket `:1600-1603`). Inventory'nin başka modülü (MOD-0173 / 0174 /
0175 / 0176 / 0177) dosyası: **yok** — gerekirse **dur**, CT'ye sor.

## 5. Kurallar

- **Kiracı (Çekirdek 2):** oturum okuması `TenantId` + `LegalEntityId` sunucudan; başka kiracı / şirketin oturumu 422 `BARCODE_SESSION_INVALID`
  (onay ucunun kendi 404'ü değişmez); ayardaki depo başka şirketin → 422 `UNKNOWN_LOCATION`. Bağlama insert-only, silme yok.
- **Yetki (Çekirdek 3, UAS-001):** yeni izin anahtarı yok; ayar yazımı `warehouse.barcode.settings.configure` (paket `:1183`); onaylar 0178 /
  0181'in kendi `[HasPermission]`'ıyla. Web alanı (D-2 a) izinsiz kullanıcıya çizilmez.
- **Denetim:** yeni komut yok; bağlama çağıranın merkezi kaydına enlist (paket `:2044`); başarısız kapıda kayıt yok.
- **Dil (Çekirdek 4):** sunucu gerekçe metni ve ayar alanı / hata metni 7 dilde (en, tr, fr, es, zh, ar, ru); `ar` RTL. Eksik dil = iş bitmedi.
- **Git:** `main`'e commit / push yok; stage açık yolla; push / PR yok (modül sonunda, ayrı onayla, öncesinde `origin/main` merge'ü); hook /
  imza atlanmaz; `git stash` yalnız etiketli + SHA. İleti `feat(sce): MOD-0182 DL-3 — …`.
- **Commit sırası (öneri):** (0) [CT, yapıldı] sözleşme dondurma B `0b96f7b0c` → `<dilim-başı>` → (1) SCAN-BUNDLE taslağı DL-3 satırı → (2) F-4 `ScanVerifier` düzeltmesi
  + AC-66 + `BarcodeErrorCodes` `_REQUIRED` / `_CONSUMED` sabitleri (§1.3 A eki) → (3) ayar alanı + doğrulama → (4) bağlama varlığı, koleksiyon, index + X-5 (aynı commit) → (5) kapı portu + uygulama + birim
  testleri → (6) X-2 (+ engine portu) → (7) X-3 → (8) entegrasyon vakaları `INVT/Barcode/` → (9) Web (D-2). Her adımda InventoryService filtresiz.

## 6. Kabul ölçütleri, test ve sabotaj

Bütün DL-3 vakaları `INVT/Barcode/` altında, **gerçek 0178 / 0181 işleyicileri ve gerçek `POST /barcode/scans`** ile (paket `:1604-1610`, `:1634`);
okutma zorunlu depoda **ve** okutma zorunlu olmayan depoda önekli `scanRef` ile ayrı ayrı.

| AC | Test (kısa) | Sabotaj (üretim koduna; paket `:2089`) |
|---|---|---|
| AC-41 (`:1436`) | ayar kapalı + öneksiz / yok `scanRef` → bugünkü gibi; (a) önekli `scanRef` dört yolda (yerleştirme, toplama, sayım girişi, bulunan satır) — bilinmeyen / başkasının / `scan-session:abc` → 422 `_INVALID`, harcanmış → `_CONSUMED`, yazım yok; geçerli → 200 + bağlama | **S-41:** kapıyı her onayda çalıştır → 0178 testleri (`"SCAN-0001"`) kırmızı · **S-41b:** önek denetimini kaldır → dört (a) vakası kırmızı (her yolda ayrı, ortak yardımcıdaysa tek) |
| AC-42 (`:1452`) | zorunlu depoda `scanRef`'siz 422 `_REQUIRED`; geçerli oturum 200 + bağlama aynı işlemde; (b) sunucu gerekçesi — istemci değeri yok sayılır, `en` / `tr`, gerekçesiz de 200; aşım yoksa 400 `REASON_REQUIRED` aynen | **S-42a:** adım denetiminden `Location`'ı çıkar · **S-42b:** bağlamayı işlem dışında yaz + işlemi düşür · **S-42c:** istemci gerekçesini öncele |
| AC-43 (`:1464`) | aynı oturumla ikinci onay 422 `_CONSUMED`; eşzamanlı iki onaydan tam biri (görevli kanca) | **S-43:** `SessionId` tekil index'ini kaldır |
| AC-44 (`:1466`) | başka kullanıcı / görev / satır, süre aşımı, `Rejected` / aşılmamış `Warning` → 422; yarış artığı başka kullanıcı olayı sayılmaz; (c) bin eşitliği beş vaka + kontrol vakaları, oturum harcanmaz; (d) GTIN'siz SKU uyarısı üç yolda 200, lojistik etiket 422 | **S-44:** kullanıcı süzgecini kaldır · **S-44b:** bin eşitliğini kaldır · **S-44c:** `PRODUCT_NOT_VERIFIABLE` istisnasını kaldır |
| AC-45 (`:1488`) | sayım girişi + bulunan satır aynı kurallar; kör sayım cevabı değişmez; `LOT_EXPIRED` / `LOT_RECALLED` uyarısıyla 200; `SERIAL_DUPLICATE` 422 | **S-45:** 0181 kapı çağrısını kaldır · **S-45b:** `Count` uyarı istisnasını kaldır |
| AC-46 (`:1495`) | iki ek sürüm `BARCODE_SESSION_*`'ı taşır; sözleşme testleri yeşil | **S-46:** bir kodu sözleşmeden çıkar → sözleşme testi kırmızı — **dondurma commit B'de CT koştu** (S-B1 `confirmPutawayTask` / S-B2 `recordCycleCountLine` → 1.4.0 testleri kırmızı, geri alındı); dilim kabulünde yeniden koşulur |
| AC-66 (`:1497`) | `Count`'ta süresi geçmiş / geri çağrılmış lot + SKT uyuşmazlığı → `Rejected` `LOT_DATA_MISMATCH`; + seri tekrarı → `Warning` `SERIAL_DUPLICATE`; ikisi yoksa uyarı aynen; (d) bu oturumlarla giriş 422 | **S-66a:** `ScanVerifier.cs:148` erken dönüşü geri koy → (a), (b) kırmızı · **S-66b:** uyarıda seri denetimini atla → yalnız (b) kırmızı |

**WP ek vakaları (paketin genel kurallarından; ayrı satır):**
- **W-1 ayar:** `scanRequiredWarehouseIds`'te başka şirketin / `Active` olmayan deposu → 422 `UNKNOWN_LOCATION`; gönderilmeyen üye mevcut değeri
  korur. **S-W1:** depo doğrulamasını kaldır → kırmızı.
- **W-2 süre:** son olay `ScanSessionMaxMinutes`'ten eski (sahte saat) → 422. **S-W2:** süre denetimini kaldır → kırmızı.
- **W-3 dil:** sunucu gerekçesi `ar` ve `zh` ile de istek dilinde; 7 resx aynı anahtar kümesi. **S-W3:** `Accept-Language`'ı yok say → `tr` vakası kırmızı.

Sabotaj sayısı: paket **14** (S-41, S-41b, S-42a, S-42b, S-42c, S-43, S-44, S-44b, S-44c, S-45, S-45b, S-46, S-66a, S-66b) + WP **3** = **17**;
her biri: değişiklik → kırmızı test adı → bayt-eşit geri al (sha256 önce = sonra) → yeşil; commit'e girmez. Listede olmayan her kırmızı adıyla.

**Koşular:** InventoryService filtresiz (tek takım); `dotnet test gateway/Diten.ApiGateway.Tests` (değişmeden yeşil — uç yok); D-2 seçilirse
`frontend/Diten.Web.Tests` filtresiz + vitest (`node_modules\.bin\vitest.cmd run`) + `resx-check`; `tests/architecture/TenantArchitecture.ArchitectureTests`;
build `Diten.InventoryService`, `Diten.Web`. **AC-41 kanıtı:** `git diff --stat <dilim-başı>..<dilim-sonu> -- INVT/Warehouse INVT/CycleCount` **boş**.

**Canlı tur (CT, E5 — paket `:2068` "L3 + E5"):** filo ayakta; mobil istemci yok → okutmalar API ile (eşleştirilmiş test cihazı, `POST /barcode/scans`):
(1) Web ayar ekranında bir depoyu "okutma zorunlu" yap (D-2 a; yoksa API); (2) Web Yerleştirme ekranında okutmasız onay → 422, kullanıcıya anlaşılır
metin (D-2 b; yoksa genel hata — kayda yazılır); (3) API: `Putaway` oturumu ürün + bin okut → `scanRef = scan-session:{id}` ile onay 200;
aynı oturumla ikinci onay 422; (4) yanlış bin okut → PIN aşımı → onay 200, görev ayrıntısında sapma gerekçesi sunucu metni (`tr` ve `ar`);
(5) sayım: süresi geçmiş lot okut → giriş 200; (6) Web Okutma Olayları ekranında olaylar ve uyarı görünür; 375 px, `ar` RTL, izinsiz kullanıcı
(UAS-001 — ayar alanı). Kayıt `docs/records/audits/2026-12/mod-0182-dl3/` (DL-4 `ct-canli-tur-01.md` biçimi).

**Kabul kapıları:** K-0 §0; K-1 dondurma commit'i (B `0b96f7b0c`) dilim başından önce ve sözleşme testleri yeşil (CT: 36 / 36); K-2 AC tablosu test adıyla; K-3 17 sabotaj;
K-4 sayaçlar değişmedi (§0 madde 5; X-5 +1); K-5 takımlar yeni kırmızısız; K-6 §4 "değişmez" diff'i boş; K-7 canlı tur; K-8 stage açık yol, push / PR yok.

**Büyüklük tahmini [Ç]:** CT dondurma adımı yapıldı (B `0b96f7b0c`). Geliştirici: arka uç ~2–3 gün —
üretim ~600–900 satır (port + uygulama + ayar + F-4 + dört işleyici + engine portu + 7 resx), test ~1.500–2.000 satır (≈ 40 vaka, dört yol × iki
depo kipi), 17 sabotaj; Web (D-2 a + b) +0,5–1 gün. Toplam **orta-büyük dilim** (DL-4'ten küçük, DL-1'den küçük).

## 7. Açık kararlar (sahip / CT)

| # | Konu | Seçenekler | CT önerisi | Kim |
|---|---|---|---|---|
| G-3 | X-2 onayı (§2.1) | onay r9 metni + engine portu / onay yalnız işleyiciler / ret | **onay, engine portu adıyla** | Beste — **karar: onay (CCC-33)** |
| G-4 | X-3 onayı (§2.2) | onay / ret | **onay r9 metniyle** | Beste — **karar: onay (CCC-34)** |
| G-5 | X-14 onayı + dondurma (§2.3, §3) | (a) kodlar `reused` grubunda, testler genişler; (b) kodlar 0178 / 0181 sabitlerine kopyalanır | **(a)** | Beste — **karar: (a) (CCC-35)**; CT yazdı (B `0b96f7b0c`) |
| D-1 | Sürüm numarası | WMS: 1.4.0 MVP-6 "Item adımı"na ayrılmış (`wms-bundle.openapi.yaml:107-109`); COUNT: 1.3.0 MOD-0181 r9 DL-7'ye ayrılmış (`MOD-0181-cycle-counting.md:34`, `:1287`). Kural: "sürümler dondurulma sırasıyla numaralanır" (`wms-bundle.openapi.yaml:79`, `:107`) | **dondurma sırası kuralı:** önce donan sıradaki boş numarayı alır (bugün WMS 1.4.0, COUNT 1.3.0); ayrılmış numaraların paket metinleri sonraki revizyonda hizalanır (1.3.0 adımı emsali) | **karar: CCC-36 + CCC-69** — COUNT 1.3.0 D-26'ya kaldı (A), DL-3 = WMS 1.4.0 + COUNT 1.4.0 (B); MVP-6 Item adımı WMS 1.5.0 |
| D-2 | Web kapsamı | (a) ayar ekranına "okutma zorunlu depolar" alanı (0182'nin kendi ekranı, 7 dil, yardım Step metni); (b) 0178 / 0181 Web ekranlarına `BARCODE_SESSION_REQUIRED` metni (XMC); (c) ikisi de yok — ayar yalnız API'den, Web genel hata | **(a) + (b)** — paket §25 adımı (`:2109`) alanı vaat ediyor; okutma zorunlu depoda Web kullanıcısı nedenini görmeli | Beste — **karar: (a) + (b) (CCC-37)** |
| D-3 | DL-3'ü DL-5'ten önce başlatmak | paket "öneri: DL-5'ten sonra" (`:2089`, `:2096`) | **DL-3 şimdi**; F-5 GTIN'siz akışı geçerli kılıyor; DL-5 gelince AC-44 (d) regresyon olarak yeniden koşulur | Beste — **karar: DL-3 önce (CCC-38)** |
| A-1 | Reddedilen kayıt (`Refused`) | putaway / pick onay kaydı yazılır, stok kaydı sonra reddedilebilir (`ConfirmPutawayTaskHandler.cs` adım 2 → 3); bağlama kalır mı? | **kalır** — oturum onay kaydına harcanmıştır; "Yeniden dene" (`RetryPickConfirmation…`) yeni oturum istemez [Ç] | CT (kabulde not) |

## 8. DL-7 ve DL-8 — kısa not

- **DL-8 (paket `:2073`, AC-65 `:1576`):** yalnız Gateway kapsama testi `Mod0182BarcodeRouteTests` (bugün yok — `gateway/Diten.ApiGateway.Tests/`
  listesi); üretim `ocelot.json` ve 0182 controller'larını okur (bugün **28 uç**: `BarcodeScansController` 7, `BarcodeSettingsController` 2,
  `LabelPrintsController` 5, `LabelTemplatesController` 6, `ScanDevicesController` 8), cihaz başlıklarının iletimi; S-65a, S-65b. Yazan
  **integration-agent**; `ocelot.json` değişmez. Bağımlılık yalnız DL-1 (kapalı) — **DL-3'e bağlı değil, istenirse DL-3'le paralel**. Küçük (~0,5 gün).
- **DL-7 (paket `:2072`, AC-62…AC-64 `:1565-1575`, §8.11 `:903-911`):** uyum izi (`GET /barcode/trace` — lot / seri / SSCC) + kanıt paketi
  (PDF / CSV, 7 dil, insert-only, sha256) + `ScanTrace` Web ekranı; +1 komut (X-6 (a)), +4 uç (X-12, onaylı `ad1100158`), X-10 satır adları
  (DL-4 G-5 emsali teyit). Bağımlılık: **DL-3** (iz "okutuldu / elle / okutmasız" ayrımını 0178 onaylarındaki `scanRef` / bağlamadan okur) ve
  **DL-5** (SSCC ile arama). Paket sırası DL-7'yi DL-6'dan sonra koyar (`:2096`); DL-5 / DL-6'dan önce yapılırsa SSCC araması ya kapalı kalır
  ya da DL-5'te eklenir — **sıra sapması sahip kararı ister** [Ç]. Orta-büyük (~2–3 gün).
- **Önerilen sıra:** **DL-3 → DL-8 → DL-7 (SSCC dalı DL-5'e bırakılarak) → DL-5 (MOD-0290-FU07 DL-1 `main`'de — PR #498 `b30aa12b2`; hatta değil, 2026-12-07) → DL-6** (DL-6'nın ayrıca RFID
  okuyucu donanım kararı Q-7 açık — paket `:2092`). DL-8 her an araya girebilir.

## 9. Rapor (geliştirici)

1. Paket sha256; dal / `merge-base` doğrulamaları; dondurma commit'i ve `<dilim-başı>`.
2. Karar kaydı `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` CCC-33…CCC-39, CCC-69, CCC-72 (atıf); dondurma A / B'nin ata kanıtı.
3. Commit listesi, `git diff --stat`; AC-41 diff'i (boş).
4. Sayaçlar önce → sonra (§0 madde 5).
5. Takım sayıları önce / sonra; geçersiz koşular ayrı.
6. AC tablosu ve 17 sabotaj (üretim dosyası:satır, değişiklik, kırmızı test adı, geri alma sha256, geri yeşil).
7. A-1'in uygulanışı; paket atıflarının kaymaları (ör. `WarehouseRequestReader.cs:285` → `:318`, `AddCountLineHandler.cs:93` → ölçülen); "canlı turda" kalanlar.

## 10. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent` (XMC-001).
- **Backend:** `handler-design`, `repository-standard`, `response-envelope`, `pipeline-behaviors`, `entity-base-template`, `mongo-indexing`, `api-conventions`,
  `ports`, `audit-trail-standard` (AUD-001).
- **Yetki / UI (D-2):** `permission-key-standard`, `unauthorized-surface-standard` (UAS-001), `localization-standard` (7 dil), `page-help-and-keyboard` (UXH-001).
- **Kanıt:** `status-reporting-and-evidence`, `dev-runbook`.

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.
