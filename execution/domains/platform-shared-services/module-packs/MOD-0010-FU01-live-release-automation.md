---
id: MOD-0010-FU01
name: Live Release Automation
parent: MOD-0010
domain: platform-shared-services
service: none (depo ve sunucu aracı; ERP servisi değişmez)
shell: none
golden_reference: none
entity_base: none
form_field_count: 0
status: ready-for-dev
owner: platform-shared-services alan sahibi
branch: feature/pss/mod-0010-fu01-live-release
started: 2026-12-29
target: 2027-01-10
pack_standard: kisa-v1
plan_row: plan satırı yok — plan depoda değil; iş sahibin 2026-12-28 kararıyla açıldı
business_process: yok — teknik: canlı yayın, yedek ve geri dönüş işletim akışı
conditional: [zaman, gozlem, hassas-veri, durum-akisi, dis-sistem]
---

# MOD-0010-FU01 — Canlı yayın otomasyonu

> **`ready-for-dev`: tek başına kod izni vermez.** Sıra: bu sürümün incelemesi → aynı sürüme onay satırı (paketi yazmamış yüksek risk yetkilisi) → sahibin ayrı kod izni → kod. Commit, push, PR, dağıtım ya da canlı izni değildir.

## 1. Ne ve neden
Ana dalda testi geçen sürüm canlıya yedekle, planla ve denetimle çıkar; sorun olursa kod kendiliğinden eski sürüme döner.
Roller: **sahip** (iş sahibi; yayını başlatır, bekçi, not ve başlangıç notu içeriğine karar verir), **yedek yayın sorumlusu** (sahibe ulaşılamazsa yayını başlatır), **işletmen** (sunucudaki elle adımlar), **yayın aracı** (sunucudaki betik).
Paketi GitHub derler ve imzalar; sunucu onu kendisi **çeker**. Sunucuda GitHub çalıştırıcısı yoktur, dışarıdan yönetim bağlantısı açılmaz.

**Bu depo herkese açıktır; derleme çıktısını da herkes indirebilir.** Pakete gizli değer giremez. Sunucuya ait her bilgi (adres, site adı, klasör, ölçüm, alıcı) **sunucu ayar dosyasındadır, depoda değil**.

## 2. Kapsam
- **İlk sürüm (sahip kararı 1):** DL-1 … DL-6. İmzalı paket, yedek, geri yükleme denemesi, tek serviste canlı geri dönüş denemesi, sonra sitelere küçük gruplarla yayılma. Sahip yayını **sunucudaki kısayoldan** başlatır.
- **10 Ocak hedefi:** araç hazır, yedek geri yüklenerek denenmiş, tek serviste ileri ve geri canlıda denenmiş (DL-1 … DL-5). Sitelere yayılma (DL-6) için tarih sözü verilmez.
- Sonraki dilimler: GitHub'dan yayın emri ve ortam onayı (DL-7); akşam otomatik yayını, düzenli deneme kapısı, dışarıdan izleme, felaket provası (DL-8).
- Sahip olunan nesneler: servis kataloğu, yayın bildirimi, yayın notu, yayın planı, yayın günlüğü, yedek alındısı.
- Kapsam dışı: veri tabanını **otomatik** geri yükleme → hiçbir zaman; yalnız kişi, kılavuzla yapar.
- Kapsam dışı: yayın ekranı, DEV/UAT/PROD terfisi, ERP'de onay kaydı → MOD-0010 ana paketi. Yedek politikası ve ekranı → MOD-0044. RTO/RPO ve tatbikat planı → MOD-0045.
- Kapsam dışı: kesintisiz (iki kopyalı) yayın, veri göçü aracı, sunucu ve sertifika kurulumu, servislere yeni sağlık ucu → ayrı paketler.

## 3. Bağlar
| Kaynak | Atıf | Giren | Girmeyen |
|---|---|---|---|
| Üst modül | MOD-0010 Release Governance & Promotion (DEV/UAT/PROD) | yayın paketi ve kapı kavramı | ekran, veri modeli |
| CI | `.github/workflows/`, `tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs` | iki yeni iş akışı ve bekçideki adlı kayıtları | var olan akışların kuralı |
| Port tablosu | `AGENTS.md` §3 | katalogdaki port | yeni port; tabloda olmayanın portu sunucu ayarından okunur |
| Yayın sırası | `docs/guides/operations/post-deploy-steps.md`, `docs/guides/operations/service-trust-chain-runbook.md` | açık maddeler ve sıra kuralları yayın notuna çevrilir | maddelerin içeriği |
| Var olan kod | `services/**`, `frontend/**`, `gateway/**` | yalnız derlenir | kod, `ocelot.json`, sağlık uçları |
| Sunucu | sunucu ayar dosyası | okunur | `web.config`, `appsettings.Production.json`, belge deposu, `Data\uploads`, `logs`: araç **yazmaz, taşımaz, silmez** |

Dokunulan yollar: `scripts/release/**`, `execution/release/yayin-notlari/**`, iki iş akışı, bekçi testi, `.github/CODEOWNERS`, `docs/guides/operations/` altında yayın ve felaket kılavuzu.
Onaylar: `.github/**`, bekçi ve not içeriği → sahip; paket → paketi yazmamış herhangi bir yüksek risk yetkilisi; her PR'ı açandan başkası inceler ve birleştirir; canlıdaki her ilk adım → sahip. GitHub kod sahibi incelemesi aynen sürer; içerik kararı sahibindir.

## 4. Sözleşme
### Nesneler ve komutlar

| Nesne | Tür | Açıklama | Dilim |
|---|---|---|---|
| `scripts/release/service-catalog.json` | servis kataloğu | servis, proje yolu, port, hazır yolu, yaşıyor yolu, yoklama yolu ve beklenen kod, dış girişi olabilir mi, belge kökü ayarının adı | DL-1 |
| `New-ReleasePackage.ps1` | komut | servis başına zip ve yayın bildirimi | DL-1 |
| `New-ReleasePlan.ps1` | komut | ön denetimi koşar, yayın planını yazar; canlıda hiçbir şeyi değiştirmez (kuru çalışma) | DL-1 |
| `.github/workflows/release-tool-tests.yml` | iş akışı | aracın testleri (Windows) ve PR'daki not denetimi | DL-1 |
| `.github/workflows/release-package.yml` | iş akışı | elle ve zamanlanmış çalışır; yeşil main commit'ini derler, paketler, imzalar | DL-2 |
| `Get-ReleasePackage` | komut | sunucu paketi çeker, imza ve özeti doğrular | DL-2 |
| `execution/release/yayin-notlari/<kimlik>.json` | yayın notu | sürüm başına aşamalar, elle adımlar, dönüş güvenliği, yeni ayar adları | DL-2 |
| `Backup-Release` / `Protect-Backup` / `Test-Restore` | komut | yedekle · şifrele · **ayrı ve boş** sunucuya yükleyip say | DL-3 |
| `Invoke-Release` / `Undo-Release` | komut | planı uygula · kodu geri al | DL-4 |
| `Resume-Release` / `Clear-ReleaseHold` | komut | açılışta toparla · müdahale kilidini aç | DL-5 |
| Onarım kipi (`New-ReleasePlan -Repair <servis>`) | plan seçeneği | kısayol grubundaki kişinin adıyla seçtiği bozuk servisi onarır; `auto` kipte yok | DL-5 |
| Başlangıç notu | yayın notu | not düzeninden önceki geçmişi servis başına kapsar | DL-2 |
| Sahip kısayolu | sunucu kısayolu | planı gösterir, tek onayla yayın hesabının görevini başlatır | DL-4 |
| `Confirm-ReleaseStep` | komut | elle adımın ya da `after` kontrolünün bittiğini bildirir | DL-4 |
| Yayın emri | imzalı dosya | GitHub ortam onayından sonra üretilir | DL-7 |
| `auto` kip | yayın kipi | GitHub'da ve sunucu ayarında ayrı ayrı açılmadıkça çalışmaz | DL-8 |

