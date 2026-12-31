---
id: MOD-0286-FU07
name: Shared status screens and notification card
slug: shared-status-screens
domain: platform-shared-services
service: Diten.Platform
shell: none
golden_reference: none
entity_base: GlobalEntity
status: draft
approval_status: pending
risk: "HIGH — (1) ilk onay: CT-APR-01 ilk onayı her zaman HIGH sayar (`scripts/pack_approval.py:296-299`); (2) yetki ve durum ekranları değişir: gövdesiz 403 menüye girer (UAS-001), menülü 404/500 yalnız menülü hâlin koşullarında açılır (Owned Objects 3) ve düzen çökerse menüsüze döner; S4 oturum ekranında yalnız simge, başlık, metin ve tek düğme değişir, düğmenin hedefi Auth modülünün kararıdır (Auth sahibiyle ayrı iş, X-10); (3) UAS-001 güvencesi yalnız gövdesiz 403 içindir: vekil üzerinden gelen 401/403 gezinmesi (`TenantShellProxyResponse.cs:27-30`, 10 denetleyici) bugünkü gibi `/Error/NotAuthorized`'a yönlenir (O-9, FU07-T2); (4) paylaşılan dosyalar: `backbone-custom.css` (iki kabuk; `.diten-access-denied` seçicisi Görev Merkezi'nin `.wcn-system-page` kuralıyla ortak), `_GlobalNotification.cshtml` (bütün bildirimler), `dt-defaults.js` (bütün listeler), `_AccessDenied.cshtml` (188 görünümde 195 çağrı), `SharedResource` 7 dil; (5) başka modül etiketli dosyalar: `HomeController.cs` ve durum sayfaları MOD-0018-FU9 (FE-A-core), `NotAuthorized.cshtml` ve `ErrorController.cs` MOD-0029-FU04C (Controlled Documents vekil yolu) etiketi taşır (XMC-001, O-7 açık); (6) servis, endpoint, izin, Gateway, veri yok; her dilim tek commit'le geri alınır."
author: GMG-ERP
owner: K3
branch: feature/pss/mod-0286-fu07-shared-status-screens
started: 2026-12-28
target: 2027-01-17
form_field_count: 0
slice: "Dört dilim. DL-1 (çekirdek): ortak durum kartı parçası, modeli, stili ve davranış betiği (`shared/diten-state.js`), `_AccessDenied.cshtml`'in bu kartı çizmesi (menü içinde, iki düğme), `.diten-access-denied` seçicisinin Görev Merkezi kuralından ayrılması, yeni metin anahtarları. DL-2 (DL-1'e dayanır): `Home/Status` (401/403/404/5xx), `Home/Error` ve X-3 izniyle `Error/NotAuthorized` — menülü hâl yalnız Owned Objects 3'ün koşullarında, düzen çökerse menüsüz, metinler denetleyiciden modelle, S4'te tek düğme (hedefi Auth sahibiyle ayrı iş, X-10), Yeniden Dene form göndermez, hata numarası yalnız iz kimliği. DL-3 (bağımsız; tek başına birleşebilir): bildirim beyaz kart + renkli simge; masaüstünde üst çubuğun altı, telefonda ekranın altı (bildirim yeri isteğinin birinci maddesi); `ErrorOccurred` yeni genel hata metni 7 dilde (O-3 kapandı). DL-4 (DL-1'e dayanır, FU05'ten sonra): tabloda boş liste kartı (yalnız etkin arama ve süzgeç yokken), sayfanın kendi Ekle düğmesi yalnız varsa; sonuç yok (S6b) ve yüklenemedi (S6c) kartları (O-1/O-2 kapandı). Yeni izin, endpoint, entity, Ocelot rotası yok; donuk `_Layout.cshtml` ve iki kabuk layout'u değişmez."
---

# MOD-0286-FU07 - Shared status screens and notification card (ortak durum ekranları ve bildirim kartı)

