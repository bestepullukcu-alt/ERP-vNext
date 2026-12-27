# ACL Windows test yöntemi — hazırlık planı 01

26 Kasım 2026. İstenen inherited/high, fiilî model/effort unknown. **Yalnız kaynaklara bağlı hazırlık planıdır; formal inceleme, dispatch, runtime veya GREEN/RED sonucu değildir.** Mevcut formal provider/seçim koşulu ve normal kapılar ayrıca tamamlanacaktır.

Bu iş, sıradan ürün-test düzeltmesidir; S-86 Collect değildir. Test işçisi mevcut SDK ve gerçek, gizli olmayan OS ortam değerlerini koruyan normal alt süreç ortamını kullanabilir. TEMP/TMP ve DOTNET_CLI_HOME gibi test alanları özel olmalı; global env/config değişmemeli, üretim sırları taşınmamalıdır. R3'ün Environment.Clear/private USERPROFILE ve native preSDK protokolü kör kopyalanmaz; yeni producer/helper yazılmaz. İlerideki S-86 yeni P/M′ koşusu kendi mevcut native preSDK denetimini aynen koruyacaktır.

Kaynak pinleri, 456 referans kimliği ve 35 Mongo kimliği `ACL-WINDOWS-TEST-METHOD-PLAN-01.source-pins.json` içindedir; SHA256 `bf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d`. Aşağıdaki komutlar gelecekteki incelemeye girdi olan komut şekilleridir; hiçbiri çalıştırılmadı.

## 1. Gerçek kaynak ve normal test ortamı

Yeni CT tabanı C ve onaylı tek Windows metot düzeltmesi, gerçek managed temiz worker/scratch'ta ölçülür. Başlangıçta gerçek HEAD/tree/status, izinli kaynak yolu ve tüm diğer kaynakların korunumu kaydedilir. Aday commit henüz oluşmamışsa C + exact aday source/diff/hash bağı kullanılır; var olmayan commit'e test sonucu yazılmaz. Normal final commit oluşunca tree/bayt eşliği yeniden bağlanır. R4 başarısız M3/out/private/TRX tekrar kullanılmaz veya çalıştırılmaz.

Güncel root testi 1525–1572, CallerFilePath'ten kendi gerçek worktree kökünü bulur ve `.git` dosyasını da kabul eder. Bu nedenle gerçek managed worktree'nin kendi `.git` dosyası yeterlidir. GIT_DIR/GIT_WORK_TREE/GIT_INDEX_FILE, sahte index, archive'a .git benzetmesi, alternates/read-tree/update-ref sarmalı veya guard değişikliği önerilmez. Mutant scratch her vakada gerçek C tabanından başlar; yalnız bilinen tek mutasyon kirli olur, base ve dirty diff birlikte kaydedilir. Mutasyon commit edilmez.

Önceden mevcut SDK8.0.428/pwsh7.6.9 dosya pinleri ve offline cache, lokal tam yollar ve fresh build/test/private çıktı alanları ölçülür. SDK restore yalnız onaylı mevcut cache + boş kaynak/config ile, audit kapalı ve ağdan paket indirmeden yapılır; eksik cache STOP. Mevcut Mongo dosyası için Root'un byte-only kaydı 26a640...; binary SHA2564c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003,65378304 bayt. Bu kaydı mongod sürüm/başlatma/uyumluluk başarısı diye sunmayın. Gerçek başlangıçta aynı binary yeniden pinlenir; kurulmaz veya indirilmez.

## 2. Bir hedef + bir tam API süiti

Proje yalnız `services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj`; solution, Web veya RegPvBase süiti eklenmez. Temiz yeni derleme ve gerçek test DLL hash/zamanı, source C/adayı ve TRX storage yoluyla bağlanır. Mevcut SDK için dar komut şekli: `dotnet build <bu csproj> -c Debug --no-restore --disable-build-servers -p:UseSharedCompilation=false`; her gerekli fresh compile exit0 olmadan test sonucu değerlendirilmez.

Önce hedef bir kez: `dotnet test <bu csproj> -c Debug --no-build --no-restore --disable-build-servers --filter FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory --logger trx;LogFileName=acl-target.trx --results-directory <yeni özel dizin>`. Sonra aynı değişmeyen adayın tam API süiti bir kez, **--filter olmadan**, ayrı `api-full.trx` çıktısıyla. Argümanlar dizi olarak verilir; shell'de `;` ayırıcıya dönüşmez.

Hedef tek kimlik/Passed/0skip; tam süit **456 aynı test/teori kimliği,456Passed/0Failed/0skip** ister. Bu sayı, eb794780... CI referansındaki gerçek456 kimliğinden gelir; gelecekteki yeni sonucun yerine geçmez. Yalnız metot gövdesi değiştiği için keşif sayısı düşürülemez. Eski hazırlığın395 sayısı veya R4'ün filtreli209 sayısı taşınmaz. Beklenmeyen isim/outcome/abort/count farkı STOP'tur.

Tam süitte PvgMongoStoreTests/PvgMongoApiTests/PvgMongoDedicatedTests içindeki **35 gerçek Mongo testi**, iki isimli platform/binary-port güvenlik testi ve ACL hedefi zaten vardır; ikinci bir rutin Mongo süiti açılmaz. Mongo35/source kimlikleri source-pins dosyasında. Normal ve restore edilmiş her GREEN TRX için değişmeyen üretim `python -B scripts/known_failures.py check <actual.trx> --suite pvg-api` exit0 ve ayrıca bütün beklenen Passed/skip/sayı/kimlik kontrolleri gerekir. Check0 tek başına tests passed değildir; log/console yerine gerçek TRX kullanılır.

