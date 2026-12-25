---
status: owner-method-scope-approved-awaiting-preparation-gates
module: MOD-0230
execution_authority: none
---

# PVG — özel test başlatıcı için yöntem kapsamı önerisi

2 Aralık 2026, Asia/Baku. Bu paket, Windows ACL negatif kanıtındaki kısa ömürlü testhost edinim sorununu çözmek için tek yöntem önerir. R4 ölçümü 0/8 REWORK kalır; önceki çalışma izni tüketilmiştir. Ürün veya test kodu değiştirilmedi.

## İstenen karar

**Öneri: yöntem kapsamı03'ü, kapı ekiyle birlikte kaynak hazırlığı için onaylamak.** CT paketleme ve kapıları yönetir; kaynakları ayrı işçi yazar, başka bir inceleyen denetler. Bu kararın ilk etkin fazı kaynak hazırlığıdır. Bu metin bir kaynak yazma GO'su, yerel API/SDK deneyi, build, test veya ölçüm izni değildir.

| Mevcut yöntemden fark | Dar sınır |
|---|---|
| Testhost'u özel VSTest driver başlatır | Gerçek driver komutu ve gerçek VSTest sonuçlarından üretilen OS çıkışı, aynı taze TRX/assertion/PE-PDB ile bağlanır. Beklenen sonuca göre çıkış uydurulmaz. |
| Driver ve dış gözlemci özel IPC ile el sıkışır | Başlatma ve testhost kabulü ayrı onay mesajlarıdır; bekleme, thread ve watchdog rolleri mevcut süre bütçelerine sığmalıdır. |
| Yalnız bu test süreçleri için özel Windows Job kullanılır | İsimsiz ve miras bırakılmayan tutamağın sahibi dış gözlemcidir. Normal kimlik denetimi korunur; Job yalnız dar acil sonlandırma sınırıdır. Global/üst Job veya başka süreçler hedeflenmez. |

İzin istenen gelecekteki kaynak alanı yalnız görselleştirme çalışma dizinindeki `vt-launcher-source-preparation-03/` altındadır: Driver.csproj/Driver.cs, TLAdapter.csproj/TLAdapter.cs, JobInterop.csproj/JobInterop.cs, observe-case.ps1, run-matrix.py ve kaynak manifesti. Bu dizin henüz oluşturulmadı. Önceki R4 asılları korunur.

## İnceleme sonucu ve gerçek sınırlar

Bağımsız kapsam incelemesinin ilk sonucu **KOŞULLU** idi: kaynak yazılmadan önce o kaynağın tam incelemesini istemek döngü oluşturuyordu. `GATE-ADDENDUM-01.md` sırayı düzeltir; ayrı kapanış raporu B1'i kapatır. Root seçili sözleşmeyi, kapsam03'ü, eki, iki inceleme raporunu ve mevcut tüketici bağlarını karşılaştırarak yalnız yöntem kapsamı/kaynak hazırlığı önerisini benimser. Bu, henüz yazılmamış uygulamanın uygunluğu veya resmî son kaynak paketi HIGH incelemesi değildir.

Job ataması süreç doğumuyla atomik değildir. Erken çocuk, nested Job uyumsuzluğu, erişim hakkı, ABI/marshalling, bağımlılık yük sırası, gözlemci/driver kaybı ve temizlik yerelde henüz kanıtlanmadı. Böyle bir engel çıkarsa faz durur. Job üyeliği tam süreç kimliği sayılmaz; Job'ın boşalması temizlik başarısı sayılmaz. Çocuk receiver'ı ile creator'ın aynı managed nesne olması gerekmez; PRIMARY için aynı creator nesnesinden ödünç alma şartı korunur.

Sekiz ayrı mutant ve 16 aşama, gerçek başarısız/başarılı assertion çifti, aynı taze TRX ve gerçek classifier çıkışları, exact RAW restore, kiracı/ACL/fixture/port izolasyonu, full-CIM/native/live-parent kimliği, tek sahipli tutamak ömrü ve mevcut süre bütçeleri azaltılmaz. Ürün/test/harness, SDK/CI, onay defterleri, global ACL, portlar ve veri kapsam dışıdır. Bu şartlardan feragat ayrı pack revizyonu ve açık onay ister.

## Kapı sırası

