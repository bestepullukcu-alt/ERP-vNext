# G4 matris ve okuyucu tarifleri 02 — bağımsız teknik inceleme

**UYGUN. 0 kritik, 0 engelleyici, 0 diğer metadata bulgusu.** İncelenen matris 145.182 bayt, SHA-256 a0c8a2b0041d2b7921a5ee4a4d10f2e100386f505f07c3b294d931f330f5f81d. Tarif 3.716 bayt, SHA-256 ef071ee7461cccdf4a3cd5ecea24da51d77c4fc35a99566907a87aeebd81c333. 01 incelemesinde belirlenen iki alanın karşılığı artık matrisin kendisinde var. Hüküm metadata ile gerçek girdi baytlarını kapsar.

## İki alanın kanıtı

- **Git ortam makbuzu.** Tek Git_child_sanitizer_reference alanının değeri tarihsel R3 literalinin kesin yoluyla eş. O yoldaki 3.433 bayt, G4 ağacındaki G2 taşıyıcısının 68a432c2… Git blobundan açılan üyeyle birebir eş. Üye CRC32 f8902902, SHA-256 3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58. Sekiz vakanın doğrudan girdi kayıtları aynı carrier Git blobunu gösteriyor. Makbuz 21 alt süreç alanını ve KEY denetimlerini içeriyor. SOURCE02’de Python 375 bu yolu okur. PowerShell 702 aynı yolu Binding.env_receipt_sha256 ile açar.
- **Sürüm komutu.** version_argv_once_only tek anahtardır. Değeri tarihsel matris ve 01’in proposal alanındaki aynı iki argümanla eş. Proposal alanı kaldırılmış. Python 448’in okuduğu ad ile 02’deki ad örtüşüyor. Kaynakta bu çağrının koşulu ilk vakadır.

## Tarifler ve değişmeyen vaka kapsamı

İki tam farkı özgün 01/02 dosyalarından yeniden ürettim. Her ikisi teslim edilen diff dosyasıyla bayt eş. İki JSON’u yinelenen anahtarları reddederek okudum. Tarifin yalnız şema adı ve dış matris pini değişmiş. 01 ve 02 arasındaki sekiz vaka dizisi, tarif girdileri, beklenen okuyucu özetleri, fiilî CT ölçüm ve tarihli ortam bağları aynı JSON baytlarına serileşiyor. Önceki inceleme ve proof’un özgün dosya kimliklerini de doğruladım.

G4 taşıyıcısının d0be6e97… üyesi ile 02 literalini kullanarak okuyucuları yeniden kurdum. Köprü **2.362.290 bayt**, SHA-256 75d6428b87df06c1665352159e5b536f1f8c459ded5de4545f46f1582ace9c10. Üst dizinler **41.267 bayt**, SHA-256 5da5d57b378b183a3b2fda257f0684df13f3c32ed13c2673ecbef5230a051684. İki sonuç gerçek harici gövdelerle bayt bayt eş. 8 × 546 köprü satırı, 8 × 21 ata, sıralama, alan adları, BOM’suz UTF-8 ve tek son LF değişmemiş. Tarifin statik girdileri için 17,5 MB tarihli helper gövdesi gerekmedi.

Sekiz setup/checkout bağını CT manifestiyle, 16 aşamanın build/test/classifier/restore argümanlarını, cwd/ortam ilişkisini ve ayrı TRX yollarını tarihsel matris ve CASE-SPEC ile tekrar karşılaştırdım. Sekiz eşsiz kaynak ankrajı, özgün satır ve assertion metinleri gerçek F/G4 Git baytlarına eş. Fixture ve Mongo beklentileri korunuyor. Bu karşılaştırma bir test sonucu üretmedi.

## Gelecek kayıtlar ve kaynak kapanışı

Beş eski belirteç null. Matris ve tarifte büyük harfli PLACEHOLDER sayısı sıfır. Dış bağ sözleşmesi normal üreticinin gerçek sırasını, N ve path/blob digestini, READY DoR’u, kesin prompt için yeni HIGH’ı, kayıtlı kapıyı ve hazırlanan kaynağın kapanışını ayrı kayıtlara bırakıyor. 9a37e6d7… kaynaklı 55 satırlık kuyruk gözlemi tarihlidir. a6d171e7… pack authority makbuzundaki çıkış 0 mevcut modül paketine aittir. S-115 insan adımı modül PR’ında bekliyor. Matris PLANNED, iki GO false ve gerçek normal N/digest null. Hazırlama kararından sonra kaynak dondurulur. Hazırlanmış manifestin gerçek kimliği daha sonraki ölçüm kararına bağlanır. Matrise kendi SHA’sı, sonraki inceleme veya gelecek onay hash’i yazılmamış.

02 metadata notu 01 bağımsız raporundaki yedi satırlık tüketici tablosunu bütünüyle ve bayt eş aktarıyor. İki eski anahtarın 01’e ait tarihsel ifadeleri açıkça işaretlenmiş. Normal sıranın iki eski 66 tüketimine bağlanması, 27.163 izlenen / .git dahil 27.164 fiziksel dosya / kök dahil 4.681 dizin, iki gerçek okuyucuda bulunmayan matrix_SHA256’nın ayrı matris ve gövde pinleriyle karşılanması, iki sıkı faz okuyucusu, altı dosya ve tam kaynak kapanışı ileride denetlenecek. Bu incelemede hazırlayıcı/runner/observer import edilmedi veya çalıştırılmadı. Kaynak uyumu, resmi HIGH, READY, yeni GO veya geçerli test çifti onaylanmadı. İstenen model/efor miras alındı, fiilî model/efor ölçülmedi.
