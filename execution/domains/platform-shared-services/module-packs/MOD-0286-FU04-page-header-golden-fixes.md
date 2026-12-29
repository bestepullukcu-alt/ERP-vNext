---
id: MOD-0286-FU04
name: Shared Page Header and Golden Reference Fixes
slug: page-header-golden-fixes
domain: platform-shared-services
service: Diten.Platform
shell: tenant
golden_reference: none
entity_base: GlobalEntity
status: ready-for-dev
owner: K3
branch: feature/pss/mod-0286-fu04-page-header-golden-fixes
started: 2026-12-27
target: 2027-01-05
form_field_count: 0
slice: "İki dilim. DL-1: ortak sayfa başlığı parçası (`Views/Shared/Components/PageHeader/_PageHeader.cshtml` + `Models/PageHeader`), Golden Compact ve Golden Slim başlıkları bu parçaya geçer, görünüm aynı kalır. DL-2 (tek PR): satır menüsünde en alttaki kırmızı işlemin üstüne çizgi (`diten-datatable.js`), Golden form kartlarına açıklama (BL-690), davet kartında kırmızı Reddet (BL-688), ayrıntı alanı simgeleri mavi (BL-681); iki ek sahip kararıyla (simge zemini yok, O-7 A; açılır kutuda uzun ad, O-8). Yeni sayfa, entity, endpoint, izin ya da Ocelot rotası yok."
---

# MOD-0286-FU04 - Shared Page Header and Golden Reference Fixes (ortak sayfa başlığı ve Golden düzeltmeleri)

> **Geliştirmeye hazır (ready-for-dev), rev 02.9, 2026-12-29. Onaylı değil; sahip kararları alındı (2026-12-28).** Yazar: module-pack-author · model Opus 5.5 ·
> effort high. rev 02.7, Zaman alanının iki liste sayfasını DL-2a etkisinde adıyla gösterir, `time-entry-t2b-admin.test.js`'i DL-2'nin
> izlenen testlerine ve T-A11'i T-A tablosuna ekler, Zaman durum rozeti işini `diten-datatable.js` yazar sırasına FU04 DL-2'den sonra
> koyar (kaynak: "Zaman kulesinin ölçümü, CT · 4Modul aracılığıyla, CT · Destek aktarımı, 2026-12-28") ve rev 02.6 bağımsız kontrolünün
> F-1…F-8 bulgularını kapatır ("Değişiklik notu (rev 02.7)"; kod ölçümleri `1a4a09d44`'te). rev 02.6, sahip kararlarını işler (O-1, O-2, O-4…O-9 kabul, O-7'de A; X-1…X-7 izin; kaynak: "sahip, 2026-12-28, CT ·
> 4Modul aktarımı"), sahibin kendi göz kontrolünü her iki dilime kabul adımı olarak ekler (AC-24; sahip bu koşulu onayladı), Toplantı
> cümlesini düzeltir (Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor) ve komutları makineden bağımsız yazar ("Değişiklik notu
> (rev 02.6)"; yeni ölçüm yok). Açık sahip kararı yok; onay satırı CT tarafında, bu baytların bağımsız kontrolünden sonra yazılır.
> rev 02.5, O-7'deki Toplantı zemini ifadesini CT kararıyla düzeltir (kaynak: CT · 4Modul yanıtı, CT · Destek
> aracılığıyla, 2026-12-27; zemin yalnız Toplantı kulesinin taslak çiziminde, üründe yok) ve O-7'ye "CT ve 4Modul önerisi: A" yazar
> ("Değişiklik notu (rev 02.5)"; yeni ölçüm yok, kod tabanı `1a4a09d44`). rev 02.4, O-7'nin (ayrıntı satırı simgesi) iki seçeneğini sahibe sorulacak biçimde yeniden yazar: B'nin
> karşıtlığı düzeltilmiş renkleri, oran tabloları, hiza etkisi, ek saat ve Toplantı zemininin kaynak ölçümü ("Değişiklik notu (rev 02.4)";
> ölçüm `6995172e0`'da, kodu `1a4a09d44` ile aynı). rev 02.3, satır menüsü sayımlarını yeniden ölçer ve kesin / kestirim ayrımıyla yazar; `Platform/Tenants/index.js:664`'ü
> paket içi tutarsızlıktan çıkarır ("Değişiklik notu (rev 02.3)"; ölçüm `9bc77e222`'de, kodu `1a4a09d44` ile aynı). rev 02.2, rev 02.1'in (`179d0e60`) dar bağımsız kontrol kaydındaki üç DÜŞÜK bulguyu kapatır
> (`docs/records/reviews/MOD-0286-FU04/2026-12-27-179d0e60.md`, UYGUN) ve CT · Destek'in 2026-12-27 tarihli kararlarını (O-3 kapandı,
> O-9 CT önerisi, O-10 kapısı) işler; kapanışlar "Değişiklik notu (rev 02.2)" tablosunda. rev 02.1, rev 02'nin (`c616872d`) kontrol
> kaydındaki altı bulguyu kapatmıştı ("Değişiklik notu (rev 02.1)"); rev 02, rev 01'in (`ebc94c2a`) on iki bulgusunu ("Değişiklik notu
> (rev 02)"). Ölçümler `1a4a09d44` (origin/main, temiz ağaç) üzerindedir; rev 02'nin yeni ölçümleri `02d51aaf5`'te, rev 02.1'in
> `ed9315aae`'de, rev 02.2'nin `16a3c5d54`'te alındı (üçünün de kodu `1a4a09d44` ile aynı); başka commit'e bağlı olanlar yanında
> yazılıdır. Sahip: K3. Paket onaylanmadan kod yazılmaz (sahip kararları ve XMC-001 izinleri X-1…X-7 2026-12-28'de alındı). Bu paketteki "öneri" ve "eğilim" metinleri yazarın ya da CT'nin önerisidir, sahip kararı değildir;
> sahip kararları "Kapanan kararlar" altındaki "Sahip kararları (2026-12-28)" tablosundadır; açık sahip kararı yok. rev 01 CT ekini (2026-12-27: simge zemini, açılır kutuda uzun ad, üç kapsam dışı satırı) içerir.
>
> DCP-002 (2026-12-27, `1a4a09d44`): `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0286-FU04 --name "Shared Page Header and Golden Reference Fixes" --parent MOD-0286`
> -> `OK  MOD-0286-FU04: proven against Blueprint/registry.`, çıkış 0 (yazar yeniden koştu). Keşif `--discover "page header"` -> eşleşme yok,
> çıkış 0, rapor-sha256 `48f1acf4cdda6331a9b6a3b7765d9b6b1f56da1dfa74e0f96566c2e1bf4544a5` (CT ölçümü; yazar yeniden koşmadı).
> Registry'de `MOD-0286-FU04` satırı ölçüm tabanında yoktu (`execution/registries/module-id-registry.md:189-190` yalnız MOD-0286 ve
> MOD-0286-FU01). O-1 kapandı (sahip, "Okey, eklensin."): kayıt satırı ayrı commit'te eklendi (planned); bu paket o commit'e ve
> registry'ye yazmaz.
>
> Künye değerleri ana paketin gerekçesini izler (`MOD-0286-ui-design-system-page-pattern-governance.md:32-36`): `service: Diten.Platform`
> alanın ev sahibidir, bu paket hiçbir servisi değiştirmez, yalnız `frontend/Diten.Web` değişir. `shell: tenant` — paketin dokunduğu
> sayfalar (iki Golden) `_LayoutTenantShell` ile çizilir; ortak parçanın kendisi kabuktan bağımsızdır ve layout satırı taşımaz.
> `golden_reference: none` — paket kendi DataTable modülüne sahip değil, iki Golden referansın kendisini düzeltir; `data_mode` bu yüzden
> yoktur. `entity_base: GlobalEntity` — entity yok; ana paketteki en dar doğru değer, hiçbir entity'ye izin vermez.
>
> Tutarlılık: dört modülün ortak parça listesi `docs/roadmap/plans/four-modules-shared-parts.md` sayfa başlığının yerini
> `Components/PageHeader/_PageHeader.cshtml`, yazanını MOD-0286-FU04 olarak planlar (`e5fbd4c3d:…:18`, `:40`; aynı dosya
> `chore/ct/mg-ct-03` ucunda `21c74fab5:…:18`, `:21`, `:22`, `:46`). Dosya main'de yok (`git merge-base --is-ancestor e5fbd4c3d origin/main` -> değil).

## Değişiklik notu (rev 02.9)

rev 02.9 — inceleme bulguları F-1…F-3: Ready-for-dev listesi kanıtla işaretlendi; :1080 tarihçeye çevrildi. rev 02.8 notu, Ready-for-dev
listesindeki künye maddesinin işaretlendiğini söylemiyordu; bu satırla tamamlanır. İçerik, AC, dilim ve sayı değişmedi.

## Değişiklik notu (rev 02.8)

rev 02.8 — yalnız künye: status ready-for-dev (onay kapısı S-49); içerik, AC, dilim, sayı değişmedi; rev 02.7 a655ab49 incelemesi UYGUN
(`docs/records/reviews/MOD-0286-FU04/2026-12-28-a655ab49.md`). Başlık satırı da künyeye uyduruldu.

## Değişiklik notu (rev 02.7)

Kaynak (Zaman maddeleri): "Zaman kulesinin ölçümü, CT · 4Modul aracılığıyla, CT · Destek aktarımı, 2026-12-28"; F-n maddeleri rev 02.6
bağımsız kontrolünün bulgularıdır (sonuç KOŞULLU). Kod ölçümleri `1a4a09d44`'te yeniden yapıldı (git grep ve salt okunur Python). Durum `draft`.

| Madde | Kapanış (rev 02.7) |
|---|---|
| Zaman sayfaları (DL-2a) | `TimeEntry/Categories/index.js:185` (kodda yazılı 18'de, kırmızılık koşula bağlı `:190`) ve `TimeEntry/Approvals/index.js:150` (tek öğe, kırmızısız) adıyla ve sınıfıyla yazıldı; sayılar değişmez; Owned Objects 2 "Zaman alanı" |
| Zaman sahibi ve izin | MOD-0280-FU01 (MOD-0280 ailesi, human-capital-management) etkilenen sahip olarak yazıldı; XMC-001 izni gerekmez, sayfa dosyaları değişmez; Owned Objects 2, X-4 |
| T-A11 | `TimeEntry/Categories/index.js:185` dizisi zorunlu durum: (a) etkin kategori çizgi, (b) pasif kategori çizgi yok; AC-9 aralığı T-A1…T-A11, SB-A1 beklentisine T-A11 (a); SB-A2…SB-A4 beklentisi değişmez |
| Zaman testi | `frontend/Diten.Web/tests/time-entry-t2b-admin.test.js` DL-2'de adıyla izlenir (yeni kırmızı yok); çizgiyi ölçmez, yalnız gerilemeyi izler; AC-7, Test Expectations |
| Zaman yazar sırası | Zaman durum rozeti (`diten-datatable.js:68-72` `renderStatusBadge`) FU04 DL-2'den sonra, kesin; FU04 DL-2 kapısının cümlesi değişmedi; Dependencies, Failure Path, Implementation Notes 13, O-10 eki, Ready-for-dev |
| Risk tablosu | Ortak dosya yazar sırası satırı yok; satır eklenmedi |
| F-1 (02.6 kontrolü) | Platform notu: paket özeti commit'teki blob baytlarından (`git cat-file blob`, `scripts/pack_approval.py:207` gibi) alınır; `git hash-object` / `git rev-parse <commit>:<yol>` yalnız "aynı blob" denetiminde (AC-3, AC-11, AC-19); `certutil` çalışma kopyası örneği kaldırıldı |
| F-2 (02.6 kontrolü) | `Warehouse/PickTasks/index.js:166` (`...rules.menu(...)` yayması) çalışırken kurulana taşındı: kodda yazılı 76 -> 75 (74 -> 73 dosya), çalışırken 111 -> 112 (109 -> 110 dosya), kırmızısız 44 -> 43 ve 40 -> 41; 187 / 103 / 24 kesin + 55 kestirim ≈ 79 değişmez; Owned Objects 2, Implementation Notes 1 |
| F-3 (02.6 kontrolü) | AC-24: sahibin bakacağı yeri ve ortamı CT belirler (ekran görüntüsünün tek başına yetip yetmediği dahil); AC -> dilim eşlemesi Acceptance Criteria başında ve Teslim kontrol listesinde; doğrulamada AC-5 DL-2'ye de eklendi (DL-2 layout satırı taşıyan `Details.cshtml`'i değiştirir) |
| F-4 (02.6 kontrolü) | SB-B3 (SB-B1'in Details eşi) eklendi; AC-14 testi ve sabotajı adıyla anar |
| F-5 (02.6 kontrolü) | O-7 "Sahip kararı" hücresi "(özet)" diye işaretlendi; sahibin aynen sözü pakette yok |
| F-6 (02.6 kontrolü) | Yalnız yerel dallardaki commit'ler (`21c74fab5`, `e5fbd4c3d`, `0edfc9cf2`, `3bef3ccc7`, `49b26c8fe`) için cümle Implementation Notes "Ölçüm yöntemi"nde; FU02 / FU36 / Toplantı / Zaman durum ölçümü Ready-for-dev'de CT'nin adımı |
| F-7 (02.6 kontrolü) | Registry satırı bu paketin işi değil; pakette değişiklik yok |
| F-8 (02.6 kontrolü) | Platform notuna kabuk cümlesi: ölçüm kaydı komutları POSIX kabuğu ya da PowerShell içindir (Git Bash önerilir); cmd'de tırnaklar farklıdır |

## Değişiklik notu (rev 02.6)

Kaynak: "sahip, 2026-12-28, CT · 4Modul aktarımı" (CT · Destek iletisi; 4Modul defteri madde 591, sesli yazım). Yeni ölçüm yok; ölçüm
tabanı değişmedi (`1a4a09d44`). Sahibin sözleri aynen "Sahip kararları (2026-12-28)" tablosundadır (rev 02.7: O-7 hücresi özettir, F-5).

| Madde | Kapanış (rev 02.6) |
|---|---|
| O-2 | Kabul ("Evet, gelsin"): satır menüsü çizgi kuralı bütün listelere kendiliğinden; Module Summary a, Validation Rules, Implementation Notes 6, Sahip kararları |
| O-4 | Kabul ("Tam okey", "Okey"): BL-681 DL-2'de öne alınır; Owned Objects 5, Sahip kararları |
| O-5 | Kabul ("Tamam, okey"): Slim panel çizimi ve Owned Objects 3 en / tr metinleri kesinleşti; AC-12, AC-13, AC-21, Golden etki tablosu, Repo Scope b |
| O-6 | Kabul ("Tamam, okey"): Compact Details kart açıklamaları DL-2'de; AC-14 zorunlu oldu; Repo Scope b |
| O-7 | A seçildi (her yerde yalnız mavi simge, Toplantı dahil); B'nin hücre, satır, AC, sabotaj, Repo Scope ve tahmin kalemleri silinmedi, "seçilmedi (O-7 A, sahip, 2026-12-28)" diye işaretlendi; AC-22 A kısmıyla zorunlu oldu |
| DL-2 tahmini | A ile: DL-2 7–9,5 saat + e) 0,25 + f) 1–1,5 = 8,25–11,25 saat (eski üst sınır 16 saat B ve f ile); Dependencies, Owned Objects 6 ek saat tablosu |
| O-8 | Kabul ("Tamam, okey"): `:7600` daraltması DL-2'de; AC-23 zorunlu oldu; FU04-T9 kapandı; Owned Objects 7, Repo Scope f |
| O-9 | Kabul ("Okey", `:1838` yorumu dahil): `WorkCenterNext/app.js:1838` ve `:1839`, `:1836` değişmez; Module Summary c, Owned Objects 4, Repo Scope c, Protected Paths, AC-15, AC-16, SB-C2, X-2 |
| X-1…X-7 | XMC-001 izinleri aynı soruda verildi; X-2 (O-9 kabul) ve X-7 (O-8 kabul) etkin; X-5 yalnız A hâli: `backbone-custom.css:482`, `:474-486` ve `:7626-7628` kapsam dışı |
| O-1 | Kabul ("Okey, eklensin."): kayıt satırı ayrı commit'te eklendi (planned); açık kararlar tablosundan çıktı; künye, Dependencies, Ready-for-dev |
| Sahibin göz kontrolü | Yeni kabul adımı (sahibin koşulu, sahip onayladı): her dilimin PR'ı birleştirilmeden önce sahip Golden Compact ve Golden Slim'in son hâlini kendi gözüyle kontrol eder; AC-24 (zorunlu), Ready-for-dev ve "Teslim kontrol listesi" |
| Toplantı cümlesi | "Toplantı ayrıntısı da ortak stilin A hâlini kullanır" düzeltildi: Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; Module Summary e, Owned Objects 6, Implementation Notes 10, FU04-T8, O-7, X-5 |
| Makineden bağımsızlık | Komutlar depo köküne göreli; `wc -l` boru hattı ve `cd … && …` kaldırıldı; Python ve kabuk farkı için platform notu (Test Expectations) |
| Kapanan kararların yeri | O-1, O-2, O-4…O-9 "Açık sahip kararları"ndan "Kapanan kararlar" altındaki "Sahip kararları (2026-12-28)" tablosuna taşındı; açık sahip kararı kalmadı |

## Değişiklik notu (rev 02.5)

Kaynak: CT · 4Modul yanıtı, CT · Destek aracılığıyla, 2026-12-27. Zeminli simge yalnız Toplantı kulesinin taslak çiziminde (Ayrıntı
sayfası); bu kulenin beyanıdır, dosyayı kimse görmedi. Üründe ve gönderilmiş bir dalda yok; rev 02.4'ün ölçümü (main, 1214 dal ucu,
69 çalışma kopyası) bununla uyumludur. rev 02.4 notundaki "Toplantı zemini" satırı tarihçedir; geçerli metin bu tablodadır.

