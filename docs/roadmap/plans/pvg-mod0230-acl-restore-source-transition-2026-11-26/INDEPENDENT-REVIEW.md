# R4 ACL takip önerisi — bağımsız sunum incelemesi

26 Kasım 2026. İnceleyen `/root/pvg_s86_r2_review`, yazar `/root/pvg_s86_r2_writer`. İstenen profil inherited/high; fiilî model ve effort unknown. **Asıl öneri ile açıklama eki 01 birlikte sahibin kararına sunulmaya UYGUN. Açık sunum engeli 0.** Bu hüküm, önerilen ACL uygulamasının çalıştığı veya güvenlik eşdeğerliğinin ölçüldüğü anlamına gelmez. İnsan kararı, uygulama, dağıtım veya runtime GO verilmemiştir.

Tam okunan asıl öneri: R4-ACL-FOLLOWUP-PROPOSAL.md, SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b, 15369 bayt/75 satır. Tam okunan ek: R4-ACL-FOLLOWUP-PROPOSAL-ADDENDUM-01.md, SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868, 9591 bayt/45 satır. Ekin açık kaynak-pin ve sekiz hedef açıklaması, asıl metindeki bu iki belirsizliğe üstün gelir; iki dosya birlikte sunulmalıdır.

R4-ACL-FOLLOWUP-PROPOSAL-INDEPENDENT-REVIEW.proof.json SHA256 `f1509e2dd90d9c3aadce45feecb586cebaeee30d6eca93f74ab9b090a0b08be3`, yerel kaynak pinlerini, iki kapanışı, sekiz hedef eşlemesini ve birincil Microsoft kaynaklarını içerir. İnceleyen hiçbir test, Parser, ACL deneyi, SDK, producer, Git, gate veya runtime çalıştırmamıştır.

## Önceki iki sunum açıklığı kapalı

İlk önerinin 35. satırındaki “gerekiyorsa üretici pin bağı” ifadesi yeterince kesin değildi. Yeni M′, mevcut sabit M/tree/pack'i doğrulayan P ile ölçülemez. Ek 7–20 bunu tek kararın zorunlu hazırlığına alır: dar test düzeltmesi, PLAN/SOURCES ve ilgili pack/domain uyarlaması, gerçek son M′/tree/pack kimlikleri ve yeni normal P'de yalnız mevcut Main/Tree/PackHash değerlerinin değiştirilmesi. Başka sabit, checker, guard, helper, parametre, argv veya ilk hata/cleanup davranışı byte düzeyinde değişmez. Domain hash'i metadata zincirinde kalır; mevcut PS1'de olmayan domain-hash doğrulayıcısı eklenmez. Donmuş R4 P/M ve başarısız kanıt düzenlenmez. Bu, aynı iş için sonradan ikinci insan izni gerektirecek belirsiz bir hazırlık değildir; tek öneri metninde açık kapsamdır.

İkinci açıklık, eski altı AC-45 negatifi ile dört ACL negatifinin on ayrı hedef gibi okunabilmesiydi. Ek 22–43 bunu giderir: deny kaldırma ve gerçek denial yerindeyken scanner fail-open hedefleri ortaktır. Aynı kesin aday/hash üzerinde ayrı derlenmiş bu iki mutant, iki sözleşmeye birden eşlenebilir. Eski dört Mongo/argüman hedefi de final kaynakta kalır; otomatik N/A veya eski ölçümün yeni kaynak diye etiketlenmesi yoktur.

| Benzersiz hedef | Korunan anlam ve eski bağ |
|---|---|
| 1 · Windows bayrağı | Koşulsuz --nounixsocket, mevcut isimli platform-argüman testinde hedef assertion ile RED; eski AC-45/1. |
| 2 · Unix bayrağı | --nounixsocket düşürme, mevcut isimli platform-argüman assertion'ında RED; eski AC-45/2. Unix runtime yerine geçmez. |
| 3 · Binary sınırı | Missing/relative ResolveBinary korumalarının kaldırılması, mevcut isimli Mongo güvenlik testinde RED; eski AC-45/3. |
| 4 · Güvenli port | 27017/default-port korumasının kaldırılması, mevcut isimli Mongo güvenlik assertion'ında RED; eski AC-45/4. Geliştirme Mongo'suna bağlanılmaz. |
| 5 · Gerçek deny | Deny kaldırılınca aynı private locked dizinin UnauthorizedAccessException önkoşulu kırılır; eski AC-45/5 ve yeni ACL hedefi birlikte. |
| 6 · Scanner fail-open | Gerçek denial önkoşulu dururken scanner'ın aynı dizin için exact exception şartı kırılır; eski AC-45/6 ve yeni ACL hedefi birlikte. |
| 7 · DACL içeriği | Restore sonrası yabancı ACE/access-mask, tam binary DACL geri yükleme karşılaştırmasında reddedilir. |
| 8 · DACL protection | Yanlış protected bit, yalnız AI istisnasını tanıyan diğer-flag eşliği tarafından reddedilir. |

