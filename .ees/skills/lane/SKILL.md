---
tier: standard
card: lane
---

# Takım komutu — `/ees-lane <modül> <iş türü>`

Kurallar çekirdek kart ve takım kartıdır (`.ees/cards/lane.md`, L…). Araçta bu komut yoksa `.ees/cards/core.md`,
`.ees/cards/lane.md` ve bu dosyayı oku. Formlar `.ees/templates/lane-forms.md`'de. İş türü: `sıfırdan` · `yarım` · `ek` · `küçük`.

## Açılış (sırayla; biri tutmazsa hiçbir şey yazma: dosya, dal, çalışma ağacı, kayıt)
1. **Ayar.** `~/.config/ees/paths`'i oku (kayıt klasörü, özel yer). Yoksa: "önce kule açılmalı (`/ees-ct`)" de, dur.
2. **Kule kaydı.** Kayıt klasöründe `ct.md` ve `lanes/<modül, küçük harf>.md` (ör. `lanes/mod-0220.md`). Biri yoksa dur.
3. **Atama.** Takım kaydında bu modülün `kule: · atama` girdisi yoksa "önce kulede atama" de, dur. Takım kapanmışsa
   (tanımı kule komutunda "Kapanmış hat") söyle, dur. Atama var ve kapanmamışsa bu sohbet devirdir, yeni takım değil.
4. **Kimlik.** Atamadaki kodu anarak bir kez, tek mesajda sor: "Atamadaki geliştirici (G-02) siz misiniz? Düzenin sahibi
   de siz misiniz?" İlkine "hayır" → sohbet yalnız okur. "Başla", "Onayla" ve "Kabul" bu kişinindir (bu metinde "kişi").
   Denemede onay ve kabul yalnız kişi ikincisine "evet" dediyse geçer (MP34); demediyse `onay bekliyor` yazılır; söz
   yalnız sahip bu sohbete gelip "sahibim" diyerek verirse geçer (kule onay taşımaz, T11). İki cevap açılış `durum` girdisine yazılır.
5. **Yük.** Mac'te `sysctl -n vm.loadavg` (ilk sayı), Windows'ta işlemci yüzdesi. Eşik üstündeyse (12 / %80) bekle ve söyle;
   kişi "yine de" derse başla. Derleme ve bütün testlerden önce yeniden ölç.
6. **Oku.** `brif` girdileri (belge adı, sürümü, SHA-256'sı; kimlik, risk, seviye ve efor önerisi, envanter satırı ve örnek
   görevler var mı, ilk iş, beklenen sonuç),
   `dal` girdisi, son okumadan beri yeni `cevap` ve `sürüm` girdileri, varsa paket. Belgeyi kulenin teyitli girdisindeki
   SHA-256 ile bul (`inbox.md` IB4). Kayıtta `durdurma istendi` varsa kişiye söyle, onun sözüyle dur; `durduruldu`yu durduran
   kişi yazar (`ct.md` T34). Dilim başında da bak.
7. **İlk mesaj** (≤12 satır): ilk cümle durum; eksik envanter satırı, örnek görevler, seviye ve efor (yoksa sor; sohbet
   standart seviyede); ilk iş; "başla" isteği. "Başla" gelince, kayıtta önceden `takım:` girdisi varsa önce sor: "önceki sohbet durdu mu?"; "evet"ten sonra
   `cevap`, ardından `durum · devir alındı` yaz; yoksa yalnız `cevap`. İlk yazmadan önce kendi çalışma ağacını aç
   (`git worktree add`, dal adı `dal` girdisinden; Ç25); devirde ağaç varsa o kullanılır, kimlik sorusu ve "başla" yeni
   sohbette yeniden sorulur.

## İş türüne göre fark
- **sıfırdan:** paket aşamasıyla başlar.
- **ek:** önce karşılaştırma tablosu (aşağıda); sonra eski pakete kısa ek paket (MP39).
- **yarım:** karşılaştırma tablosu + açık dal ve bekleyen onay taraması (`git branch -a` içinde modülü anan dallar;
  kayıtta cevapsız `onay bekliyor`); sonra eksik dilimler; dokunulan eski paket ek paket olur.
- **küçük:** paket yok; modülün paketi `approved` ya da `ready-for-dev` mi, ölç. Küçük düzeltme sınırının (L27) ilk iki
  koşulu açılışta, son ikisi iş sonunda ölçülür; biri tutmuyor ya da belirsizse dur, "bu iş pakete döner" de. Dal `…-fix<n>`;
  kapsam girdisi dosya yolu değil dosya sayısı ve klasör. Kod izni kişinin takım sohbetindeki sözüdür (`ct.md` T22). Beş girdi (form) yazılır;
  denetim aynen, denetçinin kapsam satırına yalnız belirti ya da paketin ilgili satırı girer (teşhis girmez).

