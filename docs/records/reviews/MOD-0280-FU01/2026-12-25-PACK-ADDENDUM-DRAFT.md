# Zaman Çizelgesi paket eki taslağı (DL-8, DL-9, DL-10): bağımsız inceleme

**Tarih:** 2026-12-25 · **Sonuç: KOŞULLU.** Engel yok. Beş orta bulgu (B1–B5) pakete işlenmeden önce düzeltilmeli; beş küçük bulgu (B6–B10)
aynı turda düzelir. Bu kayıt paket onayı değildir: sahibin yedi kararı, yeni paket sürümünün incelemesi ve onay satırı ayrıca gerekir.

| İncelenen | sha256 |
|---|---|
| `execution/domains/human-capital-management/work-packs/hcm-time-entry/PACK-ADDENDUM-DRAFT.md` | `f7f43f5947b0d9e61d05137ab236012fb1980d214dd5bf127ce71bedf9c34222` |
| Paket `MOD-0280-FU01-time-entry-weekly-timesheet.md` | `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472` |
| Kapsam taslağı sürüm 3 (`JANUARY-2027-SCOPE-DRAFT.md`) | `40e25f3ab8d1d0e5fc4248a9e01d5f5be4ad5f82c3d7191fe091b08755a6bb6e` |

Paket ve kod yalnız okundu. Ek, paketin depo dışındaki geçici bir kopyasına satır içi bir betikle işlendi. Test, servis ve tarayıcı
çalıştırılmadı; canlıya bakılmadı. Bozma testlerinin kırmızı olup olmayacağı koddan çıkarıldı, denenmedi.

## 1. Ölçülenler

| Soru | Sonuç |
|---|---|
| 44 bloğun eski ya da bağlam metni | 44'ü de pakette **bir kez** var; yazılan satır numaraları doğru. Sırayla işlenince hiçbiri ötekini bozmuyor |
| §5'teki "Bugünkü cümle"ler | Hepsi kendi bloğunda bir kez var |
| §5.1'deki beş eski metin | Beşi de pakette bir kez var, satırları doğru |
| Kanıt haritasındaki (§19.7) 34 test adı | Hepsi `services/Diten.Platform/tests` altında var; koşulmadı |
| Çeviri anahtarı sayıları 185, 57, 35, 39 | Yedi dilde de aynı |
| Yardım defteri | Beş sayfanın satırı var, tavan 246; "beş azalır" doğru |
| Saat | DL-8 14,5–16 + DL-9 7,5–8 + DL-10 4,5 = 26,5–28,5; +6 kurulum = **32,5–34,5**. Doğru |
| Kapsam taslağının değişen iki yeri | Önceki kapanış incelemesinin Z1 ve Z2 düzeltmeleri; başka fark yok |

## 2. Orta bulgular

**B1. T-40'ın kiracı bozma testi yazıldığı gibi büyük olasılıkla yeşil kalır; yeni kategori okumasının kiracı testi yok.**
"Remove the tenant bound → the 404 test red" deniyor. Oysa `GetApprovalWeekHandler` önce haftayı, sonra `DecidableInstanceIdsAsync` ile onay
görevini okur; ikisi de ayrı ayrı kiracıyla sınırlıdır. Biri kalkınca öteki yine 404 verir. Paket bunu T-33'te çözmüş: her süzgeç tek başına
kanıtlanır.
*Düzeltme:* T-40'a "her süzgeç ayrı düzenekle" yazılsın. İki kiracıda aynı kodlu, farklı adlı kategori kurulup yalnız kendi adının geldiği
ölçülsün. T-42'ye de başka kiracının ve başka kişinin **bitmiş** görevi eklensin; bugünkü düzenekte bitmiş görev yalnız kişinin kendisinindir.

**B2. Veri kaybını önleyen iki kabul maddesinin bozma testi eksik.**
- K0-4 dört işlemi sayar; T-39 yalnız gönderme kilidini bozar. "Katıldım", "katılmadım" ve plandan doldurma kilitleri kalksa hangi testin kırmızı olacağı yazılı değil.
- K0-6'nın "iki yüklemeden son istenen kazanır" yarısının bozma testi yok.
- K2-4 (kaydedilmemiş değer de sayılır) için de yok; K2-5'te yalnız kaydet ve gönder bozuluyor.

*Düzeltme:* her biri için birer satır bozma testi eklensin.

**B3. K3'ün ekran yarısını ölçen test yok.** "Finished in the last 4 weeks" başlığı ve K3-4'teki "type to search" sözü `index.js` içinde
yazılacak; ama K3 satırında ve T-42'de yalnız sunucu testi var. Başlık hiç çizilmese testler yeşil kalır.
*Düzeltme:* K3'e `WT/time-entry-page.test.js`, T-42'ye başlık, sıra ve arama sözü ile "başlığı kaldır" bozma testi eklensin. Eski Platform
cevabında tek grup göründüğü de burada ölçülsün.

**B4. Yedi kararın tersi yazılı, ama üçünde eksik cümle var.**

