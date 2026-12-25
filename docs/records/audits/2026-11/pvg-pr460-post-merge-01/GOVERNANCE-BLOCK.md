# MOD-0230 tarihsel kabul kapısı

**Karar** — 25 Kasım doğrulaması altı tarihsel ACCEPTED satırını bloke ediyor. Ana dalda ilk kez görülen dört yeni MOD-0230 onayı, sabit kabul kaydının değerlendirilmesinde kullanılan üretim önek koşulunu bozdu. Altı satırın her birinde aynı zorunlu ret koşulunu Git nesnelerinden ölçtük. Parent DL12 için satır hatası bildirilmedi. Kuyruğun bütünü için çıkış 1 geçerlidir.

## Hangi girdi değişti?

| Ana çizgi veya kayıt | MOD-0230 onay satırı | Sabit kayıt bugünkü ana çizginin zincirini içeriyor mu? |
|---|---:|---|
| Eski main `58eb6fa90`, `ca11bb1bd`, birleşmenin gerçek ilk ebeveyni `84052c60e` | 10 | Altı kayıtta da evet |
| DL8, DL3A, DL3C, DL3D, DL4D kayıt ref’i `3ed5cb00a`; DL3B kayıt ref’i `f048aa327` | 10 | Tüm sütunlar önceki main'in 10 satırıyla aynı sırada |
| PR #460 sonrası main `22d30cc75b75215c6efc3094cebe0ef9c0c470b6` | 14 | Altı kayıtta da hayır |

Her iki tarihsel commit ve altı kayıt Git’te okunuyor. Paket, kayda bağlı commit’te, doğrulanan kod commit’inde ve kayıt commit’inde altı kez aynı SHA-256’yı veriyor: `1ba986621d2e7b406ae66891e9838067a1aa08eba674cd3c25e0f8edc9e3e9f5`. İlk 10 onayın satır içerikleri ve sıraları korundu. Ek satırlar sırasıyla `approve 729ac909`, `approve 186ad967`, `approve ea4ff430`, `approve d20813b2`. Bu 14 satırda `revoke` sayısı sıfır. Altı kabul satırının bütün alanları d6, b563, M ve çalışma kuyruğunda aynı. Dört denetim betiğinin Git blobları da d6, b563 ve M’de aynı.

## Üretimde ret nasıl oluştu?

1. `scripts/ct_queue.py:1401–1423` strict kuyrukta her ACCEPTED satırının `yol@commit` kaydını `acceptance_record.run_check` ile değerlendirir.
2. `scripts/acceptance_record.py:380–403,859` onay satırlarını kaydın sabit commit’inde okur. Bugünkü ana çizgiyle ortak atayı inceleme satırları için dayanak yapar ve bugünkü olumsuz incelemeleri de dikkate alır. Bugünkü M ile ortak ata, her iki kayıt için kendi sabit commit’idir. Paket baytları eşleşiyorsa üretim `pack_approval.evaluate(..., deferred=True, anchor=...)` çağrılır.
3. `scripts/pack_approval.py:77,202–207,1582–1607` ana çizgiyi önce `origin/main` olarak seçer. Aynı paketin bugünkü ana çizgideki **bütün onay ve iptal satırlarının**, kayıt ref’indeki zincirin başında, bütün sütunlarıyla aynı sırada bulunmasını ister. İnceleme satırlarına verilen `anchor` bu karşılaştırmada kullanılmaz. Altı kayıt için `record_rows[:14] == main_rows` yanlıştır. Üretim fonksiyonu sorun listesine önek uyumsuzluğunu ekler ve genel “onay dosyası güvenilmez” sonucunu üretir. `acceptance_record` son sonuç satırını seçer ve `ct_queue` ENGEL/sonuç ayrıntısını 400 karakterle sınırlar.
4. `pack_approval.py:589–618` tarih boyunca satır silme, değiştirme, yeniden sıralama ve birleşme ebeveynlerini ayrıca denetler. Yerel önek uyuşmazlığı GitHub yanıtından, önbellekten, worker dal adlarının varlığından ve başka bir ek hatadan bağımsız olarak reddetmeye yeter. İlk stdout tek başına bütün iç sorun satırlarını listelemez. Kayıt nesneleri okunabildi ve ret, ölçülemeyen GitHub kotası için kullanılan çıkış 2 dalına girmedi. `acceptance_record.py:1734–1764` örnekleri başka paketin sonraki inceleme satırını ve aynı paketin güncel iptalini ayrı ele alır.