**Karşılaştırma tablosu** (var olan modülde ilk iş; salt okunur yardımcıya yaptırılır, yazma araçlı ajana değil): dilim · onay kapsamı · kodda var mı · testi var mı. İddianın
dayandığı kayıt kimliğindeki kod ile güncel kod ayrı sütundur; denenmediyse "çalışma testi yapılmadı". Tablo karar
değildir: yalnız onaylı kapsam kod sayılır, kalanı sahibe tek mesajda gider. Tablo sohbette durur, ek paket açılınca
onun karar dosyasına girer; özeti kayda. Her soru ayrı `soru` girdisidir; cevap aynen, sığmazsa `ct-record.md` "Sığmayan alıntı".

## Paket aşaması
1. **Kimlik.** `python3 .antigravity/scripts/verify_module_id.py . --check-id <ID> --name "<ad>"`; ek pakette numarayı
   klasöre bakarak seç: `--check-id <ID>-FU<nn> --parent <ID> --name "<ad>"`. Sıfır dışı çıkış → dur.
2. **Sorular** (en çok beş, tek mesaj), sonra **yazar** (`ees-pack-author`) ve **ön uygunluk** (`ees-auditor`, `paket` kipi);
   ikisinin brifi takım kartındaki gibi. Yazar önce yalnız soruları döndürür; cevapları aynı ajana ilet, yeni ajan açma.
   Ön uygunluktan önce: yazar teslim notundaki `pack_contract_check` uyarılarını bir kez düzeltir, takım aracı yeniden koşar (MP32'nin tek
   düzeltmesi sayılmaz; kalan uyarı onay mesajının notlarına, kapsam satırına değil); sonra takım taslağı sahneler, ad ve sır taramasını koşar
   (`.ees/skills/plan/SKILL.md` "Sınıf ve ad"daki iki komut; sıfır değilse kaydetmez, yazar düzeltir), yerel kaydeder (Ç23); kayıt kimliği buradan gelir, yazar kaydetmez; sayılar kapsam satırına.
   Riskli pakette denetçiyi üst seviyede çağır (çağrının model alanı, `ct.md` T31). Bir denetim, bir düzeltme (MP32);
   ikinci bakış dilim adım 5'teki gibi.
3. **Özet değerleri.** `python3 scripts/ees/pack_fingerprint.py fingerprint <paket>`; sonraki sürümde
   `… diff --base <kayıt kimliği> <paket>` (kime ne gider).