| Madde | Kapanış (rev 02.5) |
|---|---|
| Toplantı zemininin kaynağı | (rev 02.6'da düzeltildi: Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; geçerli metin Owned Objects 6) "Ölçülemedi" kaldırıldı: Toplantı ayrıntısı da ortak stilin A hâlini kullanır. Zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok. A seçilirse Toplantı kulesi çizimini A'ya uydurur; FU04 Toplantı dosyalarına dokunmaz (Owned Objects 6) |
| Koşullu XMC-001 notu | "Zemin FU04 DL-2'den önce ortak CSS'te main'e girerse yeni MOD-0357 satırı" notu üründe zemin olmadığı için bugün geçersiz diye işaretlendi; güvence DL-2 tabanındaki yeniden ölçümdür (Owned Objects 6, Ready-for-dev) |
| O-7 önerisi | Öneri sütunu "CT ve 4Modul önerisi: A" (öneri, sahip kararı değil); yazar önerisi aynı yönde, onunla birleştirildi; "Sahip kararı" hücresi "bekleniyor" kaldı (O-7, Owned Objects 6) |
| Bağlı yerler | Module Summary e, Owned Objects 6 (gözlem, kaynak, Toplantı ayrıntısı, öneri), Implementation Notes 10, Ready-for-dev, FU04-T8, O-7, X-5 |

## Değişiklik notu (rev 02.4)

| Madde | Kapanış (rev 02.4) |
|---|---|
| O-7 seçenek metni | Sahibe soru biçimi: "A: her yerde yalnız mavi simge, Toplantı dahil; B: her yerde zeminli, renkler okunur hâle getirilerek." Sahip kararı hücresi "bekleniyor" kalır (O-7, Owned Objects 6) |
| B'nin karşıtlığı | rev 02.3'teki B (simge `--bs-primary`, zemin `--bs-primary-bg-subtle`) koyu temada 2,81:1, gecikmiş alanda açık temada 2,84:1 veriyordu (metin dışı öğe için gereken 3:1'in altı). Düzeltilmiş B yalnız var olan tema değişkenlerini kullanır; dört durumda simge / zemin 3,33–9,91:1 (Owned Objects 6 tablosu, `color-mix` gerekmedi) |
| A'nın karşıtlığı | Aynı dört durum, simge kart zemininde: 3,38–4,05:1; bugünkü gri simge açık temada 2,55:1 (Owned Objects 5 ve 6) |
| Hiza | Sütun 22 -> 32 px'in etkisi ölçüldü: 55 görünüm / 547 alan ve 8 betik / 17 eşleşme doğrulandı; 537 alan simgeyi doğrudan ilk çocuk taşır, 10 alan (`Tasks/TaskTypes/Details.cshtml`) simgeyi etiketin içinde taşır, 6 görünümde alanın değerinde ikinci bir simge var; B'nin zemini bu yüzden `> i` ile yalnız doğrudan çocuğa uygulanır (Owned Objects 6) |
| Ek saat | B: +4–5 saat (eski +1,5–2); A: +0,25 saat (zeminsizlik testi); eklerle DL-2 en çok 16 saat (eski 13) (Owned Objects 6, Dependencies) |
| Toplantı zemini | Yeniden ölçüldü: main'de, bu klonun 1214 dalında ve 69 çalışma kopyasında yok; kaynak ölçülemedi, aranan ifadeler yazılı. A seçilirse Toplantı'daki zemin Toplantı işinde kalkar; ne zaman yeni XMC-001 satırı gerektiği yazıldı (Owned Objects 6, FU04-T8) |
| Bağlı yerler | Module Summary e, Ownership, Golden etki tablosu, Repo Scope e, Dependencies tahmini, Failure Path, AC-22, Test Expectations, sabotaj tablosu (SB-E0…SB-E3), risk tablosu, FU04-T8, O-7, X-5, Implementation Notes 10 |

## Değişiklik notu (rev 02.3)

| Madde | Kapanış (rev 02.3) |
|---|---|
| Satır menüsü sayımları | Yeniden ölçüldü, her sayı yöntemi ve kesin / kestirim ayrımıyla: taban 187 çağrı / 182 dosya (kesin); kırmızı işlemi olan 103 çağrı / 102 dosya = 32 kodda yazılı (kesin) + 71 çalışırken kurulan (kestirim); en az bir durumda çizgi alabilen 24 kesin (18 kodda yazılı + 6 elle okunan çalışırken kurulan) + 55 kestirim, toplam yaklaşık 79 (eski 74). "Kesin" gerçek veride o durumun olduğu anlamına gelmez (ölçülmedi) (Owned Objects 2, Implementation Notes 1, risk tablosu, O-2, X-4) |
| `Platform/Tenants/index.js:664` (paket içi tutarsızlık) | "Kırmızı ortada, çizgi yok" sınıfından çıktı; durumuna göre: askıdaki kiracıda çizgi yok, kurulum aşamasındaki ve kapatılmış kiracıda çizgi var. Kodda yazılı etkilenen 17 -> 18; ortadaki kırmızı 3 -> 2 (Owned Objects 2, AC-11, T-A9) |
| İki Warehouse çağrısı | `Warehouse/OutboundShipments/index.js:98` ve `Warehouse/PutawayTasks/index.js:162` kırmızı sayıldı (`state.dangerous ? 'text-danger' : ''`); rev 02.2 bunları "kodda kırmızı yok" sayıyordu. `Warehouse/PickTasks/index.js:166` kırmızısız kaldı (Owned Objects 2) |
| Atlanmış iki dinamik çağrı | `MasterDataManagement/Items/index.js:179` ve `DocumentManagement/ControlledDocuments/index.js:810` kırmızı ve en az bir durumda çizgi alabilen kestirime girdi (Owned Objects 2) |
| "71 çağrının 22'si" | Yeniden üretildi; CT'nin bu yöntemi kullandığı kanıtlanamaz; yöntem ve paket kuralıyla farkı yazıldı (Implementation Notes 1) |
| Ölçüm betikleri | Paket betik adı ya da yeri taşımaz, yalnız yöntemi tarif eder (Owned Objects 2, Implementation Notes "Ölçüm yöntemi") |

## Değişiklik notu (rev 02.2)

| Madde | Kapanış (rev 02.2) |
|---|---|
| F-3 DÜŞÜK (O-10 kapısı) | DL-2 kapısı her yerde aynı cümle: "FU36 DL-1 birleşti ya da 2026-12-30'a kadar FU36 onay satırı gelmedi; aynı anda tek yazar" (Dependencies, Failure Path, Ready-for-dev, Implementation Notes 13, Kapanan kararlar O-10) |
| F-1 DÜŞÜK (AC-2 durma koşulu) | Üretim görünümü görünüm motoruyla (`IRazorViewEngine`, `TraceViewRenderer` düzeni) çizilir; düzen çıktıda olmayabilir, karşılaştırma başlık bölgesini çıkardığı için önemsizdir; görünüm hiç çizilemiyorsa uygulayıcı durur ve CT'ye sorar, yedek yol yok (AC-2, T-H8) |
| O-3 (CT kararı) | Kapandı: `aria-label="breadcrumb"` DL-1'de aynen kalır, teknik karardır, sahibe sorulmaz; satır "Kapanan kararlar"a taşındı (Owned Objects 1, Localization, AC-1, T-H7, X-6, FU04-T5) |
| O-9 (CT önerisi) + F-2 DÜŞÜK | O-9 CT önerisi olarak yazıldı: `app.js:1839` simgesi ve `:1838` yorumunun `:1831` sözlüğüyle tutarlı güncellenmesi; `:1836` değişmez; sahip hayır derse kalem paketten çıkar (Module Summary c, Ownership, Owned Objects 4, Repo Scope, Protected Paths, AC-15, SB-C2, X-2, O-9); AC-15 tek satır kuralı `:1838` + `:1839` oldu |
| Sahip kararları boş | "Açık sahip kararları" tablosuna boş "Sahip kararı" sütunu ("bekleniyor") eklendi; öneri sütunu "Öneri (sahip kararı değil)" diye işaretlendi; künyeye "kararlar bekleniyor" eklendi; Owned Objects 6'daki eğilim cümlesi öneri olarak işaretlendi |

## Değişiklik notu (rev 02.1)

| Madde | Kapanış (rev 02.1) |
|---|---|
| O-9 kaynağı (CT kararı) | Simge değişikliğinin kaynağı tek ifadeyle yazıldı (kule kaynağı, sahip sözü kayıtlı değil); O-9 sahip kararı olarak açık, sahibe tek iletiyle sorulacak; kapsam yalnız `app.js:1839`, `:1836` ve `:1838` değişmez (Module Summary c, Ownership, Owned Objects 4, Repo Scope, Protected Paths, AC-15, X-2, O-9) |
| O-10 (CT kararı) | Kapandı: `diten-datatable.js` yazar sırası, tek yazar kuralı ve 2026-12-30 öne geçme koşulu Dependencies'e yazıldı; satır "Kapanan kararlar"a taşındı; Failure Path ve Implementation Notes 13 buna bağlandı |
| O-11 (CT kararı) | Kapandı: FU03 numarasının ayrıldığı cümle Implementation Notes 11'e ve "Kapanan kararlar"a yazıldı; satır açık tablodan çıktı |
| F-1 ORTA | AC-2'deki yedek yol (parçayı modelle çizme) kaldırıldı; sayfa test ortamında layout ile çizilemiyorsa uygulayıcı durur ve CT'ye sorar; uygulanabilirlik dayanağı olarak var olan tam sayfa çizim yardımcısı anıldı (ölçüm değil) |
| F-2 DÜŞÜK | SB-C2'ye "(O-9 kabul edilirse)"; risk tablosundaki DL-2c satırında simge O-9'a bağlandı; simge kaynağı her yerde aynı kule kaynağı ifadesiyle |
| F-3 DÜŞÜK | SB-H4 ve SB-H5 tek kod değişikliği olarak tanımlandı; "her denetim parçada ya da modelde tek yerde, tek ifade" koşulu Validation Rules, AC-1 ve AC-6'ya yazıldı; sabotaj satır sırası H1, H2, H3, H4, H5 |
| F-4 DÜŞÜK | Açık kararların kapanma zamanı yalnız "Açık sahip kararları" tablosunun "Kapanma zamanı" sütununda; Dependencies ve Ready-for-dev Checklist o sütuna bağlandı, O-10 ve O-11 kapalı yazıldı |
| F-5 DÜŞÜK | Implementation Notes 11: "paket commit'leri dışında 0 commit (ölçüm commit'i `02d51aaf5`)"; O-11 kapanışı eklendi |
| F-6 DÜŞÜK | AC-2 ve T-H8: Details başlık bölgesindeki kimlikli adres için "önce" yakalaması ve test aynı sabit model kimliğini kullanır |

## Değişiklik notu (rev 02)

| Bulgu | Kapanış (rev 02) |
|---|---|
| F-1 ORTA | Eşitlik yalnız başlık bölgesinde: AC-2 ve T-H8 başlık kabını sayfa çıktısından tam eşleşen açılış dizisiyle çıkarır; layout, `asp-append-version` `?v=` ekleri ve gövdenin geri kalanı karşılaştırmaya girmez; Biçim B'de düğme metni ayrı satırda (Golden gibi), normalleştirme `ListShellRenderEqualityTests.cs:176-181` ile aynı, metin düğümü boşluğu iki tarafta da `> Back <` olur (Owned Objects 1, AC-2, T-H3, T-H8) |
| F-2 ORTA | X-6 üç satır: `tasks-form-golden-alignment.test.js:70`, `:89`, `wcn-detail-last-four.test.js:81`; `:82`'nin yeşil kalma koşulu (`SharedLocalizer["Back"].Value` ile kurulan model) yazıldı; Repo Scope, AC-7, X-6 ve Implementation Notes 7 tutarlı |
| F-3 ORTA | Sabotaj tablosuna SB-H4, SB-H5, SB-B1, SB-B2 ve isteğe bağlı SB-A4 eklendi; AC-6, AC-10, AC-12, AC-13 bunlara bağlandı; T-A10 girdisi SB-A4 kırmızı olabilsin diye üstte iki öğeyle yazıldı |
| F-4 DÜŞÜK | SB-A2 tek kod değişikliği olarak tanımlandı; beklenen kırmızı T-A5, T-A8, T-A9 (a); öteki durumların yeşil kaldığı hesaplandı |
| F-5 DÜŞÜK | T-A9 (a) "reactivate görünür (Suspended)"; Owned Objects 2 Tenants cümlesi `:658-662` ile daraltıldı; aynı ilkeyle T-A8 gerçek bir görünür diziye çevrildi (activate ile deactivate birlikte görünmez) |
| F-6 DÜŞÜK | "Kesin alt sınır" yerine "en az bir durumda çizgi alabilen 17 çağrı"; 77/78 farkı ölçüldü (ayrıştırılamayan tek çağrı `TimeEntry/Approvals/index.js:150`); yaymalı ve yardımcı işlevli doğrudan diziler sayıldı (Owned Objects 2) |
| F-7 DÜŞÜK | `diten-datatable.js` yazarlarına kardeş taslak MOD-0286-FU02 eklendi; sıranın kesinleşmesi açık CT kararı O-10; X-4'te K-2'nin taslak paketten geldiği yazıldı; AC-4 her iki dilimde koşar |
| F-8 DÜŞÜK | O-8, AC-23 ve Owned Objects 7'ye `allowClear`'lı düz tek seçimli kutu eklendi; `allowClear` geçiren betik sayısı 119 (git grep); temizleme düğmesi etkisi "tarayıcıda ölçülmedi" |
| F-9 DÜŞÜK | Test atfı iddialar `:247-248` (test bloğu `:240-249`); takvim varlık parçası üç görünümde; Ownership kapsam içi satırına `:7626-7628`; AC-12 metinleri O-5'e bağlı; AC-15 `:1838` yorumuna izin verir; `bx-check-circle` kaynağı bulunamadı, öneri O-9'a bağlandı |
| F-10 DÜŞÜK | AC-19 `docs/records/audits/**` koşu kanıtını istisna sayar |
| F-11 DÜŞÜK | AC-4 komutları `--reference compact` ve `--reference slim` taşır |
| F-12 DÜŞÜK | Implementation Notes 11: FU03 hiçbir dalda ve registry'de yok (ölçüldü); FU04 numarası iş defteri 528'de "numara boş" diye seçildi; FU03'ün neden atlandığı açık CT sorusu O-11 |

## Neden ayrı paket ve ana paketle ilişkisi

Ana paket (MOD-0286, `ready-for-dev`) belge, denetim listesi ve UI uyum CI'ı içindir; çalışma zamanı sayfası ve bileşeni yoktur
(ana paket `:23-37`). Bu paket ilk kez bir ortak görünüm parçası ve ortak bileşen düzeltmeleri getirir. Ana paket bayt bayt aynı kalır;
bir FU kimliği araçlar için kendi modülüdür (MOD-0286-FU01 `:26-27` ile aynı gerekçe). Ana paketin UI uyum kontrolleri (CI-1 açık
layout, CI-4…CI-10 sayfa JS) bu paketin değiştirdiği Golden sayfalarında da koşar ve yeşil kalmalıdır (AC-20).

## Module Summary

Bugün her sayfa başlığını elle yazıyor: iki Golden'da dört ayrı kopya var (Golden Compact `Index.cshtml:33-36`, `Details.cshtml:11-31`,
`_Form.cshtml:12-32`; Golden Slim `Index.cshtml:33-36`) ve BL-686 (bütün sayfalar için ortak sayfa başlığı; kayıt `chore/ct/mg-ct-03`
`21c74fab5`, `product-backlog.md:11172`) 267 görünümün bunu elle yazdığını söylüyor (kule sayımı, bu pakette ölçülmedi). DL-1 tek bir
parça açar ve iki Golden'ı ona geçirir; sayfa görünümü değişmez, bu bir render eşitliği testiyle ölçülür. Toplantı ayrıntı sayfası parçayı
kendi işinde bağlar (kapsam dışı).

DL-2, sahibin Golden ve ortak bileşen üzerindeki düzeltmelerini tek PR'da toplar:

- **a) Satır menüsü** — `wwwroot/assets/js/diten-datatable.js:73` `renderActions`: menüde en alttaki işlem kırmızıysa (tehlikeli) ve
  üstünde başka menü işlemi varsa üstüne tek ayırıcı çizgi; ortadaki kırmızıya çizgi konmaz. Kural ortak koddadır, bütün listelere
  kendiliğinden gelir (O-2 kabul, sahip, 2026-12-28).
- **b) BL-690 (Golden Compact formunda kart açıklamaları hazır gelsin)** — Compact formun dört kartına başlık altı açıklama; Slim
  formu kartsız olduğu için panel başlığının altına tek açıklama (çizim aşağıda; O-5 kabul); Compact Details kartlarına aynı dört
  açıklama (O-6 kabul).
- **c) BL-688 (Work Center ve takvim: davette Reddet düğmesi kırmızı)** — ortak davet kartında Reddet `btn-label-secondary` ->
  `btn-label-danger`. Work Center davetinde kabul simgesi `bx-check` -> `bx-check-circle` (`app.js:1839`) ve `:1838` yorumunun
  güncellenmesi: CT önerisiydi (kule kaynağı), sahip kabul etti (O-9, `:1838` yorumu dahil, sahip, 2026-12-28); `:1836` değişmez
  (Owned Objects 4).
- **d) BL-681 (ayrıntı sayfalarındaki bilgi ikonları mavi)** — `.backbone-preview-field i` rengi `#97a3b6` -> `var(--bs-primary)`;
  gecikmiş alan (`.backbone-preview-field-overdue`) kırmızı kalır (O-4 kabul: DL-2'de öne alınır).
- **e) Ek — simge zemini: A seçildi (O-7, sahip, 2026-12-28)** — her yerde yalnız mavi simge, Toplantı dahil; zemin yok, d) ile biter ve
  zeminsizlik testle kilitlenir. B (her yerde zeminli, renkler okunur hâle getirilerek) seçilmedi (O-7 A, sahip, 2026-12-28); çizim,
  renk / oran tabloları ve hiza Owned Objects 6'da kayıt olarak durur. Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor;
  zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok. Toplantı ileride aynı ortak stili kullanacak;
  O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya uydurur. FU04 Toplantı dosyalarına dokunmaz.
- **f) Ek — açılır kutuda uzun ad (O-8 kabul, sahip, 2026-12-28)** — `backbone-custom.css:7600`'deki genel `display: flex` kuralı tek
  seçimli Select2'de uzun adın okun altına girmesine yol açar (çıkarım); kural yalnız kişi / pozisyon seçicisine daraltılır (Owned Objects 7).

BL kayıtları main'de değil: `docs/roadmap/backlog/product-backlog.md`, `chore/ct/mg-ct-03` ucu `21c74fab5` — BL-681 `:11120`,
BL-686 `:11172`, BL-688 `:11198`, BL-690 `:11225`.

## Ownership and Boundaries

**Kapsam içi.** Yeni ortak parça ve modeli; iki Golden'ın başlık blokları; Golden Compact form ve Details kartları (Details O-6 kabul) ve
Golden Slim form paneli açıklamaları ile iki Golden'ın 14 resx dosyası; `diten-datatable.js` `renderActions`; `shared/diten-invite-card.js:86`;
`WorkCenterNext/app.js:1838` ve `:1839` (O-9 kabul; `:1836` değişmez); `backbone-custom.css:482` ve `:7600` (O-8 kabul); bunların
testleri. O-7'de B'nin ek satırları (`:474-486`, koyu tema satırı, `:7626-7628`'in ardına bir kural) seçilmedi (O-7 A, sahip,
2026-12-28): kapsam dışı; `:7626-7628` değişmez.

**Kapsam dışı.**

- Toplantı ayrıntı sayfasının parçaya bağlanması (Toplantı kulesi kendi işinde; DL-1'i bekler).
- Golden dışındaki sayfaların başlıkları (BL-686'nın "öteki sayfalar" kısmı, 10 Ocak 2027 sonrası; FU04-T4).
- Uyarı kutusu: 2027-01-10 sonrası ortak uyarı parçası (ortak parça listesi `21c74fab5:…four-modules-shared-parts.md` "Uyarı şeridi" satırı).
- Açık renkli rozet ve düğme kontrastı: bütün ekranlar, 2027-01-10 sonrası.
- Görev formundaki "YYYY-MM-DD" tarih biçimi: MOD-0024 (Work Center / görev modülü) işi (`Views/Tasks/_Form.cshtml:256`, `:272`). Ölçüm
  notu: aynı yer tutucu Golden Compact `_Form.cshtml:145`, `:152`'de de var; bu pakette değişmez.
- `.antigravity/**` kural metni: bu pakette değişmez; yazılı farklar izleme maddesidir (FU04-T1, FU04-T2, FU04-T3).
- Work Center'daki öteki Reddet düğmeleri: yalnız ölçülür ve listelenir (Owned Objects 4), değişmez.
- `ESignature/requests.js`, `Inventory/Locations/index.js`, `Platform/Tenants/index.js` ve öteki liste sayfaları: dokunulmaz; kural
  onlara ortak koddan gelir.
- Slim hızlı bakış paneli (`_DetailsQuickView.cshtml`) kart açıklamaları: önerilmedi.

## Owned Objects

### 1. DL-1 — ortak sayfa başlığı parçası

Düzen `Models/Tabs/TabCardViewModel.cs` ve `Views/Shared/Components/Tabs/_TabCard.cshtml`'i izler (ölçüldü: model `namespace
Diten.Web.Models.Tabs` `:1`, `sealed class` `:12`, "card produces NO text of its own" `:10`; partial `@model …TabCardViewModel` `:15`;
sayfa çağrısı `<partial name="~/Views/Shared/Components/Tabs/_TabCard.cshtml" model="tabCard" />`, ör. `Views/CRM/PotentialThresholds/Index.cshtml:60`).

**Dosyalar.** `frontend/Diten.Web/Views/Shared/Components/PageHeader/_PageHeader.cshtml` ve
`frontend/Diten.Web/Models/PageHeader/PageHeaderViewModel.cs` (`namespace Diten.Web.Models.PageHeader`).

**Model (sözleşme).** Bütün metinler sayfadan çevrilmiş olarak gelir (`Localizer[...].Value`); parça kendi metnini üretmez.

| Tür | Üye | Kural |
|---|---|---|
| `PageHeaderViewModel` (sealed) | `required string Title` | Sayfa adı; boş ya da yalnız boşluk -> render sırasında `InvalidOperationException` |
| | `string? Description` | Açıklama; boşsa paragraf çizilmez |
| | `IReadOnlyList<PageHeaderCrumb> Breadcrumbs` (varsayılan `[]`) | Konum satırı; sonuncusu etkin öğedir |
| | `IReadOnlyList<PageHeaderAction> Actions` (varsayılan `[]`) | Sağdaki düğme yeri, sırasıyla |
| `PageHeaderCrumb` (sealed) | `required string Text`, `string? Href` | Son öğe dışında `Href` boşsa metin bağlantısız yazılır |
| `PageHeaderAction` (sealed) | `required string Text`, `required string CssClass`, `string? Href`, `string? SubmitFormId` | Tam olarak biri dolu: `Href` -> `<a>`, `SubmitFormId` -> `<button type="submit" form="…">`; ikisi de ya da hiçbiri -> `InvalidOperationException` |

**Çizim (iki biçim, bugünkü Golden işaretlemesinin aynısı).** Biçim A — konum satırı ve düğme yoksa (Golden Index):

```text
<div class="mb-3">
    <h5 class="mb-0">{Title}</h5>
    <p class="mb-0 text-muted">{Description}</p>          (Description boşsa yok)
</div>
```

Biçim B — konum satırı ya da düğme varsa (Golden Details ve _Form):

```text
<div class="d-flex align-items-center justify-content-between mb-3">
    <div>
        <h5 class="mb-0">{Title}</h5>
        <p class="mb-0 text-muted">{Description}</p>      (Description boşsa yok)
        <nav aria-label="breadcrumb">                      (Breadcrumbs boşsa yok)
            <ol class="breadcrumb mb-0">
                <li class="breadcrumb-item"><a href="{Href}">{Text}</a></li>     (son dışındakiler)
                <li class="breadcrumb-item active text-primary">{Text}</li>      (son öğe)
            </ol>
        </nav>
    </div>
    <div class="d-flex align-items-center gap-2">          (Actions boşsa yok)
        <a href="{Href}" class="{CssClass}">
            {Text}
        </a>
        <button type="submit" form="{SubmitFormId}" class="{CssClass}">
            {Text}
        </button>
    </div>
</div>
```

**Boşluk (görünüm eşitliği için sabit).** Golden'da düğme metni kendi satırındadır (Compact `Details.cshtml:24-29`, `_Form.cshtml:24-29`);
parça da düğme ve bağlantı metnini kendi satırına yazar. Konum satırı öğeleri, `h5` ve etkin `li` metni bugünkü gibi etikete bitişiktir.
Karşılaştırmanın normalleştirmesi `ListShellRenderEqualityTests.cs:176-181` ile aynıdır: her boşluk dizisi tek boşluğa iner, etiketler
arası boşluk silinir, metin düğümünün baş ve son boşluğu korunur. Böylece iki taraf da `<a href="/GoldenReferenceCompact" class="btn
btn-label-secondary"> Back </a>` verir; parça metni bitişik yazsaydı T-H8 kendi çizimiyle kırmızı olurdu. Normalleştirme değiştirilmez
(metin kırpılmaz); boşluk parçanın işaretlemesiyle sabitlenir.

`aria-label="breadcrumb"` bugünkü işaretlemede İngilizce sabit yazılıdır (Golden Compact `Details.cshtml:14`, `_Form.cshtml:15`; 264
görünüm satırında aynı, `git grep -n 'aria-label="breadcrumb"' -- 'frontend/Diten.Web/Views/**/*.cshtml'` çıktısının satır sayısı). Görünüm eşitliği için
DL-1'de aynen kalır: CT kararı O-3 (CT · Destek, 2026-12-27, kapandı; teknik karardır, sahibe sorulmaz; "Kapanan kararlar"). Parça bu
özniteliği harfi harfine taşır; yerelleştirme izleme maddesidir (FU04-T5).

**Golden'ın parçaya geçişi.**

| Yer | Bugün | Sonra |
|---|---|---|
| Golden Compact `Index.cshtml:33-36` | Biçim A elle | Model sayfada kurulur: `Title = Localizer["GoldenReferenceCompactTitle"].Value`, `Description = Localizer["PageDescription"].Value` |
| Golden Compact `Details.cshtml:11-31` | Biçim B elle; `h5` `:13`, konum satırı `:14-21`, düğmeler `:23-30` | Konum satırı `/GoldenReferenceCompact` + `Details`; düğmeler Back (`btn btn-label-secondary`), Edit (`btn btn-primary`, `/GoldenReferenceCompact/Edit/{Id}`) |
| Golden Compact `_Form.cshtml:12-32` (Create ve Edit bu partial'dan) | Biçim B elle; Cancel bağlantısı, `form="goldenReferenceForm"` Save düğmesi | Aynı içerik modelle; `Create.cshtml`, `Edit.cshtml` değişmez |
| Golden Slim `Index.cshtml:33-36` | Biçim A elle | Compact Index gibi |

Model, `verify_datatable_page.py`'nin aradığı `Localizer["PageDescription"]` metni `Index.cshtml`'de kalsın diye sayfanın kendi `@{ }`
bloğunda kurulur (`.antigravity/scripts/verify_datatable_page.py:1096-1102`; yardımcıya taşınırsa doğrulayıcı kırmızı olur).

### 2. DL-2a — satır menüsünde kırmızı işlem ve ayırıcı çizgi

Bugün (`diten-datatable.js:73-95`): görünür işlemler (`visible !== false`, `normalizeAction` `:30-39`) sıralanır; ilki birincil düğme,
kalanı `div.dropdown-menu` içinde `a.dropdown-item.dt-action-item` olarak çizilir; ayırıcı çizgi desteği ve "tehlikeli" kavramı yok.

**Kural (O-2 kabul: bütün listelere kendiliğinden).** Tehlikeli işlem = menü öğesi olarak `className`'inde boşlukla ayrılmış `text-danger` belirteci olan işlem (menüde onu
kırmızı yapan budur). Görünür menü öğeleri (birinci işlem hariç) `m[0..n-1]` olsun. En sondaki ardışık tehlikeli öğeler `m[k..n-1]`
(k en küçük) ve `k >= 1` ise `m[k]`'nın hemen önüne tek bir `<hr class="dropdown-divider">` konur. Başka hiçbir yere çizgi konmaz:
ortadaki tehlikeli öğe çizgi almaz, tek öğeli menü ve tamamen tehlikeli menü çizgi almaz, birincil düğme menüde değildir. Sıra
değiştirilmez: kural öğeleri taşımaz, yalnız çizer. `buttonClass` yalnız birincil düğmede kullanılır (`:85-89`), menü öğesinin rengini
belirlemez; `Platform/Tenants/details.js:1016` menü öğesine `buttonClass: 'text-danger'` verir, menüde kırmızı değildir ve kural onu
tehlikeli saymaz.

**Ölçülen etki (rev 02.3 yeniden ölçümü).** Yöntem: `git grep` ile bulunan her `DitenDataTable.renderActions(` çağrısı, yorum,
dize, şablon ve düzenli ifade değişmezlerini ayırt eden bir JS sözcük çözümleyicisiyle okundu (salt okunur Python, depoya yazılmadı).
İlk argüman dizi değişmeziyse ve öğeleri değişmez nesneyse çağrı "kodda yazılı" sayılır; değişkenden, `push` / `splice` ile, `.map` ile
ya da kurallar dosyasından yaymayla (`...rules.menu(...)`) kuruluyorsa "çalışırken kurulan" sayılır. Her öğenin görünürlüğü (koşulsuz /
koşullu) ve kırmızılığı (evet / koşula bağlı / hayır) çıkarıldı; görünürlük ve kırmızılık birleşimleri sayılıp paket kuralı (aşağıda)
her birinde uygulandı. Çözümleyicinin kapatamadığı ya da öğelerini yaymayla alan çağrılar (`MasterDataManagement/Items/index.js:179`,
`DocumentManagement/ControlledDocuments/index.js:810`, `MasterDataManagement/Lskus/index.js:526`, `Organization/FieldDefinitions/index.js:597`,
`Platform/Tenants/details.js:1359`, `Procurement/InvoiceMatch/index.js:273`, iki Warehouse çağrısı ve `Warehouse/PickTasks/index.js:166`)
elle okundu.

**Kesin ve kestirim.** "Kesin": kod, kuralın çizgi koyduğu durumu mümkün kılıyor (dizi ve görünürlük koşulları okunarak); gerçek
veride o durumun olup olmadığı (o durumda bir kayıt, o izne sahip bir kullanıcı) ölçülmedi. "Kestirim": menü öğeleri çalışırken,
sunucu yanıtından ya da kurallar dosyasından geldiği için kod okunarak tek tek kesinleştirilmemiş sayı.

Taban (kesin): `DitenDataTable.renderActions(` çağrısı 187 (3 yorum satırı hariç), 182 dosya, hepsi `wwwroot/assets/js/**`, görünümlerde 0.

| Çağrı türü | Çağrı | Kırmızı işlemi olan | Paket kuralıyla en az bir durumda çizgi alabilen |
|---|---|---|---|
| Dizi kodda yazılı | 75 (73 dosya) | 32 (kesin) | 18 (kesin) |
| Dizi çalışırken kurulur | 112 (110 dosya) | 71 (kestirim) | 6 kesin (elle okunarak) + 55 kestirim |
| Toplam | 187 (182 dosya) | 103 çağrı / 102 dosya (32 kesin + 71 kestirim) | 24 kesin (alt sınır) + 55 kestirim = yaklaşık 79 (79 dosya) |

rev 02.7 (F-2): `Warehouse/PickTasks/index.js:166` menü öğelerini `...rules.menu(...)` yaymasıyla aldığı için kodda yazılıdan çalışırken
kurulana taşındı (76 -> 75, 111 -> 112; dosya 74 -> 73, 109 -> 110; dosyada başka çağrı yok). Çağrı kırmızısızdır; bu yüzden yalnız
kırmızısız sayılar değişir (44 -> 43, 40 -> 41); 187, 103, 24 kesin, 55 kestirim ve yaklaşık 79 değişmez. Yeniden sayım (`1a4a09d44`): 190
eşleşmenin 3'ü yorum, 187 çağrının 78'i ilk argümanı dizi değişmezi olarak açar; bunun 3'ü `...rules.menu(...)` yaymasıdır (iki Warehouse
çağrısı ve PickTasks), kalan 75 kodda yazılıdır. Koşullu tek öğe yayması (`...(koşul ? [{…}] : [])`, ör. `Platform/WorkingCalendars/index.js:583`)
kodda yazılı kalır.

**Kodda yazılı 75 çağrının kırmızılı 32'si (kesin).** 18 çağrıda kırmızı en az bir durumda en alta düşer ve üstünde menü öğesi kalır
-> o durumda çizgi gelir; 2'sinde kırmızı her görünür dizide ortadadır -> çizgi yok (aşağıda); 7'sinde menü tek kırmızı öğedir -> çizgi
yok; 5'inde kırmızı yalnız birincil düğmededir -> menüde değil. Kırmızısız 43 çağrı çizgi almaz. Kodda yazılı 18 çağrı:
`CRM/Accounts/index.js:774`, `CRM/Contacts/index.js:830`, `DevEnablement/GoldenReferenceCompact/index.js:151`,
`DevEnablement/GoldenReferenceSlim/index.js:218`, `Platform/NotificationSettings/index.js:478`, `Platform/SubscriptionFeatures/index.js:344`,
`Platform/Tenants/details.js:2105`, `Platform/Tenants/index.js:664`, `Platform/WorkingCalendars/index.js:583`, `Procurement/Suppliers/index.js:528`,
`Tasks/ChecklistTemplates/index.js:514`, `Tasks/FieldDefinitions/index.js:608`, `Tasks/RecurrenceRules/index.js:555`,
`Tasks/Templates/index.js:617`, `TimeEntry/Categories/index.js:185`, `Warehouse/CycleCounts/index.js:312`,
`Warehouse/WarehouseLocationRoles/index.js:210`, `WorkingCalendar/Overrides/index.js:613`.

18'in 10'unda çizgi her satırda gelir; 8'inde yalnız bazı durumlarda: iki çağrıda kırmızı öğe yaymalıdır ve yalnız koşul doğruysa gelir
(`Platform/WorkingCalendars/index.js:583`, `WorkingCalendar/Overrides/index.js:613`: arşivlenmemiş takvim); dördünde kırmızı öğe ya da
üstündeki öğe `visible:` taşır (`Platform/SubscriptionFeatures/index.js:344`, `Platform/Tenants/details.js:2105`,
`Warehouse/CycleCounts/index.js:312`, `Warehouse/WarehouseLocationRoles/index.js:210`); `TimeEntry/Categories/index.js:185`'te kırmızılık
koşula bağlıdır (`className: full.isActive ? 'text-danger' : 'text-success'`, yalnız etkin kategoride kırmızı); `Platform/Tenants/index.js:664`
kiracı durumuna bağlıdır (aşağıda).

**Zaman alanı (rev 02.7; kaynak: "Zaman kulesinin ölçümü, CT · 4Modul aracılığıyla, CT · Destek aktarımı, 2026-12-28", `1a4a09d44`'te
yeniden okundu).** Zaman alanının iki liste sayfası `renderActions` kullanır; ikisi de yukarıdaki sayıma zaten girmiştir, sayılar
değişmez (187 / 103 / 24 kesin + 55 kestirim ≈ 79):

- `TimeEntry/Categories/index.js:185` — kodda yazılı 18 çağrıdan biri. Dizi quickView (birincil), edit, toggleActive; kırmızılık koşula
  bağlıdır (`className: full.isActive ? 'text-danger' : 'text-success'`, `:190`). Etkin kategoride menü edit, deactivate olur: deactivate
  kırmızıdır, en alttadır ve üstünde edit vardır -> çizgi gelir. Pasif kategoride menü edit, activate olur: kırmızı yok -> çizgi yok (T-A11).
- `TimeEntry/Approvals/index.js:150` — kodda yazılı, tek öğeli (quickView birincil düğme), menü ve kırmızı yok -> çizgi almaz; kodda yazılı
  kırmızısız 43'ün içindedir (rev 02.6'da 44).

