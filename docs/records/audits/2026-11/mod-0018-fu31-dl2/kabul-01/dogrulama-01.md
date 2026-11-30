# AUTH-FU31-DL2 — bağımsız doğrulama 01

- **İş:** MOD-0018-FU31 DL-2 (q10a Viewer geri alma koşucusu, `Q10aViewerOutboundReadRetraction`), dal
  `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner`, taban `e2c008d09`.
- **Doğrulayıcı:** iki tur, her turda yeni ve geçmişsiz bir alt ajan (genel amaçlı alt ajan, model `opus`, arka planda).
  - İkisi de işi yazmayan, salt okunur ajandır. Dosya değiştirmedi; derleme ya da test koşmadı. Yalnız dosya ve salt okunur
    `git` okuması yaptı.
  - İşi yazan, ayrı bir işçi oturumudur ("Yetki · Viewer sevkiyat izni geri alma (işçi)").
- **İsteyen:** CT · Auth (bu oturum).
- **Kaynak:** CT oturumunun dökümü, 2026-11-30. Saatler dökümdendir (UTC).
  - Tur 1: istem 08:52, rapor 08:59.
  - Tur 2: istem 10:47, rapor 10:49.
- **Alt ajana verilenler:**
  - Tur 1: tasarım kaydı 02, sahip kayıtları 10 ve 11, tasarım kaydı 01, paket (DL-2 bölümleri), işçi brifi v1.2
    (`b3706bf22`). Ayrıca denetlenecek on madde verildi. İşçinin raporu, sabotaj tablosu ya da beklenen sonuç verilmedi.
  - Tur 2: tasarım kaydı 02 ve düzeltme turu 1'in kapatması gereken beş boşluk, adıyla. Bu yüzden tur 2 hedefli bir yeniden
    incelemedir, ipucusuz değildir.

## Tur 1 — `e2c008d09..ca1094e5d` (bir commit, 9 dosya)

Sonuç **UYGUN**: kritik-açık 0, engelleyici-açık 0.

- Bütün bulgular "diğer"dir. Çoğu, tasarım kaydı 02'nin test tablosu dışında kalan test boşluğudur.
- İnceleme yalnız kod okumasına dayanır. Takımların ve yazıcı envanterinin yeşil olduğunu ve işçinin sabotajları gerçekten
  koştuğunu "doğrulanmadı" diye işaretledi.
- CT, kabulden önce beş maddeyi işçiye **düzeltme turu 1** olarak verdi (dökümde 09:00). Sonuç: `9d227302f`, yalnız test
  dosyası.

