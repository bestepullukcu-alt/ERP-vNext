# WP-0182-DL4-FIX-01 — Etiket PDF dili (zh / ar), önizleme = PDF dili, PDF indirmede `nosniff`, WP-0182-DL4 satır 201

Tarih: 2026-12-03 · Veren: CT (MVP-5 WMS CT) · Künye: **draft** · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-5)
Durum: **hazır — §0 kapıları kapalı (G-3 taban `9b57823f9`, G-4 sıra, G-5 = B; `ct-owner-decisions-2026-12-04-01.md` RR-1…RR-2)**

- Modül: **MOD-0182 — Barcode/RFID**, servis `Diten.InventoryService` (5067) + `Diten.Web` (5001, yalnız Gateway 5000 üzerinden); kiracı modülü (7 dil).
- Kaynak karar: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-06.md` **KK-12** (Beste 2026-12-03; DL-4 açık madde 4; denetim F-1, F-4)
  ve aynı kaydın "denetim F-2" satırı; sıra `ct-owner-decisions-2026-12-03-07.md` LL-4, `ct-owner-decisions-2026-12-03-11.md` PP-2 ("kod, hat
  birleştirmesi bitince"). Kararlar kod / commit / dağıtım izni değildir.
- Dilim: MOD-0182 **DL-4** düzeltmesi. DL-4 teslimi `4b4704dd0` (ayrık worktree `erp-vnext-wt-0182-dl4`, taban `dcb3685a1`); hatta birleştirme
  `5c16a4953`, hat birleştirme adayı `352be37fa` (worktree `erp-vnext-wt-line-ct-1203`). Aşağıdaki bütün dosya:satır atıfları **`352be37fa`**'da
  ölçüldü (CT, 2026-12-03, salt okunur); ilgili dosyalar `4b4704dd0` ile `352be37fa` arasında farksız.
- **Denetim kaydı:** DL-4 bağımsız kod denetiminin (2026-12-03, UYGUN, F-1…F-4) ham kaydı repoda **bulunamadı** (`docs/records/reviews/MOD-0182/`,
  `docs/records/audits/2026-12/` tarandı). Bulgu → madde eşlemesi yalnız KK-12 satırından: F-1 / F-4 → madde 1 ve 2, F-2 → madde 3. Hangi F'nin
  `nosniff` olduğu kayıttan doğrulanamadı — CT kaydı yerine koyar (açık karar A-4).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.
- **Canlı tarayıcı turu bu WP'de yapılmaz** (zh / ar etiket PDF'inin tarayıcıda açılması, önizleme notu, 375 px, `ar` RTL raporda "canlı turda").

`INV` = `services/Diten.InventoryService/src/Diten.InventoryService.`, `INVT` = `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`,
`WEB` = `frontend/Diten.Web/`, `TASLAK` = `docs/analysis/contracts/drafts/scan-bundle-v1-proposal.md`.

## 0. Başlamadan

1. **Dal.** Tek çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation`; **yeni dal açma**. Taban = **hat birleştirmesinden sonraki hat HEAD'i —
   CT tabanı `9b57823f9`** (RR-2, 2026-12-04; `352be37fa` + Procurement test düzeltmesi). `git merge-base --is-ancestor <CT tabanı> HEAD` → 0; değilse `git merge --ff-only <CT tabanı>`,
   ff olmazsa **dur**. Doğrula (çıkış 0): `git merge-base --is-ancestor 4b4704dd0 HEAD` (DL-4 hatta).
2. **Paket sha'sı:** `tr -d '\r' < execution/domains/supply-chain-execution/module-packs/MOD-0182-barcode-rfid.md | sha256sum` →
   `6838d3973246347770f424dd7fc3d75b476dc19f0ea5b00a43cc9403eef0d05d` (r9, `status: ready-for-dev`; CT ölçümü 2026-12-03: çalışma ağacı ve
   `origin/main` aynı). Raporun ilk satırına yaz; farklıysa **dur**.
