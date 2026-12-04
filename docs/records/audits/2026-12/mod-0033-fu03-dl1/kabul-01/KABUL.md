---
format: rep-001-v2
module: MOD-0033-FU03
work_package: AUTH-FU03-DL1
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md@6fa866346a3b780fc38a29a20f7e365c91dec8c2:449
decision: accepted
completion: WP Done
conditions: -
commit: 9e5fb4da0d3d89d4921d76e0bddb5db6469196d0
evidence: docs/records/audits/2026-12/mod-0033-fu03-dl1/kabul-01/kanit-01/run-record-v1.json@f8b669cba75f896e7546e528783ae6648a7105f9
acceptance_list: docs/records/audits/2026-12/mod-0033-fu03-dl1/kabul-01/LISTE.md@1e680e27d4b5026d65ab1fa2b342c5cfe714b962
date: 2026-12-04
supersedes: -
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-01 (14 sabotajın CT tarafından bağımsız yeniden uygulanması dahil)
implementer: işçi oturumu local_f61a440c (Claude Opus 5.5; prompt PSS-AUTH-FU03-DL1-P v1.1, sha256 4bcbd427…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md@6fa866346a3b780fc38a29a20f7e365c91dec8c2
---

# Kabul kaydı 01 — AUTH-FU03-DL1

> **CT kararı (2026-12-04):** `accepted`, `WP Done`. CT · Auth kanıtı kendisi koştu; kod incelemesini işi yazmayan bir alt ajan
> yaptı.

MOD-0033-FU03 DL-1 kabul edildi. Kapsam (paket ad07e820…, onaylı HIGH, approvals.tsv main):

- Tek üretim dosyası `ServiceIdentityTokenAudiencePolicy.cs`:
  - yeni hedef kitle `TRUSTED_MDM_REFERENCE_CONSUMER` (sahip kararı D-1);
  - altı satırlık kapalı, ordinal çift tablosu: `Diten.MDM` × AUDIT / WORKFLOW / REFERENCE_DATA ve
    `TRUSTED_MDM_REFERENCE_CONSUMER` × `Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL` (D-3);
  - `Diten.MDM` × yeni hedef kitle yok, `Diten.Procurement` yok (D-5), joker ve yapılandırma yok;
  - `TryResolveIdentityAudience` değişmedi: boş değer hâlâ `TRUSTED_AUDIT_SOURCE_INGEST`.
- Çağıranlar (işleyici, doğrulayıcı, veren, kayıt doğrulayıcı, uzlaştırıcı, işletim servisi) değişmedi; tabloyu tek dosyadan okurlar.
- FU08 D-1'i teslim eder. FU04 K-4 sırası: ortak politika dosyasına ilk bu dilim girdi.

DL-1 dilimi paket :449'da tanımlıdır: AC-1…AC-12, E4. AC-13 ve AC-14 DL-2'nindir (sahibin koşacağı pilot etkinleştirme, depoda
değişiklik yok); AC-15 FU08'indir ve zorunlu değildir. Üçü bu listede yoktur.

- **Kod:** İşçi dalı `feature/pss/mod-0033-fu03-service-identity-reference-read-audience-dl1`, taban `6fa866346` (prompt v1.1
  Expected HEAD). Tek kod commit'i: `a5284200d` (10 dosya, +1011 −8).

  Doğrulanan ağaç `9e5fb4da0`'dır: `a5284200d` + yalnız kabul girdileri (`kabul-01/` altında kanıt betiği v01, izinli yollar,
  işçi raporu). Kabul commit'leri CT'nin yerel dalındadır: `chore/ct/auth-fu03-dl1-kabul`. İşçinin dalına dokunulmadı.
- **Kapsam (AC-12):** `git diff --name-only 6fa866346..9e5fb4da0`, kanıt dizini dışında 10 dosya verir. Hepsi prompt v1.1'in
  izinli 10 yolundadır; izinli olup değişmeyen yol yok. `git diff --check` temiz. Sabotaj: listede olmayan dosya ekleyen sarkık
  commit izinli dışı diye raporlandı.
