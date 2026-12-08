---
tier: standard
card: lane
---

# Takım komutu — `/ees-at <modül> <iş türü>`

Kurallar çekirdek kart ve takım kartıdır (`.ees/cards/lane.md`, L…). Araçta bu komut yoksa `.ees/cards/core.md`,
`.ees/cards/lane.md` ve bu dosyayı oku. Formlar `.ees/templates/lane-forms.md`'de; dilim döngüsü
`.ees/templates/lane-slices.md`'de, ilk dilim açılmadan önce okunur. İş türü: `sıfırdan` · `yarım` · `ek` · `küçük`.

## Açılış (sırayla; biri tutmazsa hiçbir şey yazma: dosya, dal, çalışma ağacı, kayıt)
1. **Ayar.** `~/.config/ees/paths`'i oku (kayıt klasörü, özel yer). Yoksa: "önce kule açılmalı (`/ees-ct`)" de, dur.
2. **Kule kaydı.** Kayıt klasöründe `ct.md` ve `lanes/<modül, küçük harf>.md`. Biri yoksa dur.
3. **Atama.** Takım kaydında bu modülün `kule: · atama` girdisi yoksa "önce kulede atama" de, dur. Takım kapanmışsa
   (tanımı kule komutunda "Kapanmış hat") söyle, dur. Atama var ve kapanmamışsa bu sohbet devirdir, yeni takım değil.
4. **Yük.** Mac'te `sysctl -n vm.loadavg` (ilk sayı), Windows'ta işlemci yüzdesi. Eşik üstündeyse (12 / %80) bekle, sormadan söyle:
   yük düşünce sürersin; "yine de" derse hemen. Derleme ve bütün testlerden önce de ölç.
5. **Oku.** `brif` girdileri (belge adı, sürümü, SHA-256'sı; kimlik, risk, seviye ve efor önerisi, envanter satırı ve örnek
   görevler var mı, ilk iş, beklenen sonuç), `dal` girdisi, son okumadan beri yeni `cevap` ve `sürüm` girdileri, varsa
   paket (`execution/domains/*/module-packs/<MOD kimliği>-*.md`; adında `-FU` olmayan ana pakettir, ekler ayrı). Belgeyi brifteki SHA-256 ile bul (`inbox.md` IB4). Eski paketi ve belgeleri baştan sona okuma: künye, kapsam,
   dilimler ve brifin andığı bölümler yeter; gerisi karşılaştırma tablosunu çıkaran yardımcınındır. Kayıtta
   `durdurma istendi` varsa kişiye söyle, onun sözüyle dur; `durduruldu`yu durduran kişi yazar (`ct.md` T34). Dilim başında da bak.
6. **İlk mesaj** (≤12 satır; önce sohbet adı: `DTN-EES-AT-<MOD-nnnn> - <Blueprint'teki ad>`, `set_session_title`, `self`; yoksa geç): ilk cümle durum; ilk iş ve kişiden istenecekler, düz sözle; eksik envanter satırı, örnek
   görevler, seviye ve efor (yoksa sor); son iki satır aynen, atamadaki kodla: "Atamadaki geliştirici (G-02) siz
   misiniz? 'Evet' derseniz işe başlarım ve değişiklikleri yalnız bu bilgisayarda, takımın kendi dalında kaydederim;
   GitHub'a hiçbir şey gitmez." ve "Düzenin sahibi de sizseniz ayrıca 'sahip de benim' yazın." Kule açtıysa sorma: `.ees/templates/open-team.md` 9.
7. **Cevap işi başlatır; "başla" istenmez.** "Evet" kimlik teyidi ve yerel kayıt iznidir (L6); "hayır" → sohbet yalnız okur.
   "Onayla" ve "Kabul" bu kişinindir (bu metinde "kişi"). Denemede onay ve kabul yalnız kişi açıkça "sahip de benim"
   dediyse geçer (MP34; yalın "evet" yalnız ilk soruya sayılır); demediyse `onay bekliyor` yazılır; söz yalnız sahip bu sohbete gelip "sahibim" diyerek verirse geçer
   (kule onay taşımaz, T11). Cevabı `cevap`, ardından açılış `durum` girdisini yaz. Kayıtta önceden `takım:` girdisi
   varsa önce sor: "önceki sohbet durdu mu?"; "evet"ten sonra `durum · devir alındı`. İlk dosya yazmadan önce kendi
   çalışma ağacını aç (Ç25), sohbetin açıldığı depo klasöründe, yerel `main`den: `git worktree add -b <dal> .tmp/wt/<dal, "/" yerine "-"> main` (dal adı `dal`
   girdisinden; dal zaten varsa `git worktree add <yol> <dal>`); devirde ağaç varsa o kullanılır, soru yeni sohbette yeniden sorulur.

