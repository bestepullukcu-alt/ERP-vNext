---
status: planned
work_package: WP-0230-DL12-ACL-NEG-01-R2
rework_of: WP-0230-DL12-ACL-NEG-01
previous_execution: WP-0230-DL12-ACL-NEG-01-R1
---

# ACL NEG R2 — dar PID arama hazırlık planı

2026-11-30 Asia/Baku, PVG Control Tower. Kaynak CT 05e79d8c0300eb71d183594247a69f021574043a. R1 normal REPORTED→VERIFYING→REWORK ile kapandı, geçerli çift 0/8. İlk GetProcessById hatası yeni testhost PID21668 içindir; başarısız ilk scratch/mutant/out ve 109 üyeli ham koruma ZIP'i değiştirilmez. Tüketilmiş R1 GO yeniden kullanılmaz. Bu yeni R2 PLANNED kaydı kod, hazırlık veya ölçüm GO değildir.

## Root bulgu değerlendirmesi

Ayrı yazarın çevrimdışı analizinin tamamı ve ayrı inceleyenin MD/JSON kanıtının tamamı okundu. Root ayrıca donmuş SOURCE04 observer'ın numaralı Poll390–443 ve Acquire337–347 bölümlerini yeniden kodla karşılaştırdı; daha önce tam kaynak ve SOURCE04 fark incelemesi kayıttadır. İnceleme kapsam önerisine UYGUN, uygulanacak kaynağın denkliğine KOŞULLU; kapsam engeli0, kritik0, esaslı itiraz0. Root bütün koşulları benimsedi; itiraz0. Sonuç henüz mevcut olmayan kodun veya çalışma zamanının onayı değildir.

Yalnız SOURCE04 observer426/428 iki sayısal Owned PID eşitlik araması, her Poll içinde yetkili Owned.Values'dan kurulan çok değerli bir indeksle karşılanabilir. Yeni kaynak için zorunlu şartlar:

1. Sıfır/tek/çok eşleşmenin dizi biçimi, sayısı, o andaki yetkili tablo dolaşım sırası ve aynı mutable tuple nesne referansları korunur. Klon, dedup, tek kayda indirgeme, önceden hesaplanmış canlı parent veya bağlanmış eski tanı dizisinin üyeliğini sonradan değiştirme yoktur.
2. İlk kurulum primary acquisition ve bütün owned-refresh işlemlerinden sonra yapılır. Aynı tam snapshot satır sırası, bütün turlar, again, RejectedPids ve her sonraki aday kararı korunur. ParentId aday kuyruğu/önceliklendirme yapılmaz.
3. Başarılı Acquire440 sonrasında orijinal unexpected-image/Mongo gap kontrolleri441–442 önce çalışır; tam indeks yeniden kurulumu sonraki426 aramasından önce biter. Güncel Owned.Values sırası tekrar alınır, eski kovaya yalnız append yeterli kanıt değildir.
4. Registry/Owned/accepted343 üç ayrı ifadedir; aralarına yeni fallible iş sokulmaz. Emit345 dahil mevcut hata/STOP/disposal yolları sürer. Kurulum hatasında kısmi/eski indeksle devam edilmez; cleanup yetkili kayıtları kullanır, sonraki Poll yeni indeks kurar. İndeks native Process/SafeHandle sahipliği, rollback, yeniden edinim veya disposal yolu olamaz.
5. İlgili ham çift PID kontrolü, tam CIM kimliği/parent zinciri, aynı continuously pinned native handle canlılık şartları, ilk hata kalıcı muhafazası, finalCIM/TCP, fixture/FSW ve sahip başına disposal değişmez. Yeni sorgu/API/PInvoke/probe/instrumentation/ayrı benchmark/lifetime uzatma veya kabul gevşetmesi yoktur.

Aynı başlangıç ve dış kontroller altında ordinal karar denkliği koşullu bir kaynak argümanıdır. Yeni indeks kurulumu ayrı hata noktasıdır. Kaynak fiziksel zamanlama veya native sonucu aynı yapmaz. R1 kaydı aramaların maliyetini/testhost kernel çıkış zamanını ölçmedi; 213,2448 ms veya 181,5901 ms'nin bu aramalara ait olduğu, hızlanacağı ya da canlı edinimin başaracağı iddia edilmez.

## Yetki ve girdiler

