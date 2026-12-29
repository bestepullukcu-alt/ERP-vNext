---
id: MOD-0360-FU02
name: Tenant User Session Revocation and Password Recovery
domain: platform-shared-services
service: Diten.AuthService
shell: tenant
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
status_note: "r7.3 (2026-12-25) READY-FOR-DEV — onay bekliyor; r6 onayı 0104ee59 (`execution/approvals/approvals.tsv:171`) bu sürümü kapsamaz, yeni onay satırı gerekir (S-49, onay satırı künyesi ready-for-dev olan sürüme yazılır). r7 ayrı küçük dilim DL-5'i (döndürme sonrası hata telafisi; sahip kararı 03, `docs/records/decisions/2026-12/mod0360-fu02-owner-decisions-03.md`) ekledi; r7.1 r7'nin bağımsız incelemesini (KOŞULLU, `docs/records/reviews/MOD-0360-FU02/2026-12-25-283f19d1.md`; F-1 ORTA, F-2…F-8 DÜŞÜK) kapattı. r7.2 r7.1'in dar kontrolünü (KOŞULLU, `docs/records/reviews/MOD-0360-FU02/2026-12-25-1876b47a.md`; F-1 ORTA, F-2…F-3 DÜŞÜK) kapattı. r7.3 r7.2'nin dar kontrolünü (KOŞULLU, `docs/records/reviews/MOD-0360-FU02/2026-12-25-2e121e40.md`; F-1 ORTA, F-2…F-5 DÜŞÜK) kapattı. DL-1'in kod ve ölçüt içeriği değişmedi; canlıya çıkışı (r7.1 F-8) DL-5'e bağlandı. DL-2 ve DL-3 değişmedi. DL-4'e tek bilinçli değişiklik: R4-3 kapsamına rotation-incomplete eklendi; tasarım DL-4 başında (FU-M). AC-1…AC-47 ve AC-49…AC-50 değişmedi. Yazar: module-pack-author (CT · Auth adına; yazan hesap GMG-ERP, K3); onaylayan: Beste (bestepullukcu-alt, K2) — paketi yazmamış onaylayıcı, SQ-21 sahip kararı 2026-12-15; sahip: Ali (GMG-ERP). Sıra: bağımsız inceleme (SOP §20.4) → CT-APR-01 onay satırı (HIGH). Onay satırı gelene kadar DL-5 için kod yetkisi yok. İnceleme turları: r1 (F-1…F-22) Bölüm 0.5, r2 (R2-1…R2-9) Bölüm 0.6, r3 (R3-1, R3-2) ve bütün kararlar Bölüm 0.7, r4 dar kontrolü (R4-1…R4-5) Bölüm 0.8, r7 değişikliği, r7 inceleme kapanışı, r7.1 ve r7.2 dar kontrol kapanışları Bölüm 0.9. Açık soru: SQ-29 (DL-5'in yazıcı envanteri elle düzeltmesi — sahip kararı; yalnız DL-5 kodunu bekletir). Kalan kapılar: r7.3 dar bağımsız kontrolü, r7.3 CT-APR-01 onay satırı, SQ-29; DL-1 kapıları Bölüm 22'deki gibi. Registry satırı ayrı adımdır."
revision: "r7.3 (2026-12-25) — r7.2 (2e121e40) dar kontrolü KOŞULLU (0 engel, 1 orta, 4 düşük); CT teknik kararıyla kapandı: F-1 AC-53'e depo üyesi düzeyinde eşleşen vaka (üye doğrudan çağrılır; yalnız `RevokedReason` + `UpdatedAt` değişir) ve sabotaj S10; F-2…F-4 DL-4'ün boşaltma ayrıntısı R4-3, AC-48 ve AC-48 test satırından çıkarıldı, yerine tek cümle (R4-3 kapsamında; tasarım DL-4 başında) ve Bölüm 20 FU-M (inceleme önerileri tasarım girdisi); F-5 kapılarda 'onaylanan sürümün (CT-APR-01 satırındaki sha256)'; Bölüm 0.9 tablo başlıkları 'r7.1 satırı' / 'r7.2 satırı' ve yeni r7.2 dar kontrol kapanışı tablosu. Yeni AC yok. r7.2 (2026-12-25) — r7.1 (1876b47a) dar kontrolü KOŞULLU (0 engel, 1 orta, 2 düşük); CT teknik kararlarıyla kapandı: F-1 `TryMarkRotationIncompleteAsync`'in neden yazımı tek belge kalır (AC-53 ve Bölüm 5 DL-5 aynen); DL-4 telafi yolunda koşullu neden yazımı eşleştikten sonra `SessionId` + `TenantId` filtreli ayrı boşaltma yazımı ekler, eşleşmezse boşaltmaz; R4-3 ve AC-48'e bu yol için açık istisna, AC-48 test satırı buna göre; DL-5 kodu boşaltmayı yazmaz, DL-4'e kadar IP / UA TTL'e kadar kalır; F-2 Bölüm 0.9 karar tablosundaki filtre Repo Scope ile birebir; F-3 künye ve başlık: DL-1'in kod ve ölçüt içeriği değişmedi, canlıya çıkışı DL-5'e bağlandı. Yeni AC yok. Kapanış tablosu Bölüm 0.9. r7.1 (2026-12-25) — r7 (283f19d1) bağımsız incelemesi KOŞULLU (0 engel, 1 orta, 7 düşük); CT teknik kararlarıyla kapandı: F-1 AC-56 ölçüm noktası işleyici düzeyi (işleyici DI'dan doğrudan çözülür, OCE fırlar ve telafi yapılmıştır; MediatR hattında `ExceptionHandlingBehavior` 500 — bilgi), sunucuya belirteçli doğrudan yenileme yardımcısı, S4 bu teste bağlı; F-2 503 işleyiciye özel sonuçla taşınır, `IssuedSessionVerdict` genişletilmez, `IssuedSessionGuard.cs` değişmez; F-3 AC-54'e vektör (1) vakası, sabotaj S8 ((b) silinir) ve S9 ((a)+(b) tek try); F-4 sunucuya `CapturingLoggerProvider` kaydı (ortak sunucu); F-5 sabotaj → AC eşlemesi tabloyla aynı, AC-53 filtresi Repo Scope ile birebir (`IsDeleted == false` dahil); F-6 DL-4 R4-3 listesine `TryMarkRotationIncompleteAsync`, AC-48 neden listesine `rotation-incomplete` (r7.1'in DL-4'e tek bilinçli değişikliği); F-7 Teslim dilimleri DL-5 satırına üç bölüm, Bölüm 0.3 Auth satırına DL-5; F-8 'DL-1 canlıya DL-5 ile birlikte çıkar' (Bölüm 8, 22). Yeni AC yok. Kapanış tablosu Bölüm 0.9. r7 (2026-12-25) — sahip kararı 03 (CT · Destek aktardı, «Evet, dilim eklensin»; PR #574 ikinci onaylayanının güvenlik notu) ile ayrı küçük dilim DL-5 eklendi (A seçeneği; B ve C seçilmedi): `RefreshTokenCommandHandler` eski anahtarı döndürdükten sonra (`9283c3e04`'te `:288-331`) bir okuma ya da yazım hata verirse eski anahtarın nedeni koşullu, atomik yazımla `rotation-incomplete`'e (yeni `NotTheft` nedeni) çevrilir, yeni anahtar kapatılır, istek 503 döner; eski anahtarla yeniden deneme 401 `AUTH_SESSION_ENDED` alır, öbür oturumlar canlı kalır; kiracı ve platform yenilemesi. Yeni AC-51…AC-56; yeni depo üyesi `IRefreshTokenRepository.TryMarkRotationIncompleteAsync`; yeni açık soru SQ-29; bilgi notu (ikinci onaylayan): canlıya geçişte bütün Auth örnekleri birlikte güncellenir, `PlatformService:InternalApiKey` tanımlı olmalıdır. Değişen bölümler: künye, başlık notu, 0.4, 0.9 (yeni), 1, 2, 3, 5, 6, 8, 10, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, Teslim dilimleri, Dilim eşlemesi. DL-1…DL-4 içeriği ve AC-1…AC-50 değişmedi. r6 (2026-12-16) — DL-1 iş paketi prompt'unun bağımsız incelemesi (KOŞULLU) paket düzeyinde beş bulgu verdi; CT teknik kararlarıyla işlendi (CT · Auth, 2026-12-16): (a) defter: `SetUserActiveStatusCommand` ve `UpdateUserCommand` K2 borcunda kalır (etkinleştirme ve profil yolları DL-1'den sonra da yol b; mimari test K2 borcunda denetlenen komuta izin verir), `PinnedCounts` paket sonunda K2Debt 8, Debt 15, DL-1 sonunda K2Debt 8, Debt 17; yeni takip maddesi (Bölüm 20, 21); (b) deneme satırı işleyicide: değişen altı işleyici deneme satırını kendi `ISessionAccessAuditWriter` alanıyla yazar, `SessionRevocationWriter` kalan sıralı akışı yürütür; yazıcı `WriteOnceAsync`'in önce-yaz desenini kendi satır tipiyle izler (Bölüm 10, 21); (c) AC-46: `password-changed` kayıt nedeni değildir, koruma `password-reset` ve `admin-reset`'i yok sayar, iki neden (Bölüm 0.7, 5, 13, 16, 17, 19); (d) DL-1 Repo Scope'a iki `DependencyInjection.cs`, `AdminResetPasswordCommandHandler.cs` ve sözleşme testi dosyası; korunan araç için imza uyumu (Bölüm 5); (e) AC-9 testi anahtar iptali arızası vektörünü içerir (Bölüm 17). Yeni AC yok; AC kimlikleri aynı. r5 (2026-12-15) — r4 dar kontrolü (KOŞULLU; 0 kritik, 0 engelleyici, 0 orta, 5 düşük) işlendi: R4-1 AC-34 vektör (2) sıra koşulları; R4-2 SQ-6 kapılarında ve yönetici sıfırlamasında açılış kayıtları iş yazımından önce, yeniden deneme yolu koda göre (`RevokePermissionCommandHandler.cs:65-66` erken 204); R4-3 IP / UA boşaltması mevcut iptal üyelerinde, kiracı satırlarıyla sınırlı (DL-4 Repo Scope); R4-4 AC-47 DL-3'e taşındı; R4-5 `RefreshToken.ClientAddressSource`. Bilgi notları: sahte saat ≥ 1 ms ilerletilir, TTL yoklaması ≤ 120 sn, MFA meydan okumasındaki kısa ömürlü IP kopyası. Status ready-for-dev. Yeni AC yok. r4 (2026-12-15) — r3 son bakışı (KOŞULLU; 0 kritik, 0 engelleyici, 1 orta, 1 düşük) işlendi: R3-1 AC-34 dört vektör + sahte saat, her sabotaj bir vektöre bağlı; R3-2 parola nedenleri korumada yok sayılır, öteki nedenlerde 5 sn içindeki giriş 401 + Web metni (AC-46, AC-47); AC-6 kayıt düzeyi alan denetimi. CT teknik kararları (2026-12-15): SQ-1, 3, 4, 5, 7, 8, 9, 10, 11, 12, 13, 15, 18, 19, 20, 22, 23, 26, 27, 28 kapandı. Sahip kararları (Ali, 2026-12-15): SQ-2 (AZ/GMG 15 dk), SQ-6 (rol / izin geri alma ve yönetici sıfırlaması da düşürür → AC-13 zorunlu), SQ-14 (cihaz etiketi + maskeli IP + tarihler, saklama oturum ömrü kadar → AC-48), SQ-16 (yönetici uçları ayrı, yalnız elle verilen izinle → AC-32), SQ-17 (kendi-oturum uçları [Authorize], adlı istisna → AC-49), SQ-21 (sahip Ali, onaylayan Beste), SQ-24 (K2 aynen, davet kabulü dahil 503), SQ-25 (iptal kaydı 24 saat sonra TTL ile silinir, adlı istisna → AC-50), XMC-001 (Gateway, Web Account / Profil). SQ-23 kararıyla AC-42 zorunlu. Yeni ölçütler AC-46…AC-50. r3 (2026-12-15) — r2 bağımsız incelemesi (KOŞULLU; 0 kritik, 0 engelleyici, 2 orta, 7 düşük) işlendi: R2-1 oturum düzeyi iptal ile yenileme yarışı (AC-43), R2-2 iç akış imleci ve tam yüklemenin bütünlüğü (AC-44, AC-45), R2-3 kapanış kaydı + ikinci anahtar taraması (AC-34), R2-4 AC-36 sınır vektörü, R2-5 DL-3 kapısı 'DL-1 main'de', R2-6 SQ-2 / SQ-15 / SQ-28, R2-7 koşullu bağlantı yazımı (AC-18), R2-8 kullanım kapısının K2 arızası (AC-22), R2-9 olgu düzeltmesi. Var olan AC kimlikleri korundu, yeni ölçütler AC-43…AC-45. r2 (2026-12-15) — r1 bağımsız incelemesi (KOŞULLU; 0 kritik, 2 engelleyici, 10 orta, 10 düşük) işlendi: F-1 iptal nedeni ayrımı (AC-33), F-2 iptal kayıtlarının kayıpsız okunması (AC-37), F-3 yarış (AC-34), F-4 sıralı yazım (SQ-22), F-5…F-10, F-11 dört konu (SQ-23…SQ-26), F-12 dilimler yeniden kuruldu (DL-1 Auth çekirdeği, DL-2 Gateway, DL-3 şifremi unuttum, DL-4 oturumlarım), F-13…F-22. AC kimlikleri korundu, yeni ölçütler AC-33…AC-42. r1 (2026-12-15) — ilk taslak. Ölçüm tabanı HEAD 20d732b1b, salt okunur kod okuması, test koşulmadı."
owner: Ali (GMG-ERP) — MOD-0360 / Auth sahibi (SQ-21 sahip kararı 2026-12-15)
author: module-pack-author (CT · Auth adına taslak); yazan hesap GMG-ERP
approver: Beste (bestepullukcu-alt) — SQ-21 sahip kararı 2026-12-15; yüksek risk, yazan hesaptan (GMG-ERP) ayrı kişi, onaylayıcı listesinde `high: evet` (`execution/approvals/approvers.tsv:4`)
requester: Beste (merkez, MVP-1)
risk: HIGH
branch: feature/pss/mod-0360-fu02-tenant-session-revocation-password-recovery (henüz açılmadı)
started: 2026-12-15
target: TBD
form_field_count: 1
parent: MOD-0360
---

# MOD-0360-FU02 — Tenant User Session Revocation and Password Recovery