## 3. Sekiz ayrı derlenen dış negatif

Her satır aynı son aday/hash'in ayrı gerçek scratch'ında tek mutasyondur. Önce mutation diff/hash ve fresh compile0, sonra yalnız ilgili **isimli** test; actual exit1, tek hedef Failed, sıfır skip, beklenen assertion ve stack/source bağı aranır. Eski1900/1901 satır numaraları yeni metotta kör taşınmaz; final source'dan belirlenir. Derleme, binary, başlatma, timeout veya ilgisiz finally hatası hedef RED değildir.

| Hedef | Mutasyon ve kırılması gereken mevcut/yeni anlam |
|---|---|
|1|Windows'a koşulsuz --nounixsocket; Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation içindeki DoesNotContain şartı, mevcut207.|
|2|Unix --nounixsocket dalını düşürme; aynı isimli testte Contains şartı, mevcut208. Windows'ta parametre dalı ölçümüdür, Unix runtime PASS değildir.|
|3|ResolveBinary fully-qualified/existence korumasını kaldırma; Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod içindeki relative/missing ret şartı, mevcut243/246.|
|4|27017/default port guard'ını kaldırma; aynı testte233–236 ret şartları. Gerçek development Mongo'ya bağlantı yapılmaz.|
|5|Windows deny uygulamasını kaldırma; ACL hedefinde gerçek directory UnauthorizedAccessException önkoşulu kırılır.|
|6|Gerçek deny dururken scanner'ı fail-open yapma; directory denial geçer, aynı dizin için scanner exact UnauthorizedAccessException şartı kırılır.|
|7|Restore sonrası özgün olmayan ACE/access-mask bırakma; yeni tam ordered RawAcl/binary eşliği reddeder.|
|8|Restore protected bitini yanlış bırakma; AI0→1 dışındaki control-flag eşliği reddeder.|

1–4 mevcut harness/boundary test anlamını ölçen izinli **scratch** değişiklikleridir;5–8 ACL anlamını ölçer. Scanner/harness değişikliği ürün commit'ine taşınmaz.5 ve6 eski AC-45/5–6 ile ortak hedeflerdir; toplam sekizdir, on değildir.

Her mutantın özgün source'u exact aday baytlarına döndürülüp yeniden fresh compile ve aynı isimli hedef GREEN'i alınır; tam süit her defasında tekrar edilmez. Mutasyonsuz aynı adayın ortak tam-süit GREEN'i ve her vakanın restore edilmiş hedef GREEN'i, RED/hash çiftine açık bağlanır. Normal aday hash'i değişirse önceki çift yeni aday sonucu sayılamaz. Mutant RED TRX'i için de üretim known_failures check sonucu saklanır: beklenen yeni başarısızlık karşılaştırması exit1 olarak raporlanır, GREEN veya ledger muafiyeti diye çevrilmez. Exit2/3 güvenilmez/yetersizdir. Herhangi bir farklı hata hedefi durdurur; sıradaki mutantlara otomatik devam edilmez.

## 4. Mongo, ACL ve kapanış güvenliği

PvgMongoTestHarness43–86 absolute/existing binary ve27017/default port reddini;147–227 kendi random loopback portu, özel data/log ve gerçek replica-set başlatmasını;257–330 kendi Process/start kimliğiyle shutdown/fallback ve özel dizin temizliğini tanımlar.35 Mongo testinde gerçek transaction/replica-set davranışı korunur. Gelecekte ham test çıktısı/özel mongod logu ile own PID/start/image/port/data, loopback ve replica-set/transaction kanıtları bağlanmalıdır; kaynak yorumu veya35 sayısı tek başına çalışan Mongo kanıtı değildir.27017/atanmış servis portları/shared Mongo veya dış süreç kullanılmaz.

Son durumda kaydedilmiş kendi process/portların bitişi, özel data ve pvg-dl3b fixture köklerinin kalkması gerçek ölçülür. Harness'in best-effort Dispose kodu tek başına cleanup kanıtı sayılmaz; ACL geri yükleme ve re-access pozitifleri zorunludur. Yabancı süreç öldürme/port kapatma yok; cleanup arızası raporlanıp STOP olur. İlk hata ve özel ham log/TRX saklanır, secret değerler genel rapora taşınmaz. Finally hatasının önceki assertion'ı maskeleme ihtimali hata halinde açıkça değerlendirilir.

Önceki helper'lar yalnız tarihsel kaynak olarak okunmuştur. normal-real-git-context3f63... gerçek fee7/addfab bağını gösterir; CR'li alternates/read-tree128, longpath ve NameError preflight stop kayıtları runtime başarısı değildir. Eski helper'lardaki GIT override/özel index kodu ve395 assert'i yeni yola taşınmaz. G5/G6 source binding gerçek mutation→freshbuild→named RED→restoreGREEN zinciri için örnektir; eski başarılı ölçüm yeni aday kanıtı değildir.

Bu hazırlık yeni worker scripti/producer/helper üretmedi. Uygulanabilir normal kapılar ve exact yeni kaynak hazır olmadan hiçbir test, SDK, native, mongod, port, CLI query, Git mutation veya ağ eylemi başlatılmadı. Son Unix CI ve yeni S-86 P/M′ altı RED/runtime şartları kendi ayrı akışlarında kalır.
