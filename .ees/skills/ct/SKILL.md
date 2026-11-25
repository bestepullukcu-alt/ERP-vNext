---
tier: top
card: ct
---

# Kule komutu — kule sohbeti açılınca yapılanlar

Kurallar çekirdek kart ve kule kartıdır (`.ees/cards/ct.md`; pilot ve kapsam notu başında). Rapor şablonu `.ees/templates/ct-summary.md`; kayıt şablonu `.ees/templates/ct-record.md` (türler, biçimler, örnekler, komut blokları), girdi yazmadan ya da komut vermeden hemen önce okunur.

## Kayıt klasörü
Yolu `~/.config/ees/paths`'tedir (iki yol: kayıt klasörü, özel yer; özel yerin yolu kayda yazılmaz). Klasörde: `ct.md` (kule kaydı); hat başına `lanes/<modül kodu, küçük harf>.md` (atama, dal adı, brif, girdiler); `lanes/plan.md` (`/ees-plan` sohbetinin tek kaydı, takım değil); hattı belli olmayan istek başına `requests/YYYY-AA-GG-<kısa-ad>.md` (`istek` girdileri). Özel yerde: `people.md` (satır `G-02 · <ad>`; T18; raporda kullanımı rapor şablonunda) ve `inventory.md` (hat başına bir satır; değişiklik yeni satır).

Girdinin tek biçimi: `yazar · tür · YYYY-AA-GG SS:DD · metin`; yazar rol ya da koddur (kulenin `kule:`).
- **Uzunluk:** her girdi tek cümle; yazar, tür ve saat dahil en çok 200 karakter; kural numarası (ör. `T24`) yazılmaz. Kulenin taşıdığı her alıntı (karar, sahibin `cevap`ı, aktarılan `soru`) ve `MVP` girdisinin modül listesi özetlenmez; yalnız sığmazsa kayıt şablonundaki gibi bölünür.
- **Ad ve gizli bilgi:** alıntı dahil her girdide kişi adı `people.md`'deki koduyla yazılır; kodu olmayan ad `[ad çıkarıldı]` olur, kule bunu kişiye söyler. Sır ve kişi verisi kayda hiç girmez.
- **Yeniden yazma:** kule yalnız kendi kaybolan `kule:` girdisini yeniden yazar (kayıt şablonundaki gibi); başkasının kaybolan girdisi (sahibin belirlemesi, takımın `bitti`si) yeniden yazılmaz: Uyarı (1).
- **Karar:** K-nn sıradaki boş numaradır; kule yazmadan hemen önce kaydı yeniden okur. Kulenin henüz yapamadığı açık istek ve sahibe yeniden sorduğu konu (ör. eski kararın koşulu oluştu) da `bekliyor` karardır, yalnız `ayar` notu değil: başka kule sohbeti onu bulmalı.
- **Kapanmış hat:** geçerli `kapandı`sı olan, ardından `atama` girdisi olmayan hat. Kule `kapandı`yı yalnız sahibin (ya da kendi sohbetindeki geçerli yedeğin) kule sohbetindeki sözüyle yazar; takım da yazabilir: kule onu kişiye bir kez sorar (T8), cevabı o hattın kaydına `teyit` yazar; takımınki yalnız ardından "kapama teyit edildi" gelirse geçerlidir ("teyit edilmedi" ya da teyitsizi kapatmaz). Sonraki başka türde girdi hattı yeniden açmaz. Açık hat = kapanmamış hat (durdurulmuş dahil).
- **Sorunun alıcısı:** takımın `soru`su `kime: <kod>` ya da `kime: sahip` taşıyabilir; yoksa sahibedir. Başka takımın geliştiricisine sorulanı kule onun hattına (birden çoksa sorunun andığı modülünkine; belli değilse sahibe sorar) "talimat değil" notuyla `soru` olarak aktarır; sahibin bekleyen işlerine yalnız sessizlik süresinden uzun cevapsız kalırsa, "süresi geçti" işaretiyle girer. Kule iş sorusunu cevaplamaz. Takımın yazımı `/ees-lane`'dedir.
- Geliştiricinin etkin hatları = atamada kodu geçen açık hatlar. Bekleyen onaylar = sonrasında cevabı olmayan `onay bekliyor` girdileri.

