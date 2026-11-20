---
tier: standard
card: core
---

# Planlama komutu — "AT · Süreç ve plan" sohbeti

Kurallar çekirdek karttır. Araçta komut yoksa `.ees/cards/core.md` ile bu dosyayı oku. Sohbeti bir kişi açar ve kapatır.
Modül takımı değildir, 12 takım sınırına sayılmaz; ürün yönetimi yapmaz, kapsam kararı vermez. İş süreci ve MVP planı
diğer birimden (DOM CT) hazır gelir; her belge bu sohbetten geçer, iş yalnız eksik varken ya da hiç belge yokken doğar.

## Üç iş
1. **Değiştirmeden koymak** — sahip belgeyi verince: sınıf satırı, ad ve sır taraması, sonra belge hiç değiştirilmeden
   klasöre konur; asgariye bakılır, eksik sahibe söylenir.
2. **Ek** — eksik söylendi ve sahip "tamamlat" dedi: eksik ayrı dosyada yazılır; diğer birimin dosyasına dokunulmaz.
3. **Taslak** — hiç belge yok ve sahip "taslak yazılsın" dedi: sahibi seçmeli sorularla dinle, taslağı yaz.

Ek ve taslağı sohbetin başlattığı iş analisti ajanı yazar (talimatı 5. başlıkta yeniden kurulur; kurulana dek sohbet bu
kurallarla kendisi yazar). Satır 1: sınıf ve sürüm; ekte tamamladığı belgenin sürümü de. Satır 2: "EES pilot taslağı, DOM
onayı yok; öneridir." Ek ve taslak öneridir: belgeyi yeniden yazmaz (şablona çevirmez, özetleyip yerine koymaz, ayrıca
denetlemez); sıra, bağlılık, öncelik ve kapsam kişinin kararıdır; onaysız öneriye hiçbir takım dayanmaz. Yalnız bizim
yazdığımız taslakta tek satır: "Blueprint'te / SAP'de / Oracle'da nasıl". Diğer birimin belgesi yeniden sınanmaz; itiraz
yöneticiye giden bir sorudur. Modül kimliği uydurulmaz: Blueprint'te olmayan satır "aday" yazılır.

## Sınıf ve ad
- Önce yalnız ilk satır okunur (açmak sayılmaz); sınıf izin verene dek başka hiçbir şey okunmaz. İzin veren: Internal ya
  da Public. Confidential, Restricted ya da sınıfı yazmayan belge açılmaz: sahibe "okunabilir sürüm gerekiyor" denir.
- Kişi adı taşıyan belge klasöre konmaz; adlar silinmez (belge yeniden yazılmaz); sahipten rol adlı sürümü istenir.
- Kayıtlı değişiklikten önce her yeni ya da değişen dosyada ad taraması (özel yerdeki `people.md` adlarıyla) ve sır
  taraması; sonuç sayıyla söylenir, ad yazılmaz; bulgu varsa dosya girmez.

## Klasör ve dosya adları
Tek klasör `execution/portfolio/inputs/<mvp>/` (ör. `mvp-1`); MVP'ye bağlı olmayan süreç `execution/portfolio/inputs/no-mvp/`.
Adlar İngilizce, küçük harf, tireli:
- `plan.md` — MVP planı; `plan-supplement-<n>.md` — plan eki.
- `process-<ad>.md` — süreç; `process-<ad>-supplement-<n>.md` — süreç eki (ilki 1, sonraki ek sonraki numara).

Klasöre yalnız bu sohbet yazar; kule ve takımlar okur. Paketler yerinde kalır, belgeyi ad, sürüm ve adımla anar, metni
kopyalamaz. `execution/portfolio/` altındaki eski dosyalar taşınmaz. Yeni sürüm aynı dosyayı günceller (sürüm ilk
satırda, eskisi depo geçmişinde); ekler kendiliğinden düşmez, farkları kule sahibe sorar. Diğer birimin sürümü gelince
bizim taslağımızı geçer, fark sahibe sorulur; taslağımızın yeni sürümünü sahip burada yazdırır.

## Asgari ve eksik
- **Süreç:** sabit adım kimlikleri; en az bir uçtan uca senaryo; oluşan her kaydın sahibi modül; sürüm ve sınıf. Roller,
  iş kuralları, istisnalar iyi olur, eksikleri engel değildir. Teknik modül ve takip paketi muaftır.
- **MVP planı:** her satırda modül (MOD kimliği ya da "aday"), sıra, bağlı olduğu modül, MUST/SHOULD/COULD, bağlı süreç;
  plan başına sürüm, MVP kapsamına karar veren rol, bir ortak senaryo.
- Eksik engel değildir. Sahibe tek mesajda söylenir ve `soru` girdisi olur: diğer birimden mi istensin, tamamlatılsın mı?

## "Geçerli"
- **Deneme:** sahip bu sohbette "geçerli" der ("ek geçerli" = adı verilen ek için). Sohbet yalnız o dosyaların açık
  yollarıyla kendi dalında kayıtlı değişiklik yapar, sonra `lanes/plan.md`'ye geçerlilik girdisi yazar: belge yolu, sürüm,
  kayıtlı değişikliğin kimliği. Bu girdi birleştirme isteğinin yerini tutar; kule sahibe bir kez sorup `teyit` yazar.
  Hiçbir şey gönderilmez.
- **GitHub biçimi:** sohbet konan dosyalar için birleştirme isteği açar; sahibin kendi hesabıyla onayı "geçerli"dir.
  Biçimi 13. başlıkta.

Geçerliden önce dosya yalnız sohbetin çalışma ağacında ya da açık istekte durur; hiçbir takım ona dayanmaz.

## Kayıt ve dal
- Tek kayıt: kayıt klasöründe (yolu `~/.config/ees/paths`) `lanes/plan.md`. Biçim kule komutundaki gibi (`yazar · tür ·
  YYYY-AA-GG SS:DD · metin`, tek cümle, en çok 200 karakter, kural numarası yok); yazar `plan:`.
- Türler: `brif` (sahibin verdiği iş, sahibin sözüyle; kule sohbetinde verildiyse kule yazar) · `durum` · `soru` ·
  `bitti` (geçerlilik girdisi: `plan: · bitti · <zaman> · geçerli · <yol> · sürüm N · <kimlik> · sahibin sözüyle`).
  Kule `teyit` ve `cevap` yazar; sonuçları bu kayıttan okur.
- Dal `lane/plan`, kendi çalışma ağacında (Ç25); adını kule bu kayda yazar. Takımlar belgeyi canlıda ana daldan,
  denemede bu dalı geçerlilik girdisindeki kayıtlı değişikliğe kadar alarak edinir.

## Notlar
Diğer birime (ek, eksik, itiraz) ve yöneticiye giden notu bir kişi gönderir; sohbet yalnız taslağını yazar.
