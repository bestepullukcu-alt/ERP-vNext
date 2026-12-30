# MOD-0010-FU01 — kararlar ve kanıt

> Sözleşme: `../MOD-0010-FU01-live-release-automation.md`. Bu dosya onaya bağlı değildir; işçi okumaz. Canlı ortama ait hiçbir değer yazılmaz.

## 1. Kimlik
Karar: **MOD-0010-FU01**, üst modül MOD-0010 "Release Governance & Promotion (DEV/UAT/PROD)".

| Aday | Sonuç | Neden |
|---|---|---|
| MOD-0010-FU01 | **seçildi** | Blueprint 8.8'de yayın paketi, kapı sonucu ve yayın kanıtının sahibi MOD-0010'dur |
| MOD-0010 (ana paket) | seçilmedi | ekranı, onay kaydını ve terfi modelini de kapsar; bu iş yalnız canlı yayın aracıdır |
| MOD-0044-FUxx | seçilmedi | Backup & Restore yedek politikasının sahibidir; burada yedek yalnız yayın kapısıdır |
| MOD-0045-FUxx | seçilmedi | Disaster Recovery hedef ve tatbikat planının sahibidir |
| MOD-0267 | seçilmedi | dış sağlayıcı kaydıdır |

- Ön kontrol çıkış 0 (2026-12-29). FU numarası: yerelde bilinen bütün dallarda `MOD-0010*` paketi, kayıt defterinde satırı yoktu.
- Mükerrer taraması (`--discover`, taban `c47c22d7f`): "release deployment automation" 0 bulgu; "release" → MOD-0010 ve ana dalda olmayan eski taslak `MDM-009`; "deployment" → ilgisiz bir görev satırı; "backup" → MOD-0044, ana dalda olmayan eski taslaklar `MDM-040` ve `MOD-0044-tenant-manager`, depo yedeği görevleri; "disaster recovery" → MOD-0045. Eski taslakların kimliği kullanılmaz. "CI/CD" sorgusu tamamlanamadı. Keşif kısmidir: başka makinedeki ve itilmemiş dallar görülmedi.

## 2. Sahip kararları (2026-12-28)
10 Ocak 2027'ye hazır · yayın otomatik, önce yedek · sorun olursa kendiliğinden eski sürüme dönüş · ilk iki hafta sahibin tek tıkı, sonra her akşam otomatik · sunucu dışı yedek tutulur.

