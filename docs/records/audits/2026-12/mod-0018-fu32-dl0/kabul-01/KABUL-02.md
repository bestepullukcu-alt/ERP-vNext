---
format: rep-001-v2
module: MOD-0018-FU32
work_package: AUTH-FU32-DL0
queue: auth
evidence_level: E3
required_evidence_level: E3
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895:1173
decision: conditional
completion: yok
conditions: DL-0'ın main'e giriş commit'i ve CT Destek'e canlı kapı bildirimi (AC-31) · CT Auth · 2026-12-14
commit: f1693267bd9841f50cd4bb70fae232e36960e759
evidence: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/kanit-01/run-record-v1.json@f393ce698e154e4c856a9c906ec0e220fef75c29
acceptance_list: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/LISTE.md@302c6202fc227e8ae8fb2a29f7768257b1ca12ff
date: 2026-12-07
supersedes: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/KABUL.md
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-01 (iki işçi sabotajının CT tarafından bağımsız yeniden uygulanması ve bir CT sabotajı dahil)
implementer: işçi oturumu local_cb1cef81 (Claude Opus 5.5; prompt PSS-AUTH-FU32-DL0-P v1.1, sha256 eb152e30…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895
---

# Kabul kaydı 01, sürüm 02 — AUTH-FU32-DL0

> **Bu kayıt `kabul-01/KABUL.md`'yi (d28beddf1) geçersiz kılar.** Tek fark künyedeki koşul satırıdır: eski satırda sahip adı "CT · Auth" ayraç "·"yi içerdiği için koşul 'ne · sahip · tarih' biçiminde üç parçaya bölünmüyordu ve `acceptance_record.py check` engel verdi. Sahip ve ölçüm aynıdır; eski kayıt değiştirilmedi (docs-organization K4).

> **CT kararı (2026-12-07):** `conditional`, tamamlanma `yok`. Kod, testler, sabotajlar, kapsam ve paket onayı geçti. Tek açık:
> AC-31 teslim kaydının DL-0'ın main'e giriş commit'ini yazmasını ve CT · Destek'e canlı kapı bildirimini ister; ikisi ancak PR
> birleşince yapılabilir. Push, PR ve birleştirme sahibin sözüyle olur. Birleşince bu kaydı geçersiz kılan (supersedes) sonraki
> kabul kaydı yazılır ve karar `accepted` / `WP Done` olur.

MOD-0018-FU32 DL-0 (K-7 (a)): var olan `crm.account-ship-to.read` anahtarı (ship-to adı ve adresi, kişisel veri) iki Viewer dışlama
listesine eklendi:

- `EntitlementOnlyViewerPermissions` 43 → 44: yeni varsayılan Viewer anahtarı şablondan almaz;
- `ViewerAutoGrantExcludedPermissions` 1 → 2 (`warehouse.outbound-shipments.read`, `crm.account-ship-to.read`): hiçbir hak eşitlemesi
  anahtarı Viewer'a vermez;
- Admin değişmedi (`crm` `AdminModules`'te yok; eşitlemede Admin `Module` + `crm` satırını bugünkü gibi alır); Viewer öteki `crm.*.read`
  anahtarlarını bugünkü gibi alır; var olan Viewer satırı silinmez (K-15).

Paket 43130db8… (rev 4.2), onaylı HIGH, approvals.tsv:156 main'de (fa6b5d517, PR #493). DL-0'ın ölçütleri paket :1173'te: AC-30,
AC-31, AC-12, AC-13; gerekli kanıt E3.

- **Kod:** İşçi dalı `feature/pss/mod-0018-fu32-role-grants-dl0`, taban `fa6b5d517` (= main, prompt v1.1 Expected HEAD). Tek kod
  commit'i `7c90efe45` (3 dosya). Doğrulanan ağaç `f1693267b`: `7c90efe45` + yalnız kabul girdileri (`kabul-01/` altında kanıt betiği
  v01, izinli yollar, işçi raporu). Kabul commit'leri CT'nin yerel dalındadır: `chore/ct/auth-fu32-dl0-kabul`. İşçinin dalına
  dokunulmadı. Hiçbir şey push edilmedi.
- **Kanıt:** kayıtlı koşu `kanit-01`, kabulün dayandığı tek koşu: `run_record.py`, kod ağacı `f1693267b`, betik v01, ham çıkış 0,
  `zorunlu geçti 12 / 12`, 2026-12-07 08:02–08:17 UTC. İçeriği:
  - kapsam (AC-13, AC-31): 3 dosya, izinli dışı 0, `git diff --check` temiz; şablonun `-U0` farkında yalnız iki liste kuyruğu, yorumları
    ve :176 özet yorumu; eklenen satırlarda silme / `IsDeleted` yok. İki süreç sabotajı: listede olmayan dosya (AC-13) ve
    `EntitlementPermissionSyncService.cs`'e bir satır (AC-31) ekleyen sarkık commit'ler izinli dışı diye raporlandı;
  - paket onayı (AC-12): `pack_approval.py check --ref HEAD` çıkış 0, «onaylı — HIGH · onaylayan GMG-ERP · 2026-12-03», paket sha256
    `43130db8b940bff25d7d57ca34378e89d193505acc7d0e08669025ebbb162e2a`; bir karakteri boşlukla değişmiş sarkık kopyada çıkış 1;
  - D4 Auth API Release derlemesi 0 hata (5 uyarı); D1 DL-0 süzgeci 226 / 0 / 0; D2 FU31 / ürün profili gerilemesi 339 / 0 / 0;
    D3 tam Auth Application 3378 / 0 / 0. D2 ve D3 sahipli Mongo (`DITEN_REQUIRE_OWNED_MONGO=1`), 0 atlanan;
  - sabotajlar, CT'nin kendi metin değişiklikleriyle, DOĞRULA 1'in süzgeciyle: S1 (anahtar `EntitlementOnlyViewerPermissions`'tan
    çıkar) 4 kırmızı, AC30_i dahil; S2 (anahtar `ViewerAutoGrantExcludedPermissions`'tan çıkar) 5 kırmızı, AC30_ii'nin iki yolu dahil;
    S3 (CT ek sabotajı: `crm` `AdminModules`'e eklenir, AC-30 (i)'nin Admin yarısı) 1 kırmızı, AC30_i. Her birinde çapa tam bir kez,
    derleme hatası yok; özgün baytlar geri yazıldı (sha eşit, mtime ileri), 226 / 226 yeşil, ağaç temiz.
- **Doğrulama:** `dogrulama-01.md`, tek tur (`fa6b5d517..7c90efe45`) UYGUN: kritik 0, engelleyici 0. Viewer'a anahtarı veren başka
  otomatik yol kodda bulunmadı (tüm katalog izni, seed, backfill, self-servis uzlaştırıcı, mdm uzlaştırma, elle atama tek tek okundu).
  Bir "diğer" bulgu, aşağıda.
- **K-15 sayımı:** `k15-sayim-01.md` (sorgu `k15-sayim-01.js`, salt okunur). Yerel geliştirme veritabanında Viewer'da anahtarın
  silinmemiş satırı 0; anahtar katalogda da yok (#476 yerele yansımamış). Ortak dev / test ve canlı **ölçülmedi**: CT · Auth'un bu
  oturumdan erişimi yok. Canlı için paket K-15 sorusu boştur (kayıt 11 karar 13, kayıt 15 karar 17).
- **Liste:** `LISTE.md`. AC-12, AC-13, AC-30 `geçti`; AC-31 `inceleme bekler` (main'e giriş commit'i ve Destek bildirimi).

## Koşul (AC-31)

1. Sahip push / PR / birleştirmeye söz verince DL-0 kendi PR'ıyla, FU32'nin öteki dilimlerinden önce main'e girer. PR yalnız
   `7c90efe45`'in üç dosyasını taşır (CT kayıtları ayrı).
2. CT · Auth main'e giriş commit'ini sonraki kabul kaydına yazar ve CT · Destek'e (#476 yayınını yapan MVP-1 sahibine iletilmek üzere)
   bildirir: DL-0'ı içeren Auth sürümü bir ortamda çalışmadan `crm.account-ship-to.read` taşıyan Platform sürümü (main'den yapılan
   bütün Platform yayınları) o ortama çıkmaz; ikisi aynı anda ya da Auth önce.
3. Son tarih 2026-12-14, sahibin sözüne bağlıdır; söz gelmezse tarih yeniden yazılır, kabul kendiliğinden düşmez.

## Sapmalar

- **İşçinin kayda geçen sapması** (isci-raporu-01.md): DOĞRULA 2'nin taban koşusu yük 22.98'de başladı (sonuç 337 / 337); sonraki
  bütün dotnet komutları yük ≤ 12'yi bekledi. Kabul işçinin sayılarına değil, CT'nin `kanit-01`'deki koşusuna dayanır.
- **Prompt'tan sapma:** ölçülmedi. Kalıcı fark yalnız üç izinli yolda.

## Bilinen, kapsam dışı kalanlar (kabulü etkilemez)

- **Test adı** (dogrulama-01 bulgu, diğer): FU31 testi
  `FU31_AC1_ViewerAutoGrantExcludedPermissions_is_exactly_the_outbound_read_and_SelectFor_does_not_read_it` artık iki anahtarı
  doğruluyor ama adı tek anahtar diyor. Paket FU31 testlerinde yalnız beklenen değer değişikliğine izin verir; yeniden adlandırma
  sonraki bir FU32 diliminde ya da sahibin sözüyle yapılabilir.
- **Eski yorum:** `EntitlementOnlyViewerPermissions` özet yorumu (FU31'den) "modül hakkı gerekir" der; iki kişisel veri anahtarı
  hakla da Viewer'a gitmez. DL-0 o yoruma dokunmaya yetkili değildi.
- **Var olan Viewer satırları** (K-15): #476'nın yayıldığı bir ortamda oluşmuşsa DL-0 onları silmez; bulunursa sahibe ayrı soru gider
  (emsal FU31 q10a).
- **Kanıt dosyalarında yerel yol:** `006-D4-auth-api-release-build.stdout.txt` bir derleme uyarısında mutlak yerel yol taşır;
  `009-D3-auth-app-full.tests.txt` dört test adında testin kendi parametresi `/opt/homebrew/bin/mongod`'u taşır. Gizli bilgi değildir;
  kayıtlı koşu dosyaları değiştirilmez.
- **Paketin katı onay okuması** (main) ve **modülün bütün olarak kapanışı** bu kaydın konusu değildir.
