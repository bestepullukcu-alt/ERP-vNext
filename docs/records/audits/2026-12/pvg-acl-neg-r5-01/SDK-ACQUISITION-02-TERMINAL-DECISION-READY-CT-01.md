# SDK02 — dış gözlem koşulu için karar vermeye hazır öneri01

2026-12-04 Asia/Baku. Durum: SAHİP KARARI BEKLENİYOR; onay veya yürütüm kaydı değildir. Root mevcut owner04 onayını yeniden istemiyor. Ayrı teknik yazar altı Source16 taslağını hazırladı; Root yönetim/doğrulama/kayıt yaptı. Ürün kodu yazılmadı; Source16 derlenmedi/çalıştırılmadı.

## Tek karar farkı

Tam teknik öneri: `SDK-ACQUISITION-02-SOURCE16-DRAFT-NOTE-01.md`, Seçilebilir dar terminal koşulu farkı (48–56), tam dosya12257B/SHA b935c4ddb266ed238138d6bfffd582c32512067f0e5f5318af1b40fc843b8cdf. Exact source snapshot `SDK-ACQUISITION-02-SOURCE16-DRAFT-RAW-01.zip` içindedir. Source16 PREPARATION54479B/SHA4af1c4287b6cb054f56afe12e73337504c9a2e455d6ba4c47f49b03d6207db80; status DRAFT_NOT_FREEZE_READY.

Mevcut plan02:86: “Root bir olumlu **dosya sonucu** benimsemeden önce exact actual tool ham stdout/stderr ve byte/hash/EOF bütünlüğünü” sağlamalıdır. Owner04 bu plana bağlıdır. Görünen resmî exec_command şeması output:string ve actual exit/session alanları verir, ayrık dış ham akış/EOF sağlamaz. Bu somut koşul farkı sessizce uygulanamaz.

Önerilen tek değişiklik: yalnız doğrudan dış ham stdout/stderr/EOF şartı yerine, aynı çalıştırmanın sıralı eksiksiz dönen metnindeki tam ASCII length/SHA çerçevesi + içeride gerçekten ölçülmüş iki pipe'ın raw byte/hash/_read0 EOF'si + değiştirilmemiş gerçek dış exitcode/session-ended + doğrulanmış Root monoton alt/üst zaman sınırı ve exact post-export close kontrol akışı birlikte değerlendirilsin. Dış akışların fiziksel aidiyeti, döndürülmeyen bayt yokluğu, sessiz dış stderr, dış fdEOF veya kesin ölüm zamanı doğrudan gözlenmiş denmesin. Saved exporter close0 sonucu kaynak ve dış olaylardan çıkarım olarak etiketlensin.

Eksik/kırpılmış/ekçıktı, yanlıştip/duplicateJSON, tekinnerreceipt veya GO/sourcepin uyuşmazlığı, saat/session süreksizliği, ilgili timeout/cancel/interrupt/aynıcode sonlandırma belirsizliği, hard960 ile normal kapanış ayrılamaması veya post-export close çıkarımının kurulamaması her zaman UNKNOWN_STOP. Gerçek nonzero dış kod payload0'a çevrilmez. İki bağımsız incelemenin D-F1..3 ve H-F1..3 teknik koşulları ileri exact-source ve actual sonuca bağlı zorunluluktur.

## Bağımsız sonuçlar ve kapsam

- DIALOGUE `docs/records/reviews/MOD-0230/2026-12-04-pvg-sdk02-terminal-dialogue-01.md`: KOŞULLU,0kritik0ENGEL4diğer; MD SHA c0f67a18d0aa586a4a9f35c7f1b0ddf89152617462611c9fbab2e95a25779f6e.
- HIGH `docs/records/reviews/MOD-0230/2026-12-04-pvg-sdk02-terminal-high-01.md`: KOŞULLU,0kritik0ENGEL4diğer; MD SHA7ea5577cecc74edae51ac2901736eb2cdaab91b7d0f8f7c32bbbb25b7c1e6a29.

Her iki inceleyen geçmişsiz, aynı frozenZIP üzerinde ve ayrı çalıştı; sonuçlar birbirine verilmedi. Bu roadmap koşul önerisinin değerlendirmesidir. Executable Source16 hâlâ hazır değil; ilk4grubun static gerekleri ve beşinci grubun yeniölçütle gerçekkanıtı, iki ayrı exact-source review, normalregisteredgate/DoR, fresh ordinary-user/context, exactmethodadoption/immutableRootGO02 ve actualtoolsafetyacceptance ayrı kapılardır. Öncesinde native/compiler/CPython/SDK/deneme açılmaz.

Onay yalnız bu kanıt koşulunu aynı unused SDK02/A2/attempt2 ve owner04'ün mevcut tek conditional method grant'i içinde değiştirir. YeniAPI/transport/helper/path/binary/privilege/globalayar/budget/slot/retry/SDKsubjectexecution veya ürün/runtime/AC45/yayın yetkisi vermez. Diğer şartlar kapanmaz; aynı teknik kapsamda koşullar sonra sağlanırsa owner04 kapsamında ilerlenir, aynı izin tekrar istenmez.

Seçenekler: (1) Yeni dar kanıt koşulunu onayla (öneri); (2) Mevcut ham dış akış/EOF şartını koru — mevcut araç bu şartı sağlayamadığı için olumlu SDK02 dosya sonucu kapalı kalır. Owner04'teki aynı izin tekrar sorulmuyor; gerekçe onaylı plan02:86'daki somut değişikliktir. Yeni karar gelmeden Root bunu uygulanmış saymaz.