## Önceki ve güncel yürütmeler

- D6 ile taşınan `pvg-rev22-final-preparation-01/REPORT.md`, tam kuyruk yürütmesini `781ffe8eef92054265d7eedbe182c736584a191d` ve main `58eb6fa90` üzerinde belgeliyor. D6 için bu kaynakta ileri sürülen kanıt sürekliliktir. D6’da yeni tam çalıştırma bu incelemede doğrulanmadı.
- 24 Kasım’da `b5639b256` için `pvg-pr460-main-sync-01/QUEUE-VALIDATE-02.capture.json` ve hash’i doğrulanan stdout gerçek çıkış 0, sıfır hata ve uyarı gösteriyor. Dal zaten 14 satır taşıyordu; o gün ana çizgi hâlâ 10 satır taşıyordu. 25 Kasım’da `PARENT-QUEUE-VALIDATE.capture.json` 08:10:39–08:24:50 UTC, çıkış 1, altı hata ve sıfır uyarı kaydetti. İlk stdout SHA-256 `57070ddaf9b06b0d616515372fb999cec9119f833b3d96e121ce42616803245e`.
- 25 Kasım M üzerinde güncel rev22 HIGH strict pack çıkış 0 verdi. Ana dal ürün CI kanıtları ayrı dosyalarda korunuyor. Bu sonuçların ölçtüğü commit ve paket sürümü, tarihsel altı kaydın bugün hangi kuraldan geçeceğini çözmez.

## S-86 ve altı kabul kaydının kapsamı

Kartın §4 S-86 maddesi (699–702. satırlar) kabulü main’deki güncel onaylı pakete bağlar. Dağıtımdan sonra değişen sürüm için kanıt, yeni sürümü taşıyan commit’te yeniden alınır. Tarihsel emsal özellikle güçlüdür. DL8’in 06 kaydı 28. satırda AC-16 aynı kalmasına rağmen 14’ten 15’e geçişte yeni koşu alındığını açıklar. DL3A/C/D ve DL4D’nin geçerli kayıt yolları aynı geçişi kaydeder. DL3B’nin 04 kaydı, 03 kaydında aynı koşuya bağlanamayan tarama kanıtını yeni koşuyla tamamlamıştır.

| İş | Ölçüt ve ölçüm | Kayda bağlı seviye | Rev15 → rev22 ölçüt satırı |
|---|---|---|---|
| DL8 | AC-16, Gateway rotaları ve 401 cevabı | E3 | Birebir aynı |
| DL3A | AC-8, açılış reddi ve hazır olma | E3 | Birebir aynı |
| DL3B | AC-9, yapılandırma taraması ve aynı koşuda açılış reddi | E3 | Birebir aynı |
| DL3C | AC-8, eksik/boş ortam adında açılış reddi | E3 | Birebir aynı |
| DL3D | AC-10, bayrak için eksik/bozuk referansta ret | E3 | Birebir aynı |
| DL4D | AC-34, seçenek endpoint’i, kimlik ve kiracı sınırları, Gateway yanıtı | E4 | Birebir aynı |