1. Paket sahibi bu üç yöntem farkını kapsayan kararı verir.
2. Mevcut onaylı pack altında kayıtlı hazırlık promptu, izinli dosyalar ve DoR/HIGH kontrol edilir. Root yalnız kaynak hazırlığı için PREPARATION_GO verebilir.
3. İşçi kaynakları ve manifesti üretir. Bütün yeni kaynaklar, bağımlılıklar ve sekiz tüketici farkı bağımsız tam inceleme ve Root benimsemesinden geçer.
4. Bundan sonra somut komut/ortam/kaynak/süre sınırları olan ayrı build/runtime/ölçüm kapıları değerlendirilir. Bu paket onları açmaz.

Aynı onaylı yöntemin sonraki Root kontrolleri yeniden insan onayı istemez. Yeni kapsam, kaynak veya kabul şartı değişikliği doğarsa ayrı karar gerekir. Önerinin hazırlandığı anda yeni WP/R5/GO, pack revizyonu, PR veya yayın kararı yoktu; sonraki sahip kararı aşağıdadır.

## Paket içeriği ve kaynakların statüsü

- `CONTRACT-02.md`: seçilen dış gözlemci/driver sözleşmesi.
- `METHOD-SCOPE-03.md`: özel Job ve üç yöntem farkı; son paragrafındaki kapı sırası aşağıdaki ekle birlikte okunur.
- `GATE-ADDENDUM-01.md`: B1 için geçerli kapı düzeltmesi.
- `docs/records/reviews/MOD-0230/2026-12-02-pvg-vstest-launcher-scope-03-review-01.md` ve `...scope-03-review-addendum-01.md`: bağımsız ilk inceleme ve kapanışı.
- `docs/records/audits/2026-12/pvg-ali-references-01/CT-ASSESSMENT-01.md`: Ali'nin kullanıcı üzerinden gelen yanıtı, iki repo kaynağının doğrulaması, SDK kökeni ve CT kontrol sonuçları.
- Aynı audit klasöründeki `RAW-01.zip`: salt okunur keşifler, korunmuş eski taslaklar, rapor/proof dosyaları ve kontrol makbuzları. DLL/cache gövdeleri kopyalanmaz; hash pinleri korunur.

Belgeler birlikte okunur: 02'nin topolojisi korunur; 02'de açık kalan driver-kaybı sınırı için 03'ün özel Job yolu seçilmiştir. 02'de düşünülmüş creator pre-CIM Kill yolu ayrıca seçilmiş bir izin değildir. 03'ün son paragrafındaki döngülü kaynak kapısı yerine kapı eki geçerlidir. CT Git kontrol çocuklarına uygulanan ortam temizliği, gerçek test subject ortamını değiştirme izni değildir; yeni IPC girdileri dışındaki ortam farkları kaynak fazında açıkça karşılaştırılmalıdır.

Ali'nin iki örneği sonradan kısa ömürlü testhost edinimini doğrulamaz; bu dış örnek araştırması kapandı. “Depoda hiç yok” sözü iki dosyadan kanıtlanmış genel sonuç değildir. Ali'nin yanıtı uygulama/ölçüm önerisi veya onay değildir; ZIP'i incelemediği açıkça korunur.

Kararın dayanağı: `docs/guides/operations/control-tower-operating-card.md` §7, “Mimari veya kapsam değişikliği — Her seferinde açık onay”; S-117 mevcut kapsam içinde özerk ilerlemeyi sürdürür. Bu üç somut fark önceki dar yöntemin dışındadır. Yeni karar yalnız bunları kapsar; mevcut modül onayı yeniden istenmez.

Git gorunumlerinde yalniz sondaki bos satirlar temizlendi; yazarlarin byte-exact asil belgeleri ve proof hashleri RAW-01.zip icinde korunur.

## Doğrudan sahip onayı — 2 Aralık 2026

Kullanıcı somut üç yöntem farkına “onaylıyorum” dedi. Karar: `docs/records/decisions/2026-12/pvg-mod0230-vstest-launcher-method-owner-approval-01.md`. Yöntem kapsamı onaylandı; yeni successor WP-0230-DL12-ACL-NEG-01-R5 kaynak hazırlığı için normal kapılara hazırlanıyor. Önceki öneri ve inceleme ifadeleri kendi tarihli sınırlarını korur. Bu güncelleme kaynak yazım/build/runtime/ölçüm GO değildir. Aynı onaylı yöntemin sonraki Root kapıları için yeniden insan kapsam onayı istenmez.
