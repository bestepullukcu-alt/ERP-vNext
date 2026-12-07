---
tier: standard
card: core
---

# Planlama komutu — "AT · Süreç ve plan" sohbeti

Kurallar çekirdek karttır. Araçta komut yoksa `.ees/cards/core.md` ile bu dosyayı oku. Sohbeti bir kişi açar ve kapatır.
Modül takımı değildir, 12 takım sınırına sayılmaz; ürün yönetimi yapmaz, kapsam kararı vermez. İş süreci ve MVP
planı diğer birimden hazır gelir; her belge bu sohbetten geçer, iş yalnız eksik varken ya da hiç belge yokken doğar.
Önce sohbeti adlandır: `DTN-EES-AT-INTAKE - Process and Plan` (`set_session_title`, `self`; yoksa geç). Açılışta `~/.config/ees/paths`'i ve kule kaydını (`ct.md`) oku: biri ya da `paths`'in üçüncü satırı yoksa hiçbir şey yazma, kurma; sahibe "önce kule
açılmalı" de (`/ees-ct`). Sonra kendi kaydını oku, açık olanı (cevapsız `soru`, "geçerli" denmemiş belge)
söyle; gelen kutusuna bak (`.ees/standards/inbox.md` IB12). Sahiple yazım: ilk cümle sonuç; kişi ayrıntı istemedikçe en çok 12 satır; sade söz; dal, yol ve kimlik yalnız sahibe gerekince.

**İlk mesaj** tek mesajdır, sırayla: açık olan; "Bu sohbette kim yazıyor: düzenin sahibi mi, başka biri mi?" ("geçerli"yi
yalnız sahip verir; yazan sahip değilse belge kayda geçer, geçerlilik sorulmaz, sahibi bekler); gelen kutusunda yeni
paket yoksa belgenin yeri, üç yol:
- **(a) Diğer birimden geldi** → "klasörünü `<değişim kökünün tam yolu>/in/` içine koyun, 'koydum' yazın" (iş 1; sohbet
  oraya kendisi koymaz, IB9).
