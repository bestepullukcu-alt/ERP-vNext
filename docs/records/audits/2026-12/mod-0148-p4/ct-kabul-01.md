# MOD-0148 WP-0148-P4 (katalog manifesti) — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/mvp6/WP-0148-P4-catalog-manifest.md`. **Kararlar:** CCC-9
  (Role Permissions grup adı), CCC-77 (S-6: sayfasız manifest için `PagelessUntil` girdisi).
- **Dal:** `feature/sce/mod-0148-p4-catalog-manifest`, taban `108e6137e` (origin/main), uç `ec85e2a6b`, 4 commit, push edilmedi;
  worktree `C:/Users/Ali/erp-vnext-wt-0148-p4`.
- **Sonuç:** **KABUL.** Bloklayan bulgu yok.

## 1. Kapsam (CT ölçtü)

`git diff --stat 108e6137e..ec85e2a6b`: 12 dosya, +185, silinen satır yok.

| Commit | İçerik |
|---|---|
| `06ff787c3` | `SupplierPortalManifestProvider.cs` (sayfasız; iki Tenant ApiPermission) + `SupplierPortalPermissions.cs` (Read / Submit); T-0148-V1-CAT-01 (a)–(f) |
| `99c10dc44` | `Program.cs` tek satır `AddSingleton<IModuleManifestProvider, SupplierPortalManifestProvider>()`, demo-tohum koşulunun dışında; CAT-01 (g) |
| `7ba135c00` | `Nav.Module.SUPPLIERPORTAL`, 7 SharedResource dosyasının her birine bir satır (kiracı modülü, 7 dil) |
| `ec85e2a6b` | `NavManifestL10nGuardTests` içinde `PagelessUntil` girdisi (S-6, CCC-77) |

## 2. Bağımsız CT ölçümü

Ayrık detached worktree @ `ec85e2a6b`. Kendi replica set'i `rs-ctp4` (27043, `enableTestCommands=1`); 8 SupplyChain test URI'si buna
bağlıydı. 27017–27021 kullanılmadı.

- SupplyChain tam suite (filtresiz): **1073 / 0 / 1 atlanan**. Geliştiricinin ölçümüyle aynı.
- Web `NavManifestL10nGuardTests`: **8 / 0**.

Sabotaj: geri alma `git checkout` ile yapıldı. LF sha256 önce ve sonra `7676532c22cf268c`, `git status` temiz, worktree kaldırıldı,
mongod durduruldu.

| # | Değişiklik (üretim) | Kırmızı |
|---|---|---|
| CT-S1 | `Program.cs:160` composition satırı `// CT sabotage` ile değiştirildi | `SupplierPortalManifestCompositionTests.Cat01g_Provider_is_composed_once` |

Geliştirici ölçümü (CT tekrarlamadı): 11 sabotaj kırmızı.

## 3. Açık

- **S-3:** push / PR sahibi. Push modül sonu kuralına tabi; Beste karar verir.
