# AUTH-FU31-DL1 — bağımsız doğrulama 01

- **İş:** MOD-0018-FU31 DL-1, dal `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`, taban `603802760`.
- **Doğrulayıcı:** bağımsız alt ajan. Claude Opus, salt okunur, ipucusuz, işi yazmayan. Derleme ya da test koşmadı; yalnız `git` okuması ve dosya okuması yaptı.
- **İsteyen:** CT · Auth (oturum local_9d5364e5).
- **Kaynaklar:**
  - paket `MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md` (sha256 `07db3711…`);
  - tasarım kaydı `mod-0018-fu31-dl1-design-01.md`;
  - kararlar 03, 05–09;
  - işçi brifi v1.3.

## Tur 0 — `603802760..295548e8f` (iki commit, 39 dosya)

Sonuç **KOŞULLU**: kritik-açık 0, engelleyici-açık 0. On üç "diğer" bulgu çıktı. CT bunları pakete karşı ölçtü; altısını işçiye düzeltme turu olarak verdi:

| # | Bulgu | Paket dayanağı | Karar |
|---|---|---|---|
| 1 | K-3 ve tanım denetimi yalnız `warehouse.` önekli anahtarlara bakıyor | AC-8 "beyan anahtarlarından biri" (paket :712) | düzelt |
| 2 | AC-31 vaka 3a/3b'de `ILogger` iddiası yok | AC-31 "her vakada" (paket :735) | düzelt |
| 3 | AC-28 (iii) plan farkıyla silme yolunun olumlu testi yok | AC-28 (iii) (paket :732) | düzelt |
| 4 | AC-10'da kiracı B yalnız kimlikle karşılaştırılıyor | AC-10 "değiştirmez" (paket :714) | düzelt |
| 5 | AC-29'da "tam 51 geç kaydedilmemiş" sayısı zamanlamaya bağlı | kararsız test | düzelt |
| 6 | `SyncTenantModulesAsync` depo geri alma hatasını yutuyor | AC-31 (c) "hata biriktirir" | düzelt |
| 7 | `WarehouseTestHook` üretim sınıfında açık test kancası (Q358 deseni) | — | bilgi |
| 8 | L10n guard'ı beklenen rol kümesini `const` alanlardan kuruyor | AC-14 | bilgi |
| 9 | AC-26 (iii) daraltma yarısı kiracı B'de koşmuyor | AC-26 (iii) | bilgi |
| 10 | Tamamlama geçişi her koşuda yaklaşık 150 gidiş-dönüş yapıyor | performans | bilgi |
| 11 | AC-30 (iv) yalnız "email" alt dizesine bakıyor | AC-30 (iv) | bilgi |
| 12 | AC-8 eşitleme düzeyinde yalnız PlatformAdmin vakası | AC-8 | 1. madde ile kapandı |
| 13 | E-1 sıralaması zaman damgasıyla ölçülüyor; asıl guard satırın varlığı | E-1 | bilgi |

## Tur 1 — `295548e8f..515abbf6b` (işçinin düzeltme commit'leri `bf9f67944`, `515abbf6b`; 5 dosya)

Sonuç **UYGUN**: kritik-açık 0, engelleyici-açık 0. Altı maddenin altısı da kapandı. Değişen beş dosya da izinli yollardan; `git diff --check` temiz.

Kalan "diğer" notlar (kabulü etkilemez):

- **N1 — `PutawayPickingPackingPermissionOnboardingMongoTests.cs:174-182`.** B içerik özeti `IsDeleted`, `DeletedAt` ve `UpdatedAt` alanlarını içermiyor. DL-1 yalnız kalıcı siler, bu yüzden bugün etkisiz. DL-2'nin soft delete koşucusunda anlam kazanır; DL-2 brifine taşınır.
- **N2 — katalog yolu.** `ModulePermissionResolver`, PlatformAdmin ve silinmiş anahtarları profil görmeden düşürür: dışlanır, reddedilmez. Güvenli bir davranış, bu dalda değişmedi. Depo için üretimde fiilen ulaşılamaz.
- **N3 — `:397`.** Kimlik tekilliği iddiası Mongo `_id` tekilliği yüzünden hiç kırmızı olamaz. Asıl guard küme eşitliğidir.
- **N4 — `Sync:619-657`.** Başarısız depo geri alması, eski satırı olan her rol için ayrı ayrı denenir: en çok 5 aynı hata. Eski desen.

## CT'nin kendi ölçümleri

İşçi HEAD'i `515abbf6b`. Kayıtlı koşu: `auth-fu31-dl1-kanit-01`.

- Kapsam 39/39 izinli yol.
- AC-16: dal okuması çıkış 0, sabotajı çıkış 1.
- V2, V3, V4 ve V5.
- İşçinin sabotaj özelliklerinden CT'nin seçtiği 12 sabotaj bağımsız olarak koşuldu.

Sonuçlar kayıtlı koşunun `sonuc.txt` dosyasındadır.