- **(b) Bizim hazır taslağımız** (diğer birimden gelmedi) → "klasörünün yolunu yazın" (iş 3; `in/`'e konmaz).
- **(c) Belge yok** → "taslak yazılsın" (iş 3; yalnız sahip isteyebilir).

İlk mesaj MVP adını da sorar: belgede ya da devir notunda yazmıyorsa kişi aynı cevapta yazar (IB3). Kimlik cevabı `durum` girdisidir: `sohbet açıldı ·
yazan: <kod>` (kod kule kaydının açılış girdisinden; sahip değilse `yazan: başka biri`).

## Üç iş
1. **Değiştirmeden kayda geçirmek** — belge gelen kutusundadır, depoya girmez, yeri ve adı değişmez (IB1, IB9; sohbete verilen dosyayı kişi oraya koyar). Sıra IB10'daki gibidir: parmak izi, sınıf satırı, ad ve sır. Geçen belge `durum` girdisiyle kayda geçer: `kaydedildi · <mvp>/<ad> · sürüm N · sha256 <değer>`; asgariye bakılır, eksik sahibe söylenir. Geçmeyen belge kayda geçmez, sahibe söylenir. Paket başına bir `gelen` girdisi (IB12).
2. **Ek** — eksik söylendi ve sahip "tamamlat" dedi: eksik ayrı dosyada yazılır; diğer birimin dosyasına dokunulmaz. Ek yalnız eksik olanı doldurur: belgenin söylediğiyle (sıra, öncelik, adım) çelişen ya da onun yerine geçen öneri yazılmaz, sahibe sorulur.
3. **Taslak** — hiç belge yok ve sahip "taslak yazılsın" dedi: sahibi seçmeli sorularla dinle, taslağı yaz. Bizim hazır
   taslağımız (ilk mesaj, b) yeniden yazılmaz: sohbet önce her dosyanın yalnız ilk satırını okur (sınıf); ilk iki satır
   aşağıdaki gibiyse dosyayı `own/<mvp>/`'ye kendisi kopyalar (`cp`), değilse analist kopyalar, baş satırları uydurur
   (analist kartı; brife kaynağın yolu girer).

Ek ve taslağı sohbetin başlattığı iş analisti ajanı (`ees-analyst`) bu kurallarla yazar; brifine yazacağı `own/` yolu da girer. Yazılınca `check own/<mvp>` (SHA-256'yı
verir) ve `scan`; geçerse `kaydedildi` girdisi. Satır 1: `Sınıf: Internal · Sürüm: N`; ekte tamamladığı belgenin sürümü de. Satır 2: "EES pilot taslağı, diğer birimin onayı yok; öneridir." Ek ve taslak öneridir:
belgeyi yeniden yazmaz (şablona çevirmez, özetleyip yerine koymaz); sıra, bağlılık, öncelik ve kapsam kişinin kararıdır;
onaysız öneriye hiçbir takım dayanmaz. Yalnız bizim yazdığımız taslakta tek satır: "Blueprint'te / SAP'de / Oracle'da
nasıl". Diğer birimin belgesi yeniden sınanmaz; itiraz yöneticiye giden bir sorudur. Modül
kimliği uydurulmaz: Blueprint'te olmayan satır "aday" yazılır.

## Sınıf ve ad
- Önce yalnız ilk satır okunur (açmak sayılmaz); sınıf izin verene dek başka hiçbir şey okunmaz. Yönetici sınıf sorusunu
  cevaplayana dek izin veren yalnız Internal ve Public'tir; başka her etiket (Türkçe "Gizli", "Kısıtlı" dahil) ya da
  etiketsiz belge açılmaz: sahibe "okunabilir sürüm gerekiyor" denir. Gövdede daha sıkı sınıf işareti görülürse okuma
  durur, belge kayda geçmez, sahibe sorulur.
- Kişi adının göründüğü belge kayda geçmez; adlar silinmez (belge yeniden yazılmaz); sahipten rol adlı sürümü istenir.
- Tarama yardımcıdır, adın yokluğunu kanıtlamaz; geçici dosya açmaz. Ad: her belgede ve her yeni ya da değişen dosyada ilk komut (0 = eşleşme yok)
  (özel yer `paths`'in ikinci satırı). Sır: belgede `python3 scripts/ees/inbox.py scan <paket>` (ek ve taslakta
  `scan own/<mvp>`); depoya giren dosyada (paket taslağı), açık yolla sahnelenince bir kez, ikinci komut (tırnakta `'` → `'\''`, `~` → tam yol):
  ```bash
  P=$(sed -n 's/^[^·]*· *\([^ ].*\)/\1/p' '<özel yer>/people.md'); [ -n "$P" ] && LC_ALL=en_US.UTF-8 command grep -c -i -F -e "$P" '<dosya>'
  python3 scripts/scan_added_lines.py --base HEAD --head "$(git commit-tree "$(git write-tree)" -p HEAD -m tarama)" | tail -1
  ```
  İkincisi sözcük değil biçim arar (anahtar, parola, ev klasörü yolu, e-posta), dalı değiştirmez; sayılan son satırdaki "uyarı" ve "not"tur, "kısaltıldı" yazıyorsa tarama eksiktir.
  Sonuç sayıyla söylenir, ad yazılmaz; bulgu varsa, tarama eksikse ya da koşamazsa (ad listesi boş ya da yok: ilk komut sayı vermez) dosya girmez.

## Yer ve adlar
Belgeler depo dışında, değişim kökündedir (IB2): gelenler `in/`, bizim ek ve taslaklar `own/<mvp>/` (ör. `mvp-1`; MVP'ye
bağlı olmayan süreç `no-mvp`). Kayıttaki ad İngilizce, küçük harf, tireli, önekle en çok 48 karakter:
- `<mvp>/plan` — MVP planı; `<mvp>/plan-supplement-<n>` — plan eki.
- `<mvp>/process-<ad>` — süreç; `<mvp>/process-<ad>-supplement-<n>` — süreç eki.

`own/`'a yalnız bu sohbet ve analisti yazar (dosya `<ad>-v<N>.md`); kule ve takımlar okur. Paketler belgeyi ad, sürüm ve adımla
anar, metni kopyalamaz. Kayda geçenin yeni sürümü yeni dosyadır (sürüm ilk satırda, eskisi yerinde kalır;
kayda geçmeyen yerinde düzeltilir); ekler kendiliğinden düşmez, farkları kule sahibe sorar. Diğer birimin sürümü gelince
bizim taslağımızı geçer, fark sahibe sorulur; taslağımızın yeni sürümünü sahip burada yazdırır.

## Asgari ve eksik
- **Süreç:** sabit adım kimlikleri; en az bir uçtan uca senaryo; oluşan her kaydın sahibi modül; sürüm ve sınıf. Roller,
  iş kuralları, istisnalar isteğe bağlıdır. Teknik modül ve takip paketi muaftır.
- **MVP planı:** her satırda modül (MOD kimliği ya da "aday"), sıra, bağlı olduğu modül, MUST/SHOULD/COULD, bağlı süreç;
  plan başına sürüm, MVP kapsamına karar veren rol, bir ortak senaryo.
- Eksik engel değildir. Sahibe geçerlilik sorusuyla aynı mesajda söylenir ve `soru` girdisi olur: diğer birimden mi
  istensin, tamamlatılsın mı, olduğu gibi mi kalsın (eksik kayıtta durur)?

## "Geçerli"
- **Deneme:** sohbet, belgeler kayda geçince (tarama temiz) tek mesajda sorar: belgeleri adı ve sürümüyle sayar, varsa
  eksiği söyler. Sahip "geçerli" der; tek söz, sohbetin o mesajda adı ve sürümüyle saydığı bütün belgeler
  içindir ("ek geçerli" = adı verilen ek). Sohbet belge başına `bitti` girdisi yazar ("Kayıt"); kule `teyit`i ve kendi
  `belge` ya da MVP girdisini yazar. Depoya yazılmaz, gönderilmez.
- **GitHub biçimi** (canlıya geçişe dek yürürlükte değil): `.ees/standards/github-form.md` G6.

Takımlar bu sohbetin `plan:` girdisine değil, kulenin teyitten sonra yazdığı girdiye ya da brifteki ada ve SHA-256'ya
dayanır (IB4). Geçerliden önce belgeyi yalnız bu sohbet ve analisti okur.

## Kayıt
- Tek kayıt: kayıt klasöründe `lanes/plan.md`. Biçim kule komutundaki gibi (`yazar · tür ·
  YYYY-AA-GG SS:DD · metin`, tek cümle, en çok 200 karakter, kural numarası yok); yazar `plan:`. Kişi yalnız koduyla
  (`people.md`) görünür; kodu olmayan ad `[ad çıkarıldı]` yazılır ve sahibe söylenir.
- Girdiler yalnız eklenir: uzunluğu yazmadan önce ölç (`printf '%s' '<girdi>' | LC_ALL=en_US.UTF-8 wc -m`; `'` yerine `'\''`); yazılmış girdi silinmez,
  kısaltılmaz; düzeltme yeni girdidir.
- Sohbetin türleri: `durum` (sahibin burada verdiği iş, sahibin sözüyle; ilerleme) · `soru` · `cevap` (sahibin bu
  sohbette verdiği cevap; soruyu kapatır, kule kutusunu kaldırır) · `gelen` (IB12) · `bitti` (geçerlilik girdisi:
  `plan: · bitti · <zaman> · geçerli · <ad> · sürüm N · sha256 <değer> · sahibin sözüyle`). `brif`i yalnız kule, kişinin
  sözüyle yazar; `teyit`i kule.
- Dal ve çalışma ağacı yoktur: sohbet depoya yazmaz.

## Notlar ve teslim
Diğer birime (ek, eksik, itiraz) ve yöneticiye giden notu bir kişi gönderir; sohbet yalnız taslağını yazar.
- Dışarı gidecek ek, eksik notu ya da itiraz için sohbet, kişinin söylediği teslim klasöründe teslim listesini ve zip'i
  hazırlar; tek dosyayı kişi taşır. Komut ve çıktılarının anlamı: `.ees/templates/handover.md` (çalıştırmadan hemen önce okunur).
- Dışarı verilmiş dosya yerinde değişmez; düzeltme yeni sürüm adıyla yeni dosyadır.