Sahip: Zaman alanı, MOD-0280-FU01 (Time Entry & Weekly Timesheet, MOD-0280 ailesi; domain human-capital-management; ölçüm:
`module-id-registry.md:187`, paket `MOD-0280-FU01-time-entry-weekly-timesheet.md` `screens:` Categories ve Approvals; künyedeki `owner:`
değeri kişi tanıtıcısı taşıdığından yazılmadı). Bu iki sayfanın dosyası değişmez (dokunulmaz, AC-19), yalnız ortak bileşenin çizimi
değişir; bu yüzden Zaman için ayrı XMC-001 satırı gerekmez, ortak bileşenin izni X-4'tür.

**Çalışırken kurulan 112 çağrının kırmızılı 71'i (kestirim).** 6'sında kırmızı öğe koşulsuz en sona eklenir ve üstünde koşulsuz menü
öğesi vardır; elle okunarak çizgi her satırda gelir (kesin): `CRM/VisitFrequencyPolicies/index.js:345`, `MasterData/LegalEntities/index.js:605`,
`Organization/OrganizationUnits/index.js:441`, `Organization/PositionAssignments/index.js:417`, `Organization/Positions/index.js:381`,
`PPM/ppm-crud.js:265`. 55'inde çizgi görünürlük koşullarına, izinlere ya da sunucunun döndürdüğü işlem listesine bağlıdır (kestirim).
10'unda kırmızı öğe bulunan hiçbir dizide çizgi koşulu oluşmaz (ör. kırmızı menüdeki tek öğe: `Procurement/Contracts/index.js:284`,
`Platform/DomainManagement/index.js:135`). Kırmızısız 41 çağrı çizgi almaz (rev 02.7: `Warehouse/PickTasks/index.js:166` dahil).

55'in içinde rev 02.2'nin saymadığı dört çağrı var (kodda okundu; menü kümesi çalışırken kurallar dosyasından ya da sunucudan geldiği için
kestirimde):

- `Warehouse/OutboundShipments/index.js:98` ve `Warehouse/PutawayTasks/index.js:162`: menü öğeleri `...rules.menu(...)` yaymasıyla gelir
  ve etkin öğe `className: state.dangerous ? 'text-danger' : ''` alır (`OutboundShipments/index.js:87`, `PutawayTasks/index.js:151`);
  devre dışı öğe `disabled text-muted` alır, kırmızı değildir. Cancel menünün sonundadır (`OutboundShipments/rules.js:26-33` `StatusMenu`,
  ör. `Picked: ['Pack', 'Cancel']`; `PutawayTasks/rules.js:31` `RowMenu`, Cancel tehlikeli `:41`). rev 02.2 bu ikisini "kodda kırmızı
  yok" sayıyordu.
- `MasterDataManagement/Items/index.js:179`: menü sunucunun `availableActions` listesinden `actionOrder` sırasıyla kurulur (`:34`, `:74-80`);
  RETIRE en sondadır ve `text-danger` taşır.
- `DocumentManagement/ControlledDocuments/index.js:810`: `actions` dizisi `push` ile kurulur; belge satırında delete (`text-danger`) en son
  eklenir (`:789`).

`Warehouse/PickTasks/index.js:166` aynı yaymayı kullanır ama kırmızısızdır: tehlikeli tek işlem ResolveIntegrity'dir
(`PickTasks/rules.js:36`) ve satır menüsü listesinde yoktur (`:28` `RowMenu = ['Confirm', 'Claim', 'CloseShort']`); menü kümesi
yaymayla geldiği için rev 02.7'den beri çalışırken kurulan kırmızısız 41'in içindedir (F-2). rev 02.2'nin
"yaymayla ya da yardımcı işlevle kurulur, ölçülmedi" dediği öteki beş çağrının dosyalarında menü öğesine giden `text-danger` yok
(`CRM/TerritoryManagement/hierarchy.js:431`, `MasterDataManagement/ProductLegalEntityScopes/index.js:220`, `Platform/Workflow/index.js:671`,
`Platform/Workflow/tasks.js:551`, `pages/management-governance/process-modeling/index.js:153`; `Platform/Workflow/index.js`'teki tek
`text-danger` `:1123` bir sayaç kutusudur).

**rev 02.2 sayılarıyla ilişki.** Kodda yazılı 78 -> 76: iki Warehouse çağrısı menü öğelerini yaymayla aldığı için çalışırken kurulana
geçti (109 -> 111). Kodda yazılı kırmızısız 45 -> 44: iki Warehouse çağrısı çıktı, rev 02.2'nin ayrıştıramadığı
`TimeEntry/Approvals/index.js:150` (tek öğe, kırmızısız) girdi. Kodda yazılı etkilenen 17 -> 18 (`Platform/Tenants/index.js:664`), ortadaki
kırmızı 3 -> 2. Çizgi alabilen yaklaşık 74 (17 + 57, sezgisel) -> yaklaşık 79 (24 kesin + 55 kestirim); fark +5: `Platform/Tenants/index.js:664`
ve dört atlanmış çalışırken kurulan çağrı. rev 02.7: PickTasks taşındı (kodda yazılı 76 -> 75, kırmızısız 44 -> 43; çalışırken
111 -> 112, kırmızısız 40 -> 41); kırmızılı ve çizgi alabilen sayılar değişmedi.

