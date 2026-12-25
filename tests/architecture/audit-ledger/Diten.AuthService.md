# Denetim defteri — Diten.AuthService

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001) · Ölçen test: `AuditTrailStandardTests`

Bu dosyada yalnız **bildirim** durur; bir komutun denetlenip denetlenmediği buradan değil, `services/Diten.AuthService/src` altındaki
üretim kodundan okunur. Biçim ve bölümlerin anlamı: [README.md](README.md).

## İzler

| iz | yol | tür | belirteç |
|---|---|---|---|
| auth-kullanici-iletimi | b | yazıcı | IUserAuditRecorder.RecordAsync/AdminPasswordReset.ResetAsync |
| auth-gunlugu | aday | yazıcı | IAuthAuditService.WriteAsync/IAuthAuditService.WriteEmptyRoleLoginAsync |
| auth-rbac-gunlugu | aday | yazıcı | IRbacAuditRecorder.RecordAsync |
| auth-tedarikci-erisim-gecmisi | c | yazıcı | ISupplierAccessAuditWriter.WriteAttemptOnceAsync |
| auth-oturum-erisim-gecmisi | c | yazıcı | ISessionAccessAuditWriter.WriteAttemptOnceAsync |

Ölçüm notları (2026-10-02; `yol = aday` kabul edilmemiş demektir ve o ize giden komut borçta kalır):

