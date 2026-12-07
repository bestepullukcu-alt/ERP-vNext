# MOD-0182 WP-0182-DL3 (okutma oturumu bağlama, X-2 / X-3) — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** WP-0182-DL3 (HAZIR; G-8 kapandı `c9863f34b`). **Pack:** `MOD-0182-barcode-rfid.md` r9, sha256 `6838d39732463477…`.
- **Kararlar:** CCC-33…39, CCC-69, CCC-72, CCC-78, CCC-79.
- **Dal:** `feature/sce/mod-0182-dl3-scan-binding`, taban `b47e216bf` (MVP-1 hattı), uç `0d61857fa`, 9 commit, push edilmedi.
  Worktree: `C:/Users/Ali/erp-vnext-wt-0182-dl3`.
- **Sonuç:** **KABUL — KOŞULLU.** Bloklayan bulgu yok. Koşul: §4'teki sahip kararları; özellikle 1. madde (D-2(b) metni ekranda görünmüyor).

## 1. Kapsam

- `b47e216bf..0d61857fa`: 78 dosya, +2023 / −69.
- Sözleşme yaml'ları, fikstürler, `ocelot.json`, `.antigravity/**` değişmedi. WMS 1.4.0 / COUNT 1.4.0 dondurması (CCC-78) olduğu gibi.
- **AC-41 (CT ölçtü):** test ağacında `INVT/Warehouse` ve `INVT/CycleCount` farkı **0 satır**; 0178/0181'in kendi testleri değişmedi.
- **Yeni koleksiyon:** `wms_barcode_session_bindings`, tekil `ux_wms_barcode_session_binding` (X-5 10 → 11).
- **Sayaçlar değişmedi** (geliştirici ölçümü): Gateway 141, merkezi denetim yazma komutu 156, `WithTransactionAsync(` 21.

## 2. Bağımsız CT ölçümü

Ayrık detached LF worktree @ `0d61857fa`. `INVENTORY_TEST_MONGO` ayarsız (suite kendi replica set'ini açar). 27017–27021 kullanılmadı.

- **InventoryService tam suite (filtresiz):** **2790 / 0 / 4 atlanan**. Geliştiricinin ölçümüyle aynı (taban 2755).

Sabotajlar: süzgeç `Barcode|WmsBundleContract`. Geri alma `git checkout`; her birinde sha256 önce = sonra, `git status` temiz; worktree kaldırıldı.

| # | Değişiklik (üretim) | Kırmızı |
|---|---|---|
| CT-S1 | `BarcodeIndexConfiguration.cs` bağlama dizini `Unique = false` | `AC43_of_two_concurrent_confirmations…` |
| CT-S2 | `ScanSessionRules.Evaluate`: kullanıcı süzgeci kaldırıldı (başkasının olayı da sayılır) | 5: iki birim kuralı, `AC44_W2_…`, `AC41a_AC42_AC45_count…`, `AC41a_putaway…` |
| CT-S3 | `ScanSessionRules.cs:127` raf eşitliği devre dışı (`&& false`) | 2: `AC44c_the_confirmations_bin_must_be…`, `An_overridden_wrong_location…` |

CT-S3'ün ilk denemesi geçersizdi. Git Bash `// CT sabotage` argümanını MSYS yol dönüşümüyle `/ CT sabotage` yaptı ve derleme hatası verdi.
İfade içinde devre dışı bırakılarak yeniden koşuldu; yukarıdaki sonuç budur. Ders: Git Bash'te `/` ile başlayan sabotaj argümanı kullanma.

**Geliştirici ölçümü (CT tekrarlamadı):**
- 17 sabotajın 17'si kırmızı; geri alma sonrası 296 / 296.
- Web.Tests 25 kırmızı, taban ve son aynı küme (`PvgCaseIntakeTriageWebTests` 24, `ReturnDetailsBehaviorTests` 1). Bu dilimle ilgisi yok.
- vitest 2 kırmızı, taban ve son aynı (Windows yol ayırıcısı).
- Gateway 477 / 477, mimari 232 / 232.
- Ayrıntı: `scratchpad/d3x/sab-results.jsonl`.

## 3. Kod okuması (CT)

- **A-1:** reddedilen yerleştirmede bağlama kalır, oturum harcanır. Bağlama, onay kaydıyla aynı birinci işlemde yazılır. Yeniden onay
  yeni okutma ister.
- **İşlem handle'ı yansıtmayla bulunuyor.** 0178/0181'in WriteSession'ı private olduğu için handle BFS ile aranıyor (derinlik 3; işlem
  yoksa bağlama yazılmaz). S-42b işlem dışı yazımı yakalıyor, yani davranış kanıtlı. Ama 0178/0181'in iç yapısı değişirse sessizce
  kırılabilir; açık arayüz önerilir (§4, 2. madde).
- **Pack satır kaymaları:** `WarehouseRequestReader :285` → `:318` / `:340`; `AddCountLineHandler` eski `:63` / `:102`.
  `PutawayPostingEngine:137` ExpiryQuarantine pin'i değişmedi. Sonraki pack revizyonunda düzeltilir.

## 4. Açık (sahip kararı)

1. **D-2(b) metni ekranda görünmüyor (XMC-001).** `BARCODE_SESSION_REQUIRED` / `_CONSUMED` için resx anahtarları 21 dosyada var. Ancak
   şu üç yer bu kodu metne eşlemiyor, bu yüzden ekran genel hatayı gösterir:
   - `WarehouseProxy.cs` (`WarehouseErrorMessages`)
   - `CycleCountProxy.cs` (`KeyFor`)
   - `CycleCountsController`

   CT önerisi: izin; aynı dalda küçük ek commit.
2. **Açık arayüz.** CT önerisi: şimdilik kabul; 0178/0181'e açık işlem arayüzü kuyruk sonunda küçük iş.
3. **Pack'ten çıkarımlar** (pack bunları açıkça söylemiyor):
   - Okutulan her adımın son olayı "alınmış" olmalı.
   - Bulunan satırda `lineRef` null.
   - `SerialSeenInSession` Count uyarılarını da kapsar (F-4).
   - AddCountLine'da kapı `NotCounting`'den sonra, kapsamdan önce.

   CT önerisi: kabul; sonraki pack revizyonunda metne alınır.
4. **Canlı tur** (1)–(6) koşulmadı; hat → main birleşmesinden sonra.