**Kırmızısı ortada kalabilen üç sayfa, dokunulmaz, testle kanıtlanır:** `ESignature/requests.js:85-89` (sign birincil, reject kırmızı,
openRecord; sign görünmezse reject birincil olur, menüde kırmızı kalmaz) -> çizgi yok; `Inventory/Locations/index.js:128-137` (archive
kırmızı, ardından locationHistory görünürlük koşulsuz; activate ile deactivate birbirini dışlar, `Inactive` / `Active`) -> hiçbir durumda
çizgi yok; `Platform/Tenants/index.js:664-702` (delete kırmızı, ardından suspend / reactivate) -> durumuna göre. Tenants'ta `canSuspend`
yalnız `Active`, `canReactivate` yalnız `Suspended`, `canDelete` yalnız `Active` dışı durumdadır (`:658-662`); kiracı durumları
`Provisioning`, `Active`, `Suspended`, `Deactivated` (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tenant.cs:136-142`).
Askıdaki (`Suspended`) kiracıda menü edit, delete, reactivate olur: delete ortadadır, çizgi yok. Kurulum aşamasındaki (`Provisioning`)
ve kapatılmış (`Deactivated`) kiracıda suspend ve reactivate görünmez, menü edit, delete olur: delete en alta düşer ve çizgi alır.
`Active` kiracıda delete görünmez. Kural görünür listede çalışır; bu yüzden Tenants kodda yazılı 18 çağrıdan biridir (T-A9).

Work Center kendi menüsünde aynı ilkeyi zaten uygular (`WorkCenterNext/app.js:1919-1929`: ret ailesi en altta, üstünde
`<li><hr class="dropdown-divider m-0"></li>`); bu paket Work Center menüsüne dokunmaz.

### 3. DL-2b — BL-690 kart açıklamaları

**Golden Compact form** (`_Form.cshtml`; ölçüldü: dört kart başlığı `:46`, `:89`, `:103`, `:139`, hepsi
`<h6 class="card-section-title mb-4">`). Kural (`.antigravity/rules/frontend-form-template.md:118-122` yorum bloğu, `:123` başlık satırı,
yeniden ölçüldü): "Açıklama satırı varsa başlık mb-1 alır ve altına .card-section-desc gelir, yoksa başlık mb-4 alır." Ürün kullanımı
`<p class="card-section-desc mb-4">` (ör. `Views/CRM/Segments/_Form.cshtml:61`, `Views/Tasks/_Form.cshtml:351`); sınıf
`backbone-custom.css:3618`. Her kartta:

```text
<h6 class="card-section-title mb-1"><i class="bx …"></i>{başlık}</h6>
<p class="card-section-desc mb-4">@Localizer["Card…Description"]</p>
```

| Kart | Satır | Anahtar | en (O-5 kabul) | tr (O-5 kabul) |
|---|---|---|---|---|
| Kimlik | `:46` | `CardIdentityDescription` | The code and name that identify the record across the product. | Kaydı ürün genelinde tanıtan kod ve ad. |
| Açıklama | `:89` | `CardNotesDescription` | Free text about what the record is for and how it is used. | Kaydın amacı ve kullanımı üzerine serbest metin. |
| Sahiplik | `:103` | `CardOwnershipDescription` | Who owns the record and which system it comes from. | Kaydın sahibi ve geldiği sistem. |
| Yaşam döngüsü | `:139` | `CardLifecycleDescription` | When the record applies, its priority and whether it is active. | Kaydın geçerlilik tarihleri, önceliği ve etkin olup olmadığı. |

en ve tr metinleri sahibin kabul ettiği metindir (O-5 kabul, sahip, 2026-12-28); fr, es, zh, ar, ru çevirisi geliştiricinindir
(İngilizceyle aynı bırakılamaz, `localization-standard.md` "Placeholder YASAK").

**Golden Slim form** kartsızdır: `_CreateEditOffcanvas.cshtml` başlık `:8-11` (`h5#offcanvasCreateEditLabel`, metni JS yazar), gövde
`:13`, sunucu uyarısı `:15`, form `:17`; bölüm başlığı yok ve bu bir sahip kararıyla sabitlenmiştir
(`frontend/Diten.Web/tests/golden-reference-form-icons.test.js:240-249`, iddialar `:247-248`: offcanvas `<h6` ve `<section class="card` içermez). Karar (O-5
kabul): panel başlığının altına, gövdenin ilk öğesi olarak tek bir açıklama; `h6` ve kart eklenmez, sabitlenen karar bozulmaz (iddialar `:247-248`).

```text
+------------------------------------------------+
| Yeni kayıt                                  [x] |   offcanvas-header (bugünkü, değişmez)
+------------------------------------------------+
| Kaydın kodunu, adını ve türünü girin;           |   p.card-section-desc.mb-4#offcanvasCreateEditDesc
| * işaretli alanlar zorunludur.                  |   (yeni; gövdenin ilk öğesi)
| [ sunucu uyarısı, gizli ]                       |   #formGoldenReferenceSlimAlert (bugünkü)
| Kod *                                           |
| [# ________________________ ]                   |   form alanları (bugünkü, değişmez)
| Ad *                                            |
| [T ________________________ ]                   |
| …                                               |
+------------------------------------------------+
| [Vazgeç]                              [Kaydet]  |   offcanvas-footer (bugünkü)
+------------------------------------------------+
```

Anahtar `FormPanelDescription` (Slim resx); en "Enter the record's code, name and type; fields marked * are required.", tr
"Kaydın kodunu, adını ve türünü girin; * işaretli alanlar zorunludur." Panel `aria-describedby="offcanvasCreateEditDesc"` alır.
**Çizim ve metin kesinleşti** (O-5 kabul, sahip, 2026-12-28); AC-13 uygulanır.

**Golden Compact Details (O-6 kabul, sahip, 2026-12-28):** dört kart başlığı `Details.cshtml:37`, `:79`, `:87`, `:129` (`h6.text-uppercase…mb-4`
ya da `mb-3`). Aynı dört anahtarla başlık `mb-1` + `p.card-section-desc` (metinler tanımlayıcıdır, emir kipinde değildir; bu yüzden
yeniden kullanılabilir). Zorunlu (AC-14).

### 4. DL-2c — BL-688 davet kartı

- `wwwroot/assets/js/shared/diten-invite-card.js:86`: `const tone = button.tone === 'accept' ? 'success' : 'secondary';` -> Reddet için
  `'danger'`; düğme sınıfı `btn-label-secondary` -> `btn-label-danger` (BL-688 "yumuşak kırmızı (`btn-label-danger`)"); Kabul
  `btn-label-success` kalır; `dic-card-btn-decline` sınıfı kalır (`:87`).
- **O-9 (CT önerisiydi; sahip kabul etti, `:1838` yorumu dahil, sahip, 2026-12-28):** `wwwroot/assets/js/WorkCenterNext/app.js:1839`: `acceptInvite: 'bx-check'` ->
  `'bx-check-circle'` ve `:1838` yorumunun güncellenmesi. Kapsam bu iki satırdır; `:1836` `accept: 'bx-check'` değişmez. Yorum bugün
  "same tone as accept/decline above, the codes just differ" der, yani yalnız eylem kodlarının farklı olduğunu söyler; değişiklikten sonra
  `acceptInvite` simgesi `accept` simgesinden ayrılır. Dosyanın sözlüğü "The LABEL carries the meaning; the icon carries the tone" der
  (`:1830-1831`). Bu yüzden güncellenen yorum (a) tonun `accept` / `decline` ile aynı kaldığını, (b) `acceptInvite`'ın Toplantı davetindeki
  gibi `bx-check-circle` taşıdığını söyler ve (c) iki simgenin aynı olduğunu söylemez. Öneri metni (kesin metin uygulayıcının, a–c'yi
  karşılamak şartıyla): `// MOD-0357 S5c — same tone as accept/decline above; acceptInvite wears bx-check-circle like the Meetings invite (BL-688).`
  **Kaynak (tek ifade):** CT · 4Modul'ün 2026-12-27 tarihli "Toplantı liste ve Oluştur gezisi" iletisinin 4. maddesi; istek BL-688'e ek
  ölçüm olarak geldi (Toplantı'da Kabul Et `bx-check-circle`, Work Center davetinde `bx-check`); ardından aynı kaynak "ikonda yalnız :1839
  (acceptInvite) değişsin, :1836'ya dokunma" dedi. Bu bir kule kaynağıydı; sahibin sözü artık kayıtlı: "Okey" (O-9, "sahip,
  2026-12-28, CT · 4Modul aktarımı"). BL-688 "Ne" satırı (`21c74fab5:…product-backlog.md:11204`) simgeyi anmaz. Kalem DL-2c'dedir:
  AC-15'in simge ve yorum kısmı, SB-C2 ve X-2 (izin verildi) uygulanır. Ölçüldü: bu yorumu ya da `acceptInvite` simgesini iddia eden test yok
  (`git grep -n "same tone as accept\|acceptInvite" -- 'frontend/Diten.Web/tests/**'` yalnız eylem kodunu bulur, simgeyi ya da yorumu değil).
- Kartı kullananlar (ölçüldü): betiği `Views/Shared/_CalendarAssets.cshtml:38` yükler; bu parça üç görünüme eklenir
  (`Views/CRM/VisitWorkspace/Index.cshtml:427`, `Views/Meetings/Index.cshtml:101`, `Views/WorkCenterNext/Index.cshtml:48`). Kartı çizen
  çağrılar yalnız `Meetings/calendar.js:186` ve `WorkCenterNext/app.js:6479-6496`; CRM betiklerinde `DitenInviteCard` çağrısı yok
  (`git grep -n DitenInviteCard`), yani CRM ziyaret sayfası betiği yükler ama kartı çizmez. Golden'da davet kartı yok.

**Work Center'daki öteki Reddet düğmeleri (yalnız ölçüm, değişiklik yok):**

| Yüzey | Yer | Reddet bugün |
|---|---|---|
| Takvim kartı ve takvim olayı davet düğmeleri (`inviteButtons`) | `app.js:6466-6469`, kullanım `:6515`, `:6627` | `btn-label-secondary` (gri); ortak kartı kullanmaz, bu paketle değişmez |
| Liste satırı birincil / ikincil düğme | `app.js:1986`, `:1989`, `:2039`, `:2042` | `btn-label-${kind}`; ret ailesinin `kind`'i `'secondary'` (gri) — `mock-data.js:265-269` (yalnız `riskLevel` `danger` / `destructive` ise `'danger'`) |
| Hızlı düğme (`wcn-quick`) | `app.js:7173`, `:7178` | aynı `kind` -> gri |
| Taşma menüsü satırı | `app.js:1875`, `:1919-1929`; `role` `mock-data.js:320` | `text-danger` (kırmızı), çizginin altında |
| Ayrıntı rayı | `app.js:2384-2399` (`ACTION_NATURE`) | `kind` `secondary` -> nötr |

Bu liste sahibin Work Center gözden geçirmesi içindir (BL-688 "Work Center'daki öteki Reddet düğmeleri de o sırada karşılaştırılır"; FU04-T6).

### 5. DL-2d — BL-681 mavi bilgi simgeleri

- `wwwroot/assets/css/backbone-custom.css:481-486` `.backbone-preview-field i`; renk satırı `:482` `color: #97a3b6;` ->
  `color: var(--bs-primary);`. Öteki bildirimler (`:483-485`) değişmez.
- Gecikmiş alan `:7626-7628` `.backbone-preview-field-overdue i, … { color: var(--bs-danger); }` aynı özgüllüktedir (bir sınıf + bir öğe)
  ve dosyada sonra gelir; bu yüzden kırmızı kalır. Kullananlar: `WorkCenterNext/app.js:3167` (`slaState === 'overdue'`), `:3314`
  (plan çakışması). Kural bu sıraya dayanır; AC-17 sırayı ve rengi üretim CSS'inden okuyarak kilitler.
- Başka CSS dosyasında `preview-field` kuralı yok (`git grep -n 'preview-field' -- 'frontend/Diten.Web/wwwroot/**/*.css'`, yalnız
  backbone-custom.css).
- Etki (ölçüldü, `backbone-preview-field(?![-\w])`): 55 görünüm (547 eşleşme), 8 betik (17 eşleşme), görünümler 17 üst klasörde: CRM,
  DevEnablement, DocumentManagement, Governance, HCM, Inventory, Manufacturing, MasterData, MasterDataManagement, Organization, Platform,
  Procurement, Shared, SupplyChain, Tasks, TimeEntry, WorkingCalendar. Betikler: `CRM/TerritoryManagement/plan-vs-current.js`,
  `DocumentManagement/MasterRegister/index.js`, `MasterData/LegalEntities/details.js`, `Organization/organization-unit-custom-fields.js`,
  `Platform/AuditLog/index.js`, `Platform/Tenants/details.js`, `Tasks/details-page.js`, `WorkCenterNext/app.js`. CT ölçümü (55, 8, 17) tuttu.
- Alan yapısı (rev 02.4, `1a4a09d44`, salt okunur Python ile her eşleşmenin açılış etiketi ve kapanışına kadar okundu): görünümlerdeki 547
  alanın 537'si simgeyi alanın doğrudan ilk çocuğu `<i>` olarak taşır; 10'u (`Tasks/TaskTypes/Details.cshtml:37-125`) simgeyi etiketin
  (`span.backbone-preview-label`) içinde taşır ve ızgaranın ilk sütununa simge değil etiket düşer; 6 görünümde alanın değerinde ikinci bir
  `<i>` vardır (ör. `SupplyChain/Claims/_DetailsQuickView.cshtml` kopyalama düğmesi; öteki beşi `CRM/Knowledge/Details.cshtml`,
  `MasterDataManagement/StockBehaviour/_StockBehaviourSectionCard.cshtml`, `Platform/WorkingCalendars/Details.cshtml`,
  `SupplyChain/Returns/_DetailsQuickView.cshtml`, `WorkingCalendar/Overrides/Details.cshtml`). Betiklerdeki 17 eşleşmenin 15'i alan kurar
  ve simgeyi ilk çocuk yazar, 2'si yorumdur (`Tasks/details-page.js:16`, `WorkCenterNext/app.js:3077`). `.backbone-preview-field i` bir
  soyundan seçicisidir: bugünkü renk (ve d)'nin mavisi) bu 16 iç simgeye de uygulanır.
- Karşıtlık (WCAG göreli parlaklık, salt okunur Python; metin dışı öğe için gereken 3:1): bugünkü gri `#97a3b6` açık temada kart
  zemininde (`--bs-paper-bg` `#fff`) 2,55:1, koyu temada (`#2b2c40`) 5,35:1; d)'den sonra `--bs-primary` `#696cff` açıkta 4,05:1, koyuda
  3,38:1. Bu, O-7'de seçilen A'dır (tablo Owned Objects 6).
- BL-681'in yapım tetikleyicisi "10 Ocak 2027 sonrasında MOD-0286 ile"dir; bu paket onu öne alır (O-4 kabul, sahip, 2026-12-28).

### 6. DL-2e — ayrıntı satırındaki simgenin zemini (ek; sahip kararı: A)

**Gözlem (CT aktarımı):** Toplantı ayrıntısında ayrıntı satırlarındaki bilgi simgesi mavi zeminli görünüyor; sahip "Golden Compact'ta
da bunu düzeltmek gerekir muhtemelen" dedi. Gözlenen yüzey ürün değil, Toplantı kulesinin taslak çizimidir (rev 02.5; kaynak aşağıda).

**Sahip kararı (O-7): A** — "A: her yerde yalnız mavi simge, Toplantı dahil" seçildi; "B: her yerde zeminli, renkler okunur hâle
getirilerek" seçilmedi (O-7 A, sahip, 2026-12-28; kaynak: "sahip, 2026-12-28, CT · 4Modul aktarımı"). Bu bölümdeki B çizimi, tabloları,
CSS'i, hizası ve saatleri silinmedi; karar kaydı olarak durur ve uygulanmaz.

**Toplantı zemininin kaynağı (rev 02.5): Toplantı kulesinin taslak çizimi.** Kaynak: CT · 4Modul yanıtı, CT · Destek aracılığıyla,
2026-12-27 (Ayrıntı sayfasının taslak çizimi; kulenin beyanıdır, dosyayı kimse görmedi; gönderilmiş bir dalda da yok). Toplantı
ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok.
Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya uydurur. FU04 Toplantı
dosyalarına dokunmaz.

**Kanıt (rev 02.4 ölçümü; main'de ve dallarda yok, beyanla uyumlu).** Aranan yerler ve sonuçları:

- main (`1a4a09d44` = `origin/main`): `Views/Meetings/Details.cshtml:52-77` ayrıntı satırları simgesizdir (yalnız
  `backbone-preview-label` / `-value`); bu sayfadaki tek simgeler kart başlıklarındadır (`:53`, `:83`, `:95`, `:110`,
  `h6.card-section-title`), onların kuralı `backbone-custom.css:3546-3550` yalnız boyut ve renk verir, zemin vermez.
- Bütün dallar (bu klonda 1214 dal ucu, yerel ve uzak): `Views/Meetings/Details.cshtml`'in üç ayrı sürümü var (`6d3d49dc2` 728 uçta,
  `5477039ed` 122 uçta, `74b9ade83` 19 uçta); üçünde de `backbone-preview-field`, `bg-label`, `avatar`, `field-icon`, `rounded` yok.
  `wwwroot/assets/js/Meetings/details.js` hiçbir uçta yok. Dosyaya dokunan son commit `4ab7a90b5` (2026-10-04).
- Geçmiş: `git log --all -S'backbone-preview-field' -- frontend/Diten.Web/Views/Meetings frontend/Diten.Web/wwwroot/assets/js/Meetings`
  0 commit; aynı yollar için `-S'backbone-preview-avatar'` ve `-S'avatar-initial'` 0; `-S'bg-label-primary'` yalnız `be471444e`
  (liste durum rozeti, bugün `Meetings/index.js:48`). `git log --all -G'backbone-preview-field' -- '*.css'` üç commit verir
  (`32300561c`, `3e3fccae5`, `300df34c9`); hiçbiri simgeye zemin vermez, `.backbone-preview-field i` her sürümde aynı dört bildirimi taşır.
- Yerel çalışma kopyaları (69 `git worktree`): hiçbir `Views/Meetings/*.cshtml` ya da `js/Meetings/*.js` dosyasında
  `backbone-preview-field` yok.
- main'deki "renkli zeminli simge" kuralları (`backbone-custom.css`): `.backbone-preview-avatar` `:456-462`, `.security-method-icon.is-active`
  `:3588`, `.security-score-icon` `:3772`, `.wcn-business-icon` `:5235`, `.diten-tree-icon.lvl-0` `:6951`, `.wr-item-avatar` `:8092`,
  `.diten-help-step-icon` `:8569`; hiçbiri Toplantı'ya özgü değil.

rev 02.4'ün çıkarımı ("bu klonda olmayan bir kopya") kule beyanıyla doğrulandı; taslak çizim dosyası görülmedi, bu pakette ölçülmedi.
Golden Compact (`Details.cshtml` 12 alan) ve Golden Slim (`_DetailsQuickView.cshtml` 5 alan) aynı sınıfı kullanır ve bugün zeminsizdir.

**Çizim (iki seçenek; A seçildi, B seçilmedi (O-7 A, sahip, 2026-12-28)).**

```text
  Bugün (main)              Seçenek A: yalnız mavi simge   Seçenek B: zeminli, renkler okunur
  +--------------------+    +--------------------+         +--------------------------+
  | #   KOD            |    | #   KOD            |         | [ # ]  KOD               |
  |     GR-001         |    |     GR-001         |         | [   ]  GR-001            |
  | @   AD             |    | @   AD             |         | [ @ ]  AD                |
  |     Örnek kayıt    |    |     Örnek kayıt    |         | [   ]  Örnek kayıt       |
  +--------------------+    +--------------------+         +--------------------------+
   simge gri #97a3b6         simge var(--bs-primary)        32x32 px açık mavi kare, köşe
   zemin yok                 zemin yok                      var(--bs-border-radius); simge
   sütun 22 px (:476)        sütun 22 px                    rengi temaya göre (tablo)
                             = d) BL-681'in aynısı          sütun 22 px -> 32 px
```

**Renk ve karşıtlık (WCAG göreli parlaklık; salt okunur Python, `L = 0,2126 R + 0,7152 G + 0,0722 B`, doğrusallaştırılmış sRGB; oran
`(L1 + 0,05) / (L2 + 0,05)`; simge metin dışı öğedir, gereken 3:1).** Değerler varsayılan temanın değişkenleridir
(`vendor/css/core.css`: açık `:7-132`, koyu `:134-188` ve `:8087-8132`; kart zemini `--bs-card-bg` = `--bs-paper-bg`, açık `#fff`
`:8056`, koyu `#2b2c40` `:8123`, koyu `.card` `:12568`). Sayfa zemini (`--bs-body-bg`) alanların altında değildir; alanlar kartın ya
da hızlı bakış bölümünün (`.backbone-preview-section`, `background: var(--bs-card-bg)`, `backbone-custom.css:464-468`) içindedir.

Seçenek A (seçildi, O-7) — simge doğrudan kart zemininde (zemin yok):

| Tema · durum | Simge | Kart zemini | Simge / kart |
|---|---|---|---|
| açık · normal | `var(--bs-primary)` `#696cff` | `#ffffff` | 4,05:1 |
| açık · gecikmiş | `var(--bs-danger)` `#ff3e1d` (`:7626-7628`, değişmez) | `#ffffff` | 3,52:1 |
| koyu · normal | `var(--bs-primary)` `#696cff` | `#2b2c40` | 3,38:1 |
| koyu · gecikmiş | `var(--bs-danger)` `#ff3e1d` | `#2b2c40` | 3,88:1 |

Seçenek B (düzeltilmiş; seçilmedi (O-7 A, sahip, 2026-12-28)) — rev 02.3'teki B (simge `--bs-primary` / `--bs-danger`, zemin `--bs-primary-bg-subtle` / `--bs-danger-bg-subtle`)
koyu-normalde 2,81:1, açık-gecikmişte 2,84:1 veriyordu. Düzeltilmiş B'de zemin aynı kalır, simge rengi yalnız bu iki durumda temanın
kendi "vurgu metni" değişkenine geçer; bütün renkler var olan değişkenlerdir, `color-mix` gerekmez:

| Tema · durum | Simge | Zemin | Simge / zemin | Simge / kart | Zemin / kart |
|---|---|---|---|---|---|
| açık · normal | `var(--bs-primary)` `#696cff` | `var(--bs-primary-bg-subtle)` `#e7e7ff` | 3,33:1 | 4,05:1 | 1,22:1 |
| açık · gecikmiş | `var(--bs-danger-text-emphasis)` `#66190c` | `var(--bs-danger-bg-subtle)` `#ffe0db` | 9,91:1 | 12,29:1 | 1,24:1 |
| koyu · normal | `var(--bs-primary-text-emphasis)` `#a5a7ff` | `var(--bs-primary-bg-subtle)` `#35365f` | 5,19:1 | 6,23:1 | 1,20:1 |
| koyu · gecikmiş | `var(--bs-danger-text-emphasis)` `#ff8b77` | `var(--bs-danger-bg-subtle)` `#4d2f3a` | 5,17:1 | 5,99:1 | 1,16:1 |

Türetme: açık temada `--bs-primary-bg-subtle` `#e7e7ff`, `color-mix(in srgb, var(--bs-paper-bg) 84%, var(--bs-primary))`'nin sonucuyla
aynıdır, yani Sneat'in `.bg-label-primary` tonu (`core.css:15032-15035`, `--bs-bg-label-tint-amount: 84%` `:8052`). `--bs-*-text-emphasis`
değişkenleri temaya göre yeniden tanımlıdır (açık `:53`, `:58`; koyu `:150`, `:155`), bu yüzden gecikmiş kural tek kuraldır. Zemin / kart
oranı süs içindir, 3:1 gerekmez (bilgiyi simge taşır). Seçilmeyen yol: gecikmiş simge `var(--bs-danger)` kalsın diye zemin
`color-mix(in srgb, var(--bs-paper-bg) 90%, var(--bs-danger))` olursa açıkta `#ffece8` 3,09:1, koyuda `#402e3c` 3,56:1 verir; oran sınırda,
zemin karttan güç ayrılır (1,14:1 ve 1,09:1). Bedeli: B'de gecikmiş simge etiket ve değerden (`--bs-danger`) farklı bir kırmızı tonudur
(açıkta koyu, koyuda açık). Ölçüm notu (A ve B'de aynı, bu paket değiştirmez): gecikmiş etiket ve değer metni `#ff3e1d` açık kartta 3,52:1,
metin için gereken 4,5:1'in altında; kapsam dışı "açık renkli rozet ve düğme kontrastı" satırına girer. Oranlar varsayılan ana renk
içindir; şablon özelleştiricisi kullanıcıya ana rengi değiştirtir (`wwwroot/assets/js/config.js:345-350`, `controls: ['color', …]`),
başka ana renkte oranlar ölçülmedi (A ve B için aynı sınır).

**B'nin CSS'i — seçilmedi (O-7 A, sahip, 2026-12-28); uygulanmaz, kayıt olarak durur.**

```text
:476   grid-template-columns: 22px minmax(0, 1fr);  ->  grid-template-columns: 2rem minmax(0, 1fr);   (32 px)
yeni (:481-486'nın ardı)
.backbone-preview-field > i {
    display: inline-flex; align-items: center; justify-content: center;
    width: 2rem; height: 2rem; margin-top: 0;
    border-radius: var(--bs-border-radius);
    background-color: var(--bs-primary-bg-subtle);
}
[data-bs-theme=dark] .backbone-preview-field:not(.backbone-preview-field-overdue) > i { color: var(--bs-primary-text-emphasis); }
yeni (:7626-7628'in hemen ardı; :7626-7628 değişmez)
.backbone-preview-field-overdue > i {
    color: var(--bs-danger-text-emphasis);
    background-color: var(--bs-danger-bg-subtle);
}
```

Simge rengi açık temada `:482`'den (`var(--bs-primary)`, d) gelir. `> i` (doğrudan çocuk) bilerek seçilmiştir: soyundan `i` olsaydı zemin
ve 32 px kutu `TaskTypes`'ın etiket içi 10 simgesine ve 6 görünümün değer içi simgelerine (ör. kopyalama düğmesi) de geçerdi (Owned
Objects 5). Koyu tema satırındaki `:not(.backbone-preview-field-overdue)` olmazsa koyu temada gecikmiş simge maviye döner (koyu satırın
özgüllüğü gecikmiş kuralınkinden yüksektir).

**Hiza: sütun 22 -> 32 px (yalnız B; seçilmedi (O-7 A, sahip, 2026-12-28); uygulanmaz).**

- Kapsam (Owned Objects 5, rev 02.4'te doğrulandı): 55 görünüm / 547 alan, 8 betik / 15 alan kurucu. Zemin ve 32 px kutu 537 görünüm
  alanına ve 15 betik kurucusuna gelir; sütun genişliği 547 alanın hepsinde değişir.
- Etiket ve değer: ızgaranın ikinci sütunu 10 px sağa kayar (sağdan sola dilde sola); `column-gap: .75rem` değişmez. Kutu 32 px yüksektir,
  etiket (`.875rem`, satır yüksekliği `1.375`) + `mt-1` + değer iki satırlık bloğu yaklaşık 44 px'tir (çıkarım, hesap): iki satırlı alanda
  satır yüksekliği değişmez, `align-items: start` korunur; simgenin ortası bugünkü gibi etiket satırının değil, kutunun ortasına (etiketle
  değer arasına) düşer. Bu görünür bir yerleşim değişikliğidir, çizimdeki gibidir.
- `Tasks/TaskTypes/Details.cshtml` (10 alan): ilk sütunda etiket durur; sütun 32 px'e çıkınca bu sayfanın etiket sütunu da genişler. Bugünkü
  görünümü tarayıcıda ölçülmedi; denemede bakılır (bozuksa ayrı izleme maddesi, bu paket o sayfaya dokunmaz).
- Dar ekran ve hızlı bakış: hızlı bakış paneli `min(568px, 100vw)` (`:442-445`); 375 px'te değer sütunu 10 px daralır, uzun değer daha erken
  kırılır (`overflow-wrap: anywhere`, `:496`, taşma yok). Golden Slim `_DetailsQuickView.cshtml` 5 alan tam genişlikte; Golden Compact
  `Details.cshtml` 12 alan `col-md-6` ızgarasında.
- Bozulma riski: 🟡 — yalnız görsel; tıklama ve veri değişmez. En olası bozulmalar: `TaskTypes` etiket sütunu, değer içinde simgesi olan
  6 görünüm (seçici `> i` ile korunur), betikle kurulan Work Center alanları (`app.js:3167`, `:3314` gecikmiş ve çakışma alanları).
- Ölçüm: (1) durağan test (d)'nin dosyası) üretim CSS'inden `:476` sütununu `2rem`, `> i` kuralının `width` / `height` `2rem` ve
  `background-color` değişkenini, koyu satırın `:not(.backbone-preview-field-overdue)` taşıdığını ve gecikmiş `> i` kuralının `:7626-7628`'den
  sonra geldiğini okur (AC-22, SB-E1…SB-E3). (2) Tarayıcı denemesinde (E3) Golden Compact Details, Golden Slim hızlı bakış, Work Center
  gecikmiş görev, `TaskTypes` Details ve `SupplyChain/Claims` hızlı bakışta, 1440 ve 375 px, `en` ve `ar`, açık ve koyu temada:
  `getBoundingClientRect` ile kutu 32×32, etiketin başlangıcı kutu kenarı + 32 + 12 px; `getComputedStyle` ile simge ve zemin renkleri
  okunup yukarıdaki dört oran yeniden hesaplanır; kopyalama düğmesi simgesinin zeminsiz kaldığı görülür. Görüntüler ve okunan değerler kabul
  kaydına bağlanır.

**Toplantı ayrıntısı.**

- A (seçildi): Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde
  (kule beyanı), üründe yok. Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya
  uydurur. FU04 Toplantı dosyalarına dokunmaz (`Views/Meetings/**` korunan yol). Zemin ortak kuraldan (`.backbone-preview-field i`)
  gelmiyor (main'de ve bu klonun hiçbir dalında bu kural zemin taşımıyor); d)'nin testi ortak kuralda zemin olmadığını kilitler
  (SB-E0). Toplantı işi zemini ortak CSS'e yazarsa o test Toplantı'nın PR'ında kırmızı olur ve iş Golden'a uyar.
- B (seçilmedi (O-7 A, sahip, 2026-12-28)): Toplantı ayrıntısı `.backbone-preview-field` ile yazılırsa zemini ortak kuraldan alırdı;
  Toplantı kulesi çizimini B'ye uydururdu; FU04 Toplantı dosyalarına yine dokunmazdı.
- XMC-001: yeni X satırı gerekmez; FU04 Toplantı dosyasına ve Toplantı için yazılmış bir kurala dokunmaz. rev 02.4'teki koşullu not
  ("Toplantı'nın simge zemini FU04 DL-2'den önce ortak `backbone-custom.css`'te main'e girerse yeni MOD-0357 satırı") üründe zemin
  olmadığı için bugün geçersizdir. Güvence: DL-2 tabanında `backbone-custom.css` yeniden ölçülür (Ready-for-dev); orada
  `.backbone-preview-field` simgesinde zemin görülürse DL-2 durur ve sahibe sorulur. İzleme: FU04-T8.

**Ek saat (yazarın tahmini).**

| Kalem | A (seçildi) | B (seçilmedi (O-7 A, sahip, 2026-12-28)) |
|---|---|---|
| CSS (sütun, `> i` kutusu, koyu tema satırı, gecikmiş kural) | 0 (d ile aynı satır) | 0,5 |
| İki tema (koyu satırın özgüllüğü, gecikmiş simgenin koyuda maviye dönmemesi) | 0 | 0,5 |
| Gecikmiş alan (Work Center'da gecikmiş görev verisi, açık / koyu) | 0 (AC-18'de zaten) | 0,5 |
| Hiza kontrolü (beş yüzey, 1440 / 375 px, `en` / `ar`) | 0 | 1–1,5 |
| Test (durağan CSS testi, sabotaj ve kayıt) | 0,25 (zeminsizlik iddiası, SB-E0) | 0,75–1 |
| Tarayıcı denemesi (renk okuma, oranlar, görüntüler, kabul kaydı) | 0 (AC-21 ortak denemede) | 0,75–1 |
| Toplam | +0,25 saat | +4–5 saat |

rev 02.3'teki "+1,5–2 saat" iki temayı, gecikmiş alanı ve hiza kontrolünü ayrı saymıyordu.

- CT ve 4Modul önerisi A idi (yazar önerisi de A; gerekçe: Golden bugün zeminsiz; ek iş 0,25 saat; B 547 alanın yerleşimini
  değiştirir ve gecikmiş simgenin tonunu etiketten ayırır). Sahip kararı: A (O-7, sahip, 2026-12-28). DL-2'ye eklenen saat: +0,25.

### 7. DL-2f — açılır kutuda (Select2) uzun ad okun altına giriyor (ek; O-8 kabul)

**Ölçüm.** `backbone-custom.css:7599-7600` (MOD-0024 kişi / pozisyon seçicisi bloğu, başlık `:7514-7515`):

```text
.select2-container--default .select2-selection--single .select2-selection__rendered .diten-opt { min-width: 0; }
.select2-container--default .select2-selection--single .select2-selection__rendered { display: flex; }
```

İkinci satır seçici sınıf taşımaz: ürünün bütün tek seçimli Select2 kutularına uygulanır. Üretici CSS'i aynı öğeye `display: block;
overflow: hidden; text-overflow: ellipsis; white-space: nowrap; padding-right: 20px` verir (`wwwroot/assets/vendor/libs/select2/select2.css:18-25`).
Mekanizma (çıkarım, tarayıcıda ölçülmedi): `display: flex` olunca seçili ad anonim bir esnek öğe olur, `text-overflow: ellipsis` ona
uygulanmaz ve öğe içerik genişliğinden daralmaz; `overflow: hidden` dolgu kenarında kestiği için metin sağ dolguya, yani okun durduğu
alana taşar. `.diten-opt` satırı (`:7599` `min-width: 0`) bundan etkilenmez; sorun yalnız düz metinli seçimdedir.

**Golden'da uzun adlı açılır kutu var mı (ölçüldü):** yok. Golden Compact `_Form.cshtml:60` (`ReferenceType`, `col-12 col-md-6`) ve Golden
Slim `_CreateEditOffcanvas.cshtml:48` (tam genişlik) seçenekleri kısa sabit değerlerdir; en uzunu ru "Пользовательский" /
"Профессиональный" (16 harf). Filtre kutuları (`_Filter.cshtml`, Compact `:14-40`, Slim `:14-28`) kendi filtre kurallarıyla çizilir. Yani
Golden'da uzun ad kusuru bugün görünmez, ama kural Golden'a da uygulanır.

**Temizleme düğmeli (`allowClear`) düz kutu (rev 02; çıkarım, tarayıcıda ölçülmedi).** Üretici Select2 4.0.13'tür
(`vendor/libs/select2/select2.js`); temizleme düğmesi `span.select2-selection__clear` `.select2-selection__rendered`'ın **içine, başa**
eklenir (`…prepend($remove)`) ve sağa yüzmesini üretici CSS'i verir (`select2.css:165-169` `float: right`). `:7600` kutuyu esnek kutu yapınca
esnek öğelerde `float` etkisizdir; düğme belge sırasıyla, yani adın soluna (sağdan sola dilde sağına) düşebilir. Etki uzun adla sınırlı
değildir: değer seçili her `allowClear`'lı düz tek seçimli kutuyu ilgilendirir. Ölçüm (`git grep -l allowClear -- 'frontend/Diten.Web/wwwroot/assets/js/**'`):
**119 betik dosyası** `allowClear` geçirir (147 satır; 104'ü `allowClear: true`); kaçının tek seçimli olduğu ve kaçında düğmenin bugün
yanlış yerde durduğu ayrılmadı. Görünümlerde `data-allow-clear` 0. Golden'da: Slim panel `#slimReferenceType` `allowClear: true`
(`GoldenReferenceSlim/index.js:124-129`); iki Golden listenin tek seçimli `filterPriority` süzgeci `diten-datatable.js:624` ile
`allowClear: true` alır (Compact `index.js:40`, Slim `index.js:39`); süzgeç çipinin temizleme düğmesine ayrıca kural vardır
(`backbone-custom.css:593`, `:1380`), etkileşimi ölçülmedi. Compact form kutusu (`GoldenReferenceCompact/form.js:34-37`) `allowClear`
taşımaz.

**Düzeltme ortak kuralda:** `:7600` yalnız `.diten-opt` taşıyan seçime daraltılır, örn.
`.select2-container--default .select2-selection--single .select2-selection__rendered:has(> .diten-opt) { display: flex; }`; düz metinli
seçim üreticinin `block` + `ellipsis` davranışına ve temizleme düğmesinin sağa yüzmesine döner (çıkarım). DL-2'de yapılır (O-8 kabul, sahip, 2026-12-28). Ek
tahmin: 1–1,5 saat (CSS, durağan test, kişi seçicisinde, uzun adlı düz bir kutuda ve `allowClear`'lı düz bir kutuda tarayıcı denemesi). Blok MOD-0024 için yazıldığından XMC-001 satırı X-7 (izin verildi, etkin).

## Golden etki tablosu

| Madde | Golden Compact | Golden Slim |
|---|---|---|
| DL-1 sayfa başlığı | yapılacak — `Index.cshtml:33-36`, `Details.cshtml:11-31`, `_Form.cshtml:12-32` (Create ve Edit `_Form` üzerinden) parçaya geçer | yapılacak — `Index.cshtml:33-36` parçaya geçer; Slim'de Details / Create / Edit sayfası yok, çünkü bunlar yan paneldedir (panel başlığı sayfa başlığı değildir) |
| a) satır menüsü çizgisi | yapılacak, ortak koddan kendiliğinden — sıra zaten doğru (`index.js:151-155`: quickView birincil, menü edit + kırmızı delete en altta); sayfa dosyasına dokunulmaz | yapılacak, ortak koddan kendiliğinden — sıra zaten doğru (`index.js:218-222`); sayfa dosyasına dokunulmaz |
| b) BL-690 kart açıklamaları | yapılacak — `_Form.cshtml:46`, `:89`, `:103`, `:139` + 7 resx; `Details.cshtml:37`, `:79`, `:87`, `:129` (O-6 kabul, AC-14) | yapılacak (O-5 kabul) — kart yok, çünkü form yan panelde (`_CreateEditOffcanvas.cshtml`); panel başlığının altına tek açıklama + 7 resx |
| c) BL-688 davet kartı | Compact'ta yok, çünkü davet kartı yalnız takvim yüzeylerinde (Work Center, Toplantı takvimi) çizilir; Golden'da davet yok | Slim'de yok, çünkü davet kartı yalnız takvim yüzeylerinde çizilir; Golden'da davet yok |
| d) BL-681 mavi simgeler | yapılacak, ortak CSS'ten kendiliğinden — `Details.cshtml` 12 alan (`:40` … `:162`); dosyaya dokunulmaz | yapılacak, ortak CSS'ten kendiliğinden — `_DetailsQuickView.cshtml` 5 alan; dosyaya dokunulmaz |
| e) simge zemini (O-7: A) | zaten doğru (bugün zeminsiz; A ile d ile biter, zeminsizlik testle kilitlenir) — B (`Details.cshtml` 12 alan, sütun 32 px) seçilmedi (O-7 A, sahip, 2026-12-28) | zaten doğru (bugün zeminsiz; A ile d ile biter, zeminsizlik testle kilitlenir) — B (`_DetailsQuickView.cshtml` 5 alan, sütun 32 px) seçilmedi (O-7 A, sahip, 2026-12-28) |
| f) açılır kutuda uzun ad (O-8 kabul) | yapılacak, ortak CSS'ten kendiliğinden — `_Form.cshtml:60` kutusu kurala tabi; bugün uzun adlı seçenek yok, uzun ad kusuru görünmez; form kutusu `allowClear` taşımaz, liste süzgeci `filterPriority` taşır (temizleme düğmesi etkisi tarayıcıda ölçülmedi) | yapılacak, ortak CSS'ten kendiliğinden — `_CreateEditOffcanvas.cshtml:48` kurala tabi; uzun adlı seçenek yok; kutu `allowClear: true` (`index.js:127`), liste süzgeci `filterPriority` de; temizleme düğmesi etkisi tarayıcıda ölçülmedi |

