# MOCKUP BRIEF — MOD-0147 Tedarikçi Karnesi (Supplier Performance & Risk, D-17)

> Tarih: 2026-12-03 · Hazırlayan: merkez CT (NN-8). Onaylayan: Ali (GMG-ERP, NN-9 — revizyonun onay satırı; bu brief onay değildir).
> **Kaynaklar (okunan):**
> - Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` @ `origin/main` `9ecce653c`
>   (paketin son değiştiği commit `13954a8d3`, 2026-10-28). Aşağıda **`P:satır`** bu dosyanın satırıdır.
> - Sözleşme: `docs/analysis/contracts/supplier-performance.openapi.yaml` @ `origin/main` (FROZEN v1.0.0, `eb1306590`). **`C:satır`**.
> - Tedarikçi sözleşmesi (yalnız tedarikçi seçici ve ad gösterimi için): `docs/analysis/contracts/supplier.openapi.yaml` @ `origin/main`. **`S:satır`**.
> - Kararlar: `docs/records/decisions/2026-12/mod0147-d17-supplier-scorecard-ui-owner-decision-01-DRAFT.md` (**`D:satır`**; Seçenek B,
>   §5 revizyon kapsamı), `ct-owner-decisions-2026-12-03-08.md` MM-1 (MOD-0147 merkezde, sahip kararları Beste'nin),
>   `ct-owner-decisions-2026-12-03-09.md` NN-7 (B), NN-8 (mockup'ı CT hazırlar, revizyondan önce), NN-9 (onaylayan Ali).
>
> **Mockup yapana not:** Mockup paket kurallarını **geçersiz kılmaz**; kural ile ekran çelişirse kural kazanır ve çelişki §8 "Açık sorular"a
> yazılır. Paket bugün "UI — none in v1" der (`P:48`, `P:532-546`); bu ekranlar D-17 revizyonunun **DL-4 ekran** dilimi içindir (`D:69-74`)
> ve kod yalnız revizyon + CT-APR-02 + CT-APR-01 sonrasında, etkinleştirme kapıları kapanınca başlar (`D:14-17`, `P:77-83`).
> Görsel dil mevcut kiracı kabuğudur (`frontend/Diten.Web`, `_LayoutTenantShell.cshtml`; sol menü, üst çubuk, şirket seçici, kartlar,
> açık / koyu tema). **Uydurma alan yok:** her alan §7'deki tabloda bir paket ya da sözleşme satırına bağlıdır.

## BAĞLAM
- **Kullanıcılar (izne göre, rol adına göre değil — `P:569-582`):** satın alma / tedarikçi kalite sorumlusu (değerlendirme oluşturur,
  `.evaluate`), yayınlayan yönetici (taslağı gönderir ve karne yayınlanır, `.publish`), okuyucu (karne ve değerlendirmeleri görür, `.read`).
  v1'de görev ayrılığı yok: aynı kişi hem `.evaluate` hem `.publish` tutabilir (`P:46`, `P:579-580`).
- **Ne:** bir tedarikçinin bir takvim ayındaki performansı. Değerlendiren dört metriğin değerini **elle girer** (`P:44`, `P:285-286`);
  sunucu genel puanı ve risk bandını hesaplar; gönderilince değişmez bir **karne** yayınlanır (`P:452`, `P:528`, `P:593`).
- **Akış:** Yeni değerlendirme (tedarikçi + ay + 3 ya da 4 metrik) → **Taslak** (sunucu puanı ve bandı döner) → Gönder → **Yayınlandı**
  + karne. İptal, düzeltme ve silme yok (`P:168-171`, `P:325-337`).
- **Kapsam:** her kayıt Kiracı + Şirket (Legal Entity) ile sınırlı; şirket üst çubuktaki şirket seçiciden gelir (`X-Legal-Entity-Id`,
  `P:378-380`). Yabancı kiracı / şirket kaydı **404**, varlık bilgisi sızmaz (`P:236`, `P:525`).
- **v1 dışında (çizilmez):** risk kayıtları ve risk ekranı (`P:41-42`, MOD-0216 TPRM sonrası), hesaplanan metrikler (v1.1, `P:44`),
  "yetersiz veri / 5 teslim satırı" kuralı (v1.1, `P:301-302`), tedarikçi portalı (MOD-0148, `P:443`).
- **Görünen kod yok (RCS-001):** v1 yalnız opak `evaluationId` / `scorecardId` gösterir; `MG-…` biçimli kod BL-565 gelince ayrı revizyonla
  (`P:142-145`). Mockup kendi sayaç ya da kod biçimi çizmez.

## 1) KARNELER — liste (yayınlanmış karneler) — rota önerisi `/SupplyChain/SupplierScorecards` (menüde; rota ve menü grubu açık soru §8)
### 1.1 Üst bilgi kartları (isteğe bağlı, yalnız listedeki veriden sayılır)
- Toplam karne (`total`, `C:477`) · bant dağılımı (LOW / MEDIUM / HIGH / CRITICAL sayıları — listedeki `riskLevel`'den, `C:468`).
  Sunucu özeti yok; kartlar yalnız dönen sayfadan sayılırsa bu belirtilir (açık soru Q-4).
### 1.2 Tablo
- **Sütunlar:** tedarikçi kodu (`supplierId`, `C:463`) + tedarikçi adı (MOD-0140'tan okunur, saklanmaz — açık soru Q-2), dönem
  (`periodStart`–`periodEnd`, ay olarak "Ekim 2026", `C:464-465`), genel puan (`overallScore`, iki ondalık, `C:467`), risk bandı rozeti
  (`riskLevel`, `C:468`), metrik sayısı (3/4, `metrics[]`, `C:466`), yayın zamanı (`publishedAt`, `C:469`), karne no (`scorecardId`, opak,
  `C:461`).
- **Süzgeçler (yalnız sözleşmedekiler, `C:139-143`):** tedarikçi (`supplierId` — kanonik kod tam eşleşme; eski kod bulunmaz, `P:121-122`),
  dönem başlangıç / bitiş (`periodFrom`, `periodTo`), risk bandı (`riskLevel`).
- **Sayfalama:** `listSupplierScorecards` sözleşmede `page` / `pageSize` taşımaz (`C:139-143`, `C:472-479`) — DataTable kararı açık soru Q-3.
- **Satır eylemi:** yalnız "Aç" (karne detayı). Düzenle / Sil / İptal **yok** (karne değişmez, `P:528`).

## 2) KARNE DETAYI — rota önerisi `/SupplyChain/SupplierScorecards/{scorecardId}`
- **Başlık:** tedarikçi kodu + adı (Q-2), dönem, risk bandı rozeti, genel puan (büyük), "Yayınlandı" ve `publishedAt`.
- **Metrik tablosu (`metrics[]`, `C:466`, `C:400-406`):** kod ve ad (`OTD` Zamanında teslim, `QTY_ACC` Miktar doğruluğu, `QUAL_ACC` Kalite
  kabul oranı, `INV_MATCH` Fatura eşleşme oranı — `P:290-295`), değer (`score`), ağırlık (`weight`, her zaman 25, `P:155-157`), formül
  açıklaması (bilgi ipucu, `P:292-295`). **Ölçülmeyen metrik satırı "Bu dönemde veri yok" olarak gösterilir**; sözleşmede ayrı işaret
  yoktur, yokluk listedeki eksiklikten anlaşılır (`P:157`, `P:299-300`).
- **Bant açıklaması (bilgi kutusu):** `[90–100] Düşük`, `[75–90) Orta`, `[50–75) Yüksek`, `[0–50) Kritik`; bant yuvarlanmamış değerden
  hesaplanır — bu yüzden 90,00 görünen bir puan "Orta" olabilir (`P:150-153`, `P:184`). Bant bir risk kaydı açmaz (`P:153`).
- **İlişkili değerlendirme:** `evaluationId` bağlantısı (`C:462`) → değerlendirme detayı.
- **Değişmezlik notu:** "Yayınlanmış karne değiştirilemez; sonraki politika değişiklikleri bu karneyi yeniden yazmaz." (`P:237`, `P:304`).
  Politika sürümü (`supplier-score-policy/1`) sözleşmede alan olarak yok — gösterim açık soru Q-6.
- **Yabancı kimlik:** başka kiracı / şirket ya da olmayan `scorecardId` → tek tip "Karne bulunamadı" (404 `UNKNOWN_SCORECARD`, `C:644-646`);
  "başka şirkete ait" gibi bir ayrım **gösterilmez** (`P:236`).

## 3) DEĞERLENDİRMELER — liste — rota önerisi `/SupplyChain/SupplierEvaluations`
- **Sütunlar (`Evaluation`, `C:416-430`):** değerlendirme no (`evaluationId`, opak), tedarikçi kodu + adı (Q-2), dönem, durum rozeti
  (`status`), genel puan (`overallScore`), risk bandı (`riskLevel`), sürüm (`version`).
- **Durumlar (rozet, `C:388`):** **Taslak** (`DRAFT`) · **Yayınlandı** (`PUBLISHED`). `CANCELLED` sözleşme enum'unda var ama v1 hiç
  üretmez (`P:325-326`) — süzgeçte gösterilip gösterilmeyeceği açık soru Q-5.
- **Süzgeçler (`C:35-42`):** tedarikçi (`supplierId`), durum (`status`), dönem başlangıç / bitiş (`periodFrom`, `periodTo`).
- **Sayfalama:** sunucu tarafı (`page` ≥ 1, `pageSize` 1–200, varsayılan 50; yanıtta `total`, `C:41-42`, `C:431-440`).
- **Eylemler:** üstte "Yeni değerlendirme" (yalnız `.evaluate`), satırda "Aç"; taslak satırında "Gönder" (yalnız `.publish`).
  **Sil / Düzenle / İptal yok** (`P:170-171`; taslağı düzenleme işlemi sözleşmede yok, `C:31-133`).

## 4) DEĞERLENDİRME DETAYI — rota önerisi `/SupplyChain/SupplierEvaluations/{evaluationId}`
- Başlık: tedarikçi, dönem, durum çizgisi (Taslak → Yayınlandı), genel puan + bant (sunucunun hesabı, `P:471`), sürüm.
- Metrik tablosu: Karne detayıyla aynı (`metrics[]`, `C:425`).
- **Not (`notes`)**: oluşturmada gönderilir (≤ 2000, `C:415`) ama `Evaluation` yanıtı taşımaz (`C:416-430`) — gösterim açık soru Q-7.
- **Taslakta "Gönder" (yalnız `.publish`):** onay penceresi — "Gönderince karne yayınlanır ve **değiştirilemez**." Alanlar:
  açıklama (`comment`, isteğe bağlı, ≤ 1000, `C:446`). `submittedAt` kullanıcıdan alınmaz; istemci gönderim anını yazar (`C:445`; açık soru Q-8).
  `If-Match` = ekrandaki `version` (`C:376-381`).
- **Gönderim sonucu:** başarıda "Karne yayınlandı" + `scorecardId` bağlantısı (`C:447-456`).
- **Yayınlandı durumunda:** salt okunur; "Karneyi aç" bağlantısı.

## 5) YENİ DEĞERLENDİRME — yan panel (offcanvas) — `createSupplierEvaluation` (`C:58-93`)
**Alanlar:**
1. **Tedarikçi** (zorunlu) — seçici; değer kanonik `SUP-` kodu ya da master uuid (`P:88-91`). Eski (legacy) kod yazılamaz / seçilemez.
   Seçicinin hangi MOD-0140 listesinden beslendiği açık soru Q-1 (`listSuppliers` `S:45`; `listEligibleSuppliers` yalnız Active ilişkileri
   verir `S:101-103`, oysa v1 her ilişki durumunu değerlendirir `P:115-117`).
2. **Dönem (ay)** (zorunlu) — ay seçici; `periodStart` = ayın ilk günü, `periodEnd` = son günü, UTC (`P:168-169`, `P:555`). Serbest tarih
   aralığı yok.
3. **Metrikler** — dört sabit satır (`OTD`, `QTY_ACC`, `QUAL_ACC`, `INV_MATCH`, `P:164`, `P:290-295`). Her satırda: "Veri var" anahtarı,
   değer (yüzde, 0–100, en çok 4 ondalık, `P:150-151`, `P:556`), ağırlık **25 salt okunur** (`P:155-158`), formül ipucu.
   **En az 3 metrik**; 2 ya da daha az seçiliyse "Oluştur" pasif + neden ("En az 3 metrik girilmeli", `P:157-159`).
4. **Not** (isteğe bağlı, ≤ 2000, `C:415`). Kişisel veri yazılmaması ipucu (denetim yalnız uzunluk + özet tutar, `P:656-659`).
- **Puan önizlemesi:** sunucu hesaplar (`P:471`); istemci önizlemesi olup olmayacağı açık soru Q-9. Mockup önizleme **çizmez**; oluşturunca
  taslak detayında sunucunun puanı görünür.
- **Ön koşul bilgi kutusu (yalnız oluşturma izni olana):** oluşturma, tedarikçinin şirketle ilişkisini MOD-0140'tan okur; rolün ayrıca
  `procurement.suppliers.eligibility.read` ve `mdm.legal-entities.read` izni olmalı (`P:93-104`). Bunlar mevcut anahtarlardır; yeni anahtar
  yoktur.
- **Hata eşlemesi (panelde, alanın yanında ya da üst uyarı; metin kullanıcı dilinde, kod gösterilmez, `correlationId` "Destek kodu"):**

| Yanıt | Ekranda | Kaynak |
|---|---|---|
| 404 `UNKNOWN_SUPPLIER` | "Tedarikçi bulunamadı ya da bu şirketle ilişkisi yok." (başka kiracı / şirket ayrımı yok) | `P:105-108`, `C:638-640` |
| 422 `SUPPLIER_CODE_NOT_CANONICAL` | "Eski tedarikçi kodu kullanılamaz; SUP- kodunu seçin." | `P:88-91` |
| 422 `BUSINESS_RULE_VIOLATION` | metrik / dönem kuralı (3'ten az, bilinmeyen / tekrarlı kod, ağırlık ≠ 25, değer aralık dışı, ay değil) | `P:157-159`, `P:168-169` |
| 409 `DUPLICATE_EVALUATION` | "Bu tedarikçi ve ay için zaten bir değerlendirme var." + mevcut kayda bağlantı (Q-10) | `P:135`, `P:169-170` |
| 403 `FORBIDDEN` | "Bu işlem için yetkiniz yok (tedarikçi uygunluk okuması)." | `P:124-127` |
| 503 `SUPPLIER_BASE_UNAVAILABLE` | "Tedarikçi servisine ulaşılamadı; kayıt oluşturulmadı. Tekrar deneyin." | `P:123`, `C:665-667` |
| 503 `DEPENDENCY_UNAVAILABLE` | "Şirket doğrulaması yapılamadı; kayıt oluşturulmadı." | `P:100-102` |
| 503 `PERSISTENCE_UNAVAILABLE` | "Sonuç bilinmiyor; aynı işlemi tekrar deneyin (çift kayıt oluşmaz)." | `P:386-388`, `P:403-404` |
| 200 (yeniden gönderim) | özgün taslak gösterilir (ayrı mesaj yok) | `P:401-403` |

- Tekrar denemede aynı `Idempotency-Key` kullanılır (çift kayıt yok, `P:552`, `P:401-405`); bu ekranda görünmez, geliştiriciye not.

## 6) DURUMLAR (her ekranda çiz)
- **Boş liste:** "Bu şirkette henüz yayınlanmış karne yok." (izin varsa "Yeni değerlendirme" bağlantısı, değerlendirmeler ekranında).
- **Yükleniyor:** tablo yerinde iskelet satırlar.
- **Hata:** "Tedarikçi performans servisine ulaşılamadı." + Destek kodu (`correlationId`, `P:399-400`) + "Tekrar dene"; 503
  `DEPENDENCY_UNAVAILABLE` (`P:137-140`).
- **Yetkisiz (UAS-001):** `.read` yoksa sol menü ve üst çubuk kalır; içerik alanında **tek açıklama** ("Bu sayfayı görmek için yetkiniz yok.
  Yöneticinizden 'Tedarikçi performansı — okuma' yetkisini isteyin."). Başlık, kart, tablo, düğme iskeleti yok, yönlendirme yok, yalnız
  toast yok (`D:107`). `.evaluate` yoksa "Yeni değerlendirme", `.publish` yoksa "Gönder" **hiç çizilmez** (pasif düğme değil).
- **Bulunamadı (detay):** yabancı ya da olmayan kimlik → tek tip "Kayıt bulunamadı" (`P:236`, `C:641-646`).
- **Sürüm çakışması (gönderimde 409 `VERSION_CONFLICT`):** "Kayıt başka bir işlemle değişti, yenileyin." (`C:656-658`, `P:565`).
- **Gönderim 422:** taslak olmayan kaydın gönderilmesi (yaşam döngüsü, `P:385-386`).
- **Şirket değişince:** liste yeni şirkete göre yeniden yüklenir; açık detay o şirkette yoksa "Kayıt bulunamadı".

## 7) ALAN → KAYNAK TABLOSU (uydurma alan yok)

| Ekran alanı | Sözleşme alanı | Kaynak satırı |
|---|---|---|
| Karne no | `scorecardId` | `C:461`; görünen kod yok `P:142-145` |
| Değerlendirme no | `evaluationId` | `C:420`, `C:462` |
| Tedarikçi kodu | `supplierId` (kanonik) | `C:421`, `C:463`; kanonik saklama `P:118-122` |
| Tedarikçi adı | — (MOD-0140 `Supplier.name`, okunur, saklanmaz) | `S:369-374`; kopya yasağı `P:468`, `P:443` — **Q-2** |
| Dönem | `periodStart`, `periodEnd` | `C:412-413`, `C:422-423`; takvim ayı `P:168-169` |
| Metrik kodu / değer / ağırlık | `metricCode`, `measuredValue` → `score`, `weight` | `C:393-406`; kodlar `P:164`; ağırlık 25 `P:155-158` |
| Metrik adı / formül ipucu | — (paket tablosu, çeviri metni) | `P:290-295` |
| Genel puan | `overallScore` | `C:426`, `C:467`; hesap `P:154-163`, `P:471` |
| Risk bandı | `riskLevel` | `C:389`; eşikler `P:150-153` |
| Durum | `status` | `C:388`; v1 durumları `P:170-171`, `P:325-326` |
| Sürüm | `version` | `C:428`; `If-Match` `C:376-381` |
| Yayın zamanı | `publishedAt` | `C:469` |
| Not | `notes` (yalnız istek) | `C:415`; yanıtta yok — **Q-7** |
| Gönderim açıklaması | `comment` (yalnız istek) | `C:446` |
| Gönderim zamanı | `submittedAt` (yalnız istek) | `C:445` — **Q-8** |
| Destek kodu | `correlationId` | `C:429`, `C:632`; `P:399-400` |
| Toplam | `total` (+ değerlendirmede `page`, `pageSize`) | `C:436-438`, `C:477` |

## 8) GENEL KURALLAR
- **İzinler (yeni anahtar yok, `P:569-582`, `D:105`):** sayfa ve tüm okumalar `supplychain.supplier-performance.read`; oluşturma `.evaluate`;
  gönderme `.publish`. `.risk-manage` v1'de kullanılmaz (`P:46`, `P:576`). Atama Roller → İzinler'den; varsayılan rol şablonuna eklenmez
  (`P:580`). İzin tanımları, sağlayıcı ve Gateway rotası DL-3 etkinleştirme dilimindedir (`D:72-73`); ekran ondan önce çalışmaz.
- **Kiracı kabuğu**, menü girdisi dinamik menüden (`D:103-104`). Web, Gateway (5000) üzerinden `/api/supplier-performance` (`P:586`).
- **7 dil** (Türkçe, İngilizce, Fransızca, İspanyolca, Çince, Arapça, Rusça); Arapça sağdan sola (`D:106`). Metrik adları, bant adları,
  durum adları ve hata metinleri dahil hiçbir görünen metin sabit yazılmaz. Mockup yalnız Türkçe metinle çizer; dil seçici gösterilir.
- **Sayılar:** puan ve değerler kullanıcının dil biçimiyle (TR: `85,00`); sözleşmede ondalık metin olarak taşınır (`C:385-387`).
- **Bant renkleri** yalnız renge dayanmaz: rozet metni (Düşük / Orta / Yüksek / Kritik) her zaman yazılır.
- **Silme yok** (karne ve değerlendirme için silme işlemi sözleşmede yok; soft delete kuralı değişmez).
- Telefon genişliğinde (375 px) okunabilir, yatay sayfa kaydırması yok; klavye ile kullanılabilir; açık / koyu tema.
- Her sayfada "Yardım" paneli (bant tablosu, metrik formülleri, 3-of-4 kuralı).

## 9) İSTENEN ÇIKTI
- Tek dosyalık HTML mockup (bu klasörde `MOD-0147-supplier-scorecard-mockup.html`; kurgusal veri, harici kaynak yok): Karneler listesi,
  Karne detayı, Değerlendirmeler listesi, Değerlendirme detayı (taslak + gönder), Yeni değerlendirme paneli, durum örnekleri (boş, yükleniyor,
  hata, yetkisiz, bulunamadı) ve izin simülatörü (`.read` / `.evaluate` / `.publish`).

## 10) AÇIK SORULAR

| # | Soru | Neden (kaynak) | Kime |
|---|---|---|---|
| Q-1 | Tedarikçi seçici hangi MOD-0140 okumasından beslenir? `listEligibleSuppliers` yalnız Active ilişkileri verir, v1 ise OnHold / Blocked / Inactive tedarikçiyi de değerlendirir. `listSuppliers` ise ilişki değil tedarikçi listesidir ve ayrı izin (`procurement.suppliers.read`) ister. | `S:45`, `S:101-103`; `P:115-117`; XMC-001 | Beste (revizyon) |
| Q-2 | Tedarikçi adı gösterilecek mi? Sözleşme yalnız opak `supplierId` taşır ve paket tedarikçi alanı kopyalamayı yasaklar; ad yalnız ekranda MOD-0140'tan okunarak gösterilebilir (ek çağrı, ek izin). Okunamazsa yalnız kod mu görünür? | `P:468`, `P:443`, `P:632`; `S:369-374` | Beste |
| Q-3 | Karne listesi DataTable kararı: `listSupplierScorecards` sözleşmede sayfalama taşımaz (`page`/`pageSize` yok, yalnız `total`). İstemci tarafı mı, yoksa sözleşme ardılında (1.1.0) sayfalama mı? Dışa aktarma var mı? | `C:139-143`, `C:472-479`; `D:104`, `D:134` (Q-9) | Beste / paket yazarı |
| Q-4 | Bant dağılımı kartları: sunucu özeti yok; yalnız dönen sayfadan mı sayılır, yoksa kart hiç olmasın mı? | `C:472-479` | Beste |
| Q-5 | Değerlendirme durum süzgecinde `CANCELLED` gösterilsin mi? v1 hiç üretmez. | `C:388`; `P:325-326` | Beste |
| Q-6 | Karne detayında politika sürümü (`supplier-score-policy/1`) gösterilsin mi? Sözleşmede alan yok; sabit metin olarak yazmak yanıltabilir. | `P:43`, `P:217`; `C:457-471` | Beste |
| Q-7 | Değerlendirme notu (`notes`) ve gönderim açıklaması (`comment`) yanıtlarda yok; paket "iş kaydı metni `.read` altında tutar" diyor. Ekranda okunacaksa sözleşme ardılı gerekir. | `C:415`, `C:446`, `C:416-430`; `P:656-659` | Beste / CT sözleşme yazarı |
| Q-8 | `submittedAt` istemciden gelir; kullanıcıya gösterilmeden "şimdi" mi yazılır, yoksa geçmiş bir tarih seçilebilir mi? | `C:441-446`; `P:371-372` | Beste |
| Q-9 | Oluşturma panelinde istemci tarafı puan / bant önizlemesi olsun mu? Olursa sunucu hesabını (yarıya-çift yuvarlama, yuvarlanmamış bant) birebir kopyalamalı ve "önizleme" diye işaretlenmeli; olmazsa kullanıcı puanı taslakta görür. | `P:150-163` | Beste |
| Q-10 | 409 `DUPLICATE_EVALUATION` hata gövdesi mevcut değerlendirmenin kimliğini taşımıyor; "mevcut kayda git" bağlantısı için liste `supplierId` + dönem ile mi aranır? | `P:135`; `C:621-633` | Paket yazarı |
| Q-11 | Rota, sayfa anahtarı ve menü grubu (Satın Alma mı, Tedarik Zinciri mi?) — paket UI tanımlamaz. Karneler ve değerlendirmeler iki sayfa mı, tek sayfada iki sekme mi? Golden reference seçimi. | `P:532-546`; `D:104`, `D:134` | Beste (revizyon) |
| Q-12 | K-168, K-169, K-170 tek tek ne istiyor (yalnız görüntüleme mi, dışa aktarma mı)? Kaynak belge depoda değil; mockup tam v1 (NN-7 B) çizer. | `D:28`, `D:128` | Beste |
| Q-13 | Oluşturma için gereken iki ek izin (`procurement.suppliers.eligibility.read`, `mdm.legal-entities.read`) ekranda önceden denetlenip "Yeni değerlendirme" gizlensin mi, yoksa yalnız istek sonrası hata mı gösterilsin? UAS-001 yalnız sayfa izni için açık. | `P:93-104`, `P:77-83` | Beste |
