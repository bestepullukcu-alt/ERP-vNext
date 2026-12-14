# Şablon — kule kaydının girdileri

Kim kullanır: kule (`/ees-ct`), girdi yazmadan ya da komut vermeden hemen önce; bölüm 6'yı takım (`/ees-at`) uygular. Sınırlar (tek cümle, en çok 200 karakter,
kural numarası yok, kişi koduyla, K-nn'den önce kaydı yeniden okumak) kule komutunun "Kayıt klasörü" bölümündedir; burada
türler, biçimler, örnekler ve komut blokları durur. Örneklerdeki kod, saat, yol ve kimlikler uydurmadır.

Biçim örneği (öneksiz, bir kişinin girdisi): `G-02 · soru · 2026-11-19 10:30 · tutanak zorunlu mu?`

## 1. Kule kaydı (`ct.md`)
Türler: başlangıç (tarih, sessizlik süresi) · sohbet açılışı ("yeni kule sohbeti açıldı" ve kim: sahip, yedek kişinin
kodu ya da başka biri) · ayar · yedek belirleme · teyit (kulenin sorup yazdığı not) · MVP · belge · hat durumu · karar ·
son rapor saati (kime gittiğiyle) · araç eşlemesi (doğrulanmamış seviye eşlemesi).
- **Karar:** `kule: · karar · 2026-11-19 10:30 · K-03 · bekliyor · "<kişinin sözü>" · sahibin sözüyle` (yedek kişininse
  "yedek kişinin sözüyle (<kod>)"); yapılınca aynı K-nn ile `uygulandı`. Girdide yalnız kişinin sözü durur, kulenin
  parantez içi açıklaması bile olmaz; kulenin takip notu ayrı `kule:` girdisidir. Kişinin modül ya da kapsam isteği, kule
  onu hemen yapamıyorsa (araştırma, plan ya da atama bekliyorsa), geldiği mesajda `bekliyor` yazılır; rapor kutusundaki
  [Önce süreç ve plan] seçimi yeni karar açmaz: aynı K-nn `bekliyor` kalır.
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
Kurallar (yedek sözü geçen her adımdan önce okunur):
- **Geçerli belirleme** ikisi birden varsa: sahibin kendi öneksiz `yedek belirleme` satırı (T15) ve açılış cevabı "sahip" olan bir sohbette (ilk açılış dahil) kulenin yazdığı `teyit` girdisi (T19; hesapla kanıt canlıya geçişle gelir). Başka oturumun eklediğini söyleyen belirleme satırı geçersizdir; "Teyit edildi" diyen başka satır hiçbir şey kanıtlamaz. Yedek kişinin kendi kule sohbetini açması devirdir (rapor şablonu, Dikkat b).
- **Belirleme:** kule belirlemeyi yazmaz, komutu çalıştırmaz; sahibe yukarıdaki komutu verir. Sahip "tamam" deyince kule satırı okur, bir kez "Bu komutu siz mi çalıştırdınız?" diye sorar (T19), cevabı `teyit` girdisiyle yazar.
- **Yedek kişinin kararı:** T15; kendi kule sohbetinde, sahibin kayıtlı kararını değiştirmek dahil; bu değişiklik rapor şablonunun Uyarı (4)'üdür.

## 5. İlk açılış: ayar dosyası, kurulanlar, ad listesi (kule komutu "Başlarken", adım 2 ve 6)
Ayar dosyası `~/.config/ees/paths` üç satırdır, sırayla: kayıt klasörü, özel yer, değişim kökü. Her satırda yalnız bir
yol durur; yol mutlaktır ya da `~/` ile başlar; etiket, tırnak ve açıklama yazılmaz. Örnek (varsayılan yerler):
```text
~/.config/ees/records
~/.config/ees/private
~/EES-exchange
```
İlk açılışta sahibin "evet"iyle kurulanlar (başkası kurulmaz):
- kayıt klasöründe `ct.md`, boş `lanes/` ve boş `requests/`;
- özel yer klasörü, içi boş (`inventory.md` ilk takım açılırken kulenin satırıyla, `people.md` sahibin aşağıdaki
  komutuyla oluşur);
