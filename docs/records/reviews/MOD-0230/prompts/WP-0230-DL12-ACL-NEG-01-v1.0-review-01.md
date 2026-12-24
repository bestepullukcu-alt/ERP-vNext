# PROMPT İNCELEME KAYDI v1

wp: WP-0230-DL12-ACL-NEG-01
prompt: WP-0230-DL12-ACL-NEG-01 v1.0
prompt-sha256: a0cc49c24bed2c0f049e6eee93b1ec599418eea78cec6d64509ebeedf74ca940
kaynak-paketi-sha256: 58be687145b8b4caab9c3e1258237b608f8b84a02255d68eb35955cf72a2ff5c
yazar: pvg-control-tower/root
inceleyen: codex/pvg_acl_neg_high_prompt_review_01

kontrol sözleşme: tamam — execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md dosyasındaki rev23 AC-45 sekiz ayrı kusur, gerçek kaynak, bağımsız E2 ve farklı RED/GREEN sonuç sözleşmelerini belirliyor. Prompt satır 170 ile bu ayrımın çakışması B1'de kayıtlı.
kontrol dosyalar: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/CASE-SPEC.json içindeki sekiz orijinal parça G kaynağında birer kez geçiyor. Orijinal ve aday parça özetleri ile beklenen assertion satırları eşleşti. Yazma kapsamı iki test dosyasındaki belirtilen geçici değişikliklerle sınırlı.
kontrol ct-onayı: tamam — execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv içinde promptun birebir READY satırı, execution/approvals/approvals.tsv içinde onaylı rev23 özeti ve execution/approvals/reviews.tsv içinde aynı özete bağlı iki inceleme var. docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md normal registered PQG ve ayrı Root ölçüm kararını şart koşuyor. NASIL 1 hazırlık GO'sunu yalnız dış gözlemci/kayıt kaynağına sınırlıyor. Kaynak ve vaka kapsamı Root tarafından okunup özeti bağlandıktan sonra ölçüm için ayrı karar gerekiyor.
kontrol kabul: tamam — services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs ile services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs içindeki A/B/C testleri ve scripts/known_failures.py için 16 matris aşamasının filtre, logger, TRX ve sınıflandırıcı bağları karşılaştırıldı. GREEN kanıt şartında B1 açık.
kontrol durma: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md ilk beklenmeyen kurulum/derleme/test, yanlış assertion, atlama, sınıflandırıcı 2/3, kaynak/kimlik/temizlik veya gözlem boşluğunda durmayı gerektiriyor. Önce ham ilk hata ve ayrı temizlik olguları korunuyor. Yalnız geçerli RED ve temizlikten sonra tam RAW geri yükleme geliyor.
kontrol risk: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/F-G-BINDING.md, G'nin F'den izinli 11 metadata yolu ile ayrıldığını ve derlenmiş mutantın kaynak/stack bağını tanımlıyor. .github/workflows/service-tests.yml ve AC-45'teki son Unix CI, Windows ölçümünün kapsamı dışında. Gözlemin ve başarılı TRX'in kanıt sınırları aşağıda kayıtlı.

bulgu: engelleyici · açık · B1 — PROMPT.md satır 170, “Each fresh mutant/restore build binds its current PDBdocument/checksum/stack/ILspan” diyerek her restore-GREEN için de o çalışmaya ait stack istiyor. Satır 176 RED için ErrorInfo/stack istiyor, fakat 170'teki genel şartı başarılı aşamalardan kaldırmıyor. Paket içindeki api-full.trx'te 456 Passed satırın hiçbirinde StackTrace yok. Aynı A, B ve C testlerinin üçünde de durum böyle. Tek ACL hedefinin acl-target.trx kaydı da Passed ve StackTrace içermiyor. Portable PDB derlenmiş kaynağın checksum'ını ve statik IL aralığını kanıtlayabilir. Bunlar başarılı testte alınmış bir çağrı çerçevesi sağlamaz. A/B'nin başarılı assertion'ları dışarıya hata yığını üretmez. C'nin sentetik 1→0 yönü için içeride yakalanan istisna da diğer başarılı testlerin çalışma yığınına tanıklık etmez. Sabit matris ve pasif gözlem kapsamıyla doğru bir restore böylece istenen veriyi üretemeyebilir. Kapanış ölçütü, gerçek hata yığını ve güncel kaynak/IL eşlemesini amaçlanan RED'e bağlayan, restore-GREEN için tam RAW kaynak, yeni derleme/PE/PDB, doğru test deposu ve isimli Passed TRX ile test0/known0 kanıtlarını açıkça ayıran prompt metnidir. Kaynak içindeki sentetik ret denetimi kendi koşulunda korunur.

kritik-açık: 0
engelleyici-açık: 1
karar: UYGUN DEĞİL

## Ölçülen paket ve kanıt

İnceleme ZIP'i 4.918.818 bayt, 67 benzersiz üye, SHA256 ee14d04919891f8178fb84ed3b95fdca50a2107afe6fbf66de76d757c978622f. Manifestteki 66 özkayıt dışı üyenin boyutu ve SHA256 değeri tuttu. 39 kaynağın her birinde Git blob kimliği, SHA256 ve boyut yeniden hesaplandı. Sıralı yol ve blob kimliklerinden üretilen paket özeti üretim çıktısıyla eşleşti. 24 harici üyenin baytları manifestle, 10 asıl yazar girdisi ile iki saklanan ikili dosya da AUTHOR-INPUT-PINS.json ile eşleşti. ZIP içindeki 18 JSON dosyasının tam yapıları işlendi.