| # | Bulgu | Yer | CT kararı | Kapanış |
|---|---|---|---|---|
| 1 | D-4/4 hızlı kontrolün koşucu testi yok; kaldırılsa hiçbir test kırmızıya dönmez | runner `:259-265` | düzelt (tur 1, madde 1) | `D4_4_a_record_withdrawn_between_the_delete_and_the_quick_check_gets_the_next_generation_at_delete_time` eklendi. Sabotaj R1-1 (hızlı kontrol `if (false)`) bu testi kırmızıya çevirir: kanit-03 adım 019 |
| 2 | D-4/5 F-3 katalog kuralı ve K-D katalog istisnası testsiz | runner `:276-282`, `:452` | düzelt (madde 3) | `D4_5_a_permission_removed_from_the_catalog_mid_run_gets_a_local_withdrawal_and_no_repair` eklendi. Üç sabotaj kırmızı: R1-3-f3-never → `D4_5_` (adım 021); R1-3-f3-removed → `D6_` (adım 022); R1-3-kd-catalog-removed → `D4_5_` (adım 023) |
| 3 | D-4/3 süzgecin düzenli ifade biçimi (`^…$` çapaları, `i` seçeneği) gerçek Mongo'da ölçülmüyor | runner `:345` | düzelt (madde 2) | `D4_3a_the_filter_matches_the_module_code_case_insensitively` ve `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` eklendi. R1-2a-no-i kırmızı (adım 020). İki çapanın birlikte kaldırılması (R1-2b) yalnız işçide kırmızı ölçüldü. Yarım çapa boşluğunu tur 2 buldu; düzeltme turu 2'de kapandı (aşağıda) |
| 4 | K-D'nin eksik alanlı (Q358 / G7 biçimli) geri çekmeyi sessizce geçmesi testsiz | runner `:535-553` | işçiye gönderilmedi | Açık, bilgi. İnceleyen gerçek bir kusur görmedi: ayrıştırıcı `JsonException` dışında fırlatmaz. Dökümde CT'nin bu madde için ayrı kararı bulunamadı |
| 5 | Barındırılan servisin recorder bağlantısı testsiz | `Q358ShipmentGrantRetractionHostedService.cs:41-51` | düzelt (madde 4) | `Hosted_service_gives_the_q10a_run_the_role_audit_recorder_from_its_scope` eklendi. R1-4 (`recorder: recorder` kaldırıldı) kırmızı (adım 024) |
| 6 | E-5 sabotajı amaçlanandan önce kırmızıya döner; canlanma vakası kendi sabotajıyla ayrışmaz | test `:449` | işçiye gönderilmedi | Açık, bilgi. Sabotaj yine kırmızı: kanit-03 adım 011, 13 / 48 kırmızı, `E5_` dahil. Dökümde ayrı karar bulunamadı |
| 7 | Zayıf iddialar: (a) D5b onarım gövdesi; (b) AC-18 (iv) b kiracısının sürümü; (c) AC-18 yerel revoked gövdesinde `grantId` / `permissionId`; (d) 1024 nesil sınırı ve (e) D-8 kiracısı uyuşmayan satır q10a için testsiz | test `:622-630`, `:334` | (a)–(c) düzelt (madde 5); (d), (e) gönderilmedi | (a) D5b artık `grantId`, `permissionId`, `roleId`, `assignedAt` ve `before` boş nesne iddia eder. CT "`before` kaynağı"nı istemişti; işçi tasarım kaydı 02 D-5'e dayandı: DL-1 gövdesinde `before` olmadığı için onarımda `before` boş kalır (isci-duzeltme-tur1-01.md, "Madde 5" notu). Tur 2 bu iddianın boş geçmediğini doğruladı. (b), (c) eklendi. (d), (e) açık, bilgi |
| 8 | Doğrulanmadı: tam takım (Q358 / G7, DL-1 T-4, `Operations` sabitleme), yazıcı envanteri, işçinin sabotajları | — | CT ölçümü | kanit-03 kapatır: V1 1608 / 0 / 0, V2 3070 / 0 / 0. V2'de `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` (satır 1015), `T4_a_withdrawal_row_is_local_only_never_through_the_role_recorder_and_never_forwarded` (1770) ve `The_forwarded_vocabulary_is_exactly_the_five_role_events_and_the_skip` (1821) geçti. CT 18 sabotajı bağımsız koştu |

İncelemenin öbür ölçümleri (bulgu değil):

- Q358 ve G7 davranışı taban dosyaya göre aynı. Tek farklar:
  - sürüm artışının iç `try/finally`'ye girmesi (izinli);
  - `Result.AdminRolesScanned` → `RolesScanned` ad değişikliği (başka kullanıcı yok);
  - özet satırı metni (D-8);
  - barındırılan servisin recorder'ı Q358 / G7 için de çözmesi; orada kullanılmaz.
- D-2 değerleri, `IsCandidate`'in ASCII kuralı, D-4 sırası ve süzgeci, D-5 tamamlama, sürüm, aday seam'i, D-9 ve kiracı
  sınırı tasarıma uygun bulundu. Yeni otorite yazma yeri, DI ya da appsettings değişikliği yok.

## Tur 2 — `ca1094e5d..9d227302f` (düzeltme turu 1; yalnız test dosyası, +191 satır)

Sonuç **UYGUN**: kritik-açık 0, engelleyici-açık 0.

- Beş boşluğun beşi gerçek üretim yolunda kapandı. Her biri için bir sabotaj testi kırmızıya çeviriyor. Üretim dosyası
  değişmedi.
- Fikstürler:
  - sahipli Mongo yalnız loopback, 27017 ve kimlik bilgisi reddedilir;
  - her testte veritabanı düşürülür;
  - kiracılar yeni GUID'lerdir.