| Karar | Ters dönünce yanlış kalan metin |
|---|---|
| J-5 | E-39: "server-side block for missing days" hâlâ DL-8'in **dışında** sayılıyor. E-32 §19.6: K2 "page only" ve "deploy order" açıklaması; artık sunucu kodu da vardır. E-33: "bulk or card approval can pass a short week unnoticed". `TIMESHEET_DAYS_MISSING` için `core.js` eşlemesi ve köprü testi de yazılmalı |
| J-7 | Yalnız E-38 ve E-44 değişiyor. E-01 ("ten small slices"), E-17, E-18, E-19, E-20, E-21, E-27, E-29, E-34, E-39 ve E-40 yapılmayacak K4–K9'u anlatmayı sürdürür. En önemlisi E-34 ile E-20: paket "8.30 reddedilir" der, kod 8:15 okur |
| J-6 | T-49 hiçbir dilimde değil. Sayaç 10 Ocak'ta açılacaksa bu testi taşıyan dilim ve onay satırı yazılmalı |

*Düzeltme:* J-5 için cümleler eklensin. J-7 için blok blok "işlenmez ya da kısalır" listesi yeter. J-1, J-2, J-3 ve J-4'ün tersi yeterli.

**B5. F-1 düzeltmesi N6 ile çelişiyor.** E-24 "exactly one morning notification goes out" diyor. Paketin N6 satırı (§21.3) "at most once" der:
işaret gönderimden **önce** alınır, arada çökme olursa e-posta kaybolur. Kod N6 gibi. Ayrıca iş 15 dakikada bir çalıştığı için e-posta sabah
değil, gece yarısından hemen sonra çıkar.
*Düzeltme:* "at most one notification, normally shortly after local midnight (N6)". F-1'in geri kalanı doğru: sayfa okuması
`Notify: false` ile (`TimerReadModel.cs:62`), iş `Notify: true` ile (`TimerMidnightCloseJob.cs:83`) kapatır.

## 3. Küçük bulgular

| No | Bulgu | Düzeltme |
|---|---|---|
| B6 | K1 kuralı `J/index.js`'ten `J/core.js`'e taşıyor, ama "nothing else" denen dosya listesinde `J/index.js` yok | K1 satırına eklensin (aynı DL, sınır bozulmaz) |
| B7 | K1-6 ("yana kaymaz") ve K4-2 ("Arapça düzen bozulmaz") sayfa testiyle ölçülemez: test ortamında CSS yerleşimi yok, telefon görünümünü CSS seçer | T-40 ve T-43'te bu ikisi "gerçek telefonda bakılır, ekran görüntüsü kanıta konur" diye ayrılsın |
| B8 | §5.5 ön koşulu yedi cevabın hepsini ister; §23 ve §27 DL-8 için J-5 ve J-7'yi, DL-9 ile DL-10 için J-7'yi yeterli sayar | Tek kural seçilsin. Öneri: hepsi yazılsın, çünkü E-38 de "each row" diyor |
| B9 | §18'deki "§13 lists 22" sayısı E-21'in altı yeni yolunu saymıyor. DL-8 satırı "January 2027 decisions (owner, pending)" başlığına bağlı; cevap yazılıp başlık değişince bağ kopar | Sayıya "plus the January 2027 group" eklensin; başlıktan "(owner, pending)" çıksın, durum tabloda kalsın |
| B10 | Kabul ucu isteğe bağlı `CategoryCode` alır. İstemci başka ve bilinmeyen bir kod yollarsa hangi neden döneceği yazılmamış | E-19'a: yeni kod yalnız önerilen kategori yoksa; başka bilinmeyen kodda bugünkü `TIME_ENTRY_TARGET_INVALID` kalır |

## 4. Uygun bulunanlar

- **F-2, F-3, F-4, F-5, F-6:** metin koda uyuyor. Dokuz koleksiyon, `{submission}` anahtarı, `task-options`, `categories/manage`, `admin/weeks/reopen` ve dört alanı, kişinin dili → kiracı → İngilizce, `MOD-0362`.
- **F-7:** BL-479'un dizini kodda (`PlatformSchemaManifest.TimeEntry.cs:91`) ve testi var. **F-8:** izin adları, roller ve üç işin koşulları koda uyuyor. **F-9:** kutular işaretlenmemiş, kanıt ayrı yazılmış; doğru.
- **Dilim sınırları:** DL-8, DL-9 ve DL-10'un dosyaları tek tek yazılı, var olan dosyaların yolları doğru. Ortak dosyalar için sıra var. Korunan yollara, `ocelot.json`'a ve başka modülün koduna dokunulmuyor. `PageHelpResource` ve defter paylaşımı C-15'te açık.
- **Yetki:** yeni uç ve izin yok. Onaylayan, kategori adını `timesheets.read` istemeden alır. Sunucu kuralı değişmez.
- **Kişi verisi:** onaylayan yalnız kendisine gelen, gönderilmiş haftayı görür; not düz metin basılır. Deneme uydurma veriyle; hukuk cevabı canlı koşulu olarak duruyor.
- **Geri alma:** K0'ın tek başına geri alınamayacağı ve K2'nin K9'dan önce geri alınmayacağı yazılı.
- Paketin 343. satırındaki "eight `time_entry_*` constants" T1'in tarihsel listesidir; dokuzuncusu T3 ile geldi. Çelişki sayılmadı.

## 5. Denenmeyenler

Testler, bozma testleri, derleme, tarayıcı ve telefon, geri alma adımları, canlı roller ve ayarlar.
