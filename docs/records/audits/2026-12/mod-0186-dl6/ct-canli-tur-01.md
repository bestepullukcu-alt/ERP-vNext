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

## 5. Sonuç

**RC-8 karşılandı.** Oluşturma ve üç geçiş gerçek Gateway üzerinden başarılı oldu; saklı kök oluşturma korelasyonu ve sabit kaldı. `X-Client-Correlation-Id` maddesi otomatik testlere dayanır (§3). `ct-kabul-01.md`'deki KOŞULLU kabul bu kayıtla **KABUL** olur. Push ve PR modül sonunda, Beste'nin açık onayıyla yapılır.