3. **Başlama kapıları:**

   | # | Kapı | Durum (CT, 2026-12-03) |
   |---|---|---|
   | G-1 | Paket r9 onay satırı `main`'de | **kapalı** — `origin/main:execution/approvals/approvals.tsv:110` (onaylayan Ali, 2026-11-14; LF sha `6838d397…`). Yerel dalda aynı satır `:106` — satır numarası dala göre değişir, sha'yla eşle |
   | G-2 | KK-12 kararı | **kapalı** — `ct-owner-decisions-2026-12-03-06.md:9` |
   | G-3 | Taban: hat birleştirmesi (`352be37fa` adayı) bitti, CT tabanı verdi | **kapalı** — `9b57823f9` (RR-2, 2026-12-04) |
   | G-4 | Kod kuyruğu: "MOD-0143 F-1'den sonra" (KK-12); LL-4 (`…-07.md:11`): MOD-0186 DL-6 ve sonrakiler hat birleştirmesi + bu FIX'ten **sonra** | **kapalı** — CT teyidi: FIX-01 sıradaki kod işi (RR-2) |
   | G-5 | Madde 1 seçenek kararı (§2) | **kapalı** — **B** (Beste 2026-12-04, RR-1) |

4. **Dilim başı commit'i (`<dilim-başı>`)** kaydet; "önce" ölçümleri bu commit'te, aynı gün.
5. **Değişmeyecek sayaçlar (dilim başında ölçülür, sonra aynı):** yeni uç yok → Gateway `Mod0178WarehouseRouteTests.cs` `endpoints.Count` **değişmez**
   (X-12 yok); yeni komut yok → `CentralAuditDeclarationTests.cs` `WriteCommands.Length` ve `seen` **değişmez**; yeni koleksiyon yok →
   `SingleSystemOfRecordArchitectureTests` 0182 listesi **değişmez**; yeni izin anahtarı / manifest sayfası yok. Biri değişiyorsa **dur**, CT'ye yaz.
6. **Ortam:** ana checkout'ta derleme / test / sabotaj **yok** (Inventory 5067 `dotnet watch` ana checkout'tan koşar). Ayrık worktree:
   `git worktree add --detach ..\erp-vnext-wt-0182-dl4-fix01 <dilim-başı>`. Makinede aynı anda **tek InventoryService takımı**; `dotnet test` çıktısını
   boruya verme (dosyaya yönlendir). vitest yalnız ana checkout `node_modules` junction'ıyla (`node_modules\.bin\vitest.cmd run`; `npx` yok).
7. **Oku (özet yetmez):** paket §7 PDF satırı (`:549`), §8.9 (`:889` "Etiket dili işin `Language`'ıdır"), §12 basım `sources` satırı (`:1087`), AC-3, AC-48,
   AC-49; TASLAK §3.15 (`:335-350`), §3.16 (`:354-363`), §3.17 dil notu (`:377-379`), §4.4 `getLabelPrintJobFile` (`:522`), `LABEL_SOURCE_INVALID`
   gerekçe listesi (`:531-535`); emsal FU-0176-PDF-L10N (`MOD-0176-expiry-fefo-management.md:1169`; ölçüm `docs/records/audits/2026-10/mvp1-fix-live2-evidence-2026-10-19.md:150-158`).

## 1. Kapsam (yalnız KK-12'nin üç maddesi)

### Madde 1 — PDF dili ile önizleme dili aynı ve cevapta görünür (KK-12 (1); denetim F-1, F-4)

**Bugün (ölçüm, `352be37fa`):**
- `INV/Api/Barcode/LabelRenderer.cs:33-35` — `DrawableLanguages = ["en","tr","fr","es","ru"]`, `CanDraw`; `:17-19` belge yorumu: yazı tipi MOD-0176'nın
  `ExpiryEvidencePdfFontResolver`'ı (gömülü Segoe WP), "a zh / ar job's words are drawn in English"; `:46` `EnsureInstalled()`.
- `INV/Application/Features/LabelPrints/Handlers/CommandHandlers/CreateLabelPrintJobHandler.cs:84` `language = input.Language ?? _support.Language`;
  `:86` `drawn = _renderer.CanDraw(language) ? language : BarcodeText.Default`; `:87` PDF `drawn` ile çizilir; `:109` işe `Language = language`
  (istenen) yazılır — **çizilen dil hiçbir yerde saklanmaz ve cevapta yoktur**.
- `INV/Application/Features/LabelPrints/Handlers/QueryHandlers/PreviewLabelHandler.cs:35` `language`; `:51` `Fields = LabelComposer.Lines(…, language)`
  — önizleme **istenen** dilde (zh / ar dahil); `:52` `Language = language`. Sonuç: zh / ar seçilince önizleme zh / ar, PDF İngilizce (F-4).
