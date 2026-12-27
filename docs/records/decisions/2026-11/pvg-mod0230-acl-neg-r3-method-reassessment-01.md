---
module: MOD-0230
work_packages: WP-0230-DL12-ACL-NEG-01-R3
status: decided
decision_date: 2026-11-30
decision_owner: PVG Control Tower
decision_kind: resolved-observer-method-reassessment
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md
new_human_approval_claimed: false
operational_runtime_authorized: false
publication_authorized: false
---

# AC-45 dış gözlemcisi — Y3 yöntem kararı ve R3 sınırı

30 Kasım 2026 Asia/Baku. CT kaynak HEAD'i 3e21f377fbe233a10afd99346cd87c30395f8679. CT paketler ve yönetir; uygulamayı ayrı işçi yapar. Bu kayıt onaylı rev23 / owner 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 ve kart S-117 içinde teknik yöntem seçimini çözer. Yeni insan onayı, uygulama başarısı veya dağıtım kapısı değildir.

## Başarısız kesin ölçüt ve yeniden değerlendirme

AC-45'in aynı final F kaynağında sekiz ayrı derlenen gerçek hedef RED / exact-RAW restore-GREEN çifti henüz tamamlanmadı. İlk girişim 0/8 ve SUPERSEDED, R1 yeni çocuk edinimindeki GetProcessById arızasıyla 0/8 REWORK, R2 ise NEG01 geçerli çifti 1/8 ve NEG02 listener kimliği arızasıyla REWORK olarak kalır. Üç özgün STOP, mutantlar ve ham alanlar korunur. R1 ve R2'nin aynı teşhis edilmiş kök nedenden doğduğu kanıtlanmadı. İki aynı kök neden sayısı uydurulmaz. CT, tekrarlanan gözlemci kanıt engeli için Y3/SOP §28.2 yöntem değerlendirmesini yaptı; ayrıca SOP §29.5 mekanik R3+ bağı bu tam iş paketine kurulacaktır.

R2 PID28664 için önceden tam canlı CIM/native kimlik, aynı association ve kesintisiz pin vardır. TCP#8 sonra tek CIM#9 gelir; yalnız ExecutablePath present-null, diğer dört kimlik alanı eş. Hedefin native çıkış zamanı ve null path nedeni bilinmiyor. PID25100'ün test çıkışı hedefin çıkışı değildir. Son final yokluk ve disposal geçmişteki canlılığı sağlamaz. R2'nin eski current-full-CIM predicate'i altında STOP doğrudur; yeni yöntem eski ham kayda geriye dönük uygulanmaz.

## Çözülen yöntem ve yetki gerekçesi

**Tek seçilen yöntem:** yalnız taze TCP Listen satırının sahibini, daha önce tam canlı doğrulanmış ve gerçek handle'ı iki sorgunun tamamında kesintisiz tutulan aynı sahipli Windows süreç nesnesine atfetmek. Güncel tek CIM satırında beş property mevcut, yalnız ExecutablePath tam null ve PID/parent/ad/tam CIM UTC tick eş olmalıdır. Geçmiş path yeni alana doldurulmaz. Atıf, güncel tam CIM kimliği, süreç canlılığı, socket'in kesintisiz ömrü veya çıkış zamanı diye sunulmaz.

