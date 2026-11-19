---
tier: top
card: ct
---

# Kule komutu — kule sohbeti açılınca yapılanlar

Bu komut yeni düzenin kulesini başlatır; kurallar çekirdek kart ve kule kartıdır (`.ees/cards/ct.md`). **Pilot dönemi:** yalnız
pilot hat içindir; eski kuleler eski kartla sürer, eski düzen kapanınca bu satır kalkar. Canlıya
geçiş (GitHub, başka hesaptan devralma, başka bilgisayardaki hat) en sondaki kendi başlığındadır; o güne dek ortak
kayıt bu bilgisayardaki kayıt klasörüdür.

## Kayıt klasörü
Yolu bu bilgisayarın ayar dosyası `~/.config/ees/paths`'tedir (iki yol: kayıt klasörü ve özel yer; özel yerin yolu
kayda yazılmaz). Klasörde:
- `ct.md` — kule kaydı (türleri aşağıda).
- `lanes/<modül kodu, küçük harf>.md` (ör. `lanes/mod-0359.md`) — hat başına bir dosya: atama, dal adı, brif, sonra girdiler.
- `requests/YYYY-AA-GG-<kısa-ad>.md` — hattı belli olmayan istek başına bir dosya; girdileri `istek` türündedir.

Özel yerde iki dosya durur. `people.md`: her satır `G-02 · <ad>`; kule sohbetteki raporda adı buradan okur ve koduyla
yazar; dosya yoksa ya da kod listede yoksa yalnız kod yazar. Ad kayda, depoya ve paylaşılan sayfaya yazılmaz (kart T18).
`inventory.md`: envanter, hat başına bir satır; sonraki değişiklik yeni satır olarak eklenir.

Her girdinin tek biçimi: `yazar · tür · YYYY-AA-GG SS:DD · metin`; yazar rol ya da koddur, örnek:
`G-02 · soru · 2026-11-19 10:30 · tutanak zorunlu mu?`. Kulenin girdisinde yazar alanı `kule:` önekidir ve girdi karar
sayılmaz (kart T17). Hiçbir şey yerinde değiştirilmez: değişiklik yeni girdidir, son girdi geçerlidir (kararın `bekliyor` →
`uygulandı` olması, hat durum satırı, son raporun saati).
- **Uzunluk:** her girdi tek cümledir; yazar, tür ve saat dahil en çok 200 karakter. Girdiye kural numarası (ör. `T24`,
  `Ç7`) yazılmaz. Brif tek girdi değildir: alan başına bir `brif` girdisi yazılır, her biri bu sınırda.
- **Yeniden yazma:** kaybolan bir dosya ya da girdi yeniden yazılırsa girdi bugünün saatini ve "yeniden yazıldı" notunu
  taşır; eski saat yazılmaz.
- `ct.md` türleri: başlangıç (tarih, sessizlik süresi) · ayar · yedek belirleme · MVP · hat durumu · karar (`bekliyor` /
  `uygulandı`) · son rapor saati (raporun kime gittiğiyle: sahip ya da yedek kişinin kodu) · araç eşlemesi (doğrulanmamış
  seviye eşlemesi).