- `INV/Application/Features/Barcode/Ports/ILabelRenderer.cs:27-31` `CanDraw` sözleşmesi; `INV/Application/Features/LabelPrints/LabelPrintModels.cs:26`
  (`LabelPrintJobDto.Language`), `:60` (`LabelPreviewDto.Language`); varlık `INV/Domain/Barcode/Entities/LabelEntities.cs:83` (`LabelPrintJob.Language`).
- TASLAK `:377-379` bugünkü davranışı yazar ("önizleme `fields[].label` istenen dildedir").
- Web: `WEB/Controllers/LabelPrintsController.cs:231` önizleme cevabı beyaz listesi, `:301-303` iş satırı beyaz listesi (yeni üye eklenmezse düşer);
  `WEB/wwwroot/assets/js/Warehouse/LabelPrints/preview.js:67-68` satırları çizer; `…/LabelPrints/index.js:119` ayrıntıda dil, `:228-229` istek dili.
- Test: zh / ar PDF davranışını ölçen vaka **yok** (`INVT/Barcode/BarcodeLabelTests.cs` AC-48 `:269`, AC-49 `:304`; zh / ar geçmiyor).

**Hedef:** seçilen seçeneğe göre (§2) önizleme ile PDF **aynı çizilen dili** kullanır ve bu dil önizleme cevabında ve iş cevabında görünür;
Web, istenen dil çizilemediyse bunu sayfa dilinde (7 dil) söyler.

### Madde 2 — PDF indirmede `X-Content-Type-Options: nosniff` (KK-12 (2))

- **Global değil (ölçüm):** `352be37fa`'da `frontend/`, `gateway/`, `services/` altındaki `*.cs` dosyalarında `nosniff` / `X-Content-Type-Options`
  **0 eşleşme** — başlık ne Web'de ne serviste global; bu yüzden uç bazında eklenir. (Global güvenlik başlığı ara katmanı bu WP'nin kapsamı
  değildir — XMC-001; açık karar A-3.)
- Web: `WEB/Controllers/LabelPrintsController.cs:149-160` `Download` — `:157` `X-Content-SHA256`, `:158` `Cache-Control: no-store`, `:160`
  `File(…, "application/pdf")`. Başlık `:160`'tan önce eklenir (tarayıcının gördüğü cevap budur; proxy cevabı kendisi kurar).
- Servis: `INV/Api/Controllers/Barcode/LabelPrintsController.cs:58-66` `File` — `:64` `X-Content-SHA256`; başlık aynı yere eklenir (derinlemesine savunma;
  CT önerisi: iki katmanda da — açık karar A-3).
- TASLAK `:522` satırına başlık eklemeli yazılır (`X-Content-SHA256`, `Content-Disposition` yanına).

### Madde 3 — WP-0182-DL4 satır 201'in pakete göre düzeltilmesi (KK-12 (3); denetim F-2) — **CT belge adımı, geliştirici kodu yok**

- Bugün `WP-0182-DL4-label-templates-prints.md:201`: "başka kiracı / şirket 404 (şablon, iş, dosya, **kaynak bin**)". Paket §12 `:1087` basım
  `sources` ön denetimi "kaynak okuması (`LABEL_SOURCE_INVALID`)"; TASLAK `:533` `LocationNotFound` "paket §12 'kaynak okuması' 422'dir". Kod paketi
  izliyor: `INV/Application/Features/Barcode/Services/LabelComposer.cs:74`, `:96` → 422 `LABEL_SOURCE_INVALID` `LocationNotFound`; kilit vaka
  `INVT/Barcode/BarcodeLabelTests.cs:414` `AC3_another_company_or_tenant_finds_no_template_job_file_or_source_of_this_one` (`:434` `LocationNotFound`).