Windows PROCESS_INFORMATION.dwProcessId sözleşmesi, gerçek süreç nesnesinin bütün handle'ları kapanıp nesne serbest kalana dek PID'nin başka nesneye tahsis edilemeyeceğini belirtir. Sürekli pin altında PID reuse karşı örneği geri çekildi; yanlış ilk edinim, kopmuş bağ veya eski çevrim satırı hâlâ reddedilir. [Birincil kaynak](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/ns-processthreadsapi-process_information#members). Kaynak ve yürütme makbuzlarına dayalı süreklilik kernel trace alınmış gibi gösterilmez.

Gerçek rev23 AC-45 fiziksel2699 ve90/94 sahipli süreç/port/veri izolasyonu ve doğrulanmış cleanup ister; her listener için ikinci CIM'de dolu path yöntemini şart koşmaz. Owner kararının22 ve ADDENDUM20 üç literal/bayt eşliği yalnız measure-native.ps1 üreticisini bağlar. Dış observer yöntemi aynı erişim, kaynak, bütçe, ürün/test ve kabul güvenceleriyle düzeltilir. Bu somut ayrım ve bağımsız yöntem incelemesi ile S-117 içinde teknik devam seçilir. Üst düzey izolasyon/erişim/mimari/bütçe/kabul kaybı veya CT'nin çözemediği fark ortaya çıkarsa durulur ve yalnız o somut fark sahibin kararına sunulur.

## R2'den bilinçli farklar ve kaynak kapanışı

1. Dar present-null-path kolu yalnız normal test-observation listener'ında ve önceki hata/gap/rejected/gone/nativeExited/pidReused yokken çalışabilir. Önceki tam canlı bracket ve pin TCP başlangıcından önce; tek Owned/NativeRegistry association, aynı Process/SafeHandle, sahip/borrowed bağı ve kesintisiz yaşam döngüsü gösterilir. Eksik property, boş/whitespace/dolu-yanlış path, farklı tek tick, başka eksik alan, çoğul CIM veya bozuk pin STOP'tur. Yeni native getter/API, Process.SafeHandle yeniden edinimi, refresh/reopen/duplicate/thread/wait/sorgu yoktur.
2. Her erişilen sahipli TCP adayının orijinal adresi ve portu kimlik kararından ve dedup'tan önce değerlendirilir. Yasak27017/5000/5001/5011 ve yalnız127.0.0.1/::1 koşulları korunur. İki ihlal aynı ilk bağlamda görünür; önceki güvenli endpoint ikinciyi yetkilendirmez. Bu gerçek bir hata-önceliği farkıdır; erken STOP sonrası yapılmamış CIM/satırlar için kapsama yazılmaz.
3. Eski464–465'te >1 Owned PID eşleşmesi continue idi; yeni yöntem ham bağlam/tüm anahtarlarla fatal STOP ister. Geçerli yabancı PID için0 eşleşme continue kalır. Eksik/null/bozuk PID'nin cast ile0 olup yabancı diye atlanması ayrıca reddedilir; bu da açık sıkılaştırmadır. Gerçek provider UInt32 PID0, pozitif Owned kimlikleriyle eşleşmeyen kapsam dışı satır olabilir. Sahipli adayda null/boş/bozuk/aralık dışı port güvenli değildir.
4. Her kısmi atıf ayrı skaler TCP/CIM/seq/UTC/önceki key-association/pin ve endpoint kararına bağlanır; ham null korunur, tam-Identity olayı üretilmez. Aynı endpoint dedup olsa da o yeni ham gözlemin kanıtı kaybolmaz. Kayıt hatası STOP. Identity hatasını yakalayıp silerek devam etmek yasaktır.

Bunlar bağımsız incelemenin **S1–S4** zorunlu kaynak-kapanış şartlarıdır. İlk edinim, live parent, owned-refresh, snapshot/again, STOP-termination ve bağımsız final CIM/TCP yokluğu sıkı kalır. Cleanup Poll582/594/598 bu kısmi kolu kullanmaz. Listener atfı nativeExited/observedGone/CIMConfirmed/pidReused/liveIdentityCaptured/son tam CIM/son canlılık/yokluk bayraklarını değiştiremez. Deepest-first yalnız doğrulanmış nesneyle Kill, launcher/registry tek disposal ve unresolved kontrolleri, FSW/fixture/testhost,5s gap, tüm deadline ve dış timeout'lar korunur. Ürün/harness/scanner/DACL/using/helper/guard/CI/ledger/known_failures ve üretici kaynağı değiştirilmez. Eski iki PID indeks düzeltmesi korunur.

## Elenen yollar ve bağımsız kanıt

R2 retry/restore-green ile kurtarma, eski1/8'i yeni kaynağa sayma, path doldurma, tarihsel tuple'ı live parent/son yokluk yapma ve iki ref'i normal pack yerine dış ekle birleştirme elendi. Ek HasExited/ExitTime tanısı elendi: bir/iki getter çağrısı süre sınırı değildir; cleanup veya sonraki disposal'ı geciktirebilir. CLR içindeki olası geçici DuplicateHandle yolu nedeniyle sıfır yeni kernel handle sözü de kurulamaz. O eski B1 bulgusu o yol için açık kalır; seçilen getter-free yöntem onu üstlenmez.

Yazar önerisi13478B/ae836e3226724f8d325597b088a4ef7a63996f202d4c5b556ecc88af18edb92e ve yazardan ayrı tam yöntem incelemesi7668B/34589e601f30a065b0f0d5c91d01991605cc3b8e9290eb4d1bbde28345090c38, proof37475B/d4aa02c175c1c0cc4dbf352e075a7e0302619484923193ea4159b54cca610c3e: yöntem seçimi düzeyinde **UYGUN0kritik/0engelleyici/0diğer**. S1–S4 uygulama yükümlülüğüdür; çalışmış dal veya sekiz çift değildir. Root tamamını okuyup gerçek kaynak/AC45/owner ile karşılaştırdı,76 yerel pin/14Git nesnesi ve STOP içindeki SOURCE01'in10 üyesini tekrar ölçtü; itiraz yok. Root appraisal33273B/87c9c7fab3333f55c5d1bddbbce41552ce2a864dd5abadec5f771269ffb2fbf0. İstenen gpt-6.2-astra/high, fiilî model/efor unknown.

docs/records/audits/2026-11/pvg-acl-neg-r3-01/METHOD-REASSESSMENT-RAW-01.zip, **115300B / SHA256 9865de3c1bf4bd0a13ae36d09f21844ecd667cfb27c53459f7ec5a3697c57a9f**,18üye;17özgün öneri/inceleme/proof/Root/paketleme dosyası ve self-excluded manifest. Tüm ham metinler byte-eş korunur. İlk KOŞULLU inceleme, getter'ın elenmesi ve PID-lifetime düzeltmesi ayrı sürümlerdir. K7: sınırlı yöntem kanıtı tek ZIP'te, daha önce kaydedilmiş2.4MBSTOP ve120377B SOURCE01 burada tekrar kopyalanmadı.

## Karar sonrası sıra ve değişmeyen kapılar

Y3'nin **yöntem seçimi** çözümlenmiştir. Bilinmeyen runtime nedeni çözülmüş veya yeni kaynak denenmiş değildir. R3 satırı ancak bu kayıt commit edilip gerçek reassessment_record bağı kurulduktan sonra PLANNED olarak hazırlanabilir. Asıl/NEG R1/R2/Windows işi depends_on ile bağlanır; eski satırlar terminal kalır. Yeni kaynak F ürün hash'ini ve sekiz ürün vakasını değiştiremez.

Paketleme rotası ayrı kaynak incelemesinde doğrulandı: G2 yardımcı CT dalına tek metadata carrier eklenerek normal G3 oluşturulur; yalnız aynı gerçek G3'te sekiz yeni managed scratch ve yeni özel çıktı seçilir. Root545/546 kaynak eşliğinde farklı ACL host taşıdığından two-ref pack geçerli değildir. Eski G2 carrier değişmez. SOURCE01, mevcut STOP RAW arşivindeki FROZEN-R2-PREPARATION-SOURCE-01.zip üyesidir; tek delta içinde tekrar bağımsız kopya gerekmez. G3 helper kendi CT dalı olduğu fiilen doğrulanarak yalnız metadata için normal yerel commit yapılabilir; S-99 işçi dalı ff veya eski failed alan temizliğine uygulanmaz. Root ikinci delta kopyası yerine actualG3/parent/tree/path/mode/blob/boyut/SHA ile konum bağını kaydeder. Henüz G3/tree/N/digest/matris/prompt kimliği yok, normalden ölçülür; uydurulmaz.

Bu karar, CT'ye belirtilen metadata/scratch/DoR hazırlığını yönetme yönü verir; **kaynak uygulama veya ölçüm GO'su vermez**. Yeni keşif, DoR, literal matris, exact prompt/normal tek-ref bounded pack, geçmişsiz tam HIGH ve actual registered normal kapı0 gerekir. Sonra ayrı PREPARATION GO, bağımsız tam frozen source/diff/kapsam kapanışı ve ayrı MEASUREMENT GO vardır. Yeniden test aynı sekiz taze gerçek named RED/exact-RAW restore-GREEN çiftidir; ilk beklenmedik hata durdurur. Tarihsel çift devredilmez; source/başlangıç güncelliği yeniden bağlanır. Parent ve Windows işi IN_PROGRESS, producerR4BLOCKED, altı eskiACCEPTED bağı ve HIGHrisk etiketi other1 açık kalır. ÜrünF/G2/G3 merge, producer/Unix/yayın/ops/push/PR/mainmerge ve başarısız ağaçların silinmesi bu kararla yapılmaz.