- CT bir test boşluğunu ve iki metin düzeltmesini işçiye **düzeltme turu 2** olarak verdi (dökümde 10:49). Sonuç:
  `034a31e2c`, yalnız test dosyası.

| # | Bulgu | Yer | CT kararı | Kapanış |
|---|---|---|---|---|
| 1 | Yarım çapa: `x-…-y` fikstürü yalnız iki çapanın birlikte kaldırılmasını yakalar; yalnız `^` ya da yalnız `$` kaldırılınca test yeşil kalır | test `:791` | düzelt (tur 2, madde 1) | `D4_3b_…`'ye `x-putaway-picking-packing` ve `putaway-picking-packing-y` satırları eklendi; her satır ayrı kiracıda. R2-1-no-caret ve R2-2-no-dollar kırmızı: kanit-03 adım 025 ve 026 |
| 2 | İkinci koşu iddiası boş geçer: izin silindiği için koşu `:139`'da erken döner, K-D'ye ulaşmaz; `:806` yorumu fazlasını söylüyor | test `:806`, `:840-844` | düzelt (madde 2) | Yorum düzeltildi: K-D katalog istisnasının kanıtı aynı koşudaki iddiadır (R1-3-kd-catalog-removed, adım 023). İkinci koşuya `Assert.Empty(second.Planned)` eklendi |
| 3 | `TenantContext.SetTenant` etkisiz; `RemoveByPermissionIdAsync` bütün kiracılarda siler (üretimde de) | test `:816-817` | düzelt (madde 3) | Satır kaldırıldı, yerine not yazıldı |
| 4 | Recorder kapsamdan da kökten de aynı tekil örnek olarak çözülüyor; "kapsamından" ayırt edilmiyor, yalnız "geçirildi" ölçülüyor | test `:858` | işçiye gönderilmedi | Açık, bilgi. İnceleyen "boşluk için yeterli" dedi. Dökümde ayrı karar bulunamadı |

## Düzeltme turu 2'nin incelemesi

`9d227302f..034a31e2c` için ayrı bir bağımsız inceleme turu dökümde bulunamadı. Değişiklik yalnız test dosyasındadır (25 ekleme,
12 silme). Bu turun kanıtı CT'nin kayıtlı koşusudur:

- R2-1 ve R2-2 sabotajları kırmızı → geri → yeşil, ağaç temiz (kanit-03 adım 025, 026);
- V1 ve V2 yeşil.

## CT'nin kendi ölçümleri

İşçi HEAD'i `034a31e2c`. Kayıtlı koşu `kanit-03`: `run_record.py`, kod ağacı `71c18a607`, ham çıkış 0, `zorunlu geçti 26 / 26`.

- Kapsam: 9 dosya, hepsi izinli; `git diff --check` temiz. Listede olmayan dosya sabotajı yakalandı.
- AC-16: dal onayı okuması çıkış 0; tek karakteri boşlukla değişmiş paket çıkış 1.
- V3 Release derlemesi 0 hata; V1 1608 / 0 / 0; V2 3070 / 0 / 0.
- Dev DryRun eşdeğeri: salt okunur sorgu, hedef izin 0, Viewer rolü 1.
- CT'nin seçtiği 18 sabotaj. Her birinde yama temiz uygulandı, adı verilen test kırmızıya döndü, geri alınınca 48 / 48
  yeşil oldu ve ağaç temiz kaldı.
  - İşçinin yamalarından 10'u: AC-18, AC-20, E-5, D-4d-i, D-5b-2, D-5c, D-6, D-9a, N1, Sürüm.
  - Düzeltme turlarının 8 yaması: R1-1, R1-2a, R1-3 (üç yama), R1-4, R2-1, R2-2.
- CT, D-5b-1'i örneğe almadı, çünkü yamanın metni bozuk kaydedilmişti; yerine D-5b-2'yi koydu (dökümde 08:54). Nedenin
  ölçümü KABUL.md'dedir.

Sonuçlar kayıtlı koşunun `sonuc.txt` dosyasındadır. Önceki iki koşu (`kanit-01`, `kanit-02`) KABUL.md'de anlatılır.