### Alanlar

| Nesne.alan | Tip | Zorunlu | Kural | Dilim |
|---|---|---|---|---|
| Bildirim.`commit`, `runNumber`, `services[]`, `files[].sha256`, `runtime`, `toolSha256` | metin, sayı, liste | evet | sürüm adı `yyyyMMdd-<runNumber>-<commit 9 hane>` | DL-1 |
| Bildirim.`history[]` | liste | evet | başlangıç notunun bitiş commit'inden pakete kadar main birleştirmeleri, sırayla: commit, not kimlikleri, değdiği servisler, "not gerekirdi ama yok" işareti | DL-2 |
| Not.`id`, `stages[]` | liste | evet | aşama = `services[]` (birlikte çıkanlar), `before` (öncesindeki elle adım), `after` (sonraki kontrol), `rollback` (`safe` / `unsafe`) | DL-2 |
| Başlangıç notu.`endCommit`, `services{}`, `stages[].interimOk`, `author`, `approver`, `trialRecord` | metin, liste, evet/hayır | evet | `endCommit`: not denetimini main'e getiren birleştirme; `services{}`: servis başına `safe` / `unsafe`; `interimOk`: bu aşama canlıya çıkıp sonrakiler çıkmamışken sistem çalışır mı; `author` ve `approver`: `execution/approvals/approvers.tsv`'deki kişi kodu; `trialRecord`: deneme servisinin kaydına bağ; canlı commit yazılmaz | DL-2 |
| Not.`startupWrites`, `requiredSettings[]` | evet/hayır, liste | evet | sürüm açılışta veri yazıyor mu; servis ve yeni ayarın **adı**, değeri asla | DL-2 |
| Ayar.`services{}` (site, `liveCommit`, `knownDown`), `protectedPaths[]`, `mongoServers[]`, `documentRoots[]`, `diskReserve`, `keepVersions`, `keepBackups`, `window`, `allowAuto`, `notify`, `rolloutPackage` | sunucu dosyası | evet | eksik ya da tanınmayan alan planı durdurur; `liveCommit` ilk yayın için kişi yazar, bilinmiyorsa `unknown`; sonrası günlükten okunur; `rolloutPackage` ilk yayılma sürerken paketin adıdır, bitince boşalır; depoda yalnız uydurma değerli örnek durur | DL-1 |
| Plan.`releaseId`, `services[]`, `stages[]`, `rollback`, `backupMode`, `skipped[]`, `repair[]`, `inputSha256`, `expiresAt` | dosya | evet | `inputSha256`: bildirim, ayar ve canlı sürümlerin özeti; 24 saat geçerli | DL-1 |
| Günlük.`releaseId`, `state`, `step`, `site`, `at`, `result` | satır | evet | **niyet** adımdan önce, **sonuç** adımdan sonra diske zorlanarak yazılır; yalnız eklenir | DL-1 |
| Alındı.`backupId`, `sha256`, `copiedAt` | dosya | evet | sunucu dışı güvenli yerde kopyanın özeti hesaplanarak yazılır | DL-3 |

### İzinler

| Anahtar | Tür | Kim | Uç nokta | Dilim |
|---|---|---|---|---|
| ERP izin anahtarı eklenmez | uygulanmaz | uygulanmaz | ERP uç noktası yok | DL-1 |
| Paket okuma belirteci | GitHub; yalnız bu depo, yalnız okuma, 90 gün | yayın hesabı; depo hesabının sahibi oluşturur | paket indirme | DL-2 |
| Yayın hesabı | Windows; etkileşimli oturum açamaz, araç klasörüne yazamaz | zamanlanmış görev | sürüm klasörleri, site geçişi, yedek | DL-4 |
| Kısayolu çalıştırma | Windows grubu | sahip; ona ulaşılamazsa yedek yayın sorumlusu. İkisinin sunucu erişimi DL-4'ten önce hazırlanır | yayın görevini başlatma | DL-4 |
| `canli-yayin` ortamı | GitHub ortam onayı, yalnız `main` | sahip; hesabı ajan çalışan makinede açık olamaz | yayın emri | DL-7 |

### Denetlenen olaylar

| Komut | İşlem adı | Yol ya da istisna sınıfı + gerekçe | Dilim |
|---|---|---|---|
| ERP yazma komutu yok | uygulanmaz | AUD-001 kapsamı dışında: araç veri tabanına yazmaz. İzi yayın günlüğüdür | DL-1 |

### Yayın adımları

| Adım | Ne olur | Başarısızsa | Dilim |
|---|---|---|---|
| 1 Kilit | tek yayın kilidi; plan güncel mi | canlıya dokunulmaz | DL-1 |
| 2 Ön denetim | disk, yedek yeri, belge kökü, çalışma zamanı, sertifika, sağlık, yeni ayar adları, not kapısı | canlıya dokunulmaz | DL-1 |
| 3 Hazırlık | yeni sürüm **ayrı klasöre** açılır; ayar dosyaları ayar klasöründen kopyalanır; `Data\uploads` ve `logs` kalıcı klasöre bağlanır | yeni klasör atılır | DL-4 |
| 4 Yedek | `online`: site açıkken, oplog ile · `offline`: önce adım 5, sonra o Mongo sunucusuna yazan **bütün** servisler durur, sonra yedek; biter bitmez kapsam **dışı** servisler eski sürümle açılır ve yoklanır | siteler eski sürümle açılır; sağlıklı servis açılmazsa müdahale (ölçüt 61) | DL-3 |
| 5 Bakım | yalnız **dış** giriş (Web ve varsa Gateway) bakım sitesine çevrilir; iç adresler çalışır | özgün bağlantı geri konur | DL-4 |
| 6 Geçiş | aşama aşama, site başına: havuzu durdur → sürecin bittiğini ölç → yolu çevir → başlat → içeriden yokla | adım 8 | DL-4 |
| 7 Bitiş | hepsi son kez yoklanır, dış giriş geri konur, bildirim gider | adım 8 | DL-4 |
| 8 Geri dönüş | `safe` ya da başlamamış `unsafe`: çevrilen bütün siteler ters sırayla eski klasöre döner. Başlamış `unsafe`: müdahale. Veri tabanına dokunulmaz | müdahale kilidi | DL-4 |