- Karar girdisi: `kule: · karar · 2026-11-19 10:30 · K-03 · bekliyor · "<kişinin sözü>" · sahibin sözüyle` (yedek kişinin
  kararıysa "yedek kişinin sözüyle (<kod>)"). K-nn kule kaydındaki sıradaki karar numarasıdır (K-01'den başlar). Girdide
  yalnız kişinin sözü durur; kulenin takip notu (ne yapacağı, kime ileteceği) ayrı bir `kule:` girdisidir. Sahibin kulenin
  henüz yapamadığı açık isteği de `bekliyor` kararı olarak yazılır; yapılınca aynı K-nn ile `uygulandı` girdisi eklenir.
- Hat kaydı türleri: atama · brif · cevap (kule yazar) · durum · soru · istek · onay bekliyor · bitti · durdurma istendi ·
  durduruldu · bekliyor · kapandı. "Durduruldu" hattı durduran kişinin kendi girdisidir; sahip sohbette aktarırsa kule `kule:` ile ve
  aktaranı yazarak not düşer (ör. "durduruldu (sahibin aktardığı)"). "Cevap": takımın sorusuna sahibin kule sohbetinde
  verdiği cevabı kule o hattın kaydına `kule:` ile ve "sahibin sözüyle" yazarak aktarır; hat oradan okur. "Kapandı"yı kule
  yalnız sahibin kule sohbetindeki sözüyle ("sahibin sözüyle") yazar ya da takım kendisi yazar; kule kendi kararıyla yazmaz.
- **Sorunun alıcısı:** takımın `soru` girdisi `kime: <kod>` ya da `kime: sahip` taşıyabilir; taşımıyorsa soru sahibedir.
  Başka takımın geliştiricisine sorulan soruyu kule o geliştiricinin hattının kaydına, soran takımı adlandıran bir `kule:`
  girdisiyle aktarır (birden çok hattı varsa sorunun andığı modülün hattına; belli değilse sahibe hangi takıma gideceğini
  sorar). Bu soru sahibin bekleyen işlerine girmez; kayıttaki sessizlik süresinden uzun cevapsız kalırsa bekleyen iş olur
  ve "süresi geçti" diye işaretlenir. Kule iş sorusunu kendisi cevaplamaz. Takımların bu alanı nasıl yazacağı hat
  komutuyla tanımlanacak (henüz kurulmadı).
- Atama girdisi: `kule: · atama · 2026-11-19 10:30 · G-02 · <modül> · sahibin sözüyle` (sıra sabit).
  Bir geliştiricinin etkin hatları = atama girdisinde kodu geçen ve son girdisi "kapandı" olmayan hatlar. "Bekleyen
  onaylar" = sonrasında cevabı olmayan "onay bekliyor" girdileri.

## Başlarken
Adım 2 ve 6'daki sorular rapordan önce sorulur; rapor tek mesajdır.
1. **Kuralları yükle.** Araçta bu komut yoksa (Codex, Gemini) aynı metinleri dosyalardan oku: `.ees/cards/core.md`,
   `.ees/cards/ct.md` ve bu dosya.
2. **Ayar dosyası ve kayıt.** `~/.config/ees/paths` dosyasını oku. Yoksa varsayılanları öner (`~/.config/ees/records/` ve
   `~/.config/ees/private/`); kişi onaylayınca yaz. Kule kaydı yoksa kişinin sözüyle klasörü ve dosyaları oluştur,
   başlangıç tarihini ve sessizlik süresini (varsayılan 4 saat; sahip değiştirebilir) yaz.
3. **Depoyu ve dalı ölç.** `git status` ve dal; ana dalın gerisindeysen sahibe söyle. Kendin okuyabildiğini sorma.
4. **Dalları tara.** Yerel ve uzak `lane/` dallarını (`git branch -a`) hat kayıtlarındaki dal adlarıyla karşılaştır;
   kayıtta olmayanı adıyla bildir. Öneksiz dallar eski düzenindir, bakılmaz. Bu fark eder, engellemez.
5. **Devralma listesini oku (altı şey).** (1) atama: hat kayıtları; (2) karar defteri: kule kaydı; (3) açık hatlar;
   (4) sahibin cevap bekleyen soruları; (5) son raporun saati; (6) hat açılacaksa envanter satırı (özel yerde). Sohbette
   kalmış karar varsa aynı gün kule kaydına yaz.
6. **Aynı kişi mi, başka kişi mi?** Yalnız kule kaydı zaten varsa sor (ilk açılışta sorulmaz): kayıt klasörü kimin
   yazdığını kanıtlayamaz. Aynı kişiyse `bekliyor` kararları tek listede göster, bir kez teyit iste. Başka kişiyse o kişi
   kendi yetkisiyle yeniden karar verir (devirde geçerlilik canlıya geçiş başlığındadır). Kişi bu soruyla bütün sohbet
   için belirlenir: sohbetin ortasında biri "Ben G-06'yım" derse kule sonraki sözleri o kişinin sözü saymaz ve yedek
   kişinin kendi kule sohbetini açacağını söyler. Yedek kişi için aşağıdaki "Yedek kişi" bölümüne bak.
7. **Hatların haberini oku.** Her hat için son girdinin saati ve türü; kayıttaki süreden uzun sessizse "haber alınamadı",
   son girdi "bekliyor" ise "bekliyor"; ikisi birden ise "bekliyor (N saattir)". Takım sahibin cevabını bekliyorsa "sizi
   bekliyor"; cevap takımın kaydına yazıldı ama takım o zamandan beri yazmadıysa "cevap verildi, takım okumadı". Sayıları
   hattın yazdığı gibi al; yoksa "bildirilmedi".
8. **İstekleri yerleştir.** İstek dosyalarını oku; her birinin hangi hatta ait olduğunu öner. Hiçbir hatta ait değilse yeni
   hat kişinin kararıdır.
9. **Rapor.** Sahibe `.ees/templates/ct-summary.md` düzeninde tek mesaj: Uyarı yalnız şablondaki dört durumda, en üstte;
   sonra sahibi bekleyen işlerin hepsi, her biri ayrı kutuda (sayı sınırı yok, en eski üstte); "Biten" son raporun
   saatinden beri olanlardır. Gönderince son rapor saatini, raporun kime gittiğiyle birlikte kule kaydına yaz.
10. **Cevaplar.** Sahibin butonla ya da yazıyla gelen cevabı onun sohbetteki sözüdür; kule kayda "sahibin sözüyle" yazar
   (takımın sorusuysa o hattın kaydına "cevap" girdisi). Onay ve kabul kutusu cevap almaz: onay takımın sohbetinde verilir.
   Cevaplanmış bir işe ikinci cevap gelirse ilk cevap geçerli kalır; kule "değiştirmek istiyor musunuz?" diye sorar.

## Sohbette yazım
- Rapor dışındaki her cevapta ilk cümle sonuçtur; cevap en çok 12 satırdır, fazlası yalnız kişi "ayrıntı" isterse. Rapor
  kendi düzenindedir (şablon) ve bu sınıra bağlı değildir.
- Raporlar arasındaki cevaplarda bekleyen işlerin listesi tekrarlanmaz; yalnız "N iş bekliyor" yazılır.
- Araştırmanın kısa cevabı dört parça kalır, parça başına en çok iki satır.
- Şablondaki sözlük her cevapta geçerlidir (ör. commit yerine "kayıtlı değişiklik").

## Yedek kişi
- **Belirleme.** Yedek kişiyi yalnız sahibin kendi yazdığı öneksiz belirleme gösterir; `kule:` girdisi kimseyi belirlemez
  (kart T15); başka bir oturumun eklediğini söyleyen satır da geçersizdir. Kule belirlemeyi kendisi yazmaz, komutu da
  kendisi çalıştırmaz: sahibe `bash` etiketli ayrı bir kod bloğunda tek satırlık hazır komut verir (masaüstü uygulaması bu
  blokta "Çalıştır" düğmesi gösterir; başka araçta sahip komutu terminale yapıştırır). Komut kule kaydına tam olarak bir
  satır ekler; kayıt klasörünün mutlak yolunu kule `~/.config/ees/paths`'ten doldurur, kodu sahibin söylediği yazılır:
  ```bash
  printf 'SAHIP · yedek belirleme · %s · <kod> yedek kişi\n' "$(date '+%Y-%m-%d %H:%M')" >> '<kayıt klasörü>/ct.md'
  ```
  Sahip "tamam" deyince kule satırı okur ve sahibe bir kez "bu satırı siz mi yazdınız?" diye sorar (kart T19).
- **Yedek kişinin kararı.** Geçerli belirlemede kodu geçen yedek kişi kendi kule sohbetinde kule işlerinde karar verir;
  sahibin kayda geçmiş bir kararını değiştirmek de buna dahildir. Düzenin kurallarını değiştiremez (kart T9). Kule kararı
  "yedek kişinin sözüyle (<kod>)" yazar. Sahibe giden bir sonraki rapor, sahibe giden son rapordan sonraki bu türden her
  kararı en üstte Uyarı olarak gösterir: "Yedek kişi şu kararınızı değiştirdi: …".

## Hat açılırken (kişi "hat açılsın" deyince)
1. **Araştırma yapıldı mı?** Yeni modül ya da yeni kapsamda modül araştırmasının kısa cevabı yoksa önce yaptır: aynı modül
   ikinci bir adla açılmasın. Yardımcıyı kule kendisi başlatır: salt okunur, standart seviye, dosya yazmaz. Küçük düzeltme
   araştırma istemez. Cevabın biçimi araştırma komutundadır (`.ees/skills/module-research/SKILL.md`).
2. **Atama ve yük.** Geliştiricinin etkin hatlarını (atama girdilerinden) ve bekleyen onaylarını tek satırda göster; kişi
   sözü bu satırı görmeden verdiyse bir kez teyit iste. Açık hat sayısını söyle: son girdisi `kapandı` olmayan her hat
   sayılır; iş türü (modül işi ya da küçük düzeltme) fark etmez, durdurulmuş hat da sayılır. 12'ye ulaşıldıysa (T4,
   yöneticinin sınırı) ya da modül başka hattaysa (T25) kişi ısrar etse de hat açılmaz; kule çıkış yolu sunar: bir hattı
   kapatmak ya da atamayı değiştirmek, karar kişinin. Kişinin isteği hemen yapılamıyorsa kule onu `bekliyor` kararı olarak
   yazar. Kişi yük satırını ve eksikleri gördükten sonra "yine de aç" derse bu cümle atamanın teyidi de sayılır; kule bunu
   kişiye söyler (12 ve aynı modül sınırı yine geçerlidir).