2026-12-29'da verilenler (sahip kararlarından açık kalan yoktur):
- **Karar 1:** evet. İlk sürüm küçük kapsamdır: yayını sahip sunucudaki kısayoldan başlatır, siteler küçük gruplarla geçer; GitHub onayı (DL-7) ve akşam otomatik yayını (DL-8) sonradır → Kapsam.
- **Karar 2:** evet. Eski sürüm yeni veriyi okuyamıyorsa otomatik dönüş yapılmaz, bakım sayfası kalır, sahibe haber gider; bu yayınlarda yedek site kapandıktan sonra alınır → AC-27, AC-54. Yeni sürümle hiçbir servis başlamadıysa yeni veri de yoktur; o durumda eskiye dönülür (AC-26).
- **Karar 3:** yayın 22.00–23.30 arasında, en çok 30 dakika kesintiyle yapılır → AC-64.
- **Karar 4:** sahibe ulaşılamazsa yedek yayın sorumlusu yayını başlatabilir; sunucu erişimi buna göre hazırlanır → İzinler, AC-45.
- **Karar 5** (kaynak: sahip, 2026-12-29): evet. CI bekçisinde yalnız `release-package.yml` için iki istisna: (a) imza eylemi, (b) denetim okuma izni (`github.token`). İmzanın çalışması için gereken `id-token: write` ve `attestations: write` (a)'nın parçasıdır. İş düzeyi `if:` ve `||` yasağı gevşemez, başka akışa istisna yoktur → AC-12. Yayın notu denetimi `main` için zorunlu denetim olur; depo ayarını sahip, denetim main'e girdikten **sonra** açar (önce açılırsa olmayan denetim bütün PR'ları bekletir) → AC-40.
- **Onay düzeni:** bu alanın içerik kararları iş sahibinindir. Paketi yazmamış bir yüksek risk yetkilisinin onay satırı ve PR'ı açandan başkasının birleştirmesi kuralı değişmez; bu ikinci kişi herhangi bir yetkili olabilir.

## 3. CT seçimleri
Sahibe sorulmadı; teknik karardır ve paketin onayıyla birlikte onaylanır.

| Konu | CT seçimi | Elenen ve neden |
|---|---|---|
| Bağlantı yönü | sunucu paketi çeker | sunucuda GitHub çalıştırıcısı ya da dışarıdan bağlantı: yeni açık kapı |
| Paketin yeri | GitHub Actions çıktısı | GitHub Release: akışa `contents: write` gerekir |
| Doğruluk | GitHub imzalı kanıtı + SHA-256 | yalnız özet: paketi değiştirebilen özeti de değiştirir |
| Belirteç | depo hesabının sahibi oluşturur, yalnız okuma, 90 gün | geniş yetkili ya da süresiz belirteç |
| Geçiş | ayrı klasör, sitenin yolu çevrilir | üstüne yazma: yarıda kalırsa karışık sürüm |
| Bakım | dış giriş ayrı bir bakım sitesine çevrilir | uygulamayı kapatan sayfa: içeriden yoklamayı da keser |
| Arka plan yazması | `online` yayında kabul edilir, `offline` yedekte durdurulur | hep durdurmak: kesinti uzar, `safe` yayında kazanç yok |
| Geri dönüş | kapsanan bütün siteler birlikte | yalnız bozuk servis: sürümler uyuşmaz |
| Notsuz sıra | Platform → Auth → MDM → ötekiler → Gateway → Web; Platform ile Auth aynı grupta | r2'deki "Auth önce": kılavuzun geliştirme ortamını ilk başlatma sırasına dayanıyordu, sürüm yükseltme sırası değil. Auth önce çıkarsa platform yöneticileri Platform çıkana kadar giriş yapamaz |
| Onarım | servis adıyla seçilir; dış girişi yalnız `Clear-ReleaseHold` açar | sağlık denetimini topluca kapatan seçenek: başka bozuk servisi gizler |
| Aşama arası bekleme | 10 dakika | 30 dakika: önerilen en uzun kesintinin (karar 3) tamamını yer |
| Aracın imzası | kişi aracın dışında doğrular | aracın kendini doğrulaması: değişmiş araç kendine "doğru" der |
| İlk deneme servisi | az kullanılan, hazır ya da yaşıyor yolu olan bir servis; adı başlangıç notunun ilk aşamasında yazar (AC-65) | kimlik ve ana veri servisleri |
| Yayın hesabı | önce dar yetki; yetmezse yönetici yetkisi ayrıca sorulur | baştan yönetici: AC-52'nin klasör koruması yalnız kazaya karşı kalır |
| Sunucu dışı kopya | haftada iki; 7 günü geçerse `auto` durur | daha seyrek |
| Dışarıdan izleme | hazır bir site izleme hizmeti; hesabı sahip açar (DL-8) | bu depodaki bir iş akışı: adres ya da sır ister |
| Yeni klasörler | `scripts/release/`, yayın notu klasörü ve bekçi testi CODEOWNERS ile yazandan başka bir yetkilinin incelemesine bağlanır | korumasız |
| Paket biçimi | `kisa-v1` | eski uzun biçim |

`online` yedek ile geçiş arasında girilen kayıtlar yedekte yoktur; felaket kılavuzu geri yüklemeden önce bunu söyler.

## 4. Kodda ölçülenler (taban `c47c22d7f`)
- `approvals-append-only.yml` main'de yalnız `execution/approvals/**`, `scripts/pack_approval.py` ve kendi dosyası değişince koşar → AC-9.
- `CiServiceTestsGuardTests.cs`: `NamedWorkflows` (akış adı), `ActionPins` (eylem ve commit), `TokenGrants` (`github.token` ve ek izin), `ExpectedIfs`, `ExpectedGithubEnvWrites`, tek biçimli `concurrency`, iş düzeyi `if:` ve `if:` dışındaki `||` yasağı. Hepsi her akışta koşar.
- Sağlık ucu: Web, Procurement ve DevEnablement'ta yok. Hazır yolu (`/health/ready`): Auth, Platform, Gateway, PVG. Ötekilerde yalnız yaşıyor yolu ya da `/health`; Web'in `/platform/login` sayfası `[AllowAnonymous]` ve eylemi başka servis çağırmıyor (çalıştırılarak ölçülmedi). Procurement ve DevEnablement'ın oturumsuz yolu DL-1'de ölçülüp yazılır.
- Sıra: `service-trust-chain-runbook.md` (BL-521, satır 781–839) sürüm yükseltmede önce Platform, sonra Auth der; geri almada tersi. `post-deploy-steps.md`: marka işi Platform → Auth → MDM ile Web birlikte; BL-592 Platform kodu → ayar → Auth → MDM; BL-552 ve ITEM-UNIVERSAL-V2 Platform, MDM'den önce. Tek ters madde BL-454 adım 3: önce Auth, sonra Platform. İlk yayın iki yönü birden kapsadığı için Platform ile Auth aynı aşamada, dış giriş kapalıyken geçer; başlangıç notu böyle yazılır. Aynı kılavuzun 82. satırındaki "Auth → Platform → …" yalnız geliştirme ortamını başlatma sırasıdır.
- Not denetiminin yükü (AC-40), main'in 14 günlük 79 birleştirmesinde: veri, ortak kütüphane ve ayar yolları 17 (izin bildirimi ve katalog yükleyici sayılmadı); `*.Api` altındaki her değişiklik 15; seçilen dar sözleşme ölçüsü 7, bunların yalnız 1'i öteki yollara değmiyordu. Ölçü `Application` katmanındaki cevap alanı değişikliğini görmez; kalan riski ilk yayılmada tek paket (AC-55) ve incelemeci karşılar.
- Platform'un `*.Persistence` projesi yoktur; kalıcılık `Diten.Platform.Infrastructure` içindedir → AC-40 yol listesine eklendi.
- Belge kökü ayarı `DocumentManagement:ContentStorage:RootPath`; boşsa kod geçici klasöre düşer → AC-50.
- Web ve EnterpriseStrategy yüklenen dosyayı uygulama klasöründeki `Data/uploads`'a yazar; CRM günlüğü varsayılan olarak uygulama klasöründedir → kalıcı klasöre bağlantı.
- `main` korumalı; istenen denetimler: `phase1`, `service-tests result`, `web-js-tests`, `append-only`, `ui-compliance` (sonuncusu main'de koşmaz).

## 5. Bağımsız inceleme r1 → r2 (sonuç: KOŞULLU; DL-4 ve DL-5 UYGUN DEĞİL)

| Bulgu | Karar | Nerede |
|---|---|---|
| 1 append-only | kabul | AC-9 |
| 2 yoklama yolu | kabul | AC-7, AC-24 |
| 3 bakım yalnız dış girişte | kabul; arka plan yazması açıkça kabul edildi | AC-46, yayın adımları |
| 4 `stages[]` | kabul | AC-47, AC-57, alanlar |
| 5 not kapsamı | kabul; yol listesine Platform.Infrastructure ve ortak kütüphaneler eklendi; denetim DL-2'de | AC-40, AC-48, AC-49 |
| 6 onaylayan hesap | kabul | AC-36, DL-6 bağımlılığı |
| 7 yedek anı | kabul | AC-14, AC-15, AC-21 |
| 8 bekçinin dört değişikliği | **kısmen**: ikisi (imza eylemi, `github.token`) gevşer; iş düzeyi `if:` ve `\|\|` yasağı gevşetilmez, akış onlara uyar. Karar 5 DL-1'i bekletir | AC-12 |
| 9 belge kökü | kabul | AC-50 |
| 10 imzalı araç | kabul | AC-52 |
| 11 `unsafe` yedeği bakımdan sonra | kabul | AC-54 |
| 12 havuz ve süreç | kabul | AC-53 |
| 13 AC-2 sabotajı | kabul | AC-2 |
| 14 not şeması DL-4'e | **kısmen**: şema DL-2'de, çünkü bulgu 5'in PR denetimi şemasız yazılamaz; kapı DL-4'te. Emir ölçütü DL-6'da, DL-4 elle başlar | AC-34, AC-35, AC-56 |
| 15 açılışta yazan sürüm | kabul | AC-26, `startupWrites` |
| 16 yeni ayar adları | kabul | AC-51 |
| 17 kopyanın yeri | kabul; r1 metni itilecek dalın geçmişinde de yok | K-hassas-veri |
| 18 sitesi olmayan servis | kabul | AC-58 |
| 19 hazır yolu | kabul | AC-24 |
| önceden kapalı servis | kabul | AC-58, `knownDown` |

Ek ölçütler AC-45 … AC-58'dir; AC-1 … AC-44 numarasını korur, bir kısmının dilimi değişti.

### r2 → r3 kapanış incelemesi (sonuç: KOŞULLU; 17 bulgu kapandı, 10 yeni)

| Bulgu | Karar | Nerede |
|---|---|---|
| Y-1 onarım kipi ve kilidin açılması | kabul; ek: müdahaledeyken yalnız onarım planı başlar, yoksa bozuk servis hiç onarılamazdı | AC-59, AC-60, AC-3, AC-25, AC-58, K-durum-akisi |
| Y-2 dönüş güvenliği ve başlangıç notu | kabul | AC-48, AC-63, alanlar |
| Y-3 notsuz sıra | kabul; kaynak yeniden okundu, r2 yanlıştı | AC-32, yayın adımları, §3, §4 |
| Y-4 kapsam dışı servis, sözleşme yolları, tek paket | kabul; önceki aşamadaki kapsam dışı servis de sayılır | AC-49, AC-40, AC-55 |
| Y-5 yoklama yolları | kabul | AC-7, AC-8 |
| Y-6 yedekten sonra açılış, katalog dışı uygulama | kabul; yalnız o an bağlı olan uygulama görülür | AC-61, AC-62 |
| Y-7 `Confirm-ReleaseStep` | kabul; AC-57 de taşındı | DL-4 |
| Y-8 `safe` ve `unsafe` ayrımı | kabul; "başladı" = başlatma niyeti günlükte | AC-26, AC-53 |
| Y-9 imza doğrulama | kabul; ek: `Undo-Release` de durmaz, acil dönüş kilitlenmesin | AC-52 |
| Y-10 bekleme | kabul | AC-57 |

Yeni ölçütler AC-59 … AC-63'tür. Bu ve önceki tablolardaki dilim numaraları o sürümlerindir.

### r3 → r4 kapanışı (sonuç: DL-1, DL-2, DL-3 UYGUN; altı küçük madde)

| Madde | Karar | Nerede |
|---|---|---|
| Z-1 müdahalede elle adım | kabul | AC-59, K-durum-akisi |
| Z-2 deneme servisi ilk aşamada | kabul | AC-65 |
| Z-3 onarım ve aynı paket | kabul | AC-55 |
| Z-4 ara durum | kabul; aynı gece geçen aşamaların toplam kesintisi de AC-64 sınırındadır, sığmazsa sahibe ayrıca sorulur | AC-66 |
| Z-5 `endCommit` | kabul | AC-63, alanlar |
| Z-6 eksik dilim sütunu | kabul | Hata yolları |

Karar 3'ün eki (CT seçimi): onarım ve `Undo-Release` saat aralığını beklemez; site zaten bozukken akşamı beklemek kesintiyi uzatır.

**Dilim değişikliği:** r3'ün DL-4'ü 10 KB sınırındaydı, ikiye bölündü. Sekiz dilim sınırı için son iki dilim birleşti. Ölçüt numaraları değişmedi.

| r3 | r4 |
|---|---|
| DL-4 | DL-4 (geçiş, geri dönüş) ve DL-5 (toparlanma, onarım, canlı tur) |
| DL-5 yayılma | DL-6 |
| DL-6 yayın emri | DL-7 |
| DL-7 akşam yayını, DL-8 izleme ve prova | DL-8 |

### r4 → r5
Yalnız sahip kararları 1 ve 2 işlendi; kapsam ve dilimler değişmedi. Açık tek karar 5'tir (kod sahibi). Durum `draft`; `ready-for-dev` geçişi ayrıca sorulur.

### r5 → r6 (sonuç: yalnız DL-4 KOŞULLU)

| Madde | Karar | Nerede |
|---|---|---|
| V-1 başlamamış `unsafe` ve yedeğin doldurduğu süre | kabul | AC-64 |
| V-2 aralık dışında ikinci onay | kabul | AC-67 (DL-5; onarım orada geldiği için) |
| V-3 zaman tablosu dilimleri | kabul | K-zaman |
| V-4 ara durumun plan ve geçiş kısmı | kabul | AC-66 (DL-2), AC-33 (DL-6) |
| V-5 onarımda seçen kişi | kabul | AC-59, nesneler |

### r6 → r7
Sahip kararıyla (2026-12-29) künye `draft` → `ready-for-dev` oldu, karar 5 kapandı, içerik kararları "kod sahibi" rolünden sahibe geçti (Roller, Onaylar, AC-63, AC-65), karar 4'teki kişi "yedek yayın sorumlusu" adını aldı, §3'teki "Yeni klasörler" satırı değişti, paketin başına "tek başına kod izni vermez" uyarı satırı eklendi. Başka ölçüt, dilim ve sınır değişmedi. §5'in eski tablolarındaki "kod sahibi" ve "karar 5 açık" sözleri o sürümlerindir. Kod izni ayrı bir sahip kararıdır.
Durum, sahip kararıyla onay satırından **önce** `ready-for-dev` yapıldı. Kodun kapısı durum değil, onay satırıdır; satır yazılmadan sahibin kod izni istenmez ve kod başlamaz.

### r7 → r8 (sonuç: yalnız DL-2 KOŞULLU)

| Madde | Karar | Nerede |
|---|---|---|
| R-1 yazan ≠ onaylayan, çalışırlık kaydı | kabul; kişi ayrımı `approvers.tsv`'deki kişi koduyla ölçülür, çünkü bir kişinin iki hesabı olabilir | AC-63, AC-65, alanlar |
| R-2 kod sahibi incelemesi sürer | kabul | Onaylar |
| R-3 CODEOWNERS yolları ve bekçi kaydı | kabul; bekçi testine dokunan başka ekiplerin PR'ları da kod sahibi incelemesi ister | AC-68 (DL-1) |
| R-4 zorunlu denetimin sırası | kabul | §7, karar 5 |
| R-5 durum onay satırından önce | kabul | r6 → r7 notu |

## 6. Ölçülmeyenler — hangi dilimde ölçülecek

| Ölçülmeyen | Dilim | Sonuç farklı çıkarsa |
|---|---|---|
| Windows test çalıştırıcısında site ve havuz testinin süresi ve güvenilirliği | DL-1 | site katmanı sahteyle, gerçek site testi deneme makinesinde |
| Belirtecin yeten en dar yetkisi; imza doğrulamanın belirteçsiz çalışması | DL-2 | emir ve bildirim ayrı anahtarla imzalanır |
| Canlı Mongo sunucularında oplog; yedeğin boyutu ve süresi | DL-3 | `offline` yedek, kesinti uzar; 30 dakikaya sığmazsa karar 3 sahibe yeniden sorulur |
| Belge deposunun boyutu ve ilk kopya süresi | DL-3 | ilk kopya yayından ayrı alınır |
| Site yolunu ve dış bağlantıyı çevirmek için en dar Windows yetkisi | DL-4 | yönetici yetkisi ayrıca sorulur |
| Servislerin kapanma ve açılma süresi (60 ve 120 saniye sınırları tahmindir) | DL-4 | sınırlar ölçüme göre düzeltilir |
| Mongo'ya bağlı uygulamayı adıyla bulmanın yeten en dar yetkisi (AC-62) | DL-3 | uygulama adı yerine süreç adı yazılır |
| Bir grubun toplam kesintisi ve geri dönüş süresi | DL-5, DL-6 | grup küçültülür; 30 dakikaya sığmayan yayın sahibe sorulur |
| İlk yayının not geçmişi: canlı commit ile hedef arasındaki değişiklik sayısı | DL-2 | başlangıç notunda o servis `unsafe` olur; AC-31 `safe` bir servisle yapılır |

Ajan süreleri de tahmindir. Dayanak: dilim başına dört–sekiz CI turu; main'de son koşular `phase1` ≈ 17 dk, `service-tests` 15–27 dk. 10 Ocak'a kadar olan DL-1 … DL-5: 18–26 saat; DL-6 ile 20–29 saat.

## 7. 10 Ocak yolu (öneri)

| Gün | İş |
|---|---|
| 29–31 Aralık | kapanış, iki kişinin sunucu erişimi, paket onayı, kod izni |
| 1–4 Ocak | DL-1; ardından DL-2 ve DL-3 birlikte; başlangıç notu; geri yükleme denemesi |
| 5–8 Ocak | DL-4, ardından DL-5 |
| 9–10 Ocak | tek serviste canlı ileri ve geri |

10 Ocak ifadesi: **araç hazır, yedek geri yüklenerek denenmiş, tek serviste ileri ve geri canlıda denenmiş.** DL-6 (sitelere yayılma) için söz verilmez. Yedek, AC-21 ve AC-31 takvim için atlanmaz.

Sunucuda bir kerelik hazırlık (kişi yapar): ayar klasörü, kalıcı `Data\uploads` ve `logs`, bakım sitesi, yayın hesabı, kısayol grubu, araç kurulumu, yeterli boş yer, ilk sürüm klasörü düzeni. Kılavuzu DL-1, DL-4 ve DL-5 yazar; değerleri özel kayıtta durur.

## 8. Sonraki işler
- Web, Procurement ve DevEnablement'a sağlık ucu; öteki servislere hazır yolu (ayrı paket, servis sahipleri).
- `.antigravity/workflows/release-checklist.md` yayın notuna bağlanır (sahip onayı ister).
- Yayın ekranı ve kayıtları: MOD-0010 ana paketi. Yedek politikası: MOD-0044. RTO/RPO: MOD-0045.