`backupMode`: oplog varsa ve yayın `safe` ise `online`; oplog yoksa ya da yayın `unsafe` ise `offline`. `online` yayında bakım sırasında servislerin arka plan yazmaları **kabul edilir**: geri dönüş yalnız kodu çevirdiği için kayıp olmaz.
Notsuz sürümde sıra: Platform → Auth → MDM → öteki servisler → Gateway → Web. Not varsa sırayı yalnız `stages[]` belirler; Auth'u önce isteyen sürüm bunu notunda yazar. Platform ile Auth aynı grupta geçer.
"Başladı" ölçüsü: yeni sürümü başlatma **niyeti** günlüğe yazıldıysa servis başlamış sayılır; **başlamış `unsafe`** = en az bir servisi yeni sürümle başlamış `unsafe` yayın.

### Hata yolları

| Durum | Beklenen davranış | Ölçüt no | Dilim |
|---|---|---|---|
| Dolu disk | plan çıkmaz; geçişten önce dolarsa yeni klasör atılır | 3 | DL-1 |
| Paket bozuk, imzasız ya da kaynağa ulaşılamıyor | açılmaz, bildirim gider | 10, 13 | DL-2 |
| Not eksik, bozuk ya da çelişkili | eksik ve bozuk `unsafe` sayılır; çelişki planı durdurur, sürüm bölünür | 35, 47, 48 | DL-2 |
| Ara durum uygun değil | plan sonraki aşamayı da kapsamıyorsa durur | 66 | DL-2 |
| Canlı commit bilinmiyor | başlangıç notundaki servis satırı geçerlidir; satır yoksa `unsafe` | 63 | DL-2 |
| Yedek alınamadı ya da bozuk | geçiş yapılmaz | 14, 15 | DL-3 |
| Yayın yarıda kaldı ya da elektrik kesildi | açılışta günlük okunur; `safe`: karışık sürüm kalmaz; başlamış `unsafe`: müdahale | 26, 53 | DL-5 |
| Sağlık denetimi geçmiyor | `safe`: hepsi eski sürüme; `unsafe`: bakım ve müdahale | 23, 27 | DL-4 |
| Geri dönüş de başarısız | bakım kalır, yeni yayın kilitlenir, bildirim kılavuz adımını söyler | 25, 60 | DL-5 |
| Servis önceden bozuk | onarım kipi; seçilmezse plan durur | 3, 59 | DL-5 |
| Sertifika bitmiş ya da bitmek üzere | bitmişse plan çıkmaz, 21 günden azsa uyarır; araç sertifikaya dokunmaz | 28 | DL-1 |
| Aşama arası elle adım gecikti | 10 dakika sonra geri dönüş (`unsafe` ise müdahale) | 57 | DL-5 |

### Testler ve sabotaj
Her ölçütün testi ve sabotajı kendi satırındadır (AC-1 … AC-68; `sabotaj:` ile yazılan bozma testi kırmızı yapmalıdır). Testler üretim betiğini çağırır, kopyasını değil; geçici klasör, geçici Mongo ve test siteleriyle koşar, canlıya bağlanmaz. Kırmızı ve sonra yeşil koşu, koşu kaydına girer. Canlı turda sabotaj yalnız deneme servisinde ve sahibin onayıyla yapılır.

