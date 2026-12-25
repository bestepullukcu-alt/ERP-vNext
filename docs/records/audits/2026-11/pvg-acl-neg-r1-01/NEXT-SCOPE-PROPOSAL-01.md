# AC-45 · R1 ilk STOP için tanı kapsamı önerisi

30 Kasım 2026. Yalnız mevcut R1 kanıtları ve dondurulmuş 04 kaynağı okundu. İstenen model/efor gpt-6.2-astra/high, fiilî ayar unknown. R1 sonucu 0/8 geçerli çift. Önceki NEG01 de kendi kaydında 0/8 olarak kalır.

## Gözlenen sıra

Aşağıdaki saatler 30 Kasım UTC’dir. Kaynaklar “neg01/observer-red/events.jsonl”, “first-observer-error.json” ve “capture.json” dosyalarıdır. Olay numaraları JSONL içindeki bir tabanlı satırlardır.

| UTC | Ham gözlem |
|---|---|
| 11:01:48.7277560 | CIM satırındaki testhost.exe oluşturulma zamanı. PID 21668, parent 30316. |
| 11:01:49.2281526–49.3295665 | Genel CIM sorgusu 8 başladı ve sonuçlandı. İlgili tek satırda PID, parent, ad, tam oluşturulma zamanı ve yürütülebilir dosya yolu mevcut. Sağlayıcının bu satırı tekil olarak aldığı an kayıtlı değil. |
| 11:01:49.3517150–49.3572134 | Olay 32–35 önceki dört sahipli sürecin yenileme bağlamlarını kaydetti. |
| 11:01:49.5388035 | Olay 36 aynı taramadaki parent 30316 bağlamını kaydetti. |
| 11:01:49.5407301 | Olay 37 testhost satırını yeni çocuk olarak işledi. |
| 11:01:49.5428113 | Acquire-Owned, ilk edinim için bu satırın bağlamını oluşturdu. |
| 11:01:49.5597456 | Olay 38’in ilk hata kaydı oluşturuldu. 04 observer satır 325’te GetProcessById, PID 21668’in çalışmadığını bildirdi. Süreç nesnesi edinilemedi. Satır 329’daki SafeHandle bağlama işlemine ulaşılamadı. |
| 11:01:49.5922401 | Olay 39 başlatılan birincil dotnet sürecinin test çıkışını 1 olarak kaydetti. |
| 11:01:51.8805501 | Olay 44, geçerli tek canlı testhost kimliği bulunamadığını ayrıca kaydetti. Gözlemci ve yürütücü çıkışı 98. |

CIM sorgusunun iki saat kaydı arasında **101.4139 ms**, sorgu sonuyla edinim bağlamı arasında **213.2448 ms** var. Bunun **181.5901 ms** bölümü son sahipli yenileme bağlamı ile parent bağlamı arasındadır. Kaynak bu aralıkta adayları ve ebeveynleri tarayabilir. Her satırın işlenme süresi, günlük yazma maliyeti ve işletim sistemi zamanlaması ölçülmedi. Edinim bağlamı ile ilk hata kaydı arasındaki **16.9343 ms** de yalnız iki saat okumasının farkıdır. İlk hata zamanı, hata bilgisinin diske yazılması tamamlanmadan önce alındı.

Testhost’un gerçek çıkış UTC’si, GetProcessById çağrısının tam giriş/çıkış zamanları ve CIM sonuçlanırken sürecin hâlâ canlı olduğu bilinmiyor. Başarısız edinime ait makbuzda processCreated, handlePinned ve fullyValidatedAlive alanları false. Dolayısıyla mevcut native çıkış istisnasının önkoşulu sağlanmıyor. Birincil dotnet çıkış saati ayrı bir sürece ait. Dört kabul edilmiş nesnenin temizleme kayıtları kendi kimlikleriyle sınırlı.

## Tek öneri

**Dış gözlemcinin mevcut bir genel CIM sorgusu için, sorgu dönüşünden ilk yeni-çocuk edinimine kadar geçen sürenin hangi aşamalarda harcandığını kaydeden sınırlı bir tanı tasarımı.** Gerekçe, ölçülmüş 213.2448 ms içinde bugün aday sırası ve alt aşama sınırlarının bilinmemesidir. İlk teslim, 04 kaynağına karşı bir kayıt şeması ve inceleme ölçütü olabilir. Önerilen yüzey yalnız dış observer’ın Poll/Index-Snapshot/Acquire-Owned akışındaki scalar tanı bağlamıdır (04 kaynak satırları 218, 312, 390, 426–440).

Şema aynı query sequence ve UTC zamanlarını taşımalı. Mevcut taramanın indekslenmesi bittiğinde, sahipli kimliklerin yenilenmesi bittiğinde ve yeni adayın mevcut turda hangi sıra ile ele alındığında birer sınır kaydı tasarlanabilir. Son iki sınır, mevcut GetProcessById çağrısından hemen önceki an ve çağrının normal dönüşü veya mevcut catch yoluna girişidir. Yalnız var olan döngüde sayılan tur/adayı ve kapsamdaki adayın sıra numarasını kullanmak yeterli olur. Yabancı süreç listesi, komut satırları veya yeni sağlayıcı okumaları gerekmiyor. Ölçüler bellekte tutulup mevcut olayla ilişkilendirilebilir. İlk istisna yine asıl ErrorRecord ile önce kalıcılaştırılmalı. Tanı alanının elde edilememesi ayrıca kaydedilmelidir. Ek saat okumalarının kendi maliyeti olur.

Taslağın incelenmesi eldeki kaynak ve kanıtla yapılabilir. Yeni alanların observer koduna eklenmesi için ayrı, açıkça bu tanı yüzeyine sınırlı bir hazırlık kapsamı ve kaynak incelemesi gerekir. Gerçek süre dağılımını gözlemek ayrıca gelecekteki ayrı ölçüm kararına bağlıdır. Bu belge bu kararları açmaz. Tarama sırasını değiştirmek, farklı bir native edinim yöntemi kullanmak ya da sürecin ömrünü etkilemek ayrı yöntem değişiklikleridir. Mevcut kanıttan bunların gerekliliği veya başarı olasılığı imzalanamaz.

Bir sonraki tanı incelemesi süreleri bilinse dahi ilk native edinim sırasında canlılık, aynı açık handle üzerinde tam PID/start/image/parent uyumu ve son canlılık denetimi gerçekleşmeden testhost kimliğini kabul edemez. Pasif kör aralık ve 5.000 ms sınırı, eksiksiz CIM/TCP/FSW kapsaması, ilk hatada STOP, doğrulanmış nesneyle bireysel temizleme ve sekiz geçerli RED/geri yükleme çiftinin tüm koşulları sürer. Daha kısa bir poll aralığı başarı garantisi vermez. Her iki başarısız çalışma ağacı, mutant ve ham çıktı korunur. Bu taslak bağımsız ilk STOP değerlendirmesinin sonucunu belirlemez.

Bayt özetleri, olay satırları ve süre hesabı kardeş “ACL-NEG-R1-FIRST-STOP-NEXT-SCOPE-PROPOSAL-01.proof.json” dosyasındadır. Kanıt SHA-256 “bd55844d5e1e60c19072ee421c157376cd11186af15d93125d62530aed88f9c6”.
