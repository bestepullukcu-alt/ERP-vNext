# MOD-0360-FU02 — sahip kararları 01 (DL-1 kod başlangıcı)

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü CT · Auth sohbetinde doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-16).
- **Kişi adı:** Yazılmaz; sahip = MOD-0360 sahibi (paket künyesi `owner`), onaylayan bestepullukcu-alt (SQ-21).
- **Paket sürümü:** r5, sha256 `720804554ca1c005cb6116d25d339243e7abe8fa62be1507772a5c033ae02a22`. `pack_approval.py check --ref origin/main`
  2026-12-16: "onaylı — HIGH · onaylayan bestepullukcu-alt · 2026-12-16" (PR #546, main `5425962c0`).
- **S0 kararları:** paketin Bölüm 0.2 ve 0.7'sindedir (CT teknik kararları ve sahip kararları, 2026-12-15). Burada yeniden yazılmaz;
  paket metni onaylı ve donuktur.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 1 | MOD-0360-FU02 DL-1 (Auth çekirdeği) kod işi başlar: CT · Auth iş paketi prompt'unu yazar, dağıtım kapısından geçirir, işçiyi başlatır ve kabul eder. Kapsam yalnız DL-1; DL-2 (Gateway), DL-3 ve DL-4 ayrı iş paketleridir. | «Evet, başlasın» | CT · Destek sohbeti, aktarılan | 2026-12-16 |

## Soru nasıl soruldu (CT · Destek'in aktardığı biçimde)

- **Soru:** "MOD-0360-FU02 ilk dilimin kod yazımı başlasın mı?"
- **Açıklama:** devre dışı bırakılan, silinen ya da rolü geri alınan kullanıcı en geç 30 saniyede düşer; yalnız Auth servisinde
  değişiklik yapılır; kodu işçi oturumu yazar, ardından kabul kontrolü yapılır; push, PR ve merge ayrıca sorulur.
- **CT · Auth düzeltmesi:** 30 saniyelik hedef DL-1 + DL-2 birlikte karşılanır (SQ-1). DL-1 tek başına iptal kaydını yazar ve
  yenilemeyi keser; elde kalan erişim jetonunu ilk istekte reddeden Gateway denetimi DL-2'dir. Aşağıdaki değerlendirmeye bakın.

## DL-1 tek başına bıraktığı son durum (CT · Auth değerlendirmesi, 2026-12-16)

DL-1 main'e DL-2'siz girerse bugünkünden daha az güvenli bir durum oluşmaz:

- Erişim jetonu bugünkü gibi kiracının `SessionTimeoutMinutes` süresi kadar yaşar. AZ/GMG için ara önlem (SQ-2, 15 dk) bir
  yapılandırma işidir ve onu Beste uygular. DL-1 bu pencereyi kısaltmaz.
- Yenileme bugünkü gibi reddedilir. Silme kapısı artık anahtarları da iptal eder (bugün etmiyor).
- Yazılan iptal kayıtlarını DL-2 gelene kadar kimse okumaz. İç akış ucu Gateway'den dışarı açılmaz. Akış anahtarı boşken ya da
  yoksa her çağrıya 401 döner (prompt bunu ayrıca ölçer).
- Yeni ret yolları hep güvenli yöndedir: denetim satırı yazılamazsa kapatma ya da geri alma 503 ile durur (SQ-24), iptal
  kaydından sonraki 5 saniyede başlayan giriş 401 alır (AC-46).
- Bilinen yan etki: rolü ya da izni geri alınan kullanıcı 5 saniye içinde giriş yaparsa Web giriş sayfası bugünkü genel
  "oturum sona erdi" metnini gösterir. Özel metin (`Auth.Error.SessionEndedRetry`, AC-47) DL-3'tedir.

Sonuç: DL-1 tek başına güvenlidir, ama T1'in "hemen düşer" hedefini tek başına karşılamaz. Hedef DL-2 ile karşılanır.

## SQ-7 — defter kararı (Control Tower)

- **Yeni iz:** `## İzler` bölümüne `auth-oturum-erisim-gecmisi` (yol c, yazıcı); belirteç `ISessionAccessAuditWriter`'ın önce-yaz
  deneme üyesi. Kural AUD-001 §5.c'nin beş koşulu DL-1 testleriyle kanıtlanır (FU01 `auth-tedarikci-erisim-gecmisi` deseni).
- **Listeler yalnız küçülür (yalnız DL-1'in değiştirdiği komutlar):**
  - `## K2 borcu`'ndan çıkanlar: `SetUserActiveStatusCommand`, `UpdateUserCommand`, `DeleteUserCommand`, `AdminResetPasswordCommand`,
    `RevokeRoleCommand` (5).
  - `## Bilinen borç`'tan çıkan: `RevokePermissionCommand` (1).
  - `SetTenantPasswordCommand` DL-3'te, `LogoutCommand` DL-4'te çıkar. DL-1 onlara dokunmaz.
- **Yazımın yeri:** `CT-DECISIONS.md` satırı, defter satırı, `AcceptedTrails` ve `PinnedCounts` aynı commit'te yazılır; kararı
  izin verdiği satırla aynı değişiklikte gözden geçirmek dosyanın kuralıdır. Emsal MOD-0360-FU01 DL-1 (`39ad4617e`). Satırın
  metni DL-1 iş paketi prompt'unda verilir.

## SQ-18 — FU01 DL-2 ile `iat` / `sid` eşgüdümü (yazılı)

- 2026-12-16 ölçümü: main'de kiracı erişim jetonu `sid` taşımıyor. `TokenService.cs`'teki `iat` geçişleri yalnız doğrulama
  okumasıdır. FU01'in tedarikçi oturumu için `iat` / `sid` ve `RefreshToken.SessionStartedAtUtc` işi hiçbir dalda kodda değil.
  `feature/platform/mod-0360-fu01-dl2-0` dalı main'e birleşmiş (fark yok) ve yalnız izin işidir.
- **Eşgüdüm:** DL-1 claim adlarını (`iat` UNIX tam saniye, `sid` = `RefreshToken.SessionId`) ve üretimi `TokenService` içinde
  kurar. FU01 DL-2 tedarikçi jetonunda aynı claim'leri aynı üyeyle üretir, ayrı ad açmaz. `SessionStartedAtUtc` DL-4'tedir
  (paket Bilgi 3: hangi dilim önce gelirse o yazar). Bu not FU01 DL-2'nin iş paketi yazılırken okunur.

## Sınırlar

- Bu kayıt işçiyi başlatma izni değildir. CT · Auth'ta işçi, sahibin bu sohbetteki kendi sözüyle başlar (FU32 DL-0, DL-6 (a) ve
  FU04 DL-1'deki gibi).
- Push, PR ve main'e birleştirme ayrı sözle olur.
- DL-2, DL-3 ve DL-4 bu kararın kapsamında değildir.

Bu kayıt commit'ten sonra değiştirilmez.