Owner 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 aynı dar ACL/sekiz negatif teknik doğrulama kapsamıdır. approved rev23 pack0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9 ve domain/PLAN/SOURCES korunur. Yeni MOD/pack/yöntem istisnası veya insan onayı uydurulmaz. CT yalnız paketler ve yönetir; kaynak ayrı işçide, bağımsız inceleme başka ajanda. İstenen Codex gpt-6.2-astra/high, fiilî ölçülemezse unknown; sahibin kayıtlı Codex seçimi geçerlidir. En çok iki eşzamanlı işçi; native/source yazarı tektir.

Frozen authorF c97efc9b3683f90dfa09650f9be875deb9b26cfc için hedef1/full456/exact35 Passed ve test0/known0/zeroSkip ayrı normal GREEN girdisidir. ExecutionG c7d550e0d70c790dec042a941f66d596200f302c/treee360f5650a86307890f7473f3cc092ff4c684409 metadata-only F-equal girdidir, fullG testi değildir. CASE-SPEC aynı sekiz benzersiz kusur/named assertion; freshbuild0/intendedFailed1/classifier1/noSkip/validcleanup RED, exactRAWrestore/freshbuild0/samePassed/classifier0/noSkip/validcleanup GREEN; ancak tam çiftle ilerlenir. İlk beklenmedikte durulur, kaynak/ham korunur. Yeni9.test/fullsuite×8/helper/ledger/skip değişmez. #1–4 fixture0/Mongo0, #5–8 gerçek private fixture lifecycle/Mongo0.

Yeni managed ilk scratch C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-01/ERP-vNext-git, branch feature/pvg/mod-0230-acl-neg-r2-01, G'de normal dal/temiz ölçüldü; operation b7d6bc9e-f0b6-4be3-bd90-2c4dbd278a5b. Diğer yedi unstarted G scratch02–08 yalnız yeniden fiziksel doğrulanırsa kullanılabilir. Yeni private out V/acl-neg-01-r2; eski out kurulumu diğer yedi case'te de bulunduğundan eski output kullanılmaz. W2 için yeni8×546RAW/canonical/44Gsource/21gerçekancestor/fullinventory/no-reparse/clean-ignored ve yeni output absent doğrulaması henüz tamamlanmadı.

Allowed/protected sınırı önceki R1 ile aynı: yalnız harici runner/observer'in belirtilen dar hazırlığı ve onaylanan iki test dosyasındaki exact CASE-SPEC geçici kusurları; yeni ürün/test/Unix/scanner/producer/CI/ortak ledger değişikliği yok. R2 kimliği/GO/frontmatter/manifest/yol pinleri mekanik yeni bağlanır. Eski SOURCE04/ilk hata korunur.

## Açık normal kapılar

R2 matris ve fiziksel girdiler; güncel keşif; exact R2 prompt/DoR READY; bağımsız geçmişsiz tam HIGH ve normal registered PQG actual0; ayrı Root PREPARATION GO; ayrı işçi yeni dış kaynak hazırlığı; Root tam güncel kaynak/diff ve bağımsız source closure/frozen manifest; sonra ayrı exact MEASUREMENT GO. Bu plan veya eski UYGUN/PQG0 gelecekteki kapı yerine geçmez. SDK/native/test/mutasyon/cache ölçümü hazırlık GO'suyla başlamaz. Ordinary SDK8.0.428/private env/child-only Git temizliği ve mevcut binary/cache şartları korunur; indirme/kurulum/globalconfig/ortakport27017/newprobe yoktur.

Normal yeni satır originalNEG01 ve PREP-WIN bağına öncekiR1'i tarihçe olarak ekler. R1 terminal REWORK başarıya dönmez ve yeniden dağıtılmaz. Sekiz tam çift sonrasında ayrıca readonlyE2/CT entegrasyonu; sonra gerçekM′ üç producerliteral işi/ayrıkapılar ve finalUnix koşulları açık. Parent/author IN_PROGRESS, R4 BLOCKED, legacy kabul bağlama kusurları korunur. Operationalruntime/publication false; ACCEPTED/Done/push/PR/mainmerge/failed scratch cleanup yoktur.

Ham analiz+iki proof+inceleme+ilk scratch creation+normal yazma guard'ı SOURCE-ORDER-RAW-01.zip'te özgün baytlarla korunur; ZIP ve her üye tekrar okunur. Yeni PLANNED satır dışında önceki52 kuyruk satırı aynıdır. Kayıt yolu tarihli audit, kuyruk/prompt yolu execution/work-packs; docs köküne dosya yoktur.

Ham ZIP: 15555 B / SHA-256 f53a585c9986f7bb254d06eb5229a4bb108f44269de7e842e3978d9af0946655. Üye sayısı 6.
