# MOD-0018-FU33 (aday) — satın alma onay rolü, yön kaydı 01

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin sözü CT · Destek sohbetinde verildi. Bu kayda CT · Destek'in 2026-12-01 tarihli oturumlar arası iletisiyle aktarıldı. Bu sohbette sahip doğrudan söylemedi; kayıt aktarılan sözü olduğu gibi taşır.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.

## Aktarılan söz ve yanıtladığı soru

- **Söz:** «Evet, öyle olsun» (CT · Destek sohbeti, 2026-12-01).
- **Soru:** «Satın alma onay izinleri (`procurement.requisitions.approve`, `procurement.sourcing.evaluate`) yeni bir 'Satın Alma Yöneticisi' rolünde ve yalnız açık atamayla mı verilsin?»

## Yön (yalnız bu kadar)

1. İzinleri ve rolü önce satın alma paketleri tanımlar: MOD-0141 ve MOD-0145. Paket sahibi Beste'dir.
2. Auth tarafında iki izin `ExplicitGrantOnlyPermissions` listesine girer. Rol, ayrı bir MOD-0018 FU ile eklenir.
3. Auth sürümü, iki anahtarı bildiren Procurement sürümünden önce her ortamda dağıtılır. Liste var olan satırı silmez (`ExplicitGrantOnlyPermissions.cs`); emsal MOD-0140 `read-tenant-wide` sırası.

**Bu sözün kapsamı:** Aktarılan söz yalnız bu yönü kapsar. Bu söz şunlar için izin değildir: paket açma ya da yazma, kod, push, PR. MOD-0018-FU33 kimliğinin ayrılması (kayıt satırı) da bu sözün kapsamında değildir. Her biri ayrıca sahibin sözünü ister.

## Ölçüm (origin/main `2cea20b67`, salt okunur)

- **İki anahtar bugün yok:** kod, test, manifest ve paketlerde sıfır sonuç.
  - MOD-0141 :37, requisitions için `submit`'i sayar, `approve`'u saymaz.
  - MOD-0145 :37, sourcing için `award`'ı sayar, `evaluate`'i saymaz.
- **Manifest:** Procurement'ın tek manifesti `procurement-suppliers`'tır (`SupplierOnboardingManifestProvider.cs:15`). Requisitions ve sourcing anahtarları Auth kataloğunda yok.
- **SuperAdmin geçişi:** Procurement'ın yetki işleyicisi SuperAdmin'i izin claim'ine bakmadan geçirir (`PermissionAuthorizationHandler.cs`, `HandleRequirementAsync`; MOD-0140 :350). Liste bunu kapatmaz. CT · Destek bunu sonraki işler listesine yazdı.

## Kimlik ön kontrolü (DCP-002, fail-closed)

- **Kimlik:** `verify_module_id.py . --check-id MOD-0018-FU33 --name "Procurement Approval Role and Explicit Grants" --parent MOD-0018` sonucu: `OK MOD-0018-FU33: proven against Blueprint/registry`.
  - FU33 bütün dallarda hiç kullanılmamış (`git log --all -S`).
  - Ad bir öneridir.
- **Keşif:** `--discover "procurement approval role requisition approve sourcing evaluate explicit grant only"`, çıkış 3.
  - Rapor: `docs/records/audits/2026-12/mod-0018-fu33/DISCOVERY.txt`, sha256 `f29bc233…`.
  - Bulgular ve CT değerlendirmesi:

    | Bulgu | Değerlendirme |
    |---|---|
    | SoR MOD-0358 Delegated Authority & Approval Limits (`planned`, management-governance; yetki politikası, onay limiti, yetki devri) | **Açık soru.** Onay yetkisinin tutar limiti ve yetki devri MOD-0358'in SoR'udur. FU33 yalnız RBAC iznini ve rolü kurar; limit ve devir kurmaz. Bu sınır FU33 paketinde yazılmalı; MOD-0358 sahibine bilgi verilir (XMC-001). |
    | SoR MOD-0144 (contracting) | Kelime eşleşmesi; ilgisiz. |
    | Kayıt ve paket bulgusu MOD-0018-FU32 | Mükerrer değil. FU32 kapsamı sahip kayıtları 01 ve 04 ile depo, CRM, barkod, sayım ve geri çağırmayla sabittir. |
    | Gateway `requisitions` ve `sourcing` → 5065, `roles` → 5056 | Üretici–tüketici; gateway değişikliği gerekmez. |
    | Görev bulguları (MVP-6 Q34, Q230, Q399) | Kelime eşleşmesi; ilgisiz. |

## İlk kapsam önerisi (karar değil)

- **MOD-0018-FU33:**
  - iki anahtar `ExplicitGrantOnlyPermissions`'a girer, anahtar başına gerekçeli `const` ile; desen PR #466;
  - satın alma paketlerinin tanımladığı rol, sistem rolü olarak eklenir; adı 7 dilde;
  - roller iki anahtarı otomatik almaz;
  - dağıtım sırası kabul maddesi olur.
- **Ön koşul:** MOD-0141 ve MOD-0145 revizyonları anahtarları ve rolü tanımlar. Onları Beste'nin satın alma hattı yazar; bu Auth işi değildir.

## Açık

- MOD-0358 sınırı (yukarıda).
- FU33 kayıt satırı ve paket yazımı için sahibin sözü.
- Rolün izin kümesi (hangi okuma ve yazma anahtarları) satın alma paketlerinden gelir.

Bu kayıt commit'ten sonra değiştirilmez.
