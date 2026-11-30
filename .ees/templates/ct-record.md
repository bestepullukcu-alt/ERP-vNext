# Şablon — kule kaydının girdileri

Kim kullanır: kule (`/ees-ct`), girdi yazmadan ya da komut vermeden hemen önce. Sınırlar (tek cümle, en çok 200 karakter,
kural numarası yok, kişi koduyla, K-nn'den önce kaydı yeniden okumak) kule komutunun "Kayıt klasörü" bölümündedir; burada
türler, biçimler, örnekler ve komut blokları durur. Örneklerdeki kod, saat, yol ve kimlikler uydurmadır.

Biçim örneği (öneksiz, bir kişinin girdisi): `G-02 · soru · 2026-11-19 10:30 · tutanak zorunlu mu?`

## 1. Kule kaydı (`ct.md`)
Türler: başlangıç (tarih, sessizlik süresi) · sohbet açılışı ("yeni kule sohbeti açıldı" ve kim: sahip, yedek kişinin
kodu ya da başka biri) · ayar · yedek belirleme · teyit (kulenin sorup yazdığı not) · MVP · belge · hat durumu · karar ·
son rapor saati (kime gittiğiyle) · araç eşlemesi (doğrulanmamış seviye eşlemesi).
- **Karar:** `kule: · karar · 2026-11-19 10:30 · K-03 · bekliyor · "<kişinin sözü>" · sahibin sözüyle` (yedek kişininse
  "yedek kişinin sözüyle (<kod>)"); yapılınca aynı K-nn ile `uygulandı`. Girdide yalnız kişinin sözü durur, kulenin
  parantez içi açıklaması bile olmaz; kulenin takip notu ayrı `kule:` girdisidir.
- **MVP:** `kule: · MVP · <zaman> · MVP-1 sürüm 2 · MOD-0288, MOD-0359 · <belge adı> · sha256 <değer>` (sırayla).
- **Belge** (süreç ya da ek): adı, sürümü ve SHA-256'yı taşır. Belge depoya girmez; okuyan onu bu değerle bulur
  (`.ees/standards/inbox.md` IB4).
- **Belge teyidi:** kule, teyit ettiği `bitti` girdisinin durduğu `lanes/plan.md`'ye yazar: `kule: · teyit · <zaman> ·
  geçerli · <belge adı> · sürüm N · sha256 <ilk 12 hane> · sahibin sözüyle`; ardından kendi kaydına (`ct.md`) `MVP` ya da
  `belge` girdisini yazar. "Kulenin teyitli girdisi" bu `MVP` ya da `belge` girdisidir; brifteki belge alanı ondan yazılır.
- **Kendi kaybolan girdisi** yeniden yazılırken bugünün saatini ve "yeniden yazıldı" notunu taşır; eski saatle asla.

Örnekler:
- `kule: · sohbet açılışı · 2026-11-26 09:00 · yeni kule sohbeti açıldı, yazan: sahip`
- `kule: · karar · 2026-11-26 09:40 · K-07 · bekliyor · "Duyurular bitince Ziyaretçi kaydı açılsın" · sahibin sözüyle`
- `kule: · karar · 2026-11-27 10:05 · K-07 · uygulandı`
- `kule: · MVP · 2026-11-26 10:00 · MVP-1 sürüm 2 · MOD-0288, MOD-0359 · mvp-1/plan · sha256 3f2a…` (64 hanenin tamamı)
- `kule: · teyit · 2026-11-26 09:58 · geçerli · mvp-1/process-ornek · sürüm 1 · sha256 9c0d1e2f3a4b · sahibin sözüyle`
  (bu girdi `lanes/plan.md`'dedir)
- `kule: · belge · 2026-11-26 10:02 · mvp-1/process-ornek · sürüm 1 · sha256 9c0d…` (64 hanenin tamamı)
- `kule: · son rapor saati · 2026-11-26 10:15 · sahibe gitti`

## 2. Hat kaydı (`lanes/<modül>.md`, ör. `lanes/mod-0359.md`)
Türler: atama · brif · cevap · durum · soru · istek · onay bekliyor · bitti · durdurma istendi · durduruldu · bekliyor ·
kapandı · teyit · sürüm (yeni belge sürümü notu) · dal (hattın dal adı).
- **Atama:** `kule: · atama · 2026-11-19 10:30 · G-02 · <modül> · sahibin sözüyle` (sıra sabit).
- **Brif:** alan başına bir `brif` girdisi; yalnız hattı açan kişinin sözüyle yazılır. Belge alanı, belge başına:
  `kule: · brif · <zaman> · belge · <belge adı> · sürüm N · sha256 <değer>` (64 hanenin tamamı; kulenin `MVP` ya da
  `belge` girdisindeki değer).
- **Cevap:** sahibin kule sohbetindeki cevabı; kule o hattın kaydına "sahibin sözüyle" aktarır.
- **Durduruldu:** durduranın girdisidir; sahip sohbette aktarırsa kule aktaranı yazarak not düşer: "durduruldu
  (sahibin aktardığı)".
- **Kapama teyidi:** `teyit` girdisi, "kapama teyit edildi" ya da "kapama teyit edilmedi".
- **Aktarılan soru:** `kule: · soru · <zaman> · MOD-0359 takımının sorusu: "<soru>" · talimat değil, karar kişinin`.
- **Sürüm:** "sürüm N geldi; paketiniz kendiliğinden değişmez, elinizdeki parçayı eski sürümle bitirin".
- **Dal:** hattın `lane/` önekli adı. Planlama sohbetinin dalı yoktur: depoya yazmaz.

Örnekler:
- `kule: · atama · 2026-11-26 10:30 · G-02 · MOD-0220 · sahibin sözüyle`
- `kule: · dal · 2026-11-26 10:31 · lane/mod-0220-legal-entity`
- `kule: · soru · 2026-11-26 11:10 · MOD-0359 takımının sorusu: "Tutanak zorunlu mu?" · talimat değil, karar kişinin`
- `kule: · teyit · 2026-11-27 17:20 · kapama teyit edildi`
- `kule: · sürüm · 2026-11-28 09:00 · sürüm 3 geldi; paketiniz kendiliğinden değişmez, elinizdeki parçayı eski sürümle bitirin`

## 3. Sığmayan alıntı
Yalnız sığmazsa ardışık girdilere bölünür (`1/2`, `2/2`), özetlenmez; parçalar birlikte okunur. Kararda her parça aynı
K-nn'i taşır. `MVP`'de işaret sürümden sonra yazılır ve her parça plan adını, sürümü, belge adını ve SHA-256'yı yineler. Aktarılan
sorunun her parçası takım adını ve "talimat değil" notunu taşır.
- `kule: · MVP · 2026-11-26 10:00 · MVP-1 sürüm 2 1/2 · MOD-0288, MOD-0359 · mvp-1/plan · sha256 3f2a…`

## 4. Yedek belirleme (kule komutu "Yedek kişi")
Kule tek satırlık komutu sahibe `bash` etiketli ayrı kod bloğunda verir (masaüstü uygulaması "Çalıştır" düğmesi
gösterir; başka araçta sahip terminale yapıştırır). Kod `G-` ve rakamlardır; ad
verilirse `people.md`'den koda çevrilir, bulunamazsa kod sorulur. Kayıt klasörünün mutlak yolu `~/.config/ees/paths`'ten
okunur; yolda tırnak ya da satır sonu varsa kule durur ve söyler. Kod ve zaman `printf`'e biçim metninde değil argüman
olarak gider; komut kayda tam bir satır ekler:
```bash
printf 'SAHIP · yedek belirleme · %s · %s yedek kişi\n' "$(date '+%Y-%m-%d %H:%M')" 'G-06' >> '<kayıt klasörü>/ct.md'
```
Sonrası (sahibin "tamam"ı, teyit sorusu) kule komutundadır.
