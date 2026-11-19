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
- `lanes/<modül>.md` — hat başına bir dosya: atama, dal adı, brif, sonra girdiler.
- `requests/` — istek başına bir dosya.

Özel yerde `people.md` durur: her satır `G-02 · <ad>`. Kule sohbetteki raporda adı buradan okur ve koduyla yazar; dosya
yoksa ya da kod listede yoksa yalnız kod yazar. Ad kayda, depoya ve paylaşılan sayfaya yazılmaz (kart T18).

Her girdinin tek biçimi: `yazar · tür · YYYY-AA-GG SS:DD · metin`; yazar rol ya da koddur, örnek:
`G-02 · soru · 2026-11-19 10:30 · tutanak zorunlu mu?`. Kulenin girdisinde yazar alanı `kule:` önekidir ve girdi karar
sayılmaz (kart T17). Hiçbir şey yerinde değiştirilmez: değişiklik yeni girdidir, son girdi geçerlidir (kararın `bekliyor` →
`uygulandı` olması, hat durum satırı, son raporun saati).
- `ct.md` türleri: başlangıç (tarih, sessizlik süresi) · ayar · yedek belirleme · MVP · hat durumu · karar (`bekliyor` /
  `uygulandı`) · son rapor saati · araç eşlemesi (doğrulanmamış seviye eşlemesi).
- Hat kaydı türleri: atama · brif · cevap (kule yazar) · durum · soru · onay bekliyor · bitti · durdurma istendi · durduruldu ·
  bekliyor · kapandı. "Durduruldu" hattı durduran kişinin kendi girdisidir; sahip sohbette aktarırsa kule `kule:` ile ve
  aktaranı yazarak not düşer (ör. "durduruldu (sahibin aktardığı)"). "Cevap": takımın sorusuna sahibin kule sohbetinde
  verdiği cevabı kule o hattın kaydına `kule:` ile ve "sahibin sözüyle" yazarak aktarır; hat oradan okur.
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
6. **Aynı kişi mi, başka kişi mi?** Kişiye sor: kayıt klasörü kimin yazdığını kanıtlayamaz. Aynı kişiyse `bekliyor`
   kararları tek listede göster, bir kez teyit iste. Başka kişiyse o kişi kendi yetkisiyle yeniden karar verir (devirde
   geçerlilik canlıya geçiş başlığındadır). Yedek kişiyi yalnız sahibin kendi yazdığı öneksiz belirleme gösterir; `kule:`
   girdisi kimseyi belirlemez (kart T15).
7. **Hatların haberini oku.** Her hat için son girdinin saati ve türü; kayıttaki süreden uzun sessizse "haber alınamadı",
   son girdi "bekliyor" ise "bekliyor"; ikisi birden ise "bekliyor (N saattir)". Sayıları hattın yazdığı gibi al; yoksa
   "bildirilmedi".
8. **İstekleri yerleştir.** İstek dosyalarını oku; her birinin hangi hatta ait olduğunu öner. Hiçbir hatta ait değilse yeni
   hat kişinin kararıdır.
9. **Rapor.** Sahibe `.ees/templates/ct-summary.md` düzeninde tek mesaj: kritik engel varsa en üstte tek cümle, sonra
   sahibi bekleyen işlerin hepsi, her biri ayrı kutuda; "Biten" son raporun saatinden beri olanlardır. Gönderince son
   rapor saatini kule kaydına yaz.
10. **Cevaplar.** Sahibin butonla ya da yazıyla gelen cevabı onun sohbetteki sözüdür; kule kayda "sahibin sözüyle" yazar
   (takımın sorusuysa o hattın kaydına "cevap" girdisi). Onay ve kabul kutusu cevap almaz: onay takımın sohbetinde verilir.

## Hat açılırken (kişi "hat açılsın" deyince)
1. **Araştırma yapıldı mı?** Yeni modül ya da yeni kapsamda modül araştırmasının kısa cevabı yoksa önce yaptır: aynı modül
   ikinci bir adla açılmasın. Küçük düzeltme araştırma istemez. Cevabın biçimi araştırma komutundadır
   (`.ees/skills/module-research/SKILL.md`).
2. **Atama ve yük.** Geliştiricinin etkin hatlarını (atama girdilerinden) ve bekleyen onaylarını tek satırda göster; kişi
   sözü bu satırı görmeden verdiyse bir kez teyit iste. Açık modül hattı sayısını söyle. 12'ye ulaşıldıysa (T4, yöneticinin
   sınırı) ya da modül başka hattaysa (T25) kişi ısrar etse de hat açılmaz; kule çıkış yolu sunar: bir hattı kapatmak ya da
   atamayı değiştirmek, karar kişinin.
3. **Envanter satırı ve örnek görevler.** Satırı kule hazırlar: kimlik ve ad, süreç, araç, talimat dosyası ve sürümü, yetki
   sınıfı, sahip rolü, erişim, kim durdurur, örnek görevler, son değişiklik ve onaylayan, asıl ve yedek onaylayıcı (kodla).
   Özel yere yazılır. Örnek görevleri hattı kurmayan bir kişi yazar; kule örnek görev yazmaz, yalnız neyin eksik olduğunu
   söyler. Hazır değilse hattı açma ve söyle. Kişi yine isterse bu onun kararıdır (kart T3): kararı kule kaydına, eksiği
   hat kaydı açılınca oraya ve ilk rapora yaz. Canlıya geçmeden önce örnek görevler olmalıdır.
4. **Hat kaydı.** Kişinin sözüyle aç: atama, hattın `lane/` önekli dal adı (dalı hat kendi çalışma ağacıyla açar, Ç25;
   kule yalnız adı yazar), iş türüne göre brif ("kişiden gerekenler" ile başlar; risk kademesi; seviye ve efor önerisi;
   hattın ilk işi ve beklenen sonucu). MVP'si varsa hattı MVP listesine ekle.

## Kullandığın adlar
| Ne | Claude Code | Komutu olmayan araç |
|---|---|---|
| Kule | `/ees-ct` | `.ees/skills/ct/SKILL.md` |
| Hat | `/ees-lane` (henüz kurulmadı) | henüz kurulmadı |
| Modül araştırması | `/ees-module-research`, salt okunur bir yardımcıda | `.ees/skills/module-research/SKILL.md`, ayrı salt okunur oturumda |
| Planlama | henüz kurulmadı | henüz kurulmadı |
| Bekleyen iş kutusu | her iş için ayrı bir gömülü pencere (uygulamanın görsel aracı `show_widget`; önce aracın kendi kılavuzu okunur); buton `sendPrompt` ile sahibin mesajını gönderir. Kutuyu çizgi resmiyle metin olarak yazma | düz metin, işler arasında çizgi, cevap sözcükleri |

Araştırmayı kule sohbetinde yapma; yardımcıdan yalnız dört parçalı kısa cevabı al. Pilotun ajan ve komutları `ees-`
öneklidir; öneksiz eski ajanlar başlatılmaz.