- **Kanıt:** Kayıtlı koşu `kanit-01`, kabulün dayandığı tek koşudur:
  - `run_record.py`, kod ağacı `9e5fb4da0`, betik v01;
  - ham çıkış 0, `zorunlu geçti 23 / 23`;
  - 2026-12-04 08:27–08:58 UTC.

  İçeriği:
  - kapsam (AC-12) ve sabotajı;
  - paket onayı: `pack_approval.py check --ref HEAD` çıkış 0, «onaylı — HIGH · onaylayan GMG-ERP · 2026-11-30», paket sha256
    `ad07e820…`; bir karakteri boşlukla değişmiş sarkık kopyada çıkış 1;
  - D5: Auth API Release derlemesi, 0 hata (5 uyarı, değişmeyen dosyalarda);
  - D1: Auth Application `~ServiceIdentityTokens` 390 / 0 / 0; D2: ServiceClientRegistry.Tests 172 / 0 / 0;
    D4: Platform `~TrustedServiceTokenValidation` 33 / 0 / 0 (Platform kodu değişmedi); D3: Auth Application tam takım
    3222 / 0 / 0. Hepsi sahipli Mongo (`DITEN_REQUIRE_OWNED_MONGO=1`, `/opt/homebrew/bin/mongod`), 0 atlanan;
  - işçinin tablosundaki 14 sabotajın hepsi, CT'nin kendi yazdığı metin değişiklikleriyle bağımsız yeniden uygulandı. Her birinde
    çapa tam bir kez bulundu, derleme hatası olmadı, adı geçen test kırmızıya döndü; özgün baytlar geri yazıldı (sha eşit, mtime
    ileri alındı), aynı proje / süzgeç yeşile döndü, ağaç temiz kaldı.

  `AccountKindAcceptanceHost.Tests` koşulmadı: prompt v1.1 bunu bilerek dışarıda bırakır (politika sınıfına başvurmaz, servis jetonu
  yolunu sınamaz, CI'da macOS işinde koşar).
- **Önceki ölçümler (kabule dayanak değil):** Kayıtlı koşudan önce CT aynı ağaçta (`a5284200d`, ayrık kopya) kayıtsız ölçtü:
  D1 390 / 0, D2 172 / 0, D4 33 / 0, Release 0 hata. Tam takımın ilk koşusu 22 kırmızı verdi; hepsi `ServiceIdentityTokens` ad
  alanındaki bilinen kararsız pipe / FIFO ailesindendir (5 `ServiceClientOperationalProvisioning*`, 17
  `ServiceClientSecretOutputSinkUnixTests`; FU31 DL-2 kabul-01 KABUL.md "Kararsız testler"). Bu dal o dosyalara yalnız satır ekler
  (Runner test dosyası) ya da hiç dokunmaz. İkinci tam koşu 3222 / 0, kayıtlı koşudaki D3 de 3222 / 0.
- **Doğrulama:** `dogrulama-01.md`. Tek tur (`6fa866346..a5284200d`) UYGUN: kritik 0, engelleyici 0; 3 "diğer" bulgu:
  1. AC-10'un 503 yarısı geçersiz PEM'li verenle sınanır. İşleyici çifti verenden önce denetlediği için tablo dışı çift işleyiciden
     verene ulaşamaz; iki ret aynı `InvalidOperationException` → 503 dalına düşer. Pakete aykırı değil; bilgi.
  2. Paketin izin verdiği davranış değişiklikleri (aşağıda, Sapmalar).
  3. İncelemede test koşulmadı. `kanit-01` ile kapandı.
- **Gerekli kanıt seviyesi:** E4 (paket :449). Sağlayan kanıtlar:
  - gerçek, sahipli Mongo: AC-3 kiracı A / B izin ayrımı, AC-11 denetim satırında sır yok;
  - kiracı sınırı: AC-3 (sabotaj: izin sorgusundan TenantId yüklemi kalkınca kırmızı);
  - hata yolları: AC-4, AC-5, AC-6, AC-7, AC-8, AC-9, AC-10;
  - denetim: AC-7 (bilinmeyen istemci sabit kodla), AC-11 (iki sızıntı sabotajı).
- **Liste:** `LISTE.md`. Bu WP'nin ölçütleri: AC-1…AC-12. On ikisi de `geçti`.

## Sapmalar

- **Paketin izin verdiği iki davranış değişikliği** (doğrulama-01 bulgu 2):
  - kalıcı `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER` olan bir `Diten.MDM` kimliği eskiden 409 (PurposeInconsistent)
    alıyordu, şimdi 403 (AudienceNotPermitted) alır;
  - (`Diten.MDM`, `TRUSTED_MDM_REFERENCE_CONSUMER`) beyanının başlatma hatası artık `ServiceName` alanını adlandırır
    (`ServiceClientRegistryValidator.cs:43-44`).

  İkisi de paketin Validation Rules ve Failure Path tablolarıyla uyumludur; bugün böyle bir kimlik ya da beyan yoktur.
- **İşçinin kayda geçen kendi sapmaları** (isci-raporu-01.md "Deviations"): ilk taban zincirinde iki komut yük 12'nin üstünde
  başladı (sonuç yeşil, sonra yük kapısı eklendi); ilk sabotaj koşusu mtime yüzünden geçersizdi ve baştan koşuldu. Kabul işçinin
  tablosuna değil, CT'nin `kanit-01`'deki bağımsız yeniden uygulamasına dayanır.
- **Prompt'tan sapma:** ölçülmedi. Kalıcı fark yalnız izinli yollardadır; sabotaj için geçici düzenlenen korunan dosyalar
  (doğrulayıcı, işleyici, veren, kayıt doğrulayıcı, işletim servisi, izin deposu) farkta yoktur.

## Bilinen, kapsam dışı kalanlar (kabulü etkilemez)

- **PR tabanı (prompt incelemesi `2026-12-03-f66efa7a.md` bulgu 2, `4bcbd427` bulgu 1):** işçi dalının tabanı `6fa866346`'dır ve
  main'e göre iki CT dosyası taşır (keşif raporu `DISCOVERY.txt`, kuyruk `CT-QUEUE.tsv`). FU04 karar 02 K-4 "her dal main'den
  açılır" der. PR açılmadan önce CT çözer: ya CT dalı önce main'e girer ya da DL-1 commit'i main'e taşınır. Push, PR ve birleştirme
  sahibin sözüyle olur.
- **Kararsız testler:** `ServiceIdentityTokens` pipe / FIFO testleri (yukarıda). Bu işle ilgisizdir.
- **DL-2 (AC-13, AC-14):** pilot etkinleştirme, sahibin adımları; DL-1 dağıtıldıktan sonra. `svc-goal` yalnız D-4 kapanınca beyan
  edilir.
- **AC-15:** FU08 AC-17 kaydında ölçülür.
- **Kanıt dosyalarında yerel yol:** `005-D5-auth-api-release-build.stdout.txt` derleme uyarılarının mutlak yerel yollarını taşır
  (gizli bilgi değildir; yayımdan önce olağan inceleme).
- **Paketin katı onay okuması** (main) ve **modülün bütün olarak kapanışı** (Module Done) bu kaydın konusu değildir.