- Yeni metin (CT yazar, ayrı `docs(sce)` commit'i): "başka kiracı / şirket: **path kimlikleri** (şablon, iş, dosya) 404; **gövde kaynakları**
  (`sources[].locationId`, `templateId`, `reprintOfJobId`) 422 `LABEL_SOURCE_INVALID` (`details.reason` `LocationNotFound` / `TemplateNotFound` /
  `ReprintOfNotFound` — TASLAK §4.4; paket §12)".
- Geliştirici bu maddede kod değiştirmez; yalnız sabotaj S-3 ile kilidi kanıtlar (§4).

### Kapsam dışı

DL-5 türleri (`LotCase`, `Sscc`), yeni uç / komut / izin, MOD-0176 / 0177 / 0181 PDF'leri (FU-0176-PDF-L10N ayrı kalır), global güvenlik başlığı
ara katmanı, `ocelot.json`, `.antigravity/**`, csproj paket eklemesi (seçenek A seçilirse bile — §2).

### Dokunulacak dosyalar

0182'nin kendi dosyaları: TASLAK (yalnız DL-4 satırları, eklemeli, `1.0.0-draft`; `FROZEN` yok) · `INV/Api/Barcode/LabelRenderer.cs` ·
`INV/Application/Features/Barcode/Ports/ILabelRenderer.cs` · `INV/Application/Features/LabelPrints/**` · `INV/Domain/Barcode/Entities/LabelEntities.cs`
(yalnız seçenek B'de `PdfLanguage`) · `INV/Api/Controllers/Barcode/LabelPrintsController.cs` · `INVT/Barcode/**` · `WEB/Controllers/LabelPrintsController.cs` ·
`WEB/wwwroot/assets/js/Warehouse/LabelPrints/{index.js,preview.js,index.l10n.js}` · `WEB/Views/Warehouse/LabelPrints/**` ·
`WEB/Resources/Views/Warehouse/LabelPrints/LabelPrintsIndex.{en,tr,fr,es,zh,ar,ru}.resx` · `frontend/Diten.Web.Tests/Warehouse/{LabelProxyControllerTests,BarcodeL10nAndHelpTests}.cs`
· `WEB/tests/barcode-screens.test.js`. **Bunların dışı XMC-001: dur, CT'ye sor.**

## 2. Madde 1 seçenek kararı (G-5 — sahip: Beste)

**Ölçülmüş kısıtlar:** (a) gömülü Segoe WP'de zh / ar glifi yok; zh / ar metin PDFsharp'ta hatasız ama boş kutu (.notdef) çizilir ve metin olarak
çıkarılamaz; (b) PDFsharp 6.1.1 Arapça şekillendirme / sağdan sola dizilim yapmaz — ikisi de `mvp1-fix-live2-evidence-2026-10-19.md:150-154`
ve `MOD-0176…md:1169`'da ölçülü; (c) yazı tipi çözücüsü **süreç geneli**: `ExpiryEvidencePdfFontResolver.EnsureInstalled()`
(`INV/Api/Expiry/ExpiryEvidencePdfRenderer.cs:200-207`) `GlobalFontSettings.FontResolver`'ı (ya da `FallbackFontResolver`'ı) kurar ve dört çizici
(`ExpiryEvidencePdfRenderer.cs:34`, `Recall/RecallEvidencePdfRenderer.cs:29`, `CycleCount/CycleCountEvidencePdfRenderer.cs:27`, `Barcode/LabelRenderer.cs:46`)
aynı çözücüyü paylaşır — dosya MOD-0176'nındır.

| | **Seçenek A — PDF yazı tipi zh / ar'ı kapsar** | **Seçenek B — önizleme ve PDF aynı çizilen dili kullanır, cevapta görünür** |
|---|---|---|
| Davranış | zh / ar işin sözcükleri PDF'te o dilde; önizleme zaten istenen dilde | zh / ar istenince önizleme **ve** PDF İngilizce; iki cevapta `pdfLanguage = "en"`, `language` istenen dili tutar; Web 7 dilde not gösterir |
| Gereken | (1) zh ve ar glifli yazı tipi dosyaları gömülü kaynak olarak Api projesine (repoda bugün TTF / OTF yok — yalnız Web vendor ikonları); (2) **ar için şekillendirme + bidi** — PDFsharp yapmaz: ya yeni kütüphane (csproj paketi → bu WP'nin kuralı gereği **dur**, CT / sahip kararı) ya da elle sunum biçimi (Arabic Presentation Forms) dönüşümü + ters dizme (yazılmamış, ölçülmemiş kod; hata riski yüksek); (3) çözücü süreç geneli olduğundan ya MOD-0176 dosyası değişir (**XMC-001**) ya da 0182 bileşik çözücüsü kurulur — kurulum sırasına bağlı, dört çiziciyi etkiler | Yeni dosya / paket yok; yalnız 0182 dosyaları; TASLAK'a eklemeli üye `pdfLanguage` (§3.15, §3.16) |
| Lisans | Aday aileler Noto Sans SC / Noto Sans Arabic — SIL Open Font License 1.1 (gömme ve yeniden dağıtıma izin verir; yazı tipi kendi başına satılamaz, OFL metni dağıtımla birlikte). Lisans kaydı / üçüncü taraf bildirimi CT işi; hangi aile ve sürüm seçileceği **karar** (TBD) | Değişmez (Segoe WP, PDFsharp paketinin kendi gömülü baytları) |
| Boyut etkisi | Bir CJK yazı tipi on binlerce glif taşır; dosya **megabayt düzeyinde** (kesin boyut ölçülmedi — seçilen dosyanın baytı raporda). Gömülü kaynak Api derlemesini ve imajı o kadar büyütür. PDF'e PDFsharp altküme gömer (MOD-0176 ölçümü: "embedded (subset, Unicode)"), PDF başına artış kullanılan glif sayısıyla sınırlı — F-4'ün 500 etiketlik en büyük vakası yeniden ölçülür | Yok |
| Paket metni | §8.9 `:889` ("etiket dili işin `Language`'ıdır") zh için tam karşılanır; ar şekillendirme çözülmeden karşılanmaz | `:889` zh / ar için karşılanmaz — **bilinen sınır**, kabul kaydına + FU (öneri `FU-0182-PDF-L10N`, FU-0176-PDF-L10N ile birlikte çözülür) |
| Emsal | yok | MOD-0176 / 0177 Kanıt Paketi PDF'leri (zh / ar → İngilizce + not; ekran seçilen dilde) |

**CT önerisi: Seçenek B.** Gerekçe: KK-12 iki yolu da kabul ediyor; A'nın ar ayağı ya yeni paket ya da ölçülmemiş şekillendirme kodu ister ve
yazı tipi çözücüsü MOD-0176 / 0177 / 0181 ile ortak (XMC-001) — bir etiket düzeltmesinin taşıyamayacağı kadar geniş. zh / ar PDF yazı tipi kararı
servis genelinde tek kez verilir (FU-0176-PDF-L10N + yeni FU-0182-PDF-L10N, tek karar). Beste A'yı seçerse CT bu WP'yi A için yeniden yazar
(yazı tipi ailesi, şekillendirme yolu, XMC-001 onayı birlikte); bu taslak A'nın kodunu yetkilendirmez.

**Seçenek B'nin uygulanışı (G-5 = B ise):**
1. **İlk adım — TASLAK (ayrı `docs` commit'i, koddan önce, yalnız eklemeli):** §3.15 `LabelPrintJob` ve §3.16 `LabelPreview`'a zorunlu `pdfLanguage`
   (`en | tr | fr | es | zh | ar | ru` — bugün yalnız `en | tr | fr | es | ru` çıkar); §3.16 açıklaması "`fields[].label` **`pdfLanguage`**'dadır";
   §3.17 `:377-379` dil notu buna göre; §4.4 `:522` `X-Content-Type-Options: nosniff` (madde 2). Değişiklik günlüğüne FIX-01 satırı.
2. **Port:** `ILabelRenderer`'a "istenen dilden çizilen dili veren" tek yol (ör. `DrawnLanguage(string requested)`; `CanDraw` bunun üstünde kalabilir) —
   karar tek yerde; önizleme ve basım aynı yolu çağırır.
3. **Önizleme:** `PreviewLabelHandler.cs:51` satırları çizilen dilde; cevap `Language` = istenen, `PdfLanguage` = çizilen.
4. **Basım:** `CreateLabelPrintJobHandler.cs:86-87` aynı yol; varlığa `PdfLanguage` (insert-only yeni alan) yazılır; `LabelPrintJobDto.PdfLanguage`.
   **Eski işler** (alan yok): okumada DL-4 kuralıyla türetilir (`zh` / `ar` → `en`, diğerleri kendisi — `4b4704dd0` davranışı buydu); türetme tek
   yerde ve testli. Idempotency replay'i ilk cevabı döner (değişmez).
5. **Web:** proxy beyaz listeleri `LabelPrintsController.cs:231` ve `:301-303`'e `pdfLanguage`; `preview.js` ve ayrıntı (`index.js:119` yanı):
   `pdfLanguage ≠ language` ise sayfa dilinde not (ör. anahtar `PdfLanguageNote`: "PDF'teki sözcükler {0} dilinde çizilir; seçilen dil {1}" — ad
   geliştiricinin, metin 7 dilde); "Bas" kapısı (AC-52) değişmez.

## 3. Kurallar

- **Kiracı (Çekirdek 2):** değişen her okuma `TenantId` + `LegalEntityId` ile kalır; başka kiracı / şirketin işi ve dosyası **404**
  (`LABEL_PRINT_NOT_FOUND`), gövde kaynakları **422** (madde 3) — AC-3 vakası (`BarcodeLabelTests.cs:414`) değişmeden yeşil; `nosniff` eklenen iki
  uçta başka şirketin `jobId`'si yine 404 ve 404 cevabı PDF baytı taşımaz (vaka). Silme yok.
- **Yetki (Çekirdek 3, UAS-001):** izinler değişmez (önizleme `label-prints.create`, indirme `label-prints.read`); yeni not izinsiz kullanıcıya çizilmez.
- **Dil (Çekirdek 4) — 7 dil kuralı:** yeni her görünen metin (Web notu, gerekirse dil adları) `LabelPrintsIndex.{en,tr,fr,es,zh,ar,ru}.resx`'te ve
  `index.l10n.js` köprüsünde; anahtar kümesi 7 dosyada aynı, İngilizce dışında İngilizceyle aynı değer yok; `ar` RTL. Servis metni gerekirse
  `BarcodeText.{7}.resx` (aynı kural; `BarcodeArchitectureTests.cs:294-310` denetler). **Bir dil eksikse iş bitmemiştir.** Ortak
  `SharedResource.*.resx` / `PageHelpResource.*.resx` **değişmez** (gerekirse dur — XMC-001).
- **Denetim:** önizleme ve indirme okuma — merkezi kayıt yok (değişmez); basım komutu 1 kayıt (değişmez).
- **Korunan yollar (Çekirdek 6):** `.antigravity/**`, `ocelot.json`, `_Layout.cshtml`, Archive, `services/Diten.Building.Blocks/**` dokunulmaz; csproj'a
  paket eklenmez; MOD-0176 `ExpiryEvidencePdfRenderer.cs` ve diğer modül dosyaları değişmez (XMC-001).
- **Git (GIT-002):** `main`'e commit / push yok; **push / PR yok** (modül sonunda, ayrı onayla, öncesinde `origin/main` merge'i); stage **yalnız açık dosya
  yoluyla** (`git add -A` / `git add .` yok); hook / imza atlanmaz; yıkıcı komut yok; `git stash` yalnız etiketli + SHA. İletiler
  `fix(sce): MOD-0182 DL-4 FIX-01 — …`, `fix(web): MOD-0182 DL-4 FIX-01 — …`, taslak `docs(sce): …`.
- **Commit sırası (öneri):** (1) TASLAK eklemeli satırlar → (2) servis: port + önizleme + basım + varlık / DTO + `nosniff` + testler → (3) Web: proxy
  `nosniff` + beyaz listeler + not + 7 resx + testler / vitest. Madde 3 CT'nin ayrı belge commit'i.

## 4. Testler ve sabotajlar

Her sabotaj **üretim koduna**: değişiklik → kırmızı test adı + çıktı özeti → bayt-eşit geri al (sha256 önce = sonra) → yeşil; commit'e girmez.
Testin kendi kopyasıyla ölçmek guard değildir (Çekirdek 10): PDF dili, **üretilen PDF'in metninden** ölçülür (MOD-0176 deseni:
`INVT/Expiry/ExpiryEvidenceTests.cs:339` `Every_language_has_a_FEFO_PDF_and_zh_or_ar_is_English_with_the_note` — testin içindeki asgari PDF metin
okuyucusu; test projesine paket eklenmez; MOD-0176 test dosyası değişmez, desen 0182 testine kopyalanır ya da 0182'nin kendi yardımcısı yazılır).

| # | Vaka (Inventory / Web / vitest) | Sabotaj (üretim kodu) |
|---|---|---|
| T-1a | 7 dilin her biri için önizleme + basım: `pdfLanguage` iki cevapta aynı; önizleme `fields[].label` = PDF'ten çıkarılan alan adları; tr / en / fr / es / ru'da `pdfLanguage = language`; zh / ar'da `pdfLanguage = "en"`, `language` istenen, PDF metni İngilizce alan adlarını içerir | **S-1a:** `PreviewLabelHandler.cs:51`'de satırları istenen dille kur (bugünkü hali) → T-1a kırmızı |
| T-1b | aynı vaka (basım tarafı) | **S-1b:** `CreateLabelPrintJobHandler.cs:86`'da çizilen dil yerine istenen dili kullan → zh / ar PDF metni İngilizce değil → T-1a kırmızı |
| T-1c | Sözleşme testi (`INVT/Barcode/BarcodeDraftContract.cs` deseni): `LabelPreview` ve `LabelPrintJob` kapalı şemada `pdfLanguage` zorunlu | **S-1c:** `LabelPrintModels.cs` `LabelPrintJobDto`'dan `PdfLanguage`'ı kaldır → sözleşme testi kırmızı |
| T-1d | Eski iş (alanı olmayan belge, zh) okununca `pdfLanguage = "en"`; tr ise `"tr"` | **S-1d:** türetmeyi `language` döndürecek şekilde boz → T-1d kırmızı |
| T-1e | Web.Tests (`LabelProxyControllerTests`): önizleme ve iş cevabında `pdfLanguage` proxy'den geçer | **S-1e:** `WEB/Controllers/LabelPrintsController.cs:231` listesinden `pdfLanguage`'ı çıkar → kırmızı |
| T-1f | vitest (`barcode-screens.test.js`): `pdfLanguage ≠ language` iken önizlemede ve ayrıntıda not görünür, eşitken görünmez | **S-1f:** `preview.js`'te not koşulunu her zaman yanlış yap → vitest kırmızı |
| T-1g | 7 dil: `BarcodeL10nAndHelpTests` yeni anahtarı 7 resx'te arar | bir resx'ten notu sil → kırmızı |
| T-2a | Web.Tests: `The_pdf_passes_through_untouched_with_its_hash_and_is_never_cached` (`LabelProxyControllerTests.cs:165`) genişletilir: `X-Content-Type-Options: nosniff` | **S-2a:** `WEB/Controllers/LabelPrintsController.cs` `Download`'dan başlığı kaldır → kırmızı |
| T-2b | Inventory: indirme cevabında `nosniff` (+ `X-Content-SHA256` aynen); başka şirketin işi 404, gövdede PDF yok | **S-2b:** `INV/Api/Controllers/Barcode/LabelPrintsController.cs:64` yanındaki başlığı kaldır → kırmızı |
| T-3 | Var olan `AC3_another_company_or_tenant_finds_no_template_job_file_or_source_of_this_one` (`BarcodeLabelTests.cs:414`) değişmeden yeşil | **S-3:** `LabelComposer.cs:74`'te başka şirketin kaynağı için 422 yerine 404 dön → AC3 kırmızı (madde 3'ün kilidi kanıtlanır) |

Seçenek A seçilirse T-1a / T-1b "zh / ar PDF metni o dilde" olarak, S-1b "çözücü zh / ar yazı tipini vermesin" olarak yeniden yazılır (CT).

**Koşular:**
- **InventoryService filtresiz:** `dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests` — **kendi mongod'u**:
  `INVENTORY_TEST_MONGO` **boş**, **27017 yasak** (bağlanma), `DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"`; aynı anda tek
  Inventory takımı; çıktı dosyaya. `BarcodeScanTests.Two_hundred_consecutive_scans_stay_under_the_p95_bound` yük altında kırmızıysa tek başına iki kez
  koşup yeşilini raporla (bilinen risk, FU-0182-P95).
- **Gateway:** `dotnet test gateway/Diten.ApiGateway.Tests` — sayı dilim başıyla aynı (uç eklenmez).
- **Web:** `dotnet test frontend/Diten.Web.Tests` filtresiz (taban kırmızıları adıyla) + vitest tam (`node_modules\.bin\vitest.cmd run`) +
  `tests/barcode-screens.test.js`.
- **Build:** `Diten.InventoryService`, `Diten.Web` PASS.
- **Platform testi bu brifte yoktur** (koşulmaz). `Diten.AuthService.AccountKindAcceptanceHost.Tests` koşulmaz.

## 5. Kabul kapıları

| # | Kapı | Ölçüm |
|---|---|---|
| K-0 | Taban CT'nin verdiği hat HEAD'i; paket sha `6838d397…`; onay satırı `origin/main`'de; G-4, G-5 kayıtta | §0 |
| K-1 | TASLAK eklemeli (`pdfLanguage`, `nosniff`), `1.0.0-draft`, `FROZEN` yok, koddan önce ayrı commit | §2 B-1 |
| K-2 | T-1a…T-3 test adı + sonuçla; S-1a…S-3 kırmızı → geri al → yeşil | §4 |
| K-3 | Sayaçlar değişmedi (uç, `WriteCommands`, `seen`, koleksiyon listesi, izinler) | §0 madde 5 |
| K-4 | Inventory, Gateway, Web.Tests, vitest yeni kırmızısız | §4 |
| K-5 | 7 resx aynı anahtar kümesi; `ar` RTL | T-1g |
| K-6 | `git diff --stat <dilim-başı>..<dilim-sonu>` yalnız §1 "Dokunulacak dosyalar"; csproj, `ocelot.json`, `.antigravity/**`, MOD-0176 dosyaları boş | rapor |
| K-7 | Madde 3: WP-0182-DL4 `:201` CT commit'iyle düzeltildi | CT |
| K-8 | Canlı turda (CT): zh ve ar etiket önizlemesi + PDF + not, tr kontrol | CT kaydı |
| K-9 | Stage açık yollarla; push / PR yok | rapor |

## 6. Rapor

1. Paket sha256; taban (CT'nin verdiği) ve `merge-base` doğrulamaları; `<dilim-başı>`.
2. G-5 kararı (A / B) ve kayıt yeri.
3. Commit listesi + `git diff --stat`.
4. Sayaçlar önce = sonra (satırın kendisiyle).
5. Takım sayıları önce / sonra (Inventory, Gateway, Web.Tests, vitest); geçersiz koşular ayrı; p95 notu.
6. Vaka ve sabotaj tablosu (üretim dosyası:satır, değişiklik, kırmızı test adı, geri alma sha256, geri yeşil).
7. 7 dilde bir zh ve bir ar işin `language` / `pdfLanguage` değerleri; en büyük PDF baytı (F-4 vakası) önce / sonra.
8. "Canlı turda" kalan maddeler; TASLAK düzeltme önerileri.

## 7. Açık kararlar

| # | Karar | Sahip | Not |
|---|---|---|---|
| A-1 | G-5: madde 1 seçenek A mı B mi (CT önerisi B) | Beste | **KARARLANDI: B** (RR-1, 2026-12-04); FU-0182-PDF-L10N açılır (FU-0176-PDF-L10N ile tek yazı tipi kararı, TBD) |
| A-2 | A seçilirse: yazı tipi ailesi / sürümü, ar şekillendirme yolu (paket mi el yazımı mı), çözücü için XMC-001 onayı (MOD-0176 sahibi) | Beste + CT | düştü (B seçildi); FU-0182-PDF-L10N'ye taşındı |
| A-3 | `nosniff` iki katmanda mı (CT önerisi: Web + servis) yoksa yalnız Web mi; global güvenlik başlığı ayrı iş mi | CT | global iş XMC-001 |
| A-4 | DL-4 denetim kaydının (F-1…F-4) repoya konması ve F → madde eşlemesinin doğrulanması | CT | kayıt bulunamadı |
| A-5 | Taban (G-3) ve kod kuyruğu sırası (G-4: MOD-0143 F-1'den sonra) | CT | **kapalı** — `9b57823f9`, FIX-01 sıradaki (RR-2) |

## 8. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Backend:** `handler-design`, `response-envelope`, `api-conventions`, `ports`, `entity-versioning` (yeni alan, eski belge), `configuration-safety`.
- **UI / dil:** `localization-standard` (7 dil), `unauthorized-surface-standard` (UAS-001).
- **Kanıt:** `status-reporting-and-evidence`, `dev-runbook`.

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.
