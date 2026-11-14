# WP-0040-FU02-DL4 — Kayıt Kodu Servisi DL-4: Platform kapsamı ve İKİSİ DE tüketicilerinin bağlanması

Tarih: 2026-11-14 · Veren: CT (merkez, Beste adına) · Paket: `execution/domains/platform-shared-services/module-packs/MOD-0040-FU02-record-code-service.md`
r15, LF sha256 `c4499f37d93c083af17d4baa961a0bc2b31974aaab74ef433808cf853672ab47` · Onay: approvals.tsv satır 97 (Ali, 2026-11-13) ·
Önceki dilim: DL-3 VERIFIED (`07ad98464`; `docs/records/audits/2026-11/mvp1-ct-acceptance-batch-2026-11-13.md` "MOD-0040-FU02 DL-3")

> **DURUM: BEKLEMEDE — kod izni yok.** r15, DL-4 için kod izni vermez: dilim tablosu DL-4 satırı «AC-25 … ve bu dilimin
> revizyonunda eklenecekler; kiracısız satır tabanı ve platform-global denetim yolu burada kararlaştırılır; **kod izni yok**»
> (paket §23); §16 «DL-4…DL-10. Kabul ölçütleri her dilimin kendi paket revizyonunda yeni numarayla eklenir»; üst uyarı «DL-4 ve
> sonrası yazılmadı — her biri kendi paket revizyonu ve onayıyla açılır»; §18.1 DL-4 başlama kapısı «DL-4'ün kendi kapıları kendi
> revizyonunda». Bu WP, DL-4 paket revizyonu (r16) onaylanınca geliştiriciye verilecek iskelettir; r16 gelmeden geliştirici bu WP ile
> **kod yazmaz**. r16 onaylanınca CT bu dosyayı r16 sha256'sı, AC/sabotaj numaraları ve Repo Scope ile günceller (§6).

## 0. Başlamadan
- **Kapı (fail-closed):** paketin LF sha256'sını ölç. r15 (`c4499f37`) ise **dur** — DL-4 kodu yok; CT'ye yaz. Devam yalnız künyesi
  `ready-for-dev`, DL-4 AC'leri yazılmış bir revizyonda, o sürümün CT-APR-02 incelemesi (açık ENGEL / ORTA yok) ve sha256'sına yazılmış
  CT-APR-01 onay satırı varsa; sha256 bu WP'nin CT güncellemesindeki değerle aynı olmalı.