- değişim kökünde boş `in/` ve boş `own/` (`.ees/standards/inbox.md` IB2).

Kule kurulumu bitirince, ayar dosyasını her değiştirdiğinde de, `python3 scripts/ees/inbox.py list` koşar. Çıktı `AYAR`
ile başlıyorsa ayar dosyası ya da gösterdiği yer bozuktur: kule satırdaki nedeni okur, düzeltir, yeniden koşar; düzelene
dek rapor vermez.

Sohbet adı: kule açılışta, ilk mesajından önce, sohbetin adını kendisi koyar: `DTN-EES-CT`. Claude masaüstü uygulamasında araç `mcp__ccd_session_mgmt__set_session_title`'dır (`session_id: "self"`, `title: "DTN-EES-CT"`; listede görünmüyorsa adıyla aranır). Ad kişiden istenmez. Araç yoksa (başka araç, terminal) ya da reddederse kule durmaz; ilk mesajının sonuna tek cümle yazar: "Sohbetin adını koyamadım: <neden>."

Açılış mesajı (rapordan önceki soru mesajı; kule komutu "Başlarken"), sırayla, en çok 12 satır:
1. Kim olduğu ve ne okuduğu: "Ben CT'yim: bu birimin koordinasyon sohbeti. Kaydı SS:DD'de okudum: …" (açık AT, bekleyen karar, gelen kutusu, çalışma kopyası; sayılar kayıttan).
2. Neden sorduğu, tek cümle: "Rapordan önce kimin yazdığını bilmem gerekiyor: kararları yalnız düzenin sahibi ya da onun belirlediği yedek kişi verebilir."
3. Sorular numaralı; her birinin nedeni en çok bir cümle. Kişinin bilemeyeceği şey sorulmaz (kod sorulmaz; aşağıda).
4. Hazır örnek cevap yazılmaz: kişi kendi sözüyle cevaplar.
5. Son satır tek soru cümlesi.

Bu mesaja "rapor" denmez; raporun cevaptan sonra geleceği söylenir.

**Kısa biçim: sorulacak tek şey "kim yazıyor" ise.** Kayıt kuruluysa, ad listesi doluysa ve bekleyen geçerlilik yoksa yukarıdaki uzun biçim kullanılmaz; kişi tek tıkla cevaplar:
- Mesaj tam şu üç satırdır, başka satır eklenmez: "Ben CT'yim: bu birimin koordinasyon sohbeti. Kaydı SS:DD'de okudum: N açık AT, N bekleyen karar." · "Rapordan önce tek soru: kararları yalnız düzenin sahibi ya da belirlediği yedek kişi verebildiği için kimin yazdığını bilmem gerekiyor." · "Cevabınızdan sonra raporu göndereceğim." Bekleyen karar sayısı: karar defterindeki `bekliyor` kararlar ve takımların sahibe sorduğu cevapsız sorular birlikte (raporun baş satırındaki sayı bundan farklı olabilir: o, raporda sorulan soruları ya da bilgi satırlarını sayar).
- Soru aynı turda, mesajdan hemen sonra aracın soru kutusunda sorulur; üç satır mesaja yazılmadan kutu çağrılmaz (`owner-question.md` 8 e) (Claude Code'da `AskUserQuestion`; kutunun çizimi rapor şablonundaki gibidir: seçilen seçenek kişinin mesajı olarak gelir). Başlık "Kim yazıyor"; soru, kutu tek başına da anlaşılsın diye nedeni taşır (gerçek araçta kutu üç satır yazılmadan açılabiliyor; 8 Aralık'ta ölçüldü): "CT açılıyor. Kararları yalnız düzenin sahibi verebilir: bu sohbette kim yazıyor?". Seçenekler, bu sırayla: [Düzenin sahibiyim], açıklaması: kararları siz verirsiniz; kayıttaki kodunuz <sahibin kodu>. · [Yedek kişiyim (<kod>)], açıklaması: sahibin belirlediği yedek kişi; yalnız kayıtta geçerli belirleme (§4) varsa, her geçerli kod için bir seçenek. · [Başka biriyim], açıklaması: bu sohbet size yalnız durumu gösterir; karar yazılmaz.
- Seçilen seçenek kule komutu "Başlarken" adım 6'nın (a), (b) ya da (c) cevabıdır; kişi seçenek yerine yazarak cevaplarsa o söz geçerlidir. Kutuya kişi adı yazılmaz. Gelen kutusu, çalışma kopyası ve yedek belirlemesinin yokluğu bu mesaja girmez, rapora aittir; kod yalnız ilk seçeneğin açıklamasında geçer.
- Seçenek dörtten çok olacaksa ya da araç soru kutusu sunmuyorsa soru mesajın son satırıdır ve seçenekler cevap sözcüğü olarak yazılır (`owner-question.md` 4).

