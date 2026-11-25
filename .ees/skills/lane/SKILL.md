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
4. **Kimlik.** Atamadaki kodu anarak bir kez sor: "Atamadaki geliştirici (G-02) siz misiniz?" "Hayır" → sohbet yalnız okur.
5. **Yük.** Mac'te `sysctl -n vm.loadavg` (ilk sayı), Windows'ta işlemci yüzdesi. Eşik üstündeyse (12 / %80) bekle ve söyle;
   kişi "yine de" derse başla. Derleme ve bütün testlerden önce yeniden ölç.
6. **Oku.** `brif` girdileri (belge yolları ve sürümü, kimlik, risk, seviye ve efor önerisi, ilk iş, beklenen sonuç),
   `dal` girdisi, son okumadan beri yeni `cevap` ve `sürüm` girdileri, varsa paket. Belgeyi kulenin teyitli girdisindeki
   kayıtlı değişiklikten oku.
7. **İlk mesaj** (≤12 satır): ilk cümle durum; eksik envanter satırı, örnek görevler, seviye ve efor (yoksa sor; sohbet
   standart seviyede); ilk iş; "başla" isteği. "Başla" gelince `cevap` yaz. İlk yazmadan önce kendi çalışma ağacını aç
   (`git worktree add`, dal adı `dal` girdisinden; Ç25).

## İş türüne göre fark
- **sıfırdan:** paket aşamasıyla başlar.
- **ek:** önce karşılaştırma tablosu (aşağıda); sonra eski pakete kısa ek paket (MP39).
- **yarım:** karşılaştırma tablosu + açık dal ve bekleyen onay taraması (`git branch -a` içinde modülü anan dallar;
  kayıtta cevapsız `onay bekliyor`); sonra eksik dilimler; dokunulan eski paket ek paket olur.
- **küçük:** paket yok. Önce takım kartının küçük düzeltme sınırı (dört koşul) ölçülür; biri tutmuyor ya da belirsizse
  dur, "bu iş pakete döner" de. Kod izni kişinin takım sohbetindeki sözüdür (`ct.md` T22). Beş girdi (form) yazılır;
  denetim aynen, denetçi brifine hata kaydı ya da paketin ilgili satırı girer.

**Karşılaştırma tablosu** (var olan modülde ilk iş): dilim · onay kapsamı · kodda var mı · testi var mı. İddianın
dayandığı kayıt kimliğindeki kod ile güncel kod ayrı sütundur; denenmediyse "çalışma testi yapılmadı". Tablo karar
değildir: yalnız onaylı kapsam kod sayılır, kalanı sahibe tek mesajda gider.

## Paket aşaması
1. **Kimlik.** `python3 .antigravity/scripts/verify_module_id.py . --check-id <ID> --name "<ad>"`; ek pakette numarayı
   klasöre bakarak seç: `--check-id <ID>-FU<nn> --parent <ID> --name "<ad>"`. Sıfır dışı çıkış → dur.
2. **Sorular** (en çok beş, tek mesaj), sonra **yazar** (ajan adı 5. başlıkta) ve **ön uygunluk** (salt okunur alt ajan);
   ikisinin brifi takım kartındaki gibi. Bir denetim, bir düzeltme (MP32).
3. **Özet değerleri.** `python3 scripts/ees/pack_fingerprint.py fingerprint <paket>`; sonraki sürümde
   `… diff --base <kayıt kimliği> <paket>` (kime ne gider).
