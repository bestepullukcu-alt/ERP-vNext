# MOCKUP BRIEF — MOD-0147 Tedarikçi Karnesi (Supplier Performance & Risk, D-17)

> Tarih: 2026-12-03 · Hazırlayan: merkez CT (NN-8). Onaylayan: Ali (GMG-ERP, NN-9 — revizyonun onay satırı; bu brief onay değildir).
> **Kaynaklar (okunan):**
> - Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` @ `origin/main` `9ecce653c`
>   (paketin son değiştiği commit `13954a8d3`, 2026-10-28). Aşağıda **`P:satır`** bu dosyanın satırıdır.
> - Sözleşme: `docs/analysis/contracts/supplier-performance.openapi.yaml` @ `origin/main` (FROZEN v1.0.0, `eb1306590`). **`C:satır`**.
> - Tedarikçi sözleşmesi (yalnız tedarikçi seçici ve ad gösterimi için): `docs/analysis/contracts/supplier.openapi.yaml` @ `origin/main`. **`S:satır`**.
> - Kararlar: `docs/records/decisions/2026-12/mod0147-d17-supplier-scorecard-ui-owner-decision-01-DRAFT.md` (**`D:satır`**; Seçenek B,
>   §5 revizyon kapsamı), `ct-owner-decisions-2026-12-03-08.md` MM-1 (MOD-0147 merkezde, sahip kararları Beste'nin),
>   `ct-owner-decisions-2026-12-03-09.md` NN-7 (B), NN-8 (mockup'ı CT hazırlar, revizyondan önce), NN-9 (onaylayan Ali),
>   `ct-owner-decisions-2026-12-03-10.md` **OO-1…OO-13** (Beste, §10 açık soruların kararları; **`K:OO-n`**).
>
> **Güncelleme 2026-12-03 (OO-1…OO-13):** §10'daki 13 soru kararlandı; ekran bölümleri karara göre güncellendi. Sözleşme / servis
> değişikliği gerektiren kararlar §11'de toplandı — bunlar FROZEN v1.0.0 sözleşmeyi bugün değiştirmez, D-17 paket revizyonuna (NN-7 B)
> girer; ekran o ekler yayınlanmadan bu davranışları çalıştıramaz.
>
> **Mockup yapana not:** Mockup paket kurallarını **geçersiz kılmaz**; kural ile ekran çelişirse kural kazanır ve çelişki §10 "Açık sorular"a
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

## 1) KARNELER — liste (yayınlanmış karneler) — ayrı sayfa (`K:OO-11`); menü **Satın Alma → Tedarikçiler** altında
Rota ve sayfa anahtarını CT revizyonda önerir (`K:OO-11`); `/SupplyChain/SupplierScorecards` yalnız çalışma önerisidir.
### 1.1 Üst bilgi kartları — **v1'de yok** (`K:OO-4`)
- Bant dağılımı kartları çizilmez; yalnız risk bandı süzgeci kalır (§1.2). Sunucu özet ucu sonraki revizyon konusudur.
### 1.2 Tablo
- **Sütunlar:** tedarikçi kodu (`supplierId`, `C:463`) + tedarikçi adı (ekranda MOD-0140'tan okunur; karneye / değerlendirmeye
  kopyalanmaz, saklanmaz — `K:OO-2`; ad okunamazsa yalnız kod görünür), dönem
  (`periodStart`–`periodEnd`, ay olarak "Ekim 2026", `C:464-465`), genel puan (`overallScore`, iki ondalık, `C:467`), risk bandı rozeti
  (`riskLevel`, `C:468`), metrik sayısı (3/4, `metrics[]`, `C:466`), yayın zamanı (`publishedAt`, `C:469`), karne no (`scorecardId`, opak,
  `C:461`).
- **Süzgeçler (yalnız sözleşmedekiler, `C:139-143`):** tedarikçi (`supplierId` — kanonik kod tam eşleşme; eski kod bulunmaz, `P:121-122`),
  dönem başlangıç / bitiş (`periodFrom`, `periodTo`), risk bandı (`riskLevel`).
- **Sayfalama ve dışa aktarma (`K:OO-3`):** standart DataTable, **sunucu tarafı** sayfalama (`page` / `pageSize`, değerlendirme
  listesiyle aynı biçim) ve sunucu tarafı CSV "Dışa aktar" (BL-452 emsali). Bugünkü `listSupplierScorecards` bunları taşımaz
  (`C:139-143`, `C:472-479`) → sözleşme ek sürümü gerekir (§11 E-1, E-2).
- **Satır eylemi:** yalnız "Aç" (karne detayı). Düzenle / Sil / İptal **yok** (karne değişmez, `P:528`).

## 2) KARNE DETAYI — rota önerisi `/SupplyChain/SupplierScorecards/{scorecardId}`
- **Başlık:** tedarikçi kodu + adı (MOD-0140 okuması, `K:OO-2`), dönem, risk bandı rozeti, genel puan (büyük), "Yayınlandı" ve `publishedAt`.
- **Metrik tablosu (`metrics[]`, `C:466`, `C:400-406`):** kod ve ad (`OTD` Zamanında teslim, `QTY_ACC` Miktar doğruluğu, `QUAL_ACC` Kalite
  kabul oranı, `INV_MATCH` Fatura eşleşme oranı — `P:290-295`), değer (`score`), ağırlık (`weight`, her zaman 25, `P:155-157`), formül
  açıklaması (bilgi ipucu, `P:292-295`). **Ölçülmeyen metrik satırı "Bu dönemde veri yok" olarak gösterilir**; sözleşmede ayrı işaret
  yoktur, yokluk listedeki eksiklikten anlaşılır (`P:157`, `P:299-300`).
- **Bant açıklaması (bilgi kutusu):** `[90–100] Düşük`, `[75–90) Orta`, `[50–75) Yüksek`, `[0–50) Kritik`; bant yuvarlanmamış değerden
  hesaplanır — bu yüzden 90,00 görünen bir puan "Orta" olabilir (`P:150-153`, `P:184`). Bant bir risk kaydı açmaz (`P:153`).
- **Kaynak değerlendirme (`K:OO-12` b):** `evaluationId` bağlantısı (`C:462`) → değerlendirme detayı ("Kaynak değerlendirmeyi aç").
- **Değişmezlik notu:** "Yayınlanmış karne değiştirilemez; sonraki politika değişiklikleri bu karneyi yeniden yazmaz." (`P:237`, `P:304`).
- **Puanlama politikası sürümü (`K:OO-6`):** "Kayıt" kartında bilgi satırı ("Puanlama politikası: `supplier-score-policy/1`").
  Değer sunucudan gelen alandan okunur, sabit metin yazılmaz; sözleşmeye alan eklenir (§11 E-3).
- **Bu tedarikçinin önceki dönem karneleri (`K:OO-12` a):** detayın altında küçük tablo (dönem, genel puan, bant, "Aç"); var olan
  `listSupplierScorecards` ucu `supplierId` süzgeciyle çağrılır, açık karne hariç, dönem azalan. **Yeni uç yok.** Kayıt yoksa
  "Bu tedarikçinin başka yayınlanmış karnesi yok."
- **Eklenmeyenler (`K:OO-12`):** risk bölümü ve yeni metrik (MOD-0216 sonrası).
- **Yabancı kimlik:** başka kiracı / şirket ya da olmayan `scorecardId` → tek tip "Karne bulunamadı" (404 `UNKNOWN_SCORECARD`, `C:644-646`);
  "başka şirkete ait" gibi bir ayrım **gösterilmez** (`P:236`).

## 3) DEĞERLENDİRMELER — liste — ayrı sayfa (`K:OO-11`), menü Satın Alma → Tedarikçiler; rota önerisi `/SupplyChain/SupplierEvaluations`
- **Sütunlar (`Evaluation`, `C:416-430`):** değerlendirme no (`evaluationId`, opak), tedarikçi kodu + adı (MOD-0140 okuması, `K:OO-2`),
  dönem, durum rozeti (`status`), genel puan (`overallScore`), risk bandı (`riskLevel`), sürüm (`version`).
- **Durumlar (rozet, `C:388`):** **Taslak** (`DRAFT`) · **Yayınlandı** (`PUBLISHED`) · **İptal edildi** (`CANCELLED`). `CANCELLED`
  **süzgeçte görünür** (`K:OO-5`, Beste; CT önerisinden farklı). v1 bu durumu üretmez (`P:325-326`); seçilince liste boş döner — bu
  doğru davranıştır, ekran ayrıca açıklama yazmaz.
- **Süzgeçler (`C:35-42`):** tedarikçi (`supplierId`), durum (`status`), dönem başlangıç / bitiş (`periodFrom`, `periodTo`).
- **Sayfalama:** standart DataTable, sunucu tarafı (`page` ≥ 1, `pageSize` 1–200, varsayılan 50; yanıtta `total`, `C:41-42`, `C:431-440`).
  "Dışa aktar" (sunucu tarafı CSV) karne listesiyle aynı desende önerilir (§11 E-2; Beste OO-3'te yalnız karne listesini andı — bkz. §10 kalan nokta).
- **Eylemler:** üstte "Yeni değerlendirme" (yalnız `.evaluate` **ve** iki ek okuma izni, `K:OO-13`), satırda "Aç"; taslak satırında
  "Gönder" (yalnız `.publish`).
  **Sil / Düzenle / İptal yok** (`P:170-171`; taslağı düzenleme işlemi sözleşmede yok, `C:31-133`).

## 4) DEĞERLENDİRME DETAYI — rota önerisi `/SupplyChain/SupplierEvaluations/{evaluationId}`
- Başlık: tedarikçi, dönem, durum çizgisi (Taslak → Yayınlandı), genel puan + bant (sunucunun hesabı, `P:471`), sürüm.
- Metrik tablosu: Karne detayıyla aynı (`metrics[]`, `C:425`).
- **Not ve gönderim açıklaması (`K:OO-7`):** "Not" (`notes`, oluşturmada ≤ 2000, `C:415`) ve yayınlandıktan sonra "Gönderim açıklaması"
  (`comment`, ≤ 1000, `C:446`) ayrı bir kartta **salt okunur** gösterilir; boşsa "—". Bugünkü `Evaluation` yanıtı ikisini de taşımaz
  (`C:416-430`) → sözleşme ek sürümü (§11 E-4). Okuma `.read` altındadır (`P:656-659`).
- **Gönderim zamanı:** yayınlanmış kayıtta `submittedAt` bilgi satırı (yanıtta taşınması E-4 kapsamında önerilir; `publishedAt` ile
  ilişkisi paket revizyonunda tanımlanır, §11 E-6).
- **Taslakta "Gönder" (yalnız `.publish`):** onay penceresi — "Gönderince karne yayınlanır ve **değiştirilemez**." Alanlar:
  - **Gönderim tarihi ve saati (`submittedAt`, zorunlu, `C:443-445`) — kullanıcı seçer** (`K:OO-8`, Beste; CT önerisinden farklı).
    Tarih-saat alanı; kullanıcının saat diliminde gösterilir, UTC anı olarak gönderilir. Varsayılan değer, alt / üst sınır ve gelecek
    tarih kuralı **revizyonda paket ile hizalanacak** (§11 E-6). Mockup bu kurallardan hiçbirini uygulamaz, kural uydurmaz.
  - Açıklama (`comment`, isteğe bağlı, ≤ 1000, `C:446`).
  - `If-Match` = ekrandaki `version` (`C:376-381`).
- **Gönderim sonucu:** başarıda "Karne yayınlandı" + `scorecardId` bağlantısı (`C:447-456`).
- **Yayınlandı durumunda:** salt okunur; "İlgili karneyi aç" bağlantısı (`K:OO-12` b).

## 5) YENİ DEĞERLENDİRME — yan panel (offcanvas) — `createSupplierEvaluation` (`C:58-93`)
**Alanlar:**
1. **Tedarikçi** (zorunlu) — seçici; değer kanonik `SUP-` kodu ya da master uuid (`P:88-91`). Eski (legacy) kod yazılamaz / seçilemez.
   **Kaynak tam tedarikçi listesi `listSuppliers` (`S:39`, `K:OO-1`)**; Active, OnHold, Blocked, Inactive tedarikçilerin hepsi seçilebilir
   (`P:115-117`). Her seçenekte durum etiketi gösterilir ("SUP-2004 — … · Askıda"); durum seçimi engellemez. Değerlendirme yapan rol
   tedarikçi okuma iznini alır (var olan anahtar; yeni anahtar uydurulmaz). Ad ekranda okunur, kayda kopyalanmaz (`K:OO-2`).
2. **Dönem (ay)** (zorunlu) — ay seçici; `periodStart` = ayın ilk günü, `periodEnd` = son günü, UTC (`P:168-169`, `P:555`). Serbest tarih
   aralığı yok.
3. **Metrikler** — dört sabit satır (`OTD`, `QTY_ACC`, `QUAL_ACC`, `INV_MATCH`, `P:164`, `P:290-295`). Her satırda: "Veri var" anahtarı,
   değer (yüzde, 0–100, en çok 4 ondalık, `P:150-151`, `P:556`), ağırlık **25 salt okunur** (`P:155-158`), formül ipucu.
   **En az 3 metrik**; 2 ya da daha az seçiliyse "Oluştur" pasif + neden ("En az 3 metrik girilmeli", `P:157-159`).
4. **Not** (isteğe bağlı, ≤ 2000, `C:415`). Kişisel veri yazılmaması ipucu (denetim yalnız uzunluk + özet tutar, `P:656-659`).
- **Puan önizlemesi (`K:OO-9`):** panelde istemci tarafı genel puan + bant önizlemesi, açıkça **"Önizleme"** etiketiyle ve "Kesin puan
  ve bant sunucudan gelir" notuyla. Hesap sunucununkini birebir izler (tek bölme, yarıya-çift 2 ondalık, bant yuvarlanmamış değerden,
  `P:150-163`); kesin değer taslak oluşunca sunucunun yanıtıdır (`P:471`).
- **İzin ön denetimi (`K:OO-13`):** oluşturma, tedarikçinin şirketle ilişkisini MOD-0140'tan okur; rolün `.evaluate` yanında
  `procurement.suppliers.eligibility.read` ve `mdm.legal-entities.read` izni olmalı (`P:93-104`; mevcut anahtarlar, yeni anahtar yok).
  Bu iki izinden biri eksikse **"Yeni değerlendirme" düğmesi hiç çizilmez** (UAS-001 ile uyumlu; pasif düğme değil). Sunucu yine
  403 döner (aşağıdaki tablo); ekran denetimi güvenlik denetimi değildir.
- **Hata eşlemesi (panelde, alanın yanında ya da üst uyarı; metin kullanıcı dilinde, kod gösterilmez, `correlationId` "Destek kodu"):**

| Yanıt | Ekranda | Kaynak |
|---|---|---|
| 404 `UNKNOWN_SUPPLIER` | "Tedarikçi bulunamadı ya da bu şirketle ilişkisi yok." (başka kiracı / şirket ayrımı yok) | `P:105-108`, `C:638-640` |
| 422 `SUPPLIER_CODE_NOT_CANONICAL` | "Eski tedarikçi kodu kullanılamaz; SUP- kodunu seçin." | `P:88-91` |
| 422 `BUSINESS_RULE_VIOLATION` | metrik / dönem kuralı (3'ten az, bilinmeyen / tekrarlı kod, ağırlık ≠ 25, değer aralık dışı, ay değil) | `P:157-159`, `P:168-169` |
| 409 `DUPLICATE_EVALUATION` | "Bu tedarikçi ve ay için zaten bir değerlendirme var." + **"Mevcut değerlendirmeyi aç"** bağlantısı; kimlik yanıttan gelir (`K:OO-10`, §11 E-5) | `P:135`, `P:169-170` |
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
  toast yok (`D:107`). `.evaluate` ya da iki ek okuma izninden biri yoksa "Yeni değerlendirme" (`K:OO-13`), `.publish` yoksa "Gönder"
  **hiç çizilmez** (pasif düğme değil).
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
| Tedarikçi adı | — (MOD-0140 `Supplier.name`, okunur, saklanmaz) | `S:369-374`; kopya yasağı `P:468`, `P:443` — `K:OO-2` |
| Tedarikçi durumu (seçicide etiket) | — (MOD-0140 `listSuppliers` öğesi) | `S:39-50` — `K:OO-1` |
| Puanlama politikası sürümü | **(yeni alan, E-3)** | `P:43`, `P:217` — `K:OO-6` |
| Dönem | `periodStart`, `periodEnd` | `C:412-413`, `C:422-423`; takvim ayı `P:168-169` |
| Metrik kodu / değer / ağırlık | `metricCode`, `measuredValue` → `score`, `weight` | `C:393-406`; kodlar `P:164`; ağırlık 25 `P:155-158` |
| Metrik adı / formül ipucu | — (paket tablosu, çeviri metni) | `P:290-295` |
| Genel puan | `overallScore` | `C:426`, `C:467`; hesap `P:154-163`, `P:471` |
| Risk bandı | `riskLevel` | `C:389`; eşikler `P:150-153` |
| Durum | `status` | `C:388`; v1 durumları `P:170-171`, `P:325-326` |
| Sürüm | `version` | `C:428`; `If-Match` `C:376-381` |
| Yayın zamanı | `publishedAt` | `C:469` |
| Not | `notes` (istek; yanıtta **E-4**) | `C:415` — `K:OO-7` |
| Gönderim açıklaması | `comment` (istek; yanıtta **E-4**) | `C:446` — `K:OO-7` |
| Gönderim zamanı | `submittedAt` (istek, kullanıcı seçer; yanıtta E-4 önerisi) | `C:443-445`; `P:370-372` — `K:OO-8`, kurallar **E-6** |
| Destek kodu | `correlationId` | `C:429`, `C:632`; `P:399-400` |
| Toplam | `total` (+ değerlendirmede `page`, `pageSize`; karnede **E-1**) | `C:436-438`, `C:477` — `K:OO-3` |
| Mevcut değerlendirme kimliği (409) | **(yeni alan, E-5)** | `C:621-633` — `K:OO-10` |

## 8) GENEL KURALLAR
- **İzinler (yeni anahtar yok, `P:569-582`, `D:105`):** sayfa ve tüm okumalar `supplychain.supplier-performance.read`; oluşturma `.evaluate`;
  gönderme `.publish`. `.risk-manage` v1'de kullanılmaz (`P:46`, `P:576`). Atama Roller → İzinler'den; varsayılan rol şablonuna eklenmez
  (`P:580`). İzin tanımları, sağlayıcı ve Gateway rotası DL-3 etkinleştirme dilimindedir (`D:72-73`); ekran ondan önce çalışmaz.
- **Kiracı kabuğu**, menü girdisi dinamik menüden (`D:103-104`): **Satın Alma → Tedarikçiler** altında iki girdi, "Tedarikçi Karneleri"
  ve "Tedarikçi Değerlendirmeleri" — iki ayrı sayfa, sekme değil (`K:OO-11`). Rota ve sayfa anahtarı CT'nin revizyon önerisidir.
  Web, Gateway (5000) üzerinden `/api/supplier-performance` (`P:586`).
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
  hata, yetkisiz, bulunamadı) ve izin simülatörü (`.read` / `.evaluate` / `.publish` + OO-13 için iki ek okuma izni).
- OO-1…OO-13 sonrası mockup'ta: durum etiketli tedarikçi seçici, sayfalama + "Dışa aktar", bant kartı yok, "İptal edildi" süzgeci,
  politika sürümü satırı, okunur not / açıklama, gönderim tarih-saat alanı, "Önizleme" etiketli puan, "Mevcut değerlendirmeyi aç",
  önceki dönem karneleri ve değerlendirme ↔ karne bağlantıları. Sözleşme eki isteyen öğeler mockup'ta "E-n" ile işaretlidir.

## 10) AÇIK SORULAR — hepsi KARARLANDI (Beste, 2026-12-03, `ct-owner-decisions-2026-12-03-10.md`)

| # | Soru (özet) | Durum | Karar ve ekrana etkisi | Ek (§11) |
|---|---|---|---|---|
| Q-1 | Tedarikçi seçici hangi MOD-0140 okumasından beslenir? (`S:39`, `S:101-103`; `P:115-117`) | **KARARLANDI (OO-1)** | Tam liste `listSuppliers`; OnHold / Blocked / Inactive de seçilebilir, durum etiketiyle. Değerlendiren rol tedarikçi okuma iznini alır (var olan anahtar). §5 alan 1. | — (rol ataması) |
| Q-2 | Tedarikçi adı gösterilecek mi? (`P:468`, `P:443`; `S:369-374`) | **KARARLANDI (OO-2)** | Ekranda MOD-0140'tan okunur; karneye / değerlendirmeye kopyalanmaz. §1.2, §2, §3, §7. | — |
| Q-3 | Karne listesi sayfalama / dışa aktarma (`C:139-143`, `C:472-479`) | **KARARLANDI (OO-3)** | Standart DataTable, sunucu tarafı sayfalama, sunucu tarafı CSV dışa aktarma (BL-452 emsali). §1.2. | E-1, E-2 |
| Q-4 | Bant dağılımı kartları (`C:472-479`) | **KARARLANDI (OO-4)** | v1'de kart yok; yalnız bant süzgeci. Özet ucu sonraki revizyon. §1.1. | — |
| Q-5 | Durum süzgecinde `CANCELLED` (`C:388`; `P:325-326`) | **KARARLANDI (OO-5)** | **Süzgeçte görünür** ("İptal edildi"; CT önerisinden farklı). §3. | — |
| Q-6 | Karne detayında politika sürümü (`P:43`, `P:217`) | **KARARLANDI (OO-6)** | Karne detayında bilgi satırı; değer sözleşme alanından. §2. | E-3 |
| Q-7 | `notes` / `comment` yanıtlarda yok (`C:415`, `C:446`, `C:416-430`; `P:656-659`) | **KARARLANDI (OO-7)** | Yanıtlarda döner; ekranda salt okunur. §4. | E-4 |
| Q-8 | `submittedAt` (`C:443-445`; `P:370-372`) | **KARARLANDI (OO-8)** | **Kullanıcı seçer** (tarih-saat alanı; CT önerisinden farklı). Varsayılan, sınırlar ve gelecek tarih kuralı revizyonda paketle hizalanır. §4. | E-6 |
| Q-9 | İstemci puan / bant önizlemesi (`P:150-163`) | **KARARLANDI (OO-9)** | Evet, "Önizleme" etiketiyle; kesin puan sunucudan. §5. | — |
| Q-10 | 409 `DUPLICATE_EVALUATION` mevcut kaydı taşımıyor (`P:135`; `C:621-633`) | **KARARLANDI (OO-10)** | Yanıta mevcut kaydın kimliği eklenir; "Mevcut değerlendirmeyi aç" bağlantısı. §5 tablo. | E-5 |
| Q-11 | Rota, sayfa anahtarı, menü grubu, iki sayfa / sekme (`P:532-546`; `D:104`) | **KARARLANDI (OO-11)** | İki ayrı sayfa; menü Satın Alma → Tedarikçiler. Rota ve sayfa anahtarını CT revizyonda önerir. §1, §3, §8. | E-7 (öneri) |
| Q-12 | K-168…K-170 kaynak eksik (`D:28`, `D:128`) | **KARARLANDI (OO-12)** | Mockup kapsamı esas. CT eklemeleri: karne detayında "Bu tedarikçinin önceki dönem karneleri" (var olan uç + `supplierId` süzgeci, yeni uç yok); değerlendirme ↔ karne bağlantıları. Risk ve yeni metrik yok. §2, §4. | — |
| Q-13 | Ek iki izin eksikse ne olur? (`P:93-104`) | **KARARLANDI (OO-13)** | "Yeni değerlendirme" düğmesi gizlenir (UAS-001 uyumlu); sunucu yine 403 döner. §3, §5, §6. | — |

**Kalan açık nokta (yeni soru değil, revizyonda netleşecek):**
- **R-1 (OO-3 kapsamı):** Beste'nin OO-3 kararı yalnız **karne** listesini anar. Değerlendirme listesinde "Dışa aktar" (sunucu tarafı
  CSV) mockup'ta aynı desenle çizildi ve E-2'de "önerilir" diye işaretlendi; revizyonda Beste teyidi gerekir.
- **R-2 (OO-1 izin):** "Tedarikçi okuma izni"nin anahtarı (`listSuppliers`'ın istediği var olan anahtar) revizyonda MOD-0140
  sözleşmesinden okunarak yazılır; bu brief anahtar adı uydurmaz.
- **R-3 (OO-8):** E-6 maddeleri paket yazarının hizalamasını bekler; mockup alanın yalnız biçimini çizer.

## 11) REVİZYONA GİRECEK SÖZLEŞME / SERVİS EKLERİ (D-17 paket revizyonu, NN-7 B)

> FROZEN `supplier-performance.openapi.yaml` v1.0.0 bugün değişmez; aşağıdakiler revizyonda sözleşme ek sürümü (ör. 1.1.0, eklemeli,
> geriye uyumlu) ve servis işi olarak yazılır. Sürüm numarası ve alan adları paket yazarının önerisidir; burada yalnız gereksinim var.

| # | Kaynak karar | Gereksinim | Etkilenen yer (bugün) |
|---|---|---|---|
| E-1 | OO-3 | `listSupplierScorecards`'a sunucu tarafı sayfalama: `page` / `pageSize` sorgu parametreleri ve yanıtta `page`, `pageSize`, `total` — değerlendirme listesindeki biçimle aynı (`page` ≥ 1, `pageSize` 1–200, varsayılan 50). | `C:139-143`, `C:472-479`; emsal `C:41-42`, `C:431-440` |
| E-2 | OO-3 | Karne listesi için sunucu tarafı CSV dışa aktarma ucu (BL-452 emsali; aynı süzgeçler, `.read` izni, kiracı + şirket kapsamı). Değerlendirme listesi için aynı uç **önerilir** (R-1). | yeni uç |
| E-3 | OO-6 | `SupplierScorecard` yanıtına puanlama politikası sürümü alanı (ör. `scoringPolicyVersion`, değer `supplier-score-policy/1`); yayın anında yazılır, sonra değişmez. | `C:457-471`; `P:43`, `P:217`, `P:304` |
| E-4 | OO-7 | `Evaluation` yanıtına `notes` ve (yayınlanmışsa) gönderim `comment` alanları; okuma `.read` altında. Yayınlanmış kayıtta `submittedAt`'in de dönmesi önerilir (§4 bilgi satırı). Denetim kaydı kuralı (yalnız uzunluk + özet) değişmez. | `C:416-430`; `P:656-659` |
| E-5 | OO-10 | 409 `DUPLICATE_EVALUATION` gövdesine mevcut değerlendirmenin kimliği (ör. `existingEvaluationId`); yalnız aynı kiracı + şirket kapsamında, sızıntı kuralı (`P:236`) korunur. | `C:621-633`; `P:135`, `P:169-170` |
| E-6 | OO-8 | `submittedAt` kullanıcı seçimi için paket kuralları: varsayılan değer, alt sınır (ör. dönem başı / taslak oluşturma anı), üst sınır ve gelecek tarih kuralı, `publishedAt` ile ilişkisi. **Bugün paket yalnız şunu söyler:** zorunlu RFC 3339 `date-time` (`C:443-445`), idempotency parmak izine girer ve "denotes ettiği an" olarak karşılaştırılır (`P:370-372`). Varsayılan / sınır / gelecek tarih / `publishedAt` kuralı pakette **yok** — revizyonda hizalanacak; bu brief kural uydurmaz. | `C:443-445`; `P:370-372` |
| E-7 | OO-11 | (Servis değil, UI tanımı) Paketin "UI — none in v1" bölümüne iki sayfa, rota, sayfa anahtarı ve Satın Alma → Tedarikçiler menü girdisi; CT önerisi. | `P:48`, `P:532-546` |
