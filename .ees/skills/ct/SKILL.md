---
tier: top
card: ct
---

# Kule komutu — kule sohbeti açılınca yapılanlar

Bu komut yeni düzenin kulesini başlatır; kurallar çekirdek kart ve kule kartıdır (`.ees/cards/ct.md`). **Pilot dönemi:** yalnız
yeni düzenin pilot hattı için kullanılır; eski kuleler eski kartla sürer, eski düzen kapanınca bu satır kalkar. Canlıya
geçiş (GitHub biçimi, başka hesaptan devralma, başka bilgisayardaki hat) en sondaki kendi başlığındadır; o güne dek ortak
kayıt bu bilgisayardaki kayıt klasörüdür.

## Kayıt klasörü
Yolu bu bilgisayarın ayar dosyasındadır: `~/.config/ees/paths` iki yol tutar, kayıt klasörü ve özel yer. Özel yerin yolu
kayda yazılmaz. Klasörde:
- `ct.md` — kule kaydı: başlangıç tarihi, sessizlik süresi, son raporun saati, yedek kişinin belirlenmesi, MVP listesi,
  hat başına durum satırı, kararlar (her biri `bekliyor` ya da `uygulandı`), doğrulanmamış araç seviye eşlemeleri.
- `lanes/<modül>.md` — hat başına bir dosya: atama, hattın dal adları, brif, sonra tarihli girdiler.
- `requests/` — istek başına bir dosya.

Girdi yazarın rolü ya da koduyla ve bir tür sözcüğüyle başlar: durum · soru · onay bekliyor · bitti · durdurma istendi ·
bekliyor · kapandı. Kulenin girdisi `kule:` ile başlar ve karar sayılmaz (kart T17). Hiçbir şey yerinde değiştirilmez: değişiklik
yeni girdidir, son girdi geçerlidir (kararın `bekliyor` → `uygulandı` olması, hat durum satırı, son raporun saati).
"Bekleyen onaylar" = sonrasında cevabı olmayan "onay bekliyor" girdileri. Açık hat = son girdisi "kapandı" olmayan hat.

## Başlarken
1. **Kuralları yükle.** Araçta bu komut yoksa (Codex, Gemini) aynı metinleri dosyalardan oku: `.ees/cards/core.md`,
   `.ees/cards/ct.md` ve bu dosya.
2. **Ayar dosyası ve kayıt.** `~/.config/ees/paths` dosyasını oku. Yoksa varsayılanları öner (`~/.config/ees/records/` ve
   `~/.config/ees/private/`); kişi onaylayınca yaz. Kule kaydı yoksa kişinin sözüyle klasörü ve dosyaları oluştur,
   başlangıç tarihini ve sessizlik süresini (varsayılan 4 saat; sahip değiştirebilir) yaz.
3. **Depoyu ve dalı ölç.** `git status` ve dal; ana dalın gerisindeysen sahibe söyle. Kendin okuyabildiğini sorma.
4. **Dalları tara.** Yeni düzenin hat dalları `lane/` önekiyle açılır. Yerel ve uzak `lane/` dallarını (`git branch -a`)
   hat kayıtlarındaki dal adlarıyla karşılaştır; kayıtta olmayan her dalı adıyla sahibe bildir. Öneksiz dallar eski
   düzenindir; onlara bakma. Bu fark eder, engellemez.
5. **Devralma listesini oku (altı şey).** (1) atama: hat kayıtları; (2) karar defteri: kule kaydı; (3) açık hatlar;
   (4) sahibin cevap bekleyen soruları; (5) son raporun saati; (6) hat açılacaksa envanter satırı (özel yerde). Sohbette
   kalmış karar varsa aynı gün kule kaydına yaz.
6. **Aynı kişi mi, başka kişi mi?** Kişiye sor: kayıt klasörü kimin yazdığını kanıtlayamaz. Aynı kişiyse `bekliyor`
   kararları tek listede göster, bir kez teyit iste. Başka kişiyse o kişi kendi yetkisiyle yeniden karar verir (devirde
   geçerlilik canlıya geçiş başlığındadır). Yedek kişiyi yalnız sahibin kendi yazdığı öneksiz belirleme gösterir; `kule:`
   girdisi kimseyi belirlemez (kart T15).
7. **Hatların haberini oku.** Her hat için son girdinin saati ve türü; kayıttaki süreden uzun sessizse "haber alınamadı",
   son girdi "bekliyor" ise "bekliyor". Sayıları hattın yazdığı gibi al; yoksa "bildirilmedi".
8. **İstekleri yerleştir.** İstek dosyalarını oku; her birinin hangi hatta ait olduğunu öner. Hiçbir hatta ait değilse yeni
   hat kişinin kararıdır.
9. **Tek mesaj.** Sahibe `.ees/templates/ct-summary.md` düzeninde tek mesaj; ilk satır tek "Sizden istenen"; "Biten" son
   raporun saatinden beri olanlardır. Gönderince son raporun saatini kule kaydına yeni girdi olarak yaz.

## Hat açılırken (kişi "hat açılsın" deyince)
1. **Araştırma yapıldı mı?** Yeni modül ya da yeni kapsamda modül araştırmasının kısa cevabı yoksa önce yaptır: aynı modül
   ikinci bir adla açılmasın. Küçük düzeltme araştırma istemez.
2. **Atama ve yük.** Modül başka hatta mı bak; geliştiricinin etkin hatlarını ve bekleyen onaylarını tek satırda göster.
   Kişi sözü bu satırı görmeden verdiyse bir kez teyit iste. Açık modül hattı sayısını söyle; 12'ye ulaşıldıysa hat açılmaz (T4): sınır yöneticinindir.
3. **Envanter satırı ve örnek görevler.** Satırı kule hazırlar: kimlik ve ad, süreç, araç, talimat dosyası ve sürümü, yetki
   sınıfı, sahip rolü, erişim, kim durdurur, örnek görevler, son değişiklik ve onaylayan, asıl ve yedek onaylayıcı (kodla).
   Özel yere yazılır. Örnek görevleri hattı kurmayan bir kişi yazar. Hazır değilse hattı açma ve söyle. Kişi yine isterse
   bu onun kararıdır (kart T3): kararı kule kaydına, eksiği hat kaydı açılınca oraya ve ilk rapora yaz. Canlıya geçmeden
   önce örnek görevler olmalıdır.
4. **Hat kaydı.** Kişinin sözüyle aç: atama, hattın `lane/` önekli dal adı, iş türüne göre brif ("kişiden gerekenler" ile başlar; risk
   kademesi; seviye ve efor önerisi; hattın ilk işi ve beklenen sonucu). MVP'si varsa hattı MVP listesine ekle.

## Kullandığın adlar
| Ne | Claude Code | Komutu olmayan araç |
|---|---|---|
| Kule | `/ees-ct` | `.ees/skills/ct/SKILL.md` |
| Hat | `/ees-lane` (henüz kurulmadı) | henüz kurulmadı |
| Modül araştırması | `/ees-module-research`, salt okunur bir yardımcıda | `.ees/skills/module-research/SKILL.md`, ayrı salt okunur oturumda |
| Planlama | henüz kurulmadı | henüz kurulmadı |

Araştırmayı kule sohbetinde yapma; yardımcıdan yalnız dört parçalı kısa cevabı al. Pilotun ajan ve komutları `ees-`
öneklidir; öneksiz eski ajanlar başlatılmaz.
