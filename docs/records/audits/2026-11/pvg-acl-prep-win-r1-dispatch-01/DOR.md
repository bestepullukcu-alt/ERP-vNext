# WP-0230-DL12-PREP-WIN-R1 — hazır olma kararı

27 Kasım 2026. **DoR: READY; dağıtım ve kod GO henüz verilmedi.** Bu, asıl INTEGRATED Windows hazırlığına bağlı yeni düzeltme yürütmesidir. Tek etkin kapsam MOD-0230 DL-12 / AC-45'in onaylı Windows test gövdesidir. Asıl kayıt veya eski başarısız producer denemeleri yeniden açılmaz.

Root, ayrı ajanın DRAFT02 prompt ve DoR taslağının tamamını okudu. Tek açık HEAD alanını o anda gerçekten temiz olan6a334303c787406b6a4357f6e4f18cbeea7b769a ile doldurdu; literal kaynaklar ve40 keşif kararı hazırdır. Bu kayıt/kuyruk commit'inden sonra worker yalnız metadata ile normal ff alınacak; promptun ExpectedHEAD'i ölçülen gerçek yeni HEAD'e mekanik bağlanacak. Kendi commit hash'ini kendi dosyasına yazma yoktur. Source-pack/HIGH prompt incelemesi ve normal registered gate ancak bu son bağdan sonra çalışır; READY tek başına dağıtım değildir.

## Yer ve sahiplik

- Worker: C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git; gerçek app-managed .git dosyası.
- Dal: feature/pvg/mod-0230-acl-restore-r1. Ölçülen fork base1d4c46fabbdd89c062ec26261b811eb6378910eb; hazırlık kaydı ve ff sonrası temiz HEAD6a334303c787406b6a4357f6e4f18cbeea7b769a.
- Lane: PVG-AL-DEV-ACL-R1-01 / DEV / testing-agent. İstenen inherited/high; fiilî model/effort bilinmiyor. Planlanan /root/pvg_acl_win_r1_implementation henüz açılmadı.
- Depends on: WP-0230-DL12-PREP-WIN, INTEGRATED. Risk HIGH: sözleşme ve uyum. Tek yazıcı; bağımsız verifier aynı kaynak dondurulduktan sonra ayrı scratch kullanır.
- İnsan kapsam kararı3af4cf4d... ve Codex seçimi9a2fd1c1... mevcut. Yeni sahip, modül/FU/alias veya operasyon yetkisi atanmadı.

## Mandatory DoR (§8.1)

| # | Ölçüt | Durum ve kaynak |
|---|---|---|
| 1 | Canonical kimlik | Tamam: Blueprint/registry ve güncel keşif mevcut MOD-0230'u doğrular. |
| 2 | Sahip ve nesne | Tamam: PVG; yeni iş verisi yok, yalnız özel fixture ACL test gövdesi. |
| 3 | Onaylı paket | Tamam: son0fe3... ready-for-dev/approved; iki Codex UYGUN ve gerçek1d4/deferred check0. İnsan main merge adımı bekler. |
| 4 | Domain sınırı | Tamam: tek PVG testi; başka domain, Gateway/Web/CI/ortak helper yazımı yok. |
| 5 | Sözleşmeler | Tamam: dört final metadata; binary Access snapshot, tam DACL, yönlü AI, tek gerçek assertion bloğu/dört vektör. |
| 6 | Bağımlılıklar | Tamam: asıl PREP-WIN INTEGRATED; waiver yok. Gelecek M′ ve bu işin GREEN'i kendi dispatch önkoşulu değildir. |
| 7 | Yollar | Tamam: yalnız PvgServiceApiHostTests.cs içindeki isimli metodun Windows gövdesi; diğer metot/using/helper/fixture/scanner/Unix korunur. |
| 8 | Yer ve base | Tamam: yukarıdaki gerçek managed W/dal/fork base/temiz hazırlık HEAD'i ölçüldü; son metadata ff'si prompta ölçülerek bağlanacak. |
| 9 | Kirli envanter | Tamam: W6a334 temiz; başka WIP taşınmıyor. Başlangıçta tekrar karşılaştırma zorunlu. |
| 10 | Prompt profili | Tamam: testing-agent / sınırlı ürün / xUnit; inherited/high. |
| 11 | Contract akışı | Tamam: gerçek deny/scanner/restore/erişim/cleanup; sentetik vektörler bunların yerine geçmez. |
| 12 | Kabul/test planı | Tamam: hedef1/full456/35Mongo; aynı SHA'da ayrı verifier8 tek kusurlu mutant ve restore GREEN çiftleri. |
| 13 | Persistence | Tamam: yeni persistence yok; mevcut gerçek Mongo replica-set/transaction/tenant izolasyonu tam süitte korunur. |
| 14 | Güvenlik/audit/kanıt | Tamam: Access-only/current SID/private fixture; yeni yazma komutu/grant yok. Teknik E2, gerekli DL12 E4 yerine geçmez. |
| 15 | Paralel güvenlik | Tamam: tek ürün yazıcısı; author freeze sonrası ayrı verifier. Ortak port/süreç/veri veya cache içeriğine yazım yok. |
| 16 | Risk | Tamam: HIGH; bağımsız prompt ve normal registered kapı koddan önce zorunlu. |
| 17 | Koşullu kapılar | Tamam: araç byte/profile/cache/boş süreç-listener receipt'i mevcut. Runtime uyumu ve testler ölçülecek çıktıdır; eksikte STOP, kurulum yok. |
| 18 | Entry point/§17.4 | Tamam: testing-agent, akış/AC/proje, tenant/soft-delete regresyonu ve persistence/security sınırı promptta açık. |
| 19 | Paste-ready blok | Tamam: Root o anda ölçülen6a334 HEAD'li tek bloğu hazırladı; yeni metadata ff sonrası yalnız gerçek ExpectedHEAD güncellenir ve ancak sonra pack/review/gate çalışır. |

