---
id: MOD-0286-FU06
name: Shared confirm dialog spacing and icon-field select2 validation padding
slug: dialog-and-select2-spacing
domain: platform-shared-services
service: Diten.Platform
shell: none
golden_reference: none
entity_base: GlobalEntity
status: ready-for-dev
approval_status: pending
risk: "HIGH — (1) ilk onay: CT-APR-01 ilk onayı her zaman HIGH sayar (`scripts/pack_approval.py:296-299`); (2) üç ortak dosya değişir: `Views/Shared/_GlobalConfirmation.cshtml` iki kabukta (`_LayoutTenantShell.cshtml:671`, `_LayoutPlatformAdmin.cshtml:430`) her sayfaya yüklenir ve ürünün bütün onay pencerelerini çizer (215 dosyada 314 `showConfirm` çağrısı, `showConfirm(` ve `showConfirm?.(` biçimleri birlikte; 9 dosya görünüm paketini doğrudan kullanır), `wwwroot/assets/css/backbone-custom.css` iki kabuğun ortak stil dosyasıdır, 5 ham `Swal.fire` penceresine ve (DL-2) simgeli her form alanındaki Select2'ye dokunur; üçüncü ortak dosya `shared/diten-shortcuts.js` (yalnız `:260`; O-7 evet, sahip 2026-12-29); (3) DL-1 ve DL-2'nin etkisi yalnız görseldir (boşluk ve metin payı); DL-3 davranış değiştirir ama yalnız seçeneği veren çağrıda; hiçbir dilimde izin, kiracı, veri, endpoint, servis ya da Gateway yok; her dilim tek commit'le geri alınır. Tek seçimli Select2 `display: flex` kuralı (`backbone-custom.css:7600`) bu pakette değişmez (O-1 kapandı: MOD-0286-FU04 DL-2f). DL-3 (O-8 evet, sahip 2026-12-29) CSS değil davranış değişikliğidir: `showConfirm`'e isteğe bağlı `keepOpenUntilDone` seçeneği; seçeneği vermeyen bugünkü bütün çağrılar (314 çağrı, 215 dosya) bugünkü gibi davranır, ama parça her sayfada yüklendiği için bir betik hatası bütün onay pencerelerini bozar (AC-34, AC-37)."
author: GMG-ERP
owner: K3
branch: feature/pss/mod-0286-fu06-dialog-and-select2-spacing
started: 2026-12-28
target: 2027-01-09
form_field_count: 0
slice: "Üç dilim. DL-1 (çekirdek): küçük onay penceresinde başlık ile ilk satır ve son satır ile düğmeler arası tek hedef ölçü HEDEF_PX = 24 px (O-6 ve O-6b kapandı, sahip 2026-12-29) — açıklamalı, açıklamasız, \"Neden\" kutulu ve kişi seçicili türlerde; ölü sınıf temizliği (Neden kutusunun `mt-3`'ü); `_GlobalConfirmation.cshtml`, `backbone-custom.css` onay penceresi bloğu, `shared/diten-shortcuts.js:260` (O-7 evet); testleri. O-6 (c) \"olanı değiştirmeyelim\" seçilmedi; senaryo tarihçe olarak durur (Açık kararlar, O-6 senaryosu). DL-2 (DL-1'den ve O-6'dan bağımsız): form doğrulamasından sonra simgeli alandaki (`.diten-field`) tekli ve çoklu Select2'nin simge payı geri gelir; yalnız `backbone-custom.css` ve testi, `core.css`'e dokunulmaz. BL-698 (`:7600`) MOD-0286-FU04 DL-2f'tedir. DL-3 (bağımsız dilim, ayrı WP; O-8 evet, sahip 2026-12-29): `showConfirm`'e isteğe bağlı \"işlem bitene kadar açık kal\" seçeneği (`keepOpenUntilDone`); yalnız `_GlobalConfirmation.cshtml` `showConfirm` işlevi ve yeni testi. Yeni sayfa, endpoint, izin ya da Ocelot rotası yok; servis kodu değişmez; yeni resx anahtarı yok (var olan `ErrorOccurred` yedek metin)."
---

# MOD-0286-FU06 - Shared confirm dialog spacing and icon-field select2 validation padding (onay penceresi boşluğu; doğrulamada Select2 simge payı)