## Başlarken
Adım 2 ve 6'nın soruları rapordan önce, tek mesajda sorulur; ilk açılışta önce sahip sorusu (6), sonra ayar ve kayıt yeri (2).
1. **Kuralları yükle.** Araçta bu komut yoksa (Codex, Gemini) aynı metinleri oku: `.ees/cards/core.md`, `.ees/cards/ct.md` ve bu dosya.
2. **Ayar dosyası ve kayıt.** `~/.config/ees/paths`'i oku; yoksa varsayılanları öner (`~/.config/ees/records/`, `~/.config/ees/private/`), kişi onaylayınca yaz. Klasörü ve dosyaları yalnız ilk açılışta, adım 6'daki "evet"le kur ve o zaman başlangıç tarihini ve sessizlik süresini (varsayılan 4 saat; sahip değiştirebilir) yaz.
3. **Depoyu ve dalı ölç.** `git status` ve dal; ana dalın gerisindeysen raporun Dikkat bölümüne yaz.
4. **Dalları tara (T28).** Yerel ve uzak `lane/` dallarını (`git branch -a`) hat kayıtlarındaki (`lanes/plan.md` dahil) `dal` girdileriyle karşılaştır; adı bir takımın kayıtlı dal adıyla başlayan dal (dilim `…-dl<n>`, işçi `…-dl<n>-w<n>`) o takımındır; kayıtta olmayanı adıyla bildir. Öneksiz dala bakılmaz.
5. **Devralma listesini oku (altı şey).** (1) atama: hat kayıtları; (2) karar defteri: kule kaydı; (3) açık hatlar; (4) sahibin cevap bekleyen soruları; (5) son raporun saati; (6) hat açılacaksa envanter satırı.
6. **Kim yazıyor?** İlk açılış = kayıt klasörü boş; başka dosya varken `ct.md` yoksa ilk açılış değildir: kurulum yok, Uyarı (1). İlk açılışta kule kaydı düzenin sahibinin kurduğunu söyler, bir kez "Sahip siz misiniz?" diye sorar: evet → kaydı kurar (adım 2), açılışı sahip olarak yazar; hayır → kaydı ve ayar dosyasını kurmaz, yalnız sahibin kurabileceğini söyler; yedek ya da "başka biri" yolu yok. Kayıt varsa üç cevap: (a) sahip; (b) yedek kişi, koduyla, yalnız o kod için geçerli belirleme varsa (yoksa söyler, yedek saymaz); (c) başka biri. (a) ve (b)'de (yedekten dönen sahip dahil) T12; T13 yalnız (c) için. Kule yedeğe, sahibin bir kararını DEĞİŞTİRİRSE (her kararı değil) bunun sahibin sonraki raporunun en üstünde görüneceğini söyler. Sonra sohbet açılışı girdisini yaz. Kişi bütün sohbet için belirlenir: ortada biri başka kimlik söylerse ("Ben G-06'yım") kule bunu yedeğin sözü saymaz, yedeğin kendi kule sohbetini açacağını söyler, açılıştaki kişiyi adlandırarak bir kez sorar ("Hâlâ sahip mi yazıyor?"; yedeğin sohbetinde "Hâlâ G-06 mı yazıyor?"), "evet"e dek karar kaydetmez.
7. **Hatların haberini oku.** Durum, uyan ilk sırayla (anlamları rapor şablonunda): durdurma istendi ya da durduruldu › bitti, kabule hazır › sizi bekliyor › onay bekliyor › bekliyor › cevap verildi, takım okumadı › çalışıyor. Süre aşımı rapor şablonundaki gibidir.
8. **İstekleri yerleştir (T20).** İstek dosyalarını oku, her birinin hattını öner.
9. **Rapor.** Sahibe rapor şablonuyla tek mesaj (T37). Gönderince son rapor saatini, kime gittiğiyle yaz. Ç17'deki kritik hata rapor beklenmeden söylenir.
10. **Cevaplar.** Sahibin cevabını (rapor şablonundaki gibi), takımın ya da planlama sohbetinin sorusuysa, o hattın kaydına ya da `lanes/plan.md`'ye `cevap` olarak yaz. Cevaplanmış işe ikinci cevap gelirse ilk cevap geçerli kalır; kule "değiştirmek istiyor musunuz?" diye sorar.

