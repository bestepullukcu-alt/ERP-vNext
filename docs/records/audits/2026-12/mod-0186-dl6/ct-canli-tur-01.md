# MOD-0186 DL-6 — CT canlı tur kaydı (RC-8)

- **Tarih:** 2026-12-04, 17:03–17:06 (Europe/Istanbul). **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **Ortam:** geliştirme filosu, 12 servis, `dotnet watch`. Ana kopya MVP-1 hattında `fc350594e`:
  - `0b74681fe`: origin/main `fa6b5d517`
  - `fc350594e`: DL-6 `fab782ddb`
- **Yol:** Tarayıcı → Web 5001 (`SupplyChainReturnsController`) → Gateway 5000 → SupplyChain 5066. Doğrudan servis çağrısı yapılmadı.
- **Kullanıcı:** Beste kendisi giriş yaptı; şifreyi CT girmedi.
- **Kiracı ve veri:** Tüzel kişilik GMG (`1754b820-…`). Uygun sevkiyatlar yalnız bu tüzel kişilikte vardı; LE-001…LE-005'te sıfırdı. Geliştirme veritabanı `diten_supplychain_dev`; üretim verisine dokunulmadı.

## 1. Adımlar (arayüzden)

| Adım | İstek | Sonuç |
|---|---|---|
| Oluştur | `POST /SupplyChain/Returns/api`. Sevkiyat `SHP-db807cf3…` (Teslim Edildi), satır 1, miktar 1, neden DAMAGED | **201**, "İade oluşturuldu". RMA-23D0DC4AE84D4372B2F7518D9136FDB2, iade kimliği `23d0dc4a-e84d-4372-b2f7-518d9136fdb2` |
| Onayla | `POST …/transition` → Authorized | **200** |
| Yolda | `POST …/transition` → InTransit | **200** |
| Teslim al | `POST …/transition` → Received; depo D01, lokasyon KBL-01 | **200**. Satır 1 "Stok kaydedildi" (Posted, `EvidenceType = inventory-customer-return`) |

## 2. Saklı kök (salt okunur ölçüm, `diten_supplychain_dev`)

| Koleksiyon | Ölçüm |
|---|---|
| `returns` | `Status = Received`, `CorrelationRoot = 9d90799e-b95b-4dbf-a9ca-b32670833a58` |
| `returns_audit` | 4 satır: None→Requested, Requested→Authorized, Authorized→InTransit, InTransit→Received. **Dördünde de** `CorrelationRoot = 9d90799e…` |
| `returns_receipts` | Oluşturma satırı `CorrelationRoot = 9d90799e…`, durum 201. Üç geçişin satırları kendi istek korelasyonlarını taşıyor (`f7f38af8…`, `2457581f…`, `06d6de22…`), durum 200 |

Sonuç: saklı kök, oluşturma isteğinin Gateway'den gelen korelasyonudur. Sonraki geçişler kökü değiştirmez. Bu, RC-8'in "saklı kök = Gateway'in create korelasyonu" maddesidir.

## 3. Ölçülemeyen

- **`X-Client-Correlation-Id` maddesi canlıda ölçülmedi.** Tarayıcı Gateway'e doğrudan gidemez ve Web adaptörü bu başlığı iletmez. Gateway'e doğrudan istek için kullanıcının token'ı gerekir; CT token çıkarmaz. Bu madde otomatik testlerle kapanmış sayılır (geliştirici raporu RC-1…RC-9 ve CT'nin bağımsız koşusu, `ct-kabul-01.md` §2).

## 4. Turda görülen, DL-6'ya ait olmayan bulgular (ayrı iş)

| # | Bulgu | Not |
|---|---|---|
| CT-T1 | Ayrıntı sayfasındaki "Karantina kayıtları" kutusu "yüklenemedi" diyor: `GET …/api/{returnId}/holds` → 503 `DEPENDENCY_UNAVAILABLE` | Eski iadede (`23662329…`) de aynı sonuç; DL-6'dan gelmiyor. Gateway → Inventory `/api/quarantine/holds/by-source` yolu ayrıca ölçülecek. |
| CT-T2 | "Yeni İade" penceresi tüzel kişiliği sayfada seçili olandan (GMG) değil, listenin ilkinden (AZERBAIJAN RO) başlatıyor | Kullanıcı yanlış tüzel kişilikte iade açabilir. Ekran kusuru, ayrı iş. |
| CT-T3 | Aynı pencerede aynı uyarı iki kez yazıyor ("Yalnız teslim edilmiş ya da kapanmış…" ve "Yalnızca Teslim Edildi veya Kapandı…") | Metin tekrarı, ayrı iş. |
| CT-T4 | `returns_outbox`: 8 satırın 8'i `Pending` | Olay gönderimi bu filoda çalışmıyor olabilir; DL-6 kapsamı dışı, ayrıca ölçülecek. |