> **Taslak, rev 12, 2026-12-29. Onaylı değil; sürüm onayı, kod başlangıcı ve iki başka modül etiketli dosya grubunun izni ayrıca
> sorulur.** rev 12 — f39806b6 incelemesi F-1…F-5 (rev 11 üzerine; kayıt
> `docs/records/reviews/MOD-0286-FU07/2026-12-29-f39806b6.md`; "Değişiklik notu (revizyon 12)").
> rev 11 — aefdfaca incelemesi F-1…F-4 ve CT · 4Modul isteği (rev 10 üzerine; kayıt
> `docs/records/reviews/MOD-0286-FU07/2026-12-29-aefdfaca.md`; "Değişiklik notu (revizyon 11)").
> rev 10 — 81628e86 incelemesi F-1…F-7 (rev 09 üzerine; kayıt
> `docs/records/reviews/MOD-0286-FU07/2026-12-29-81628e86.md`; "Değişiklik notu (revizyon 10)"). Ek karar kaydı:
> `docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-ek-01-2026-12-29.md` (ana kaydın commit'ten sonra bir kez düzenlendiğini bildirir).
> rev 09 — sahip karar kaydına geçiş; 5756dd1f incelemesi F-1…F-5 (rev 08 üzerine; kayıt
> `docs/records/reviews/MOD-0286-FU07/2026-12-29-5756dd1f.md`; "Değişiklik notu (revizyon 09)"). Sahip sözlerinin tek dayanağı
> sahip karar kaydıdır: `docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-2026-12-29.md`.
> rev 08 — 58ab3738 incelemesi F-1…F-5; içerik ve kapsam değişmedi (rev 07 üzerine; kayıt
> `docs/records/reviews/MOD-0286-FU07/2026-12-29-58ab3738.md`; "Değişiklik notu (revizyon 08)").
> rev 07 — 62d3da65 incelemesi F-1…F-6: rev 06'nın (sha256 `62d3da65…c9f9c9`) bağımsız incelemesinin
> bulgularını işler ("Değişiklik notu (revizyon 07)"; kayıt `docs/records/reviews/MOD-0286-FU07/2026-12-29-62d3da65.md`).
> rev 06 — 24cf5ecc incelemesi (KOŞULLU) F-1…F-10: rev 05'in (sha256 `24cf5ecc…c33ef3`) bağımsız
> incelemesinin bulgularını işler ("Değişiklik notu (revizyon 06)"; kayıt `docs/records/reviews/MOD-0286-FU07/2026-12-29-24cf5ecc.md`).
> rev 05 — O-3 kapandı (yeni genel hata metni), ErrorOccurred ayrımı: sahibin O-3 kararını, `ErrorOccurred` kullanımlarının
> sınıflı ölçümünü (`origin/main` `c47c22d7f`) ve yükleme hatası sınıfı için ayrı anahtar önerisini işler ("Değişiklik notu (revizyon 05)").
> rev 04, rev 03'ün üzerine yalnız FU07-T7 metnini depo dışı kayda taşır ("Değişiklik notu (revizyon 04)"). rev 03, rev 02'nin (sha256 `ec4ce6d5…61d14`) bağımsız incelemesi tur 2'nin (UYGUN; F-1…F-16 kapandı;
> 6 düşük, G-1…G-6) bulgularını CT kararlarıyla işler ("Değişiklik notu (revizyon 03)"). rev 02, rev 01'in (sha256 `90c877f8…7da8a`) bağımsız incelemesi tur 1'in (UYGUN DEĞİL; 1 engel, 8 orta,
> 7 düşük; F-1…F-16) bulgularını, CT'nin teknik kararlarını ve CT · 4Modul'ün ek isteklerini işler; kapanışlar
> "Değişiklik notu (revizyon 02)" tablosunda. Yazar: module-pack-author · model Opus 5.5 · yazan hesap GMG-ERP. İş: "Ortak durum
> ekranları ve bildirimin yeni görünüşü" (planda) ve bildirim yeri isteğinin birinci maddesi (bildirimin yeri; bu işe taşındı). O isteğin ikinci
> maddesi (telefonda arama kutusu) bu pakette **yoktur**. İş kayıtları ana dalda değil;
> bu paket onlara numara ya da commit atfı vermez. Sahip sözlerinin dayanağı karar kaydıdır.
>
> **Tasarım kaynakları** (depo dışında; yalnız adıyla anılır; sha256: çizim ve çizim notu için ilk 16 hane, metin listesi için tam özet).
> Bağlayıcı kaynak sahip karar kaydıdır (`docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-2026-12-29.md`); bu tablodakiler ayrıntı kaynağıdır:
>
> | Kaynak | Ne | sha256 |
> |---|---|---|
> | `durum-ekranlari.html` | tıklanabilir çizim (tarayıcıda açılır); görünüş A, simgeler, düğme simgeleri, tonlar, ölçüler, bildirimin yeri | `e09a6413cb430d83` |
> | `durum-ekranlari-cizim-notu.md` | çizim notu; yalnız ayrıntı kaynağı ("Sahibin kararları" bölümü bağlayıcı değildir; bağlayıcı olan karar kaydıdır) | `85346a9918080668` |
> | `durum-ekranlari-metinler-7dil.md` (durum ekranı metin listesi; CT · 4Modul, 2026-12-29) | görünen bütün metinler 7 dilde; **çeviriler anadili olan biri tarafından okunmadı** (O-8, AC-30). Dosya bildirim hata metnini "önerilen" diye anar; sahip O-3 ile bildirim hata metnini onayladı (2026-12-29) | `2b6f21c3f387db7f8ff5050be232f99e657baaf4ebf7fe513eaf86b16e1208c3` (tam özet) |
>
> Çelişkide sıra: sahibin sözü (karar kaydı) > çizim > çizim notu (ayrıntı) > durum ekranı metin listesi > bu paketin önerisi.
> Güvenlik ya da kod gerçeği çizimden ayrılmayı gerektirdiğinde ayrılık adıyla yazılır.
>
> Ölçüm tabanı: `origin/main` `cdb3af677` (temiz ağaç; `git grep`, `sed -n`, salt okunur Python). Çizim HTML'inin gömülü stil ve
> betiği salt okunur okundu. Derleme, test ve tarayıcı koşusu yapılmadı; piksel değerleri CSS okumasıdır.
>
> DCP-002 (2026-12-28, `cdb3af677`): `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0286-FU07 --name "Shared status screens and notification card" --parent MOD-0286`
> -> çıkış 0 (rev 01 ve rev 02'de koşuldu). Registry satırı bugün MOD-0286-FU01 satırının hemen altındadır; birleşmede yeri
> Dependencies "Registry satırı" maddesindedir (F-15). FU02, FU04, FU05 ve FU06 kendi dallarında (main'de değil); FU03 numarası CT
> kararıyla ayrı bir aday dilime ayrıldı (MOD-0286-FU06 paketindeki not); bu paket FU07'dir.
>
> Künye değerleri ana paketin ve FU06'nın gerekçesini izler: `service: Diten.Platform` alanın ev sahibidir, servis kodu değişmez, yalnız
> `frontend/Diten.Web` değişir. `shell: none` — paket bir modül sayfası değildir; durum sayfaları kullanıcı türüne göre iki kabuktan
> birini **ya da** menüsüz hâli seçer (Layout & Shell Contract iki layout adını açıkça yazar). `golden_reference: none` — paket DataTable
> sayfası sahibi değildir, `data_mode` yoktur (DL-4 ortak liste yardımcısına yazar, bir liste ekranına değil). `entity_base: GlobalEntity`
> — entity yok; ana paketteki en dar doğru değer.

## Değişiklik notu (revizyon 02)

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ENGEL | Kabul, kodla doğrulandı (S4 "Giriş Yap"ında döngü bulgusu). rev 02'de pakete bir çözüm yazılmıştı; rev 10'da (81628e86 incelemesi F-2) çözümün ayrıntısı açık depodan çıktı: S4 düğmesinin hedefi Auth modülünün kararıdır, Auth sahibiyle ayrı iş (X-10). Ekran düzeyindeki ölçüt kalır: S4 kendiliğinden başka adrese gitmez, `returnUrl` taşımaz ve "Giriş Yap"a basan kullanıcı S4'e geri dönmez (AC-15, AC-22, SB-13b). |
| F-2 | ORTA | Kabul, kodla doğrulandı: ripple kapalıyken Notyf rengi karta satır içi yazar (`notificationElem.style.background = mainColor`); `success` ve `error` varsayılan türleri `backgroundColor` taşır (`DEFAULT_OPTIONS`, `#3dc763`, `#ed3d3d`); simge rengi de aynı renge düşer. Gereksinim: dört türde `background` ve `backgroundColor` boş, kartta satır içi zemin yok (Owned Objects 7, AC-26, SB-16b). |
| F-3 | ORTA | Kabul. Ölçüm (Owned Objects 5): **metinler denetleyicide `IStringLocalizer<SharedResource>` ile çözülür ve modelle gelir; menüsüz görünüm hiçbir servis enjekte etmez.** Menüsüz geri dönüş hata yolunun son basamağıdır; görünümde bir enjeksiyon (yerelleştirici dahil) o basamağı bir servise bağlar. Denetleyicide çözülen metin hem kabuklu hem menüsüz hâle aynı modelle gider. AC-7 ve AC-17 artık çelişmez. |
| F-4 | ORTA | Kabul. "Geri", "Kopyala" ve "Yeniden Dene" davranışı yeni `wwwroot/assets/js/shared/diten-state.js`'tedir; dosyayı `_StatePanel.cshtml` kendisi yükler (`<script defer>`, satır içi betik yok), böylece kabuklar değişmeden `_AccessDenied` içinde de çalışır. DL-1 testi `tests/state-panel.test.js` bu betiği jsdom'da koşar (AC-20 DL-1'e taşındı). |
| F-5 | ORTA | Kabul, kodla doğrulandı: yeniden çalıştırma her gövdesiz 4xx/5xx'te koşar (`Program.cs:290-292`); eksik bir dosya ya da AJAX isteği de bugün tam sayfa alır. CT kararı: **menülü hâl yalnız belge gezinmesinde** (`Sec-Fetch-Mode: navigate`; başlık yoksa `X-Requested-With` değil ve `Accept` `text/html` içerir — `TenantShellProxyResponse.IsNavigation`, `:42-57`, değiştirilmeden çağrılır). AJAX ve dosya istekleri menüsüz kalır. AC-10, SB-6b. |
| F-6 | ORTA | Kabul, kodla doğrulandı: `.diten-access-denied` Görev Merkezi'nin `.wcn-system-page` kuralıyla aynı seçicide (`backbone-custom.css:6692-6703`). DL-1 `.diten-access-denied`'ı o seçicilerden çıkarır; `.wcn-system-page` bildirimleri bayt bayt aynı kalır (AC-4b, X-8). |
| F-7 | ORTA | Kabul, kodla doğrulandı: "MOD-0029-FU04C" Controlled Documents (MOD-0029) vekil yolunun etiketidir (`DocumentManagementControlledDocumentsController.cs:499` ve sekiz DocumentManagement denetleyicisi daha, `ErrorController.cs:6`, `TenantShellProxyResponse.cs:7`, `diten-unauthorized.js:2`). X-3 ve O-7 düzeltildi; MOD-0018-FU9 uyumsuzluğu ayrıca yazıldı. İkisi açık madde, sahibe (gerekirse Beste'ye) sorulur; CT kaydı tek başına sahiplik belirlemez. |
| F-8 | ORTA | Kabul. Sabotaj tablosuna "AC" sütunu eklendi; AC-5, AC-8, AC-14, AC-15, AC-19, AC-21, AC-31 ve yeni AC-4b, AC-10, AC-34'ün adlı sabotajı var. Ölçüm AC'leri (AC-6, AC-22, AC-23, AC-24, AC-25, AC-28, AC-32, AC-33) Test Expectations'ta "ölçüm AC'si — sabotaj yok, kanıt kayıt" diye ayrı satırda. |
| F-9 | ORTA | CT kararı: O-9 kapsam dışı kalır. Risk, Module Summary ve Failure Path'te açıkça: güvence yalnız gövdesiz 403 içindir. CT · 4Modul'ün istediği satır Module Summary'de aynen. |
| F-10 | DÜŞÜK | Kabul, kodla doğrulandı. Ayrıntı rev 10'da açık depodan çıktı (81628e86 incelemesi F-2). Paket hangi kullanıcıların durum sayfasına ulaştığını değiştirmez; menüsüz kural savunma olarak kalır (Owned Objects 3). |
| F-11 | DÜŞÜK | Kabul. AC-16'nın sahte `IPermissionSnapshot`'ı DI çözümünde (kurucuda) hata atar ve oturum `tenant_user`'dır; platform kabuğu için ayrı durum. |
| F-12 | DÜŞÜK | Kabul. Çizimden eklenenler (Owned Objects 1): sayfa düzeyinde `h1.h4` (tek başlık), tabloda `h2.h5` ve `.card` olmayan kart (`bare`), düğme simgeleri (`bx-home-alt`, `bx-left-arrow-alt`, `bx-refresh`, `bx-log-in`, `bx-plus`, `bx-filter-alt`), sağdan solda `bx-log-in` / `bx-log-in-circle` aynalanır, tonlar (S1/S2/S4/S6/S6b `primary`, S3 `danger`, S5/S6c `warning`), bildirim kartında `danger` için `role="alert"`, ötekiler `role="status"`. |
| F-13 | DÜŞÜK | Kabul. es dosyası çoğunlukla "usted" (ölçüm: 19 / 2); `AccessDeniedTitle` ve `AccessDeniedMessage` es "tú"dur; ikisi de "usted"e iner (Localization). Kodda noktalama silinmez: kart başlığı için noktasız yeni `ListLoadFailedTitle` anahtarı; `DtLoadFailed` değişmez. |
| F-14 | DÜŞÜK | Kabul. Sunucu tarafı uçlar `recordsTotal`'ı süzgeçli sayı olarak döndürebilir; S6 ("Henüz kayıt yok" + Ekle) yalnız etkin arama ve süzgeç yokken; aksi hâlde S6b (O-1 hayırsa bugünkü `zeroRecords` metni). AC-34, SB-23. |
| F-15 | DÜŞÜK | Kabul. Registry satırının birleşmedeki yeri ve `SharedResource` için tek yazar sırası Dependencies'e yazıldı; registry satırına yer notu eklendi. |
| F-16 | DÜŞÜK | Kabul; rev 02'nin eklediği işlerle tahmin 29,75 -> 34,25 saat (O-1/O-2 evet ile 35,75); 10 Ocak değerlendirmesi güncellendi (DL-3 tek başına). |
| CT · 4Modul (1) | CT · 4Modul | DL-3 tek başına yapılıp birleştirilebilir; öteki dilimler, O-7 ve O-9 onu bekletmez (Dependencies, Teslim dilimleri). |
| CT · 4Modul (2) | CT · 4Modul | O-1, O-2, O-3 sahibe tasarım sohbetinde soruldu, yanıt bekleniyor; rev 01'deki "sahibe sorulmadı" notu düzeltildi. |
| CT · 4Modul (3) | CT · 4Modul | O-7 yeniden yazıldı: MOD-0029-FU04C = Controlled Documents vekil yolu; MOD-0018-FU9 uyumsuzluğu ayrı; ikisi açık madde. |

## Değişiklik notu (revizyon 03)

| Kaynak | Düzey | Kapanış |
|---|---|---|
| G-1 | DÜŞÜK | Kabul, ölçüldü: 6 görünüm `_AccessDenied`'ı gizli bir kapta çizer ve betikle açar (`hidden` kap): `SupplyChain/Carriers/Index.cshtml:32`, `Claims/Index.cshtml:41`, `Loads/Index.cshtml:32`, `Shipments/Index.cshtml:48`, `CapacityPlans/Details.cshtml:99`, `SandopPlans/Details.cshtml:84`; bu sayfaların kendi başlığı vardır (ör. `Carriers/Index.cshtml:25` `h5`). CT kararı: `diten-state.js` tek sefer bağlanır (`window.__ditenStateBound` bayrağı; AC-20, SB-3e) ve `_AccessDenied`'ın çizdiği kartın başlığı `h2.h4`'tür (gizli çizilen kart sayfadaki ikinci `h1` olmaz). Parça kapsayıcının gizli olduğunu bilemez; kural bu yüzden `_AccessDenied`'ın bütün çağrılarına uygulanır (bugün `h5`, sayfada `h1` yok; `h2` bugünden kötü değildir). Durum sayfaları (S1–S5, tek başlık) `h1.h4` kalır. Altı sayfa Implementation Notes 8'de ölçüm notudur; dosyaları değişmez. |
| G-2 | DÜŞÜK | Kabul. AC-17'nin tek istisnası S4 dalıdır: S4 düğmesi form olursa sahtecilik koruma alanı (`@Html.AntiForgeryToken()`) yalnız S4 dalında olur; son geri dönüş menüsüz S3'tür ve S3 yolu bu alanı üretmez (rev 10'da form ayrıntısı çıktı; düğmenin hedefi X-10). |
| G-3 | DÜŞÜK | Kabul. Dependencies'e `TenantShellProxyResponse.IsNavigation` bağımlılığı (MOD-0029-FU04C etiketli dosya) yazıldı. Menülü hâle dördüncü koşul eklendi: `Sec-Fetch-Dest` varsa `document` olmalı; `iframe` içindeki gezinme (`Sec-Fetch-Mode: navigate`, `Sec-Fetch-Dest: iframe`) menüsüz kalır. AC-10'a durum, SB-6c sabotajı. |
| G-4 | DÜŞÜK | Kabul, ölçüldü: `tests/wcn-empty-card-and-history-badge.test.js:156` yalnız `.wcn-empty, .wcn-system-page` kuralını okur; `.diten-access-denied`'ın seçici listesine geri eklenmesini görmez. SB-3b'nin kırmızı sütunu yalnız (a). |
| G-5 | DÜŞÜK | Kabul. SB-21b ikiye ayrıldı: SB-21b (başlıkta `DtLoadFailed` kullanılır), SB-21c (kodda noktalama silinir). Test her anahtara ayrı sahte değer verir (AC-31). |
| G-6 | DÜŞÜK | Kabul. Sayfada süzgeç formu yoksa ve arama boşsa S6; düğmesiz nötr S6b yalnız form var ama tanınmıyorsa. AC-34'e durum, SB-23b. |

## Değişiklik notu (revizyon 04)

| Kaynak | Düzey | Kapanış |
|---|---|---|
| CT | — | FU07-T7 metni depo dışı kayda taşındı; ilgili cümleler pakette nötr yazıldı. Bu paketin davranışı, kabul ölçütleri, sabotajlar ve tahmin değişmedi. |

## Değişiklik notu (revizyon 05)

rev 05 — O-3 kapandı (yeni genel hata metni), ErrorOccurred ayrımı.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| Sahip (CT · 4Modul aktarımı, 2026-12-29) | karar | O-3 kapandı. Sahibin sözü: **«Yenisi olsun».** `ErrorOccurred` değeri 7 dilde durum ekranı metin listesindeki genel hata yazısına geçer (bu metin sahip onaylıdır: O-3, 2026-12-29); metinler Localization bölümünde, "ErrorOccurred: yeni değer (O-3)" tablosunda. Değişiklik DL-3'tedir; çağıranlar değişmez. |
| CT · 4Modul | ölçüm isteği | `ErrorOccurred` kullanımları `origin/main` `c47c22d7f`'de yeniden sayıldı ve sınıflandı (Localization, "ErrorOccurred kullanımı: ölçüm ve sınıflar"). 4Modul'ün sayısı 556 dosya / 1062 yerdi; bu ölçüm 581 dosya / 1087 satırdır (testler dahil); fark açıklanamadı, komut yazılıdır. |
| CT · 4Modul | öneri isteği | Yeni metnin tam uymadığı sınıf "yükleme başarısız" (b) sınıfıdır. Ayrı anahtar önerildi: var olan, 7 dilde bulunan ve kodda hiç kullanılmayan `FailedToLoadData`; çağıranların taşınması bu paketin işi değildir (FU07-T10, O-11). `.resx`'e yazılmadı. |
| CT · 4Modul | ölçüm isteği | Kendi `ErrorOccurred` kopyasını taşıyan sayfa kaynakları: 18 satır, 18 dosya (4Modul 21 diyordu). Bu paket onları değiştirmez (XMC-001; X-9, O-12, FU07-T9). |
| CT · 4Modul | ölçüm isteği | Eski metni bekleyen test: 0. Eski değeri sabit yazan test yoktur; değeri kaynaktan okuyan bir test yeni değerle de yeşil kalmalıdır (Test Expectations, "ErrorOccurred ve testler"). Yeni AC-35 ve SB-24 DL-3'e eklendi; tahmin +0,25 saat. |

## Değişiklik notu (revizyon 06)

rev 06 — 24cf5ecc incelemesi (KOŞULLU) F-1…F-10. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-24cf5ecc.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul. AC-28 satır numarasına ve sayıma dayanmaz: (1) DL-3'ün değişen dosya listesi yalnız Repo Scope dosyalarıdır; (2) destek ölçümü `git grep -h` ile satır numarasız, sıralı içerik karşılaştırmasıdır; `_GlobalNotification.cshtml` ve yeni `tests/toast-card.test.js` karşılaştırma dışındadır. rev 04'ten kalan `showToast(` sayımı aynı ölçüte geçti. |
| F-2 | ORTA | Kabul. Yeni AC-36 (ölçüm AC'si): `git diff -U1` yedi `SharedResource` dosyasında tam 7 parça, 7 çıkan ve 7 giren `<value>` satırı verir; her parçanın üst bağlamı `ErrorOccurred`'dır. Sabotajı SB-25 (`FailedToLoadData` bir dilde değişir). AC-35 bu iddia için AC-36'ya bağlandı. |
| F-3 | ORTA | Kabul. Ownership "Kapsam içi" DL-3 maddesi ve Owned Objects 7'ye (yeni "Genel hata metni" satırı) `ErrorOccurred` değerinin 7 `SharedResource` dosyasında değiştiği yazıldı; Dependencies "DL-3 tek başına" maddesi DL-3'ün ortak resx dosyalarına yazdığını ve F-15 tek yazar kuralının (PR'dan önce main alınır) DL-3 için de geçerli olduğunu söyler. |
| F-4 | DÜŞÜK | Kabul. resx sırası: DL-3, DL-1, DL-2, DL-4 ya da dilimlerin birleşme sırası. |
| F-5 | DÜŞÜK | Kabul. Eski değerin tam hâli testlerde 0 satır verir; noktasız tr parçası iki yorum satırında geçer. |
| F-6 | DÜŞÜK | Kabul. `Web.Tests`'teki dosya 3 satırdır ve değeri yerelleştiriciden okur; adı yazılmadan "değişmeden yeşil" listesine (g) eklendi. (f) sınıfının sunucuda çizilen yüzeyleri O-8 okumasına ve canlı gözleme dahil edildi. |
| F-7 | DÜŞÜK | Kabul. Sınıflama betiğinin adı ve sha256'sı yazıldı (CT · Destek kanıt klasörü, depo dışı); ölçüt bir cümleyle özetlendi. |
| F-8 | DÜŞÜK | Kabul. "PascalCase" atfı kaldırıldı; dayanak `localization-standard.md` §3A ve `dynamic-localization-standard.md:87`. |
| F-9 | DÜŞÜK | Kabul. Bağlayıcı kaynaklar tablosuna durum ekranı metin listesi (CT · 4Modul, 2026-12-29), tam sha256'sıyla eklendi. |
| F-10 | DÜŞÜK | Kabul. O-11 ikiye bölündü: O-11a (anahtar; öneri `FailedToLoadData`), O-11b (değer; öneri tr metni; öteki 6 dil için yazar önerisi: l10n-agent taslağı durum ekranı metin listesine eklenir ve sahibe onaylatılır; yazımı MOD-0286, ayrı iş, FU07-T10); soru CT · Destek sahip mesajında, 2026-12-29. |
| Sahip (CT · 4Modul aktarımı, 2026-12-29) | karar | sahip O-11 evet, O-12 hayır (2026-12-29). Sahibin sözü: «6 sorunun hepsinde önerdiğin gibi olsun.» (kayıttaki sözün ilk cümlesi) O-11a ve O-11b kapandı (anahtar `FailedToLoadData` (ad: yazar önerisi), tr değeri «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.»; öteki 6 dil sahip kararı değil, rev 07'de yazar önerisi olarak düzeltildi, değer yazımı FU07-T10); O-12 kapandı (hayır; FU07-T9 ayrı iş). Yeni "Ortak dosya izinleri" tablosu eklendi. |

Davranış değişmedi; tahmin değişmedi (35,5 saat): AC-36 bir komut ve kayıttır, SB-25 aynı komutla koşar.

## Değişiklik notu (revizyon 12)

rev 12 — f39806b6 incelemesi (KOŞULLU) F-1…F-5. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-f39806b6.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul. Sahip satırı: "ortak dosyaya dokunmadan güvenilir biçimde yapılamıyor"; düğme "süzgeç panelindeki Sıfırla" (ekran tablosu, Owned Objects 2, Localization da). |
| F-2 | ORTA | Kabul. AC-31 düğme metnini `Reset` sahte değeriyle tam eşitlikle sınar; yeni SB-21h; DL-4 test +0,25 saat. |
| F-3 | DÜŞÜK | Kabul. Ret kanıtına `handle.appliedFilters` erişicisi (`:1350`) yolu eklendi; ölçümle düzeltildi: süzgeç denetimleri eski kalır, sayaç her çizimde yenilenir (`:1147`), "Görünümü Kaydet" ölçülmedi. Varsayılan kimlik bağımlılığı seçilen yol için de yazıldı. |
| F-4 | DÜŞÜK | Kabul. "S4 düğmesinin hedefine bağlı kod". |
| F-5 | DÜŞÜK | Kabul. «Filtreleri Temizle» paketin O-1 önerisindeki ad; sahibe sorulan soruda yok (karar kaydı, satır 19). |

Tahmin 37,25 saat (+0,25).

## Değişiklik notu (revizyon 11)

rev 11 — aefdfaca incelemesi (UYGUN; dört düşük) F-1…F-4 ve CT · 4Modul isteği. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-aefdfaca.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| CT · 4Modul (2026-12-29) | CT kararı | S6b düğmesinin adı yaptığı işe uyar. Ölçüldü: yalnız süzgeci ve aramayı temizleyen yol DataTables API'si ve `createList` yüzeyiyle kurulamıyor (uygulanan süzgeç `createList`'in içinde özel; `handle` süzgeç yazan işlev vermez). Seçilen yol: düğme «Sıfırla» (var olan `Reset` anahtarı) ve bugünkü tam sıfırlamayı çağırır (Owned Objects 8, "S6b düğmesinin yolu"; kaynak etiketi "CT kararı (CT · 4Modul, 2026-12-29)"). `ListClearFilters` yeni anahtarı kalktı. AC-31'in ölçütü bugünkü tam sıfırlamadır (süzgeç, arama, sıralama, `draw`, odak); yeni SB-21f (yalnız arama temizlenir). |
| F-1 | DÜŞÜK | Kabul. `filters.resetBtn` koşulu çıktı; düğme yalnız `#btnFilterReset` varken çizilir. Varsayılan dışı kimlikli sayfada (ör. `pvgResetFilter`) S6b düğmesiz kalır; AC-31 kurgu i bunu ölçer, sabotajı SB-21g. |
| F-2 | DÜŞÜK | Kabul. Tahmin satır satır yeniden hesaplandı: DL-2 15,5 -> 14,5 (S4 hedefi X-10'a gitti), DL-4 8,75 -> 9,75 (odak, kurgu ii, SB-21d…SB-21g); toplam 37 saat. |
| F-3 | DÜŞÜK | Kabul. rev 06 notunun sahip satırında anahtar adı "(ad: yazar önerisi)" diye işaretlendi; notun anlamı değişmedi. |
| F-4 | DÜŞÜK | Kabul. Authorization Convention'daki satır ekran düzeyine indi: durum sayfaları oturumsuz da açılır; neden ve yetki filtresi anlatımı çıktı. AC-13'teki öznitelik adı da çıktı. |
| CT (açık depo) | — | Yalnız yerelde duran commit kimlikleri çıktı ("rev NN" yazıldı); iş kaydı numaraları çıktı, işler adıyla anılır. İnceleme kaydı adlarındaki sha önekleri ve dosya sha256 önekleri kaldı. |

Tahmin toplamı değişmedi (37 saat); dilimler arasında yeniden dağıldı.

## Değişiklik notu (revizyon 10)

rev 10 — 81628e86 incelemesi F-1…F-7. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-81628e86.md`. Ek karar kaydı
`docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-ek-01-2026-12-29.md` okundu: ana kayıt commit'ten sonra bir kez düzenlendi;
paket sözleri ana kayıttan almayı sürdürür.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul. AC-31'in S6b yarısı "Filtreleri Temizle" davranışını yazar. Davranış CT kararıdır (CT · 4Modul, 2026-12-29; sahip kararı değildir): süzgeç ve arama sıfırlanır, liste yeniden yüklenir, odak arama kutusuna döner; bugünkü sıfırlama farklıysa bugünkü geçerlidir. Kodda ölçüldü (Owned Objects 2): düğme sayfanın sıfırlama düğmesine `click` verir; ortak nokta `createList` sıfırlama işleyicisidir (`diten-datatable.js:1168-1175`); temel hâl sütunları ve sıralamayı da sıfırlar (bugünkü geçerli); tablo `draw` ile yeniden yüklenir; bugünkü sıfırlama odağı taşımaz, odak S6b düğmesinin işidir. Yeni SB-21d (sıfırlama çağrılmaz) ve SB-21e (odak). SB-21c'nin kırmızı kurgusu AC-31'de: sahte değerler noktayla biter, başlık tam eşitlikle sınanır. |
| F-2 | ORTA | Kabul. Giriş ve oturum davranışının ayrıntısı paketten çıktı; ilgili satırlar ekran ve metin düzeyinde yazıldı. S4: simge, başlık, açıklama, tek düğme; düğmenin hedefi Auth modülünün kararıdır, Auth sahibiyle ayrı iş (yeni X-10; DL-2 ön koşulu). Ölçütler ekran düzeyinde korundu (AC-15, AC-22, SB-13b, SB-13d, SB-13e); hedefin mekanizmasını sınayan SB-13c kaldırıldı. DL-2'nin kapsamı daraldı: S4 düğmesinin hedefi bu paketin tanımı değildir. |
| F-3 | DÜŞÜK | Kabul. O-4'te sahibe mal edilen söz yerine karar kaydındaki söz «Ulaşılamıyor olsun.»; menüyle ilgili kısım "yorum". Ekranlar bölümündeki kapsam dışı satırı karar kaydındaki sözlere dayandı («Girişi ellemiyoruz. Bu sonraki iş.», e-posta sözü); bakım ekranı yorumdur. |
| F-4 | DÜŞÜK | Kabul. İzin kapsamı karar kaydının "Sınır" paragrafına dayandı (sahip kararları maddesi, O-7); iş kaydı yalnız adıyla anılır. |
| F-5 | DÜŞÜK | Kabul. `FailedToLoadData` adı yazar önerisi diye ayrıldı; sahip kararı metnin var olan ve kullanılmayan bir anahtara yazılmasıdır. Alıntılardaki "5." ve "6." ön ekleri kalktı; yanıt alıntısı kayıttaki sözün ilk cümlesidir. |
| F-6 | DÜŞÜK | Kabul. CT · 4Modul alıntısı çıktı; kayıttaki "(ikinci soruya yanıt)" notu sahip kararları maddesine ve O-1/O-2 satırlarına eklendi. |
| F-7 | DÜŞÜK | Kabul. Ortak dosya izinleri paragrafına O-1/O-2 (2026-12-28) eklendi; tahmin başlığı "rev 09"; rev 09 notundaki SB-21c ifadesi düzeltildi. |

Tahmin değişmedi (37 saat).

## Değişiklik notu (revizyon 09)

rev 09 — sahip karar kaydına geçiş; 5756dd1f incelemesi F-1…F-5. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-5756dd1f.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1, F-2 | DÜŞÜK | Kabul. Eski çalışma kaydına verilen bütün atıflar ve yalnız yerelde duran iki commit paketten çıktı; eski notlardaki etiketler nötr yazıldı. Sahip sözlerinin dayanağı karar kaydıdır (`docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-2026-12-29.md`). Görünüş sözleri karar kaydından aynen alındı; kayıttaki üç yorum ("Oturumunuz kapandı" yazısı, bakım ekranı yok, bildirimin yeri) "yorum, sahip sözü değil; onay sorusunda sahibe gösterilecek" diye yazıldı. Çizim notu yalnız ayrıntı kaynağıdır; bağlayıcı kaynak karar kaydıdır. O-1/O-2 kapandı (karar kaydı); DL-4 kapsamı S6b/S6c ile genişledi, tahmin +1,5 saat. |
| F-3 | DÜŞÜK | Kabul. rev 08 notundaki "içerik ve kapsam değişmedi" ifadesinin düzeltmesi: davranış, dilim, sabotaj ve tahmin değişmedi; AC-25, DL-4 Repo Scope ve taban cümlesinde açıklama düzeyinde değişiklik oldu. |
| F-4 | DÜŞÜK | Kabul. Kaynak tablosunun başlığı tam özete uyduruldu; izin tablosundaki "metin listesi" kısa adı tam ada çevrildi. |
| F-5 | DÜŞÜK | Kabul. "Değer yazımı FU07-T10'dadır" cümlesi "yazar önerisi" diye etiketlendi; "bu paket `.resx`'e yazmaz" ifadesi "bu paket `FailedToLoadData` değerini yazmaz" diye daraltıldı. |

Düzeltme: rev 09'da DL-4'ün davranışı ve kapsamı değişti (S6b ve S6c zorunlu, AC-31 zorunlu, SB-21b koşulsuz; SB-21c zaten koşulsuzdu) ve tahmin 35,5'ten 37
saate çıktı. Öteki dilimlerin davranışı, sabotajları ve tahmini değişmedi.

## Değişiklik notu (revizyon 08)

rev 08 — 58ab3738 incelemesi F-1…F-5; içerik ve kapsam değişmedi. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-58ab3738.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | DÜŞÜK | Kabul. Depo dışındaki metin listesi her yerde "durum ekranı metin listesi" adıyla anılır ("metin dosyası" ve "sahip onaylı metin listesi" adları kalktı). Yalnız bildirim hata metni sahip onaylı diye anılır (O-3, 2026-12-29). Öteki 6 dil "durum ekranı metin listesine eklenir ve sahibe onaylatılır". |
| F-2 | DÜŞÜK | Kabul. Kaynak tablosunun metin listesi satırında tam sha256, "(tam özet)" notuyla. |
| F-3 | DÜŞÜK | Kabul. Değerin FU07-T10'da MOD-0286 tarafından yazılması ve çağıranların taşınması "yazar önerisi" diye ayrıldı (Sonuç ve O-11b); sorunun geçişle ilgili cümlesi aynen alıntılandı. |
| F-4 | DÜŞÜK | Kabul. Test Expectations'taki taban tanımının parantezi "taban kullanan bütün AC'ler". |
| F-5 | DÜŞÜK | Kabul. Repo Scope DL-4 maddesine 7 `SharedResource` dosyası yollarıyla eklendi; AC-25 DL-4 listesini anar. |

## Değişiklik notu (revizyon 07)

rev 07 — 62d3da65 incelemesi F-1…F-6. Kayıt: `docs/records/reviews/MOD-0286-FU07/2026-12-29-62d3da65.md`.

| Kaynak | Düzey | Kapanış |
|---|---|---|
| F-1 | ORTA | Kabul. AC-28 (1), AC-28 (2), AC-36 ve Test Expectations için taban tek cümle: taban = dala en son alınan main commit'i (`git merge-base HEAD origin/main`), PR'dan önce main alındıktan sonra yeniden ölçülür. "(ya da …)" seçenekleri kaldırıldı. |
| F-2 | ORTA | Kabul (rev 06'daki yanlış yazarındı). Sahip yalnız anahtarı ve tr metnini onayladı; öteki 6 dilin nasıl üretileceği sahip kararı değildir. Sahip kararları "Sonuç", ayrı anahtar paragrafı, FU07-T10, O-11b ve rev 06 notunun F-10 satırı buna göre yazıldı: Öteki 6 dil: yazar önerisi — l10n-agent taslak çeviri yapar, metin durum ekranı metin listesine eklenir ve sahibe onaylatılır; bu FU07-T10'un ön koşuludur (sahip kararı değildir). |
| F-3 | DÜŞÜK | Kabul. Kaynak tablosundaki iki satır aynı dosyaydı; tek satırda, 16 haneli özetle birleşti; dosyanın "önerilen" dediği bildirim hata metnini sahibin O-3 ile onayladığı yazıldı. |
| F-4 | DÜŞÜK | Kabul. Kanal yazıldı (soru: CT · Destek'in sahibe mesajı; yanıt CT · 4Modul aktarımı): sahip kararları maddesi ve O-11a. |
| F-5 | DÜŞÜK | Kabul. İzin tablosuna `_StatePanel.cshtml`, `StatePanelModel.cs`, `shared/diten-state.js` (DL-1, X-1) ve `StatusBare.cshtml` (DL-2, gerekirse) eklendi; "Var olan testler" satırının dilimi DL-1 (X-6). |
| F-6 | DÜŞÜK | Kabul. Repo Scope DL-2 maddesine S2–S5 anahtarları için 7 `SharedResource` dosyası eklendi; AC-25 DL-2 listesinin bu dosyaları içerdiğini söyler. |

Davranış ve tahmin değişmedi (35,5 saat).

## Sahip kararları ve izinleri — kaynak ve sınırı

- **Görünüş (2026-12-28; ekran tasarımı sohbeti).** Dayanak: sahip karar kaydı `docs/records/decisions/2026-12/pss-mod0286-fu07-owner-decisions-2026-12-29.md`, 2026-12-28 satırları. Sahibin sözleri
  aynen: görünüş seçimi «Görünüm A ile devam edelim.»; bulunamadı ve beklenmeyen hata «ikisi de menülü olsun. Ama kendi menülerini
  görüyor ya, menülü olsa daha hoş olur, evet.»; ulaşılamıyor «Ulaşılamıyor olsun.»; boş liste «Tabloda olsun. Boş liste olsun.»;
  bildirim «A kart, yani senin önerdiğin gibi yap. Benimkiler iyi değil. Seninkiler daha iyi.» Ayrıntı (simge, ton, ölçü) çizimde ve
  çizim notundadır; ikisi de ayrıntı kaynağıdır, bağlayıcı değildir.
  **Yorum, sahip sözü değil; onay sorusunda sahibe gösterilecek** (karar kaydı, "Söz olmayan, yorum olan yerler"): (1) oturum ekranındaki «Oturumunuz kapandı» yazısı; (2) bakım ekranı yok; (3) bildirimin yeri (bilgisayarda üst çubuğun altı, telefonda ekranın altı).
- **İzin verdiği:** metin ve görünüm kararları (karar kaydı, "Sınır": «Bu sözler metin ve görünüm kararıdır.»). Paketin yazılması isteği
  "Ortak durum ekranları ve bildirimin yeni görünüşü" işidir.
- **İzin vermediği:** kod, dosya izni, gönderme (push), PR, ana dala alma; paketin sürüm onayı (onay satırı); kod başlangıcı;
  `HomeController.cs` ve durum sayfalarının dosya izni (karar kaydı, "Sınır": «Hiçbiri kod ya da dosya izni değildir. Paketin
  değiştireceği ortak dosyalar için izin ayrıca sorulacak.»; O-7). Bunlar ayrıca sorulur.
- **Bildirimde genel hata yazısı (O-3; CT · 4Modul aktarımı, 2026-12-29).** Sahibin sözü: **«Yenisi olsun».** Yeni metin (tr):
  «İşlem tamamlanamadı. Yeniden deneyin; sürerse yöneticinize haber verin.» Kaynak: durum ekranı metin listesi; bu metin sahip onaylıdır (O-3,
  2026-12-29); 7 dilin metni Localization bölümündedir. Verdiği: `SharedResource` 7 dilde `ErrorOccurred`'ın yeni değeri (metin kararı, DL-3); dosyaya
  yazma izni onay satırına bağlıdır ("Ortak dosya izinleri" tablosu). İzin vermediği: sayfa kaynaklarındaki kopyaların ve çağıran kodun değişmesi (X-9, O-11a, O-11b, O-12).
- **Yükleme hatası metni ve sayfa kopyaları (O-11a, O-11b, O-12; soru: CT · Destek'in sahibe mesajı; yanıt CT · 4Modul aktarımı; 2026-12-29).** Sahibin sözü aynen:
  «6 sorunun hepsinde önerdiğin gibi olsun.» (kayıttaki sözün ilk cümlesi) Sorulan sorular aynen:
  - «FU07 O-11: Liste ya da sayfa yüklenemeyince ayrı bir metin gösterilsin mi: «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.»? Önerim evet. Bu metin, var olan ama kullanılmayan bir anahtara yazılır; geçiş ayrı bir iş olur.»
  - «FU07 O-12: Kendi hata metnini taşıyan 18 sayfa kopyası bu pakette yeni metne çekilsin mi? Önerim hayır. Bunu o sayfaların sahiplerine ayrı iş olarak soralım.»
  Sonuç: O-11 evet. Sahip kararı: ayrı metin gösterilir; tr değeri «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.»;
  metin var olan ve kullanılmayan bir anahtara yazılır. Anahtarın adı (`FailedToLoadData`) yazar önerisidir; soruda ad geçmez. Öteki 6 dil: yazar önerisi — l10n-agent taslak çeviri yapar, metin durum ekranı metin listesine eklenir ve sahibe onaylatılır; bu FU07-T10'un ön koşuludur (sahip kararı değildir). Sahibe sorulan soru geçiş için yalnız şunu söylüyordu: "Bu metin, var olan ama kullanılmayan bir anahtara yazılır; geçiş ayrı bir iş olur."
  Yazar önerisi (sahip kararı değil): değeri FU07-T10'da MOD-0286 yazar ve çağıranlar FU07-T10'da taşınır. O-12 hayır (FU07-T9 ayrı iş).
  İki karar da bu paketin dosyalarını değiştirmez; FU07-T9 ve FU07-T10 bu paketin kapsamı dışındadır.
- **Boş listenin "sonuç yok" ve "yüklenemedi" hâlleri (O-1, O-2; 2026-12-28; CT · Destek).** Dayanak: karar kaydının 2026-12-28 satırı.
  Soru aynen: «Boş liste: "Eşleşen kayıt yok" ve "liste yüklenemedi" hâlleri de kart görünümünde mi olsun? Önerim evet.» Sahibin
  yanıtı aynen: «1. ok / 2. ok» (ikinci soruya yanıt; karar kaydının notu). Tek önerili soruda «ok» önerinin kabulüdür.
  O-1 ve O-2 kapandı (evet): S6b ve S6c DL-4'ün zorunlu kapsamındadır (AC-31 zorunlu).

## Neden ayrı paket ve ana paketle ilişkisi

Ana paket (MOD-0286, `ready-for-dev`) sayfa kalıpları ve bildirim standardının sahibidir (`_GlobalNotification.cshtml:4`: "MOD-0286 (UI
Design System & Page Pattern Governance; formerly MOD-0013 modal/toast standard)"; `dt-defaults.js:2`). Bu paket durum ekranlarını tek ortak
parçaya indirir ve bildirimin görünüşünü değiştirir. Ana paket bayt bayt aynı kalır. Kardeş paketler: MOD-0286-FU04 (sayfa başlığı ve
Golden; `backbone-custom.css`), MOD-0286-FU05 (liste sayfa boyu; `dt-defaults.js`), MOD-0286-FU06 (onay penceresi boşluğu;
`_GlobalConfirmation.cshtml`, `backbone-custom.css`), MOD-0286-FU02 (kayıtlı görünüm). Çakışmalar ve sıra Dependencies'tedir.

## Module Summary

Bugün ürünün durum ekranları dağınıktır: üç kabuksuz sayfa (`Views/Home/Status.cshtml`, `Views/Shared/Error.cshtml`,
`Views/Shared/NotAuthorized.cshtml`) ayrı ayrı yazılmış, metinleri sabit ve karışık dillidir; 403 sayfası kullanıcıyı menüsünden çıkarır ve
"Giriş sayfasına dön" der; menü içindeki yetkisiz kartı (`_AccessDenied.cshtml`) düğmesizdir; bildirim renkli zeminde beyaz yazıdır ve
masaüstünde üst çubuğun sağ ucunu, telefonda tamamını örter. Bu paket hepsini görünüş A'ya getirir: beyaz kart, renkli yuvarlak simge,
Sneat başlığı (sayfada `h1.h4`, tabloda `h2.h5`), düz `p` açıklama, en çok iki düğme.

**UAS-001 güvencesinin sınırı (F-9).** Menünün korunması ve yönlendirme yapılmaması yalnız **gövdesiz 403** içindir (denetleyicinin ya da
`ShellAccessFilter`'ın döndüğü, `UseStatusCodePagesWithReExecute` ile `/Home/Status/403`'e yeniden çalıştırılan yanıt).
**403 ekranı şu yollarda henüz görünmez: vekil üzerinden gelen 401/403 navigasyonu (TenantShellProxyResponse.cs:27-30, 10 denetleyici), bunlar FU07-T2'de.**
Bu yollarda kullanıcı bugünkü gibi `/Error/NotAuthorized?code=` adresine yönlendirilir; adres değişir. X-3 izni gelirse o sayfanın
görünüşü ve metni bu paketle düzelir, yönlendirme kalır (O-9 kapsam dışı).

### Ekranlar (bağlayıcı; çizimden)

| # | Ekran | Simge | Ton | Başlık (tr / en) | Düğmeler (simge) | Menü |
|---|---|---|---|---|---|---|
| S1 | Yetki yok | `bx-lock-alt` | `primary` | “{0}” için erişim yetkiniz yok / You don't have access to “{0}” | Ana Sayfaya Dön (`bx-home-alt`), Geri (`bx-left-arrow-alt`) | her zaman menülü (oturum vardır; UAS-001 §3) |
| S2 | Bulunamadı | `bx-search-alt` | `primary` | Aradığınız sayfa ya da kayıt bulunamadı / We couldn't find that page or record | Ana Sayfaya Dön, Geri | oturumlu belge gezinmesinde menülü, aksi menüsüz |
| S3 | Beklenmeyen hata | `bx-error-circle` | `danger` | Beklenmeyen bir sorun oluştu / Something unexpected went wrong | Yeniden Dene (`bx-refresh`), Ana Sayfaya Dön; altında hata numarası + `bx-copy` | oturumlu belge gezinmesinde menülü; aksi ya da hata düzenin kendisindense menüsüz |
| S4 | Oturum | `bx-log-in-circle` | `primary` | Oturumunuz kapandı / Your session has ended | Giriş Yap (`bx-log-in`); düğmenin hedefi Auth modülünün kararıdır, bu paket tanımlamaz (X-10) | her zaman menüsüz |
| S5 | Ulaşılamıyor | `bx-plug` | `warning` | Hizmete şu anda ulaşılamıyor / The service can't be reached right now | Yeniden Dene, Ana Sayfaya Dön | O-4 (öneri: S3 ile aynı kural) |
| S6 | Tabloda boş liste | `bx-folder-open` | `primary` | Henüz kayıt yok / No records yet | sayfanın kendi Ekle düğmesi (`bx-plus`), yalnız varsa | listenin içinde, `.card`'sız |
| S6b | Sonuç yok (O-1 kapandı) | `bx-search-alt` | `primary` | Eşleşen kayıt bulunamadı / No matching records found | Sıfırla (`bx-filter-alt`; süzgeç panelindeki sıfırlama düğmesinin adı) | listenin içinde |
| S6c | Yüklenemedi (O-2 kapandı) | `bx-error-circle` | `warning` | Liste yüklenemedi / The list could not be loaded | Yeniden Dene (`bx-refresh`) | listenin içinde |
| N | Bildirim (toast) | `bx-check-circle`, `bx-error-circle`, `bx-error`, `bx-info-circle`; kapat `bx-x` | tür rengi | çağıranın metni | kapat | — |

Simgelerin hepsi ürünün simge dosyasında vardır (`wwwroot/assets/vendor/fonts/iconify-icons.css`, her biri 1 eşleşme; `bx-cloud-off`
yok — çizim notu madde 6). Kapsam dışı (karar kaydı, 2026-12-28): giriş ve hesap ekranları — sahibin sözü «Girişi ellemiyoruz. Bu sonraki iş.» (kayıt: hesap
ekranları da sonraki iş); e-postalar — «Bugünkü hali iyi ya, e-postaların öyle kalsın.»; yükleniyor durumları — «yeni bir şey uydurmamamız
gerekiyor.» (yorum: söz yeni bir yükleniyor görünümü uydurulmamasını söyler; paket bu durumlara dokunmaz); bakım ekranı — yorum, sahip
sözü değil (karar kaydı, "Söz olmayan, yorum olan yerler" 2).

### Bugün (ölçüm, `cdb3af677`)

| Yüzey | Nerede | Bugün |
|---|---|---|
| Hata sayfası (500) | `Program.cs:280-288` `UseExceptionHandler("/Home/Error")` yalnız Development dışında; Development'ta `UseDeveloperExceptionPage` | `HomeController.cs:15-23` -> `Views/Shared/Error.cshtml`; `Layout = null` (`:3`), `lang="tr"` sabit (`:7`), metin sabit (`:40-48`), büyük "500" (`:36-39`), "İstek No" `Activity.Current?.Id ?? TraceIdentifier` (`HomeController.cs:21`) |
| Durum sayfası 401/403/404/diğer | `Program.cs:290-292` `UseStatusCodePagesWithReExecute("/Home/Status/{0}")`; istek türüne bakmaz: AJAX'ın ve eksik dosyanın gövdesiz 4xx/5xx'i de yeniden çalışır (F-5) | `HomeController.cs:25-32` -> `Views/Home/Status.cshtml`; `Layout = null` (`:3`), `lang="tr"` (`:20`); 401/403'te "Giriş sayfasına dön" düğmesi (`:13-17`); büyük kod (`:49-52`); metin `StatusPageViewModel.cs:14-17` sabit Türkçe |
| Gezinme 401/403 (vekil) | `Infrastructure/TenantShellProxyResponse.cs:27-30`; 10 denetleyici (9 DocumentManagement + `PharmacovigilanceCaseIntakeTriageController`) | `/Error/NotAuthorized?code=` adresine **yönlendirir** -> `ErrorController.cs:14-21` -> `Views/Shared/NotAuthorized.cshtml`; `Layout = null`, `lang="en"`, karışık dil (`:6-13`), emoji (`:49`) |
| Menü içinde yetkisiz | `Views/Shared/_AccessDenied.cshtml:52-56`; 188 görünümde 195 çağrı (`git grep -c 'name="_AccessDenied"' -- Views`) | `bx-lock-alt`, `h5`, `p`; düğme yok; `AccessDeniedTitle` / `AccessDeniedMessage` 7 dilde; stil `backbone-custom.css:6692-6703`, seçici `.wcn-system-page` ile ortak (F-6) |
| Bildirim | `_GlobalNotification.cshtml:133` `window.showToast`; iki kabukta (`_LayoutTenantShell.cshtml:672`, `_LayoutPlatformAdmin.cshtml:431`) | Notyf, `duration: 5000`, `position: { x: 'right', y: 'top' }` (`:179-181`), `ripple: true` (`:183`); renkli zemin (`:23-77`); stil parçanın içinde `<style>` bloğu (`:5-94`); uyarı simgesi `bx-error-circle` (`:198`); hata simgesi Notyf'in kendi çizimi; kapat düğmesi CSS çizimi, `aria-label` yok |
| Bildirimin yeri | `vendor/libs/notyf/notyf.css:97-111` `.notyf` tam ekran sabit, `padding: 20px`; `:323-342` ≤480 px'te dolgu 0, kart tam genişlik ve köşesiz | üst çubuk `navbar-detached`: `vendor/css/core.css:26419-26441` (`block-size: 4rem`, `margin-block: 1rem 0`), sabit `:26817-26821`; yani y≈16–80 px. Bildirim y=20'den başlar ve çubuğu örter |
| Tabloda boş / sonuç yok / yüklenemedi | `dt-defaults.js:845-862` dil eşlemesi; `:378-409` `paintLoadError` | `emptyTable` = `DtEmptyTable` ("Tabloda veri bulunmuyor"), `zeroRecords` = `DtZeroRecords` (`:861` `DtNoRecords`'u ezer); yüklenemedi: tek satır yazı + `btn-label-primary` "Yeniden Dene" (`:390-399`); 403'te `DtLoadNoPermission` ve düğmesiz |

## Ownership and Boundaries

**Kapsam içi.**

- DL-1: yeni ortak parça `Views/Shared/_StatePanel.cshtml`, modeli `Models/Shared/StatePanelModel.cs` ve davranış betiği
  `wwwroot/assets/js/shared/diten-state.js` (adlar öneri); `_AccessDenied.cshtml` gövdesi (`:52-56`; model `string` sayfa adı ve
  `MarkAccessDenied` `:50` aynı kalır); `backbone-custom.css` içinde yeni `diten-state` bloğu ve `:6692-6703`'te `.diten-access-denied`'ın
  ortak seçicilerden çıkarılması; `SharedResource.*.resx` (7 dil) yeni anahtarlar ve `AccessDeniedTitle` değeri (es'te `AccessDeniedMessage` de).
- DL-2: `Controllers/HomeController.cs`, `Models/StatusPageViewModel.cs`, `Models/ErrorViewModel.cs`, `Views/Home/Status.cshtml`,
  `Views/Shared/Error.cshtml`, `wwwroot/js/error-pages.js` (davranışı `diten-state.js`'e geçer), `wwwroot/css/error-pages.css`; gerekiyorsa
  yeni menüsüz görünüm `Views/Home/StatusBare.cshtml` (ad öneri). **Yalnız X-3 izniyle:** `Views/Shared/NotAuthorized.cshtml` ve
  gerekirse `Controllers/ErrorController.cs` (görünüm modelini vermek için).
- DL-3: `Views/Shared/_GlobalNotification.cshtml` (`<style>` bloğu `:5-94` taşınır; Notyf kurulumu `:179-211`), `backbone-custom.css`
  yeni bildirim bloğu; `SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` içinde yalnız `ErrorOccurred` değeri (O-3; yedi dosyada yerinde, AC-35, AC-36).
- DL-4: `wwwroot/assets/js/dt-defaults.js` yalnız dil eşlemesi (`:845-862`) ve `paintLoadError` (`:378-409`; O-2 kapandı);
  `backbone-custom.css` (DL-1 bloğunun küçük biçimi `is-sm`).
- Her dilimin testleri (Test Expectations).

**Kapsam dışı.**

- Donuk `Views/Shared/_Layout.cshtml`; iki kabuk layout'u `_LayoutTenantShell.cshtml` ve `_LayoutPlatformAdmin.cshtml` (AC-24 ölçer).
- `TenantShellProxyResponse.cs` gezinme 401/403 yönlendirmesi (UAS-001 §2 ile çelişir; O-9 kapsam dışı, FU07-T2). `IsNavigation`
  yardımcısı yalnız çağrılır, dosya değişmez.
- Auth modülünün dosyaları (`AccountController.cs` dahil) ve `ShellAccessFilter.cs`: değişmez. S4 düğmesinin hedefi Auth sahibiyle ayrı
  iştir (X-10). S4 yalnız 401 durum yüzeylerinde çizilir; öteki yollar bugünkü gibi kalır (FU07-T6).
- AJAX 401/403 bildirimi (`wwwroot/assets/js/diten-unauthorized.js:33-38`); `DtLoadNoPermission` tablo içi hâli (FU07-T3).
- `vendor/**` (Notyf, DataTables, `core.css`): dokunulmaz; geçersiz kılma `backbone-custom.css`'te ve Notyf kurulum seçeneklerinde.
- 195 `_AccessDenied` çağrısının dosyaları (değişmez; görünüşleri ortak parçadan değişir, X-5).
- Görev Merkezi'nin `.wcn-system-page` / `.wcn-system-error` görünüşü (değişmez; yalnız seçici satırı ayrılır, X-8).
- Bildirim yeri isteğinin ikinci maddesi (telefonda arama kutusu, `backbone-custom.css:1110-1114`, `:2190-2224`).
- Bakım ekranı, yükleniyor, giriş/parola, e-posta; onay penceresi (FU06).
- Tema birincil düğmenin kontrastı 4,05 (hedef 4,5) ve kırmızı düğme 3,52: tema işi (çizim notu), bu pakette değişmez (FU07-T4).

## Owned Objects

### 1. Ortak durum kartı (DL-1)

| Öğe | Sözleşme |
|---|---|
| Parça | `_StatePanel.cshtml`; model alanları: tür (S1…S6c), ton (`primary` / `warning` / `danger`), başlık, açıklama, birincil ve ikincil eylem (metin, simge, tür: bağlantı `href` / form `POST` / betik eylemi), isteğe bağlı hata numarası, boyut (`page` / `sm`). **Parça hiçbir servis enjekte etmez; bütün metinler modelden gelir** (F-3) |
| İşaretleme | çizimdeki gibi: sayfa düzeyinde `div.card.diten-state[data-tone]`, tabloda `.card`'sız `div.diten-state.is-sm[data-tone]` (`bare`) > `span.diten-state-icon > i.bx` + `div.diten-state-body` > başlık + `p.diten-state-text` + isteğe bağlı `p.diten-state-ref` + `div.diten-state-actions` |
| Başlık | durum sayfalarında (S1–S5; menüsüz ve kabuk içinde; sayfanın tek başlığı) `<h1 class="h4 diten-state-title">` (UAS-001 §1: sayfa iskeleti çizilmez; çizim notu: "çift H1 … yok"); **`_AccessDenied`'ın çizdiği kartta `<h2 class="h4 diten-state-title">`** — 6 sayfa kartı gizli kapta kendi başlığının yanında çizer (G-1, Implementation Notes 8) ve parça kapsayıcıyı bilemez; tabloda `<h2 class="h5 diten-state-title">`. Model başlık düzeyini taşır (`1` / `2`). Özel yazı boyu yok (Sneat `h4`/`h5`) |
| Açıklama | düz `p.diten-state-text`; ton `primary` değilse `role="alert"` (çizim) |
| Hata numarası | `<p class="diten-state-ref">` etiket + `<bdi>` içinde numara + `button.diten-state-copy` (`bx-copy`, `aria-label` ve `title` = `Copy`) |
| Düğmeler | birincil `btn btn-primary`, ikincil `btn btn-label-secondary`; tabloda `btn-sm`; her düğmede simge `icon-base bx bx-… icon-sm me-2` (çizim `bt()`), simge `aria-hidden`. "Ana Sayfaya Dön" `<a>`; "Giriş Yap"ın hedefi X-10 (Owned Objects 2) |
| Davranış betiği | `shared/diten-state.js`, parça `<script src defer>` ile yükler; olay yetkisi (delegation) ile `[data-diten-state-back]`, `[data-diten-state-retry]`, `.diten-state-copy`; **tek sefer bağlanır** (`window.__ditenStateBound` bayrağı: betik aynı sayfada iki kez yüklense de dinleyici bir kez kurulur; G-1); jQuery gerektirmez; satır içi betik yok |
| Stil | yalnız `backbone-custom.css`, çizimdeki `diten-state*` kuralları; renk tema değişkenlerinden (`--bs-primary-bg-subtle` …), koyu temada kendiliğinden; sağdan solda `bx-left-arrow-alt`, `bx-log-in`, `bx-log-in-circle` çizimdeki gibi aynalanır; satır içi stil yok (FG-003) |
| Telefon | ≤575.98 px'te düğmeler tam genişlik, iç pay `2.5rem 1.5rem` (çizim) |

`_AccessDenied.cshtml` bu parçayı S1 olarak çağırır ve metinleri kendi `SharedLocalizer`'ından modele koyar (kabuk içindedir, menüsüz geri
dönüş yolu değildir); dış sınıf `diten-access-denied` ve model (sayfa adı) aynı kalır (çizim notu); çağıran 195 satırın hiçbiri değişmez.
`.diten-access-denied`, `backbone-custom.css:6696-6703`'te `.wcn-system-page` ile ortak seçicilerden çıkarılır; görünüşü artık `diten-state`
kurallarındandır; `.wcn-system-page` ve `.wcn-system-error` bildirimleri değişmez (F-6, AC-4b).

### 2. Düğme davranışları

| Düğme | Gereksinim | Kanıt / gerekçe |
|---|---|---|
| Ana Sayfaya Dön | bağlantı; kiracı kullanıcısı (`tenant_user`) -> `/`; platform kullanıcısı (`platform_admin`, `partner_admin`) -> `/Platform/Tenants`; kullanıcı türü yoksa adres yoluna göre (`/platform` ya da `admin.` alan adı -> `/Platform/Tenants`, öteki `/`) | kiracı ana sayfası varsayılan rota `Program.cs:386-388` (`WorkCenterNext`); platform ana sayfası `/Platform/Tenants`. Yanlış türde ana sayfa yine 403'e düşer (çizim notu madde 5) |
| Geri | `history.back()`; sunucu düğmeyi gizli çizer, `diten-state.js` yalnız `window.history.length > 1` iken gösterir | sınır: yeni sekmede açılan bağlantıda geçmiş 1'dir, düğme görünmez (istenen); ileri kayıtları da sayılır — kabul edilen yaklaşıklık (Failure Path) |
| Yeniden Dene | **form yeniden gönderilmez.** Sayfanın asıl isteği GET/HEAD ise: aynı adrese GET (`location.replace(location.href.split('#')[0])`); asıl istek GET değilse düğme çizilmez, yerine "Geri" çizilir (O-5) | bugün `error-pages.js:8` `window.location.reload()`: yeniden yükleme aynı yöntemi kullanır, POST sonrası tarayıcı formu yeniden gönderir (onay sorar). Yeniden çalıştırma yolu değiştirir, yöntemi değil; POST adresine GET başka eyleme ya da 404'e düşebilir, bu yüzden O-5 |
| **Giriş Yap (S4; F-1)** | tek düğme, `StatusSignIn` metni, `bx-log-in` simgesi. **Düğmenin hedefi Auth modülünün kararıdır; bu paket tanımlamaz** (Auth sahibiyle ayrı iş, X-10). Sayfa düğmenin adresine `returnUrl` eklemez; S4 sayfası kendiliğinden başka adrese gitmez | rev 10'da (81628e86 incelemesi F-2) hedefin ayrıntısı açık depodan çıktı |
| Kopyala (hata numarası) | `navigator.clipboard.writeText`; bugünkü davranış (`error-pages.js:12-21`) `diten-state.js`'e taşınır; düğmenin erişilebilir adı `Copy` anahtarı | — |
| Ekle (S6) | yalnız sayfanın kendi araç çubuğunda bir Ekle düğmesi varsa (`dt-defaults.js:1501-1506` `addNewText`, sınıf `add-new` `:1505`; `:691`) çizilir ve tıklanınca o düğmeyi tetikler; yoksa çizilmez | UAS-001 §6: tıklanamayacak düğme gösterilmez; yetki kararı sayfanındır, kart yeni bir karar vermez |
| Sıfırla (S6b, O-1 kapandı; yol: CT kararı (CT · 4Modul, 2026-12-29), sahip kararı değildir) | Ad ve metin süzgeç panelindeki (`_Filter.cshtml:7` `#inlineFilterCollapse`, `:48-50`) sıfırlama düğmesiyle aynıdır: var olan `Reset` anahtarı (`Views/DevEnablement/GoldenReferenceCompact/_Filter.cshtml:50` `SharedLocalizer["Reset"]`; tr «Sıfırla», en «Reset»). Yalnız sayfada `#btnFilterReset` varken çizilir; varsayılan dışı kimlikli sıfırlama düğmesi olan sayfada (ör. `Views/Pharmacovigilance/CaseIntakeTriage/_Filter.cshtml:27` `pvgResetFilter`) S6b düğmesiz kalır. Tıklama `#btnFilterReset`'e `click` verir (Ekle'nin `.add-new` deseni); sayfanın bugünkü tam sıfırlaması koşar. Sonra odak tablonun arama kutusuna (`.dt-search input`) geçer; arama kutusu yoksa odak taşınmaz | Bugünkü tam sıfırlama (ölçüm `c47c22d7f`): `createList` sıfırlama işleyicisi (`wwwroot/assets/js/diten-datatable.js:1168-1175`) sunucu modunda ilk sayfaya döner (`:1172`); `applyState(api, state.baseline())` (`:1037-1050`) süzgeçleri ve aramayı boşaltır, sütun görünürlüğünü, sütun sırasını ve sıralamayı varsayılana döndürür (`baseline`, `:426-428`); `applyViewToTable` arama kutusunu boşaltır ve `api.draw(false)` ile tabloyu yeniden yükler (`:488-500`). Yalnız süzgeci ve aramayı temizleyen yolun neden seçilmediği Owned Objects 8'de ("S6b düğmesinin yolu"). Bugünkü sıfırlama odağı taşımaz (dosyada `focus` çağrısı yok); odak S6b düğmesinin işidir, çünkü düğme yeniden çizimde kaybolur (yazar okuması). `createList` 68 betik dosyasında, `btnFilterReset` 132 görünümde; kendi işleyicisiyle sıfırlayan sayfalarda (ör. `wwwroot/assets/js/CRM/Claims/index.js:538`) sıfırlamanın kapsamı o sayfanın bugünkü davranışıdır; ölçülmedi, AC-31 iddia etmez |

### 3. Menü kararı (DL-2)

**Menülü hâlin dört koşulu (hepsi):** (1) belge gezinmesi — `TenantShellProxyResponse.IsNavigation(Request)` (`:42-57`: `Sec-Fetch-Mode`
varsa yalnız `navigate`; yoksa `X-Requested-With: XMLHttpRequest` değil ve `Accept` `text/html` içerir); yeniden çalıştırmada istek
başlıkları asıl isteğindir; (2) üst düzey belge — `Sec-Fetch-Dest` başlığı varsa değeri `document`'tır; `iframe`, `frame`, `embed`,
`object` hedefli gezinme menüsüz kalır (kabuk bir çerçevenin içinde çizilmez; G-3); başlık yoksa (1) yeter; (3) oturum var; (4) kabuklu
çizim çökmedi (Owned Objects 4). Biri eksikse menüsüz. AJAX, `fetch` ve dosya
istekleri (eksik resim, betik) her zaman menüsüz ve hafif kalır; kabuğun menü bileşeni (`DynamicModuleMenu`, `_LayoutTenantShell.cshtml:415`)
bu isteklerde hiç çağrılmaz (F-5).

| Yüzey | Belge gezinmesi + oturum + tür | Sonra |
|---|---|---|
| `/Home/Status/403` | evet | S1 kabuk içinde: `tenant_user` -> `_LayoutTenantShell`; `platform_admin` / `partner_admin` -> `_LayoutPlatformAdmin`. **Yönlendirme yok** (UAS-001 §2), yanıt 403 kalır |
| aynı | hayır | S1 menüsüz |
| `/Error/NotAuthorized?code=403` (yalnız X-3 izniyle) | evet / hayır | S1 kabuk içinde / menüsüz; ama bu adrese vekilin yönlendirmesiyle gelinir (Module Summary, F-9) |
| `/Home/Status/404` | evet / hayır | S2 kabuk içinde / menüsüz |
| `/Home/Error` (Development dışında) ve `/Home/Status/500` | evet | S3 kabuk içinde; kabuk çizilirken hata olursa S3 menüsüz (Owned Objects 4) |
| aynı | hayır | S3 menüsüz |
| `/Home/Status/401` ve (X-3 izniyle) `/Error/NotAuthorized?code=401` | — | S4 her zaman menüsüz |
| `/Home/Status/502`, `503`, `504` | O-4 | S5 (öneri: S3'ün kuralı) |
| öteki kodlar | — | S3 |

"Oturum var" ürünün var olan tanımıdır; bu paket onu değiştirmez ve burada anlatmaz; uygulayıcı kodda ölçer, test AC-13 ile görür.
Paket hangi kullanıcıların durum sayfasına ulaştığını değiştirmez; menülü hâlin koşulları sağlanmazsa menüsüz hâl seçilir (savunma, F-10).

Kabuk içinde durum sayfası sayfanın yardım düğmesini ve paneli çizmez: S1 için `CurrentPage.MarkAccessDenied` (`_AccessDenied.cshtml:50`)
zaten var; S2/S3/S5 için aynı işaret kullanılır (AC-14).

### 4. Düzen çökerse menüsüz (DL-2; bağlayıcı davranış, yöntem öneri)

Bugünkü üç dosya bilerek `Layout = null`'dur (`HomeController.cs:8-11`). Menülü hâl bu güvenceyi kaldırır. Yeniden çalıştırılan hata yolu
da hata atarsa ASP.NET Core hata ara katmanı asıl hatayı yeniden fırlatır; kullanıcı gövdesiz 500 görür. **Gereksinim:** kabuklu durum
sayfasının çizimi herhangi bir hatayla biterse yanıt menüsüz S3'tür (500, hata numaralı), boş değil. **Öneri yöntem:** eylem kabuklu
görünümü önce belleğe çizer (`ICompositeViewEngine` + `StringWriter`), hata yakalanırsa günlüğe yazar ve menüsüz görünümü döner. Hata
düzenin kendisinden geliyorsa (ör. menü bileşeni, `IPermissionSnapshot`, `TenantBrand`) ikinci çizim de aynı yerde çöker ve aynı yol
menüsüz hâle iner. Menüsüz görünüm hiçbir servis enjekte etmez ve görünüm bileşeni çağırmaz (AC-17). Bu geri dönüş yolu çizim sohbetinde
denenmedi (çizim notu).

### 5. Menüsüz sayfa ve metin kaynağı (DL-2; F-3)

- **Metin kaynağı (ölçülüp seçildi).** Durum sayfalarının bütün metinleri denetleyicide `IStringLocalizer<SharedResource>` ile çözülür,
  modele (`StatusPageViewModel` / `StatePanelModel`) konur; kabuklu ve menüsüz görünüm metni yalnız modelden okur. Seçenek "görünümde
  yalnız `IHtmlLocalizer`'a izin ver" reddedildi: menüsüz görünüm hata yolunun son basamağıdır; görünüme eklenen her enjeksiyon (yerelleştirici
  dahil) o basamağın bir servise bağlanması ve DI ya da kaynak okuması bozulursa gövdesiz 500 demektir. Denetleyicide çözüm kabuklu
  çizimden önce olur; yerelleştirici eksik anahtarda hata atmaz, anahtar adını döner (AC-30 eksik anahtarı yakalar). Model değerleri Razor
  `@` ile kodlanır (HTML enjeksiyonu yok). **Tek istisna (G-2):** X-10 S4 düğmesini form olarak verirse S4 dalı (ya da menüsüz görünümün
  yalnız S4 dalı) sahtecilik koruma alanı (`@Html.AntiForgeryToken()`) üretebilir; S3 geri dönüş yolu bu dalı hiç çalıştırmaz (AC-17).
- Tek bir menüsüz görünüm (bugünkü üç dosyanın ortak kabı): `<html lang dir>` etkin kültürden yazılır (`_LayoutTenantShell.cshtml:25-26`
  ile aynı hesap, değer modelle gelir; Arapçada `rtl`); bugünkü `lang="tr"` / `lang="en"` sabitleri kalkar.
- Dil sırası yeni düzen kurmaz: kültür ara katmanı (`Program.cs:179-217`) dil çerezini, platform adreslerinde yalnız en/tr'yi uygular;
  yeniden çalıştırma `UseRequestLocalization`'dan (`:217`) sonra kurulduğu için (`:292`) kültür asıl adrese göre bir kez hesaplanır.
  Çizim notunun "tarayıcı dili" adımı `RequestLocalizationOptions`'ın varsayılan sağlayıcılarındandır; çalışırken denenmedi (AC-21).
- Stil: `core.css`, `theme-default.css`, simge dosyası ve **`backbone-custom.css`** (durum kartının tek stil kaynağı); `error-pages.css`
  yalnız menüsüz sayfanın sayfa düzeni (ortalama, altlık) için kalır. Büyük durum kodu ve "ghost" kod kalkar (UAS-001 §5; çizimde kod yok).
- Tema: bugünkü boyamadan önce tema seçen betik (`Status.cshtml:27-37`) kalır.

### 6. Hata numarası (DL-2; güvenlik)

- Gösterilen tek değer W3C iz kimliğidir (32 onaltılık hane, `Activity.Current.TraceId`); `Activity` yoksa yeni üretilmiş bir iz kimliği
  yazılır ve günlüğe aynı değer düşer. Bugünkü `Activity.Current?.Id` biçimi (`00-<iz>-<span>-01`) ve `TraceIdentifier` (bağlantı kimliği +
  sayaç) gösterilmez.
- Sayfada istisna adı, iletisi, yığın izi, yol, kiracı kimliği, kullanıcı kimliği, e-posta, sorgu dizgisi **yok** (AC-18).
- S2 metni sayfa ve kayıt için tektir; başka kiracının kaydının varlığını ayırt ettirmez (çizim notu madde 4; kiracılar arası erişim 404).

### 7. Bildirim kartı (DL-3)

| Öğe | Bugün | Sonra (çizim) |
|---|---|---|
| Zemin | tür rengi gradyan (`_GlobalNotification.cshtml:23-77`); Notyf rengi ripple'a ya da (ripple kapalıyken) karta **satır içi** yazar (`_buildNotificationCard`: `ripple.style.background = mainColor` / `notificationElem.style.background = mainColor`); `success` ve `error` varsayılan türleri `backgroundColor` taşır (`DEFAULT_OPTIONS`: `#3dc763`, `#ed3d3d`) | `var(--bs-paper-bg)` beyaz kart, yazı `var(--bs-heading-color)`; `ripple: false` **ve** dört türün her birinde `background: ''` ve `backgroundColor: ''` (Notyf `mainColor = background \|\| backgroundColor` boş kalır, kart ve simge satır içi renk almaz); `.notyf__ripple` yok (F-2) |
| Simge | başarı `bx-check-circle` beyaz; uyarı `bx-error-circle` (`:198`); bilgi `bx-info-circle`; hata Notyf çizimi | 2.25rem yuvarlak, zemin `--bs-{tür}-bg-subtle`, simge rengi tür rengi ile başlık renginin karışımı (çizim `.m-ti`); başarı `bx-check-circle`, hata `bx-error-circle`, uyarı `bx-error`, bilgi `bx-info-circle`; simgenin rengi CSS'ten (satır içi değil) |
| Rol | Notyf duyurucusu `aria-live="polite"` | kart `danger` türünde `role="alert"`, ötekilerde `role="status"` (çizim); duyurucu ve F4 düzeltmesi (`DitenToastPlain`) aynı |
| Kapat | CSS çizimi, adsız | `bx-x`, erişilebilir adı `Close` anahtarı (7 dilde var) |
| Masaüstü yeri (≥576 px) | sağ üst, y=20 | üst `5.25rem` (84 px; üst çubuğun alt kenarı 80 px), uç `1.5rem`; mantıksal özellik, sağdan solda sol |
| Telefon yeri (<576 px) | ≤480 px'te tam genişlik, köşesiz, üstte | ekranın altı: alt `1rem`, iki yan `1rem`, köşeli kart kalır; Notyf'in ≤480 px kuralları (`notyf.css:323-342`) geçersiz kılınır |
| Yer mekanizması | Notyf kabın `justify-content` / `align-items` değerini satır içi stil olarak yazar (`adjustContainerAlignment`, öncelik vermeden) | `backbone-custom.css`'te `.notyf` kuralları; telefon hizası satır içi stili yenmek için `!important` (gerekçe yorumuyla) ya da yalnız `.notyf__toast` konumu |
| Süre, kapatılabilirlik, z-index | 5000 ms, kapatılabilir, 10001 | aynı |
| Stil yeri | parçanın içinde `<style>` (`:5-94`) | `backbone-custom.css` bildirim bloğu; parçada stil kalmaz (FG-003) |
| Genel hata metni (`ErrorOccurred`) | `SharedResource` 7 dilde eski değer (tr «İşlem sırasında bir hata oluştu.») | 7 `SharedResource` dosyasında yalnız bu değer değişir (O-3; metinler Localization'da); çağıranlar, sayfa kopyaları (X-9) ve öteki anahtarlar değişmez (AC-28, AC-35, AC-36) |
| API | `window.showToast(key, type)` | aynı; çağıranlar değişmez; `DitenToastText` / `DitenToastPlain` (F4 düzeltmesi) aynı |

Çizimdeki bilinen küçük: masaüstü bildirimi sayfa başlığı satırının sağ ucunu örtebilir (çizim notu, ikinci denetim); AC-27 ölçer, hedef
"üst çubuğu ve aramayı örtmez"dir.

### 8. Tabloda boş liste (DL-4)

- `dt-defaults.js` `emptyTable` metni yerine S6 kartının küçük biçimini (`is-sm`, `.card`'sız, `h2.h5`, `btn-sm`) verir; işaretleme DL-1
  parçasıyla aynı sınıflar (JavaScript'te tek kurucu işlev; metin `textContent` ile, HTML enjeksiyonu yok).
- **S6 yalnız etkin arama ve süzgeç yokken (F-14).** Sunucu tarafı uçlar `recordsTotal`'ı süzgeçli sayı olarak döndürebilir; DataTables o
  zaman `emptyTable` yuvasını kullanır ve kullanıcı süzgeçliyken "Henüz kayıt yok" + Ekle görür. Kural: tablonun genel araması
  (`api.search()`) ve sütun aramaları boş **ve** sayfanın süzgeç formunda değer yoksa S6; aksi hâlde S6b (O-1 kapandı;
  bugünkü `zeroRecords` metni yerine). Süzgeç formunun ortak işareti kodda ölçülür (Implementation Notes 6). **Sayfada süzgeç formu yoksa**
  karar yalnız aramaya bakar: arama boşsa S6 (G-6). **Form var ama işaretiyle tanınmıyorsa** kart S6 yerine nötr S6b metnini düğmesiz
  gösterir (yanlış "Henüz kayıt yok" yok).
- **S6b düğmesinin yolu (CT kararı (CT · 4Modul, 2026-12-29)):** Boş sonuç kartındaki düğme «Sıfırla» olur ve süzgeç panelindeki Sıfırla ile aynı işi yapar (süzgeç, arama, sütunlar ve sıralama ilk hâline döner); «Filtreleri Temizle» (yalnız süzgeç ve arama) ortak dosyaya dokunmadan güvenilir biçimde yapılamıyor.
  Kanıt (`c47c22d7f`, `wwwroot/assets/js/diten-datatable.js`): uygulanan süzgeci (`appliedFilters`) yalnız `:1017`, `:1045` (`applyState`),
  `:1069` ve `:1162` (Uygula dinleyicisi) atar; `handle` süzgeç yazan bir işlev vermez (`:1351-1422`). Ortak dosyaya dokunmayan iki yol
  var, ikisi de seçilmedi. (1) `handle.appliedFilters` canlı erişicisinin (`:1350`) döndürdüğü nesneyi yerinde boşaltıp `dt.draw()`
  çağırmak: süzgeç denetimleri eski değerlerini gösterir (onları yalnız `applyState` yazar, `:1047`) ve kullanıcı sonra Uygula'ya basarsa
  eski süzgeç geri gelir (`:1162` denetimleri okur); süzgeç sayacı her çizimde yenilenir (`:1147`); "Görünümü Kaydet" durumu
  `search.dt` / `order.dt` olayına bağlıdır (`:1234`), bu yolda güncellenip güncellenmediği ölçülmedi. (2) Sayfanın süzgeç denetimlerini
  boşaltıp Uygula düğmesine basmak (`:1161-1167`): süzgeç panelini kapatır (`:1166`) ve kendi işleyicisi olan sayfalarda anlamı bilinmez.
  İki yol da varsayılan kimliklere bağlıdır; seçilen yol da öyledir: yalnız `#btnFilterReset` varken çalışır (Owned Objects 2).
  Düğmenin ayrıntısı Owned Objects 2'dedir. «Filtreleri Temizle» paketin O-1 önerisindeki addır; sahibe sorulan O-1 sorusunda ad yoktur
  (karar kaydı, satır 19). Bu satır onay sorusunda sahibe sorulur.
- `paintLoadError` (`:378-409`) S6c kartını çizer (O-2 kapandı); davranış (durum tablo durumudur, her çizimde yeniden boyanır, ilk başarılı
  yanıt temizler; `:225-229`) değişmez; 403 hâli (`DtLoadNoPermission`) değişmez (FU07-T3).
- Metin anahtarları DataTables dil yükü üzerinden gelir (`tests/datatable-language-one-delivery-path.test.js` deseni).

## Entity Fields

Yok. Paket entity, alan ya da veri tutmaz.

## Repo Scope

Bütün yollar `frontend/Diten.Web` altındadır; satırlar `cdb3af677`'dedir ve her dilimin başında yeniden ölçülür.

**DL-1:** yeni `Views/Shared/_StatePanel.cshtml`, yeni `Models/Shared/StatePanelModel.cs`, yeni `wwwroot/assets/js/shared/diten-state.js`;
değişir `Views/Shared/_AccessDenied.cshtml` (`:52-56`), `wwwroot/assets/css/backbone-custom.css` (`:6692-6703` seçici ayrımı ve yeni
`diten-state` bloğu), `Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` (yeni anahtarlar, `AccessDeniedTitle` değeri, es
`AccessDeniedMessage`); testler: yeni `tests/state-panel.test.js`, yeni `tests/status-screens-l10n.test.js`, gerekirse
`tests/unauthorized-surface.test.js` (X-6).

**DL-2:** değişir `Controllers/HomeController.cs`, `Models/StatusPageViewModel.cs`, `Models/ErrorViewModel.cs`, `Views/Home/Status.cshtml`,
`Views/Shared/Error.cshtml`, `wwwroot/js/error-pages.js`, `wwwroot/css/error-pages.css`; gerekirse yeni `Views/Home/StatusBare.cshtml`;
X-3 izniyle `Views/Shared/NotAuthorized.cshtml` ve gerekirse `Controllers/ErrorController.cs`; `Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`
(S2–S5 anahtarları ve düğme/etiket anahtarları, dosya sonundaki blokta; tek yazar kuralı F-15); testler: yeni
`frontend/Diten.Web.Tests/StatusPages/StatusPageShellTests.cs`, yeni `tests/status-pages.test.js`.

**DL-3:** değişir `Views/Shared/_GlobalNotification.cshtml`, `backbone-custom.css` (yeni bildirim bloğu),
`Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` (yalnız `ErrorOccurred` değeri, yerinde; O-3 kapandı); test: yeni
`tests/toast-card.test.js` (AC-35 dahil). Değişmez: sayfa kaynaklarındaki 18 `ErrorOccurred` kopyası (X-9) ve `ErrorOccurred`'ı okuyan
hiçbir çağıran dosya (AC-28).

**DL-4:** değişir `wwwroot/assets/js/dt-defaults.js` (`:845-862` ve `:378-409`), `backbone-custom.css` (`is-sm`),
`Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` (yeni anahtarlar, dosya sonundaki blokta; tek yazar kuralı F-15);
test: yeni `tests/dt-empty-state.test.js`.

Bir dilimin PR'ı yalnız o dilimin dosyalarını değiştirir (AC-25).

## Protected Paths

`.antigravity/**`, `execution/registries/**` (kod işinde), `execution/approvals/**`, `.github/**`, `services/**`, `gateway/**`,
`frontend/Diten.Web/Views/Shared/_Layout.cshtml` (donuk), `_LayoutTenantShell.cshtml`, `_LayoutPlatformAdmin.cshtml`,
`_GlobalConfirmation.cshtml` (FU06), `frontend/Diten.Web/wwwroot/assets/vendor/**`, `Filters/ShellAccessFilter.cs`,
`Infrastructure/TenantShellProxyResponse.cs` (yalnız `IsNavigation` çağrılır), `Controllers/AccountController.cs`, `Program.cs`,
`diten-unauthorized.js`, `diten-datatable.js` (FU04/FU02 sırası), `WorkCenterNext/app.js`, 195 `_AccessDenied` çağıran görünüm,
`backbone-custom.css`'te bu paketin blokları dışındaki her satır (özellikle FU04 `:482`, `:7600`; FU06 onay penceresi bloğu; telefonda arama kutusu
`:1110-1114`, `:2190-2224`; `:6696-6703`'te `.wcn-system-*` bildirimleri), `dt-defaults.js`'te FU05'in satırları (`:551`, `:583-589`,
`:1581-1602`), X-3 izni yokken `NotAuthorized.cshtml` ve `ErrorController.cs`, ana paket ve kardeş FU paketleri. Başka modülün dosyası
XMC-001 izni olmadan değişmez.

## Dependencies

- **Sıra (backbone-custom.css yazarları):** MOD-0286-FU04 DL-2 (hedef 2027-01-05) -> MOD-0286-FU06 (kod 2027-01-06…09) -> bu paket.
  FU04 `:482` ve `:7600`'e, FU06 onay penceresi bloğuna (`:6271-6584`) ve `.diten-field` bloğuna yazar; bu paket başka bloklara yazar
  ama aynı dosyadır: aynı anda tek yazar, arkadaki öndekinin birleşmesinden sonra main'i alır ve satırları yeniden ölçer.
- **DL-3 tek başına (CT · 4Modul isteği, rev 02).** DL-3 `_GlobalNotification.cshtml`'e, `backbone-custom.css`'in yeni bildirim bloğuna ve ortak
  `SharedResource.*.resx` dosyalarına (7 dosyada yalnız `ErrorOccurred` değeri) yazar; DL-1'e, DL-2'ye, DL-4'e, O-7'ye ve O-9'a bağlı
  değildir. Onay satırı DL-3'ü ayrı WP olarak verebilir; FU06 birleşince başlar, kendi PR'ıyla birleşir; öteki dilimlerin beklemesi onu
  bekletmez. Ön koşulları bu paketin onayı, `backbone-custom.css` sırası ve `SharedResource` tek yazar kuralıdır (F-15: PR'dan önce main
  alınır, çakışmayı yazar çözer; AC-36 main alındıktan sonra yeniden ölçülür).
- **`_GlobalConfirmation.cshtml`:** FU06 yazar; bu paket yazmaz. Çakışma yok.
- **`dt-defaults.js`:** MOD-0286-FU05 bu dosyaya yazar (`:551`, `:583-589`, `:1581-1602`; hedef 2027-01-08). DL-4 FU05 birleştikten sonra başlar.
- **`SharedResource.*.resx` tek yazar sırası (F-15).** Yedi dosya ürünün bütün modüllerinin ortak metin dosyasıdır (son değişiklikler
  başka modüllerden: `16c7689e7` MOD-0280-FU02, `fc72e3261` MOD-0190). Kural: bu paketin resx yazarı tektir (l10n-agent); her dilim
  anahtarlarını yedi dosyada aynı sırayla, dosya sonundaki tek blokta ekler; PR'dan önce main alınır ve çakışma yazarın kendisince çözülür;
  aynı anda bu paketin iki dilimi resx'e yazmaz (sıra DL-3, DL-1, DL-2, DL-4 ya da dilimlerin birleşme sırası). DL-3 yeni
  anahtar eklemez; yalnız var olan `ErrorOccurred` satırının değerini yerinde değiştirir (dosya sonundaki blok kuralı DL-3'e uygulanmaz).
  FU04 kendi Golden kaynaklarına yazar; FU05 ve FU06 resx'e yazmaz.
- **Registry satırı (F-15).** Bu dalda satır MOD-0286-FU01'in hemen altındadır (`module-id-registry.md:192`). FU04, FU05 ve FU06 dalları
  kendi satırlarını aynı yere koyar; birleşmede MOD-0286 çocuk satırları numara sırasıyla durur ve **FU07 satırı FU06 satırının altına**
  taşınır; arkadan birleşen dal sırayı düzeltir ve satır metnini değiştirmez.
- **`IsNavigation` bağımlılığı (G-3).** Menü kararı `Infrastructure/TenantShellProxyResponse.cs:42-57` `IsNavigation`'ı değiştirmeden
  çağırır; dosya MOD-0029-FU04C etiketlidir (Controlled Documents vekil yolu). O yardımcı değişirse bu paketin menü kararı da değişir;
  AC-10 bunu yakalar. Bu paket dosyaya yazmaz; yardımcıyı kopyalamaz (tek tanım).
- **Auth (X-10):** S4 düğmesinin hedefi Auth sahibiyle ayrı iştir; DL-2 başlamadan önce kaydedilir.
- **XMC izinleri (O-7):** DL-2 başlamadan önce MOD-0018-FU9 etiketli dosyalar için izin kaydı; `NotAuthorized.cshtml` yalnız X-3 izniyle.
- **Güvenlik:** DL-2 security-agent incelemesi (Authorization Convention sonundaki liste).
- **Yerelleştirme:** resx dosyalarını kod sırasında l10n-agent yazar; anadili okuması O-8.
- **Onay ön koşulları:** bağımsız inceleme UYGUN; onay satırı; DL-2 için O-4, O-5, O-6, O-7 (açık) ve X-10. DL-4'ün iki kararı
  (O-1, O-2) kapandı. DL-1 ve DL-3 sahip
  kararı beklemez (O-3 kapandı: DL-3 `ErrorOccurred` değerini 7 dilde değiştirir). O-11a, O-11b ve O-12 kapandı (sahip,
  2026-12-29); uygulamaları bu paketin dışındaki takip işindedir (FU07-T9, FU07-T10) ve hiçbir dilimi bekletmez.
- **Tahmin (yazar; tek uygulayıcı, saat; rev 11):**

| Dilim | Kod | Test + sabotaj | l10n (l10n-agent + kontrol) | Tarayıcı (1440 / 360, LTR / RTL, açık / koyu) | Toplam |
|---|---|---|---|---|---|
| DL-1 | 3,25 (betik + seçici ayrımı + tek sefer bayrağı) | 2 | 0,5 | 1,5 | 7,25 |
| DL-2 | 6 (gezinme ve çerçeve koşulu, S4 düğmesinin hedefini X-10'dan almak, metin modelden) | 5 (S4 ekran testi, gezinme ve çerçeve testi) | 0,5 | 3 (güvenlik payı dahil) | 14,5 |
| DL-3 | 1,75 (Notyf renkleri) | 2 (AC-35 ve SB-24 dahil) | 0,25 (`ErrorOccurred` 7 dil, metin hazır) | 1,5 | 5,5 |
| DL-4 | 4 (süzgeç algılama, formsuz sayfa, S6b ve S6c, odak) | 3,5 (AC-31 kurgu i ve ii, düğme adı, SB-21d…SB-21h dahil) | 0,5 | 2 | 10 |
| Toplam | | | | | **37,25** |

  rev 09'da +1,5 saat: O-1/O-2 kapandı, S6b ve S6c DL-4'ün zorunlu kapsamına girdi (kod +1, test +0,5).
  rev 11'de satır satır yeniden hesaplandı (yazar; toplam 37 saat kaldı):
  - DL-2'den çıkan (rev 10'da S4 düğmesinin hedefi X-10'a gitti): S4 düğmesinin hedefine bağlı kod −0,5; döngü testi ve SB-13c −0,75.
  - DL-2'ye eklenen: S4 düğmesinin hedefini X-10'un verdiği değerle bağlamak, kod +0,25. DL-2: 15,5 -> 14,5.
  - DL-4'e eklenen: odak, kod +0,25; kurgu ii (`createList`, süzgeç, arama, sıralama ve `draw` ölçümü), test +0,5; SB-21d, SB-21e,
    SB-21f, SB-21g, test +0,25; S6b düğmesinin yolu (var olan `Reset` anahtarı, yeni anahtar yok), kod ve l10n +0. DL-4: 8,75 -> 9,75.
  - DL-1 ve DL-3 değişmedi. Toplam: 37 -> 37.
  rev 12'de +0,25 saat (DL-4 test): düğme adının testi (`Reset` sahte değeri) ve SB-21h. DL-4: 9,75 -> 10; toplam 37,25.

  rev 05'te +0,25 saat (AC-35 değer testi ve SB-24; `ErrorOccurred` ölçümü yazarca yapıldı, uygulayıcıya iş bırakmaz).
  rev 03'te +1 saat (tek sefer bayrağı ve testi 0,25; S4 düğmesi 0,25; çerçeve koşulu ve testi 0,25; formsuz sayfa durumu 0,25; SB-21c
  aynı test dosyasında, ek saat yok). rev 01'e göre rev 02'de +4,5 saat: S4 düğmesi ve testi (F-1), gezinme koşulu (F-5), Notyf renkleri (F-2), davranış betiği (F-4), seçici
  ayrımı (F-6), süzgeç algılama (F-14), ek sabotajlar (F-8). Bağımsız inceleme turları, onay beklemesi ve anadili okuması dahil değildir.
- **2027-01-10 değerlendirmesi: paketin tamamı yetişmez; DL-3 tek başına yetişebilir.** FU06'nın kodu 2027-01-06…08 (pakette hedef
  2027-01-09), FU05 2027-01-08. Bu paket için 01-09 ve 01-10 kalır (~12–16 iş saati). DL-3 (5,5 saat) ancak şu koşullarla yetişir:
  bu paketin onay satırı ~2027-01-06'ya kadar gelir, FU06 01-08'de birleşir ve DL-3 aynı gün başlar. DL-1 (7,25 saat) aynı günlere sığmaz
  gibidir (DL-3 ile toplam 12,75); DL-2 ayrıca iki modül izni ve güvenlik incelemesi bekler; DL-4 FU05'i bekler. Künyedeki hedef
  2027-01-17 bu yüzdendir (O-10).

## Runtime Constraints

Yalnız Web (port 5001): Razor görünümleri, bir denetleyici, iki model, statik dosyalar, resx. Servis, Gateway, veri, kiracı, izin
değişmez. Hata sayfası yalnız Development dışında görünür (`Program.cs:280-288`); tarayıcı ölçümü Development dışı ortamda yapılır
(AC-22). Stil ve betik dosyaları `asp-append-version` ile yüklenir.

## Layout & Shell Contract

`shell: none` — paket bir modül sayfası değildir. Durum sayfaları Razor `Layout` değerini çalışırken seçer:

- `Layout = "_LayoutTenantShell"` — belge gezinmesi, oturum var, `actor_type = tenant_user` (Owned Objects 3).
- `Layout = "_LayoutPlatformAdmin"` — belge gezinmesi, oturum var, `actor_type = platform_admin` ya da `partner_admin`.
- `Layout = null` — menüsüz görünüm: belge gezinmesi değil (AJAX, dosya), çerçeve içi gezinme (`Sec-Fetch-Dest` `document` değil), menülü
  hâlin kullanıcı koşulu yok (Owned Objects 3), S4, ya da kabuklu çizim çöktü (Owned Objects 4).
- Donuk `_Layout` hiçbir durum sayfasında kullanılmaz (`_ViewStart.cshtml`'in varsayılanı `_Layout`'tur; her durum görünümü `Layout`'u açıkça
  yazar). AC-24 üç layout dosyasının tabanla aynı kaldığını ölçer.

`_AccessDenied` sayfanın kendi kabuğunda çizilir (değişmez). Bildirim kartı ve tablo kartı iki kabukta yüklenen ortak dosyalardandır
(`_LayoutTenantShell.cshtml:72`, `:87`, `:649`, `:672`; `_LayoutPlatformAdmin.cshtml:91`, `:104`, `:410`, `:431`). Kartın davranış betiği
parçanın kendisinden yüklenir, kabuklardan değil.

## Backend File Convention

Servis kodu yok. Web projesinde değişen C#: `HomeController` (mevcut adlandırma ve `[AllowAnonymous]`, `[ResponseCache(NoStore)]` korunur;
`IStringLocalizer<SharedResource>` enjekte eder), iki görünüm modeli, yeni `StatePanelModel`. CQRS, handler ya da doğrulayıcı yok.

## Frontend File Contract

- Yeni: `_StatePanel.cshtml`, `StatePanelModel.cs`, `shared/diten-state.js`, gerekirse `StatusBare.cshtml`; dört vitest ve bir xUnit test dosyası.
- Golden Slim/Compact dosya setleri değişmez; Golden listeleri DL-4'ü ortak yardımcıdan alır (AC-29'da Golden Compact boş liste ölçülür).
- Liste ekranı dokunma protokolü (`.antigravity/rules/frontend-datatable-template.md`, "Dokunma protokolü"): paket bir ekranın `Index.cshtml` / `_DataTable.cshtml` / `_Filter.cshtml` / `index.js`
  dosyasına dokunmaz; `verify_datatable_page.py` gerekmez.
- Satır içi stil ve satır içi betik yok (FG-003); `_GlobalNotification.cshtml`'deki `<style>` bloğu da kalkar.
- Lookup: yok.

## Localization

Bütün durum ekranı metinleri `SharedResource`'tan gelir; kiracı ve platform aynı anahtarları kullanır. `SharedResource` 7 dil dosyasıdır
(`Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`); kiracı ekranları 7 dili gösterir, platform adreslerinde kültür yalnız en/tr'ye
çözülür (`Program.cs:181-215`). Bu yüzden her yeni anahtar **7 dilde** yazılır (kiracı ekranı ölçütü); platform ekranı en/tr ile gösterilir.
Durum sayfalarında metinler denetleyicide çözülür (Owned Objects 5); `_AccessDenied` ve tablo kartı kendi yollarıyla aynı anahtarları okur.

| Anahtar (öneri) | Ekran | Kaynak metin | Durum |
|---|---|---|---|
| `AccessDeniedTitle` | S1 | durum ekranı metin listesi "access · başlık" | **değer değişir** 7 dilde (sayfa adı tırnak içine; ru zaten «{0}»); es "No tienes" -> "No tiene" (F-13) |
| `AccessDeniedMessage` | S1 | aynı | yalnız es değişir: "Solicita a tu administrador…" -> durum ekranı metin listesinin "usted" biçimi (F-13; es dosyası ölçümde 19 "usted" / 2 "tú") |
| `AccessDeniedTitleGeneric` | S1, sayfa adı bilinmiyor (`/Home/Status/403`) | **durum ekranı metin listesinde yok** | O-6 |
| `StatusNotFoundTitle`, `StatusNotFoundMessage` | S2 | "notfound" | yeni |
| `StatusErrorTitle`, `StatusErrorMessage` | S3 | "error" | yeni |
| `StatusSessionTitle`, `StatusSessionMessage` | S4 | "session" | yeni (`Auth.Error.SessionEnded` başka metin, kullanılmaz) |
| `StatusServiceTitle`, `StatusServiceMessage` | S5 | "service" | yeni |
| `StatusBackToHome`, `StatusTryAgain`, `StatusSignIn`, `StatusErrorNumber` | düğme/etiket | "home", "retry", "login", "ref" | yeni |
| `Back`, `Copy`, `Close` | Geri, kopyala, kapat | "back", "copy", "kapat" | **var olan** (değişmez) |
| `ListEmptyTitle`, `ListEmptyMessage` | S6 | "liste boş" | yeni; `DtEmptyTable` değeri değişmez (düz metin geri dönüşü) |
| `DtZeroRecords` | S6b başlığı | "sonuç yok · başlık" | **var olan** (noktasız; durum ekranı metin listesindekiyle aynı) |
| `ListNoMatchMessage` | S6b | "sonuç yok · açıklama" | yeni (O-1 kapandı; metin 7 dilde listede) |
| `Reset` | S6b düğmesi | süzgeç panelindeki sıfırlama düğmesinin metni (`_Filter.cshtml:50`) | **var olan** (değişmez; tr «Sıfırla», en «Reset»; rev 11). Metin listesindeki "sonuç yok · düğme" metni kullanılmaz |
| `ListLoadFailedTitle` | S6c başlığı | "yüklenemedi · başlık" (noktasız) | yeni (O-2 kapandı; metin 7 dilde listede); `DtLoadFailed` ("Liste yüklenemedi.") değişmez; kodda noktalama silinmez (F-13) |
| `ListLoadFailedMessage` | S6c | "yüklenemedi · açıklama" | yeni (O-2 kapandı; metin 7 dilde listede) |
| `DtRetry` | S6c düğmesi | "yüklenemedi · düğme" | **var olan** |
| `ErrorOccurred` | bildirim genel hata | durum ekranı metin listesi (bu metin sahip onaylı: O-3, 2026-12-29) | **var olan; değer değişir** 7 dilde, yerinde (O-3 kapandı, DL-3, AC-35) |

Notlar: (a) durum ekranı metin listesinde iki "yeniden dene" vardır: düğme "Try Again" ve tablo "Retry"; tablo var olan `DtRetry`'ı tutar, sayfa yeni
`StatusTryAgain`'i kullanır (tr ikisinde de "Yeniden Dene"). (b) "liste boş · düğme" metni örnektir; Ekle düğmesinin yazısı sayfanınkidir.
(c) Var olan açık: `SharedResource.en/tr` 759, öteki beş dil 724 `data` satırı taşır (35 anahtar eksik); bu paketin işi değildir ama AC-30
yalnız bu paketin anahtarlarını 7 dilde ister. (d) Platform ekranında `ar` yoktur; RTL ölçümü kiracı kabuğundadır. (e) Tek yazar sırası
Dependencies'tedir.

### ErrorOccurred: yeni değer (O-3)

Kaynak: durum ekranı metin listesi; bu metin sahip onaylıdır (O-3, 2026-12-29); sahibin sözü «Yenisi olsun». Değerler bayt bayt bu tablodaki gibidir
(AC-35); l10n-agent yazar, çevirmez. `{0}` yoktur. Çeviriler anadili olan biri tarafından okunmadı (O-8). es "usted" biçimindedir (F-13).

| Dil | Bugün (`c47c22d7f`) | Yeni değer |
|---|---|---|
| tr | İşlem sırasında bir hata oluştu. | İşlem tamamlanamadı. Yeniden deneyin; sürerse yöneticinize haber verin. |
| en | An error occurred while processing your request. | The action was not completed. Try again; if it continues, tell your administrator. |
| fr | Une erreur s'est produite lors du traitement de votre demande. | L'opération n'a pas abouti. Réessayez ; si le problème persiste, prévenez votre administrateur. |
| es | Se produjo un error durante la operación. | La operación no se completó. Vuelva a intentarlo; si continúa, avise a su administrador. |
| zh | 处理请求时发生错误。 | 操作未完成。请重试；如果问题持续，请联系管理员。 |
| ar | حدث خطأ أثناء معالجة طلبك. | لم تكتمل العملية. أعد المحاولة، وإذا استمرت المشكلة فأبلغ المسؤول. |
| ru | Произошла ошибка при выполнении операции. | Действие не выполнено. Повторите попытку; если не поможет, сообщите администратору. |

**Hangi kaynaklar değişir (kiracı 7 dil, platform 2 dil kuralı).** `SharedResource` hem kiracı hem platform ekranlarının ortak dosyasıdır;
kiracı ölçütüyle **7 dosyanın yedisi** değişir (`Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`), platform ekranları bunun en/tr'sini
gösterir (`Program.cs:181-215`). Sayfa kaynaklarındaki kopyalar **değişmez** (X-9; O-12 kapandı: hayır): kiracı sayfaları Tasks ve Görev Merkezi
(`Resources/Views/Tasks/TasksIndex.*.resx` 7 dil, `Resources/Views/WorkCenterNext/WorkCenterNextIndex.*.resx` 7 dil; anahtar
`ErrorOccurred`), platform sayfaları Denetim Günlüğü ve Denetim Saklama (`Resources/Views/Platform/AuditLog/AuditLogIndex.{en,tr}.resx`,
`Resources/Views/Platform/AuditRetention/AuditRetentionIndex.{en,tr}.resx`; anahtar `Common.ErrorOccurred`). Toplam 18 satır, 18 dosya
(`git grep -n 'ErrorOccurred' -- '*.resx' | grep -v 'Resources/SharedResource\.'`). Bu sayfalar DL-3'ten sonra da kendi eski metinlerini
gösterir; bu bilinen bir tutarsızlıktır, regresyon değildir. Hizalanırsa kural aynıdır: kiracı sayfasında 7 dil, platform sayfasında en/tr.

### ErrorOccurred kullanımı: ölçüm ve sınıflar

Ölçüm `origin/main` `c47c22d7f` (dalın `frontend/` ağacı onunla aynı), salt okunur:

| Ölçüm | Komut | Sonuç |
|---|---|---|
| `frontend/Diten.Web` (testleri dahil) | `git grep -l 'ErrorOccurred' -- frontend/Diten.Web \| wc -l`; `git grep -n … \| wc -l` | 581 dosya, 1087 satır |
| bunun `frontend/Diten.Web/tests` payı | `git grep -c 'ErrorOccurred' -- frontend/Diten.Web/tests` | 30 dosya, 87 satır |
| `frontend/Diten.Web.Tests` (C#) | `git grep -n 'ErrorOccurred' -- frontend/Diten.Web.Tests` | 3 dosya, 5 satır |
| uzantıya göre (`frontend/Diten.Web`) | `git grep -l … \| sed 's/.*\.//' \| sort \| uniq -c` | js 359, cshtml 193, resx 25, cs 3, md 1 dosya |
| `cdb3af677`'de (rev 01 tabanı) | aynı komut | 581 dosya, 1086 satır |

4Modul'ün 556 dosya / 1062 yer sayısı hiçbir sınırla (testsiz 551 / 1000; C# testleri dahil 584 / 1092) eşleşmedi; fark açıklanamadı.

**Sınıflama yöntemi.** Betik `classify4.py`, sha256 `ad2883f4e74660439582fac5dfe111dde78bec9f7387daee6ebb0c4b064ae167`, CT · Destek
kanıt klasörü, depo dışı. Ölçüt bir cümleyle: her satır, saran işlevin adına, aynı işlevde yazma isteği olup olmadığına ve metnin
bildirimle mi sayfada mı gösterildiğine göre sınıfa konur. Ayrıntı: satırın dosya türü, satırı saran işlevin adı (`load…`, `init…`,
`render…`, `populate…`, `open…`, DataTables `ajax` / `dataSrc` / `drawCallback` -> yükleme; `delete…`, `save…`, `submit…`, `archive…`,
satır eylemi `action` ya da aynı işlevde `POST` / `PUT` / `DELETE` / `PATCH` -> işlem; `errorText`, `describeFailure`, `readErrors` gibi
metin üreten yardımcılar -> genel) ve görünme yolu (`showToast`, `toast(`, `notyf` -> bildirim; öteki -> sayfa içi). **Sayılar sezgiseldir**,
satır satır okunmadı; aşağıdaki örneklerin her biri elle okundu ve sınıfını doğruladı. Sınırda kalan satırlar (ör. bir eylem düğmesinin
içindeki doğrulama uyarısı) yanlış sınıfa düşebilir.

| Sınıf | Ne | Satır (bildirim / sayfa içi) | Dosya | Yeni metin uyuyor mu | Örnekler (elle doğrulandı) |
|---|---|---|---|---|---|
| (a) işlem başarısız | kullanıcının başlattığı yazma işlemi (sil, kaydet, arşivle, satır eylemi) olmadı | 328 (249 / 79) | 159 | **Evet** — metin tam bu durum için yazıldı | `frontend/Diten.Web/wwwroot/assets/js/CRM/Accounts/index.js:577` (sil); `frontend/Diten.Web/wwwroot/assets/js/Organization/OrganizationUnits/index.js:97` (arşivle); `frontend/Diten.Web/wwwroot/assets/js/DevEnablement/GoldenReferenceSlim/index.js:142` (Golden sil); `frontend/Diten.Web/wwwroot/assets/js/Platform/DomainManagement/index.js:392` (form gönderimi, sayfa içi) |
| (b) yükleme başarısız | liste, ayrıntı sayfası, rapor ya da seçenek listesi gelmedi; kullanıcı bir işlem başlatmadı | 131 (83 / 48) | 76 | **Tam değil** — "İşlem tamamlanamadı" kullanıcıya yaptığı bir işin olmadığını söyler; yeniden deneme ve yöneticiye haber verme yine doğru yoldur | `frontend/Diten.Web/wwwroot/assets/js/TalentEcosystem/CandidateProfiles/index.js:222` (DataTables listesi); `frontend/Diten.Web/wwwroot/assets/js/Platform/DomainManagement/index.js:98` (DataTables listesi); `frontend/Diten.Web/wwwroot/assets/js/DocumentManagement/Instantiations/details.js:25` (ayrıntı); `frontend/Diten.Web/wwwroot/assets/js/Platform/SelfAccess/index.js:202` (seçenek listesi, sayfa içi); `frontend/Diten.Web/wwwroot/assets/js/Meetings/Report/index.js:191` (rapor, sayfa içi) |
| (c) genel geri dönüş | hata metni üreten yardımcı; sunucu kodu tanınmazsa `ErrorOccurred`'a düşer; anlamı çağırana bağlı | 166 (20 / 146) | 81 | **Evet** — genel geri dönüş metni olarak | `frontend/Diten.Web/wwwroot/assets/js/Procurement/Contracts/index.js:49`; `frontend/Diten.Web/wwwroot/assets/js/DocumentManagement/MasterRegister/index.js:68`; `frontend/Diten.Web/wwwroot/assets/js/PPM/ppm-crud.js:143` |
| (d) taşıma | anahtarı sayfaya taşıyan satır: `_IndexL10n.cshtml` eşlemeleri, `*.l10n.js` anahtar listeleri, resx tanımları | 364 (cshtml 190, l10n.js 118, js 31, resx 25) | 341 | — (metin göstermez) | `frontend/Diten.Web/Views/Shared/_GlobalNotification.cshtml:150` (`showToast('ErrorOccurred', …)` anahtar çevirisi) |
| (e) test | `frontend/Diten.Web/tests` | 87 | 30 | — (Test Expectations) | — |
| (f) öteki | C# (3), belge (1) ve bu paketin sınıflamadığı yüzeyler | 11 | 9 | bu pakette sınıflanmadı | — |

Toplam 1087 satır = (a) 328 + (b) 131 + (c) 166 + (d) 364 + (e) 87 + (f) 11. Bir dosya birden çok sınıfta olabilir.
(f)'deki sunucuda çizilen yüzeyler O-8 okumasına ve canlı gözleme dahildir.

**Yükleme sınıfı ve DL-4 (bilinen sınır).** (b)'nin 35 satırı (30 dosya) DataTables'ın `ajax`, `dataSrc` ya da `drawCallback` işlevindedir.
Elle okunan iki örnekte sayfa hata dalında bildirim gösterir ve tabloya boş veri verir
(`frontend/Diten.Web/wwwroot/assets/js/TalentEcosystem/CandidateProfiles/index.js:222`, `frontend/Diten.Web/wwwroot/assets/js/Platform/DomainManagement/index.js:98`);
35 satırın hepsi okunmadı.
`dt-defaults.js` bu boş veriyi gerçek boş listeden ayıramaz. Bugün kullanıcı bildirimle birlikte "Tabloda veri bulunmuyor" görür; DL-4'ten
sonra S6 kartını görür ("Henüz kayıt yok" ve, sayfada varsa, Ekle). DL-4 bu sayfaların dosyalarını değiştirmez (XMC-001); öneri
(yolu ölçülmedi): sayfa yükleme hatasını boş veri yerine ortak yükleme hatası yoluna (`paintLoadError`) verir (FU07-T10). Failure Path'te yazılı.

**Ayrı anahtar (O-11a ve O-11b kapandı: evet, sahip 2026-12-29; bu paket `FailedToLoadData` değerini yazmaz).** (b) sınıfı için sahip kararı, metnin
var olan ve kullanılmayan bir anahtara yazılmasıdır; anahtarın adı **`FailedToLoadData`** yazar önerisidir (soruda ad geçmez). tr değeri: «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber
verin.» Öteki 6 dil: yazar önerisi — l10n-agent taslak çeviri yapar, metin durum ekranı metin listesine eklenir ve sahibe onaylatılır; bu FU07-T10'un ön koşuludur (sahip kararı değildir). Yazar önerisi (sahip kararı değil): değer yazımı FU07-T10'dadır (bu pakette çeviri yazılmaz). Ölçüm: `SharedResource`'un 7 dil dosyasında tanımlı; kodda kullanan satır yok (`git grep -n 'FailedToLoadData' -- frontend/Diten.Web`
yalnız 7 resx satırı verir). Gerekçe: (1) yeri ve biçimi standarda uyar: birden çok sayfada kullanılan metin `SharedResource`'ta durur
(`.antigravity/rules/localization-standard.md` §3A); anahtar biçimi resx'teki hâlidir (`.antigravity/rules/dynamic-localization-standard.md:87`); (2) yanına `DataLoadFailed` gibi yeni bir anahtar eklemek, kullanılmayan bir eş anlamlı anahtar bırakır; (3) bugünkü
değeri (tr «Veri yüklenemedi. Lütfen daha sonra tekrar deneyin.») yükleme durumunu doğru adlandırır, ama yeni metnin "sürerse yöneticinize
haber verin" adımını taşımaz ve "Lütfen" ile yeni tondan ayrılır. Sahip var olan ve kullanılmayan bir anahtarı (O-11a) ve tr değerini (O-11b) onayladı; anahtarın adı yazar önerisidir. Çağıranların `ErrorOccurred`'dan `FailedToLoadData`'ya taşınması 76 dosyada ve birçok modülde olduğu için **bu paketin işi
değildir** (FU07-T10; her modül XMC-001). Liste içi S6c başlığı ayrıdır (`ListLoadFailedTitle`, O-2 kapandı) ve bu öneriyle karışmaz.

## Validation Rules

Kullanıcı alanı yok. Değer kuralları: başlık `h4`/`h5` sınıfı (özel yazı boyu yok); en çok iki eylem; "Ana Sayfaya Dön" `<a>`, "Giriş Yap"ın
hedefi X-10; hata numarası `^[0-9a-f]{32}$`; bu paketin ürettiği hiçbir adres `returnUrl=/Error` ya da `returnUrl=/Home`
taşımaz; bildirim üst kenarı ≥ üst çubuğun alt kenarı (masaüstü), telefonda alt kenara `1rem`.

## Failure Path to Verify

- **Güvencenin sınırı (F-9):** UAS-001 güvencesi (menü korunur, yönlendirme yok) yalnız gövdesiz 403 içindir. 403 ekranı şu yollarda henüz
  görünmez: vekil üzerinden gelen 401/403 navigasyonu (TenantShellProxyResponse.cs:27-30, 10 denetleyici), bunlar FU07-T2'de. Bu yollarda
  adres `/Error/NotAuthorized`'a değişir; AC-11 yalnız gövdesiz 403'ü iddia eder, vekil yolu için iddia yoktur.
- **Yetkisiz (gövdesiz 403) ve yönlendirme:** oturumlu belge gezinmesinde 403 kabuk içinde, yanıt 403, `Location` yok (AC-11).
- **AJAX ve dosya istekleri:** gövdesiz 4xx/5xx yine yeniden çalışır ama menüsüz ve hafif kalır; menü bileşeni çağrılmaz (AC-10).
- **Oturumsuz hata:** menüsüz, kabuk parçası yok (AC-12).
- **Düzen çökmesi:** kabuk çizimi hata atar -> menüsüz S3, 500, hata numarası (AC-16). Menüsüz görünüm de çökerse ASP.NET'in gövdesiz 500'ü
  kalır; menüsüz görünüm bu yüzden hiçbir servis enjekte etmez (AC-17).
- **Yanlış türde ana sayfa:** platform kullanıcısı kiracı yolunda 403 alır (`ShellAccessFilter.cs:132-134`) ve "Ana Sayfaya Dön"
  `/Platform/Tenants`'a gider; kiracı kullanıcısı platform yolunda 403 alır ve `/`'e gider (AC-13).
- **S4 (F-1):** S4 her zaman menüsüz; kendiliğinden başka adrese gitmez, `meta refresh` yok; "Giriş Yap"a basan kullanıcı S4'e geri
  dönmez (ekran düzeyi; AC-15, tarayıcıda AC-22). Düğmenin hedefi Auth sahibiyle ayrı iştir (X-10).
- **POST sonrası hata:** "Yeniden Dene" çizilmez, "Geri" çizilir (O-5); `location.reload` kodda yok (AC-19).
- **Geçmişsiz sekme:** "Geri" görünmez; ileri kaydı olan geçmişte görünür ve geri gider (yaklaşıklık).
- **Durum sayfasına ulaşan kullanıcılar:** paket bunu değiştirmez; menülü hâlin koşulları sağlanmazsa menüsüz (savunma, F-10).
- **Bilgi sızıntısı:** sayfada yığın izi, istisna iletisi, kiracı/kullanıcı kimliği yok (AC-18); S2 metni kayıt ile sayfayı ayırmaz.
- **Bildirim:** iki ve daha çok bildirim üst üste dizilir, üst çubuğa çıkmaz; telefonda alttaki eylem çubuğunu (varsa) 5 saniye örtebilir —
  AC-27 bir form sayfasında ölçer ve kaydeder. Notyf rengi satır içi yazamaz (AC-26).
- **Boş liste ve süzgeç (F-14):** süzgeçli ya da aramalı sıfır sonuçta "Henüz kayıt yok" ve Ekle görünmez (AC-34).
- **Boş liste ve sayfanın kendi yükleme hatası (rev 05, bilinen sınır):** kendi `ajax` işlevinde hatayı yakalayıp tabloya boş veri veren
  sayfalarda (ölçüm: 30 dosyada 35 satır, sezgisel; Localization) DL-4'ten sonra hata bildirimiyle birlikte S6 kartı görünür. Bugün aynı
  durumda "Tabloda veri bulunmuyor" görünür; anlam aynı kalır, yalnız sayfada Ekle varsa kartta da görünür. DL-4 bu sayfaları değiştirmez;
  düzeltme FU07-T10'dadır. AC-29 bu durumu iddia etmez.
- **Genel hata metni (rev 05):** DL-3'ten sonra `ErrorOccurred` gösteren her yer yeni metni gösterir; yükleme hatası sınıfında (b) metin
  "işlem tamamlanamadı" der; FU07-T10 bitene kadar böyledir (O-11a, O-11b). Kendi kopyasını taşıyan 4 sayfa grubu (X-9) eski metni göstermeye devam eder. Metin daha uzundur;
  360 px'te bildirim kartında taşmaz (AC-27).
- **Boş liste ve yetki:** Ekle düğmesi yalnız sayfanın kendi `.add-new` düğmesi varken; 403'lü liste (`DtLoadNoPermission`) değişmez.
- **Görev Merkezi:** `.wcn-system-page` / `.wcn-system-error` görünüşü değişmez (AC-4b).
- **Uzun metin:** 360 px'te Rusça/Fransızca başlıklar ve Arapça hata numarası taşmaz (çizimde ölçüldü: "taşma yok"; Arapçada kopya simgesi alt
  satıra iner — kabul).
- **Eşzamanlılık:** `backbone-custom.css`, `dt-defaults.js` ve `SharedResource.*.resx`'e sırayla yazılır (Dependencies).

## Authorization Convention

Yeni izin, policy ya da endpoint yok. Durum sayfaları bugünkü gibi oturumsuz da
açılır. Kabuk seçimi bir görüntüleme kararıdır, yetki kararı değildir (UAS-001 §4); yetkinin tek kaynağı servislerdeki
`[HasPermission]`'dır. Kiracı verisi okunmaz; kabuk kendi bileşenlerini bugünkü gibi çizer. S4 yeni bir işlem eklemez;
düğmesinin hedefi Auth sahibiyle ayrı iştir (X-10).

**security-agent'ın denetleyeceği (DL-2 kapısı):** (1) gövdesiz 403'te yönlendirme yok, yanıt kodu korunuyor; vekil yolunun kapsam dışı
olduğu kayıtlı; (2) hata sayfasında yalnız iz kimliği; istisna, yığın, yol, kiracı ve kullanıcı bilgisi yok; (3) bu paketin hiçbir adresi
`/Error/**` ya da `/Home/**`'u `returnUrl` yapmıyor, açık yönlendirme yok; (4) S4 kendiliğinden başka adrese gitmiyor
ve yanıtı durum değiştiren başlık taşımıyor; S4 düğmesinin hedefi X-10'da ayrıca incelenir; (5) menülü hâl yalnız Owned Objects 3'ün koşullarında ve doğru kabukta;
(6) menüsüz geri dönüş günlüğe yazılıyor ama kullanıcıya iç bilgi vermiyor; (7) `[ResponseCache(NoStore)]` korunuyor (kabuklu sayfa
kullanıcı adı taşır, önbelleğe alınmamalı); (8) 404 metni kiracılar arası kayıt varlığını ayırt ettirmiyor; (9) S3 çıktısında sahtecilik
koruma alanı yok; S4 dalı form taşırsa alan yalnız oradadır (G-2); (10) çerçeve içi
gezinmede kabuk çizilmiyor (`Sec-Fetch-Dest`, G-3).

## Audited Events

Bu paketin yazma komutu yok; tabloda komut satırı yok ve istisna sınıfı talep edilmez (AUD-001). Değişiklik görüntüleme ve istemci
davranışıdır; S4 düğmesinin hedefi bu paketin dışındadır (X-10).

## Gateway / API Routing Decision

Karar: Gateway değişikliği gereksiz; endpoint yok, `ocelot.json` değişmez, integration-agent işi yok.

## Acceptance Criteria

**Dilim eşlemesi.** DL-1: AC-1…AC-6, AC-4b, AC-20, AC-30 (S1 anahtarları). DL-2: AC-7…AC-19, AC-21…AC-24. DL-3: AC-26…AC-28, AC-35, AC-36. DL-4:
AC-29, AC-31, AC-34. Her dilimde: AC-25 (kapsam), AC-32 (regresyon), AC-33 (sabotaj kaydı), AC-30 (o dilimin anahtarları). Davranış
AC'lerinin sabotajı Test Expectations tablosunda "AC" sütunuyla bağlıdır; ölçüm AC'leri ayrı satırdadır.

- [ ] AC-1 (zorunlu) — DL-1 parça: `_StatePanel.cshtml` Owned Objects 1'deki işaretlemeyi üretir (durum sayfasında `h1.h4`, `_AccessDenied`'da
  `h2.h4`, tabloda `h2.h5` ve `.card`'sız); `h4`/`h5` dışında yazı boyu sınıfı ya da `font-size` bildirimi taşımaz; satır içi `style` ve satır içi betik yok; `@inject` yok.
- [ ] AC-2 (zorunlu) — DL-1 `_AccessDenied`: parça S1'i çizer; dış sınıf `diten-access-denied`, `@model string`, `MarkAccessDenied` çağrısı
  aynı; başlık `<h2 class="h4 …">` ve `AccessDeniedTitle` sayfa adıyla (G-1); iki eylem: "Ana Sayfaya Dön" `<a>` (kullanıcı türüne göre `href`) ve "Geri" (gizli çizilir).
- [ ] AC-3 (zorunlu) — DL-1 çağıranlar: `git diff --name-only <taban> <iş> -- frontend/Diten.Web/Views` yalnız `_AccessDenied.cshtml`,
  `_StatePanel.cshtml` verir; 195 çağrı satırı aynı.
- [ ] AC-4 (zorunlu) — DL-1 stil: `diten-state` kuralları yalnız `backbone-custom.css`'te; renkler tema değişkeninden; `[dir=rtl]` aynalama
  kuralı var; ≤575.98 px düğme tam genişlik kuralı var.
- [ ] AC-4b (zorunlu) — DL-1 Görev Merkezi: `backbone-custom.css`'te `.diten-access-denied` artık `.wcn-system-page` ile aynı seçici
  listesinde değildir; `.wcn-system-page`, `.wcn-system-page h5`, `.wcn-system-page p`, `.wcn-system-error > i` kurallarının bildirimleri
  tabanla aynıdır; `tests/wcn-empty-card-and-history-badge.test.js` değişmeden yeşil.
- [ ] AC-5 (zorunlu) — DL-1 UAS-001 metin: S1 kartında `403`, `Forbidden`, `Permission denied` yok (`unauthorized-surface-standard.md` §7
  sayımı tabandan kötüleşmez).
- [ ] AC-6 (zorunlu) — DL-1 tarayıcı: üç `_AccessDenied` sayfası (biri platform kabuğunda, biri gizli çizen `SupplyChain/Carriers` listesi) 1440 ve 360 px, `tr` ve `ar`, açık ve koyu
  (platform `en`/`tr`); taban ve iş yan yana; Görev Merkezi'nin yükleniyor ve hata kartı yan yana aynı; sahip göz kontrolü kayda geçer.
- [ ] AC-7 (zorunlu) — DL-2 metin: `Status`, `Error`, `StatusBare` (ve X-3 izniyle `NotAuthorized`) görünümleri ile `StatusPageViewModel.cs`
  hiçbir görünür sabit metin taşımaz; her görünür metin denetleyicide `IStringLocalizer<SharedResource>` ile çözülüp modelle gelir
  (`tests/status-pages.test.js` görünür metin düğümlerini ve model dizgilerini tarar; `StatusPageShellTests.cs` `tr` ve `en` yanıtında
  anahtarın değerini bulur).
- [ ] AC-8 (zorunlu) — DL-2 kod gösterimi: hiçbir durum sayfasında büyük durum kodu (`misc-code`, `misc-code-ghost`) ve emoji yok; 403
  yanıtının gövdesinde "403" metni yok.
- [ ] AC-9 (zorunlu) — DL-2 `lang`/`dir`: menüsüz sayfa `lang`'ı etkin kültürden, `ar`'da `dir="rtl"` yazar; sabit `lang="tr"`/`"en"` yok.
- [ ] AC-10 (zorunlu) — DL-2 **menülü hâl yalnız belge gezinmesinde:** `StatusPageShellTests.cs` Owned Objects 3 tablosundaki her satırı
  (kod × oturum × tür) belge gezinmesi başlıklarıyla (`Sec-Fetch-Mode: navigate`, `Sec-Fetch-Dest: document`, `Accept: text/html`) koşar; aynı oturumla `Sec-Fetch-Mode: navigate` +
  `Sec-Fetch-Dest: iframe` taşıyan gövdesiz 404 ve 403 yanıtı **menüsüzdür** (G-3); aynı oturumla
  `Sec-Fetch-Mode: cors`, `X-Requested-With: XMLHttpRequest` ve `Accept: image/*` taşıyan gövdesiz 404 ve 403 yanıtlarında kabuk işareti
  (`id="layout-menu"`) **yoktur** ve menü bileşeni çağrılmaz (sayaçlı sahte navigasyon istemcisiyle ölçülür).
- [ ] AC-11 (zorunlu) — DL-2 **gövdesiz 403 menüyü tutar, yönlendirmez:** `tenant_user` oturumuyla belge gezinmesinde bir sayfa eylemi
  gövdesiz 403 verdiğinde yanıt 403, `Location` başlığı yok, gövde kiracı kabuğunun işaretini ve S1 kartını taşır; `platform_admin` için
  platform kabuğu. Vekil yolu bu AC'nin dışındadır (F-9).
- [ ] AC-12 (zorunlu) — DL-2 **oturumsuz hata menüsüz:** oturumsuz `GET /Home/Status/404` ve `GET /Home/Error` (Development dışı) yanıtında
  kabuk işareti yok, S2 / S3 kartı var.
- [ ] AC-13 (zorunlu) — DL-2 tür ve ana sayfa: `tenant_user` -> `href="/"`, platform aktörü -> `href="/Platform/Tenants"`; platform aktörü
  kiracı yolunda 403'te platform kabuğu ve `/Platform/Tenants`; durum eyleminde kullanıcı türünün doğru okunduğu testle görülür.
- [ ] AC-14 (zorunlu) — DL-2 kabuk içinde durum sayfası sayfa yardım düğmesi ve panel içeriği çizmez (S1, S2, S3).
- [ ] AC-15 (zorunlu) — DL-2 **S4 ekranı:** 401 yüzeyleri her zaman menüsüz S4'tür: simge `bx-log-in-circle`, başlık `StatusSessionTitle`,
  açıklama `StatusSessionMessage`, tek düğme `StatusSignIn` (`bx-log-in`). Yanıtta `Location` ve `meta refresh` yok; S4 yanıtı durum
  değiştiren başlık (`Set-Cookie`) taşımaz. Sayfadaki hiçbir `href` ya da `action` `returnUrl=/Error` ya da `returnUrl=/Home` taşımaz.
  Ekran düzeyinde döngü ölçütü: "Giriş Yap"a basan kullanıcı S4'e geri dönmez (gerçek tarayıcıda AC-22; düğmenin hedefi X-10 ile gelir).
  S3 çıktısında sahtecilik koruma alanı yoktur (G-2).
- [ ] AC-16 (zorunlu) — DL-2 **düzen çökerse menüsüz:** test `IPermissionSnapshot`'ı (iki kabuk layout'u enjekte eder:
  `_LayoutTenantShell.cshtml:6`, `_LayoutPlatformAdmin.cshtml:11`) **kurucusunda hata atan** (DI çözümünde çöken) bir sahteyle değiştirir;
  `tenant_user` oturumuyla belge gezinmesinde `GET /Home/Error` ve 404 yanıtı gövdeli menüsüz S3 (500) ve hata numarasıdır; aynısı
  `platform_admin` için; boş gövde kabul edilmez.
- [ ] AC-17 (zorunlu) — DL-2 menüsüz görünüm ve `_StatePanel.cshtml` `@inject`, `Component.InvokeAsync`, `<partial name="_Layout…">`,
  `IPermissionSnapshot` ve yerelleştirici taşımaz (kaynak testi). Tek istisna: S4 dalındaki `@Html.AntiForgeryToken()` (G-2; yalnız X-10
  düğmeyi form olarak verirse); test bu çağrının yalnız S4 dalında olabileceğini ve S3 çıktısında sahtecilik koruma alanı bulunmadığını iddia eder.
- [ ] AC-18 (zorunlu) — DL-2 hata numarası: S3 sayfasında görünen ve kopyalanan değer `^[0-9a-f]{32}$`; test bir istisna fırlatıp gövdede
  istisna adı, iletisi, `at Diten.`, kiracı kimliği (`tenant_id`), kullanıcı e-postası ve asıl sorgu dizgisi olmadığını iddia eder.
- [ ] AC-19 (zorunlu) — DL-2 Yeniden Dene: `diten-state.js` ve `error-pages.js` `location.reload` çağırmaz; GET asıl istekte düğme var ve
  aynı adrese GET ile gider (jsdom'da `location.replace` gözlenir); POST asıl istekte düğme yok, "Geri" var (O-5'e göre; xUnit `POST` ile
  hata yolunu koşar).
- [ ] AC-20 (zorunlu) — DL-1 Geri: `tests/state-panel.test.js` `diten-state.js`'i jsdom'da koşar; `history.length` 1 iken düğme gizli, 2 iken
  görünür; tıklamada `history.back`; kopyala düğmesi `navigator.clipboard.writeText`'i numarayla çağırır. Betik aynı belgeye iki kez yüklenir;
  bir tıklamada `history.back` ve `writeText` **bir kez** çağrılır (`window.__ditenStateBound`, G-1).
- [ ] AC-21 (zorunlu) — DL-2 dil sırası: oturumsuz menüsüz sayfa dil çerezi `ar` iken Arapça ve `rtl`; çerez yok + `Accept-Language: fr`
  iken Fransızca; ikisi yokken İngilizce; `/platform/...` asıl yolda `ar` çerezi İngilizceye düşer.
- [ ] AC-22 (zorunlu) — DL-2 tarayıcı (E3), Development dışı ortamda: S1 (403), S2, S3, S4, S5 hem kabuklu hem menüsüz; kiracı 1440 ve 360 px
  × `tr` ve `ar` × açık ve koyu; platform 1440 ve 360 px × `en` ve `tr` açık; adres çubuğunun gövdesiz 403'te değişmediği görülür; hata
  numarası kopyalanır; S4'ten "Giriş Yap"a basınca S4 yeniden görünmez (X-10 sonuçlandıktan sonra).
- [ ] AC-23 (zorunlu) — DL-2 güvenlik: security-agent'ın on maddelik denetimi (Authorization Convention) kayıtlı, açık engel yok.
- [ ] AC-24 (zorunlu) — Her dilimde layout: `_Layout.cshtml`, `_LayoutTenantShell.cshtml`, `_LayoutPlatformAdmin.cshtml` tabanla bayt bayt aynı.
- [ ] AC-25 (zorunlu) — Her dilimde kapsam: `git diff --name-only <taban> <iş>` yalnız o dilimin Repo Scope dosyalarını verir;
  `backbone-custom.css` farkı yalnız bu paketin bloklarında; X-3 izni yoksa `NotAuthorized.cshtml` ve `ErrorController.cs` tabanla aynı;
  DL-2'nin listesi Repo Scope DL-2 maddesidir ve 7 `SharedResource` dosyasını (S2–S5 anahtarları) içerir (rev 07); DL-4'ün listesi
  Repo Scope DL-4 maddesidir ve 7 `SharedResource` dosyasını (S6, S6b ve S6c anahtarları) içerir (rev 08); PR yalnız o dilim; CI yeşil.
- [ ] AC-26 (zorunlu) — DL-3 kart: `tests/toast-card.test.js` üretim `_GlobalNotification.cshtml` betiğini (yalnız Razor yerelleştirme
  çağrıları değiştirilerek) ve üretim `notyf.js`'i jsdom'a yükler; dört türde (`success` ve `error` dahil) `.notyf__toast`'ta ve simge öğesinde
  satır içi `background` / `color` yok, `.notyf__ripple` yok; simge sınıfı Owned Objects 7'deki gibi; `error` kartı `role="alert"`, ötekiler
  `role="status"`; kapat düğmesi `bx-x` ve `aria-label` = `Close` değeri; `showToast` imzası ve ters argüman savunması (`:136-139`) aynı;
  `toast-message-is-text.test.js` değişmeden yeşil. Parçada `<style>` yok.
- [ ] AC-27 (zorunlu) — DL-3 **yer:** kaynak testi `backbone-custom.css`'te ≥576 px için kart üst kenarını `5.25rem`, uç kenarı `1.5rem`
  (mantıksal) yapan kuralı ve `(max-width: 575.98px)` içinde alta `1rem`, yanlara `1rem` hizalayan, Notyf'in satır içi `justify-content`'ini
  yenen kuralı okur; tarayıcıda (E3) 1440 px'te kartın `top` ≥ üst çubuğun `bottom`'u, 360 px'te kartın `bottom` = pencere yüksekliği − 16 (±1),
  `tr` ve `ar` (sol uç), açık ve koyu; bir form sayfasında telefonda alt eylemlerle ilişki kaydedilir. Tarayıcıda `ErrorOccurred`
  bildirimi (yeni metin) 360 px'te `fr` ve `ru`'da kartın içinde kalır, yatay kaydırma ve kesik yazı yok (rev 05).
- [ ] AC-28 (zorunlu) — DL-3 çağıranlar değişmez (rev 06, F-1). (1) ve (2) için taban = dala en son alınan main commit'i (`git merge-base HEAD origin/main`), PR'dan önce main alındıktan sonra yeniden ölçülür (rev 07). (1) `git diff --name-only <taban> <iş> -- frontend/Diten.Web` yalnız
  `Views/Shared/_GlobalNotification.cshtml`, `wwwroot/assets/css/backbone-custom.css`, yedi `Resources/SharedResource.{lang}.resx` ve yeni
  `tests/toast-card.test.js` dosyalarını verir; yani `showToast(` ya da `ErrorOccurred` taşıyan başka hiçbir dosya değişmez; (2) destek
  ölçümü, satır numarasız: `git grep -h -e 'showToast(' -e 'ErrorOccurred' <rev> -- frontend/Diten.Web ':!*.resx'
  ':!frontend/Diten.Web/Views/Shared/_GlobalNotification.cshtml' ':!frontend/Diten.Web/tests/toast-card.test.js' | sort` taban ve işte
  aynı çıktıyı verir. `_GlobalNotification.cshtml` (stil bloğu taşındığı için satırları kayar) ve yeni test dosyası (`showToast(` ve
  `ErrorOccurred` adlarını taşır) karşılaştırma dışındadır; satır numarası ve sayım kullanılmaz.
- [ ] AC-29 (zorunlu) — DL-4 boş liste: `tests/dt-empty-state.test.js` üretim `dt-defaults.js` ve DataTables'ı yükler (`dt-defaults-runs-in-a-browser.test.js`
  deseni); kayıtsız ve süzgeçsiz tabloda S6 kartı (`h2.h5`, `.card`'sız, `ListEmptyTitle`, `ListEmptyMessage`); araç çubuğunda `.add-new`
  varken kartta bir Ekle düğmesi ve tıklaması `.add-new`'i tetikler; `.add-new` yokken kartta düğme yok; tarayıcıda Golden Compact boş liste
  1440/360 px, `tr`/`ar`.
- [ ] AC-30 (zorunlu) — l10n: `tests/status-screens-l10n.test.js` bu paketin her yeni anahtarının ve `AccessDeniedTitle`'ın 7 dil dosyasında
  bulunduğunu, boş olmadığını, `{0}` taşıyanların 7 dilde `{0}` taşıdığını, `AccessDeniedTitle`'ın 7 dilde sayfa adını tırnak içine aldığını
  ve es `AccessDeniedTitle` / `AccessDeniedMessage`'ın "tú" biçimi (`tienes`, `tu `) taşımadığını iddia eder. Anadili okuması O-8'e göre.
- [ ] AC-31 (zorunlu) — DL-4 (O-1/O-2 kapandı, rev 09; S6b düğmesinin yolu rev 11, CT kararı (CT · 4Modul, 2026-12-29)).
  **S6b:** süzgeçle ya da aramayla sıfır sonuçta S6b kartı (`DtZeroRecords`, `ListNoMatchMessage`) ve, sayfada `#btnFilterReset` varken,
  «Sıfırla» düğmesi (`Reset`, `bx-filter-alt`); `#btnFilterReset` yokken (varsayılan dışı kimlikli düğme dahil) S6b düğmesizdir. Düğme
  adı: test `Reset`'e sahte değer `RST-sahte` verir (dil yüküyle); kart düğmesinin metni tam `RST-sahte`'dir (eşitlik). Ölçüt
  bugünkü tam sıfırlamadır. Test (e) iki kurgu koşar: (i) üretim `dt-defaults.js`, sayfada sayaçlı bir `#btnFilterReset` ile: kart
  düğmesine basınca sayaç 1; aynı dosyada yalnız `pvgResetFilter` kimlikli düğmesi olan sayfada kartta düğme yoktur. (ii) üretim
  `diten-datatable.js` `createList` istemci modunda (`tests/list-factory-runs-in-a-browser.test.js` deseni) bir süzgeç değeri, bir arama
  dizgisi ve temel sıradan farklı bir sıralamayla kurulur, sonuç sıfırdır; kart düğmesine basınca süzgeç denetimi boş, `api.search()` ve
  arama kutusu boş, `api.order()` temel sıradadır, sıfırlamadan sonra en az bir `draw` olayı vardır (liste yeniden yüklendi) ve
  `document.activeElement` tablonun arama kutusudur (`.dt-search input`). **S6c:** yükleme hatasında S6c, `ListLoadFailedTitle`,
  `ListLoadFailedMessage` ve `DtRetry`. SB-21b ve SB-21c kurgusu: test `DtLoadFailed`'a `DLF-sahte.`, `ListLoadFailedTitle`'a
  `LLFT-sahte.` verir (ikisi de noktayla biter, değerler farklı); kart başlığının metni tam `LLFT-sahte.` olmalıdır (içerme değil,
  eşitlik). Başlık `DtLoadFailed`'ı kullanırsa (SB-21b) ya da kod sondaki noktayı silerse (SB-21c, `LLFT-sahte`) test kırmızıdır (G-5).
  403'lü liste değişmez; yük hatası durumu sonraki çizimlerde korunur (`:225-229`).
- [ ] AC-32 (zorunlu) — Her dilimde regresyon: `frontend/Diten.Web` klasöründe `npx vitest run` ve `dotnet test frontend/Diten.Web.Tests`
  taban ve iş commit'inde aynı makinede; işte kırmızı olan her test tabanda da kırmızı.
- [ ] AC-33 (zorunlu) — Her dilimde sabotaj: o dilimin SB satırları (Test Expectations) üretim dosyasına tek değişiklik olarak uygulanır,
  adı geçen test kırmızı olur, geri alınınca yeşil; komut ve sonuç kabul kaydına yazılır.
- [ ] AC-34 (zorunlu) — DL-4 süzgeçli boş sonuç (F-14): sunucu yanıtı `recordsTotal: 0, recordsFiltered: 0` iken genel arama dolu ya da
  sayfa süzgecinde değer varsa S6 ve Ekle **çizilmez**; S6b çizilir (O-1 kapandı). Sayfada süzgeç formu **yoksa**
  ve arama boşsa S6 çizilir; form var ama tanınmıyorsa düğmesiz nötr S6b (G-6).
- [ ] AC-35 (zorunlu) — DL-3 genel hata metni (O-3, rev 05): `tests/toast-card.test.js` yedi `Resources/SharedResource.{lang}.resx`
  dosyasını okur; her dilde `ErrorOccurred` değeri Localization "ErrorOccurred: yeni değer (O-3)" tablosundaki metne bayt bayt eşittir
  (XML kaçışı çözülerek); her dosyada `ErrorOccurred` tek kez tanımlıdır; eski değerlerin hiçbiri kalmaz. Sayfa kaynaklarındaki 18 kopya
  (X-9) ve `FailedToLoadData` tabanla bayt bayt aynıdır (AC-36 ve AC-25 ölçer). `tests/governance-users-error-codes.test.js`
  (değeri kaynaktan okur) değişmeden yeşil.
- [ ] AC-36 (zorunlu) — DL-3 `SharedResource`'ta yalnız `ErrorOccurred` değeri değişir (rev 06, F-2; ölçüm AC'si, sabotajı SB-25):
  `git diff -U1 <taban> <iş> -- 'frontend/Diten.Web/Resources/SharedResource.*.resx'` tam 7 parça verir; her parçada tam bir çıkan ve
  bir giren satır vardır (toplam 7 çıkan, 7 giren) ve ikisi de `<value>` satırıdır; her parçanın üst bağlam satırı
  `<data name="ErrorOccurred"` satırıdır. Burada taban = dala en son alınan main commit'i (`git merge-base HEAD origin/main`), PR'dan önce main alındıktan sonra yeniden ölçülür (rev 07); DL-3'ün PR'ında başka
  bir dilimin resx değişikliği yoktur. Komut ve çıktı kabul kaydına yazılır.

## Test Expectations

Taban tanımı: taban = dala en son alınan main commit'i (`git merge-base HEAD origin/main`), PR'dan önce main alındıktan sonra yeniden ölçülür (rev 07; taban kullanan bütün AC'ler için aynı). Derleme: `dotnet build frontend/Diten.Web`; `dotnet test frontend/Diten.Web.Tests`;
`frontend/Diten.Web` klasöründe `npx vitest run`. xUnit davranış testleri var olan `WebApplicationFactory<Program>` düzenini kullanır
(ör. `frontend/Diten.Web.Tests/Quarantine/QuarantineWebTests.cs:26`); hata sayfası için ortam Development dışıdır (hangi ortam adıyla
açıldığı kodda ölçülür; Implementation Notes 6). Kullanıcı türü ürünün var olan test düzeniyle kurulur (yardımcının adı ölçülmedi,
Implementation Notes 6 b); navigasyon istemcisi sayaçlı sahteyle değiştirilir. Sabotaj her zaman üretim dosyasına uygulanır, testin kopyasına değil; karalama dalında, itilmeden.
Kiracı yalıtımı ve soft delete: uygulanmaz (veri yok).

| Test | Dosya | Ölçtüğü |
|---|---|---|
| (a) | `tests/state-panel.test.js` | AC-1, AC-2, AC-4, AC-4b, AC-5, AC-20 (kaynak + jsdom'da parça çıktısı ve `diten-state.js`) |
| (b) | `StatusPages/StatusPageShellTests.cs` | AC-7 (yanıt metni), AC-8, AC-10, AC-11, AC-12, AC-13, AC-14, AC-15, AC-16, AC-18, AC-19 (POST), AC-21 |
| (c) | `tests/status-pages.test.js` | AC-7 (kaynak), AC-9, AC-17, AC-19 (betik) |
| (d) | `tests/toast-card.test.js` | AC-26, AC-27 (kaynak), AC-35 |
| (e) | `tests/dt-empty-state.test.js` | AC-29, AC-31, AC-34 |
| (f) | `tests/status-screens-l10n.test.js` | AC-30 |
| (g) | `tests/unauthorized-surface.test.js`, `tests/toast-message-is-text.test.js`, `tests/dt-defaults-runs-in-a-browser.test.js`, `tests/datatable-language-one-delivery-path.test.js`, `tests/wcn-empty-card-and-history-badge.test.js`, `tests/governance-users-error-codes.test.js` (DL-3), `Web.Tests`'te değeri yerelleştiriciden okuyan bir dosya (3 satır; DL-3) | değişmeden yeşil (X-6: `unauthorized-surface` güncelleme isterse izinle) |
| ölçüm AC'si — sabotaj yok, kanıt kayıt | — | AC-3 ve AC-25 (`git diff --name-only`), AC-6, AC-22 ve AC-27'nin tarayıcı kısmı (görüntü ve ölçü kaydı), AC-23 (security-agent kaydı), AC-24 (bayt karşılaştırması), AC-28 (dosya listesi ve satır numarasız içerik karşılaştırması), AC-36 (`git diff -U1` çıktısı), AC-32 (iki koşu kaydı), AC-33 (sabotaj kaydının kendisi) |

| Sabotaj | Dilim | AC | Üretim dosyasına tek değişiklik | Kırmızı |
|---|---|---|---|---|
| SB-1 | DL-1 | AC-2 | `_AccessDenied.cshtml` parçayı değil eski `div`'i çizer | (a) |
| SB-2 | DL-1 | AC-1 | parçaya `style="font-size:…"` ya da `h3` | (a) |
| SB-3 | DL-1 | AC-4 | `[dir=rtl]` aynalama kuralı silinir | (a) |
| SB-3b | DL-1 | AC-4b | `.diten-access-denied` yeniden `.wcn-system-page` seçici listesine eklenir ya da `.wcn-system-page` bildirimi değişir | (a) (`wcn-empty-card…` testi bu kuralı okumaz, G-4) |
| SB-3c | DL-1 | AC-5 | S1 kartına `403` metni eklenir | (a) |
| SB-3d | DL-1 | AC-20 | `diten-state.js` "Geri"yi geçmiş sayısına bakmadan gösterir | (a) |
| SB-3e | DL-1 | AC-20 | `diten-state.js`'ten `window.__ditenStateBound` bayrağı silinir | (a) (iki yüklemede `history.back` iki kez) |
| SB-3f | DL-1 | AC-2 | `_AccessDenied` kartının başlığı `h1` olur | (a) |
| SB-4 | DL-2 | AC-11 | `Status` eylemi menülü hâlin koşulları sağlanırken de `Layout = null` seçer | (b) |
| SB-5 | DL-2 | AC-11 | 403'te bir yönlendirme (`Redirect(...)`) döner | (b) (`Location` var) |
| SB-6 | DL-2 | AC-12 | kabuk seçimi menülü hâlin kullanıcı koşulunu atlar (her zaman kiracı kabuğu) | (b) |
| SB-6b | DL-2 | AC-10 | belge gezinmesi koşulu (`IsNavigation`) kaldırılır | (b) (AJAX/resim isteğinde kabuk ve menü çağrısı) |
| SB-6c | DL-2 | AC-10 | `Sec-Fetch-Dest` koşulu kaldırılır | (b) (`iframe` hedefli gezinmede kabuk çizilir) |
| SB-7 | DL-2 | AC-16 | kabuklu çizimdeki `try/catch` geri dönüşü silinir | (b) (boş 500) |
| SB-8 | DL-2 | AC-17, AC-16 | menüsüz görünüme `@inject Diten.Web.Services.IPermissionSnapshot` ya da `@inject IHtmlLocalizer<…>` eklenir | (c), (b) |
| SB-8b | DL-2 | AC-7 | `StatusPageViewModel.cs`'e sabit "Sayfa bulunamadı" yazılır | (c), (b) `en` yanıtı |
| SB-8c | DL-2 | AC-8 | `Status.cshtml`'e `misc-code` öğesi geri gelir | (c), (b) |
| SB-8d | DL-2 | AC-14 | kabuk içinde S2 `MarkAccessDenied` işaretini koymaz | (b) (yardım düğmesi çizilir) |
| SB-9 | DL-2 | AC-13 | platform aktörü için ana sayfa `/` yazılır | (b) |
| SB-10 | DL-2 | AC-18 | hata numarası `Activity.Current?.Id` (tam biçim) ya da istisna iletisi gösterilir | (b) |
| SB-11 | DL-2 | AC-19 | `diten-state.js` yeniden denemede `location.reload()` | (c) |
| SB-11b | DL-2 | AC-19 | POST asıl istekte de "Yeniden Dene" çizilir | (b) |
| SB-13 | DL-2 | AC-15 | S4'e `<meta http-equiv="refresh">` ya da `Location` eklenir | (b) |
| SB-13b | DL-2 | AC-15 | S4 düğmesinin adresine `returnUrl=/Home/Status/401` eklenir | (b) (`returnUrl=/Home` iddiası) |
| SB-13d | DL-2 | AC-15 | S4 eylemi yanıta `Set-Cookie` başlığı ekler | (b) (S4 yanıtında `Set-Cookie`) |
| SB-13e | DL-2 | AC-15, AC-17 | `@Html.AntiForgeryToken()` S3 dalına taşınır | (b) (S3'te alan var), (c) |
| SB-14 | DL-2 | AC-21 | menüsüz sayfada kültür yerine sabit `en` | (b) |
| SB-15 | DL-2 | AC-9 | menüsüz sayfada `lang="tr"` sabit | (c) |
| SB-16 | DL-3 | AC-26 | `ripple: true` geri gelir | (d) |
| SB-16b | DL-3 | AC-26 | `success` türünden `backgroundColor: ''` silinir (varsayılan `#3dc763` döner) | (d) (satır içi zemin) |
| SB-17 | DL-3 | AC-27 | masaüstü üst kenar kuralı silinir (Notyf 20 px'e döner) | (d) |
| SB-18 | DL-3 | AC-27 | telefon kuralından `!important` düşer (Notyf satır içi hizası kazanır) | (d) |
| SB-19 | DL-3 | AC-26 | kapat düğmesinin `aria-label`'ı yazılmaz | (d) |
| SB-19b | DL-3 | AC-26 | hata kartının `role="alert"`'i `status` olur | (d) |
| SB-24 | DL-3 | AC-35 | `SharedResource.zh.resx`'te `ErrorOccurred` değeri eski metne (处理请求时发生错误。) döner | (d) |
| SB-25 | DL-3 | AC-36 | `SharedResource.fr.resx`'te `FailedToLoadData` değerine bir sözcük eklenir | AC-36 ölçümü (8 parça; üst bağlamı `ErrorOccurred` olmayan parça) |
| SB-20 | DL-4 | AC-29 | boş liste kartı `.add-new` olmadan da Ekle düğmesi çizer | (e) |
| SB-21 | DL-4 | AC-29 | `emptyTable` eski `DtEmptyTable` düz metnine döner | (e) |
| SB-21b | DL-4 | AC-31 | `paintLoadError` kartı başlıkta `DtLoadFailed`'ı kullanır | (e) (başlıkta `DtLoadFailed`'ın sahte değeri) |
| SB-21c | DL-4 | AC-31 | kart başlığı kodda noktalama silinerek üretilir (`.replace(/[.。]$/, '')`) | (e) (başlık tam `LLFT-sahte.` beklenir, `LLFT-sahte` çıkar; AC-31 kurgusu) |
| SB-21d | DL-4 | AC-31 | S6b'nin «Sıfırla» düğmesi çizilir ama tıklaması `#btnFilterReset`'e `click` vermez | (e) (kurgu i'de sayaç 0; kurgu ii'de süzgeç, arama ve sıralama değişmez, `draw` yok) |
| SB-21e | DL-4 | AC-31 | tıklamadan sonra odak arama kutusuna verilmez | (e) (`document.activeElement` arama kutusu değil) |
| SB-21f | DL-4 | AC-31 | kart düğmesi tam sıfırlama yerine yalnız aramayı temizler (`api.search('').draw()`) | (e) (kurgu ii'de süzgeç denetimi dolu, `api.order()` temel sırada değil) |
| SB-21g | DL-4 | AC-31 | düğme `#btnFilterReset` olmadan da çizilir | (e) (kurgu i'de `pvgResetFilter`'lı sayfanın kartında düğme var) |
| SB-21h | DL-4 | AC-31 | kart düğmesinin metni `Reset` yerine başka bir anahtardan alınır (ör. `DtRetry`) | (e) (düğme metni `RST-sahte` değil) |
| SB-22 | her dilim | AC-30 | bir yeni anahtar `SharedResource.zh.resx`'ten silinir | (f) |
| SB-23 | DL-4 | AC-34 | S6 seçimi yalnız `recordsTotal === 0`'a bakar (arama/süzgeç denetimi kaldırılır) | (e) |
| SB-23b | DL-4 | AC-34 | süzgeç formu olmayan sayfada da nötr S6b çizilir | (e) (formsuz, aramasız boş tabloda S6 beklenir) |

**ErrorOccurred ve testler (rev 05; `c47c22d7f`).** Eski metni bekleyen test **yoktur**: yedi eski değerin her biri için tam hâliyle
`git grep -n -F '<eski değer>' -- frontend/Diten.Web/tests frontend/Diten.Web.Tests` 0 satır verir; noktasız tr parçası («İşlem sırasında
bir hata oluştu») iki yorum satırında geçer (`frontend/Diten.Web/tests/tasks-blocked-transition-routing.test.js:92`,
`frontend/Diten.Web/tests/wcn-subtask-tick-and-pause.test.js:222`; ikisi de metni anlatır, iddia etmez). `ErrorOccurred` geçen test satırları (JS 30 dosya / 87 satır, C# 3 dosya / 5 satır):

| Grup | Ne yapar | Dosya:satır | Değişir mi | Dilim |
|---|---|---|---|---|
| T1 değeri kaynaktan okur | `SharedResource.{lang}.resx`'ten `ErrorOccurred`'ı okur, bildirimin bu değerle çağrıldığını iddia eder | `frontend/Diten.Web/tests/governance-users-error-codes.test.js:253-291` | hayır; yeni değerle yeşil kalmalı (AC-35, AC-32) | DL-3 |
| T2 sahte değer verir | `L.ErrorOccurred`'a sabit sahte metin koyar ("Bir hata oluştu.", "general", `TXT:ErrorOccurred` …) | ör. `frontend/Diten.Web/tests/diten-refusal.test.js:10`, `frontend/Diten.Web/tests/platform-tenant-modules-screen.test.js:47`, `frontend/Diten.Web/tests/procurement-invoice-match-error-l10n.test.js:81`, `frontend/Diten.Web/tests/task-types-active-gate.test.js:97`; C# `frontend/Diten.Web.Tests/Controllers/VisitQrCodesWebTests.W3EFix.cs:360` | hayır (resx'e bağlı değil) | — |
| T3 kaynak ya da anahtar adını denetler | betikte `ErrorOccurred` adının geçtiğini ya da eksik anahtar davranışını iddia eder | `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js:122`, `frontend/Diten.Web/tests/workcenter-next-l10n-key-guard.test.js:228-229`, `frontend/Diten.Web/tests/list-controlled-copy-server-real-datatables.test.js:159-163`, `frontend/Diten.Web/tests/tasks-surface-contract.test.js:278-284`, `frontend/Diten.Web/tests/governance-users-error-codes.test.js:311`; C# `frontend/Diten.Web.Tests/Procurement/ContractsErrorL10nTests.cs:108` | hayır (değere bağlı değil) | — |

T2 biçiminde bir JS test dosyası (9 satır) ve `Web.Tests`'te değeri yerelleştiriciden okuyan bir dosya (3 satır) bu pakette adıyla yazılmadı (kapsam dışı
yüzey); ikisi de eski değeri sabit yazmaz. Sonuç: hiçbir var olan test değişmez; DL-3 yeni AC-35'i (`tests/toast-card.test.js`) ve SB-24'ü
ekler; DL-1, DL-2 ve DL-4 `ErrorOccurred`'a dokunmaz.

**Kanıtın yeri.** Kabul kaydı her dilim için `docs/records/acceptance-reports/<kabul ayı>/mod-0286-fu07-dl<n>-01/` altına yazılır (sayılar,
komutlar, commit'ler, sabotaj sonuçları, sahibin sözü). Ekran görüntüleri açık depoya konmaz; CT'nin depo dışı kanıt klasöründe durur ve
kayıtta adı ve sha256'sıyla listelenir (ör. `S3-shell-360-ar-dark-after.png`).

## Page Help (UXH-001)

Uygulanmaz: yeni modül sayfası yok; durum sayfaları sayfa yardımı çizmez (AC-14).

## Ready-for-dev Checklist

- [ ] Künye zorunlu alanları dolu; `shell: none`, `golden_reference: none`, `entity_base` gerekçeli; `risk` HIGH gerekçeli
- [ ] Layout & Shell Contract'ta `_LayoutTenantShell`, `_LayoutPlatformAdmin` ve `Layout = null` seçimi açık; AC-10, AC-11, AC-12, AC-16, AC-24 ölçer
- [ ] Backend: servis yok, yazılı; Frontend File Contract ve liste ekranı dokunma protokolünün gerekmediği yazılı
- [ ] Validation Rules, Failure Path (güvencenin sınırı dahil), Authorization (security-agent listesi), Gateway, Audited Events, Page Help yazılı
- [ ] AC'ler `AC-n (zorunlu|isteğe bağlı)`; dilim eşlemesi yazılı; her davranış AC'sinin adlı sabotajı, her ölçüm AC'sinin kanıt yeri var
- [ ] DCP-002 ön kontrolü OK; registry satırı duruyor (birleşmede FU06 satırının altına)
- [ ] Bu baytların bağımsız incelemesi UYGUN, açık ENGEL yok; onay satırı aynı baytlara bağlı (dört dilim; `whole_pack` gerekmez; DL-3 ayrı WP olabilir)
- [ ] **DL-2 için:** O-4, O-5, O-6 sahip kararı; O-7 (MOD-0018-FU9 etiketli dosyalar; X-3 için MOD-0029-FU04C) izin kaydı; X-10 (S4 düğmesinin hedefi; Auth sahibiyle ayrı iş)
- [x] **DL-4 için:** O-1 ve O-2 kararı (evet; karar kaydı 2026-12-28): DL-4 S6, S6b, S6c; AC-29, AC-31, AC-34 zorunlu
- [ ] O-8 kararı (anadili okuması kapı mı)
- [x] O-3 kararı (sahip, 2026-12-29, «Yenisi olsun»); `ErrorOccurred` 7 dil metni Localization'da; AC-35, AC-36, SB-24 ve SB-25 yazılı (DL-3)
- [x] O-11a, O-11b (evet) ve O-12 (hayır) kararları (sahip, 2026-12-29); uygulamaları FU07-T10 ve FU07-T9'da, bu paketin dışında
- [ ] Ortak dosya izinleri tablosundaki "bekleniyor" satırları (dosya yazma izni onay satırıyla ve XMC kayıtlarıyla gelir)
- [ ] FU04 DL-2 ve FU06 birleşti (DL-1, DL-3); FU05 birleşti (DL-4); iş tabanında satır atıfları yeniden ölçüldü

**Teslim kontrol listesi, her dilim için ayrı:** o dilimin zorunlu AC'leri kanıtıyla kabul kaydında; sabotajlar kayıtlı; DL-1 ve DL-3'te
sahibin göz kontrolü kayıtlı; PR yalnız o dilimin dosyaları, CI yeşil; ancak bundan sonra sahibin ayrıca vereceği izinle gönderilir ve
ana dala alınır.

## Dağıtım ve geri alma

- **Dağıtım:** yalnız Web; servis, veri, yapılandırma ya da dağıtım sonrası adım yok. Sürüm notları: DL-1 "Yetkiniz olmayan sayfada ana
  sayfaya ve geriye dönüş düğmeleri"; DL-2 "Hata ve durum sayfaları dilinizde ve menünüzle açılır"; DL-3 "Bildirimler beyaz kart olarak üst
  çubuğun altında (telefonda ekranın altında) görünür; genel hata yazısı ne yapılacağını söyler"; DL-4 "Boş listeler ne yapılacağını söyler".
- **Gözlem:** canlıda bir 404 adresi, bir yetkisiz sayfa, bir kayıt bildirimi ve bir hata bildirimi (yeni genel metin, `tr` ve bir başka
  dil) açılır; (f) sınıfının sunucuda çizilen yüzeyleri de gözlemde açılır; günlükte menüsüz geri dönüş kaydı sayılır.
- **Geri alma:** her dilimin PR'ı tek commit'le geri alınır (`git revert`); veri göçü yok. DL-2 geri alınırsa bugünkü menüsüz üç sayfa geri gelir.
  DL-3 geri alınırsa bildirimin eski görünüşü **ve** `ErrorOccurred`'ın eski değeri 7 dilde birlikte döner (aynı commit). Değer satırı
  yerinde değiştiği için geri alma, sonradan dosya sonuna anahtar ekleyen DL-1/DL-2/DL-4 satırlarıyla çakışmaz; aynı satırı başka bir iş
  değiştirdiyse (ör. FU07-T9/T10) çakışma elle çözülür. Yalnız metni geri almak gerekirse (görünüş kalsın) 7 değer satırı tek commit'le
  eski metne döner; tablo Localization'da yazılıdır.

## Implementation Notes

1. **Ölçüm yöntemi.** `cdb3af677` temiz ağaç; `git grep -n`, `sed -n`, salt okunur Python; çizim HTML'inin gömülü CSS'i (`.m-toast`,
   `diten-state*`) ve kurucu betiği (`st()`, `bt()`, `BI`, `S`) okundu. Paketlenmiş `notyf.js` kaçışları çözülerek okundu. Derleme, test ve
   tarayıcı koşusu yapılmadı.
2. **Dosyaların son değişikliği ve etiketler (sahiplik ölçümü; F-7).** `HomeController.cs` `1e20701ef` (2026-06-12, "FE-A-core", 5 commit);
   `StatusPageViewModel.cs` `1e20701ef`; `Views/Home/Status.cshtml`, `Views/Shared/Error.cshtml`, `error-pages.css`, `error-pages.js`
   `1deb2947e` (2026-06-22); `NotAuthorized.cshtml`, `ErrorController.cs` `b026a0081` (2026-06-30); `_AccessDenied.cshtml` `a983fd917`
   (2026-10-12, WP-UX-COMMON-01); `_GlobalNotification.cshtml` `cc2500c2e` (2026-10-19, 12 commit).
   - **MOD-0029-FU04C** Controlled Documents (MOD-0029, registry `:130`) vekil yolunun etiketidir: `DocumentManagementControlledDocumentsController.cs:499`
     ("navigation 401/403 → friendly Not Authorized page") ve aynı yorum sekiz DocumentManagement denetleyicisinde daha; `ErrorController.cs:6`,
     `TenantShellProxyResponse.cs:7`, `diten-unauthorized.js:2`, `_LayoutTenantShell.cshtml:692`. Registry'de MOD-0029-FU04C satırı yoktur.
   - **MOD-0018-FU9 uyumsuzluğu (ayrı).** Registry `:76` MOD-0018-FU9'u "Platform Governance / RBAC Admin UI … No pack/frontend/gateway/runtime
     yet. [Non-executable]" diye yazar; kodda ise FE-A…FE-E çalışan Web kodu bu etiketi taşır (`HomeController.cs:8`, `Program.cs:139`,
     `RolesController.cs:13`, `UsersController.cs:15`, `PermissionsController.cs:14`, `RoleAssignmentsController.cs:13`,
     `UserRoleAssignmentsController.cs:13`, `Platform/PlatformSelfAccessController.cs:7`). Registry ile kod uyuşmaz; bu paket registry'nin o
     satırını değiştirmez (FU07-T8).
3. **Bildirimin satır içi stilleri (F-2).** Notyf her kartta kabın `justify-content` ve `align-items` değerini satır içi yazar
   (`adjustContainerAlignment`) ve tür rengini ripple'a ya da karta satır içi yazar (`_buildNotificationCard`); simge rengi de varsayılan
   olarak aynı renktir. CSS'in telefon hizası bu yüzden ya `!important` ister ya da kabı değil kartı konumlar; renk ise kurulum seçenekleriyle
   (boş `background` / `backgroundColor`) kapatılır. Alternatif (Notyf'i ekran genişliğine göre farklı `position` ile kurmak) pencere
   döndürülünce eski yerde kalır; önerilmez.
4. **Çizim ölçüleri.** Bildirim: masaüstü `inset-block-start: 5.25rem; inset-inline-end: 1.5rem`, `min-inline-size: 20rem`,
   `max-inline-size: 26rem`, iç pay `.875rem 1rem`, köşe `.625rem`; telefon (≤575.98 px) `inset-block: auto 1rem; inset-inline: 1rem`. Kart:
   eylemler arası `.75rem`, eylem üstü `1.5rem` (tabloda `1rem`), açıklama üstü `.5rem`, hata numarası `.8125rem`. Çizim 3.282 durumda
   (1200/768/360, 7 dil) taşma ölçmedi; düzeltmeler ikinci kez denetlenmedi (çizim notu).
5. **Plan.** Plan satırı bu pakete verilmedi (plan dosyası depoda değil); Teslim dilimleri tablosunda `plan kimliği yok` / `plan satırı yok`
   yazılıdır, değer uydurulmadı.
6. **Ölçülmedi.** (a) `WebApplicationFactory`'nin hangi ortam adıyla Development dışı açıldığı (Production gizli değerleri ister); (b) test
   kullanıcısı yardımcısının adı; (c) süzgeç formunun ortak işareti (AC-34; aday `id="filterForm"`, 120 görünüm, `c47c22d7f`); sıfırlama noktası rev 10'da ölçüldü (Owned Objects 2); (d) `RequestLocalizationOptions`
   varsayılan sağlayıcılarının `Accept-Language`'ı bu yapılandırmada gerçekten okuduğu (AC-21 ölçer); (e) FU04/FU05/FU06 birleşmiş hâlindeki
   satır numaraları; (f) bütün piksel değerlerinin tarayıcıdaki karşılığı; (g) `defer`'li betiğin kabuk gövdesinde tek kez yüklendiği
   (aynı sayfada iki kart olmaz; olursa betik çift bağlanmaya karşı korunur).
7. **`_AccessDenied` sayısı.** `cdb3af677`'de 188 görünümde 195 çağrı; çizim notu `4bfac330b`'de 187/193 sayıyordu.
8. **Gizli çizilen `_AccessDenied` (G-1, ölçüm notu).** `cdb3af677`'de 6 görünüm kartı `<div … hidden>` içinde çizer ve API 403'ünde
   betikle açar: `SupplyChain/Carriers/Index.cshtml:32`, `SupplyChain/Claims/Index.cshtml:41`, `SupplyChain/Loads/Index.cshtml:32`,
   `SupplyChain/Shipments/Index.cshtml:48`, `SupplyChain/CapacityPlans/Details.cshtml:99`, `SupplyChain/SandopPlans/Details.cshtml:84`
   (`git grep -n 'hidden><partial name="_AccessDenied"' -- Views`). Bu sayfalar kendi başlığını da çizer; bu yüzden `_AccessDenied`
   kartı `h2.h4` taşır. Dosyaları değişmez (X-5); AC-6'nın tarayıcı ölçümüne Carriers listesi eklenir.

## Follow-up Items

| FU | Madde | Sahip | Ertelenirse regresyon |
|---|---|---|---|
| FU07-T1 | Bakım ekranı, yükleniyor durumları, giriş/parola ekranları, e-postalar (çizim 10a–10e) | MOD-0286 / ilgili modüller | 🟢 bugünkü hâl |
| FU07-T2 | Vekil üzerinden gelen 401/403 gezinmesi (`TenantShellProxyResponse.cs:27-30`, 10 denetleyici) `/Error/NotAuthorized`'a yönlendirir (UAS-001 §2) | O-9; MOD-0029 (Controlled Documents) sahibi ve PVG | 🟡 adres değişir; X-3 izni yoksa eski görünüş kalır |
| FU07-T3 | AJAX 401/403 bildirimi ve tablodaki `DtLoadNoPermission` hâli (UAS-001 §6 "boş liste yetkisizlik anlamına gelmez") | MOD-0286 + UAS-001 sahibi | 🟢 bugünkü hâl |
| FU07-T4 | Tema birincil düğme kontrastı 4,05 ve kırmızı düğme 3,52 (hedef 4,5) | MOD-0286 (tema) | 🟡 erişilebilirlik açığı sürer |
| FU07-T5 | `SharedResource` fr/es/zh/ar/ru'da 35 eksik anahtar (en/tr 759, öteki 724) | l10n / ilgili modüller | 🟡 eksik dilde İngilizce görünür |
| FU07-T6 | S4 yalnız 401 durum yüzeylerinde; öteki yollar bugünkü gibi kalır (Auth sahibiyle ayrı iş) | MOD-0018 | 🟢 bugünkü hâl |
| FU07-T7 | Giriş/çıkış akışıyla ilgili bir konu Auth sahibine depo dışından iletildi. | MOD-0018 (Auth) | — depo dışı kayıt |
| FU07-T8 | Registry MOD-0018-FU9 satırı ("no runtime yet") ile kodda FE-A…FE-E etiketli çalışan Web kodu uyuşmaz; MOD-0029-FU04C registry'de yok | registry sahibi / Enterprise Architect | 🟢 belge açığı |
| FU07-T9 | Sayfa kaynaklarındaki 18 `ErrorOccurred` kopyası (Tasks 7, Görev Merkezi 7, Denetim Günlüğü 2, Denetim Saklama 2; X-9) yeni genel metne hizalanması: bu pakette hayır (O-12 kapandı); ayrı iş olarak o sayfaların sahiplerine sorulur | ilgili sayfa sahipleri (XMC-001) | 🟡 bu dört sayfa grubu eski genel metni göstermeye devam eder (tutarsızlık; regresyon değil) |
| FU07-T10 | Yükleme hatası sınıfı (b): 76 dosyada 131 satır `ErrorOccurred` yerine ayrı anahtarı (var olan ve kullanılmayan anahtar: O-11a sahip kararı; adı `FailedToLoadData`: yazar önerisi) kullanır; `FailedToLoadData` değeri tr «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.» (O-11b kapandı). Öteki 6 dil: yazar önerisi — l10n-agent taslak çeviri yapar, metin durum ekranı metin listesine eklenir ve sahibe onaylatılır; bu FU07-T10'un ön koşuludur (sahip kararı değildir). Değeri MOD-0286 yazar; kendi `ajax` işlevinde hatayı boş veriye çeviren DataTables sayfaları (30 dosya / 35 satır) yükleme hatasını ortak yola verir | her modülün sahibi (XMC-001); MOD-0286 kalıbı yazar | 🟡 yükleme hatasında "işlem tamamlanamadı" görünür; DL-4'ten sonra bu sayfalarda hata bildirimiyle birlikte S6 kartı görünür |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Ortak durum kartı (çekirdek): parça, model, stil, davranış betiği, `_AccessDenied` S1 kartı ve iki düğmesi, Görev Merkezi seçici ayrımı, anahtarlar; ürün bugünkünden kötü olmaz (yalnız menü içi yetkisiz kartının görünüşü ve düğmeleri değişir) | Owned Objects, Repo Scope, Layout & Shell Contract, Frontend File Contract, Localization, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-2 | Durum sayfaları: menü kuralı (Owned Objects 3), düzen çökerse menüsüz, metin denetleyiciden, Yeniden Dene / Geri / S4 düğmesi (hedefi X-10), hata numarası, dil ve yön; güvenlik incelemesi (DL-1'e dayanır; `NotAuthorized` yalnız X-3 izniyle) | Owned Objects, Repo Scope, Dependencies, Layout & Shell Contract, Authorization Convention, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | Bildirim kartı ve yeri (DL-1'den bağımsız; tek başına birleşebilir, öteki dilimler ve O-7/O-9 bekletmez): beyaz kart, renkli simge, `bx-x`, rol, masaüstünde üst çubuğun altı, telefonda alt; stil parçadan çıkar; `ErrorOccurred` yeni genel hata metni 7 dilde (O-3 kapandı; çağıranlar ve sayfa kopyaları değişmez) | Owned Objects, Repo Scope, Dependencies, Localization, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-4 | Tabloda boş liste kartı (yalnız arama ve süzgeç yokken), sonuç yok (S6b) ve yüklenemedi (S6c) kartları (O-1/O-2 kapandı; DL-1'e dayanır; FU05'ten sonra) | Owned Objects, Repo Scope, Dependencies, Localization, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |

Her dilim ürünü bugünkünden kötü bırakmaz: DL-1 yalnız var olan menü içi kartı değiştirir; DL-2 menüsüz yolu korur ve menülü hâli yalnız
oturumlu belge gezinmesinde açar; DL-3 çağıranları değiştirmez; DL-4 yalnız boş listenin içini çizer. Onay satırı dilimleri ayrı WP'lere
verebilir.

## Açık kararlar

Sahip: K3. "Öneri" sütunu yazarın önerisidir, sahip kararı değildir.

| # | Karar | Öneri | Gerekçe | SAP / Oracle | Karar veren ve sözü | Durum |
|---|---|---|---|---|---|---|
| O-1 | Boş listenin "sonuç yok" hâli A kartı olsun mu (`bx-search-alt`, "Eşleşen kayıt bulunamadı"; düğme adı "Filtreleri Temizle" paketin O-1 önerisindeki addır, sahibe sorulan soruda yoktur: karar kaydı, satır 19)? | Evet | Başlık anahtarı zaten var (`DtZeroRecords`); süzgeçli boş liste ile hiç kaydı olmayan liste bugün kullanıcıya farklı şey söylemiyor; tek iş süzgeç sıfırlamanın ortak noktasını bulmak | Fiori ve Redwood boş durum kalıbı "veri yok" ile "sonuç yok"u ayırır ve süzgeç temizleme eylemi verir | Sahip, 2026-12-28 (CT · Destek), karar kaydı: «1. ok / 2. ok» (ikinci soruya yanıt) | **kapandı (evet)**; DL-4 zorunlu kapsamı, AC-31 |
| O-2 | "Yüklenemedi" hâli A kartı olsun mu (`bx-error-circle`, "Liste yüklenemedi", "Yeniden Dene")? | Evet | Hâl ve düğme bugün var (`dt-defaults.js:378-409`); yalnız görünüş, noktasız başlık anahtarı ve bir açıklama satırı eklenir; davranış değişmez | Fiori ve Redwood yükleme hatasını tablonun içinde yeniden deneme eylemiyle gösterir | Sahip, 2026-12-28 (CT · Destek), karar kaydı: «1. ok / 2. ok» (ikinci soruya yanıt) | **kapandı (evet)**; DL-4 zorunlu kapsamı, AC-31 |
| O-3 | Bildirimde genel hata yazısı: `ErrorOccurred` değeri "İşlem tamamlanamadı. Yeniden deneyin; sürerse yöneticinize haber verin." olsun mu (7 dil)? | Evet, DL-3 ile | Bugünkü değer ("İşlem sırasında bir hata oluştu.") ne yapılacağını söylemez (UAS-001 §5'in ruhu); tek anahtar değeri değişir, çağıran değişmez | Fiori ve Redwood ileti yönergeleri hatada sonraki adımı söyler | Sahip, CT · 4Modul aktarımı, 2026-12-29: **«Yenisi olsun».** Kaynak: durum ekranı metin listesi; bu metin sahip onaylıdır (O-3); 7 dil Localization'da | **kapandı** (DL-3, AC-35) |
| O-4 | "Ulaşılamıyor" (S5) hangi durumda ve menüyle mi? | 502/503/504 ve Gateway'e ulaşılamayan istisna (`HttpRequestException`, zaman aşımı) S5'i açar; menü S3'ün kuralıyla (oturumlu belge gezinmesinde menülü, çökerse menüsüz) | Sahibin sözü (karar kaydı, 2026-12-28): «Ulaşılamıyor olsun.» Yorum: söz menüyü söylemiyor; çizim S5'i hem menülü hem menüsüz çizdi; menü bileşeni zaten "best-effort" (`_LayoutTenantShell.cshtml:411-415`) | — | bekleniyor | açık |
| O-5 | POST (form gönderimi) sonrası hata sayfasında "Yeniden Dene" | Çizilmez; yerine "Geri" (forma döner) | Formu yeniden göndermek yinelenen kayıt yaratabilir; POST adresine GET başka eyleme ya da 404'e düşebilir | Oracle ve SAP hata sayfasında formu yeniden göndermez | bekleniyor | açık |
| O-6 | Sayfa adı bilinmeyen 403 (`/Home/Status/403`) başlığı | Yeni anahtar `AccessDeniedTitleGeneric` ("Bu sayfaya erişim yetkiniz yok"), 7 dil; durum ekranı metin listesinde yok, l10n-agent yazar, O-8 okumasına girer | Yeniden çalıştırmada sayfanın adı yoktur; `{0}` boş kalırsa “” görünür | — | bekleniyor | açık |
| O-7 | XMC-001 sahipliği ve izni. (a) **MOD-0018-FU9 (FE-A-core)** etiketli `HomeController.cs`, `StatusPageViewModel.cs`, `ErrorViewModel.cs`, `Status.cshtml`, `Error.cshtml`, `error-pages.*` (X-2); registry bu çocuğu "runtime yok" diye yazar, kodda çalışan FE-A…FE-E vardır (Implementation Notes 2). (b) **MOD-0029-FU04C** etiketli `NotAuthorized.cshtml`, `ErrorController.cs` (X-3): etiket Controlled Documents (MOD-0029) vekil yolunundur (`DocumentManagementControlledDocumentsController.cs:499`) | (a) MOD-0018 sahibinin izni DL-2'den önce kaydedilir; (b) Controlled Documents sahibinin izni; gelmezse DL-2 `NotAuthorized`'a dokunmaz (Module Summary'deki satır geçerli kalır). İkisi sahibe, gerekirse Beste'ye sorulur | CT kaydı sahipliği tek başına belirlemez (CT · 4Modul, rev 02); iki etiketin sahibi registry'den çıkmıyor | — | bekleniyor (karar kaydı, "Sınır": dosya izni ayrıca sorulacak) | açık |
| O-8 | Çevirilerin anadili okuması | Kapı değil; ama `ar` ve `zh` canlıya çıkmadan önce bir anadili okuması (DL-1 ve DL-2'nin metinleri ve DL-3'ün `ErrorOccurred` metni); okunmayan dil kabul kaydında risk olarak yazılır | Durum ekranı metin listesi "anadili olan biri tarafından okunmadı" der; Arapça RTL ve Çince en riskli; tr/en ekipçe okunur | — | bekleniyor | açık |
| O-9 | Vekilin gezinme 401/403 yönlendirmesi (`TenantShellProxyResponse.cs:27-30`) | **Kapsam dışı (CT kararı, tur 1 F-9).** FU07-T2 | Dosya başka modül etiketlidir; davranış değişikliği indirme/önizleme yollarını etkiler, ayrı ölçüm ister | UAS-001 §2: SAP, Oracle ve Workday yetkisiz ekranı kendi yerinde açıklar | CT teknik kararı (tur 1 sonrası) | kapandı (kapsam dışı) |
| O-10 | Sıra ve hedef | DL-3 FU06'dan hemen sonra ve tek başına (01-10'a yetişebilir); DL-1, DL-2, DL-4 01-10'dan sonra; hedef 2027-01-17 | Dependencies tahmin tablosu; DL-2 iki izin ve güvenlik incelemesi bekler | — | bekleniyor | açık |
| O-11a | Yükleme hatası sınıfı (b) hangi anahtarı kullanacak? | Var olan `FailedToLoadData` (7 dilde var, kodda kullanılmıyor); çağıranların taşınması FU07-T10, bu paket değil | Yeni anahtar eklemek kullanılmayan bir eş anlamlı bırakır; 76 dosyayı bu pakete almak XMC-001 ile onlarca modül izni ister ve DL-3'ü bekletir | Fiori ve Redwood "veri yüklenemedi" ile "işlem başarısız"ı ayrı iletilerle verir | Sahip, 2026-12-29 (soru: CT · Destek'in sahibe mesajı; yanıt CT · 4Modul aktarımı): «6 sorunun hepsinde önerdiğin gibi olsun.» (kayıttaki sözün ilk cümlesi) Soru: «FU07 O-11: Liste ya da sayfa yüklenemeyince ayrı bir metin gösterilsin mi: «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.»? Önerim evet. Bu metin, var olan ama kullanılmayan bir anahtara yazılır; geçiş ayrı bir iş olur.» | **kapandı (evet):** sahip kararı metnin var olan ve kullanılmayan bir anahtara yazılmasıdır; anahtarın adı `FailedToLoadData` yazar önerisidir (soruda ad geçmez); geçiş FU07-T10, bu paketin kapsamı dışında |
| O-11b | O anahtarın değeri ne olacak? | tr «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.» | Bugünkü değer (tr «Veri yüklenemedi. Lütfen daha sonra tekrar deneyin.») durumu doğru adlandırır ama "yöneticinize haber verin" adımını taşımaz ve O-3'ün tonundan ayrılır | — | aynı söz ve soru (O-11a) | **kapandı (evet):** Sahip kararı: tr değeri «Bilgiler yüklenemedi. Yeniden deneyin; sürerse yöneticinize haber verin.» (anahtarın adı yazar önerisi, O-11a). Öteki 6 dil: yazar önerisi — l10n-agent taslak çeviri yapar, metin durum ekranı metin listesine eklenir ve sahibe onaylatılır; bu FU07-T10'un ön koşuludur (sahip kararı değildir). Soru geçiş için yalnız "Bu metin, var olan ama kullanılmayan bir anahtara yazılır; geçiş ayrı bir iş olur." diyordu; değerin FU07-T10'da MOD-0286 tarafından yazılması ve çağıranların taşınması yazar önerisidir (sahip kararı değil); bu paketin kapsamı dışında |
| O-12 | Sayfa kaynaklarındaki 18 `ErrorOccurred` kopyası (X-9) yeni metne hizalansın mı? | Bu pakette hayır; dört sayfa grubunun sahibine FU07-T9 olarak sorulur; hizalanırsa kiracı sayfası 7 dil, platform sayfası en/tr | Dosyalar başka modüllerin (XMC-001); Tasks kopyası bilerek yerel tutuluyor (yorum: ortak kaynağa bağlılık bir kez anahtarın ham adını ekrana çıkarmış; `frontend/Diten.Web/Views/Tasks/_IndexL10n.cshtml:185-188`), kaldırılması o modülün kararıdır | — | Sahip, CT · 4Modul aktarımı, 2026-12-29: «6 sorunun hepsinde önerdiğin gibi olsun.» (kayıttaki sözün ilk cümlesi) Soru: «FU07 O-12: Kendi hata metnini taşıyan 18 sayfa kopyası bu pakette yeni metne çekilsin mi? Önerim hayır. Bunu o sayfaların sahiplerine ayrı iş olarak soralım.» | **kapandı (hayır):** FU07-T9 ayrı iş |

**XMC-001 (`.antigravity/rules/cross-module-change-consent.md` §2: paylaşılan bileşen "her zaman sorulur").**

| # | Alan / dosya | Sahip alan / modül | Ne değişir | Karar |
|---|---|---|---|---|
| X-1 | `_GlobalNotification.cshtml`, `dt-defaults.js`, `backbone-custom.css` (bu paketin blokları), yeni `_StatePanel`, `shared/diten-state.js` | platform-shared-services / MOD-0286 (sahip K3) | bildirim görünüşü ve yeri, boş liste, durum kartı stili ve davranışı | bekleniyor (paketin onayıyla birlikte; sahip sözleri dosya izni değildir: karar kaydı, "Sınır") |
| X-2 | `HomeController.cs`, `StatusPageViewModel.cs`, `ErrorViewModel.cs`, `Views/Home/Status.cshtml`, `Views/Shared/Error.cshtml`, `error-pages.css`, `error-pages.js` | MOD-0018-FU9 etiketi ("FE-A-core"; registry ile uyumsuz, O-7 a) | menü kararı, metin, düğmeler, hata numarası | O-7 (bekleniyor) |
| X-3 | `Views/Shared/NotAuthorized.cshtml` (ve gerekirse `ErrorController.cs`) | MOD-0029-FU04C etiketi = Controlled Documents (MOD-0029) vekil yolu | S1/S4 ortak görünüm ve metin (yönlendirme kalır) | O-7 b (bekleniyor); izin yoksa dosyalar değişmez |
| X-4 | `Views/Shared/_AccessDenied.cshtml` | UAS-001 ortak parçası (WP-UX-COMMON-01) | gövde S1 kartı + iki düğme | bekleniyor; öneri: MOD-0286 sahibi (sayfa kalıbı) izin verir, UAS-001 kural sahibi bilgilendirilir |
| X-5 | 195 `_AccessDenied` çağrısı (188 görünüm), `showToast` çağıranları, bütün DataTables listeleri | ilgili modüller | **hiçbir dosyaları değişmez**; görünüş ortak dosyadan değişir | ayrı izin gerekmez (yazar okuması; CT teyit eder): paylaşılan bileşen değişikliği X-1/X-4'te sorulur |
| X-6 | `tests/unauthorized-surface.test.js` | UAS-001 | yalnız güncelleme gerekirse | gerekirse sorulur |
| X-7 | `SharedResource.*.resx` (7 dil) | ortak | yeni anahtarlar; `AccessDeniedTitle` değeri, es `AccessDeniedMessage`; `ErrorOccurred` değeri (O-3 kapandı, DL-3; bütün modüllerde görünür: 1087 satırlık kullanımın gösteren sınıfları (a)–(c), Localization) | X-1 ile birlikte; tek yazar sırası Dependencies'te. `ErrorOccurred` metnini sahip seçti (O-3); çağıran modüllerin dosyaları değişmez (X-5'in mantığı) |
| X-8 | `backbone-custom.css:6692-6703` ortak seçici satırı | Görev Merkezi (`WorkCenterNext`, `.wcn-system-page`) | yalnız `.diten-access-denied` seçici listesinden çıkar; `.wcn-system-*` bildirimleri ve Görev Merkezi görünüşü değişmez (AC-4b) | bekleniyor (paylaşılan kural; Görev Merkezi sahibine bilgi ve onay) |
| X-9 | Kendi `ErrorOccurred` kopyasını taşıyan sayfa kaynakları: `Resources/Views/Tasks/TasksIndex.*.resx` (7), `Resources/Views/WorkCenterNext/WorkCenterNextIndex.*.resx` (7), `Resources/Views/Platform/AuditLog/AuditLogIndex.{en,tr}.resx` ve `Resources/Views/Platform/AuditRetention/AuditRetentionIndex.{en,tr}.resx` (`Common.ErrorOccurred`) | Tasks, Görev Merkezi, Platform Denetim | **değişmez** (AC-35, AC-25) | izin istenmez; O-12 kapandı (hayır); hizalama FU07-T9 ile ayrı iş olarak sahiplerine sorulur |
| X-10 | S4 "Giriş Yap" düğmesinin hedefi | MOD-0018 (Auth) | bu paket hedefi tanımlamaz; Auth sahibiyle ayrı iş (rev 10, 81628e86 incelemesi F-2) | bekleniyor; DL-2'nin ön koşulu |

XMC sayısı: başka modül etiketli değişen dosya grubu 2 (X-2, X-3 — X-3 koşullu); paylaşılan parça ve kural 2 (X-4, X-8); MOD-0286'nın kendi
dosyaları (X-1, X-7); değişmeyen, yalnız bilgi verilen başka modül kaynakları 1 (X-9); Auth sahibiyle ayrı iş 1 (X-10).

**Ortak dosya izinleri (rev 06).** Metin ve görünüş kararı ile dosyaya yazma izni ayrıdır. Bugüne kadar sahip yalnız görünüşü (karar kaydı, 2026-12-28),
boş listenin sonuç yok ve yüklenemedi kartlarını (O-1/O-2; karar kaydı, 2026-12-28), `ErrorOccurred`'ın yeni metnini (O-3) ve O-11/O-12 yönünü onayladı; hiçbir ortak dosya için **dosya yazma izni henüz verilmedi**. İzin, paketin
onay satırıyla (`execution/approvals/`, dilim WP'leri) ve XMC kayıtlarıyla gelir.

| Dosya | Dilim | Ne değişir | Gereken izin | Verilen karar ve yeri | Dosya izni |
|---|---|---|---|---|---|
| `Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` (7) | DL-1, DL-2, DL-3, DL-4 | DL-3: yalnız `ErrorOccurred` değeri; öteki dilimler: yeni anahtarlar, `AccessDeniedTitle`, es `AccessDeniedMessage` | X-7 (ortak dosya; MOD-0286 onay satırı); tek yazar kuralı (F-15) | `ErrorOccurred` metni: sahip O-3, «Yenisi olsun» (CT · 4Modul aktarımı, 2026-12-29); öteki anahtarların metinleri: durum ekranı metin listesi, anadili okuması O-8 açık | **bekleniyor** (onay satırı) |
| `Views/Shared/_GlobalNotification.cshtml` | DL-3 | stil bloğu taşınır, Notyf kurulumu (renk, rol, kapat) | X-1 (MOD-0286 ortak bileşeni) | görünüş: sahip, karar kaydı 2026-12-28 («A kart, yani senin önerdiğin gibi yap. …») | **bekleniyor** (onay satırı; sahip sözleri dosya izni değildir) |
| `wwwroot/assets/css/backbone-custom.css` | DL-1, DL-3, DL-4 | bu paketin `diten-state` ve bildirim blokları; `.diten-access-denied`'ın ortak seçiciden ayrılması | X-1 (bloklar) ve X-8 (Görev Merkezi ile ortak seçici) | görünüş: karar kaydı 2026-12-28 | **bekleniyor** (onay satırı; X-8 için Görev Merkezi sahibinin bilgisi ve onayı) |
| `Views/Shared/_LayoutTenantShell.cshtml`, `Views/Shared/_LayoutPlatformAdmin.cshtml` (iki kabuk) | — | **değişmez** (Protected Paths; AC-24 bayt karşılaştırması) | izin gerekmez | — | gerekmez |
| Yeni testler: `tests/state-panel.test.js`, `tests/status-screens-l10n.test.js`, `tests/status-pages.test.js`, `tests/toast-card.test.js`, `tests/dt-empty-state.test.js`, `frontend/Diten.Web.Tests/StatusPages/StatusPageShellTests.cs` | ilgili dilim | yeni dosyalar (bu paketin kendi testleri) | paketin onay satırı | — | **bekleniyor** (onay satırı) |
| Var olan testler (Test Expectations (g) ve "ErrorOccurred ve testler") | DL-1 (X-6) | **değişmez**; yalnız `tests/unauthorized-surface.test.js` güncelleme isterse | X-6 (UAS-001), yalnız gerekirse | — | gerekirse sorulur |
| Yeni ortak parça: `Views/Shared/_StatePanel.cshtml`, `Models/Shared/StatePanelModel.cs`, `wwwroot/assets/js/shared/diten-state.js` | DL-1 | yeni dosyalar (ortak durum kartı) | X-1 (MOD-0286 ortak bileşeni) | görünüş: karar kaydı 2026-12-28 | **bekleniyor** (onay satırı) |
| `Views/Home/StatusBare.cshtml` (gerekirse) | DL-2 | yeni menüsüz görünüm (gerekirse) | X-2 ile birlikte (O-7 a) | — | **bekleniyor** (onay satırı ve O-7) |
| Ötekiler: `Views/Shared/_AccessDenied.cshtml` (X-4), `wwwroot/assets/js/dt-defaults.js` (X-1), DL-2 dosyaları (X-2), `NotAuthorized.cshtml` / `ErrorController.cs` (X-3) | DL-1, DL-4, DL-2 | XMC tablosundaki gibi | X-1…X-4, O-7 | — | **bekleniyor** |

## Revizyon geçmişi

| Revizyon | Tarih | Not |
|---|---|---|
| rev 01 | 2026-12-28 | İlk taslak (sha256 `90c877f8…7da8a`). Kaynak: ortak durum ekranları işi, sahibin 2026-12-28 görünüş sözleri (bugün karar kaydında), üç tasarım dosyası. |
| rev 02 | 2026-12-28 | Bağımsız inceleme tur 1 (UYGUN DEĞİL; 1 engel, 8 orta, 7 düşük) bulgularının hepsi kabul edildi ve kodla doğrulandı; CT teknik kararları (F-1 S4 düğmesi, F-5 belge gezinmesi, F-9 kapsam dışı + sınır satırı, F-3 metin denetleyiciden) ve CT · 4Modul istekleri işlendi; tahmin 34,25 saat. Kapanışlar "Değişiklik notu (revizyon 02)" tablosunda. |
| rev 03 | 2026-12-28 | Bağımsız inceleme tur 2 (son; UYGUN, F-1…F-16 kapandı) düşük bulguları G-1…G-6 CT kararlarıyla işlendi: `diten-state.js` tek sefer bayrağı, `_AccessDenied` başlığı `h2.h4`, S4 dalında sahtecilik koruma alanı, `Sec-Fetch-Dest: document` koşulu ve `IsNavigation` bağımlılığı, SB-3b düzeltmesi, SB-21b/21c ayrımı, formsuz sayfada S6; tahmin 35,25 saat (+1). Kapanışlar "Değişiklik notu (revizyon 03)" tablosunda. |
| rev 04 | 2026-12-28 | FU07-T7 metni depo dışı kayda taşındı; ilgili cümleler nötr yazıldı. Davranış, kabul ölçütleri, sabotajlar ve tahmin değişmedi (35,25 saat). |
| rev 05 | 2026-12-29 | rev 05 — O-3 kapandı (yeni genel hata metni), ErrorOccurred ayrımı. Sahibin sözü «Yenisi olsun» (CT · 4Modul aktarımı); `ErrorOccurred` 7 dil metni durum ekranı metin listesinden (bu metin sahip onaylı: O-3, 2026-12-29) Localization'a yazıldı ve DL-3'e bağlandı. `ErrorOccurred` kullanımı `c47c22d7f`'de ölçüldü (581 dosya / 1087 satır) ve sınıflandı: işlem (a) 328, yükleme (b) 131, genel (c) 166, taşıma 364, test 87, öteki 11. (b) için ayrı anahtar önerisi `FailedToLoadData` (O-11); 18 sayfa kopyası değişmez (X-9, O-12); eski metni bekleyen test yok. Yeni AC-35, SB-24, FU07-T9, FU07-T10; AC-27, AC-28, Failure Path, geri alma güncellendi; tahmin 35,5 saat (+0,25). Kapanışlar "Değişiklik notu (revizyon 05)" tablosunda. |
| rev 06 | 2026-12-29 | rev 06 — 24cf5ecc incelemesi (KOŞULLU) F-1…F-10: AC-28 satır numarasız ölçüte geçti; yeni AC-36 ve SB-25 (`SharedResource`'ta yalnız `ErrorOccurred` değeri değişir); DL-3 kapsamı Ownership, Owned Objects 7 ve Dependencies'te ortak resx'i de anar; resx sırası; test ölçümü düzeltmesi; `Web.Tests` dosyası (3 satır) ve (f) notu; sınıflama betiği adı ve sha256'sı; F-8 dayanağı; metin listesi bağlayıcı kaynaklara eklendi; O-11 -> O-11a / O-11b; sahip O-11 evet, O-12 hayır (2026-12-29); "Ortak dosya izinleri" tablosu. Tahmin değişmedi (35,5 saat). Kapanışlar "Değişiklik notu (revizyon 06)" tablosunda. |
| rev 07 | 2026-12-29 | rev 07 — 62d3da65 incelemesi F-1…F-6: taban tek tanım (`git merge-base HEAD origin/main`, PR'dan önce yeniden ölçülür); öteki 6 dilin üretimi sahip kararı değil, yazar önerisi ve FU07-T10 ön koşulu; kaynak tablosunda tek metin listesi satırı; kanal; izin tablosuna DL-1 ortak parçaları ve `StatusBare.cshtml`; DL-2 Repo Scope ve AC-25'e `SharedResource`. Davranış ve tahmin değişmedi (35,5 saat). Kapanışlar "Değişiklik notu (revizyon 07)" tablosunda. |
| rev 08 | 2026-12-29 | rev 08 — 58ab3738 incelemesi F-1…F-5; içerik ve kapsam değişmedi: metin listesine tek ad ("durum ekranı metin listesi"), kaynak tablosunda tam sha256, FU07-T10 yazımı ve geçişi yazar önerisi diye ayrıldı, taban parantezi, DL-4 Repo Scope ve AC-25'e `SharedResource`. Kapanışlar "Değişiklik notu (revizyon 08)" tablosunda. |
| rev 09 | 2026-12-29 | rev 09 — sahip karar kaydına geçiş; 5756dd1f incelemesi F-1…F-5: eski çalışma kaydı atıfları ve yerel commit'ler çıktı, dayanak karar kaydı; üç yorum ayrıca işaretlendi; çizim notu ayrıntı kaynağı; rev 08 notunun düzeltmesi; kaynak tablosu başlığı; izin tablosunda tam ad; FU07-T10 yazımı yazar önerisi diye etiketlendi; O-1/O-2 kapandı (karar kaydı), DL-4 kapsamı S6b/S6c ile genişledi, tahmin +1,5 saat (37). Kapanışlar "Değişiklik notu (revizyon 09)" tablosunda. |
| rev 10 | 2026-12-29 | rev 10 — 81628e86 incelemesi F-1…F-7: giriş ve oturum ayrıntısı paketten çıktı, S4 ekran düzeyinde, düğmenin hedefi Auth sahibiyle ayrı iş (X-10, DL-2 ön koşulu), SB-13c kaldırıldı; AC-31 "Filtreleri Temizle" davranışı (CT kararı, CT · 4Modul) kodda ölçüldü, yeni SB-21d ve SB-21e, SB-21c kurgusu; O-4 ve kapsam dışı satırı karar kaydı sözlerine dayandı; izin kapsamı karar kaydının "Sınır"ına dayandı; `FailedToLoadData` adı yazar önerisi; alıntı ön ekleri kalktı; O-1/O-2 notu. Tahmin değişmedi (37 saat). Kapanışlar "Değişiklik notu (revizyon 10)" tablosunda. |
| rev 11 | 2026-12-29 | rev 11 — aefdfaca incelemesi F-1…F-4 ve CT · 4Modul isteği: S6b düğmesi «Sıfırla» ve bugünkü tam sıfırlama (yalnız süzgeç ve arama yolu ortak dosyasız kurulamıyor; kanıt Owned Objects 8), AC-31 buna göre, yeni SB-21f ve SB-21g; `filters.resetBtn` koşulu çıktı; tahmin satır satır (DL-2 14,5, DL-4 9,75, toplam 37); rev 06 notunda ad işareti; Authorization satırı ekran düzeyinde; yerel commit kimlikleri ve iş kaydı numaraları çıktı. Kapanışlar "Değişiklik notu (revizyon 11)" tablosunda. |
| rev 12 | 2026-12-29 | rev 12 — f39806b6 incelemesi F-1…F-5: sahip satırı düzeltildi (güvenilir biçimde yapılamıyor; süzgeç panelindeki Sıfırla); düğme adı testi ve SB-21h; ret kanıtına erişici yolu; F-4 ifadesi; O-1 önerisindeki ad. Tahmin 37,25 saat. Kapanışlar "Değişiklik notu (revizyon 12)" tablosunda. |