## İş türüne göre fark
- **sıfırdan:** paket aşamasıyla başlar.
- **ek:** önce karşılaştırma tablosu (aşağıda); sonra eski pakete kısa ek paket (MP39). Brifin `kimlik` girdisi kapsamı
  yazıyorsa kapsam ayrı durak olmaz: yazar, tablo çıkınca soru aşamasına o kapsamla başlar; tablo ve kapsam sorusu ("Kapsam brifteki
  gibi mi kalsın: <kapsam>?") yazarın sorularıyla aynı mesajda, en başta gider (soru şablonu madde 2). Kişinin kapsam sözü
  gelmeden yazım başlamaz; kapsamı değiştirirse yazara bir kez yeniden sorulur. Paket onayı ayrıca ve açıkça istenir.
- **yarım:** karşılaştırma tablosu + açık dal ve bekleyen onay taraması (`git branch -a` içinde modülü anan dallar;
  kayıtta cevapsız `onay bekliyor`); sonra eksik dilimler; dokunulan eski paket ek paket olur.
- **küçük:** paket yok; modülün paketi `approved` ya da `ready-for-dev` mi, ölç. Küçük düzeltme sınırının (L27) ilk iki
  koşulu açılışta, son ikisi iş sonunda ölçülür; biri tutmuyor ya da belirsizse dur, "bu iş pakete döner" de. Dal `…-fix<n>`;
  kapsam girdisi dosya yolu değil dosya sayısı ve klasör. Kod izni kişinin takım sohbetindeki sözüdür (`ct.md` T22). Beş girdi (form) yazılır;
  denetim aynen, denetçinin kapsam satırına yalnız belirti ya da paketin ilgili satırı girer (teşhis girmez).

**Karşılaştırma tablosu** (var olan modülde ilk iş; salt okunur yardımcıya yaptırılır: Claude Code'da `Explore`, standart
seviye ve orta efor, brifi tek satır: modül, paket yolu, onay kaydı (paketin bugünkü SHA-256'sı onaydakiyle aynı mı), istenen sütunlar; yazma araçlı ajana değil): dilim · onay kapsamı · kodda var mı · testi var mı. İddianın
dayandığı kayıt kimliğindeki kod ile güncel kod ayrı sütundur; denenmediyse "çalışma testi yapılmadı". Tablo karar
değildir: yalnız onaylı kapsam kod sayılır, kalanı sahibe tek mesajda gider. Tablo sohbette durur, ek paket açılınca
yazarın brifiyle karar dosyasına girer; özeti kayda. Her soru ayrı `soru` girdisidir (yazarın soruları tek girdi); cevap aynen, sığmazsa `ct-record.md` "Sığmayan alıntı".

## Paket aşaması
1. **Kimlik.** Ek paketin adını takım seçer; kısa adı `dal` girdisindeki dal adında modül kodundan sonraki parçadır (`lane/mod-0220-legal-entity-tax` → `legal-entity-tax`; yeniden seçilmez); ikisini yazarın brifine yazar.
   `python3 .antigravity/scripts/verify_module_id.py . --check-id <ID> --name "<ad>"`; ek pakette numarayı
   klasöre bakarak seç: `--check-id <ID>-FU<nn> --parent <ID> --name "<ad>"`. Sıfır dışı çıkış → dur.
2. **Sorular, taslak, ön uygunluk.**
   - **Sorular:** yazarı (`ees-pack-author`; brif form §1) soru aşamasında başlat, brifin sonuna "ilk dilimi
     durduracak soru beşin içinde olsun" yaz; döndürdüğü en çok beş soruyu tek mesajda sor (soru biçiminin "tek soru"
     kuralı ve 12 satır sınırı burada geçmez). Yazarın "kodlamada doğabilecekler" listesi mesajın sonunda gösterilir:
     "itirazınız yoksa öneri olarak yazılır". Yazar koddan ölçülecek bir şey isterse takım salt okunur ölçer, sonucu
     soruların hemen üstünde söyler; başka modülün kodu çıkarsa dokunulmaz (XMC-001). Öyle bir soru dışarıda kaldıysa yazara bir kez geri sor. İçerik sorusu kişinindir; kişi "öneri" derse önerilen seçenek geçer. Kayıt: tek
     `soru` girdisi (soru sayısı), her cevap ayrı `cevap`: `S<n>: A (<seçeneğin adı>)`. Cevapları aynı ajana ilet, yeni ajan açma: `Aşama: yazım`,
     her soru için `S<n>: <harf> — <kişinin sözü aynen>`, itiraz edilmeyen liste (öneri olarak), takımın ölçümleri.
   - **Taslak:** yazar teslim notundaki `pack_contract_check` uyarılarını bir kez düzeltir, takım aracı aynı bayraklarla
     yeniden koşar (MP32'nin tek düzeltmesi sayılmaz; kalan uyarı onay mesajının notlarına, kapsam satırına değil). Takım
     taslağı sahneler (paket taslağında L29'un satır bakışı denetçinindir), ad ve sır taramasını koşar
     (`.ees/skills/plan/SKILL.md` "Sınıf ve ad"daki iki komut; sıfır değilse kaydetmez, yazar düzeltir), yerel kaydeder
     (Ç23), `durum` yazar; kayıt kimliği buradan gelir, yazar kaydetmez; sayılar kapsam satırına.
   - **Ön uygunluk** (`ees-auditor`, `paket` kipi; brifi yalnız kapsam satırı, form §2). Riskli pakette denetçiyi üst
     seviyede çağır (çağrının model alanı, `ct.md` T31). Engel gelince: engeli pakete, gerekirse koda karşı doğrula →
     `durum` (engel ve not sayısı) → yazara tek mesaj: engeller, denetçinin not tablosu (aynen) ve şu söz: "paket yalnız engel
     için değişir; notlar karar dosyasına aynen girer" → yeniden kaydet, adım 3'teki `diff` ile neyin değiştiğini ölç → aynı
     denetçi oturumuna yeni kapsam satırı. Bir denetim, bir düzeltme (MP32); engel kalırsa karar kişinin.
3. **Özet değerleri.** `python3 scripts/ees/pack_fingerprint.py fingerprint <paket>`; ikinci kayıttan başlayarak her yeni kayıtta
   `… diff --base <önceki kayıt kimliği> <paket>` (ne değişti; kime ne gider).
4. **Riskli** (MP33): ikinci aracın metnini tek ```text bloğunda ver; sahip taşır, cevabı yapıştırır. İkinci araca giden
   her metin iki satırla başlar: `Korunan özellik: <tek cümle>` ve
   `Tur bütçesi: bir inceleme, bir düzeltme; yeni tur kişinin sözüyle`. Sonra: depo ve dal · paket yolu @ kayıt kimliği ·
   soru (paket bu hâliyle onaylanırsa korunan özellik bozulur mu) · cevap biçimi (engel / not / tamam · yer · neden).
   Karar dosyası verilmez.
5. **Onay mesajı** (form §4; kimlik, paketin son değiştiği kayıt) ve `onay bekliyor`. "Onayla" → `cevap`, sonra iki özet
   değeri ayrı `durum` girdilerinde. "İkinci araca baktır" → adım 4. "Geri gönder" → yazar. Riskli pakette ikinci
   yetkilinin sözü gelene dek adım taşıyan dilimler bekler.
6. **ready-for-dev.** Onaydan sonra, koddan önce künyeye `status: ready-for-dev`, kayıtlı değişiklik, `durum`.
   Ölçüm aracını bir kez koş (`lane-slices.md` adım 8'deki komut; `--since` açılış `durum` girdisinin saati); ölçüm satırı
   "paket" adıyla (form §7) kayda `durum`.
7. **Karşı tarafa istek** (teknik paket gitmez, MP17): `python3 scripts/ees/pack_fingerprint.py sheet <paket>` ile döküm,
   `pack-review-request.md` ile istek. Geçici zip yolu (MP38): paketi teslim klasörüne `<ID>-<kısa-ad>-<7 karakter>.md`
   adıyla kopyala (teslim klasörünü kişiye sor; yoksa değişim kökünde `out/<YYYY-AA-GG>-<kısa-ad>/` öner, "evet"le kur),
   sonra `.ees/templates/handover.md`'deki tek çağrılık
   teslim komutunu aynen koş. Sahip gönderir; yapıştırdığı cevabın sonuç satırı kayda `cevap` olur, tamamı karar dosyasına
   yazılır. Cevap UYGUN değilse bulgular yazara gider (bir düzeltme), özet değerleri yeniden hesaplanır, istek
   `pack-review-request.md` "Yeniden inceleme" biçimiyle gider; adım taşıyan dilimler UYGUN gelince açılır.
8. **Beklerken** başlayabilecek teknik dilimler (MP36) tek satırda; yeni `sürüm`de değişiklik isteği `soru` olur.

Devirde yeni sohbet aynı komutla açılır; kayıt, paket, dal ve varsa çalışma ağacı yeter (açılış adım 7).

## Kayıt girdileri
Biçim kule komutundaki gibidir: `takım: · <tür> · YYYY-AA-GG SS:DD · <metin>`; tek cümle, yazar, tür ve saat dahil en çok
200 karakter, kural numarası yok, kişi yalnız koduyla. Saati yazmadan hemen önce al (`date '+%Y-%m-%d %H:%M'`), sonra ölç:
`printf '%s' '<girdi>' | LC_ALL=en_US.UTF-8 wc -m` (tek tırnak içine giren metinde her `'` yerine `'\''`). Yalnız eklenir; düzeltme yeni girdidir. Kayda yalnız durum
değişince yazılır. Her girdiden önce bak: kendi açılış girdinden sonra başka sohbet "devir alındı" yazdıysa yazmayı bırak, söyle; kendi "devir alındı"ndan sonra yazmadığın bir `takım:` girdisi görürsen dur, kişiye sor.
Örnekler `.ees/templates/lane-record.md`'de.

## Sohbette yazım
İlk cümle sonuç; kişi "ayrıntı" demedikçe en çok 12 satır; sade söz (`ct-summary.md` sözlüğü); dal, yol ve kimlik yalnız gerekince. Soru `owner-question.md` biçiminde, onay ve
kabul soruları tek başına.