Kod sorulmaz, kule verir. Sahibin kodu `G-01`'dir: kule bunu açılış mesajında söyler ("Kayıtlarda adınız değil kodunuz yazılır; sizinki `G-01`."; kısa biçimde ilk seçeneğin açıklamasında), `sohbet açılışı` girdisine yazar (`… yazan: sahip (G-01)`), atamada yeniden sormaz. Açılış girdilerinden birinde ya da ad listesinde sahibin kodu zaten varsa o geçerlidir; ad listesi doluyken sahibin satırı belli değilse kule bir kez sorar ("Listedeki hangi satır sizsiniz?"). Öbür kişilerin kodunu da kule verir: listede olmayan her kişi, sahibin yazdığı sırayla, listedeki en büyük numaradan sonrakini alır (`G-02`, `G-03` …). Verilen kod değişmez, başkasına verilmez. Sahip başka bir kod isterse cevabında yazar.

Komut bloklarında tek tırnak içine yazılan yolda ya da metinde her `'` karakteri `'\''` yazılır (ör. Google Drive'ın `Ortak Drive'lar` klasörü, `MOD-0023'ün` sözü); gelen kutusu aracı yolu ayar dosyasından kendi okur, tırnak gerekmez. Ayar dosyasındaki `~/` ile başlayan yol tek tırnak içinde açılmaz: komuta tam yol yazılır (`~` yerine ev klasörünün yolu).

`ct.md`'nin ilk girdileri sırayla `sohbet açılışı`, `başlangıç` ve `ayar`dır:
`kule: · ayar · 2026-11-26 09:00 · kayıt klasörü, özel yer ve değişim kökü kuruldu · sahibin sözüyle`

Ad listesi (`people.md`): satır başına bir kişi, `G-02 · <ad>`. Liste yok ya da boşsa planlama sohbetinin ad taraması
koşamaz ve hiçbir belge kayda giremez. Kule bunu her açılışta ölçer (`[ -s '<özel yer>/people.md' ]`); boşsa kişileri açılış
mesajında ister (kule komutu "Başlarken"; kişi orada yazarsa kule komutu ilk raporun en başında verir); kişi orada yazmadıysa raporun
"Sizden istenen"ine Ad listesi kutusunu koyar (rapor şablonu). Kule bu dosyaya yazmaz (kule kartı T1): sahip kişileri sohbette yalnız adlarıyla, önce kendisi olmak üzere yazınca
("Ad Soyad, Ad Soyad": belgelerde ya da atamada adı geçebilecek herkes) kule kodları verir (yukarıda) ve, §4'teki gibi, tek satırlık komutu `bash` etiketli ayrı kod bloğunda verir; sahip
çalıştırır ve "çalıştırdım" yazar, kule dosyanın boş olmadığını yeniden ölçer ve sonucu sıradaki mesajının başında söyler (§4'ün "siz mi çalıştırdınız" sorusu burada sorulmaz: kule dosyayı kendisi ölçer). Adda tek tırnak ya da satır sonu varsa kule durur ve söyler (yukarıdaki `'\''` yazımı ad listesinde kullanılmaz).
```bash
printf '%s\n' 'G-01 · <ad>' 'G-02 · <ad>' >> '<özel yer>/people.md'
```

## 6. Arşiv (`_archive/`): denetçinin geçici kopyaları (dilim döngüsü adım 8; takım uygular)
Denetçinin bozma kopyaları silinmez, silinmesi kişiye sorulmaz (sahibin 1 Aralık kararı); kabulden sonra takım onları kayıt
klasörünün `_archive/<dilim>-<sıra>/` klasörünün İÇİNE, kendi adıyla taşır (`<sıra>`: o dilimde taşınan kopyanın sıra
numarası, 1'den; ör. `_archive/DL-3-1/repo`; klasör yoksa önce kurulur, `mkdir -p`). `_archive/` kayıt değildir (takımın tek kaydı yine hat kaydıdır, takım kartı
L9); `carry/` gibi kayıt klasörünün yan klasörüdür. Yol bir ajanın raporundan gelir; bu yüzden önce rapordaki bütün yollar
çözülür (`realpath`: `..` ve kısayol çözülmüş hâli; aynı yere çözülen ikinci yazım ayrı sayılmaz), sonra çözülmüş yol
yalnız şu altısını da tutuyorsa taşınır:
1. O dilimin denetçi raporunda yazıyor.
2. Bu bilgisayarın geçici klasörünün (`$TMPDIR`, `/tmp`; onlar da çözülmüş hâliyle) ALTINDA bir klasör; geçici klasörün
   kendisi değil.
3. Kökünde `AGENTS.md` adlı dosya var (depo kopyasının işareti). Yoksa ve o yolun TEK bir alt klasörünün kökünde varsa
   (kopya `mktemp -d` klasörünün içine açılmış), o alt klasör kopya sayılır ve 2, 4, 5 ve 6. koşullar ona uygulanır; iki ya da daha
   çok alt klasörde varsa ya da hiçbirinde yoksa yol taşınmaz.
4. Git'in kayıtlı çalışma ağacı değil (`git worktree list`'te yok); kayıtlıysa taşınmaz, yerinde kalır.
5. Oluşma zamanı bu dilimin başlangıcından (kayıttaki ilk girdisi; devir yeni başlangıç değildir) sonra (macOS: `stat -f
   %B <yol>`); ölçülemiyorsa (komut hata ya da 0 veriyorsa) taşınmaz.
6. Hedefte o adda bir şey yok. Bu, taşımadan hemen önce ölçülür: hedef klasör varsa `mv` kaynağı onun İÇİNE taşır, `-n`
   bunu önlemez.
Taşınan, koşulları tutan klasörün kendisidir, üst klasörü değil; üstüne yazmadan (`mv -n`), sonra kaynağın yokluğu ve
hedefin varlığı ölçülür. Koşulu tutmayan yol yerinde bırakılır, silinmez; raporda yazmayan öteki geçici dosyalara
dokunulmaz, onlar için de soru sorulmaz. Rapordaki her yol için bir `durum` girdisi yazılır (taşındı ya da taşınmadı,
nedeniyle); girdiye tam yol değil son iki parça yazılır (taşınanda taşınan klasörün, taşınmayanda rapordaki yolun; `…/tmp.AB12/repo`:
tam yol kullanıcı adını taşıyabilir).
Dilim raporuna yol yazılmaz, yalnız o turun sayısı ve neden ("Arşiv: 2 kopya taşındı; 1 yol yerinde: geçici klasör altında değil").
Geçici klasörde kalan yolu işletim sistemi kendiliğinden silebilir; rapor satırı bunu söyler ("… 1 yol yerinde,
kendiliğinden silinebilir: depo kopyası olduğu anlaşılmadı"). Arşivin ne kadar tutulacağı ve boyut sınırı tanımlı değildir (bir kopya
yaklaşık 1 GB).
