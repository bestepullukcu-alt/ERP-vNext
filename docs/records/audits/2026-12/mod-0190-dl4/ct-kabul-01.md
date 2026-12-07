# MOD-0190 WP-0190-SIGNOFF-SOD-01 (DL-4, imza rolleri ve görev ayrılığı) — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** WP-0190-SIGNOFF-SOD-01 (HAZIR `cc0ce4a96`). Pack r9e §27–§28 (sha `4e1c29a6…`, `approvals.tsv:159`).
- **Dal:** `feature/sce/mod-0190-dl4-signoff-sod`, taban `108e6137e`, uç `fc72e3261`, 2 commit, push edilmedi;
  worktree `C:/Users/Ali/erp-vnext-wt-0190-dl4`.
- **Sonuç:** **KABUL — KOŞULLU.** Bloklayan bulgu yok. Koşul: §4'teki C-1'e bağlı satırlar C-1 yayımlanınca kabul edilir; §5'teki iki ekran
  seçimi sahip kararı bekler.

## 1. Kapsam

`git diff --stat 108e6137e..fc72e3261`: 49 dosya, +1733 / −57.

| Commit | İçerik |
|---|---|
| `f8d501a10` | Arka uç ve testler. Bileşenler: rol başına izin (S-D1, 9 sabit, 6 anahtar); görev ayrılığı dizini `sandop_actor_snapshot` (S-D2); plan durumu (GG-3); deneme sınırı (imza 5, oluşturma/yakalama 3); GG-2 dizin göçü; şema kapalıyken 503; `Program.cs` sağlık uçları; manifest `ApiPermissions` |
| `fc72e3261` | Web: imza paneli yalnız kişinin rollerini listeler, rol 403'ü o rolü düşürür, `SIGN_OFF_SAME_ACTOR` eşlemesi; 3 metin × 7 dil; `SharedResource` × 7'ye 5 `Perm.Entity.SANDOPPLANSSIGNOFF*` satırı (yalnız ekleme) |

## 2. Bağımsız CT ölçümü

Ayrık detached LF worktree @ `fc72e3261`. Kendi replica set'i `rs-ctdl4` (27044, `enableTestCommands=1`); 8 SupplyChain test URI'si buna
bağlıydı. Her sabotajdan önce test veritabanları silindi. 27017–27021 kullanılmadı.

- SupplyChain tam suite (filtresiz): **1117 / 0 / 1 atlanan** (geliştirici 1116 + 1 atlanan; fark, geliştiricinin son koşusundan sonra
  eklenen AC-SG06 fail point satırı).
- `TenantArchitecture.ArchitectureTests`: **232 / 232**.
- Web (`Sandop|EnforcedPermission|NavManifest` süzgeci): **69 / 69**.

Sabotajlar (CT; geri alma `git checkout`, her birinde sha256 önce = sonra, `git status` temiz; worktree kaldırıldı, mongod durduruldu):

| # | Değişiklik (üretim) | Kırmızı |
|---|---|---|
| CT-S1 | `SandopSchema.cs:62` `sandop_actor_snapshot` dizini tekil değil | 5: `AC_SG03` ×2 (mağaza + HTTP), `AC_SG07_Y3`, `AC_SG08`, `AC_SG12_a` |
| CT-S2 | `SandopPlanRules.cs:22` aynı kişi çakışması `SIGN_OFF_ALREADY_RECORDED` olarak sınıflandı | 5: `SG_S19` birim, `AC_SG03` ×2, `AC_SG07_Y3`, `AC_SG08` |
| CT-S3 | `SandopRepository.cs:21` `SignOffAttempts` 5 → 3 | 3: deneme sınırı Theory (imza 4→201, 5→503), `AC_SG07_Y5` |

CT-S3'ün ilk denemesi geçersizdi. Dosya deseni (`*SandopRepository.cs`) önce `ISandopRepository.cs`'e eşleşti ve değişiklik uygulanmadı.
Desen `*/SandopRepository.cs` yapılıp yeniden koşuldu; yukarıdaki sonuç budur.

Geliştirici ölçümü (CT tekrarlamadı):
- 28 sabotajın 28'i kırmızı.
- Web.Tests'te 25 kırmızı; taban ve son aynı küme (`PvgCaseIntakeTriageWebTests` 24, `ReturnDetailsBehaviorTests` 1). Bu dilimle ilgisi yok.
- vitest'te 2 dosya kırmızı (Windows yol ayırıcısı). Tabanda ölçülmedi.

## 3. Kod okuması (CT)

- `EnforcedPermissionDeclarationGuardTests.Declared()` artık manifestin `ApiPermissions` anahtarlarını da sayıyor. M-02 / M-03 için
  gerekli; guard gevşemedi, kaynak eklendi. CT teyit eder.
- SupplyChain `Program.cs` değişti. Bileşim sha'sı bu dilimle yeniden sabitlenir.
- SG-S8 pakette "Y-1 ve Y-2" der; ölçülen yakalayıcı Y-1 ve Y-5'tir.
- SG-S14'ün ikinci parçasını AC-SG11 (f) ve AC-SG12 (c) yakalar; (a) değil, çünkü yeni kodda v1 dizini hiç kurulmuyor.
- Bu iki sapma bir sonraki pack revizyonunda metne alınır.

## 4. C-1'e bağlı satırlar ("kod + test hazır, kabul C-1'i bekler")

- AC-SG03 `SIGN_OFF_SAME_ACTOR` kodu, C-1 (4).
- AC-SG08'deki "rol 403'ü 400'den sonra" sırası, C-1 (4).
- AC-SG04 ve AC-SG05 durum geçişi, C-1 (5).
- AC-SG11, C-1 (6).
- AC-SG10: test yok, C-1 YAML'ı yayımlanınca yazılır.
- Web, `SIGN_OFF_SAME_ACTOR`'ı C-1'den önce `PublishedCodes` listesine aldı.

## 5. Açık (sahip kararı)

1. **Rol 403 davranışı:** rol 403 alınca o rol listeden düşer, form öteki roller için açık kalır. Rol kalmazsa form §23.8 kuralıyla kapanır.
   CT önerisi: kabul.
2. **AK-7 bilgi metni (§27.13, 7 dil):** "Yalnız güncel anlık görüntüdeki imzalar planı onaylar ya da reddeder." CT önerisi: kabul.
3. **Hat test veritabanları:** eski takımın (tek kişi, beş rol) koştuğu bir veritabanında yeni tekil dizin kurulamaz ve sahte kırmızı verir.
   CT koşularında önce test veritabanını sil (TN-5 benzeri). Not olarak kalır.