## Entity Fields

Yok. Paket entity, alan ya da veri tutmaz.

## Repo Scope

**DL-1 (yazılacak):**

- Yeni: `frontend/Diten.Web/Views/Shared/Components/PageHeader/_PageHeader.cshtml`
- Yeni: `frontend/Diten.Web/Models/PageHeader/PageHeaderViewModel.cs`
- Değişir: `frontend/Diten.Web/Views/DevEnablement/GoldenReferenceCompact/Index.cshtml`, `…/GoldenReferenceCompact/Details.cshtml`,
  `…/GoldenReferenceCompact/_Form.cshtml`, `…/GoldenReferenceSlim/Index.cshtml`
- Yeni test: `frontend/Diten.Web.Tests/Lists/PageHeaderWebTests.cs` (parça davranışı + render eşitliği)
- XMC-001 izniyle (X-6), iki dosyada üç iddia satırı: `frontend/Diten.Web/tests/tasks-form-golden-alignment.test.js` `:70` (Golden
  `_Form` için `<nav aria-label="breadcrumb">` arar) ve `:89` (Golden `_Form` için `<button type="submit" form="[^"]+"` arar);
  `frontend/Diten.Web/tests/wcn-detail-last-four.test.js` `:81` (Golden `Details.cshtml` için `aria-label="breadcrumb"` arar). Üçü de
  DL-1'den sonra kırmızı olur, çünkü bu işaretleme parçaya taşınır; düzeltme yalnız bu üç satırın Golden dosyası + `_PageHeader.cshtml`
  birleşik metnini okumasıdır (her dosyada parçayı okuyan en çok bir yeni sabit satırıyla), anlamı değişmez. Bunun için parça
  `<nav aria-label="breadcrumb">` ve `<button type="submit" form="@…"` dizilerini bu sırayla, harfi harfine taşır.
  `wcn-detail-last-four.test.js:82` (`SharedLocalizer["Back"]`) değişmez ve yeşil kalır, çünkü Golden `Details.cshtml` Back düğmesinin
  modelini `SharedLocalizer["Back"].Value` ile kurar (Owned Objects 1 geçiş tablosu); bu yazım DL-1'in koşuludur, başka bir yardımcıya
  taşınırsa `:82` kırmızı olur.

**DL-2 (yazılacak):**

- a) `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js` (`renderActions` `:73-95`); yeni test
  `frontend/Diten.Web/tests/datatable-row-menu-danger-divider.test.js`
- b) `…/GoldenReferenceCompact/_Form.cshtml` (`:46`, `:89`, `:103`, `:139`); `frontend/Diten.Web/Resources/Views/DevEnablement/GoldenReferenceCompact/GoldenReferenceCompactIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
  (O-5 kabul) `…/GoldenReferenceSlim/_CreateEditOffcanvas.cshtml` (`:7`, `:13-15`) ve
  `frontend/Diten.Web/Resources/Views/DevEnablement/GoldenReferenceSlim/GoldenReferenceSlimIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
  (O-6 kabul) `…/GoldenReferenceCompact/Details.cshtml` (`:37`, `:79`, `:87`, `:129`); yeni test
  `frontend/Diten.Web/tests/golden-card-descriptions.test.js`
- c) `frontend/Diten.Web/wwwroot/assets/js/shared/diten-invite-card.js` (`:86`); (O-9 kabul, X-2 izin)
  `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js` (yalnız `:1838` yorum ve `:1839` simge; `:1836` değişmez); yeni test `frontend/Diten.Web/tests/invite-card-decline-tone.test.js`
- d) `frontend/Diten.Web/wwwroot/assets/css/backbone-custom.css` (`:482`); yeni test `frontend/Diten.Web/tests/preview-field-icon-colour.test.js`
- e) O-7'de A seçildi: CSS değişmez, d)'nin test dosyasına (`preview-field-icon-colour.test.js`) zeminsizlik iddiası. B seçilmedi (O-7 A, sahip, 2026-12-28):
  aynı CSS dosyası `:474-486` (sütun `:476`, yeni `> i` kuralı ve koyu tema satırı) ve gecikmiş alan kuralının `:7626-7628` hemen ardına
  bir `> i` kuralı — kapsam dışı, yazılmaz; `:7626-7628` değişmez (Owned Objects 6)
- f) (O-8 kabul, X-7 izin) aynı CSS dosyası `:7600`; yeni test `frontend/Diten.Web/tests/select2-single-rendered-scope.test.js`

Bir dilimin PR'ı yalnız o dilimin satırlarını değiştirir (AC-19).

## Protected Paths