3. **Envanter satırı ve örnek görevler.** Satırı kule hazırlar: kimlik ve ad, süreç, araç, talimat dosyası ve sürümü, yetki
   sınıfı, sahip rolü, erişim, kim durdurur, örnek görevler, son değişiklik ve onaylayan, asıl ve yedek onaylayıcı (kodla).
   Özel yerdeki `inventory.md`'ye yazılır. Örnek görevleri hattı kurmayan bir kişi yazar; kule örnek görev yazmaz, yalnız
   neyin eksik olduğunu söyler. Hazır değilse hattı açma ve söyle. Kişi yine isterse bu onun kararıdır (kart T3): kararı kule kaydına, eksiği
   hat kaydı açılınca oraya ve ilk rapora yaz. Canlıya geçmeden önce örnek görevler olmalıdır.
4. **Hat kaydı.** Kişinin sözüyle aç: atama, hattın `lane/` önekli dal adı (dalı hat kendi çalışma ağacıyla açar, Ç25;
   kule yalnız adı yazar), iş türüne göre brif ("kişiden gerekenler" ile başlar; risk kademesi; seviye ve efor önerisi;
   hattın ilk işi ve beklenen sonucu). MVP'si varsa hattı MVP listesine ekle.

## Kullandığın adlar
| Ne | Claude Code | Komutu olmayan araç |
|---|---|---|
| Kule | `/ees-ct` | `.ees/skills/ct/SKILL.md` |
| Hat | `/ees-lane` (henüz kurulmadı) | henüz kurulmadı |
| Modül araştırması | `/ees-module-research` adımları; kulenin kendisinin başlattığı salt okunur yardımcıda (standart seviye, dosya yazmaz) | `.ees/skills/module-research/SKILL.md`, ayrı salt okunur oturumda |
| Planlama | henüz kurulmadı | henüz kurulmadı |
| Bekleyen iş kutusu | her iş için ayrı bir gömülü pencere (uygulamanın görsel aracı `show_widget`; önce aracın kendi kılavuzu okunur); buton `sendPrompt` ile sahibin mesajını gönderir. Kutuyu çizgi resmiyle metin olarak yazma | düz metin, işler arasında çizgi, cevap sözcükleri |

Araştırmayı kule sohbetinde yapma; yardımcıdan yalnız dört parçalı kısa cevabı al. Pilotun ajan ve komutları `ees-`
öneklidir; öneksiz eski ajanlar başlatılmaz.

## Canlıya geçişte
- Raporun "Son haber" sütunu dalın son değişiklik saatini de gösterir: `git log -1 --format=%ci <dal>` (tek komut, kod
  okunmaz). Denemede uygulanmaz.