## Sabit kaynaklar ve keşif

Pack0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9; domainb36529bae0057f9a7324004fb5e9c9ce91d154c3054222733337134ad904ce0a; PLAN73e7478aa074d299ef77643e777c828162592b130f0a7e3160256fa38aeb06f7; SOURCES74493aa84fc86976b4b612cc47b88a76f18dc857100189a6dbfea7f7c9c3a205. Root bunların W ve CT HEAD'lerinde aynı Git-LF baytlarını ölçtü. İsimli testin başlangıç kaynağı816eb80a...; yer1850, Windows1858–1912, Unix ve outer cleanup değişmez.

Keşif report@6a334303c787406b6a4357f6e4f18cbeea7b769a; measured snapshot1d4. Footer9227163dfe748e294908b9a9ed53008a3820ad634d370549f0b403a8a63c3a17, full-file53b7e7cd...;40 bulgu/4 görünürlük sınırı ve40 karar promptta. HR4 kapsam dışıdır. Yerel ref/source drift ölçümde yoktur; bu kayıtlar uzak veya commit edilmemiş bütün işleri görme iddiası taşımaz. Ortak/per-worktree FETCH_HEAD farkı README'de kaynakla ayrılmıştır.

## Ölçüm bütçesi ve araçlar

Portable SDK8.0.428 exeSHA d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2; native pwshSHA2a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233; mevcut mongod65378304B/SHA4c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003. Tam yollar/literal argv/env promptta. Read-only ENV receipt7c0a98c3... gerçek dosya/x64/genuine profile ve cache mevcudiyetini ölçtü; runtime/restore garantisi değildir.

Özel kök V/acl-win-r1-01, şu an yok. TEMP/TMP/CLI home/HTTP cache/scratch/results burada yeni oluşturulur; genuine USERPROFILE/HOME/Local/Roaming/SystemRoot korunur. Offline empty-feed/config ve mevcut cache kullanılır; NuGetAudit kapalı, additional/fallback sources boş. First-run certificate/global-tools false, workload notify kapalı ve cache last-access yazımı kapalıdır. Global cert/config/feed/cache değişikliği veya kurulum/indirme yok. Derleme W'nin normal bin/obj altında, kaynağa bağlı taze DLL'dir.

Author yalnız mevcut API Tests csproj için version/restore/build, düzeltilmiş named hedef1 ve unfiltered full456/35Mongo koşar; her normal TRX test0/known_failures pvg-api0 ve0fail/0skip ister. Önceden commit edilmiş PREPARATION-RAW.zip439bac... içindeki bf959e... source-pins entry'si gerçek referans456 benzersiz displayname ve35Mongo listesidir; yeni repo JSON veya eski209/395 ikamesi yoktur. Classifier55abd9.../TSV5a1a02.../items989a91... değişmez ve source-pack girdisidir.

Author izinli tek dosyayı normal localcommit ile teslim eder; bağımsız doğrulama bekler. Ayrı verifier aynı SHA'da sekiz ayrı derlenen mutant için named intended assertion/test1/known1 hamlarını ve her restore sonrası fresh compile/named GREEN/test0/known0 çiftini ölçer. Full süit her mutantta tekrar edilmez. Yanlış assertion, setup/build/start/eksik binary/skip/exit2-3 veya cleanup belirsizliği STOP'tur. Owner/group/SACL/shared ACL,27017 ve yabancı PID değişmez. Failed kayıtlar korunur.

## Teslim ve kalan kapılar

R1 çıktısı teknik E2 entegrasyonu destekler; `required_evidence_source` mevcut pack DL12 satırı3296/E4'tür. E2 ile ACCEPTED/Done yoktur. Unix final CI, gerçek M′/tree ve ayrı üç literal P′/altı producer RED/runtime daha sonraki kendi kapılarıdır. R4 BLOCKED, DL12 IN_PROGRESS, eski altı ACCEPTED ve producer temsil boşluğu korunur.

Yeni READY satırı yalnız bu onaylı düzeltmeye aittir. Son ff/HEAD/source karşılaştırması, normal require --queue pvg --in-force, source-pack, author-ayrı HIGH prompt kaydı, normal registered check --review0 ve ayrı Root GO henüz koşmadı. Ürün, SDK/test/native/Mongo/HTTP/runtime başlamadı; push/PR/main merge/yayın izni yoktur.