### 4.1 Teşhis ve karar (2026-12-04, salt okunur teşhis + Beste'nin seçenekli yanıtı)

| # | Kök neden | Karar |
|---|---|---|
| CT-T1 | Inventory `listHoldsBySource` uç noktasını sunmuyor (`QuarantineController.cs:21-22`, FU-0175-Q5-03). `by-source` `holds/{holdId}` rotasına düşüp 404 alıyor; Web adaptörü (`SupplyChainReturnsController.cs:292-293`, `:430-434`) bunu 503'e çeviriyor. Gateway rotası ve port doğru. | **İş B açılır** (MOD-0175, FU-0175-Q5-03; XMC-001 onayı Beste'den). Sonra karantina kutusu canlıda yeniden ölçülür. |
| CT-T2 | `Returns/index.js:518` seçimi yalnız `option.selected` ile yapıyor; `openCreate` (`:765-768`) `form.reset()` sonrası select ilk öğeye dönüyor. | **İş A** (MOD-0186 Web). Aynı desen Carriers / Claims / Loads'da var → canlıda salt okunur ölçülür. |
| CT-T3 | `_CreateEditOffcanvas.cshtml:45` `ShipmentPickerHelp` ve `:51` `EligibilityNote` aynı kuralı yazıyor; paket §35.3 `EligibilityNote`'u tutar. | **İş A** (MOD-0186 Web). |
| CT-T4 | Tasarım gereği: Returns outbox'ı için yayımcı yok (`ReturnOutboxStore.cs:5`; paket :564, :605, :620, :643, :647). | **Kusur değil — kapandı.** Olay yayımı paketin "Still open" maddesi olarak kalır. |
| "中文" (MOD-0182 turu) | Tarayıcıda yeniden ölçüldü: bağlantının erişilebilir adı "中文" (görünür metin). İlk turdaki boş ad ölçüm aracından. | **Kusur değil — kapandı.** |

### 4.2 Düzeltmelerin canlı doğrulaması (2026-12-04 19:25, filo MVP-1 hattı `f60f16965`)

- Hat: `02787331f` (İş A, `adc6d29c9`) + `f60f16965` (İş B, MOD-0175 FU-0175-Q5-03 `ae35c0cb6`). Filo sırayla yeniden başlatıldı, tüm servisler ayakta.
- **CT-T2 kapandı:** Sayfa tüzel kişiliği GMG iken "İade Ekle" penceresi GMG ile açıldı.
- **CT-T3 kapandı:** Pencerede uygunluk kuralı bir kez yazıyor; yardım metni "Sevkiyat numarası ya da kaynak belge numarasıyla arayın; her sonuçta müşteri ve tarih görünür."
- **CT-T1 kapandı:** `GET /SupplyChain/Returns/api/23d0dc4a-…/holds` → **200**; satır 1 `holds: [KRN-2026-0007, Open]`, `linesMatched: true`. Ayrıntı sayfasının "Karantina kayıtları" sütununda `KRN-2026-0007 (Açık)` bağlantısı görünüyor. Tur iadesinin teslim alınması gerçekten `SourceDocument` = MOD-0186 / iade kimliği taşıyan bir karantina kaydı açmış (WP-0175-Q5-03 K-10 ayrı teşhis işi gerekmez).

## 5. Sonuç

**RC-8 karşılandı.** Oluşturma ve üç geçiş gerçek Gateway üzerinden başarılı oldu; saklı kök oluşturma korelasyonu ve sabit kaldı. `X-Client-Correlation-Id` maddesi otomatik testlere dayanır (§3). `ct-kabul-01.md`'deki KOŞULLU kabul bu kayıtla **KABUL** olur. Push ve PR modül sonunda, Beste'nin açık onayıyla yapılır.