4. **Riskli** (MP33): ikinci aracın metnini tek ```text bloğunda ver; sahip taşır, cevabı yapıştırır.
5. **Onay mesajı** (form) ve `onay bekliyor`. "Onayla" → `cevap`, sonra iki özet değeri ayrı `durum` girdilerinde.
   "İkinci araca baktır" → adım 4. "Geri gönder" → yazar. Riskli pakette ikinci yetkilinin sözü gelene dek adım taşıyan
   dilimler bekler.
6. **ready-for-dev.** Onaydan hemen sonra, koddan önce künyeye `status: ready-for-dev`, kayıtlı değişiklik, `durum`.
7. **Karşı tarafa istek** (teknik paket gitmez, MP17): `python3 scripts/ees/pack_fingerprint.py sheet <paket>` ile döküm,
   `pack-review-request.md` ile istek. Geçici zip yolu (MP38): paketi teslim klasörüne `<ID>-<kısa-ad>-<7 karakter>.md`
   adıyla kopyala, sonra `.ees/skills/plan/SKILL.md` "Notlar ve teslim"deki tek çağrılık teslim komutunu aynen koş.
   Sahip gönderir; yapıştırdığı cevabın sonuç satırı kayda `cevap` olur, tamamı karar dosyasına yazılır.
8. **Beklerken** başlayabilecek teknik dilimler (MP36) tek satırda; yeni `sürüm`de değişiklik isteği `soru` olur.

## Dilim döngüsü
1. **Başta.** Yeni `cevap`/`sürüm` oku; yükü ölç; işlerin dosya, sözleşme ve veri taşıma çakışmasını ölç; `durum` yaz.
2. **İşçiler.** Brif formdan; uzman iş kendi ajanına (adları 5. başlıkta).
3. **Toplama.** Teslim notlarını al; işçi dallarını dilim dalına yerelde al; testleri birleşik koş.
4. **Canlı deneme.** Ekran ya da uç nokta değiştiyse gerçek istekle uçtan uca; tarayıcıyı bu sohbet sürer; sonuç ve ekran
   görüntüsünün yolu `durum`a.
5. **Denetim.** İşi yazmayan denetçiye yalnız kapsam satırı (form); risk etiketine göre güvenlik denetçisi, çeviri denetimi,
   yüksek etkilide ikinci araç ve kişinin onayı. Bulguyu pakete ve koda karşı doğrula; itiraz `durum`a. Bir düzeltme (Ç16).
6. **Kayıtlı değişiklik.** Önce `git diff --cached --name-only`, sonra `git diff --cached`; yalnız açık yolla ekle (Ç24).
   Uzun ya da izin isteyecek komuttan önce tek satır uyarı yaz.
7. **Teslime hazır** (birleşik testler yeşil, her ölçüt bir teste bağlı) → `bitti` ve kabul mesajı (form). "Kabul" → `cevap`.
8. **Kabulden sonra.** Yerel işçi dalları, temiz çalışma ağaçları, kendi PID'li süreçler ve portlar kaldırılır, yokluğu
   ölçülür; kirli ağaç ya da kaydedilmemiş iş varsa sor. Ölçüm Claude Code'da
   `python3 scripts/ees_run_record.py --transcript <oturum.jsonl>`; başka araçta ölçülebilen, gerisi "bildirilmedi".
   Sahibe dilim raporu (form).
9. **Son dilim.** Modül sonu belgeleri (12. başlık). Kapatma kişinin kararıdır; sözüyle `kapandı` yazılır.

Devirde yeni sohbet aynı komutla açılır; kayıt, paket ve dal yeter.

## Kayıt girdileri
Biçim kule komutundaki gibidir: `takım: · <tür> · YYYY-AA-GG SS:DD · <metin>`; tek cümle, yazar, tür ve saat dahil en çok
200 karakter, kural numarası yok, kişi yalnız koduyla. Yazmadan önce ölç:
`printf '%s' '<girdi>' | LC_ALL=en_US.UTF-8 wc -m`. Yalnız eklenir; düzeltme yeni girdidir. Kayda yalnız durum
değişince yazılır. Örnekler (MOD-0220; FU01, G-02, G-03, kimlik ve özet değerleri uydurmadır):
- `takım: · durum · 2026-11-26 09:05 · sohbet açıldı, G-02 yazıyor, ek iş, ilk iş karşılaştırma tablosu`
- `takım: · cevap · 2026-11-26 09:07 · "başla" · sahibin sözüyle`
- `takım: · soru · 2026-11-26 09:40 · kime: G-03 · Legal Entity silinince bağlı örgüt birimine ne olur?`
- `takım: · onay bekliyor · 2026-11-26 14:10 · MOD-0220-FU01 @ a1b2c3d, ön uygunluk 0 engel 2 not, riskli değil`
- `takım: · durum · 2026-11-26 14:31 · MOD-0220-FU01 @ a1b2c3d onaylandı; onaya bağlı kısmın özeti 3f2a…` (64 karakterin tamamı; 160 karakter)
- `takım: · durum · 2026-11-26 14:33 · künyeye status: ready-for-dev yazıldı, kayıtlı değişiklik b4c5d6e`
- `takım: · cevap · 2026-11-29 11:00 · süreç mühendisliği, sahibin yapıştırdığı: "Sonuç: UYGUN" · tamamı karar dosyasında`
- `takım: · bitti · 2026-11-27 16:20 · DL-1 teslime hazır: birleşik testler 48/48 yeşil, AC-1…AC-3 teste bağlı, kabulünüz bekleniyor`
- `takım: · istek · 2026-11-27 17:00 · takım kartı için öneri: <tek cümle> · karar düzenin sahibinin`

## Sohbette yazım
İlk cümle sonuç; kişi "ayrıntı" demedikçe en çok 12 satır; sade söz (`ct-summary.md` sözlüğü: commit = kayıtlı
değişiklik, PR = birleştirme isteği); dal, yol ve kimlik yalnız gerekince. Soru `owner-question.md` biçiminde, onay ve
kabul soruları tek başına.