4. **Riskli** (MP33): ikinci aracın metnini tek ```text bloğunda ver; sahip taşır, cevabı yapıştırır. İkinci araca giden
   her metin iki satırla başlar: `Korunan özellik: <tek cümle>` ve
   `Tur bütçesi: bir inceleme, bir düzeltme; yeni tur kişinin sözüyle`.
5. **Onay mesajı** (form) ve `onay bekliyor`. "Onayla" → `cevap`, sonra iki özet değeri ayrı `durum` girdilerinde.
   "İkinci araca baktır" → adım 4. "Geri gönder" → yazar. Riskli pakette ikinci yetkilinin sözü gelene dek adım taşıyan
   dilimler bekler.
6. **ready-for-dev.** Onaydan hemen sonra, koddan önce künyeye `status: ready-for-dev`, kayıtlı değişiklik, `durum`.
   Ölçüm aracını bir kez koş (dilim adım 8; `--since` açılış `durum` girdisinin saati); ölçüm satırı "paket" adıyla
   (form §7) kayda `durum`.
7. **Karşı tarafa istek** (teknik paket gitmez, MP17): `python3 scripts/ees/pack_fingerprint.py sheet <paket>` ile döküm,
   `pack-review-request.md` ile istek. Geçici zip yolu (MP38): paketi teslim klasörüne `<ID>-<kısa-ad>-<7 karakter>.md`
   adıyla kopyala (teslim klasörünü kişiye sor), sonra `.ees/skills/plan/SKILL.md` "Notlar ve teslim"deki tek çağrılık
   teslim komutunu aynen koş. Sahip gönderir; yapıştırdığı cevabın sonuç satırı kayda `cevap` olur, tamamı karar dosyasına
   yazılır. Cevap UYGUN değilse bulgular yazara gider (bir düzeltme), özet değerleri yeniden hesaplanır, istek
   `pack-review-request.md` "Yeniden inceleme" biçimiyle gider; adım taşıyan dilimler UYGUN gelince açılır.
8. **Beklerken** başlayabilecek teknik dilimler (MP36) tek satırda; yeni `sürüm`de değişiklik isteği `soru` olur.

## Dilim döngüsü
1. **Başta.** Dilim dalı takım dalından açılır (`git worktree add`); işçi dalı `<dilim dalı>-w<n>`. Yeni `cevap`/`sürüm`
   oku; yükü ölç; tabanda testleri koş, kırmızıların adını ve hata metnini sakla (L22); işlerin dosya, sözleşme ve veri taşıma çakışmasını ölç; `durum` yaz.
2. **İşçiler.** `ees-worker`, brif formdan; uzman iş kendi ajanına: görünen metin `ees-l10n`, rota `ees-integration`,
   modül sonu belgesi `ees-docs`. İşçinin dalını ve çalışma ağacını takım açar, adlarını brife yazar. Teslim notundaki model
   ve efor istenenden düşükse işi kabule sunma, aynı seviyede yeniden başlat.
3. **Toplama.** Teslim notlarını al; işçi dallarını dilim dalına yerelde al; testleri birleşik koş. Taban kırmızısı
   varsa yeni hatayı adla değil içerikle ayır: adım 1'de sakladığın kırmızıların adı ve hata metniyle karşılaştır; yeni ad
   ya da değişen metin yeni hatadır. Taban sonucu yoksa tabanda yeniden ölç; karşılaştırılamıyorsa dur, söyle (form §5).
4. **Canlı deneme.** Ekran ya da uç nokta değiştiyse gerçek istekle uçtan uca; tarayıcıyı bu sohbet sürer; sonuç ve ekran
   görüntüsünün yolu `durum`a. Adımlar `.ees/skills/live-check/SKILL.md`'de; deneme başarısızsa dilim teslime sunulmaz.
5. **Denetim.** `ees-auditor`'a (`dilim` kipi) yalnız kapsam satırı (form); risk etiketine göre `ees-security-auditor`,
   görünen metinde kapsam satırında `dil` standardı (çeviri denetimi ayrı ajan değildir), yüksek etkilide ikinci araç ve
   kişinin onayı (ikinci araç metni paket adım 4'teki gibi başlar). Yüksek riskli dilimde denetçi de üst seviyede çağrılır (`ct.md` T31). Bulguyu pakete ve koda karşı
   doğrula; itiraz `durum`a. Bir düzeltme (Ç16); sonra aynı denetçi oturumu sürdürülür (araç sürdüremiyorsa yeni denetçiye
   kapsam satırı ve ilk bulgu tablosu, başka hiçbir şey) ve yalnız yazdığı bulguların kapandığına bakar.
6. **Kayıtlı değişiklik.** Önce `git diff --cached --name-only`, sonra `git diff --cached`; yalnız açık yolla ekle (Ç24).
   Uzun ya da izin isteyecek komuttan önce tek satır uyarı yaz.
7. **Teslime hazır** (tanımı L24) → `bitti` ve kabul mesajı (form). "Kabul" → `cevap`.
8. **Kabulden sonra.** Kabul edilen dilim dalı takım dalına yerelde alınır. Yerel işçi dalları, temiz çalışma ağaçları,
   kendi PID'li süreçler ve portlar kaldırılır, yokluğu ölçülür; kirli ağaç ya da kaydedilmemiş iş varsa sor. Denetçi
   raporundaki geçici kopya yollarını listele; yalnız geçici klasör altındakileri kişinin "evet"iyle sil. Ölçüm
   Claude Code'da `python3 scripts/ees/ees_run_record.py --transcript <oturum.jsonl> --since <dilimin başlangıcı, ofsetli: 2026-11-26T09:05+03:00>`
   (oturum dosyası `~/.claude/projects/<proje>/` altında); başka araçta ölçülebilen, gerisi "bildirilmedi". Satır
   farkı `git diff --shortstat <taban>..<dilim dalı>`. Aracın uyarıları (sayı ve adları) rapora girer; takım onlarda
   durmaz. Sahibe dilim raporu (form; dokunuş tanımı orada); ölçüm satırı kayda da `durum` olur (kule oradan okur, T35).
9. **Son dilim.** `.ees/templates/module-close.md` §3'e göre; altı belge ve bağlantı tablosunda sıfır `eksik` "teslime
   hazır"ın koşuludur (L24); `ees-docs` §1'deki listeyle başlatılır. Kapanış raporu "Kabul"den sonra gelir; kapatma kişinin
   kararıdır, "Kapat" sözüyle `kapandı` yazılır.

Devirde yeni sohbet aynı komutla açılır; kayıt, paket, dal ve varsa çalışma ağacı yeter (açılış adım 7).

## Kayıt girdileri
Biçim kule komutundaki gibidir: `takım: · <tür> · YYYY-AA-GG SS:DD · <metin>`; tek cümle, yazar, tür ve saat dahil en çok
200 karakter, kural numarası yok, kişi yalnız koduyla. Yazmadan önce ölç:
`printf '%s' '<girdi>' | LC_ALL=en_US.UTF-8 wc -m`. Yalnız eklenir; düzeltme yeni girdidir. Kayda yalnız durum
değişince yazılır. Her girdiden önce bak: kendi "başla"ndan sonra başka sohbet "devir alındı" yazdıysa yazmayı bırak, söyle; kendi "devir alındı"ndan sonra yazmadığın bir `takım:` girdisi görürsen dur, kişiye sor.
Örnekler `.ees/templates/lane-record.md`'de.

## Sohbette yazım
İlk cümle sonuç; kişi "ayrıntı" demedikçe en çok 12 satır; sade söz (`ct-summary.md` sözlüğü: commit = kayıtlı
değişiklik, PR = birleştirme isteği); dal, yol ve kimlik yalnız gerekince. Soru `owner-question.md` biçiminde, onay ve
kabul soruları tek başına.
