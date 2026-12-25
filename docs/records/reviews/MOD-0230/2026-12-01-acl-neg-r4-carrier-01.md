# R4 kanıt taşıyıcısı 01 — bağımsız inceleme

**UYGUN.** Kritik 0, engelleyici 0, diğer bulgu 0. Hüküm, dondurulmuş taşıyıcının kaynaklarını ve kayıtlarını tek bir normal kaynak listesi üzerinden okunabilir kılmasına ilişkindir. R3 sonucu REWORK ve 0/8 geçerli yeni çifttir.

| İncelenen teslim | Bayt | SHA-256 |
|---|---:|---|
| Aday ZIP | 8 239 276 | 2e424135afec2ba6b638dac076b62df1779d1d0cb9832448c084a2cffd947718 |
| Dış manifest | 655 456 | 5f4ec56a0398cfcf1a0f7dc69823d5b7a1d8239490dd3643738bc0c0bb7bf20c |
| Okuma kaydı | 103 610 | f948c8f684ddbe806f71ccde4d9ae94289198cc59a8a181f44b2609e627456fc |
| Teslim notu | 2 286 | 33aa9e1d0cab901d18630bf24706a5a0c5421f7e33da0aaba107cf59b1bace40 |
| Hazırlayanın proof dosyası | 11 235 | 5821e68fa0c241d24bdbc69543270af111f215b2602c02a8f04f6ddadc9a368d |

## Gerçek nesnelerle karşılaştırma

Aday baytlarının Git blob özeti 775793832ae4d7f07115e5c17725d9843b790e89. ZIP’in 32 üyesi düzenli 100644 dosyadır. İç MANIFEST.json dış manifestle byte-eş. Nesne adları 31 ayrı gövdenin gerçek SHA-256 değerleriyle eşleşti. Her gövdeye en az bir geçerli rol veya reçete başvuruyor. Üye adlarında yinelenme veya dizin dışına çıkan yol yok.

Git çalıştırmadan yerel nesne deposundaki commit, tree ve blob baytlarını okudum. Paketlenmiş ve delta kodlanmış nesneleri açıp nesne kimliğini yeniden hesapladım. Gerçek G3 c194df82d92bc55113375a0f444f2ecd7097898d ağacında 66 doğrudan yolun tamamı ilan edilen mode/type/OID, boyut ve SHA ile eşleşti. Normal paketin 66 kaynak gövdesi gerçek Git baytlarıyla aynı. Mevcut kaynaklar arasında 100644 ve 100755 var. R4 karar kökeni 75257ae503a60b39b3a19e2c8134a0fac192045f. Bu Root ile G3'teki host test blobları sırasıyla c87488cee787fead28332a3db946fde0a8014f23 ve e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d. İki ayrı host ref’ini karıştırma gereği yok.

84 güncel rolün her birinin depolama rotasını ve özgün Git, arşiv veya fiziksel dosya rotasını son bayta kadar karşılaştırdım. Güncel Git kökeniyle bağlanan 63 rol 23 ayrı commit/yol çifti kullanıyor. Kaynak02 üçüncü verisindeki 33 girdi sırası, ad, uzunluk, SHA ve fiziksel asıl düzeyinde aynı. Tarihsel 569 rolün yeni delegasyonu eski özgün rol, normal yol ve sıralı üye zinciriyle karşılaştırıldı. Eklenen CRC alanlarını açılmış üye üzerinden doğruladım. Eski Git kökenleri, G2 çalışma ağacındaki RAW/kanonik LF ayrımı ve dış dosyalar için de yaprak eşleşti. 462 Git, 57 dış dosya ve 50 G2 ham dosya rolü var. Bu kontrol tarihsel kararların tamamı için yeni bir esas incelemesi oluşturmaz.

CRC doğrulamasını sıkıştırılmış konteynerin SHA-256 değerine göre önbelleğe aldım. 23 farklı arşivde 1 504 direkt üye açılarak CRC ve uzunluğu doğrulandı. Karşılaştırmalarda her rol kendi zincirini korudu. Son kesin karşılaştırma turu 1 487 üye adımını ve ayrıca 998 uzunluk/SHA eşitliğini denetledi. Gövdelerin okunması için aday dışındaki teslim notu, proof, sonradan eklenecek dosya veya ikinci bir normal ref gerekmiyor. İncelemede kullanılan fiziksel asıllar bağımsız karşılaştırma içindi.

## Güncel roller ve kaynak02

R4 kararının tam 11 850 bayt/d3292672… gövdesi ve 11 üyeli 47e9ce21… yöntem arşivi mevcut. Seçili 03 önerisi ve bağımsız inceleme/proof, önceki 01/02 önerileri ile Root benimsemesinden ayırt edilebiliyor. Karar yalnız R4 normal listener yolundaki gerçek hatasız ham Count0 için yöntem seçiyor ve yedi sonraki kaynak yükümlülüğünü koruyor.