Ek 28'deki “platform argümanı veya gerçek başlatma koruması” ifadesi, pack 1858'in isimli platform-argüman testi şartını kaldıran bir alternatif olarak benimsenmez. Ek 37/41'in exact test/expected assertion/hash bağları ve eski AC-45 şartı esas alınır. Sahibin kısa metninde ve son prompt'ta bu açıkça yazılmalıdır. Derleme, eksik binary, rastgele startup veya setup hatası hedef mutant RED'i değildir. Bu yorum yeni bir test veya kapsam eklemez.

## ACL önerisinin güvenlik anlamı ve kanıt sınırı

Microsoft, DACL içindeki AI işaretini SE_DACL_AUTO_INHERITED olarak tanımlar; protected P ve auto-inherit-request AR ayrı alanlardır. AI'nin kalıtım denetiminde anlamı vardır, genel bir kozmetik fark sayılamaz. Öneri de yalnız bu bitin 0→1 geçişini açık sözleşme istisnası olarak sahibin kararına bırakmaktadır; diğer bit veya ACE farkının kabulünü varsaymaz. [SDDL biçimi](https://learn.microsoft.com/en-us/windows/win32/secauthz/security-descriptor-string-format), [security descriptor denetim bitleri](https://learn.microsoft.com/en-us/windows/win32/secauthz/security-descriptor-control).