> **r7.3 (2026-12-25) READY-FOR-DEV — onay bekliyor.** Onay satırı (CT-APR-01, onaylayan Beste) bu sürümün sha256'sına yazılır; r6'nın onayı
> (0104ee59, `execution/approvals/approvals.tsv:171`) bu sürümü kapsamaz. r7 yalnız ayrı küçük dilim DL-5'i (döndürme sonrası hata telafisi,
> sahip kararı 03) ekler; r7.1, r7.2 ve r7.3 inceleme bulgularını kapatır (Bölüm 0.9). DL-1'in kod ve ölçüt içeriği değişmedi; canlıya çıkışı
> (r7.1 F-8) DL-5'e bağlandı. DL-4'e tek bilinçli değişiklik: R4-3 kapsamına rotation-incomplete eklendi; tasarım DL-4 başında
> (FU-M). Önce dar bağımsız kontrol (SOP §20.4), sonra HIGH onay satırı.
> Kod yalnız onay satırı ve Bölüm 22'deki dilim kapıları açıldıktan sonra yazılır. Bu sürüm onaylanacak sürümdür.
> r1 incelemesinin kapanışı Bölüm 0.5'te, r2 incelemesinin kapanışı Bölüm 0.6'da, r3 son bakışının kapanışı ve kararlar Bölüm 0.7'de,
> r4 dar kontrolünün kapanışı Bölüm 0.8'dedir, r6 düzeltmelerinin listesi künyedeki revision alanında, r7 değişikliği Bölüm 0.9'dadır.
>
> **Kimlik kapısı (DCP-002, 2026-12-15):** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0360-FU02
> --parent MOD-0360 --name "Tenant User Session Revocation and Password Recovery"` → `OK  MOD-0360-FU02: proven against
> Blueprint/registry.` (çıkış 0; CT ve r1 incelemecisi aynı sonucu ölçtü). Keşif: "session revocation", "password reset",
> "forgot password", "logout all" → 0 bulgu (CT); "session" → Blueprint SoR satırı MOD-0360 ("tenant users; tenant memberships;
> external identity bindings; user lifecycle …"); "password" → platform tarafındaki `CAND-CAP-0003-FU02` taslağı (platform
> yöneticisi, kiracı değil); "SSO" → Blueprint MOD-0017 'SSO / MFA' (sınır sorusu SQ-20). Var olan tek kardeş: MOD-0360-FU01.
> Registry satırı ayrı adımdır; bu paket registry'yi değiştirmez.

## 0. S0 — karar, ara önlem ve izin kapısı (kod dilimi değildir)

### 0.1 Talepler (Beste, öncelik sırasıyla) ve ölçülen durum

| # | Talep | Beste'nin ölçümü | Bu paketin ölçümü (HEAD `20d732b1b`) | Fark |
|---|---|---|---|---|
| T1 → DL-1 + DL-2 | Devre dışı bırakılan kiracı kullanıcısı hemen düşmeli (saha çıkışından önce gerekli) | `SetUserActiveStatusCommandHandler.cs:116` refresh jetonlarını iptal ediyor; erişim jetonu 120 dk geçerli kalıyor (`appsettings.json:49`) | `:116` doğru (`RevokeAllByUserAsync`, neden yazmadan — `RefreshTokenRepository.cs:52-63`). `appsettings.json:49` = 120 doğru, **ama kiracı erişim jetonu bu değerle üretilmiyor**: ömür kiracının `SessionTimeoutMinutes`'ı (`LoginCommandHandler.cs:233`, `VerifyMfaCommandHandler.cs:107`, `RefreshTokenCommandHandler.cs:231`, `ForcedChangeTenantPasswordCommandHandler.cs:151`, `RegisterCommandHandler.cs:124`); Platform varsayılanı 60 dk (`services/Diten.Platform/src/Diten.Platform.Domain/Entities/TenantLoginSettings.cs:22`), aralık 5–1440 (`.../Validators/TenantLoginSettingsValidators.cs:24`). 120 dk yalnız süre verilmeyen aşırı yüklemede (`TokenService.cs:28`), kiracı için çağrılmıyor. Tolerans 30 sn (`JwtValidationDefaults.cs:50`) | Açık pencere kiracı ayarı kadardır (varsayılan 60 dk, en çok 24 sa) + 30 sn; AZ/GMG değerleri veridir, ölçülmedi |
| T1 (ek) | — | — | İkinci kapatma kapısı düzenleme formu (`UpdateUserCommandHandler.cs:130-137`, `:136`). Silme (`DeleteUserCommandHandler.cs:94`) yenileme anahtarlarını iptal etmez; yenileme yine reddedilir (`UserRepository.cs:44-49` → `RefreshTokenCommandHandler.cs:120-122`), erişim jetonu ömrü boyunca yaşar. Neden yazılmadan iptal edilen anahtar yeniden sunulunca yenileme bunu "hırsızlık" sayıp kullanıcının bütün oturumlarını yeniden keser (`RefreshTokenCommandHandler.cs:68-79`, `SessionRevocationReasons.cs:16-18`) — yeniden etkinleştirilip giriş yapan kullanıcının yeni oturumu, eski cihazın bir yenileme denemesiyle düşer | DL-1 üç kapıyı ve neden ayrımını kapsar (AC-2, AC-33) |
| T2 → DL-3 | Kiracı kullanıcısı için "şifremi unuttum" (web + mobil); çıkıştan önce iyi olur | Yalnız platform var (`AccountController.cs:267-373`); kiracıda yalnız yönetici sıfırlıyor | Doğru: platform `:267`, `:274`, `:295`, `:373`. Kiracı giriş sayfası bağlantıyı yalnız platform modunda çizer (`Views/Account/Login.cshtml:125-140`; BL-328 AÇIK, `product-backlog.md:3771`). Kullanım kapısı var: `POST /api/users/set-password` (`UsersController.cs:209-229`) + `SetTenantPasswordCommandHandler` (koşullu yazım `:81`, oturum sonu `:85`) | Eksik olan yalnız istek adımı |
| T3 → DL-4 | "Her yerden çık" + kendi oturum listesi; çıkıştan sonra olabilir | `RevokeAllByUserAsync` yalnız sistem içinde | Doğru (13 çağrı, Bölüm 19). Listeleme üyesi yok (`IRefreshTokenRepository.cs:5-31`). `logout` yalnız sunulan anahtarı iptal eder (`LogoutCommandHandler.cs:62`, neden `logout` — o da "hırsızlık" kümesinde). Oturum verisi: `SessionId`, `CreatedByIp`, `UserAgent`, `DeviceId`, `CreatedAt` (`RefreshToken.cs:30-43`); `DeviceId` girişte yazılmıyor (`RefreshTokenCommandHandler.cs:254-255`); oturum başlangıcı alanı yok ve döndürülmüş eski anahtarlar TTL ile siliniyor (`MongoDbIndexConfigurations.cs:71`) | Başlangıç zamanı için alan gerekir (Bölüm 4) |

### 0.2 Ara önlem (kod yok) — SQ-2, sahip kararı 2026-12-15

DL-1 + DL-2 kodu gelene kadar açık pencere, AZ/GMG kiracılarının `SessionTimeoutMinutes` ayarı 15 dk yapılarak daraltılabilir
(kiracı güvenlik ayarları; aralık 5–1440). Etki: o kiracıda herkes 15 dk'da bir sessiz yenileme yapar; yenileme devre dışı
kullanıcıyı zaten reddeder (`RefreshTokenCommandHandler.cs:121`). DC-03'ün tedarikçi kararı (erişim 15 dk + sessiz yenileme,
`dc03-supplier-user-binding-owner-decisions-01.md:18-19`) aynı değerdir. Yapılandırma işidir, paket kodu değildir.

**Karar (Ali, 2026-12-15, «Evet, 15 dk»):** AZ/GMG kiracılarında `SessionTimeoutMinutes = 15`. Kod yok. Canlı ayarı Beste uygular;
canlıya yalnız Beste çıkar. Bu karar commit ya da onay satırı izni değildir.

### 0.3 XMC-001 izinleri (kod öncesi)

| Yol | Sahip | Ne istenir | Dilim |
|---|---|---|---|
| `services/Diten.AuthService/**` (Bölüm 5 listesi) | Ali — MOD-0017 / MOD-0018 / MOD-0360 sahibi (FU01 künyesi) | Bölüm 5'teki Auth dosyaları: üç kapatma kapısı, `SessionRevocationReasons`, `RefreshTokenCommandHandler`, `IssuedSessionGuard` ve çağıranları, `TokenService`, `User`, `RefreshToken`, `SetTenantPassword` işleyicisi, iki denetleyicinin IP okuması; r7.1: DL-5 için `RefreshTokenCommandHandler`, `SessionRevocationReasons`, `IRefreshTokenRepository` / `RefreshTokenRepository` (aynı sahip, aynı izin kapsamı — yeni izin gerekmez) | DL-1, DL-3, DL-4, DL-5 |
| `services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/Handlers/CommandHandlers/RevokePermissionCommandHandler.cs`, `.../Features/Users/Handlers/CommandHandlers/RevokeRoleCommandHandler.cs` (rol ve izin atamaları — MOD-0018 RBAC) | Ali — MOD-0018 sahibi | SQ-6 kararı: iki geri alma kapısı iptal kaydı yazar ve önce-yaz yola geçer. Kapsam dışı kalan izin daraltan yollar (rol silme, yetkilendirme eşitlemesi, izin kataloğundan silme) FU-J. Bekleyen listede değil (CT · Destek, 2026-12-15) | DL-1 |
| İzin kataloğu: `auth.user-sessions.read` / `.revoke` satırları, `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs` (`Keys` `:124-125`), izin tohumu | Ali — MOD-0018 sahibi (`auth.*` ad alanı) | SQ-16 kararı: iki anahtar yalnız elle verilir; katalog satırı MOD-0018 kapsamındadır, MOD-0018 paketine satır | DL-4 (yalnız yönetici uçları yazılırsa) |
| `gateway/Diten.ApiGateway/**` (yeni iptal denetimi + yoklayıcı; gerekirse `TenantResolutionMiddleware.cs` kamu listesi) | MOD-0032 (Gateway) sahibi / `integration-agent` | Gateway'e yeni dış bağımlılık (Auth iç akışı) ve istek başına iptal denetimi. **XMC-001 izni — sahip kararı 2026-12-15**: Gateway kodu ve `gateway/Diten.ApiGateway.Tests` | DL-2 (DL-3'te yalnız kamu listesi gerekirse) |
| `gateway/Diten.ApiGateway/ocelot.json` | yalnız `integration-agent` (AGENTS.md §4) | **kapsam dışı**; DL-2 rota değişikliği gerektirirse ayrı bir `integration-agent` adımı açılır (Bölüm 15) | — |
| `frontend/Diten.Web/**` (Account, Profile; isteğe bağlı `Filters/ShellAccessFilter.cs`) | Web / Account ve Profil ekran sahibi | DL-3 sayfaları, DL-4 Profil bölümü, isteğe bağlı kabuk denetimi (SQ-19). **XMC-001 izni — sahip kararı 2026-12-15**: Account ve Profil sayfaları + 7 dil RESX | DL-2 (ops.), DL-3, DL-4 |
| `services/Diten.Building.Blocks/**` | ortak yapı taşı sahibi — TBD | yalnız SQ-3 "her serviste" seçilirse; öneri bu paketin dışı (FU-A) | — |
| `tests/architecture/audit-ledger/Diten.AuthService.md` + `AuditTrailStandardTests.cs` + `CT-DECISIONS.md` | Control Tower (defter kararı); merkezi denetim tarafı audit-owner (MOD-0021) | yeni iz; borç listelerinin küçülmesi (Bölüm 21, SQ-7) | DL-1, DL-3, DL-4 |

### 0.4 Kapı soruları ve kapanış ölçütü

| Kapı | Kapanması gereken | Not |
|---|---|---|
| S0 (DL-1 öncesi) | SQ-7 kararının `CT-DECISIONS.md` defter satırı; CT-APR-01 onay satırı | S0 soruları kapandı (Bölüm 0.7); kayıt öneri `docs/records/decisions/2026-12/mod0360-fu02-owner-decisions-01.md` |
| DL-2 başı | DL-1 main'de | XMC-001 Gateway izni verildi (2026-12-15); SQ-3, SQ-4, SQ-26, SQ-19 kapandı |
| DL-3 başı | DL-1 main'de; DL-2'yi beklemez | XMC-001 Web izni verildi (2026-12-15); SQ-8 … SQ-13, SQ-28 kapandı |
| DL-4 başı | DL-1 main'de | XMC-001 Web izni verildi (2026-12-15); SQ-14 … SQ-17, SQ-23, SQ-27 kapandı |
| DL-5 başı (r7) | DL-1 main'de (PR #574 merge); onaylanan sürümün (CT-APR-01 satırındaki sha256) onay satırı main'de; SQ-29 sahip kararı | canlıya geçişten önce; DL-2 / DL-3 / DL-4'ü beklemez (Bölüm 22) |
| her zaman | — | SQ-2 kapandı (sahip kararı 2026-12-15); canlı ayarı Beste uygular |

### 0.5 r1 inceleme kapanışı

Kaynak: r1 (sha256 `6419b86e…`) bağımsız CT-APR-02 incelemesi, sonuç KOŞULLU (kayıt CT çalışma alanında; kalıcı kopyası
`docs/records/reviews/MOD-0360-FU02/` altına inceleme satırıyla yazılır). CT, F-1'i `RefreshTokenCommandHandler.cs:68-79`
üzerinde ayrıca ölçtü. Bulgular bu sürümde yeniden ölçüldü.

| F-n | nasıl kapandı | pakette yeri |
|---|---|---|
| F-1 (engelleyici) | Kabul ve genişletildi: yeni nedenler (`deactivated`, `deleted`, `password-reset`, `user-revoked`, `user-revoked-all`, `admin-revoked`) "hırsızlık sinyali olmayan" kümeye girer; kapılar anahtarları **nedenle** iptal eder (bugün `RevokeAllByUserAsync` neden yazmıyor, `RefreshTokenRepository.cs:52-63` — r1'in görmediği ek açık: yeniden etkinleştirilen kullanıcının yeni oturumu eski cihazın yenilemesiyle düşer). Ölçüt + sabotaj | AC-33, AC-26, Bölüm 5 DL-1, Bölüm 13, Bölüm 17 |
| F-2 (engelleyici) | Kabul: `Sequence` imleci kaldırıldı. Görünürlük sözleşmesi: artımlı yoklama `CreatedAtUtc ≥ son görülen − örtüşme penceresi (120 sn)` + `Id` ile tekilleştirme + periyodik tam yeniden yükleme (5 dk, süresi dolmamış bütün kayıtlar). Ölçüt + iki sabotaj | Bölüm 4, Bölüm 8, AC-6, AC-7, AC-37, Bölüm 17 |
| F-3 (orta) | Kabul: `IssuedSessionGuard` üretimden sonra hesabın aktif ve silinmemiş olduğunu **ve** eşleşen (kullanıcı ya da oturum düzeyi) iptal kaydı olmadığını da denetler; kapatma sırası açılış kaydı → kullanıcı yazımı → anahtar iptali → kapanış kaydı → ikinci anahtar taraması (r2 incelemesi R2-1, R2-3 ile tamamlandı, Bölüm 0.6). `ForcedChangeTenantPasswordCommandHandler` bugün korumayı çağırmıyor — kapsama alındı | AC-34, AC-2, Bölüm 5 DL-1, Bölüm 19 |
| F-4 (orta) | Kabul: "aynı Mongo işlemi" iddiası geri çekildi. Auth K2 yolu önce-yaz kalıbıdır (AUD-001 §4.4): deneme satırı → iptal kaydı → kullanıcı yazımı → anahtar iptali → sonuç satırı; arıza her adımda güvenli yöne düşer. İşlem (oturumlu yazım) seçeneği SQ-22'de; `UserRepository`, `RefreshTokenRepository` Repo Scope'a eklendi | SQ-22, AC-2, AC-10, Bölüm 5, Bölüm 21 |
| F-5 (orta) | Kabul: toplu kapatma, sonlanan her oturum için oturum düzeyi iptal kaydı yazar; `sid` taşımayan jetonla `includeCurrent=false` 409 `AUTH_SESSION_CURRENT_UNKNOWN` (SQ-27) | AC-27, SQ-27, Bölüm 12, Bölüm 13 |
| F-6 (orta) | Kabul: `User`'a `PasswordResetLinkKind` alanı (yalnız ekleme; `SetPasswordResetToken`'a varsayılanlı parametre, mevcut çağıranlar değişmez, `ClearPasswordChangeRequirement` alanı da temizler). Bölüm 3 "ek alan yok" cümlesi düzeltildi | Bölüm 3, 4, AC-18, SQ-12 |
| F-7 (orta) | Kabul: kendi-servis gönderimi kiracı kimliğini ve dili açık parametreyle alır (istek kapsamına bakmaz); dil sırası mevcut kurala hizalandı (kullanıcı → kiracı → en, `UserLanguages.ForRecipient`) | AC-21, AC-41, SQ-9, SQ-13, Bölüm 5 DL-3 |
| F-8 (orta) | Kabul ve ölçüldü: `TenantAuthController.cs:145-154` ve `AuthController.cs:191` `X-Forwarded-For`'un ilk değerini koşulsuz alıyor; `ClientAddressResolver` (`:1-30`, `:85-122`) yalnız güvenilir vekilde başlığa bakıyor. Öneri: yeni oturumlarda IP `ClientAddressResolver`'dan; cihaz etiketi ve IP metin olarak kodlanıp çizilir; saklama ve gerekçe SQ-14 | SQ-14, AC-25, AC-29, Bölüm 5 DL-4 |
| F-9 (orta) | Kabul: mevcut olay adları (`user_deactivated`, `user_activated`, `user_updated`, `user_deleted`, `UserAuditEvents.cs:19-24`) ve yol b kaydı **değişmez**; yeni iz yalnız ek olay `auth.user.sessions-revoked` yazar. Çift yazım sorusu audit-owner'a (SQ-7) | Bölüm 21, SQ-7 |
| F-10 (orta) | Kabul: okuma ucu `GET /api/users/{id}/access-history` Owned Objects, Repo Scope ve zorunlu ölçüte (kiracı 404, izin 403, sabotaj) yazıldı | Bölüm 3, 5, AC-35 |
| F-11 (orta) | Dört konu seçenek + öneri + gerekçeyle soru oldu: (a) normal çıkış → SQ-23; (b) K2 güvenlik eylemini engeller → SQ-24; (c) TTL fiziksel silme → SQ-25; (d) soğuk başlangıç → SQ-26 + AC-38 | Bölüm 23, AC-38, AC-42 |
| F-12 (orta) | Dilimler yeniden kuruldu: DL-1 Auth çekirdeği (tek sahip), DL-2 Gateway denetimi (tek sahip), DL-3 şifremi unuttum — DL-1 main'de olunca başlar, DL-2'yi beklemez (r2 incelemesi R2-5 ile düzeltildi); DL-4 oturumlarım. Gerekçe Bölüm 22 | Teslim dilimleri, Bölüm 22, Dilim eşlemesi |
| F-13 (düşük) | Kabul: ölçüt N = 1 000 000 kayıtta ve sabotajın kırmızı koşusu kayda geçer; kırmızı vermezse ölçüt bekçi sayılmaz | AC-12, Bölüm 17 |
| F-14 (düşük) | Kabul: testte sahte gönderici en az 200 ms gecikir | AC-16, Bölüm 17 |
| F-15 (düşük) | Kabul: AC-6 401'e hizalandı (403 yok); ortak iç anahtarın riski ve **ayrı akış anahtarı** önerisi SQ-5'te | AC-6, SQ-5 |
| F-16 (düşük) | Kabul: `revoke` Tier 3 eyleminin kaydı `auth.*` ad alanı sahibi MOD-0018'in kararıdır; SQ-16'ya eklendi | Bölüm 3, 14, SQ-16 |
| F-17 (düşük) | Bilinçli kabul: karşılaştırma tam saniyede (`iat < ceil(NotBeforeUtc)` → ret; tam saniyeli `iat` için `iat < NotBeforeUtc` ile eşdeğer — davranış değişmedi, belgelendi); iptalle aynı saniyede sonra üretilen jetonun reddi bilinçli kabul | Bölüm 4, AC-36 |
| F-18 (düşük) | Kabul: `/api/auth/refresh-token` ve `/api/auth/logout` Gateway iptal denetiminden muaf (karar Auth'ta); başlıkta ya da çerezde iptal edilmiş jeton taşısalar da | AC-39, AC-11 |
| F-19 (düşük) | Kabul: yeni POST vekilleri yalnız JSON kabul eder, aksi 415 (emsal `ProfileController.cs:115-119`) | AC-29 |
| F-20 (düşük) | Düzeltildi: Web'de doğrulama `Program.cs:244-254` parametreleri + `Services/Auth/TokenBridge.cs:126`, `:215` + `ShellAccessFilter.cs` (`AddJwtBearer` yok); kiracı yenileme ömrü `RefreshTokenLifetimeDays`, Platform varsayılanı 14 gün (`TenantLoginSettings.cs:23`); Gateway test projesi `gateway/Diten.ApiGateway.Tests`. Kısmi itiraz: `Controllers/Internal/` klasörü **var** (`InternalServiceIdentityTokensController.cs`), ama iç denetleyicilerin çoğu `Controllers/` kökünde — yeni denetleyici köke yazılır | Bölüm 5, 19, SQ-1 |
| F-21 (düşük) | Kabul, tasarımla kapandı: denetim satırı yalnız **eşleşen** hesapta yazılır (iş yazımı yalnız orada); yazılamazsa yanıt yine aynı 202, e-posta gitmez. Eşleşmeyen istek kayıt üretmez → hacim sorunu yok. `authAuditLogs`'ta TTL yok (`MongoDbIndexConfigurations.cs:86-96`) | AC-22, Bölüm 21 |
| F-22 (düşük) | Kabul: SQ-18 ve SQ-21 seçenek listesiyle yeniden yazıldı; SQ-3'e ölçülen istisnalar (Web'in Platform 5057'ye 404/405'te doğrudan geri düşüşü `PlatformCatalogProxyController.cs:91-107`; servis portlarına iç ağdan doğrudan erişim) yazıldı | SQ-3, SQ-18, SQ-21 |
| Bilgi 1 | Kiracı askıya alma Auth'a ulaşmıyor → kapsam dışı + FU-H | Bölüm 2, 20 |
| Bilgi 2 | Adres başına 5/15 dk sınırının "kurbanın şifremi unuttumunu kapatma" ödünleşimi sahibe soru oldu (r2 incelemesi R2-6) | Bölüm 8, SQ-28 |
| Bilgi 3 | Oturum başlangıcı için `RefreshToken.SessionStartedAtUtc` (FU01 DL-2 ile aynı alan; hangisi önce gelirse yazar) | Bölüm 4, AC-25 |

### 0.6 r2 inceleme kapanışı

Kaynak: r2 (sha256 `b03ca9df…`) bağımsız CT-APR-02 incelemesi, sonuç KOŞULLU (0 kritik, 0 engelleyici, 2 orta, 7 düşük; kayıt CT
çalışma alanında, kalıcı kopyası `docs/records/reviews/MOD-0360-FU02/` altına). r1'den kısmen kalan F-2, F-3, F-12 sırasıyla
R2-2, R2-3 (ve R2-1), R2-5 ile kapanır. Kod yeniden ölçüldü (HEAD `20d732b1b`): `RefreshTokenCommandHandler.cs:219-259`
(erişim jetonu `TryRotateAsync`'ten önce üretilir), `RefreshTokenRepository.cs:78-108`, `IUserRepository.cs:93-108`.

| R2-n | nasıl kapandı | yer |
|---|---|---|
| R2-1 (orta) | Kabul: koruma, yazılan anahtarın `SessionId`'sine ait **oturum düzeyi** kaydı da denetler; koşul "eşleşen kaydın `NotBeforeUtc`'si ≥ işleyici başlangıcı − 5 sn" (Auth örnekleri arası saat payı). İptal akışı anahtar iptalinden sonra kapanış kaydı ve ikinci anahtar taraması yazar. `TryRotateAsync` ile `CreateAsync` arasına düşen oturum iptali için test kancalı ölçüt + sabotaj | Bölüm 5 DL-1, Bölüm 13, Bölüm 19, AC-43, Bölüm 17 |
| R2-2 (orta) | Kabul: akış `(createdAtUtc, id)` bileşik imleçle (`after=`) artan sırada sayfalanır; yoklayıcı son sayfaya kadar döngüyle okur; tam yükleme bütün sayfalar gelmeden kümeyi değiştirmez (atomik değiş tokuş). İki ölçüt + üç sabotaj | Bölüm 3, Bölüm 8, Bölüm 12, AC-6, AC-44, AC-45, Bölüm 17 |
| R2-3 (düşük) | Kabul: "iki pencere de kapanır" iddiası düzeltildi. Kapanış kaydı (anahtar iptalinden sonra yeni `NotBeforeUtc`) V < R < C < U sırasında verilen erişim jetonunu Gateway'de düşürür, anahtar iptali anahtarı sonlandırır; ikinci tarama kapanış kaydından önce yazılmış kaçak anahtarı yakalar. AC-34'e üçüncü sıra ve sabotajı | AC-34, Bölüm 19, Bölüm 21 |
| R2-4 (düşük) | Kabul: AC-36'ya sınır vektörü (`NotBeforeUtc = T.000`, `iat = T` → geçer); yeşil kalan "milisaniye karşılaştırması" sabotajı çıkarıldı, yerine `<` → `<=` ve `ceil` → `floor` (ikisi de bir vektörü kırmızıya çevirir); 0.5 F-17 "bilinçli kabul" | AC-36, Bölüm 17, Bölüm 0.5 |
| R2-5 (düşük) | Kabul: DL-3 kapısı "DL-1 main'de" oldu; işletilemeyen "iki yapı taşı" cümlesi kaldırıldı. DL-3 DL-2'yi beklemez — T2, T1'in Gateway işiyle paralel ilerler | Bölüm 0.4, Bölüm 22, Teslim dilimleri |
| R2-6 (düşük) | Kabul: SQ-2 Bölüm 23'te seçenek + öneri + gerekçeyle; SQ-15'e gerekçe; Bölüm 8 hız sınırı ödünleşimi yeni SQ-28 | Bölüm 8, Bölüm 23 |
| R2-7 (düşük) | Kabul ve ölçüldü: `UserWriteCondition` (`IUserRepository.cs:96-104`) bağlantı türünü ifade edemez, `PasswordResetTokenHash = null` "denetlenmez" demektir. Yeni koşul alanı (`ExpectedResetLink`: okunan karma + tür, "boş" dahil) Repo Scope'a eklendi; AC-18'e yarış vakası + sabotaj | Bölüm 5 DL-3, AC-18, Bölüm 17 |
| R2-8 (düşük) | Kabul: kullanımda deneme satırı yazılamazsa 503, parola ve bağlantı değişmez; aynı kapı davet kabulünü de taşıdığı için davet kabulü de 503 olur (görünür davranış değişikliği, SQ-24 kapsamında) | Bölüm 13 DL-3, AC-22, Bölüm 21, SQ-24 |
| R2-9 (düşük) | Düzeltildi: `SignInTiming` iş eşitleme emsalidir, sayısal bant taşımaz; 50 ms eşiği bu paketin önerisidir | SQ-13 |
| Bilgi 1 | Var olan `RevokeLiveSessionsAsync(userId, tenantId, reason)` (`RefreshTokenRepository.cs:94-108`) kullanılır; nedenle kullanıcı düzeyi iptal için yeni üye gerekmez | Bölüm 3, Bölüm 5 |
| Bilgi 2 | `RevokeRoleCommandHandler.cs:81`, `RevokePermissionCommandHandler.cs:100` nedensiz iptal eder → aynı "yeni oturum düşer" sorunu; SQ-6'ya eklendi | SQ-6 |

### 0.7 r3 son bakış kapanışı ve kararlar

Kaynak: r3 (sha256 `9edcc30e…`) son bakış, sonuç KOŞULLU (0 kritik, 0 engelleyici, 1 orta, 1 düşük). Kod yeniden ölçüldü (HEAD
`20d732b1b`): `LoginCommandHandler.cs:250-253` (koruma reddi bugün `tenant_login_session_revoked_by_reset` satırı ve `null`),
`AuthRefusalCodes.cs:48`, Web `SharedResource.en.resx:600` (`Auth.Error.SessionEnded`), `AdminPasswordReset.cs:45`, `:101-114`
(kullanılamaz karma + `admin-reset` nedeni), `RevokeRoleCommandHandler.cs:72`, `:81`, `RevokePermissionCommandHandler.cs:81`, `:96-100`.

| R3-n | nasıl kapandı | yer |
|---|---|---|
| R3-1 (orta) | AC-34 dört vektöre yeniden yazıldı: (1) okuma açılış kaydından önce, kapatma akışı kullanıcı yazımından önce bekletilir → yalnız kayıt denetimi yakalar; (2) açılış kaydı sahte saatle işleyici başlangıcından 6 sn önce, kullanıcı yazımı korumadan önce → yalnız aktiflik denetimi yakalar; (3) açılış kaydı 6 sn önce, koruma kullanıcı yazımından önce → yalnız kapanış kaydı erişim jetonunu düşürür; (4) kullanıcı yazımsız kayıt, açılış 6 sn önce, yeni anahtar anahtar iptali ile kapanış kaydı arasında → yalnız ikinci tarama yakalar. Her sabotaj tek bir vektörü kırmızıya çevirir | AC-34, Bölüm 17 |
| R3-2 (düşük) | Koruma `password-reset`, `password-changed`, `admin-reset` nedenli kayıtları yok sayar; o yarışı parola karması denetimi kapatır (`IssuedSessionGuard.cs:24-28`). Sıfırlama ya da davet kabulünden hemen sonraki giriş reddedilmez. Öteki nedenler için 5 sn içindeki giriş 401 `AUTH_SESSION_ENDED`; Web giriş sayfası 7 dilde yeni `Auth.Error.SessionEndedRetry` metnini gösterir (r6: `password-changed` kayıt nedeni değildir, AC-46) | Bölüm 5 DL-1, Bölüm 13, Bölüm 19, AC-46, AC-47 |
| Bilgi 1 | Koruma yenilemeyi reddettiğinde döndürülen eski anahtarın `rotated` nedeni kaydın nedeniyle yeniden yazılır; o anahtarın yeniden sunulması hırsızlık dalına düşmez | Bölüm 5 DL-1, AC-43 |
| Bilgi 2 | AC-6 alan denetimi kayıt düzeyinde; zarf ayrıca `nextAfter` taşır | AC-6, Bölüm 17 |

**CT teknik kararları (CT · Destek, 2026-12-15; sahip kararı değildir).** Önerilen seçenek aynen kabul edildi.

| SQ | karar |
|---|---|
| SQ-1 | (c) Gateway'de istek başına iptal denetimi + kısa erişim jetonu ömrü; hedef ≤ 30 sn |
| SQ-3 | (a) red yalnız Gateway'de; servislerde denetim FU-A |
| SQ-4 | (a) akış bozulursa son bilinen kümeyle devam + uyarı + "degraded" |
| SQ-5 | (b) ayrı akış anahtarı `TokenRevocationFeed:ApiKey` |
| SQ-7 | (a) yeni yol c izi + okuma ucu; audit-owner Ali; mevcut `user_*` olayları kalır |
| SQ-8 | bağlantı, 60 dk, tek kullanım |
| SQ-9 | Auth'un kiracı SMTP hizmeti; kiracı ve dil parametreyle |
| SQ-10 | v1 telefonun tarayıcısında Web sayfası; derin bağlantı FU-B |
| SQ-11 | kiracı girişteki kaynaktan |
| SQ-12 | bekleyen davet / yönetici bağlantısına dokunulmaz + `PasswordResetLinkKind` |
| SQ-13 | e-posta istek dışında + sabit en kısa yanıt; fark ≤ 50 ms |
| SQ-15 | iki eylem: "diğerlerini kapat" (varsayılan) ve "bu cihaz dahil" |
| SQ-18 | tedarikçi yalnız DL-1/DL-2 mekanizmasında; DL-3 ve DL-4 dışı |
| SQ-19 | v1 401 → yenileme → giriş; Web kabuğu denetimi isteğe bağlı |
| SQ-20 | kimlik MOD-0360-FU02 |
| SQ-22 | sıralı önce-yaz + güvenli yönde telafi; Mongo işlemi yok |
| SQ-23 | çıkış oturum düzeyi `logout` kaydı yazar; `LogoutCommand` önce-yaz yola geçer |
| SQ-26 | soğuk başlangıçta en çok 30 sn bekle, sonra "degraded" |
| SQ-27 | `sid`'siz jetonla "diğerlerini kapat" → 409 `AUTH_SESSION_CURRENT_UNKNOWN` |
| SQ-28 | istemci + adres kovası, aşımda 429; kilitleme ödünleşimi kabul |

**Sahip kararları (Ali, CT · Destek aktardı, 2026-12-15).** Commit ya da onay satırı izni değildir.

| SQ | karar |
|---|---|
| SQ-2 | AZ/GMG kiracılarında `SessionTimeoutMinutes = 15`; kod yok; canlı ayarı Beste uygular |
| SQ-6 | iptal kaydı yazan olaylar: kapatma, silme, bağlantı kullanımı, yönetici sıfırlaması, rol geri alma, izin geri alma (kendi parola değişimi listede yok) |
| SQ-14 | cihaz etiketi, maskeli IP (IPv4 `85.105.x.x`), giriş ve son kullanım tarihi; oturum bitince silinir |
| SQ-16 | yönetici başka kullanıcının oturumlarını yalnız ayrı izinle görür / kapatır (`auth.user-sessions.read` / `.revoke`); izinler yalnız elle verilir |
| SQ-17 | kendi-oturum uçları `[Authorize]` ile yetinir (Çekirdek 3 adlı istisnası); yalnız çağıranın `userId` + `tenantId`'si |
| SQ-21 | sahip Ali; onaylayan Beste (bestepullukcu-alt); yazan hesap GMG-ERP; risk HIGH (Ali önce kendisi onaylamak istedi, yazan hesap engeli üzerine «Beste onaylasın») |
| SQ-24 | K2 aynen: denetim kaydı yazılamazsa güvenlik eylemi 503 ile durur, davet kabulü dahil |
| SQ-25 | iptal listesi kayıtları 24 saat sonra TTL ile fiziksel silinir (Çekirdek 2 adlı istisnası); denetim izi silinmez |

| XMC-001 | «Evet, değişsin»: Gateway kodu ve testleri (DL-2; `ocelot.json` hariç, yalnız `integration-agent`); Web Account ve Profil sayfaları + 7 dil RESX (DL-3 / DL-4) |

**Bekleyen sahip kararı yok.** Bütün SQ'lar kapandı; açık kapı yalnız CT-APR-01 onay satırı ve SQ-7'nin defter satırıdır.

### 0.8 r4 dar kontrol kapanışı

Kaynak: r4 (sha256 `10843a24…`) dar kontrol, sonuç KOŞULLU (0 kritik, 0 engelleyici, 0 orta, 5 düşük). Kod yeniden ölçüldü (HEAD
`20d732b1b`): `RevokePermissionCommandHandler.cs:63-66` (izin yoksa erken 204), `:81`, `:96-101`; `RevokeRoleCommandHandler.cs:72`, `:81`;
`AdminPasswordReset.cs:109-114`; `RefreshTokenCommandHandler.cs:126` (parola parmak izi); `RefreshTokenRepository.cs:42-108`.

| R4-n | nasıl | yer |
|---|---|---|
| R4-1 (düşük) | AC-34 vektör (2)'ye iki sıra koşulu yazıldı: okuma kullanıcı yazımından önce; kapatma akışı kullanıcı yazımından sonra çağrı bitene kadar bekletilir. Böylece yalnız aktiflik denetimi yakalar ve iki sabotaj (aktiflik kaldırılır; `ForcedChangeTenantPassword` korumayı çağırmaz) kırmızı verir. Bilgi notu 1: vektör (3)'te kapanış kaydından önce sahte saat ≥ 1 ms ilerletilir (tam saniyede donuk saat doğru kodu kırmızıya çevirirdi) | AC-34, Bölüm 17 |
| R4-2 (düşük) | SQ-6 kapıları ve yönetici sıfırlaması üç kapının sırasını uygular: açılış kayıtları (izin geri almada görünür her sahip için, sıfırlamada hedef için) iş yazımından (`RevokeRoleCommandHandler.cs:72`, `RevokePermissionCommandHandler.cs:81`, `AdminPasswordReset.cs:109`) önce; biri yazılamazsa 503, atama / izin / parola değişmez; sonra iş yazımı → nedenle anahtar iptali → kapanış kaydı → ikinci tarama. Yeniden deneme yolu koda göre: izin silindikten sonra aynı komut `:65-66`'da erken 204 döner ve sahipleri yeniden işlemez — bu güvenlidir, çünkü açılış kayıtları bütün sahipler için iş yazımından önce yazılmıştır (eski erişim jetonları Gateway'de düşer) ve kalan anahtarlar yalnız daraltılmış izinle jeton üretir. Yönetici sıfırlamasında kalan anahtarı parola parmak izi reddeder (`RefreshTokenCommandHandler.cs:126`). AC-13'e vaka + sabotaj | Bölüm 5 DL-1, Bölüm 13, AC-13, Bölüm 17 |
| R4-3 (düşük) | AC-48'in boşaltması DL-4 Repo Scope'a yazıldı: mevcut iptal üyeleri (`RevokeAsync` `:42-49`, `RevokeAllByUserAsync`, `RevokeIfLiveAsync`, `RevokeLiveSessionsAsync`) sonlandırdıkları satırın `SessionId`'sine ait bütün satırlarda (döndürülmüşler dahil) `CreatedByIp`, `RevokedByIp`, `UserAgent`'ı boşaltır; böylece kendi parola değişimi ve hırsızlık dalı da kapsanır; çıkış varlık güncellemesiyle iptal ettiği için (`LogoutCommandHandler.cs:62-63`) boşaltma orada yapılır. Platform hesabı satırları hariç (Bölüm 6 korunur). DL-1'deki "yalnız ekleme" etiketi düzeltildi. Bilgi notu 4: MFA meydan okumasındaki kısa ömürlü IP / UA kopyası AC-48'e yazıldı | Bölüm 5 DL-1 / DL-4, AC-48 |
| R4-4 (düşük) | AC-47 DL-3'e taşındı: giriş sayfası, `AuthGateway.cs` ve `SharedResource` RESX DL-3'ün Web kapsamındadır. Sabotaj koda göre düzeltildi: bugün eşleme genel `Auth.Error.SessionEnded`'e gider (`AuthGateway.cs:39`) | AC-47, Bölüm 17, Dilim eşlemesi |
| R4-5 (düşük) | `RefreshToken.ClientAddressSource` (yalnız ekleme): IP'yi `ClientAddressResolver`'dan alan yeni oturumlar `resolver` yazar, döndürmede taşınır; işareti olmayan satırın IP'si listede boş döner. `SessionStartedAtUtc` ayırt edici sayılmaz | Bölüm 3, Bölüm 4, AC-25, Bölüm 17 |
| Bilgi 2 | AC-34 vektör (4) ve AC-46'nın DL-4 nedenleri (`user-revoked-all`, `admin-revoked`) DL-1 testinde yazıcı doğrudan sürülerek üretilir | Bölüm 17 |
| Bilgi 3 | TTL testleri yoklamalı ve paylı: en çok 120 sn | AC-48, AC-50 |
| Bilgi 5 | Parola karması reddinde döndürülen eski anahtarın `rotated` nedeni bugünkü gibi kalır (`IssuedSessionGuard.cs:32`); nedenin yeniden yazılması yalnız kayıt dalındadır — bilinen dar pencere | Bölüm 19 |

### 0.9 r7 değişikliği — DL-5 döndürme sonrası hata telafisi (sahip kararı 03)

Kaynak: PR #574'ün (DL-1, uç `9283c3e04`, main'de değil) ikinci onaylayanının güvenlik notu; sahip kararı 03
(`docs/records/decisions/2026-12/mod0360-fu02-owner-decisions-03.md`, «Evet, dilim eklensin», CT · Destek aktardı, 2026-12-25). Bu bölümdeki
bütün satır atıfları **`9283c3e04`'te** okunarak ölçüldü (salt okunur; test koşulmadı); main'de bu kod yoktur.

**Kusur zinciri (`9283c3e04`'te).** `RefreshTokenCommandHandler.cs:282` `TryRotateAsync` sunulan anahtarı koşullu olarak `RevokedAt = now`,
`RevokedReason = "rotated"`, `ReplacedByTokenHash = yeni karma` yapar (`RefreshTokenRepository.cs:78-92`, neden `:87`). Ardından `:288-331`
bölgesinde hata fırlatabilen çağrılar vardır: `:290` / `:319` yoklama (üretimde `NoSessionRevocationProbe`, etkisiz), `:306`
`_refreshTokenRepository.CreateAsync` (BL-529'dan beri), `:311` platform koruması (`IssuedSessionGuard.cs:23-42@9283c3e04`, kullanıcı okuması `:32`),
`:320` kiracı koruması (`IssuedSessionGuard.cs:56-88@9283c3e04`: kullanıcı yeniden okuması `:96` — BL-529'dan beri; `FindBlockingAsync` `:112`, ret
dalında `RevokeIfLiveAsync` `:72`, `GetByTokenAsync` `:79`, `UpdateAsync` `:83` — FU02 DL-1 ile yeni). Yakalama yoktur → 500; yeni anahtar
istemciye ulaşmaz; istemci eski anahtarla yeniden dener → `:80` dalı: `IsNotTheft("rotated")` false (`SessionRevocationReasons.cs:64-67@9283c3e04`,
`:74`) → `:92` `RevokeAllByUserAsync` → kullanıcının bütün oturumları kapanır ("Security violation detected", `:93`). İki aktör de aynı
`:87-93` dalına düşer.

| Karar | İçerik | Yer |
|---|---|---|
| Kapsam (sahip kararı 03) | Yalnız A seçeneği: `:282` başarılı olduktan sonraki bölüm telafiyle sarılır; eski anahtarın nedeni koşullu, atomik yazımla `rotation-incomplete` olur, yeni anahtar kapatılır, istek 503 döner; yeniden deneme 401 `AUTH_SESSION_ENDED`, öbür oturumlara dokunulmaz | Bölüm 1, 5, 13, 16 (AC-51…AC-56) |
| B seçilmedi | Döndürmeyi geri almak (`RevokedAt = null`) iptal edilmiş bir anahtarı yeniden canlandırır; araya giren bir taramanın (yönetici sıfırlaması, kapatma) iptalini silebilir — BL-529 FIX2'nin döndürmeyi koşullu yapma nedeni tam budur (`RefreshTokenCommandHandler.cs:279-281`) | — |
| C seçilmedi | Döndürülmüş anahtarın bir süre yeniden kullanımına pay vermek, çalınmış anahtar tespitini her yenilemede zayıflatır; kusur yalnız hata yolunda, çare de yalnız orada | — |
| Neden adı (CT teknik kararı) | `rotation-incomplete`: `SessionRevocationReasons`'a sabit, `NotTheft`'e girer; `Recorded` ve `CoveredByPasswordCheck`'e girmez (iptal kaydı nedeni değildir; `TokenRevocation` yazılmaz, Gateway akışı etkilenmez) | Bölüm 5 DL-5, AC-52 |
| Yazım biçimi (CT teknik kararı) | Yeni koşullu üye `TryMarkRotationIncompleteAsync`: tek `UpdateOne`, filtre `Id == rotatedTokenId` VE `TenantId == tenantId` VE `IsDeleted == false` VE `RevokedReason == "rotated"` VE `ReplacedByTokenHash == replacedByTokenHash` (bu isteğin yeni karması; Bölüm 5 DL-5 ve AC-53 ile birebir, r7.2); bütün belge yazımı yok (BL-529 FIX2 / FIX3 ilkesi). Başka bir yazım nedeni değiştirmişse dokunmaz | Bölüm 5 DL-5, AC-53 |
| 503 biçimi (CT teknik kararı) | Mevcut 503 biçimi: `PlatformAdministratorRecordAnswer.UnavailableMessage` (`IPlatformAdministratorStatusClient.cs:67`) + `errorCodes` `AUTH_LOGIN_UNAVAILABLE` (`AuthRefusalCodes.cs:30`), emsal `PlatformLoginCommandHandler.cs:84`. Yeni hata kodu yok → yeni RESX anahtarı yok; gövdede kişisel veri yok | AC-51 |
| İstemci iptali (CT teknik kararı) | Telafi istemci iptalinde de yapılır (yeni anahtar istemciye ulaşmadı): telafi istek belirtecini kullanmaz, sonra işleyici `OperationCanceledException`'ı yeniden fırlatır (işleyici düzeyi; MediatR hattında `ExceptionHandlingBehavior` bunu bugünkü gibi 500'e çevirir — r7.1, F-1) | Bölüm 13, AC-56 |
| İki aktör (CT teknik kararı) | Kiracı ve platform yenilemesi; platform korumasının kuralı değişmez, yalnız telafi eklenir — Bölüm 5 DL-1'deki "platform çağıranları değişmez" cümlesine DL-5 için açık istisna | Bölüm 5 DL-5, 6, AC-55 |
| Denetim (CT teknik kararı) | Yeni denetim olayı yok; yalnız yapılandırılmış uyarı kaydı. `RefreshTokenCommand` `## Bilinen borç`'ta kalır | Bölüm 21 |
| Yazıcı envanteri | Yeni yazıcısız yol ölçülemedi; kayıt 02 elle düzeltmeyi yalnız DL-1 için verdi → SQ-29 (açık, sahip kararı) | Bölüm 5 DL-5, 23 |
| Bilgi notu (ikinci onaylayan) | Canlıya geçerken bütün Auth örnekleri birlikte güncellenir; `PlatformService:InternalApiKey` tanımlı olmalıdır | Bölüm 8 |

**Kapsam dışı gözlem (DL-5 değiştirmez):** ret dalındaki neden yeniden yazımı (`IssuedSessionGuard.cs:82-83@9283c3e04`) bütün belge yazımıdır
(`UpdateAsync` → `ReplaceOneAsync`, `RefreshTokenRepository.cs:37-40`); DL-1'in içeriğidir, CT'ye ayrı bulgu olarak bildirilir.

**r7 inceleme kapanışı (r7.1).** Kaynak: r7 (sha256 `283f19d1…`, commit `dd541db32`) bağımsız incelemesi, sonuç KOŞULLU (0 engel, 1 orta,
7 düşük): `docs/records/reviews/MOD-0360-FU02/2026-12-25-283f19d1.md` (commit `a3119d2d8`). CT teknik kararlarıyla kapandı; yeni AC yok.
Kod yeniden ölçüldü (`9283c3e04`'te): `ExceptionHandlingBehavior.cs:63-73@9283c3e04`, `Application/DependencyInjection.cs:26`,
`SessionRevocationTestHost.cs:161-173`, `Testing/FakePlatformEdge.cs:117`, `Audit/PlatformAuditForwarderLoggingTests.cs:24`.

| Bulgu | Nasıl kapandı | r7.1 satırı |
|---|---|---|
| F-1 (ORTA) | AC-56'nın ölçüm noktası işleyici düzeyi: test işleyiciyi DI'dan doğrudan çözer, iptal edilmiş belirteçle çağırır; OCE fırlar ve telafi yapılmıştır. "Bugünkü iptal davranışı" cümlesi düzeltildi: MediatR hattında `ExceptionHandlingBehavior` OCE'yi 500'e çevirir (bilgi). Sunucuya belirteçli, doğrudan çözümlü yenileme yardımcısı; S4 bu teste bağlı | :239, :496-500, :540-543, :815-817, :930 (AC-56), :991, :1018 (S4) |
| F-2 (DÜŞÜK) | 503 işleyiciye özel sonuçla taşınır (`GenerateNewTokens` dönüşü işleyici içinde genişler); `IssuedSessionVerdict` genişletilmez, `IssuedSessionGuard.cs` değişmez | :502-506 |
| F-3 (DÜŞÜK) | AC-54'e vektör (1) vakası (yeni anahtar canlı; (a) düşer; (b) yine iptal eder); S8 ((b) silinir → AC-51 (1)(2)) ve S9 ((a)+(b) tek try → AC-54 vektör (1)) | :928 (AC-54), :986 (AC-51 satırı, S8), :989 (AC-54 satırı, S9), :1022-1026 (S8, S9) |
| F-4 (DÜŞÜK) | Sunucuya `CapturingLoggerProvider` kaydı; ortak sunucuyu (koleksiyon fikstürü) değiştirdiği yazıldı | :543-547 |
| F-5 (DÜŞÜK) | Sabotaj → AC eşlemesi test tablosuyla aynı (S4 AC-56, S5 AC-54, S6 AC-55, S7 AC-51); AC-53 filtresi Repo Scope ile birebir (`IsDeleted == false` dahil) | :1018-1021 (S4…S7), :927 (AC-53) |
| F-6 (DÜŞÜK) | DL-4 R4-3 listesine `TryMarkRotationIncompleteAsync`; AC-48 neden listesine ve test satırına `rotation-incomplete`. **r7.1'in DL-4'e tek bilinçli değişikliği budur** (r7.2'de ayrı boşaltma yazımı olarak düzeltildi; r7.3'te tasarım DL-4 başına, FU-M'e taşındı — aşağıdaki iki tablo) | :471 (R4-3), :920 (AC-48), :982 (AC-48 test satırı), :1115-1117 |
| F-7 (DÜŞÜK) | Teslim dilimleri DL-5 satırına Backend File Convention, Authorization Convention, Gateway / API Routing Decision; Bölüm 0.3 Auth satırına DL-5 (yeni izin gerekmez) | :67 (Bölüm 0.3), :1381 (Teslim dilimleri) |
| F-8 (DÜŞÜK) | "DL-1 canlıya DL-5 ile birlikte çıkar" (karar 03); "ya da ondan önce" kaldırıldı | :627-628 (Bölüm 8), :1221 (Bölüm 22) |
| Bilgi (inceleme) | `RevocationFaults` sayacı sıfırlanınca arıza kalıcıdır: AC-52'de ikinci oturumun yenilemesinden önce `Faults.Clear()` gerekir — DL-5 test tasarımı notu | Bölüm 17 AC-52 satırı |

**r7.1 dar kontrol kapanışı (r7.2).** Kaynak: r7.1 (sha256 `1876b47a…`, commit `cfb932f6f`) dar bağımsız kontrolü, sonuç KOŞULLU (0 engel,
1 orta, 2 düşük; r7 bulgularının sekizi kapandı): `docs/records/reviews/MOD-0360-FU02/2026-12-25-1876b47a.md` (commit `effd25d7c`). CT
teknik kararlarıyla kapandı; yeni AC yok.

| Bulgu | Nasıl kapandı | r7.2 satırı |
|---|---|---|
| F-1 (ORTA) | (r7.3: ayrı boşaltma ayrıntısı DL-4 ölçütlerinden çıkarılıp FU-M'e taşındı — aşağıdaki tablo.) R4-3 boşaltması `TryMarkRotationIncompleteAsync`'in neden yazımına girmez; neden yazımı tek belge kalır (AC-53 ve Bölüm 5 DL-5 aynen). DL-4 telafi yolunda koşullu yazım eşleştikten sonra (`true`) `SessionId` + `TenantId` filtreli ayrı boşaltma yazımı ekler; eşleşmezse boşaltmaz. R4-3 ve AC-48'deki "aynı iptal yazımında" kuralına bu yol için açık istisna; Bölüm 5 DL-5'teki "`RevokedByIp` korunur" neden yazımıyla sınırlandı; AC-48 test satırı ve Uygulama Notları buna göre; DL-5 kodu boşaltmayı yazmaz, DL-4'e kadar IP / UA TTL'e kadar kalır (öteki nedenlerle aynı) | :485-491 (R4-3 istisnası), :532-534 (Bölüm 5 DL-5), :939 (AC-48), :1001 (AC-48 test satırı), :1134-1137 (Uygulama Notları), :261 (r7 F-6 satırına not) |
| F-2 (DÜŞÜK) | Bölüm 0.9 karar tablosundaki filtre Repo Scope ve AC-53 ile birebir (`IsDeleted == false` dahil) | :238 |
| F-3 (DÜŞÜK) | Künye ve başlık: DL-1'in kod ve ölçüt içeriği değişmedi, canlıya çıkışı (r7.1 F-8) DL-5'e bağlandı; DL-4'e tek bilinçli değişiklik r7.1 F-6, r7.2'de ayrı boşaltma yazımı olarak düzeltildi | :10 (status_note), :26-30 (başlık) |

**r7.2 dar kontrol kapanışı (r7.3).** Kaynak: r7.2 (sha256 `2e121e40…`, commit `f280be1b4`) dar bağımsız kontrolü, sonuç KOŞULLU (0 engel,
1 orta, 4 düşük): `docs/records/reviews/MOD-0360-FU02/2026-12-25-2e121e40.md` (commit `f6680b6d3`). CT kararı: F-1…F-4'ün kökü DL-4'ün
tasarlanmamış boşaltma yazımını bu pakette ayrıntılandırmaktır; ayrıntı DL-4 ölçütlerinden çıkarılıp Bölüm 20 FU-M'e taşındı. Yeni AC yok.

| Bulgu | Nasıl kapandı | Satır (bu sürüm) |
|---|---|---|
| F-1 (ORTA) | AC-53'e depo üyesi düzeyinde eşleşen vaka (üye doğrudan çağrılır; yalnız `RevokedReason` + `UpdatedAt` değişir, IP / UA / `RevokedAt` / `ReplacedByTokenHash` ve öteki satırlar aynı) ve S10 (üyeye başka alan eklenir → kırmızı); kırmızı veremeyen r7.2 sabotajları AC-48 test satırından çıkarıldı | :955 (AC-53), :1016 (test satırı), :1055 (S10), :1010 (AC-48 test satırı) |
| F-2 (DÜŞÜK) | Boşaltmanın yeri ve hata davranışı DL-4 başında tasarlanır; öneri (ayrı üye, telafi bloğu DL-4 Repo Scope'a, belirteçsiz, ayrı try, (b)'den sonra, hata kaydı, yanıt değişmez) FU-M'de tasarım girdisi | :498-500 (R4-3), :1177-1186 (FU-M) |
| F-3 (DÜŞÜK) | Platform dalı DL-4 başında tasarlanır; öneri (yalnız kiracı dalı / platform satırları dışlanır, AC-55 vakası + sabotaj) FU-M'de | :1177-1186 (FU-M), :948 (AC-48) |
| F-4 (DÜŞÜK) | Eşleşmeyen vakanın "o yazımın boşaltması" cümlesi R4-3, AC-48 ve test satırından çıkarıldı; gerçek yolla kurulması (ret dalı ya da `RevokeAsync`) FU-M'de | :498-500 (R4-3), :1010 (AC-48 test satırı), :1177-1186 (FU-M) |
| F-5 (DÜŞÜK) | Kapılarda sürüm adı yerine "onaylanan sürümün (CT-APR-01 satırındaki sha256)" | :85 (Bölüm 0.4), :1081 (kontrol listesi), :1262 (Bölüm 22) |
| Not (tablo) | r7 ve r7.1 kapanış tablolarının satır sütunu tarihsel: başlıklar "r7.1 satırı" / "r7.2 satırı" | :254, :270 |

## 1. Module Summary

MOD-0360 kiracı kullanıcısının kimliğini ve yaşam döngüsünü taşır. Bu takip paketi kullanıcının **oturumlarının** yaşam
döngüsünü kapatır:

- **DL-1 — Auth çekirdeği:** kiracı erişim jetonu `iat` ve `sid` taşır; Auth her kapatma, silme, yönetici sıfırlaması ve rol / izin geri almada bir iptal kaydı
  (`TokenRevocation`) yazar, anahtarları nedenle iptal eder (yeniden sunulan iptal edilmiş anahtar "hırsızlık" sayılmaz), yarış
  korumasını genişletir, iptal kayıtlarını iç akışla sunar ve K2 denetim izini (yazıcı, okuyucu, okuma ucu) kurar.
- **DL-2 — Gateway denetimi:** Gateway iptal kayıtlarını kayıpsız okur, bellekte tutar ve iptal edilmiş jetonu ilk istekte
  401 `AUTH_SESSION_ENDED` ile reddeder. DL-1 + DL-2 birlikte T1'i karşılar; hedef gecikme ≤ 30 sn (SQ-1).
- **DL-3 — kiracı "şifremi unuttum" (web + mobil API):** anonim istek ucu; hesap varlığını sızdırmayan aynı yanıt; hız
  sınırı; tek kullanımlık, kısa ömürlü, karması saklanan jeton; 7 dilde e-posta; mevcut `set-password` kapısında kullanım.
- **DL-4 — oturumlarım + "her yerden çık":** kendi canlı oturumlarını görme, birini ya da diğerlerinin hepsini kapatma;
  isteğe bağlı yönetici görünümü (SQ-16); çıkış erişim jetonunu da düşürür (SQ-23).
- **DL-5 — döndürme sonrası hata telafisi (r7, sahip kararı 03):** yenileme eski anahtarı döndürdükten sonra bir okuma ya da yazım hata
  verirse eski anahtarın nedeni koşullu yazımla `rotation-incomplete`'e çevrilir, yeni anahtar kapatılır ve istek 503 döner; eski anahtarla
  yeniden deneme 401 `AUTH_SESSION_ENDED` alır ve kullanıcının öbür oturumları kapanmaz (bugün 500 ve yeniden denemede bütün oturumlar
  kapanıyor). Kiracı ve platform yenilemesi; Auth, tek sahip.

Mobil istemci bu depoda değildir; paket API sözleşmesini ve istemciden beklenen davranışı yazar (mobilin bugünkü kiracı çözümü
ve 401'de yenileme davranışı **doğrulanmadı**).

## 2. Ownership and Boundaries

**Kapsam içi**
- Kiracı erişim jetonuna `iat`/`sid`; `TokenRevocation` kaydı ve iç akışı; Gateway iptal denetimi.
- Üç kapatma kapısı (liste, form, silme), `SessionRevocationReasons` neden kümesi, `IssuedSessionGuard` genişletmesi.
- K2 denetim izi (yazıcı, okuyucu, `GET /api/users/{id}/access-history`).
- Kiracı "şifremi unuttum" istek ucu, `PasswordResetLinkKind`, kendi-servis e-postası, Web giriş bağlantısı (BL-328 2. aşama).
- Kendi oturum listesi, tek ve toplu kapatma, Profil "Oturumlarım"; `RefreshToken.SessionStartedAtUtc`.
- Yenileme döndürmesinden sonraki hatanın telafisi, `rotation-incomplete` nedeni (DL-5, r7).

**Kapsam dışı**
- Döndürmeyi geri alma (B) ve döndürülmüş anahtarın yeniden kullanım payı (C) — seçilmedi (Bölüm 0.9).
- Platform yöneticisi oturumları ve parola akışı (`CAND-CAP-0003-FU02`).
- Tedarikçi kullanıcısının parola sıfırlaması (FU01 FU-C) ve tedarikçi kapısının çıkışı (FU01 DL-2) — SQ-18.
- Her servisin kendi doğrulayıcısına iptal denetimi (FU-A, SQ-3).
- Kiracının Platform'da askıya alınmasının Auth jetonlarına etkisi (bugün Auth'a ulaşmıyor — r1 incelemesi bilgi 1) — FU-H.
- Paylaşılan hız sınırı deposu (MOD-0032 FU; FU01 FU-A ile aynı iş).
- Mobil uygulama ve derin bağlantı altyapısı (SQ-10).
- Kiracı oturum süresi ayarının değeri (0.2, yapılandırma işi).
- İkinci MFA kanalı, şüpheli giriş bildirimi, cihaz güveni.

## 3. Owned Objects

- **Varlık (DL-1):** `TokenRevocation : EntityBase` (koleksiyon `tokenRevocations`, TTL indeksli) — Bölüm 4.
- **Mevcut varlık ek alanları (yalnız ekleme, XMC-001 Auth):**
  - `User.PasswordResetLinkKind` (DL-3; `invitation-or-admin` varsayılan / `self-service`) — Bölüm 4.
  - `RefreshToken.SessionStartedAtUtc` (DL-4; döndürmede taşınır; FU01 DL-2'nin aynı alanı — hangi dilim önce gelirse o yazar).
  - `RefreshToken.ClientAddressSource` (DL-4; yalnız ekleme; döndürmede taşınır) — Bölüm 4.
- **Jeton içeriği (DL-1):** kiracı erişim jetonuna `iat` (UNIX tam saniye) ve `sid` (oturumun `RefreshToken.SessionId`'si).
  Bugün `sub`, `email`, ad, `actor_type`, `tenant_id`, `pwd_change_required`, rol, izin var; `jti`/`sid`/`iat` yok
  (`TokenService.cs:33-54`; `JwtSecurityToken` kurucusunun `iat` eklemediği kütüphane bilgisidir — DL-1 testi ölçer).
- **Repository:** `ITokenRevocationRepository` (ekle; `CreatedAtUtc ≥ x` ile oku; süresi dolmamışların hepsini oku; kullanıcının
  `NotBeforeUtc > t` kaydı var mı). Nedenle kullanıcı düzeyi iptal var olan `RevokeLiveSessionsAsync(userId, tenantId, reason)`
  (`RefreshTokenRepository.cs:94-108`); `IRefreshTokenRepository`'ye yalnız ekleme: oturumla iptal, kullanıcının canlı oturumlarını listeleme.
  DL-5 (r7, yalnız ekleme): `IRefreshTokenRepository.TryMarkRotationIncompleteAsync` — döndürülmüş anahtarın nedenini koşullu olarak
  `rotation-incomplete` yapar (Bölüm 5 DL-5).
- **Komutlar:**
  - DL-1 (değişen): `SetUserActiveStatusCommand`, `UpdateUserCommand` (yalnız aktif → pasif geçişte), `DeleteUserCommand`;
    SQ-6 kararıyla `RevokeRoleCommand`, `RevokePermissionCommand`, `AdminResetPasswordCommand`.
  - DL-3 (yeni): `RequestTenantPasswordResetCommand`. (değişen): `SetTenantPasswordCommand`.
  - DL-4 (yeni): `RevokeOwnSessionCommand`, `RevokeAllOwnSessionsCommand`; isteğe bağlı `RevokeUserSessionsCommand`;
    (değişen, SQ-23) `LogoutCommand`.
  - DL-5 (değişen, r7): `RefreshTokenCommand` — yalnız döndürmeden sonraki hata yolunun telafisi; başarılı yol ve ret yolları değişmez.
- **Sorgular:** `GetTokenRevocationsQuery` (iç akış), `GetUserAccessHistoryQuery` (DL-1), `GetOwnSessionsQuery` (DL-4);
  isteğe bağlı `GetUserSessionsQuery`.
- **API uçları (Auth 5056; dış erişim yalnız Gateway 5000 üzerinden):**
  - DL-1: `GET /internal/token-revocations?since={createdAtUtc}&after={imleç}&limit={n}` ve `GET /internal/token-revocations?all=true&after={imleç}&limit={n}`
    (iç; Gateway çağırır; Gateway'den dışarı açılmaz). `GET /api/users/{id}/access-history` (`auth.users.read`).
  - DL-3: `POST /api/tenant-auth/forgot-password` (anonim; `{ "email": "…" }`). Kullanım: mevcut `POST /api/users/set-password`
    ve `POST /api/users/set-password/check` (davranışları korunur; yalnız iptal kaydı ve denetim eklenir).
  - DL-4: `GET /api/auth/sessions` · `POST /api/auth/sessions/{sessionId}/revoke` · `POST /api/auth/sessions/revoke-all`
    (`{ "includeCurrent": false }`); isteğe bağlı `GET /api/users/{id}/sessions` · `POST /api/users/{id}/sessions/revoke-all`.
- **Gateway bileşenleri (DL-2):** `RevocationFeedPoller`, `RevocationSet`, `SessionRevocationMiddleware`.
- **İzinler (PKS-001):** DL-1 okuma ucu mevcut `auth.users.read`. Yalnız isteğe bağlı yönetici uçları için yeni
  `auth.user-sessions.read`, `auth.user-sessions.revoke`; yalnız elle verilir (`ExplicitGrantOnlyPermissions`), katalog satırı MOD-0018
  kapsamı (SQ-16 sahip kararı). Kendi-oturum uçları ve "şifremi unuttum" izin anahtarı taşımaz (SQ-17 sahip kararı; anonim uç Bölüm 14).
- **Frontend rotaları:** DL-3 `GET/POST /account/forgot-password`; DL-4 Profil (`/Profile`) "Oturumlarım" ve aynı köken vekil uçları.

## 4. Entity Fields

`TokenRevocation : EntityBase` (Auth; tenant-owned; `TenantId` sunucuda çözülür, istekte ve DTO'da yoktur).

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `Id` | Guid | Evet | EntityBase; akışta tekilleştirme anahtarı |
| `TenantId` | Guid | Evet | komutun kiracı bağlamı; kullanım kapısında kullanıcının kiracısı |
| `UserId` | Guid | Evet | hedef kullanıcı (aynı kiracı) |
| `SessionId` | Guid? | Hayır | dolu → yalnız o oturumun jetonları (`sid`); boş → kullanıcının o ana kadar üretilmiş bütün jetonları |
| `NotBeforeUtc` | DateTime | Evet | yazım anı (Auth saati). Gateway tam saniyede karşılaştırır: `iat < ceil(NotBeforeUtc)` → ret. Bedeli: iptalle aynı saniyede sonra üretilen jeton da reddedilir (bilinçli, güvenli yön) |
| `Reason` | string (kapalı küme) | Evet | `deactivated` · `deleted` · `password-reset` · `admin-reset` · `role-revoked` · `permission-revoked` · `user-revoked` · `user-revoked-all` · `admin-revoked` · `logout`. Akışta taşınmaz |
| `CreatedAtUtc` | DateTime | Evet | akış imleci; sırayı garanti etmez — görünürlük sözleşmesi Bölüm 8 |
| `ExpiresAtUtc` | DateTime | Evet | `NotBeforeUtc + 1440 dk + 30 sn` (kiracı erişim jetonunun en uzun ömrü + tolerans); TTL ile fiziksel silinir — SQ-25 sahip kararı, Çekirdek 2'ye adlı istisna (AC-50) |
| `CreatedBy` | Guid? | Hayır | EntityBase; anonim kullanım kapısında boş |
| `IsDeleted` / `DeletedAt` | bool / DateTime? | Evet | EntityBase; uygulama silmez |

**İndeksler (mongo-indexing):** `ix_token_revocation_created` `{CreatedAtUtc, _id}` (akış); `ix_token_revocation_tenant_user`
`{TenantId, UserId, NotBeforeUtc}` (koruma sorgusu, AC-34); `ix_token_revocation_expires` TTL `{ExpiresAtUtc}`,
`ExpireAfter = 0` (emsal `refreshTokens` TTL'i `MongoDbIndexConfigurations.cs:71`, `mfaChallenges`).

**`User.PasswordResetLinkKind`** (string?, yalnız ekleme): `User.SetPasswordResetToken(hash, expiresAtUtc, kind = InvitationOrAdmin)`
(`User.cs:190-196`) — mevcut çağıranlar değişmeden `InvitationOrAdmin` yazar; yalnız `RequestTenantPasswordResetHandler`
`SelfService` geçer. `ClearPasswordChangeRequirement` (`:180-188`) alanı da temizler. Kural (SQ-12): kendi-servis isteği bağlantı
alanlarına yalnız bağlantı yoksa, süresi dolmuşsa ya da türü `SelfService` ise yazar.

**`RefreshToken.SessionStartedAtUtc`** (DateTime?, yalnız ekleme): girişte yazılır, döndürmede (`RefreshTokenCommandHandler.cs:247-255`)
taşınır; eski oturumlarda boş — listede "bilinmiyor". FU01 DL-2 aynı alanı mutlak tedarikçi oturumu için ekleyecek; tanım aynıdır.

**`RefreshToken.ClientAddressSource`** (string?, yalnız ekleme; R4-5): IP'yi `ClientAddressResolver`'dan alan giriş ve MFA `resolver`
yazar, döndürme taşır; boş değer "kaynak bilinmiyor" demektir ve oturum listesinde IP boş döner (AC-25). `SessionStartedAtUtc` bu
ayrım için kullanılmaz (FU01 DL-2 onu IP kaynağı değişmeden önce yazabilir).

**RCS-001:** görünen kayıt kodu yok — iptal ve oturum iş belgesi değildir.

## 5. Repo Scope

Yollar dilim başında yeniden ölçülür; burada adı geçmeyen dosyaya dokunulmaz (XMC-001).

**DL-1 (Auth — tek sahip)**
- Yeni: `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/TokenRevocation.cs`
- Yeni: `.../Application/Features/SessionRevocation/` (Bölüm 10), `.../Application/Common/Interfaces/ITokenRevocationRepository.cs`,
  `.../Persistence/Repositories/TokenRevocationRepository.cs`
- Yeni: `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalTokenRevocationsController.cs`
  (`[Route("internal/token-revocations")]`; köke — iç denetleyicilerin çoğu orada; `/internal` muafiyeti `TenantResolutionMiddleware.cs:141`)
- Yeni denetim (yol c, SQ-7): `.../Application/Common/Interfaces/ISessionAccessAuditWriter.cs`, `ISessionAccessAuditReader.cs`,
  `.../Persistence/Repositories/SessionAccessAuditWriter.cs`, `SessionAccessAuditReader.cs` (emsal FU01 `ISupplierAccessAuditWriter`,
  `IAuthAuditService.WriteOnceAsync` — `IAuthAuditService.cs:18`); okuma ucu `UsersController.cs`'e (`GET {id}/access-history`)
- Değişir: `.../Infrastructure/Services/TokenService.cs` + `.../Application/Common/Interfaces/ITokenService.cs` (`iat`, `sid`);
  jeton üreten kiracı işleyicileri `LoginCommandHandler.cs`, `VerifyMfaCommandHandler.cs`, `RefreshTokenCommandHandler.cs`,
  `ForcedChangeTenantPasswordCommandHandler.cs`, `RegisterCommandHandler.cs`
- Değişir: `.../Application/Common/SessionRevocationReasons.cs` (yeni nedenler, "hırsızlık değil" kümesi),
  `.../Features/Auth/Handlers/CommandHandlers/RefreshTokenCommandHandler.cs` (`:68-79` dalı küme üzerinden),
  `.../Features/Auth/Services/IssuedSessionGuard.cs` (aktiflik + kullanıcı ya da oturum düzeyi iptal kaydı denetimi, koşul
  `NotBeforeUtc ≥ işleyici başlangıcı − 5 sn`; kayıt nedenlerinden parola nedenleri `password-reset` ve `admin-reset` yok sayılır,
  onları parola karması denetimi kapsar — `password-changed` `TokenRevocation.Reason` kümesinde yoktur, kendi parola değişimi kayıt
  yazmaz (SQ-6), yalnız yenileme anahtarlarında geçer (`SessionRevocationReasons.cs:14`; r6); yenileme reddinde döndürülen eski anahtarın nedeni kaydın nedeniyle yeniden yazılır;
  ret `AUTH_SESSION_ENDED` kodlu; kiracı çağıranları için yeni aşırı yükleme,
  platform çağıranları `PlatformLoginCommandHandler.cs:171`, `PlatformAuthController.cs:495` değişmez),
  `ForcedChangeTenantPasswordCommandHandler.cs` (korumayı çağırır)
- Değişir: `.../Features/Users/Handlers/CommandHandlers/SetUserActiveStatusCommandHandler.cs` (`:96-128`),
  `UpdateUserCommandHandler.cs` (`:125-140`), `DeleteUserCommandHandler.cs` (`:94-103`)
- Değişir (SQ-6 kararı; MOD-0018 XMC-001; sıra üç kapıyla aynı — açılış kayıtları iş yazımından önce, R4-2):
  `.../Features/Users/Handlers/CommandHandlers/RevokeRoleCommandHandler.cs` (açılış kaydı `:72` atama silmeden önce; `:81` nedensiz
  `RevokeAllByUserAsync` → `role-revoked` nedenli iptal; sonra kapanış kaydı + ikinci tarama), `.../Features/Roles/Handlers/CommandHandlers/RevokePermissionCommandHandler.cs`
  (görünür sahipler `:96-97` izin silmeden (`:81`) önce okunur ve her biri için açılış kaydı yazılır; `:100` nedensiz iptal →
  `permission-revoked` nedenli iptal; sonra kapanış kayıtları + ikinci tarama; platform hesabı dışarıda kalır, BL-521 FIX7; yeniden
  deneme `:65-66` erken 204'üne düşer ve sahipleri yeniden işlemez — Bölüm 13), `.../Features/Users/Services/AdminPasswordReset.cs` (açılış kaydı `:109` koşullu yazımdan önce, kapanış kaydı + ikinci tarama
  `:114` `admin-reset` iptalinden sonra;
  yalnız çağıran isterse — `AdminResetPasswordCommandHandler.cs:90` ister, `ResendUserInvitationCommandHandler.cs:133` istemez,
  davetlinin oturumu yoktur)
- Değişir (r6): `.../Features/Users/Handlers/CommandHandlers/AdminResetPasswordCommandHandler.cs` — deneme satırı işleyicinin kendi
  `ISessionAccessAuditWriter` alanıyla, iş yazımından önce yazılır (mimari test yazıcı izini komutun kendi işleyicisinde arar; Bölüm 10, 21)
- Değişir (r6): `services/Diten.AuthService/src/Diten.AuthService.Application/DependencyInjection.cs` ve
  `.../Infrastructure/DependencyInjection.cs` — yeni hizmetlerin ve saatin kayıtları
- Korunan araç (r6): `services/Diten.AuthService/tools/Diten.AuthService.FirstPlatformAdministrator/` `TokenService` kurucusunu ve
  `AdminPasswordReset`'i kullanır; DL-1 bu iki tipin mevcut genel imzalarını kaynak düzeyinde uyumlu tutar (isteğe bağlı parametre ya
  da ek aşırı yükleme), araca dokunmaz
- Değişir: `.../Application/Common/Interfaces/IRefreshTokenRepository.cs`,
  `.../Persistence/Repositories/RefreshTokenRepository.cs` (DL-1'de değişiklik yok — kapılar var olan `RevokeLiveSessionsAsync`'i
  kullanır; ekleme ve mevcut iptal üyelerinin IP / UA boşaltması DL-4'te, R4-3);
  `.../Persistence/Configurations/MongoDbIndexConfigurations.cs` (üç indeks), `.../Persistence/DependencyInjection.cs`,
  `.../Api/appsettings.json` (yalnız yeni anahtar adı `TokenRevocationFeed:ApiKey`, değeri boş — SQ-5)
- Okunur (değişmez): `UserRepository.cs` (`TryWriteChangesAsync` `:218`, `SoftDeleteAsync` `:328-333`) — SQ-22 kararı sıralı
  yazımdır, Mongo işlemi yoktur
- Testler: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/SessionRevocation/` (yeni)
- Test (r6, yalnız sahibin elle düzeltme kararıyla): `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri ve `AddPersistence` parmak izi yeni yazıcı / depo kayıtlarıyla değişir; satır satır gerekçeli elle
  düzeltme, yeniden üretim yok (emsal FU01 S-8 / S-9, `docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md:92-95`)
- Defter: `tests/architecture/audit-ledger/Diten.AuthService.md`, `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs`,
  `tests/architecture/audit-ledger/CT-DECISIONS.md`

**DL-2 (Gateway — **XMC-001 izni — sahip kararı 2026-12-15**; `ocelot.json` hariç, yalnız `integration-agent`)**
- Yeni: `gateway/Diten.ApiGateway/Revocation/RevocationFeedPoller.cs`, `RevocationSet.cs`, `SessionRevocationMiddleware.cs`
- Değişir: `gateway/Diten.ApiGateway/Program.cs` (DI; ara katman `UseAuthentication` `:185` ile `TenantResolutionMiddleware` `:186`
  arasına), `gateway/Diten.ApiGateway/appsettings.json` (Auth adresi, akış anahtarı adı, yoklama aralığı, örtüşme, tam yükleme
  aralığı, eskime eşiği; port koda yazılmaz)
- Testler: `gateway/Diten.ApiGateway.Tests/` (mevcut proje)
- İsteğe bağlı (SQ-19; XMC-001 izni — sahip kararı 2026-12-15): `frontend/Diten.Web/Filters/ShellAccessFilter.cs`, `frontend/Diten.Web/Services/Auth/TokenBridge.cs`

**DL-3 (Auth + Web — Web için **XMC-001 izni — sahip kararı 2026-12-15**)**
- Yeni: `.../Application/Features/PasswordRecovery/` (Bölüm 10)
- Değişir: `.../Api/Controllers/TenantAuthController.cs` (`forgot-password`), `.../Infrastructure/Security/PasswordDoorRateLimiter.cs`
  (yeni kapı, yalnız ekleme), `.../Domain/Entities/User.cs` (`PasswordResetLinkKind`, `SetPasswordResetToken` varsayılanlı
  parametre, `ClearPasswordChangeRequirement`)
- Değişir (yalnız ekleme, R2-7): `.../Application/Common/Interfaces/IUserRepository.cs` (`UserWriteCondition`'a `ExpectedResetLink`
  koşulu: okunan bağlantı karması ve türü, "bağlantı yok" dahil), `.../Persistence/Repositories/UserRepository.cs` (`TryWriteChangesAsync`
  filtresi), `.../Persistence/Repositories/PlatformAccountScopedUserRepository.cs` (geçiş)
- Değişir: `.../Application/Common/Interfaces/ITenantUserInvitationEmailService.cs` + `.../Infrastructure/Services/TenantUserInvitationEmailService.cs`
  (yeni üye `SendTenantUserSelfServiceResetAsync(email, token, tenantId, language, expiresAtUtc)` — kiracı ve dil açık
  parametre, `ResolveTenantId()` `:132-140` kullanılmaz) + `.../EmailTemplates/TenantUserInvitationEmailTemplate.cs` (kendi-servis
  metinleri, 7 dil; bugünkü sıfırlama metni "7 gün" der, kendi-servis metni kayıttaki bitişi yazar)
- Değişir: `.../Features/Users/Handlers/CommandHandlers/SetTenantPasswordCommandHandler.cs` (iptal kaydı `password-reset` + önce-yaz denetim)
- Gerekirse (SQ-11): `.../Infrastructure/Middleware/TenantResolutionMiddleware.cs` `IsPublicAuthPath` (`:164-174`)
- Web: `frontend/Diten.Web/Controllers/AccountController.cs`, `Views/Account/Login.cshtml` (`:125-140`), `Views/Account/ForgotPassword.cshtml`,
  `Services/Auth/IAuthGateway.cs` + `AuthGateway.cs`, `wwwroot/assets/js/Account/forgot-password.js`,
  `Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`
- Gerekirse (Gateway XMC-001): `gateway/Diten.ApiGateway/Middleware/TenantResolutionMiddleware.cs` `IsPublicEndpoint` (`:438-449`)
- Testler: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/PasswordRecovery/` (yeni)

**DL-4 (Auth + Web — Web için **XMC-001 izni — sahip kararı 2026-12-15**)**
- Yeni: `.../Application/Features/Sessions/` (Bölüm 10)
- Değişir: `.../Api/Controllers/AuthController.cs` (üç kendi-oturum ucu; `ResolveRequestIp` `:191` → `ClientAddressResolver`, SQ-14),
  `.../Api/Controllers/TenantAuthController.cs` (`ResolveRequestIp` `:145-154` → `ClientAddressResolver`, SQ-14),
  `.../Domain/Entities/RefreshToken.cs` (`SessionStartedAtUtc`), `IRefreshTokenRepository.cs` + `RefreshTokenRepository.cs`
  (listeleme, oturumla iptal; R4-3: mevcut iptal üyeleri `RevokeAsync` `:42-49`, `RevokeAllByUserAsync` `:52-63`, `RevokeIfLiveAsync`
  `:65-76`, `RevokeLiveSessionsAsync` `:94-108` sonlandırdıkları satırın `SessionId`'sine ait bütün satırlarda — döndürülmüşler dahil —
  `CreatedByIp`, `RevokedByIp`, `UserAgent`'ı boşaltır; böylece kendi parola değişimi `ChangePasswordCommandHandler.cs:63` ve hırsızlık dalı
  işleyiciye dokunmadan kapsanır; çıkış depo üyesini değil varlığın `Revoke` + `UpdateAsync`'ini kullanır (`LogoutCommandHandler.cs:62-63`),
  boşaltmayı orada yapar (dosya SQ-23 için zaten DL-4'te); **DL-5 sonlanması (r7.3):** DL-5'in `rotation-incomplete` sonlanması R4-3 kapsamındadır (oturumun IP / UA'sı
  boşaltılır); boşaltmanın biçimi, yeri, platform dalı ve envanter etkisi DL-4 başında tasarlanır (Bölüm 20 FU-M).
  `TryMarkRotationIncompleteAsync`'in kendisi boşaltma yapmaz (AC-53); platform hesabı satırları hariç, Bölüm 6
  korunur), `LoginCommandHandler.cs` / `VerifyMfaCommandHandler.cs` (oturum başlangıcı ve `ClientAddressSource` yazımı),
  `.../Infrastructure/Security/SelfServiceRateLimiter.cs` (yeni kapı); isteğe bağlı `UsersController.cs` (iki yönetici ucu), izin tohumu ve
  `.../Domain/Authorization/ExplicitGrantOnlyPermissions.cs` (`Keys` `:124-125`; iki anahtar — katalog satırı MOD-0018 kapsamı, SQ-16); `LogoutCommandHandler.cs` (SQ-23)
- Web: `frontend/Diten.Web/Views/Profile/Index.cshtml`, `_IndexL10n.cshtml`, yeni `_Sessions.cshtml`; `Controllers/ProfileController.cs`
  (yalnız JSON vekil uçları); `wwwroot/assets/js/Profile/index.js`; `Resources/Views/Profile/ProfileIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
  Profil sayfa yardımı kaydı (kod DL-4 başında ölçülür)
- Testler: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Sessions/` (yeni)

**DL-5 (Auth — tek sahip; döndürme sonrası hata telafisi; r7, sahip kararı 03)** — satır atıfları **`9283c3e04`'te** ölçüldü (DL-1 PR #574
ucu; main'de bu kod yok); yollar DL-5 başında main üzerinde yeniden ölçülür.
- Değişir: `.../Features/Auth/Handlers/CommandHandlers/RefreshTokenCommandHandler.cs` — `:282` `TryRotateAsync` başarılı olduktan sonraki
  bölüm (`:288-331`: `:290` / `:319` yoklama, `:306` `CreateAsync`, `:311` platform koruması, `:320` kiracı koruması; aynı blokta kalan
  bellek içi yanıt kurulumu `:333-348` G/Ç yapmaz) tek bir telafi bloğuyla sarılır; iki aktör için de. Hata yakalanınca sırayla:
  (a) eski anahtarın nedeni `TryMarkRotationIncompleteAsync(oldToken.Id, tokenTenantId, newRefreshTokenHash, …)` ile koşullu çevrilir;
  (b) yeni anahtar var olan `RevokeIfLiveAsync(newRefreshTokenStr, SessionRevocationReasons.RotationIncomplete, …)` ile kapatılır
  (koşullu; yazılmamışsa hiçbir satıra dokunmaz, ret dalında `:72` önce kapattıysa nedeni korunur); her adım kendi `try`'ındadır, (a)
  düşse de (b) denenir; (c) yanıt 503 — `Response<AuthResponse>.Fail(PlatformAdministratorRecordAnswer.UnavailableMessage,
  [new ResponseError(AuthRefusalCodes.LoginUnavailable)], 503)` (emsal `PlatformLoginCommandHandler.cs:84`; gövdede e-posta, kullanıcı
  kimliği, anahtar yok); (d) telafi yazımlarından biri düşerse uyarı kaydı `EventCode=AUTH_REFRESH_ROTATION_COMPENSATION_FAILED`, adım
  (`old-key` / `new-key`), `TenantId` (e-posta ve kullanıcı kimliği yok; emsal `TenantDoorPlatformAccountRefusal.cs:15`, `:22-23`), yanıt
  yine 503; başarılı telafide tek uyarı `EventCode=AUTH_REFRESH_ROTATION_INCOMPLETE` + `TenantId`. Telafi yazımları istek belirtecini
  kullanmaz (`CancellationToken.None`; üst sınırı Mongo istemcisinin kendi zaman aşımı): istemci iptalinde de koşar, ardından
  işleyici `OperationCanceledException`'ı yeniden fırlatır (işleyici düzeyi davranış; AC-56 işleyiciyi DI'dan doğrudan çözerek ölçer);
  öteki istisnalar işleyicide 503'e dönüşür. Bilgi (r7.1, F-1): MediatR hattında `ExceptionHandlingBehavior`
  (`ExceptionHandlingBehavior.cs:63-73@9283c3e04`, kaydı `Application/DependencyInjection.cs:26`) OCE dahil her istisnayı yakalar ve 500
  yanıtı döndürür; iptalin bugünkü dış davranışı hat düzeyinde 500'dür ve DL-5 bunu değiştirmez. Koruma bir **karar** olarak
  reddederse (istisna değil) yol bugünkü gibidir; telafi yalnız istisnada çalışır.
- **503'ün taşıyıcısı (r7.1, F-2):** telafi `GenerateNewTokens` içinde kalır (`oldToken.Id`, `newRefreshTokenHash`, `newRefreshTokenStr`
  orada yereldir, `RefreshTokenCommandHandler.cs:245-349@9283c3e04`); 503 işleyiciye **özel** bir sonuçla taşınır — `GenerateNewTokens`'ın dönüşü
  işleyici içinde genişletilir (ör. dönüşe üçüncü bir alan: telafi yapıldığında dolan `Response<AuthResponse>? Unavailable`, ya da işleyiciye
  özel `private` bir sonuç tipi) ve `Handle` bu alan doluysa onu döndürür; bugünkü boş-yanıt → 401 eşlemesi (`:232-234`) yalnız koruma
  kararları için kalır. `IssuedSessionVerdict` (`IssuedSessionGuard.cs:138-150@9283c3e04`) **genişletilmez**; `IssuedSessionGuard.cs` değişmez.
- Değişir: `.../Application/Common/SessionRevocationReasons.cs` — yeni sabit `RotationIncomplete = "rotation-incomplete"`; `NotTheft`
  başlatıcısına (`:64-67`, `PasswordChanged`'in yanına `:66`) girer; `Recorded` (`:48-51`) ve `CoveredByPasswordCheck` (`:57-60`) değişmez —
  `TokenRevocation` nedeni değildir, iptal kaydı yazılmaz, Gateway akışı etkilenmez. `rotated` değeri sabite alınmaz (bugün
  `RefreshTokenRepository.cs:87`'de yazı; yeni üye aynı değeri süzer).
- Değişir (yalnız ekleme): `.../Application/Common/Interfaces/IRefreshTokenRepository.cs` + `.../Persistence/Repositories/RefreshTokenRepository.cs`
  — yeni koşullu üye `Task<bool> TryMarkRotationIncompleteAsync(Guid rotatedTokenId, Guid tenantId, string replacedByTokenHash,
  CancellationToken ct)`: tek `Collection.UpdateOneAsync`; filtre `Id == rotatedTokenId` VE `TenantId == tenantId` VE `IsDeleted == false`
  VE `RevokedReason == "rotated"` VE `ReplacedByTokenHash == replacedByTokenHash`; güncelleme yalnız `RevokedReason = "rotation-incomplete"`
  ve `UpdatedAt` — neden yazımında `RevokedAt`, `RevokedByIp`, `ReplacedByTokenHash`, `CreatedByIp`, `UserAgent` korunur (anahtar iptal kalır;
  AC-53 üye düzeyi vakası); DL-5 kodu IP / UA boşaltmasını yazmaz — R4-3 boşaltmasının tasarımı DL-4 başındadır (Bölüm 20 FU-M). DL-5
  döneminde (DL-4'e kadar) o oturumun IP / UA'sı satır TTL ile silinene kadar kalır; bu, bugün öteki sonlanma nedenlerindeki durumla aynıdır. Dönüş `ModifiedCount == 1`. Kiracı
  filtreye açıkça yazılır, istek bağlamına dayanmaz (platform yenilemesi bağlam kurmaz — `RefreshTokenCommandHandler.cs:138-141`). Bütün
  belge yazımı (`UpdateAsync` → `ReplaceOneAsync`, `RefreshTokenRepository.cs:37-40`) kullanılmaz (BL-529 FIX2 / FIX3). Ad `Try` ile başlar:
  yazıcı fiili açıktır ve envanter testinin düzenli ifadesi (sözleşme testi `:294`) çağrıyı yazıcı sayar — ad envanterden kaçmak için
  seçilmez. **Yeni yazıcısız yol ölçülemedi:** mevcut koşullu üyelerin hepsi yalnız canlı anahtara yazar (`RevokeIfLiveAsync` `:65-76`,
  filtre `:68-70`; `TryRotateAsync` `:78-92`, filtre `:80-82`; `RevokeLiveSessionsAsync` `:94-108`, filtre `:97-101` — hepsi
  `RevokedAt == null`); iptal edilmiş anahtarın nedenini koşullu değiştiren üye yok; tek seçenek bütün belge yazımıdır ve yasaktır.
- Değişmez: `IssuedSessionGuard.cs` (kural, iki aşırı yükleme, ret dalı), `TokenRevocation` ve deposu, Gateway, Web,
  `PlatformLoginCommandHandler.cs`, `PlatformAuthController.cs`, `DependencyInjection.cs` dosyaları (yeni kayıt yok).
- **Platform istisnası (DL-5):** Bölüm 5 DL-1'deki "platform çağıranları … değişmez" cümlesi ve Bölüm 6 koruması DL-5'te de geçerlidir:
  platform korumasının kuralı (yalnız parola karması, `IssuedSessionGuard.cs:23-42@9283c3e04`) değişmez. Tek istisna: `RefreshTokenCommandHandler`'ın
  platform dalındaki `:306` `CreateAsync` ve `:311` koruma çağrısının çevresine kiracı dalıyla aynı hata telafisi eklenir.
- Test (yeni): `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/SessionRevocation/RefreshRotationCompensationTests.cs`.
  Ölçüm: `9283c3e04`'te yenileme işleyicisinin adlı bir işleyici test dosyası yok; `RefreshTokenCommandHandler`'ı anan test dosyaları
  `Auth/PlatformAccountAtTenantDoorTests.cs`, `Auth/PlatformRefreshActorTypeFromRecordTests.cs`, `Auth/PlatformRoleConvergenceAtMintTests.cs`,
  `Auth/TenantEffectivePermissionIssuanceArchitectureTests.cs` ve sözleşme testi; kiracı yenilemesinin gerçek Mongo testleri `SessionRevocation/`
  altında `SessionRevocationTestHost` üzerindendir (`NonTheftReasonsRefreshTests.cs`, `SessionRevokeRefreshRaceTests.cs`) — yeni dosya bu
  düzeni izler. Yeni üyenin koşullu filtresi aynı dosyada gerçek Mongo ile sınanır (AC-53); bu çalışma kopyasında ayrı bir Persistence test
  projesi yok (`services/Diten.AuthService/tests/`: `Diten.AuthService.Application.Tests`, `Diten.AuthService.AccountKindAcceptanceHost(.Tests)`,
  `Diten.AuthService.ServiceClientRegistry.Tests`).
- Test (değişir): `.../SessionRevocation/SessionRevocationTestHost.cs` — `FaultProxy<T>.TenantsOf` (`:476-482`) `RefreshToken r => [r.TenantId]`
  alır: bugün kiracıyı yalnız `Guid`, `TokenRevocation`, `SessionAccessAuditEntry` argümanından çıkardığı için `IRefreshTokenRepository.CreateAsync(RefreshToken)`
  ve `UpdateAsync(RefreshToken)` arızası kurulamıyor (`RevocationFaults.Fail` `:417`). Platform vektörü (AC-55) için ya sunucuya platform
  yenileme yardımcısı eklenir (bugün `RefreshAsync` `:179-183` yalnız kiracı erişim jetonu üretir) ya da emsal `Auth/PlatformRefreshActorTypeFromRecordTests.cs`
  sahte deposuyla yazılır — seçim DL-5 başında ölçülür.
  Ayrıca (r7.1): (i) **belirteçli, doğrudan çözümlü yenileme yardımcısı** (F-1) — ör. `RefreshDirectAsync(Account, string refreshToken,
  CancellationToken ct)`: bir kapsam açar, kiracıyı kurar, `IRequestHandler<RefreshTokenCommand, Response<AuthResponse>>`'ı DI'dan çözer ve
  `Handle(command, ct)`'yi çağırır; bugünkü `SendAsync` / `SendWithoutTenantAsync` (`:161-173`) MediatR'dan `CancellationToken.None` ile
  geçtiği için iptali taşıyamaz. (ii) **günlük yakalayıcı kaydı** (F-4) — `CapturingLoggerProvider` (`Testing/FakePlatformEdge.cs:117`,
  emsal `Audit/PlatformAuditForwarderLoggingTests.cs:24`) sunucunun `ConfigureTestServices`'ine (`:62-66`) `ILoggerProvider` olarak eklenir;
  AC-54 ve S5 buna dayanır. Sunucu bir koleksiyon fikstürüdür (`SessionRevocationCollection`, `:23`): bu iki ekleme **ortak sunucuyu**
  değiştirir; öteki `SessionRevocation/` testleri yakalanan kayıtları okumaz, AC-54 testi kayıtları kendi `TenantId`'siyle süzer.
- Test sahteleri (derleme): `IRefreshTokenRepository`'yi uygulayan test sahteleri yeni üyeyi tek satırla alır, davranış değişmez —
  `9283c3e04`'te 16 dosyada 17 sahte (`TryRotateAsync(Guid tokenId` imzasıyla `git grep`): `Auth/PlatformAccountAtTenantDoorTests.cs`,
  `Auth/PlatformLoginActorTypeFromRecordTests.cs`, `Auth/PlatformRefreshActorTypeFromRecordTests.cs`, `Auth/PlatformRoleConvergenceAtMintTests.cs`,
  `Auth/RegisterCommandHandlerTests.cs`, `Roles/RevokePermissionCommandHandlerTests.cs`, `Testing/SessionRevocationForTests.cs`,
  `Users/AccountKindTests.cs`, `Users/AdminResetInvalidatesEndpointTests.cs`, `Users/RevokeRoleCommandHandlerTests.cs`,
  `Users/SetUserActiveStatusGuardTests.cs`, `Users/StewardWorld.cs`, `Users/TenantLoginActiveStatusTests.cs`, `Users/TenantUserInvitationTests.cs`,
  `Users/UserAdminActionsTests.cs`, `Users/UserLifecycleTests.cs` (iki sahte) — hepsi `.../Diten.AuthService.Application.Tests/` altında;
  liste DL-5 başında yeniden ölçülür.
- Test (yalnız SQ-29 sahip kararıyla): `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri. Beklenen değişiklik (düzenli ifade `:294`'e göre sözcüksel öngörü; gerçek liste işçi raporunda):
  `RefreshTokenRepository.cs|RefreshToken|Collection.UpdateOneAsync` 3 → 4 (`FrozenWriterCalls`, `:532`); yeni
  `RefreshTokenCommandHandler.cs|IRefreshTokenRepository|_refreshTokenRepository.TryMarkRotationIncompleteAsync|1`; yeni
  `RefreshTokenCommandHandler.cs|IRefreshTokenRepository|_refreshTokenRepository.RevokeIfLiveAsync|1`. `AddPersistence` parmak izi değişmez
  (DL-5 DI kaydı eklemez). Kayıt 02 (`docs/records/decisions/2026-12/mod0360-fu02-owner-decisions-02.md`) elle düzeltmeyi yalnız DL-1 için
  verdi; DL-5 için aynı kural (satır satır gerekçe, yeniden üretme yok) ayrı sahip kararıdır — SQ-29. Karar gelmeden işçi bu dosyaya dokunmaz
  ve envanter kırmızısında durur.
- Defter: değişmez — `RefreshTokenCommand` `## Bilinen borç`'ta kalır (`tests/architecture/audit-ledger/Diten.AuthService.md:51`), `PinnedCounts` aynı (Bölüm 21).

## 6. Protected Paths

- `.antigravity/**` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`; değişiklik beklenmiyor.
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `Controllers/Archive/**`, `Views/Archive/**` — FROZEN.
- `services/Diten.Platform/**` ve Auth dışındaki bütün servisler (SQ-3 takip paketi hariç).
- MOD-0360-FU01 dosyaları (`Features/SupplierActorBindings/**`, `SupplierActorBindingsController.cs`, `ISupplierAccessAuditWriter`
  ve uygulaması) — yalnız emsal.
- `services/Diten.AuthService/src/Diten.AuthService.Api/appsettings.json` `JwtSettings` değerleri (`:49-50`).
- `PlatformAuthController.cs` platform parola akışı ve `IssuedSessionGuard`'ın platform çağıranlarının davranışı. DL-5 istisnası (r7):
  `RefreshTokenCommandHandler`'ın platform dalına yalnız döndürme sonrası hata telafisi eklenir; platform korumasının kuralı değişmez (Bölüm 5 DL-5).
- Auth'un bu paketin listesinde olmayan her dosyası (XMC-001).

## 7. Dependencies

| Bağımlılık | Durum (HEAD `20d732b1b`) | Etkilediği dilim |
|---|---|---|
| Önce-yaz denetim yolu `IAuthAuditService.WriteOnceAsync` | var (`IAuthAuditService.cs:18`); FU01 kullanıyor | DL-1, DL-3, DL-4 |
| Kabul edilmiş Auth denetim izi bu komutlar için | **yok** (`Diten.AuthService.md` `## İzler`): `auth-kullanici-iletimi` yol b (en iyi çaba), `auth-gunlugu` / `auth-rbac-gunlugu` `aday`, `auth-tedarikci-erisim-gecmisi` yalnız tedarikçi bağı. Control Tower defter kararı (SQ-7) | **DL-1 başlamaz** |
| Mongo işlemleri (replika kümesi) | Auth'ta işlem yalnız `SupplierActorBindingRepository.cs:209-237` ve `EntitlementReconciliationOperationStore.cs:83-168`; bu paket önerisi (SQ-22 b) işlem gerektirmez; (a) seçilirse replika kümesi önkoşul olur | DL-1 (yalnız SQ-22 = a) |
| Gateway'in Auth'a giden istemcisi | **yok** (`gateway/Diten.ApiGateway/Program.cs`'te `AddHttpClient`, önbellek, olay tüketicisi yok); Gateway JWT'yi yalnız imza, süre, issuer, audience ile doğrular (`GatewayJwtAuthenticationHandler.cs:36-50`), jetonu başlıktan ya da çerezden okur (`:72-81`) | DL-2 |
| İç akışın kimliği | Auth `/internal/*` yolları iç anahtarla korunur, yanlış anahtar 401 (`InternalESignTicketsController.cs:33-36` deseni); SQ-5 | DL-1, DL-2 |
| Kiracı e-posta gönderimi | var: `TenantUserInvitationEmailService` (kiracıyı istek kapsamından `:132-140`, dili `UserLanguages.ForRecipient` ile `:95` çözer); kendi-servis metni yok | DL-3 |
| Bağlantı kullanım kapısı | var: `POST /api/users/set-password` + `SetTenantPasswordCommandHandler` | DL-3 |
| Anonim kapı hız sınırlayıcısı | süreç içi bellek (`PasswordDoorRateLimiter.cs:55`, `:216`) | DL-3 |
| Mobil istemcinin kiracı çözümü ve 401'de yenileme davranışı | depoda değil; **doğrulanmadı** (Beste) | DL-2, DL-3 kabulü |
| FU01 DL-2 tedarikçi jetonu `iat`/`sid` ve `RefreshToken.SessionStartedAtUtc` | FU01 DL-2 kodda yok; aynı alan iki pakette — eşgüdüm | DL-1 (SQ-18 kararı: eşgüdüm), DL-4 |

## 8. Runtime Constraints

- Auth 5056, Gateway 5000, Web 5001 (AGENTS.md §3). Web ve mobil Auth'a yalnız Gateway üzerinden gider. Gateway → Auth iç akışı
  adresi yapılandırmadan okunur; port koda yazılmaz.
- Kiracı izolasyonu: iptal anahtarı `(TenantId, UserId)` ya da `(TenantId, UserId, SessionId)`; kendi-oturum uçlarında kullanıcı ve
  kiracı yalnız jetondan (`sub`, `tenant_id`); başka kullanıcının ya da kiracının oturumu 404 (var olmayanla aynı gövde); yönetici
  ve okuma uçlarında kullanıcı `GetByIdAndTenantAsync` ile, başka kiracı 404.
- Soft delete: kullanıcı yalnız soft delete. **Adlı istisna (SQ-25 sahip kararı 2026-12-15):** `TokenRevocation` kayıtları 24 sa 30 sn
  sonra TTL ile fiziksel silinir; denetim izi (`authAuditLogs`, meta-denetim) silinmez (AC-50).
- **Görünürlük sözleşmesi (F-2, R2-2):** Gateway (1) başlangıçta ve her 5 dk'da süresi dolmamış **bütün** kayıtları yükler; (2) arada her
  10 sn `CreatedAtUtc ≥ (son görülen en büyük CreatedAtUtc − 120 sn)` kayıtlarını çeker ve `Id` ile tekilleştirir. Her iki okuma
  `(CreatedAtUtc, Id)` artan sırada, bileşik imleçle (`after` = son satırın `CreatedAtUtc` + `Id`) sayfa sayfa, `limit`'ten kısa sayfa
  gelene kadar sürer; eşit `CreatedAtUtc` `Id` ile kırılır. Tam yükleme yeni kümeyi ayrı kurar ve yalnız bütün sayfalar gelince
  eskisiyle değiştirir; yarıda kalırsa eski küme aynen kalır ve kesinti SQ-4 davranışına düşer. Geç görünen
  (sırası bozuk ya da gecikmiş) kayıt en geç bir sonraki artımlı yoklamada (örtüşme içinde) ya da en geç 5 dk sonra tam yüklemede
  kümeye girer. Kayıtlar tek belge eklemesidir (işlem yok), yazım-görünürlük gecikmesi saniyeler mertebesindedir; örtüşme 120 sn.
- Hedef gecikme (SQ-1 öneri): iptal kaydından sonra ≤ 30 sn içinde Gateway'den geçen ilk istek reddedilir.
- Ret biçimi: 401, `WWW-Authenticate: Bearer error="invalid_token"`, `errorCodes: ["AUTH_SESSION_ENDED"]` (`AuthRefusalCodes.cs:48`;
  Web'de 7 dilde `Auth.Error.SessionEnded`). İstemci bir kez yeniler; yenileme 401 ise giriş ekranı.
- Muaf yollar (F-18): `/api/auth/refresh-token`, `/api/auth/logout` ve jetonsuz kamu uçları Gateway iptal denetiminden geçmez;
  karar Auth'tadır (yenileme zaten pasif / silinmiş kullanıcıyı ve iptal edilmiş anahtarı reddeder).
- Eski jeton geçişi: `iat` taşımayan jeton, sahibinin süresi dolmamış kullanıcı düzeyi iptal kaydı varsa reddedilir (AC-5).
- **Kabul edilen ödünleşim (r1 bilgi 2, R2-6; SQ-28 CT teknik kararı):** "şifremi unuttum" adres başına sınırı (bugünkü
  `PasswordDoorRateLimiter` varsayılanı 5 / 15 dk) bir saldırganın kurbanın isteğini 15 dk kapatmasına izin verir; platform emsaliyle
  aynıdır, kurtarma yönetici sıfırlamasıyla her zaman mümkündür.
- Kişisel veri: oturum listesindeki IP ve cihaz bilgisi kişisel veridir (SQ-14 sahip kararı: maskeli gösterim, saklama oturum ömrü kadar — AC-48); denetim satırına parola, jeton, bağlantı ve karmaları
  yazılmaz; eşleşmeyen "şifremi unuttum" isteği kayıt üretmez.
- "Şifremi unuttum" isteği parolayı, kilidi ve oturumları **değiştirmez** (emsal `PlatformAuthController.cs:231` yorumu).
- **Canlıya geçiş (r7 bilgi notu — PR #574 ikinci onaylayanının notu; DL-1 ve DL-5 için):** canlıya geçerken **bütün Auth örnekleri
  birlikte** güncellenir. Gerekçe: karışık sürümde eski örnek yeni nedenleri (DL-1 nedenleri, DL-5 `rotation-incomplete`) `NotTheft`'te
  tanımaz ve yeniden sunulan anahtarı hırsızlık sayıp kullanıcının bütün oturumlarını kapatır (`9283c3e04`'te `RefreshTokenCommandHandler.cs:87-93`).
  **Platform denetim iç anahtarı** (`PlatformService:InternalApiKey`, `PlatformServiceOptions.SectionName` = `PlatformService`) tanımlı
  olmalıdır: tanımsızsa merkezi denetim iletimi atlanır ve yalnız uyarı yazılır (`9283c3e04`'te `PlatformAuditForwarder.cs:60-62`); erişim
  geçmişi okumasının meta-denetimi (AC-35) bu iletime dayanır. Değer pakete ve koda yazılmaz; yapılandırma işidir, canlıya yalnız Beste çıkar.
  **DL-1 canlıya DL-5 ile birlikte çıkar** (r7.1, F-8; karar 03: DL-5'in kodu canlıya geçişten önce yazılır — kusur zincirinin bir kısmı
  DL-1 ile yenidir, `IssuedSessionGuard.cs:72`, `:79`, `:83`, `:112` `9283c3e04`'te).

## 9. Layout & Shell Contract

- `shell: tenant`.
  - DL-4: Profil sayfası `frontend/Diten.Web/Views/Profile/Index.cshtml`'de **`Layout = "_LayoutTenantShell";` AÇIKÇA**
    yazılıdır (`:6`); `_Sessions.cshtml` bu sayfanın kısmi görünümüdür, kendi layout'u yoktur.
  - DL-3: kimlik sayfaları kabuk dışıdır: `Views/Account/ForgotPassword.cshtml` `Layout = null` (`:4`) açıkça kalır.
- `_ViewStart.cshtml` varsayılanına güvenilmez; Profil sayfasının `Layout` satırı silinirse test kırmızı olur (AC-29).

## 10. Backend File Convention

Golden Reference Slim klasör ve ad kuralı birebir
(`services/Diten.DevEnablementService/src/Diten.DevEnablementService.Application/Features/GoldenReferenceSlim/`); DataTable modülü
olmadığından yalnız gereken komut / sorgu dosyaları:

```text
services/Diten.AuthService/src/Diten.AuthService.Application/Features/SessionRevocation/
├── Queries/
│   ├── GetTokenRevocationsQuery.cs
│   └── GetUserAccessHistoryQuery.cs
├── Handlers/
│   └── QueryHandlers/
│       ├── GetTokenRevocationsHandler.cs
│       └── GetUserAccessHistoryHandler.cs
├── Services/
│   └── SessionRevocationWriter.cs          (deneme satırını yazmaz — işleyici kendi `ISessionAccessAuditWriter` alanıyla yazar, kimliğini verir; sıralı yazım: açılış kaydı → [iş yazımı çağıranda] → anahtar iptali → kapanış kaydı → ikinci tarama → sonuç satırı)
└── SessionRevocationModels.cs

services/Diten.AuthService/src/Diten.AuthService.Application/Features/PasswordRecovery/
├── Commands/
│   └── RequestTenantPasswordResetCommand.cs
├── Handlers/
│   └── CommandHandlers/
│       └── RequestTenantPasswordResetHandler.cs
├── Validators/
│   └── RequestTenantPasswordResetValidator.cs
└── PasswordRecoveryModels.cs

services/Diten.AuthService/src/Diten.AuthService.Application/Features/Sessions/
├── Commands/
│   ├── RevokeOwnSessionCommand.cs
│   ├── RevokeAllOwnSessionsCommand.cs
│   └── RevokeUserSessionsCommand.cs        (isteğe bağlı)
├── Queries/
│   ├── GetOwnSessionsQuery.cs
│   └── GetUserSessionsQuery.cs             (isteğe bağlı)
├── Handlers/
│   ├── CommandHandlers/
│   │   ├── RevokeOwnSessionHandler.cs
│   │   ├── RevokeAllOwnSessionsHandler.cs
│   │   └── RevokeUserSessionsHandler.cs
│   └── QueryHandlers/
│       ├── GetOwnSessionsHandler.cs
│       └── GetUserSessionsHandler.cs
├── Validators/
│   └── RevokeOwnSessionValidator.cs
└── SessionsModels.cs
```

- Komut / sorgu `sealed record`, işleyici `sealed class`; işleyici ve doğrulayıcı adında `Command` / `Query` eki YOK.
- CRUD kümesi ve `BulkDelete` yok; toplu kapatma tek komuttur.
- Denetleyiciler mevcut sınıflarda; `CustomBaseController` + `Response<T>`; ince denetleyici, MediatR'a devreder.
- Değişen mevcut işleyiciler adlarını korur.
- DL-5 (r7) yeni üretim dosyası açmaz: `RefreshTokenCommandHandler`, `SessionRevocationReasons`, `IRefreshTokenRepository` ve
  `RefreshTokenRepository` adlarını korur; yeni dosya yalnız test (`SessionRevocation/RefreshRotationCompensationTests.cs`).

## 11. Frontend File Contract

DataTable yok → `golden_reference: none`, `data_mode` ve `verify_datatable_page.py` uygulanmaz. Yönetici oturum ızgarası (SQ-16)
seçilirse o ekran Slim olur ve künyeye `data_mode: client` + `data_mode_max_rows: 50` (öneri) eklenir.

**DL-3 (kabuk dışı kimlik sayfaları)**

```text
frontend/Diten.Web/Views/Account/
├── Login.cshtml               (kiracı modunda "Şifremi unuttum" → /account/forgot-password)
└── ForgotPassword.cshtml      (Layout = null; ViewBag.AuthMode "tenant" | "platform")
frontend/Diten.Web/wwwroot/assets/js/Account/
└── forgot-password.js
```

- Form alanı: 1 (e-posta) → `form_field_count: 1`. Yeni parola formu mevcut `ResetPassword.cshtml` + `/account/set-password`.
- Sonuç ekranı her durumda aynı cümle; ayrım yalnız 429 ve 503.

**DL-4 (kiracı kabuğu, Profil)**

```text
frontend/Diten.Web/Views/Profile/
├── Index.cshtml               (Layout = "_LayoutTenantShell" AÇIKÇA — mevcut :6)
├── _Sessions.cshtml           (yeni: "Oturumlarım", iskelet, boş durum)
├── _IndexL10n.cshtml
└── ProfileIndex.cs
frontend/Diten.Web/wwwroot/assets/js/Profile/
└── index.js                   (liste, tek kapatma, toplu kapatma; ortak onay diyaloğu; metin textContent ile)
```

- Lookup yok; sabit yedek liste yok; tarayıcı JS servis portlarını çağırmaz; aynı köken `ProfileController` vekili (yalnız JSON) → Gateway.
- Cihaz etiketi ve IP istemci denetimli metindir; `textContent` ile çizilir, HTML olarak yorumlanmaz.
- Sayfa yardımı (UXH-001): Profil yardım metnine "Oturumlarım" adımı, 7 dil; tur yok.

## 12. Validation Rules

| Alan / koşul | Zorunlu | Kural | DB-level | Ön kontrol |
|---|---|---|---|---|
| `email` (şifremi unuttum) | Evet | trim, küçük harf, ≤ 256, e-posta biçimi; biçim hatası da aynı 202 | `ux_users_email_tenant_active` | hız sınırı → kiracı çözümü → hesap okuması |
| Kiracı (şifremi unuttum) | Evet | girişteki kaynak (SQ-11); gövdede kiracı alınmaz | — | çözülemezse girişle aynı ret |
| Sıfırlama jetonu | — | ≥ 256 bit rastgele; yalnız anahtarlı karma (`IRefreshTokenHasher`); ömür SQ-8 (öneri 60 dk); tek kullanım; `PasswordResetLinkKind = SelfService` | `User.PasswordResetTokenHash` | bekleyen bağlantı kuralı (SQ-12) |
| Hesap uygunluğu | — | aktif, silinmemiş, yöneticinin kapatmadığı, daveti beklemeyen, platform hesabı değil, tedarikçi hesabı değil | — | hesap okuması |
| Yeni parola (kullanım) | Evet | kiracı parola politikası (mevcut kapı) | — | — |
| `sessionId` | Evet | boş olmayan Guid; çağıranın canlı oturumu | — | yoksa 404 |
| `includeCurrent` | Hayır | bool, varsayılan `false`; `false` iken jetonda `sid` zorunlu, yoksa 409 `AUTH_SESSION_CURRENT_UNKNOWN` (SQ-27) | — | `sid` claim'i |
| `since` / `after` / `limit` / `all` (iç akış) | — | `since` ISO-8601 UTC; `after` önceki sayfanın son satırının `(createdAtUtc, id)` imleci (opak, bozuksa 400); `limit` 1–5000, varsayılan 1000; sıra `(CreatedAtUtc, Id)` artan; yanıt `nextAfter` taşır, son sayfada boş; `all=true` süresi dolmamışların hepsi | `ix_token_revocation_created` | — |
| Yönetici / okuma hedef kullanıcı | Evet | Guid; aynı kiracı | — | `GetByIdAndTenantAsync` |
| Vekil POST gövdesi (Web) | Evet | yalnız `application/json`; aksi 415 | — | — |

## 13. Failure Path to Verify

**DL-1**
- **Kapatma iki kez (zaten pasif):** bugünkü 204; ikinci iptal kaydı yok (durum geçişi yoksa olay yok — BL-456).
- **Deneme satırı yazılamıyor (K2):** 503; hiçbir şey değişmez.
- **İptal kaydı yazılamıyor:** 503; kullanıcı durumu ve anahtarlar değişmez; deneme satırı "sonuçlanmadı".
- **İptal kaydından sonra kullanıcı yazımı düşer:** 503; iptal kaydı kalır (güvenli yön: kullanıcı yeniden girer); kullanıcı aktif kalır.
- **Anahtar iptali düşer:** 503; kullanıcı pasif, iptal kaydı var (erişim jetonu reddedilir), yenileme pasif kullanıcıyı zaten
  reddeder; yeniden deneme anahtarları sonlandırır.
- **Yeniden sunulan, yeni nedenle iptal edilmiş anahtar:** 401 `AUTH_SESSION_ENDED`; `RevokeAllByUserAsync` çağrılmaz.
- **Kapatma ile girişin yarışı:** giriş 401, verilen anahtar iptal ya da verilen erişim jetonu kapanış kaydıyla reddedilir (AC-34).
- **Oturum düzeyi iptal ile aynı oturumun yenilemesinin yarışı:** yeni anahtar koruma ya da ikinci tarama ile iptal, yenileme 401
  ya da verilen erişim jetonu Gateway'de 401 (AC-43).
- **İç akış kimliksiz / yanlış anahtar:** 401, kayıt yok.
- **Okuma ucu:** izin yok 403; başka kiracının kullanıcısı 404.
- **Yetkisiz aktör:** kapıların mevcut izin kapıları (403) değişmez.
- **Denetim deposu yazılamıyor (SQ-24 sahip kararı):** kapatma, silme, yönetici sıfırlaması, rol / izin geri alma 503 ile durur;
  kullanıcı, atama, izin ve oturumlar değişmez.
- **Rol / izin geri almada ya da yönetici sıfırlamasında bir açılış kaydı yazılamıyor (R4-2):** 503; atama, izin ve parola
  değişmez; yazılmış açılış kayıtları kalır (güvenli yön: o sahipler yeniden girer); yeniden deneme bütün akışı baştan koşar.
- **İş yazımından sonraki bir adım düşüyor (anahtar iptali, kapanış kaydı, ikinci tarama):** 503; izin geri almada yeniden deneme
  `RevokePermissionCommandHandler.cs:65-66`'da erken 204 döner ve sahipleri yeniden işlemez — güvenlidir, çünkü bütün sahiplerin açılış
  kayıtları iş yazımından önce yazılmıştır (eski erişim jetonları Gateway'de düşer) ve kalan anahtarlar yalnız daraltılmış izinle
  jeton üretir; rol geri almada aynı durum; yönetici sıfırlamasında kalan anahtarı parola parmak izi reddeder
  (`RefreshTokenCommandHandler.cs:126`).
- **Kayıttan sonraki 5 sn içinde giriş (R3-2):** parola nedenli kayıtlarda (`password-reset`, `admin-reset`; `password-changed` kayıt
  nedeni değildir, r6) etkisiz;
  öteki nedenlerde 401 `AUTH_SESSION_ENDED`, kullanıcı birkaç saniye sonra yeniden girer (AC-46).

**DL-2**
- **Akışa erişilemiyor:** SQ-4 kararı: son bilinen kümeyle devam, eskime uyarısı, sağlık "degraded".
- **Soğuk başlangıçta Auth yok:** SQ-26 kararı: 30 sn bekle, sonra "degraded" + uyarı ile hizmet.
- **Gecikmeli görünen kayıt:** örtüşme ya da tam yükleme ile kümeye girer (AC-37).
- **Kiracı izolasyonu:** başka kiracıda aynı `UserId` etkilenmez.
- **Muaf yollar:** yenileme ve çıkış iptal edilmiş jetonla da Auth'a ulaşır.

**DL-3**
- **Bilinmeyen / uygunsuz / başka kiracının adresi, bozuk biçim:** 202 aynı gövde; e-posta yok; kayıt yok.
- **Hız sınırı:** 429 `AUTH_TOO_MANY_REQUESTS` + `Retry-After`; hesap okunmaz.
- **Eşleşen hesapta deneme satırı yazılamıyor:** yine 202 aynı gövde; bağlantı yazılmaz, e-posta gitmez; uyarı günlüğü.
- **Bekleyen davet / yönetici bağlantısı:** 202; bağlantıya dokunulmaz, e-posta gitmez.
- **SMTP hatası:** yanıt etkilenmez; sonuç satırı `delivery_failed`; bağlantı süresinde dolar.
- **Süresi dolmuş / kullanılmış bağlantı:** 400 `AUTH_LINK_INVALID` (mevcut).
- **Kullanım sırasında hesap kapatıldı:** 409 `AUTH_ACCOUNT_DEACTIVATED` (mevcut).
- **Kullanımda deneme satırı yazılamıyor (R2-8):** 503; parola, bağlantı ve oturumlar değişmez. Aynı kapı davet kabulünü de
  taşıdığı için davet kabulü de denetim deposu yazılamazken 503 olur (bugün olmaz; SQ-24 sahip kararı: K2 aynen, davet kabulü dahil).
- **İstek ile yönetici sıfırlamasının yarışı (R2-7):** okumadan sonra yazılan yönetici bağlantısı koşullu yazımla korunur; istek
  bağlantı yazmaz, e-posta göndermez, yanıt yine 202.

**DL-4**
- **Başka kullanıcının / kiracının `sessionId`'si:** 404 aynı gövde.
- **Jetonsuz:** 401. **Platform / `supplier_user`:** 403. **Hız sınırı:** 429.
- **`sid`'siz jetonla `includeCurrent=false`:** 409 `AUTH_SESSION_CURRENT_UNKNOWN`, hiçbir oturum sonlanmaz.
- **Deneme satırı yazılamıyor:** 503; hiçbir oturum sonlanmaz.
- **Eşzamanlı iki kapatma:** biri sonlandırır, ikincisi 204 / sayı 0.
- **Kapatılan cihazın yenilemesi:** 401, öteki oturumlar çalışır (AC-26).
- **Web vekiline JSON olmayan POST:** 415.
- **"Bu cihaz dahil" sonrası 5 sn içinde giriş:** Auth 401 `AUTH_SESSION_ENDED`; Web giriş sayfası (DL-3) 7 dilde `Auth.Error.SessionEndedRetry`
  ("Oturumlarınız az önce kapatıldı. Birkaç saniye sonra yeniden giriş yapın.") gösterir, parola hatası metnini göstermez (AC-47).

**DL-5 (r7; satır atıfları `9283c3e04`'te)** — ortak sonuç "telafi": eski anahtarın nedeni koşullu yazımla `rotation-incomplete`, yeni
anahtar (varsa ve canlıysa) `rotation-incomplete` ile iptal, yanıt 503 `AUTH_LOGIN_UNAVAILABLE`, uyarı `AUTH_REFRESH_ROTATION_INCOMPLETE`;
eski anahtarla yeniden deneme `:80` dalında 401 `AUTH_SESSION_ENDED`, `RevokeAllByUserAsync` çağrılmaz, öbür oturumlar canlı (AC-51, AC-52).
- **Döndürmeden sonra `CreateAsync` düşer (`:306`):** yeni anahtar yazılmamıştır; telafi yalnız eski anahtarın nedenini çevirir, (b)
  adımı hiçbir satıra dokunmaz. Ekleme yazılıp yanıtı kaybolduysa (b) yeni anahtarı kapatır.
- **Koruma okuması düşer** (kiracı: kullanıcı yeniden okuması `IssuedSessionGuard.cs:96@9283c3e04`, `FindBlockingAsync` `:112`; platform: kullanıcı
  okuması `:32`): yeni anahtar yazılmış ve canlıdır; telafi eski anahtarı çevirir, yeni anahtarı kapatır.
- **Ret dalı yazımı düşer** (`:72` `RevokeIfLiveAsync`, `:79` `GetByTokenAsync`, `:83` `UpdateAsync`): yeni anahtarı `:72` kapattıysa (b) onun
  nedenine dokunmaz; eski anahtar hâlâ `rotated` ise çevrilir; `:83` yazımı uygulanıp hata döndüyse eski anahtar kaydın nedenini taşır ve
  koşullu filtre ona dokunmaz (o neden de `NotTheft`'tedir).
- **Platform yenilemesi (`:306`, `:311`):** aynı telafi; platform korumasının kararı değişmez (AC-55).
- **İstemci iptali** (istek belirteci iptal, depo çağrısı `OperationCanceledException`): telafi istek belirteci olmadan koşar, sonra
  işleyici iptali yeniden fırlatır (AC-56, işleyici düzeyi). MediatR hattı üzerinden dış yanıt bugünkü gibi 500'dür
  (`ExceptionHandlingBehavior.cs:63-73@9283c3e04`); telafi her iki durumda da yapılmıştır.
- **Başka bir yazım eski anahtarın nedenini ya da `ReplacedByTokenHash`'ini değiştirmiş:** telafi dokunmaz (koşullu filtre); yanıt yine 503 (AC-53).
- **Telafi yazımının kendisi düşer:** uyarı `AUTH_REFRESH_ROTATION_COMPENSATION_FAILED` (olay kodu, adım, `TenantId`; e-posta ve kullanıcı
  kimliği yok); yanıt yine 503. Eski anahtar `rotated` kalırsa yeniden deneme bugünkü gibi hırsızlık dalına düşer ve kullanıcının bütün
  oturumları kapanır. **Kalan risk (açıkça kabul):** telafi aynı veritabanına yazar; veritabanının bütünüyle düştüğü durum kapatılmaz (AC-54).
- **Kapsam dışı kalan riskler:** (1) yanıt sunucudan çıktıktan sonra ağda kaybolur (sunucu başarılı, istemci yeni anahtarı almadı) — yeniden
  deneme hırsızlık dalına düşer; bu B / C seçeneklerinin alanıdır, seçilmedi; (2) `TryRotateAsync`'in kendisi fırlatır ve yazımı uygulanmış
  olabilir — sahip kararı `:288-331` ile sınırlı, FU-L; (3) parola karması reddinde eski anahtarın `rotated` kalması (r4 Bilgi 5) istisna
  yolu değildir, DL-5 değiştirmez.

## 14. Authorization Convention

```text
DL-1 değişen kapılar : mevcut [Authorize] + [HasPermission("auth.users.update")] / ("auth.users.delete") — değişmez
DL-1 okuma ucu       : [Authorize] + [HasPermission("auth.users.read")]; actor_type tenant_user
DL-1 iç akış         : /internal/* — kullanıcı jetonu kabul edilmez; ayrı akış anahtarı (SQ-5); Gateway'den dışarı açılmaz
DL-3 istek           : [AllowAnonymous] + [RequestSizeLimit] + PasswordDoorRateLimiter kapısı
DL-3 kullanım        : mevcut POST /api/users/set-password — [AllowAnonymous], kanıt = bağlantı jetonu
DL-4 kendi oturumlar : [Authorize] + actor_type == tenant_user + sub/tenant_id jetondan + SelfServiceRateLimiter (SQ-17, Çekirdek 3 adlı istisnası)
DL-4 yönetici (ops.) : [Authorize] + [HasPermission("auth.user-sessions.read")] / [HasPermission("auth.user-sessions.revoke")] — yalnız elle verilir (SQ-16)
Actor type           : tenant_user; platform_admin / partner_admin / supplier_user → 403 (kendi-oturum uçları)
```

- **PKS-001:** `auth.user-sessions.read` (Tier 1), `auth.user-sessions.revoke` (Tier 3). `auth.*` ad alanı MOD-0018'indir
  (`permission-key-standard.md:96`); Tier 3 eylemi sahip modülün paketinde kaydedilir (`:136-138`) → kayıt MOD-0018 sahibinin kararı
  ve MOD-0018 paketinde (SQ-16 sahip kararı; XMC-001 / MOD-0018 notu Bölüm 0.3). Kataloğa yalnız yönetici uçları yazılırsa girer; iki
  anahtar `ExplicitGrantOnlyPermissions.Keys`'e eklenir, hiçbir rol şablonu, kiracı hazırlaması ya da yetkilendirme eşitlemesi onları
  kendiliğinden vermez (AC-32).
- **Adlı istisna — kendi-oturum uçlarında izin anahtarı yok (SQ-17 sahip kararı 2026-12-15):** `GET /api/auth/sessions`,
  `POST /api/auth/sessions/{sessionId}/revoke`, `POST /api/auth/sessions/revoke-all` `[HasPermission]` yerine `[Authorize]` kullanır —
  AGENTS.md Çekirdek 3'e adlı istisna. Her uç yalnız çağıranın jetondaki `userId` + `tenantId`'siyle sınırlıdır; başka kullanıcının ya
  da kiracının `sessionId`'si 404 (AC-49); başkasının oturumları yalnız SQ-16'daki ayrı izinle görülür. Emsal `AuthController` `logout`
  (`:63-64`), `change-password` (`:72-73`), `me` (`:86-87`), `me/preferences` (`:106-…`); Profil "izin yüzü yok"
  (`Views/Profile/Index.cshtml:9-13`).
- **Anonim uç:** izin anahtarı olamaz; korumalar ölçüttür (AC-15…AC-19, AC-22).
- **UAS-001:** yetkisiz kullanıcıya "Oturumlarım" iskeleti çizilmez; yüklenemezse ret metni.
- **DL-5 (r7):** yetki kapısı değişmez; yenileme ucunun bugünkü kapısı ve aktör denetimleri aynen kalır, yalnız hata yolu eklenir.

## 15. Gateway / API Routing Decision

Karar: **Ocelot rota değişikliği gereksiz; Gateway kod değişikliği gerekli (DL-2, XMC-001).**

- Web ve mobil Gateway 5000 üzerinden çağırır.
- Mevcut rotalar kapsar: `/api/tenant-auth/{everything}` (`ocelot.json:2250-2266`), `/api/auth/{everything}` (`:2269-2277`),
  `/api/users/{everything}` (`:2307-2315`). `ocelot.json` dokunulmaz (XMC-001 kapsamı dışı); DL-2 rota değişikliği gerektirirse ayrı bir `integration-agent` adımı açılır.
- `/internal/token-revocations` Gateway'den geçmez; Gateway onu iç istemci olarak Auth'tan çeker.
- Ara katman `UseAuthentication` (`Program.cs:185`) ile `TenantResolutionMiddleware` (`:186`) arasına girer.
- DL-3: `forgot-password` kiracıyı girişle aynı yoldan alır; kamu listesine (`TenantResolutionMiddleware.cs:438-449`) ekleme
  gerekirse Gateway kod değişikliğidir (XMC-001), DL-3 başında ölçülür (SQ-11).
- DL-5 (r7): Gateway kodu ve rota değişikliği yok; `rotation-incomplete` iptal kaydı nedeni değildir, iç akışa girmez; yenileme ucu
  Gateway iptal denetiminden muaf tutulur (AC-39, DL-2).

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — [DL-2] Kiracı yöneticisi bir kullanıcıyı liste kapısıyla (`SetUserActiveStatusCommand`) devre dışı bıraktıktan sonra, kullanıcının kapatmadan önce aldığı erişim jetonuyla Gateway (5000) üzerinden yapılan kiracı isteği en çok 30 sn içinde (SQ-1; testte artımlı yoklama aralığı + 1 sn) 401 ve `errorCodes` içinde `AUTH_SESSION_ENDED` döner; aynı istek kapatmadan önce 200 döner.
- [ ] AC-2 (zorunlu) — [DL-1] Üç kapı (liste anahtarı, düzenleme formu, silme) şu sırayla yazar: önce-yaz deneme satırı → kullanıcı düzeyi `TokenRevocation` (`deactivated` / `deleted`) → kullanıcı yazımı → canlı yenileme anahtarlarının nedenle iptali → kapanış kaydı → ikinci anahtar taraması → sonuç satırı; silme kapısı da anahtarları iptal eder; arıza enjeksiyonunda iptal kaydı yazılamazsa 503 ve kullanıcı ile anahtarlar değişmez, kullanıcı yazımı düşerse 503 ve iptal kaydı kalır.
- [ ] AC-3 (zorunlu) — [DL-1] Beş kiracı jeton üreticisinin (giriş, MFA, yenileme, zorunlu parola değişimi, kayıt) ürettiği erişim jetonu tam saniye `iat` ve oturumun `RefreshToken.SessionId`'sine eşit `sid` taşır; mevcut claim'ler değişmez; platform jetonları değişmez.
- [ ] AC-4 (zorunlu) — [DL-2] Kiracı izolasyonu: kiracı A'daki kullanıcının iptal kaydı, kiracı B adına aynı `UserId` ile imzalanmış test jetonunu reddettirmez; iptal anahtarı `(TenantId, UserId)` ve `(TenantId, UserId, SessionId)`'dir.
- [ ] AC-5 (zorunlu) — [DL-2] `iat` taşımayan kiracı jetonu, sahibinin süresi dolmamış kullanıcı düzeyi iptal kaydı varsa reddedilir; kaydı yoksa geçer.
- [ ] AC-6 (zorunlu) — [DL-1] `GET /internal/token-revocations` yalnız SQ-5'teki akış anahtarıyla cevap verir; anahtarsız ya da yanlış anahtarlı çağrı 401 alır ve kayıt döndürmez; yanıttaki her kayıt yalnız `id`, `tenantId`, `userId`, `sessionId`, `notBeforeUtc`, `createdAtUtc` alanlarını taşır (e-posta, ad, neden yok), zarf ayrıca yalnız `nextAfter` taşır; `since` verildiğinde `createdAtUtc ≥ since` olan bütün kayıtlar, `all=true` iken süresi dolmamış bütün kayıtlar `after` imleciyle sayfa sayfa döner.
- [ ] AC-7 (zorunlu) — [DL-2] Gateway başlarken süresi dolmamış bütün iptal kayıtlarını yükler; yeniden başlatmadan önce kapatılmış kullanıcının eski jetonu yeniden başlatmadan sonraki ilk istekte 401 alır.
- [ ] AC-8 (zorunlu) — [DL-2] İç akış erişilemezken Gateway son bilinen kümeyle çalışmaya devam eder, eskime eşiği aşılınca `revocation_feed_stale` uyarı günlüğü yazar ve sağlık ucunda "degraded" bildirir (SQ-4); davranış testle sabitlenir.
- [ ] AC-9 (zorunlu) — [DL-1] Kapatılan ya da silinen kullanıcının yenileme isteği 401 alır ve yeni erişim jetonu verilmez.
- [ ] AC-10 (zorunlu) — [DL-1] K2 denetim: üç kapının deneme satırı iş yazımından önce yazılır, yazılamazsa komut 503 döner ve hiçbir şey değişmez; sonuç satırı yeni izde `auth.user.sessions-revoked` olayını, nedeni ve sonlanan anahtar sayısını taşır; mevcut `user_deactivated` / `user_updated` / `user_deleted` olayları adları ve yol b yazımıyla aynen kalır; satırda jeton ve parola yoktur.
- [ ] AC-11 (zorunlu) — [DL-2] Gateway iptal denetimi yalnız kimliği doğrulanmış istekte çalışır; jetonsuz kamu uçları (`/api/tenant-auth/login`, `/api/users/set-password`) ve süresi dolmuş jetonlu istek bugünkü cevabını korur.
- [ ] AC-12 (zorunlu) — [DL-2] İptal denetimi istek başına ağ çağrısı yapmaz; 1 000 000 kayıtlık kümede istek başına ek süre p99 ≤ 1 ms ölçülür; doğrusal tarama sabotajının bu ölçütü kırmızıya çevirdiği koşu REP-001 koşu kaydına yazılır.
- [ ] AC-13 (zorunlu) — [DL-1] `RevokeRoleCommand` hedef kullanıcı için, `RevokePermissionCommand` rolün görünür her sahibi için (platform hesabı hariç) kullanıcı düzeyi `role-revoked` / `permission-revoked` iptal kaydı yazar ve canlı anahtarları bu nedenle iptal eder; `AdminResetPasswordCommand` `admin-reset` kaydı yazar, `ResendUserInvitationCommand` kayıt yazmaz; üç komut iş yazımından önce önce-yaz deneme satırı ve açılış iptal kayıtlarını (izin geri almada görünür her sahip için) yazar, biri yazılamazsa 503 döner ve atama, izin ve parola değişmez; iş yazımından sonraki bir adım düşerse izin geri almanın yeniden denemesi 204 döner ve sahiplerin geri alma öncesi erişim jetonları açılış kayıtlarıyla reddedilir; geri alma öncesi alınmış anahtarın yeniden sunulması 401 alır ve kullanıcının öteki oturumlarını kapatmaz; 6 sn sonra yeniden giriş yapan kullanıcının jetonu daraltılmış izinleri taşır.
- [ ] AC-14 (isteğe bağlı) — [DL-2] SQ-19 kararındaki isteğe bağlı Web kabuğu denetimi yapılırsa Web kabuğu (`ShellAccessFilter`, `TokenBridge`) iptal edilmiş jetonla korumalı sayfa iskeleti çizmez, giriş sayfasına yönlendirir.
- [ ] AC-15 (zorunlu) — [DL-3] `POST /api/tenant-auth/forgot-password` uygun bir kiracı kullanıcısı için tek kullanımlık sıfırlama bağlantısı içeren e-posta gönderir; jeton en az 256 bit rastgeledir, kayıtta yalnız anahtarlı karması ve `PasswordResetLinkKind = SelfService` durur, ömrü 60 dk'dır (SQ-8) ve bağlantı mevcut `/account/set-password` kapısına gider.
- [ ] AC-16 (zorunlu) — [DL-3] Hesap varlığı sızmaz: bilinmeyen adres, başka kiracının adresi, bozuk biçim, pasif / yöneticinin kapattığı / silinmiş / daveti bekleyen / platform / tedarikçi hesabı, bekleyen yönetici bağlantılı hesap ve uygun hesap için yanıt aynı durum kodu (202) ve bayt bayt aynı gövdedir; testte en az 200 ms geciken sahte gönderici ile iki grubun yanıt süresi ortancaları farkı 50 ms'nin altındadır (SQ-13).
- [ ] AC-17 (zorunlu) — [DL-3] Aynı istemciden ve aynı adres kovasından gelen istekler `PasswordDoorRateLimiter`'a eklenen ayrı kapıyla sayılır; sınır aşılınca 429 `AUTH_TOO_MANY_REQUESTS` ve `Retry-After` döner; sınırı aşan istek hesap okumaz ve e-posta göndermez.
- [ ] AC-18 (zorunlu) — [DL-3] İstek parolayı, kilidi ve oturumları değiştirmez; bağlantı alanlarına yalnız bağlantı yoksa, süresi dolmuşsa ya da türü `SelfService` ise yazar; süresi dolmamış `InvitationOrAdmin` bağlantısına dokunmaz ve e-posta göndermez; okuma ile yazım arasına test kancasıyla yazılan yönetici bağlantısı da korunur (koşullu yazım düşer, e-posta gitmez, yanıt 202); mevcut davet ve yönetici sıfırlaması yolları alanı `InvitationOrAdmin` yazar.
- [ ] AC-19 (zorunlu) — [DL-3] Bağlantı mevcut kullanım kapısında (`POST /api/users/set-password`) bir kez kullanılır; ikinci kullanım ve süresi dolmuş bağlantı 400 `AUTH_LINK_INVALID`; kullanım kiracı parola politikasını uygular, canlı yenileme anahtarlarını sonlandırır ve kullanıcı düzeyi `password-reset` iptal kaydı yazar.
- [ ] AC-20 (zorunlu) — [DL-3] Web giriş sayfası kiracı modunda da "Şifremi unuttum" bağlantısını çizer ve `/account/forgot-password`'a gider; istek ve sonuç ekranı en, tr, fr, es, zh, ar, ru dillerinde çizilir; Web Auth'a yalnız Gateway (5000) üzerinden gider.
- [ ] AC-21 (zorunlu) — [DL-3] Kendi-servis e-postası yönetici sıfırlaması metninden ayrı bir metinle ("bu isteği siz yapmadıysanız yok sayın") 7 dilde vardır, kiracı markasını taşır, bağlantının kayıttaki bitiş zamanını yazar ve dili mevcut kuralla seçer: kullanıcının tercih dili, yoksa kiracının dili, yoksa en.
- [ ] AC-22 (zorunlu) — [DL-3] K2 denetim: yalnız eşleşen uygun hesapta, bağlantı yazımından önce önce-yaz deneme satırı yazılır; yazılamazsa yanıt yine aynı 202 gövdesidir, bağlantı yazılmaz ve e-posta gitmez; sonuç satırı `auth.password-reset.requested` (`issued` / `delivery_failed`); eşleşmeyen istek kayıt üretmez; kullanım (davet kabulü dahil) `auth.password-reset.redeemed` önce-yaz satırı yazar ve bu satır yazılamazsa 503 döner, parola, bağlantı ve oturumlar değişmez; satırlarda jeton, bağlantı ve parola yoktur.
- [ ] AC-23 (zorunlu) — [DL-3] Mobil biçimli çağrı (çerezsiz, JSON, kiracı SQ-11'deki kaynaktan) aynı uçta aynı kuralları alır ve bir HTTP testiyle sınanır; v1'de e-postadaki bağlantı telefonun tarayıcısında Web sıfırlama sayfasını açar.
- [ ] AC-24 (isteğe bağlı) — [DL-3] Derin bağlantı (SQ-10 kararında FU-B) yapılırsa e-postadaki bağlantı mobil uygulamada derin bağlantıyla açılır ve uygulama aynı kullanım ucunu çağırır.
- [ ] AC-25 (zorunlu) — [DL-4] `GET /api/auth/sessions` yalnız çağıranın (`sub` + `tenant_id`) canlı oturumlarını döner; her satır `sessionId`, `startedAt` (`SessionStartedAtUtc`, yoksa boş), `lastRefreshedAt`, `expiresAt`, cihaz etiketi, maskeli IP ve `isCurrent` taşır; IPv4 adresinin son iki sekizlisi gizlenir (`85.105.12.34` → `85.105.x.x`), IPv6 adresinin ilk iki grubu dışındakiler gizlenir (`2a02:e0:1:2::5` → `2a02:e0:x:x:x:x:x:x`), `ClientAddressSource` işareti taşımayan oturumda IP boş döner; tam IP yanıtta hiçbir alanda yoktur; başka kullanıcının ya da kiracının oturumu listede görünmez.
- [ ] AC-26 (zorunlu) — [DL-4] `POST /api/auth/sessions/{sessionId}/revoke` o oturumun canlı yenileme anahtarlarını `user-revoked` nedeniyle sonlandırır ve oturum düzeyi iptal kaydı yazar; A ve B oturumu olan kullanıcıda B kapatıldıktan sonra B'nin yenileme denemesi 401 alır, A'nın yenilemesi ve istekleri çalışmaya devam eder; başka kullanıcının ya da kiracının `sessionId`'si 404 alır ve gövdesi var olmayan kimlikle aynıdır.
- [ ] AC-27 (zorunlu) — [DL-4] `POST /api/auth/sessions/revoke-all` varsayılanda (`includeCurrent = false`) şimdiki oturum dışındakileri sonlandırır ve sonlanan her oturum için oturum düzeyi iptal kaydı yazar; `includeCurrent = true` iken hepsini sonlandırır ve kullanıcı düzeyi iptal kaydı yazar; `sid` taşımayan jetonla `includeCurrent = false` 409 `AUTH_SESSION_CURRENT_UNKNOWN` döner ve hiçbir oturumu sonlandırmaz; yanıt sonlanan oturum sayısını taşır.
- [ ] AC-28 (zorunlu) — [DL-4] Üç kendi-oturum ucu jetonsuz 401, platform ya da `supplier_user` jetonuyla 403, kullanıcı başına hız sınırı aşılınca 429 döner; kullanıcı ve kiracı yalnız jetondan (`sub`, `tenant_id`) okunur; uçların yolunda, sorgusunda ve gövdesinde kullanıcı ya da kiracı kimliği alanı yoktur.
- [ ] AC-29 (zorunlu) — [DL-4] Web Profil sayfası (`Views/Profile/Index.cshtml`, `Layout = "_LayoutTenantShell"` açıkça) "Oturumlarım" bölümünde listeyi gösterir; tek kapatma ve "diğer oturumları kapat" ortak onay diyaloğuyla çalışır; cihaz etiketi ve IP `textContent` ile çizilir (HTML işaretli User-Agent metin olarak görünür); vekil POST uçları JSON olmayan gövdeye 415 döner; yüklenirken iskelet, sonra liste görünür; metinler 7 dildedir ve RESX parite testi geçer.
- [ ] AC-30 (zorunlu) — [DL-4] K2 denetim: `RevokeOwnSessionCommand` ve `RevokeAllOwnSessionsCommand` önce-yaz deneme satırı yazar; yazılamazsa 503 döner ve hiçbir oturum sonlanmaz; olaylar `auth.session.revoked` ve `auth.sessions.revoked-all`.
- [ ] AC-31 (zorunlu) — [DL-4] Profil sayfasının UXH-001 yardım metnine "Oturumlarım" adımı 7 dilde eklenir; tur yoktur.
- [ ] AC-32 (isteğe bağlı) — [DL-4] Yönetici uçları yazılırsa `GET /api/users/{id}/sessions` yalnız `auth.user-sessions.read`, `POST /api/users/{id}/sessions/revoke-all` yalnız `auth.user-sessions.revoke` ile çalışır; bu izni olmayan yönetici (`auth.users.read` ve `auth.users.update` sahibi dahil) 403 alır; başka kiracının kullanıcısı 404 alır ve gövdesi var olmayan kimlikle aynıdır; iki anahtar `ExplicitGrantOnlyPermissions.Keys`'tedir ve kiracı hazırlaması, varsayılan rol şablonları ve yetkilendirme eşitlemesi koşulduktan sonra hiçbir rol onları taşımaz; toplu kapatma kullanıcı düzeyi `admin-revoked` iptal kaydı ve önce-yaz `auth.sessions.revoked-by-admin` satırı yazar.
- [ ] AC-33 (zorunlu) — [DL-1] `deactivated`, `deleted`, `password-reset`, `admin-reset`, `role-revoked`, `permission-revoked`, `user-revoked`, `user-revoked-all`, `admin-revoked`, `logout` nedenleriyle iptal edilmiş bir yenileme anahtarı yeniden sunulduğunda yenileme 401 `AUTH_SESSION_ENDED` döner ve `RevokeAllByUserAsync` çağrılmaz; yeniden etkinleştirilip yeniden giriş yapan kullanıcının yeni oturumu, kapatmadan kalan eski anahtarın yeniden sunulmasıyla düşmez; `rotated` nedenli anahtarın yeniden sunulması bugünkü gibi bütün oturumları kapatır.
- [ ] AC-34 (zorunlu) — [DL-1] İptal ile giriş / yenileme / MFA / zorunlu parola değişimi yarışı test kancası ve sahte saatle dört vektörde ölçülür: (1) okuma açılış kaydından önce, kapatma akışı açılış kaydından sonra çağrı bitene kadar bekletilir, koruma açılış kaydından sonra koşar → çağrı 401 alır; (2) açılış kaydının `NotBeforeUtc`'si işleyici başlangıcından 6 sn önce, okuma kullanıcı yazımından önce, kullanıcı yazımı korumadan önce, kapatma akışı kullanıcı yazımından sonra çağrı bitene kadar bekletilir → çağrı 401 alır; (3) açılış kaydının `NotBeforeUtc`'si işleyici başlangıcından 6 sn önce, okuma açılış kaydından sonra, koruma kullanıcı yazımından önce, kapanış kaydından önce sahte saat en az 1 ms ilerletilir → çağrı jeton alır, çağrının sonunda canlı yenileme anahtarı kalmaz ve verilen erişim jetonu kayıtlar üzerinden `iat < ceil(NotBeforeUtc)` kuralıyla reddedilir; (4) giriş ile kullanıcı yazımı olmayan `user-revoked-all` kaydı yarışır, açılış kaydı işleyici başlangıcından 6 sn önce, yeni anahtar anahtar iptalinden sonra ve kapanış kaydından önce yazılır, koruma kapanış kaydından önce koşar → çağrının sonunda canlı yenileme anahtarı kalmaz; kapatma akışı açılış kaydı → kullanıcı yazımı → anahtar iptali → kapanış kaydı → ikinci anahtar taraması sırasıyla yazar.
- [ ] AC-35 (zorunlu) — [DL-1] `GET /api/users/{id}/access-history` (`auth.users.read`) hedef kullanıcının yeni izdeki satırlarını zaman sırasıyla, sonuçlanmamış denemeyi "sonuçlanmadı" göstererek döner; izin yoksa 403, başka kiracının kullanıcısı 404 (var olmayanla aynı gövde); okuma merkezi günlüğe meta-denetim satırı bırakır, teslim edilemezse 503.
- [ ] AC-36 (zorunlu) — [DL-2] Gateway karşılaştırması tam saniyededir: `NotBeforeUtc = T.700` için `iat = T` olan jeton reddedilir, `iat = T + 1` olan jeton geçer; `NotBeforeUtc = T.000` için `iat = T` olan jeton geçer, `iat = T − 1` olan jeton reddedilir.
- [ ] AC-37 (zorunlu) — [DL-2] Kayıpsız okuma: son yoklamanın gördüğü en büyük `CreatedAtUtc`'den 60 sn eski `CreatedAtUtc` ile sonradan eklenen kayıt bir sonraki artımlı yoklamada, 10 dk eski `CreatedAtUtc` ile sonradan eklenen kayıt en geç bir sonraki tam yüklemede kümeye girer ve o kullanıcının eski jetonu 401 alır; aynı kayıt iki kez gelirse küme tek girdi tutar.
- [ ] AC-38 (zorunlu) — [DL-2] Soğuk başlangıç: Auth erişilemezken başlayan Gateway en çok 30 sn ilk tam yüklemeyi bekler, sonra hizmete girer, sağlık ucunda "degraded" ve `revocation_feed_cold` uyarısı verir (SQ-26); Auth erişilebilir olunca ilk tam yükleme yapılır ve sağlık "healthy" olur.
- [ ] AC-39 (zorunlu) — [DL-2] `/api/auth/refresh-token` ve `/api/auth/logout` istekleri `Authorization` başlığında ya da erişim çerezinde iptal edilmiş jeton taşısa da Gateway iptal denetiminden 401 almaz, Auth'a ulaşır ve cevabı Auth verir.
- [ ] AC-40 (zorunlu) — [DL-2] Uçtan uca: `password-reset` (DL-3 kullanım kapısı) ve `user-revoked` (DL-4 tek kapatma) kayıtları dahil her kayıt türü, ilgili dilim main'de olduğunda, Gateway'de AC-1 süresinde 401'e dönüşür; dilim yoksa vaka kurgusal kayıtla sınanır.
- [ ] AC-41 (zorunlu) — [DL-3] Kendi-servis e-postası istek bittikten sonra, `HttpContext` ve kiracı bağlamı olmadan gönderildiğinde de doğru kiracının markasını ve AC-21 diliyle doğru metni taşır; kiracı ve dil gönderime parametreyle verilir.
- [ ] AC-42 (zorunlu) — [DL-4] `POST /api/auth/logout` sunulan oturum için oturum düzeyi `logout` iptal kaydı yazar ve o oturumun erişim jetonu AC-1 süresinde 401 alır; `logout` nedeni "hırsızlık değil" kümesine girer.

- [ ] AC-43 (zorunlu) — [DL-1] Oturum düzeyi iptal kaydı ve o oturumun anahtar iptali, aynı oturumun yenilemesinde `TryRotateAsync` ile `CreateAsync` arasına test kancasıyla yerleştirildiğinde yenilemenin yazdığı yeni anahtar çağrı sonunda iptal edilmiştir; yenileme 401 alır ya da verdiği erişim jetonunun `iat`'i kapanış kaydının `ceil(NotBeforeUtc)`'sinden küçüktür; koruma yenilemeyi reddettiyse döndürülen eski anahtarın nedeni `rotated` değil kaydın nedenidir ve o anahtarın yeniden sunulması 401 alır, kullanıcının öteki oturumlarını kapatmaz; aynı kullanıcının başka oturumunun yenilemesi etkilenmez.
- [ ] AC-44 (zorunlu) — [DL-1] İç akış, aynı `CreatedAtUtc` değerini paylaşan kayıtlar dahil `limit`'in en az üç katı kayıtta, `since` ve `all=true` için `after` imleciyle sayfa sayfa okunduğunda her kaydı tam bir kez ve `(CreatedAtUtc, Id)` artan sırada döner; son sayfada `nextAfter` boştur; bozuk imleç 400 alır.
- [ ] AC-45 (zorunlu) — [DL-2] Gateway yoklayıcısı, örtüşme penceresinde `limit`'ten çok kayıt varken her artımlı yoklamada son sayfaya kadar okur ve bir sonraki yoklamaya kadar bütün kayıtları kümeye alır; tam yükleme son sayfadan önce hata alırsa küme önceki hâliyle kalır, kısmi küme hiçbir istekte kullanılmaz ve uyarı günlüğü yazılır.

- [ ] AC-46 (zorunlu) — [DL-1] Koruma `password-reset` ve `admin-reset` nedenli kayıtları yok sayar (`password-changed` `TokenRevocation.Reason` kümesinde yoktur; kendi parola değişimi kayıt yazmaz, SQ-6; yalnız yenileme anahtarlarında geçer): böyle bir kullanıcı düzeyi kayıttan sahte saatle 1 sn sonra yeni parolayla başlayan giriş (davet kabulünden sonraki ilk giriş dahil) 200 alır ve canlı anahtar bırakır; aynı kayıtla yarışan ve eski parola karmasını okumuş giriş 401 alır ve anahtarı iptal edilir; `user-revoked-all` ya da `admin-revoked` nedenli kullanıcı düzeyi kayıttan 1 sn sonra başlayan giriş 401 ve `errorCodes` içinde `AUTH_SESSION_ENDED` alır, 6 sn sonra başlayan giriş 200 alır.
- [ ] AC-47 (zorunlu) — [DL-3] Web giriş sayfası, giriş 401 `AUTH_SESSION_ENDED` ile reddedildiğinde en, tr, fr, es, zh, ar, ru dillerinde `Auth.Error.SessionEndedRetry` metnini ("Oturumlarınız az önce kapatıldı. Birkaç saniye sonra yeniden giriş yapın.") gösterir ve parola hatası metnini göstermez; RESX parite testi geçer.
- [ ] AC-48 (zorunlu) — [DL-4] Oturumun IP'si ve cihaz bilgisi o oturumun `refreshTokens` satırlarında durur (tek kopya MFA meydan okumasıdır ve bitişinden 1 sa sonra TTL ile silinir); kiracı oturumu herhangi bir nedenle sonlandığında (çıkış, tek ya da toplu kapatma, kapatma, silme, sıfırlama, kendi parola değişimi, rol / izin geri alma, yeniden sunum dalı, r7.1: DL-5 döndürme sonrası hata telafisi `rotation-incomplete`) o oturumun döndürülmüşler dahil bütün satırlarında `CreatedByIp`, `RevokedByIp` ve `UserAgent` aynı iptal yazımında boşaltılır (r7.3 istisnası — `rotation-incomplete` sonlanması: "aynı iptal yazımında" kuralı bu sonlanma için geçerli değildir; R4-3 kapsamındadır, boşaltmanın biçimi, yeri ve platform dalı DL-4 başında tasarlanır, Bölüm 20 FU-M; `TryMarkRotationIncompleteAsync`'in kendisi boşaltma yapmaz, AC-53); sonlanmamış satır `ExpiresAt` anında TTL indeksiyle silinmeye uygundur ve testte yoklamayla en çok 120 sn içinde yoktur; platform hesabı satırları değişmez; denetim satırına tam IP yazılmaz.

- [ ] AC-49 (zorunlu) — [DL-4] Kendi-oturum uçları `[Authorize]` ile çalışır ve `[HasPermission]` taşımaz; aynı kiracıdaki başka kullanıcının `sessionId`'siyle `POST /api/auth/sessions/{sessionId}/revoke` 404 alır, başka kiracıdaki kullanıcının `sessionId`'siyle 404 alır, iki gövde var olmayan kimlikle bayt bayt aynıdır ve iki oturum da canlı kalır; `GET /api/auth/sessions` ve `POST /api/auth/sessions/revoke-all` yalnız çağıranın `userId` + `tenantId` oturumlarını okur ve sonlandırır.
- [ ] AC-50 (zorunlu) — [DL-1] `TokenRevocation` kaydının `ExpiresAtUtc`'si `NotBeforeUtc + 24 sa 30 sn`'dir ve `ExpiresAtUtc` üzerinde `ExpireAfter = 0` TTL indeksi vardır; geçmiş `ExpiresAtUtc` ile yazılan kayıt yoklamayla en çok 120 sn içinde koleksiyonda yoktur, süresi geçmemiş kayıt durur; aynı olayın `authAuditLogs` satırları kayıt silindikten sonra da erişim geçmişi ucundan okunur; `authAuditLogs` koleksiyonunda TTL indeksi yoktur.

- [ ] AC-51 (zorunlu) — [DL-5] Kiracı yenilemesinde `TryRotateAsync` başarılı olduktan sonra arıza enjeksiyonuyla şu dört noktadan biri fırlattığında — (1) korumanın `FindBlockingAsync`'i, (2) korumanın kullanıcı yeniden okuması, (3) yeni anahtarın `CreateAsync`'i, (4) koruma bir iptal kaydıyla reddederken ret dalındaki eski anahtar `UpdateAsync`'i — yenileme 503 ve `errorCodes` içinde `AUTH_LOGIN_UNAVAILABLE` döner, yanıt gövdesinde e-posta, kullanıcı kimliği ve anahtar yoktur; sunulan eski anahtarın `RevokedReason`'ı `rotation-incomplete`'tir, `RevokedAt`'ı ve `ReplacedByTokenHash`'i döndürmedeki değerdir; vektör (1) ve (2)'de yeni anahtar `rotation-incomplete` ile, vektör (4)'te kaydın nedeniyle iptal edilmiştir; vektör (3)'te yeni karmalı satır yoktur; çağrının sonunda o oturumun hiçbir anahtarı canlı değildir.
- [ ] AC-52 (zorunlu) — [DL-5] AC-51'in her vektöründen sonra aynı eski anahtarla yapılan ikinci yenileme 401 ve `errorCodes` içinde `AUTH_SESSION_ENDED` alır ("Security violation detected" metni değil); `RevokeAllByUserAsync` çağrılmaz: aynı kullanıcının arızadan önce açılmış ikinci oturumunun anahtarı canlı kalır ve o anahtarla yenileme başarılıdır. `rotation-incomplete` `SessionRevocationReasons.NotTheft` kümesindedir; `Recorded` ve `CoveredByPasswordCheck` kümelerinde değildir ve telafi `TokenRevocation` kaydı yazmaz.
- [ ] AC-53 (zorunlu) — [DL-5] Telafinin neden yazımı koşullu ve atomiktir: tek belge güncellemesi, filtre `Id == rotatedTokenId` VE `TenantId == tenantId` VE `IsDeleted == false` VE `RevokedReason == "rotated"` VE `ReplacedByTokenHash == replacedByTokenHash` (bu isteğin yeni karması; Bölüm 5 DL-5 ile birebir), değişen alan yalnız `RevokedReason` (ve `UpdatedAt`). Döndürme ile arıza arasında eski anahtarın nedeni test kancasıyla `admin-reset` yapılmışsa telafiden sonra neden `admin-reset` kalır; `ReplacedByTokenHash`'i başka bir karmaya çevrilmişse neden `rotated` kalır; iki vakada da yanıt 503'tür. r7.3, eşleşen vaka (depo üyesi düzeyi): `TryMarkRotationIncompleteAsync` DI'dan çözülen `IRefreshTokenRepository` üzerinden doğrudan çağrılır ve `true` döner; eşleşen satırda yalnız `RevokedReason` (`rotation-incomplete`) ve `UpdatedAt` değişir, `CreatedByIp`, `RevokedByIp`, `UserAgent`, `RevokedAt` ve `ReplacedByTokenHash` önceki değerinde kalır; aynı oturumun öteki satırları hiç değişmez. Telafi bütün belge yazımı (`UpdateAsync` / `ReplaceOneAsync`) kullanmaz.
- [ ] AC-54 (zorunlu) — [DL-5] Telafinin neden yazımı (yeni üye) arıza enjeksiyonuyla fırlattığında yanıt yine 503 `AUTH_LOGIN_UNAVAILABLE`'dır ve bir uyarı kaydı `EventCode=AUTH_REFRESH_ROTATION_COMPENSATION_FAILED`, adım ve `TenantId` ile yazılır; eski anahtar `rotated` kalır (kalan risk, Bölüm 13). İki vaka: AC-51 vektör (3) ile (yeni anahtar hiç yazılmamış) ve AC-51 vektör (1) ile (r7.1: yeni anahtar yazılmış ve canlı; (a) düşer; yeni anahtar yine `rotation-incomplete` ile iptal edilir — "(a) düşse de (b) denenir" kuralı). Başarılı telafide bir uyarı kaydı `EventCode=AUTH_REFRESH_ROTATION_INCOMPLETE` ve `TenantId` ile yazılır. İki kayıtta da e-posta, kullanıcı kimliği, anahtar ve karma yoktur.
- [ ] AC-55 (zorunlu) — [DL-5] Platform yöneticisi yenilemesinde (`platform_admin`) döndürmeden sonra `CreateAsync` ya da platform korumasının kullanıcı okuması fırlattığında aynı telafi uygulanır: 503 `AUTH_LOGIN_UNAVAILABLE`, eski anahtar `rotation-incomplete`, yeni anahtar yazıldıysa iptal; aynı eski anahtarla ikinci yenileme 401 `AUTH_SESSION_ENDED` alır ve hesabın öteki platform oturumu canlı kalır. Platform korumasının kuralı değişmez: döndürmeden sonra parola değişmişse platform yenilemesi bugünkü gibi 401 alır, telafi çalışmaz ve eski anahtar `rotated` kalır; mevcut platform yenileme testleri değişmeden geçer.
- [ ] AC-56 (zorunlu) — [DL-5] Ölçüm noktası işleyici düzeyidir (r7.1): test `RefreshTokenCommandHandler`'ı (`IRequestHandler<RefreshTokenCommand, Response<AuthResponse>>`) DI'dan doğrudan çözer — MediatR hattından geçmez — ve bir `CancellationTokenSource`'un belirteciyle çağırır; test kancası döndürmeden sonra bu belirteci iptal eder ve sonraki çağrı `OperationCanceledException` fırlatır. Beklenen: işleyiciden `OperationCanceledException` fırlar **ve** telafi yapılmıştır — eski anahtar `rotation-incomplete`, yeni anahtar yazıldıysa iptal; aynı eski anahtarla sonraki yenileme 401 `AUTH_SESSION_ENDED` alır ve aynı kullanıcının ikinci oturumu canlı kalır. Bilgi: MediatR hattı üzerinden aynı iptal bugünkü gibi 500 yanıtına çevrilir (`ExceptionHandlingBehavior`); bu ölçütün iddiası değildir.

## 17. Test Expectations

| AC | Test (öneri adı) | Tür | Sabotaj (üretim kodu → test kırmızı) |
|---|---|---|---|
| AC-1 | Gateway `SessionRevocationEndToEndTests` (Auth + Gateway, gerçek Mongo, sahte saat) | HTTP (iki uygulama) | ara katmanda `RevocationSet` denetimi kaldırılır |
| AC-2 | `SessionRevocation/ThreeDoorsOrderedWriteTests` (liste, form, silme; üç arıza noktası) | işleyici + gerçek Mongo + arıza enjeksiyonu | `DeleteUserCommandHandler`'da iptal yazımı kaldırılır (bugünkü kod kırmızı) / sıra "kullanıcı yazımı → iptal kaydı" yapılır (AC-34 ile birlikte kırmızı) |
| AC-3 | `SessionRevocation/TenantTokenCarriesIatSidTests` (beş üretici) | TokenService + JWT çözümü | `sid` yazılmaz / `ForcedChangeTenantPassword` eski aşırı yüklemeyi çağırır |
| AC-4 | Gateway `RevocationTenantIsolationTests` | birim | anahtardan `TenantId` çıkarılır |
| AC-5 | Gateway `LegacyTokenWithoutIatTests` | birim | `iat` yoksa koşulsuz geç |
| AC-6 | `SessionRevocation/InternalRevocationFeedHttpTests` (alan denetimi kayıt düzeyinde; zarfta yalnız `nextAfter`) | HTTP | anahtar denetimi kaldırılır / kayda `reason` eklenir / `since` sınırı `>` yapılır |
| AC-7 | Gateway `RevocationBootstrapTests` | arka plan hizmeti + sahte Auth | başlangıç tam yüklemesi atlanır |
| AC-8 | Gateway `RevocationFeedOutageTests` | sahte Auth (hata, zaman aşımı) | hata durumunda küme boşaltılır / uyarı yazılmaz |
| AC-9 | `SessionRevocation/RefreshRefusedAfterDeactivationTests` (r6: "anahtar iptali düştü" arıza vektörü dahil — kullanıcı pasif, anahtar canlı kalmış; DL-1'den sonra kapatma anahtarları nedenle iptal ettiği için yenileme normalde `RefreshTokenCommandHandler.cs:68-79`'da reddedilir, `:121` yalnız bu arıza vakasında tek bekçidir, Bölüm 13) | işleyici + arıza enjeksiyonu | `RefreshTokenCommandHandler.cs:121` denetimi kaldırılır → "anahtar iptali düştü" vakası kırmızı |
| AC-10 | `SessionRevocation/RevocationAuditFailClosedTests` + `ExistingUserEventsUnchangedTests` + `AuditTrailStandardTests` | arıza enjeksiyonu + mimari | yazıcı hatası yutulur / deneme satırı iş yazımından sonraya alınır / `UserAuditEvents.Deactivated` yeniden adlandırılır |
| AC-11 | Gateway `UnauthenticatedRequestUnchangedTests` | ara katman | denetim kimlik doğrulama koşulsuz çalışır |
| AC-12 | Gateway `RevocationLookupBudgetTests` (N = 1 000 000) | mikro ölçüm, kırmızı koşu kayıtlı | küme yerine liste taraması; kırmızı vermezse ölçüt bekçi sayılmaz, N büyütülür |
| AC-13 | `SessionRevocation/RoleAndPermissionRevokeTests` (rol, izin × üç sahip + bir platform hesabı, yönetici sıfırlaması, davet yeniden gönderimi; arıza enjeksiyonu) | işleyici + gerçek Mongo | açılış kaydı iş yazımından sonraya alınır → kayıt arızası vakasında izin silinmiş, kırmızı / `RevokeRoleCommandHandler` nedensiz `RevokeAllByUserAsync`'e geri döner → yeniden sunum öteki oturumu kapatır, kırmızı / `RevokePermissionCommandHandler` kayıt yazmaz → kayıt vakası kırmızı / `VisibleUserIdsAsync` süzgeci kaldırılır → platform hesabı vakası kırmızı / deneme satırı iş yazımından sonraya alınır → 503 vakası kırmızı |
| AC-14 | Web `ShellAccessFilterRevocationTests` (SQ-19) | Web filtre | filtre denetimi kaldırılır |
| AC-15 | `PasswordRecovery/RequestIssuesSingleUseHashedLinkTests` | işleyici + gerçek Mongo | düz jeton saklanır / tür `SelfService` yazılmaz |
| AC-16 | `PasswordRecovery/UniformAnswerTests` (on vaka) + `UniformTimingBandTests` (sahte gönderici ≥ 200 ms) | HTTP + süre bandı | uygunsuz hesapta ayrı kod / gönderim istek içinde beklenir |
| AC-17 | `PasswordRecovery/ForgotPasswordRateLimitTests` | HTTP | kapı çağrısı kaldırılır / hesap okumasından sonraya alınır |
| AC-18 | `PasswordRecovery/RequestDoesNotTouchCredentialTests` + `PendingAdminLinkNotOverwrittenTests` + `AdminLinkWrittenDuringRequestTests` (test kancası) + `AdminPathsWriteInvitationOrAdminKindTests` | işleyici + gerçek Mongo | istek `AdminPasswordReset` yoluna bağlanır / tür denetimi kaldırılır / `ExpectedResetLink` koşulu filtreden çıkarılır → yarış vakası kırmızı |
| AC-19 | `PasswordRecovery/RedemptionEndsSessionsAndWritesRevocationTests` | HTTP + gerçek Mongo | kullanım kapısında iptal kaydı yazımı kaldırılır |
| AC-20 | Web `TenantForgotPasswordPageTests` + vitest + RESX parite | Web + frontend | kiracı modunda bağlantı koşulu geri konur |
| AC-21 | `PasswordRecovery/SelfServiceEmailTemplateTests` (7 dil, bitiş, dil sırası) | şablon | bir dilde metin silinir / yönetici metni kullanılır / istek dili kullanıcı dilinin önüne alınır |
| AC-22 | `PasswordRecovery/RequestAuditFailClosedTests` + `RedemptionAuditFailClosedTests` | arıza enjeksiyonu | deneme satırı başarısızken bağlantı yazılır / eşleşmeyen istek satır yazar / istekte yazılamayınca 503 döner / kullanımda yazıcı hatası yutulur → parola değişir, kırmızı |
| AC-23 | `PasswordRecovery/MobileShapedRequestHttpTests` | HTTP (çerezsiz, `X-Tenant-Id`) | uç çerez ister |
| AC-24 | mobil sözleşme testi (SQ-10) | — | — |
| AC-25 | `Sessions/OwnSessionsListHttpTests` (IPv4, IPv6, boş IP, `ClientAddressSource` boş vektörleri) | HTTP + gerçek Mongo | sorgudan `UserId` ya da `TenantId` filtresi çıkarılır / maske yalnız son sekizliyi gizler → `85.105.12.x` vakası kırmızı / IPv6 maskesi kaldırılır → kırmızı / `ClientAddressSource` denetimi kaldırılır → kaynağı bilinmeyen satırın IP'si görünür, kırmızı |
| AC-26 | `Sessions/RevokeOwnSessionHttpTests` (öteki kullanıcının `sessionId`'si; A/B yenileme vakası) | HTTP + gerçek Mongo | sahiplik denetimi kaldırılır / `user-revoked` "hırsızlık değil" kümesinden çıkarılır → A'nın yenilemesi 401 |
| AC-27 | `Sessions/RevokeAllOwnSessionsTests` | işleyici + Gateway kümesi | oturum düzeyi kayıtlar yazılmaz → öteki cihazın erişim jetonu geçer / `sid` yokken hepsi kapatılır |
| AC-28 | `Sessions/OwnSessionEndpointsActorTests` | HTTP | aktör denetimi kaldırılır |
| AC-29 | Web `ProfileSessionsPartialTests`, `ProfileSessionsProxyContentTypeTests`, vitest (iskelet, onay diyaloğu, UAS-001, `textContent`), RESX parite | frontend | `Layout` satırı silinir / `innerHTML` kullanılır / JSON denetimi kaldırılır / bir dilden anahtar silinir |
| AC-30 | `Sessions/SessionRevokeAuditFailClosedTests` | arıza enjeksiyonu | yazıcı hatası yutulur |
| AC-31 | sayfa yardımı testi (UXH-001) | frontend | bir dilden yardım anahtarı silinir |
| AC-32 | `Sessions/AdminUserSessionsHttpTests` + `UserSessionsPermissionsExplicitOnlyTests` (hazırlama, rol şablonları, eşitleme sonrası bütün roller) | HTTP + gerçek Mongo | `[HasPermission]` kaldırılır → izinsiz yönetici vakası kırmızı / kiracı filtresi çıkarılır → başka kiracı vakası kırmızı / anahtarlar `ExplicitGrantOnlyPermissions.Keys`'ten çıkarılır → Admin şablonu anahtarı alır, kırmızı |
| AC-33 | `SessionRevocation/NonTheftReasonsRefreshTests` (her neden ayrı; yeniden etkinleştirme vakası; `rotated` kontrol vakası) | işleyici + gerçek Mongo | bir neden kümeden çıkarılır / kapı `RevokeAllByUserAsync`'i nedensiz çağırır → yeni oturum düşer |
| AC-34 | `SessionRevocation/DeactivationLoginRaceTests` (dört vektör; vektör 1–3 dört üretici, vektör 4 giriş — DL-4 nedeni yazıcı doğrudan sürülerek üretilir; test kancası + sahte saat, kapanış kaydından önce ≥ 1 ms ilerletilir) | işleyici + gerçek Mongo | korumadan kayıt denetimi kaldırılır → (1) kırmızı / aktiflik denetimi kaldırılır → (2) kırmızı / kapanış kaydı kaldırılır → (3) kırmızı / ikinci anahtar taraması kaldırılır → (4) kırmızı / `ForcedChangeTenantPassword` korumayı çağırmaz → o üreticinin (1) ve (2) vakaları kırmızı |
| AC-35 | `SessionRevocation/AccessHistoryHttpTests` | HTTP | `[HasPermission]` kaldırılır / kiracı filtresi çıkarılır / meta-denetim hatası yutulur |
| AC-36 | Gateway `RevocationSecondRoundingTests` (dört vektör) | birim | `ceil` yerine `floor` → `T.700`/`T` vektörü kırmızı / `<` yerine `<=` → `T.000`/`T` vektörü kırmızı |
| AC-37 | Gateway `RevocationLateVisibilityTests` | sahte Auth (sıra dışı ekleme) | örtüşme penceresi 0 yapılır → 60 sn vakası kırmızı; tam yükleme kaldırılır → 10 dk vakası kırmızı; tekilleştirme kaldırılır → sayım vakası kırmızı |
| AC-38 | Gateway `RevocationColdStartTests` | arka plan hizmeti + sahte Auth | ilk yükleme başarısızken sağlık "healthy" bildirilir / uyarı yazılmaz |
| AC-39 | Gateway `AuthLifecyclePathsBypassRevocationTests` (başlık + çerez) | ara katman | muafiyet kaldırılır |
| AC-40 | Gateway `RevocationKindsEndToEndTests` | HTTP (iki uygulama) | oturum düzeyi eşleşme (`sid`) kaldırılır |
| AC-41 | `PasswordRecovery/BackgroundSendCarriesTenantTests` | e-posta hizmeti, `HttpContext` yok | gönderim kiracıyı `ITenantContext`'ten okur |
| AC-42 | `Sessions/LogoutWritesSessionRevocationTests` (SQ-23) | HTTP + Gateway kümesi | çıkışta kayıt yazılmaz |
| AC-43 | `SessionRevocation/SessionRevokeRefreshRaceTests` (test kancası `TryRotateAsync` ile `CreateAsync` arasında; kontrol vakası öteki oturum; eski anahtarın yeniden sunumu) | işleyici + gerçek Mongo | korumadan oturum düzeyi kayıt denetimi **ve** ikinci anahtar taraması kaldırılır → yeni anahtar canlı kalır, kırmızı; yalnız biri kaldırılınca hangi vakanın kırmızı olduğu kayda geçer / eski anahtarın nedeni yeniden yazılmaz → yeniden sunum öteki oturumu kapatır, kırmızı |
| AC-44 | `SessionRevocation/InternalRevocationFeedPagingTests` (3 × limit + eşit `CreatedAtUtc`) | HTTP + gerçek Mongo | `after` yok sayılır → ilk sayfa tekrar eder, kırmızı / sıralamadan `Id` çıkarılır → eşit zamanlı kayıt atlanır ya da tekrarlanır, kırmızı |
| AC-46 | `SessionRevocation/PasswordReasonGuardTests` (DL-4 nedenleri yazıcı doğrudan sürülerek; sahte saat; iki neden × giriş, davet kabulü sonrası giriş, 1 sn / 6 sn) | işleyici + HTTP | parola nedenleri yok sayılmaz → sıfırlama sonrası giriş vakası kırmızı / parola karması denetimi kaldırılır → yarışan eski karmalı giriş vakası kırmızı / kayıt denetimi kaldırılır → `user-revoked-all` 1 sn vakası kırmızı / ret kodu yazılmaz → kod vakası kırmızı |
| AC-47 | Web `LoginSessionEndedRetryMessageTests` + RESX parite (7 dil) | Web | eşleme genel `Auth.Error.SessionEnded`'e geri döner (`AuthGateway.cs:39`) → belirli anahtar vakası kırmızı / bir dilden anahtar silinir → parite kırmızı |
| AC-48 | `Sessions/SessionPersonalDataRetentionTests` (her sonlanma nedeni; döndürülmüş satırlar; platform satırı kontrol vakası; TTL yoklaması ≤ 120 sn; r7.3: `rotation-incomplete` vakası DL-4 başında FU-M ile yazılır) | işleyici + gerçek Mongo | iptal yazımında `CreatedByIp` boşaltılmaz → kırmızı / döndürmede yeni satır IP taşır ama oturum sonunda yalnız son satır boşaltılır → eski satır vakası kırmızı / TTL indeksi kaldırılır → süre vakası kırmızı |
| AC-49 | `Sessions/OwnSessionOwnershipHttpTests` (aynı kiracı başka kullanıcı, başka kiracı, var olmayan kimlik) | HTTP + gerçek Mongo | sorgudan `UserId` filtresi kaldırılır → başka kullanıcı vakası kırmızı / `TenantId` filtresi kaldırılır → başka kiracı vakası kırmızı / ret gövdesi ayrışır → bayt eşitliği vakası kırmızı |
| AC-50 | `SessionRevocation/TokenRevocationTtlTests` + `AuthAuditLogsHasNoTtlTests` | gerçek Mongo + mimari | `ExpiresAtUtc` hesabı değişir (ör. + 7 gün) → süre vakası kırmızı / TTL indeksi kaldırılır → silinme vakası kırmızı / `authAuditLogs`'a TTL indeksi eklenir → kırmızı |
| AC-45 | Gateway `RevocationFeedPagingTests` (örtüşmede > limit; tam yüklemede ikinci sayfada hata) | sahte Auth | yoklayıcı ilk sayfadan sonra durur → kırmızı / tam yükleme sayfa sayfa kümeye yazar → kısmi küme vakası kırmızı |
| AC-51 | `SessionRevocation/RefreshRotationCompensationTests` — dört hata vektörü ayrı ayrı: (1) `RevocationFaults.Fail("ITokenRevocationRepository.FindBlockingAsync", tenant)`; (2) `Fail("IUserRepository.GetByIdAndTenantAsync", tenant, afterCalls: 1)` — `9283c3e04`'te işleyici `:143` birinci, koruma `:96` ikinci çağrı olarak okunuyor, sayı DL-5 başında ölçülür; (3) `Fail("IRefreshTokenRepository.CreateAsync", tenant)`; (4) yoklama `IssuerAfterRotation`'da oturum düzeyi `user-revoked` kaydı (emsal `SessionRevokeRefreshRaceTests`) + `Fail("IRefreshTokenRepository.UpdateAsync", tenant)`. Vektör (3) ve (4) `TenantsOf`'a `RefreshToken` eklenmesini ister (Bölüm 5 DL-5) | işleyici + gerçek Mongo + arıza enjeksiyonu | S7: telafi bloğu 503 yerine istisnayı yeniden fırlatır → dört vektör 500 ile kırmızı / S8: (b) satırı silinir → vektör (1) ve (2)'de yeni anahtar canlı kalır, kırmızı |
| AC-52 | aynı dosya, her vektörde ikinci yenileme + ikinci oturumun yenilemesi (`_host.KeyAsync(other, tenant)` canlı, `RefreshAsync(account, other)` başarılı; r7.1: ikinci yenilemelerden önce `_host.Faults.Clear()` — `RevocationFaults` sayacı sıfırlanınca arıza kalıcıdır) + küme üyeliği birim denetimi | işleyici + gerçek Mongo | S1 ve S2 (aşağıda) → ikinci yenileme "Security violation detected", ikinci oturum iptal, kırmızı |
| AC-53 | aynı dosya, iki koşul vakası: yoklama `IssuerAfterRotation`'da eski anahtarın `RevokedReason`'ı doğrudan Mongo'da `admin-reset` yapılır / `ReplacedByTokenHash`'i başka karmaya çevrilir; ardından `Fail("IRefreshTokenRepository.CreateAsync", tenant)`. r7.3 eşleşen vaka (depo üyesi düzeyi): giriş + başarılı yenileme (test sunucusu IP / UA'yı dolu yazar — `"127.0.0.1"`, `"dl1"`, `SessionRevocationTestHost.cs:176`, `:181`@9283c3e04); oturumun bütün satırları Mongo'dan okunur; `TryMarkRotationIncompleteAsync(eskiSatırId, tenantId, yeniKarma)` kapsamdan doğrudan çağrılır → `true`; eşleşen satırda yalnız `RevokedReason` ve `UpdatedAt` değişmiş, `CreatedByIp`, `RevokedByIp`, `UserAgent`, `RevokedAt`, `ReplacedByTokenHash` önceki değerde; öteki satırlar alan alan aynı | depo üyesi + gerçek Mongo (eşleşen vaka); işleyici + gerçek Mongo (iki koşul vakası) | S3a, S3b, S10 (aşağıda) |
| AC-54 | aynı dosya: `Fail("IRefreshTokenRepository.TryMarkRotationIncompleteAsync", tenant)` + vektör (3), ve aynı arıza + vektör (1) (yeni anahtar canlı; (a) düşer, (b) yine iptal eder); sunucunun `CapturingLoggerProvider`'ı ile iki olay kodu ve alan denetimi (e-posta, kullanıcı kimliği yok) | işleyici + gerçek Mongo + günlük yakalama | S5: telafi hatası yutulur, uyarı yazılmaz → kırmızı / S9: (a) ile (b) tek `try` → vektör (1) vakasında yeni anahtar canlı kalır, kırmızı |
| AC-55 | aynı dosya ya da emsal `Auth/PlatformRefreshActorTypeFromRecordTests.cs` sahte deposu (seçim Bölüm 5 DL-5): platform yenilemesinde `CreateAsync` ve platform korumasının kullanıcı okuması vektörleri; parola değişimi kontrol vakası | işleyici | S6: telafi `if (!isPlatformActor)` ile kiracıya sınırlanır → platform vektörleri 500 ve ikinci yenilemede bütün platform oturumları kapanır, kırmızı |
| AC-56 | aynı dosya: işleyici sunucunun belirteçli, doğrudan çözümlü yenileme yardımcısıyla (Bölüm 5 DL-5) çağrılır; yoklama `IssuerAfterRotation`'da o `CancellationTokenSource` iptal edilir (sonraki depo çağrısının OCE fırlattığı DL-5 başında ölçülür; fırlatmazsa kanca `OperationCanceledException(token)` fırlatır); `Assert.ThrowsAsync<OperationCanceledException>` + eski anahtarın nedeni denetimi | işleyici (DI'dan doğrudan, hat dışı) + gerçek Mongo | S4: telafi yazımları istek belirtecini kullanır → telafi de iptal olur, eski anahtar `rotated` kalır, neden denetimi kırmızı |

- Her dilimde: Auth'un **tam** test takımı (filtre yok), `dotnet build` (Auth; DL-2'de Gateway; DL-3/DL-4'te Web),
  `dotnet test gateway/Diten.ApiGateway.Tests` (DL-2), `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests`.
- Sabotaj kanıtı: her AC'nin sabotajı üretim kodunda uygulanır, kırmızı çıktı kaydedilir, geri alınır, yeşil çıktı kaydedilir
  (REP-001). Kırmızı vermeyen sabotaj bekçi sayılmaz; neden kırmadığı bulunur (süre bandı ve mikro ölçüm testleri dahil).
- Testler paylaşılan dev Mongo'ya açılmaz (FU01 dev Mongo olayı dersi); yalıtılmış Mongo.
- **DL-1 kanıtı (E4):** Auth HTTP testleri + arıza enjeksiyonu; erişim geçmişi ucundan bir kapatmanın satırları.
- **DL-2 canlı kanıt (E5):** Gateway üzerinden gerçek kiracıda kapatma öncesi 200, sonrası ölçülen sürede 401; ölçülen gecikme
  (saniye) kayda geçer; mobil istemcide aynı senaryo Beste tarafından.
- **DL-3 canlı kanıt (E4):** Mailpit'te 7 dilin her biri için bir e-posta; bilinmeyen ve uygun adresin yanıt gövdesi karşılaştırması;
  bağlantının ikinci kullanımı 400.
- **DL-4 canlı kanıt (E4):** iki tarayıcı oturumu; birinden ötekini kapatma; kapatılanın ilk isteğinde 401, kapatanın çalışmaya devamı.
- **DL-5 kanıtı (E4):** `RefreshRotationCompensationTests` tam koşusu + Auth'un tam takımı; sabotajların kırmızı / yeşil çıktısı (REP-001).
  Dilim yalnız Auth'tur; canlı kanıt beklenmez (hata yolu canlıda kurulamaz).

**DL-5 sabotajları (üretim koduna uygulanır; DL-5 kodu `9283c3e04`'te yoktur, satır numarası DL-5 kodunda kayda yazılır — hedef ifade aşağıda
adıyla verildi; S2'nin hedefi `9283c3e04`'te de vardır).** Her biri uygulanır → kırmızı çıktı kaydedilir → geri alınır → yeşil çıktı kaydedilir.
- **S1 —** `RefreshTokenCommandHandler.cs` telafi bloğundaki `await _refreshTokenRepository.TryMarkRotationIncompleteAsync(…)` satırı silinir
  (ya da üye neden olarak `"rotated"` yazar) → AC-52 testinin dört vektörü kırmızı: eski anahtar `rotated` kalır, ikinci yenileme
  `9283c3e04`'te `:92-93` dalına düşer ("Security violation detected. Please sign in again."), ikinci oturum iptal edilir.
- **S2 —** `SessionRevocationReasons.cs` `NotTheft` başlatıcısından (`9283c3e04`'te `:64-67`; DL-5 `RotationIncomplete`'i `PasswordChanged`
  `:66`'nın yanına ekler) `RotationIncomplete` öğesi çıkarılır → `IsNotTheft` (`:74`) false → aynı AC-52 testi kırmızı; küme üyeliği birim
  denetimi de kırmızı.
- **S3a —** `RefreshTokenRepository.TryMarkRotationIncompleteAsync` filtresinden `Builders<RefreshToken>.Filter.Eq(t => t.RevokedReason, "rotated")`
  çıkarılır → AC-53 `admin-reset` vakası kırmızı (neden `rotation-incomplete` olur).
- **S3b —** aynı filtreden `Builders<RefreshToken>.Filter.Eq(t => t.ReplacedByTokenHash, replacedByTokenHash)` çıkarılır → AC-53 karma vakası kırmızı.
- **S4 —** telafi yazımları istek belirtecini kullanır → AC-56 kırmızı (test tablosu AC-56 satırı).
- **S5 —** telafi yazımının hatası yutulur, uyarı yazılmaz → AC-54 kırmızı (AC-54 satırı).
- **S6 —** telafi `if (!isPlatformActor)` ile kiracıya sınırlanır → AC-55 kırmızı (AC-55 satırı).
- **S7 —** telafi bloğu 503 yerine istisnayı yeniden fırlatır → AC-51 dört vektör 500 ile kırmızı (AC-51 satırı).
- **S8 (r7.1, F-3) —** telafi bloğundaki (b) satırı `await _refreshTokenRepository.RevokeIfLiveAsync(newRefreshTokenStr, SessionRevocationReasons.RotationIncomplete, …)`
  silinir → AC-51 vektör (1) ve (2) kırmızı (yeni anahtar canlı kalır; "o oturumun hiçbir anahtarı canlı değildir" denetimi).
- **S9 (r7.1, F-3) —** (a) ve (b) iki ayrı `try` yerine tek `try` içine alınır → AC-54 vektör (1) vakası kırmızı ((a) fırlatınca (b) koşmaz,
  yeni anahtar canlı kalır). Uygulanabilirlik: S8 ve S9'un hedefi DL-5 kodunun telafi bloğudur (`9283c3e04`'te yok; satır numarası DL-5
  kodunda kayda yazılır), hedef ifade yukarıda adıyla verildi.
- **S10 (r7.3, r7.2 dar kontrol F-1) —** `TryMarkRotationIncompleteAsync`'in güncellemesine başka bir alan eklenir (örneğin
  `CreatedByIp` / `RevokedByIp` / `UserAgent` boşaltması) → AC-53 eşleşen vaka (depo üyesi düzeyi) kırmızı. Uygulanabilirlik: hedef DL-5'in
  yeni depo üyesidir (`RefreshTokenRepository.cs`'te `9283c3e04`'te yok; satır numarası DL-5 kodunda kayda yazılır); vaka işleyiciyi değil
  üyeyi doğrudan çağırdığı için DL-4'ün boşaltması bu vakayı örtmez.
- Kırmızı vermeyen sabotaj bekçi sayılmaz; neden kırmadığı bulunur.

## 18. Ready-for-dev Checklist

- [ ] S0 kapandı (Bölüm 0.4 tablosu)
- [x] SQ-2 sahip kararı (Ali, 2026-12-15, 15 dk); canlı ayarı Beste uygular — hiçbir kapıyı bekletmez
- [x] XMC-001: Auth / MOD-0018 (Ali), Gateway kodu ve testleri, Web Account + Profil + 7 dil RESX — sahip kararı 2026-12-15 (`ocelot.json` hariç)
- [ ] SQ-7 kararının `CT-DECISIONS.md` defter satırı: yeni iz + borç listelerinin küçülmesi (Bölüm 21)
- [x] Sahip kararları: SQ-2, SQ-6, SQ-14, SQ-16, SQ-17, SQ-21, SQ-24, SQ-25, XMC-001 (2026-12-15, Bölüm 0.7)
- [ ] CT-APR-01 onay satırı (yüksek risk; onaylayan paketi yazmamış)
- [x] r1 CT-APR-02 incelemesi yapıldı (KOŞULLU, F-1…F-22); kapanışlar Bölüm 0.5
- [x] r2 CT-APR-02 incelemesi yapıldı (KOŞULLU, R2-1…R2-9); kapanışlar Bölüm 0.6
- [ ] r1 ve r2 inceleme kayıtlarının kalıcı kopyası `docs/records/reviews/MOD-0360-FU02/` + `reviews.tsv` satırı
- [ ] Registry'de `MOD-0360-FU02` satırı (ayrı adım)
- [ ] Golden Reference Slim okundu; Bölüm 10 birebir (DataTable yok — `golden_reference: none` gerekçeli)
- [x] Frontmatter zorunlu alanlar dolu; `owner` Ali, `approver` Beste (SQ-21 sahip kararı); `target` TBD
- [ ] Layout & Shell Contract: Profil `Layout = "_LayoutTenantShell"`, kimlik sayfaları `Layout = null` açıkça
- [ ] Validation Rules, Failure Path (yinelenen, eksik, yetkisiz, eşzamanlılık), Authorization Convention, Gateway kararı — var
- [ ] Audited Events her yazma komutunu tam bir kez içeriyor; K2 kapalı-başarısız ve testli — var
- [ ] Sayfa yardımı: Profil yardım metnine adım, 7 dil; tur yok — var
- [ ] Lookup kararı: lookup yok, sabit yedek liste yok — var
- [x] DL-5 kapsam kararı: sahip kararı 03 (A seçeneği; B ve C seçilmedi) — Bölüm 0.9
- [ ] r7 bağımsız incelemesi yapıldı (KOŞULLU, F-1…F-8; kapanış Bölüm 0.9); r7.1, r7.2 ve r7.3 dar bağımsız kontrolleri ve onaylanan sürümün (CT-APR-01 satırındaki sha256) onay satırı (r6 onayı 0104ee59 kapsamaz)
- [ ] SQ-29 sahip kararı (DL-5 yazıcı envanterinin elle düzeltmesi) — DL-5 kodundan önce

## 19. Implementation Notes

- **Plan hizalaması:** talep Beste'den (MVP-1, mobil saha çıkışı AZ/GMG); depoda plan satırı bulunmadı → `plan kimliği yok`,
  `plan satırı yok`. Plan satırı gelirse paket kazanır, fark sahibe sorulur.
- **Ölçüm tabanı:** HEAD `20d732b1b`, salt okunur kod okuması; test koşulmadı. r2'de yeniden ölçülenler: `RefreshTokenCommandHandler.cs:68-79`,
  `:247-259`; `RefreshTokenRepository.cs:52-63` (`RevokeAllByUserAsync` neden yazmıyor); `IssuedSessionGuard.cs` (yalnız parola karması;
  çağıranlar `LoginCommandHandler.cs:250`, `VerifyMfaCommandHandler.cs:125`, `RefreshTokenCommandHandler.cs:259`,
  `PlatformLoginCommandHandler.cs:171`, `PlatformAuthController.cs:495`; `ForcedChangeTenantPasswordCommandHandler` çağırmıyor);
  `UserRepository.cs:218`, `:328-333`; `SupplierActorBindingRepository.cs:209-237`; `User.cs:180-196`; `UserAuditEvents.cs:19-24`;
  `TenantUserInvitationEmailService.cs:75-97`, `:132-140`; `TenantAuthController.cs:145-154`, `AuthController.cs:191`;
  `ClientAddressResolver.cs`; `InternalESignTicketsController.cs:33-36`; `TenantLoginSettings.cs:22-23`; Web `Program.cs:244-254`,
  `TokenBridge.cs:126`, `:215`; `ProfileController.cs:110-119`; `PlatformCatalogProxyController.cs:91-107`; Gateway `Program.cs:185-187`;
  `MongoDbIndexConfigurations.cs:65-72`, `:86-96`.
- **Kiracı jetonunun gerçek ömrü:** Bölüm 0.1. Yenileme anahtarı ömrü kiracının `RefreshTokenLifetimeDays`'i (Platform varsayılanı
  14 gün, `TenantLoginSettings.cs:23`), "beni hatırla" 30 gün (`LoginCommandHandler.cs:236`). `JwtSettings.RefreshTokenExpirationDays`
  (7) kiracıda kullanılmaz.
- **`RevokeAllByUserAsync` / `RevokeLiveSessionsAsync` çağıranları (13):** `SetUserActiveStatusCommandHandler.cs:116`,
  `UpdateUserCommandHandler.cs:136`, `RevokeRoleCommandHandler.cs:81`, `RevokePermissionCommandHandler.cs:100`,
  `RefreshTokenCommandHandler.cs:78`, `:163`, `ChangePasswordCommandHandler.cs:63`, `ForcedChangeTenantPasswordCommandHandler.cs:109`,
  `SetTenantPasswordCommandHandler.cs:85`, `AdminPasswordReset.cs:114`, `PlatformAuthController.cs:443`, `:490`, `:603`. Hiçbiri erişim
  jetonunu düşürmez.
- **JWT doğrulayıcıları:** Gateway (`GatewayJwtAuthenticationHandler.cs`), Web (`Program.cs:244-254` parametreleri; doğrulama
  `Services/Auth/TokenBridge.cs:126`, `:215` ve `Filters/ShellAccessFilter.cs`; Web'de `AddJwtBearer` yok), Auth, Platform, CRM,
  DevEnablement, EnterpriseStrategy, HCM, HumanCapital, Inventory, Manufacturing, MDM, Planning, PPM, Procurement, PVG, SafetyStock,
  SupplyChain, TalentEcosystem. Hepsine denetim eklemek çok modüllü XMC-001'dir → SQ-3.
- **Neden iptal kaydı akışı:** `User`'a damga koymak Gateway'in her istekte kullanıcıyı okumasını ya da kullanıcı sayısıyla büyüyen
  önbelleği gerektirir; iptal kayıtları yalnız son 24 saatin olaylarıdır, bellekte tutulur. Oturum düzeyi iptal aynı akışla gelir.
- **Neden sıra "açılış kaydı → kullanıcı yazımı → anahtar iptali → kapanış kaydı → ikinci anahtar taraması" (R2-1, R2-3):** arıza
  güvenli yöne düşer (fazladan iptal → yeniden giriş). Yarış gerekçesi: açılış kaydı tek başına, okuması kayıttan sonra ve kullanıcı
  yazımından önce olan bir girişin jetonunu durduramaz (r2 incelemesi V < R < C < U). Kapanış kaydı kullanıcı yazımından ve anahtar
  iptalinden sonra yazıldığı için o pencerede üretilen erişim jetonunun `iat`'i ondan küçüktür → Gateway reddeder; anahtarı anahtar
  iptali ya da ikinci tarama sonlandırır. Yenilemede erişim jetonu `TryRotateAsync`'ten önce üretilir (`RefreshTokenCommandHandler.cs:219-232`,
  `:238`); döndürme ancak anahtar iptalinden önce başarır, bu yüzden yeni anahtar ya ikinci taramadan önce yazılır (tarama yakalar)
  ya da sonra yazılır ve koruma kapanış kaydını görür (`NotBeforeUtc` işleyici başlangıcından büyüktür; 5 sn pay Auth örnekleri arası
  saat kayması için). Parola nedenli kayıtlar (`password-reset`, `admin-reset`; `password-changed` kayıt nedeni değildir, r6) korumada yok sayılır: o yarışı parola
  karması denetimi kapatır (`IssuedSessionGuard.cs:24-28`); böylece sıfırlama ya da davet kabulünden hemen sonraki giriş reddedilmez
  (R3-2). Bedeli: öteki nedenlerin kaydından sonraki 5 sn içinde başlayan giriş bir kez 401 `AUTH_SESSION_ENDED` alır (AC-46; Web
  metni AC-47). Koruma bir yenilemeyi reddederse döndürülen eski anahtarın `rotated` nedeni kaydın nedeniyle yeniden yazılır; o
  anahtarın yeniden sunulması hırsızlık dalına düşmez (r3 bilgi 1). Bu yeniden yazım yalnız kayıt dalındadır; parola karması
  reddinde eski anahtarın `rotated` nedeni bugünkü gibi kalır (`IssuedSessionGuard.cs:32`) — bilinen dar pencere (r4 bilgi 5). Ters sıra, iptal kaydı yazılamazsa
  pasif kullanıcıyı canlı jetonla bırakırdı.
- **Kullanım kapısının yeniden kullanımı:** `SetTenantPasswordCommandHandler` tek kullanım, kapatılmış hesabı açmama, kilit temizleme ve
  oturum sonlandırmayı zaten uygular.
- **E-posta:** Auth kiracı e-postasını kendi SMTP istemcisiyle gönderir; 7 dil ve kiracı markası var. Platform emsali 2 dildir.
- **Platform emsalinin bilgi notu:** `PlatformAuthController.cs:515-539` gönderimi istek içinde bekler (`:532`); yanıt süresinin
  varlığa bağlılığı ölçülmedi. DL-3 bunu tekrarlamaz (AC-16); platform düzeltmesi FU-D.
- **DC-03:** tedarikçi erişimi 15 dk + oturum 8 sa (`dc03-…:18-19`). Seçenek (b) aynı 15 dk'yı kiracıya önerir; tek başına "hemen"
  değildir.
- **FU01 SQ-12 bağlamı:** yalnız `[Authorize]` taşıyan Auth uçları `supplier_user` jetonunu reddetmeli (`dc03-…:39`). Bu paketin
  `/api/auth/sessions*` uçları baştan uyar (AC-28). `change-password`'ün bugün `supplier_user`'ı reddettiği doğrulanmadı (FU01 DL-2 işi).
- **Kaynaklar:** `docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md`; MOD-0360 ana paketi; MOD-0360-FU01
  paketi; `product-backlog.md:3771`; `tests/architecture/audit-ledger/Diten.AuthService.md`; r1 bağımsız inceleme kaydı.
- **DL-5 tasarım notları (r7; satır atıfları `9283c3e04`'te):**
  - *Sıra:* önce eski anahtarın nedeni (güvenlik açısından belirleyici adım: yeniden denemenin hırsızlık dalına düşmesini o önler), sonra
    yeni anahtarın iptali. Yeni anahtarın ham değeri istemciye hiç ulaşmadığı için (b) düşse bile canlı kalan yeni anahtar kullanılamaz;
    yine de kapatılır ve süresi dolunca TTL ile silinir.
  - *Neden ayrı neden adı:* `rotated` hırsızlık sinyalidir (AC-33); `rotation-incomplete` "sunucu döndürmeyi tamamlayamadı, istemci yeni
    anahtarı almadı" demektir. Yeniden deneyen istemci bir kez 401 `AUTH_SESSION_ENDED` alır ve yeniden giriş yapar; kullanıcının öbür
    oturumları sürer. Bedeli: o tek oturum için yeniden giriş (A seçeneğinin kabul edilen bedeli).
  - *Koşullu yazım:* `ReplacedByTokenHash` koşulu telafiyi yalnız bu isteğin döndürmesine bağlar; `RevokedReason == "rotated"` koşulu araya
    giren her yazımın (koruma ret dalı `IssuedSessionGuard.cs:82-83@9283c3e04`, başka bir tarama) nedenini korur. İkisi de sabotajla sınanır (S3a, S3b).
  - *503 neden:* hata geçicidir ve iş yapılmamış sayılır; mevcut `AUTH_LOGIN_UNAVAILABLE` kodu ve İngilizce cümle kullanılır, yeni RESX
    anahtarı gerekmez. İstemcinin 503'teki davranışı (Web `TokenBridge`, mobil) ölçülmedi; ikisi de yeniden denerse AC-52'deki 401'i alır.
  - *DL-4 ile ilişki (r7.1 F-6, r7.3):* `rotation-incomplete` sonlanması R4-3 kapsamındadır (AC-48); boşaltmanın tasarımı DL-4
    başındadır (Bölüm 20 FU-M). DL-5'in neden yazımı tek belge kalır ve IP / UA'ya dokunmaz (AC-53, S10); DL-4'e kadar IP / UA TTL'e kadar kalır.
  - *Ölçüm tabanı:* `RefreshTokenCommandHandler.cs:73-235`, `:245-349`; `IssuedSessionGuard.cs:23-123@9283c3e04`; `SessionRevocationReasons.cs:12-75@9283c3e04`;
    `RefreshTokenRepository.cs:21-108`; `IRefreshTokenRepository.cs:5-31`; `RepositoryBase.cs:18-58`; `SessionRevocationTestHost.cs:412-482`;
    sözleşme testi `:121-139`, `:294`, `:340-344`, `:480`, `:532`, `:717-744`; `Diten.AuthService.md:37-58`; `PlatformAuditForwarder.cs:60-62`.
    Salt okunur; test koşulmadı.

## 20. Follow-up Items

- **FU-A — her serviste iptal denetimi** (ortak yapı taşı ara katmanı) — SQ-3.
- **FU-B — mobil derin bağlantı** (SQ-10).
- **FU-C — olay tabanlı itme** (RabbitMQ) — yoklama gecikmesi yetmezse.
- **FU-D — platform "şifremi unuttum" yanıt süresi eşitliği** — `CAND-CAP-0003-FU02` / platform sahibi.
- **FU-E — şüpheli giriş / yeni cihaz bildirimi.**
- **FU-F — paylaşılan hız sınırı deposu** (MOD-0032, FU01 FU-A ile aynı iş).
- **FU-G — girişte `DeviceId` yazımı.**
- **FU-H — kiracı askıya alındığında jetonların düşmesi** (Platform `SuspendTenantCommandHandler` Auth'a ulaşmıyor; aynı akışla
  kiracı düzeyi iptal kaydı) — Platform + Auth sahipleri.
- **FU-J — izin daraltan öteki yollar** (SQ-6 kararının kapsamı dışında, XMC-001): `DeleteRoleCommandHandler.cs:59` (rol silme, sahipler
  izni kaybeder, oturum kesilmez), `EntitlementPermissionSyncService.cs:493`, `:841` (modül kapanınca grant silme — yetkilendirme
  eşitlemesi), `InternalPermissionsController.cs:211` (izin kataloğundan silme). MOD-0018 / yetkilendirme sahiplerine sorulur.
- **FU-I — `ClientAddressResolver`'ın bütün Auth IP okumalarına yayılması** (yalnız DL-4 oturum kaydı bu paketin; denetim satırları ve
  platform yolları ayrı iş).
- **FU-K — etkinleştirme ve profil düzenleme yollarının K2 (önce-yaz) olması** (r6): `SetUserActiveStatusCommand`'ın etkinleştirme
  yolu ve `UpdateUserCommand`'ın profil / hesap türü / etkinleştirme yolları DL-1'den sonra da yol b yazar; iki komut bu iş bitene
  kadar `## K2 borcu`'nda kalır (Bölüm 21). Sahibi: Auth sahibi. Tarih: TBD.
- **FU-L — `TryRotateAsync`'in kendisi fırlattığında telafi** (r7): döndürme yazımı uygulanıp hata dönerse (`9283c3e04`'te
  `RefreshTokenCommandHandler.cs:282`) eski anahtar `rotated` kalır ve yeniden deneme hırsızlık dalına düşer. DL-5'in koşullu filtresi bu
  durumda da güvenle koşabilir (döndürme uygulanmadıysa hiçbir satırla eşleşmez), ama sahip kararı 03 kapsamı `:288-331`'dir; genişletme
  ayrı sahip kararı ister. Sahibi: Auth sahibi. Tarih: TBD.
- **FU-M — DL-4 başında: `rotation-incomplete` sonlanmasının R4-3 boşaltması** (r7.3; r7.2 dar kontrolü
  `docs/records/reviews/MOD-0360-FU02/2026-12-25-2e121e40.md` F-2…F-4 önerileri DL-4 tasarım girdisidir): yer — ayrı depo üyesi tercih
  edilir (`TryMarkRotationIncompleteAsync` boşaltma yapmaz, AC-53 / S10 korunur); işleyicinin telafi bloğundaki çağrı için
  `RefreshTokenCommandHandler.cs` (yalnız telafi bloğu) DL-4 Repo Scope'a girer. Boşaltma istek belirtecini kullanmaz (AC-56 kuralı), kendi
  `try`'ında ve (b)'den sonra koşar; düşerse `AUTH_REFRESH_ROTATION_COMPENSATION_FAILED` uyarı kaydı adımıyla yazılır, yanıt (503)
  değişmez. Yalnız kiracı dalında koşar ya da filtre platform hesabı satırlarını açıkça dışlar (AC-48 "platform hesabı satırları değişmez";
  AC-55 platform vektörü vakası + kiracı sınırı kaldırılınca kırmızı veren sabotaj). Koşullu neden yazımı eşleşmeyen vaka testte gerçek
  yolla kurulur (AC-51 vektör (4) biçimindeki ret dalı ya da eski anahtarla `RevokeAsync`), doğrudan Mongo kancasıyla değil. Yazıcı envanteri
  etkisi sahip kararıdır (SQ-29 ile aynı yol). AC-48 test satırındaki `rotation-incomplete` vakası ve sabotajları bu maddeyle yazılır.
  Sahibi: Auth sahibi. Tarih: DL-4 başı.

## 21. Audited Events

Servisin bugünkü durumu (`tests/architecture/audit-ledger/Diten.AuthService.md`): kabul edilmiş izler `auth-kullanici-iletimi`
(yol b, en iyi çaba — K2 borcu) ve `auth-tedarikci-erisim-gecmisi` (yol c, yalnız tedarikçi bağı); `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday`. `PinnedCounts` Auth: `Debt 18 / Exceptions 1 / K2Debt 11` (`AuditTrailStandardTests.cs:61`).
`SetUserActiveStatusCommand`, `UpdateUserCommand`, `DeleteUserCommand`, `AdminResetPasswordCommand`, `RevokeRoleCommand` `## K2 borcu`'nda;
`SetTenantPasswordCommand`, `LogoutCommand`, `RevokePermissionCommand` `## Bilinen borç`'ta.

Bu paketin bütün yazma komutları **K2 sınıfıdır** (kimlik / oturum). **Yol:** `c` — yeni iz (öneri adı `auth-oturum-erisim-gecmisi`),
yazıcı `ISessionAccessAuditWriter` (önce-yaz; `IAuthAuditService.WriteOnceAsync`'in önce-yaz desenini izler — FU01 gibi kendi satır
tipiyle, o üyenin imzası varlık alanlarını taşımaz, `SupplierAccessAuditWriter.cs`; `authAuditLogs`'a `EntityType` + `EntityId`),
okuyucu `ISessionAccessAuditReader` + okuma ucu `GET /api/users/{id}/access-history` (AC-35), meta-denetim `IPlatformAuditForwarder` —
FU01 K-W5 deseni, AUD-001 §4.4 Auth yolu (önce-yaz; işlem gerektirmez, SQ-22). Kuralın §5.c beş koşulu DL-1'de tek tek kanıtlanır.
**Deneme satırının yeri (r6):** mimari test metin denetimidir; yazıcı izini komutun kendi işleyicisinin metninde, belirteç üyesine o
arayüz tipiyle tanımlanmış bir alan üzerinden yapılan çağrıda arar (`AuditTrailMeasurement.cs:277-279`, `:375-408`). Bu yüzden DL-1'in
değişen altı işleyicisi (`SetUserActiveStatusCommandHandler`, `UpdateUserCommandHandler`, `DeleteUserCommandHandler`,
`RevokeRoleCommandHandler`, `RevokePermissionCommandHandler`, `AdminResetPasswordCommandHandler`) deneme satırını `ISessionAccessAuditWriter`
tipli kendi alanı üzerinden, iş yazımından önce kendisi yazar; `SessionRevocationWriter` deneme satırını yazmaz, işleyicinin yazdığı
denemenin kimliğini alır ve sıralı akışın kalanını (açılış kaydı → [iş yazımı çağıranda] → anahtar iptali → kapanış kaydı → ikinci
tarama → sonuç satırı) yürütür.
**Engel:** Control Tower defter kararı DL-1 kodundan önce (AUD-001 §4.4). Defter etkisi (SQ-7, SQ-6, SQ-23 kararları; r6): K2 borcundan
`DeleteUserCommand`, `AdminResetPasswordCommand` ve `RevokeRoleCommand` (3) çıkar; bilinen borçtan `SetTenantPasswordCommand` (DL-3),
`LogoutCommand` (DL-4) ve `RevokePermissionCommand` (DL-1) çıkar. `SetUserActiveStatusCommand` ve `UpdateUserCommand` `## K2 borcu`'nda
kalır: yalnız aktif → pasif geçişleri önce-yaz olur, etkinleştirme (`SetUserActiveStatusCommandHandler.cs:97-101`, `:122-127`) ve profil /
hesap türü / etkinleştirme yolları (`UpdateUserCommandHandler.cs:122-140`) DL-1'den sonra da yol b yazar; mimari test K2 borcunda
denetlenen komuta izin verir (`AuditTrailStandardTests.cs:633-659`), bilinen borç ise denetlenen komutun çıkmasını zorunlu tutar (`:247` vd.)
— takip FU-K. Listeler yalnız küçülür; `PinnedCounts` paketin tamamında K2Debt 11 → 8, Debt 18 → 15; DL-1 sonunda K2Debt 8, Debt 17.

**Mevcut olaylar korunur (F-9):** `user_deactivated`, `user_activated`, `user_updated`, `user_deleted` (`UserAuditEvents.cs:19-24`) adları
ve yol b yazımı değişmez; yeni iz yalnız ek olay yazar. İki kayıt yolunun birlikte yaşaması SQ-7 kararıyla kabul (audit-owner Ali).
Aynı ilke `role_removed` (`UserAuditEvents.RoleRemoved`) ve `RoleAuditEvents.PermissionRevoked` satırları için geçerlidir.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| SetUserActiveStatusCommand (değişen, DL-1) | mevcut `user_deactivated` / `user_activated` (yol b, değişmez) + kapatmada `auth.user.sessions-revoked` | User + TokenRevocation | c | Önce/sonra: IsActive; sonlanan anahtar sayısı; `NotBeforeUtc` | — (r6: kapatma dışı yollar b, K2 borcunda kalır — FU-K) |
| UpdateUserCommand (değişen, DL-1; yalnız aktif → pasif) | mevcut `user_updated` (yol b) + `auth.user.sessions-revoked` | User + TokenRevocation | c | Önce/sonra: IsActive; sonlanan anahtar sayısı | — (r6: kapatma dışı yollar b, K2 borcunda kalır — FU-K) |
| DeleteUserCommand (değişen, DL-1) | mevcut `user_deleted` (yol b) + `auth.user.sessions-revoked` | User + TokenRevocation | c | Önce: durum; sonlanan anahtar sayısı | — |
| RevokeRoleCommand (değişen, DL-1, SQ-6) | mevcut `UserAuditEvents.RoleRemoved` (değişmez) + `auth.user.sessions-revoked` | UserRole + TokenRevocation | c | RoleId; sonlanan anahtar sayısı | — |
| RevokePermissionCommand (değişen, DL-1, SQ-6) | mevcut `RoleAuditEvents.PermissionRevoked` (değişmez) + her sahip için `auth.user.sessions-revoked` | RolePermission + TokenRevocation | c | RoleId, PermissionId; etkilenen sahip sayısı; sonlanan anahtar sayısı | — |
| AdminResetPasswordCommand (değişen, DL-1, SQ-6) | mevcut sıfırlama satırı (değişmez) + `auth.user.sessions-revoked` | User + TokenRevocation | c | Yol (`AdminResetVia`); sonlanan anahtar sayısı | — |
| RequestTenantPasswordResetCommand (yeni, DL-3) | `auth.password-reset.requested` | User (bağlantı alanları) | c | Sonuç `issued` / `delivery_failed`; UserId; bağlantı türü; eşleşmeyen istek iş yazımı yapmaz → satır yok | — |
| SetTenantPasswordCommand (değişen, DL-3) | `auth.password-reset.redeemed` + `auth.user.sessions-revoked` | User + TokenRevocation | c | Bağlantı türü; sonlanan anahtar sayısı | — |
| RevokeOwnSessionCommand (yeni, DL-4) | `auth.session.revoked` | RefreshToken (oturum) + TokenRevocation | c | SessionId; sonlanan anahtar sayısı | — |
| RevokeAllOwnSessionsCommand (yeni, DL-4) | `auth.sessions.revoked-all` | RefreshToken (oturumlar) + TokenRevocation | c | includeCurrent; sonlanan oturum sayısı | — |
| RevokeUserSessionsCommand (yeni, DL-4, isteğe bağlı) | `auth.sessions.revoked-by-admin` | RefreshToken (oturumlar) + TokenRevocation | c | hedef UserId; sonlanan oturum sayısı | — |
| LogoutCommand (değişen, DL-4, SQ-23) | `auth.session.logged-out` | RefreshToken + TokenRevocation | c | SessionId | — |
| RefreshTokenCommand (değişen, DL-5, r7; yalnız döndürme sonrası hata telafisi) | yeni denetim olayı yok — yapılandırılmış uyarı kaydı `AUTH_REFRESH_ROTATION_INCOMPLETE` / `AUTH_REFRESH_ROTATION_COMPENSATION_FAILED` (olay kodu, adım, `TenantId`) | RefreshToken (eski ve yeni anahtar) | — (denetim yolu değişmez) | eski anahtarın `RevokedReason`'ı `rotated` → `rotation-incomplete`; yeni anahtar iptali | İstisna sınıfı değil: komut `## Bilinen borç`'tadır (`9283c3e04`'te `Diten.AuthService.md:51`) ve orada kalır; DL-5 borcu ne büyütür ne kapatır (gerekçe aşağıda) |

- **Kayda yazılmayan alanlar:** parola, sıfırlama jetonu ve karması, bağlantı URL'si, erişim / yenileme jetonu ve karması, tam IP.
- **Davet kabulü (R2-8):** `SetTenantPasswordCommand` davet kabulünü de taşır; önce-yaz yola geçince davet kabulü de denetim deposu
  yazılamazken 503 olur (SQ-24 sahip kararı 2026-12-15: K2 aynen uygulanır, davet kabulü dahil).
- **Yazma hatası davranışı (K2, SQ-24 sahip kararı):** deneme satırı her iş yazımından önce; yazılamazsa komut durur (503; "şifremi unuttum"da varlığı
  sızdırmamak için aynı 202 ve hiçbir yazım yok). Sonraki adımlar sıralıdır ve güvenli yöne düşer (Bölüm 13); sonuç satırı
  yazılamazsa deneme "sonuçlanmadı" görünür.
- **Yazma komutu olmayanlar:** akış ve okuma sorguları; Gateway kümesi (türetilmiş önbellek); TTL düşüşü (Mongo, SQ-25).
- **SQ-6 kararı:** `RevokeRoleCommand`, `AdminResetPasswordCommand` (K2 borcu) ve `RevokePermissionCommand` (bilinen borç) önce-yaz yola
  geçer ve listelerden çıkar; ara durum (iptal kaydı yazan ama en iyi çaba denetimli komut) kabul edilmez. `ChangePasswordCommand`
  kararın dışında kalır (bilinen borçta kalır).
- **DL-5 (r7) — neden yalnız uyarı kaydı (en dar seçenek, CT teknik kararı):** telafi yeni bir iş olayı değildir; bir yazımın yarıda kalan
  döndürmesini güvenli yöne çeker ve yalnız erişimi daraltır (anahtar nedeni, anahtar iptali). Yenileme işleyicisine denetim yazıcısı
  çağrısı eklemek, mimari testin "bilinen borçtaki komut denetlenince listeden çıkmalı" kuralı (`AuditTrailStandardTests.cs:247` vd.,
  Bölüm 21 r6 notu) yüzünden `RefreshTokenCommand`'ı borçtan çıkarmayı ve bütün yenilemeyi önce-yaz (K2) yola almayı gerektirirdi —
  A seçeneğinden geniş, sahip kararı 03'ün dışında. **K2 zinciriyle çelişki yok:** `RefreshTokenCommand` bu paketin K2 komut listesinde
  ve `## K2 borcu`'nda değildir (`9283c3e04`'te `Diten.AuthService.md:37-58` `## Bilinen borç`); `auth-oturum-erisim-gecmisi` izine satır
  yazılmaz; defter, `AcceptedTrails` ve `PinnedCounts` değişmez. Uyarı kayıtları denetim izi değildir; merkezi denetime iletilmez.

## 22. Bağımlılık kapıları (dilim başına)

| Dilim | Başlamadan önce |
|---|---|
| DL-1 | SQ-7 defter satırı; CT-APR-01 (onaylayan Beste). SQ-18 kararı gereği FU01 DL-2 ile `iat`/`sid` eşgüdümü yazılı |
| DL-2 | DL-1 main'de (akış ucu ve jeton claim'leri); XMC-001 Gateway izni verildi (2026-12-15) |
| DL-3 | DL-1 main'de (iz, `TokenRevocation`, `SessionRevocationWriter`, neden kümesi); DL-2'yi **beklemez**; XMC-001 Web izni verildi (2026-12-15; gerekirse Gateway kamu listesi aynı izinle) |
| DL-4 | DL-1 main'de; XMC-001 Web izni verildi (2026-12-15) |
| DL-5 (r7) | DL-1 main'de (PR #574 merge) + onaylanan sürümün (CT-APR-01 satırındaki sha256) onay satırı (onaylayan Beste) main'de + SQ-29 sahip kararı; **canlıya geçişten önce**: DL-1 canlıya DL-5 ile birlikte çıkar (karar 03: dilimin kodu canlıya geçişten önce yazılır; r7.1, F-8); DL-2 / DL-3 / DL-4'ü **beklemez** |

**Dilim kurgusunun gerekçesi (F-12):** r1'de DL-1 iki sahibe (Auth ve Gateway) yayılıyordu ve en acil talep en ağır önkoşula
bağlıydı. r2'de DL-1 yalnız Auth'tur, DL-2 yalnız Gateway'dir; iki sahip sırayla ama ayrı iş paketleriyle çalışır ve DL-1 tek başına
ölçülebilir (E4). DL-3 (şifremi unuttum) bütünüyle bağımsız yapılamaz: K2 kuralı her yeni yazma komutundan önce kabul edilmiş bir
iz ister ve bu iz DL-1'de kurulur; kullanım kapısı da `TokenRevocation` varlığına, deposuna ve neden kümesine dayanır. Ayrı bir
"yalnız iz" dilimi kullanıcıya değer vermediği için açılmadı; DL-1'in parçalarının kabulsüz main'e girmesi de işletilemez (r2
incelemesi R2-5). Bu yüzden DL-3 DL-1 main'de olunca başlar ve Gateway'i beklemez; kullanım kapısının yazdığı iptal kaydının
Gateway etkisi DL-2'nin uçtan uca ölçütünde (AC-40) sınanır. Böylece T2, T1'in Gateway işiyle paralel ilerleyebilir.

**DL-5'in ayrı dilim olmasının gerekçesi (r7):** DL-1 onaylı r6 kapsamıyla PR #574'te bitmiştir; kusur DL-1'in yeni hata noktalarını
(`9283c3e04`'te `IssuedSessionGuard.cs:72`, `:79`, `:83`, `:112`) ve BL-529'dan kalanları (`RefreshTokenCommandHandler.cs:306`,
`IssuedSessionGuard.cs:96@9283c3e04`) birlikte kapsar. DL-1'i yeniden açmak onaylı ve incelenmiş bir iş paketini değiştirirdi; ayrı dilim, tek sahip
(Auth), küçük yüzey ve kendi ölçütleriyle (AC-51…AC-56) canlıya geçişten önce bağımsız yapılır.

## 23. Açık sorular

Durum etiketleri: "açık", "kapandı — CT teknik kararı" (CT · Destek, sahip kararı değildir) ve "kapandı — sahip kararı". r6'da açık
soru yoktu; r7 bir açık soru ekler (SQ-29, yalnız DL-5 kodunu bekletir). Kapanan sorularda seçenekler yalnız tarihçedir.

**Açık — sahip kararı gerekir (r7)**

- **SQ-29 — DL-5'in yazıcı envanteri elle düzeltmesi.** **Durum: açık — sahip kararı gerekir; yalnız DL-5 kodunu bekletir.** Ölçüm
  (`9283c3e04`'te): `ProductIdentityEntitlementReconciliationCommandContractTests.cs` Auth'un Mongo yazar çağrılarının kapalı envanterini
  tutar ve değişince "do not regenerate without owner correction" ile kırmızı verir (`:121-139`). DL-5'in en dar biçimi bile envanteri
  değiştirir: neden yazımı için yeni koşullu üye `RefreshTokenRepository.cs|…|Collection.UpdateOneAsync` 3 → 4, işleyicide iki yeni çağrı
  satırı (`TryMarkRotationIncompleteAsync`, `RevokeIfLiveAsync`). Yeni yazıcısız yol yok: var olan koşullu üyeler yalnız canlı anahtara
  yazar, iptal edilmiş anahtarın nedenini değiştirebilen tek yol bütün belge yazımıdır (`UpdateAsync`) ve yasaktır (Bölüm 5 DL-5). Kayıt 02
  (`docs/records/decisions/2026-12/mod0360-fu02-owner-decisions-02.md`) elle düzeltmeyi yalnız DL-1 için verdi ("Bu kararın kapsamı dışında
  kalan bir envanter ya da parmak izi değişikliği gerekirse işçi durur.", kayıt 02 `:30`). Seçenekler: (a) DL-5 işçisi aynı kuralla — satır satır gerekçe, yeniden üretme
  yok, eklenen / değişen satırların tam listesi işçi raporunda — envanteri elle düzeltir (`AddPersistence` parmak izi değişmez);
  (b) DL-5 yazılmaz, kusur canlıda kalır. **Öneri: (a).** Gerekçe: değişiklik dar (iki yeni çağrı satırı, bir sayı), yeni yazıcı yalnız
  erişimi daraltır (anahtar nedeni ve iptal; rol, izin, hesap yazmaz), emsal kayıt 02 ve FU01 S-8 / S-9
  (`docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md:92-95`). Soru biçimi önerisi: "DL-5 için bekçi
  yazıcı listesi satır satır gerekçeyle elle güncellensin mi?"

**Kapandı — sahip kararı (Ali, CT · Destek aktardı, 2026-12-15)**

- **SQ-2 — ara önlem: AZ/GMG kiracılarının oturum süresi.** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, 15 dk»). Karar:
  AZ/GMG kiracılarında `SessionTimeoutMinutes = 15`; kod yok; canlı ayarı Beste uygular, canlıya yalnız Beste çıkar. Bedeli 15 dk'da bir
  sessiz yenileme (Auth yükü, ölçülmedi) ve mobilin 401'de yenilemesine bağımlılık (doğrulanmadı — Beste). SQ-4'ün arıza üst sınırı
  bu kararla AZ/GMG'de 15 dk'dır. Seçenekler (tarihçe): (b) değiştirme; (c) başka değer.
- **SQ-6 — hangi olaylar iptal kaydı yazar.** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, düşsün»). Karar: kapatma, silme,
  bağlantı kullanımı, yönetici sıfırlaması, rol geri alma ve izin geri alma. Kendi parola değişimi listede yok (bugünkü anahtar iptali
  sürer). Ölçülen kapılar: `RevokeRoleCommandHandler.cs:72`, `:81`; `RevokePermissionCommandHandler.cs:81`, `:96-100`;
  `AdminPasswordReset.cs:114` (Bölüm 5, AC-13). Kapsam dışı izin daraltan yollar FU-J. Seçenekler (tarihçe): yalnız zorunlular; zorunlular
  + yönetici sıfırlaması.
- **SQ-14 — oturum listesi alanları, IP kaynağı ve saklama (F-8).** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, böyle
  tutulsun»). Karar: cihaz etiketi, maskeli IP, giriş ve son kullanım tarihi; IPv4'te son iki sekizli gizlenir (`85.105.x.x`); IPv6 için
  öneri ilk iki grup görünür (`2a02:e0:x:x:x:x:x:x`, /32 — çoğu sağlayıcının tahsis bloğu, IPv4 /16 ile benzer ayrıntı); yeni oturumlarda
  IP `ClientAddressResolver`'dan (bugün `X-Forwarded-For`'un ilk değeri koşulsuz alınıyor, `TenantAuthController.cs:145-154`,
  `AuthController.cs:191`); saklama oturum ömrü kadar: oturum sonlanınca IP ve cihaz bilgisi boşaltılır, satır TTL ile silinir (AC-25,
  AC-48). İşleme gerekçesi hesap güvenliği. Seçenekler (tarihçe): (b) IP yok; (c) tam IP.
- **SQ-16 — yönetici başka kullanıcının oturumları.** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, izinle»). Karar: özellik
  isteğe bağlıdır; yazılırsa `GET /api/users/{id}/sessions` `auth.user-sessions.read` (Tier 1), `POST /api/users/{id}/sessions/revoke-all`
  `auth.user-sessions.revoke` (Tier 3) ile korunur; iki anahtar `ExplicitGrantOnlyPermissions.Keys`'e (`ExplicitGrantOnlyPermissions.cs:124-125`)
  girer, hiçbir rol şablonu ya da hazırlama yolu onları kendiliğinden vermez; uçlar kiracı içidir, başka kiracının kullanıcısı 404 (AC-32).
  Katalog satırı MOD-0018 kapsamındadır (sahip Ali; `permission-key-standard.md:96`, `:136-138`) — Bölüm 0.3 XMC-001 / MOD-0018 notu.
  Seçenek (tarihçe): (b) yönetici görünümü yok.
- **SQ-17 — kendi-oturum uçlarında `[HasPermission]` istisnası.** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, giriş yeterli»).
  Karar: `GET /api/auth/sessions`, `POST /api/auth/sessions/{sessionId}/revoke`, `POST /api/auth/sessions/revoke-all` `[HasPermission]`
  yerine `[Authorize]` + `actor_type == tenant_user` kullanır — AGENTS.md Çekirdek 3'e adlı istisna (Bölüm 14). Her uç yalnız çağıranın
  jetondaki `userId` + `tenantId`'siyle sınırlıdır; başka kullanıcının ya da kiracının `sessionId`'si 404 (AC-49). Başkasının oturumları
  yalnız SQ-16'daki ayrı izinle görülür. Seçenek (tarihçe): (b) her role verilen yeni anahtar.
- **SQ-21 — sahip ve onaylayan.** **Durum: kapandı — sahip kararı 2026-12-15.** Karar: sahip Ali; onaylayan Beste (bestepullukcu-alt);
  yazan hesap GMG-ERP; risk HIGH. Ali önce «Hayır, ben onaylarım» dedi; HIGH pakette onaylayanın yazan hesabın sahibi olamayacağı
  (`scripts/pack_approval.py:15-18`; paket GMG-ERP hesabından yazılıyor) ölçülünce «Beste onaylasın». Künye `owner`, `author`, `approver`,
  `risk` alanları buna göre; onay satırı ayrıca `pack_approval.py row --author GMG-ERP --approver bestepullukcu-alt --risk HIGH` ile
  üretilir (`approvers.tsv:4`: bestepullukcu-alt, K2, `high = evet`; GMG-ERP K3 — ayrı kişi). Seçenekler (tarihçe): onaylayan Ali; sahip Beste.
- **SQ-24 — K2 güvenlik eylemini engelleyebilir mi (F-11 b).** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, dursun»). Karar:
  K2 aynen uygulanır. Denetim kaydı (deneme satırı) yazılamazsa güvenlik eylemi 503 ile durur ve hiçbir şey değişmez: kapatma, silme,
  rol / izin geri alma, yönetici sıfırlaması, oturum kapatma, çıkış, sıfırlama bağlantısının kullanımı ve davet kabulü dahil (Bölüm 13,
  Bölüm 21, AC-2, AC-10, AC-13, AC-22, AC-30). Ara önlem SQ-2'nin kısa ömrüdür. Seçenekler (tarihçe): (b) "önce eylem, sonra yeniden
  denenen kayıt" istisnası; (c) Platform yöneticisinin acil yolu.
- **SQ-25 — iptal kaydının fiziksel silinmesi (F-11 c).** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, silinsin»). Karar:
  `TokenRevocation` kayıtları TTL ile fiziksel silinir: `ExpiresAtUtc = NotBeforeUtc + 24 sa 30 sn` (kiracı erişim jetonunun en uzun
  ömrü 1440 dk + 30 sn tolerans), TTL indeksi `ExpireAfter = 0`. AGENTS.md Çekirdek 2'deki "yalnız soft delete" kuralına adlı istisnadır
  (Bölüm 4, Bölüm 8). Denetim izi (`authAuditLogs` satırları ve Platform'a iletilen meta-denetim) silinmez (AC-50). Seçenekler (tarihçe):
  (b) soft delete + periyodik iş; (c) hiç silme.
- **XMC-001 — Gateway ve Web sayfaları bu paketle değişebilir mi.** **Durum: kapandı — sahip kararı 2026-12-15** («Evet, değişsin»).
  DL-2: `gateway/Diten.ApiGateway` kodu ve `gateway/Diten.ApiGateway.Tests`; `ocelot.json` kapsam dışıdır, yalnız `integration-agent`
  değiştirir — DL-2 rota değişikliği gerektirirse ayrı bir `integration-agent` adımı açılır (Bölüm 15). DL-3 / DL-4:
  `frontend/Diten.Web` Account ve Profil sayfaları ve 7 dil RESX (Bölüm 0.3, Bölüm 5).

**Kapandı — CT teknik kararı (CT · Destek, 2026-12-15; sahip kararı değildir)**

- **SQ-1 — DL-1/DL-2 tekniği ve "hemen"in süresi.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (c) Gateway'de istek başına iptal denetimi + kısa erişim jetonu
  ömrü (SQ-2); hedef ≤ 30 sn, Gateway ek süre p99 ≤ 1 ms. Mobil: 401 `AUTH_SESSION_ENDED`'de bir kez yenile, yenileme 401 ise giriş
  ekranı (mobil davranışı doğrulanmadı — Beste). Seçenekler (tarihçe): (a) yalnız istek başına denetim; (b) yalnız kısa ömür.
- **SQ-3 — reddin yeri.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) yalnız Gateway; servislerde denetim FU-A. Bilinen istisnalar: servis portlarına iç ağdan
  doğrudan erişim; Web katalog vekilinin Gateway 404/405'te Platform 5057'ye geri düşüşü (`PlatformCatalogProxyController.cs:91-107`;
  iptal 401 olduğu için tetiklenmez); Web kabuğunun kendi doğrulaması (SQ-19). Seçenekler (tarihçe): (b) her servis; (c) ikisi.
- **SQ-4 — akış bozulursa.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) açık-kal — son bilinen kümeyle devam + uyarı + "degraded"; üst sınır SQ-2 kararıyla
  15 dk (yalnız AZ/GMG; öteki kiracılarda kiracı jeton ömrü). Seçenek (tarihçe): (b) kapalı-kal, 503.
- **SQ-5 — akışın taşıması ve kimliği.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (b) yoklama + ayrı akış anahtarı `TokenRevocationFeed:ApiKey`, yalnız
  Gateway'de; yanlış anahtar 401. Seçenekler (tarihçe): (a) ortak iç anahtar; (c) servis kimlik jetonu; (d) RabbitMQ itme.
- **SQ-7 — denetim izi, defter ve olay adları.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) yeni yol c izi + okuma ucu (AC-35); audit-owner Ali; yeni iz kabul,
  mevcut `user_*` olayları (ve rol / izin satırları) aynen kalır. `CT-DECISIONS.md` defter satırı DL-1 kodundan önce. Seçenek (tarihçe):
  (b) FU01 izini genişletmek.
- **SQ-8 — kanal ve jeton ömrü.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) bağlantı, 60 dk, tek kullanım. Seçenekler (tarihçe): (b) 6 haneli kod; (c) ikisi.
- **SQ-9 — e-postayı hangi servis gönderir.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) Auth'un kiracı SMTP hizmeti; kiracı ve dil parametreyle (AC-41).
  Seçenekler (tarihçe): (b) Platform bildirim akışı; (c) merkezi bildirim servisi.
- **SQ-10 — mobilde bağlantı.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) v1 telefonun tarayıcısında Web sayfası; derin bağlantı FU-B. Beste mobil bağlantı
  altyapısını teyit eder. Seçenekler (tarihçe): (b) derin bağlantı; (c) uygulamada kod.
- **SQ-11 — kiracı seçimi.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) girişteki kaynaktan (host / `X-Tenant-Id`). Mobilin kiracıyı nasıl gönderdiği
  doğrulanmadı. Seçenekler (tarihçe): (b) eşleşen her kiracıya e-posta; (c) kullanıcı seçer.
- **SQ-12 — bekleyen bağlantı çakışması.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (b) süresi dolmamış davet / yönetici bağlantısına dokunulmaz, e-posta gitmez;
  `PasswordResetLinkKind` alanı ve koşullu yazım (AC-18). Seçenekler (tarihçe): (a) üzerine yaz; (c) ayrı bağlantı alanları.
- **SQ-13 — eşit yanıt süresi.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) e-posta istek dışında (süreç içi kuyruk, kiracı ve dil parametreyle) + sabit en kısa
  yanıt; ortanca farkı ≤ 50 ms (eşik bu paketin; `SignInTiming` yalnız iş eşitleme emsali). Süreç çökerse e-posta kaybolur, kullanıcı
  yeniden ister. Seçenekler (tarihçe): (b) kalıcı giden kutusu; (c) yalnız sabit gecikme.
- **SQ-15 — "her yerden çık" şimdiki oturumu kapatır mı?** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) iki eylem — "diğerlerini kapat" (varsayılan) ve "bu cihaz
  dahil". Seçenekler (tarihçe): (b) tek eylem şimdiki dahil; (c) tek eylem şimdiki hariç.
- **SQ-18 — tedarikçi kullanıcıları kapsamda mı?** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (b) yalnız DL-1/DL-2 iptal mekanizması (FU01 DL-2 ile `iat`/`sid`
  eşgüdümü); DL-3 hayır (tedarikçi hesabına aynı 202, e-posta yok); DL-4 hayır (`supplier_user` 403). Seçenekler (tarihçe): (a) hiçbir
  dilimde; (c) bütün dilimler.
- **SQ-19 — Web kabuğu.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) v1 ilk veri çağrısı 401 → yenileme → giriş; (b) Web kabuğu denetimi isteğe bağlı (AC-14).
- **SQ-20 — modül kimliği sınırı.** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) MOD-0360-FU02; sınır Blueprint sahibine not olarak iletilir. Seçenek (tarihçe):
  (b) MOD-0017 altında FU.
- **SQ-22 — yazımların bütünlüğü (F-4).** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (b) sıralı önce-yaz + güvenli yönde telafi; Mongo işlemi ve replika kümesi
  önkoşulu yok (AC-2). Seçenek (tarihçe): (a) tek Mongo işlemi.
- **SQ-23 — normal çıkış erişim jetonunu da düşürsün mü (F-11 a).** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) evet — çıkış oturum düzeyi `logout` kaydı yazar,
  `logout` "hırsızlık değil" kümesine girer, `LogoutCommand` önce-yaz yola geçer (AC-42); denetim deposu yazılamazsa çıkış 503 olur, istemci
  yine yerel jetonu siler (SQ-24). Seçenek (tarihçe): (b) yalnız yenileme anahtarı.
- **SQ-26 — soğuk başlangıç (F-11 d).** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (b) en çok 30 sn ilk tam yüklemeyi bekle, sonra "degraded" + uyarıyla hizmete gir
  (AC-38). Seçenekler (tarihçe): (a) 503; (c) beklemeden hizmet.
- **SQ-27 — `sid` taşımayan jetonla "diğerlerini kapat" (F-5).** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) 409 `AUTH_SESSION_CURRENT_UNKNOWN` (7 dil), hiçbir
  şey kapanmaz; Web metni "oturumunuzu yenileyip tekrar deneyin". Seçenekler (tarihçe): (b) hepsini kapat; (c) yeniden girişe yönlendir.
- **SQ-28 — adres başına hız sınırının kurbanı kilitlemesi (R2-6).** **Durum: kapandı — CT teknik kararı, 2026-12-15.** Karar: (a) istemci + adres kovası, aşımda 429 (platform
  emsali); kurbanın isteğini 15 dk kapatma ödünleşimi kabul, kurtarma yönetici sıfırlamasıyla her zaman mümkün. Seçenekler (tarihçe):
  (b) adres kovası yalnız gönderimi sınırlar; (c) adres kovası yok.

**Merkez / Control Tower**
- SQ-7 kararının `CT-DECISIONS.md` defter satırı ve borç listelerinin küçülmesi — DL-1'den önce.
- FU-D (platform "şifremi unuttum" süresi), FU-H (kiracı askıya alma) ve FU-J (izin daraltan öteki yollar) — ilgili sahiplere iletilsin mi.
- r7: Bölüm 0.9'daki kapsam dışı gözlem (ret dalındaki neden yeniden yazımının bütün belge yazımı olması, DL-1) — CT değerlendirir.

## 24. Gerekçe — SAP ve Oracle karşılaştırması

Bu oturumda web kaynağı açılmadı; SAP / Oracle maddeleri genel ürün bilgisidir ve **tamamı belgeyle doğrulanmadı**; yalnız
OAuth / OIDC standart davranışı kesin bilgi olarak yazıldı.

| Konu | SAP Cloud Identity Services (Identity Authentication, IAS) | Oracle IDCS / OCI IAM (identity domains) | Bu paket |
|---|---|---|---|
| Devre dışı kullanıcının jetonu / oturumu | Pasif kullanıcının yeni girişinin reddedildiği bilinir; verilmiş erişim jetonunun ömrü, varsayılan jeton süresi ve "oturumları sonlandır" yönetici işlemi **doğrulanmadı** | Devre dışı kullanıcının yeni girişinin reddedildiği ve oturum süresinin alan ayarı olduğu bilinir; varsayılanlar, jeton iptal / introspection ucu **doğrulanmadı** | Standart OAuth davranışı kesindir: yerelde doğrulanan jeton süresi bitene kadar geçerlidir; çare kısa ömür + yenileme iptali ya da kaynakta denetim (iptal listesi / introspection). Paket ikisini öneriyor (SQ-1 c) |
| Self-servis parola sıfırlama | E-postayla "parolamı unuttum" akışı olduğu bilinir; bağlantı ömrü ve sızdırmama biçimi **doğrulanmadı** | E-posta ve başka faktörlerle hesap kurtarma olduğu bilinir; ayrıntı **doğrulanmadı** | E-posta bağlantısı, 60 dk, tek kullanım, aynı yanıt, hız sınırı (DL-3) |
| Kullanıcının kendi oturum listesi | **doğrulanmadı** | **doğrulanmadı** | DL-4 |
| Global çıkış | SAML 2.0 Single Logout ve OIDC çıkışı desteklendiği bilinir; kapsamı **doğrulanmadı** | SAML / OIDC çıkışı desteklendiği bilinir; ayrıntı **doğrulanmadı** | "Diğerlerini kapat" / "hepsini kapat" (DL-4); jetonlar DL-2 ile düşer |

Sonuç: tasarım (kısa ömür + yenileme iptali + kaynakta iptal listesi) OAuth standartlarının (RFC 7009 jeton iptali, RFC 7662
introspection) ortak çözüm ailesindendir; SAP / Oracle varsayılanları sahibe sunulmadan önce belgeyle doğrulanmalıdır.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek (Auth, tek sahip): jetonda `iat`/`sid`, `TokenRevocation` + iç akış, üç kapatma kapısı + rol / izin geri alma + yönetici sıfırlaması (sıralı yazım), neden ayrımı, iptal kaydının 24 sa TTL'i, yarış koruması, K2 denetim izi + erişim geçmişi ucu | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Gateway iptal denetimi (tek sahip, XMC-001): kayıpsız yoklama, bellek içi küme, soğuk başlangıç, muaf yollar, uçtan uca ret | Repo Scope, Dependencies, Runtime Constraints, Gateway / API Routing Decision, Failure Path to Verify, Acceptance Criteria, Test Expectations | E5 | plan kimliği yok | plan satırı yok |
| DL-3 | kiracı "şifremi unuttum": anonim istek, aynı yanıt, hız sınırı, bağlantı türü, kendi-servis e-postası (7 dil), mevcut kullanım kapısı + iptal kaydı, Web giriş bağlantısı (BL-328 2. aşama), mobil API — DL-1 main'de olunca başlar, DL-2'yi beklemez | Owned Objects, Entity Fields, Repo Scope, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | oturumlarım + "her yerden çık": liste, tek ve toplu kapatma, Profil "Oturumlarım", çıkışın jetonu düşürmesi, kişisel veri saklama; isteğe bağlı yönetici uçları | Owned Objects, Entity Fields, Repo Scope, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | döndürme sonrası hata telafisi (Auth, tek sahip; r7, sahip kararı 03): yenilemede `TryRotateAsync`'ten sonraki hatada eski anahtar koşullu yazımla `rotation-incomplete`, yeni anahtar iptal, 503; yeniden deneme 401 `AUTH_SESSION_ENDED`, öbür oturumlar canlı; kiracı ve platform yenilemesi — DL-1 main'de olunca, canlıya geçişten önce; DL-2 / DL-3 / DL-4'ü beklemez | Module Summary, Ownership and Boundaries, Owned Objects, Repo Scope, Protected Paths, Runtime Constraints, Backend File Convention, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

## Dilim eşlemesi

| Dilim | Zorunlu kabul ölçütleri | İsteğe bağlı kabul ölçütleri | Talep (Beste) |
|---|---|---|---|
| DL-1 | AC-2, AC-3, AC-6, AC-9, AC-10, AC-13, AC-33, AC-34, AC-35, AC-43, AC-44, AC-46, AC-50 | — | T1 — saha çıkışından önce gerekli (DL-2 ile birlikte) |
| DL-2 | AC-1, AC-4, AC-5, AC-7, AC-8, AC-11, AC-12, AC-36, AC-37, AC-38, AC-39, AC-40, AC-45 | AC-14 | T1 — saha çıkışından önce gerekli |
| DL-3 | AC-15 … AC-23, AC-41, AC-47 | AC-24 | T2 — saha çıkışından önce iyi olur |
| DL-4 | AC-25 … AC-31, AC-42, AC-48, AC-49 | AC-32 | T3 — saha çıkışından sonra olabilir |
| DL-5 | AC-51 … AC-56 | — | T1 dayanıklılığı (PR #574 ikinci onaylayanının notu) — canlıya geçişten önce gerekli |