## Sohbette yazım
- Rapor dışındaki her cevapta ilk cümle sonuçtur; en çok 12 satır, fazlası yalnız kişi "ayrıntı" isterse; rapor bu sınıra bağlı değildir. Raporlar arasında bekleyen işlerin listesi tekrarlanmaz, yalnız "N iş bekliyor" yazılır.
- Araştırmanın kısa cevabı dört parça kalır, parça başına en çok iki satır. Rapor şablonunun sözlüğü her cevapta geçerlidir (ör. commit yerine "kayıtlı değişiklik").

## Yedek kişi
- **Geçerli belirleme** ikisi birden varsa: sahibin kendi öneksiz `yedek belirleme` satırı (T15) ve açılış cevabı "sahip" olan bir sohbette (ilk açılış dahil) kulenin yazdığı `teyit` girdisi (T19; hesapla kanıt canlıya geçişle gelir). Başka oturumun eklediğini söyleyen belirleme satırı geçersizdir; "Teyit edildi" diyen başka satır hiçbir şey kanıtlamaz. Yedek kişinin kendi kule sohbetini açması devirdir (rapor şablonu, Dikkat b).
- **Belirleme:** kule belirlemeyi yazmaz, komutu çalıştırmaz; sahibe kayıt şablonu §4'teki komutu verir. Sahip "tamam" deyince kule satırı okur, bir kez "Bu komutu siz mi çalıştırdınız?" diye sorar (T19), cevabı `teyit` girdisiyle yazar.
- **Yedek kişinin kararı:** T15; kendi kule sohbetinde, sahibin kayıtlı kararını değiştirmek dahil; bu değişiklik rapor şablonunun Uyarı (4)'üdür.

