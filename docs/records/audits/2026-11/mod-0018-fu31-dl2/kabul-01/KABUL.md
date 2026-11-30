---
format: rep-001-v2
module: MOD-0018-FU31
work_package: AUTH-FU31-DL2
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md@42c652e9d0477ccbee96b785cf5189883bf2600b:1017
decision: accepted
completion: WP Done
conditions: -
commit: 71c18a6073254b55d749e713de4ddfdc184859ff
evidence: docs/records/audits/2026-11/mod-0018-fu31-dl2/kabul-01/kanit-03/run-record-v1.json@3aed260796a32ec4d06c26d6582ad4acac490665
acceptance_list: docs/records/audits/2026-11/mod-0018-fu31-dl2/kabul-01/LISTE.md@7c884e826001eecf77c60fcbbb797a51cb64522c
date: 2026-11-30
supersedes: -
verifier: bağımsız inceleme alt ajanları (Claude Opus, salt okunur, işi yazmayan; iki tur, kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-03
implementer: işçi oturumu "Yetki · Viewer sevkiyat izni geri alma (işçi)" (Claude Opus 5.5; prompt PSS-AUTH-FU31-DL2-P v1.2 ve CT düzeltme turları 1–2)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md@42c652e9d0477ccbee96b785cf5189883bf2600b
---

# Kabul kaydı 01 — AUTH-FU31-DL2

> **CT kararı (2026-11-30):** `accepted`, `WP Done`. Taslağı yazmayan bir alt ajan hazırladı; CT · Auth kanıtı ve iki
> sapma kararını (dev DryRun eşdeğeri, gönderilmeyen inceleme notları) aşağıda kendi sözüyle yazdı.

MOD-0018-FU31 DL-2 kabul edildi. Kapsam:

- `BaselineGrantRetraction` Viewer ve tek anahtar için genelleşir. `Definition` dört varsayılanlı alan alır: hedef rol,
  ilke, aday kaynak kümesi ve denetim şeması. `Grant` iki alan alır: `SourceModuleCode` ve `AssignedAt`. Tek aday koşulu
  `IsCandidate`'tir.
- Q10a tanımı (`Q10aViewerOutboundReadRetraction`):
  - rol `Viewer`, tek anahtar `warehouse.outbound-shipments.read`;
  - ilke `AlwaysRevoke`;
  - adaylar `System`, alanı olmayan eski belge ve `Module` + `putaway-picking-packing`;
  - denetim şeması `RowLifetime`.
- Koşucunun kipleri `Off` / `DryRun` / `Apply`. Önce `role_permission_revoked` kaydı yazılır, sonra tanıma bağlı süzgeçle
  yumuşak silinir. Ardından K-C ve K-D tamamlaması gelir; sürüm artışı iç `finally`'dedir.
- D-9: DL-1'in sert silmesi satırın ömrüne bağlandı.
- Q358 ve G7 değişmez.

DL-2 dilimi paket :1017'de tanımlıdır: AC-18…AC-20, "Q358 ve G7 değişmez" ve dev DryRun sayımı. Ayrıca DL-1 kabulünden
AC-26 (iv) buraya kaldı. Süreç kapıları AC-16 ve AC-17 bu dilim için yeniden ölçüldü.

- **Kod:** İşçi dalı `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner`, taban `e2c008d09`. Üç kod commit'i var:
  - `ca1094e5d` — iş (9 dosya);
  - `9d227302f` — CT düzeltme turu 1, yalnız test dosyası;
  - `034a31e2c` — CT düzeltme turu 2, yalnız test dosyası.

  Düzeltme turları üretim koduna dokunmadı: üretim dosyaları `ca1094e5d`'den beri aynıdır.

  Doğrulanan ağaç `71c18a607`'dir. Bu ağaç koda yalnız kabul girdilerini ekler: `db8682af0`, `b608fde3f` ve `71c18a607`,
  üçü de yalnız `kabul-01/` altında. Kanıt koşusu `3aed26079`'da commit'lendi.
- **Kapsam (AC-17):** `git diff --name-only e2c008d09..034a31e2c` 9 dosya verir. Hepsi prompt v1.2'nin izinli 11 yolundadır.
  İzinli olup değişmeyen iki yol, Q358 ve G7 test dosyalarıdır. `git diff --check` kod için temizdir.
- **Kanıt:** Kayıtlı koşu `kanit-03`, kabulün dayandığı koşudur:
  - `run_record.py`, kod ağacı `71c18a607`, betik v02;
  - ham çıkış 0, `zorunlu geçti 26 / 26`;
  - 2026-11-30 13:30–14:05 UTC.

  İçeriği:
  - kapsam ve AC-17 sabotajı;
  - AC-16: dal onayı okuması çıkış 0; tek karakteri boşlukla değişmiş paket kopyasında çıkış 1;
  - V3: Auth API Release derlemesi, 0 hata;
  - V1: Auth `Authorization|Roles|Operational` filtresi, 1608 geçti / 0 kaldı / 0 atlandı (sahipli Mongo);
  - V2: Auth Application tam takım, 3070 / 0 / 0 (sahipli Mongo). İçinde 28 q10a testi, 20 Q358 / G7 testi ve kapalı yazıcı
    envanteri var;
  - dev DryRun eşdeğeri (aşağıda, Sapmalar);
  - CT'nin seçtiği 18 sabotaj. Her birinde yama temiz uygulandı, adı verilen test kırmızıya döndü, geri alınınca q10a + Q358
    + G7 süzgeci 48 / 48 yeşil oldu ve ağaç temiz kaldı.
    - İşçinin yamalarından 10'u: AC-18, AC-20, E-5, D-4d-i, D-5b-2, D-5c, D-6, D-9a, N1, Sürüm.
    - Düzeltme turlarının bütün yamaları, çapa kaldırma kontrolleri hariç (8): R1-1, R1-2a, R1-3 (üç yama), R1-4, R2-1, R2-2.

  Örneklenmeyen sabotajların kanıtı işçinin tablosudur:
  - `isci-sabotaj-tablosu-01.md` (21 satır);
  - düzeltme turlarının tabloları: `isci-duzeltme-tur1-01.md`, `isci-duzeltme-tur2-01.md`.

  Bunlar kayıtlı koşunun parçası değildir; işçinin raporudur. İşçi yamalarından örneklenmeyen 11'i: AC-19, AC-26iv-a,
  AC-26iv-b, D-4a, D-4b, D-4d-ii, D-5a, D-5b-1, D-9b, T-4, Envanter. Düzeltme turlarının iki kontrol yaması (R1-2b ve
  R2-both-anchors, iki çapa birlikte) da yalnız işçi tablosundadır; betik onları bilerek R2-1 ve R2-2'ye böler.
- **Önceki iki koşu (kabule dayanak değil).** İkisi de commit'li durur ve gizlenmez:
  - **`kanit-01`** (`db8682af0`, betik v01): 25 / 26, çıkış 1.
    - Yalnız kapsam adımı kırmızı: `diff_check_rc 2`.
    - Neden betik v01'in kusurudur. `git diff --check`, kanıt dizinini dışlamadan koştu ve commit'li sabotaj yamalarının
      tek boşluklu bağlam satırlarını sondaki boşluk diye işaretledi: `sabotaj-yamalari-01.md`'de 13, `isci-duzeltme-tur1-01.md`'de
      2 satır. Kod farkı temizdir.
    - Bu koşuda öbür 25 adım geçti: V1 1608 / 0, V2 3070 / 0 ve 18 sabotaj.
    - v02 yalnız bu satırı değiştirir: kanıt dizini dışlanır.
  - **`kanit-02`** (`b608fde3f`, betik v02): 24 / 26, çıkış 1.
    - Kapsam yeşil.
    - V1 5 kırmızı (1603 / 1608), V2 22 kırmızı (3048 / 3070). Hepsi `ServiceIdentityTokens` ad alanındaki pipe / FIFO
      testleridir: 5 `ServiceClientOperationalProvisioning*` ve 17 `ServiceClientSecretOutputSinkUnixTests`.
    - Kararsız test olarak bilinir: DL-1 kabul-01 `isci-ct-tur1-01.md:80`'de `ServiceClientOperationalProvisioning*` için
      `SECRET_OUTPUT_UNSUPPORTED_PLATFORM` ile kayıtlı. O kayıt 17 `ServiceClientSecretOutputSinkUnixTests` testini ayrıca
      adlandırmaz; aynı aileden oldukları ad alanı ve konudan çıkarımdır. Hata kodu `kanit-02` dosyalarında yoktur, çünkü
      betik yalnız test adlarını yazar.
    - Bu dal o dosyalara dokunmaz (kapsam: 9 dosya, hiçbiri `ServiceIdentityTokens` değil).
    - Bütün sabotaj adımları geçti.
  - **`kanit-03`**, aynı kodda (yalnız kanıt dizini farklı) 26 / 26 ve çıkış 0 verdi. Kabul bu koşuya dayanır.
- **İki yama neden uygulanmıyor (ölçüldü).** 21 işçi yamasından AC-26iv-a ve D-5b-1, HEAD'de `git apply --check` ile rc 128
  verir (`corrupt patch`).
  - Neden kod değişikliği değildir. Yamanın ön görüntüsü HEAD'deki dosyayla aynıdır: `EntitlementSyncConsumer.cs` blob
    `15425543e`; `Q358ShipmentGrantRetractionRunner.cs` blob `791e27949`, aynı blob `ca1094e5d`, `9d227302f` ve HEAD'de.
    Düzeltme turları yalnız test dosyasını değiştirdi.
  - Neden yamanın metnidir. İki hunk'ın son bağlam satırı kaynakta boş bir satırdır; diff'te tek boşluk olur. Bu satır
    `sabotaj-yamalari-01.md`'ye yazılırken düşmüş:
    - AC-26iv-a: başlık `@@ -158,7 +158,7 @@`, metinde 6 eski satır;
    - D-5b-1: başlık `@@ -436,6 +436,7 @@`, metinde 5 eski satır.
  - Eksik `" "` satırı geçici bir kopyaya eklenince ikisi de `git apply --check` rc 0 verir. Ölçüm salt okunurdu; ağaca
    hiçbir şey uygulanmadı.
  - İşçi iki sabotajı kendi ortamında koşmuş ve kırmızı görmüş (tablo). Kanıt dosyası commit'ten sonra değiştirilmez; durum
    burada kayda geçer.
- **Doğrulama:** `dogrulama-01.md`.
  - Tur 1 (`e2c008d09..ca1094e5d`) UYGUN: kritik 0, engelleyici 0; 8 "diğer" bulgu. 1, 2, 3, 5 ve 7'nin (a)–(c) alt
    maddeleri düzeltme turu 1'de kapandı; 8 ("doğrulanmadı") `kanit-03` ile kapandı; 4, 6 ve 7 (d)–(e) açık, bilgi.
  - Tur 2 (`ca1094e5d..9d227302f`) UYGUN: kritik 0, engelleyici 0; 4 "diğer" bulgu. Üçü düzeltme turu 2'de kapandı.
  - Düzeltme turu 2'nin (`034a31e2c`) ayrı bir bağımsız incelemesi dökümde bulunamadı. Kanıtı `kanit-03`'teki R2-1, R2-2
    sabotajları ve V1 / V2'dir.
- **Gerekli kanıt seviyesi:** E4 (paket :1017). Sağlayan kanıtlar:
  - gerçek, sahipli Mongo (`diten_auth_fu31_dl2_itest`, loopback, 27017 değil);
  - kiracı sınırı: AC-20 üç kiracı, N1;
  - önce denetim satırı ve tek iletim: AC-18, D-4a, D-6;
  - hata yolları: Sürüm, D-4a, D-5a, D-5b.
- **Liste:** `LISTE.md`. Bu WP'nin ölçütleri: AC-16, AC-17, AC-18, AC-19, AC-20, AC-26. Altısı da `geçti`.
  - Öbür AC'ler DL-1'indir ve DL-1 kabul-01 `LISTE-02.md`'de durur; burada tekrarlanmadı.
  - DL-1 kabul-01'in N1 notu bu dilimde kapandı: `N1_a_tenant_with_only_non_candidate_rows_stays_exactly_as_it_was`,
    `IsDeleted`, `DeletedAt`, `UpdatedAt`, `UpdatedBy`, `GrantSource`, `SourceModuleCode` ve `AssignedAt` alanlarını
    karşılaştırır; CT sabotajı N1 kırmızı (adım 017).

## Sapmalar

Tasarım kaydı 02 ("Açık kalan", satır 381-389) kabul kaydının şunları anmasını ister. Paket değişmedi (sha256 `07db3711…`).

- **D-1, paketten fazlası:** `Definition`'a paketin istediği üç alana ek dördüncü alan, denetim şeması
  (`PerDecision` / `RowLifetime`); `Grant`'a `AssignedAt`. Q358 ve G7 varsayılanla `PerDecision` kalır.
- **D-4/1, "granted" yazılmaz.** Koşucu sildiği satır için `role_permission_granted` yazmaz. Sahip kaydı 11 ile bağlayıcıdır;
  tasarım kaydı 01 K-B 1. adımının yerine geçer. Test: `D4b_` (CT örneğinde değil, işçi tablosunda kırmızı).
- **D-6, paketin Audited Events'inden ayrılık.** Paket (satır 993-997) koşucu satırını doğrudan `AuthAuditLog`'a yazdırır ve
  iletmez. q10a'nın "revoked" kayıtları ve K-D onarımları ise `IRoleAuditRecorder.RecordOnceAsync` ile yazılır ve Platform'a
  iletilir: yerel kayıt kesin, iletim en iyi çaba, yalnız yazan iletir. Geri çekmeler yalnız yereldir. Sahip kaydı 11 ile
  bağlayıcıdır. Kanıt: `D6_`; CT sabotajı D-6 kırmızı (adım 015).
- **D-9, DL-1 dosyalarına dokunur.** `TryRemoveByIdAsync` ömrü alır; süzgeç `IsDeleted = false` ve `AssignedAt` ekler. Üç
  dosya değişti: `IRolePermissionRepository.cs`, `RolePermissionRepository.cs`, `EntitlementPermissionSyncService.cs`
  (yalnız çağrı yeri). Sahte depo (`EntitlementPermissionSyncServiceTests.cs`) yalnız imzaya uyar. Sahip kaydı 10 ile
  bağlayıcıdır. Kanıt: `D9a_`, `D9b_`, `D9c_`; CT sabotajı D-9a kırmızı (adım 016).
- **D-3, kabul edilen atıf sınırı.** Koşucu ve DL-1, aynı satırı farklı yoldan silerse ortak kimlik ailesinde kaydı ilk yazan
  sahiplenir. Gövdedeki `source`, satırı hangi yolun sildiğini değil, kaydı hangi yolun önce yazdığını söyler. Yerel ve merkezi
  kayıt yine birer tanedir (D-5c, D-6 testleri).
- **D-4, kabul edilen sınır (ön inceleme tur 4, bulgu 5).** "revoked" güncellemeden önce iletilir. Süzgeç planlanmış bir
  satırı reddederse K-C onu yalnız yerelde geri çeker; Platform'da yanlış bir "revoked" kalır. Bugün hiçbir üretim yolu buna
  düşmez; `IsCandidate`'in ASCII kuralı ayrışmayı önler. `D4d_` testinde bozuk seam'in planladığı iki satır için bu sınır
  gerçek Mongo'da görünür (işçi raporu, "Kabul edilen sınır").
- **D-4/5, tasarım kaydı 01 F-3 kuralı.** Paket "değişmeyen satır için kendi `…_not_applied` satırı" der (Runtime Constraints,
  `:161-167`). q10a'da silme olmazsa geri çekme yalnız `ownRow` ve izin katalogdan kalkmışsa yazılır. Tasarım kaydı 02'nin
  öncelik cümlesi (satır 21) F-1 / F-3 konularında 01 ve 02'yi geçerli sayar. Q358 ve G7 bugünkü `…_not_applied` satırıyla
  aynen koşar.
- **AC-17, sahte depo test dosyası.** `EntitlementPermissionSyncServiceTests.cs` sahip kaydı 10'un "sahte depolar" cümlesiyle
  kapsamdadır ve izinli listededir.
- **T-3 kaldırıldı.** Tasarım kaydı 02 "canlı ama değişmemiş" dalı ölçtü ve üretim yolu bulmadı; dal ve T-3 yazılmadı.
- **Dev DryRun sayımı, gerçek başlatma yerine salt okunur eşdeğer.** Bu, CT'nin sapmasıdır.
  - Paket (Runtime Constraints, "Ortam başına salt okunur sayım") ve tasarım kaydı 02 (satır 376-379) şunu ister: AuthService
    dev ortamında `Q10aViewerRetraction__Mode=DryRun` ile bir kez başlatılır ve özet satırı kayda yazılır.
  - CT servisi başlatmadı. Yerine koşucunun ilk okumalarını `mongosh` ile, hiçbir şey yazmadan okudu: dev veritabanı
    `diten_auth_v3`, hedef izin 0, sistem Viewer rolü 1, `warehouse.*` izni 0, canlı hedef satırı yok.
  - Hedef izin katalogda yoksa koşucu boş planla erken döner (`Q358ShipmentGrantRetractionRunner.cs@034a31e2c:139-140`,
    `permissions.Count == 0`). Bu yüzden DryRun
    başlatmasının özet satırı da sıfır plan verirdi. Bu bir çıkarımdır; servis başlatılarak ölçülmedi.
  - Gerekçe: betik yorumu (`auth-fu31-dl2-kanit-02.py`) ve dökümdeki oturum özeti. Özete göre servisi başlatmak paylaşılan dev
    veritabanına yazardı. O kararın anındaki ayrı bir açıklama dökümde bulunamadı.
  - **CT kararı:** eşdeğer yeterli sayıldı, karar `accepted` kalır. Paylaşılan dev veritabanına CT yazmaz (dev verisi
    sahibin elindedir); salt okunur sorgu koşucunun kendi ilk okumalarıdır ve hedef izin yokken koşucunun boş plan döndüğü
    kodda ve testte ölçülüdür. Gerçek DryRun başlatması, Staging / Production operasyon kapısıyla birlikte (K-17) yapılır.
- **Prompt'tan sapma:** ölçülmedi. İşçi raporu ile iki inceleme turu, izinli yollar dışında kalıcı değişiklik bulmadı.
  - Kayda geçen uygulama ayrıntıları: `Result.AdminRolesScanned` → `RolesScanned`, `Plan` parametresi `adminGrants` →
    `grants`, `Result`'a `Withdrawn` ve `Repaired`.
  - Barındırılan servis recorder'ı Q358 / G7 için de çözer; orada kullanılmaz.
  - Sabotaj için geçici düzenlenen `EntitlementSyncConsumer.cs` ve `RoleAuditEvents.cs` kalıcı farkta yoktur.

## Bilinen, kapsam dışı kalanlar (kabulü etkilemez)

- **İnceleme notları, işçiye gönderilmedi** (dogrulama-01):
  - tur 1 bulgu 4: K-D'nin eksik alanlı kaydı sessizce geçmesi testsiz;
  - tur 1 bulgu 6: E-5 sabotajı erken kırmızıya döner;
  - tur 1 bulgu 7 (d), (e): 1024 nesil sınırı ve D-8 kiracısı uyuşmayan satır q10a için testsiz;
  - tur 2 bulgu 4: recorder'ın kapsamdan geldiği ayırt edilmiyor.

  **CT kararı (2026-11-30):** dördü de kabulü etkilemez. Hiçbiri yanlış yazma ya da yetki sızıntısı değildir; üçü test
  boşluğu, biri sabotajın kırmızıya erken dönmesidir. Bir sonraki Auth koşucu işinde (FU32 K-12 koşucusu aynı deseni
  kullanır) test maddesi olarak ele alınır; o paketin revizyonuna izleme maddesi yazılır.
- **Kararsız testler:** `ServiceIdentityTokens` pipe / FIFO testleri (`kanit-02`). Bu işle ilgisizdir; bu dalın dosyaları
  değildir.
- **Staging ve Production:** DryRun sayımı ve `Apply` kararı operasyon kapısıdır.
  - `Apply` hiçbir ortamda açılmadı.
  - Her ortam için ayrı sahip sözü gerekir (K-17); Production'da Production kapısı ayrıca gerekir.
  - `Apply` yalnız bütün AuthService örnekleri DL-2 sürümünü çalıştırırken açılır. Ayar, son `Clean` koşudan sonra kaldırılır
    (tasarım kaydı 02, D-8).
- **MOD-0178'in yarısı:** AC-76 (c)'nin HTTP yarısı ve (e), MOD-0178'in kabulündedir. İletilen "revoked" kaydının uçtan uca
  Platform kabulü canlı ortamda MOD-0178 CT'sinindir (D-6).
- **Modül PR'ı ve birleştirmesi:** S-115 dal onayı gereği onay satırı ve inceleme satırları bu PR ile main'e girer; ikinci kişi
  birleştirir. Sahibin sözü gerekir.
- **Paketin katı onay okuması** (main) PR birleşince ölçülür.
- **Modülün bütün olarak kapanışı** (Module Done) bu kaydın konusu değildir.