`.antigravity/**` (kural metni bu pakette değişmez), `execution/registries/**`, `execution/approvals/**`, `.github/**`, `services/**`,
`gateway/**`, ana paket (bayt bayt aynı), `frontend/Diten.Web/Views/Archive/**`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`,
`_LayoutTenantShell.cshtml` ve `_LayoutPlatformAdmin.cshtml`, `frontend/Diten.Web/wwwroot/assets/vendor/**` (Select2 üretici CSS'i dahil).
Liste sayfalarının kendi JS dosyaları (`ESignature/requests.js`, `Inventory/Locations/index.js`, `Platform/Tenants/index.js`,
`TimeEntry/Categories/index.js`, `TimeEntry/Approvals/index.js` dahil), iki
Golden'ın `index.js` dosyaları, Golden `Create.cshtml` / `Edit.cshtml`, `_DetailsQuickView.cshtml`, `Views/Meetings/**`, `Views/Tasks/**`.
`WorkCenterNext/app.js`'te `:1838` ve `:1839` dışındaki her satır, `:1836` dahil (O-9 kabul edildi; X-2 izni yalnız bu iki satır içindir). Başka modülün dosyası XMC-001 izni olmadan değişmez.

## Dependencies

- **Sıra (`diten-datatable.js` yazarları; CT kararı O-10, CT · Destek, 2026-12-27, kapandı):** MOD-0018-FU36 DL-1 -> MOD-0286-FU04
  DL-2 -> sonra MOD-0286-FU02 DL-1, Toplantı açılış süzgeci ve Zaman durum rozeti (rev 02.7 eki, aşağıda), hangisi önce hazırsa;
  Zaman için FU04 DL-2'den sonra kesindir. Aynı anda tek yazar; arkadaki, öndekinin birleşmesinden sonra main'i alır ve çakışmayı kendi çözer. FU36 satırı 2026-12-30'a kadar gelmezse FU04 DL-2 öne geçer. FU02 DL-1
  bugün iki alan izni bekliyor, erken hazır olmaz. **FU04 DL-2 kapısı (tek cümle, paketin her yerinde aynı):** FU36 DL-1 birleşti ya da
  2026-12-30'a kadar FU36 onay satırı gelmedi; aynı anda tek yazar kuralı korunur. FU36 onay satırı 2026-12-30'a kadar gelmiş ama FU36
  DL-1 henüz birleşmemişse kapı kapalıdır ve FU04 DL-2 bekler. Ölçüm notları: FU36 paketinin `chore/auth/mod0018-fu36-approval` ucundaki sürümü
  (`3bef3ccc7`) `diten-datatable` adını geçirmiyor (FU36'nın bu dosyaya yazdığı CT kararına dayanır, bu ağaçta doğrulanmadı); kardeş
  taslak MOD-0286-FU02 (Saved View Field Scope; `status: draft`, rev 05.3, yalnız yerel dal `claude/mod0286-saved-view-scope-501c55`
  `49b26c8fe`, main'de değil) DL-1'inde aynı dosyaya yazar: `createViewState` içindeki iki kapı (FU02 tabanı `bbcf42ba2`'de `:410`,
  `:441`) ve `createList` tür doğrulaması. FU04 DL-2 `renderActions`'a (`:73-95`) yazar; işlevler ayrıdır ama dosya ortaktır, sonra
  giden satır atıflarını yeniden ölçer. Bu yerel kaynaklar için Implementation Notes "Ölçüm yöntemi"ndeki F-6 cümlesi geçerlidir: FU02
  ve FU36 durumunu CT ölçer.
- **Zaman durum rozeti (rev 02.7; kaynak: "Zaman kulesinin ölçümü, CT · 4Modul aracılığıyla, CT · Destek aktarımı, 2026-12-28"):**
  Zaman alanı `diten-datatable.js:68-72`'ye (`renderStatusBadge`) durum rozeti seçeneği ekleyecek. Birleşik sıra: MOD-0018-FU36 DL-1 ->
  MOD-0286-FU04 DL-2 -> (MOD-0286-FU02 DL-1, Toplantı açılış süzgeci, Zaman durum rozeti; hangisi önce hazırsa; aynı anda tek yazar).
  Zaman için "FU04 DL-2'den sonra" kesindir: Zaman, FU04 DL-2'nin birleşmesinden sonra main'i alır ve çakışmayı kendi çözer; FU04 DL-2
  Zaman'ı beklemez. FU04 DL-2 `renderActions`'a (`:73-95`), Zaman `renderStatusBadge`'e (`:68-72`) yazar; işlevler ayrı, dosya ortak.
  FU04 DL-2 kapısı yukarıdaki "Sıra" maddesindeki tek cümledir, değişmedi. Zaman işinin paket ya da dilim kimliği bu pakette ölçülmedi.
- **DL-1 ile DL-2 ilişkisi:** DL-2 DL-1'e dayanmaz. DL-2 uzarsa DL-1 kendi PR'ıyla gider (Toplantı ayrıntı işi onu bekliyor); Golden
  düzeltmeleri (a–f) DL-2'de birlikte kalır, sahip ayrı PR istemiyor. e) ve f) DL-1'i bekletmez; kararları alındı (O-7 A, O-8 kabul,
  2026-12-28), ikisi DL-2'de yapılır. İki dilim de `_Form.cshtml`'e dokunur (DL-1 `:12-32`, DL-2b kart
  başlıkları): sonra giden dilim öncekinin üstüne yeniden ölçülür.
- **Toplantı:** Toplantı ayrıntı sayfası DL-1'in main'e girmesini bekler; bu paket o sayfaya dokunmaz.
- **Onay ön koşulları:** açık sahip kararı yok; O-1, O-2, O-4…O-9 sahip kararıyla kapandı (2026-12-28, "Sahip kararları (2026-12-28)"),
  O-3, O-10 ve O-11 CT kararıyla kapandı ("Kapanan kararlar"). O-1: kayıt satırı ayrı commit'te eklendi (planned). XMC-001 satırları
  (X-1…X-7) izinle kayda geçti (2026-12-28). Kalan ön koşul: bu baytların bağımsız kontrolü ve CT tarafındaki onay satırı.
- **Tahmin (kule):** DL-1 yaklaşık 3 saat; DL-2 7–9,5 saat (yazarın kırılımı: a 2–2,5; b 2–3; c 0,5–1; d 1–1,5; ortak tarayıcı
  denemesi ve PR 1,5). Ekler (yazarın tahmini): e) A (seçildi) +0,25 saat; B seçilmedi (O-7 A, sahip, 2026-12-28), +4–5 saat sayılmaz (kırılım Owned
  Objects 6); f) +1–1,5 saat. A ile güncel toplam: DL-2 8,25–11,25 saat (eski üst sınır 16 saat B ve f ile). AC-24'teki sahip göz
  kontrolü uygulayıcı saatine sayılmadı.
  BL-686'nın ilk parça tahmini (4–5 saat) Toplantı ayrıntısını da içeriyordu; burada yok.
- **Hedef tarih:** kod 3–5 Ocak 2027 (BL-686, BL-690 tetikleyicileri; ortak parça listesi `21c74fab5:…:18` "kod en erken 30 Aralık").

## Runtime Constraints

Yalnız `frontend/Diten.Web` (Web, port 5001). Servis, Gateway, veri, kiracı, izin değişmez. Parça sunucuda çizilir, JS'i yoktur. Ortak
CSS ve JS değişiklikleri her iki kabukta (kiracı ve platform) yüklenen dosyalardadır; etkisi Owned Objects 2, 5, 6 ve 7'de ölçüldü.

## Layout & Shell Contract

`shell: tenant`. Değişen Golden sayfaları `Layout = "_LayoutTenantShell";` satırını açıkça taşımaya devam eder (ölçüldü: Compact
`Index.cshtml:8`, `Details.cshtml:7`, `Create.cshtml:7`, `Edit.cshtml:7`; Slim `Index.cshtml:8`). `_PageHeader.cshtml` bir partial'dır,
`Layout` satırı yoktur ve kabuktan bağımsızdır (sonra platform sayfaları da kullanabilir). Görünüm klasörü değişmez:
`Views/DevEnablement/GoldenReference{Compact,Slim}/`.

## Backend File Convention

Yok: servis kodu değişmez.

## Frontend File Contract

- Yeni ortak parça: `Views/Shared/Components/PageHeader/_PageHeader.cshtml` + `Models/PageHeader/PageHeaderViewModel.cs` (Owned Objects 1).
- Golden Compact dosya seti (`Index`, `Create`, `Edit`, `Details`, `_Form`, `_Filter`, `_DataTable`, `_IndexL10n`, marker) ve Golden Slim
  dosya seti (`Index`, `_Filter`, `_DataTable`, `_IndexL10n`, `_CreateEditOffcanvas`, `_DetailsQuickView`, marker) aynı kalır; dosya
  eklenmez, silinmez.
- `data_mode` yok (paket liste ekranı sahibi değil); Golden'ların `data_mode` değerleri değişmez.
- Liste ekranı dokunma protokolü (BL-440): Golden `Index.cshtml` (DL-1) ve doğrulayıcının okuduğu `diten-datatable.js` (DL-2) değiştiği
  için iki Golden'da her dilimde `python3 .antigravity/scripts/verify_datatable_page.py . --area DevEnablement --module GoldenReferenceCompact
  --reference compact --format gaps` ve aynı komut `--module GoldenReferenceSlim --reference slim` ile koşturulur; sapma varsa numaralı listeyle sahibe sorulur, sessizce düzeltilmez ya da atlanmaz (AC-4).
- Lookup: yok; select, filtre ya da varsayılan değer eklenmez, `/api/lookups` tüketicisi ve sabit liste yok.

## Localization

Golden'lar kiracı modülüdür (`_LayoutTenantShell`): her yeni anahtar 7 dilde (en, tr, fr, es, zh, ar, ru) yazılır
(`.antigravity/rules/localization-standard.md` §1; `frontend-standards.md` L10N-002). Ölçüldü: Golden Compact 7 resx (42 anahtar), Golden
Slim 7 resx (24 anahtar), `frontend/Diten.Web/Resources/Views/DevEnablement/GoldenReference{Compact,Slim}/`.

- DL-1: yeni metin yok. Parça kendi metnini üretmez; Golden sayfaları var olan anahtarları geçirir (`GoldenReferenceCompactTitle`,
  `GoldenReferenceSlimTitle`, `PageDescription`, `FormTitleCreate`, `FormTitleEdit`, SharedResource `Details`, `Back`, `Edit`, `Cancel`,
  `Save`). Tek sabit `aria-label="breadcrumb"` (CT kararı O-3, kapandı; yerelleştirme FU04-T5).
- DL-2b: Compact 4 anahtar × 7, Slim 1 anahtar × 7 (O-5 kabul); İngilizce dışı değer İngilizceyle aynı olamaz. Compact Details
  açıklamaları (O-6 kabul) yeni anahtar getirmez.
- DL-2a, c, d, e, f: metin yok.
- Ölçüldü, kapsam dışı: Compact resx'teki `FormPageDescription` anahtarı hiçbir görünümde kullanılmıyor (yalnız 7 resx'te geçer).

## Validation Rules

Kullanıcı alanı yok. Parça girdisi kuralları (Owned Objects 1 tablosu): `Title` boş olamaz; her `PageHeaderAction`'da `Href` ve
`SubmitFormId`'den tam olarak biri dolu; ihlal render sırasında `InvalidOperationException` (sessiz boş başlık yok). İki denetimin her
biri parçada ya da modelde **tek yerde, tek ifadeyle** yazılır (iki yerde ya da dallara bölünmüş yazılmaz); SB-H4 ve SB-H5 bu koşula
dayanır (AC-1, AC-6). `Breadcrumbs` boşsa
`nav` çizilmez; `Actions` boşsa düğme kutusu çizilmez; `Description` boşsa paragraf çizilmez. Satır menüsü kuralının girdisi
`renderActions`'ın bugünkü girdisidir; yeni seçenek yok (O-2 kabul: kural bütün listelere kendiliğinden, sayfa başına seçenek yok).

## Failure Path to Verify

- **Eksik:** `Title` boş -> istisna (T-H5); `Href` ve `SubmitFormId` ikisi boş ya da ikisi dolu -> istisna (T-H6); açıklamasız sayfa ->
  paragraf yok (Golden Details ve `_Form`).
- **Yinelenen:** iki başlık — Golden dosyasında parçadan başka `<h5` kalmaz (AC-3); menüde birden çok çizgi — kural en fazla bir çizgi
  koyar (T-A5).
- **Görünür liste:** `visible: false` öğeler çizilmez ve kural görünür listede çalışır (T-A6, T-A9: `Tenants/index.js` biçimi).
- **Yetkisiz:** yeni endpoint ya da izin yok; Golden sayfalarının var olan izin denetimi değişmez; parça yalnız yetkili sayfanın içinde
  çizilir. Yetkisiz okura iskelet çizilmez kuralı (UAS-001) sayfanındır, parça bunu değiştirmez.
- **Eşzamanlılık:** `diten-datatable.js`'e beş iş (FU36 DL-1, FU04 DL-2, FU02 DL-1, Toplantı açılış süzgeci, Zaman durum rozeti) sırayla ve aynı anda tek yazarla yazar (Dependencies; CT kararı O-10). FU04 DL-2
  yalnız kapı açıkken başlar: FU36 DL-1 birleşti ya da 2026-12-30'a kadar FU36 onay satırı gelmedi; aynı anda tek yazar. Arkadaki iş
  öndekinin birleşmesinden sonra main'i alır, çakışmayı kendi çözer ve kendi değişikliğini yeniden ölçer. `_Form.cshtml` iki dilimde değişir; sonra gelen yeniden ölçülür.
- **Gecikmiş alan:** `:482` değişikliği gecikmiş alanın kırmızısını ezmemeli (AC-17; SB-D1); ortak kuralda zemin olmamalı (O-7 A,
  AC-22, SB-E0). B'ye ait koşullar (koyu tema satırı `:not(.backbone-preview-field-overdue)`, SB-E2; `> i` kutusu, SB-E3) seçilmedi (O-7 A, sahip, 2026-12-28).
- **Açılır kutu:** f) kişi / pozisyon seçicisinin iki katmanlı satırını bozmamalı (`:7599` `.diten-opt` hâlâ esnek kutuda; AC-23);
  `allowClear`'lı düz kutuda temizleme düğmesi üreticinin yerine dönmeli (AC-23 (2); bugünkü yeri tarayıcıda ölçülmedi).
- **Sağdan sola ve dar ekran:** `ar` ve 375 px genişlikte Golden başlıkları bugünküyle aynı görünür (AC-21). Biçim B'de `flex-wrap` yok;
  bugün de yok, değiştirilmez (FU04-T5).
- **Kodlama:** model `string` taşır ve Razor onu kodlar; bugünkü `IHtmlLocalizer` çıktısı kodlanmadan yazılır. Proje `WebEncoderOptions`
  ayarlamıyor (`git grep -n -i 'WebEncoderOptions\|UnicodeRanges' -- '*.cs'` boş), bu yüzden Türkçe gibi dillerde HTML baytları farklı,
  görünen metin aynıdır; eşitlik `tr`'de HTML çözülerek ölçülür (AC-2). Kaynak değerinde HTML işaretlemesi yok (ölçüldü: Golden
  başlık anahtarları düz metin).

## Authorization Convention

Yeni izin, policy ya da endpoint yok. Golden sayfalarının ve liste sayfalarının var olan `[HasPermission]` denetimi değişmez. Aktör
türü değişmez.

## Audited Events

Bu paketin yazma komutu yok; tabloda komut satırı yok ve istisna sınıfı talep edilmez (AUD-001). Değişiklik yalnız görünümdür.

## Gateway / API Routing Decision

Karar: Gateway değişikliği gereksiz; endpoint yok, integration-agent işi yok.

## Acceptance Criteria

**Dilim eşlemesi (F-3; maddelerin metninden okundu).** DL-1: AC-1…AC-8, AC-19, AC-20, AC-21, AC-24. DL-2: AC-4, AC-5, AC-7, AC-8 ve AC-9…AC-24. Her iki dilimde: AC-4, AC-5, AC-7, AC-8, AC-19, AC-20, AC-21, AC-24. AC-5 iki dilimdedir, çünkü DL-2 de layout satırı taşıyan Golden Compact `Details.cshtml`'i değiştirir. AC-7'nin X-6 kısmı yalnız DL-1'e düşer; tam vitest ve `dotnet test` kısmı her iki dilime, `time-entry-t2b-admin.test.js` izlemesi DL-2'ye düşer. AC-21'in DL-1 ve DL-2 kısımları ayrı yazılıdır.

- [ ] AC-1 (zorunlu) — DL-1 parça ve model: `frontend/Diten.Web/Views/Shared/Components/PageHeader/_PageHeader.cshtml` `@model Diten.Web.Models.PageHeader.PageHeaderViewModel` ile başlar; `frontend/Diten.Web/Models/PageHeader/PageHeaderViewModel.cs` Owned Objects 1 tablosundaki üç türü ve üyeleri taşır; `PageHeaderWebTests` parçayı Razor motoruyla gerçekten çizer ve T-H1…T-H8 durumlarının hepsi geçer; boş `Title` denetimi ve `Href` / `SubmitFormId` tekliği denetimi her biri parçada ya da modelde tek yerde, tek ifadedir (Validation Rules); parça konum satırını `<nav aria-label="breadcrumb">` dizisiyle, harfi harfine ve yerelleştirmesiz çizer (CT kararı O-3, kapandı).
- [ ] AC-2 (zorunlu) — DL-1 başlık bölgesi eşitliği: Golden Compact `Index.cshtml`, `Details.cshtml`, `Create.cshtml`, `Edit.cshtml` ve Golden Slim `Index.cshtml` üretim görünümü (`.cshtml`) görünüm motoruyla (`IRazorViewEngine`, `frontend/Diten.Web.Tests/Traceability/TraceViewRenderer.cs` `:35-61` düzeni) `en` kültüründe çizilir ve **yalnız başlık bölgesi** karşılaştırılır. Bölge, normalleştirilmiş çıktıda Biçim A için `<div class="mb-3"><h5 class="mb-0">`, Biçim B için `<div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">` açılış dizisinin başından eşleşen `</div>`'e kadardır; test bu dizinin çıktıda tam bir kez geçtiğini de iddia eder. Layout çıktısı (varlık bağlantıları ve `asp-append-version` `?v=` ekleri dahil; ör. `_LayoutTenantShell.cshtml:87` `backbone-custom.css`, `:663` `diten-datatable.js`) ve başlık dışındaki gövde karşılaştırmaya girmez; DL-2'nin bu dosyaları değiştirmesi DL-1 testini etkilemez. Normalleştirme `ListShellRenderEqualityTests.cs:176-181` ile aynıdır (metin düğümünün boşluğu korunur; düğme metni Owned Objects 1 "Boşluk" paragrafındaki gibi ayrı satırdadır). "Önce" metni işin tabanında aynı çıkarma ve normalleştirmeyle yakalanıp teste sabit yazılır; çıkarılan bölge sabitle eşittir. Golden Compact `Details.cshtml` başlık bölgesi model kimliğini taşır (`/GoldenReferenceCompact/Edit/@Model.Id`, `:27`; `GoldenReferenceCompactEditViewModel.Id` `Guid?`): "önce" yakalaması ve test aynı sabit `Guid` kimlikli modeli kullanır ve kimlik sabitte harfi harfine durur. `tr` kültüründe iki taraf `WebUtility.HtmlDecode` sonrası eşittir. Karşılaştırma yalnız üretim görünümünün gerçek çiziminden yapılır. Düzen (layout) çıktıda olmayabilir (`TraceViewRenderer` görünümü `isMainPage: false` ile alır ve kendi açıklamasında yalnız gövdeyi çizdiğini söyler); bu önemsizdir, çünkü karşılaştırma başlık bölgesini çıktıdan çıkarır ve düzen bölgenin parçası değildir. Görünüm hiç çizilemiyorsa (motor görünümü bulamaz ya da çizim istisna atar) uygulayıcı durur ve CT'ye sorar; yedek yol yoktur (parçayı modelle tek başına çizmek, elle kurulmuş metin ya da kopya görünüm kabul edilmez). Uygulanabilirlik dayanağı (ölçüm değil, test koşulmadı): `TraceViewRenderer` `Layout = "_LayoutTenantShell";` satırını taşıyan bir görünümü bu yolla çizer (`ESignaturePagesWebTests.cs:245`, görünüm `Views/ESignature/MySignature.cshtml:9`).
- [ ] AC-3 (zorunlu) — Golden başlıkları parçadan gelir: Golden Compact `Index.cshtml`, `Details.cshtml`, `_Form.cshtml` ve Golden Slim `Index.cshtml` her biri `~/Views/Shared/Components/PageHeader/_PageHeader.cshtml` partial çağrısını tam bir kez taşır ve hiçbiri `<h5` içermez; Golden Compact `Create.cshtml` ile `Edit.cshtml` işin tabanıyla aynı blob'dur.
- [ ] AC-4 (zorunlu) — Doğrulayıcı, **her iki dilimin** commit'inde: `python3 .antigravity/scripts/verify_datatable_page.py . --area DevEnablement --module GoldenReferenceCompact --reference compact --format gaps` ve `python3 .antigravity/scripts/verify_datatable_page.py . --area DevEnablement --module GoldenReferenceSlim --reference slim --format gaps`, DL-1 ve DL-2 commit'lerinin her birinde, o dilimin tabanında aynı bayraklarla alınan çıktıyla aynı çıktıyı ve çıkış kodunu verir (DL-2 doğrulayıcının okuduğu `diten-datatable.js`'i ve Golden form dosyalarını değiştirir); iki `Index.cshtml` `Localizer["PageDescription"]` metnini kendi içinde taşır. Ürün testi aynı Compact komutunu `--api-profile proxy` ile koşar (`frontend/Diten.Web.Tests/Controllers/PersonalizationTenantScopeWebTests.cs:99-101`); o test AC-7'deki `dotnet test` içinde yeşil kalır.
- [ ] AC-5 (zorunlu) — Layout: değişen her Golden sayfası `Layout = "_LayoutTenantShell";` satırını açıkça taşır; `_PageHeader.cshtml` hiçbir `Layout` satırı taşımaz.
- [ ] AC-6 (zorunlu) — DL-1 sabotajı: SB-H1, SB-H2, SB-H3, SB-H4, SB-H5 (Test Expectations) her biri tek kod değişikliği olarak üretim dosyasına uygulanır, adı geçen test ya da doğrulayıcı kırmızı olur (SB-H4 için T-H5, SB-H5 için T-H6'nın iki durumu birden), geri alınca yeşil; kayda geçer.
- [ ] AC-7 (zorunlu) — Başka modül testleri: X-6 izni kayıtlıdır; `tasks-form-golden-alignment.test.js` `:70` ve `:89` ile `wcn-detail-last-four.test.js` `:81` (toplam üç iddia satırı) Golden dosyası ile `_PageHeader.cshtml`'in birleşik metnini okur; bu üç satır ve her dosyada parçayı okuyan en çok bir yeni sabit satırı dışında iki dosya tabanla aynıdır; `wcn-detail-last-four.test.js:82` değişmeden yeşildir (Golden Details modeli `SharedLocalizer["Back"].Value` ile kurar); tam vitest koşusu tabana göre yeni kırmızı vermez (ANSI temizlenmiş çıktıda FAIL satırları karşılaştırılır) ve `dotnet test frontend/Diten.Web.Tests` tabana göre yeni kırmızı vermez. DL-2'de ayrıca `frontend/Diten.Web/tests/time-entry-t2b-admin.test.js` adıyla izlenir ve tabana göre yeni kırmızı vermez (iki Zaman liste sayfasının gerçek betiğini yükler, `:35` ve `:192`; `diten-datatable.js`'i yüklemez ve `renderActions` çıktısını iddia etmez, yani çizgiyi ölçmez, yalnız gerilemeyi izler; çizginin kanıtı AC-9'dur).
- [ ] AC-8 (zorunlu) — Kural metni değişmedi: `git diff --name-only <taban> <iş> -- .antigravity` boştur; FU04-T1…FU04-T3 izleme maddeleri Follow-up Items'ta durur.
- [ ] AC-9 (zorunlu) — DL-2a kural: `frontend/Diten.Web/tests/datatable-row-menu-danger-divider.test.js` gerçek `wwwroot/assets/js/diten-datatable.js` dosyasını yükler (kopya değil) ve `window.DitenDataTable.renderActions` çıktısında T-A1…T-A11 durumlarının hepsi geçer (T-A11: `TimeEntry/Categories/index.js:185` dizisi, etkin kategoride çizgi, pasif kategoride çizgi yok): en alttaki kırmızı öğenin üstünde başka menü öğesi varsa tam bir `hr.dropdown-divider` tam o öğenin önünde; kırmızı ortadaysa, menü tek öğeyse ya da menünün hepsi kırmızıysa hiç `hr` yok.
- [ ] AC-10 (zorunlu) — DL-2a sabotajı: SB-A1, SB-A2, SB-A3 `diten-datatable.js` üzerinde uygulanır, her biri adı geçen durumları kırmızı yapar (SB-A1 için T-A11 (a) dahil; SB-A2 için tam olarak T-A5, T-A8, T-A9 (a); öteki T-A durumları, T-A11 dahil, yeşil kalır), geri alınca yeşil; kayda geçer. SB-A4 isteğe bağlıdır; koşulursa T-A10'u kırmızı yapar ve aynı kayda geçer.
- [ ] AC-11 (zorunlu) — Kırmızısı ortada kalabilen üç sayfa: `ESignature/requests.js`, `Inventory/Locations/index.js`, `Platform/Tenants/index.js` işin tabanıyla aynı blob'dur; T-A7, T-A8, T-A9 bu üç sayfanın gerçekte görünebilen dizilerini (Owned Objects 2) taklit eder: T-A7 (`ESignature/requests.js`) ve T-A8 (`Inventory/Locations/index.js`, hiçbir durumda çizgi yok) çizgi vermez; Tenants durumuna göre: T-A9 (a) (askıdaki kiracı, `Suspended`, reactivate görünür) çizgi vermez, T-A9 (b) (kurulum aşamasındaki `Provisioning` ya da kapatılmış `Deactivated` kiracı: suspend ve reactivate görünmez) delete en alta düşer ve tek çizgi alır.
- [ ] AC-12 (zorunlu) — DL-2b Compact form: `_Form.cshtml`'deki dört `h6.card-section-title` `mb-1` taşır ve her birinin hemen ardından `<p class="card-section-desc mb-4">@Localizer["Card…Description"]</p>` gelir (Owned Objects 3 tablosundaki dört anahtar); en ve tr değerleri O-5'te sahibin kabul ettiği metindir (Owned Objects 3 tablosu; O-5 kabul, sahip, 2026-12-28); dört anahtar Compact'ın 7 resx dosyasının hepsinde vardır ve İngilizce dışı her değer İngilizce değerden farklıdır; `golden-card-descriptions.test.js` bunları üretim dosyalarından okur ve SB-B1 ile SB-B2 onu kırmızı yapar, geri alınca yeşil; `golden-reference-form-icons.test.js` yeşil kalır.
- [ ] AC-13 (zorunlu) — DL-2b Slim panel (O-5 kabul, sahip, 2026-12-28; Owned Objects 3 çizimiyle): `_CreateEditOffcanvas.cshtml`'de gövdenin ilk öğesi `<p class="card-section-desc mb-4" id="offcanvasCreateEditDesc">@Localizer["FormPanelDescription"]</p>`, panel `aria-describedby="offcanvasCreateEditDesc"` taşır; anahtar Slim'in 7 resx dosyasında vardır, İngilizce dışı değerler farklıdır; dosyada `<h6` ve `<section class="card` yoktur (sabitlenen karar, `golden-reference-form-icons.test.js:240-249`, iddialar `:247-248`); SB-B1'in Slim eşi (açıklama satırı silinir) ve SB-B2'nin Slim eşi testi kırmızı yapar, geri alınca yeşil.
- [ ] AC-14 (zorunlu) — DL-2b Compact Details (O-6 kabul, sahip, 2026-12-28): `Details.cshtml:37`, `:79`, `:87`, `:129` başlıkları `mb-1` alır ve AC-12'deki dört anahtarla `p.card-section-desc` gelir; yeni anahtar eklenmez; `golden-card-descriptions.test.js` bunu üretim `Details.cshtml`'inden okur ve SB-B3 (SB-B1'in Details eşi) onu kırmızı yapar, geri alınca yeşil; kayda geçer.
- [ ] AC-15 (zorunlu) — DL-2c: `invite-card-decline-tone.test.js` gerçek `shared/diten-invite-card.js`'i yükler; `DitenInviteCard.render` Reddet düğmesine `btn-label-danger`, Kabul düğmesine `btn-label-success` verir ve `btn-label-secondary` hiçbir davet düğmesinde yoktur. Simge ve yorum (O-9 kabul, sahip, 2026-12-28; X-2 izin): `git diff -U0 <taban> <iş> -- frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js` tam iki satır değiştirir, bunlar `:1838` ve `:1839`'dur; `:1839` `acceptInvite: 'bx-check-circle', declineInvite: 'bx-x-circle',` olur; `:1838` yorumu Owned Objects 4'teki (a)–(c) koşullarını karşılar (ton `accept` / `decline` ile aynı, `acceptInvite` `bx-check-circle` taşır, iki simgenin aynı olduğu söylenmez; `:1831` "the icon carries the tone" sözlüğüyle tutarlı); `:1836`'da `accept: 'bx-check'` tabandakiyle aynıdır.
- [ ] AC-16 (zorunlu) — DL-2c sabotajı: SB-C1 ve SB-C2 (O-9 kabul) adı geçen durumu kırmızı yapar, geri alınca yeşil; kayda geçer.
- [ ] AC-17 (zorunlu) — DL-2d: `preview-field-icon-colour.test.js` üretim `backbone-custom.css`'ini okur; `.backbone-preview-field i` kuralının rengi `var(--bs-primary)`; `.backbone-preview-field-overdue i` kuralı dosyada ondan sonra gelir, özgüllüğü ondan düşük değildir ve rengi `var(--bs-danger)`'dır; SB-D1 ve SB-D2 testi kırmızı yapar, geri alınca yeşil.
- [ ] AC-18 (zorunlu) — DL-2d çalışma zamanı: Work Center görev ayrıntısında gecikmiş bir görevin vade alanı simgesi tarayıcıda kırmızı, öteki alan simgeleri mavi görünür; açık ve koyu temada ekran görüntüsüyle kayda geçer (E3).
- [ ] AC-19 (zorunlu) — Kapsam: her dilimin PR'ında `git diff --name-only <taban> <iş>` yalnız Repo Scope'ta o dilime yazılı dosyaları listeler; tek istisna `scripts/run_record.py`'nin yazdığı koşu kanıtıdır (`docs/records/audits/**`, aynı PR'da ya da ayrı bir kayıt commit'iyle gelir; başka kanıt yolu kabul edilmez); ana paket ve `.antigravity/**` aynı blob'dur.
- [ ] AC-20 (zorunlu) — CI: `ui-compliance` işi ve frontend test işleri PR başında yeşildir; kabul kaydı koşu kimliğini ve baş commit'i adlandırır.
- [ ] AC-21 (zorunlu) — Tarayıcı denemesi (E3): DL-1 için beş Golden sayfası 1440 px ve 375 px genişlikte `en`, `tr`, `ar` dillerinde tabanla yan yana ekran görüntüsüyle aynı görünür; DL-2 için Golden Compact ve Slim listelerinde satır menüsü çizgisi, Compact form ve Details açıklamaları, Slim panel açıklaması (O-5 kabul) ve takvim davet kartında kırmızı Reddet açık ve koyu temada görüntülenir; görüntüler kabul kaydına bağlanır.
- [ ] AC-22 (zorunlu) — DL-2e, O-7 sahip kararı A (sahip, 2026-12-28; Owned Objects 6). **A (seçildi, uygulanır):** `preview-field-icon-colour.test.js` üretim `backbone-custom.css`'inde seçicisi `.backbone-preview-field` simgesini hedefleyen (`.backbone-preview-field i`, `.backbone-preview-field > i`, `.backbone-preview-field-overdue i` ve `> i`) hiçbir kuralda `background` ya da `background-color` bildirimi olmadığını okur; SB-E0 testi kırmızı yapar, geri alınca yeşil; `:476` `22px` kalır. **B — seçilmedi (O-7 A, sahip, 2026-12-28); aşağıdaki (1)–(6) uygulanmaz, karar kaydı olarak durur:** (1) `:476` `grid-template-columns: 2rem minmax(0, 1fr)`; (2) `.backbone-preview-field > i` kuralı `width: 2rem`, `height: 2rem` ve `background-color: var(--bs-primary-bg-subtle)` taşır (sabit renk kodu yok); (3) `[data-bs-theme=dark] .backbone-preview-field:not(.backbone-preview-field-overdue) > i` kuralı `color: var(--bs-primary-text-emphasis)` taşır; (4) `.backbone-preview-field-overdue > i` kuralı `color: var(--bs-danger-text-emphasis)` ve `background-color: var(--bs-danger-bg-subtle)` taşır ve dosyada `:7626-7628`'den sonra gelir; `:7626-7628` tabandakiyle aynıdır; (5) zemin ve kutu bildirimleri yalnız `> i` seçicilerindedir, soyundan `i` seçicisinde yoktur; d)'nin test dosyası (1)–(5)'i üretim CSS'inden okur ve SB-E1, SB-E2, SB-E3 her biri testi kırmızı yapar, geri alınca yeşil; (6) tarayıcıda (E3) Golden Compact Details, Golden Slim hızlı bakış, Work Center gecikmiş görev, `Tasks/TaskTypes/Details` ve `SupplyChain/Claims` hızlı bakışta, 1440 ve 375 px, `en` ve `ar`, açık ve koyu temada `getComputedStyle` ile okunan simge ve zemin renklerinden hesaplanan simge / zemin oranı dört durumun (açık-normal, açık-gecikmiş, koyu-normal, koyu-gecikmiş) her birinde en az 3:1'dir (beklenen 3,33 / 9,91 / 5,19 / 5,17), `getBoundingClientRect` ile simge kutusu 32×32 px'tir ve kopyalama düğmesi simgesi zeminsizdir; görüntüler ve okunan değerler kabul kaydına bağlanır.
- [ ] AC-23 (zorunlu) — DL-2f (O-8 kabul, sahip, 2026-12-28; X-7 izin): `backbone-custom.css`'te `.select2-selection--single .select2-selection__rendered` için `display: flex` yalnız `.diten-opt` taşıyan seçime uygulanır (seçicisiz genel kural kalmaz); `select2-single-rendered-scope.test.js` bunu üretim CSS'inden okur ve kapsam kaldırılınca kırmızı olur (SB-F1); tarayıcıda (1) uzun adlı düz bir seçimde metin okun önünde üç noktayla kesilir, (2) değer seçili `allowClear`'lı düz tek seçimli bir kutuda (ör. Golden Slim panel `#slimReferenceType`) temizleme düğmesi tabanla yan yana görüntüde sağda (sağdan sola dilde solda) durur, (3) Görev formundaki kişi seçicisinin iki katmanlı satırı bozulmaz; üçü ekran görüntüsüyle kayda geçer. (2)'nin bugünkü durumu tarayıcıda ölçülmedi; tabandaki görüntü kayda "önce" olarak girer.
- [ ] AC-24 (zorunlu) — Sahibin göz kontrolü (sahibin koşulu, sahip onayladı; "sahip, 2026-12-28, CT · 4Modul aktarımı"), **her iki dilim için ayrı ayrı** (DL-1 de DL-2 de Golden'a dokunur): dilimin PR'ı birleştirilmeden (merge) önce, AC-1…AC-23'ün o dilime düşen maddeleri yeşilken, sahip o PR'ın baş commit'inde Golden Compact (`Index`, `Details`, `Create`, `Edit`) ve Golden Slim (`Index`, oluştur / düzenle paneli, hızlı bakış) sayfalarının son hâlini kendi gözüyle kontrol eder. Sahibin bu son hâli nerede göreceğini (uygulayıcının çalışan uygulaması, ortak bir deneme ortamı ya da AC-21 ekran görüntüleri) ve ortamı kimin hazırlayacağını CT belirler; AC-21 ekran görüntülerinin tek başına yetip yetmediğini de CT belirler ve o dilimin kabul kaydına yazar. Kanıt: sahibin sözü kaynağıyla (kim — "sahip", tarih, kanal, hangi dilim ve baş commit) o dilimin kabul kaydına yazılır. Sahibin sözü yoksa ya da sahip düzeltme isterse PR birleşmez; düzeltme aynı dilimde yapılır ve kontrol yeni baş commit'te yinelenir. Bu adım otomatik denetimlerin (AC-20, AC-21) yerine geçmez.

## Test Expectations

Taban: işin başladığı main commit'i. Derleme: `dotnet build frontend/Diten.Web` ve `dotnet test frontend/Diten.Web.Tests` (yeni
`PageHeaderWebTests` dahil); `frontend/Diten.Web` klasöründe `npx vitest run` (yeni test dosyaları dahil). DL-2'de adıyla izlenen var olan test (rev 02.7): `frontend/Diten.Web/tests/time-entry-t2b-admin.test.js` tabana göre yeni kırmızı vermez (AC-7); iki Zaman liste sayfasının gerçek betiğini yükler (`:35` Approvals, `:192` Categories) ama `diten-datatable.js`'i yüklemez ve `renderActions` çıktısını iddia etmez, yani çizgiyi ölçmez, yalnız gerilemeyi izler; çizginin kanıtı DL-2a testinin T-A durumlarıdır (Categories için T-A11). RESX: her yeni anahtar 7 dilde
(AC-12, AC-13, AC-14). Doğrulayıcı: AC-4. Tarayıcı: AC-18, AC-21, AC-23. Sahibin göz kontrolü: AC-24 (her dilim, birleştirmeden önce). Kiracı yalıtımı ve soft delete: uygulanmaz (veri yok). Sabotaj her zaman
üretim dosyasına uygulanır, testin kendi kopyasına değil; her sabotaj karalama dalında, itilmeden.

**Platform notu (uygulayıcı makinesi).** Paket uygulayıcıyı bir makineye, işletim sistemine ya da klasöre bağlamaz. Bütün yollar depo
köküne göreli yazılıdır; komutlar depo kökünden koşulur (`npx vitest run` `frontend/Diten.Web` klasöründen). Python komutlarındaki
`python3`, Python 3 yorumlayıcısının adıdır; makinede adı farklıysa (ör. `python` ya da `py -3`) aynı argümanlarla o ad kullanılır.
Kabuk boru hattı (`|`, `wc`, `sed`) gerektiren bir kabul adımı yoktur; sayım gerekiyorsa aracın kendi çıktısı ya da bir Python satırı
kullanılır. Paket özeti (sha256) commit'teki blob baytlarından alınır, çalışma kopyasındaki dosyadan değil (Windows'ta
`core.autocrlf=true` çalışma kopyasını CRLF yapabilir); `scripts/pack_approval.py:207` de `git cat-file blob` ile LF baytlarını özetler.
Örnek: `python3 -c "import hashlib,subprocess;print(hashlib.sha256(subprocess.check_output(['git','cat-file','blob','<commit>:<yol>'])).hexdigest())"`.
`git hash-object` ve `git rev-parse <commit>:<yol>` sha256 vermez, git blob kimliğini (SHA-1) verir; yalnız "aynı blob" denetiminde
(AC-3, AC-11, AC-19) iki commit'teki kimlikler karşılaştırılarak kullanılır. Ölçüm kaydı komutları POSIX kabuğu ya da PowerShell içindir
(Git Bash önerilir); cmd'de tırnaklar farklıdır.

**DL-1 — `PageHeaderWebTests` durumları** (Razor motoruyla gerçek çizim, `TabCardWebTests` ve `ListShellRenderEqualityTests` düzeni):

| Kimlik | Girdi | Beklenen |
|---|---|---|
| T-H1 | Yalnız `Title` | Biçim A, `p` yok |
| T-H2 | `Title` + `Description` | Biçim A, `p.mb-0.text-muted` |
| T-H3 | İki konum öğesi + iki düğme (bağlantı, submit) | Biçim B; ilk öğe `a`, son öğe `li.active.text-primary`; `button[type=submit][form=…]`; normalleştirilmiş çıktıda düğme metni `> {Text} <` (ayrı satır, Owned Objects 1 "Boşluk") |
| T-H4 | Yalnız düğme, konum yok | Biçim B, `nav` yok |
| T-H5 | `Title` boş | `InvalidOperationException` |
| T-H6 | Düğmede `Href` ve `SubmitFormId` ikisi dolu; ayrıca ikisi boş | İkisinde de `InvalidOperationException` |
| T-H7 | Metinleri nöbetçi dizeler olan model, kültür `tr` | Çıktıdaki metin düğümleri yalnız nöbetçiler; tek sabit öznitelik metni `aria-label="breadcrumb"` (CT kararı O-3: harfi harfine, yerelleştirmesiz) |
| T-H8 | AC-2'nin beş Golden üretim görünümü, görünüm motoruyla (`IRazorViewEngine`, `TraceViewRenderer` düzeni) çizilir; yalnız başlık bölgesi (AC-2 çıkarma kuralı; düzen çıktıda olsa da olmasa da ve `?v=` ekleri dışarıda); Details "önce" yakalamasındaki sabit `Guid` kimlikli modelle | Bölgenin açılış dizisi tam bir kez; bölge "önce" sabitine eşit (`en`); `tr`'de çözülmüş eşit. Görünüm çizilemezse test yazılmaz, uygulayıcı durur ve CT'ye sorar (AC-2; yedek yol yok) |

**DL-2a — `datatable-row-menu-danger-divider.test.js` durumları** (gerçek `diten-datatable.js`, `list-factory-runs-in-a-browser.test.js`
yükleme yöntemi):

| Kimlik | Görünür işlemler (ilki birincil) | Beklenen |
|---|---|---|
| T-A1 | view, edit, delete(kırmızı) — Golden biçimi | `hr` tam 1, delete'in hemen önünde |
| T-A2 | view, edit, archive, delete(kırmızı) | `hr` 1, delete'in önünde |
| T-A3 | view, delete(kırmızı) | `hr` yok (menü tek öğe) |
| T-A4 | view, archive(kırmızı), delete(kırmızı) | `hr` yok (menünün hepsi kırmızı) |
| T-A5 | view, edit, archive(kırmızı), delete(kırmızı) | `hr` 1, archive'ın önünde (ardışık kırmızılar tek grup) |
| T-A6 | view, edit, delete(kırmızı), extra(`visible: false`) | `hr` 1, delete'in önünde |
| T-A7 | `ESignature/requests.js:85-89` biçimi: sign, reject(kırmızı), openRecord | `hr` yok |
| T-A8 | `Inventory/Locations/index.js:128-137` biçimi, gerçekte görünebilen dizi (yönetim izni, durum `Active`, tür `Bin` değil, stok izni var): edit birincil; menü addChild, deactivate, archive(kırmızı), locationHistory, viewStock | `hr` yok |
| T-A9 | `Platform/Tenants/index.js:664-702` biçimi (suspend ile delete birlikte görünmez, `:658-662`): (a) askıdaki kiracı, reactivate görünür (`Suspended`): quickView birincil, menü edit, delete(kırmızı), reactivate; (b) kurulum aşamasındaki (`Provisioning`) ya da kapatılmış (`Deactivated`) kiracı, suspend ve reactivate görünmez: menü edit, delete(kırmızı) | (a) `hr` yok; (b) `hr` 1, delete'in önünde |
| T-A10 | view, edit, cancel — cancel menü öğesinde yalnız `buttonClass: 'text-danger'` taşır (`Tenants/details.js:1016` biçimi), en altta ve üstünde menü öğesi var | `hr` yok |
| T-A11 | `TimeEntry/Categories/index.js:185` biçimi (zorunlu, rev 02.7): quickView birincil; menü edit, toggleActive (`className` `:190`: etkinse `text-danger`, değilse `text-success`): (a) etkin kategori: edit, deactivate(kırmızı); (b) pasif kategori: edit, activate (`text-success`) | (a) `hr` 1, deactivate'in önünde; (b) `hr` yok |

**DL-2b…f durumları:** `golden-card-descriptions.test.js` dört kart için başlık `mb-1` + hemen ardından `p.card-section-desc` + anahtarın
7 resx'te varlığı ve İngilizce dışı farkı; Slim panel için aynı (O-5 kabul); Compact Details için başlık `mb-1` + açıklama (O-6 kabul). `invite-card-decline-tone.test.js` gerçek
`DitenInviteCard.render` ile iki ton; `app.js` sözlüğünde (O-9 kabul) `acceptInvite: 'bx-check-circle'` ve `accept: 'bx-check'` (yorum satırı `:1838` testle değil AC-15'teki fark denetimiyle ve incelemeyle ölçülür).
`preview-field-icon-colour.test.js` CSS kural sırası, özgüllük ve iki renk; O-7 A ile zeminsizlik (SB-E0). B'nin durumları (sütun, `> i` kutusu ve
zemini, koyu tema satırı ve gecikmiş `> i` kuralı; AC-22) seçilmedi (O-7 A, sahip, 2026-12-28) ve uygulanmaz. `select2-single-rendered-scope.test.js`
(O-8 kabul) `display: flex` bildiriminin yalnız `.diten-opt` kapsamlı seçicide durduğunu üretim CSS'inden okur.

**Sabotaj tablosu:**

| Kimlik | Üretim dosyasında değişiklik | Kırmızı olması gereken |
|---|---|---|
| SB-H1 | `_PageHeader.cshtml`'de `h5 class="mb-0"` -> `h5 class="mb-1"` | T-H1…T-H4, T-H8 |
| SB-H2 | `_PageHeader.cshtml`'de açıklama paragrafı silinir | T-H2, T-H8 (iki Index) |
| SB-H3 | Golden Compact `Index.cshtml`'de model kurulumu `Localizer["PageDescription"]` olmadan (sabit metinle) yazılır | AC-4 doğrulayıcı (`Missing PageDescription …`) ve T-H8 |
| SB-H4 | Tek değişiklik: boş ya da yalnız boşluk `Title` için istisna atan tek ifade silinir. Koşul (Validation Rules): denetim parçada ya da modelde tek yerdedir; uygulama bunu sağlamıyorsa sabotaj geçersizdir ve kod düzeltilir | T-H5 |
| SB-H5 | Tek değişiklik: `PageHeaderAction`'da `Href` / `SubmitFormId` tekliği için istisna atan tek ifade (iki dolu ve iki boş durumunu birlikte yakalayan) silinir. Koşul (Validation Rules): denetim parçada ya da modelde tek yerdedir; uygulama bunu sağlamıyorsa sabotaj geçersizdir ve kod düzeltilir | T-H6 (iki dolu ve iki boş durumunun ikisi) |
| SB-A1 | `renderActions`'ta çizgi ekleme satırı kaldırılır | T-A1, T-A2, T-A5, T-A6, T-A9 (b), T-A11 (a) |
| SB-A2 | Tek değişiklik: en sondaki ardışık tehlikeli grubu bulan adım kaldırılır ve kural her tehlikeli menü öğesine ayrı ayrı uygulanır — üstünde en az bir tehlikesiz menü öğesi olan her tehlikeli öğenin önüne bir çizgi | T-A5 (iki çizgi), T-A8 (archive önünde çizgi), T-A9 (a) (delete önünde çizgi); öteki T-A durumları yeşil kalır: T-A7'de reject menünün başındadır, üstünde tehlikesiz öğe yok; T-A4'te delete'in üstündeki tek öğe tehlikelidir; T-A11 (a)'da deactivate'in üstündeki edit tehlikesizdir, çizgi doğru yerde kalır, (b)'de tehlikeli öğe yok |
| SB-A3 | "üstünde en az bir menü öğesi" denetimi kaldırılır | T-A3, T-A4 |
| SB-A4 (isteğe bağlı) | Tehlike tanımı `buttonClass` içindeki `text-danger`'ı da sayar | T-A10 |
| SB-B1 | Golden Compact `_Form.cshtml`'de bir kartın `p.card-section-desc` satırı silinir ya da o kartın başlığı `mb-4`'e döner (iki ayrı koşu) | `golden-card-descriptions.test.js` o kartın durumu |
| SB-B2 | Compact resx'lerinden birinde (ör. `GoldenReferenceCompactIndex.fr.resx`) bir `Card…Description` değeri İngilizce değerle aynı yapılır | `golden-card-descriptions.test.js` dil farkı durumu |
| SB-B3 | SB-B1'in Details eşi: Golden Compact `Details.cshtml`'de bir kartın `p.card-section-desc` satırı silinir ya da o kartın başlığı `mb-1`'den tabandaki `mb-4` / `mb-3`'e döner (iki ayrı koşu) | `golden-card-descriptions.test.js` Compact Details o kartın durumu (AC-14) |
| SB-C1 | `diten-invite-card.js:86` yeniden `'secondary'` | `invite-card-decline-tone.test.js` Reddet durumu |
| SB-C2 | (O-9 kabul) `app.js:1839` yeniden `'bx-check'` | aynı dosyanın simge durumu |
| SB-D1 | `.backbone-preview-field-overdue i` kuralı `:481`'in üstüne taşınır | `preview-field-icon-colour.test.js` sıra durumu |
| SB-D2 | `:482` yeniden `#97a3b6` | aynı dosyanın renk durumu |
| SB-E0 | (O-7 A seçildi; uygulanır) `:481-486`'ya `background-color: var(--bs-primary-bg-subtle);` eklenir | `preview-field-icon-colour.test.js` zeminsizlik durumu |
| SB-E1 | (B; seçilmedi (O-7 A, sahip, 2026-12-28); uygulanmaz) `.backbone-preview-field > i` kuralındaki `background-color` bildirimi silinir | aynı dosyanın zemin durumu |
| SB-E2 | (B; seçilmedi (O-7 A, sahip, 2026-12-28); uygulanmaz) koyu tema satırından `:not(.backbone-preview-field-overdue)` silinir (koyu temada gecikmiş simge maviye döner) | aynı dosyanın gecikmiş-koyu durumu |
| SB-E3 | (B; seçilmedi (O-7 A, sahip, 2026-12-28); uygulanmaz) `.backbone-preview-field > i` seçicisi `.backbone-preview-field i` yapılır (zemin iç simgelere geçer) | aynı dosyanın doğrudan çocuk durumu |
| SB-F1 | (O-8 kabul) `:has(> .diten-opt)` kapsamı kaldırılır | `select2-single-rendered-scope.test.js` |

Koşu kayıtları `scripts/run_record.py` ile tutulur.

## Page Help (UXH-001)

Uygulanmaz: yeni sayfa yok; Golden sayfalarının yardım metinleri değişmez. Tur yok.

## Ready-for-dev Checklist

- [x] Golden Compact ve Golden Slim gerçek kodu okundu (Owned Objects ve Golden etki tablosu satır atıflarıyla) (Golden etki tablosu; rev 02.9 örnek denetimi `fd4b684f0`'da: iki `Index.cshtml:33-36` başlık bloğu, Compact `_Form.cshtml:46`, `:89`, `:103`, `:139` kart başlıkları, `index.js:151-155` / `:218-222` satır menüsü tutuyor; rev 02.7 incelemesi a655ab49 UYGUN)
- [x] Künye zorunlu alanları dolu; `shell`, `golden_reference`, `entity_base` gerekçeli
- [x] Layout & Shell Contract'ta `_LayoutTenantShell` açıkça yazılı ve AC-5'te test edilir (Layout & Shell Contract; AC-5 (zorunlu); beş Golden sayfasında `Layout = "_LayoutTenantShell";` `fd4b684f0`'da yerinde)
- [x] Backend File Convention: servis yok, yazılı (Backend File Convention: "Yok: servis kodu değişmez.")
- [x] Frontend File Contract: Golden dosya setleri değişmez, yeni parça yazılı, BL-440 dokunma protokolü yazılı (Frontend File Contract dört maddesi; AC-4)
- [x] Validation Rules ve Failure Path (eksik, yinelenen, yetkisiz, eşzamanlılık) yazılı (Validation Rules; Failure Path "Eksik", "Yinelenen", "Yetkisiz", "Eşzamanlılık" maddeleri)
- [x] Authorization, Gateway, lookup, Audited Events, Page Help "uygulanmaz" gerekçesiyle yazılı (Authorization Convention, Gateway / API Routing Decision, Frontend File Contract "Lookup: yok", Audited Events, Page Help (UXH-001))
- [x] Acceptance Criteria `AC-n (zorunlu|isteğe bağlı)` biçiminde; `scripts/acceptance_record.py` `parse_pack` okuyor (rev 02.7'de yalnız status: draft sorunu kalmıştı; rev 02.8'de kapandı) (rev 02.9 ölçümü: `parse_pack` 24 AC, 24'ü zorunlu, sorun listesi boş)
- [x] Test Expectations: derleme, vitest, .NET render testi, doğrulayıcı, RESX, tarayıcı, sabotaj (Test Expectations: `dotnet build` / `dotnet test`, `npx vitest run`, `PageHeaderWebTests`, AC-4, RESX AC-12…AC-14, tarayıcı AC-18 / AC-21 / AC-23, Sabotaj tablosu)
- [x] DCP-002 ön kontrolü OK (künye); O-1 kapandı (sahip, "Okey, eklensin."): kayıt satırı ayrı commit'te eklendi (planned); onaydan önce satırın registry'de durduğu görülür (rev 02.9 ölçümü `fd4b684f0`'da: `verify_module_id.py --check-id MOD-0286-FU04 … --parent MOD-0286` -> OK, çıkış 0; `MOD-0286-FU04` satırı `module-id-registry.md:193`, `planned`)
- [x] XMC-001 satırları X-1…X-7 kayda geçti: izin, 2026-12-28, sahip ("sahip, 2026-12-28, CT · 4Modul aktarımı"); X-2 ve X-7 etkin; X-5 yalnız `backbone-custom.css:482` (Açık sahip kararları altındaki XMC-001 tablosu: yedi satırın "Karar" hücresi "İzin verildi (sahip, 2026-12-28 …)")
- [x] Açık sahip kararı yok: O-1, O-2, O-4…O-9 sahip kararıyla kapandı ("Sahip kararları (2026-12-28)", sahibin sözü ve kaynağıyla); O-3, O-10 ve O-11 CT kararıyla kapalı ("Kapanan kararlar") ("Açık sahip kararları" tablosu: "Açık karar yok (2026-12-28)"; "Sahip kararları (2026-12-28)" tablosunda O-1, O-2, O-4…O-9 "Kapandı"; CT tablosunda O-3, O-10, O-11)
- [ ] O-7 A (sahip, 2026-12-28); Toplantı zemininin kaynağı kayıtlı: Toplantı kulesinin taslak çizimi, üründe yok (kule beyanı; CT · 4Modul yanıtı, CT · Destek aracılığıyla, 2026-12-27; Owned Objects 6); Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; DL-2 tabanında `.backbone-preview-field` simgesinde zemin olmadığı yeniden ölçüldü — açık kalır: son koşul DL-2 tabanında ölçülür, o taban henüz yok. Öteki kısımlar yazılı (O-7, Owned Objects 6); rev 02.9 ölçümü `fd4b684f0`'da: `backbone-custom.css:481-486` zeminsiz, `Views/Meetings` bu sınıfı kullanmıyor
- [ ] Bu baytların bağımsız incelemesi UYGUN, açık ENGEL yok; onay satırı aynı baytlara bağlı (yazar hesabı ortak hesap ise onay satırını ikinci onaylayan yazar) — ready-for-dev sonrası kapanır: onay kapısı S-49 onay satırını ready-for-dev künyeli sürüme yazdırır
- [ ] Sıra (Dependencies, CT kararı O-10; Zaman durum rozeti rev 02.7 eki) DL-2 dağıtımından önce uygulandı: FU36 DL-1 birleşti ya da 2026-12-30'a kadar FU36 onay satırı gelmedi; aynı anda tek yazar kuralı korunur (FU36 onay satırı geldi ve FU36 DL-1 birleşmediyse DL-2 bekler). **CT'nin adımı:** FU36 DL-1, MOD-0286-FU02 DL-1, Toplantı açılış süzgeci ve Zaman durum rozetinin durumunu CT ölçer (kaynaklar yerel dallarda; Implementation Notes "Ölçüm yöntemi", F-6). **Uygulayıcının adımı:** `diten-datatable.js`, `backbone-custom.css` ve `_Form.cshtml` satır numaraları işin tabanında yeniden ölçüldü — dağıtım anının koşulu
- [x] Teslim adımı yazılı: sahibin göz kontrolü (AC-24) her iki dilimin kabul kaydında, birleştirmeden önce (AC-24 (zorunlu); "Teslim kontrol listesi" üçüncü maddesi)

**Teslim kontrol listesi (Definition of Done), her dilim için ayrı ayrı (DL-1 ve DL-2):**

- [ ] O dilime düşen zorunlu AC'ler kanıtıyla kabul kaydında (eşleme Acceptance Criteria başında: DL-1 AC-1…AC-8, AC-19…AC-21, AC-24; DL-2 AC-4, AC-5, AC-7, AC-8, AC-9…AC-24); sabotajlar kayıtlı
- [ ] PR yalnız Repo Scope'ta o dilime yazılı dosyaları değiştirir (AC-19); CI yeşil (AC-20)
- [ ] Sahibin göz kontrolü (AC-24): PR birleştirilmeden önce sahip, baş commit'te Golden Compact ve Golden Slim'in son hâlini kendi gözüyle kontrol etti; sahibin sözü kaynağıyla (kim, tarih, kanal, dilim, baş commit) kabul kaydında
- [ ] Ancak bundan sonra PR birleştirilir

## Implementation Notes

**Ölçüm yöntemi.** `1a4a09d44` (origin/main) temiz ağaç; `git grep`, `sed -n`, `grep -n` ve salt okunur Python (depoya yazılmadı).
Satır menüsü sayımı rev 02.3'te yeniden yapıldı: çağrılar `DitenDataTable\s*(?:\?\.|\.)\s*renderActions\s*(?:\?\.)?\s*\(` ile bulunur,
argüman bir JS sözcük çözümleyicisiyle okunur (yorum, dize, şablon, düzenli ifade ayrılır), öğe görünürlüğü ve kırmızılığı birleşimleriyle
sayılır, çözümleyicinin kapatamadığı çağrılar elle okunur (Owned Objects 2). Derleme, test, tarayıcı ve servis koşusu yapılmadı.

**Yalnız yerel dallardaki kaynaklar (F-6).** `21c74fab5`, `e5fbd4c3d`, `0edfc9cf2`, `3bef3ccc7` ve `49b26c8fe` yalnız yerel dallardadır
(ölçüm: bu klonda `git branch -r --contains` boş, `origin/main`'in atası değil). Uygulayıcı bu kaynaklara gerek duymaz, içerik pakette
özetli; FU02 ve FU36 durumunu CT ölçer.

**CT ölçümünden sapan ya da düzeltilen noktalar.**

1. `renderActions` etkisi: CT "71 çağrının 22'si". Ölçülen (rev 02.3, Owned Objects 2): 187 çağrı / 182 dosya (kesin); kırmızı işlemi
   olan 103 çağrı / 102 dosya (32 kesin + 71 kestirim); en az bir durumda çizgi alabilen 24 kesin + 55 kestirim, yaklaşık 79. CT'nin iki
   sayısı şu yöntemle yeniden üretilir; CT'nin bu yöntemi kullandığı kanıtlanamaz. 71 = `git grep -cE 'renderActions\(\[' --
   frontend/Diten.Web/wwwroot` satırlarının toplamı (69 dosya): yalnız aynı satırda `[` açan ve `?.` kullanmayan çağrıları bulur; 187'den
   aynı satırda `[` açmayan 7 kodda yazılı çağrıyı ve 109 çalışırken kurulan çağrıyı kaçırır (üç Warehouse çağrısı, yani iki yaymalı çağrı
   ve rev 02.7'de taşınan `Warehouse/PickTasks/index.js:166`, `[` açtığı için 71'in içindedir; 68 kodda yazılı + 3 çalışırken kurulan). 22 = bu 71 içinde son öğesi kırmızı olan ve en az 2 öğeli diziler; yöntem kırmızının üstünde menü öğesi olup olmadığına
   bakmaz: 22'nin 6'sında menü tek öğedir (ilk öğe birincil düğmedir, kırmızı menüdeki tek öğe), paket kuralıyla 22'nin 16'sı çizgi alır.
2. Golden Compact `Details.cshtml:13-19` başlık bloğunun tamamı değil: blok `:11-31` (`h5` `:13`, konum satırı `:14-21`, düğmeler `:23-30`).
   `Index.cshtml:34` ve Slim `Index.cshtml:34` (`h5`) tuttu; bloklar `:33-36`.
3. `.antigravity/workflows/add-page.md:38` başlık (`h5.mb-0`) satırıdır; başlık standardı `:36-41` ve sarmalayıcıyı `d-flex ... mb-3 row-gap-4`
   diye yazar (`:37`); Golden'ın sarmalayıcısında `row-gap-4` yok (var olan fark; FU04-T1).
4. `frontend-form-template.md:118-123`: yorum `:118-122`, başlık satırı `:123`; `:16` tuttu.
5. BL-688 Reddet için `btn-label-danger` (yumuşak kırmızı) diyor; görevdeki "secondary -> danger" tonu `buttonHtml`'de bu sınıfı üretir (tutarlı).
6. BL kayıtları ve ortak parça listesi main'de değil (`chore/ct/mg-ct-03`, `21c74fab5`; liste `e5fbd4c3d`'de de var). Listenin uç sürümü
   satır menüsü için "herkese mi seçenekle mi sorulacak" diyor (`21c74fab5:…:21`) -> O-2; sahip: herkese kendiliğinden ("Evet, gelsin", 2026-12-28).
7. Yeni bulgu: iki başka modül testi Golden'ın elle yazılmış başlık işaretlemesini harfi harfine arıyor; üç iddia satırı DL-1'den sonra
   kırmızı olur: `tasks-form-golden-alignment.test.js:70` (konum satırı), `:89` (submit düğmesi), `wcn-detail-last-four.test.js:81`
   (konum satırı) -> X-6. `wcn-detail-last-four.test.js:82` koşulla yeşil kalır (Repo Scope DL-1). (rev 01 `:89`'u saymıyordu.)
8. MOD-0018-FU36'nın `diten-datatable.js` yazarı olduğu bu ağaçta doğrulanamadı (Dependencies).
9. Golden kural farkları (var olan, bu paket değiştirmez): `frontend-details-template.md:31-46` `h4.mb-1` + Home konum satırı, Golden Details
   `h5.mb-0`; `frontend-js-standard.md:56` "primary delete + dropdown quickView/edit", Golden'da birincil quickView ve menüde edit + delete.
10. Ek 1 (simge zemini): CT `:481`'i işaret etti; main'de `:481-486` zemin taşımıyor; rev 02.4'te bütün dallarda, geçmişte ve
    çalışma kopyalarında yeniden arandı, yok. Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız
    Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok (kaynak: CT · 4Modul yanıtı, CT · Destek aracılığıyla, 2026-12-27).
    Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için (sahip, 2026-12-28) Toplantı kulesi taslak çizimini A'ya
    uydurur. FU04 Toplantı dosyalarına dokunmaz (Owned Objects 6). Ek 2 (açılır
    kutu): CT "`:7600` çevresi" dedi; kural tam `:7600` (`display: flex`), bloğu MOD-0024 seçicisinindir (`:7514-7515`).
11. **Kimlik numarası: neden FU03 değil.** `git log --all --oneline -G'MOD-0286-FU03'` ve `git log --all -S'0286-FU03'` paket
    commit'leri dışında 0 commit döndürür (ölçüm commit'i `02d51aaf5`; 2026-12-27'de `ed9315aae`'de yeniden koşuldu, tek eşleşme bu
    paketin rev 02 commit'i `0d3f97fe8`). Registry'de MOD-0286 altında yalnız MOD-0286 ve MOD-0286-FU01 satırları var
    (`module-id-registry.md:189-190`; FU02 de kayıtlı değil). FU04 kimliği ilk kez iş defteri 528 kaydında önerildi
    (`four-modules-2027-01-10-work-ledger.md`, `0edfc9cf2`: "Ayrı küçük paket önerisi: MOD-0286-FU04 (numara boş, Destek'in ölçümü)").
    **O-11 kapandı (CT kararı, CT · Destek, 2026-12-27):** FU03 numarası ayrı bir aday dilim (onay penceresi odağı) için ayrıldı, sahip
    kararı bekliyor; bu paket bilerek FU04.
12. **`allowClear` ve Select2 sürümü (rev 02 ölçümü):** üretici Select2 4.0.13, temizleme düğmesi `.select2-selection__rendered` içinde
    başa eklenir; 119 betik dosyası `allowClear` geçirir (Owned Objects 7). Düğmenin `:7600` altındaki konumu tarayıcıda ölçülmedi.
13. **`diten-datatable.js`'e yazan kardeş taslak:** MOD-0286-FU02 (rev 05.3, `status: draft`, yerel dal) DL-1'de `createViewState`'e
    yazar; rev 01 yazar sırasında yoktu. Sırası CT kararı O-10 ile kesinleşti (Dependencies): FU04 DL-2'den sonra, Toplantı açılış
    süzgeci ve Zaman durum rozetiyle (rev 02.7; Zaman FU04 DL-2'den sonra kesin, `renderStatusBadge` `:68-72`) hangisi önce hazırsa.
    FU04 DL-2'nin kendi kapısı: FU36 DL-1 birleşti ya da 2026-12-30'a kadar FU36 onay satırı gelmedi;
    aynı anda tek yazar. Ayrıca X-4'teki sahiplik dayanağı (FU02 K-2) o taslağın CT kararıdır.

**Plan hizalaması.** Plan satırı bu pakete verilmedi (plan dosyası depoda değil): `plan kimliği yok`, `plan satırı yok`. DL-1 "çekirdek
dilim" tanımına (kayıt, veri, yetki) uymaz, çünkü paket veri taşımaz; DL-1 öteki işlerin dayandığı ortak parçadır (Toplantı ayrıntısı).

**Kural eki önerisi (yalnız öneri; `.antigravity` dosyasına dokunulmaz, FU04-T2).** `frontend-js-standard.md`'de `:57`'den sonra:
"Satır menüsünde tehlikeli işlem (`className` içinde `text-danger`) en alta yazılır. `renderActions`, en alttaki tehlikeli işlemin (ya da en
alttaki ardışık tehlikeli işlemlerin) üstünde başka menü işlemi varsa, önüne tek bir `<hr class="dropdown-divider">` koyar; ortadaki
tehlikeli işleme çizgi konmaz. Sayfa çizgiyi kendisi yazmaz."

**Regresyon riski.**

| Değişiklik | Risk | Neden / önlem |
|---|---|---|
| DL-1 parça | 🟢 | Görünüm eşitliği testi (AC-2) ve sabotajı; iki dış test X-6 ile güncellenir; doğrulayıcı (AC-4) |
| DL-2a çizgi | 🟡 | En az bir durumda çizgi alabilen 24 çağrı kesin (kod bu durumu mümkün kılıyor; gerçek veride ölçülmedi), kestirimle yaklaşık 79 çağrı / 187 görsel olarak değişir (Owned Objects 2); menü yüksekliği bir çizgi kadar artar; davranış (tık, `data-row-action`) değişmez; T-A7…T-A10 yanlış yere çizgiyi kilitler |
| DL-2b açıklamalar | 🟢 | Yalnız yeni metin; 7 dil ve 375 px denenir (AC-21); Slim sabitlenen "başlık yok" kararı bozulmaz |
| DL-2c davet | 🟢 | Reddet rengi; simge (O-9 kabul: iki satır, `app.js:1838` yorum ve `:1839` simge); açık/koyu tema denenir; renge ve simgeye test eklenir |
| DL-2d simgeler | 🟡 | 55 görünüm, 8 betik; koyu temada karşıtlık; gecikmiş alanın kırmızısı kural sırasına dayanır (AC-17, AC-18) |
| DL-2e zemin (B; seçilmedi (O-7 A, sahip, 2026-12-28)) | 🟡 (uygulanmaz) | Sütun 22 -> 32 px: 55 görünüm / 547 alan ve 8 betik / 15 kurucuda etiket ve değer 10 px kayar; `Tasks/TaskTypes/Details` etiket sütunu genişler; koyu temada ve gecikmiş alanda simge rengi değişkenle değişir (oranlar Owned Objects 6); önlem `> i`, `:not(...)`, AC-22 ölçümü ve SB-E1…SB-E3. Seçilen A 🟢: yalnız zeminsizlik testi (SB-E0) |
| DL-2f açılır kutu | 🟡 | Bütün tek seçimli Select2 kutuları, `allowClear`'lı olanlarda temizleme düğmesinin yeri de (119 betik dosyası, tarayıcıda ölçülmedi); kişi seçicisinin iki katmanlı satırı bozulmamalı (AC-23); `:has` destekleyen tarayıcı gerekir |

## Follow-up Items

| FU | Madde | Sahip | Ertelenirse regresyon |
|---|---|---|---|
| FU04-T1 | İzleme: kural metni elle başlık anlatıyor, Golden parçaya geçti — `.antigravity/rules/frontend-form-template.md:16`, `.antigravity/workflows/add-page.md:36-41` (`:37` `row-gap-4` Golden'da yok), `frontend-datatable-template.md:283-286`, `:403-407`, `frontend-details-template.md:31-46` (`h4.mb-1` + Home konum satırı) | Kural sahibi (sahip; `.antigravity/**`) | 🟢 davranış etkilenmez; kuralı okuyan yeni sayfa elle yazar, parça kullanılmaz |
| FU04-T2 | `frontend-js-standard.md` satır menüsü kural eki (Implementation Notes) ve `:56`'daki Golden'la çelişen sıra cümlesi | Kural sahibi | 🟢 kural ortak kodda zaten çalışır; yazılı kural eksik kalır |
| FU04-T3 | Ortak parça listesi `four-modules-shared-parts.md` her parçanın `frontend-standards.md` §4.3'e yazılacağını söylüyor; §4.3'te liste yok (`:61-62`) | Kural sahibi | 🟢 parça bulunabilir ama kural dizininde adı geçmez |
| FU04-T4 | Öteki sayfaların başlıkları parçaya (BL-686 ikinci kısım; 10 Ocak 2027 sonrası, ölçülmedi) | CT · Destek | 🟡 sayfalar elle yazmaya devam eder; boy ve boşluk farkları kalır |
| FU04-T5 | Konum satırının erişilebilirliği: `aria-label` yerelleştirme (CT kararı O-3 ile DL-1'de `"breadcrumb"` aynen kaldı; yerelleştirme bu maddededir), son öğede `aria-current="page"`, dar ekranda `flex-wrap` | MOD-0286 | 🟡 ekran okuyucu İngilizce "breadcrumb" okur; telefonda düğmeler sıkışabilir (bugün de) |
| FU04-T6 | Work Center'daki öteki Reddet düğmeleri (Owned Objects 4 tablosu) sahibin Work Center gözden geçirmesinde karşılaştırılır | MOD-0024 | 🟢 davet kartı ve takvim kartı farklı renkte kalır |
| FU04-T7 | Golden paketleri (DEV-0000, DEV-0001) başlığın parçadan geldiğini anmıyor | developer-enablement | 🟢 kod doğru; paket metni geride kalır |
| FU04-T8 | O-7 kapandı: A (sahip, 2026-12-28); Golden'da zemin yok, d) ile biter. Kalan izleme: Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok. Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya uydurur. FU04 Toplantı dosyalarına dokunmaz (kaynak: CT · 4Modul yanıtı, CT · Destek aracılığıyla, 2026-12-27; rev 02.4 ölçümü: main, 1214 dal ucu, 69 çalışma kopyasında yok). Koşullu MOD-0357 X satırı notu üründe zemin olmadığı için bugün geçersiz (Owned Objects 6) | MOD-0286 + Toplantı kulesi (MOD-0357) | 🟢 Golden zeminsiz kalır; SB-E0 testi ortak kuralda zemini kilitler; Toplantı taslak çizimi A'ya uymazsa Toplantı PR'ında o test kırmızı olur |
| FU04-T9 | Kapandı: O-8 kabul (sahip, 2026-12-28); `:7600` daraltması DL-2'de yapılır (AC-23). Madde yalnız DL-2 f'siz birleşirse yeniden açılır | MOD-0286 + MOD-0024 | 🟡 (yeniden açılırsa) uzun adlı her tek seçimli kutuda ad okun altına girer; `allowClear`'lı kutularda temizleme düğmesi yanlış yerde kalabilir (çıkarım, tarayıcıda ölçülmedi) |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Ortak sayfa başlığı parçası; Golden Compact ve Golden Slim başlıkları parçaya geçer; sahibin göz kontrolü (AC-24) | Owned Objects, Golden etki tablosu, Repo Scope, Layout & Shell Contract, Frontend File Contract, Localization, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-2 | Golden düzeltmeleri tek PR: satır menüsü çizgisi, kart açıklamaları, davet kartı, mavi simgeler, simge zemini yok (O-7 A) ve açılır kutu (O-8) (DL-1'den bağımsız); sahibin göz kontrolü (AC-24) | Owned Objects, Golden etki tablosu, Repo Scope, Dependencies, Localization, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |

## Açık sahip kararları

Sahip: K3. Yazar hesabı ortak hesap olursa onay satırını ikinci onaylayan yazar. **Açık sahip kararı yok.** O-1, O-2 ve O-4…O-9 sahip
kararıyla kapandı (kaynak: "sahip, 2026-12-28, CT · 4Modul aktarımı"; CT · Destek iletisi; 4Modul defteri madde 591, sesli yazım); sözler ve paketteki etkileri
"Kapanan kararlar" altındaki "Sahip kararları (2026-12-28)" tablosundadır. O-3, O-10 ve O-11 CT kararıyla kapandı. Yeni bir karar
gerekirse bu tabloya "Sahip kararı" hücresi boş ("bekleniyor") olarak eklenir ve kapanma zamanı bu tablonun "Kapanma zamanı"
sütununa yazılır.

| # | Karar | Kim | Öneri (sahip kararı değil) | Sahip kararı | Durum | Kapanma zamanı |
|---|---|---|---|---|---|---|
| — | Açık karar yok (2026-12-28) | — | — | — | — | — |

**XMC-001 (`.antigravity/rules/cross-module-change-consent.md:44-45`: paylaşılan bileşen "her zaman sorulur").** Her satır kayda geçmeden
ilgili dilim başlamaz. Paket künyelerindeki `owner:` değeri kişi tanıtıcısı taşıyorsa değer yazılmadı. "Karar" sütunu alan sahibinin
sözüyle dolar. X-1…X-7 izinleri sahip kararlarıyla aynı soruda verildi ("sahip, 2026-12-28, CT · 4Modul aktarımı").

| # | Alan / dosya | Sahip | Ne değişir | Karar |
|---|---|---|---|---|
| X-1 | Golden dosyaları (`Views/DevEnablement/GoldenReference{Compact,Slim}/**`, iki resx klasörü) | developer-enablement (`domain-config.md:17-21`; DEV-0001 künyesi `owner: developer-enablement`, DEV-0000 `owner: ai-orchestrator`) | DL-1 başlıklar; DL-2b açıklamalar | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı") |
| X-2 | Work Center `WorkCenterNext/app.js:1838` ve `:1839` (`:1836` değişmez) | MOD-0024 (WC1B künyesi `owner: platform-team`, `MOD-0024-WC1B-frontend-wiring-module-manifest.md:14`) | Davet kabul simgesi (`acceptInvite`, `:1839`) ve onu anlatan yorum (`:1838`), iki satır | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı"); O-9 kabul edildiği için etkin; yalnız `:1838` ve `:1839` |
| X-3 | Davet kartı `shared/diten-invite-card.js:86` (betik üç görünümde yüklenir: CRM ziyaret, Toplantı, Work Center; kartı çizenler yalnız Toplantı takvimi ve Work Center) | MOD-0357 Toplantı (management-governance; künye `MOD-0357-management-review-cadence.md:11`, değer yazılmadı) ve MOD-0024 Work Center | Reddet rengi | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı") |
| X-4 | Paylaşılan liste bileşeni `diten-datatable.js` | MOD-0286 sahibi (K3). Dayanak: MOD-0286-FU02'nin K-2'si ("liste bileşeni MOD-0286 sayfa deseni kapsamında"); K-2 bir CT kararıdır ve onaylanmamış taslak pakette durur (FU02 rev 05.3, `status: draft`, yerel dal `49b26c8fe`, main'de değil); FU02 değişir ya da onaylanmazsa bu dayanak yeniden sorulur; etkilenen ekranlar: kesin 24 çağrı 11 üst klasörde (CRM, DevEnablement, MasterData, Organization, PPM, Platform, Procurement, Tasks, TimeEntry, Warehouse, WorkingCalendar), kestirimle yaklaşık 79 çağrı 17 üst klasörde (Owned Objects 2). TimeEntry'nin sahibi Zaman alanıdır (MOD-0280-FU01): `TimeEntry/Categories/index.js:185` çizgi alabilir, `TimeEntry/Approvals/index.js:150` almaz; sayfa dosyaları değişmez, ayrı satır gerekmez (Owned Objects 2 "Zaman alanı") | Satır menüsü çizgisi | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı"); O-2 ile aynı soruda |
| X-5 | Paylaşılan stil `backbone-custom.css:482` (yalnız A hâli; B'nin `:474-486`, koyu tema satırı ve `:7626-7628`'in ardına kural seçilmedi (O-7 A, sahip, 2026-12-28), kapsam dışı) | MOD-0286 sahibi (K3); etkilenen 17 üst klasör (Owned Objects 5). Toplantı (MOD-0357) için satır gerekmez: Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok. Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya uydurur. FU04 Toplantı dosyalarına dokunmaz | Ayrıntı alanı simge rengi (zemin yok, O-7 A) | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı"); yalnız A hâli: `backbone-custom.css:482`; `:474-486` ve `:7626-7628` kapsam dışı |
| X-6 | İki başka modül testinde üç iddia satırı: `tests/tasks-form-golden-alignment.test.js:70` ve `:89` (Görev formu, MOD-0024), `tests/wcn-detail-last-four.test.js:81` (Work Center, MOD-0024); `:82` değişmez | MOD-0024 | Yalnız Golden metnini okuyan üç satır, parçayı da okuyacak (Repo Scope DL-1); CT kararı O-3 ile parça `<nav aria-label="breadcrumb">`'ı harfi harfine taşıdığından `:70` ve `:81`'in aradığı dizi anlamıyla korunur | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı"); DL-1 birleşebilir |
| X-7 | Paylaşılan stil `backbone-custom.css:7600` (MOD-0024 kişi / pozisyon seçicisi bloğu `:7514-7600`) | MOD-0024 ve MOD-0286 sahibi (K3) | Tek seçimli Select2'de `display: flex` kapsamı | İzin verildi (sahip, 2026-12-28; "sahip, 2026-12-28, CT · 4Modul aktarımı"); O-8 kabul edildiği için etkin |

### Kapanan kararlar

CT kararları (CT · Destek, 2026-12-27; sahip kararı değildir): Toplantı ayrıntı sayfası bu pakette değil; DL-2 tek PR (sahip ayrı PR
istemiyor); kural metni bu pakette değişmez, fark izleme maddesidir; uyarı kutusu, açık renkli rozet / düğme kontrastı ve görev formu
tarih biçimi kapsam dışı.

| # | Karar | Kim | Karar metni |
|---|---|---|---|
| O-3 | Konum satırının `aria-label`'ı | CT · Destek, 2026-12-27 (CT kararı; teknik karardır, sahibe sorulmaz) | `aria-label="breadcrumb"` DL-1'de aynen kalır (görünüm eşitliği; 264 görünüm satırıyla aynı; X-6'daki iddialar anlamını korur). Yerelleştirme izleme maddesidir (FU04-T5). Bağlı yerler: Owned Objects 1, Localization, AC-1, T-H7, X-6 |
| O-10 | `diten-datatable.js` yazar sırası | CT · Destek, 2026-12-27 (CT kararı) | MOD-0018-FU36 DL-1 -> MOD-0286-FU04 DL-2 -> sonra MOD-0286-FU02 DL-1 ve Toplantı açılış süzgeci, hangisi önce hazırsa. Aynı anda tek yazar; arkadaki, öndekinin birleşmesinden sonra main'i alır ve çakışmayı kendi çözer. FU36 satırı 2026-12-30'a kadar gelmezse FU04 DL-2 öne geçer. FU02 DL-1 bugün iki alan izni bekliyor, erken hazır olmaz. FU04 DL-2 kapısı: FU36 DL-1 birleşti ya da 2026-12-30'a kadar FU36 onay satırı gelmedi; aynı anda tek yazar kuralı korunur (Dependencies, Failure Path, Ready-for-dev, Implementation Notes 13). rev 02.7 eki (CT kararı değil; kaynak: "Zaman kulesinin ölçümü, CT · 4Modul aracılığıyla, CT · Destek aktarımı, 2026-12-28"): Zaman durum rozeti (`renderStatusBadge`, `:68-72`) FU04 DL-2'den sonra kesin, FU02 DL-1 ve Toplantı açılış süzgeciyle hangisi önce hazırsa; aynı anda tek yazar |
| O-11 | Kimlik numarası: neden FU04 | CT · Destek, 2026-12-27 (CT kararı) | FU03 numarası ayrı bir aday dilim (onay penceresi odağı) için ayrıldı, sahip kararı bekliyor; bu paket bilerek FU04. (Implementation Notes 11) |

**Sahip kararları (2026-12-28).** Kaynak: "sahip, 2026-12-28, CT · 4Modul aktarımı" (CT · Destek iletisi; 4Modul defteri madde 591, sesli yazım). Sahip
sözleri aynen; O-7 hücresi özettir (sahibin aynen sözü pakette yok, F-5); "Öneri" sütunu karar öncesi metindir.

| # | Karar | Kim | Öneri (karar öncesi; sahip kararı değil) | Sahip kararı | Sonuç |
|---|---|---|---|---|---|
| O-1 | Registry'ye `MOD-0286-FU04` kimlik satırı | Registry sahibi (sahip onayıyla) | Yazar önerisi: kendi onaylı commit'inde, MOD-0286-FU01 satırı (`module-id-registry.md:190`) gibi | "Okey, eklensin." | Kapandı. Kayıt satırı ayrı commit'te eklendi (planned); bu paket registry'ye yazmaz (Protected Paths) |
| O-2 | DL-2a kuralı herkese kendiliğinden mi, sayfa başına seçenekle mi | Sahip | Yazar önerisi: herkese kendiliğinden (tek kural, sayfa çizgi yazmaz; en az bir durumda çizgi alabilen 24 çağrı kesin, kestirimle yaklaşık 79 çağrı birlikte değişir; seçenek, 187 çağrıda kararı sayfalara dağıtır) | "Evet, gelsin" — kabul: herkese kendiliğinden | Kapandı. Satır menüsü çizgi kuralı bütün listelere ortak koddan gelir; sayfa başına seçenek yok (Owned Objects 2, Validation Rules, X-4) |
| O-4 | BL-681'in öne alınması (kayıttaki tetikleyici 10 Ocak 2027 sonrası) | Sahip | Yazar önerisi: DL-2'de yapılsın (tek satır CSS, test ve tarayıcı denemesiyle) | "Tam okey", "Okey" — kabul | Kapandı. BL-681 DL-2d'de öne alınır (Owned Objects 5, AC-17, AC-18) |
| O-5 | Slim panel açıklaması (çizim, Owned Objects 3) ve dört Compact açıklamasının metni | Sahip (metin için ikinci onaylayan da olabilir) | Yazar önerisi: çizimdeki yer ve Owned Objects 3'teki metinler | "Tamam, okey" — kabul | Kapandı. Slim panel çizimi ve Owned Objects 3 en / tr metinleri kesin; AC-12, AC-13 zorunlu |
| O-6 | Compact Details kart açıklamaları (AC-14) | Sahip | Yazar önerisi: aynı dört anahtarla evet | "Tamam, okey" — kabul | Kapandı. Compact Details kart açıklamaları DL-2b'de; AC-14 zorunlu |
| O-7 | Ayrıntı satırı simgesi. A: her yerde yalnız mavi simge, Toplantı dahil; B: her yerde zeminli, renkler okunur hâle getirilerek (çizim, renk / oran tabloları, hiza ve ek saat Owned Objects 6) | Sahip | CT ve 4Modul önerisi: A (öneri, sahip kararı değil; yazar önerisi de A). Gerekçe: +0,25 saat; dört durumda simge / kart 3,38–4,05:1. Toplantı ayrıntısı bugün bu satır simgelerini kullanmıyor; zeminli görünüm yalnız Toplantı kulesinin taslak çiziminde (kule beyanı), üründe yok. Toplantı ileride aynı ortak stili kullanacak; O-7 A seçildiği için Toplantı kulesi taslak çizimini A'ya uydurur. FU04 Toplantı dosyalarına dokunmaz. B +4–5 saat (dört durumda simge / zemin 3,33–9,91:1; sütun 32 px, 547 alanda etiket ve değer kayar) | (özet) A — her yerde yalnız mavi simge, Toplantı dahil; B seçilmedi (O-7 A, sahip, 2026-12-28); sahibin aynen sözü pakette yok | Kapandı. AC-22 A kısmıyla zorunlu, SB-E0 uygulanır; B'nin CSS'i, AC-22 B kısmı, SB-E1…SB-E3, Repo Scope e B kısmı ve +4–5 saat uygulanmaz (silinmedi, işaretli). DL-2 tahmini 8,25–11,25 saat. X-5 yalnız `:482` |
| O-8 | Açılır kutuda uzun ad ve `allowClear`'lı düz kutuda temizleme düğmesinin yeri: `:7600` kuralının `.diten-opt` taşıyan seçime daraltılması | Sahip (ve X-7) | Yazar önerisi: DL-2'de, +1–1,5 saat; etki uzun adla sınırlı değil, 119 betik dosyası `allowClear` geçirir (tarayıcıda ölçülmedi, AC-23 (2)) | "Tamam, okey" — kabul | Kapandı. `:7600` daraltması DL-2f'de; AC-23 zorunlu; X-7 etkin; FU04-T9 kapandı |
| O-9 | Work Center davet kabul simgesi `bx-check` -> `bx-check-circle` (`WorkCenterNext/app.js:1839`, `acceptInvite`) ve `:1838` yorumunun `:1831` sözlüğüyle tutarlı güncellenmesi (Owned Objects 4 (a)–(c)); `:1836` (`accept`) değişmez | Sahip (ve X-2) | CT önerisi (CT · Destek, 2026-12-27). Kaynak: CT · 4Modul'ün 2026-12-27 tarihli "Toplantı liste ve Oluştur gezisi" iletisinin 4. maddesi; istek BL-688'e ek ölçüm olarak geldi (Toplantı'da Kabul Et `bx-check-circle`, Work Center davetinde `bx-check`); ardından aynı kaynak "ikonda yalnız :1839 (acceptInvite) değişsin, :1836'ya dokunma" dedi. Bu bir kule kaynağıdır; sahibin kendi sözü kayıtlı değil. BL-688 "Ne" satırı (`21c74fab5:…product-backlog.md:11204`) simgeyi anmaz | "Okey", `:1838` yorumu dahil — kabul | Kapandı. `WorkCenterNext/app.js:1838` ve `:1839` DL-2c'de, `:1836` değişmez; AC-15 simge ve yorum kısmı, SB-C2 uygulanır; X-2 etkin |