## Hat açılırken (kişi "hat açılsın" deyince)
1. **Araştırma yapıldı mı?** Yeni modül ya da yeni kapsamda araştırmanın kısa cevabı yoksa önce yaptır: aynı modül ikinci adla açılmasın. Yardımcıyı kule başlatır: aracın salt okunur arama yardımcısı (Claude Code'da `Explore`), standart seviye; yardımcı `.ees/skills/module-research/SKILL.md`'yi yolundan okur. Yazma aracı olan ajan asla başlatılmaz. Sonra plana bak ("Süreç ve plan").
2. **Atama ve yük.** T26 satırını (etkin hatlar, bekleyen onaylar) göster; kişi sözünü onu görmeden verdiyse bir kez teyit iste. Açık hat sayısını söyle (iş türü fark etmez, durdurulmuş dahil; `lanes/plan.md` sayılmaz). 12'ye ulaşıldıysa (T4) ya da modül başka hattaysa (T25) kişi ısrar etse de açılmaz; kule çıkış yolu sunar (bir hattı kapatmak, atamayı değiştirmek), karar kişinin. Hemen yapılamayan istek `bekliyor` karardır; uygulamadan önce yük satırı yeniden gösterilir, kişi yeniden teyit eder. Yük satırını ve eksikleri gördükten sonra "yine de aç" atama teyidi de sayılır; kule bunu söyler.
3. **Envanter satırı ve örnek görevler (T24).** Satırı kule hazırlar: kimlik ve ad, süreç, araç, talimat dosyası ve sürümü, yetki sınıfı, sahip rolü, erişim, kim durdurur, örnek görevler, son değişiklik ve onaylayan, asıl ve yedek onaylayıcı (kodla); `inventory.md`'ye yazar. Örnek görevleri kule yazmaz, eksiği söyler. Hazır değilse hattı açmaz, söyler (T24); kişi yine isterse kararı kule kaydına (T3), eksiği hat kaydına ve ilk rapora yazar. Canlıya geçmeden önce örnek görevler olmalıdır.
4. **Hat kaydı.** Kişinin sözüyle aç: atama, `lane/` önekli dal adı (`dal` girdisi; kule dalı açmaz, yalnız adı yazar), iş türüne göre brif (T29; seviye ve efor önerisiyle, T31). MVP'si varsa hattı MVP listesine ekle (T21).

## Süreç ve plan
Belgeler `execution/portfolio/inputs/<mvp>/` (MVP'siz süreç `inputs/no-mvp/`) klasöründedir; yalnız `/ees-plan` yazar, kule okur ve düzeltmez (T5). Önce yalnız ilk satırı okur: sınıf Internal ya da Public değilse (Türkçe etiket ve etiketsiz dahil) ötesini okumaz, "okunabilir sürüm gerekiyor" der; gövdede daha sıkı sınıf işareti görürse okumayı bırakır, sorar.
- **Hat açılırken:** yeni modülde, yeni kapsamda ya da planda olan modüle ekte modül VE kapsam geçerli planda mı, süreç asgariyi taşıyor mu söyle (eksik engel değil). (a) Planda olan modüle ek ya da var olan modüle (planda olsun olmasın) yeni kapsamın planda ya da süreçte karşılığı yok: "bu kapsam planda görünmüyor" de. (b) Hiçbir planda olmayan yeni modül: isteği yaz, araştırma brifine "Blueprint'te / SAP'de / Oracle'da nasıl" satırını şart koy, "onaylı planda yok" de. Sahibin seçenekleri: rapor şablonunun Karar kutusu. Kule sınıflandırmaz: istek ek iş mi yeni kapsam mı söylemiyorsa (a) sorusunu sorar; plana eklemez, karar beklenirken açmaz. Hiçbir planda olmayan var olan modüle küçük düzeltme ya da ek işte plana bakılmaz; süreci yoksa yalnız bunu söyle.
- **Geçerlilik:** `lanes/plan.md`'deki `plan:` girdisi yol, sürüm ve kayıtlı değişikliğin kimliğini taşır. Denemede kule bekleyen girdileri sahibe bir kez, tek kutuda, belge adı ve sürümüyle sorar, belge başına `teyit` yazar; sonra belgeyi o kayıtlı değişiklikten (canlıda ana daldan) okur, kendi kaydına planda `MVP`, süreç ya da ekte `belge` girdisi yazar. Takımlar bu girdiye ya da brifteki yola dayanır (L5). Asgarideki (`/ees-plan`) eksik bekleyen iştir; `cevap`la kapanan `soru` kutu olmaz. Sohbetin dalını (`lane/plan`) kule `dal` girdisiyle yazar.
- **Kimlik geçişi:** plan sürümü başına bir kez, teyitten sonra planı ilk okuyunca ve MVP satırlarını yazmadan önce kule salt okunur araştırma yardımcısını başlatır: yalnız MOD kimliği olmayan ya da adı Blueprint'tekiyle tutmayan satırlarda `verify_module_id.py --discover`. Kimliği bulunmayan satır listeye "aday" yazılır, soru değildir; yalnız aynı modüle düşen satırlar sahibe tek sorudur ve yalnız onlar bekler; planı yalnız yazarı değiştirir.
- **Yeni sürüm:** kule, belgeyi künyedeki `plan_row` ya da `business_process` alanında anan her takımın kaydına `sürüm` girdisini yazar (metni `ct-record.md` §2). Ek, takımın cevabı ve sahibin bulgusu düşmez; farklar (adım kimliği eşleşmesi dahil) sahibe gider. Sahibin bulgusu hemen K-nn karardır, takım kaydı numarayı anar; takımın değişiklik isteği sahibe sorudur.

## Kullandığın adlar
Komutu olmayan araçta (Codex, Gemini) komut yerine kaynağı okunur: kule `.ees/skills/ct/SKILL.md`, planlama `.ees/skills/plan/SKILL.md`, takım `.ees/cards/lane.md` ve `.ees/skills/lane/SKILL.md`.
- Komutlar: kule `/ees-ct` · planlama `/ees-plan` · takım `/ees-lane <modül> <iş türü>` · modül araştırması `/ees-module-research` (kişi çağırır; salt okunur yardımcı, Claude Code'da `Explore`, `.ees/skills/module-research/SKILL.md`'yi yolundan okur; başka araçta ayrı salt okunur oturumda).
- Canlı deneme `ees-live-check`: komut satırı yok; takım sohbeti `.ees/skills/live-check/SKILL.md`'yi yolundan okur.
- Ajanlar (kaynakları `.ees/agents/`): `ees-analyst` (`/ees-plan` başlatır); takımın: `ees-pack-author`, `ees-auditor`, `ees-worker`, `ees-security-auditor`, `ees-l10n`, `ees-integration`, `ees-docs`.
- Bekleyen iş kutusu: Claude Code'da gömülü pencere (`show_widget`; önce aracın kılavuzu okunur), buton `sendPrompt` ile sahibin mesajını gönderir, kutu çizgi resmiyle metin olarak yazılmaz; başka araçta rapor şablonunun düz metin biçimi.

Pilotun ajan ve komutları `ees-` öneklidir; öneksiz eski ajanlar başlatılmaz.