> **Geliştirmeye hazır (ready-for-dev), rev 15, 2026-12-29. Onaylı değil. rev 15 — 24fb4baa incelemesi F-1, F-2; içerik ve kapsam değişmedi ("Değişiklik notu (revizyon 15)"). rev 14 — 845089f9 incelemesi F-1…F-4; içerik ve kapsam değişmedi ("Değişiklik notu (revizyon 14)"). rev 13 — sahip karar kaydına geçiş; 4c25d396 incelemesi F-1…F-4; içerik ve kapsam değişmedi; DL-3'e sahibe sorulan soruda geçen «Bugünkü 52 kullanım değişmez» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) cümlesi için AC-43 ve SB-33 eklendi; O-5 kaynağı ve "52" sayı düzeltmesi ek kayıt 01'den. Sahip kararları ve dosya izinleri tamam (karar kaydı, ek kayıt 01 ve 02).** rev 13, bunları işler ("Değişiklik notu (revizyon 13)"). rev 12 — a7945243 incelemesi F-1, F-2; içerik ve kapsam değişmedi. rev 12, rev 11 incelemesinin bulgularını işler ("Değişiklik notu (revizyon 12)"). rev 11 — 26321e8b incelemesi F-1…F-6; içerik ve kapsam değişmedi. rev 11, rev 10 incelemesinin bulgularını işler ("Değişiklik notu (revizyon 11)"). rev 10 — sahip O-6b, O-7, O-8 evet (2026-12-29); 0847a671 incelemesi F-1…F-3. rev 10, bu kararları ve rev 09 incelemesini işler ("Değişiklik notu (revizyon 10)"). rev 09 — inceleme bulguları F-1…F-3 (rev 08 / 66737356 incelemesi KOŞULLU). rev 08 — yalnız O-6 kapandı (24 px), O-6b teyit açık;
> o gün O-7 ve O-8 de açıktı. rev 09, rev 08'in dar bağımsız incelemesinin bulgularını işler ("Değişiklik notu (revizyon 09)"). rev 08, sahibin O-6 kararını işler ("Değişiklik notu (revizyon 08)"). rev 07, dilimlerin
> düşürülme sırasını (CT kararı) ve açık depo taramasının sonucunu yazar ("Değişiklik notu (revizyon 07)"). rev 06, DL-3
> bağımsız incelemesi tur 2'nin (son tur; KOŞULLU, 1 orta, 4 düşük; E-1…E-5) bulgularını işler ("Değişiklik notu (revizyon 06)").
> rev 05, DL-3
> bağımsız incelemesi tur 1'in (KOŞULLU; 4 orta, 7 düşük; D-1…D-11) bulgularını ve CT teknik kararlarını işler ("Değişiklik notu
> (revizyon 05)"). rev 04, DL-3'ü
> aday dilim ve O-8'i açık izin sorusu olarak ekler (CT · 4Modul, CT kararı (2026-12-28); "Değişiklik notu (revizyon 04)"). rev 03, aynı
> inceleyenin tur 2 (son tur; KOŞULLU, 1 orta, 6 düşük; G-1…G-7) bulgularını işler ("Değişiklik notu (revizyon 03)"). rev 02, rev 01'in
> (sha256 `40643ad4…5a75f`) bağımsız incelemesi tur 1'in (KOŞULLU; 4 orta, 7 düşük; F-1…F-11) bulgularını işler; CT'nin ölçü
> kararlarını (O-1…O-4, CT kararı (2026-12-28)), sahibin O-5 kararını (ek kayıt 01, bölüm 1) ve sahibin 2026-12-28 yönlendirmesini (ölçü henüz kararlı
> değil) yazar; kapanışlar "Değişiklik notu (revizyon 02)" tablosunda. Yazar: module-pack-author · model Opus 5.5 · yazan hesap GMG-ERP.
> İşler: BL-695 (küçük onay penceresinde başlığın altı ve düğmelerin üstü tutarsız; "Neden" kutulu pencere dahil) ve İzin CT'sinin
> 2026-12-28 bulgusu (doğrulamadan sonra simgeli Select2'de simge metnin üstüne biniyor; DL-2). BL-698 (tek seçimli Select2'de uzun
> metin) MOD-0286-FU04 DL-2f'tedir. BL-695 ve BL-698 bu pakette yalnız ad olarak anılır:
> kayıtları ana dalda da uzak depoda da yok. Kapsamın kaynağı sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28.
>
> **Ölçüye bağlı maddeler** bu dosyada **[O-6: 24]** işaretini taşır (rev 07'ye kadar "[karar bekliyor (O-6)]"; rev 09'da düğme
> aralığına ait olanlar "[O-6: 24; O-6b]"). O-6 ve O-6b kapandı: HEDEF_PX = 24, iki aralıkta tek değişkenle (başlık → ilk satır: sahip,
> 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18; son satır → düğmeler: sahip, 2026-12-29, CT · 4Modul aktarımı, O-6b). Hedef sayı tek yerde
> tanımlıdır: Module Summary, "HEDEF_PX". Değer ileride değişirse pakette yalnız o satır, kodda yalnız `--diten-dialog-gap` tanımı ve
> testteki `HEDEF_PX` sabiti değişir.
> Tablolardaki "sonra" sütunları değeri HEDEF adıyla taşır.
>
> **Ölçümün paketi biçimlendiren üç sonucu:**
> 1. BL-698'in düzeltmesi MOD-0286-FU04 DL-2f'te (sahip O-8 kabul, XMC X-7, AC-23, test `select2-single-rendered-scope.test.js`, SB-F1;
>    dal `docs/pss/mod-0286-fu04-page-header-golden-01`, uç `d6fde4561`, Owned Objects 7). Bu paket `:7600`'e yazmaz (O-1 kapandı).
> 2. "Neden" kutusunun `mt-3`'ü (`_GlobalConfirmation.cshtml:425`) hiç uygulanmıyor: SweetAlert 11.14.5 `inputAttributes.class`'ı yazdıktan
>    sonra kutunun `className`'ini kendi sınıfına geri yazar (Owned Objects 4). Etiket ile kutu arası bugün zaten 4 px'tir.
> 3. rev 01'in önerdiği `:not(:has(…))` seçicisi test ortamının seçici motorunda (jsdom 26.1.0 / nwsapi 2.2.24) ayrıştırılamıyor
>    (ölçüldü: "is not a valid selector"); sonucu ölçen bir guard onunla yazılamaz. rev 02 boşluğu başlığın altına değil, başlıktan sonra
>    gelen satırın üstüne verir: içeriksiz pencere kendiliğinden doğru olur ve hiçbir kural `:has()` istemez (Owned Objects 1, F-4).
>
> Ölçüm tabanı: `origin/main` `c47c22d7f`, dalın tabanı (ilk ölçüm `4bfac330b`'de yapıldı; atıf verilen dosyalarda `git diff 4bfac330b c47c22d7f` boş; temiz ağaç; `git grep`, `sed -n`, salt okunur Python). Ek olarak depo dışında geçici
> betiklerle, yerel bir `node_modules`'taki jsdom 26.1.0 üzerinde gerçek `sweetalert2.js` (11.14.5) ve gerçek `_GlobalConfirmation.cshtml`
> betiği koşuldu; yalnız DOM yapısı ve seçici eşleşmesi okundu. Derleme, test ve tarayıcı koşusu yapılmadı; piksel değerleri CSS
> okumasıdır, tarayıcıda ölçülmedi (AC-13, AC-24 ölçer).
>
> DCP-002 (2026-12-28, `4bfac330b`): rev 02 adıyla `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0286-FU06 --name "Shared confirm dialog spacing and icon-field select2 validation padding" --parent MOD-0286`
> -> çıkış 0 (yazar koştu). Registry satırı (`execution/registries/module-id-registry.md:192`) yeni adla güncellendi. FU02, FU04 ve FU05
> kendi dallarında; FU03 numarası CT kararıyla ayrı bir aday dilime (onay penceresi odağı) ayrıldı (MOD-0286-FU04 paketi, Implementation
> Notes 11, O-11), bu yüzden bu paket FU06'dır.
>
> Künye değerleri ana paketin gerekçesini izler (`execution/domains/platform-shared-services/module-packs/MOD-0286-ui-design-system-page-pattern-governance.md:32-38`):
> `service: Diten.Platform` alanın ev sahibidir, servis kodu değişmez, yalnız `frontend/Diten.Web` değişir. `shell: none` — paket bir
> sayfanın Razor görünümünü yazmaz ve `Layout` satırı eklemez; değişen parça ve stil dosyası iki kabukta da yüklenir.
> `golden_reference: none` — paket DataTable sayfası sahibi değil; `data_mode` yoktur. `entity_base: GlobalEntity` — entity yok; ana paketteki en dar doğru
> değer. `slug` rev 01'deki gibi kalır: dosya adı `{ID}-{slug}.md` kuralına bağlıdır (`.antigravity/rules/module-pack-standard.md:16-20`)
> ve DL-2 ile "dialog and select2 spacing" yeniden doğru tanımdır; daraltılan `name`'dir (F-10). `approval_status` ve `author` PSS'deki
> son taslakların düzeni için yazıldı; onayın kendisi `execution/approvals/approvals.tsv` satırıdır.

## Değişiklik notu (revizyon 15)

rev 15 — 24fb4baa incelemesi F-1, F-2; içerik ve kapsam değişmedi. Taban: rev 14 (sha256 `24fb4baa…a664b190`); inceleme kaydı
`docs/records/reviews/MOD-0286-FU06/2026-12-29-24fb4baa.md` (KOŞULLU, iki düşük).

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 (24fb4baa) | DÜŞÜK | Hazırlık listesindeki ve lookup satırındaki paket içi satır atıfları bu sürümün son hâline göre programla yeniden ölçüldü; her atfın hedef satırındaki metin (bölüm başlığı, AC ya da SB numarası) doğrulandı. Değişiklik notlarındaki atıflar yazıldıkları sürümün numaralarıdır. |
| F-2 (24fb4baa) | DÜŞÜK | Rev 14 F-3 satırı, kimlik kaydının CT tarafından güncellendiğini yazar. |

## Değişiklik notu (revizyon 14)

rev 14 — 845089f9 incelemesi F-1…F-4; içerik ve kapsam değişmedi. Taban: rev 13 (sha256 `845089f9…0f9911`); inceleme kaydı
`docs/records/reviews/MOD-0286-FU06/2026-12-29-845089f9.md` (KOŞULLU, dört düşük). Paket, gönderme gününde ana daldan açılan yeni bir dala
taşınacağı için notlar dahil hiçbir yerde yalnız yerelde duran commit kimliği ve iş defteri madde numarası taşımaz.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 (845089f9) | DÜŞÜK | «Bugünkü 52 kullanım değişmez» sahibin sözü değil, dosya izni sorusunun metnidir (karar kaydı, "Soru ya da kapsam" sütunu; sahibin sözü «Evet, beşine de»): başlık, rev 13 notunun "Ek: 52 kullanım" satırı ve AC-43 "sahibe sorulan soruda geçen cümle" / "soru metni" diye yazar. Soru alıntılarından kayıtta olmayan madde numaraları ("18.", "2.", "3.", "4.") ve kalın yazı çıkarıldı; sahibin O-6b/O-7/O-8 sözü kayıttaki tam hâliyle yazıldı («6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»). Alıntılar karar kaydı ve iki ek kayıtla bayt bayt aynıdır (Sahip izinleri, Module Summary O-6 paragrafı, Ready-for-dev, Açık kararlar ve eski notlar). DL-1 paragrafındaki kaynaksız "Sahip aynı kusuru birkaç kez söyledi … Sayı vermedi" cümlesi silindi; kusur BL-695 adıyla anılır. |
| F-2 (845089f9) | DÜŞÜK | Ölçüm çapası `c47c22d7f` (origin/main, dalın tabanı): ölçüm tabanı notu, Module Summary ölçüm özeti, Implementation Notes 1, DL-3 "Sorun", AC-43 ve rev 13 notu. Atıf verilen dosyalar `4bfac330b` ile `c47c22d7f` arasında değişmedi (`git diff --name-only` kesişimi boş); `showConfirm` sayımı ikisinde de 314 / 215. Eski notlardaki ve DCP-002 koşusundaki `4bfac330b` o günün kaydıdır ve uzak dalda vardır; değişmedi. |
| F-3 (845089f9) | DÜŞÜK | Rev 13 notundaki açık maddeler adıyla yazıldı: "FU04 DL-2 maddesi" ve "bağımsız inceleme maddesi"; "Madde 9" "DCP-002 maddesi" oldu. Kimlik kaydındaki durum ve not, rev 14 ve rev 15 commit'lerinde CT tarafından güncellendi (ready-for-dev; O-6 ve O-7 kararları). |
| F-4 (845089f9) | DÜŞÜK | Yalnız yerelde duran commit kimlikleri (rev 01, rev 08…rev 12 sürüm commit'leri, karar kaydının iki commit'i, rev 08'de alınan ana dal ucu) notlar dahil kalktı; yerine "rev NN", "karar kaydı" ya da açıklama yazıldı. İş defteri madde numaraları notlar dahil kalktı; yerine "CT kararı (2026-12-28)", "2026-12-28 dosya izni (karar kaydı)", "ek kayıt 01" ya da "ek kayıt 02" yazıldı. rev 13'te ilk hâline döndürülen rev 11 F-4 satırı da bu yüzden yeniden değişti. Kalan commit kimliklerinin hepsi uzak bir dalda vardır (`git branch -r --contains`). |

## Değişiklik notu (revizyon 13)

rev 13 — sahip karar kaydına geçiş; 4c25d396 incelemesi F-1…F-4; içerik ve kapsam değişmedi. Taban: rev 12 (sha256
`4c25d396…e39a408`); inceleme kaydı `docs/records/reviews/MOD-0286-FU06/2026-12-29-4c25d396.md` (KOŞULLU, dört düşük). Karar kaydı:
`docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md` (iki dosya izni satırlarıyla).

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-2 (4c25d396) | DÜŞÜK | Kaynak atıfları sahip karar kaydına çevrildi ("sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır <tarih>"): 2026-12-28 izni (Sahip izinleri, izin tablosu, XMC X-1, O-8 sorusu) ve O-6, O-6b, O-7, O-8 (Sahip izinleri, izin tablosu, Açık kararlar, DL-3 durumu). "kayıt henüz yerelde, ana dala girince commit atfı eklenir" ve "metin depoda yok" cümleleri canlı metinden kalktı (soru metinleri karar kaydında). Bu pakete ait olmayan bir iş defteri atfı silindi. BL-695 ve BL-698 kayıtları ana dalda da uzak depoda da yok: başlık notu onları yalnız ad olarak anar; XMC X-2'deki BL-695 alıntısı kaldırıldı ve okuma yazar okuması olarak işaretlendi. Paket yalnız yerelde duran commit'lere atıf vermez. Karar kaydında olmayan CT kararları ve O-5 sözü ek kayıt 01 ile işlendi ("Ek kayıt 01" satırı). Değişiklik notları tarihçedir; rev 14'te defter numaraları ve yerel commit kimlikleri notlardan da kalktı. |
| F-1 (4c25d396) | DÜŞÜK | rev 11 değişiklik notunun F-4 satırı ilk hâline döndü; metin rev 11'den alındı (CT talimatındaki `HEAD~2` rev 12'dir ve daraltılmış metni taşır). Daraltma yalnız bu notta (F-2 satırı) yazılıdır. |
| F-3 (4c25d396) | DÜŞÜK | "Açık sahip kararı kalmadı" kaldırıldı. Karar kaydına göre O-6…O-8'in "evet"i görünüm ve davranış kararıdır; dosya izinleri ayrıdır. O-7 (`diten-shortcuts.js`) ve O-8/DL-3 (`_GlobalConfirmation.cshtml` yeni kapsam) dosya izinleri sahibe ayrıca soruldu ve 2026-12-29'da verildi: sorular «Tek satırlık fazla boşluk kalkar.» ve «İsteyen ekranda, işlem bitene kadar açık kalabilir. Bugünkü 52 kullanım değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya), sahibin sözü «Evet, beşine de» (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29, iki dosya izni satırı; yeni testler izinlerin içinde, karar kaydı "Sınır"). Başlık "Sahip kararları ve dosya izinleri tamam (karar kaydı)"; Ready-for-dev'e iki izin maddesi [x] eklendi; izin tablosunda O-7 ve DL-3 satırları "verildi, 2026-12-29"; Sahip izinleri, Dependencies, DL-3 durumu, Açık kararlar O-7 ve O-8, XMC X-1b ve X-1c iki ayrı kaynağı (karar ve dosya izni) yazar. |
| F-4 (4c25d396) | DÜŞÜK | Dependencies "Sıra" maddesindeki "(sahip izni; BL-695)" bağı düzeltildi: sahibin kapsamı yalnız "MOD-0286-FU04'ten sonra" der (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28); "FU04'ün DL-2'si birleştikten sonra" daraltması CT okumasıdır. Aynı işaret Sahip izinleri "İzin verdiği" maddesine de kondu. |
| Ek: 52 kullanım | sahip | Sahibe sorulan dosya izni sorusundaki «İsteyen ekranda, işlem bitene kadar açık kalabilir. Bugünkü 52 kullanım değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) cümlesi (soru metni; sahibin sözü «Evet, beşine de») kabul ölçütü ve sabotaj oldu: DL-3'te yalnız bunu ölçen bir AC ve sabotaj yoktu (AC-34 seçeneksiz çağrının davranışını ve `keepOpenUntilDone` aramasını ölçer; çağrı sayısını ve dosya listesini ölçmez, sabotajı yok). Yeni AC-43 ve SB-33; dilim eşlemesi, AC-35, DL-3 durumu ve Ready-for-dev sabotaj aralığı buna göre. **Ölçüm bulgusu:** pakette ve sahibe giden soruda geçen "52" yalnız `showConfirm(` biçimidir; `showConfirm?.(` biçimiyle bugün 262 çağrı daha vardır (HEAD ölçümü: iki biçim birlikte 314 çağrı, 215 dosya; `showConfirm(` 52 / 41). AC-43 iki biçimi birlikte ölçer. Sayı düzeltmesi ek kayıt 01'e (`docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 2) yazıldı; olgu cümleleri doğru sayıya çevrildi (künye `risk`, Module Summary ölçüm tablosu, Owned Objects 3, Implementation Notes 7, DL-3 risk notu, Açık kararlar O-8 gerekçesi; AC-34'te "52" yoktu). Sahibin sözünün ve soruların alıntılandığı yerlerde söz aynen kaldı, yanına "(sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya)" eklendi (başlık, Sahip izinleri, AC-43, Ready-for-dev, Açık kararlar O-8, bu notun F-3 satırı). Ölçüm (2026-12-29, `c47c22d7f`, `origin/main` ve dalın tabanı; `HEAD` aynı): `git grep -cE 'showConfirm(\?\.)?\('`, js ve Views, parça hariç, satır sayısı; `showConfirm(` 52 / 41, `showConfirm?.(` 262 / 178, birlikte 314 / 215. Takma adla çağrılar sayılmadı. Eski değişiklik notları tarihçedir, değişmedi. |
| Ek kayıt 01 | sahip / CT | O-5 sözünün («Ekle.») kaynağı ek kayıt 01, bölüm 1 oldu (başlık notu, Sahip izinleri, izin tablosu, Açık kararlar O-5, XMC X-1). O-1…O-4 ölçü kararları ve DL-3 adayının eklenmesi sahip kararı değildir: "CT kararı (2026-12-28)" diye anılır. Ölçü yönlendirmesinde sahibin sözü var («olanı değiştirmeyelim, değişiklik varsa söyle»); CT · Destek bu sözü ek kayıt 02'ye yazdı ("Ek kayıt 02" satırı). Değişiklik notları dışında iş defteri atfı kalmadı. DL-3 sabotaj sayısı 15 (SB-19…SB-31, SB-23b, SB-33); saat tahmini değişmedi: SB-33 tek satırlık değişiklik ve AC-43'ün iki aramasıdır, test satırının 3–4 saatlik aralığına sığar. |
| Ek kayıt 02 | sahip / CT | 2026-12-28 sözünün («olanı değiştirmeyelim, değişiklik varsa söyle») kaynağı ek kayıt 02 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-02-2026-12-29.md` oldu; kaynak ekran tasarımı sohbeti, aktaran CT · 4Modul (Sahip izinleri "Ölçü" maddesi, Module Summary O-6 senaryosu paragrafı, Açık kararlar O-6 gerekçesi). Söz aynen kaldı. İş defteri numarasıyla anılan izin etiketi canlı metinden kalktı; yerine "2026-12-28 dosya izni (karar kaydı)" (Sahip izinleri, izin tablosunun girişi, Dependencies "Sıra", DL-3 durumu, DL-3 risk notu, Açık kararlar O-6). Defter numaralarının herkese açık depoda anlamı yoktur. |
| Hazırlık listesi | CT / yazar | rev 13: hazırlık listesi kanıtla işaretlendi; status ready-for-dev; açık: FU04 DL-2 maddesi (kod başlama koşulu) ve bağımsız inceleme maddesi. DCP-002 maddesinin ön kontrolü `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0286-FU06 --name "Shared confirm dialog spacing and icon-field select2 validation padding" --parent MOD-0286` ile koştu, çıkış 0 (talimattaki konumsal biçim `verify_module_id.py . MOD-0286-FU06` aracın biçimi değil, çıkış 2). X-2 CT teyidi: CT · Destek, 2026-12-29 (X-2 başka modülün dosyasını değiştirmez; paylaşılan bileşenin değişmesi X-1'de soruldu). Owned Objects 2 notundaki ve X-2'deki "41 + 9" olgu yanlışı "215 + 9" oldu (ek kayıt 01). |

## Değişiklik notu (revizyon 12)

Taban: rev 11 (sha256 `a7945243…133c62`). rev 12 — a7945243 incelemesi F-1, F-2; içerik ve kapsam değişmedi (kayıt
`docs/records/reviews/MOD-0286-FU06/2026-12-29-a7945243.md`, KOŞULLU, iki düşük).

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 (a7945243) | DÜŞÜK | İki iş defteri maddesinin commit atıfları rev 11'deki gibi işlendi: ikisinin commit'i de yalnız yerel bir CT dalındadır (`git branch -r --contains` boş; uzak dalda o defter maddeleri ve BL-695 / BL-698 kayıtları da yok). Commit kimlikleri paketten çıkarıldı; yerine defter maddesinin numarası ve "(… kayıt henüz yerelde, ana dala girince commit atfı eklenir)" yazıldı (başlık notu: BL kayıtlarının okunduğu dal ucu; Sahip izinleri: 2026-12-28 izni). rev 11 değişiklik notundaki genelleme "Paket, iş defteri kayıtlarının yalnız yerelde duran commit'lerine atıf vermez. Paketin kendi sürüm commit'leri paket dalıyla birlikte gönderilir." diye daraltıldı. (rev 14: defter numaraları bu nottan da çıkarıldı.) |
| F-2 (a7945243) | DÜŞÜK | Dependencies "Sıra" maddesindeki ve DL-3 bölümündeki cümle "CT okuması: … 2026-12-28 dosya izninin 'FU04'ten sonra' koşulu DL-3'e de uygulanır (sahip kararı değildir)" diye işaretlendi; izin tablosunun DL-3 satırı aynı okumayla uyumlu yazıldı. |

## Değişiklik notu (revizyon 11)

Taban: rev 10 (sha256 `26321e8b…7ccc14a`). rev 11 — 26321e8b incelemesi F-1…F-6; içerik ve kapsam değişmedi (kayıt
`docs/records/reviews/MOD-0286-FU06/2026-12-29-26321e8b.md`, KOŞULLU, altı düşük). DL-3'ün sözleşmesi, AC'leri, testleri ve sabotajları
değişmedi.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 (26321e8b) | DÜŞÜK | Açık kararlar O-6 satırının karar sütunundaki "(O-6b, açık)" -> "(O-6b, 2026-12-29 kapandı)". |
| F-2 (26321e8b) | DÜŞÜK | DL-3 çapraz listelere eklendi: "Neden ayrı paket" paragrafı; Repo Scope ve teslim listesindeki dilim PR kapsamı (AC-38); Test Expectations tarayıcı listesi (AC-37); kanıt yeri (`…-dl3-01/`); Ready-for-dev sabotaj aralığı (SB-1…SB-31 ve SB-23b) ve XMC maddesi (X-1b, X-1c); Dağıtım sürüm notu ve gözlem ("görünür değişiklik yok; çağıran isterse pencere işlem bitene kadar açık kalır"). |
| F-3 (26321e8b) | DÜŞÜK | DL-3 bölümüne ve Dependencies "Sıra" maddesine tek cümle: DL-3 de `_GlobalConfirmation.cshtml`'e yazar; 2026-12-28 dosya izninin koşulu DL-3 için de geçerlidir (kod MOD-0286-FU04 DL-2 birleştikten sonra başlar); DL-1 ve DL-2 ile arasında sıra yoktur, DL-1 ile aynı dosyaya yazdığı için PR'dan önce main alınır. |
| F-4 (26321e8b) | DÜŞÜK | O-6b, O-7, O-8'in kaynağına CT iş defterinin iki maddesi eklendi (kayıt henüz yerelde, ana dala girince commit atfı eklenir); soru metinleri: CT · Destek sohbeti, sahibe giden mesaj, 2026-12-29; metin depoda yok eklendi (Sahip izinleri, izin tablosu, Açık kararlar). Ölçüldü: kaydın commit'i yalnız yerel bir CT dalındadır; o dalın uzak karşılığı onu içermez. Açık paket uzak depoda olmayan bir commit'e atıf vermez: commit kimliği paketten tamamen çıkarıldı, kayıt ana dala girince commit atfı eklenir (CT, rev 11). İki defter maddesinden biri sorunun Destek sohbetinde sorulduğunu, öteki sahibin yanıtını yazar. (rev 14: defter numaraları bu nottan da çıkarıldı; kaynak artık karar kaydıdır.) |
| F-5 (26321e8b) | DÜŞÜK | "2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır" cümlesinin geçtiği her yere (Sahip izinleri, Module Summary, Owned Objects 1 ve 7, AC-2, Açık kararlar O-6 ve O-6b) "(yazar okuması: aynı ölçüye verilmiş yeni sahip kararı)" eklendi. Değişiklik notları tarihçedir, değişmedi. |
| F-6 (26321e8b) | DÜŞÜK | Ana dalda (`origin/main` `c47c22d7f`) ölçüldü: `.form-control` doğrulama kuralı `backbone-custom.css` `:4009` (yorum başı) … `:4023` (kapanış); `:4008` boş satırdır. `:4008-4021` yazan yerler `:4009-4023`, `:4021`'den sonra yazan yerler `:4023`'ten sonra oldu (Module Summary, Ownership, izin tablosu, Owned Objects 6, Repo Scope, AC-19, Açık kararlar O-5). CT talimatı `:4008-4023` diyordu; ölçüm `:4009`'u verdi. Aynı ölçümle Owned Objects 6'daki `-2px` atfı `:4015-4016` -> açıklama `:4016-4017`, bildirim `:4022` oldu. |

## Değişiklik notu (revizyon 10)

Taban: rev 09 (sha256 `0847a671…f2e1c8`). rev 10 — sahip O-6b, O-7, O-8 evet (2026-12-29); 0847a671 incelemesi F-1…F-3
(kayıt `docs/records/reviews/MOD-0286-FU06/2026-12-29-0847a671.md`, KOŞULLU, üç düşük). Kaynak: sahip, 2026-12-29, CT · 4Modul aktarımı; sahibin sözü
aynen: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»

| Kaynak | Düzey | Kapanış |
|---|---|---|
| O-6b | sahip | Kapandı, evet. Soru: «FU06 O-6b: Düğmelerin üstü de 24 px olsun mu? Önerim evet. Neden: pencerenin içi dört kenardan aynı payla durur, tek ölçü olur.» Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» İki aralık tek değişkenle 24 olur; 2026-09-24 '22 px' düğme ölçüsünün yerini artık koşulsuz bu karar alır. `[O-6: 24; O-6b]` işaretleri `[O-6: 24]` oldu; O-6b'ye bağlı cümleler (Module Summary, Sahip izinleri, Owned Objects 1, 2 ve 7, Dependencies, AC girişi, AC-2, Ready-for-dev, Teslim dilimleri, Açık kararlar O-2 ve O-6, XMC X-1) olgu olarak yazıldı; O-6b "hayır" listesi tarihçedir "(seçilmedi)". |
| O-7 | sahip | Kapandı, evet. Soru: «FU06 O-7: Kısayol penceresindeki fazladan boşluk da kalksın mı (1 satır)? Önerim evet. Neden: kalırsa o tek pencere farklı görünür.» Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» `shared/diten-shortcuts.js:260` kapsama girer, DL-1'in üçüncü dosyasıdır. O-7'ye bağlı koşullar olgu olarak yazıldı: künye `risk` ve `slice`, Ownership, Owned Objects 1 ve 2 (K satırı), Etkilenen testler, Repo Scope, Protected Paths, Runtime Constraints, AC-1, Teslim dilimleri, XMC X-1b; Ready-for-dev maddesi işaretlendi. Açık kararlar O-7 satırındaki "O-6 (c) ise soru düşer" tarihçe olarak kalır. |
| O-8 | sahip | Kapandı, evet: `_GlobalConfirmation.cshtml` davranış değişikliği izni. Soru: «FU06 O-8: Onay penceresine isteğe bağlı "işlem bitene kadar açık kal" seçeneği eklensin mi? Önerim evet. Neden: hata olunca kullanıcının yazdığı gerekçe kayboluyor; Toplantı ve Çalışan bunu istiyor. Seçeneği kullanmayan 52 çağrı değişmez.» Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» DL-3 aday olmaktan çıktı ve kapsama girdi. "aday" ifadesi şuralardan kalktı: künye `risk` ve `slice`, Dependencies tahmini, AC dilim eşlemesi ve AC-29, DL-3 bölüm başlığı ve durum satırı, Teslim dilimleri tablosu ve altındaki paragraf. DL-3'ün içeriği (sözleşme, testler, sabotajlar, saat tahmini değerleri) değişmedi; risk notuna iznin verildiği eklendi. Paket üç dilimdir (`slice`, Dependencies, Ready-for-dev); Frontend File Contract'taki yeni test sayısı üç oldu. XMC X-1c izin verildi. |
| F-1 (0847a671) | DÜŞÜK | O-6b evet ile kapandı. Owned Objects 3 ham pencere (düğme 22 -> HEDEF), Failure Path "Kendi sınıfını veren çağıran" (kutu -> düğme 12 -> HEDEF) ve XMC X-2 (ham pencerelerde düğme payı 22 -> HEDEF) artık kararla uyumludur; üç yerin metni değişmedi. |
| F-2 (0847a671) | DÜŞÜK | İşaret değişikliğiyle kapandı (`[O-6: 24; O-6b]` -> `[O-6: 24]`): Owned Objects 1, Repo Scope ve DL-1 yazılacak listesi aynı işareti taşır. |
| F-3 (0847a671) | DÜŞÜK | Kapandı. Açık kararlar O-6 satırının öneri sütunu "(a) 24 — başlık 2026-12-29, düğme O-6b 2026-12-29: karar verildi" oldu. |
| İzin tablosu | kontrol | "Sahip izinleri ve kararları" bölümüne paketin değiştirdiği her dosyanın iznini ve iznin yerini yazan tek tablo eklendi ("Değişen dosyalar ve izinleri"). Eksik dosya izni yok; verilmemiş olanlar aynı bölümde: push, PR, ana dala alma, onay satırı. |

## Değişiklik notu (revizyon 09)

Taban: rev 08 (sha256 `66737356…2a0814`). rev 09 — inceleme bulguları F-1…F-3 (rev 08 / 66737356 incelemesi
KOŞULLU). Bu tablodaki F-1…F-3 rev 08 dar incelemesinin kimlikleridir; rev 02 tablosundaki F-1…F-11 ile aynı değildir.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul (rev 08'deki ifade CT talimatından geldi). "2026-12-29 kararı 2026-09-24 '22 px' kararının yerini aldı" fazla genişti: sahip yalnız «Başlıktan sonra 24px» sorusuna evet dedi; 22 px kuralı son satır → düğmeler aralığıyla ilgilidir, yani O-6b'nin konusudur. İfade şu yerlerde "başlık → ilk satır 24 (sahip, 2026-12-29); 2026-09-24 '22 px' düğme ölçüsünün yerini alması O-6b teyidine bağlı" oldu: rev 08 değişiklik notu (Karar satırı), Sahip izinleri (O-6 ölçü kararı), Module Summary DL-1 paragrafı, Owned Objects 1 (`backbone-custom.css:6385-6390` yorum satırı; yorumun düğme cümlesi O-6b'ye bağlandı), Owned Objects 7 (`dialog-confirm-sizes-ct.test.js` yorumu O-6b'ye bağlandı), AC-2 (test yorumu O-6b'ye bağlandı), Açık kararlar O-6 (karar veren ve sözü; "sahip (a)'nın yalnız başlık kısmını açıkça onayladı; düğme kısmı O-6b" eklendi). O-6 satırındaki seçenek (a)'nın metni sorulan seçeneğin kaydıdır, değişmedi. |
| F-2 | DÜŞÜK | Kabul. O-6b "hayır" gelirse yeniden yazılacak maddeler listesi tamamlandı: AC-7, AC-13, Owned Objects 1'deki `:91` ve `:6395` satırları, Test Expectations (b) ve (i), Validation Rules ve Failure Path'teki düğme payı maddeleri (Validation Rules değer kuralları; Failure Path "Eksik içerik"). Bu satırların işareti `[O-6: 24]` yerine `[O-6: 24; O-6b]` oldu. |
| F-3 | DÜŞÜK | Kabul. Ready-for-dev'deki O-7 maddesinin koşulu "(c) seçilmedi", bağımsız inceleme maddesinin koşulu "O-6 kapandı" diye güncellendi; Açık kararlar O-2 "uygulanması O-6'ya bağlı" yerine "O-6 kapandı (24); düğme kısmı O-6b". Açık kararlar O-7 satırına dokunulmadı: oradaki "O-6 (c) ise soru düşer" ifadesi tarihçe olarak kalır (O-6 (c) seçilmedi). |
| F-2 ek | DÜŞÜK | Failure Path "Yinelenen boşluk" maddesi de düğme payıyla ilgilidir (gövdenin son çocuğunun payı düğme payına eklenmez; `mt-3` geri gelirse `:6395` ezilir): işareti `[O-6: 24; O-6b]` oldu ve O-6b "hayır" listesine eklendi (CT, 2026-12-29). |

## Değişiklik notu (revizyon 08)

Taban: rev 07 (sha256 `4cfba972…08998d`). rev 08 — yalnız O-6 kapandı (24 px), O-6b teyit açık. Başka değişiklik yok; O-7 ve O-8
açık kalır.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| Karar | sahip | O-6 kapandı: HEDEF_PX = 24. Kaynak: sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18. Soru: «Pencere boşluğu. Başlıktan sonra 24px. Önerim: evet.» Sahibin sözü: «21 maddenin hepsine önerdiğin gibi evet.» başlık → ilk satır 24 (sahip, 2026-12-29); 2026-09-24 '22 px' düğme ölçüsünün yerini alması O-6b teyidine bağlı; eski karar tarihçe olarak durur (Module Summary, Açık kararlar O-6). Pakette "karar bekliyor (O-6)" ve "öneri 24" ifadeleri O-6'nın kapandığı her yerde güncellendi: künye `slice`, Module Summary, Ownership, Owned Objects 1, 2 ve 7, Repo Scope, Dependencies, Validation Rules, Failure Path, Acceptance Criteria, Test Expectations, Ready-for-dev, Implementation Notes 3, Teslim dilimleri, Açık kararlar, XMC X-1. Değişiklik notları (rev 02…07) tarihçedir, değişmedi. |
| O-6b | açık | Sahibin sorusu yalnız "başlıktan sonra" diyordu. Paket HEDEF_PX'i tek değişkenle iki aralıkta kullanır (başlık → ilk satır ve son satır → düğmeler); son satır → düğmeler aralığının da 24 olması paketin tek değişken tasarımından gelir; sahibe ayrıca teyit sorusu soruldu (O-6b, açık). Açık kararlar tablosuna O-6b satırı eklendi; DL-1 ready-for-dev ön koşulu olarak Ready-for-dev listesine yazıldı. |
| Yeniden ölçüm | kontrol | Ana dal alındıktan sonra yalnız O-6'nın dokunduğu satırlar yeniden ölçüldü: `git log 4bfac330b..<alınan ana dal ucu>` `_GlobalConfirmation.cshtml`, `backbone-custom.css`, `shared/diten-shortcuts.js` ve `dialog-confirm-sizes-ct.test.js` için commit döndürmedi. `_GlobalConfirmation.cshtml:63` (`padding: '1.5rem'`), `:91` (`actions` `mt-3`), `:139`, `:425`; `backbone-custom.css:6271` (blok başı), `:6357` gövde, `:6364-6365` başlık, `:6385-6390` yorum ("the buttons 22px below the body" `:6389`), `:6395` düğme `1.375rem`, `:6584` `:has()`; `diten-shortcuts.js:254-262` (`mt-3` `:260`); `dialog-confirm-sizes-ct.test.js:6`, `:31-35`. Kayma yok. Öteki satır atıfları yeniden ölçülmedi. |

## Değişiklik notu (revizyon 07)

Taban: rev 06 (sha256 `91b7a3b3…097ab7`).

| Kaynak | Düzey | Kapanış |
|---|---|---|
| CT kararı | plan | Dilimlerin düşürülme sırası "Teslim dilimleri" tablosunun altına ve "Dependencies"e yazıldı: 10 Ocak'a sığmazsa önce DL-3 düşer ve 10 Ocak sonrasına ayrı birleşmeyle kalır; DL-1 ve DL-2 birlikte gider; gerekirse sonra DL-1 düşer; DL-2 en son düşer. DL-3'ü kullanacak paketlere (Toplantı, Çalışan) not: DL-3 düşerse bugünkü "önce kapan, sonra çağır" davranışıyla kalırlar (DL-3 bölümü, ön koşul 5). |
| Açık depo taraması | kontrol | Paket açık depo gözüyle tarandı (kapanmamış bir güvenlik açığının tarifi: bir ucun neyi denetlemediği, sızıntı yolu, yetki atlama yolu). **Yok.** Pakette kalanlar yalnız bu paketin kendi tasarım kararlarıdır (şeride yazılan metnin `text()` ile metin olması, hatanın kendi iletisinin gösterilmemesi) ve istemci tarafı bir betik hatasının (`TypeError`) ölçümüdür; hiçbiri bir ucu, yetkiyi ya da veriyi tarif etmez. Yerel ev dizini yolu yok (`<scratchpad>` yer tutucusu). Değişiklik gerekmedi. |

## Değişiklik notu (revizyon 06)

Taban: rev 05 (sha256 `512156bf…596fcd`), DL-3 bağımsız inceleme tur 2 (son tur), KOŞULLU. Her bulgu inceleyenin depo dışı deney betiği
(`exp.js`; `STYLE=race` / `STYLE=manual`, `SAB=noclear` / `noattempt` / `both`) yazar tarafından koşularak ölçüldü; ek olarak yazar aynı
betiğin bir kopyasına zaman damgalı bir dizi (`stale2`) ve bütün `clearTimeout`'ları ile deneme denetimini kaldıran bir biçim (`SAB=all`)
ekledi. Gerçek parça, gerçek SweetAlert 11.14.5, jsdom 26.1.0. İtiraz yok.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| E-1 | ORTA | Kabul, ölçüldü. Sözleşme yarış (race) biçimine bağlandı: her basışta yerel zamanlayıcı, sonuçlanınca `clearTimeout`; geç sonucun yok sayılması **yapı gereğidir** (`preConfirm` Promise'i bir kez sonuçlanır, kaybeden dalın yazacağı yer yoktur). Deneme numarası zorunluluktan çıktı. SB-32 düşürüldü (race biçiminde deneme denetimi yoktur; `SAB=noclear` ile de (x) yeşil). (x)'e "eski zaman aşımı" alt durumu eklendi; kırmızı kanıtı yalnız ortak zamanlayıcılı, hiç temizlemeyen biçimde çıktı (`STYLE=manual SAB=all`: ikinci basış beklerken şeritte `ErrorOccurred`); race biçiminde tek değişiklikle üretilemez. "Yeşil kalan yok" paragrafı "Yeşil kalanlar" diye düzeltildi. |
| E-2 | DÜŞÜK | Kabul. "Geç ret yakalanmamış `TypeError` atar" cümlesi genelleştirilmişti. Ölçüm: `STYLE=manual node exp.js <scratchpad> noesc hang` -> `TypeError: Cannot read properties of undefined (reading 'validationMessage')` (SweetAlert `setInnerHtml(domCache.validationMessage, …)`); aynı dizi `STYLE=race` ile hata atmadı; `closedcall` (kapanmış pencerede `Swal.showValidationMessage`) -> "no throw". Cümle bu koşullu sonuçla yeniden yazıldı. Atıf düzeltildi: rev 05'teki o satır yazarın, inceleyenin tur 1 betiğini koruma olmadan (`noesc`) koşmasından geliyordu; inceleyenin bulgusu değildi. |
| E-3 | DÜŞÜK | Kabul. (x) adım sırası açık yazıldı: zaman aşımı -> geç başarı -> ikinci basış -> ikinci zaman aşımı -> Esc -> ikinci Promise'in geç reddi. |
| E-4 | DÜŞÜK | Kabul. Kullanan paketlerin ön koşulu 4: zaman aşımından sonra gelen `onCancel` "işlem yapılmadı" demek değildir; çağıran sonuç ne olursa olsun sayfa durumunu kendisi tazeler. |
| E-5 | DÜŞÜK | Kabul. (w) "belge koşusu, guard değil" diye işaretlendi; sabotaj ve regresyon sayımından çıktı. Guard olarak yalnız uyan geri çağrının metni koruduğunu sabitler. |

## Değişiklik notu (revizyon 05)

Taban: rev 04 (sha256 `c9562a4a…4c18a`), DL-3 bağımsız inceleme tur 1, KOŞULLU. Her bulgu kodla ve inceleyenin jsdom deney betiği yazar
tarafından yeniden koşularak doğrulandı (gerçek parça, gerçek SweetAlert 11.14.5). İtiraz yok. CT teknik kararları sahip onayı değildir.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| D-1 | ORTA | Kabul, ölçüldü. Koruma olmadan bekleme sırasında Esc pencereyi DOM'dan kaldırdı, metin kayboldu, `onCancel` çağrılmadı; geç ret kapanmış pencerede yakalanmamış `TypeError` attı. rev 04'teki "#2335 kendisi engelleyebilir" yanlıştı; paragraf ölçülen sonuçla yeniden yazıldı. SB-23b eklendi; (s) DOM varlığını ve kutu değerini ölçer (CT kararı). |
| D-2 | ORTA | Kabul, ölçüldü. `Meetings/form.js:495`, `:526`, `:637` hatada `DitenModal.error` açıp `undefined` döndürür, `:640` başarıda `DitenModal.success` açar; geri çağrı içinde `Swal.fire` onay penceresinin yerini aldı, metin kayboldu. Sözleşmeye yazıldı (CT kararı): bu kipte geri çağrı Swal / DitenModal açmaz; hatayı yalnız ret ya da `false` ile bildirir; `undefined` başarıdır. Kullanan paketlerin ön koşulu; (w) durumu ve AC-41. `showToast` SweetAlert değildir (Notyf / Notiflix, `_GlobalNotification.cshtml:176`, `:238`), başarı bildirimi için kullanılabilir. |
| D-3 | ORTA | Kabul (CT kararı). `keepOpenTimeoutMs` (varsayılan 30000): süre dolunca `ErrorOccurred`, pencere açık, düğmeler açık, Vazgeç / Esc ile çıkış; geç sonuç deneme numarasıyla yok sayılır. (x) durumu, AC-40, SB-31, SB-32. İkinci basışın tekrar güvenliği risk notuna ve AC-32'ye çağıranın işi ve kullanan paketlerin ön koşulu olarak yazıldı. |
| D-4 | ORTA | Kabul, ölçüldü (boş zorunlu kutuda `callback` 0 kez). (v) durumu, AC-39, SB-28 (doğrulama sırası). |
| D-5 | DÜŞÜK | Kabul. İleti işlevi `try` içinde; fırlatır ya da boş dönerse yedek metin. SB-29 (yedek kaldırılır), SB-30 (`try` kaldırılır). |
| D-6 | DÜŞÜK | Kabul. AC-31 daraltıldı: işlevin döndürdüğü metnin içeriği çağıranın sorumluluğu; parça yalnız onu metin olarak yazar. |
| D-7 | DÜŞÜK | Kabul (CT kararı: ayrı sabit). `:209-215` haritasına eklenirse `confirmations[keyOrTitle]` araması `showConfirm('ErrorOccurred')` başlığını değiştirir (`:225`); AC-36. |
| D-8 | DÜŞÜK | Kabul. SweetAlert `showLoading` `aria-busy="true"` yazar, `hideLoading` kaldırır, `showValidationMessage` `aria-invalid` ve `aria-describedby` yazar ve odağı kutuya verir (paketlenmiş dosya; jsdom'da odak kutuda ölçüldü). (y) durumu, AC-42. |
| D-9 | DÜŞÜK | Kabul. DL-1 aynı işleve yazar (`:425`); birleştirme sırası notu DL-3 bölümüne yazıldı (CT kararı). |
| D-10 | DÜŞÜK | Kabul. Künye `risk` (3) "etki yalnız görseldir" DL-3 ile çelişiyordu; DL-1/DL-2 görsel, DL-3 davranış diye düzeltildi. |
| D-11 | DÜŞÜK | Kabul (CT kararı). Tahmin 6–8 saat; jsdom'da `Swal.isVisible()` pencere DOM'dayken de `false` döndü (ölçüldü), testler DOM varlığıyla ölçer. |

## Değişiklik notu (revizyon 04)

Taban: rev 03 (sha256 `c5a425be…1f4d44c`).

| Kaynak | Düzey | Kapanış |
|---|---|---|
| CT · 4Modul, CT kararı (2026-12-28) | aday | DL-3 (aday) eklendi: `showConfirm`'e isteğe bağlı `keepOpenUntilDone` seçeneği. Kapsama alınmadı; sahip izni O-8 olarak açık. Bağımsız dilim, ayrı WP; DL-1 ve DL-2'yi bekletmez. Sorun kodla ölçüldü (`_GlobalConfirmation.cshtml:449-455`, `:427`; SweetAlert 11.14.5 paketlenmiş `sweetalert2.js`'te `handleConfirmButtonClick` ve `preConfirmValue === false` yolu). AC-29…AC-38, SB-19…SB-27, saat tahmini ve risk notu yazıldı. Yedek hata metni için yeni anahtar gerekmez: `ErrorOccurred` 7 dilde var (ölçüldü). |

## Değişiklik notu (revizyon 03)

Taban: rev 02 (sha256 `6e59fe9a…25dec`), bağımsız inceleme tur 2 (son tur), KOŞULLU. Tur 1 bulgularının hepsi kapandı; F-2 ve F-10
itirazları kabul edildi. Her bulgu kodla yeniden ölçüldü.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| G-1 | ORTA | Kabul. (1) `:6449` `.swal2-container .swal2-modal.swal2-popup .swal2-input-label` (0,4,0)'dır (`backbone-custom.css:6449-6452`); yalnız önek düşerse yeni kural (0,4,0) olur, berabere kalır ve dosyada sonra geldiği için yine kazanır: SB-10 kırmızı olmazdı. SB-10 artık "önek ve `.swal2-html-container` düşer" diye tanımlı: (0,3,0) < (0,4,0), sıradan bağımsız kırmızı. (2) `.diten-field` düşünce DL-2 seçicileri üreticininkiyle aynı olur ve sonra yüklendiği için `.diten-field` durumlarında yine kazanır; rev 02'deki "açık hâlde kaybeder" yanlıştı. (l)'ye `.diten-field` dışı karşı-örnek eklendi (doğrulanmış sıradan Select2 üreticinin payını korur); SB-15 orada kırmızıdır; beklenen sütunlar düzeltildi. |
| G-2 | DÜŞÜK | Kabul. AC-10'un öğe listesine gövdenin ilk ve son doğrudan çocuğu eklendi; SB-4 artık (h) V1'de kırmızıdır (son çocuk `mb-2`, 8 px `!important`). |
| G-3 | DÜŞÜK | Kabul. AC-26'daki yasak sabit `HEDEF_PX / 16` rem'den (ve `HEDEF_PX` px'ten) türetilir; elle yazılmış değer yok. Bugün blokta bu biçimde tek pay bildirimi `:6395`'tir (ölçüldü). |
| G-4 | DÜŞÜK | Kabul. O-6 (b) metnine "başlık -> ilk satır da 22 olur" yazıldı (aynı değişkenden okunur). |
| G-5 | DÜŞÜK | Kabul. (c) senaryosu için AC-27 (dar sabotaj: SB-9, SB-12) ve AC-28 (dar tarayıcı: 1440 px `tr` tek karşılaştırma) eklendi; kanıt seviyesi E3 kalır (CT kartı E-tablosu: E3 "Runtime API/UI smoke", `docs/guides/operations/control-tower-operating-card.md:685-692`). |
| G-6 | DÜŞÜK | Kabul, yeniden ölçüldü: jsdom 26.1.0'da `required` ve boş değerli bir `select` `:invalid` eşleşir, `form.was-validated .form-select:invalid ~ …` kardeş seçicisi de eşleşir; değer verilince `:valid` olur. Implementation Notes 7 (e) kapandı; AC-21'deki kaçış cümlesi sürüm tuzağı notuna indi. |
| G-7 | DÜŞÜK | Kabul. `Tasks/reassign.js:93-104` gövdesi açıklamayla başlar (`<p class="${look.description}">`), etiketle değil: başlık -> ilk satır bugün 12'dir. V7 ikiye ayrıldı: V7a `Meetings/task-from-meeting-dialog.js:40` (ilk çocuk `.form-label`, 12 + 14 = 26) ve V7b `Tasks/reassign.js:93-104` (12). |
| H-1 | yazar | Yazarın kendi bulgusu (G-1 ile aynı sınıf). (a) SB-16: DL-2'nin temel kuralı (0,7,1), üreticinin `--focus` / `--open` kuralına (0,7,1) eşittir ve sonra gelir; değeri de aynıdır. Odak karşılıkları silinince açık hâl sonucu değişmez; SB-16'yı yalnız (k) yakalar. (b) SB-17: `:3958-3963`'teki ölçüm sağdan sola kapta mantıksal payın etkili olmadığını söyler; mantıksal ve fiziksel özelliği aynı yarışta sayan bir basamaklama modeli SB-17'de (l) RTL'yi yeşil bırakabilir. SB-17'yi (k) ve AC-24 taşır. İki sütun düzeltildi, Failure Path yazısı da. |

## Değişiklik notu (revizyon 02)

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul. "Hedef (karar verilmiş)" kaldırıldı. Hedef sayı HEDEF_PX adıyla tek yerde, karar bekliyor (O-6): 24 öneridir ve 2026-09-24 sahip kararındaki "düğmeler gövdenin 22 px altında" kararının yerine geçer (`frontend/Diten.Web/tests/dialog-confirm-sizes-ct.test.js:5-6`, `backbone-custom.css:6385-6390`). O-6 Ready-for-dev ön koşuludur. 2026-12-28 dosya izni (karar kaydı) plan ve dosya iznidir, ölçü kararı değildir. |
| F-2 | ORTA | Kısmen kabul. Kenar kuralları yalnız gövdenin doğrudan çocuğunu görür; iç içe sarılmış gövdede iç satırın payı dışarı taşar (Lots durum penceresi: açıklama -> etiket 22 kalır, 14 olmaz). İç içe kural yazılmadı (gizli son çocukla da bozulur, modül işaretlemesine bağlanır); dürüst beklenen değer V8 türü olarak tabloya ve AC-13'e yazıldı, Lots ve Quarantine pencereleri ölçüm listesine girdi, izleme FU06-T5. **İtiraz (kısmi):** kısayol listesinin tablosu dış pay taşımaz: `.diten-shortcuts-table { margin-block-end: 0; }` (`backbone-custom.css:4708`); o pencerede düğme üstünün 12 kalmasının tek nedeni `mt-3`'tür (F-3, O-7). |
| F-3 | ORTA | Kabul. `shared/diten-shortcuts.js:256-261` `actions` değerini kendi `'d-flex justify-content-end mt-3 w-100 gap-2'` değeriyle ezer (`:260`); düğme üstü 12 kalır. Sahip kararı O-7 (öneri: evet, üçüncü dosya); hayır ise adıyla istisna. |
| F-4 | ORTA | Kabul, farklı yoldan. rev 01 seçicileri öneksiz yazılmıştı (`.dt-dialog-body[style*=…] ~ .swal2-input-label` (0,3,0) < `:6449` (0,4,0)) ve `:not(:has())`'in nereye bağlandığı belirsizdi. rev 02'de bütün yeni seçiciler `.swal2-container .swal2-modal.swal2-popup` önekli ve özgüllükleriyle yazılı; `:has()` kullanılmaz (test motoru ayrıştıramıyor, ölçüldü). Sonucu ölçen guard: AC-10 basamaklama hesabı (eşleşme + `!important` + özgüllük + sıra) her türde kazanan değeri iddia eder. SB-10 (önek düşer) ve SB-11 (gizli gövde koşulu bozulur) eklendi. |
| F-5 | DÜŞÜK | Kabul. Takma adlı `S.fire` ham pencere: `Platform/Tenants/details.js:2338` (`const S = window.Swal`, `:2324`). Ham pencere sayısı 5; liste, X-2 ve FU06-T4 güncellendi. |
| F-6 | DÜŞÜK | Kabul. Select2'li `.swal2-select` yuvası V9 türü olarak eklendi (`Meetings/form.js:519-552` organizatör devri; `shared/diten-dialog.js:44-84`); AC-13 ölçer. |
| F-7 | DÜŞÜK | Kabul; rev 01'deki "kendi boşluğunu korur" yanlıştı. `.audit-redaction-swal` kuralları (`backbone-custom.css:2618-2656`) başlığın alt payına ve düğme payına dokunmaz; o pencerede başlık -> açıklama ve kutu -> düğme 12 -> HEDEF olur. Failure Path düzeltildi; X-2'ye MOD-0021 eklendi. |
| F-8 | DÜŞÜK | Kabul: matris daraltıldı ve tahmin yükseltildi. Tam matris (2 genişlik × 2 yön × 2 tema) yalnız V1, V4, V5'te ve kiracı kabuğunda; öteki türler 1440 px `tr` açık temada bir kez ve 360 px'te bir kez; platform kabuğu `en` / `tr` (2 dil), `ar` yok. DL-1 tahmini 3–4,5 saat. |
| F-9 | DÜŞÜK | Kabul. SB-12 (açıklamasız pencerede gövdeyi boş olmayan işaretlemeyle doldurmak: gövde gizlenmez) AC-9 (a)'yı, SB-13 (başlık kuralına üst pay) AC-2 "bütün kenarlar 0"ı kırmızı yapar. AC-9 (b) ve (d) üretici davranışıdır; üretim dosyasında sabotajı yoktur, sürüm tuzağı olarak durur (yazıldı). |
| F-10 | DÜŞÜK | Kabul (ad). `name` "Shared confirm dialog spacing and icon-field select2 validation padding" oldu; DCP-002 yeni adla yeniden koşuldu (çıkış 0); registry satırı güncellendi. **İtiraz (slug):** dosya adı `{ID}-{slug}.md` kuralına bağlı; slug değişirse dosya yeniden adlandırılır ve inceleme kayıtları eski yolu gösterir. DL-2 ile "dialog and select2 spacing" yine doğrudur; slug kalır. |
| F-11 | DÜŞÜK | Kabul. Parçanın son değişikliği `cc2500c2e` (2026-10-19); "38–39 px" Toplantılar kulesinin bugünkü taslak ölçümüdür, düzeltme sonrası değer değil (cümle düzeltildi); FU03 adayıyla sıra notu Dependencies'e yazıldı. |
| Karar | CT | O-1…O-4 CT ölçü kararıyla kapandı (CT kararı (2026-12-28); sahip onayı değildir): O-1 BL-698 FU04 DL-2f'de kalır; O-2 (b) 14 px; O-3 kutu kenarından ölçülür, metin aralıkları da kaydedilir; O-4 yalnız `mt-3` silinir. O-2 ve O-3'ün uygulanması O-6'ya bağlıdır. |
| Karar | sahip | O-5 kapandı, sahip kabul etti (CT · 4Modul, 2026-12-28; ek kayıt 01, bölüm 1). Soru: «Simgenin yazıya binmesi de bu küçük pakete eklensin mi?» Sahibin sözü: «Ekle.» DL-2 olarak eklendi; paket iki dilim oldu, `whole_pack` gereği kalktı. |
| Yönlendirme | sahip (CT aktarımı) | 2026-12-28 (ek kayıt 02): ölçü henüz kararlı değil. Sahip çizimdeki onay penceresi için «olanı değiştirmeyelim, değişiklik varsa söyle» dedi; 24 px ve kısayol penceresi ayrıca soruluyor (O-6, O-7). Ölçüye bağlı her madde **[karar bekliyor (O-6)]** işaretlendi; hedef tek yerde (HEDEF_PX); "olanı değiştirmeyelim" senaryosu O-6 altında yazıldı. |

## Sahip izinleri ve kararları — kaynak ve sınırı

- **Plan ve iki ortak dosya (2026-12-28 dosya izni (karar kaydı)).** Kapsam (karar kaydındaki gibi): "BL-695 ve BL-698 küçük paketi.
  Yalnız `_GlobalConfirmation.cshtml`, `backbone-custom.css` ve bunların testleri. Bağımsız inceleme UYGUN olunca, MOD-0286-FU04'ten
  sonra. Sürüm onayı, gönderme ve ana dala alma bu izne dahil değildir." Sahibin sözü: «Tamam, yapsın, sıkıntı yok. Onay veriyorum.»
  Kayıt: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28.
- **DL-2 eklenmesi (O-5, 2026-12-28; ek kayıt 01 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 1).** Soru (CT · 4Modul): «Simgenin yazıya binmesi de bu küçük pakete eklensin mi?»
  Sahibin sözü: «Ekle.»
- **Ölçü (sahip sözü, 2026-12-28; ek kayıt 02 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-02-2026-12-29.md`; ekran tasarımı sohbeti, aktaran CT · 4Modul).** Sahip çizimdeki onay penceresi için: «olanı değiştirmeyelim, değişiklik varsa
  söyle». Bu bir ölçü kararı değildir; O-6 ve O-7 ayrıca sorulur. Bu pakette "değişiklik varsa söyle"nin cevabı O-6 senaryosu
  paragrafıdır.
- **İzin verdiği:** bu planın yazılması; plan bağımsız incelemeden UYGUN geçtikten sonra yalnız
  `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` ve `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` ile
  bunların testlerinin değişmesi. `shared/diten-shortcuts.js` bu izinde değildir; dosya izni 2026-12-29'da ayrıca verildi (aşağıda).
  Kod MOD-0286-FU04'ten sonra (sahip) ve `@orchestrator` üzerinden yazılır; "FU04'ün ikinci dilimi (DL-2) birleştikten sonra"
  daraltması CT okumasıdır.
- **O-6 ölçü kararı (2026-12-29).** Kaynak: sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6). Soru: «Pencere boşluğu. Başlıktan sonra 24px. Önerim: evet.» Sahibin sözü: «21 maddenin hepsine önerdiğin gibi evet.» HEDEF_PX = 24:
  başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı) (eski karar tarihçe). Soru yalnız "başlıktan sonra" diyordu;
  düğme aralığı O-6b ile ayrıca soruldu ve kabul edildi (aşağıda).
- **O-6b düğme aralığı (2026-12-29).** Kaynak: sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6b). Soru: «FU06 O-6b: Düğmelerin üstü de 24 px olsun mu? Önerim evet. Neden: pencerenin içi dört kenardan aynı payla durur, tek ölçü olur.» Sahibin sözü: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» Son satır → düğmeler de 24;
  iki aralık tek değişkenle.
- **O-7 kısayol penceresi (2026-12-29).** Kaynak: sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-7). Soru: «FU06 O-7: Kısayol penceresindeki fazladan boşluk da kalksın mı (1 satır)? Önerim evet. Neden: kalırsa o tek pencere farklı görünür.» Sahibin sözü: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» Görünüm kararıdır;
  dosya izni ayrıca verildi (aşağıda): `frontend/Diten.Web/wwwroot/assets/js/shared/diten-shortcuts.js` yalnız `:260` (`mt-3`).
- **O-8 davranış değişikliği (2026-12-29).** Kaynak: sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-8). Soru: «FU06 O-8: Onay penceresine isteğe bağlı "işlem bitene kadar açık kal" seçeneği eklensin mi? Önerim evet. Neden: hata olunca kullanıcının yazdığı gerekçe kayboluyor; Toplantı ve Çalışan bunu istiyor. Seçeneği kullanmayan 52 çağrı değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) Sahibin sözü: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» Davranış kararıdır;
  dosya izni ayrıca verildi (aşağıda): `_GlobalConfirmation.cshtml` `window.showConfirm` işlevinde isteğe bağlı `keepOpenUntilDone`
  seçeneği (DL-3) ve testi.
- **O-7 ve O-8/DL-3 dosya izinleri (2026-12-29).** Kaynak: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (iki dosya izni satırı; CT · 4Modul). `diten-shortcuts.js`
  (O-7): «Tek satırlık fazla boşluk kalkar.» `_GlobalConfirmation.cshtml` yeni kapsam (O-8, DL-3): «İsteyen ekranda, işlem bitene kadar açık kalabilir. Bugünkü 52 kullanım değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) Sahibin sözü: «Evet, beşine de». Yeni testler
  izinlerin içindedir (karar kaydı, "Sınır"). «Bugünkü 52 kullanım değişmez» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) AC-43 ve SB-33 ile ölçülür.
- **İzin vermediği:** gönderme (push), PR açma, ana dala alma; paketin sürüm onayı (onay satırı); hedef ölçünün kendisi (O-6 ve O-6b; 2026-12-29
  kararlarıyla ayrıca verildi, yukarıda);
  `_GlobalConfirmation.cshtml`'de davranış değişikliği (2026-12-28 izni BL-695 ve BL-698 kapsamıyla sınırlı; DL-3 dosya izni
  2026-12-29'da ayrıca verildi, yukarıda);
  BL-699 (bildirimin yeri, telefonda arama kutusu). Bunlar ayrıca sorulur ya da bu pakette yoktur.
- **CT ölçü kararları (CT kararı (2026-12-28)):** O-1…O-4 (Açık kararlar tablosu). Sahip onayı değildir.

**Değişen dosyalar ve izinleri (tek tablo).** Paketin değiştirdiği her dosya, hangi izinle ve iznin nerede verildiği. 2026-12-28 dosya izni
(karar kaydı) bağımsız inceleme UYGUN olmasına ve MOD-0286-FU04'ten sonraya bağlıdır. O-6…O-8'in "evet"i görünüm ve davranış
kararıdır; dosya izinleri ayrıdır (karar kaydı, "Sınır"). Hiçbir izin push, PR, ana dala alma ya da onay satırı değildir.

| Dosya | Dilim | Ne değişir | İzin | İznin verildiği yer |
|---|---|---|---|---|
| `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` | DL-1 | `:91` `actions` `mt-3`, `:425` ölü `mt-3`, bu satırları anlatan yorumlar | dosya: 2026-12-28; ölçü: O-6, O-6b | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28; ölçü: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6, O-6b) |
| `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` | DL-3 | `window.showConfirm` davranışı: isteğe bağlı `keepOpenUntilDone` | dosya izni: verildi, 2026-12-29 (O-8, DL-3); karar: O-8 (davranış). CT okuması: 'FU04'ten sonra' koşulu DL-3'e de uygulanır (sahip kararı değildir) | dosya izni: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`_GlobalConfirmation.cshtml` yeni kapsam; «Evet, beşine de»); karar: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-8) |
| `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` | DL-1 | "THE SHARED CONFIRM" bloğu (`:6271-6584`) | dosya: 2026-12-28; ölçü: O-6, O-6b | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28; ölçü: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6, O-6b) |
| `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` | DL-2 | `:4023`'ten sonra eklenen doğrulama durumu kuralları | dosya: 2026-12-28; kapsam: O-5 | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28; O-5: ek kayıt 01 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 1 («Ekle.») |
| `frontend/Diten.Web/wwwroot/assets/js/shared/diten-shortcuts.js` | DL-1 | yalnız `:260` `mt-3` | dosya izni: verildi, 2026-12-29 (O-7); karar: O-7 (görünüm) | dosya izni: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`diten-shortcuts.js`; «Evet, beşine de»); karar: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-7) |
| `frontend/Diten.Web/tests/dialog-confirm-sizes-ct.test.js` | DL-1 | `:4-8` yorum, `:31-35` düğme iddiası | 2026-12-28 ("bunların testleri") | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28 |
| `frontend/Diten.Web/tests/confirm-dialog-spacing.test.js` (yeni) | DL-1 | yeni test (AC-1 `diten-shortcuts.js:260`'ı da okur) | 2026-12-28; O-7 dosya izni (yeni testler izinlerin içinde) | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-7 dosya izni) |
| `frontend/Diten.Web/tests/diten-field-select2-validated.test.js` (yeni) | DL-2 | yeni test | 2026-12-28; O-5 | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28; O-5: ek kayıt 01 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 1 |
| `frontend/Diten.Web/tests/confirm-keep-open.test.js` (yeni) | DL-3 | yeni test | dosya izni: verildi, 2026-12-29 (DL-3; yeni testler izinlerin içinde) | sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`_GlobalConfirmation.cshtml` yeni kapsam; karar kaydı "Sınır") |
| `*.resx` | — | değişmez (AC-15, AC-36) | gerekmez | — |

## Neden ayrı paket ve ana paketle ilişkisi

Ana paket (MOD-0286, `ready-for-dev`) belge, denetim listesi ve UI uyum CI'ı içindir; onay penceresi ve bildirim standardının sahibidir
(`_GlobalConfirmation.cshtml:199`: "MOD-0286 … formerly MOD-0013 modal/toast standard"). Bu paket o standardın iki dosyasında boşluğu
ve simgeli alanın ortak stilinde bir doğrulama durumunu düzeltir; DL-3 ile onay penceresine isteğe bağlı "işlem
bitene kadar açık kal" seçeneği ekler (`showConfirm`, `keepOpenUntilDone`). Ana paket bayt bayt aynı kalır. Kardeş paketler: MOD-0286-FU04 (sayfa
başlığı ve Golden düzeltmeleri; DL-2f'si `:7600`'ü daraltır), MOD-0286-FU05 (liste sayfa boyu), MOD-0286-FU02 (kayıtlı görünüm); son
ikisi bu dosyalara dokunmaz.

## Module Summary

### Hedef ölçü — HEDEF_PX (tek tanım)

| Ad | Değer | Durum |
|---|---|---|
| HEDEF_PX | **24** (1.5rem) | **karar verildi** (O-6 kapandı; sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18). Başlık → ilk satır O-6; son satır → düğmeler O-6b (sahip, 2026-12-29, CT · 4Modul aktarımı); iki aralık tek değişkenle |

Bu dosyada "HEDEF" geçen her yer bu satırın değeridir. Kodda değer tek yerde yazılır: `backbone-custom.css` onay penceresi bloğuna eklenen
`.swal2-container .swal2-modal.swal2-popup { --diten-dialog-gap: 1.5rem; }`; ölçüye bağlı her kural değeri `var(--diten-dialog-gap)` ile
alır (ürün özel değişkenle yazar: `--diten-tree-indent`, `backbone-custom.css:6785`). Testte değer tek sabittir: `HEDEF_PX`. Karar
değişirse değişen: bu satır, değişkenin tanımı ve testin sabiti (guard kararı sabitler; kararla birlikte değişmesi amaçlıdır).

**DL-1 — onay penceresi.** Kusur (BL-695): küçük onay penceresinde başlığın altı dar, düğmelerin üstü pencereden
pencereye farklı. Toplantı çiziminin önerisi 24 px'tir. rev 07'ye kadarki yazılı ölçü 2026-09-24 sahip
kararıydı: "düğmeler gövdenin 22 px altında" (`dialog-confirm-sizes-ct.test.js:5-6`); tarihçe olarak durur. 2026-12-28'de sahip «olanı
değiştirmeyelim, değişiklik varsa söyle» dedi (ek kayıt 02; ekran tasarımı sohbeti, aktaran CT · 4Modul). 2026-12-29'da sahip 24'ü seçti (O-6 kapandı; sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18; soru «Pencere boşluğu. Başlıktan sonra 24px. Önerim: evet.»,
söz «21 maddenin hepsine önerdiğin gibi evet.»). Bu karar: başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı); düğme aralığı O-6b ile ayrıca soruldu ve kabul edildi (sahip, 2026-12-29, CT · 4Modul aktarımı; soru «FU06 O-6b: Düğmelerin üstü de 24 px olsun mu? Önerim evet. Neden: pencerenin içi dört kenardan aynı payla durur, tek ölçü olur.», söz «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»).
24 pencerenin kendi iç payıdır (`_GlobalConfirmation.cshtml:63`, `padding: '1.5rem'`).

Bugün (CSS okuması, kutu kenarından kutu kenarına) — "değişiklik varsa söyle"nin girdisi:

- Başlığın altı 12 px: `backbone-custom.css:6364-6368` `margin: 0 0 0.75rem`.
- Düğmelerin üstü 12 px: paketin düğme sınıfı `mt-3` taşır (`_GlobalConfirmation.cshtml:91`); tema `.mt-3`
  `margin-block-start: 0.75rem !important` (`vendor/css/core.css:16268-16270`), bu yüzden `backbone-custom.css:6395` satırındaki
  `margin-block-start: 1.375rem;` (22 px; `!important` yok) paket kullanan hiçbir pencerede uygulanmaz; yalnız 5 ham pencerede uygulanır.
  2026-09-24 kararındaki 22 px paket pencerelerinde bugün görünmüyor.
- Açıklama `mb-2` taşır (`_GlobalConfirmation.cshtml:139`, `core.css:16392-16394`, 8 px `!important`); açıklama son satırsa düğmeye
  uzaklık 8 + 12 = 20 px, ad rozeti son satırsa 12 px; kısayol listesi 12 px; ham pencereler 22 px.
- Pencere bir ızgaradır (SweetAlert açarken `show(popup, 'grid')` yazar; sütun tanımı `vendor/libs/sweetalert2/sweetalert2.css:247`);
  ızgara öğelerinin boşlukları birleşmez, toplanır.

Hedef **[O-6: 24]** (O-6 ve O-6b kapandı): içerik ile düğmeler arası ve başlık ile ilk satır arası her türde HEDEF, kutu kenarından (O-3).

**DL-2 — simgeli alanda Select2, doğrulamadan sonra (O-6'dan bağımsız).** Form doğrulamasından sonra (`.is-invalid` / `.is-valid` ya da
formda `was-validated`) simgeli alandaki (`.diten-field`) Select2'de simge metnin üstüne biner. Neden: `vendor/css/core.css:9662-9669`
doğrulama durumunda tek seçimli `.select2-selection__rendered`'a `padding-inline-start: calc(0.9375rem - var(--bs-select-border-width))`
verir (`:9668`); seçicisi `form .form-select.is-invalid ~ .select2-container.select2-container--default .select2-selection--single .select2-selection__rendered`
(0,6,1), `backbone-custom.css:3954-3957`'deki `.diten-field` simge payı kuralını (0,5,0) ezer: metin başı yaklaşık 39 px'ten 14 px'e iner.
Çoklu seçim `core.css:9670-9676` (`:9675`) aynı durumda. Aynı kusurun `.form-control` karşılığı zaten düzeltilmiştir
(`backbone-custom.css:4009-4023`); Select2 karşılığı yoktur. Düzeltme yalnız `backbone-custom.css`'te, `core.css`'e dokunulmaz.

Ölçüm özeti (`c47c22d7f`):

| Ölçü | Değer |
|---|---|
| `showConfirm` çağrısı, iki biçim (parça dışında) | 314 çağrı, 215 dosya: `showConfirm(` 52 / 41 dosya, `showConfirm?.(` 262 / 178 dosya (`git grep -cE 'showConfirm(\?\.)?\('`, js ve Views, satır sayısı; takma adla çağrılar sayılmadı) |
| Görünüm paketini doğrudan kullanan dosya (`DitenDialogAppearance` ya da `DitenDialog.dialogLook`) | 9: `Governance/Users/index.js`, `PPM/Initiatives/index.js`, `Tasks/reassign.js`, `WorkCenterNext/app.js`, `shared/diten-shortcuts.js`, `shared/diten-dialog.js`, `Meetings/follow-up-dialog.js`, `Meetings/minutes-editor.js`, `Meetings/task-from-meeting-dialog.js` |
| Paketin düğme sınıfını kendi değeriyle ezen | 1: `shared/diten-shortcuts.js:260` (`mt-3`; O-7) |
| Paketsiz ham pencere, iki kabuktan birinde | 5: `DocumentManagement/TemplateMasters/index.js:1017`, `Platform/Administrators/index.js:279`, `Platform/AuditRetention/index.js:310`, `Platform/Tenants/details.js:2338` (takma ad `S`, `:2324`), `diten-unauthorized.js:37` |
| Paketsiz ham pencere, etkilenmeyen | `Account/login.js`, `Account/forgot-password.js`, `Account/reset-password.js` (`Layout = null`, `backbone-custom.css` yüklenmez); `pages/demand-ideas/` 3 dosya (`_Layout`, `backbone-custom.css` yüklenmez; ikisi bildirim); `shared/premium-modal.js` (kendi `mt-4`'ü, `core.css:16272-16274`, 16 px kalır) |
| "Neden" kutulu (`showInput`) çağrı | 31 satır; etiketsiz 3 (`Platform/Tenants/details.js:1738`, `:2645`, `Platform/Tenants/index.js:752`) |
| Açıklamasız (`subtext: ''`) çağrı | 9 satır; kutusuz olanlar ör. `CRM/ContentEngagementJourneys/details.js:36`, `:46`, `CRM/VisitPlanning/index.js:337` |
| Kullanılan kutu türleri | `textarea` 12, `text` 4, `select` 4, `date` 1 (yalnız `.swal2-input`, `.swal2-select`, `.swal2-textarea` yuvaları) |
| `backbone-custom.css` yükleyen layout | 2: `_LayoutTenantShell.cshtml:87`, `_LayoutPlatformAdmin.cshtml:104` (ikisinde de `sweetalert2.css`'ten sonra: `:73`, `:92`; `core.css`'ten sonra) |
| DL-2: doğrulama durumunda Select2 payını yazan üretici kuralları | `core.css:9662-9669` tekli (12 seçici: `is-invalid`, `is-valid`, `was-validated :invalid / :valid` × varsayılan / `--focus` / `--open`), `:9670-9676` çoklu (12 seçici) |

## Ownership and Boundaries

**Kapsam içi.**

- DL-1, `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml`: `:425` (Neden kutusunun `class` değeri; O-6'dan bağımsız) ve
  **[O-6: 24]** `:91` (paketin `actions` sınıfı); bu satırları anlatan yorum cümleleri.
- DL-1, `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css`: yalnız "THE SHARED CONFIRM" bloğu (`:6271-6584`): `:6385-6390` yorum
  (O-6'dan bağımsız: bugünkü gerçeği yazar) ve **[O-6: 24]** `:6357-6360` gövde, `:6364-6368` başlık, `:6395` düğme, aynı
  bloğa eklenen değişken ve yeni kurallar.
- DL-1 (O-7 evet, 2026-12-29): `frontend/Diten.Web/wwwroot/assets/js/shared/diten-shortcuts.js:260` yalnız `mt-3`.
- DL-1 testleri: `frontend/Diten.Web/tests/dialog-confirm-sizes-ct.test.js` yalnız `:4-8` (yorum) ve `:31-35`; yeni
  `frontend/Diten.Web/tests/confirm-dialog-spacing.test.js`.
- DL-2, `backbone-custom.css`: `.diten-field` bloğuna, `:4009-4023` (`.form-control` doğrulama karşılığı) kuralından hemen sonra eklenen
  doğrulama durumu kuralları; yeni test `frontend/Diten.Web/tests/diten-field-select2-validated.test.js`.

**Kapsam dışı.**

- BL-698, `backbone-custom.css:7599-7600`: MOD-0286-FU04 DL-2f (O-1 kapandı).
- `vendor/css/core.css` (DL-2 dahil): dokunulmaz.
- BL-699 (`_GlobalNotification.cshtml` bildirim yeri; `backbone-custom.css:1110-1114` ve `:2190-2224` telefon arama kutusu).
- Modüllerin kendi pencere dosyaları (215 + 9 + 5 dosya, 215 iki `showConfirm` biçimiyle; `diten-shortcuts.js` hariç, O-7): hiçbiri değişmez; görünüşleri ortak
  dosyadan değişir (XMC tablosu).
- İç içe sarılmış gövdelerin iç payları (V8; FU06-T5): bu pakette düzeltilmez, beklenen değer dürüstçe yazılır.
- `.antigravity/rules/premium-modal-standard.md` (`:14` popup padding, `:72-74` `mt-4` şablonu): korunan yol (FU06-T2).
- `shared/premium-modal.js` (`DitenModal`): kendi sınıflarını yazar, `dt-dialog-*` taşımaz; etkilenmez.
- Doğrulama şeridi (`.swal2-validation-message`, `:6564-6572`): kendi boşlukları değişmez.
- `inputAttributes.class` değerinin `mt-3` dışındaki ölü kısmı (FU06-T1).
- `.diten-field` dışındaki Select2'lerin doğrulama durumu: üreticinin değeri doğrudur (simge yok); değişmez.

## Owned Objects

### 1. DL-1 — değişen kurallar

**Tasarım (rev 02) [O-6: 24].** Boşluğu başlığın altı değil, başlıktan sonra gelen görünür satırın üstü taşır. Böylece
içeriksiz pencerede (başlık + düğmeler) yalnız düğmenin HEDEF'i kalır ve "başlıktan sonra görünür bir şey yok" koşulu (`:has()`) gerekmez.
Gizli yuvalar SweetAlert'in yazdığı satır içi `style="display: none;"` ile tanınır (ölçüldü, Owned Objects 4; aynı dosya bu deseni
kullanır, `:6468`). **Ölçüden bağımsız:** her yeni seçici `.swal2-container .swal2-modal.swal2-popup` önekini taşır ve özgüllüğü aşağıda
yazılıdır (F-4).

| Yer | Bugün | Sonra | Özgüllük ve rakip | O-6'ya bağlı mı |
|---|---|---|---|---|
| yeni — hedef değişkeni | yok | `.swal2-container .swal2-modal.swal2-popup { --diten-dialog-gap: 1.5rem; }` (değer HEDEF) | (0,3,0); değişken yalnız burada tanımlı | **[O-6: 24]** değer |
| `_GlobalConfirmation.cshtml:91` `actions` | `'d-flex justify-content-between mt-3 w-100 gap-2'` | `'d-flex justify-content-between w-100 gap-2'` | `.mt-3` `!important` kalkınca `:6395` kazanır | **[O-6: 24]** |
| `backbone-custom.css:6395` | `margin-block-start: 1.375rem` | `var(--diten-dialog-gap)` | `.swal2-container .swal2-modal.swal2-popup .swal2-actions` (0,4,0); rakip `sweetalert2.css:1115-1117` aynı seçici, `1rem`; `backbone-custom.css` sonra yüklenir | **[O-6: 24]** |
| `backbone-custom.css:6364-6368` başlık | `margin: 0 0 0.75rem` | `margin: 0` | (0,5,0); rakip `sweetalert2.css:1110-1114` (0,4,0) | **[O-6: 24]** |
| `backbone-custom.css:6357-6360` gövde | `padding: 0; margin: 0` | `padding: 0; margin: var(--diten-dialog-gap) 0 0` | (0,5,0); gizli gövdede etkisiz | **[O-6: 24]** |
| yeni — gövde kenarları | yok | `.swal2-container .swal2-modal.swal2-popup .swal2-html-container.dt-dialog-body > :first-child { margin-block-start: 0 !important; }` ve `… > :last-child { margin-block-end: 0 !important; }` | (0,6,0) `!important`; rakipler `mb-2` / `mt-3` gibi yardımcılar (0,1,0) `!important`, `:6400` rozet, `:6450` gövde içi `.form-label` | **[O-6: 24]** |
| yeni — gövde gizliyken ilk etiket | yok | `.swal2-container .swal2-modal.swal2-popup .swal2-html-container.dt-dialog-body[style*="display: none"] ~ .swal2-input-label { margin-block-start: var(--diten-dialog-gap); }` | (0,7,0); rakip `:6449-6452` (0,4,0) `0.875rem` | **[O-6: 24]** |
| yeni — etiketsiz kutu | yok | gövde görünürken `.swal2-container .swal2-modal.swal2-popup .swal2-html-container.dt-dialog-body:not([style*="display: none"]) ~ :is(.swal2-input, .swal2-select, .swal2-textarea):not(.swal2-input-label + *) { margin-block-start: 0.875rem; }`; gövde gizliyken aynı seçici `[style*="display: none"]` ile `var(--diten-dialog-gap)` | (0,8,0); rakip `:6415-6432` (0,4,0) `margin-block: 0` | **[O-6: 24]** |
| `_GlobalConfirmation.cshtml:425` `class` | `'form-control mt-3 px-3 py-2 rounded-3 border-light-subtle shadow-none'` | `mt-3` kalkar, gerisi aynı (O-4 kapandı) | görüntü değişmez (değer ölü, Owned Objects 4) | hayır |
| `backbone-custom.css:6385-6390` yorum | "the buttons 22px below the body" | O-6 kararı ve kaynağı (sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18): başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı). Yorumun düğme cümlesi: düğmelerin üstü 24 ve 22 px'in yerini aldığı (O-6b evet), eski karar adıyla tarihçe olarak | — | O-6 ve O-6b (24); yanlış yorumun düzelmesi bağımsız |
| `shared/diten-shortcuts.js:260` (O-7 evet) | `'d-flex justify-content-end mt-3 w-100 gap-2'` | `mt-3` kalkar | `:6395` kazanır | O-7 |

Seçicilerin jsdom'da eşleştiği ölçüldü (depo dışı betik, gerçek SweetAlert DOM'u yerine aynı yuva sırası): V5'te etiket "gövde gizli"
seçicisiyle eşleşir, kutu iki etiketsiz kutu seçicisiyle eşleşmez (etiket önünde); V6'da kutu "gövde görünür" seçicisiyle eşleşir.
Seçiciler öneridir; uygulayıcı aynı sonucu veren başka bir seçici yazabilir. Bağlayıcı olan Owned Objects 2'deki tablo, AC-10'daki
basamaklama guard'ı ve sabotajlardır.

### 2. Boşluk tablosu **[O-6: 24]** (kutu kenarından kutu kenarına; CSS okuması, tarayıcıda ölçülmedi)

"Sonra" sütunlarındaki HEDEF, Module Summary'deki HEDEF_PX'tir (24; başlık O-6, "son satır -> düğme" sütunu O-6b, ikisi de kapandı). "Bugün" sütunu O-6'dan bağımsızdır ve sahibin "değişiklik
varsa söyle" sorusunun cevabıdır.

| Tür | Örnek çağıran | Başlık -> ilk satır (bugün -> sonra) | Son satır -> düğme (bugün -> sonra) | Öteki aralıklar |
|---|---|---|---|---|
| V1 açıklama | ör. `CRM/TerritoryManagement/index.js:535` | 12 -> HEDEF | 8 + 12 = 20 -> HEDEF | — |
| V2 açıklama + ad rozeti | Golden Compact satır silme (`DevEnablement/GoldenReferenceCompact/index.js:60-69`) | 12 -> HEDEF | 12 -> HEDEF | açıklama -> rozet 14 (aynı) |
| V3 açıklamasız, kutusuz | `CRM/ContentEngagementJourneys/details.js:36` | — | başlık -> düğme 12 + 12 = 24 -> 0 + HEDEF | — |
| V3b yalnız ad rozeti | `CRM/ContentEngagementJourneys/details.js:57` | 12 + 14 = 26 -> HEDEF | 12 -> HEDEF | — |
| V4 açıklama + etiketli Neden kutusu | `Quarantine/blocked.js:109` | 12 -> HEDEF | kutu -> düğme 12 -> HEDEF | açıklama -> etiket 8 + 14 = 22 -> 14 (O-2 b); etiket -> kutu 4 -> 4 |
| V5 açıklamasız, etiketli kutu | `Meetings/form.js:500-511` | 12 + 14 = 26 -> HEDEF | 12 -> HEDEF | etiket -> kutu 4 -> 4 |
| V6 etiketsiz kutu | `Platform/Tenants/details.js:1738` (rozetli, platform kabuğu), `:2645` (açıklamalı) | 12 -> HEDEF | 12 -> HEDEF | rozet -> kutu 0 -> 14; açıklama -> kutu 8 -> 14 |
| V7a el yazısı çok alanlı, etiketle başlayan | `Meetings/task-from-meeting-dialog.js:40` (ve Toplantı'nın öteki iki penceresi) | 12 + ilk `.form-label` 14 = 26 -> HEDEF | 12 -> HEDEF | gövde içi aynı (sonraki etiketler kendi `mt-3`'ü ile 12) |
| V7b el yazısı çok alanlı, açıklamayla başlayan (kişi seçicili) | `Tasks/reassign.js:93-104` | 12 -> HEDEF | 12 -> HEDEF | gövde içi aynı (gövde içinde boşluklar birleşir: açıklama -> etiket 14) |
| V8 iç içe sarılmış gövde | Lots durum değiştirme (`Traceability/Lots/status.js:84-92`, gövde `Views/Traceability/Lots/_StatusDialog.cshtml:10-23`) | 12 -> HEDEF | kutu -> düğme 12 -> HEDEF | **açıklama -> etiket 22 -> 22** (dürüst değer): gövdenin tek doğrudan çocuğu açıklama `div`'idir; içindeki `[data-options]` satırının `mb-2`'si (8 px) blok sarmalayıcılardan dışarı birleşir ve kenar kuralı onu görmez; son iç çocuk gizli (`d-none`) uyarıdır. FU06-T5 |
| V9 Select2'li `select` yuvası | Toplantı organizatör devri (`Meetings/form.js:519-552`; Select2 `shared/diten-dialog.js:44-84` ile yuvanın yanına kurulur) | 12 + 14 = 26 -> HEDEF (gövde gizli, etiket) | 12 -> HEDEF | etiket -> kutu 4 -> 4 (Select2 kabı pay taşımaz; asıl `select` gizli ve akış dışı) |
| K kısayol listesi | `shared/diten-shortcuts.js:254-262` | 12 -> HEDEF | 12 -> HEDEF (O-7 evet) | tablo dış payı 0 (`backbone-custom.css:4708`) |
| A denetim gizleme penceresi | `Platform/AuditLog/index.js:672-700` | 12 -> HEDEF | 12 -> HEDEF | etiket kendi `mt-3`'ünü taşır (12, `didOpen`), değişmez |
| R ham pencere (paketsiz) | 5 dosya (Module Summary) | aynı | 22 -> HEDEF | — |

Not: gövde içindeki boşluklar birleşir (gövde bir ızgara öğesi, kendi blok bağlamı; V7b'de açıklama -> etiket bugün 14), gövde ile etiket
ızgara kardeşi olduğu için toplanır (V4'te bugün 22). O-2 (b) bu ikisini 14'te eşitler. Gizli başlıklı paket penceresi yoktur
(`showConfirm` başlığı hep doludur, `_GlobalConfirmation.cshtml:225`); başlık gizlenirse gövde üstte HEDEF + 24 alır (Failure Path).

### 3. DL-1 etki alanı ve tüketiciler (ölçüm)

- **Paket kullanan her pencere** (314 `showConfirm` çağrısı, 215 dosya, iki biçim + 9 dosyanın ham pencereleri): Owned Objects 2.
- **Paketsiz ham pencere, iki kabukta** (5 dosya): yalnız düğmenin üstü 22 -> HEDEF (`:6395`). Başlık ve gövde kuralları `dt-dialog-*`
  sınıfı ister; bunlar taşımaz. Değişken `.swal2-modal.swal2-popup` üzerinde tanımlı olduğu için ham pencereye de geçer.
- **Etkilenmeyen:** `Account` üç sayfa ve `pages/demand-ideas` üç dosya (`backbone-custom.css` yüklenmez), `premium-modal.js` (kendi
  `mt-4`'ü), bildirimler (`.swal2-toast`, `.swal2-modal` değil).
- **Toplantı'nın üç penceresi** `DitenDialog.dialogLook()` ile paketi alır (`shared/diten-dialog.js:22-28`); kapsam içidir.

### 4. "Neden" kutusu: `inputAttributes.class` uygulanmıyor (ölçüldü)

`_GlobalConfirmation.cshtml:423-426` kutuya `class` verir. SweetAlert 11.14.5 `renderInput` her yuvada önce `setAttributes(...)`
(sınıf dahil), sonra `inputContainer.className = swalClasses[inputClass]` yazar (`vendor/libs/sweetalert2/sweetalert2.js`, paketlenmiş
tek satırlık dosya; satır atfı verilemez). Gerçek parça ve gerçek SweetAlert ile jsdom'da açılan pencerede kutunun sınıfı yalnız
`swal2-textarea`'dır; etiket `swal2-input-label form-label d-block w-100 text-start` taşır ve kutudan hemen önce gelir; kullanılmayan
yuvalar ve boş gövde `style="display: none;"` taşır. Kutunun üst payı `:6431`'deki `margin-block: 0`'dır; etiket -> kutu bugün `:6451`'deki
4 px'tir. Aynı dosyanın yorumu da bunu söyler (`:6421-6431`: "MEASURED BEFORE … `.swal2-input` margin `15px 0px 3px`"). `Platform/AuditLog/index.js:675-700`
kendi sınıflarını bu yüzden `didOpen`'da ekliyor.

### 5. BL-698 — tek seçimli Select2'de uzun metin (bu pakette değişiklik yok; O-1 kapandı)

`backbone-custom.css:7600`
`.select2-container--default .select2-selection--single .select2-selection__rendered { display: flex; }` sınıfsızdır, bütün tek
seçimli Select2 kutularına uygulanır (a854847db, 2026-08-12); esnek kutu üreticinin üç noktayla kesmesini (`vendor/libs/select2/select2.css:18-25`)
etkisiz bırakır ve metin 35 px'lik sağ dolguya (`select2.css:578-580`) taşar. Düzeltme MOD-0286-FU04 DL-2f'te yazılı (AC-23, SB-F1, X-7).
Bu paket yalnız AC-18 ile o düzeltmenin main'de olduğunu okur. Not: "`display: flex`'i `.diten-opt`'a taşı" seçeneği zaten var olan
durumdur — `.diten-opt` `display: flex` taşır (`backbone-custom.css:7523-7529`).

### 6. DL-2 — simgeli alanda Select2, doğrulama durumu (O-6'dan bağımsız)

| Yer | Bugün | Sonra |
|---|---|---|
| `core.css:9662-9669` tekli, doğrulama durumu (12 seçici; örn. `form .form-select.is-invalid ~ .select2-container.select2-container--default .select2-selection--single .select2-selection__rendered` (0,6,1); `--focus` / `--open` biçimleri (0,7,1)) | `padding-inline-start: calc(0.9375rem - var(--bs-select-border-width))` (`:9668`), `.diten-field` payını (`backbone-custom.css:3954-3957` (0,5,0), `:3982-3985` (0,6,0)) ezer | değişmez |
| `core.css:9670-9676` çoklu (12 seçici) | `padding-inline-start: calc(var(--bs-select-multiple-padding-x) - var(--bs-select-border-width))` (`:9675`) | değişmez |
| yeni, `backbone-custom.css` `:4023`'ten hemen sonra | yok | üreticinin her seçicisinin `.diten-field` karşılığı (ör. `form .diten-field .form-select.is-invalid ~ .select2-container.select2-container--default .select2-selection--single .select2-selection__rendered` (0,7,1); `--focus` / `--open` (0,8,1)), tekli ve çoklu: `padding-inline-start: calc(0.9375rem + 1rem + 0.5rem - var(--bs-select-border-width))` — `:3982-3985` odak kuralının değeri ve üreticinin kenarlık payı (`:4009-4023` deseni) |
| yeni, sağdan sola | yok | aynı seçicilerin `.select2-container[dir="rtl"]` biçimi, fiziksel `padding-right` ile aynı değer (`:3959-3973` gerekçesi: Select2 kabı kendi `dir`'ini taşır) |

**Sağdan sola da eziliyor mu (ölçüldü, özgüllük okuması; tarayıcıda ölçülmedi).** Evet. `:3965-3966` (0,6,0) üreticinin (0,6,1)
kuralına, `:3970-3973` odak / açık (0,7,0) üreticinin odak / açık (0,7,1) kuralına yenilir; üreticinin mantıksal
`padding-inline-start`'ı sağdan sola kapta sağ dolguya düşer ve fiziksel `padding-right` ile aynı özelliği yarışır. Bu yüzden DL-2'nin
sağdan sola karşılığı vardır; AC-24 `ar` ile ölçer.

**Neden kenarlık payı.** Doğrulama durumunda üretici kenarlığı 2 px yapar (`core.css:9655-9661` `border-width: 2px`) ve payından
`--bs-select-border-width`'i düşer; metin doğrulamadan önceki yerinde kalır. `.form-control` karşılığı aynı nedenle `-2px` taşır
(açıklama `backbone-custom.css:4016-4017`, bildirim `:4022`). Hedef: doğrulamadan önce ve sonra metin başı aynı x (±1 px, AC-24).

**Yer.** Yeni kurallar `:3954`'ten sonra gelir: `frontend/Diten.Web/tests/diten-field-icons.test.js:445` dosyada ilk eşleşen
`.diten-field … select2-selection__rendered` kuralını okur; o kural `:3954` kalmalıdır (AC-22).

### 7. Etkilenen testler (ölçüm; koşulmadı)

| Test | Neden | Ne yapılır |
|---|---|---|
| `frontend/Diten.Web/tests/dialog-confirm-sizes-ct.test.js:4-8`, `:31-35` | yorum "the buttons 22px below the body"; `:6395`'i `1.375rem` diye okur (`:34`) | **[O-6: 24]** yorum O-6 kararını anar: başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı) (yorumun düğme cümlesi de 24'ü ve 22 px'in yerini aldığını yazar, O-6b); değer `var(--diten-dialog-gap)` ve değişken HEDEF; test adı HEDEF'i anar; öteki iki iddia aynı |
| `frontend/Diten.Web/tests/wcn-dialog-one-language.test.js:114-115` | açıklama sınıf metnini sabitler | değişmez, yeşil |
| `frontend/Diten.Web/tests/global-confirm-input-type.test.js:233` | `actions` içinde `justify-content-between` | değişmez, yeşil |
| `frontend/Diten.Web/tests/wcn-dialog-rhythm.test.js:50-71` | kutu `margin-block: 0`, etiket `margin-block: 0.875rem 0.25rem` | değişmez, yeşil (o iki kural değişmez) |
| `frontend/Diten.Web/tests/global-confirm-styles.test.js` | başlık sıfırlamaları, `:6468` | değişmez, yeşil |
| `frontend/Diten.Web/tests/diten-shortcuts.test.js:301-305` | kısayol penceresinin paketi kullandığını okur | `:260` değişikliğinden sonra yeniden okunur (O-7 evet); `mt-3`'ü sabitleyen iddia bulunmadı (`git grep "justify-content-end mt-3" -- frontend/Diten.Web/tests` 0) |
| `frontend/Diten.Web/tests/diten-field-icons.test.js:438-475` | `.diten-field` Select2 payı, odak / açık, sağdan sola | değişmez, yeşil (DL-2 kuralları sonra gelir) |
| parçayı yükleyen öteki testler | boşluk iddiası yok (`mt-3`, `border-light-subtle`, `1.375rem` arandı) | değişmez |

## Entity Fields

Yok. Paket entity, alan ya da veri tutmaz.

## Repo Scope

**DL-1 (yazılacak):**

- Değişir: `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` yalnız `:425`, **[O-6: 24]** `:91` ve bu satırları
  anlatan yorum cümleleri.
- Değişir: `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` yalnız "THE SHARED CONFIRM" bloğu (`:6271-6584`): `:6385-6390`
  yorumu ve **[O-6: 24]** `:6357-6360`, `:6364-6368`, `:6395`, değişken ve aynı bloğa eklenen yeni kurallar.
- Değişir (O-7 evet): `frontend/Diten.Web/wwwroot/assets/js/shared/diten-shortcuts.js` yalnız `:260`.
- Değişir: `frontend/Diten.Web/tests/dialog-confirm-sizes-ct.test.js` yalnız `:4-8` ve `:31-35`.
- Yeni test: `frontend/Diten.Web/tests/confirm-dialog-spacing.test.js` (AC-1…AC-11, AC-26).

**DL-2 (yazılacak, DL-1'den ve O-6'dan bağımsız):**

- Değişir: `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` yalnız `:4023`'ten hemen sonra eklenen doğrulama durumu kuralları.
- Yeni test: `frontend/Diten.Web/tests/diten-field-select2-validated.test.js` (AC-20…AC-23).

Bir dilimin PR'ı yalnız o dilimin satırlarını değiştirir (AC-17, AC-25, AC-38).

## Protected Paths

`.antigravity/**`, `execution/registries/**` (kod işinde), `execution/approvals/**`, `.github/**`, `services/**`, `gateway/**`,
`frontend/Diten.Web/Controllers/**`, `frontend/Diten.Web/Models/**`, `frontend/Diten.Web/Views/**` (`_GlobalConfirmation.cshtml` dışında;
`_Layout.cshtml` donuk, iki kabuk layout'u değişmez), `frontend/Diten.Web/Resources/**` ve her `*.resx`,
`frontend/Diten.Web/wwwroot/assets/vendor/**` (SweetAlert, Select2, `core.css`), `frontend/Diten.Web/wwwroot/assets/js/**` (bütün
modül pencereleri, `shared/diten-dialog.js`, `shared/premium-modal.js`; `shared/diten-shortcuts.js` `:260` dışında; O-7),
`_GlobalNotification.cshtml` (BL-699), `backbone-custom.css`'te iki dilimin yerleri dışındaki her satır (özellikle `:7599-7600`, FU04
DL-2f; `:3954-3985` var olan `.diten-field` kuralları; `:1110-1114`, `:2190-2224`, BL-699), ana paket ve kardeş FU paketleri.
Başka modülün dosyası XMC-001 izni olmadan değişmez.

## Dependencies

- **Sıra:** kod MOD-0286-FU04'ten sonra başlar (sahip, sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28); "FU04'ün DL-2'si birleştikten
  sonra" daraltması CT okumasıdır. Aynı kod sohbetinde. FU04 DL-2
  `backbone-custom.css`'te `:482` ve `:7600`'e yazar; bu paket aynı dosyada başka bloklara yazar. Başlarken main alınır ve bütün satır
  atıfları yeniden ölçülür. DL-1 ve DL-2 ayrı PR'dır; sıraları serbest, aynı dosyaya yazdıkları için arkadaki main'i alır. O-6 ve O-6b kapandı (24);
  DL-2 DL-1'i beklemeden tek başına ilerleyebilir. CT okuması: DL-3 de aynı dosyaya (`_GlobalConfirmation.cshtml`)
  yazdığı için 2026-12-28 dosya izninin (karar kaydı) 'FU04'ten sonra' koşulu DL-3'e de uygulanır (sahip kararı değildir): kod MOD-0286-FU04 DL-2 birleştikten sonra başlar. DL-1 ve DL-2 ile arasında sıra yoktur; DL-1 ile
  aynı dosyaya yazdığı için PR'dan önce main alınır.
- **MOD-0286-FU03 adayı (onay penceresi odağı, CT O-11):** paket yazılırsa büyük olasılıkla `_GlobalConfirmation.cshtml`'e yazar. Aynı
  anda tek yazar; arkadaki öndekinin birleşmesinden sonra main'i alır ve çakışmayı kendi çözer.
- **MOD-0286-FU05, FU02:** bu dosyalara yazmaz.
- **Paralel değişiklik yok (ölçüldü):** `git log --all --since=2026-12-10 -S swal2 -- backbone-custom.css` main dışında commit
  döndürmedi; `_GlobalConfirmation.cshtml`'in son değişikliği `cc2500c2e` (2026-10-19, main'de).
- **Onay ön koşulları:** O-6, O-6b, O-7 ve O-8 sahip kararları ile O-7 ve O-8/DL-3 dosya izinleri alındı (2026-12-29, karar kaydı); bağımsız inceleme UYGUN; onay satırı. Paket üç dilimdir; `whole_pack`
  gerekmez (`module-pack-standard.md:283`). Onay ilk onay olduğu için HIGH'tır.
- **Tahmin (yazar):** DL-1 3–4,5 saat (CSS ve iki satır 0,5; yeni test, basamaklama guard'ı ve 14 sabotaj 1,5–2; tarayıcı ölçümü 1–2);
  O-6 "olanı değiştirmeyelim" ise DL-1 yaklaşık 1 saat olurdu (seçilmedi). DL-2 1–1,5 saat (kurallar 0,25; test ve 4 sabotaj 0,5; tarayıcı 0,5).
  Toplam 4–6 saat. DL-3 ayrıca 6–8 saat (DL-3 bölümü, "Saat tahmini"); üç dilim 10–14 saat.
- **Hedef:** kod 2027-01-06…09 (FU04 DL-2 hedefi 2027-01-05'ten sonra). 10 Ocak'a sığmazsa düşürme sırası "Teslim dilimleri"
  tablosunun altındadır (CT kararı).

## Runtime Constraints

Yalnız `frontend/Diten.Web` (Web, port 5001) statik dosyaları: bir Razor parçası, bir stil dosyası, bir ortak betik (O-7).
Servis, Gateway, veri, kiracı, izin değişmez. Stil dosyası `asp-append-version="true"` ile yüklenir (`_LayoutTenantShell.cshtml:87`,
`_LayoutPlatformAdmin.cshtml:104`). Yeni kurallar `:has()` kullanmaz; `:is()`, `:not()` ve özel değişken ürünü kullanan tarayıcılarda
desteklidir.

## Layout & Shell Contract

`shell: none`: paket bir sayfanın Razor görünümünü yazmaz, `Layout` satırı eklemez ya da silmez. Değişen dosyalar iki layout'ta
yüklenir: `Layout = "_LayoutTenantShell"` (kiracı; stil `:87`, parça `:671`) ve `Layout = "_LayoutPlatformAdmin"` (platform yönetimi;
stil `:104`, parça `:430`). Bu iki layout ile çizilen her sayfanın onay penceresi (DL-1) ve simgeli Select2 alanı (DL-2) etkilenir.
`_Layout` (donuk) ve `Layout = null` sayfalar (`Account`) ne parçayı ne stil dosyasını yükler. AC-14 iki layout'un değişmediğini ölçer.

## Backend File Convention

Yok: servis kodu değişmez.

## Frontend File Contract

- Yeni dosyalar yalnız üç test (Repo Scope; DL-3'ünki DL-3 bölümünde). Golden Compact ve Golden Slim dosya setleri değişmez; iki Golden silme onayını
  `showConfirm` ile açar (`GoldenReferenceCompact/index.js:60`, `:83`; `GoldenReferenceSlim/index.js:135`, `:158`) ve DL-1'i ortak
  dosyadan alır; AC-13'te Golden Compact silme penceresi ölçülür.
- `data_mode` yok (paket liste ekranı sahibi değil).
- Liste ekranı dokunma protokolü (BL-440): paket `Index.cshtml` / `_DataTable.cshtml` / `_Filter.cshtml` / `index.js` dosyalarına
  dokunmaz; `verify_datatable_page.py` koşusu gerekmez.
- Satır içi stil yok (FG-003): bütün değerler `backbone-custom.css`'te.
- Lookup: yok. Paket veri okumaz. Select2 alanları yalnız boşluk ve stil olarak etkilenir. PSS lookup tüketilmez, yeni lookup anahtarı da yok (Validation Rules :622).

## Localization

Yeni görünen metin yok; var olan metin değişmez. Parçadaki yerelleştirilmiş anahtarlar (`:209-215`) ve hiçbir `.resx` dosyası değişmez;
2 / 7 dil gereği doğmaz (AC-15). Boşluklar mantıksal özelliklerle yazılır; DL-2'nin sağdan sola karşılığı fizikseldir (Owned Objects 6).

## Validation Rules

Kullanıcı alanı yok. Değer kuralları **[O-6: 24]**: başlık payı 0; görünür ilk satırın üst payı ve düğmelerin üst payı
`var(--diten-dialog-gap)` (HEDEF); gövde kenarlarında 0; etiket -> kutu 0.25rem (değişmez); etiketsiz kutunun gövdeye uzaklığı 0.875rem.
Ölçüden bağımsız: hedef değer kodda yalnız değişkenin tanımında yazılır; parçada boşluk sınıfı kalmaz. DL-2: simgeli Select2 metin payı
doğrulama durumunda doğrulamadan önceki payla aynı x.

## Failure Path to Verify

- **Eksik içerik [O-6: 24]:** V3'te başlık -> düğme HEDEF kalır (başlık payı 0, düğme HEDEF); V5 ve V9'da ilk satır
  başlıktan HEDEF aşağıda (AC-5, AC-10).
- **Yinelenen boşluk [O-6: 24]:** gövdenin son doğrudan çocuğunun alt payı düğme payına eklenmez (AC-4); iç içe sarılmış
  gövdede iç pay eklenir (V8, dürüst değer); `mt-3` geri gelirse `:6395` ezilir (SB-1).
- **Hedefin iki yerde yazılması:** bir kural değişken yerine sabit değer yazarsa karar değişince o kural eski değerde kalır (AC-26, SB-18).
- **Özgüllük kaybı:** önek düşerse yeni kurallar `:6449` / `:6431`'e yenilir (SB-10); AC-10 kazananı hesaplar.
- **Gizli başlık:** paket penceresinde başlık gizlenirse gövde üstte HEDEF + 24 alır; bugün böyle bir çağıran yok (Owned Objects 2 notu).
- **Doğrulama şeridi:** kutulu pencerede onaylanınca görünen `.swal2-validation-message` kutu ile düğme arasına girer; kuralı
  (`:6564-6572`) değişmez; AC-13'te bir kez görüntülenir.
- **Uzun başlık / dar ekran:** 360 px'te başlık iki satıra iner; paylar değişmez (AC-13).
- **Kendi sınıfını veren çağıran:** `Platform/AuditLog/index.js:675-700` etiketine `mt-3`, kutusuna `.audit-redaction-swal .swal2-textarea { margin: 0 !important }`
  (`backbone-custom.css:2641-2650`) verir; etiket payı kendi 12'si kalır, başlık -> açıklama ve kutu -> düğme 12 -> HEDEF olur (F-7).
- **DL-2 odak / açık durum:** Select2 açılınca üretici `--focus` / `--open` biçimini (0,7,1) uygular. DL-2'nin temel kuralı da (0,7,1)
  ve sonra yüklenir, yani bugünkü dosya sırasında açık hâlde de kazanır. Odak karşılıkları (0,8,1) sonucu dosya sırasına bağlı olmaktan
  çıkarır; silinirlerse sonuç değişmez, kaynak iddiası (k) kırmızı olur (SB-16).
- **Sıradan Select2:** `.diten-field` dışındaki doğrulanmış Select2 üreticinin payını korur; DL-2 seçicileri `.diten-field`'ı
  kaybederse bütün Select2'lere taşar ((l) karşı-örneği, SB-15).
- **Yetkisiz:** yeni endpoint ya da izin yok; sayfaların `[HasPermission]` denetimi değişmez; yetkisiz uyarısı (`diten-unauthorized.js:37`)
  yalnız düğme payını alır.
- **Eşzamanlılık:** `backbone-custom.css`'e FU04 DL-2 ve iki dilim yazar; sırayla, arkadaki yeniden ölçer.
- **Sürüm değişimi:** SweetAlert yükseltilir ve `inputAttributes.class` uygulanırsa ya da gizli yuva işareti değişirse AC-9 kırmızı olur.

## Authorization Convention

Yeni izin, policy ya da endpoint yok. Sayfaların var olan `[HasPermission]` denetimi ve aktör türü değişmez. Kiracı verisi okunmaz ya
da yazılmaz; kiracı yalıtımı ve soft delete uygulanmaz.

## Audited Events

Bu paketin yazma komutu yok; tabloda komut satırı yok ve istisna sınıfı talep edilmez (AUD-001). Değişiklik yalnız istemci görünümüdür.

## Gateway / API Routing Decision

Karar: Gateway değişikliği gereksiz; endpoint yok, integration-agent işi yok.

## Acceptance Criteria

**Dilim eşlemesi.** DL-1: AC-1…AC-18, AC-26 (O-6 (c) seçilseydi ayrıca AC-27, AC-28; seçilmedi). DL-2: AC-19…AC-25. DL-3: AC-29…AC-43. Her dilimde: AC-12 (regresyon). DL-1 ve DL-2'de: AC-15 (yerelleştirme; DL-3'ün yerelleştirmesi AC-36).
**[O-6: 24]** işaretli AC'ler O-6 kararıyla (HEDEF_PX = 24, sahip 2026-12-29) yazılır; düğme aralığına ait kısımları O-6b ile
(sahip 2026-12-29) kesinleşti. O-6 (c) "olanı değiştirmeyelim" seçilmedi; O-6 senaryosu paragrafındaki dar AC kümesi (AC-27, AC-28) uygulanmaz.

- [ ] AC-1 (zorunlu) — **[O-6: 24]** DL-1 düğme sınıfı: `_GlobalConfirmation.cshtml` `DitenDialogAppearance` içindeki `actions` değeri hiçbir `m[tbsexy]?-[0-9]` boşluk sınıfı taşımaz ve `justify-content-between` taşır. `shared/diten-shortcuts.js:260` değeri de boşluk sınıfı taşımaz (O-7 evet, 2026-12-29).
- [ ] AC-2 (zorunlu) — **[O-6: 24]** DL-1 başlık, gövde, düğme: `.swal2-container .swal2-modal.swal2-popup .swal2-title.dt-dialog-title` kuralının dört kenar payı 0; `.swal2-container .swal2-modal.swal2-popup .swal2-html-container.dt-dialog-body` kuralı `padding: 0` ve üst payı `var(--diten-dialog-gap)`, öteki kenarları 0; `.swal2-container .swal2-modal.swal2-popup .swal2-actions` `margin-block-start: var(--diten-dialog-gap)`. `dialog-confirm-sizes-ct.test.js:31-35` bunu okur, test adı HEDEF'i anar; `:4-8` yorumu O-6 kararını anar: başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı) (yorumun düğme cümlesi de 24'ü ve 22 px'in yerini aldığını yazar, O-6b); dosyanın öteki iki iddiası aynı.
- [ ] AC-3 (zorunlu) — DL-1 açıklamanın sınıfı değişmez: `window.DitenDialogAppearance.description = 'mb-2 text-muted-500 small'` tabanla aynı; `wcn-dialog-one-language.test.js` değişmeden yeşil.
- [ ] AC-4 (zorunlu) — **[O-6: 24]** DL-1 gövde kenarları: `.dt-dialog-body`'nin ilk doğrudan çocuğunun üst payını ve son doğrudan çocuğunun alt payını 0 yapan kurallar önekli, `!important`, gerekçe yorumuyla.
- [ ] AC-5 (zorunlu) — **[O-6: 24]** DL-1 gövde gizliyken: ilk etiket ve etiketsiz kutu `var(--diten-dialog-gap)` üst pay alır; seçici önekli ve gövdenin satır içi `display: none` işaretine bağlı.
- [ ] AC-6 (zorunlu) — **[O-6: 24]** DL-1 etiketsiz kutu: gövde görünürken kendinden hemen önce etiket olmayan `.swal2-input` / `.swal2-select` / `.swal2-textarea` `0.875rem` üst pay alır; etiketli kutunun payı `:6431`'deki `margin-block: 0` kalır (`wcn-dialog-rhythm.test.js` değişmeden yeşil).
- [ ] AC-7 (zorunlu) — **[O-6: 24]** DL-1 içeriksiz pencere (V3): başlık -> düğme HEDEF'tir ve bunu sağlayan kural `:has()` kullanmaz (AC-10 hesaplar).
- [ ] AC-8 (zorunlu) — DL-1 Neden kutusu: `_GlobalConfirmation.cshtml:425`'teki `class` değeri `mt-3` taşımaz; kalan sınıflar tabanla aynı.
- [ ] AC-9 (zorunlu) — DL-1 gerçek SweetAlert yapısı: `confirm-dialog-spacing.test.js` üretim parçasının betiğini (yalnız Razor yerelleştirme çağrıları değiştirilerek, `esign-confirm-text.test.js:22-37` deseni) ve üretici `sweetalert2.js`'i yükler; V1, V3, V4, V5, V6 için (a) kullanılmayan yuvalar ve boş gövde `style` içinde `display: none` taşır; (b) etiket kutudan hemen önce gelir; (c) **[O-6: 24]** `.swal2-actions` sınıfında `mt-` yok; (d) Neden kutusunun sınıfı tam olarak `swal2-textarea`. (b) ve (d) üretici davranışıdır: üretim dosyasında sabotajı yoktur, sürüm tuzağıdır. Kopya parça, kopya SweetAlert ya da elle kurulmuş DOM kabul edilmez.
- [ ] AC-10 (zorunlu) — DL-1 sonucu ölçen guard (basamaklama hesabı; yöntem O-6'dan bağımsız, beklenen değerler **[O-6: 24]**): aynı testte, AC-9'daki her türün gerçek DOM'unda başlık, gövde, gövdenin ilk ve son doğrudan çocuğu, ilk etiket, kutu ve düğme satırı için test `backbone-custom.css`, `sweetalert2.css` ve `core.css`'teki kuralları ayrıştırır, öğeyle eşleşenleri (`element.matches`) toplar, `margin`, `margin-block`, `margin-block-start` / `-end`, `margin-top` / `-bottom` bildirimlerini yatay yazım kipinde açar, `var(--diten-dialog-gap)`'i değişkenin tek tanımından çözer ve kazananı (`!important` > özgüllük > dosya ve satır sırası; yükleme sırası `_LayoutTenantShell.cshtml:73-87`) hesaplar; kazanan değer Owned Objects 2'deki "sonra" değerine eşittir (V1 gövde üstü HEDEF, gövdenin son doğrudan çocuğunun alt payı 0 ve düğme HEDEF; görünür gövdeli her türde ilk doğrudan çocuğun üst payı 0; V3 başlık alt 0 ve düğme HEDEF; V4 etiket üstü 0.875rem, kutu üstü 0; V5 etiket üstü HEDEF; V6 kutu üstü 0.875rem). jsdom'un ayrıştıramadığı bir seçici öğenin sınıflarından birini içeriyorsa test kırmızı olur (sessizce atlanmaz).
- [ ] AC-11 (zorunlu) — DL-1 sabotaj: SB-1…SB-13 ve SB-18 (Test Expectations) her biri üretim dosyasına tek değişiklik olarak uygulanır, adı geçen durum kırmızı olur, geri alınınca yeşil; komut ve sonuç kabul kaydına yazılır.
- [ ] AC-12 (zorunlu) — Her dilimde regresyon: `frontend/Diten.Web` klasöründe `npx vitest run` ve `dotnet test frontend/Diten.Web.Tests` dilimin taban commit'inde ve işin commit'inde aynı makinede koşar; işte kırmızı olan her test tabanda da kırmızıdır; iki koşu kaydı bağlanır.
- [ ] AC-13 (zorunlu) — **[O-6: 24]** DL-1 tarayıcı (E3), taban ve iş yan yana, `getBoundingClientRect` ile kutu kenarı ölçüleri (yuvarlama ±1 px): başlık -> ilk satır, son satır -> düğme, etiket -> kutu, etiketsiz kutu -> gövde; Owned Objects 2'deki "sonra" değerleri (V8'de açıklama -> etiket 22). O-3 gereği her pencerede yazıdan yazıya iki ölçü de kayda geçer (hedef yok). **Matris:** V1, V4, V5 kiracı kabuğunda 1440 px ve 360 px × `tr` ve `ar` × açık ve koyu (24 ölçüm); V2, V3, V3b, V6, V7a, V7b, V8 (Lots durum), V9 (Toplantı organizatör devri), K (kısayol listesi), A (denetim gizleme) ve bir Quarantine Neden penceresi 1440 px `tr` açık temada bir kez ve 360 px'te bir kez; platform kabuğunda V6 (`Platform/Tenants` modül kapatma) ve R (`Platform/Administrators` kurulum bağlantısı) 1440 px `en` ve `tr` açık temada. `Account/Login` MFA penceresi ve bir `DitenModal` penceresinin değişmediği görülür. Okunan değerler ve görüntü adları kabul kaydına yazılır.
- [ ] AC-14 (zorunlu) — DL-1 kapsam: `git diff --name-only <taban> <iş>` yalnız DL-1 Repo Scope dosyalarını verir; `backbone-custom.css` farkı yalnız `:6271-6584` bloğunda (yeniden ölçülmüş karşılığında); `_LayoutTenantShell.cshtml`, `_LayoutPlatformAdmin.cshtml`, `_Layout.cshtml` tabanla aynı.
- [ ] AC-15 (zorunlu) — DL-1 ve DL-2'de yerelleştirme: `git diff --name-only <taban> <iş> -- '*.resx'` boş; parçadaki `SharedLocalizer` satırları (`:209-215`) tabanla aynı.
- [ ] AC-16 (zorunlu) — **[O-6: 24]** DL-1 sahibin göz kontrolü: birleştirmeden önce sahip, iş commit'inde en az bir V1/V2, bir V3 ve bir V4 penceresini görür; sözü kaynağıyla kabul kaydına yazılır. Sahip "olmadı" derse iş birleşmez.
- [ ] AC-17 (zorunlu) — DL-1 PR'ı yalnız DL-1 Repo Scope dosyalarını değiştirir; CI yeşil.
- [ ] AC-18 (zorunlu) — BL-698 (O-1 kapandı): iş başlarken main'de `:7600`'ün FU04 DL-2f ile daraltılmış olduğu okunur (`git grep -n "selection__rendered" -- frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css`); bu iş o satırlara yazmaz. Daraltma main'de yoksa iş durur ve CT'ye sorulur.
- [ ] AC-19 (zorunlu) — DL-2 kapsam: `git diff --name-only <taban> <iş>` yalnız `backbone-custom.css` ve `diten-field-select2-validated.test.js`'i verir; `core.css` ve `backbone-custom.css:3954-3985` tabanla aynı; yeni kurallar `:4023`'ten sonradır.
- [ ] AC-20 (zorunlu) — DL-2 kurallar: `core.css:9662-9669`'daki 12 tekli ve `:9670-9676`'daki 12 çoklu seçicinin her biri için `backbone-custom.css`'te `.diten-field` taşıyan bir karşılık vardır; karşılığın özgüllüğü üreticininkinden kesin büyüktür ve değeri `calc(0.9375rem + 1rem + 0.5rem - var(--bs-select-border-width))`; aynı 24 seçicinin `.select2-container[dir="rtl"]` karşılığı fiziksel `padding-right` ile aynı değeri verir ve özgüllüğü üreticininkinden büyüktür. Test bunu iki dosyanın seçicilerini ayrıştırıp özgüllük hesaplayarak okur.
- [ ] AC-21 (zorunlu) — DL-2 gerçek Select2 guard'ı: `diten-field-select2-validated.test.js` üretici jQuery (`vendor/libs/jquery/jquery.js`) ve Select2 4.0.13'ü yükler, `<form><div class="diten-field"><select class="form-select">` (tekli) ve `multiple` (çoklu) üzerinde Select2'yi kurar; `.is-invalid`, `.is-valid` ve formda `was-validated` + boş `required` seçimde, kapalı ve açık (`select2('open')`) hâlde, AC-10'daki basamaklama hesabıyla `.select2-selection__rendered`'ın `padding-inline-start` (sağdan sola kapta `padding-right`) kazananının DL-2 değeri olduğunu iddia eder. **Karşı-örnek:** aynı formda `.diten-field` taşımayan bir `<div><select class="form-select">` aynı doğrulama durumlarında üreticinin değerini (`core.css:9668` tekli, `:9675` çoklu) korur. jsdom 26.1.0 `:invalid` / `:valid`'i değerlendirir (ölçüldü, Implementation Notes 7 (e)); sürüm tuzağı: jsdom yükseltilir ve bu destek düşerse doğrulama durumlarında hiçbir kural eşleşmez, test bunu "eşleşen kural yok" diye kırmızı gösterir.
- [ ] AC-22 (zorunlu) — DL-2 komşu test: `diten-field-icons.test.js` değişmeden yeşil (`:445` ilk eşleşme hâlâ `:3954`).
- [ ] AC-23 (zorunlu) — DL-2 sabotaj: SB-14…SB-17 her biri tek değişiklik olarak üretim dosyasına uygulanır, adı geçen durum kırmızı olur, geri alınınca yeşil; kayda geçer.
- [ ] AC-24 (zorunlu) — DL-2 tarayıcı (E3): simgeli tekli ve çoklu Select2 taşıyan bir form (ör. görev oluşturma, `Views/Tasks/Create.cshtml`; doğrulama durumu orada görünmüyorsa uygulayıcı başka bir sayfa önerir ve CT'ye sorar), boş gönderimle doğrulama durumu; 1440 px ve 360 px, `tr` ve `ar`, açık temada, `ar`'da koyu temada bir kez: metin başının x'i doğrulamadan önce ve sonra aynı (±1 px), simge metne değmez; açık (Select2 açılmış) hâlde de aynı. Taban ve iş yan yana; taban görüntüsü kusuru "önce" olarak kaydeder.
- [ ] AC-25 (zorunlu) — DL-2 PR'ı yalnız DL-2 Repo Scope dosyalarını değiştirir; CI yeşil. Sahibin göz kontrolü isteğe bağlı.
- [ ] AC-26 (zorunlu) — DL-1 hedef tek yerde (yöntem O-6'dan bağımsız, değer **[O-6: 24]**): `backbone-custom.css`'te `--diten-dialog-gap` tam bir kez tanımlıdır ve değeri `confirm-dialog-spacing.test.js`'teki tek `HEDEF_PX` sabitine eşittir (px / 16 rem); onay penceresi bloğunda gövde üstü, düğme üstü ve gövde gizliyken ilk satır kuralları değeri yalnız `var(--diten-dialog-gap)` ile alır; test yasak sabiti `HEDEF_PX / 16` rem ve `HEDEF_PX` px olarak `HEDEF_PX`'ten türetir; blokta bu iki sabit bir pay bildiriminde geçmez (bugün tek örnek `:6395`, ölçüldü) (`.swal2-popup` iç payı parçada `:63`'tedir, kapsam dışı).
- [ ] AC-27 (zorunlu, yalnız O-6 (c) seçilirse; AC-11'in yerine geçer; O-6 (c) seçilmedi, 2026-12-29: uygulanmaz) — DL-1 dar sabotaj: SB-9 ve SB-12 üretim dosyasına tek değişiklik olarak uygulanır, adı geçen durum kırmızı olur, geri alınınca yeşil; kayda geçer.
- [ ] AC-28 (zorunlu, yalnız O-6 (c) seçilirse; AC-13'ün yerine geçer; O-6 (c) seçilmedi, 2026-12-29: uygulanmaz) — DL-1 dar tarayıcı (E3): taban ve iş commit'inde V1, V3 ve V4 penceresi 1440 px `tr` açık temada bir kez açılır; AC-13'teki kutu kenarı ölçüleri iki commit'te aynıdır (±1 px). Okunan değerler ve görüntü adları kabul kaydına yazılır.
- [ ] AC-29 (zorunlu, DL-3) — Başarı: `showConfirm(…, callback, { keepOpenUntilDone: true, … })` ile `callback` bir Promise döndürür; pencere Promise sonuçlanana kadar DOM'da kalır ve ancak başarıyla sonuçlanınca kalkar; `false` dışındaki her sonuç, `undefined` dahil, başarıdır; `callback` tam bir kez, bugünkü bağımsız değişkenle (kutulu pencerede kutunun değeri, kutusuzda `true`) çağrılır; `.then` yolunda ikinci kez çağrılmaz; `onCancel` çağrılmaz. Test (o).
- [ ] AC-30 (zorunlu, DL-3) — İşlem sürerken: onay düğmesinde yükleme göstergesi (`Swal.isLoading()` doğru), bütün düğmeler kilitli; Esc ve pencere dışı tıklama pencereyi kapatmaz: pencere DOM'da kalır ve kutu değeri aynı kalır. Test (o), (s).
- [ ] AC-31 (zorunlu, DL-3) — Hata: Promise reddedilir ya da `false` ile sonuçlanırsa pencere DOM'da kalır; kutuya yazılan metin aynen durur; doğrulama şeridinde `keepOpenErrorMessage`'ın verdiği metin (metin ya da işlevin döndürdüğü metin) **metin olarak** (`text()`) görünür — metnin içeriği çağıranın sorumluluğudur, parça yalnız onu metin olarak yazar; çağıran vermediyse, boş verdiyse ya da işlev fırlattıysa ayrı sabitteki `ErrorOccurred`; hatanın kendi `message` değeri hiçbir zaman gösterilmez; düğmeler yeniden açılır; Esc, Vazgeç ve dışarı tıklama yeniden çalışır ve `onCancel` bir kez çağrılır. Test (p), (s), (u).
- [ ] AC-32 (zorunlu, DL-3) — İkinci basış: hatadan ya da zaman aşımından sonra onaya yeniden basılınca `callback` ikinci kez çağrılır; bu kez başarıyla sonuçlanırsa pencere kalkar. İkinci basışın tekrar güvenliği (`expectedVersion` ya da idempotency) çağıranın işidir ve seçeneği kullanan paketlerin ön koşuludur; bu dilim yalnız bunu belgeler. Test (q).
- [ ] AC-33 (zorunlu, DL-3) — Çift tıklama: işlem sürerken onaya iki kez basılırsa `callback` bir kez çağrılır. Test (r).
- [ ] AC-34 (zorunlu, DL-3) — Eski çağrı değişmez: seçeneği vermeyen çağrıda SweetAlert'e giden yapılandırma tabanla aynı anahtar ve değerleri taşır (kutusuz pencerede `preConfirm`, `showLoaderOnConfirm`, `allowEscapeKey`, `allowOutsideClick` anahtarı yok; kutulu pencerede `preConfirm` bugünkü doğrulamayı yapar ve değeri döndürür); `callback` bugünkü gibi pencere kapandıktan sonra çağrılır; SweetAlert yokken tarayıcının kendi `confirm` yolu seçenekten bağımsız olarak bugünkü gibidir; parçayı yükleyen var olan testler (`git grep -l "_GlobalConfirmation" -- frontend/Diten.Web/tests`, bugün 18 dosya) değişmeden yeşil; `git grep -n "keepOpenUntilDone" -- frontend/Diten.Web/wwwroot/assets/js` 0 satır (bu dilimde hiçbir çağıran seçeneği kullanmaz). Test (t).
- [ ] AC-35 (zorunlu, DL-3) — Sabotaj: SB-19…SB-31, SB-23b ve SB-33 (DL-3 bölümü; SB-32 düşürüldü, "Yeşil kalanlar") her biri üretim dosyasına tek değişiklik olarak uygulanır, adı geçen durum kırmızı olur, geri alınınca yeşil; kayda geçer.
- [ ] AC-36 (zorunlu, DL-3) — Yerelleştirme: `git diff --name-only <taban> <iş> -- '*.resx'` boş; `ErrorOccurred` parçada ayrı bir sabitte okunur, `:209-215` başlık haritasına eklenmez (`showConfirm('ErrorOccurred')` başlığı tabanla aynı kalır); anahtarın 7 `SharedResource.*.resx` dosyasında var olduğu kayda yazılır (2026-12-28'de ölçüldü: en, tr, fr, es, zh, ar, ru).
- [ ] AC-37 (zorunlu, DL-3) — Tarayıcı (E3): kiracı kabuğunda bir sayfada (`tr` ve `ar`, 1440 px ve 360 px) ve platform kabuğunda bir sayfada (`en`, `tr`, 1440 px) tarayıcı konsolundan, gecikmeli reddedilen ve sonra başarılı olan bir Promise ile kutulu `showConfirm` açılır: bekleme, hata metni ve yazılan metnin durması, ikinci basış, bekleme sırasında Esc, kısa `keepOpenTimeoutMs` ile zaman aşımı görülür; aynı sayfada seçeneksiz bir silme onayı bugünkü gibi davranır. Okunan sonuçlar kabul kaydına yazılır.
- [ ] AC-38 (zorunlu, DL-3) — Kapsam: `git diff --name-only <taban> <iş>` yalnız `_GlobalConfirmation.cshtml` ve `confirm-keep-open.test.js`'i verir; parça farkı yalnız `window.showConfirm` işlevinde (bugün `:206-478`, yeniden ölçülür); `backbone-custom.css` değişmez; PR yalnız DL-3; CI yeşil.
- [ ] AC-39 (zorunlu, DL-3) — Doğrulama önce: kutulu pencerede bugünkü doğrulama (`inputRequired`, `inputValidator`) düşerse `callback` hiç çağrılmaz, şeritte doğrulama metni görünür, pencere DOM'da kalır. Test (v).
- [ ] AC-40 (zorunlu, DL-3) — Zaman aşımı (yarış biçimi): her basış yerel bir zamanlayıcı kurar ve yarış sonuçlanınca `clearTimeout` çağırır; basışlar arasında paylaşılan zamanlayıcı yoktur; `keepOpenTimeoutMs` (verilmezse 30000 ms) dolunca şeritte `ErrorOccurred`, pencere DOM'da, düğmeler açık, kullanıcı Vazgeç ya da Esc ile çıkabilir (`onCancel` bir kez); zaman aşımından ya da kapanıştan sonra gelen sonuç yapı gereği yok sayılır: pencereyi kapatmaz, şeride yazmaz, yakalanmamış hata ya da ret üretmez; önceki basışın zamanlayıcısı sonraki basışı etkilemez. Test (x) adım (1)–(6) ve (x2).
- [ ] AC-41 (zorunlu, DL-3) — Geri çağrının yükümlülüğü: parçadaki yorum ve testin başlığı "bu kipte geri çağrı `Swal.fire` / `DitenModal` açmaz; hatayı yalnız ret ya da `false` ile bildirir; `undefined` başarıdır" der; (w)'nin guard kısmı (uyan geri çağrıda metin durur) yeşildir; belge koşusunun çıktısı (`Swal.fire` açanda onay penceresi değişir ve metin kaybolur) kabul kaydına yazılır, guard ya da sabotaj sayılmaz; Toplantı ve Çalışan paketlerine ön koşul olarak bildirildiği CT kaydında görülür.
- [ ] AC-42 (zorunlu, DL-3) — Erişilebilirlik: beklerken pencerede `aria-busy="true"`; hatadan sonra `aria-busy` yok, kutuda `aria-invalid="true"` ve `aria-describedby` doğrulama şeridini gösterir, odak kutudadır (SweetAlert `showLoading` / `hideLoading` / `showValidationMessage` davranışı; sürüm tuzağı). Test (y).
- [ ] AC-43 (zorunlu, DL-3) — Bugünkü kullanım değişmez. Sahibe sorulan soruda geçen cümle (soru metni; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29, `_GlobalConfirmation.cshtml` yeni kapsam; sahibin sözü «Evet, beşine de»): «Bugünkü 52 kullanım değişmez» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) (a) `keepOpenUntilDone` verilmeyen her `showConfirm` çağrısında davranış tabanla aynıdır (AC-34, test (t)). (b) Taban ve iş commit'inde `git grep -cE 'showConfirm(\?\.)?\(' -- frontend/Diten.Web/wwwroot/assets/js frontend/Diten.Web/Views ':(exclude)frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml'` çıktısı (dosya listesi ve dosya başına çağrı sayısı) aynıdır; iki çağrı biçimi, `showConfirm(` ve `showConfirm?.(`, birlikte sayılır (2026-12-29 ölçümü, `c47c22d7f`, `origin/main` ve dalın tabanı: 314 çağrı, 215 dosya; iş tabanında yeniden ölçülür). (c) `git grep -n keepOpenUntilDone -- frontend/Diten.Web/wwwroot/assets/js frontend/Diten.Web/Views ':(exclude)frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml'` boştur: seçenek var olan hiçbir çağırana eklenmez. İki komutun taban ve iş çıktısı kabul kaydına yazılır. Sabotaj SB-33.

## Test Expectations

Taban: dilimin başladığı main commit'i (FU04 DL-2'den sonra). Derleme: `dotnet build frontend/Diten.Web`; `dotnet test frontend/Diten.Web.Tests`;
`frontend/Diten.Web` klasöründe `npx vitest run` (yeni testler dahil). Tarayıcı: AC-13, AC-24, AC-37. RESX: AC-15. Kiracı yalıtımı ve soft
delete: uygulanmaz (veri yok). Sabotaj her zaman üretim dosyasına uygulanır, testin kendi kopyasına değil; karalama dalında, itilmeden.
Kaynak iddiaları kuralı seçicisiyle bulur (`dialog-confirm-sizes-ct.test.js:11-15` `rule()` deseni); sonuç iddiaları AC-10 hesabıyla.
Testte hedef değer yalnız `HEDEF_PX` sabitidir; beklenen her pay ondan türetilir.

**Ölçüm notu (test ortamı).** jsdom 26.1.0 / nwsapi 2.2.24, `:has()` içinde `:not(...)` ya da baştaki birleştiricili seçici listesini
"is not a valid selector" diye reddeder (depo dışı betikle ölçüldü); `[style*=…] ~ …`, `:is()` ve `:not(.a + *)` eşleşir. rev 02
seçicileri bu yüzden `:has()` kullanmaz.

| Durum | Test | Ölçtüğü | O-6'ya bağlı mı |
|---|---|---|---|
| (a) | `confirm-dialog-spacing.test.js` | AC-1 (ve O-7) | **[O-6: 24]** |
| (b) | aynı | AC-2: başlık 0, gövde üstü HEDEF, düğme HEDEF | **[O-6: 24]** |
| (c) | aynı | AC-4: gövde kenarları | **[O-6: 24]** |
| (d) | aynı | AC-5: gövde gizliyken ilk satır | **[O-6: 24]** |
| (e) | aynı | AC-6: etiketsiz kutu | **[O-6: 24]** |
| (f) | aynı | AC-8: `:425` | hayır |
| (g) | aynı (gerçek SweetAlert) | AC-9 (a)–(d) | (c) maddesi bağlı |
| (h) | aynı (basamaklama) | AC-7, AC-10: türlerin kazanan değerleri | beklenen değerler bağlı |
| (i) | `dialog-confirm-sizes-ct.test.js` | AC-2: `.swal2-actions` `var(--diten-dialog-gap)` | **[O-6: 24]** |
| (j) | `wcn-dialog-one-language.test.js`, `wcn-dialog-rhythm.test.js`, `global-confirm-input-type.test.js` | değişmeden yeşil | hayır |
| (n) | `confirm-dialog-spacing.test.js` | AC-26: değişken tek tanım, `HEDEF_PX` eşitliği, sabit değer yok | yöntem hayır, değer bağlı |
| (k) | `diten-field-select2-validated.test.js` | AC-20: 24 + 24 karşılık, özgüllük, değer | hayır |
| (l) | aynı (gerçek Select2) | AC-21: kazanan değer, tekli / çoklu, kapalı / açık, LTR / RTL; karşı-örnek: `.diten-field` dışı Select2 üreticinin payını korur | hayır |
| (m) | `diten-field-icons.test.js` | AC-22: değişmeden yeşil | hayır |

| Sabotaj | Dilim | Üretim dosyasına tek değişiklik | Kırmızı | Yeşil kalan |
|---|---|---|---|---|
| SB-1 | DL-1 (O-6) | `:91` `actions` değerine `mt-3` geri eklenir | (a), (g)-(c), (h) | öteki |
| SB-2 | DL-1 (O-6) | `--diten-dialog-gap` tanımı HEDEF dışında bir değere (ör. `1.375rem`) çekilir | (n), (h) | öteki |
| SB-3 | DL-1 (O-6) | gövde kuralının üst payı `var(--diten-dialog-gap)` -> `0.75rem` | (b), (h), (n) | öteki |
| SB-4 | DL-1 (O-6) | gövde son çocuk kuralı silinir | (c), (h) V1 (son doğrudan çocuğun alt payı `mb-2`'nin 8 px'i olur) | öteki |
| SB-5 | DL-1 (O-6) | gövde ilk çocuk kuralı silinir | (c) | öteki |
| SB-6 | DL-1 (O-6) | başlığın alt payı `var(--diten-dialog-gap)` yapılır (rev 01 tasarımı; içeriksiz pencere 2 × HEDEF) | (b), (h) V3 | öteki |
| SB-7 | DL-1 (O-6) | gövde gizliyken ilk etiket kuralı silinir | (d), (h) V5 | öteki |
| SB-8 | DL-1 (O-6) | etiketsiz kutu kuralı silinir | (e), (h) V6 | öteki |
| SB-9 | DL-1 | `:425` `class` değerine `mt-3` geri eklenir | (f) | (g)-(d) yeşil kalır (SweetAlert sınıfı yine ezer) |
| SB-10 | DL-1 | gövde gizliyken ilk etiket kuralından `.swal2-container .swal2-modal.swal2-popup` öneki ve `.swal2-html-container` düşer: `.dt-dialog-body[style*="display: none"] ~ .swal2-input-label` (0,3,0) < `:6449` (0,4,0), dosya sırasından bağımsız | (h) V5 (kazanan `:6449`'un 0.875rem'i olur) | (d) kaynak iddiası seçicinin tamamını okuyorsa kırmızı, okumuyorsa yeşil — guard'ı (h) taşır |
| SB-11 | DL-1 | gövde gizli koşulu `[style*="display: block"]` yapılır | (h) V4 ve V5 (etiket yanlış pencerede HEDEF alır / almaz) | öteki |
| SB-12 | DL-1 | parçada açıklamasız pencere gövdesi boş olmayan işaretlemeyle doldurulur (`htmlContent` `''` yerine `'<div></div>'`; gövde gizlenmez) | (g)-(a), (h) V3 | öteki |
| SB-13 | DL-1 (O-6) | başlık kuralına üst pay yazılır (`margin: 0.5rem 0 0`) | (b) | öteki |
| SB-14 | DL-2 | DL-2 kuralları silinir | (k), (l) `.diten-field` durumları | (l) karşı-örnek, (m) |
| SB-15 | DL-2 | DL-2 seçicilerinden `.diten-field` düşer (seçiciler üreticininkiyle aynı olur; sonra yüklendikleri için her durumda kazanır ve bütün Select2'lere taşar) | (k) özgüllük iddiası, (l) karşı-örnek (sıradan Select2 DL-2 payını alır) | (l) `.diten-field` durumları, (m) |
| SB-16 | DL-2 | `--focus` / `--open` karşılıkları silinir | (k) (karşılık sayısı) | (l) açık hâl yeşil kalır (temel kural (0,7,1) üreticinin odak kuralına eşit ve sonra; değer aynı) — guard'ı (k) taşır, (m) |
| SB-17 | DL-2 | sağdan sola karşılık silinir | (k) (karşılık sayısı) | (l) RTL modele bağlı: mantıksal ve fiziksel özelliği aynı yarışta sayan model yeşil bırakabilir (`:3958-3963` tarayıcıda tersini ölçmüş) — guard'ı (k) ve AC-24 taşır, (m) |
| SB-18 | DL-1 | `:6395` değeri `var(--diten-dialog-gap)` yerine sabit `1.5rem` yazılır (görüntü aynı; karar değişince bu kural eski kalır) | (n) | (h) yeşil kalır (görüntü aynı) — guard'ı (n) taşır |

**Kanıtın yeri.** Kabul kaydı her dilim için `docs/records/acceptance-reports/<kabul ayı>/mod-0286-fu06-dl1-01/`, `…-dl2-01/` ve `…-dl3-01/` altına
yazılır (sayılar, komutlar, commit'ler, sabotaj sonuçları, sahibin sözü). Ekran görüntüleri açık depoya konmaz (bugün `docs/records/**`
altında görüntü dosyası yok); CT'nin depo dışı kanıt klasöründe durur ve kayıtta adı ve sha256'sıyla listelenir. Görüntü adı tür,
genişlik, dil, tema ve önce / sonra taşır (ör. `V4-360-ar-dark-after.png`).

## Page Help (UXH-001)

Uygulanmaz: yeni sayfa yok; sayfa yardım metinleri değişmez.

## Ready-for-dev Checklist

- [x] Künye zorunlu alanları dolu; `shell: none`, `golden_reference: none`, `entity_base` gerekçeli; `risk` HIGH gerekçeli (kanıt: :2-18 künye; :67-71 gerekçe; :12 risk)
- [x] Layout & Shell Contract'ta `_LayoutTenantShell` ve `_LayoutPlatformAdmin` açıkça yazılı ve AC-14'te test edilir (kanıt: :595-598; AC-14 :683)
- [x] Backend File Convention: servis yok, yazılı (kanıt: :602)
- [x] Frontend File Contract: üç yeni test, Golden etkisi, BL-440 gerekmediği yazılı (kanıt: :606-611)
- [x] Validation Rules ve Failure Path yazılı (kanıt: :622-625; :629-649)
- [x] Authorization, Gateway, lookup, Audited Events, Page Help "uygulanmaz" gerekçesiyle yazılı (kanıt: Authorization :653-654, Audited Events :658, Gateway :662, lookup :613, Page Help :771)
- [x] Acceptance Criteria `AC-n (zorunlu|isteğe bağlı)` biçiminde; dilim eşlemesi yazılı (kanıt: :670-712, 43 AC'nin hepsi bu biçimde; dilim eşlemesi :666)
- [x] Test Expectations: derleme, vitest, .NET, RESX, tarayıcı, sabotaj (SB-1…SB-31, SB-23b ve SB-33), kanıtın yeri (kanıt: :716-717 derleme, .NET, vitest, tarayıcı, RESX; :745-762 SB-1…SB-18; DL-3 :965-980 SB-19…SB-33; kanıtın yeri :764)
- [x] DCP-002 ön kontrolü yeni adla OK; registry satırı yeni adla duruyor (kanıt: `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0286-FU06 --name "Shared confirm dialog spacing and icon-field select2 validation padding" --parent MOD-0286` → `OK  MOD-0286-FU06: proven against Blueprint/registry.`, çıkış 0, 2026-12-29; registry `execution/registries/module-id-registry.md:193`)
- [x] **O-6 sahip kararı alındı: HEDEF_PX = 24** (sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18; söz «21 maddenin hepsine önerdiğin gibi evet.»). Karar HEDEF_PX satırına yazıldı
- [x] **O-6b teyidi alındı:** son satır → düğmeler aralığı da 24, tek değişken (sahip, 2026-12-29, CT · 4Modul aktarımı; söz «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»)
- [x] **O-7 sahip kararı alındı:** evet; `diten-shortcuts.js:260`'taki `mt-3` kalkar, DL-1'in üçüncü dosyası (sahip, 2026-12-29, CT · 4Modul aktarımı; söz «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»)
- [x] **DL-3 için: O-8 sahip kararı alındı** (davranış kararı; sahip, 2026-12-29, CT · 4Modul aktarımı; söz «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.»)
- [x] **O-7 dosya izni alındı:** `shared/diten-shortcuts.js:260` (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29, `diten-shortcuts.js` dosya izni satırı; soru «Tek satırlık fazla boşluk kalkar.», söz «Evet, beşine de»)
- [x] **O-8 / DL-3 dosya izni alındı:** `_GlobalConfirmation.cshtml` yeni kapsam (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29, `_GlobalConfirmation.cshtml` dosya izni satırı; soru «İsteyen ekranda, işlem bitene kadar açık kalabilir. Bugünkü 52 kullanım değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya), söz «Evet, beşine de»); yeni testler izinlerin içinde
- [x] XMC-001: X-1 kayıtlı (sahip, 2026-12-28); X-1b ve X-1c kayıtlı (sahip, 2026-12-29: O-7 ve O-8 kararları ve dosya izinleri); X-2 okuması CT tarafından teyit edildi (CT teyidi: CT · Destek, 2026-12-29)
- [ ] MOD-0286-FU04 DL-2 birleşti; iş tabanında satır atıfları yeniden ölçüldü (kod başlama koşulu; onay ön koşulu değil — FU04 DL-2 ana dala girince işaretlenir)
- [ ] Bu baytların bağımsız incelemesi UYGUN, açık ENGEL yok; onay satırı aynı baytlara bağlı (üç dilim; `whole_pack` gerekmez). DL-2 O-6'ya bağlı değildir; O-6 kapandı; onay satırı DL-2'yi ayrı WP'ye verebilir (bu baytların incelemesinden sonra işaretlenir; onay satırı aynı baytlara bağlanır)

**Teslim kontrol listesi, her dilim için ayrı:**

- [ ] O dilime düşen zorunlu AC'ler kanıtıyla kabul kaydında; sabotajlar kayıtlı; DL-1'de sahibin göz kontrolü (AC-16) kayıtlı
- [ ] PR yalnız o dilimin Repo Scope dosyalarını değiştirir (AC-17, AC-25, AC-38); CI yeşil
- [ ] Ancak bundan sonra, sahibin ayrıca vereceği izinle gönderilir ve ana dala alınır

## Dağıtım ve geri alma

- **Dağıtım:** yalnız Web'in statik dosyaları; servis, veri, yapılandırma ya da dağıtım sonrası adım yok. Sürüm notu: DL-1 "Onay
  pencerelerinde başlığın altı ve düğmelerin üstü aynı boşlukta." (O-6 kararının değeriyle); DL-2 "Simgeli seçim kutularında hata
  gösterilince simge yazının üstüne binmez."; DL-3 "Görünür değişiklik yok; çağıran isterse onay penceresi işlem bitene
  kadar açık kalır."
- **Gözlem:** çıkıştan sonra canlıda bir silme onayı ve simgeli bir Select2 içeren formun boş gönderimi açılır. DL-3: görünür değişiklik
  yok; seçeneği kullanan çağıran yoksa seçeneksiz bir silme onayının bugünkü gibi kapandığı görülür; çağıran isterse pencere işlem
  bitene kadar açık kalır.
- **Geri alma:** her dilimin PR'ı tek commit'le geri alınır (`git revert`); veri göçü ya da temizlik gerekmez. MOD-0286-FU04 DL-2f'yi
  geri almaz.

## Implementation Notes

1. **Ölçüm yöntemi.** `c47c22d7f` temiz ağaç; `git grep -n` (ERE'de `\s` ve `\b` bu klonda güvenilmedi; sayımlar `-F` ya da düz desenle
   alındı), `sed -n`, salt okunur Python (paketlenmiş SweetAlert ve Select2 dosyalarında kaçışları çözerek okuma). Depo dışı geçici
   betiklerle jsdom 26.1.0 üzerinde (a) gerçek parça betiği ve gerçek SweetAlert koşuldu (V3, V4, V6 ve gövdesiz etiketli kutu), (b)
   rev 01 ve rev 02 seçicilerinin ayrıştırılması ve eşleşmesi denendi. Derleme, test ve tarayıcı koşusu yapılmadı.
2. **rev 01 brifindeki düzeltilen ölçümler.** (a) Kutunun `mt-3`'ü (`:425`) hiç uygulanmaz (Owned Objects 4); etiket -> kutu bugün 4 px.
   (b) Kutunun `margin-block: 0` satırı `:6431`'dedir. (c) Pencerenin ızgara olması SweetAlert'in yazdığı `display: grid`'den gelir
   (`sweetalert2.css:247` sütun tanımıdır). (d) Pencerenin 1.5rem iç payı `_GlobalConfirmation.cshtml:63`'tedir. (e) Ham pencere
   listesindeki 10 dosyanın 6'sı etkilenmez; etkilenen 5'tir (rev 01'de 4; F-5). (f) Toplantı `dialogLook` tanımı
   `shared/diten-dialog.js:22-28`. (g) BL-698 düzeltmesi FU04 DL-2f'de. (h) `.diten-opt` zaten `display: flex` (`:7523-7529`).
3. **Neden kutu kenarı (O-3 kapandı) ve 24 (O-6 kapandı, sahip 2026-12-29).** 24 pencerenin iç payıdır (`:63`). Kutu kenarı ölçüsü CSS'te tek değerle
   yazılır ve testle sabitlenir; yazıdan yazıya ölçü yazı boyuna ve satır yüksekliğine göre değişir (başlık 18 px / 1.375, açıklama
   14 px / 1.55; kutu kenarı 24 iken başlık yazısı -> açıklama yazısı yaklaşık 31, açıklama yazısı -> düğme yaklaşık 28, hesap). Yazı
   ölçüleri kayda geçer (AC-13). İzin kulesinin taslak ölçümü (başlık yazısı -> ilk yazı 17, son yazı -> düğme 22) ve Toplantılar
   kulesinin "38–39 px" ölçümü (ilk yazı başlıktan aşağıda; ortak kuralın etikete verdiği 14 px üst pay) bugünkü taslak ölçümleridir.
4. **Neden `:has()` değil.** rev 01 içeriksiz pencereyi `:not(:has(…))` ile çözüyordu; seçicinin nereye bağlandığı belirsizdi (F-4) ve
   test motoru o biçimi ayrıştıramıyor. rev 02'de boşluğu sonraki satır taşır; içeriksiz pencere için koşul gerekmez. Aynı dosyanın var
   olan `:has()` kuralı (`:6584`) değişmez.
5. **Kural metni.** `.antigravity/rules/premium-modal-standard.md:14` ve `:72-74` bugünkü paketin gerisindedir (sahip seçeneği B,
   2026-08-24, parça `:58-63`); bu paket kural dosyasına dokunmaz (FU06-T2).
6. **Plan.** Plan satırı bu pakete verilmedi (plan dosyası depoda değil); Teslim dilimleri tablosunda `plan kimliği yok` / `plan satırı yok`
   yazılıdır, değer uydurulmadı.
7. **Ölçülmedi.** (a) Bütün boşlukların ve DL-2 payının tarayıcıdaki gerçek değeri (AC-13, AC-24); (b) 314 çağrının (215 dosya) her birinin türü; takma adla çağrılar sayılmadı
   (tablo örneklerle kuruldu); (c) testlerin gerçek koşusu; (d) FU04 DL-2 birleşmiş hâlindeki satır numaraları; (e) kapandı (rev 03): jsdom 26.1.0
   `:invalid` / `:valid`'i `select` üzerinde değerlendirir (depo dışı betikle ölçüldü); (f) DL-2'nin uygulanacağı, doğrulama durumu gösteren simgeli Select2'li ürün sayfası (AC-24 örneği öneridir);
   (g) jsdom'un `var()` içeren pay bildirimlerini çözmesi (AC-10 değişkeni kendisi çözer; tarayıcı değeri AC-13'tedir).

## Follow-up Items

| FU | Madde | Sahip | Ertelenirse regresyon |
|---|---|---|---|
| FU06-T1 | `_GlobalConfirmation.cshtml:423-426` `inputAttributes.class` değerinin `mt-3` dışındaki kısmı ölü; ya kaldırılır ya `customClass.input` ile gerçekten uygulanır (görünüş değişir, ayrı ölçü ister) | platform-shared-services / MOD-0286 | 🟢 görünüş değişmez; satır yanıltıcı kalır |
| FU06-T2 | `premium-modal-standard.md` popup payı ve `mt-4` şablonu bugünkü pakete göre güncellenir (`.antigravity`, sahip onayı) | sahip (kural) | 🟢 kural metni kodun gerisinde kalır |
| FU06-T3 | `Platform/AuditLog/index.js:675-700` kendi sınıf ve `!important` kurallarıyla (`backbone-custom.css:2618-2656`) ortak ritmin dışında | platform-shared-services / MOD-0021 | 🟢 etiket payı 12 kalır |
| FU06-T4 | Paketsiz 5 ham pencere (`TemplateMasters/index.js:1017`, `Platform/Administrators/index.js:279`, `Platform/AuditRetention/index.js:310`, `Platform/Tenants/details.js:2338`, `diten-unauthorized.js:37`) ortak görünüşe geçirilir | ilgili modüller (XMC-001) | 🟢 yalnız düğme payı ortak |
| FU06-T5 | İç içe sarılmış gövdeler (V8: Lots durum penceresi `_StatusDialog.cshtml:10-23`) iç satırlarının dış payını kaldırır ya da ortak gövde sınıfına geçer | supply-chain-execution / MOD-0174 ve benzerleri (XMC-001) | 🟢 o pencerede açıklama -> etiket 22 kalır |

## DL-3

`showConfirm`'e isteğe bağlı "işlem bitene kadar açık kal" seçeneği.

**Durum: kapsamda.** Sahip kararı O-8 (davranış; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-8)) ve dosya izni (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29, `_GlobalConfirmation.cshtml`
yeni kapsam; söz «Evet, beşine de») verildi; AC-29…AC-43 ile SB-19…SB-31 (SB-23b dahil) ve SB-33 uygulanır. Kaynak: CT · 4Modul, CT kararı (2026-12-28) (Toplantı ve Çalışan kuleleri aynı ihtiyacı bildirdi). Bağımsız dilim, ayrı WP;
DL-1 ve DL-2'yi bekletmez, onları beklemez. CT okuması: DL-3 de aynı dosyaya (`_GlobalConfirmation.cshtml`) yazdığı
için 2026-12-28 dosya izninin (karar kaydı) 'FU04'ten sonra' koşulu DL-3'e de uygulanır (sahip kararı değildir): kod MOD-0286-FU04 DL-2 birleştikten sonra başlar. DL-1 ve DL-2 ile arasında sıra yoktur; DL-1 ile aynı dosyaya
yazdığı için PR'dan önce main alınır. rev 05: bağımsız inceleme DL-3 tur 1 (D-1…D-11) ve CT teknik kararları (D-1…D-4) işlendi;
rev 06: tur 2 (E-1…E-5).

**Risk notu.** Bu dilim CSS değil, **davranış** değişikliğidir. Parça iki kabukta her sayfaya yüklenir ve ürünün bütün onay pencerelerini
çizer; `showConfirm` işlevindeki bir betik hatası bütün onay pencerelerini bozar. Seçeneği vermeyen bugünkü bütün çağrılar (314 çağrı, 215 dosya; `showConfirm(` ve `showConfirm?.(`) bugünkü gibi
davranmalıdır (AC-34). 2026-12-28 dosya izni (karar kaydı) görünüm için verildi; davranış değişikliği O-8 ister (O-8 kararı ve dosya izni, 2026-12-29). **İkinci basış işlemi yeniden çalıştırır:** zaman
aşımından ya da hatadan sonra ikinci basış aynı işlemi bir kez daha gönderir; ilk istek sunucuda yine de tamamlanmış olabilir. Tekrar
güvenliği (`expectedVersion` ya da idempotency anahtarı) **çağıranın işidir** ve seçeneği kullanan her paketin ön koşuludur (AC-32).

**Sorun (ölçüldü, `c47c22d7f`).**
- `_GlobalConfirmation.cshtml:449-455`: `Swal.fire(swalConfig).then(function (result) { if (result.isConfirmed && …) { callback(result.value); } … })`.
  Pencere önce kapanır, `callback` sonra çağrılır. İşlem hata verirse kullanıcının yazdığı gerekçe kaybolur.
- `preConfirm` yalnız `showInput` yolunda vardır (`:427-440`); yalnız doğrulama yapar.
- Bugün `async` geri çağıranlar var (ör. `Meetings/form.js:491`, `:520`, `:631`; `ESignature/my-signature.js:179`, `:188`); döndürdükleri
  Promise'i parça okumaz. Toplantı'nın üç geri çağrısı hatada `DitenModal.error` açar ve `return;` ile `undefined` döndürür
  (`Meetings/form.js:495`, `:526`, `:637`), başarıda `DitenModal.success` açar (`:640`).

**SweetAlert 11.14.5 davranışı (paketlenmiş `vendor/libs/sweetalert2/sweetalert2.js`, tek satırlık dosya; satır atfı yok, işlev adıyla).**
- `handleConfirmButtonClick` her basışta önce `instance.disableButtons()` çağırır.
- `preConfirm` sonucu `false` ise ya da doğrulama şeridi görünürse `instance.hideLoading()` ve `handleAwaitingPromise` çalışır; pencere açık
  kalır. `preConfirm` reddedilirse `.catch(error => rejectWith(…))`: pencere kapanır.
- `showLoading` pencereye `aria-busy="true"` ve `data-loading` yazar, `hideLoading` ikisini kaldırır; `showValidationMessage` kutuya
  `aria-invalid="true"` ve `aria-describedby` (doğrulama şeridi) yazar ve odağı kutuya verir.
- `allowEscapeKey` `callIfFunction` ile okunur (işlev verilebilir).

**jsdom ölçümü (2026-12-28; gerçek parça ve gerçek SweetAlert; inceleyenin depo dışı deney betiği `exp.js`, bütün satırları yazar koştu).**

| Dizi | Sonuç |
|---|---|
| Kutuya metin, onay, bekleme sırasında Esc ve dışarı tıklama; Esc / dışarı tıklama koruması **var** | pencere DOM'da kalır, kutu değeri aynı, `isLoading` doğru, düğmeler kilitli |
| Aynı dizi, koruma **yok** (SweetAlert varsayılanı) | pencere bekleme sırasında DOM'dan kalkar, metin kaybolur, `onCancel` **çağrılmaz**. Ardından gelen ret: ortak zamanlayıcılı biçimde (`STYLE=manual`) `TypeError: Cannot read properties of undefined (reading 'validationMessage')` attı; yarış biçiminde (`STYLE=race`) hata atmadı; kapanmış pencerede doğrudan `Swal.showValidationMessage` hata atmadı (`closedcall`) |
| Ret | pencere açık, kutu değeri aynı, şeritte çağıranın metni metin olarak (`&lt;b&gt;…`), düğmeler açık, odak kutuda |
| Retten sonra Esc | pencere kapanır, `onCancel` bir kez |
| Bekleme sırasında çift tıklama | `callback` bir kez; hatadan sonra ikinci basış ikinci kez çağırır, başarıda kapanır |
| Zorunlu kutu boşken onay | doğrulama şeridi, `callback` 0 kez |
| Geri çağrı içinde `Swal.fire` (DitenModal benzeri) sonra ret | onay penceresinin yerine yeni pencere gelir (başlık değişir), kutu değeri kaybolur, hata metni yeni pencereye yazılır |
| Seçeneksiz çağrı | `Swal.fire`'a giden anahtarlar: `buttonsStyling, cancelButtonText, confirmButtonText, customClass, html, padding, reverseButtons, showCancelButton, title, width` |

Not: jsdom'da `Swal.isVisible()` pencere DOM'dayken de `false` döndü; testler görünürlüğü `isVisible` ile değil, `.swal2-popup`'ın DOM'da
olup olmadığıyla ölçer (D-11).

**Sözleşme (öneri).**
- **Seçenekler** (yalnız `keepOpenUntilDone: true` iken okunur; verilmezse yapılandırmaya hiçbir anahtar eklenmez, `:379-392` deseni):
  `keepOpenUntilDone` (mantıksal; varsayılan kapalı); `keepOpenErrorMessage` (metin ya da `function (error)` metin döndüren);
  `keepOpenTimeoutMs` (pozitif sonlu sayı; verilmezse ya da geçersizse 30000).
- **Geri çağrının yükümlülüğü (D-2, CT kararı).** Bu kipte `callback` `Swal.fire`, `DitenModal` ya da başka bir SweetAlert penceresi
  **açmaz** (SweetAlert tek penceredir; açarsa onay penceresinin yerini alır ve yazılan metin kaybolur — ölçüldü). Hatayı yalnız Promise'i
  **reddederek** ya da **`false`** döndürerek bildirir. `false` dışındaki her sonuç, `undefined` dahil, **başarı** sayılır ve pencereyi
  kapatır. Başarı bildirimi `showToast` ile verilebilir (Notyf / Notiflix; SweetAlert değil, `_GlobalNotification.cshtml:176`, `:238`).
- **Akış (yarış biçimi; E-1).** `preConfirm` önce bugünkü doğrulamayı yapar (kutulu pencerede); doğrulama düşerse `callback` çağrılmaz.
  Sonra her basış kendi **yerel** zamanlayıcısını kurar ve `Promise.race([işlem, zaman aşımı])` döndürür; işlem dalı sonucu ve reddi
  değere çevirir (hiçbir dal reddetmez); yarış sonuçlanınca `clearTimeout`. Başarı -> değer döner, pencere kapanır. Ret ya da `false` ->
  şeride ileti, `return false`. Zaman aşımı -> şeride `ErrorOccurred`, `return false`; pencere açık, düğmeler açık, kullanıcı Vazgeç ya
  da Esc ile çıkabilir. Basışlar arasında paylaşılan zamanlayıcı ya da durum yoktur.
- **Geç sonuç (D-3, CT kararı; E-1).** Zaman aşımından ya da pencere kapandıktan sonra gelen sonuç **yapı gereği** yok sayılır:
  `preConfirm`'in döndürdüğü Promise bir kez sonuçlanır ve şeride yazma, pencereyi kapatma yalnız yarışın kazananında yapılır; kaybeden
  dalın yazacağı yer yoktur. Deneme numarası gerekmez. `clearTimeout` yalnız sarkan zamanlayıcıyı temizler; kaldırılması sonucu
  değiştirmez (ölçüldü, `STYLE=race SAB=noclear`).
- **İleti.** `keepOpenErrorMessage` işlevi `try` içinde çağrılır; fırlatırsa ya da boş metin dönerse yedek metin kullanılır (D-5).
  Şeride yazılan her şey `text()` ile metindir. Hatanın kendi `message` değeri hiçbir zaman gösterilmez. Yedek metin `ErrorOccurred`
  ayrı bir sabitte durur, `:209-215` başlık haritasına konmaz (haritaya konursa `showConfirm('ErrorOccurred')` onu başlık diye okur; D-7).
- `showLoaderOnConfirm: true`; `allowEscapeKey` ve `allowOutsideClick` `() => !Swal.isLoading()` (taşıyıcı koruma, ölçüldü).
  `.then` yolu bu kipte `callback`'i yeniden çağırmaz; `onCancel` bugünkü gibi.
- SweetAlert yoksa (tarayıcının `confirm` yolu, `:459-473`) seçenek okunmaz; davranış bugünkü gibidir.

**Kullanan paketlerin ön koşulları (Toplantı, Çalışan ve sonrakiler; bu dilimde dosyaları değişmez, XMC X-1c).**
1. Geri çağrı bu kipte `Swal.fire` / `DitenModal` açmaz; hata metnini `keepOpenErrorMessage` ile verir; hatada reddeder ya da `false`
   döndürür (`Meetings/form.js:495`, `:526`, `:637`, `:640` bugünkü biçimiyle uymaz).
2. İkinci basışın tekrar güvenliği: `expectedVersion` ya da idempotency anahtarı.
3. Zaman aşımı süresi işlemin gerçek süresine göre seçilir; uzun işlemde `keepOpenTimeoutMs` açıkça verilir.
4. Zaman aşımından sonra gelen `onCancel` "işlem yapılmadı" demek değildir: işlem sunucuda tamamlanmış olabilir. Çağıran, sonuç ne
   olursa olsun (başarı, hata, zaman aşımı, vazgeç) sayfa durumunu kendisi tazeler (E-4).
5. DL-3 düşerse (düşürme sırası, Teslim dilimleri) bu paketler bugünkü "önce kapan, sonra çağır" davranışıyla kalır: seçenek yoktur,
   pencere `callback`'ten önce kapanır, hata durumunda yazılan metin kaybolur. Kendi planları buna göre kurulur.

**Yerelleştirme.** Hata metni çağırandan gelir. Yedek metin için var olan `ErrorOccurred` anahtarı kullanılır; 7 `SharedResource.*.resx`
dosyasında var (ölçüldü: en "An error occurred while processing your request.", tr "İşlem sırasında bir hata oluştu."; fr, es, zh, ar,
ru dolu). Parça kiracı ve platform kabuğunda ortaktır; dil sayısı 7'dir (kiracı kuralı; platform kabuğunun 2 dili bunun alt kümesi).
Yeni anahtar ve resx değişikliği yok (AC-36).

**Repo Scope (DL-3).** Değişir: `frontend/Diten.Web/Views/Shared/_GlobalConfirmation.cshtml` yalnız `window.showConfirm` işlevi (bugün
`:206-478`: seçenek okuma, `ErrorOccurred` için ayrı bir sabit, `:427-440` `preConfirm`, `:449-455` `.then`, yorum). Yeni test:
`frontend/Diten.Web/tests/confirm-keep-open.test.js`. Başka dosya yok.

**Birleştirme sırası (D-9).** DL-1 de aynı işleve yazar (`:425`, Neden kutusunun `class` değeri); MOD-0286-FU03 adayı da büyük olasılıkla
bu parçaya yazar. Aynı anda tek yazar; arkadaki öndekinin birleşmesinden sonra main'i alır, satır atıflarını yeniden ölçer ve çakışmayı
kendi çözer. Hangisinin önce gideceği CT'nin sırasıdır; DL-3 DL-1'i beklemez.

**Testler** (gerçek parça betiği ve gerçek `sweetalert2.js`, jsdom; AC-9 düzeni, `esign-confirm-text.test.js:22-37` deseni; kopya parça ya
da kopya SweetAlert kabul edilmez; görünürlük `Swal.isVisible()` ile değil `.swal2-popup`'ın DOM varlığıyla ölçülür):

| Durum | Ölçtüğü |
|---|---|
| (o) başarı | bekleme sırasında pencere DOM'da, `Swal.isLoading()` doğru, `aria-busy="true"`, düğmeler kilitli; çözülünce pencere DOM'dan kalkar; `callback` bir kez, doğru değerle; `undefined` sonucu da başarıdır; `onCancel` çağrılmaz (AC-29, AC-30) |
| (p) hata | ret ve `false` ayrı ayrı: pencere DOM'da, kutunun değeri aynı, şeritte çağıranın metni; metin verilmeyince, boşsa ya da ileti işlevi fırlatınca `ErrorOccurred`; düğmeler açık (AC-31) |
| (q) ikinci basış | hatadan sonra ikinci onay `callback`'i ikinci kez çağırır; başarıda kapanır (AC-32) |
| (r) çift tıklama | bekleme sırasında iki tıklama, `callback` bir kez (AC-33) |
| (s) Esc ve dışarı tıklama | beklerken pencere **DOM'da kalır** ve **kutu değeri aynı kalır**, `onCancel` çağrılmaz; hatadan sonra Esc pencereyi kapatır ve `onCancel` bir kez (AC-30, AC-31) |
| (t) eski çağrı | seçeneksiz çağrıda `Swal.fire`'a giden anahtar kümesi tabanla aynı (gerçek `Swal.fire`'ı değiştirmeden geçiren gözcüyle; bugünkü küme yukarıda); `callback` pencere kapandıktan sonra; kutulu pencerede doğrulama bugünkü gibi; `confirm` yolu bugünkü gibi (AC-34) |
| (u) metin güvenliği | işaretleme içeren ileti şeritte metin olarak; hatanın `message`'ı görünmez (AC-31) |
| (v) doğrulama önce | zorunlu kutu boşken onay: şeritte doğrulama metni, `callback` 0 kez, pencere DOM'da (AC-39) |
| (w) yasak kullanımın belgesi — **belge koşusu, guard değil** (E-5) | guard kısmı yalnız şudur: sözleşmeye uyan geri çağrı (yalnız ret) ile kutu değeri durur. Belge koşusu: içinde `Swal.fire` açan geri çağrıyla onay penceresinin başlığı değişir ve kutu değeri kaybolur; çıktı kabul kaydına yazılır. Belge koşusu sabotaj ve regresyon sayımına girmez (AC-41) |
| (x) zaman aşımı ve geç sonuç | `keepOpenTimeoutMs: 50`, asılı kalan geri çağrı; adım sırası (E-3): (1) **zaman aşımı**: pencere DOM'da, şeritte `ErrorOccurred`, düğmeler açık, `isLoading` yanlış; (2) **geç başarı** (ilk Promise çözülür): pencere DOM'da kalır, `callback` sayısı 1; (3) **ikinci basış**: `callback` sayısı 2, `isLoading` doğru; (4) **ikinci zaman aşımı**: şeritte `ErrorOccurred`, düğmeler açık; (5) **Esc**: pencere DOM'dan kalkar, `onCancel` bir kez; (6) **ikinci Promise'in geç reddi**: yakalanmamış hata ya da ret yok, pencere yok. Alt durum (x2) **eski zaman aşımı** (`keepOpenTimeoutMs: 80`): ilk basış hızla reddedilir, ikinci basış hemen yapılır ve bekler; ilk basışın zamanlayıcısının dolacağı an geçer, ikincisininki dolmadan ölçülür: pencere hâlâ yükleniyor, şerit boş (AC-40) |
| (y) erişilebilirlik | beklerken `aria-busy="true"`; hatadan sonra `aria-busy` yok, kutuda `aria-invalid="true"` ve `aria-describedby` şeridi gösterir, odak kutuda (AC-42) |

| Sabotaj | Üretim dosyasına tek değişiklik | Kırmızı |
|---|---|---|
| SB-19 | seçenek dalı kaldırılır (seçenek yok sayılır, `callback` bugünkü gibi `.then`'de) | (o) pencere bekleme bitmeden kalkar, (p) |
| SB-20 | `preConfirm`'deki hata yakalama kaldırılır (ret yukarı geçer) | (p) pencere kalkar (`rejectWith`) |
| SB-21 | şeride çağıranın metni yerine hatanın `message`'ı yazılır | (p), (u) |
| SB-22 | şeride metin `text()` olmadan yazılır | (u) |
| SB-23 | `allowEscapeKey` / `allowOutsideClick` sabit `false` yapılır | (s) hatadan sonra Esc kapatmaz |
| SB-23b | `allowEscapeKey` / `allowOutsideClick` işlevleri kaldırılır (SweetAlert varsayılanı) | (s) bekleme sırasında Esc pencereyi DOM'dan kaldırır, kutu değeri kaybolur (ölçüldü) |
| SB-24 | seçenek kipinde `callback` `.then`'de de çağrılır | (o), (r) çağrı sayısı 2 |
| SB-25 | `showLoaderOnConfirm` kaldırılır | (o) `isLoading` yanlış, (y) `aria-busy` yok |
| SB-26 | seçenek varsayılan açık okunur (`options.keepOpenUntilDone !== false`) | (t) |
| SB-27 | `callback`'i bir kez çağıran bayrak eklenir (hatadan sonra sıfırlanmaz) | (q) |
| SB-28 | doğrulama `callback`'ten sonraya alınır | (v) `callback` 1 kez |
| SB-29 | yedek metin kaldırılır (ileti yoksa şerit boş) | (p) yedek metin alt durumu |
| SB-30 | ileti işlevi çağrısındaki `try` kaldırılır | (p) "ileti işlevi fırlatır" alt durumu: pencere kalkar |
| SB-31 | zaman aşımı yarışı kaldırılır | (x) adım (1): süre dolunca hâlâ bekliyor |
| ~~SB-32~~ | düşürüldü (E-1): yarış biçiminde deneme denetimi yoktur; geç sonuç yapı gereği yok sayılır | — |
| SB-33 | var olan bir çağırana `keepOpenUntilDone: true` eklenir (ör. `DevEnablement/GoldenReferenceCompact/index.js:60`'taki `window.showConfirm?.(…)` çağrısı) | AC-43 (c): `keepOpenUntilDone` araması boş değil; AC-38: iş farkında çağıran dosyası görünür |

**Yeşil kalanlar (ölçülen sonuçla; E-1).**
- rev 04'teki "SweetAlert'in #2335 davranışı bekleme sırasında Esc'yi kendisi engelleyebilir" varsayımı **yanlıştı**: koruma olmadan
  bekleme sırasında Esc pencereyi kaldırdı. `allowEscapeKey` / `allowOutsideClick` işlevleri taşıyıcıdır; SB-23b bunu, SB-23 aşırı kilidi
  yakalar.
- `clearTimeout`'un kaldırılması yarış biçiminde **yeşil kalır** (ölçüldü, `STYLE=race SAB=noclear`: (x) ve (x2) yeşil): kaybeden
  zamanlayıcı sonuçlanmış bir yarışı çözmeye çalışır, etkisi yoktur. Sabotajı yazılmaz; `clearTimeout` yalnız sarkan zamanlayıcıyı
  temizleyen kod düzenidir.
- SB-32 (deneme numarası) düşürüldü: geç sonucun yok sayılması yapı gereğidir.
- (x2) eski zaman aşımı alt durumu yarış biçiminde tek değişiklikle kırmızı yapılamaz; kırmızı kanıtı ortak zamanlayıcılı, hiç
  `clearTimeout` çağırmayan ve deneme denetimi olmayan biçimdir (`STYLE=manual SAB=all`, yazarın betik kopyası: ilk basışın zamanlayıcısı
  dolunca ikinci basış hâlâ beklerken şeritte `ErrorOccurred`). `STYLE=manual` `SAB=noattempt` / `noclear` / `both` yeşil kaldı (ret yolu
  zamanlayıcıyı yine temizliyor). (x2) gelecekte biçimin değiştirilmesine karşı regresyon denetimidir.
- Çift tıklama korumasını SweetAlert'in `disableButtons()`'ı sağlar; üretim dosyasında ayrı koruma yazılmaz, (r) sürüm tuzağıdır ve
  SB-24 çağrı sayısı üzerinden kırmızıdır.
- (w)'nin ikinci koşusu belge koşusudur, guard değildir (E-5).

**Saat tahmini (yazar; D-11 ile yükseltildi).**

| İş | Saat |
|---|---|
| Kod (seçenek dalı, `preConfirm`, yerel zamanlayıcılı yarış, ileti, `.then`, yorum) | 1,5–2 |
| Test (10 guard durumu ve (x2) alt durumu, 1 belge koşusu; gerçek SweetAlert ve jsdom; 15 sabotaj ve kaydı, SB-33 dahil) | 3–4 |
| Yerelleştirme (ayrı sabit; 7 dilde anahtarın varlığı; `tr` / `ar` görünüm) | 0,25 |
| Tarayıcı (iki kabuk, AC-37) | 1–1,5 |
| **Toplam** | **6–8** |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Onay penceresi boşluğu (çekirdek; HEDEF 24, O-6 ve O-6b kapandı): tek hedef değişkeni, sonraki satırın üst payı, düğme payı, gövde kenarları, gövdesiz pencerede ilk satır, etiketsiz kutu, Neden kutusunun ölü `mt-3`'ü, kısayol listesi (O-7 evet); kaynak, gerçek SweetAlert ve basamaklama testi; tarayıcı ölçümü ve sahibin göz kontrolü. O-6 "olanı değiştirmeyelim" seçilmedi | Owned Objects, Repo Scope, Dependencies, Layout & Shell Contract, Frontend File Contract, Localization, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-2 | Simgeli alanda Select2, doğrulama durumu: tekli ve çoklu, sağdan sola dahil simge payı geri gelir; gerçek Select2 testi ve tarayıcı (DL-1'den ve O-6'dan bağımsız) | Owned Objects, Repo Scope, Dependencies, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | (O-8 evet) `showConfirm` "işlem bitene kadar açık kal": isteğe bağlı `keepOpenUntilDone`; başarıda kapanır, hatada açık kalır, metin durur, ikinci basış çalışır; zaman aşımı (varsayılan 30000 ms), geç sonuç yok sayılır; geri çağrı Swal açmaz; seçeneksiz çağrılar değişmez; gerçek SweetAlert testi, 15 sabotaj, iki kabukta tarayıcı | DL-3, Acceptance Criteria | E3 | plan kimliği yok | plan satırı yok |

DL-1'in kuralları birbirine bağlıdır ve bölünmez (gövde payı tek başına çıkarsa içeriksiz pencere doğru kalır ama gövdesiz etiketli pencere
başlığa yapışır; düğme payı tek başına çıkarsa gövde son satırının payı eklenir). DL-2 başka bir dosya bloğu ve başka bir kusurdur; DL-1'i
ve O-6'yı beklemez. DL-3 bağımsız dilimdir (O-8 evet, 2026-12-29): ayrı WP olur, DL-1 ve DL-2'yi bekletmez. Onay satırı dilimleri
ayrı WP'lere verebilir; `whole_pack` gerekmez.

**Düşürme sırası (CT kararı, 2026-12-28).** 10 Ocak'a sığmazsa önce DL-3 düşer ve 10 Ocak sonrasına ayrı birleşmeyle kalır. DL-1 ve
DL-2 birlikte gider. Gerekirse sonra DL-1 düşer; DL-2 (doğrulama dolgusu, görünür hata) en son düşer. DL-3 düşerse onu kullanacak
paketler (Toplantı, Çalışan) bugünkü "önce kapan, sonra çağır" davranışıyla kalır (DL-3 bölümü, ön koşul 5).

## Açık kararlar

Sahip: K3. "Öneri" sütunu yazarın ya da CT'nin önerisidir, sahip kararı değildir.

| # | Karar | Öneri / karar | Gerekçe | SAP / Oracle | Karar veren ve sözü | Durum |
|---|---|---|---|---|---|---|
| O-1 | BL-698 (`:7600`) hangi pakette? | MOD-0286-FU04 DL-2f'de kalır | FU04'te sahip kararı (O-8), XMC izni (X-7), test, sabotaj ve üç tarayıcı denemesi yazılı; ikinci pakete almak aynı satırı iki pakette yazar | Bir düzeltme tek değişiklik kaydında yaşar | CT kararı (2026-12-28), ölçü kararı; sahip onayı değildir | kapandı |
| O-2 | Neden kutulu pencerede açıklama -> etiket | (b) 14 px; O-6 kapandı (24); düğme kısmı O-6b (kapandı, 2026-12-29) | Ürünün form ritmi "önceki satır -> sonraki etiket 14 px" (`backbone-custom.css:6438-6448`); el yazısı çok alanlı pencereler bugün 14 | Fiori ve Redwood'da alan grupları arası tek boşluk belirteci | CT kararı (2026-12-28), ölçü kararı | kapandı |
| O-3 | Hedef neye göre ölçülür? | Kutu kenarından; metin aralıkları da kaydedilir | Kutu kenarı tek CSS değeri ve testle sabitlenir (Implementation Notes 3) | Fiori ve Redwood boşluk belirteçleri kutu kenarı ölçüsüdür | CT kararı (2026-12-28), ölçü kararı | kapandı |
| O-4 | Neden kutusunun ölü `class` değeri (`:425`) | Yalnız `mt-3` silinir; kalan FU06-T1 | Değer uygulanmıyor (Owned Objects 4) | — | CT kararı (2026-12-28), ölçü kararı | kapandı |
| O-5 | Doğrulamadan sonra simgeli Select2'de simge metnin üstüne biniyor: pakete eklensin mi? | Eklendi: DL-2 | Aynı dosya, aynı alan; `.form-control` karşılığı zaten var (`:4009-4023`) | Fiori ve Redwood'da hata durumu çerçeveyi değiştirir, içerik yerleşimini değiştirmez | Sahip, CT · 4Modul, 2026-12-28; ek kayıt 01 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 1. Soru: «Simgenin yazıya binmesi de bu küçük pakete eklensin mi?» Söz: «Ekle.» | kapandı |
| O-6 | HEDEF_PX: onay penceresinde başlık -> ilk satır ve son satır -> düğme, kutu kenarından. Seçenekler: (a) 24 px — 2026-09-24 sahip kararındaki "düğmeler gövdenin 22 px altında" kararının yerine geçer (`dialog-confirm-sizes-ct.test.js:5-6`, `backbone-custom.css:6385-6390`); (b) 22 px — o kararı bütün pencerelere gerçekten uygular; başlık -> ilk satır da 22 olur (aynı değişkenden okunur); (c) "olanı değiştirmeyelim" — DL-1 ölü kural temizliğine iner (aşağıdaki senaryo) | (a) 24 — başlık 2026-12-29, düğme O-6b 2026-12-29: **karar verildi** | 24 pencerenin iç payıdır (`_GlobalConfirmation.cshtml:63`): içerik dört kenardan aynı payla durur; Toplantı çiziminin önerisi 24 (BL-695); 22 bugün paket pencerelerinde hiç uygulanmıyor (`mt-3` eziyor), yalnız ham pencerelerde görünüyor. 2026-12-28 dosya izni (karar kaydı) plan ve dosya iznidir, ölçü kararı değildir; 2026-12-28'de sahip «olanı değiştirmeyelim, değişiklik varsa söyle» dedi (ek kayıt 02 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-02-2026-12-29.md`; ekran tasarımı sohbeti, aktaran CT · 4Modul). Ready-for-dev ön koşuluydu; 2026-12-29'da karşılandı. | Fiori ve Redwood iletişim kutusunda içerik ile düğme çubuğu arası tek belirteçtir ve iç payla aynı ölçek ailesindendir | Sahip, 2026-12-29, CT · Destek sohbeti, 21 maddelik liste, madde 18; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6). Soru: «Pencere boşluğu. Başlıktan sonra 24px. Önerim: evet.» Söz: «21 maddenin hepsine önerdiğin gibi evet.» Karar: başlık → ilk satır 24 (sahip, 2026-12-29, O-6) ve son satır → düğmeler 24 (sahip, 2026-12-29, O-6b); 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı); eski karar tarihçe olarak durur. Bu soruda sahip (a)'nın yalnız başlık kısmını açıkça onayladı; düğme kısmı O-6b ile 2026-12-29'da kabul edildi (O-6b satırı). Soru yalnız "başlıktan sonra" diyordu: son satır → düğmeler aralığının da 24 olması paketin tek değişken tasarımından gelir; sahibe ayrıca teyit sorusu soruldu (O-6b, 2026-12-29 kapandı). | kapandı |
| O-6b | Son satır -> düğmeler aralığı da HEDEF_PX (24) mi? Sahibin 2026-12-29 sorusu yalnız "başlıktan sonra" diyordu; paket iki aralığı tek değişkenle (`--diten-dialog-gap`) verir | Evet — **karar verildi** | Tek değişken pencerenin iç payıyla (`_GlobalConfirmation.cshtml:63`) aynı ölçüdür: içerik dört kenardan aynı payla durur. "Hayır" ise (seçilmedi; tarihçe) iki aralık ayrı değer alırdı: ikinci değişken; AC-2, AC-7, AC-10, AC-13, AC-26; Owned Objects 1'deki `:91` ve `:6395` satırları; Test Expectations (b) ve (i); Validation Rules ve Failure Path'teki düğme payı maddeleri ("Eksik içerik", "Yinelenen boşluk"); SB-2, SB-18 yeniden yazılır, paket yeniden incelenirdi. DL-1 ready-for-dev ön koşuluydu; 2026-12-29'da karşılandı. | Fiori ve Redwood iletişim kutusunda içerik ile düğme çubuğu arası tek belirteçtir ve iç payla aynı ölçek ailesindendir | Sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-6b). Soru: «FU06 O-6b: Düğmelerin üstü de 24 px olsun mu? Önerim evet. Neden: pencerenin içi dört kenardan aynı payla durur, tek ölçü olur.» Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» İki aralık tek değişkenle 24; 2026-09-24 '22 px' düğme ölçüsünün yerini koşulsuz bu karar alır (yazar okuması: aynı ölçüye verilmiş yeni sahip kararı). | kapandı |
| O-7 | `shared/diten-shortcuts.js:260`'taki `mt-3` de kalksın mı? (1 satır; aynı ortak alan, MOD-0286; kapsam üçüncü dosya olur) | Evet — **karar verildi** | O satır paketin düğme sınıfını kendi `mt-3`'üyle ezer; kalırsa kısayol listesi tek 12 px'lik pencere olur. Dosya MOD-0286'nındır (ortak kısayol); başka modül dosyası değildir. Hayır derse AC-1'de adıyla istisna yazılır. O-6 (c) ise soru düşer. Ready-for-dev ön koşuluydu; 2026-12-29'da karşılandı. | Fiori ve Redwood'da yardım / kısayol iletişim kutusu da ortak iletişim kutusu ölçüsünü kullanır | Sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-7). Soru: «FU06 O-7: Kısayol penceresindeki fazladan boşluk da kalksın mı (1 satır)? Önerim evet. Neden: kalırsa o tek pencere farklı görünür.» Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» Görünüm kararıdır; dosya izni ayrıca verildi: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`diten-shortcuts.js`; «Evet, beşine de»). | kapandı |
| O-8 | Sahip izni: `_GlobalConfirmation.cshtml`'deki davranış değişikliği (bugünkü izin, sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28, yalnız görünüm için). DL-3 (aday): `showConfirm`'e isteğe bağlı "işlem bitene kadar açık kal" seçeneği | Evet (CT · 4Modul önerisi; yazar da önerir) — **karar verildi** | Hata durumunda kullanıcının yazdığı gerekçe kayboluyor (`:449-455`); Toplantı ve Çalışan aynı şeyi istiyor; seçenek isteğe bağlı, seçeneksiz bugünkü bütün çağrılar (314 çağrı, 215 dosya) değişmez (AC-34, AC-43). İzin gelmezse DL-3 düşer; her modül kendi ham penceresini yazmak zorunda kalır | Fiori ve Redwood iletişim kutusunda işlem sırasında düğmeler meşgul gösterilir ve hata iletişim kutusunun içinde gösterilir | Sahip, 2026-12-29, CT · 4Modul aktarımı; sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-8). Soru: «FU06 O-8: Onay penceresine isteğe bağlı "işlem bitene kadar açık kal" seçeneği eklensin mi? Önerim evet. Neden: hata olunca kullanıcının yazdığı gerekçe kayboluyor; Toplantı ve Çalışan bunu istiyor. Seçeneği kullanmayan 52 çağrı değişmez.» (sayı düzeltmesi: ek kayıt 01; bugünkü bütün çağrılar, 314 çağrı / 215 dosya) Söz: «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» DL-3 kapsama girdi. Davranış kararıdır; dosya izni ayrıca verildi: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`_GlobalConfirmation.cshtml` yeni kapsam; «Evet, beşine de»). | kapandı |

**O-6 senaryosu: sahip "olanı değiştirmeyelim" derse (tarihçe; seçilmedi: sahip 2026-12-29'da 24'ü seçti).** DL-1 yalnız ölü kural temizliğine iner; paket pencerelerinin görünüşü bayt
bayt aynı kalır. **Kalan satırlar:** `_GlobalConfirmation.cshtml:425`'teki ölü `mt-3`'ün silinmesi (AC-8, SB-9; görüntü değişmez,
Owned Objects 4); `backbone-custom.css:6385-6390` yorumunun bugünkü gerçeğe göre düzeltilmesi (paket pencerelerinde düğme üstü `mt-3`
ile 12, `:6395`'teki 22 yalnız 5 ham pencerede); `dialog-confirm-sizes-ct.test.js:4-8` yorumunun aynı düzeltmesi (`:31-35` iddiası
`1.375rem` olarak kalır, çünkü ham pencerelerde canlı); AC-9 gerçek SweetAlert yapı testi (a), (b), (d) (yapıyı sabitler; değer iddiası
yok); AC-3, AC-12, AC-14, AC-15, AC-17, AC-18. **Düşen satırlar:** `:91`'in `mt-3`'ünün silinmesi (silinirse paket pencerelerinde düğme
12 -> 22 olur, görünüş değişir); `:6395`, `:6364-6368`, `:6357-6360` değişiklikleri; `--diten-dialog-gap` değişkeni ve HEDEF_PX; gövde
kenarı, gövde gizliyken ilk satır ve etiketsiz kutu kuralları; O-2 (b) 14 px uygulaması ve O-7 (kısayol listesi zaten paketle aynı
12'dedir); AC-1, AC-2, AC-4…AC-7, AC-9 (c), AC-10, AC-13, AC-16, AC-26; SB-1…SB-8, SB-10, SB-11, SB-13, SB-18 (SB-12 AC-9 (a) için
kalır). AC-11 dar AC-27'ye (SB-9, SB-12), AC-13 dar AC-28'e (V1, V3, V4; taban ve iş, 1440 px `tr` tek karşılaştırma) iner; kanıt
seviyesi E3 kalır (çalışan arayüzde aynılık ölçülür); tahmin yaklaşık 1 saat. **"Değişiklik varsa söyle"nin cevabı (bugün kalan farklar):** paket pencerelerinde düğme üstü 12, ham
pencerelerde 22; açıklama son satırsa 20; başlık -> ilk satır 12, ama açıklamasız etiketli pencerelerde 26; Neden kutulu pencerede
açıklama -> etiket 22, el yazısı çok alanlı pencerelerde 14; etiketsiz kutu gövdeye 0 ya da 8 ile yapışık. Bu senaryoda bunlar olduğu
gibi kalır. DL-2 bu senaryodan etkilenmez (O-5'te ayrıca kabul edildi).

**XMC-001 (`.antigravity/rules/cross-module-change-consent.md:44-45`: paylaşılan bileşen "her zaman sorulur").**

| # | Alan / dosya | Sahip alan / modül | Ne değişir | Karar |
|---|---|---|---|---|
| X-1 | `_GlobalConfirmation.cshtml`, `backbone-custom.css` (onay penceresi bloğu ve DL-2 kuralları) ve testleri | platform-shared-services / MOD-0286 (sahip K3) | boşluk ve simge payı; etkilenen: iki kabuktaki bütün onay pencereleri ve simgeli Select2 alanları | **izin verildi** — sahip, 2026-12-28, sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28 («Tamam, yapsın, sıkıntı yok. Onay veriyorum.») ve O-5 için ek kayıt 01 `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-ek-01-2026-12-29.md`, bölüm 1 («Ekle.»); push / PR / ana dala alma hariç; ölçü O-6 ve O-6b ile 24 (sahip, 2026-12-29) |
| X-1b | `shared/diten-shortcuts.js:260` | platform-shared-services / MOD-0286 | `mt-3` | **izin verildi** — karar: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-7); dosya izni: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`diten-shortcuts.js`; «Evet, beşine de»); push / PR / ana dala alma hariç |
| X-1c | `_GlobalConfirmation.cshtml` `window.showConfirm` (DL-3, davranış) | platform-shared-services / MOD-0286 | isteğe bağlı `keepOpenUntilDone`; Toplantı ve Çalışan dosyaları bu dilimde değişmez, seçeneği kendi paketlerinde kullanır | **izin verildi** — karar: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (O-8); dosya izni: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-29 (`_GlobalConfirmation.cshtml` yeni kapsam; «Evet, beşine de»); push / PR / ana dala alma hariç |
| X-2 | Paketi kullanan modüllerin pencereleri (215 + 9 dosya; 215 iki `showConfirm` biçimiyle, ek kayıt 01; MOD-0021 denetim gizleme penceresi dahil), 5 paketsiz ham pencere, simgeli Select2 kullanan formlar | ilgili modüller | **hiçbir dosyaları değişmez**; görünüş ortak dosyadan değişir: paylar HEDEF'e çıkar (O-6), ham pencerelerde düğme payı 22 -> HEDEF, Neden kutulu pencerede açıklama -> etiket 22 -> 14 (O-2 b), doğrulamada simgeli Select2 metni simgenin önünde kalır | ayrı izin gerekmez (yazar okuması; CT teyit etti (2026-12-29)): XMC-001 §1 başka modülün dosyasını değiştirmeyi sorar; paylaşılan bileşen değişikliği X-1'de soruldu (sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu06-owner-decisions-2026-12-29.md`, satır 2026-12-28); bütün modüllerin etkilendiğinin soruda bilindiği yazar okumasıdır |
| X-3 | `backbone-custom.css:7599-7600` | MOD-0024 (kişi / pozisyon seçicisi bloğu) | bu pakette değişmez | — (FU04 X-7) |

XMC sayısı: başka modülün değişen dosyası 0; MOD-0286'nın kendi iki paylaşılan dosyası ve testleri (X-1), üçüncü dosyası (X-1b, O-7 evet); DL-3'te yalnız parçanın davranışı (X-1c, O-8).
