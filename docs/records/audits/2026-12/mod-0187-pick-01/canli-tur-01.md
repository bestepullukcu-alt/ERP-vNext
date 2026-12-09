# WP-0187-PICK-01 — canlı tur 01 (MOD-0187 Hasar Talepleri sevkiyat seçicisi)

- **Tarih:** 2026-12-09. **Yürüten:** merkez CT, Beste ile birlikte (Beste oturumu kendisi açtı). Bu kayıt push, PR ya da merge izni değildir.
- **Koşul kaynağı:** `ct-kabul-01.md` Koşul 1 (CCC-46). **Ortam:** yerel filo, MVP-1 hattı `f94d92e27` (PICK-01 birleşmesi); Web 5001 → Gateway 5000.
- **Yazım:** hiçbir kayıt oluşturulmadı; yalnız okuma uçları (`api/eligible-shipments`, liste) çağrıldı. "Talep Oluştur" basılmadı.

## Sonuç: **KOŞULLU** — 1 ORTA bulgu (B-1) karar bekliyor; üç madde ölçülemedi

| # | Kontrol | Sonuç |
|---|---|---|
| 1 | İki şirket, şirket ayrımı | AZERBAIJAN RO: oluşturma ve süzgeç seçicisi boş ("Eşleşen sevkiyat yok."). GMG-GRAND MEDICAL ILACLARI LTD STI: oluşturma 2, süzgeç 6 satır. 36 şirketin hepsi tarandı (`any=true`): yalnız GMG'de sevkiyat var. Şirketler arası sızıntı yok. ✓ |
| 2 | Uygun / uygun olmayan sevkiyat | GMG oluşturma seçicisi yalnız 2 `Delivered` sevkiyatı gösteriyor; aynı şirketin `Planned` (2) ve `Draft` (2) sevkiyatları oluşturmada yok, süzgeçte var. ✓ |
| 3 | Satır metni | `numara · müşteri · durum · tarih`; müşterisi olan satırda "PH-192739 · 5M MİGROS ALIŞVERİŞ MAĞAZASI", müşterisiz satırda "Eski kayıt". GUID metin olarak yazılmıyor (numara `SHP-…`). ✓ |
| 4 | Seçim | Oluşturmada satır seçildi, alan seçili metni gösteriyor; şirket değişince seçim temizleniyor (kod `onFormCompany`). ✓ |
| 5 | Süzgeç seçicisi | **B-1** (aşağıda) |
| 6 | Esc | Açık seçici listesindeyken Esc, listeyi değil **tüm paneli** kapatıyor; odak "Talep Ekle"ye dönüyor. Gözlem G-1 |
| 7 | Kaydetme reddinden sonra odak | **Ölçülmedi** — gerçek ret için gönderim gerekir; kayıt yazma izni istenmedi |
| 8 | `crm.account.read` olmayan kullanıcı | **Ölçülmedi** — ikinci kullanıcı oturumu yok |
| 9 | İadeler seçicisinin aynı davranması | **Ölçülmedi** — bu turda İadeler açılmadı |

## Bulgular

**B-1 | ORTA | Süzgeç seçicisi, süzgeçte seçili şirketi değil, son "Uygula"daki şirketi sorguluyor**

- Adım: süzgeci aç → şirketi AZERBAIJAN RO'dan GMG'ye çevir → sevkiyat seçicisini aç → "Eşleşen sevkiyat yok."
  Ağ: istek `legalEntityId=8d34a525…` (AZERBAIJAN). "Uygula"dan sonra aynı seçici GMG'nin 6 sevkiyatını listeliyor.
- Kod: `index.js` `shipmentPicker(…, any)` → `any ? legalEntityScope : formScope()`; `legalEntityScope` yalnız `applyFilters`'ta güncelleniyor.
- Bu iş notuna **uygun** (WP §2.5: "Süzgeç seçicisi … `legalEntityScope` — sayfanın uygulanmış şirketi"); hata uygulamada değil, tasarımda.
- Etki: kullanıcı süzgeç şirketini değiştirip seçiciyi açınca eski şirketin sevkiyatlarını görür ya da boş liste görür; eski şirketten bir
  sevkiyat seçip "Uygula"ya basarsa yeni şirket + başka şirketin sevkiyatı birlikte uygulanır (arka uç doğrular, sonuç boş liste).
- İadeler'de aynı satır var ama İadeler'in satır içi süzgeç şirketi yok (şirket sayfa seçicisinden, yeniden yüklemeyle); bu yüzden sorun Claims'e özgü.
- **Öneri:** süzgeç seçicisi `filterLegalEntity`'nin o anki değerini kullansın (`any ? (filterLegalEntity.value || legalEntityScope) : formScope()`),
  WP §2.5 satırı buna göre düzeltilsin, T-testine bir vaka eklensin. Küçük Web işi; PICK-01 dalında ya da BRD işiyle birlikte.

**G-1 | DÜŞÜK | Esc açık listede tüm paneli kapatıyor**

- Beklenen yaygın davranış: ilk Esc listeyi, ikinci Esc paneli kapatır. Panel kapanınca girilen değerler kaybolur.
- İş notunda Esc ölçütü yok; odak dönüşü doğru. Karar: düzeltme mi, kabul mü (Beste).

**G-2 | DÜŞÜK | Süzgeç seçicisinin açılır listesi dar**

- Liste seçici genişliğinde açılıyor; satır metni sarılıyor ve yatay kaydırma çubuğu çıkıyor (617 px pencere). Görsel; bloklayıcı değil.

## Açık kalanlar

- Madde 7, 8, 9 ölçülmedi. 7 için yerel geliştirme verisine bir deneme talebi yazma izni gerekir; 8 için `crm.account.read` olmayan bir test kullanıcısı.
- B-1 ve G-1 kararı Beste'de. Karar verilmeden iş "canlıda doğrulandı" sayılmaz.

## Kararlar (Beste 2026-12-09, "önerilerin gibi"; CT zinciri CCC-108)

1. **B-1 düzeltilir:** süzgeç seçicisi `filterLegalEntity`'nin o anki değerini kullanır; WP-0187-PICK-01 §2.5 satırı düzeltilir; T-testine vaka eklenir.
   Web işi WP-0187-BRD-01 ile aynı dalda yapılır.
2. **G-1 düzeltilir:** ilk Esc yalnız açık listeyi, ikinci Esc paneli kapatır. B-1 ile aynı iş.
3. **Madde 7 ve 8** (kaydetme reddinde odak, `crm.account.read` olmayan kullanıcı) ve **madde 9** (İadeler) B-1/G-1 düzeltmesinden sonra
   canlı tur 02'de ölçülür; bu turda kayıt yazılmadı.
4. Sıra: CCC-108 → WP-0187-BRD-01 ready-for-dev (B-1, G-1 dahil) → BRD kodu.
