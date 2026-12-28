---
module: MOD-0230
work_packages: WP-0230-S86-PRODUCER-01
status: decided
decision_date: 2026-11-25
authorization_scope: reviewed-v3-bounded-verification-and-separate-evidence-author
operational_runtime_authorized: false
publication_authorized: false
---

# MOD-0230 — S-86 v3 doğrulama kapsamının insan onayı

CT sohbetinde (`01a1f7d8-bf54-7703-ae91-a8ba29312b0d`) kullanıcı, bağımsız incelenmiş v3 planı için sorulan sınırlı doğrulama sorusuna doğrudan **“onaylıyorum devam et”** yanıtını verdi. Onay bir ek belgenin talimatından ya da işçi beyanından çıkarılmadı. Tarih 25 Kasım 2026 (Asia/Baku); mesajın kesin saati araçla ölçülmedi. Bu kayıt GitHub hesap kimliği veya yeni paket onay satırı iddiası değildir.

## Onaylanan kapsam

Kaynak plan `docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md@db0fe44a996397a34cdebeaa52a362f1d3fe8ec2`, SHA-256 `b4a03299147b5d10124748823347ea420ed1540d3f5deb330a5b5603136db9be`; SOURCES.json SHA-256 `473c5645adde3f3d8de9efb8da90bf6bf6c322900be14c6d635fed37db6f0e66`. Bağımsız son inceleme aynı commit'teki `docs/records/audits/2026-11/pvg-pr460-post-merge-01/FINAL-REVIEW.md`: onaya sunum UYGUN. Dış özgün inceleme SHA-256 `88e02dfa1fd6a5e5cca7f833b083a17c68f4db737e3670cf5c51f2af949fe81a`, Git-LF kopyası `c725b1d8247d6b69dace7b6a693b461f8b06a623d7a1e8e3194cb4121556bc54` (bir CRLF normalizasyonu).

CT paketler ve yönetir; yeni kanıt betiğini ayrı işçi yazar, başka bir doğrulayıcı inceler ve ölçer. Kullanıcının bu açık rol talimatı S-83'ün literal CT yazarlığına göre önceliklidir (AGENTS.md yetkisi kullanıcı talimatını aşmaz). CT ölçütleri, kaynakları ve kabul kararını sahiplenir. Bu, yazanın kendi kanıtını bağımsız kabul etmesine veya dağıtım kapılarını atlamasına izin vermez.

SOP §20.2'nin gerçek **yönetişim** sınıfı kullanılır. `WP-0230-S86-PRODUCER-01` yeni, gerçek ve tek kanıt üreticisi teslimidir; MOD/FU, yeni ürün dilimi veya eski altı terminal işin yeniden dağıtımı değildir. Aynı PVG kayıtlı kuyruğunun CT'si tarafından açılır. Kaynak yetki incelemesi `docs/records/audits/2026-11/pvg-s86-dispatch-01/AUTHORITY-REVIEW.md` ve eşlik eden kanıt JSON'udur. DoR, gerçek require ve normal HIGH prompt kapısı 0 olmadan uygulama işçisi başlatılmaz.

## Bu WP'nin en küçük yazma alanı

Yalnız `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1`. Yeni betik v3 planındaki kaynak/tazelik, süreç kimliği, HTTP anlamı, yapılandırma retleri ve TRX karşılaştırmasını uygular. Yazar yalnız PowerShell ayrıştırma kontrolü yapabilir; servis/Gateway, build/test, port, konteyner ve canlı ölçüm başlatmaz. Betiğin bağımsız incelemesi ve salt offline RED ölçümü, ardından runtime prompt'u ayrı CT doğrulama aşamalarıdır. S-83 RED'in üreticinin kendisi yazılmadan önce var olduğu iddia edilmez: bu WP'nin teslimi üreticidir; beş E3 ve bir E4'ün runtime prompt'u ancak sabit üretici ve gerçek RED'den sonra hazırlanır.

İşçi kendi ayrı dalında yalnız bu dosyayı açık yoluyla stage ederek yerel commit oluşturabilir. CT doğrulanmış işçi commit'ini kendi dalına merge commit ile alır; kaynak ve inceleme/RED bağları korunur. İşçi push/PR açmaz. S-99 CT yerel commit ve main alma yetkisi sürer. Yeni push, PR, main merge, yayın ve dağıtım yetkisi verilmez.

## Sonraki ölçüm sınırı

Kabul hedefi değişmeyen rev22 paketi `d20813b2a4290bc299d29c4c72fbb7c64c095908294213b820533e6fafeafd0b`; ürün kaynağı temiz `M=22d30cc75b75215c6efc3094cebe0ef9c0c470b6`. Fetch sonrası main `82af5c24ac0bf373b5f88963bff1218934d40e5f` yalnız Treasury belgeleri ve ledger ekleri getirir; PVG kaynak/pack/queue ve CT kuralları değişmedi. M'nin CI kanıtı yeni main CI başarısı diye sunulmaz. Üretici commit'i P, temiz ürün kaynağı M olarak etiketlenmez.

Yetki ve yalıtım kontrolleri ile Faz 0 gerçek RED geçerse tek ölçücü, 5000 Gateway / 5011 PVG loopback portlarını tek sahip olarak kullanabilir. Yalnız sentetik veri ve geçici test kimliği, beş E3 ile yalnız salt okunur Options E4 ölçümü kapsamdadır. Her yeni TRX için üretim known_failures.py karşılaştırması ve ayrıca zorunlu test/örnek/skip kontrolleri gerekir. Altı ardıl kabul belgesi ancak gerçek yeterli kanıttan sonra taslaklanır; nihai kuyruk güncellemesi normal kabul kapısına tabidir.

Ürün, test kaynağı, pack/domain, mevcut helper, guard, onay ledger'ı, CI, ocelot, seed/grant, izin veren adapter ve işletim verisi değişmez. Altı tarihsel ACCEPTED satırının durumu ve kaynak kayıtları korunur; S-86 kayıt bağları henüz geçerli sayılmaz. Parent DL12 IN_PROGRESS kalır. Yetki/yalıtım veya anlamlı RED/GREEN kanıtı yoksa durulur; başarısızlıklar saklanır.