F = c97efc9b3683f90dfa09650f9be875deb9b26cfc. G = c7d550e0d70c790dec042a941f66d596200f302c. Bağlı kayıtlarda G'nin doğrudan ebeveyni F. F ve G'nin ağaç kimlikleri farklı. İzinli 11 yol, bunların dışındaki 27.149 benzersiz kayıt, 321 karar dosyası ve 546 seçili girdi karşılaştırıldı. Kayıtlarda iki yapılandırma seçicisinin her biri 59 yol, proje kaynak ağacı 149 dosya içeriyor. Sekiz scratch için iki ayrı 546 satırlık listenin yol, boyut ve kaynak özetleri ana kayda bağlanıyor. Her birinde seçici 27.156 dosya ve 4.680 alt dizin görüyor. Tam envanterin 27.161 dosya ve kök dahil 4.681 dizin sayımı, düzeltme kaydındaki beş TRX ve kök dizin farkıyla uyumlu. Bunlar paketteki ölçüm kayıtlarının çapraz kontrolüdür.

Referans arşivindeki tam 456 kimlik api-full.trx ile küme olarak eşleşti. 35 referans kimliğinin tümü aynı dosyada Passed. Ortak GREEN F'de elde edilmiş. G'de full çalıştırma iddiası yok. Önceki ham arşivin 81 kayıtlı dosyasından iki TRX bu ZIP'te ayrıca mevcut. Kalan 79 dosyanın asıl baytları bu incelemenin girdisine dahil edilmemiş. Önceki inceleme/proof ve indeks kayıtları bu sınırla değerlendirildi.

## Sekiz vakanın kaynak eşlemesi

| Vaka | G'de değişecek satır | Hedef ve G'deki beklenen assertion | Pasif gözlem |
|---|---|---|---|
| NEG01 | Harness 216 | A 207, Windows argümanı | 0 fixture, 0 Mongo |
| NEG02 | Harness 218 | A 208, Unix argümanı | 0 fixture, 0 Mongo |
| NEG03 | Harness 51 | B 243, göreli ikili yolu | 0 fixture, 0 Mongo |
| NEG04 | Harness 62 | B 233, açık 27017 adresi | 0 fixture, 0 Mongo |
| NEG05 | HostTests 1899 | C 1900, dizinin gerçekten erişilemez olması | Fixture oluşturma/silme/son yokluk, 0 Mongo |
| NEG06 | HostTests 2296 | C 1901, tarayıcının aynı dizinde erişim hatası | Aynı |
| NEG07 | HostTests 1911 | C 2007, gerçek geri okuma çiftinde RawAcl | Aynı |
| NEG08 | HostTests 1911 | C 2010–2013, gerçek geri okuma çiftinde ControlFlags | Aynı |

Satırlar G'yi tanımlar. Her RED'in hata yeri, kaynak satırları kaymış olabileceği için kendi yeni çıktısına bağlanır. Matris her vakada bir kasıtlı hata, yeni derlemenin 0 çıkışı, isimli tek Failed/test1/aynı TRX'te known1, ardından tam kaynak geri yükleme ve yeni derleme/isimli tek Passed/test0/known0 istiyor. Atlamaya izin verilmiyor. Bunlar ölçümün beklentileridir.

Gerçek önce/sonra çifti dört bağımsız AI vektöründen önce aynı fiziksel assertion bloğuna giriyor. DACL mevcudiyeti, null durumu, tam sıralı baytlar ve non-AI bitleri denetleniyor. Son sentetik 1→0 vektöründe özel beklenen ret için yöntem, istisna, PE/PDB ve kaynak ilişkisi aranıyor. Gerçek çiftteki 7/8 hata yolları sentetik kabul yolundan ayrı. Finally'deki hata daha erken try başarısını tek başına göstermez.

Gözlemci her test çocuğundan önce hazır olmalı. Prompt kimlik, başlama zamanı, üst süreç, dinleyici, sahipli fixture olayları, kapanış ve gözlemci kapatmasını bağlıyor. Belgelenen örnekleme yaklaşımında gözlenmiş boşluk işi durdurur. Örneklemeler arası tüm olası kısa süreçlerin yokluğuna mutlak güvence verilemez.

## Kararın sınırı

Bu sonuç belirtilen v1.0 prompt metni ve ZIP için bağımsız inceleme görüşüdür. Kayıtlı kapı, Root hazırlık/ölçüm GO'su, sekiz çalışma sonucu, bağımsız E2, gerçek final checkout'a bağlı Unix CI, üretici veya operasyonel E4 kabulü bu kaydın kapsamı dışındadır. İnceleme yalnız ZIP üyelerinin veri olarak okunmasına dayanır.

İstenen inceleme modeli/effort: gpt-6.2-astra / high
Fiilî araç: Codex
Fiilî model/effort: unknown / unknown (bağımsız çalışma zamanı metadatası ölçülemedi)