- Dal: tek çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation` (yeni dal yok). CT etiketi `ct/line-ff-2026-11-14d` (CT oluşturur).
  Etiket dalının atası ise devam; değilse `git merge --ff-only ct/line-ff-2026-11-14d`; olmazsa `git merge --no-ff ct/line-ff-2026-11-14d`;
  çakışmada `git merge --abort` ve CT'ye yaz.
- DL-3 kodu (`07ad98464`) tabanda olmalı (§18.1 DL-4 başlama kapısı: «DL-3 kodu CT tarafından doğrulanmış ve DL-4'ün yazılacağı tabanda»).
  `git merge-base --is-ancestor 07ad98464 HEAD` başarısızsa dur.
- Paketi oku (r15 numaralarıyla; r16 yeni bölüm eklerse CT güncellemesi listeler): üst uyarı, 0.1 (K-11, K-12 d), 2.2, 2.5 "DL-3 dışında",
  4 (giriş: kiracısız satır), 4.4 (`PLN`, `TTY` satırları), 4.5, 7 (DL-3 / DL-4 bağımlılık satırları), 8.7, 8.13, 8.14 (imza notu), 8.17
  (adım 4 notu, "Tüketici kaydı ile tutarlılık"), 9, 11, 14, 16 (AC-25, AC-62…AC-75), 18.1, 19.6, 20 (FU-RCS-03, -04, -22), 21.5, 22, 23, 24, 24.2.

## 1. Kapsam (paketten birebir)
Paket §23 DL-4 satırı: **Platform kapsamı ve İKİSİ DE modüllerinin bağlanması — Abonelik Planı (PLN, öneksiz kod), Görev Türü (TTY),
PPM (PFL/PRG/PRJ/INI/INV)**. r15'te yazılı kabul ölçütü yalnız **AC-25** (K-11'den taşındı):

- **AC-25** — `PLN` bağlanmasıyla Platform kapsamı açıldığında: yalnız izinli kapsamı `Platform` olan tür için, kiracısız sayaç/defter ve
  platform-global denetim kaydıyla öneksiz `PLN-000001` biçiminde kod verilir; kiracı kapsamlı okumalar kiracısız satırı görmez.
  Sabotaj (paketteki): kiracı kapsamlı sorguya kiracısız satırı katan filtre konunca kiracı testi kırmızı.

Paketin DL-4'e bıraktığı işler (r15 metninden; **AC'leri yok — r16 yazar**, geliştirici bunları r16 olmadan uygulamaz):

| # | İş | Paket kaynağı (r15) |
|---|---|---|
| D-1 | Kiracısız sayaç/defter satırının tabanı (`TenantScopedEntity` dışı; `HybridRepository` filtresi bugün kullanılmıyor) | §4 giriş; §8.7; §23 |
| D-2 | Platform-global denetim yolu (denetim kutusu boş `TenantId`'yi reddeder — `AuditOutboxWriteRequest.cs:28-30`) | §0.1 K-11; §8.7; §23 |
| D-3 | PLN için süreç içi port / imzanın **eklemeli** genişlemesi (TTY Group, PLN Platform); `RecordCodeFormat.IsValidPlatformCode` kullanılır | §8.14 imza notu; §4 "Değer (DL-3)" satırı; §8.7 |
| D-4 | TTY bağlanması: `TasksController.CreateTaskType` / `UpdateTaskType` motoru çağırır; görev açılınca kullanım kilidi | §14; §8.17 adım 4 notu; §9 |
| D-5 | Tüketici kaydı ile motor tutarlılığı: oturumlu port mu onarım mı (Q-16 = A: DL-4'te tüketiciyle birlikte karar) | §8.17; §24.2 Q-16 |
| D-6 | İKİSİ DE tüketicisinin eski kodlarının sahiplik defterine alınması (köken "eski") + sistem kodunun desene uyan eski kodla çakışma savunması; TTY canlı verisinde desene uyan kod sayımı | §20 FU-RCS-22; §2.5 "DL-3 dışında"; §19.6 |
| D-7 | PPM türlerinin izinli kapsamı (LegalEntity mi Group mu) ve kod kuralları — r15'te ölçülmedi; uzunluk sınırı (Q-12: daha uzun gerekirse tür başına sınır) | §19.6 çıkarım; §24.2 Q-12 |
| D-8 | Süreç dışı tüketici (PPM) için motorun HTTP yüzeyi ve sözleşmedeki yeri (sözleşme eki) | §2.5 "DL-3 dışında"; §24.2 Q-15 |
| D-9 | Kodu kayda bağlama / kullanılmayan kod raporu (OTOMATİK türler ve rapor açık) | §20 FU-RCS-04 |
| D-10 | TTY grup öneki önkoşulu: hizalanmamış kiracıda TTY sistem kodu 409 `GROUP_PREFIX_MISSING` — canlıda TTY'yi açan DL-4'ün önkoşulu | §7 DL-3 bağımlılık satırı |
| D-11 | TTY ekranı (kiracı kabuğu) layout ve metinleri — **7 dil** (paket §9, §11: «TTY ekranı kiracı kabuğunda → 7 dil (DL-4)») | §9; §11 |

## 2. Sahip ve CT kararları (bağlayıcı; r16'da işlenecekler dahil)
- DL-3'ten devralınan: Q-8…Q-16 = A (`docs/records/decisions/2026-11/mvp5-wms-ct-owner-decisions-2026-11-13.md:22-25`); Q-9 = A
  (düzeltme satırı 8ffc78333); Q-13 benzersizlik (kiracı, tür); Q-14 emekli kod herkes için dolu; Q-15 HTTP yüzeyi onu bağlayan dilimde.
- **DL-3 CT kabul sapmaları (paket metnine sonraki revizyonda hizalanır — r16'ya girdi):** tarih alanları `DateTime` (UTC, DL-1 emsali);
  AC-68 örneği eşdeğer ölçümle; kodla uyuşmayan birkaç sabotaj tarifi eşdeğeriyle (DL-3 kabul kaydı). DL-3 WP'sindeki CT kararı F-1
  (`LockIfUnlockedAsync` filtresi ön okunan `Code`'u taşır; eşleşmezse 409 `RECORD_CODE_CONFLICT`) da r16'da AC-70 / AC-72 metnine
  işlenmelidir. DL-4 geliştiricisi bu sapmaları değiştirmez; DL-3 testleri değişmeden yeşil kalır.
- **A-18 / MDM kısa kod kalıcı kilidi (Ali'nin MDM işi):** DL-4 etkisi ölçüldü (çıkarım ayrı):
  - `PLN` izinli kapsamı Platform (öneksiz, §4.4), `TTY` Group (önek tek kaynağı belge `OrgPrefix`'i, §4.3 / §8.12) — ikisi de MDM tüzel
    kişilik kısa kodunu **kullanmaz**; A-18 / ara dönem azaltıcısı (§8.13, 409 `LEGAL_ENTITY_SHORT_CODE_CHANGED`) bu türleri etkilemez.
  - **PPM türleri:** izinli kapsam r15'te ölçülmedi (D-7). r16 PPM için LegalEntity kapsam seçerse A-18, DL-2'deki gibi (K-17) PPM
    bağlanmasının **canlıya alma kapısı** olur ve §18.1 DL-2 bildirim maddesinin bir eşi gerekir. Group seçilirse etkilemez.
  - Sonuç: A-18 DL-4'ün TTY / PLN kısmını bekletmez; PPM kısmı için r16 kararına bağlı.
- Dil: Platform modülü 2 dil (en, tr) yalnız Platform yönetici ekranları içindir (DL-10). DL-4'ün TTY ekranı kiracı kabuğundadır →
  **7 dil** (paket §9, §11; `localization-standard`). PLN yönetimi Platform yönetici kabuğundaysa 2 dil. r16 ekran payını netleştirir.

## 3. Kurallar
- Kiracı: kiracı kapsamlı her sorgu `RecordCodeTenantPredicate`; başka kiracı 404 tek gövde. Kiracısız (Platform) satırlar yalnız r16'nın
  tanımladığı yolla okunur; kiracı kapsamlı okumalar onları görmez (AC-25).
- Denetim işlem içi (DL-1 / DL-3 deseni); retler kısa ayrı işlemde, Outcome kuralı §21.2. Yeni denetim belirteci gerekirse A-10 / A-20
  emsali: defter (`tests/architecture/audit-ledger/Diten.Platform.md`) ve `AuditTrailStandardTests.AcceptedTrails` aynı commit'te.
- DL-1 / DL-2 / DL-3 kodu ve testleri değişmeden yeşil; sözleşme RECORD-CODE-ALLOCATE 1.0.0 (FROZEN) r16 ayrıca izin vermedikçe değişmez
  (Platform kapsamı sözleşmede «DL-4'te açılır» notuyla duruyor — §8.7).
- Korunan yollar: `.antigravity/**`, `ocelot.json` (yalnız integration-agent), `_Layout.cshtml`, Archive, Building.Blocks — dokunma.
- **XMC-001 — başka modül dosyaları (dokunmadan önce sahip onayı; r16 Repo Scope'u kesinleştirir):**
  - MOD-0024 (Görev Türü, TTY): `services/Diten.Platform/src/Diten.Platform.API/Controllers/TasksController.cs`,
    `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskTypeHandlers.cs`,
    `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskTypeRules.cs`, görev türü ekranı ve dil dosyaları.
    DL-3'te bu dosyalar «Değişmez» idi (Q-8 A); DL-4'te dokunulması XMC-001 onayı ister.
  - MOD-0361 / CAND-CAP-0002 (Abonelik Planı, PLN): `services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/SubscriptionPlansController.cs`,
    `services/Diten.Platform/src/Diten.Platform.Application/Features/SubscriptionPlans/Handlers/CommandHandlers/CreateSubscriptionPlanCommandHandler.cs`
    (`SubscriptionPlan : GlobalEntity`, `Code` alanı var).
  - MOD-0117 (PPM; domain `portfolio-delivery`, servis `Diten.PpmService`, paket künyesi `status: review`): `services/Diten.PpmService/**`
    (`Portfolio`, `Program`, `Project`, `Initiative`, `InvestmentCase` varlıkları). Başka domain'in servisi → CT ve PPM sahibi onayı;
    MOD-0117 onaylı / `ready-for-dev` değilse PPM kodu yazılmaz.
- Yalnız açık yolla stage (`git add -A` / `git add .` yok); hook atlanmaz; push / PR yok.

## 4. Test ve kanıt
- `Diten.Platform.Application.Tests` filtresiz tam koşu; `DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"`,
  27017 yok. Dilim TasksController / SubscriptionPlansController ya da ekran değiştirirse ayrıca Gateway / Web / TenantArchitecture takımları;
  PPM'e dokunursa PPM takımı. Dilim başı ve sonu sayıları; dilim başında kırmızılar adıyla.
- **Taban:** bilinen 19 Platform Mongo ortam kırmızısı; adları `ctv-0040dl2` tabanıyla birebir aynı olmalı (DL-3 kabulünde 9420 / 9401 /
  19 / 0). Yeni kırmızı 0, kaybolan 0; farklıysa adıyla yaz (CT aynı gün main ile karşılaştırır).
- **Atlanan test sıfır.** `Skip` işaretli test kabulü durdurur.
- Her sabotaj: uygula → hedef vaka kırmızı → geri al → yeşil. AC-25 sabotajı (kiracısız satırı kiracı sorgusuna katan filtre) ve r16'nın
  ekleyeceği sabotajların hepsi.
- `Diten.AuthService.AccountKindAcceptanceHost.Tests` koşulmaz.

## 5. Rapor
Commit sha'ları; AC-25 ve r16 AC'lerinin her biri için test adı ve sonuç; sabotaj tablosu; tam koşu sayıları ve 19 kırmızının adlarının
`ctv-0040dl2` ile karşılaştırması; varsa yeni denetim belirteci defter commit'i; TTY canlı verisinde desene uyan kod sayımı (FU-RCS-22);
XMC-001 onaylarının kaynağı; açık noktalar.

## 6. CT notu — r16 onaylanınca bu WP'de güncellenecekler
Paket sha256 ve onay satırı; AC / sabotaj numaraları (AC-76…, S-117… — numaralar silinmez, yeniden numaralanmaz); Repo Scope (paket §5
"DL-4" tam dosya yolları); XMC-001 onay kaynakları; DL-4'ün kendi başlama / kabul / canlıya alma kapıları; PPM'in bu dilimde mi ayrı bir
dilimde mi olduğu (Q-8 B emsali: dilim büyüklüğü); D-1…D-11'in her birinin karar ve AC karşılığı.

## Ek — r18 onay yolunda (CT, 2026-11-14)

- Paket r18 (LF sha256 1dbd7180…, `b5450eb08`) bağımsız yeniden inceleme UYGUN (`docs/records/reviews/MOD-0040-FU02/2026-11-14-1dbd7180.md`);
  Ali onay satırı bekleniyor. Onay satırı yazılınca bu WP r18'e göre yeniden üretilir; o zamana kadar BEKLEMEDE kalır.
- XMC ek onayı `UpdateSubscriptionPlanCommandValidator.cs` verildi (karar kaydı "Ek — MOD-0040-FU02 r18 XMC ek onayı").
- **CT ek şartı (inceleme F-1):** platform kolunda sistem kodu atlaması dış yoklamaya ek olarak defteri de sorar (`CodeExistsAsync`);
  AC-88'e "deftere alınmış PLN-desenli eski kod atlanır" adımı ve sabotajı (S-139-WP: defter sorgusunu kaldır → kırmızı). Kabulde canlı
  sayım `^PLN-[0-9]{6,}$`.