## 5. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Paket yalnız katalogdaki servisleri içerir; bildirimde commit ve her dosyanın SHA-256'sı vardır; `web.config`, `appsettings.Production.json`, `Data/` ve `logs/` pakette yoktur · sabotaj: dışlama listesinden bir ad çıkarılır (her ad ayrı) · dilim: DL-1 · test: birim
- [ ] AC-2 (zorunlu) — `New-ReleasePlan` bir servis için bütün adımları yazar; sunucu kökünün tam dosya listesi ve özetleri ile site ayarları önce ve sonra aynıdır, yalnız plan ve günlük klasörü değişir · sabotaj: plan komutu gerçek hazırlık adımını çağırır, yeni sürüm klasörü ölçümde görünüp testi kırmızı yapar · dilim: DL-1 · test: entegrasyon
- [ ] AC-3 (zorunlu) — Boş yer "açılmış paket + son yedek × 1,2 + ayrılan pay" toplamından azsa, yedek yeri yazılamıyorsa, çalışma zamanı eksikse, kapsamdaki bir servis sağlıksızsa (onarım kipiyle seçilen hariç) ya da ayar alanı eksikse plan ayrı bir kodla durur · sabotaj: beş koşul tek tek kapatılır · dilim: DL-1 · test: entegrasyon
- [ ] AC-4 (zorunlu) — Hedefi korunan yolun içinde olan yazma, taşıma ve silme reddedilir; `..`, büyük-küçük harf ve bağlantı üzerinden dolaşma da reddedilir · sabotaj: yol çözümleme düz metin karşılaştırmasına çevrilir · dilim: DL-1 · test: birim
- [ ] AC-5 (zorunlu) — Aynı anda başlayan iki yayından biri ilerler, öteki `RELEASE_ALREADY_RUNNING` ile çıkar ve hiçbir şey yazmaz · sabotaj: kilit kaldırılır · dilim: DL-1 · test: entegrasyon
- [ ] AC-6 (zorunlu) — Testte ayara ve hata iletisine konan gizli değer günlükte, planda, ekranda, bildirimde ve derleme çıktısında geçmez · sabotaj: maskeleme kapatılır · dilim: DL-1 · test: birim
- [ ] AC-7 (zorunlu) — Her API projesi, Gateway ve Web katalogda bir kez geçer; port `AGENTS.md` §3 ile aynıdır, orada olmayanınki boştur; katalogdaki her yolun o servisin kodunda (ortak kütüphane dahil) oturum istemeyen bir GET ucu olarak **var olduğu** denetlenir; sağlık ucu olmayan serviste yoklama yolu yazılıdır, o da yoksa `none` · sabotaj: bir servis silinir; bir port değiştirilir; bir yol kodda olmayan adrese çevrilir · dilim: DL-1 · test: birim
- [ ] AC-8 (zorunlu) — Sunucuda kuru çalışma biter, plan dosyası oluşur, site kesilmez; sitesi olan her katalog servisinin yolları iç adresten **yalnız GET ile, oturumsuz** çağrılır ve dönen kod planda beklenenle yan yana yazar; tutmayan servis kapsamdaysa plan durur, değilse adıyla bildirilir · sabotaj: ayarın kopyasında yedek yeri bozulur; katalog kopyasında kapsamdaki servisin beklenen kodu değiştirilir; ikisinde de plan çıkmamalıdır · dilim: DL-1 · test: canlı tur
- [ ] AC-9 (zorunlu) — `phase1`, `service-tests result` ve `web-js-tests` main commit'inde yeşil olmak zorundadır; `append-only` o commit'te koştuysa yeşil olmalıdır, koşmadıysa engel değildir; koşul tutmazsa ondan önceki en yeni uygun commit seçilir, yoksa paket çıkmaz · sabotaj: üç zorunlu denetim tek tek okunmaz; koşmuş ve kırmızı `append-only` yok sayılır · dilim: DL-2 · test: birim
- [ ] AC-10 (zorunlu) — Sunucu yalnız bu deponun, `release-package.yml` akışının ve `refs/heads/main`'in imzasını kabul eder; bir baytı değişmiş, başka dalın ya da başka akışın paketi açılmadan reddedilir · sabotaj: üç koşul tek tek kaldırılır · dilim: DL-2 · test: entegrasyon
- [ ] AC-11 (zorunlu) — Çalışan sürümden eski numaralı paketle plan çıkmaz; eski sürüme yalnız `Undo-Release` ile dönülür · sabotaj: numara karşılaştırması kaldırılır · dilim: DL-2 · test: birim
- [ ] AC-12 (zorunlu) — CI bekçisi iki yeni akışı adıyla tanır; imza eylemi izinli eylem listesine tek commit'iyle girer; yalnız `release-package.yml` `github.token` okur ve ek olarak `checks: read`, `id-token: write`, `attestations: write` alır; iş düzeyinde `if:` ve `||` yasağı yeni akışlarda da geçerlidir; hiçbiri `contents: write` almaz, başka sır okumaz, çatal (fork) koduyla yetki kazanmaz · sabotaj: akışa sırayla `contents: write`, iş düzeyi `if:`, `||` eklenir; imza eylemi etikete bağlanır; ek izin başka akışa yazılır · dilim: DL-2 · test: birim
- [ ] AC-13 (zorunlu) — Belirteç yok, süresi geçmiş ya da reddedilmişse ve GitHub'a ulaşılamıyorsa çalışan sürüm değişmez, sonuç `PACKAGE_SOURCE_UNAVAILABLE` olur · sabotaj: hata yutulup eldeki eski pakete geçilir · dilim: DL-2 · test: entegrasyon
- [ ] AC-14 (zorunlu) — Her Mongo **sunucusu** tek bir ana ait olarak yedeklenir: oplog varsa onunla, yoksa o sunucuya yazan bütün servisler durduktan sonra; bir sunucu ya da veri tabanı eksikse `BACKUP_FAILED` ve geçiş yok · sabotaj: bir veri tabanı atlanır; oplog'suz sunucuda servis durdurulmadan yedek alınır · dilim: DL-3 · test: entegrasyon
- [ ] AC-15 (zorunlu) — Yedek dosyası sonuna kadar okunur ve özeti yazılır; okunamazsa ya da koleksiyon listesi kaynağınkiyle tutmazsa geçiş yapılmaz (belge sayımı AC-21'dedir) · sabotaj: dosyanın sonu kesilir; bir koleksiyon çıkarılır · dilim: DL-3 · test: entegrasyon
- [ ] AC-16 (zorunlu) — Belge deposu ve yüklenen dosyalar yedeğe eklenir; kaynak değişmez; kaynakta silinen dosya saklama süresi içinde yedekten silinmez · sabotaj: kopyalama aynalama kipine çevrilir · dilim: DL-3 · test: entegrasyon
- [ ] AC-17 (zorunlu) — Temizlik çalışan sürümü, önceki sürümü, son doğrulanmış yedeği ve sunucu dışı alındısı olmayan yedeği silmez; yer yetmiyorsa silmek yerine plan durur · sabotaj: dört koruma tek tek kaldırılır · dilim: DL-3 · test: birim
- [ ] AC-18 (zorunlu) — Eski sürüm klasörü silinince bağlı `Data\uploads` ve `logs` içeriği yerinde kalır · sabotaj: önce bağlantıyı kaldırma adımı atlanır · dilim: DL-3 · test: entegrasyon
- [ ] AC-19 (zorunlu) — Sunucu dışı kopya açık anahtarla şifrelenir; özel anahtar sunucuda yoktur; güvenli yerdeki betik özeti doğrulayıp alındı yazar, tutmazsa yazmaz · sabotaj: özet denetimi atlanır; kopya şifresiz bırakılır · dilim: DL-3 · test: entegrasyon
- [ ] AC-20 (zorunlu) — `Test-Restore` canlı veri tabanı adreslerini ve boş olmayan hedefi reddeder; yayın, toparlanma ve geri alma yollarının hiçbiri onu çağırmaz · sabotaj: `Undo-Release` içine geri yükleme çağrısı konur; adres denetimi kaldırılır · dilim: DL-3 · test: birim
- [ ] AC-21 (zorunlu) — İlk gerçek geçişten **önce** sunucu dışı kopya ayrı, boş bir sunucuya yüklenir; koleksiyon ve belge sayıları yedek anındaki kayıtla tutar; tarih, süre ve sonuç özel kayda yazılır; yüklenen veri silinir · sabotaj: aynı deneme bir koleksiyonu eksik kopyayla yapılır, başarısız demelidir · dilim: DL-3 · test: canlı tur
- [ ] AC-22 (zorunlu) — Geçişten sonra servis yeni klasörden çalışır (sürecin dosya yolu ölçülür); önceki klasörün ve ayar klasörünün özetleri değişmez; yeni klasördeki ayar dosyaları ayar klasöründekiyle aynıdır · sabotaj: site çevrilmeden başarı yazılır; ayar kopyası atlanır · dilim: DL-4 · test: entegrasyon
- [ ] AC-23 (zorunlu) — `safe` yayında bir site 120 saniye içinde art arda üç kez beklenen kodu vermezse çevrilen bütün siteler önceki sürüme döner, önceki sürüm yoklamadan geçer, durum `RolledBack` olur · sabotaj: yalnız bozuk site döndürülür; yoklama sonucu okunmaz · dilim: DL-4 · test: entegrasyon
- [ ] AC-24 (zorunlu) — Yoklama sırası hazır yolu, yaşıyor yolu, yoklama yoludur; hazır yolu olmayan servis için bildirim "yalnız açıldı, bağımlılıkları ölçülmedi" der; `none` olan servis elle yayında "ölçülmedi" diye geçer, `auto` kipte yayınlanmaz · sabotaj: hazır yolu varken yaşıyor yolu kullanılır; `none` sağlıklı yazılır · dilim: DL-4 · test: entegrasyon
- [ ] AC-25 (zorunlu) — Geri dönüş de başarısızsa durum `NeedsOperator` olur, dış giriş bakımda kalır, `Clear-ReleaseHold` kilidi açana kadar onarım planı dışında yayın başlamaz · sabotaj: kilit yazılmaz; her plan kabul edilir · dilim: DL-5 · test: entegrasyon
- [ ] AC-26 (zorunlu) — Araç, günlükteki **her** adımın öncesinde ve sonrasında öldürülür, sonra `Resume-Release` çalışır. `safe`: kapsamdaki siteler birlikte ya önceki ya da (bitiş yazılmışsa) yeni sürümdedir, dış giriş doğru yerdedir. Başlamamış `unsafe`: hepsi önceki sürüme döner. Başlamış `unsafe`: hiçbiri dönmez, dış giriş kapalı, durum `NeedsOperator`'dır, sitelerin sürümleri listelenir. İkinci çalıştırma sonucu değiştirmez; **araç** veri tabanına hiç yazmaz · sabotaj: niyet satırı işlemden sonra yazılır; araca veri tabanı yazması eklenir; başlamış `unsafe` geri çevrilir · dilim: DL-5 · test: entegrasyon
- [ ] AC-27 (zorunlu) — Başlamış `unsafe` yayında sağlık bozulursa kod kendiliğinden dönmez: dış giriş bakımda kalır, durum `NeedsOperator` olur, sahibe bildirim gider; aynı durumda `Undo-Release` de reddeder · sabotaj: dönüş güvenliği okunmaz; bildirim gönderilmez · dilim: DL-4 · test: entegrasyon
- [ ] AC-28 (zorunlu) — Dış sertifikanın süresi geçmişse plan çıkmaz, 21 günden az kaldıysa plan ve bildirim uyarır · sabotaj: tarih karşılaştırması ters çevrilir · dilim: DL-1 · test: birim
- [ ] AC-29 (zorunlu) — Her bitiş durumu ve yedek hatası bir bildirim üretir; bildirim gitmezse sonuç değişmez, olay sunucu olay günlüğüne ve bir sonraki bildirime yazılır · sabotaj: bildirim hatası sonucu başarısıza çevirir · dilim: DL-3 · test: entegrasyon
- [ ] AC-30 (zorunlu) — Durdurma dosyası varken plan çıkmaz ve yeni yayın başlamaz; süren yayın yarıda kesilmez, güvenli bitişe gider · sabotaj: dosya her adımda çıkış sayılır · dilim: DL-4 · test: entegrasyon
- [ ] AC-31 (zorunlu) — Canlıda tek deneme servisi `safe` sürüme geçer; sonra bilerek bozuk yoklama yoluyla yayınlanır ve kendiliğinden döner; süreler özel kayda yazılır · sabotaj: bozuk yoklama yolu bu turun kendisidir · dilim: DL-5 · test: canlı tur
- [ ] AC-32 (zorunlu) — Plan yalnız seçilen grubu kapsar; tanınmayan ya da yinelenen servis adı ve (onarım kipi dışında) Platform ile Auth'tan yalnız birinin seçilmesi planı durdurur; notsuz sürümde Platform → Auth → MDM → ötekiler → Gateway → Web sırası, notlu sürümde aşama sırası uygulanır · sabotaj: Auth Platform'un önüne alınır; notlu sürümde varsayılan sıra uygulanır; yalnız Auth seçilen plan kabul edilir · dilim: DL-6 · test: birim
- [ ] AC-33 (zorunlu) — Birden çok site yayınlanırken ilk, orta ya da son site bozulursa kapsamdakilerin hepsi önceki sürüme döner; dış giriş ancak son yoklamadan sonra açılır; `interimOk: hayır` ile bağlanan aşamalar aynı gece, dış giriş arada açılmadan geçer · sabotaj: dış giriş iki aşama arasında açılır; üç konum ayrı ayrı bozulur, dönüş listesinden biri çıkarılır · dilim: DL-6 · test: entegrasyon
- [ ] AC-34 (zorunlu) — İlk aşamanın `before` adımı onaylanmadan yayın `MANUAL_STEP_PENDING` ile durur ve hiçbir şey değişmez; `after` kontrolleri sonuç bildiriminde listelenir; onaylanan adım kaydedilir, yeniden sorulmaz · sabotaj: kapı yalnız uyarıya çevrilir · dilim: DL-4 · test: entegrasyon
- [ ] AC-35 (zorunlu) — Okunamayan, alanı eksik ya da tanınmayan değerli not `unsafe` ve elle adımlı sayılır · sabotaj: hatalı not atlanır · dilim: DL-2 · test: birim
- [ ] AC-36 (zorunlu) — Yayın emri yalnız `canli-yayin` ortamında, `main`'den ve listedeki kişinin onayıyla üretilir; onaylayan hesap ajan çalışan hiçbir makinede açık değildir (sahip yazılı bildirir, dilim bununla başlar) · sabotaj: listede olmayan hesapla ve başka daldan onay denenir, ikisi de reddedilmelidir · dilim: DL-7 · test: canlı tur
- [ ] AC-37 (zorunlu) — Elle adımı olmayan sürümde sahip GitHub'da tek onay verir, sunucu 10 dakika içinde planı kurup uygular · sabotaj: aynı emir ikinci kez verilir, sunucu reddetmelidir · dilim: DL-7 · test: canlı tur
- [ ] AC-38 (zorunlu) — Akşam yayını yalnız ayardaki saat aralığında başlar; sürüm zaten canlıysa hiçbir şey yapmaz; GitHub geç tetiklerse aralık dışında başlamaz · sabotaj: aralık denetimi kaldırılır; saat dilimi UTC sayılır · dilim: DL-8 · test: birim
- [ ] AC-39 (zorunlu) — `auto` kip şu durumlarda yayınlamaz ve nedenini bildirir: `allowAuto` kapalı, bekleyen elle adım, `unsafe` yayın, 7 günden eski sunucu dışı alındı, art arda iki başarısız yayın · sabotaj: beş koşul tek tek kaldırılır · dilim: DL-8 · test: birim
- [ ] AC-40 (zorunlu) — Şu yolları değiştiren PR geçerli not taşımazsa denetim kırmızıdır: `services/*/src/*.Domain/**`, `*.Persistence/**`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/**`, ortak kütüphaneler, `appsettings.json`, `ocelot.json`, katalog yükleyici, izin bildirimi, `scripts/golive/**`, `post-deploy-steps.md`. Servis sözleşmesi dar ölçüyle girer: `services/*/src/*.Api/**` ve `*.API/**` altındaki `Controllers`, `Contract(s)`, `Models`, `Features`, `InternalAccess` klasörlerinde **var olan bir satır değişir ya da silinirse**, ya da oraya ekleme yapan PR başka bir servisin `src` kodunu da değiştirirse not istenir; tek servise yalnız ekleme not istemez. Elle adım yoksa not bunu açıkça söyler · sabotaj: yol listesinden her biri tek tek çıkarılır; silinen satır ekleme sayılır; yalnız ekleme yapan PR kırmızı olur · dilim: DL-2 · test: birim
- [ ] AC-41 (zorunlu) — Otomatiğe geçiş en az 14 gün ve art arda 5 başarılı sahip yayınından sonra, sahibin yazılı kararıyla yapılır; ilk otomatik akşam izlenir · sabotaj: o akşam bilerek elle adımlı not konur, sürüm yayınlanmamalıdır · dilim: DL-8 · test: canlı tur
- [ ] AC-42 (zorunlu) — Son başarılı geri yükleme denemesi 35 günden eskiyse `auto` yayın durur, 28. günde hatırlatma gider · sabotaj: deneme tarihi okunmaz · dilim: DL-8 · test: birim
- [ ] AC-43 (zorunlu) — Site yanıt vermezse ya da akşam bildirimi gelmezse sahip sunucunun **dışından** uyarılır · sabotaj: sunucudaki bildirim kapatılır, uyarı yine gelmelidir · dilim: DL-8 · test: canlı tur
- [ ] AC-44 (zorunlu) — Felaket kılavuzu boş bir makinede baştan sona uygulanır: paket ve sunucu dışı yedekle sistem ayağa kalkar; süre ve kaybedilen veri aralığı özel kayda yazılır · sabotaj: kılavuzdan bir adım çıkarılınca prova takılmalıdır · dilim: DL-8 · test: canlı tur
- [ ] AC-45 (zorunlu) — Planı olmayan yayın `PLAN_REQUIRED`, süresi geçmiş ya da girdisi değişmiş planla başlatılan yayın `PLAN_STALE` ile durur; kısayol planı gösterir ve tek onay ister; yalnız kısayol grubundaki hesap başlatabilir, günlük kimin başlattığını yazar · sabotaj: plan özeti karşılaştırılmaz; plansız çağrı kabul edilir; grup denetimi kaldırılır · dilim: DL-4 · test: entegrasyon
- [ ] AC-46 (zorunlu) — Bakımda yalnız dış giriş bakım sayfası (503) verir; Web, Gateway ve servisler iç adresten yoklanır; bitince ve her geri dönüşte site bağlantıları ile sertifika bağları yayından öncekiyle aynıdır · sabotaj: bakım uygulamanın kendisi kapatılarak yapılır; bağlantı geri konmaz · dilim: DL-4 · test: entegrasyon
- [ ] AC-47 (zorunlu) — Kapsamdaki notların aşamaları tek sırada birleşir; iki not ters sıra ya da bir servis için farklı grup isterse `STAGE_CONFLICT` ile plan çıkmaz ve hangi notların çeliştiği yazılır · sabotaj: çelişkide ilk not kazanır · dilim: DL-2 · test: birim
- [ ] AC-48 (zorunlu) — Dönüş güvenliği yalnız **kapsamdaki** servislere değen aşamalardan hesaplanır: plan her servis için canlı commit'i ile hedef arasındaki **bütün** notları okur; o servise değen bir aşama `unsafe` ise ya da ona değen, not gereken bir değişiklik notsuzsa yayın `unsafe` olur; yalnız kapsam dışı servise değen `unsafe` aşama yayını `unsafe` yapmaz, planda bilgi olarak yazar · sabotaj: yalnız hedef sürümün notu okunur; notsuz değişiklik `safe` sayılır; kapsam dışı aşama da hesaba katılır · dilim: DL-2 · test: birim
- [ ] AC-49 (zorunlu) — Kapsamdaki servisin bulunduğu ya da ondan önceki bir aşamada kapsam **dışı** bir servis varsa ve onun canlı sürümü notu içermiyorsa (bilinmiyorsa içermiyor sayılır) plan `PREREQUISITE_NOT_LIVE` ile durur ve eksik servisi yazar · sabotaj: aynı aşamadaki kapsam dışı servis yok sayılır; önceki aşamadaki yok sayılır; bilinmeyen sürüm içeriyor sayılır · dilim: DL-2 · test: birim
- [ ] AC-50 (zorunlu) — Belge kökü ayarı olan serviste kök açıkça yazılı, geçici klasörün dışında ve yedek ayarındaki belge köküyle aynı değilse plan çıkmaz · sabotaj: üç koşul tek tek kapatılır · dilim: DL-1 · test: birim
- [ ] AC-51 (zorunlu) — Kapsamdaki notların istediği her ayar adı sunucuda aranır; eksikse plan adı yazar ve durur, bulunan ayarın değerini hiçbir yere yazmaz · sabotaj: eksik ayar uyarıya çevrilir; bulunan değer plana yazılır · dilim: DL-2 · test: birim
- [ ] AC-52 (zorunlu) — Yayın aracı da imzalı pakettedir; her kurulumdan önce imzayı **kişi, aracın dışında**, GitHub'ın doğrulama komutuyla denetler ve özeti kaydeder. Araç bu özetle tutmuyorsa ya da yayın hesabı araç klasörüne yazabiliyorsa yeni plan ve yayın durur; `Resume-Release` ve `Undo-Release` sürer, uyuşmazlığı bildirir · sabotaj: araç dosyasının bir baytı değiştirilir; klasöre yazma izni verilir; uyuşmazlık `Resume-Release`'i de durdurur · dilim: DL-5 · test: entegrasyon
- [ ] AC-53 (zorunlu) — Sitenin yolu ancak havuz durduktan ve eski sürecin bittiği ölçüldükten sonra çevrilir; süreç 60 saniyede bitmezse site çevrilmez ve AC-26'daki `safe` / `unsafe` ayrımı uygulanır · sabotaj: süreç ölçümü kaldırılır, iki sürüm birlikte çalışır; başlamış `unsafe` geri döner · dilim: DL-4 · test: entegrasyon
- [ ] AC-54 (zorunlu) — `unsafe` yayının yedeği her zaman `offline`'dır; `offline` yedek dış giriş bakıma alındıktan ve yazan servisler durduktan **sonra** başlar; bakımdan sonra yazılan test kaydı yedeğin ardında kalmaz · sabotaj: yedek bakımdan önceye alınır; `unsafe` yayın `online` yedekle başlar · dilim: DL-4 · test: entegrasyon
- [ ] AC-55 (zorunlu) — Canlı siteler küçük gruplarla geçer; Platform ile Auth aynı gruptadır; ilk yayılmada bütün gruplar `rolloutPackage`'taki **aynı paketten** çıkar, başka paketle plan çıkmaz. Onarım planı bu kuralın dışındadır; onarım yeni paketle yapıldıysa kalan gruplar da o pakete geçer, çıkmış gruplar için iki paket arasındaki notlar okunur ve biri çıkmış bir servisi önce istiyorsa plan AC-49 ile durur. Bir sonraki grubun planı ancak önceki grup `Succeeded` olduktan ve `after` kontrolleri onaylandıktan sonra çıkar; her grubun kesintisi özel kayda yazılır · sabotaj: onaysız `after` kontrolüyle sonraki grup planı istenir; ikinci grup onarımsız daha yeni paketle istenir; onarımdan sonra aradaki notta istenen çıkmış servis eski bırakılır; üçünde de plan çıkmamalıdır · dilim: DL-6 · test: canlı tur
- [ ] AC-56 (zorunlu) — İmzası, özeti ya da ortamı tutmayan, 24 saati geçmiş ya da numarası işlenmiş yayın emri reddedilir · sabotaj: dört koşul tek tek kaldırılır · dilim: DL-7 · test: birim
- [ ] AC-57 (zorunlu) — İki aşama arasındaki elle adımda yayın bakımda bekler; `Confirm-ReleaseStep` ile sürer; 10 dakikada onay gelmezse `safe` yayın geri döner, `unsafe` yayın `NeedsOperator` olur · sabotaj: süre dolunca onay gelmiş sayılır · dilim: DL-5 · test: entegrasyon
- [ ] AC-58 (zorunlu) — Sunucuda sitesi olmayan servis ve ayarda `knownDown` işaretli servis (onarım kipiyle seçilmedikçe) kapsam dışı kalır, planı durdurmaz, planda ve bildirimde adıyla ve nedeniyle yazar; işaretsiz sağlıksız servis kapsamdaysa plan durur · sabotaj: atlanan servis bildirilmez; işaretsiz sağlıksız servis de atlanır · dilim: DL-1 · test: birim
- [ ] AC-59 (zorunlu) — Onarım kipinde servisi kısayol grubundaki kişi adıyla seçer; seçilen servisin **başlangıç** sağlığı aranmaz, **bitiş** sağlığı AC-23 ölçüsüyle aranır; `knownDown` servis de yalnız böyle onarılır. Bitiş yoklaması geçmezse `safe` onarım önceki klasöre döner, onun sağlığı aranmaz, bildirim "onarılamadı" der; `unsafe` onarım AC-27'ye uyar. `NeedsOperator`'da `Confirm-ReleaseStep` yalnız onarım planının `before` adımını kaydeder · sabotaj: bitiş yoklaması da atlanır; seçilmeyen sağlıksız servis de kabul edilir; `knownDown` servis yine atlanır; `NeedsOperator`'da onarım dışı planın adımı da kaydedilir · dilim: DL-5 · test: entegrasyon
- [ ] AC-60 (zorunlu) — `Clear-ReleaseHold` bütün siteleri iç adresten yoklar, çalışan sürümlerini listeler; dış giriş ancak yoklama geçince **ve** kişi onaylayınca açılır, durum `Idle` olur; biri eksikse kilit kalır. `knownDown` ve `none` servis engel olmaz, adıyla listelenir. `NeedsOperator`'da başlayan onarım dış girişi kendisi açmaz · sabotaj: yoklama sonucu okunmaz; onay sorulmadan açılır; onarım yayını dış girişi açar · dilim: DL-5 · test: entegrasyon
- [ ] AC-61 (zorunlu) — `offline` yedek biter bitmez, geçiş başlamadan, durdurulan kapsam **dışı** servisler eski sürümle açılır ve yoklanır; önceden sağlıklı biri geçmezse geçiş başlamaz, kapsamdakiler de eski sürümle açılır, dış giriş kapalı, durum `NeedsOperator` olur · sabotaj: servisler yayın sonuna kadar kapalı kalır; yoklama sonucu okunmaz · dilim: DL-4 · test: entegrasyon
- [ ] AC-62 (zorunlu) — Ön denetim, yedeklenecek Mongo sunucularına o an bağlı olup katalogda olmayan uygulamayı bulur ve plan özetine ve bildirime adıyla yazar · sabotaj: test uygulaması bağlıyken bağlantı listesi okunmaz · dilim: DL-3 · test: entegrasyon
- [ ] AC-63 (zorunlu) — Canlı commit'i `unknown` olan, `history[]`'de bulunmayan ya da `endCommit`'ten eski olan servisin eski geçmişi yerine başlangıç notundaki **kendi** satırı geçer, `endCommit`'ten sonraki notlar da okunur; satırı olmayan servis `unsafe` sayılır; `endCommit` not denetimini main'e getiren birleştirme değilse ya da notta canlı commit alanı varsa denetim kırmızıdır; notu yazan ile onaylayan farklı **kişidir** (hesap değil: `approvers.tsv` kişi kodu): sahip onaylar, sahip yazdıysa başka bir yüksek risk yetkilisi ikinci göz olarak onaylar, içerik kararı yine sahibindir · sabotaj: aynı kişinin ikinci hesabı onaylar; bilinmeyen commit `safe` sayılır; bir servisin satırı ötekine uygulanır; `endCommit` bir sonraki birleştirmeye kaydırılır · dilim: DL-2 · test: birim
- [ ] AC-64 (zorunlu) — Planlı yayın yalnız 22.00–23.30 arasında ve bitişe en az 30 dakika kala başlar; kesinti en çok 30 dakikadır (ikisi de `window` ayarında): süre dolmadan, son ölçülen dönüş süresi (ölçüm yoksa 10 dakika) kadar önce `safe` ya da başlamamış `unsafe` yayın geri dönüşe, başlamış `unsafe` yayın müdahaleye geçer. Onarım ve `Undo-Release` saat aralığını beklemez (AC-67) · sabotaj: saat denetimi kaldırılır; süre sayacı okunmaz; yedek süreyi doldurur, yayın yine de geçişe başlar; saat dilimi UTC sayılır · dilim: DL-4 · test: entegrasyon
- [ ] AC-65 (zorunlu) — Başlangıç notunun ilk aşaması yalnız deneme servisini içerir ve başka hiçbir aşamaya bağlı değildir; "yeni sürümü eski Platform ve eski Auth ile çalışır" sözünün yazılı onayı (onaylayan AC-63'teki kişidir) ve bu sözü gösteren test ya da deneme kaydının bağı yoksa not geçersizdir · sabotaj: kayıt bağı silinir; yazan kendi sözünü onaylar; deneme servisi ikinci aşamaya konur; ilk aşamaya başka servis eklenir; onay satırı silinir · dilim: DL-2 · test: birim
- [ ] AC-66 (zorunlu) — Başlangıç notu her aşamadan sonraki ara durumu `interimOk` ile yazar; MDM ile Web, Platform ile Auth aynı aşamadadır. `interimOk: hayır` olan aşamada yayın bitemez: plan sonraki aşamayı kapsamıyorsa `INTERIM_STATE_NOT_OK` ile durur, kapsıyorsa plan ikisini tek geçiş olarak yazar (geçişi AC-33'tedir) · sabotaj: `interimOk` okunmaz; MDM ile Web ayrı aşamaya konur · dilim: DL-2 · test: birim
- [ ] AC-67 (zorunlu) — Dış giriş açıkken saat aralığı dışında istenen onarım ya da `Undo-Release`, beklenen kesintiyi dakika olarak yazar (ölçüm yoksa "ölçülmedi") ve olağan onaydan ayrı ikinci bir onay ister; onay gelmezse hiçbir şey değişmez · sabotaj: ikinci onay sorulmaz; kesinti yazılmaz · dilim: DL-5 · test: entegrasyon
- [ ] AC-68 (zorunlu) — `scripts/release/`, `execution/release/yayin-notlari/` ve bekçi testi (`CiServiceTestsGuardTests.cs`) `.github/CODEOWNERS`'ta kod sahibi incelemesine bağlıdır; `release-tool-tests.yml` bekçinin adlı listesine kendi kurallarıyla DL-1'de girer (`release-package.yml` ve istisnaları DL-2'dedir, AC-12) · sabotaj: üç yol CODEOWNERS'tan tek tek çıkarılır; akış adlı listeden silinir · dilim: DL-1 · test: birim

## 6. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | süreç adımı | plan | ölçütler | bağımlı | kanıt | ajan süresi (tahmin) |
|---|---|---|---|---|---|---|---|---|
| DL-1 | çekirdek: katalog, paketleme, ön denetim, plan, bir servisle kuru çalışma; araç testi akışının bekçi kaydı ve CODEOWNERS yolları | Sözleşme, Acceptance Criteria, K-hassas-veri. Hassas veri | teknik | plan satırı yok | 1–8, 28, 50, 58, 68 | bağımsız | otomatik test + canlı kuru çalışma | 3–4 saat |
| DL-2 | imzalı paket, sunucunun çekmesi, yayın notu ve not denetimi | Sözleşme, Acceptance Criteria, K-dis-sistem. Dış sistem | teknik | plan satırı yok | 9–13, 35, 40, 47–49, 51, 63, 65, 66 | DL-1 | otomatik test | 4–6 saat |
| DL-3 | yedek, sunucu dışı kopya, geri yükleme denemesi, bildirim | Sözleşme, Acceptance Criteria, K-hassas-veri. Hassas veri, K-gozlem. Gözlem ve bildirim | teknik | plan satırı yok | 14–21, 29, 62 | DL-1 | otomatik test + bir gerçek deneme | 3–5 saat |
| DL-4 | tek servis: kısayol, bakım, geçiş, geri dönüş | Sözleşme, Acceptance Criteria, K-durum-akisi. Durum akışı, K-zaman. Zaman | teknik | plan satırı yok | 22–24, 27, 30, 34, 45, 46, 53, 54, 61, 64 | DL-2, DL-3 | otomatik test | 4–6 saat |
| DL-5 | kesintiden toparlanma, onarım, müdahale, aşama arası elle adım, tek serviste canlı tur | Sözleşme, Acceptance Criteria, K-durum-akisi. Durum akışı | teknik | plan satırı yok | 25, 26, 31, 52, 57, 59, 60, 67 | DL-4 | otomatik test + canlı ileri ve geri | 4–5 saat |
| DL-6 | sitelere küçük gruplarla yayılma | Sözleşme, Acceptance Criteria, K-durum-akisi. Durum akışı | teknik | plan satırı yok | 32, 33, 55 | DL-5 | otomatik test + grup başına canlı yayın | 2–3 saat |
| DL-7 | GitHub'dan yayın emri ve ortam onayı | Sözleşme, Acceptance Criteria, K-dis-sistem. Dış sistem | teknik | plan satırı yok | 36, 37, 56 | DL-6 ve onaylayan hesap koşulu | otomatik test + canlı yayın | 2–3 saat |
| DL-8 | akşam otomatik yayını ve güvenceleri: deneme kapısı, dışarıdan izleme, felaket provası | Sözleşme, Acceptance Criteria, K-zaman. Zaman, K-gozlem. Gözlem ve bildirim | teknik | plan satırı yok | 38, 39, 41–44 | DL-7 | otomatik test + prova + ilk akşam | 3–5 saat |

Süreye kod, test, sabotaj ve CI turları girer; insan onayı, bağımsız inceleme ve canlı turdaki bekleme girmez. DL-2 ile DL-3 aynı anda yürüyebilir. DL-5 kabul edilmeden canlıda hiçbir site çevrilmez. DL-8'de izleme ve prova önce yapılır; otomatik kip iki haftalık sahip yayınından sonra, en son açılır (AC-41).

## 7. Açık kararlar

Açık karar yoktur. Sahibin beş kararı (1–5) 2026-12-29'da verildi ve işlendi: Kapsam, AC-12, AC-27, AC-40, AC-45, AC-54, AC-64. Yayın notu denetimi `main` için zorunlu denetim olur; bu depo ayarını sahip, denetim main'e girdikten **sonra** açar.

## K-zaman. Zaman

| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Hangi saat dilimi? | sunucu ayarındaki ad; varsayılan Europe/Istanbul. Kayıt UTC, bildirim yerel saat | 38, 64 | DL-4 |
| Gün sınırı ve geç tetikleme? | aralık dışında başlanmaz, ertesi akşama kalır; başlayan yayın aralık bitse de tamamlanır | 38 | DL-8 |
| Elle yayın saat aralığını bekler mi? | evet: 22.00–23.30; onarım ve `Undo-Release` beklemez, site açıksa ikinci onay ister | 64, 67 | DL-4 |
| Tatil? | durdurma dosyası konur; takvim bağlanmaz | 30 | DL-4 |

## K-gozlem. Gözlem ve bildirim

| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| İlişki kimliği? | sürüm adı; plan, günlük, yedek ve bildirim aynı adı taşır | 29 | DL-3 |
| Kime, ne zaman? | sunucu ayarındaki alıcılara: başarılı, durdu, geri döndü, müdahale gerekiyor | 29 | DL-3 |
| Ne yazar? | sürüm, sonuç, durduğu adım, atlanan servisler, ölçülmeyen sağlık, yapılacak tek iş | 24, 58 | DL-4 |
| Sessizlik nasıl anlaşılır? | akşam sonuç bildirimi gelmezse dışarıdan uyarı gelir | 43 | DL-8 |

## K-hassas-veri. Hassas veri

| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| Veri sınıfı? | yedek kişisel ve ticari veri içerir; depoya, CI'a ve GitHub'a **hiç** gitmez | 6 | DL-1 |
| Sır nerede? | yayın hesabının Windows korumalı deposunda; ayar dosyası yalnız adını tutar | 6, 13 | DL-1 |
| Sunucu dışı kopya? | şifreli olarak "sunucu dışı güvenli yer"de; yeri ve koruması özel kayıtta yazar | 19 | DL-3 |
| Deneme verisi? | yalıtılmış sunucuda, iş bitince silinir; geliştirme ortamına yüklenmez | 21 | DL-3 |

## K-durum-akisi. Durum akışı

| Durum | `Invoke-Release` | `Resume-Release` (açılışta) | `Undo-Release` | `Confirm-ReleaseStep` | Dilim |
|---|---|---|---|---|---|
| `Idle`, `Succeeded`, `RolledBack` | güncel planla başlar | değişiklik yok | son yayın `safe` ise önceki sürüme döner; değilse ya da önceki yoksa reddeder | ilk `before` adımını ya da bekleyen `after` kontrolünü kaydeder; yoksa reddeder | DL-4 |
| `Preparing` (adım 1–5) | reddeder | yarım klasörü atar, durdurulan servisi ve dış girişi eski sürümle açar → `Idle` | reddeder | reddeder | DL-5 |
| `Switching`, `Verifying` (adım 6–7) | reddeder | `safe` ya da başlamamış `unsafe` → `RollingBack`; başlamış `unsafe` → `NeedsOperator` | reddeder | reddeder | DL-5 |
| `WaitingForStep` (aşama arası) | reddeder | `safe` → `RollingBack`; `unsafe` → `NeedsOperator` | reddeder | sonraki aşama başlar | DL-5 |
| `RollingBack` (adım 8) | reddeder | kaldığı siteden sürer | reddeder | reddeder | DL-4 |
| `NeedsOperator` | yalnız onarım planıyla başlar | değişiklik yok, bildirim yinelenir | reddeder; önce kişi `Clear-ReleaseHold` der | yalnız onarım planının `before` adımını kaydeder; başkasını reddeder | DL-5 |

`Clear-ReleaseHold` yalnız `NeedsOperator`'da çalışır: bütün siteleri yoklar, çalışan sürümleri listeler. Yoklama geçer **ve** kişi onaylarsa sürümler günlüğe yazılır, dış giriş açılır, durum `Idle` olur; yoksa hiçbir şey açılmaz. Servis hâlâ bozuksa yol onarım yayınıdır.
`NeedsOperator`'da başlayan onarım, sonucu ne olursa olsun (yarıda kalıp `Resume-Release` ile toparlansa da) `NeedsOperator`'da biter; dış girişi yalnız `Clear-ReleaseHold` açar.

## K-dis-sistem. Dış sistem

| Soru | Cevap | AC | Dilim |
|---|---|---|---|
| GitHub kesintisi? | 30 saniye zaman aşımı, üç deneme, sonra vazgeçer; çalışan sürüm etkilenmez | 13 | DL-2 |
| Yarım inen paket? | geçici ada iner, özet tutunca adını alır | 10 | DL-2 |
| Sahte ortam? | testler yerel dosya kaynağı ve test imzası kullanır; test imzası canlı ayarla kabul edilmez | 10 | DL-2 |
| Emir ulaşmazsa? | yayın başlamaz; 24 saat sonra emir düşer | 56 | DL-7 |