> **auth-kullanici-iletimi** — `authAuditLogs` + `IPlatformAuditForwarder` ile merkezi günlüğe. En iyi çaba: iletim hatası yutulur. BL-529 (2026-10-04): yönetici parola sıfırlaması aynı yazıcıyı `AdminPasswordReset.ResetAsync` içinden çağırır (kayıt `finally`'de, her sıfırlama yolu bu yardımcıdan geçer) — belirteç o çağrıdır.
> **auth-gunlugu** — `authAuditLogs`: yazılıyor, güncelleme/silme yok — ama okuyan uç YOK; eşdeğer iz kabul koşulu (kural §5.c-3) sağlanmıyor.
> **auth-rbac-gunlugu** — `authAuditLogs` (rol/izin değişiklikleri): aynı gerekçe — okuyan uç yok.
> **auth-tedarikci-erisim-gecmisi** — MOD-0360-FU01 DL-1 (CT kararı A-1, 2026-11-13, `CT-DECISIONS.md`): tedarikçi kullanıcı bağının üç komutu (`CreateSupplierActorBindingCommand`, `RevokeSupplierActorBindingCommand`, `CorrectSupplierActorBindingCodeCommand`) `authAuditLogs`'a `EntityType` + `EntityId` ile yazar. Kural §5.c beş koşul, her biri DL-1 testiyle: (1) kim / ne / ne zaman / kiracı — `SupplierAccessAuditWriterTests`; (2) yazıcı ve okuyucuda güncelleme / silme üyesi yok — aynı sınıf; (3) kiracı tarafında okunur: `GET api/users/supplier-bindings/{id}/history` (`auth.supplier-bindings.read`), okuma merkezi günlüğe meta-denetim satırı bırakır, teslim edilemezse 503 — `SupplierBindingHistoryHttpTests`; (4) gerçek depo, önce-yaz (çağıranın kimliğiyle bir kez), sonuç satırı iş yazımıyla AYNI Mongo işleminde, deneme yazılamazsa komut 503 ve iş verisi yok (K2) — `SupplierAccessAuditWriterTests`, `SupplierBindingHistoryHttpTests`; (5) bu satır + `AcceptedTrails`. Belirteç deneme satırının çağrısıdır; üç işleyici de onu iş yazımından önce çağırır.
> **auth-oturum-erisim-gecmisi** — MOD-0360-FU02 DL-1 (CT kararı SQ-7, paket r6 §21, `CT-DECISIONS.md`): altı komut (`SetUserActiveStatusCommand`, `UpdateUserCommand`, `DeleteUserCommand`, `AdminResetPasswordCommand`, `RevokeRoleCommand`, `RevokePermissionCommand`) oturum kapatma denemesini ve sonucunu `authAuditLogs`'a kendi satır tipiyle (`EntityType` + `EntityId`, `AttemptId`, `Phase`) yazar; olay `auth.user.sessions-revoked`. Kural §5.c beş koşul, her biri DL-1 testiyle: (1) kim / ne / ne zaman / kiracı — `RevocationAuditFailClosedTests`; (2) yazıcı ve okuyucuda güncelleme / silme üyesi yok — `ISessionAccessAuditWriter` yalnız `WriteAttemptOnceAsync` / `WriteOutcomeOnceAsync` (ekle-yalnız), `ISessionAccessAuditReader` yalnız okur; (3) kiracı tarafında okunur: `GET api/users/{id}/access-history` (`auth.users.read`), okuma merkezi günlüğe meta-denetim satırı bırakır, teslim edilemezse 503 — `AccessHistoryHttpTests`; (4) gerçek depo, önce-yaz deneme satırı iş yazımından önce, yazılamazsa komut 503 ve iş verisi yok (K2); Mongo işlemi yok — sıralı yazım (SQ-22) — `RevocationAuditFailClosedTests`, `RoleAndPermissionRevokeTests`, `ThreeDoorsOrderedWriteTests`; (5) bu satır + `AcceptedTrails`. Belirteç deneme satırının çağrısıdır; altı işleyici de onu kendi `ISessionAccessAuditWriter` alanı üzerinden iş yazımından önce çağırır. `SetUserActiveStatusCommand` ve `UpdateUserCommand` K2 borcunda kalır: etkinleştirme ve profil yolları yol b yazmayı sürdürür (FU-K).

## İstisnalar

| komut | sınıf | gerekçe |
|---|---|---|
| IssueServiceIdentityTokenCommand | İ5 | Hiçbir kalıcı iş kaydını değiştirmez: bir servis istemcisine kısa ömürlü belirteç verir ya da reddeder; verilen ve reddedilen her istek (istemci, kiracı, hedef kitle, UTC gün; ret için sonuç kodu) güvenlik olayı olarak `authAuditLogs`'a yazılır ve verilen belirtecin kaydı yazılamazsa belirteç verilmez. |

## Dolaylı

| komut | iz | üzerinden |
|---|---|---|

## Bilinen borç

Bu liste **yalnız küçülür**. Satır eklemek yasaktır; denetlenen ya da silinen komutun satırı çıkarılır (test bunu zorlar).

- AssignPermissionCommand
- ChangePasswordCommand
- CreatePermissionCommand
- CreateRoleCommand
- DeletePermissionCommand
- DeleteRoleCommand
- ForcedChangeTenantPasswordCommand
- LoginCommand
- LogoutCommand
- PlatformLoginCommand
- RefreshTokenCommand
- RegisterCommand
- ResendMfaCommand
- SetAccountKindCommand
- SetTenantPasswordCommand
- UpdateRoleCommand
- VerifyMfaCommand

## K2 borcu

Sahip kararı (2026-10-02, kural §4.3): kimlik · yetki · kiracı durumu · GxP kaydı · KVKK-özel veri değiştiren komutta kayıt
yazılamazsa işlem DURUR. Aşağıdaki komutlar denetleniyor ama bugün kayıt yazılamasa da tamamlanıyor (en iyi çaba).
Bu liste de **yalnız küçülür**: komut kapalı-başarısız yola geçince satırı çıkarılır.

Liste nasıl çıkarıldı: yol `b` ile denetlenen sekiz kullanıcı yaşam döngüsü komutunun hepsi (kimlik). `IUserAuditRecorder` yerel yazımı ve iletimi hata olursa yutar.

CT kararı 2026-10-14 (WP-MVP1-AUDIT1, `CT-DECISIONS.md`): MOD-0022 e-imza yeniden kimlik doğrulama komutları (`ConsumeESignTicketCommand`, `IssueESignWindowTicketCommand`, `ReauthenticateForESignCommand`) aynı `IUserAuditRecorder` ile merkezi günlüğe iletilir ve en iyi çaba yazdığı için bu listeye alındı (8 → 11). Kapanış: FU-0022-AUD-02 (önce-yaz kalıbı, `WriteOnceAsync`).

- AssignRoleCommand
- ConsumeESignTicketCommand
- CreateUserCommand
- IssueESignWindowTicketCommand
- ReauthenticateForESignCommand
- ResendUserInvitationCommand
- SetUserActiveStatusCommand
- UpdateUserCommand