R3 exact v1.1 prompt, tam HIGH rapor/proof ve Root kararı, registered PQG ve integrity çıktıları, faz kararları, başlama kaydı, DoR, dispatch, kaynak/girdi ve dondurulmuş source02 kapanış kaydı okunabilir. Matris, helper kaynak manifesti, reader incelemesi, scratch, köprü ve ata kanıtları 33 fiziksel girdiye bağlıdır. Gerçek ilk hata, CORE, runner/ölçen kayıtları, bağımsız E2, proof ve terminal REWORK karar metni korunmuş. R3 NEG01’de ikinci fazın test exit’i 0, observer/runner exit’i 98 idi. R4 kararı eski ölçümü tekrar sınıflandırmıyor.

R3 STOP ZIP’inin 1 764 684 bayt/f00ea1d9… gövdesi yükte bir kez var. İçindeki O3/FROZEN-R3-PREPARATION-SOURCE-02.zip 115 131 bayt/69b7550e… ve 12 üyeli. Üç program, üç veri, 19 936 bayt/d4056843… manifest, iki fark, iki AST kaydı ve handoff önceki bağımsız incelemedeki 12 asılla byte-eş. R2 SOURCE01 ve R1 SOURCE04 tarihsel kalır. Ayrı R1 STOP ZIP’i 3 121 281 bayt/1690fde4… gövdesiyle mevcut. Güncel SOURCE02, tarihsel normal teslim ve tam 85 üyeli hazırlık ZIP’inin bağımsız üst yük kopyası yok. Hazırlık ZIP’inin seçilen yaprakları tam sağlanıyor.

## Üç reçetenin bağımsız yeniden üretimi

| Yeniden üretilen asıl | Bayt | SHA-256 |
|---|---:|---|
| Sekiz case’in tarihsel 546 satırlı köprüsü | 1 353 148 | dc18a3180bcdc1c0474f18c6433f8cbcb773b5e0e253a50367f91d6f044ebed4 |
| Sekiz case’in tarihsel 21 ata kontrolü | 44 104 | fe37cd1a5bd60795bf179274ddd0d84fd90e13e47f08a46a01e2917baff76691 |
| R3 normal ZIP, prompt ve 66 kaynak | 11 132 439 | 565b9a693715274dc34f0178e67693aabe64c6fed05536e60aaaf3b8fe8d9565 |

İki JSON gövdesini eski G3 içindeki beyan edilen temel dosya ve yeni taşıyıcıdaki gerçek R3 matrisiyle bellekte ürettim. Case sırası, çalışma ağacı yolu, tam dizin bileşeni dönüşümü, anahtar sırası, UTF-8 ve son LF korundu. İkisi de özgün dosyayla byte-eş.

ZIP için önce her girişin baytını kendi taşıyıcı rotası veya G3 blobuyla eşledim. Ardından bağımsız inceleme koduyla bellekte Python 3.13.17/zlib 1.3.1, beyan edilen giriş sırası, sabit zaman, POSIX nitelikleri ve DEFLATE seviye 6’yı kullanarak arşivi yazdım. Bütün ZIP özgün teslimle byte-eş. Normal üretici stdout’u ayrı fiziksel rol olarak 6 511 bayt/39d1c03a… ile eşleşti. Gelecekte farklı bir ZIP yazıcısıyla yalnız açılmış içeriği eşlemek ham arşiv eşitliğini kanıtlamaz.

## Yer ve sonraki sınır

Önerilen tek yol docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip. Üst dizin gerçek G3 ağacında mevcut, adlı yaprak bu ağaçta henüz yok. Manifest, yeni taşıyıcının kendi SHA-256 veya Git blob kimliğini kendi içine koymuyor. Beklenen yeni commit/tree, normal üreticinin gerçek N ve digest’i, selector/546 ve complement ölçümü, sekiz yeni managed scratch ile fiziksel girdileri gelecek aşamalara bırakılmış. Dated R3 sayıları veya GO’ları R4 için geçerli kılınmamış.

Bu inceleme ZIP yerleşimi ve kanıt erişilebilirliğiyle sınırlıdır. Üretim, test, observer, classifier veya aday hazırlama programları çalıştırılmadı. Okuma ve bellek içi yeniden üretim dışında yalnız dış inceleme raporu ve proof yazıldı. HEAD/çalışma ağacı temizliği veya remote freshness için yeni canlı ölçüm yapılmadı. Gerçek G4 oluşumu, yeni normal HIGH/gate, hazırlık GO, bağımsız kaynak kapanışı ve ölçüm GO kendi aşamalarında doğrulanmalıdır. Fiilî model/efor ölçülmedi.