Asıl öneri 17–25; deny öncesi bağımsız binary Access snapshot, yalnız Access bölümüne restore, DACL varlığı/null/boş ayrımı, RawAcl binary eşliği ve diğer denetim bitlerinin korunmasını ister. Revision, ACE sayısı/sırası/türü, SID, mask, inheritance/propagation ve object/opaque veri bu eşliğin parçasıdır. RawAcl kendiliğinden sıralama veya doğrulama sağlamaz; metot kendi karşılaştırmasını yapmalı, üyeleri sıralayıp küme eşliğine veya tek kullanıcının etkili haklarına indirmemelidir. ACE sırası erişim sonucunu etkileyebilir. [RawSecurityDescriptor](https://learn.microsoft.com/dotnet/api/system.security.accesscontrol.rawsecuritydescriptor), [RawAcl](https://learn.microsoft.com/en-us/dotnet/api/system.security.accesscontrol.rawacl), [ACE sırası](https://learn.microsoft.com/en-us/windows/win32/secauthz/order-of-aces-in-a-dacl).

Yalnız mevcut test SID'si, özel ScanFixture/locked ve kalıtım yaymayan ListDirectory deny korunur. Owner/group/SACL yazımı, yeni ayrıcalık, üst/shared/global ACL değişikliği veya restore hakkını engelleme önerilmemiştir. Protected, auto-inherit-request, present/defaulted dahil AI dışındaki farklar ve AI 1→0 yönü reddedilir. RawAcl veya başka bit farkı görülürse bu öneri genişletilmeden STOP gerekir. Bu yöntemin gelecekte gerçek Windows'ta başarıyla restore ettiği henüz ölçülmemiştir; kısaltılmış mevcut TRX tam ACE eşliğini ispatlamaz.

Mevcut test 1909 finally hatası, 1899–1902 içindeki önceki denial/scanner assertion'ını maskelemiş olabilir; 1910 AssertAccessible'a ulaşıldığı da bilinmez. Öneri bunu dürüstçe korur. Gelecek adayda gerçek directory enumeration ve gerçek scanner için aynı locked dizinden UnauthorizedAccessException, deny öncesi ve restore sonrası aynı nötr dosya için iki pozitif erişim kontrolü ve dış finally'da doğrulanmış fixture cleanup zorunludur. Restore hatası yutulamaz. Yeni aday GREEN olursa bu zorunlu assertion'ların tamamı geçmiş olmalıdır; başka hata türü, skip veya early return GREEN olamaz. Hata raporu ayrıca try/finally maskeleme sınırını açık göstermelidir; bunun için yeni genel helper veya framework tasarlamak gerekmez.

## Yetki, yeni M′ ve ölçüm bütçesi

20 Kasım onayı a9a1ec... gerçekten aynı metot gövdesine dar Windows ACL izni vermiştir. Pack 1818–1877 ve AC-45 ile domain 206–214 aynı özel deny/restore/erişim/cleanup ve Windows/Unix şartlarını taşır. Bu eski metot iznini hiç verilmemiş gibi yeniden istemek gerekmez.

Yeni insan kararının somut nedeni, 25 Kasım S-86 onayı b2495c...31/35 ve v3 PLAN b4a032... ile sabitlenen M/test/pack/domain değişmezliğinden ayrılmaktır. Ayrıca AI 0→1 istisnası, önceki tam access-inheritance geri yükleme şartının açık ve dar uyarlamasıdır; sessiz “mevcut izin zaten yeterli” yorumu değildir. Ekin 16. satırı bunları mekanik üç PS1 pin değişikliğiyle aynı tek karar metninde sunar. Bu metin henüz kullanıcı yanıtı değildir.

Normal kayıtlı iş, DoR, son sürüm formal/HIGH kayıtları, exact source pack ve gerçek registered gate 0; ayrı yazar, bağımsız reviewer ve operator; final kaynak E2/entegrasyon şartları korunur. M′/tree/pack gerçek Git kimliklerinden ölçülür; self-reference veya eski hash aktarımı yapılmaz. Yeni pin P'si de tam kaynak korunumu incelemesine, aynı yeni P/M′ için altı gerçek RED'e ve ayrı exact runtime talimatına bağlanır. Bu hazırlık üreticiye otomatik R5 kusuru etiketi vermez.

Hedef Windows testi bir kez, aynı adayda tam Windows API süiti bir kez ve sekiz ayrı derlenen hedefin aynı final aday GREEN/hash bağları makul en küçük somut bütçedir. Tam süitin zaten içerdiği Mongo testlerini gereksiz ikinci süite bölmek gerekmez; mevcut 35 gerçek Mongo, binary/replica-set/transaction/27017 ve özel PID/port/data cleanup şartları düşmez. Yeni binary/cache/izolasyon yoksa STOP; kurulum/indirme veya skip ile kapatma yetkisi yoktur.

Mevcut son Unix CI koşulu da korunur: normal pvg-api/ubuntu işinde hedef ve tam API 0 failed/0 skipped, aynı job/run-attempt TRX ve gerçek checkout/source bağı. Normal PR synthetic merge'de final H'nin doğrudan parent olması, base ilişkisi ve tree eşliği; kanıtlanamıyorsa mevcut yetkili dispatch ile C==H yolu esas alınır. Yeni CI job/YAML/yetki veya gereksiz ikinci matrix yoktur. Unix dalının source eşliği runtime PASS değildir; gelecekteki CI şartı push/PR/main merge izni vermez.

Root'un RUNTIME-CT-DISPOSITION.md c8827c... kaydı R4'ü dış frozen-M test bağımlılığı nedeniyle BLOCKED tutar. Gerçek 2b/6b kapanmış olsa da 209 Passed/iki ledger/Gateway/Options yoktur. Eski altı ACCEPTED, parent DL12 IN_PROGRESS, başarısız M1/M2/M3, donmuş R4 P ve ayrı producer ACCEPTED temsil boşluğu değişmez.

Sonuç yalnız iki exact belgeyi birlikte sahibin tek somut kararına sunmaya UYGUN'dur. Owner henüz karar vermedi; uygulama, stage/commit, dispatch, yeni test/Collect veya yayın başlatılamaz. Normal kapılar ve gelecekteki actual güvenlik/kimlik/TRX/cleanup ölçümleri koşuldur. Otomatik onay reddi yaşanmamıştır. İnceleyen yalnız yerel dosya/hash/metin ve birincil Microsoft dokümanlarını okumuş, bu dış immutable rapor/proof'u yazmıştır; repo/index/ref/queue/source değiştirmemiş ve runtime çalıştırmamıştır. Final dosyalar sonradan değiştirilmeyecektir.
