# Şablon — dilim döngüsü (takım komutunun devamı)

Kim kullanır: takım sohbeti, ilk dilimi açmadan hemen önce okur (`.ees/skills/lane/SKILL.md`). Adımlar buraya
takım komutundan sözcüğü değişmeden taşındı; "paket adım" sözleri o komutun "Paket aşaması"dır. L… = `.ees/cards/lane.md`.

1. **Başta.** Dilim dalı takım dalından açılır (`git worktree add`); işçi dalı `<dilim dalı>-w<n>`. Yeni `cevap`/`sürüm`
   oku; yükü ölç; tabanda testleri koş, kırmızıların adını ve hata metnini sakla (L22); işlerin dosya, sözleşme ve veri taşıma çakışmasını ölç; `durum` yaz.
2. **İşçiler.** `ees-worker`, brif formdan; uzman iş kendi ajanına: görünen metin `ees-l10n`, rota `ees-integration`,
   modül sonu belgesi `ees-docs`. İşçinin dalını ve çalışma ağacını takım açar, adlarını brife yazar. Model çağrının `model`
   alanıyla verilir; teslimde nottan değil çalıştırma kaydından ölçülür (`ees_run_record.py`), `durum`a yazılır. Düşükse
   kabule sunma, bir kez yeniden başlat; yine düşükse ya da ölçülemiyorsa sor.
3. **Toplama.** Teslim notlarını al; işçi dallarını dilim dalına yerelde al; testleri birleşik koş. Taban kırmızısı
   varsa yeni hatayı adla değil içerikle ayır: adım 1'de sakladığın kırmızıların adı ve hata metniyle karşılaştır; yeni ad
   ya da değişen metin yeni hatadır. Taban sonucu yoksa tabanda yeniden ölç; karşılaştırılamıyorsa dur, söyle (form §5).
4. **Canlı deneme.** Ekran ya da uç nokta değiştiyse gerçek istekle uçtan uca; tarayıcıyı bu sohbet sürer; sonuç ve ekran
   görüntüsünün yolu `durum`a. Adımlar `.ees/skills/live-check/SKILL.md`'de; deneme başarısızsa dilim teslime sunulmaz.
   Test hesabı yoksa tek kutu ("<numara> Canlı": denemesiz kabule sun / bekle). "Denemesiz" kabul değildir: `durum · canlı
   deneme borcu: <dilimler>`; kabul sorusu "yapılmadı (borç)" der; borç kapanmadan son dilim kabule sunulmaz.
5. **Denetim.** `ees-auditor`'a (`dilim` kipi) yalnız kapsam satırı (form); risk etiketine göre `ees-security-auditor`,
   görünen metinde kapsam satırında `dil` standardı (çeviri denetimi ayrı ajan değildir), yüksek etkilide ikinci araç ve
   kişinin onayı (ikinci araç metni paket adım 4'teki gibi başlar). Yüksek riskli dilimde denetçi de üst seviyede çağrılır (`ct.md` T31). Bulguyu pakete ve koda karşı
   doğrula; itiraz `durum`a. Bir düzeltme (Ç16); sonra aynı denetçi oturumu sürdürülür (araç sürdüremiyorsa yeni denetçiye
   kapsam satırı ve ilk bulgu tablosu, başka hiçbir şey) ve yalnız yazdığı bulguların kapandığına bakar.
6. **Kayıtlı değişiklik.** Önce `git diff --cached --name-only`, sonra `git diff --cached`; yalnız açık yolla ekle (Ç24).
   Uzun ya da izin isteyecek komuttan önce tek satır uyarı yaz.
7. **Teslime hazır** (tanımı L24) → `bitti` ve kabul mesajı (form). "Kabul" → `cevap`. Yüksek etkili işte ikinci aracın
   cevabı kayıtta yoksa ya da engeli açıksa `bitti` ve kabul mesajı yazılmaz (önce adım 5; sunulacak dilimlere tek metin);
   mesaj ve soru sonucunu söyler. Kutudan önce yazı gelir (`owner-question.md` 8e).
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