Rev22 paketi 37–39. satırlarda eski sürüme bağlı kayıtları kendi tarihleriyle korur. 156. satır bu revizyonun daha önceki bir kabul satırını tekrar açmasını veya yeniden yazmasını yasaklar. Aynı paketin tarihsel açıklaması 418–420. satırlarda eski kayıtları tutma ile yeni koşuyla güncel sürüme bağlamayı birlikte tarif eder. Rev22 için 23 Kasım doğrudan sahip kararı tam 27 dosyalık değişikliği kapsar. Bu kaynakların hiçbirinde eski kabulün rev22’ye kendiliğinden devri, altı eski kayıt için yeni koşu veya kuyruk kapısı muafiyeti yoktur. REP-001’in `supersedes` alanı, aynı kuyruk/WP/modül için tek yetkili ardıl kayıt zincirini tanımlar. Eski kayıt dosyası korunur.

**Yorum** — Mevcut kaynaklar, bugün geçerli altı ACCEPTED iddiası için güncel onaylı sürümde kanıt gereğini destekliyor. Salt tarihsel bir kaydın kendi gününde ne söylediğini aktarmak ayrı bir iddiadır. Üretim kapısı bugün kuyruktaki yetkili `record` bağını doğruluyor. Bu olay tek başına global guard kusuru göstermiyor. Önek karşılaştırmasının yeni sürüme ait olumlu onaylarda da çalışması, açık S-86 emsaliyle birlikte değerlendirilmelidir.

## Sonraki karar

Kuyruk doğrulamasını bloke tutun. PVG sahibi ve CT için ayrı bir **rev22’ye yeniden bağlama kapsamı** hazırlayın. Her WP’nin mevcut `record`, `module_pack`, doğrulanan commit, kanıt, liste ve `supersedes` bağları `PROOF.json` içindedir. Önerilen iş, beş E3 ve bir E4 için güncel kaynakta hangi koşunun ve bağımsız kabulün gerektiğini, hangi ölçümün mevcut host/erişim yetkilerine sığdığını ve hangi adımın ayrı yetki beklediğini belirlemektir. Bu kapsam açıkça yetkilendirildiğinde uygun izole koşulda gerçek kanıt alınır, eski dosyayı koruyan yeni kayıt sunulur ve CT güncel doğrulamayı uygular. Güvenli ölçüm sağlanamayan WP bloke kalır. Gerçek tenant verisi, operasyon, ortam değişikliği ve sınırsız E4 bu kararla açılmaz. Guard, geçmiş, onay, iptal ve olumsuz inceleme kontrolleri korunur. Parent E2 için mevcut ürün kanıtıyla kuyruğun tamamını yayımlama kararı ayrı tutulur.

`PROOF.json` satır özetlerini, Git blob kimliklerini, her kaydın iki kaynak ref’ini, kuyruk ve paket ölçümlerinin tam dosya yollarını ve gerçek byte hash’lerini içerir. İnceleme Git nesnesi okuması ve önceden alınmış çıktılarla sınırlıydı. İstenen model/çaba GPT-6.2-astra/high, çalıştırılan model/çaba bağımsız ölçülmedi.


## CT tarafından alınan doğrudan üretim ölçümü

acceptance_record.py ile aynı ref/anchor koşullarında gerçek pack_approval.evaluate çağrısı 1 döndü. Ref ve anchor3ed5cb00a5cbdbb595f8a349cc67e3f9b3048053; main22d30cc75b75215c6efc3094cebe0ef9c0c470b6. Tek açıklama: bu sabit ref, main’deki aynı paketin güncel approve/revoke zincirinin tamamını içermiyor. Mock, monkeypatch, araç/ledger değişikliği veya archive ref silme yapılmadı. Ham stdout SHA256 dff1494910a498ac783b39f0e773d2a37aaed351817aada474fede24841cc711; dış EXACT-LEGACY-EVALUATE.json çağrı kaynaklarını ve gerçek zamanlarını içerir.

Yeni kapsam taslağı: ../../../../roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md. Taslak onay/yürütme değildir; eski altı kabul değiştirilmedi.
