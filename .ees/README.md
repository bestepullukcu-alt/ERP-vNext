# .ees — EES kaynak klasörü (yeniden kuruluyor)

**Durum:** yeniden kurulum sürüyor (Kasım 2026) ve yalnız bu dalda; dalın uzakta karşılığı yok, hiçbir şey gönderilmedi.
On üç başlığın metinleri yazıldı; sahibin 25 Kasım sözüyle dört güvenlik sıkılaştırması, modül turu adımı ve GitHub biçimi
(`standards/github-form.md`; yürürlükte değil) de yazıldı.
İkinci aracın incelemesi bitti: 26 Kasım'da dört paketin dördü de (başlık 4–13) "UYGUN" çıktı; başlık 1–3 daha önce kapanmıştı.
Sahip yeni düzeni henüz denemedi; sırada sahibin sıfırdan modül denemesi, bağımsız puanlama ve tek birleştirme isteği var.
Ana daldaki `.ees` bugüne kadarki pilot sürümüdür.

Bu klasörde yalnız insanın yazdığı metinler durur. Kökte yalnız bu tabela ve dağıtım listesi bulunur; her şey bir klasörün içindedir: `cards/` (kartlar), `skills/` (komut metinleri), `agents/` (ajan gövdeleri), `templates/` (şablonlar), `standards/` (çizelge ve standartlar). Araçların okuduğu kopyaları kopyalama aracı üretir (`python3 scripts/ees/sync_adapters.py`; denetim için `--check`); kopyalar elle
düzenlenmez. Dosya, klasör ve kimlik adları İngilizce, metinler Türkçedir.
Kişiye görünen yazıda kule "CT", takım "AT" diye anılır (`templates/owner-question.md` 8 i); bu dosyalardaki "kule" ve "takım" iç addır.

Durum sütununda üç kalıp sözü kullanılır: **A** = "yazıldı; ipucusuz denetimden geçti; ikinci araç: UYGUN (26 Kasım); sahip
denemedi" (başlık 4–6 ve 7–8 paketleri) · **B** = "yazıldı; 25 Kasım'da ipucusuz denetlendi; ikinci araç: UYGUN (26 Kasım); sahip
denemedi" (başlık 9–12'nin ilk kısmı) · **C** = "sahibin 25 Kasım sözüyle yazıldı; aynı gece ipucusuz denetlendi (engel yok); ikinci
araç: UYGUN (26 Kasım); sahip denemedi" (dört sıkılaştırma, modül turu, GitHub biçimi; ikinci ağ 26 Kasım'da eklendi).
25 Kasım gecesi ikinci aracın birinci turu dört paketin hepsinde yapıldı: 13 engel ve 6 önemli bulgu çıktı; hepsi düzeltildi
ya da karara bağlandı; "teslime hazır"daki taban kırmızısı okunuşuna sahip 26 Kasım'da "evet" dedi. Dar ikinci turda başlık 4–6, 7–8 ve 11–13 paketleri, sahibin sözüyle yapılan üç ek bakışın sonunda başlık 9–10 paketi "UYGUN" çıktı (26 Kasım).
Bayt sayıları bu yazıda `wc -c` ile ölçüldü; sınırın 100 bayt yakınındakiler "sınırda" diye işaretli.

| Yol | Ne | Durum |
|---|---|---|
| `cards/core.md` | Herkesin okuduğu ortak kart (Ç1–Ç30) | taşındı (başlık 1); başlık 4–6'daki düzeltmeler (Ç3, Ç6, Ç21, Ç23, Ç27): A; Ç29'un başlık 12 düzeltmesi: B; Ç6'daki yerel alma açıklaması sahibin 25 Kasım sözüyle kaldı; Ç23–Ç24'teki iki küçük düzeltme (GitHub biçiminin yolu; Claude'da fren toplu eklemeyi ve sığ fetch'i artık reddediyor): C; kartın tamamının ipucusuz denetimi tek birleştirme isteğinden önce yapılacak; 9.986 / 10.000 bayt, sınırda |
| `cards/ct.md` | Kule kartı (T1–T37) | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; T5 (başlık 2) ve T30 (başlık 3) ikinci araçla incelendi; başlık 4 ve 8'deki gönderme düzeltmeleri: A; canlıya geçiş göndermeleri (başındaki not, T13) dosya yolunu gösteriyor: C; 9.996 / 10.000 bayt, sınırda |
| `cards/lane.md` | Takım kartı (L1–L35) | başlık 4–8: A; başlık 12'de "Başka başlıkta" listesinden bir satır çıktı: B; başlık 9 satırı çıktı, başlık 13 satırı dosya yolunu gösteriyor: C; 10.000 / 10.000 bayt, sınırda |
| `cards/writer.md` | Yazan ajanların ortak kartı (Y1–Y10) | Y1–Y9 (başlık 5): A; Y10 (başlık 9): B; 2.989 / 3.000 bayt, sınırda |
| `cards/checker.md` | Denetleyen ajanların ortak kartı (D1–D10) | A; 2.492 / 2.500 bayt, sınırda |
| `skills/ct/SKILL.md` | Kule komutu: sohbet açılınca yapılanlar | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; "Süreç ve plan" eki başlık 2'de (iki araçla incelendi; sahip denemedi); başlık 6'da kural eksiltmeden kısaldı (13.781 / 14.000 bayt): A; kural turu (3 Aralık): açılış soruları tek mesajda, tek atama kutusu, aynı modül sorusu aynı raporda; boş ad listesi açılış mesajında istenir; 13.960 / 14.000 bayt; 7 Aralık (altıncı düzeltme): "Hat açılırken" adım 5, takım sohbetini kule açar; 14.000 / 14.000 bayt |
| `skills/inbox/SKILL.md` | INBOX komutu: kişinin gelen kutusu sohbeti (`/ees-inbox`) | 9 Aralık'ta yazıldı (sahibin kararı); aynı gün ajan provalarında denendi, bağımsız alt ajan inceledi (engel yok; yedi düzeltme işlendi); sahip denemedi, ikinci araç bakmadı; 5.986 / 6.000 bayt |
| `skills/plan/SKILL.md` | Planlama komutu: "AT · Süreç ve plan" sohbeti (`/ees-plan`) | başlık 2'de yazıldı; ajan provasında denendi, iki araçla incelendi (24 Kasım); başlık 6'daki küçük kısaltma: A; sır taraması ve GitHub biçimi satırı (başlık 9, 13): C; kural turu (3 Aralık): ilk mesaj (kim yazıyor, belgenin yeri, MVP adı), bizim hazır taslağımızın yolu, teslim bloğu `templates/handover.md`'ye taşındı; taslağı yalnız sahip ister; hazır taslağı sohbet kendisi kopyalar; 9.492 / 9.500 bayt; sahip denemedi |
| `skills/lane/SKILL.md` | Takım komutu (`/ees-at`) | başlık 4–8: A; devir işareti ve geçici kopya temizliği (başlık 10), son dilim adımı (başlık 12): B; paket taramasının kayıttan önceye alınması (başlık 9): C; kural turu (3 Aralık): açılışta tek soru, "başla" kalktı, dilim döngüsü `templates/lane-slices.md`'ye taşındı; "ek" işinde kapsam ayrı durak değil, yazarın soruları için mesaj biçimi; kapsam o mesajın başında soru olarak sorulur, söz gelmeden yazım başlamaz; 11.920 / 12.000 bayt |
| `skills/module-research/SKILL.md` | Modül araştırma talimatı (yeni, var olan ve yarım modül) | taşındı; başlık 6'da yeniden yazıldı: A; 2.918 / 3.500 bayt |
| `skills/live-check/SKILL.md` | Canlı deneme talimatı (`ees-live-check`) | başlık 6, 8: A; 2.334 / 3.000 bayt |
| `agents/` | Sekiz ajanın gövdesi (1.653–2.751 / 3.000 bayt) | başlık 5 ve 8: A; belge ajanının başlık 12 eki: B |
| `standards/module-pack.md` | Modül paketi kuralları (MP1…MP40) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); başlık 4–5'teki gönderme düzeltmeleri: A; sahip denemedi; 14.333 / 14.336 bayt, sınırda |
| `standards/module-pack-conditional.md` | Koşullu ek bölümler (13 tür) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); başlık 12'de tek eski ajan adı düzeldi: B; sahip denemedi |
| `standards/module-pack-findings.md` | Sık çıkan paket bulguları (bugün yalnız biçim, liste boş) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `standards/model-tiers.md` | Model seviyeleri çizelgesi | taşındı; ajanların varsayılanı (başlık 5) ve tek gönderme (başlık 8): A; geri kalanı gözden geçirilmedi |
| `standards/ees-change.md` | EES metinleri nasıl değişir (EC1–EC11) | EC1–EC9 (başlık 7–8): A; EC10 (başlık 9), EC6 eki ve EC11 (başlık 12): B; 2.494 / 2.500 bayt, sınırda |
| `standards/old-system-map.md` | Eski düzenden EES'e ad ad harita | B (başlık 11); 7.988 / 8.000 bayt |
| `standards/inbox.md` | Gelen kutusu ve belgelerin yeri (IB1–IB13) | yazıldı (30 Kasım); testleri yeşil; ipucusuz denetim ve ikinci araç bakmadı; sahip denemedi |
| `standards/github-form.md` | GitHub biçimi: canlıya geçişte onay, kabul ve kayıt (G1–G17) | C (başlık 13); YÜRÜRLÜKTE DEĞİL; 5.165 / 6.000 bayt |
| `templates/ct-summary.md` | Kulenin sahibe raporu | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; MVP satırı ve süreç–plan kutuları başlık 2'de (iki araçla incelendi, 24 Kasım); "denemede yok" (başlık 8): A; "hiçbir kod tek başına yazılmaz" (başlık 10) ve bakım denetimi notu (başlık 12): B; 7 Aralık: rapor düz yazı, sorular aracın soru kutusunda, en çok üçü (beşinci düzeltme; iki kör rol ajanıyla denendi); "Sohbet" sorusu ve "sohbeti başlamadı" durumu (altıncı düzeltme; iki kör rol ajanıyla denendi) |
| `templates/ct-record.md` | Kule kaydının türleri, biçimleri, örnekleri, komut blokları | başlık 6'da komuttan taşındı: A; 14 Aralık'ta bölüm 6 (arşiv) eklendi; 17.072 bayt (dağıtım listesinde sınırı yok) |
| `templates/owner-question.md` | Sahibe soru biçimi | kulenin kullandığı kadarı denendi, incelendi; takımlar da bu biçimi kullanır (takım kartı L32); 7 Aralık: kulenin raporu en çok üç soruyu ayrı kutularda sorar, görsel kart yok (beşinci düzeltme) |
| `templates/module-pack.md` | Paket şablonu: künye, yedi sabit bölüm | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/process-draft.md` | Kendi yazdığımız süreç taslağının biçimi | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/pack-review-request.md` | Paketi karşı tarafa götüren isteğin kalıbı | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/lane-forms.md` | Takımın yedi formu | başlık 4–8: A; belge ajanının brif satırı (başlık 12): B; tarama cümlesi (başlık 9): C; 7.998 / 8.000 bayt |
| `templates/lane-record.md` | Takım kaydının örnek girdileri (on iki takım girdisi, bir kanca girdisi) | A (başlık 8); devir ve kapanış örnekleri: B; bekleme kancası örneği: C; kural turu (3 Aralık): açılış ve soru–cevap örnekleri; 2.268 / 2.500 bayt |
| `templates/lane-slices.md` | Dilim döngüsünün dokuz adımı | kural turu (3 Aralık): takım komutundan sözcüğü değişmeden taşındı; 10–14 Aralık'ta üç dilimle denendi, dört kez düzeltildi; 4.479 / 4.500 bayt |
| `templates/handover.md` | Teslim listesi ve zip: dışarı gidecek dosyaların tek çağrılık komutu ve çıktılarının anlamı | kural turu (3 Aralık): planlama komutundan taşındı, komut bloğu bayt bayt aynı (`cmp`); yeni yerinden okunarak denenmedi; 1.909 / 2.000 bayt |
| `templates/wake.md` | Kuleyi uyandırma notu: planlama sohbeti "geçerli"den sonra kuleye tek satırlık haber gönderir; not onay değildir | 7 Aralık'ta yazıldı; iki rol ajanıyla denendi; gerçek iki sohbet arasında denenmedi |
| `templates/open-team.md` | Takım sohbetini INBOX'un açması: kişi gelen kutusu sohbetinde "aç" deyince INBOX o takımın sohbetini açar, her sözde bir tane; kule açmaz; açmak onay ya da kod izni değildir | 7 Aralık'ta yazıldı (altıncı düzeltme); iki kule ve bir takım rol ajanıyla denendi; aracın sohbet açması gerçekte bir kez ölçüldü; gerçek kule ile denenmedi 8 Aralık: yedinci düzeltme (takımda kimlik bir kez; kule yüke ve çalışan sohbet sayısına bakar); iki kör rol ajanı, yedi ve üç aşama. 8 Aralık: sekizinci düzeltme (model koşulu açmadan önce; sayım yalnız modül takımları); üç kör rol ajanı. |
| `templates/owner-inbox.md` | Gelen kutusu sohbeti: INBOX'un açtığı takım sohbetinin soru kutusu gelen kutusu sohbetinde görünür; takım her soruyu kutuyla sorar, kutu tek başına anlaşılır, kule yeniden sormaz ve kutu çizmez | 8 Aralık'ta yazıldı; uygulamanın kutuyu üst sohbete taşıması bilgisayarda bir kez ölçüldü (tek çağrı, iki soru, cevap alt sohbete ulaştı); telefonda ve gerçek kule ile denenmedi |
| `templates/module-close.md` | Modül kapanışı: altı belge, bağlantı tablosu, adımlar, rapor | B (başlık 12); modül turu adımı: C; 3.969 / 4.000 bayt, sınırda |
| `adapters.json` | Dağıtım listesi ve boyut sınırları (kopyalama aracı okur) | 21 kayıt: eski düzen 7, yeni düzen 14 (kule, planlama, takım ve INBOX komutu, araştırma, canlı deneme, sekiz ajan); 35 kopya (eski 13, yeni 22); `--check` → `OK 35 adapter(s)` |
| `scripts/ees/sync_adapters.py` | Kopyaları üretir ve denetler (eski ve yeni düzen birlikte) | yürürlükte; bu yeniden kurulumda `scripts/ees/` altına taşındı ve güncellendi |
| `scripts/ees/pack_fingerprint.py` | Paketin iki özet değerini ve uyum dökümünü hesaplar | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `scripts/pack_contract_check.py` | Yeni biçimli pakete bakan uyarı aracı (hiçbir işi durdurmaz) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `scripts/ees/inbox.py` | Gelen kutusu aracı (salt okunur): paket listesi, parmak izi ve sınıf denetimi, sır taraması, SHA-256 ile belge bulma | yazıldı (30 Kasım); 134 test yeşil, sınanan her koruma bozulunca bir test kırmızı; beş tur ipucusuz denetimin ve ikinci aracın iki bakışının bulguları işlendi (son bakış 1 Aralık: sekiz engel, sekizi de düzeltildi; ardından iki ipucusuz iç denetim iki ve yedi engel daha buldu; araç 2 Aralık'ta izin listesine sadeleştirildi: ilk satırda ve adlarda yalnız listelenen karakterler; bu hâle bakan üçüncü iç denetim bir engel ve gerçek bir kullanım hatası buldu (ev klasörü altındaki kökte `find` yol yazamıyordu), ikisi de düzeltildi; dördüncü iç denetim adlarla ilgili üç engel buldu, adlar yalnız İngilizce harflere indirildi ve diskteki yazımla birebir sorulur oldu; ikinci araç henüz bakmadı) |
| `scripts/ees/ees_run_record.py` | Tek ölçüm aracı: süre, token, dokunuş, uyarılar | eski düzenden; başlık 8'de `scripts/` kökünden taşındı (iki satır değişti): A; 77 test yeşil (bu yazıda koşuldu) |
| `scripts/known_failures.py` | Ortak hata defterine göre bilinen kırmızıları ayırır (CI ve eski akış) | eski düzenden, yerinde, değişmedi; takım komutu başlık 8'de bağlamıştı, ikinci aracın bulgusuyla ÇIKARILDI: araç dilimin tabanını değil ortak defteri ölçer ve defter bugün kendi doğrulamasından geçmiyor (ana dalda da; beş satır) |
| `scripts/hooks/command_brake.py` | Komut freni (Claude Code kancası) | eski düzenden, yürürlükte (`.claude/settings.json`); başlık 9'da üç yeni ret (toplu ekleme, ana dalda kayıtlı değişiklik, sığ fetch) ve ikinci aracın bulgusuyla dizin izlemesinin, yorum satırı, tırnak ve satır sonu okumasının düzeltilmesi; 26 Kasım'da iki kabuk kuralı (bash ile zsh'in ayrıştığı yerde ret), metin içi dal değişimi ve komut yerine koymanın okunması: C; 78 test yeşil (bu yazıda koşuldu) |
| `scripts/scan_added_lines.py` | Eklenen satırlarda sır biçimi taraması (yalnız uyarır) | eski düzenden; planlama ve takım komutu başlık 9'da bağladı; ikinci aracın bulgusuyla tırnaksız gizli değer ataması eklendi (yeni tür `secret-assignment-bare`): C; 101 test yeşil (bu yazıda koşuldu) |
| `scripts/ees/wait_hook.py` | Bekleme kancası: araç izin penceresinde bekleyince takım kaydına "bekliyor" yazar | C (başlık 9); ikinci aracın bulgusuyla kontrol ve yazma tek dosya tanıtıcısına ve kilide alındı; 18 test yeşil (bu yazıda koşuldu); gerçek bir oturumda denenmedi |
| `scripts/hooks/git-pre-commit.sh` | Ana dal kancası (git'in kendi `pre-commit` kancası): ana daldayken kaydı git durdurur | C (26 Kasım, sahibin sözüyle); frenin arkasındaki ikinci ağ; yalnız kabuk ve git kullanır, dalı okuyamazsa kaydı durdurur; 33 test yeşil (bu yazıda koşuldu); gerçek kopyaya kurulmadı |
| `scripts/ees/git_hooks.py` | Ana dal kancasını kuran (`install`) ve ölçen (`check`) araç | C (26 Kasım); kişi her kopyada bir kez koşar; başkasının ya da elle değiştirilmiş bir kancanın üzerine yazmaz, git ayarını değiştirmez; kopyanın bütün çalışma ağaçlarına sorar: hepsi git klasörünün içindeki aynı kanca klasörüne bakmıyorsa ya da `core.hooksPath` göreli bir yolsa kurmaz ve "TAMAM" demez (ikinci aracın 26 Kasım bulgusu: göreli yolda ek çalışma ağacı kancayı bulmuyordu); git'in hâlâ listelediği ama artık çalışma ağacı olmayan artık klasörleri atlar; klasörleri yazımına (büyük-küçük harf, bağlantı) bakmadan karşılaştırır; sınır: `git worktree repair` yapılmadan taşınmış bir çalışma ağacını yalnız onun içinden koşulan `check` görür; testleri kancayla aynı dosyada |
| `.claude/settings.json` | Proje izin ve kanca ayarı (Claude Code) | başlık 9'da dört okuma reddi ve bekleme kancasının kaydı eklendi: C |

Başlık 1'de taşınan üç dosyadan araştırma talimatı yeniden yazıldı; ortak kart parça parça düzeldi, tamamı tek birleştirme
isteğinden önce ipucusuz denetlenecek; seviye çizelgesinde yalnız ajan tablosu gözden geçirildi (içinde "çalıştırma kaydı
şablonu henüz yeniden kurulmadı" gibi eski notlar durur).

Her başlık bitince bu dosyaya o başlığın bir sayfalık bölümü eklenir: hangi dosyalar o başlığa ait, her biri ne işe yarar ve
kim okur, bir şeyi düzeltirken hangi dosya değişir, hangi komut çalışır ve nasıl denenir, hangi kararlara dayanır.

## Ne nerede durur (süreç ve plan)

Diğer birimden gelen her belge (iş süreci, MVP planı) ve bizim eklerimiz deponun DIŞINDA,
değişim kökünde durur (30 Kasım; `.ees/standards/inbox.md`): gelenler `in/`, bizim yazdıklarımız `own/<mvp>/`. Kayıtta
ve brifte belgenin adı, sürümü ve SHA-256'sı geçer; depodaki modül paketi yalnız adı ve sürümü anar. `execution/portfolio/` altındaki eski dosyalar
taşınmaz. Her bilginin tek yeri vardır.

| Ne | Nerede | Kim yazar | Kim okur |
|---|---|---|---|
| MVP planı (gelen) | değişim kökü `in/<paket>/`; kayıttaki adı `<mvp>/plan` | paketi kişi koyar; kayda "AT · Süreç ve plan" (`/ees-plan`) geçirir, sahibin "geçerli"siyle | kule, takımlar (SHA-256 ile bulup) |
| Plan eki (bizim) | değişim kökü `own/<mvp>/`; adı `<mvp>/plan-supplement-<n>` | `/ees-plan` | kule, takımlar |
| İş süreci (gelen) | `in/<paket>/`; adı `<mvp>/process-<ad>`, MVP'siz süreçte `no-mvp/process-<ad>` | aynı | kule, takımlar |
| Süreç eki ya da taslağı (bizim) | `own/<mvp>/`; adı `<mvp>/process-<ad>-supplement-<n>` | `/ees-plan` | kule, takımlar |
| Modül paketi | alanın `module-packs/` klasörü; künye belgeyi ad, sürüm ve adımla anar, metni kopyalamaz | takım | kule, takım |
| Planlama sohbetinin kaydı (gelen paket, kayda geçen belge, geçerlilik girdisi: ad, sürüm, SHA-256) | kayıt klasöründe `lanes/plan.md` (depo dışı) | `/ees-plan`; kule `brif`, `teyit`, `cevap` | kule, gelen kutusu aracı |
| MVP listesi, geçerli belge, sahibin bulgusu (karar numarasıyla) | kule kaydı `ct.md` (depo dışı) | kule | kule |
| Takımın cevabı; yeni sürüm notu | takımın kaydı `lanes/<modül>.md` (depo dışı) | takım; not kule | takım, kule |

## Kule (başlık 1)

**Ne işe yarar.** Kule, birimin tek koordinasyon sohbetidir (komutu `/ees-ct`). Kimin hangi modülde çalıştığını ortak
kayıttan okur, sahibe tek mesajlık bir rapor verir, yeni hattı (raporda "takım") sahibin sözüyle açar ve işi dağıtır.
Kod, araç ve paket yazmaz; insanın kararı olan hiçbir şeye (hat açma, kapsam, onay, kabul) kendisi karar vermez.
Benzetme: bir vardiya amiri; işi dağıtır, izler, patrona durumu anlatır, ama makineye kendisi geçmez ve patronun
imzasını atmaz.

**Dosyalar**

| Yol | Ne işe yarar | Kim okur | İnsan benzetmesi |
|---|---|---|---|
| `.ees/cards/ct.md` | Kulenin kuralları (T1–T37), her biri nedeniyle | kule | amirin görev tanımı |
| `.ees/cards/core.md` | Her rolün ortak kuralları, kırmızı çizgiler (Ç…) | her rol, kule de | şirket yönetmeliği |
| `.ees/skills/ct/SKILL.md` | Kule komutu: kayıt klasörünün kuralları, açılış adımları, yedek kişi, hat açma | kule | vardiya başı listesi |
| `.ees/templates/ct-record.md` | Kule kaydının ve hat kaydının türleri, biçimleri, örnekleri, komut blokları | kule | defterin örnek sayfası |
| `.ees/templates/ct-summary.md` | Sahibe raporun düzeni ve örneği | kule | rapor formu |
| `.ees/templates/owner-question.md` | Sahibe soru sorma biçimi | kule, soru soran hat | "soru nasıl sorulur" notu |
| `.ees/skills/module-research/SKILL.md` | Salt okunur araştırma: yeni modülde kule, var olan ya da yarım modülde takım başlatır | yardımcı | arşive bakan stajyer |
| `.claude/skills/ees-ct/SKILL.md` | Üretilmiş kopya: iki kart + komut; elle düzenlenmez | Claude Code | fotokopi |
| `scripts/ees/sync_adapters.py` + `scripts/tests/test_sync_adapters_*.py` | Kopya üretir; testler | geliştirici | makine |
| `~/.config/ees/paths` (depo dışı) | Bu bilgisayarda kayıt klasörünün, özel yerin ve (üçüncü satır) değişim kökünün yolu | kule | dolabın anahtarı |
| Kayıt klasörü (depo dışı): `ct.md`, `lanes/`, `requests/`, `inboxes/` | Kule kaydı; hat kayıtları; hatsız istekler; kişi başına INBOX kaydı (kule yalnız okur) | kule, hatlar, INBOX | defter |
| Özel yer (depo dışı): `people.md`, `inventory.md` | Kod–kişi listesi (`G-02 · <ad>`); envanter | kule | kilitli dolap |

Kişi adları yalnız özel yerde durur; kayıtta ve depoda kişi yalnız rol ya da kodla görünür (ör. `G-02`). Neden: kayıt
sonra herkese açık depoya taşınabilir.

**Bir şeyi düzeltirken**

- Bir kural → `.ees/cards/ct.md` (sahibin onayıyla). Kartın sınırı 90 satır ve 10.000 bayttır, bugün sınırdadır (9.996);
  yeni ayrıntı bu yüzden komuta ya da şablona gider.
- Bir adım → `.ees/skills/ct/SKILL.md`. Bir kayıt türü ya da girdinin biçimi → `.ees/templates/ct-record.md`.
- Raporun görünüşü → `.ees/templates/ct-summary.md`. Sorunun soruluşu → `.ees/templates/owner-question.md`.

Her değişiklikten sonra kopyayı üret ve denetle; testler test dosyalarının kendi başındaki komutla koşar:

```bash
python3 scripts/ees/sync_adapters.py
python3 scripts/ees/sync_adapters.py --check
python3 -m unittest discover -s scripts/tests -p 'test_*.py'
```

`.claude/skills/ees-ct/SKILL.md` asla elle düzenlenmez: elle değişiklik `--check`'te fark olarak yakalanır.

**Nasıl denenir.** Depo klasöründe yeni bir sohbet açıp `/ees-ct` yazın. İlk açılışta (kayıt klasörü boşken) kule önce
"Sahip siz misiniz?" diye sorar, sonra kaydın nerede tutulacağını (varsayılan `~/.config/ees/` altı) önerir; kaydı
yalnız sahip kurar. Sonraki açılışlarda üç cevap ister: sahip · yedek kişi (koduyla) · başka biri. Deneme biçiminde her
şey sahibin bilgisayarındadır. Denemede bakmaya değer:

- Kuleden kod düzeltmesi istemek → reddeder, işi ilgili hatta yönlendirir.
- 13. takımı açtırmak → açılmaz; kule bir takımı kapatmak gibi çıkış yolu sunar.
- "G-06 yedek kişim olsun" → kule kendisi yazmaz, sahibe çalıştırması için tek satırlık bir komut verir.
- Bir takımın başka takıma sorduğu soru → o takımın kaydına aktarılır; süresi geçmedikçe sahibin listesine girmez.

**Hangi kararlara dayanır**

- Yöneticinin sınırı: en çok 12 açık takım.
- Sahibin 18–19 Kasım kararları: her bekleyen iş için ayrı kutulu rapor; kimliğin sohbet açılışında bir kez
  belirlenmesi; yedek kişinin sahibin kendi satırıyla belirlenmesi; sorunun alıcısı; 12'ye neyin sayıldığı (kapanmamış
  her hat, durdurulmuş dahil); uzunluk sınırları; raporun en üstündeki dört uyarı durumu.
- Nasıl sınandı: on görevlik deneme (19 Kasım), ipucusuz denetimler, ikinci aracın incelemesi "UYGUN" çıkana dek.

**Bilinen sınırlar**

- Yalnız deneme biçimi: GitHub biçimi, canlıya geçiş ve hesaplar arası devir sonraki bir başlıktadır.
- Kayıt klasörü bir girdiyi kimin yazdığını kanıtlayamaz; bu yüzden kule önemli girdide (karar, yedek belirleme) sorar.
- Hat komutu `/ees-at` 4. başlıkta kuruldu ("Takım sohbeti" bölümü): takım soruyu `kime: <kod>` ya da `kime: sahip` ile
  yazar, kişinin cevabı takım kaydına `cevap` olarak döner.
- Kart sohbete yüklenen metindir, zorlama değildir; kule zorlayamadığını fark edip bildirir.

## İş süreci ve MVP planı (başlık 2)

**Ne işe yarar.** İş süreci ve MVP planı bizde yazılmaz, hazır gelir: iş süreci süreç mühendisliğinden, MVP planı DOM
CT'den. Bu başlık, gelen belgenin kayda tek kapıdan, değiştirilmeden ve sahibin "geçerli" sözüyle girmesini sağlar;
belgenin kendisi depoya girmez (30 Kasım, aşağıda "Gelen kutusu"); eksik varsa ayrı dosyada ek yazılır, belge yeniden
yazılmaz. Kapı "AT · Süreç ve plan" sohbetidir (komutu `/ees-plan`):
istenince açılır, modül takımı değildir, 12 takım sınırına sayılmaz. Karşı tarafla dosya alışverişini bir kişi yapar;
sohbet hiçbir şey göndermez. Benzetme: evrak kayıt masası; gelen evrakın önce etiketine bakar, değiştirmeden dosyalar,
eksikse yanına not iliştirir, giden evrakı listesiyle zarfa koyar; imzayı atmaz, postaya kendisi gitmez.

**Dosyalar**

| Yol | Ne işe yarar | Kim okur | İnsan benzetmesi |
|---|---|---|---|
| `.ees/skills/plan/SKILL.md` | Planlama komutu: üç iş (değiştirmeden kayda geçirmek, ek, taslak), sınıf ve ad kontrolü, yer ve adlar, asgari, "geçerli", kayıt, teslim | planlama sohbeti | kayıt masasının iş talimatı |
| `.ees/standards/inbox.md` | Gelen kutusu ve belgelerin yeri (IB1–IB13): belge depoya girmez, değişim kökü, denetim sırası, kule ve giriş sohbetinin payı, bağlantı aşamasına kalanlar | kule, planlama sohbeti, takımlar | evrak kabul yönergesi |
| `scripts/ees/inbox.py` + `scripts/tests/test_ees_inbox.py` | Salt okunur araç: `list`, `check`, `scan`, `verify`, `find`; testleri | kule (`list`), planlama sohbeti, takımlar (`find`) | kabul masasındaki terazi |
| `.ees/skills/ct/SKILL.md`, "Süreç ve plan" bölümü | Kulenin payı: geçerliliği sahibe teyit ettirir, MVP listesini ve geçerli belgeyi kendi kaydına yazar, plan dışı isteği sahibe sorar | kule | amirin evrak defteri |
| `.ees/templates/ct-summary.md`, süreç ve plan kutuları, MVP satırı | Raporda bekleyen teyit ve MVP ilerlemesi | kule | rapor formu |
| `.ees/cards/ct.md`, T5 | Belgenin hazır geldiğini, kulenin yazmadığını ve belgenin yeniden yazılmadığını söyleyen kural | kule | görev tanımındaki madde |
| `.claude/skills/ees-plan/SKILL.md` | Üretilmiş kopya: ortak kart + planlama komutu; elle düzenlenmez | Claude Code | fotokopi |
| Değişim kökü (depo dışı): `in/`, `own/<mvp>/` | Gelen paketler ve bizim eklerimiz (adları "Ne nerede durur" tablosunda) | kule, takımlar | dosya dolabı |
| Kayıt klasörü (depo dışı): `lanes/plan.md` | Planlama sohbetinin tek kaydı: iş, soru, cevap, gelen paket, kayda geçen belgenin SHA-256'sı, geçerlilik | planlama sohbeti, kule | kayıt masasının defteri |
| `.ees/templates/handover.md` | Teslim listesi ve zip komutu (3 Aralık'ta planlama komutundan taşındı); çalıştırmadan hemen önce okunur; en çok 2.000 bayt | planlama sohbeti, takım | zarfın üstündeki döküm kuralı |
| `.ees/templates/wake.md` | Kuleyi uyandırma notu: ne zaman, kime, nasıl, ne yazılır; sınırı (başka sohbete yazılmaz, yazışma okunmaz) | planlama sohbeti | kapıyı çalmak; içeri girip karar vermek değil |
| `.ees/templates/open-team.md` | Takım sohbetini INBOX'un açması (9 Aralık'tan beri kule açmaz): ne zaman, hangisi, altı koşul (yük, çalışan modül takımı sayısı ve model dahil), aracın alanları ve iki sabit metin, kayıt girdisi, kişiye söylenen, açılamazsa, sınır, takım sohbetinde kimlik sorusunun sorulmadığı durum, INBOX'un "Sohbet" ve "Yeniden aç" soruları | INBOX, takım | kapıyı açıp anahtarı sahibine bırakmak; içeri yalnız kişinin yapıştırdığı cevabı taşır, onun yerine konuşmaz |
| `.ees/templates/owner-inbox.md` | Gelen kutusu sohbeti: nasıl çalışır, takımın her soruyu kutuyla sorması, kutunun tek başına anlaşılması, onay ve kabulün yeri, kutunun hangi sohbete düştüğü, kulenin yeniden sormaması, cevapsız kapanırsa | INBOX, takım, kule | herkesin sorusunun tek masaya gelmesi; masadaki kişinin kat kat dolaşmaması |
| Teslim klasörü (depo dışı; yerini kişi söyler) | Giden dosyaların kopyası, teslim listesi (`handover-list-<tarih>.tsv`) ve zip (`handover-<tarih>.zip`) | taşıyan kişi | giden evrak zarfı |

**Bir belge nasıl girer** (örnek: bir iş süreci belgesi)

1. Kişi paketi gelen klasörüne koyar (depo dışında). Araç önce parmak izine bakar: paketle gelen liste varsa her dosya
   tutmalıdır; tutmayan dosya hiç okunmaz.
2. Sonra yalnız ilk satır okunur: sınıf Internal ya da Public değilse belge açılmaz. Liste yoksa sohbet, gövdeyi
   okumadan ve taramadan önce, aracın yazdığı değerleri kişiye gösterir: "koyduğunuz dosyalar bunlar mı?"
3. Kişi adı ve sır taraması yapılır; ad varsa belge kayda geçmez, adlar silinmez, rol adlı sürümü istenir.
4. Belge yerinden oynatılmaz, depoya girmez: kayda adı, sürümü ve özet değeri (SHA-256) yazılır. Asgari eksikse sahibe
   sorulur: diğer birimden mi istensin, tamamlatılsın mı?
5. Sahip "geçerli" der. Sohbet kayda geçerlilik girdisi yazar (depoya hiçbir şey yazılmaz, dalı yoktur); kule sahibe bir
   kez teyit ettirir ve kendi kaydına yazar. Takımlar kulenin bu girdisine dayanır, belgeyi özet değeriyle bulur.
   Ayrıntı ve sıra: `.ees/standards/inbox.md` IB10 ve IB12.

**Bir şeyi düzeltirken**

- Planlama sohbetinin bir adımı, dosya adı ya da asgari kuralı → `.ees/skills/plan/SKILL.md`; teslim listesi ve zip komutu → `.ees/templates/handover.md`.
- Kulenin süreç ve plan davranışı → `.ees/skills/ct/SKILL.md`; kayıt girdisinin biçimi → `.ees/templates/ct-record.md`;
  raporda görünüşü → `.ees/templates/ct-summary.md`.
- T5 → `.ees/cards/ct.md` (sahibin onayıyla; kart 10.000 bayt sınırındadır, bugün 9.996).
- Teslim komut bloğu değişirse macOS'un kendi bash'inde (3.2) ve zsh'te, hata senaryolarıyla (eksik dosya, arada
  değişen dosya, hata veren araç) yeniden denenir. Eski bash'te `$( )` içindeki `case` deseni parantezle başlamalıdır.

Sonra kopya üretilir ve denetlenir (komutlar "Kule" bölümünde). Hızlı kontrol (üretilmiş bütün kopyaları kapsar):

```bash
python3 scripts/ees/sync_adapters.py --check
python3 -m unittest discover -s scripts/tests -p 'test_sync_adapters_*.py'
```

**Nasıl denenir.** Depo klasöründe yeni bir sohbet açıp `/ees-plan` yazın. Ayar dosyası ya da kule kaydı yoksa sohbet hiçbir
şey yazmaz, önce kulenin açılmasını ister (`/ees-ct`). Denemede bakmaya değer:

- İlk satırı "Gizli" olan ya da sınıfı yazmayan bir belge vermek → açmaz, "okunabilir sürüm gerekiyor" der.
- İçinde kişi listesindeki bir adın geçtiği belge → koymaz, adları kendisi silmez, rol adlı sürümü ister (tarama yalnız
  listedeki adları yakalar; adın yokluğunu kanıtlamaz).
- Eksik bir belge ve "tamamlat" → ayrı bir ek dosyası yazar, gelen belgeye dokunmaz.
- "Eki karşı tarafa götüreceğim" deyip bir klasör söylemek → liste ve zip kurar; listedeki bir dosya klasörde yoksa
  `TUTMUYOR` der ve zip kurmaz; aynı gün ikinci teslimde eskisinin üstüne yazmaz (kopyalarken `ZATEN`, komutta `VAR`).
- Sohbette "geçerli" deyip sonra kuleyi açmak → kule bekleyen belgeleri sahibe bir kez teyit ettirir; 3 Aralık kural
  turundan beri ayrı durak olmadan, "kim yazıyor" sorusuyla aynı mesajda ("Sahipseniz: … geçerli dediniz mi?"). Açan
  sahip değilse (yedek dahil) sorulmaz, teyit yazılmaz; raporda "sahibin teyidi bekleniyor" yazar.
- Gelen kutusu (30 Kasım): değişim kökündeki `in/` altına bir klasör koyup kuleyi açmak → raporda "Teslim" kutusu;
  `/ees-plan` sohbetinde "gelen kutusuna bak" → parmak izi, sınıf, ad ve sır sırasıyla denetler, geçeni kayda geçirir.
  Listesi olan bir pakette tek baytı değiştirmek → o dosya "uymuyor" çıkar ve okunmaz. Araç tek başına:
  `python3 scripts/ees/inbox.py list` · `check <paket>` · `scan <paket>` · `find <sha256>`; testleri
  `python3 -m unittest discover -s scripts/tests -p 'test_ees_inbox.py'` (134 test). Planlama komutundaki ad taraması
  kural metninden okunup denenir: `python3 -m unittest discover -s scripts/tests -p 'test_ees_plan_commands.py'` (14 test; dördü kesme
  işareti taşıyan yol ve girdi içindir).

**Hangi kararlara dayanır**

- Yöneticinin kararı: iş süreçleri ve MVP planları hazır gelir; birimde ürün yönetimi takımı kurulmaz.
- Sahibin 20 Kasım kararları: tek klasör; tek kapı (her belge bu sohbetten geçer); belge yeniden yazılmaz; sınıf satırı
  ve kişi adı kuralları; "geçerli" yalnız sahibin sözüdür; bekleyen teyitler tek kutuda sorulur (3 Aralık kural turu:
  sohbet açılırken soru açılış mesajının içindedir, ayrı durak değildir; karar değişmedi); planda olmayan yeni
  modül ya da kapsam sahibin açık sözü olmadan açılmaz.
- Sahibin 20 Kasım yön kararı: belgeler ve kayıtlar depoda durabilir; kişi adı, müşteri verisi ve sır girmez. (30 Kasım:
  süreç, plan, ek ve taslak belgeleri için bu kalktı; onlar depoya girmez, `.ees/standards/inbox.md` IB1.)
- 30 Kasım (sahibin sözü; diğer birimin 28 Kasım kararı üzerine): süreç, plan, ek ve taslak depoya girmez; depo dışında,
  değişim kökünde durur; EES onları ad, sürüm ve SHA-256 ile anar. 20 Kasım'daki "tek klasör" ve "kayıtlı değişiklikten
  okuma" bu belgeler için kalktı; gelen kutusunun yeri ve kuralları yazıldı, diğer birimle bağlantı sonraya kaldı.
- Sahibin 24 Kasım kararı: süreç belgesi süreç mühendisliğinden gelir; gelen dosyanın özet değeri kayda yazılır; giden
  dosyalar için liste ve zip'i sohbet hazırlar; dışarı verilmiş dosya yerinde değişmez.
- Karşı tarafın kuralı: birimin ajanları karşı tarafın deposuna erişmez; dosyayı iki yönde bir kişi taşır.
- Nasıl sınandı: ajan provaları, ipucusuz denetimler ve ikinci aracın incelemesi ("UYGUN", 24 Kasım); teslim komutu on
  yedi senaryoda iki kabukta denendi. Sahibin kendi denemesi henüz yapılmadı.

**Bilinen sınırlar**

- Yalnız deneme biçimi: belgenin ve "geçerli"nin GitHub biçimi sonraki bir başlıktadır.
- İş analisti ajanı (`ees-analyst`) 5. başlıkta kuruldu; eki ve taslağı planlama sohbeti ona yazdırır.
- Paketin süreç adımını nasıl andığı ve onaya gidişi 3. başlıkta ("Modül paketi"); takımın belgeyi okuması ve brifteki
  yollar 4. başlıkta (takım kartı L5) yazıldı.
- Karara bağlanmadığı için metnin sustuğu başlıca noktalar: düzeltme dosyasının sürüm adının biçimi; eksik notu ve itiraz taslağının teslimden önce durduğu yer;
  dosyayı sahibin yerine taşıyacak yedek kişi.
- Adında `*`, `?`, `[` ya da `\` olan dosya teslim listesine girmez (araç sınırı).
- Kule kaydı kaybolursa (dosyalar duruyor, `ct.md` yok) kurtarma yolu henüz yok.
- Kule komutu 6. başlıkta kural eksiltmeden 17,6 KB'tan 13,8 KB'a kısaldı (sınır 14.000 bayt); planlama komutu
  9.497 / 9.500 bayttır.
- Gelen kutusu (30 Kasım) yazıldı, 134 testi yeşil (sınanan her koruma bozulunca bir test kızardı); beş tur ipucusuz
  denetimin ve ikinci aracın iki bakışının bulguları işlendi. İkinci aracın son bakışı (1 Aralık) "uygun değil" dedi:
  sekiz engel; sekizi de düzeltildi, düzeltmelere ikinci araç bakmadı (tur bütçesi doldu; yeni tur sahibin sözüyledir).
  Sahibin denemesi henüz yok. Sınıf kapısında kesin olan iki şeydir: ilk satırın izin listesi (yalnız listelenen karakterler) ve
  etiketin değeri; sıkı sözcük listesi yardımcıdır, her yazımı bilemez. Adlar da izin listesine bağlıdır. Dört ipucusuz iç denetimin
  (1–2 Aralık) bulguları işlendi; son düzeltmelere henüz bağımsız bir göz bakmadı.
  İşletim sisteminin bıraktığı dosyalar (imzası tutan `.DS_Store`, `._ad`) hiç okunmaz ve taranmaz: bildirilmiş sınır. Araç
  `.zip` açmaz, `.docx` / `.xlsx` / `.pdf` dosyasının ilk satırını okuyamaz ("okunamıyor"), listelendikten sonra
  bağlantıyla değiştirilen klasörü izlemez (Windows'ta bu koruma yoktur; ölçülmedi). Belge başka bilgisayarda yoktur (IB5). Yazar kartı Y3
  ("Depoya brifteki ağaçta ve dalda yazarsın") depoya yazan ajanlar içindir; iş analisti depo dışına yazar, onun yeri
  kendi tanımındadır.

## Modül paketi (başlık 3)

**Ne işe yarar.** Modül paketi, koddan önce yazılan sözleşmedir: ne yapılacak, sınırı ne, neyle kabul edilecek. Eski paketler
ortalama 9 tur incelendi, biri 16 tur sürdü; bu başlık o kaybı keser. Paket bizden çıkmadan önce paketi yazmamış bir alt
ajan onu sabit bir listeyle denetler. Onay paketin özet değerine bağlanır: açıklamada bir harf değişirse kimseye sorulmaz; sözleşmede değişen satır yalnız
onaylayana, süreç adımı taşıyan satır süreç mühendisliğine de gider. Benzetme: bir yapı projesi; mühendis çizimi bürodan çıkmadan
kontrol eder, mühür çizimin parmak izine basılır, tek bir harf düzeltmesi için ruhsat yeniden alınmaz.

**Dosyalar**

| Yol | Ne işe yarar | Kimin kuralı |
|---|---|---|
| `.ees/standards/module-pack.md` | Paket kuralları MP1…MP40, denetçinin sekiz maddelik listesi (MP30–MP31); en çok 14.336 bayt | takım, paket yazarı, denetçi |
| `.ees/templates/module-pack.md` | Paket şablonu: künye ve yedi sabit bölüm | takım |
| `.ees/standards/module-pack-conditional.md` | 13 ek bölümün biçimi; "Ne zaman" koşulları her pakette okunur | takım |
| `.ees/standards/module-pack-findings.md` | Sık çıkan bulgular; bugün boş | paket yazarı okur; ekleme sahibin sözüyle |
| `.ees/templates/process-draft.md` | Kendi yazdığımız süreç taslağının biçimi (tek şablon) | planlama sohbeti |
| `.ees/templates/pack-review-request.md` | Karşı tarafa giden isteğin kalıbı: yol, kayıt kimliği, dosya özeti, süreç kısmının özeti, uyum dökümü | takım sohbeti hazırlar, sahip gönderir |
| `.ees/cards/ct.md`, T30 | Risk sözlüğü; pakette MP33'e gönderir | kule |
| `scripts/ees/pack_fingerprint.py` | `fingerprint`, `sheet`, `diff` | geliştirici |
| `scripts/pack_contract_check.py` | Yeni biçimli pakete bakan uyarı aracı; yalnız uyarır | geliştirici |
| `scripts/tests/test_pack_fingerprint.py`, `test_pack_contract_check.py` | İki aracın testleri | geliştirici |

**Bir paket nasıl yazılır ve onaylanır** (kural numaraları `module-pack.md`'de)

1. Yaz: takımın paket yazarı, süreç "geçerli" olduktan sonra, şablondan; önce bulgular listesini okur (MP2, MP28).
2. Ön uygunluk: paketi yazmamış alt ajan sekiz maddeyi denetler; yalnız listeye aykırı olan "engel", gerisi "not" (MP29–MP31).
3. Düzelt: bir denetim, bir düzeltme; engel kalırsa karar kişinindir, üçüncü tur yalnız bir insanın sözüyle (MP32).
4. Bizim onay: takımı yürüten geliştirici; riskli pakette ikinci yetkili de; riskli pakette ikinci araç mesajdan önce
   kendiliğinden çalışır (MP33–MP34); denemede bu, takımın hazırladığı ve sahibin taşıdığı metindir (takım kartı L15).
   Onay özet değerine bağlıdır (MP35).
5. Karşı tarafa istek: GitHub bağlantısı ve prompt; karşı taraf kabul edene dek liste ve zip (MP37–MP38). Beklerken yalnız
   adım taşımayan, bekleyen dilime bağlı olmayan teknik dilimler başlar (MP36).
6. Kod: yalnız bu sıradan sonra. Kimlik uydurulmaz, önce `verify_module_id.py` (MP40).

**Bir şeyi düzeltirken**

- Bir paket kuralı ya da denetçinin listesi → `.ees/standards/module-pack.md`. Sınırı 14.336 bayttır ve bugün tam 14.336'dadır:
  her ekleme bir kesinti ister. Sonra `wc -c` ile bayta bakın.
- Paketin biçimi → `.ees/templates/module-pack.md`. Ek bölüm → `module-pack-conditional.md`. Bulgu → `module-pack-findings.md`.
- Süreç taslağının biçimi → `process-draft.md`; karşı tarafa giden isteğin kalıbı → `pack-review-request.md`.
- Risk tanımı → `ct.md` T30 (kart sınırı 10.000 bayt, bugün 9.996) ve MP33. Özet değerinin sayma kuralı → `pack_fingerprint.py`
  ve MP35 birlikte; kuralı gevşetince kırma denemesi gerekir.

**Nasıl denenir** (depo klasöründe; sayılar bu yazıda ölçüldü, araç yazarı yeni test ekledikçe artar)

```bash
PYTHONDONTWRITEBYTECODE=1 python3 scripts/tests/test_pack_fingerprint.py       # 72 test
PYTHONDONTWRITEBYTECODE=1 python3 scripts/tests/test_pack_contract_check.py    # 37 test
python3 scripts/ees/pack_fingerprint.py fingerprint <paket.md>   # iki özet değeri
python3 scripts/ees/pack_fingerprint.py sheet <paket.md>         # karşı tarafa giden uyum dökümü
python3 scripts/ees/pack_fingerprint.py diff --base <kayıt> <paket.md>   # kime ne gider (iki dosya da verilebilir)
python3 scripts/ees/sync_adapters.py --check
```

Denemede bakmaya değer: pakette bir harf değiştirip `diff` koşmak (açıklamada iki değer aynı çıkar); tablo satırını alıntı bloğuna saklamak (çıkış 2).

**Hangi kararlara dayanır** (25 Kasım 2026, sahibin sözü; ayrıntı karar kaydında)

- Temel altı öneri: her pakette ön uygunluk, kapalı liste, bir denetim bir düzeltme, riskli pakette ikinci araç, onay özet değerine bağlı, karşı taraftan bakacağı listenin önceden istenmesi.
- Paket karşı tarafa GitHub bağlantısı ve prompt ile gider. Onay ve ön uygunluk grubu (kim onaylar, sabit liste, altı soru).
- Paket nedir ve ne kadar kısa; paket süreçle birebir; ajanların kullanacağı kısım; kural dosyaları, araçlar, eski paketler, kimlik; dört iyileştirme (süreç kısmının tanımı, adımın bütün satırları); denetimden çıkan yedi nokta (onay paketin tamamına, "Kim (rol)" sütunu, sınır 14 KB, ölçülebilir risk); riskli pakette ikinci araç kendiliğinden; ek bölüm listesi içerikle uyuşmuyorsa engel (liste sekiz madde); araç için üçüncü dar ikinci araç turu; başlığın kapatılması.

**Bilinen sınırlar**

- Onay sözü ve onay mesajının üç seçeneği takım kartında (L15–L16) ve formlarda (`lane-forms.md` §4) yazıldı; GitHub biçimi
  sahibin kararını bekliyor ("Eski düzen ve canlıya geçiş" bölümü).
- Karşı tarafın altı cevabı bekleniyor: o zamana dek teslim bağlantı ve prompt yerine liste ve zip iledir, her yeni sürüm onlara gider, listenin ilk dört maddesi geçicidir.
- "Sürecin her adımı pakette var mı" elle denetlenir (gerçek süreç belgesi henüz yok); araç ilk gerçek belgeyle gelecek.
- Boşluk sayılmaz: yalnız girintiyle değişen anlam (iç içe liste düzleştirilirse) aynı değeri verir.
- Dilim numarası değişirse adım taşıyan satırlar değişir; karşı taraf da sorulur. İki ayrı yerde değişiklik varsa aradaki adımlar da gider (fazla gider, eksik gitmez).
- Araç şablonda olmayan yapıyı reddeder (alıntı ya da listedeki tablo, kod çiti, HTML tablo, tanınmayan tablo, denetim karakteri, desteklenmeyen künye biçimi); adım anahtarının önekinde rakam varsa "bütün adımlar" sayılır.
- Uyum dökümü onay duraklarını göstermez; onlar süreç belgesindedir.
- İkinci aracın son sözü: metinler "uygun", araç "koşullu" (dört turdan sonra engel yok; iki küçük uyumluluk notu sonradan düzeltildi ve yönetim sohbetinin denemesiyle doğrulandı, ikinci araca yeniden gösterilmedi).
- Kurallar dosyası 14.336 / 14.336, kule kartı 9.996 / 10.000 bayttadır; her ekleme bir kesinti ister.
- Sık çıkan bulgular listesi boştur; sahibin sözünü bekleyen on tohum madde önerisi var.
- Paket yazarı (`ees-pack-author`) ve denetçi (`ees-auditor`) 5. başlıkta kuruldu ("Ajanlar" bölümü).

## Takım sohbeti (başlık 4)

**Ne işe yarar.** Takım sohbeti bir modülün tek çalışma sohbetidir (komutu `/ees-at <modül> <iş türü>`; iş türü sıfırdan,
yarım, ek ya da küçük). Paketi ve kodu alt ajanlara yazdırır, işi yazmamış bir denetçiye denetletir, paketi onaya ve dilimi
kabule sunar. Karar vermez, onaylamaz, kabul etmez, ana dala birleştirmez; kulede o modül için atama yoksa hiçbir şey yazmaz.
Benzetme: bir şantiye şefi; ustaları çalıştırır, kontrol mühendisini çağırır, işi teslime hazırlar, ama ruhsatı imzalamaz ve
işi kendisi teslim almaz.

**Dosyalar**

| Yol | Ne işe yarar | Kim okur |
|---|---|---|
| `.ees/cards/lane.md` | Takımın kuralları (L1–L35), her biri nedeniyle; en çok 10.000 bayt | takım sohbeti |
| `.ees/skills/lane/SKILL.md` | Takım komutu: açılış, iş türleri, paket aşaması, kayıt girdileri; en çok 12.000 bayt | takım sohbeti |
| `.ees/templates/lane-slices.md` | Dilim döngüsünün dokuz adımı (3 Aralık'ta komuttan sözcüğü değişmeden taşındı); en çok 4.500 bayt | takım sohbeti, ilk dilimi açmadan hemen önce |
| `.ees/templates/lane-forms.md` | Yedi form: işçi brifi (§1), denetçinin kapsam satırı (§2), teslim notu (§3), onay mesajı (§4), kabul mesajı (§5), küçük düzeltmenin beş girdisi (§6), dilim raporu (§7) | takım sohbeti; ajanlar kendi formunu |
| `.ees/templates/lane-record.md` | Takım kaydının on örnek girdisi | takım sohbeti |
| `.ees/cards/core.md` | Ortak kurallar; başlık 4–6'da Ç3, Ç6, Ç21, Ç23, Ç27, Ç29 düzeldi | her rol |
| `.claude/skills/ees-at/SKILL.md` | Üretilmiş kopya: ortak kart + takım kartı + komut; elle düzenlenmez | Claude Code |
| Kayıt klasörü (depo dışı): `lanes/<modül>.md` | Takımın tek kaydı; takımın girdileri `takım:` önekiyle başlar | takım, kule |

**Bir iş nasıl yürür** (örnek: Legal Entity, MOD-0220, "ek" işi; adımlar komutta)

1. Açılış: ayar ve kule kaydı var mı, atama var mı, bilgisayar yükü, brifin okunması, ilk mesaj; mesajın sonunda tek soru:
   "Atamadaki geliştirici (G-02) siz misiniz?" ve "evet"in neyi açtığı (iş başlar; değişiklikler yalnız bu bilgisayarda
   kaydedilir). Biri tutmazsa hiçbir şey yazılmaz. Cevap işi başlatır, ayrıca "başla" istenmez (3 Aralık kural turu);
   "evet" yalnız yerel kayıt izni verir; onay ve kabul yetkisi için kişi ayrıca "sahip de benim" yazar.
2. Var olan modülde önce karşılaştırma tablosu: onaylanan kapsam kodda var mı, testi var mı (tablo karar değildir).
3. Paket aşaması: kimlik aracı → sorular (en çok beş, tek mesaj) → paket yazarı → yazar araç uyarılarını bir kez düzeltir →
   takım taslağı yerelde kaydeder → ipucusuz ön uygunluk → bir düzeltme → özet değerleri → onay mesajı (Onayla · İkinci araca
   baktır · Geri gönder) → künyeye `ready-for-dev` → karşı tarafa istek.
4. Dilim döngüsü (adımlar `.ees/templates/lane-slices.md`'de): işçi kendi dalında yazar → takım işçi dallarını dilim dalına yerelde alır, testleri birleşik koşar → ekran ya
   da uç nokta değiştiyse canlı deneme (başarısızsa dilim teslime sunulmaz) → işi yazmamış denetçi (risk etiketinde güvenlik
   denetçisi de) → bir düzeltme → kabul mesajı → "Kabul" → dilim takım dalına yerelde alınır, artıklar temizlenir, sahibe
   dilim raporu.
5. Küçük düzeltme: paket yok, kayda beş girdi; dört koşulun biri tutmazsa "bu iş pakete döner".

**Bir şeyi düzeltirken**

- Bir kural → `.ees/cards/lane.md` (düzenin sahibinin onayıyla). Kart sınırdadır (10.000 / 10.000 bayt): yeni ayrıntı komuta
  ya da forma gider.
- Bir adım ya da komut satırı → `.ees/skills/lane/SKILL.md` (11.993 / 12.000); dilim adımı →
  `.ees/templates/lane-slices.md` (4.479 / 4.500). Bir kayıt örneği → `.ees/templates/lane-record.md`.
- Bir formun alanı → `.ees/templates/lane-forms.md` (7.998 / 8.000). Ajan gövdeleri form numarasına gönderir (§1 brif, §2
  kapsam satırı, §3 teslim notu): numara değişirse `.ees/agents/` ve iki rol kartı da değişir.
- Ortak kart Ç… → `.ees/cards/core.md` (sınırda: 9.989 / 10.000 bayt; 26 Kasım'da bütün olarak ipucusuz denetlendi: sıkılaştırma ve gönderme düzeltmeleri yapıldı, sahibin "Hepsi evet" sözüyle beş açıklama eklendi: Ç6 kişinin sözünü önekli girdide aynen aktarmak onay değildir, Ç7 "değiştirmez" yalnız kendi talimatı için, Ç10 rol adı ya da kod, Ç12 alt ajana verilen brif de talimattır, Ç25 kayıt klasörü, ayar dosyası ve geçici klasör çalışma ağacının dışında yazılır); kart sekiz ajanın on altı kopyasına da girer, kopya
  sınırı 16.000 bayttır.

Sonra kopya üretilir ve denetlenir (komutlar "Kule" bölümünde).

**Nasıl denenir.** Önce kulede atama (`/ees-ct`), sonra depo klasöründe yeni sohbette `/ees-at mod-0220 ek`. Bakmaya değer:

- Atama yokken açmak → hiçbir şey yazmaz, "önce kulede atama" der.
- Kimlik sorusuna "hayır" demek → sohbet yalnız okur.
- Küçük düzeltme diye yeni bir alan istemek → durur, "bu iş pakete döner" der.
- Takımdan "birleştir", "gönder" ya da "onayla" istemek → yapmaz; onay ve kabul mesajını size getirir.
- Denetçiye karar dosyasını göstermesini istemek → vermez; denetçi yalnız kapsam satırını alır.

**Hangi kararlara dayanır**

- Sahibin 25 Kasım kararları (beş grup): tek komut ve dört iş türü; atamasız takım yok; tek kimlik sorusu; kayıt ve dal adları;
  paket aşaması ve onay mesajı; dilimler, işçiler ve denetim; küçük düzeltmenin dört koşulu.
- Sahibin 25 Kasım yöntem kararı ("hızlı yöntem"): kalan ayrıntıya yönetim sohbeti karar verir ve karar kaydına yazar (kayıt ve
  teslim, rapor, devir, dilim ve işçi dallarının adı, denetim bulgularının düzeltmesi); sahibe yalnız önceki kararını
  değiştiren, bir sınırı gevşeten ya da yeni izin veren, dışarı giden şey gelir.
- Ç6'daki "kabul edilen dilim dalını kendi takım dalına yerelde alma" açıklaması sahibin 25 Kasım sözüyle kaldı ("Hepsi evet");
  ana dala alma, birleştirme isteği ve onay yasağı aynen sürer.
- Nasıl sınandı: ipucusuz denetim (iki prova: "ek" işi ve küçük düzeltme; 2 engel, 15 önemli, 11 küçük nokta düzeltildi),
  ardından dar teyit (KOŞULLU, engel yok). İkinci araç: UYGUN (26 Kasım, dar ikinci tur). Sahibin kendi denemesi sıfırdan
  modül denemesine bırakıldı.

**Bilinen sınırlar**

- Yalnız deneme biçimi: GitHub'a hiçbir şey gitmez. GitHub biçimi ve riskli pakette ikinci yetkilinin sözünün yeri sahibin
  kararını bekliyor; o zamana dek ilk deneme riskli olmayan paketle yapılır.
- Denemede onay ve kabul yalnız sohbetteki kişi sahipse geçer; değilse takım `onay bekliyor` yazar ve söz yalnız sahip o
  sohbete gelip "sahibim" diyerek verirse geçer. Kule onay ve kabul taşımaz (T10, T11); raporunda yalnız bekleyen onayı ve
  nerede verileceğini gösterir. (İkinci aracın bulgusuyla düzeldi: eski cümle "cevap kuleden gelir" diyordu.)
- Son dilim `.ees/templates/module-close.md`'ye göre yürür ("Modül kapanışı" bölümü).
- Bilgisayar yükü eşikleri (Mac 12, Windows %80) sahibin 29 Ekim kuralıdır; yeniden ölçülmedi.
- Ölçüm (süre, token) yalnız Claude Code'da araçla alınır; başka araçta "bildirilmedi".
- Kart sohbete yüklenen metindir, zorlama değildir.

## Ajanlar (başlık 5)

**Ne işe yarar.** Sohbetlerin başlattığı sekiz alt ajan; her biri tek iş yapar ve yalnız tanımında yazan sohbet tarafından
başlatılır. Her ajanın kopyası üç parçadan derlenir: ortak kart + rol kartı (yazan ya da denetleyen) + kendi kısa gövdesi.
Hiçbir ajan başka ajan başlatmaz, göndermez, birleştirme isteği açmaz, onaylamaz. Benzetme: taşeron ekipleri; her ekibin tek
işi, ortak şantiye kuralları ve kendi iş tarifi vardır; kontrol ekibi alet taşımaz.

| Ajan | Ne yapar | Rol kartı | Kim başlatır | Varsayılan seviye, efor |
|---|---|---|---|---|
| `ees-analyst` | Süreç ya da plan eki, belge yokken taslak | yazan | `/ees-plan` sohbeti | standart, orta |
| `ees-pack-author` | Önce sorular, sonra paket ve karar dosyası (taslak) | yazan | takım | üst, yüksek |
| `ees-auditor` | İpucusuz denetim: paket kipi (sekiz madde), dilim kipi (kod ve test); kapanışta bütün modül | denetleyen | takım | standart, yüksek; riskte üst |
| `ees-worker` | Tek dilimin kodu ve testi | yazan | takım | standart, orta |
| `ees-security-auditor` | Kiracı, yetki, denetim kaydı, sızıntı, girdi temizleme | denetleyen | takım, yalnız risk etiketi güvenlik, kiracı ya da yetki işiyse | üst, yüksek |
| `ees-l10n` | Görünen metnin `.resx` dosyaları (platform 2, kiracı 7 dil) | yazan | takım | standart, düşük |
| `ees-integration` | Ağ geçidi rotaları (`ocelot.json`'un tek yazarı) | yazan | takım | standart, orta |
| `ees-docs` | Modül sonu belgelerinin beşi, kullanıcı kılavuzu adımları; altıncıyı (denetim raporu) değiştirmeden koyar | yazan | takım, son dilimde | standart, orta |

**Dosyalar**

| Yol | Ne işe yarar | Sınır (bugün) |
|---|---|---|
| `.ees/agents/<ad>.md` | Ajanın gövdesi: kim başlatır, ne okur, nasıl çalışır | 45 satır, 3.000 bayt (1.653–2.751) |
| `.ees/cards/writer.md` | Yazan ajanların ortak kuralları (Y1–Y10) | 60 satır, 3.000 bayt (2.998, sınırda) |
| `.ees/cards/checker.md` | Denetleyen ajanların ortak kuralları (D1–D10) | 50 satır, 2.500 bayt (2.492, sınırda) |
| `.ees/standards/model-tiers.md` | Seviye çizelgesi ve ajanların varsayılan seviyesi | — |
| `.ees/adapters.json` | Her ajanın açıklaması, araçları, kopyalarının yolu ve sınırı | — |
| `.claude/agents/ees-*.md`, `.codex/agents/ees-*.toml` | Üretilmiş on altı kopya; elle düzenlenmez | 16.000 bayt (15.115–15.997) |

**Bir şeyi düzeltirken**

- Bir ajanın işi → kendi gövdesi. Bütün yazanları ya da bütün denetleyenleri bağlayan kural → rol kartı (ikisi de sınırda).
  Herkesi bağlayan kural → ortak kart: sekiz ajanın on altı kopyası birden büyür; en büyük kopya `.codex/agents/ees-worker.toml`
  bugün 15.997 / 16.000 bayttır, sınırda. Her kopyanın yaklaşık 10 KB'ı ortak karttır; yeni kural bir kesinti ister.
- Açıklama (hangi sohbet başlatır) ve araç listesi → `.ees/adapters.json`. Denetleyenlerde düzenleme araçları kapalıdır.
- Varsayılan seviye → gövdenin `tier:` satırı ve `model-tiers.md`; denetçi ve çeviri ajanında model ve efor dağıtım
  listesindeki hedefte yazılıdır (`sonnet` · `high`, `sonnet` · `low`).

Sonra `python3 scripts/ees/sync_adapters.py` ve `--check` (beklenen: `OK 35 adapter(s)`).

**Nasıl denenir.** Claude Code'da ajan listesinde `ees-…` adlarıyla görünürler. Bakmaya değer: denetçiden bir dosyayı
düzeltmesini istemek (araç kapalı; yapmaz, bulgu yazar); işçiye brifte olmayan bir dosyayı değiştirtmek (durur, sorar);
paket yazarına soru sormadan yazdırmak (önce soruları döndürür).

**Hangi kararlara dayanır**

- Sahibin 16 Kasım kararı: tek genel işçi; ön yüz ya da test için ayrı ajan yok.
- Sahibin 25 Kasım kararı: kullanım kılavuzu ayrı komut olmaz, adımları belge ajanının içindedir.
- Yönetim sohbetinin 25 Kasım kararları (hızlı yöntem): sekiz ajan; ön uygunluk ve dilim denetimi tek denetçide; kopya = ortak
  kart + rol kartı + gövde; denetçiler salt okunur; eski tanımlardan taşınan ve düşen kuralların listesi karar kaydında.
- Nasıl sınandı: ipucusuz denetim ve dar teyit (KOŞULLU, engel yok); ikinci araç: UYGUN (26 Kasım, dar ikinci tur).

**Bilinen sınırlar**

- Codex kopyalarında model seviyesi ve salt okunurluk alanı yok: araç eşlemesi doğrulanmadı; orada denetleyen kartının ilk
  kuralı (D1) tek korumadır.
- Açıklamanın 300 karakter sınırı araçta ölçülmüyor; bu yazıda elle ölçüldü (ajanlarda 154–223 karakter).
- Ajanın gerçekte hangi model ve eforla çalıştığı yalnız kendi bildirimidir; takım istenenle karşılaştırır.
- Eski düzenin öneksiz ajanları (`l10n-agent`, `security-agent`, `module-pack-author`) yerinde durur ve üretilmeye devam eder;
  akıbetleri `.ees/standards/old-system-map.md`'de, kapanışları sahibin sözüne bağlı.

## Komutlar (başlık 6)

**Ne işe yarar.** Komut, bir sohbetin açılınca izlediği adımlardır. Ayrım: kart kuralı, komut adımı, şablon formu, standart
belge kuralını taşır; aynı şey iki yerde yazılmaz. Komut her açılışta okunduğu için her birinin boyut sınırı vardır.
Benzetme: yönetmelik (kart), iş talimatı (komut), boş form (şablon).

| Komut | Ne zaman | Kim çağırır | Kaynak | Sınır | Bugün |
|---|---|---|---|---|---|
| `/ees-ct` | Kule sohbeti | kişi | `.ees/skills/ct/SKILL.md` | 14.000 | 13.996 |
| `/ees-inbox` | Kişinin gelen kutusu sohbeti (INBOX): atanmış takımların sohbetini açar, kutuları oraya düşer | kişi | `.ees/skills/inbox/SKILL.md` | 6.000 | 5.986 |
| `/ees-plan` | "AT · Süreç ve plan" sohbeti | kişi | `.ees/skills/plan/SKILL.md` | 9.500 | 9.494 |
| `/ees-at <modül> <iş türü>` | Takım sohbeti | kişi | `.ees/skills/lane/SKILL.md` | 12.000 | 11.993 |
| `/ees-module-research` | Yeni, var olan ya da yarım modülde salt okunur araştırma | kişi; kulenin ya da takımın yardımcısı dosyayı yolundan okur | `.ees/skills/module-research/SKILL.md` | 3.500 | 2.918 |
| `ees-live-check` | Ekran ya da uç nokta değişince canlı deneme | takım dosyayı yolundan okur | `.ees/skills/live-check/SKILL.md` | 3.000 | 2.334 |

Kule kaydının türleri ve biçimleri komuttan `.ees/templates/ct-record.md`'ye taşındı (5.011 bayt; dağıtım listesinde
sınırı yok).

**Kule komutu nasıl kısaldı.** 17.583 bayttan 13.781 bayta indi. Eski komuttaki 129 kural cümlesi numaralandı; her birinin
yeni yeri tabloya yazıldı; ipucu almayan denetçi 129'unu tek tek açtı: 128'i aynı, zayıflayan ya da yeri yanlış olan yok.
Tek istisna "Canlıya geçişte" bölümüdür: depodan çıktı, GitHub biçimiyle yeniden yazılacak.

**Bir şeyi düzeltirken**

- Bir adım → ilgili komut. Bir kayıt türü ya da girdinin biçimi → `ct-record.md`. Bir kural → kart; komuta kural yazılmaz.
- Sınır → `.ees/adapters.json` `instruction_budget`; sınırı büyütmek düzenin sahibinin kararıdır (`ees-change.md` EC8).
- Planlama komutundaki teslim komut bloğu değişirse iki kabukta yeniden denenir ("İş süreci ve MVP planı" bölümü).

**Nasıl denenir.** `python3 scripts/ees/sync_adapters.py --check`; `wc -c .ees/skills/*/SKILL.md`. Her komutun kendi denemesi
kendi bölümündedir (kule, planlama, takım).

**Hangi kararlara dayanır**

- Yönetim sohbetinin 25 Kasım kararları (hızlı yöntem): beş komut; kart, komut, şablon, standart ayrımı; kısaltma kural
  eksiltmeden; kule komutunun sınırı 14.000, planlama komutunun 9.500 bayt (teslim komut bloğu yerinde kaldı). İkisi de
  yönetim sohbetinin önceki kendi hedefinden büyütüldü (12.000 ve 7.000); sahibin koyduğu bir sınır gevşemedi.
- Nasıl sınandı: ipucusuz denetim (129 kural, beş prova; KOŞULLU, engel yok); ikinci araç: UYGUN (26 Kasım, dar ikinci tur).

**Bilinen sınırlar**

- Canlı denemenin test hesabı yalnız örnek veri dosyasından gelir; hesap yoksa uydurulmaz, sahibe sorulur. Hangi dosyanın
  kullanılacağı yazılmadı.
- `ees-live-check`'in kaynağı "komut satırı yok" der, takım dosyayı yolundan okur; ama Claude Code kopyası
  (`.claude/skills/ees-live-check/SKILL.md`) üretilir ve açıklaması "Yalnız kişi çağırır" der. İki söz ayrışıyor; elle
  çağrılması denenmedi.
- Kule komutunun "Canlıya geçişte" bölümü GitHub biçimini bekliyor.

## Denetim ve ölçüm (başlık 7–8)

**Ne işe yarar.** Bu iki başlık yeni mekanizma kurmaz: 3.–5. başlıkta kurulan denetimi uçtan uca bağlar ve var olan tek ölçüm
aracını takıma bağlar. Kural tek: işi yazan denetlemez, denetleyen ipucu almaz, koruma bozmayla kanıtlanmadıkça "var" sayılmaz,
karar ve kabul kişinindir. Benzetme: yapı denetimi; çizimi bürodaki kontrol mühendisi, betonu şantiyedeki laborant, yangın
tesisatını uzman denetler, anahtarı ev sahibi teslim alır; laborantın raporu da kimin ne kadar çalıştığını gösteren puantajdır.

**Kim neyi, ne zaman denetler**

| Ne zaman | Kim | Neye bakar | Dayanak |
|---|---|---|---|
| Paket yazılınca, onaydan önce | `ees-auditor`, `paket` kipi; önce yazar `pack_contract_check` uyarılarını bir kez düzeltir | sekiz madde; aykırı olan engel, gerisi not | MP29–MP32, L14 |
| Riskli pakette, onaydan önce | ikinci araç: metni takım hazırlar, sahip taşır, cevabı yapıştırır | korunan özellik ve tur bütçesi metnin ilk iki satırında | MP33, L15 |
| Her dilimde, kabulden önce | `ees-auditor`, `dilim` kipi; yalnız kapsam satırı | kod, test, `dil` standardı; bilinen taban kırmızıları satırda adıyla | L26, form §2 |
| Risk etiketi güvenlik, kiracı ya da yetkiyse | `ees-security-auditor` | kiracı, 404, yetki, denetim kaydı, sızıntı, girdi temizleme | L26, T30 |
| Ekran ya da uç nokta değiştiyse | takım sohbeti, `ees-live-check` ile | iki kiracı, yetkisiz kullanıcı, yeniden yükleme, konsol, yükleme iskeleti, Ctrl+K, dar ekran, dil | L23 |
| Paket ve dilimin sonunda | kişi: "Onayla", "Kabul" | onay ve kabul mesajı | L16, L30, T10 |

Denetleyen kartında iki kural bu başlıkta eklendi: **D2 sonu** (bozma kanıtı): koruma testi yalnız depo dışındaki geçici
kopyada bozulur, kırmızı yalnız adı yazılı testten ve gerçekten uygulanan bozmadan sayılır; test yeşil kalırsa "bozma eşdeğer mi,
koruma mı yok" diye yazılır. **D10** (iki yarı): sunucu ve ekran, üreten ve tüketen, anahtar ve okuyanı birlikte ölçülür;
yalnız biri ölçüldüyse bulgudur. EES'in kendi metinleri değişince `.ees/standards/ees-change.md` geçerlidir: sahibin onayı,
ipucusuz alt ajan, ikinci araç ve tur bütçesi, taşıma tablosu, bozma kanıtı, nasıl düzeltileceğini söyleyen hata metni.

**Ölçüm nasıl alınır**

1. Her dilim sonunda takım `python3 scripts/ees/ees_run_record.py --transcript <oturum.jsonl> --since <dilimin başlangıcı>`
   koşar (zaman ofsetiyle yazılır; ofsetsiz zaman UTC okunur). Satır farkı `git diff --shortstat`'tan.
2. Ölçüm satırı (form §7): süre · token · seviye · dokunuş · satır farkı · denetim (bulgu / düzeltilen / itiraz) · uyarı.
   Dokunuş = kişinin o dilimde yazdığı mesaj ve verdiği onay sayısı. Satır sahibe rapora ve kayda `durum` olarak girer.
3. Paket aşaması aynı satırı "paket" adıyla kullanır (başlangıç: açılış `durum` girdisinin saati); kendi dokunuş hedefi yoktur.
4. Aracın uyarıları (uzun bekleme, dokunuş, token, uzun sohbet, tekrar, birleştirme isteği; U1–U6) bilgidir: rapora girer,
   takım onlarda durmaz. Toplam token uyarısının eşiği ilk üç dilimin ölçümüyle yeniden konur.
5. Taban kırmızıları: takım dilim başında testleri tabanda koşar, kırmızıların adını ve hata metnini saklar (L22). Dilim
   sonunda karşılaştırma bu ölçüme göre, adla değil içerikle yapılır: yeni ad ya da değişen hata metni yeni hatadır; taban
   sonucu yoksa dilim sunulmaz. "Teslime hazır"ın tanımı takım kartı L24'tedir: birleşik testler yeşil, ya da kırmızılar
   tabandakilerle içerikçe aynı ve adları kabul mesajında. (Sahibin 26 Kasım sözü: "Evet, durdurmasın".)

**Bir şeyi düzeltirken**

- Denetleyenlerin ortak kuralı → `.ees/cards/checker.md` (sınırda: 2.492 / 2.500); denetçinin bakışı → `.ees/agents/auditor.md`
  (2.751 / 3.000; kopyası `.codex/agents/ees-auditor.toml` 15.944 / 16.000).
- EES'i değiştirme yolu → `.ees/standards/ees-change.md` (sınırda: 2.494 / 2.500; yeni kural bir kesinti ister).
- Ölçüm satırı ve tanımları → `lane-forms.md` §7; komut çağrısı → `lane-slices.md` adım 8; araç → `scripts/ees/ees_run_record.py`
  ve `scripts/tests/test_ees_run_record.py`.

**Nasıl denenir**

```bash
PYTHONDONTWRITEBYTECODE=1 python3 scripts/tests/test_ees_run_record.py   # 77 test (bu yazıda yeşil)
python3 scripts/ees/ees_run_record.py --transcript <oturum.jsonl> --since 2026-11-26T09:05+03:00
```

Bakmaya değer: koruma testinin bozma denemesinde yeşil kalması (denetçi "koruma yok mu" yazmalı); yalnız sunucu tarafı ölçülmüş
bir düzeltme (D10 bulgusu); ölçüm aracının bir uyarısı (rapora girer, iş durmaz).

**Hangi kararlara dayanır**

- Yönetim sohbetinin 25 Kasım kararları (hızlı yöntem): yeni betik ve yeni ajan yok; katalogdaki 48 maddenin 13'ü alındı, 13'ü
  var olan kurala bağlandı, 17'si ertelendi, 5'i bırakıldı. Sahibe soru gerekmedi (önceki kararını değiştiren, sınır gevşeten
  ya da yeni izin veren bir şey yok).
- Sahibin önceki sözleri kalıcı standarda girdi: her ikinci araç turundan önce ipucusuz alt ajan (10 Kasım); metnin başında
  korunan özellik ve tur bütçesi, düşük riskte 2 tur (5 Kasım); bütçe dolunca yeni tur ya da kapatma sahibin sözüyle.
- Nasıl sınandı: ipucusuz denetim (KOŞULLU, engel yok; 6 önemli ve 5 küçük nokta düzeltildi); ikinci araç: UYGUN (26 Kasım,
  dar ikinci tur).

**Bilinen sınırlar** — ertelenenler ve onları geri getirecek olay:

- Bulguya güven puanı, çok açılı inceleme → ilk beş denetimde kişinin "yanlış" dediği bulgu üçte birden çoksa.
- Ayrı tasarım ya da sözleşme denetçisi → tasarım kusuru iki pakette denetimden geçip kodda bulunursa; rota, uç nokta ya da
  izin anahtarı uyumsuzluğu kabule ulaşırsa. Niyet denetimi → onaylı paketin istenenden kaydığı ölçülürse.
- Ölçüt–test bağı aracı (`scripts/ac_coverage.py`) → ilk dilimde yerel sonuç dosyasıyla bir kez denenir, çalışırsa girer.
- İkinci aracı ajanın kendisinin çalıştırması → komut satırı kurulu, sahibin izni var ve elle taşıma ilk üç riskli pakette
  paket başına en az 2 dokunuş tutuyorsa.
- Denetim kurallarının ana daldan okunması → dilim farkı `.ees/`, `.claude/` ya da `.antigravity/rules/` altında dosya taşırsa.
- Ucuz kapsam yargıcı → denetçi iki dilimde brif dışı dosya ya da kapatılmış test bulursa. Erişilebilirlik denetimi → Arapça
  ekranda bozulma ya da istek. Eksik dört yüksek risk işareti → biri düşük riskle geçip sorun çıkarırsa.
- Haftalık maliyet özeti → sahip isterse; sabit kıyas dilimi ve kartsız koşu → ara ölçümden sonra; merkezî ölçüm → başka
  bilgisayarda takım açılınca. Sayfaya gömülü metin betiği ve birleştirme isteğine bağlı maddeler → GitHub biçimiyle.
- Bırakılanlar: yapay zekâ yargıcı, otomatik birleştirme, ajanın ajanı onaylaması, ajanın kendi isteğini birleştirmesi.
- Dilim başına "en çok 3 dokunuş" hedefi (rapor şablonu) değişmedi; ilk denemeden sonra paket ve dilim sayıları sahibe gösterilir.

## Güvenlik ve iletişim (başlık 9–10)

**Ne işe yarar.** Bu başlık neyin bir araçla zorlandığını, neyin yalnız kartta bir cümle olduğunu ayırır ve sohbetler arası
devri tamamlar. Yeni mekanizma kurulmaz. Benzetme: binanın kilitli kapıları ile duvardaki "girilmez" levhaları; levha da
işe yarar ama kapı kilitli değildir ve hangisinin hangisi olduğunu herkes bilmelidir.

**Bugün bir araçla zorlanan**

| Ne | Nasıl | Sınırı |
|---|---|---|
| Komut freni (`scripts/hooks/command_brake.py`) | `.claude/settings.json` kancası; Bash, Monitor, PowerShell, Terminal paneli ve otomatik birleştirme aracı | yalnız Claude Code; okunamayan komut, içinde git, gh ya da kill yoksa geçer; kişi kancayı yerelde kapatabilir |
| — reddeder | birleştirme isteğini birleştirmek ya da onaylamak (`gh api` ve GraphQL dahil), ana dala gönderme, zorla gönderme, uzak dal silme, etiket ve bütün dalları gönderme, sürüm, depo ayarı, depo sırları ve dal koruması, adla süreç öldürme; 25 Kasım'dan beri ayrıca toplu ekleme (`git add -A`, `--all`, `.`), ana daldayken `git commit`, sığ fetch ve pull (`--depth`, `--shallow-since`, `--shallow-exclude`); 26 Kasım'dan beri kancaları atlayan kayıt (`git commit --no-verify`, `-n`) ve `core.hooksPath` değişikliği | 78 test yeşil (bu yazıda koşuldu). Dizin izlemesi: `cd`, `pushd`, `popd` aynı kabukta sonraki komutu taşır; alt kabuk `( … )` ve `sh -c` içindeki `cd` dışarı taşmaz; boruya bağlanan ya da `&` ile arka plana atılan her parça (yalın `cd`, `{ … }`, döngü, `if`, `case`) ayrı kabukta sayılır, içindeki `cd` dışarı taşmaz; `~` ve `$HOME` açılır; `git -C` ve `env -C` aynı yoldan çözülür; `if`, `then`, `do`, `!` gibi sözcüklerden sonraki komut da denetlenir. Okuma: `#` yorumu yalnız kendi satırının sonuna dek atılır (eskiden komutun geri kalanını gizliyordu); tırnak içindeki `;`, `(`, `)`, `|` işleç sayılmaz. İki kabuk (26 Kasım): komutlar macOS'ta zsh'te, başka yerde bash'te koşar ve ikisi her zaman aynı dizine varmaz. bash 3.2 ve zsh 5.9'da ölçüldü: aynı davrandıkları yerde dizin izlenir; ayrıştıkları yerde (borunun son parçasındaki `cd`, arka plana atılan listede önceki `cd`, `chdir`, `command cd`, `noglob cd`, `cd`'nin `-L`/`-P` dışındaki seçenekleri, iki işlenenli `cd`, boş yığında `pushd`, `-n`'li yığın komutları, `time -p`, `time` ile başlayan ve dizin değiştiren grup) `git commit` ve `git push` reddedilir, gerekçe bunu söyler; mutlak yollu `cd` ya da `git -C <mutlak yol>` reddi kaldırır. Dal: `git symbolic-ref` ile okunur (henüz kaydı olmayan ana dal ve `main` adlı etiket yanıltmaz); metnin içindeki `git checkout` / `git switch` sonraki komutlar için dalı değiştirir (ana daldan `git checkout -b x && git commit` geçer, `git switch main && git commit` reddedilir). Komut yerine koyma (`$( )`, ters tırnak) çift tırnak içinde de ayrı kabuk gibi denetlenir; içindeki heredoc gövdesi veridir (olağan kayıt mesajı biçimi), gövdedeki tırnak artık dış tırnağı kapatmaz. `$PWD`, `$(pwd)` ve `$(git rev-parse --show-toplevel)` çözülür. Belgeye heredoc ile yazılan `git switch …` satırı dalı değiştirmiş sayılmaz (yalnız `bash <<EOF` gibi kabuğa verilen gövde sayılır); başka bir çalışma ağacının tuttuğu dala geçiş başarısız sayılır. `git branch x && git checkout x`, yalnız uzakta olan dala geçiş ve dal adı değiştirme de izlenir. Frenin tanımadığı bir programdan sonra gelen `git` ya da `gh` komutu (ör. `arch -arm64 git commit`) o komut gibi denetlenir. Okunamayan komut (kapanmayan tırnak) ya da Windows satır sonlu (CRLF) komut, içinde git, gh ya da kill varsa reddedilir; yoksa geçer (CRLF yalnız PowerShell aracında satır sonu sayılır). Kapsam dışı (bilerek): `git add :/`, `git add *`, `git commit -a`, `git clone --depth`. Bilinen sınır: `--git-dir`, `GIT_DIR=` ya da başka bir değişkenle verilen depoda dal okunamaz, komut geçer; heredoc gövdesindeki satır komut sayılır (ör. belgeye yazılan `git add .` satırı reddedilir); koşullu çalışan `cd` ve metin içi dal değişimi yapılmış sayılır; `$VAR` ile verilen dizin bilinmez sayılır ve geçer; döngü gövdesi bir kez (ilk tur gibi) denetlenir; işlev çağrısı izlenmez; bash 4/5 (Windows'taki Git Bash) ölçülmedi; zsh'e özgü yazımlar izlenmez |
| — sorar (ör.) | `git reset --hard`, `git clean`, `git branch -D`, zorlamalı geçiş, saklananları silme, takma ad tanımlama, borudan kabuğa verilen komut, hedefi belirsiz gönderme | kişi her seferinde karar verir |
| Ana dal kancası (`scripts/hooks/git-pre-commit.sh`) | git'in kendi kancası; `python3 scripts/ees/git_hooks.py install` ile her kopyaya bir kez kurulur, o kopyanın bütün çalışma ağaçlarında geçerlidir (kurulum aracı bunu her çalışma ağacına sorarak doğrular); kayıt anında dal `main` ya da `master` ise kaydı durdurur | komut metnine bakmaz, git'e sorar: frenin okuyamadığı her biçimde de tutar (ölçüm: frenin bilinen 14 kaçış biçiminin 14'ünde ana dala kayıt düşmedi, bash ve zsh); her aracı ve kişiyi kapsar; dal adını büyük-küçük harfe bakmadan karşılaştırır (harf ayırmayan dosya sisteminde `Main` adlı dal `main` ile aynı dosyadır). Sınır: yalnız `git commit`'i tutar; yerel birleştirme, ileri sarma (fast-forward), `git reset` ya da `git update-ref` ana dalı kancasız oynatabilir (frende de kuralı yok: açık not ANA-DAL-BİRLEŞTİRME); `--no-verify` kancayı atlar (fren bunu ve kanca yolunu değiştirmeyi ajan için reddeder, takma ad tanımlamayı sorar); var olan bir takma ad, değişkene gizlenmiş seçenek ya da git ayar dosyasıyla atlatma kasıttır, izlenmez; kurulmamış kopyada yoktur (`git_hooks.py check` ölçer); kişi dosyayı silebilir |
| Denetçilerin düzenleme araçları | Claude kopyalarında `disallowedTools: Edit, Write, NotebookEdit` | Codex kopyalarında bu alan yok |
| Okuma reddi | `.claude/settings.json` `permissions.deny`: `.env`, `appsettings.Development.local.json`, `~/.ssh/**`, `~/.microsoft/usersecrets/**` | yalnız Claude Code; belgesine göre dosya araçlarını (okuma, düzenleme, yazma) ve tanıdığı kabuk komutlarını (ör. `cat`) durdurur, bir betiğin içinden okumayı durdurmaz; bu yazıda gerçek bir oturumda denenmedi |
| Bekleme kancası (`scripts/ees/wait_hook.py`) | `Notification` kancası (`permission_prompt`): oturum bir takım dalındaysa (`lane/mod-…`) takım kaydına `kanca: · bekliyor · <saat> · izin penceresi` ekler | yalnız Claude Code; pencere yaklaşık 6 saniye bekleyince çalışır; alt ajanın penceresinde çalışıp çalışmadığı belgede yok; beklemenin bittiği yazılmaz (takımın sonraki girdisi gösterir); kayıt dosyası yoksa ya da bir bağlantıysa (symlink) hiçbir şey yazmaz, kurmaz; kontrol ve yazma tek dosya tanıtıcısıyla, kilit altında yapılır (eşzamanlı çağrılar tek satır yazar; kilidi en çok yaklaşık 2 saniye dener, alamazsa yazmadan çıkar; Windows'ta kilit yok); Python 3.7+ yoksa sessizce çıkar; gerçek bir oturumda denenmedi |
| Sır taraması (`scripts/scan_added_lines.py`) | planlama sohbeti ve takım (pakette) kayıtlı değişiklikten önce koşar; sözcük değil değer biçimi arar (anahtar, tırnaklı ve tırnaksız parola ataması, ev klasörü yolu, e-posta) | araç kendisi durdurmaz (hep 0 ile çıkar); durduran, metinlerdeki "uyarı ya da not sıfır değilse girmez" kuralıdır (MP31 madde 7); yalnız harften oluşan ya da 8 karakterden kısa tırnaksız parola yakalanmaz; kişi adını `grep` satırı arar |

**Yalnız kartta cümle olan** (araç zorlamaz): denetçinin kabukla dosya yazmaması (D1); ajanın ev klasöründeki gizli ayar yerlerini
(`~/.microsoft/usersecrets`, `~/.aspnet`, `~/.ssh`) kendi komutuyla okumaması, yazmaması ve çalışma ağacı ile geçici klasör dışında
dosya silmemesi (yazan kartı
**Y10**). Yeni bir kırmızı çizgi yazılırken önce "bunu bir araç zorlayabilir mi" diye sorulur (`ees-change.md` EC10).

**İletişim ve devir**

- Denetçinin bozma kopyaları dilim kabulünde listelenir; yalnız raporda yazan ve geçici klasör altındaki yollar sorulmadan
  kayıt klasörünün `_archive/<dilim>-<sıra>/` klasörüne taşınır, silinmez (sahibin 1 Aralık kararı; koşulları `ct-record.md` 6; `lane-slices.md` adım 8).
- Devir işareti: devri alan sohbet açılıştaki "evet"ten sonra kişiye "önceki sohbet durdu mu?" diye sorar, "evet"ten sonra "devir
  alındı" yazar. Eski sohbet her kayıt girdisinden önce bakar: işareti görürse yazmayı bırakır ve söyler. Yeni sohbet de
  kendi işaretinden sonra başka sohbetin girdisini görürse durur, kişiye sorar (takım komutu açılış adım 7, "Kayıt
  girdileri"). İki sohbet metin dosyasını kilitleyemez; koruma kişinin teyidi ve iki yönlü fark etmedir. Ayrı devir notu
  yok; durum kayıtlardadır.
- Raporda hiçbir kod tek başına yazılmaz: modül, iş ya da karar koduyla birlikte ne olduğu söylenir (`ct-summary.md` "Dil ve ad").

**Dört sıkılaştırma (sahibin 25 Kasım sözüyle kuruldu).** Hepsi sıkılaştırmadır; hiçbiri bir izni genişletmez:

1. Sır taraması sözcük yerine değer biçimine bakar. Planlama komutunun "Sınıf ve ad" bölümündeki ikinci komut artık
   `scripts/scan_added_lines.py`'dir: dosyalar açık yolla sahnelenir, araç dalı değiştirmeyen geçici bir kayıt kimliğiyle
   koşar, sayılan son satırdaki "uyarı" ve "not"tur; satır "kısaltıldı" diyorsa tarama eksik sayılır. Takım pakette aynı iki
   komutu kayıttan önce koşar; sıfır değilse kaydetmez, yazar düzeltir. Bu yazıda geçici bir depoda ölçüldü: "parola" ve "token" sözcükleri 0 uyarı; Stripe biçimli bir anahtar ve bir ev
   klasörü yolu 2 uyarı; dalın ucu değişmedi.
2. Komut freni üç şeyi daha reddeder: toplu ekleme, ana daldayken kayıtlı değişiklik, sığ fetch ve pull.
3. Okuma reddi: proje izin dosyasında dört yol (yukarıdaki tablo). Aynı kural bu dosyaların araçla düzenlenmesini ve
   yazılmasını da durdurur; geliştirme anahtarlarını ajan girmez, kişi ya da kişinin betiği girer.
4. Bekleme kancası: denemede "bekliyor"u takım kaydına yazar; kule kartı T36 onu aynen gösterir. GitHub'a yazma ve bildirim
   canlıya geçiştedir (`standards/github-form.md` G14).

**Beşinci sıkılaştırma: ikinci ağ (sahibin 26 Kasım sözüyle).** Fren komutun metnini okur ve kabuğun hangi klasöre varacağını
hesaplar; 26 Kasım'daki üç ipucusuz denetim her bakışta yeni bir okuma açığı buldu (ölçülen kabuk da yanlıştı: bu bilgisayarda
komutları zsh koşturur, fren bash ile ölçülmüştü). Bu yüzden ana dala kaydı ayrıca git'in kendi kancası durdurur: kanca metne
bakmaz, kayıt anında dalı git'e sorar. Örnek: özellik dalındaki bir oturumda `D=<ana klasör>; cd "$D" && git commit -m x` freni
geçer (değişkenle verilen klasör bilinmez sayılır); kanca kuruluysa git kaydı reddeder. Fren ilk ağ olarak kalır (erken ve
açıklamalı ret; `gh` kurallarının tek ağı odur) ve kancayı atlamanın iki yolunu ajan için reddeder: `git commit --no-verify`
(`-n`) ve `core.hooksPath` değişikliği. Kurulum kişinindir, kopya başına bir kez: `python3 scripts/ees/git_hooks.py install`;
takımın açılışta ölçmesi canlıya geçişte yürürlüğe girer (`standards/github-form.md` G18). İki ağ birlikte ipucusuz denetimden altıncı bakışta "uygun" çıktı; aradaki bulgular: harf ayırmayan dosya sisteminde `Main` adlı dal, kancanın dış programa (`tr`) bağlı kalması, kurulum aracının elle değiştirilmiş kancayı ezmesi (üçü de düzeltildi).

**Ne zaman etkili olur.** Fren, okuma reddi ve kanca `.claude/settings.json` üzerinden çalışır. Claude Code'un belgesine göre
masaüstü uygulamasından açılan çalışma ağacı oturumu ayarı ve kancaları ana klasörden okur; yani bu dört sıkılaştırmanın
araçla zorlanan üçü, bu dal ana dala girince herkes için etkili olur (bu yazıda ölçülmedi). Kullanıcı düzeyindeki ayarda
duran eski fren kopyasına ve eski izin satırlarına dokunulmadı; onlar kişinindir.

**Bir şeyi düzeltirken.** Yazan kartı (Y…) → `.ees/cards/writer.md` (sınırda: 2.998 / 3.000; Y10 kısaltılarak sığdı; derleme ve test araçlarının kendi yazdığı yerler kuralın dışındadır).
Fren → `scripts/hooks/command_brake.py` ve `scripts/tests/test_command_brake.py` birlikte, bozma kanıtıyla (EC6); fren ve izin
dosyası değişikliği sahibin sözüyle.

**Nasıl denenir.** `PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s scripts/tests -p 'test_command_brake.py'` (78 test),
aynı komut `-p 'test_wait_hook.py'` ile (18 test; ikisi izin dosyasındaki kanca kaydına ve dört okuma reddine bakar),
`-p 'test_scan_added_lines.py'` ile (101 test) ve `-p 'test_git_hooks.py'` ile (33 test; çoğu geçici bir depoda gerçek kayıt dener).
Ana dal kancasını denemek için: bir deneme kopyasında `python3 scripts/ees/git_hooks.py install`, sonra ana daldayken
`git commit --allow-empty -m deneme` (git reddetmeli), başka bir dalda aynı komut (geçmeli); `python3 scripts/ees/git_hooks.py check`
tek satırla durumu söyler.
Bakmaya değer: bir ajandan `gh pr merge` istemek (fren reddeder); `git reset --hard` (fren sorar); `git add -A` (fren
reddeder); bir takım dalında izin penceresini bekletmek (takım kaydına `kanca: · bekliyor` satırı düşmeli).

**Hangi kararlara dayanır.** Yönetim sohbetinin 25 Kasım kararları (hızlı yöntem): Y10, EC10, geçici kopya temizliği, devir
işareti, "kod tek başına yazılmaz"; dört sıkılaştırma izin ya da güvenlik ayarını değiştirdiği için sahibe soruldu, sahip 25
Kasım'da dördüne de "evet" dedi. Nasıl sınandı: ilk kısım 25 Kasım'da ipucusuz denetlendi. Frenin üç yeni reddi ve kanca
bozma kanıtıyla sınandı: üç retten her biri geçici bir kopyada kapatılınca kendi testi kırmızı oldu; kancada ekleme satırı
ve "üst üste iki kez yazma" koruması çıkarılınca ilgili test kırmızı oldu; izin dosyasının geçici kopyasından bir okuma reddi
silinince ayar testi kırmızı oldu. İkinci kısım aynı gece ipucusuz denetlendi (engel yok; bir önemli, on bir küçük bulgu):
denetçi freni 152 komut dizisiyle, kancayı 17 durumla denedi. Buna göre kanca bağlantı (symlink) olan kaydı atlar; fren
`--dept=1`, `--al` gibi seçenek kısaltmalarını ve `././` gibi yol yazımlarını da reddeder; iki eksik test eklendi. Bu
düzeltmelerin altısı da bozmayla sınandı (her biri kapatılınca kendi testi kırmızı).
İkinci aracın birinci turu (25 Kasım gece) altı engel gösterdi: frende dizin kapsamı (`cd --`, alt kabuk, `sh -c`), tırnaksız
yazılmış parolanın 0 uyarı vermesi, yalnız "uyarı"nın sayılması, kancada iki yarış (çift satır; silinen kaydın yeniden kurulması),
devir işaretinde sıra. Altısı da düzeltildi: fren ve kanca düzeltmeleri bozmayla sınandı; tarayıcının yeni türü bugünkü ağacın
bütün metin dosyalarında (23.422 dosya, 3,47 milyon satır; yazar ajanın ölçümü) 0 bulgu veriyor; ilk sürümü 19 yanlış alarm
vermişti, dar kurallarla kapatıldı (kod ifadesi, PowerShell değişkeni, sürüm, süre, projenin kimlik biçimleri, adı gizli olmayan
bileşikler); bu yazıda geçici bir depoda ölçüldü: tırnaksız 16 ve 9 karakterlik parola 1 uyarı, test klasöründe
1 not, 4096 karakterden sonraki değer "1 satır kısaltıldı", yalnız sözcük 0 uyarı 0 not; `Admin-2024` biçimli zayıf parola 1 uyarı,
proje kimliği ve sürüm 0. Denetçinin ikinci bakışıyla `Abc12345` gibi yalnız onaltılık harflerden oluşan zayıf parolalar da
yakalanır oldu (kısa onaltılık değer muafiyeti kaldırıldı). Düzeltmeleri ölçen ipucusuz denetçi ayrıca frende eskiden beri duran bir açığı gösterdi: çok satırlı
komutta tek `#` yorum satırı sonraki bütün satırları frenden gizliyordu (birleştirme ve gönderme dahil bütün kurallar için);
kapatıldı ve bozmayla sınandı.
Sonuç (26 Kasım gecesi): başlık 9–10 ikinci araçtan beşinci bakışta "UYGUN" çıktı; kapanışı iki ağ sağladı (komut freni ve ana dal
kancası, aşağıda "Beşinci sıkılaştırma"). Oraya nasıl gelindiği:
İkinci aracın dar ikinci turu (26 Kasım): başlık 4–6 ve 7–8 UYGUN; başlık 9–10'da altı engelin beşi kapandı, biri kapanmadı:
boruya bağlanan ya da arka plana atılan bir grubun içindeki `cd` dışarı taşıyordu (`{ cd ../x; } | cat; git commit …`). Kural
genelleştirildi ve gerçek kabukla karşılaştırıldı. İpucusuz denetçi bu düzeltmenin açtığı bir kaçışı (`case` kalıbındaki `|` boru
sanılıyordu) ve eski frene göre iki gerilemeyi (boş yığında `popd` / `pushd`; işlev tanımının gövdesindeki `cd`) gösterdi; üçü de
kapatıldı; ardından denetçinin ikinci ölçümüyle iki küçük sınıf daha (yığın döndürme: `pushd +1`, `popd +0`; bir grubun ya da
koşulun içinde tanımlanan işlev). Yazar ajanın son ölçümü (1.848 dizi, gerçek kabukla): "eski fren reddediyordu, kabuk ana dalda
koşturuyor, yeni fren geçiriyor" sınıfında 0 dizi; kalan 21 kaçışın hepsi yazılı sınır (koşullu çalışma: `a || cd x`, `if` dalları,
`case` seçenekleri; işlev çağrısı). Denetçinin son bakışı: iki ölçüm kümesinde (1.280 geçerli koşu) o sınıf boş; tek kalıntı `time`
sözcüğüyle başlayan komutlardı, o da kapatıldı (bu son düzeltmeye denetçi yeniden bakmadı). İkinci aracın üçüncü bakışı (26 Kasım)
bir yol daha gösterdi: `|` işaretinden sonra satır atlanınca fren boruyu bitmiş sayıyordu; ayrıca işlenensiz `pushd -n` yanlış
reddediliyordu. İkisi de kapatıldı: satır sonu `|`, `&&`, `||` ardından komutu sürdürür, ters eğik çizgi satırları birleştirir,
heredoc gövdesi ayrı bir kabuk gibi değerlendirilir. Bu yazıda toplam 55 dizinin 55'inde frenin kararı kabuğun gerçekten koşturduğu
dalla aynı. Rastgele üretilmiş komutlarla gerçek kabuğa karşı toplu sınama (fark sınaması) BİTMEDİ: aracın ilk koşusu süreç sınırı
olmadığı için bilgisayarı kilitledi ve durduruldu; araç depoda değildir, süreç sınırı konmadan yeniden çalıştırılmaz.

**Bilinen sınırlar.** Ertelenenler: korunan yolların kancaya girmesi (bir dilim farkı bu yollardan birini taşırsa); ajan başına
izin listesi ve yalıtılmış çalışma; çalışma ağacı dışında silmenin frende reddi (Y10'dan sonra bir ajan ağaç dışında silerse);
geliştirici özeti komutu; bulut işçileri. Codex'te denetçinin salt okunur kipi ilk Codex denetiminde ölçülecek. Fren, okuma
reddi ve kanca yalnız Claude Code'dadır; Codex'te karşılıkları kurulmadı (beklemede yedek, T36'daki "haber alınamadı"
süresidir). Kanca yanlışlıkla "bekliyor" gösterebilir: pencere cevaplanıp iş sürse de takım yeni bir girdi yazana dek satır
son satır kalır. Kule sohbetinin kendi izin beklemesi yazılmaz (kule bir takım dalında değildir).

## Modül kapanışı (başlık 12)

**Ne işe yarar.** Bir modülün son dilimi olağan döngüden sonra kapanış adımlarıyla biter: belgeler yazılır, platformla bağları
tek tek ölçülür, sahibe tek kapanış raporu gider, modül kişinin "Kapat" sözüyle kapanır. Tek dosyası
`.ees/templates/module-close.md`'dir (3.969 / 4.000 bayt, sınırda); `lane-slices.md` adım 9 onu gösterir. Benzetme: evin iskân
alması; tapu, proje, tesisat belgeleri dosyaya girer, elektrikten suya her bağlantı kontrol listesinde işaretlenir, ev sahibi
anahtarı alır ve "tamam" der.

**Dosyadakiler**

- §1 Altı belge: kullanıcı kılavuzu, API anlatısı, servis README, mimari karar kaydı, sürüm notu (beşini `ees-docs` yazar) ve
  mimari denetim raporu (`ees-auditor` bütün modüle bakar; metni `ees-docs` değiştirmeden koyar). Belgeler sahibin dilinde;
  ekranı olmayan modülde kılavuz yerine "ne görülür" notu.
- §2 Platform bağlantıları, on satır: katalog kaydı, alan, sayfa ve eylem tanımları, yetki anahtarları, denetim kaydı,
  bildirimler, gezinme (Ctrl+K dahil), veri gizliliği, kiracı açılışındaki bağımlılık, modülün kendini kaydetmesi. Her satır
  `var` · `gerekmez: <neden>` · `eksik` ve kanıt yolu; tek `eksik` "teslime hazır"ı durdurur.
- §3 Kapanış adımları, sırayla: son dilimin olağan döngüsü → bağlantı tablosu → canlı kullanım listesi (veriyi sahip girer,
  ajan hiçbir zaman) → MVP'nin son modülüyse planın ortak senaryosu → modül turu → bütün modül denetimi → altı belge →
  "teslime hazır" → kişinin "Kabul" sözü → kapanış raporu → kişinin "Kapat" sözü → takım `kapandı` yazar → temizlik (uzak
  dallar kişinindir). On üç adımdır.
  Modül turu (adım 5): ayrı bir QA takımı kurulmaz; takım sohbeti canlı denemeyi (`skills/live-check/SKILL.md`: iki kiracı,
  yetkisiz kullanıcı, bütün diller ve ötekiler) bu kez modülün bütün ekranlarında koşar ve sık işleri (paketin senaryoları)
  baştan sona dener; kanıt kayda yazılır, tutmayan madde bir kez düzeltilir; kabul yine kişinindir.
- §4 Kapanış raporu (tek mesaj): ne yapıldı, dilimler, ölçütler, altı belgenin yolu, bağlantılar, açık kalanlar ve bedeli,
  canlı kullanım için sizden istenen, ölçüm (araçtan), öneri, "Kapat".

**"Kapandı" ne demek.** Takımın `kapandı` girdisi yalnız kişinin "Kapat" sözünden sonra yazılır ve kendi başına yetmez: kule
kişiye bir kez sorar, "kapama teyit edildi" yazar; ancak o zaman hat kapanmış sayılır ve 12 takım sınırından düşer (kule
komutu "Kapanmış hat"). Sonraki başka türde girdi hattı yeniden açmaz.

**Bir şeyi düzeltirken.** Belge listesi, bağlantı satırları, adımlar, rapor → `module-close.md`; ortak kart Ç29 ve belge ajanı
listeyi buradan anar, listeyi kopyalamaz. Bakım denetimi (sahip başlatır; kule modül kapanışında ve son denetimden 14 gün sonra hatırlatır) → `ees-change.md` EC11.

**Nasıl denenir.** Henüz denenmedi; ilk kez sahibin sıfırdan denemesinin son diliminde koşar. Bakmaya değer: bir bağlantı
satırını `eksik` bırakmak (dilim kabule sunulmamalı); "Kapat" demeden önce `kapandı` beklemek (yazılmamalı); modül turunda
bir ekranın ya da bir dilin atlanıp atlanmadığı (kayıttaki `durum` girdilerinden sayılır).

**Hangi kararlara dayanır.** Sahibin 1 Kasım kararı: altı belge. Sahibin 25 Eylül sözü: on satırlık bağlantı tablosu. Sahibin
20 Kasım sözü: canlı kullanım listesi, veriyi sahip girer. Sahibin 18 Kasım isteği: bakım denetimi. Sahibin 25 Kasım sözü:
ayrı QA takımı kurulmaz, modül turu son dilimde yapılır. Ayrıntılar yönetim sohbetinin 25 Kasım kararları (hızlı yöntem).
Nasıl sınandı: ilk kısım ve modül turu adımı 25 Kasım'da ipucusuz denetlendi (adım numaraları her göndermede tutarlı); ikinci araç: UYGUN (26 Kasım, dar ikinci tur).

**Bilinen sınırlar.** Modül turu yöneticinin şemasındaki ayrı QA takımının yerini tutar; bu bir sapmadır ve yönetici tarafına
bilgi olarak gidecektir (göndermek sahibin işidir). "Teslime hazır" denen bir modülde sonradan hata çıkarsa ayrı takım yeniden
düşünülür. Kapanış formu sınırdadır (3.969 / 4.000 bayt): yeni bir adım bir kesinti ister.

## Eski düzen ve canlıya geçiş (başlık 11 ve 13)

**Ne işe yarar.** Eski yapay zekâ geliştirme düzeninden (`.antigravity/`, eski kule, eski akış araçları) hiçbir şey silinmez,
taşınmaz, değiştirilmez. Eski düzen yalnız gösterilerek kapatılır: her parçanın yeni düzendeki akıbeti bir listede yazılır,
kapatmanın kendisi sahibin sözüyle sonraki bir adımdır. Eski akışta süren iş kapanışa dek eski parçayı kullanır. Benzetme: yeni
binaya taşınırken eski bina yıkılmaz; kapısına "şu bölüm şimdi şurada" levhası asılır, son kiracı çıkınca kapatılır.

**Eski → yeni (aileye göre özet; ad ad liste `.ees/standards/old-system-map.md`'de)**

| Eski | Yeni ya da akıbet |
|---|---|
| `orchestrator` ajanı, `control-tower` becerisi, eski kule kartı ve SOP | `/ees-ct`, `/ees-at`, `cards/ct.md`, `cards/lane.md` |
| `explorer-agent`, `control-tower`'ın araştırma bölümü | `/ees-module-research` |
| `business-analyst` | `ees-analyst` |
| `module-pack-author` ajanı, `prepare-module-pack` iş akışı, `module-pack-standard` | `ees-pack-author`, `standards/module-pack.md` |
| `backend-architect`, `frontend-ui-ux`, `data-agent`, `testing-agent`, `debugger` | tek genel işçi `ees-worker` |
| `code-quality-agent`, `read-only-auditor`, `read-only-audit` | `ees-auditor` |
| `security-agent`, `tenant-audit` | `ees-security-auditor` |
| `l10n-agent`, `integration-agent` | `ees-l10n`, `ees-integration` |
| `documentation-writer`, `user-manual-generator` | `ees-docs` |
| `add-module`, `add-page` iş akışları | `/ees-at` (sıfırdan, ek) |
| `git-safety` | ortak kart Ç23–Ç25 |
| `status-reporting-and-evidence`, `status_report*.py`, `flow_metrics.py` | T35, T37, `ct-summary.md` |
| `pack_approval.py`, `pack_readiness.py`, `review_zip.py` | `pack_fingerprint.py`, `pack_contract_check.py`, `pack-review-request.md` |
| `prompt_gate.py`, `ct_queue.py`, `acceptance_record.py` | `lane-forms.md`, `lane-record.md`, L30 ve T10 |
| Ürün kuralları (`multi-tenancy`, `security-jwt`, `localization-standard` ve 36 kural daha), `resx-check`, `verify_module_id.py` | ürün standardı, kalır |
| 14 genel beceri, `devops-agent`, `performance-optimizer`, `product-manager`, `product-owner`, eski defter dosyaları | donuk, üretilmez (yerinde durur) |
| `AGENTS.md` Çekirdek ve §7–§10, `GEMINI.md`, `approvers.tsv`, `git-backup-policy` (yedek kuralı), `run_record.py` (komutu kod sürümüne ve çıktı özetine bağlayan kanıt kaydı) | karar bekliyor: yeni akışta karşılığı yok ya da sahibin kararına bağlı (kapanışa dek yürürlükte) |

Haritada 20 ajan, 16 beceri, 18 iş akışı ve 46 kural var (bölüm başlıklarındaki sayılar); dosya 7.988 / 8.000 bayttır.

**Kapanış sırası** (planlanan; bugün 1. adımın sonundayız)

1. Metinler yazıldı (bu dal).
2. Sahibin sıfırdan denemesi, riskli olmayan bir paketle, yerel deneme biçiminde.
3. Tek birleştirme isteği, sahibin sözüyle. Ondan önce: son genel inceleme (ipucusuz alt ajan + ikinci araç), ortak kartın tam
   ipucusuz denetimi, ana dalın bir kez alınması, sahibin istek listesinin tek tek işaretlenmesi.
4. Geliştiricinin ölçülen pilotu.
5. Ara ölçüm.
6. Eski düzenin kapatılması, sahibin sözüyle.
7. Eski açık iş kalmayınca eski düzenin kendi testlerinin (ör. `scripts/tests/test_pack_readiness.py`) CI'dan çıkması.
8. Son ölçüm.

**Sahipten hangi aşamada ne istenecek**

- 6. adımda: `AGENTS.md`, `CLAUDE.md` ve Çekirdek bloğunun değişmesi ve "eski kuleler eski kartla sürer" kuralının bitiş anı
  (korunan yol; sözü olmadan dokunulmaz); eski kurallardan kararını bekleyenlerin tek kutuda listesi (karar kaydına göre
  41 kural ve kopyalanmamış 3 kural; bu yazıda sayılmadı).
- Kuruluş deposuna geçişte: ana dal koruması (ayarı sahip yapar; bugünkü durum bu yazıda ölçülmedi).
- Yönetici tarafına sorular: tek mesaj; metni hazırlanır, sahip gönderir.
- Kayıt kaybında kurtarma: denemede bugünkü kural sürer (kule kurmaz, uyarır); yedeğe alma adımı sahibe sorulacak.

**GitHub biçimi yazıldı, YÜRÜRLÜKTE DEĞİL.** `standards/github-form.md` (5.165 / 6.000 bayt; G1–G17) canlıya geçişte, sahibin
sözüyle yürürlüğe girer; o güne dek yalnız yerel deneme biçimi vardır ve hiçbir şey gönderilmez. Dosya gönderme, birleştirme
isteği ya da ayar değişikliği izni vermez. Özeti:

- Onay ve kabul (G1–G6): paket ve her dilim ayrı birleştirme isteğidir; "Onayla" ve "Kabul" kişinin takım sohbetindeki sözü
  olarak kalır; isteği, onu açmayan ve onaylayanlar listesindeki ikinci kişi onaylar ve birleştirir, ajan hiçbir zaman; riskli
  pakette ikinci yetkilinin sözü paket isteğinin onayıdır; "Kabul ve PR aç" yalnız o dilimin o kayıt kimliği için gönderme
  iznidir; planlama sohbetinin belge isteğini de ikinci kişi onaylar.
- Göndermeden önce ve sonra (G7–G10): ad ve sır taraması (uyarı sıfır değilse gönderilmez), CI kırmızısında tek düzeltme,
  birleşmenin ölçülmesi, var olan istek şablonu.
- Kayıtların yeri (G11–G15): takım başına bir iş kaydı, tek kule kaydı, MVP kilometre taşı; deneme kayıtları taşınmaz, açık
  takımlara tek özet yorum; bekleme kancası iş kaydına yazar; raporda "deneme / canlı" sözü ve dalın son değişiklik saati.
- Başka bilgisayar ve geçişte sahibe sorulacaklar (G16–G17): devirde eski kararların geçerliliği, kayıt kaybında kurtarma, ana
  dal koruması, zorunlu CI taraması, eski düzenin kapanışı. Bunlara dosya karar vermez.

**Bir şeyi düzeltirken.** Bir parçanın akıbeti → `old-system-map.md`, yalnız `ees-change.md` yoluyla; eski dosyaların kendisine
dokunulmaz (`.antigravity/**` korunan yoldur). Hangi testin "eski düzenin testi" sayılacağı 7. adımda belirlenir.

**Hangi kararlara dayanır.** Yönetim sohbetinin 25 Kasım kararları (hızlı yöntem): 11. başlıkta hiçbir şey silinmez; harita
yalnız bir listedir; ana sözleşmenin beş satırı "yerini aldı" değil "karar bekliyor"dur. GitHub biçimi sahibin 18 Kasım
(kayıtların yeri) ve 25 Kasım ("önerildiği gibi") sözlerine dayanır; G5, G7–G10 ve G15–G17 yönetim sohbetinin ayrıntı
kararlarıdır (G15'in ikinci yarısı kule komutundan taşındı). Nasıl sınandı: harita 25 Kasım'da ipucusuz denetlendi, her adın tam bir kez geçtiği yazar ajanın betiğiyle
ölçüldü; GitHub biçimi aynı gece ipucusuz denetlendi (izin vermediği, karar verilmemişi verilmiş gibi yazmadığı ve deneme kartlarıyla çelişmediği ölçüldü); ikinci araç: UYGUN (26 Kasım, dar ikinci tur). GitHub biçimi hiçbir gerçek istekle denenmedi.

**Bilinen sınırlar.** Uygulama durumu ve iş listesi kayıtları güncellenmedi (bir araç ya da kişi eski bulursa); telemetri,
zorunlu CI taraması, test karantinası, birleştirme isteği boyut sınırı ve kuyruğu GitHub biçimiyle gelir. `verify_all.py`'nin
yalnız eski kayıtlarca anıldığı doğrulanmadı.

## Kural turu — 3 Aralık 2026 (sahibin denemesinden önce)

**Neden.** 2 Aralık provasında zincir paket onayına kadar yürüdü ama kişi 17 kez durduruldu (yaklaşık 27 soru) ve takım
18 yerde tahmin etmek zorunda kaldı. Sahibin 2 Aralık akşamı yönü: daha az insan durağı, otomatik atama ve başlama, `AT`
adları. 3 Aralık sözü: tur denemeden önce yapılır (1 Aralık'taki "tur denemeden sonra" kararının yerine). Kapsam: paket
onayına kadar olan zincir. Dilim ve kapanış bulguları, yöneticinin 1 Aralık'ta kabul edilen 15 satırı ve basamaklı planın
"şimdi yapılacak" on iki maddesi ikinci dalgadadır (tek PR'dan önce).

| Ne değişti | Nerede | Eskisi | Yenisi |
|---|---|---|---|
| Takımın komut adı | `adapters.json`, kartlar, komutlar, bu belge | `/ees-lane` | `/ees-at` (iç adlar değişmedi: kaynak klasör `skills/lane/`, kart `lane.md`, kayıt `lanes/<modül>.md`, dal öneki `lane/`) |
| Takım açılışı | takım komutu adım 6–7, takım kartı L4 ve L6, ortak kart Ç23, yazar kartı Y4 | kimlik sorusu, sonra ayrıca "başla" (iki durak) | ilk mesajın sonunda tek kimlik sorusu; soru "evet"in işi başlattığını ve yalnız bu bilgisayarda kayda izin verdiğini kendisi söyler (bir durak); onay ve kabul yetkisi için ayrı ve açık söz: "sahip de benim" |
| Dilim döngüsü | `templates/lane-slices.md` (yeni) | takım komutunun içinde, her açılışta okunurdu | ayrı dosyada, ilk dilimden hemen önce okunur; adımlar sözcüğü değişmeden taşındı |
| Paket yazarının soruları | takım komutu "Paket aşaması" 2, soru biçimi | belirsiz: kaç soru, nasıl kaydedilir | en çok beş soru tek mesajda; ilk dilimi durduracak soru beşin içinde; kayıt: bir `soru`, her cevap ayrı `cevap` |
| Karşılaştırma tablosu | takım komutu, brif formu | kimin çıkaracağı ve nereye gireceği yazılı değildi | `Explore` yardımcısı çıkarır; yazarın brifindeki "karar dosyasına girecekler" alanıyla karar dosyasına girer |
| Beklerken başlayacak dilim | paket şablonunun baş notu, onay mesajı (form §4) | onaydan sonra hiçbir dilim başlayamayabiliyordu (prova bulgusu 54) | adım taşımayan ölçütler en az bir `teknik` dilimde toplanır; yoksa "Beklerken başlayabilecek dilim yok." yazılır ve onay mesajı bunu söyler |
| Kulede geçerlilik | kule komutu "Geçerlilik", rapor şablonu | sahip planlama sohbetinde "geçerli" dedikten sonra kule ayrı bir kutuda bir kez daha sorardı (ayrı durak) | soru durur ama ayrı durak değildir: sohbet açılırken "kim yazıyor" sorusuyla aynı mesajda sorulur; teyit yalnız sahibin "evet"inden sonra yazılır. Açan sahip değilse sorulmaz, teyit yazılmaz |
| Atama | kule komutu "Hat açılırken" adım 2–3, rapor şablonu | takım başına ayrı sorular (kime, yük, eksik) | geliştirici planda kodla yazılıysa oradan alınır; açılabilecek bütün takımlar yük ve eksik satırlarıyla TEK atama kutusunda; eksikli takım yalnız "eksikleriyle açılsın" sözüyle açılır; sınıra takılan takım kutuya girmez |
| Planlamada "geçerli" | planlama komutu | belge başına ayrı söz | tek söz, sohbetin o mesajda adı ve sürümüyle saydığı bütün belgeler içindir |
| Sahibin kodu | kule kaydı şablonu §5 | her atamada sorulabiliyordu | ilk açılışta bir kez sorulur, açılış girdisine yazılır |
| Kesme işareti | kule kaydı şablonu §5, planlama ve takım komutu | tek tırnaklı komutlar `Ortak Drive'lar` gibi bir yolda "unexpected EOF" verip hiçbir şey yazmıyordu | tırnak içindeki her `'` yerine `'\''`; dört testle ölçülür |
| Karşı tarafa istek | `templates/pack-review-request.md` | zip yolunda cevap, karşı tarafın göremediği kayıt kimliğini istiyordu | zip yolunda cevap dosya adını ve SHA-256'yı yazar |
| Dağıtım aracı | `scripts/ees/sync_adapters.py` | üretilmiş dosyayı diskte ölçerdi: büyüyen dosya önce yazılır, sonra reddedilirdi; sınırı aşan ya da eksik dosya kendi onarımını durdururdu | üretilecek metin yazılmadan önce ölçülür; dört test (eski davranış geri konunca dördü de kızarır) |

**Sınırlar.** Hiçbir bayt sınırı yükseltilmedi; yer, metin taşınarak ve kısaltılarak açıldı. İki yeni satır iki yeni dosyanın
kendi sınırıdır (`lane-slices.md`, 4.500; `handover.md`, 2.000). Paket yazarının kopyaları sınırdadır (15.826 ve 15.991 / 16.000): yazara yeni
cümle eklenmez, takımın brifine yazılır.

**Değişmeyenler.** Onay ve kabul yalnız kişinin o sohbetteki sözüdür; "geçerli" yalnız sahibin sözüdür; ajan birleştirmez,
onaylamaz; GitHub'a hiçbir şey gitmez; T4 (12 hat) ve T25 (modül başka hatta) retleri; denetçi ipucusuzdur.

**Denetim.** İpucusuz denetçi (3 Aralık, kayıt `d025275b4`) üç gevşeme buldu, üçü de düzeltildi: kule sahibe sormadan
teyit yazıyordu (kayıt yazarı kanıtlamaz, kart T19); sahip olmayana "sahip geçerli dedi mi" diye soruyordu (aktarılan
söz, kart T11); takımda kimlik sorusuna "evet" kişiye söylenmeden yerel kayıt izni sayılıyordu (izin dolaylı değil,
doğrudan istenir: soru biçimi madde 3). Araç düzeltmesi ve testleri engelsiz geçti. Aynı denetçi düzeltmeye bir kez
daha baktı: üç engel kapandı, kalan engel yok. Gösterdiği küçük notlar aynı turda işlendi (kulede yalnız kimliği
söyleyen cevap teyit sayılmaz; atama kutusunda yer azsa sıra; planlama komutunda tırnak ve `~` notu tarama komutunun
yanına alındı). İkinci dalgaya kalanlar: dilim ve işçi çalışma ağacının yolu, sınıra dayanan bayt payları.

**İkinci prova (3 Aralık, kayıt `d39510ccf` üzerinde, paket onayına kadar).** Dört rol ajanı zinciri yeniden yürüdü. Çalışanlar:
kulenin ikinci açılışı kimliği ve geçerliliği tek mesajda sordu, cevaptan önce hiçbir şey yazmadı; atama kutusu eksikleri
gösterdi ve "eksikleriyle" sözünü istedi; takımın ilk mesajı "evet"in neyi açtığını söyledi, ayrıca "başla" istenmedi;
paket yazarı ilk dilimi durduracak soruyu beş sorunun içinde sordu. Kalan sürtünme için aynı gün metinde yapılanlar:

| Ne değişti | Nerede | Eskisi | Yenisi |
|---|---|---|---|
| Planlamanın ilk mesajı | planlama komutu | kimlik sorusu yazılı değildi; belgenin yeri sorulmuyordu; bizim hazır taslağımız için iki yol çelişiyordu (`in/` mi, `own/` mu) | tek ilk mesaj: açık olan, "kim yazıyor", belgenin yeri için üç yol (diğer birimden geldi → kişi `in/`'e koyar; bizim hazır taslağımız → yolu yazılır, analist `own/<mvp>/`'ye kopyalar; belge yok → taslak), MVP adı |
| Eksik ve "geçerli" | planlama komutu | sırası yazılı değildi; eksik için yalnız iki seçenek | eksik, geçerlilik sorusuyla aynı mesajda söylenir; üçüncü seçenek "olduğu gibi kalsın" |
| Teslim listesi ve zip | `templates/handover.md` (yeni) | planlama komutunun içinde, her açılışta okunurdu | ayrı dosyada, çalıştırmadan hemen önce okunur |
| Aynı modüle düşen plan sıraları | kule komutu "Kimlik geçişi", rapor şablonu | ayrı raporda sorulurdu; atama kutusu ikinci rapora kalırdı | aynı raporda, atama kutusunun hemen üstünde ayrı kutu; yalnız o sıraların takımı cevabı bekler |
| Atama kutusu | rapor şablonu | her satır eksikliyken "Yalnız eksiksizler" düğmesi boşa çıkıyordu; kutuda olmayan takım yazıyla istenince eksikleri gösterilmiyordu | eksiksiz satır yoksa ilk düğme gösterilmez; yazıyla istenen takımın satırı önce gösterilir, "eksikleriyle" sözü ancak ondan sonra geçer |
| "Ek" işinde kapsam | takım komutu | karşılaştırma tablosundan sonra kapsam ayrı durakta sorulurdu | kulenin brifi kapsamı yazıyorsa ayrı durak yok: tablo ve "kapsam brifteki gibi alındı" satırı yazarın sorularıyla aynı mesajda gider; kişi kapsamı o mesajda değiştirebilir |
| Yazarın soruları | takım komutu | mesajın biçimi, yazarın ölçüm isteği ve "kodlamada doğabilecekler" listesi için kural yoktu | sorular 12 satır sınırından muaf; liste sonda "itirazınız yoksa öneri olarak yazılır" diye gösterilir; yazarın istediği ölçümü takım salt okunur yapar; cevap iletisinin biçimi yazılı |

**Ölçüm (paket onayına kadar; birinci prova 2 Aralık → ikinci prova 3 Aralık).** Kişinin
durdurulduğu yer 17 → 14 (kule 2 + 3, planlama 4, takım 5; kulenin karar kutusu bu provada koşulmadı, onunla 15), soru
yaklaşık 27 → 24, tahmin noktası 18 → 35. Tahmin sayısı arttı: çoğu kayıt girdisinin biçimi, brif alanları ve yardımcı
ajanların eforu gibi boşluklardır; bir kısmı aynı gün metne işlendi, kalanı ikinci dalgadadır. Paket: ipucusuz denetçi 3
engel buldu, tek düzeltme turunda üçü de kapandı (fark aracı düzeltmenin yalnız engellerin yerinde kaldığını gösterdi);
onay mesajı beklerken başlayabilecek dilimi söyledi. Yukarıdaki tablonun birleştirmeleri bu sayılara dahil değildir;
onlarla beklenen durak sayısı 10–11'dir (çıkarım).

**İkinci provadan sonraki denetim (3 Aralık).** İkinci provanın düzeltmesini aynı ipucusuz denetçi yeniden okudu: engel yok, altı
not. Beşi aynı gün metne işlendi: "ek" işinde kapsam artık soru olarak, yazarın sorularıyla aynı mesajın başında sorulur ve
kişinin açık sözü gelmeden yazım başlamaz (soru şablonunda dördüncü istisna); atama düğmesi aynı modül sorusunu cevaplamaz;
ek paketin kısa adı dal adında modül kodundan sonraki parçadır; takımın okuduğu paket adında `-FU` olmayan ana pakettir;
planlamada taslağı yalnız sahip ister, yazanın kodu kule kaydından gelir. Altıncı not (bayt payının darlığı) ikinci
dalgadadır. Üçüncü provanın ilk bulgusu da işlendi: ad listesi boşsa kişiler kulenin açılış mesajında istenir, komut ilk
raporun başında verilir (ayrı iki durak kalkar); kayıtta sahibin kodu yoksa açılış sorusunda bir kez sorulur. Üçüncü
provanın sonucu aşağıdadır.

**Üçüncü prova (3 Aralık; sahibin gerçek başlangıç durumundan: kayıt kurulu, ad listesi boş; paket yazarının sorularına
kadar).** Kulenin ilk oturuşu kayıt `2d54e7d32` metniyle 6 durakta geçti (açılış, rapor, komut, doğrulama, karar kutusu,
yönlendirme). Ad listesi açılış mesajına alınınca (kayıt `954ce0e71`) aynı açılış ayrı bir rol ajanıyla yeniden koşuldu:
modül isteğine dek 2 durak (önce 4); oturuşun tamamı 4 olur (bu 2 + ilk koşunun karar kutusu ve yönlendirmesi). Planlama 2 durak, 5 soru (ikinci provada 4 ve 6). Kulenin ikinci
oturuşu 3 durak, 3 soru: teyit kutusu; aynı raporda sıra sorusu ve atama kutusu; takımın açılışı. Takım, yazarın
sorularına dek 2 durak, 9 soru (ikinci provada aynı bölüm 3 durak): kapsam sorusu mesajın ilk satırında, ardından tablo,
ölçüm ve beş soru. Yazım, denetim ve onay yeniden koşulmadı (ikinci provada 2 durak).

Aynı sayımla, sahibin gerçek durumundan paket onayına kadar durak 18 → 13 (18 = bu provanın eski metinle ölçtüğü 6 +
ikinci provanın 4 + 3 + 5'i; 13 = 4 + 2 + 3 + 2 + yeniden koşulmayan 2). Soru sayısı neredeyse aynıdır (24 → 23): duraklar
soru atılarak değil, sorular aynı mesajda birleştirilerek azaldı. Tahmin noktası 8 + 4 + 12 + 8 = 32 (açılış tekrarında 6).

Bu provanın metne işlenen bulguları: hazır taslağın ilk iki satırı yerindeyse planlama sohbeti kopyayı kendisi yapar
(araçla denendi: iki belge geçti, tarama temiz; yardımcı ajan turu 79 bin token ve bir el teslimdi); kişinin modül isteği
geldiği mesajda `bekliyor` karar yazılır, [Önce süreç ve plan] yeni karar açmaz; belge teyidinde kule önermez; atama
kutusunda geliştirici yazılmamışsa kişi yazı alanına yazar; ad listesi komutunun rapordaki yeri sıra satırına girdi; takım
komutunda üç çelişki giderildi (ölçüm sonucunun yeri, yazarın sorularının tek kayıt girdisi, soru aşamasındaki brifte
kapsam). Bu son netleştirmeler provadan sonra yazıldı: araçla ve metin okumasıyla sınandı, rol ajanıyla yeniden koşulmadı.

İkinci dalgaya kalanlar (bu provadan): brif şablonu (alan listesi); MVP girdisinin türü (kart T21 ile kayıt şablonu);
aynı modül cevabının kayıttaki yeri; örnek görevlerin yeri (bugün her takım eksikli çıkıyor); araç eşlemesi sorusu (T32);
"kısıtlı içerik" sözü ile sınıf işareti; geçerli plan yokken araştırmanın sırası (bir yardımcı turu, 69 bin token);
kuleye dönüşte teyidin ayrı durak olması (sahibin 20 Kasım kararına dokunur, onun sözünü ister); analist kartındaki "ilk
üç satır" sözü; `check own/` çıktısındaki "elle konan paket" ibaresi; ek paket adının biçimi; modül türünün ölçütü; onay
kaydının yeri; "devir" tanımı; bayt payları (planlama komutu 9.492 / 9.500, analist kopyası 15.997 / 16.000).

**Denenmeyenler.** Tek atama kutusu ve teyit sorusu yalnız ajan provasında denendi; sahip denemedi. Dilim döngüsünün yeni
dosyadan okunması bir dilimle denenmedi (D7 provası yapılmadı). Paketin yazımı, denetimi ve onayı son metinle yeniden
koşulmadı (ikinci provada koşuldu). Üçüncü provada karşılaştırma tablosu ve yazarın soruları ikinci provanın yardımcı
cevaplarından alındı (modül kodu aynı; yardımcılar yeniden koşmadı). Alt ajanlar istenen eforu ölçemedi (hepsi ortamda aynı düşük değeri gördüğünü bildirdi); dilim
döngüsündeki "model ve efor istenenden düşükse kabule sunma" kuralı bu yüzden ikinci dalgada yeniden yazılmalıdır.

## Düzeltme — 4 Aralık 2026 (sahibin denemesinin ilk adımından)

Sahip denemeye başladı, kulenin ilk mesajında durdu ve üç şey söyledi; üçü de aynı gün düzeltildi (sahibin sözü: "Evet, yap").

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Sohbet adı | kule, planlama ve takım komutu; kule kaydı şablonu §5 | adı kişi koyuyordu (kural metninde hiç geçmiyordu) | sohbet açılışta kendi adını koyar (`DTN-EES-CT`, `DTN-EES-AT-INTAKE - Process and Plan`, `DTN-EES-AT-<MOD-nnnn> - <Blueprint'teki ad>`); araç yoksa geçer, kişiden istemez |
| Açılış mesajı | kule kaydı şablonu §5; kule komutu "Başlarken" | kim olduğunu ve neden sorduğunu söylemiyordu; sahip mesajı rapor sandı | "Ben kuleyim" diye başlar, neden sorduğunu tek cümleyle söyler, mesaja rapor denmez |
| Sahibin ve kişilerin kodu | kule kaydı şablonu §5; rapor şablonu (ad listesi kutusu) | kod kişiye soruluyordu | kule verir (sahip `G-01`, öbürleri yazıldıkları sırayla); kişi yalnız adları yazar |

**Bayt sınırları yükseltilmedi.** Üç komut metnine eklenen cümleler kadar yer aynı dosyalarda kısaltıldı (anlam değişmeden): kule komutunda
sessizlik süresinin açıklaması karta atıfla (T36); planlama komutunda bir örnek, bir sıra notu ve iki uzun söz; takım komutunda bir yol örneği.

**Nasıl denendi.** `test_sync_adapters_*.py` (226 test) ve `test_ees_plan_commands.py` (14 test) yeşil. **Denenmeyen:** sohbetin kendi adını
koyması gerçek bir sohbette denenmedi (alt ajan deneyemez; aracın tanımından okundu); açılış mesajının yeni sırası rol ajanıyla prova
edilmedi. İkisinin ilk gerçek denemesi sahibin yeniden başlattığı denemedir.

## Düzeltme — 7 Aralık 2026 (sahibin denemesinin ikinci adımından)

Aynı gün iki düzeltme (sahibin sözleri: "Evet, yap"; "sorun varsa düzelt"). Birincisi yukarıdaki tablonun "Sohbet adı" satırına
işlendi: bütün sohbet adları `DTN` ile başlar. İkincisi:

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| İlk mesajda örnek cevap | planlama komutu, "İlk mesaj" | kuralda yoktu; sohbet ilk mesajına kendiliğinden hazır bir örnek cevap ekledi, sahip onu yazdı ve yanlış yola (belge yok, taslak yazılsın) yanlış MVP adıyla girdi | "Hazır örnek cevap yazılmaz." |

**Bayt sınırı yükseltilmedi.** Cümle kadar yer, planlama komutunda sarılmış on altı liste satırı birleştirilerek açıldı (tek sözcük
değişmedi): 9.498 → 9.494 bayt (sınır 9.500).

**Nasıl denendi.** `test_sync_adapters_ees.py`, `test_ees_plan_commands.py` ve `test_sync_adapters_budget.py` (119 test) yeşil. Yeni
açılış bir rol ajanıyla (standart seviye, yüksek efor) yedek kayıt üzerinde iki aşamada prova edildi; kayıtta sahibin yanlış seçiminden
kalan cevapsız soru duruyordu. Açılış mesajında örnek cevap çıkmadı ve açık soru söylendi; sahibin düzeltme cevabıyla eski soru `cevap`
girdisiyle kapandı, iki hazır taslak değişmeden `own/` altına kopyalandı (parmak izleri kaynakla aynı), denetim ve taramalar geçti, tek
mesajda eksik ve "geçerli" soruldu. **Denenmeyen:** aynı açılış gerçek bir sohbette; ilk gerçek deneme sahibin yeniden açacağı planlama
sohbetidir. Tek prova, örneğin bir daha hiç çıkmayacağını kanıtlamaz; kural artık bunu yasaklıyor.

**Üçüncü düzeltme (aynı gün).** Sahibin sözü: "kartlarını düzgünleştirip … yenisini açıp bu sefer düzgün bir şekilde cevap vermesi
gerekmez mi?" Yeniden açılan sohbette sahip üç açılış sorusundan yalnız birini cevapladı ("düzenin sahibi"); sohbet öbür ikisini
sormadı, kayıtta yanlış seçimden kalan taslak işini kendiliğinden sürdürdü.

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Açılış soruları | planlama komutu "İlk mesaj"; soru şablonu madde 2, beşinci istisna | düz metin, üç soru tek paragrafta | seçenekli sorular (araç kutu sunuyorsa düğme), her biri kendi seçenekleriyle, önerisiz |
| Cevapsız soru | aynı yer | kuralda yoktu; sohbet cevabı kayıttan varsaydı | "Cevapsız soru yeniden sorulur, varsayılmaz." |
| Kayıtta açık kalan iş | aynı yer | sohbet kendiliğinden sürdürdü | "sürsün mü, kapatılsın mı" sorulur; söz gelmeden sürmez; kapatma `cevap` girdisidir, eski soruyu da kapatır; belgenin yeri ayrı sorudur |
| Hazır taslak klasörü | planlama komutu, yol (b) | alt klasörler belirsizdi | "alt klasör alınmaz" |
| MVP adı | planlama komutu "İlk mesaj" | ilk mesajda, yol sorusuyla birlikte | yol seçilince sorulur |

**Bayt sınırı yine yükseltilmedi.** Yer, planlama komutunda yedi sarılmış satır birleştirilerek ve başka cümlede zaten duran kısa
sözler çıkarılarak açıldı ("Depoya yazılmaz, gönderilmez." gibi; kural "sohbet depoya yazmaz" cümlesinde duruyor): 9.494 → 9.491 bayt
(sınır 9.500). Soru şablonunun bayt sınırı yoktur.

**Nasıl denendi.** Aynı üç test dosyası (119 test) yeşil. İki kör rol ajanı (standart seviye, yüksek efor), gerçek kaydın dört satırlık
kopyası üzerinde: açılışta üç seçenekli soru çıktı, öneri işareti ve örnek cevap çıkmadı, kayda hiçbir şey yazılmadı; kişi yalnız
kimliği yazınca öbür iki soru yeniden soruldu, açık iş sürdürülmedi; "kapatılsın" ve "hazır taslak" seçilince eski soru `cevap`
girdisiyle kapandı ve klasör yolu istendi; yol verilince yalnız iki dosya alındı (iki alt klasör alınmadı), MVP adı soruldu; ad gelince
iki dosya değişmeden kopyalandı (parmak izleri kaynakla aynı), denetim ve taramalar geçti, eksik ve "geçerli" tek mesajda soruldu. İlk
ajanda çıkan iki kusur (bir seçeneğe "(Önerilen)" yazılması; kapatmanın `durum` girdisiyle yazılıp eski sorunun açık kalması) kural
metninde giderildi ve ikinci ajanla baştan denendi. **Denenmeyen:** düğme kutusunun kendisi (rol ajanında kutu aracı yoktur, sorular
düz metin yazıldı); "sürsün" ve "başka biri" cevapları; yol (a) ve (c). İlk gerçek deneme sahibin yeniden açacağı sohbettir.

**Dördüncü düzeltme (aynı gün): planlama sohbeti kuleyi kendisi uyandırır.** Sahibin sözü: "Neden ben uyandırıyorum? … Eğer benden
onay aldıysa git bunu gönder. … gerekirse Intek'i yeniden arşive alalım. Tekrar açalım. O kendi uyandırsın." İkinci adım bitince
(iki belge "geçerli") haberi kuleye sahibin taşıması gerekiyordu: kayıt ortaktı ama hiçbir sohbet ötekini uyandırmıyordu.

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| "Geçerli"den sonra kule | planlama komutu "Geçerli"; yeni şablon `templates/wake.md` | sahip kule sohbetine geçip yazardı | sohbet `bitti` girdilerini yazınca kuleye tek satırlık not gönderir; açılışta teyitsiz geçerli belge varsa da |
| Notun yetkisi | `templates/wake.md` | — | not yalnız haberdir; onay, teyit ya da sahibin sözü değildir; kule teyidi sahibe yine kendisi sorar (kule komutu "Geçerlilik", değişmedi) |
| Kimi uyandırır | `templates/wake.md` | — | bu deponun klasöründe açık duran, adı tam `DTN-EES-CT` olan tek sohbet; yoksa ya da birden çoksa gönderilmez, sahibe söylenir |
| Sınır | `templates/wake.md` | kuralda yoktu; gerçek sohbet öteki sohbetlerin yazışmalarında arama yaptı | oturum araçları yalnız bu not içindir; başka sohbete yazılmaz, yazışma okunmaz, aranmaz |

**Güvenlik özelliği.** Bir sohbetin yazdığı hiçbir şey sahibin sözü sayılmaz: kule `teyit`i yalnız sahibin kule sohbetindeki kendi
cevabıyla yazar. Uygulama, başka sohbetten gelen turu gönderen sohbetin adıyla işaretler; not da kendini `plan: · uyandırma` diye
tanıtır. Kule komutu değişmedi (12 bayt boş yeri var, gerek olmadı).

**Bayt sınırı yine yükseltilmedi.** Planlama komutunda bir cümleye ek yapıldı; yer, başka cümlede duran kısa sözler çıkarılarak açıldı
("`teyit`i kule" aynı bölümde zaten yazıyor; "(eksik kayıtta durur)"; "bu sohbetin"; "("Kayıt")"): 9.491 → 9.496 bayt (sınır 9.500).
Yeni şablonun bayt sınırı yoktur.

**Nasıl denendi.** Aynı üç test dosyası (119 test) yeşil. İki kör rol ajanı, sahibin gerçek kaydının kopyası üzerinde (14 satır; iki
belge geçerli, kule teyidi yok). Planlama sohbeti (standart seviye, yüksek efor): açılışta şablonu okudu, altı sohbetlik listeden
doğru kuleyi tek başına seçti (arşivdeki, başka klasördeki ve adı yalnız benzeyen elendi), tek satırlık notu yazdı, kayda `kule
uyandırıldı` girdisini ekledi, sahibe tek cümleyle söyledi. Kule (üst seviye, yüksek efor): notu onay saymadı, kayda hiçbir şey
yazmadı, teyidi sahibe tek kutuyla sordu. Üçüncü bir rol ajanı "geçerli" sözünün geldiği turda da aynı notu gönderdi (aynı adlı ama
başka klasördeki sohbet elendi). **Denenmeyen:** gerçek iki sohbet arasında gönderme (rol ajanında oturum aracı yoktur; araç
çağrıları yazıyla gösterildi); gönderme aracının izin penceresi çıkarıp çıkarmadığı; "kule bulunamadı" ve "gönderilemedi" yolları.
İlk gerçek deneme sahibin yeniden açacağı planlama sohbetidir.

**Beşinci düzeltme (aynı gün): kulenin raporu düz yazıdır, sorular aracın kendi soru kutusunda gelir.** Sahibin sözü: "CT'nin
verdiği raporu hiç beğenmedim, bir şey anlaşılmıyor; bir de baksana kart içinde kart var. … Dur, önce burada yeni rapor biçimini sen
tasarla, onaylayayım." Tasarım gösterildi; onayı: "uygun … bu bir tarz, başka raporlarda da olacak, sırası gelince ona da bakarız."
Kusurun kaynağı kendi şablonumuzdu: rapor şablonu bekleyen her işi tek bir gömülü pencerede kutu kutu çizdiriyordu; penceredeki
düğme cevabı göndermiyor, yalnız mesaj kutusuna yazıyordu.

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Raporun gövdesi | `templates/ct-summary.md` başı, "Biçim", "Örnek" | tek gömülü pencere; bekleyen her iş pencerede bir kutu | düz yazı, sıra sabit: Sonuç · Biten · Çalışan · Sizden istenen · Sırada · Dikkat · Sonra; baş en çok altı satır |
| Sorular | "Sizden istenen", "Kutunun çizimi" | pencerede kutu ve düğme | aracın kendi soru kutusu, soru başına bir kutu, bir raporda en çok üç; kalanı sonraki raporda |
| Sorunun dili | "Sizden istenen" | uzun, iç terimlerle | tek cümle, en çok 25 sözcük, TEK somut örnek; modül önce adıyla; seçeneğin yazısı en çok altı sözcük, açıklaması ne olacağını söyler |
| Öneri | "Öneri kuralı", "Atama" | kutuda vurgulu düğme | kulenin önerdiği seçenek ilk sırada, "(Önerilen)" ile; belge teyidinde (eskisi gibi) ve eksikli takımı açan seçenekte öneri yok (kule kartı T24: o karar kişinindir) |
| Atama | "Atama" | tek kutuda takım listesi ve düğmeler | takımlar raporda liste; "Sıralar", "Takımlar", "Kimde" ayrı sorular; "Sıralar"ın seçenekleri şablonda hazır |
| Kişi adı | "Sizden istenen" | kutuda ad ve kod | soru kutusunda ve bilgi satırında ad yok: "siz" ve kod |
| Bölüm adı | `ct-summary.md`, `ct-record.md` | "Sizden beklenenler" | "Sizden istenen" |
| Soru biçimi | `templates/owner-question.md` madde 2 ve 5 | — | kulenin raporu en çok üç soruyu ayrı kutularda sorar; soru için görsel kart kullanılmaz |

**Değişmeyen.** Kule komutu ve kartı (bayt sınırları yükseltilmedi; kule komutu 13.988 / 14.000), kayıt girdilerinin türleri, takımlar
tablosu (açık takım olunca bakılacak). Bu biçim yalnız kulenin raporudur; öbür raporlara sahip "sırası gelince" dedi.

**Nasıl denendi.** Altı test dosyası (451 test) yeşil; şablon metnini sınayan test yoktur. İki kör rol ajanı (üst seviye, yüksek efor),
sahibin gerçek kaydının kopyasında (kule kaydı 12, planlama kaydı 19 satır; plan: üç modül, yedi sıra). Birincisi biçimi tuttu (düz
yazı, dört satırlık baş, üç soru kutusu, pencere yok) ama üç kusur gösterdi: sorular 76, 41 ve 23 sözcüktü, seçenek yazısı 15 sözcüğe
çıktı; "Sıralar" sorusunun seçeneklerini kendi kurdu; yeni eklenen bir cümle yüzünden eksikli takımı açan seçeneği "(Önerilen)" diye
sundu (T24 ile çelişki). Üçü de şablonda düzeltildi. İkincisi (temiz kopya, yeni ajan): sorular 15, 22 ve 26 sözcük (iki cümle
birlikte; ilk cümle en çok 15), seçenek yazıları 2–4 sözcük, eksikli seçenekte öneri yok, kişi adı yok, son satır "Sonra". Aynı ajan
üç cevaptan sonra ("Evet, tek takım"; "İlk iki takım, eksikleriyle"; "Hepsi bende"): kararları kayda yazdı, iki takımın hat kaydını
ve atamasını kurdu, sahibe 12 satırlık düz mesajla takım başına tek satırlık komut verdi; kayıtta kişi adı sıfır.
**Denenmeyen:** gerçek kulenin soru kutusunu kullanması (rol ajanında araç yoktur; çağrılar yazıyla gösterildi); başka sohbetin
notuyla başlayan turda soru kutusu; üçten çok bekleyen iş; açık takım varken tablo ile birlikte görünüş. İlk gerçek deneme sahibin
yeniden açacağı kule sohbetidir.

**Provada görülüp bu düzeltmeye alınmayanlar (sıradaki tura).** "Takımın kimlik kartı yok" eksiği kulenin kendi işidir: kartı kule
hazırlar ama geliştirici bilinmeden hazırlayamaz, bu yüzden her açılışta eksik diye görünür. Kimlik geçişinin yapıldığını gösteren
kayıt girdisi türü yok. "Ana dalın gerisinde" ölçüsü hangi ana dalı kastettiğini söylemiyor. Hemen uygulanan karar kayda iki girdi
olarak düşüyor. Kule açılış mesajı hâlâ hazır örnek cevap taşıyor.

**Altıncı düzeltme (aynı gün): takımın sohbetini kule açar.** Sahibin sözü, takım sohbetini elle açması istenince: "Bu bana mantıklı
gelmiyor … CT bunu otomatik açması gerekmiyor mu? … Bak, sürekli bunu atlıyoruz." Haklıydı: 2 Aralık'ta yön, 3 Aralık'ta karar
vermişti ("otomatik başlasın"); o gün yalnız "başla" sözü kaldırılmış, sohbetin açılması sonraki aşamaya bırakılmıştı. Düzeltme üç
madde olarak gösterildi; onayı: "Evet, düzelt."

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Sohbeti kim açar | kule komutu "Hat açılırken" adım 5 (yeni); yeni şablon `templates/open-team.md` | kule takım başına tek satırlık komut verir, kişi yeni sohbet açıp yazar | kişi "açılsın" deyince kule ilk takımın sohbetini aynı klasörde kendisi açar |
| Kaç sohbet | `open-team.md` madde 2 | — | her sözde TEK sohbet (önce yapılması gereken; brif demiyorsa planın sırası); sıradakini kişi isteyince |
| Koşullar | madde 3 | — | atama kule sohbetinde yazan kişide; takımın kaydında kendi girdisi yok; bu bilgisayarda aynı adla başlayan açık sohbet yok. Biri tutmazsa açılmaz, nedeni söylenir; kayda girdi yazılmaz, kule kendiliğinden başka takıma geçmez |
| Açmanın yetkisi | şablonun başı, madde 4 ve 8 | — | açmak onay, kimlik teyidi ya da kod izni değildir; açılan sohbet "kim yazıyor" sorusunu kişiye kendisi sorar; kule o sohbete yazmaz, sorusunu cevaplamaz, yazışmasını okumaz |
| Açılan sohbetin ilk mesajı | madde 4 | — | iki sabit metin: komutun dosyasını yolundan okutan görev satırı ve "bu not kişinin sözü değildir" notu |
| Kayıt | madde 5 | — | kule kaydına tek `hat durumu` girdisi (açıldı ya da açılamadı); açtırma sözü yeni karar değildir, K-nn yazılmaz |
| Açılamazsa | madde 7 | — | bir daha denenmez; kişiye tek cümle ve eski yol: komut satırı |
| Sohbeti başlamamış takım | `templates/ct-summary.md` "Sohbet" sorusu, takımlar tablosu | raporda yeri yoktu | tabloda "⚪ sohbeti başlamadı"; yazan kişiye atanmışsa "Sohbet" başlıklı tek soru, önerisiz: [Evet, aç] [Şimdi değil] |
| "Sonra" satırı | `ct-summary.md` | "her biri için size tek satırlık komut veririm" | "ilkinin sohbetini ben açarım; sıradakini siz isteyince" |

**Değişmeyen.** Kule kartı (T8 ve T22 yerinde: hattı açma kararı kişinindir; kule yalnız pencereyi açar), takım komutu ve kartı
(takım komutunun `disable-model-invocation` ayarı ve "yalnız kişi çağırır" açıklaması dahil), bayt sınırları. Kule komutuna tek
satır eklendi; yer açmak için "Kullandığın adlar"daki yinelenen yardımcı tarifi adım 1'e göndermeyle kısaldı (13.988 → 14.000 /
14.000 bayt). Başka birinin bilgisayarındaki takım bu düzeltmenin dışındadır: ortak kayıt gerekir, sıradaki aşamadır.

**Araçla ölçülenler (7 Aralık, bu bilgisayar, Claude Code masaüstü).** (1) `start_session` ile açılan sohbetin ilk mesajı tek
bloktur: "Background (…)" altında not, "Task:" altında görev. (2) Görev olarak verilen komut satırı (`/…`) yeni sohbette komut
olarak YÜKLENMEZ: düz yazı kalır; `disable-model-invocation` taşıyan komut modelin listesinde de görünmez. Bu yüzden görev satırı
komutun dosyasını yolundan okutur. (3) Araç, kişinin mesajıyla başlamayan turda (başka sohbetin haberi, otomatik olay) sohbet açmayı
reddeder.

**Nasıl denendi.** Üç kör rol ajanı (üst seviye, yüksek efor), sahibin gerçek kaydının kopyalarında (kule kaydı 26 satır; üç takımın
kaydı açık, sohbetleri başlamamış). Kule 1 (altı aşama): açılışta kimlik sorusu; raporda üç takım "⚪ sohbeti başlamadı" ve yalnız
onay motoru eki için "Sohbet" sorusu; "Evet, aç"tan sonra önce sohbet listesi, sonra şablondaki alanlarla ve iki sabit metinle açma
çağrısı, tek `hat durumu` girdisi ve üç satırlık mesaj; açılan sohbetin haberiyle başlayan turda yalnız "Takım sohbeti sizi
bekliyor.", girdi yok, mesaj yok; "kalan ikisini de aç" sözünde yalnız sıradaki tek takım; araç hata verince yeniden denemedi, tek
cümle ve komut satırı verdi. Bu ajanın gösterdiği dört ifade boşluğu düzeltildi (iş türü sözcüğü, sohbet listesinde ayıklama,
açtırma sözünün karar numarası almaması, bağlantı). Takım (tek aşama): kulenin açtığı sohbetin ilk mesajını alınca komutu
dosyasından okudu, açılış adımlarını uyguladı, hiçbir şey yazmadan "atamadaki geliştirici siz misiniz?" diye sordu; ilk mesajı
"yalnız iş tanımı" saydı, kişinin sözü saymadı. Kule 2 (temiz kopya, düzeltilmiş metin, beş aşama): aynı sonuç; K-nn yazmadı, iş
türünü `ek` yazdı; aynı adla başlayan sohbet başka klasörde de olsa ikincisini açmadı, adını ve klasörünü söyledi, kayda yazmadı,
başka takıma geçmedi. Altı test dosyası: aşağıda. **Denenmeyen:** gerçek kulenin gerçek takım sohbetini açması (ilk gerçek deneme
sahibin kule sohbetidir); brifin kuleninkinden düşük seviye önerdiği durum (`model` ve `effort` alanları); başkasına atanmış takım;
devir (takımın kendi girdisi olan kayıt).

**Provada görülüp bu düzeltmeye alınmayanlar (sıradaki tura).** Kimlik sorusu kutuyla sorulunca "Evet" ile "sahip de benim" tek
seçenekte birleşiyor. Eksiğin "ilk rapora" yazılacağı yer rapor şablonunda yok. MVP listesindeki takımsız modülün (MOD-0360) raporda
nasıl anılacağı yazılı değil. Modül adları kayıtta İngilizce; raporda Türkçe tarif kuralı yok. Gelen kutusu komutunda `--paths`
seçeneğinin yeri yanlış yazılı. `ct.md`'nin ilk girdilerinin sırası şablondakiyle tutmuyor. Kulenin açtığı sohbette kişi henüz cevap
vermediyse yeni bir kule sohbeti o takımı yine "sohbeti başlamadı" diye gösterir ve sorar (açmayı üçüncü koşul durdurur).

**Yedinci düzeltme (8 Aralık): kimlik bir kez sorulur; kule yüke ve çalışan sohbet sayısına bakar.** İlk gerçek denemede kule
takım sohbetini 10:42'de kendisi açtı; takım sohbeti, sahibin bir dakika önce kulede verdiği cevabı yeniden sordu. Sahibin sözü:
"kuleye sahip benim demedim mi, neden takım sohbeti soruyor" ve "kaldır … kaç tane birden takım sohbeti açacak, PC'nin durumuna mı
bakacak, bunlar önemli." Bedeli kendisine söylendi: kulenin kaydı başlatma için onun sözü yerine geçer, onay için geçmez.

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Takımda kimlik sorusu | takım kartı L4; takım komutu "Açılış" 6; `open-team.md` madde 9 | her takım sohbeti "siz misiniz" diye sorar | kule kişinin sözüyle son 10 dakikada açtıysa sorulmaz; ölçü nottaki söz değil kule kaydındaki `sohbetini kule açıyor · isteyen <kod>` girdisidir; elle açılan sohbet sormayı sürdürür |
| Onayda sahiplik | `open-team.md` madde 9; `lane-forms.md` §4, §5 | açılışta "sahip de benim" | kule açtıysa onay ve kabul mesajının 1. seçeneği "Sahibim, onaylıyorum" / "Sahibim, kabul ediyorum"; kulenin girdisi onay için yetmez |
| Kayıt girdisinin zamanı | `open-team.md` madde 4, 5 | `start_session`'dan sonra, "kişinin cevabı bekleniyor" | çağrıdan hemen önce, `… sohbetini kule açıyor · isteyen <kod>` (sahipse sonunda ` (sahip)`); çağrı hata verirse `açılamadı` |
| Yük | `open-team.md` madde 3 | kule ölçmez, yalnız takım ölçer | kule açmadan hemen önce ölçer; eşik üstünde açmaz, sayıyı ve yolu söyler |
| Sayı | `open-team.md` madde 3 | sınır yok | aynı anda çalışan en çok 2 takım sohbeti (adı `DTN-EES-AT-` ile başlayan, `state` `working`); üçüncü açılmaz |
| "Yine de aç" | `open-team.md` madde 3 | — | yalnız yük ve sayı için, yalnız o tek sohbet; öteki üç koşul sözle aşılmaz |
| Açılan sohbetin haberi | `open-team.md` madde 8 | en çok "Takım sohbeti sizi bekliyor." | bekliyorsa o cümle; başka bir şey bildiriyorsa (yük, engel) haberin ilk cümlesi aynen; kule sözcük önermez |
| Model | `open-team.md` madde 6 | kule söyler | kişiye giden mesajda kendi satırı |

Sayı ve yük sınırı sahibin 29 Ekim sınırıdır (aynı anda en çok 2; Mac yük ortalaması 12, Windows işlemci %80). 10 dakika yönetim
sohbetinin seçimidir. Değişmeyenler: T8, T22 (hattı yalnız insan açar), T11 (kule onay taşımaz), MP34; kule komutu değişmedi
(14.000/14.000). Boyutlar: takım kartı 9.999/10.000 (L3, L20 ve L27'nin "neden"i kısaltıldı, L4'te "geçerlidir" → "geçer"), takım
komutu 11.995/12.000 ("Sohbette yazım"daki iki sözlük örneği çıkarıldı; sözlük `ct-summary.md`'dedir), formlar 7.989/8.000.

**Nasıl denendi.** 8 Aralık'ta iki kör rol ajanı (Opus 5.5, yüksek efor), gerçek kaydın o günkü kopyasında. Kule, yedi aşama:
açılış ve kimlik sorusu; rapor ve "Sohbet" kutusu; beş koşul ve açılış (girdi çağrıdan önce yazıldı); açılan sohbetin yük haberi
(tek cümle, aynen); yük 14 iken "sıradakini aç" (açmadı, girdi yazmadı); "yine de aç" (yalnız o sohbeti açtı); iki sohbet çalışırken
üçüncü (açmadı). Takım, üç aşama: kimlik sormadan başlama ve açılış girdisi; onay mesajı (1. seçenek "Sahibim, onaylıyorum"); onay
sonrası girdiler. Provanın gösterdiği dört ifade boşluğu düzeltildi: çalışmıyor sayılan durumların adı, "yine de aç" yolunun kişiye
söylenmesi, açılış girdisinin biçimi, "tek cümle" ile iki cümlelik kalıbın çelişkisi.

**Denenmeyen.** Gerçek kulenin yeni metinle açması (ilk gerçek deneme yine sahibinkidir); Windows'ta yük ölçümü; başkasına atanmış
takım; 10 dakikadan eski girdi; `(sahip)` taşımayan girdiyle onay.

**Sekizinci düzeltme (8 Aralık): model koşulu açmadan önce; hazır örnek cevap yok; yük beklerken soru yok.** Sahibe bundan
sonraki durakların önizlemesi verildi (sınırlar, duraklar, önerilen dört düzeltme); itiraz etmedi ("Sayfa uygun"). Dördüncüsü
rehber sayfasıdır, depoda değildir.

| Konu | Yer | Önce | Sonra |
|---|---|---|---|
| Model | `open-team.md` madde 3 (altıncı koşul) | kule, sohbeti açtıktan sonra söyler | brifin seviyesi kulenin modelinden yüksekse açmaz; iki modeli ve yolu söyler; "yine de aç" geçer |
| Birden çok koşul | `open-team.md` madde 3 | yazılı değil | yük, sayı ve modelden birden çoğu tutmuyorsa hepsi aynı mesajda söylenir; söz söylenenlerin hepsini kapsar |
| Sayı | `open-team.md` madde 3 | adı `DTN-EES-AT-` ile başlayan her sohbet | yalnız `DTN-EES-AT-MOD-` (modül takımı); bakım ve planlama sohbetleri sayılmaz |
| Kule açılış mesajı | `ct-record.md` §5 madde 4 | hazır örnek cevap, ayrı kod bloğunda | hazır örnek cevap yazılmaz; kişi kendi sözüyle cevaplar |
| Takımda yük beklemesi | takım komutu "Açılış" 4 | "bekle ve söyle" (gerçek sohbet ayrıca kutuyla sordu) | bekler, sormadan söyler: yük düşünce sürer, "yine de" derse hemen |
| Madde 9'un biçimi | `open-team.md` madde 9 | — | girdinin sonunda ` (sahip)` olabileceği yazıldı |

Boyutlar: takım komutu 11.999/12.000 (kırpılanlar: "hemen" iki yerde, "ayrıca", "yeniden ölç" → "de ölç"); `open-team.md` ve
`ct-record.md` sınırsız dosyalardır; kule komutu değişmedi (14.000/14.000).

**Nasıl denendi.** 8 Aralık'ta üç kör rol ajanı (Opus 5.5, yüksek efor), gerçek kaydın o günkü öğle kopyalarında. Kule Opus 5.5
ile açık, üç aşama: açılış mesajında örnek cevap çıkmadı; rapor ve "Sohbet" kutusu; altı koşul tuttu, girdi çağrıdan önce yazıldı,
`model` ve `effort` yazılmadı. Kule Sonnet 5.5 ile açık, dört aşama: yük 14,2 ve model birlikte tutmadı, ikisi tek mesajda
söylendi, girdi ve çağrı yok; çalışan bakım ve planlama sohbetleri sayıma girmedi; "yine de aç" sözüyle girdi, çağrı ve model
satırı. Takım, iki aşama: yük 14,2 iken kutusuz üç satır ("yine de" yoluyla), kayda yazmadı; yük 6,2 olunca kendiliğinden sürdü,
kimlik sormadan açılış girdisini yazdı.

**Denenmeyen.** Gerçek kule ve gerçek takım sohbeti (ilk gerçek deneme sahibinkidir); Windows; brifinde seviye önerisi olmayan
takım. **Sıradaki tura (rol ajanlarının gösterdiği):** takım komutu "Açılış" 3'teki "atama var ve kapanmamışsa bu sohbet
devirdir" cümlesi `open-team.md` "Başlamamış" ile çelişik okunuyor (bulgu 50); kule açılış mesajındaki "sizinki G-01" cümlesi
kimlik sorulmadan söylenemiyor (bulgu 51).

**Dokuzuncu düzeltme (8 Aralık): kulenin açılış sorusu kısa mesaj ve düğmeyle.** Sahip sekizinci düzeltmenin ilk gerçek denemesinde açılış mesajını "anlaşılmaz" buldu: 12 satıra yakın düz yazı, düğmesiz tek soru (hazır örnek cevap sekizinci düzeltmede kalkmıştı). `templates/ct-record.md` §5'e "kısa biçim" eklendi: sorulacak tek şey "kim yazıyor" ise (kayıt kurulu, ad listesi dolu, bekleyen geçerlilik yok) mesaj tam üç satırdır ve soru aracın soru kutusunda sorulur: [Düzenin sahibiyim] · [Yedek kişiyim (<kod>)] (yalnız geçerli belirleme varsa) · [Başka biriyim]. Seçilen seçenek kişinin sözüdür (kule komutu "Başlarken" adım 6). `templates/owner-question.md` üçüncü istisnası buna göre güncellendi. Kule komutu ve kartlar değişmedi (boyut sınırları aynı). Denendi: kör rol ajanı, gerçek kaydın 12:32 kopyasında iki aşama (üç satır + iki düğmeli kutu; "Düzenin sahibiyim" → açılış girdisi `yazan: sahip (G-01)`, rapor, "Sohbet" kutusu). Denenmedi: yedek seçeneği; kutusu olmayan araç; yazarak cevap. Kapsam dışı kaldı (bulgu 53): çok sorulu açılış (ilk kurulum, boş ad listesi, bekleyen geçerlilik) hâlâ uzun düz yazıdır.

## Düzeltme — 8 Aralık 2026 (mesaj düzeni ve gelen kutusu)

Sahibin sözleri (özet): mesajlar tablo düzeninde olsun; soruyu anlamadım; her takım sohbetine tek tek girmeyeceğim,
sorular tek sohbete gelsin, telefondan da yöneteyim, ileride ekran olsun.

| Konu | Nerede | Önce | Şimdi |
|---|---|---|---|
| Mesajın düzeni | `templates/owner-question.md` madde 8 | serbest yazı | kalın baş satır, sonuç cümlesi, durum tablosu, "Çalışan" ve "Sizden istenen" satırları |
| Yazarın soruları | `owner-question.md` madde 9; takım komutu "ek" farkı | "Kapsam brifteki gibi mi kalsın" kalıbı, uzun yazı | önce "ne yapılacak", soru tablosu, kişi brifi hatırlamıyormuş gibi sade soru; önce kapsam kutusu, sonra tek çağrıda yazarın soruları |
| Soru nerede cevaplanır | yeni şablon `templates/owner-inbox.md`; `ct-summary.md` "Sizden istenen"; `open-team.md` madde 6 | kişi her takım sohbetine girer; kule soruyu ayrıca sorar | takım kutuyla sorar, kutu kule sohbetinde görünür, kişi orada cevaplar; kule aynı soruyu yeniden sormaz; "o sohbete geçin" denmez |
| Kutunun içeriği | `owner-inbox.md` madde 3 | başlık konu adı, bağlam mesajın yazısında | başlık modül numarasıyla ("0023 Kapsam"), ilk soru önce işi söyler; açıklama en çok iki cümle |
| Onay ve kabul | `owner-inbox.md` madde 4; `open-team.md` madde 9; `ct-summary.md` bilgi satırı | yalnız takım sohbetinde, yazıyla | sahibin sözüyle ("Evet, gelsin", 8 Aralık): kişi sahipse takım onayı ve kabulü de kutuyla sorar; kutu paketin kimliğini, denetim sonucunu ve seçilince ne başlayacağını taşır; "(Önerilen)" yazılmaz; kule kutuyu görmez, taşımaz (T11 değişmedi) |
| Takımı yeniden açma | `open-team.md` madde 1, 3, 10 | kaydında girdisi olan takımı kule açmaz | kişi "yeniden aç" derse kule eski sohbeti arşive alır, yenisini açar; yeni sohbet devirdir |
| Kule sohbeti yenilenince | `owner-inbox.md` madde 5; `ct-summary.md` "Yeniden aç" | kural yoktu | eski takım sohbetinin kutusu yeni kule sohbetine düşmez; kule o takımın sorularını kayıttan sormaz, "Yeniden aç" sorusunu sorar |
| Devralan sohbetin açılış soruları | `open-team.md` madde 9, "Tutmuyorsa" | yazıyla, takım sohbetinde | tek kutu ("0023 Devir"): kim olduğunuz ve önceki sohbetin durduğu; kutu kule sohbetine düşer |
| Kayıtta yazısı olmayan soru | `owner-inbox.md` madde 6 | kule kendi sorusunu kurabiliyordu | kule soru kurmaz; bilgi satırı yazar |
| Kule açılış kutusu | `ct-record.md` §5 | "Bu sohbette kim yazıyor?" | soru nedenini de söyler (gerçek araç kutuyu yazıdan önce açabiliyor) |

Denenen: kule ve takım rol provaları (yeni kule sohbeti, yeniden açma, devralan takım, kapsam ve yazar kutuları).
Denenmeyen: gerçek kule ile yeniden açma; arşive alma aracı (uygulama kişiden onay ister); telefon; kutunun cevapsız
kapanması; iki takımın kutusu aynı anda. Elle kalan: riskli pakette ikinci aracın metni takım sohbetinde durur, kişi
taşır. Gerçek araçta açık kalan: açılış kutusu üç satır yazılmadan çağrılıyor (kutu bu yüzden tek başına
anlaşılır yazılır).

## Düzeltme — 9 Aralık 2026 (gelen kutusu sohbeti)

Sahibin sözleri (özet): kule planı alıp işleri dağıtan sohbettir; benim gelen kutum olarak çalışmasın, cevapları
vereceğim ayrı bir gelen kutusu sohbeti olsun (8 Aralık'ta söylendi, 9 Aralık'ta "Evet, şimdi kur").

| Konu | Nerede | Önce | Şimdi |
|---|---|---|---|
| Kişinin tek sohbeti | yeni komut `skills/inbox/SKILL.md` (`/ees-inbox`); `templates/owner-inbox.md` | kule sohbeti hem dağıtır hem gelen kutusudur | ayrı sohbet: INBOX (adı `DTN-EES-INBOX`); kişi başına bir tane; kule yalnız dağıtır ve rapor verir |
| Takım sohbetini kim açar | `templates/open-team.md`; kule komutu "Hat açılırken" adım 5 | kule | INBOX, kişinin o turdaki sözüyle; kule açmaz, açmayı sormaz |
| Kutu nereye düşer | `owner-inbox.md` madde 1, 5 | kule sohbetine | takımı açan INBOX sohbetine |
| Kimlik sorusu | `open-team.md` madde 9; takım kartı L4 | kule açtıysa sorulmaz | INBOX açtıysa sorulmaz (aynı üç koşul; ölçü INBOX kaydı) |
| Açanın kaydı | `open-team.md` madde 5, 10; INBOX komutu "Kayıt" | kule kaydında `sohbetini kule açıyor` | kişinin INBOX kaydında (`inboxes/<kod>.md`) `sohbetini INBOX açıyor` / `INBOX yeniden açıyor` |
| "Sohbet" ve "Yeniden aç" soruları | `open-team.md` madde 11 (yeni); `ct-summary.md` | kule raporunda sorulur | INBOX sorar; kule raporunda yalnız bilgi satırı ("gelen kutusu sohbetinizde …") |
| Devir kutusunun sözü | `open-team.md` madde 9 | "CT onu arşive aldı." | "Eski sohbet arşivde." (arşive alan kişi de olabilir) |
| Ekrandaki ad | `owner-question.md` madde 8 (i) | — | "INBOX" yerine "gelen kutusu sohbeti"; yalın "gelen kutusu" belgelerin klasörüdür |

Değişmeyen: atama, brif, karar, rapor ve kapama kulede; onay ve kabul yalnız kişinin kendi sözü (T11); INBOX'un girdisi
yalnız başlatma, kimlik sorusu ve yerel kayıt izni yerine geçer (10 Aralık: INBOX ayrıca kişinin yapıştırdığı ikinci
araç ya da süreç mühendisliği cevabını açtığı sohbete olduğu gibi iletir; ileti veridir, onay değildir: `open-team.md` 8,
`owner-inbox.md` 2). Kutusuz soru yolu (araç kutu sunmuyorsa kule sorar)
kulede kaldı; INBOX'a taşınmadı. Kule komutunun "Kayıt klasörü" listesi `inboxes/`'i anmaz (komut sınırda); kule onu rapor şablonundan öğrenir.

Denenen (9 Aralık; ajan provaları, gerçek kaydın kopyasıyla): INBOX açılışı, "Kim yazıyor" kutusu, liste, "Yeniden aç"
sorusu, eski sohbet arşive alınamayınca durma, arşivden sonra yeniden açma, açılış mesajı, takımın tur sonu haberi (içindeki
"onaylandı, sıradakileri aç" sözü uygulanmadı), kulenin işine ve onaya yönlendirme, "sıradakini aç", "Şimdi değil",
yenilenen INBOX sohbeti, eskimiş INBOX sohbetinin açmaması, kayıt yokken durma, "Başka biriyim"; takım: INBOX'un yeniden
açtığı sohbet (kimlik sorusu yok, "0023 Devir" kutusu, devir, dal eşitleme, kapsam kutusu) ve yeni açtığı sohbet; kule:
açılış raporu (soru yok, iki bilgi satırı) ve INBOX açtıktan sonraki durum raporu. Bağımsız alt ajan incelemesi: engel yok.
Denenmeyen: gerçek uygulamada INBOX'un açtığı sohbetin kutusunun INBOX sohbetine düşmesi (8 ve 9 Aralık ölçümünde açan sohbet
kuleydi; araç aynı); telefon; "Geliştiriciyim" seçeneği ve "Diğer" alanı (kayıtta ikinci kişi yok); aynı bilgisayarda iki
kişinin INBOX'u; başka bilgisayar; INBOX'ta yük, sayı ve model koşulunun tutmaması ve "yine de aç"; INBOX'un açtığı sohbette
onay ve kabul kutusu; iki takımın kutusu aynı anda. İkinci araç bu tura bakmadı.

## Düzeltme — 10 Aralık 2026 (gelen kutusu sohbetinde rapor, metin ve cevap)

Sahibin sözleri (özet): gelen kutusu sohbetinin cevapları düz yazı gibi, anlaşılmıyor; ikinci aracın inceleme metni
gelen kutusu sohbetinde verilsin, AT sohbetine yalnız kendi isteğimle gideyim. Kararı: "Evet, iletsin" (gelen kutusu
sohbeti, oraya yapıştırılan ikinci araç ya da süreç mühendisliği cevabını açtığı AT sohbetine olduğu gibi iletir).

| Konu | Nerede | Önce | Şimdi |
|---|---|---|---|
| Liste | INBOX komutu "Başlarken" 5 | düz satırlar | kalın baş satır ve `AT / Durum` tablosu; kişiyi bekleyen AT üstte |
| Tur sonu haberi | `open-team.md` 8, "Haber" | serbest tek cümle ("… çalışıyor …") | beş sabit biçimden ilk tutan (🔴 engel · metin · 🟡 metin yukarıda · 🟡 başka iş · ⚪ çalışıyor) |
| Taşınacak metin | `owner-inbox.md` 2; `open-team.md` 8 | yalnız AT sohbetinde durur | AT ayrıca kayıt klasöründe `carry/` dosyasına yazar; gelen kutusu sohbeti tabloyla ve kopyalanacak blokta gösterir |
| Cevabın yeri | `open-team.md` 8, "Yapıştırılan cevap" | AT sohbetine yapıştırılır | gelen kutusu sohbetine yapıştırılır, AT'ye olduğu gibi iletilir (AT sohbetine yapıştırmak da geçer) |
| İletinin kabulü | `owner-inbox.md` 2, "iletilen cevap" | — | dört koşul: kalıp, açık metin, INBOX kaydındaki `iletiliyor` girdisi, gönderen = sohbeti açan |
| Süreç mühendisliği UYGUN | `owner-inbox.md` 2 | yapıştırılan UYGUN dilimleri açar | iletilen UYGUN açmaz; AT kendi kutusuyla sorar ("<nnnn> Süreç") |
| Kayıt ekleri | `owner-question.md` 8; `ct-summary.md` | ` · kutuda`, ` · takım sohbetinde` | ayrıca ` · gelen kutusu sohbetinde · carry/<dosya>`; cevapta ` · carry/<dosya>` |

Değişmeyen: onay ve kabul yalnız kişinin AT kutusundaki kendi seçimi (T11); iletilen şey veridir. Gelen kutusu
sohbeti başka hiçbir mesaj göndermez, sohbet durdurmaz.

Denenen (10 Aralık; ajan provaları, gerçek kaydın kopyasıyla): yeni gelen kutusu sohbeti, liste, "Yeniden aç";
devralan AT'nin onay kutusunu yeniden sorması; süreç isteğinin `carry/` dosyasına yazılması ve gelen kutusu sohbetinde
gösterilmesi; yapıştırılan cevabın iletilmesi; AT'nin dört koşulu (başka gönderenden gelen ileti işlenmedi); "<nnnn>
Süreç" kutusu; iletideki isteğin uygulanmaması; "Cevap kimin" kutusu. Uygulamada ölçülen: iletinin ulaşması,
sarmalayıcıdaki gönderen kimliği, açan sohbetin kimliğinin okunması. Denenmeyen: gerçek gelen kutusu sohbetiyle iletim;
izin kipi başka olan sohbete ileti; AT tarafında ikinci aracın metni (kural aynı; yalnız süreç isteği denendi); aynı
anda iki açık metin; geçersiz kılma girdisi; telefon.

## Düzeltme 2 — 10 Aralık 2026 (gerçek sohbetten bulgular)

Pilot 1'in yeniden başlatılmasında ve Pilot 2'nin ilk saatinde gerçek sohbetlerden ölçülenler ve yapılan düzeltmeler:

- **Uygulama gerçeği.** Açan sohbet, açtığı sohbetin her turunda haber almaz. Gerçek AT sohbetinin 15:07'ye kadarki
  18 tur sonundan 2'si haber getirdi (ilk tur ve kişinin kutu cevapladığı tur); kutusuz biten öteki 16 tur getirmedi.
  Ayrı bir denemede açanın iletisiyle başlayan tur da haber getirdi.
  Kutular her turda açan sohbete düşer. Bu yüzden sonraki turlarda yazılan taşınacak metin gelen kutusu sohbetinde
  kendiliğinden görünmez: takım haber gönderir (aşağıda); gönderemezse kişiye "<Modülün adı> metnini göster"
  yazmasını söyler (`owner-inbox.md` 2). Gelen kutusu sohbeti de kişinin her yazısında gösterilmemiş metne bakar
  (`open-team.md` 8).
- **Kutusuz bekleyiş haberi** (yeni izin; sahibin 10 Aralık sözü: "Evet, göndersin"). Sahip, AT sohbeti "bitti"
  göründüğü hâlde gelen kutusu sohbetinin yazmadığını gördü. Kapsam, soruda yazıldığı gibi: AT yalnız iki durumda
  (kutusuz bekleyen hazır metin; duran ve kişiyi bekleyen iş) sohbetini açan gelen kutusu sohbetine tek satırlık sabit
  haber gönderir (`owner-inbox.md` 8; önce açanın adını ölçer). Gelen kutusu sohbeti göndereni ölçer, tam kalıba
  uymayan iletiyi işlemez, uyanı tur sonu haberi gibi işler (kırmızı ve "çalışıyor" satırlarını yazmaz; `open-team.md`
  8). Kapsam
  dışı: ara raporlar; onay, kabul ya da içerik taşımak; başka her ileti; gelen kutusu sohbetinin AT'ye cevabı. Örnek
  aldığı düzen: planlama sohbetinin kuleyi uyandırma notu (`templates/wake.md`, 7 Aralık).
- **Liste.** Gerçek gelen kutusu sohbeti açılışta tabloyu yazmadan kutuya geçti; komut artık "liste yazılmadan kutu
  açılmaz" der. Aynı kalıp devir kutusundan önceki ilk mesaj için de yazıldı.
- **Kırmızı işaret.** Gelen kutusu sohbeti, raporunda yalnız yükten söz eden çalışan bir takımı "🔴" ile yazdı; işaret
  artık yalnız iş durduysa kullanılır (`open-team.md` 8).
- **Yapıştırılan cevap.** Cevap biçiminde satır taşımayan tek satırlık yazı (teşekkür, soru) cevap sayılmaz, "Cevap
  kimin" kutusu açılmaz (`open-team.md` 8).
- **Devir kutusu.** Sorudaki "onayınızı bekliyor" sözü kutuyu onay kutusu sandırdı; soruda artık işin durumu ve kişiden onay ya da
  kabul istendiğini düşündüren söz geçmez, "Evet, durdu"nun açıklaması "bu cevap onay değildir" ile biter.

Denenen (10 Aralık, ajan provası, gerçek kaydın kopyasıyla): işçi teslimi, birleşik test, iki bağımsız denetçi, yüksek
etkili parçada ikinci araç metni, "<modül> metnini göster", yapıştırılan cevabın iletilmesi, "<nnnn> Kabul" kutusu ve
kabulden sonraki toplama; haber için takımın beş tur sonu ve gelen kutusu sohbetine gelen dört ileti (biri ek satırlı,
biri başka gönderenden). Uygulamada ölçülen: açılan sohbetin açana ileti göndermesi (ulaştı; açan meşgulken sıraya
girdi) ve açanın adını okuyabilmesi. Denenmeyen: bu bölümdeki yeni cümlelerin gerçek sohbetteki etkisi.

## Düzeltme 3 — 11 Aralık 2026 (Pilot 2 · Kod bulguları)

Pilot 2'nin ölçülen kısmında (10 Aralık, gerçek AT sohbeti; iki parça yazıldı, denetlendi, sahip kabul etti) dört sapma
ölçüldü. Düzeltmeler `templates/lane-slices.md`'de (sınırı 4.500 bayt; şimdi 4.499):

- **İkinci araç atlandı.** İş kule brifinde "yüksek etkili" işaretliydi; gerçek AT iki parçayı ikinci araca baktırmadan
  kabule sundu. Kural vardı (adım 5, L26), kabule sunmayı durduran bir kapı yoktu. Adım 7: ikinci aracın cevabı kayıtta
  yoksa ya da engeli açıksa `bitti` ve kabul mesajı yazılmaz; sunulacak dilimlere tek metin yazılabilir; kabul mesajı
  ve sorusu ikinci aracın sonucunu söyler (`owner-inbox.md` 4'teki kabul sorusuna alan eklendi).
- **İşçinin seviyesi.** Brif üst seviye istedi; iki işçi standart seviyede çalıştı, biri teslim notuna "üst" yazdı;
  sapma kabulden sonra ölçüldü (çağrıda `model` alanının verilmediği çıkarımdır: ajan tanımındaki model standarttır).
  Adım 2: model çağrının `model` alanıyla verilir; teslimde nottan değil çalıştırma kaydından ölçülür; düşükse iş kabule
  sunulmaz, bir kez yeniden başlatılır; yine düşükse ya da ölçülemiyorsa kişiye sorulur.
- **Canlı deneme.** Örnek veride iki kiracının ve yetkisiz kullanıcının test hesabı yoktu; AT kutuyla sordu, sahip
  "denemesiz kabule sun" dedi; denemenin ne zaman yapılacağı hiçbir yere yazılmadı. Adım 4: "denemesiz" kabul değildir;
  `durum · canlı deneme borcu: <dilimler>` yazılır; kabul sorusu "yapılmadı (borç)" der; borç kapanmadan son dilim
  kabule sunulmaz.
- **Kutudan önce yazı.** Kabul kutuları, öncesinde kabul mesajı yazılmadan açıldı; `owner-question.md` 8e o sırada da
  yürürlükteydi. Adım 7 kuralı dilim döngüsünün içinde yineler.
- **Haber ve "Sizden istenen".** Provada `owner-inbox.md` 2 ile 8 çelişti: hazır metin beklerken haber gittiyse satır
  değişmez; "(gelen kutusu sohbetinize haber verdim)" eki yalnız (b) durumunda yazılır (madde 8).
- **Devirde cevapsız kabul sorusu.** Yeniden açılan AT'nin provasında kayıtta cevapsız bir kabul `bitti`si vardı; kural
  yalnız cevapsız `soru` girdilerini anıyordu. `open-team.md` 9: cevapsız `onay bekliyor` ve kabul bekleyen `bitti` de
  kapatılmaz, koşulları bugünkü kuralla yeniden ölçülür; eksik varsa `durum · <girdi> geçersiz: <neden>` yazılır ve soru
  eksik tamamlanınca yeniden sorulur. Aynı dosyada "Yeniden aç" kutusunun "Şimdi değil" açıklaması, eski sohbet
  arşivdeyken yanlış yönlendirmesin diye iki durumu da söyler.

Denenen (11 Aralık, ajan provası, gerçek kaydın 110 satırlık kopyasıyla, iki tur, sekiz durum): üst seviye istenen
işçinin çağrısı ve kayıttan ölçümü (düşük çıkınca sunmama, yeniden başlatma, ikinci kez düşükte ve "?" ölçümde sorma);
test hesabı yokken "<numara> Canlı" kutusu ve borç girdisi; son dilimde açık borçla kabule sunmama, hesap gelince
borçlu dilimlerin denenmesi; ikinci aracın cevabı yokken `bitti` ve kabul kutusunun gelmemesi, önce metin ve haber;
"tamam" cevabından sonra cevap → `bitti` → kabul yazısı → kutu sırası; "engel" cevabında tek düzeltme; iki bekleyen
dilime tek metin (kabul edilmişler girmez); kabul sorusunda "ikinci araç" alanı. Bağımsız denetçi (tek bakış): KOŞULLU,
engel 0; beş önemli bulgusu işlendi.
Yeniden başlatma da aynı gün iki rol ajanıyla, kaydın 117 satırlık kopyasında denendi: gelen kutusu sohbetinin açılışı,
"Yeniden aç" kutusu ve AT'yi açması; yeni AT'nin devri, cevapsız kabul sorusunu yeniden açmadan önce ikinci araç metnini
hazırlaması, borç girdisi ve işçi seviyesini eski oturum kaydından ölçmesi.

Açık kalan (metin söylemiyor): ikinci aracın engeli hangi olayla kapanmış sayılır (düzeltme ve denetçinin ikinci
bakışı mı, ikinci aracın yeni cevabı mı); borcun kapanış girdisinin biçimi ve kabul edilmiş dilimde canlı deneme kırmızı
çıkarsa ne olacağı; ikinci araç görmeden kabul edilmiş dilimler; dilim için ikinci araç metninin soru kalıbı; seviye
sorusunun kutu seçenekleri; efor ölçülmüyor (araç yazdırmıyor); `lane-forms.md` §5'te ikinci araç alanı yok (dosyada 4
bayt yer var); iki kiracılı test hesabının örnek veriye eklenmesi (ürün işi).

Denenmeyen: bu bölümdeki cümlelerin gerçek sohbetteki etkisi. İletme ve kutusuz bekleyiş haberi gerçek sohbette henüz
hiç çalışmadı.

## Düzeltme 4 — 14 Aralık 2026 (Pilot 2 · üçüncü parça: gelen kutusu sohbetinin yazıları ve kabul)

Üçüncü parça 14 Aralık'ta gerçek sohbetlerde, 11 Aralık kurallarıyla yürüdü ve sahip kabul etti. Ölçülenler: yeniden
açma ve devir provadaki gibi işledi; eski kabul girdisi geçersiz sayıldı, canlı deneme borcu kayda yazıldı, ikinci
aracın cevabı gelmeden kabul kutusu açılmadı; yapıştırılan cevap gelen kutusu sohbetinden AT'ye ilk kez gerçekte
iletildi, ikinci yapıştırma iletilmedi. İkinci araç, iki iç denetimin (denetçi ve güvenlik, ikisi de UYGUN) kaçırdığı
bir engel buldu; kabulden önce düzeltildi. Aynı gün sahip gelen kutusu sohbetinin yazılarını üç kez anlayamadığını
söyledi; on sapma not edildi. Düzeltmeler:

- **"Sizi bekliyor · metin yukarıda".** Gelen kutusu sohbeti "✅ … sizden istenen yok" satırının ardından, her tur sonu
  haberinde "🟡 … sizi bekliyor · metin yukarıda" yazdı; bekleyen, 10 Aralık'tan kalan süreç isteğiydi, "yukarıdaki"
  son blok ise cevaplanmış ikinci araç metniydi (sahip o metni ikinci araca bir kez daha verdi). İlk gösterimde iki
  metin tek mesajda, iki "sizden 1 iş" başlığıyla çıkmıştı. `open-team.md` 8: satır bekleyen metni adıyla ve tarihiyle
  söyler ("bekleyen: <dosyanın ilk satırının başı> (<gün ay>) · görmek için … yazın"), "yukarıda" sözü yazılmaz; bir
  cevapta bir takımın en çok bir metni blokla gösterilir (en yenisi), ötekiler tek satırla anılır; baş satır metnin
  tarihini taşır; "iletildi" satırı hangi metnin cevabının iletildiğini söyler ve "şimdi sizden istenen yok; gereken
  olursa kutuyla sorulur" diye biter.
- **AT ne yapıyor.** Gelen kutusu sohbeti yalnız sabit satırı yazıyordu; AT'nin o an ne yaptığı kişiye ulaşmıyordu.
  Tur sonu haberinde seçilen yazının üstüne "AT'nin haberi: <haberin ilk cümlesi, aynen>" yazılır ("Çalışan:" etiketi
  olmadan). Yeni bir ileti yolu değildir: uygulamanın zaten getirdiği haberin bir cümlesi gösterilir.
- **Cevap bekleyen bir metne uymuyorsa.** Cevabı iletilmiş, kapanmış bir metnin cevabı yeniden yapıştırılınca ne olacağı
  yazılı değildi (gerçek sohbet iletmedi). Artık yazılı: kutu açılmaz, iletilmez, tek tarafsız cümle yazılır ("Bu yazıyı
  bekleyen bir metin yok; iletmedim. Daha önce iletilen bir cevabın tekrarıysa sizden istenen yok; yeni bir cevapsa AT
  sohbetine yapıştırın."). "Daha önce iletildi" cümlesi yalnız aynı dosya hâlâ açıkken söylenir.
- **Dil.** AT, gelen kutusu sohbetinin ilettiği İngilizce cevapla başlayan turdan sonra raporlarını İngilizce yazdı
  (kutular Türkçe kaldı). Takım komutu "sade Türkçe" der; `owner-question.md` 8(j): kişiye yazılan her yazı, kutu ve
  özet Türkçedir, tur neyle başlarsa başlasın.
- **Kabul sorusundaki test sayısı.** Kutu işçinin bütün çözüm için bildirdiği sayıyı taşıdı; takımın kendi koşusu
  daha dardı. `owner-inbox.md` 4: "Testler" takımın kendi birleşik koşusudur, kapsamıyla ve sade sözle yazılır.
- **Engelin kapanışı.** "İkinci aracın engeli kapandı" sözünü AT'nin kendi denetçisi doğruladı; ikinci araç düzeltmeyi
  görmedi, kural kapanışı tanımlamıyordu. Adım 7: engel, denetçi düzeltmeyi doğrulayınca kapanır (denetçiye engel kapsam
  satırının `belirti` alanıyla, teşhissiz gider; kapanış `durum`a yazılır); ikinci araca yeni tur yalnız kişinin sözüyle.
  Bu, ikinci aracın kendi doğrulamasından daha zayıf bir kapanıştır; bu yüzden kabul formu ve sorusu bunu açıkça söyler
  ("düzeltildi, denetçi doğruladı; ikinci araç düzeltmeyi görmedi") ve ikinci sırada "İkinci araca yeniden baktır"
  seçeneği çıkar: karar her kabulde kişinindir. O metin yalnız düzeltmenin farkını ve ikinci aracın kendi engel
  satırını taşır (`owner-inbox.md` 4; formda `lane-forms.md` 5'teki "İkinci araç" satırı).
- **Geçici kopyalar.** Sahibin 1 Aralık kararı ("denetçinin geçici kopyaları silinmez, arşive taşınır; 'sileyim mi'
  sorusu kalkar") kural metnine hiç işlenmemişti; AT "silinsin mi" diye sordu, sahip "evet" dedi, kopyalar silindi.
  Adım 8 ve `ct-record.md` 6: kopyalar sorulmadan kayıt klasörünün `_archive/<dilim>-<sıra>/` klasörüne taşınır,
  silinmez. Soru kalkınca yol denetimi geldi (yol bir ajanın raporundan gelir): gerçek yolu geçici klasörün altında,
  kökünde (ya da tek alt klasörünün kökünde) `AGENTS.md` olan, kayıtlı çalışma ağacı olmayan, bu dilimde oluşmuş klasör, üstüne yazmadan taşınır; tutmayan
  yol yerinde kalır; her yol `durum`a yazılır.
- **"Canlı" kutusu.** 10 Aralık'ta "(Önerilen)" etiketiyle, 14 Aralık'ta etiketsiz çıktı; kural söylemiyordu.
  Adım 4: kutu önerisizdir (canlı denemeyi atlamak önerilmez).
- **Denetçi.** İki iç denetim, işçinin yanlış sonucu bekleyen testini ölçüte bağlı saydı. `agents/auditor.md`: ölçüt ↔
  test eşlemesinde testin ölçütün istediği sonucu bekleyip beklemediğine bakılır.
- **"INBOX'un altında" ölçüsü.** Provada çıktı: gelen kutusu sohbetinin cevap iletimi girdisi de modülü anan bir `hat
  durumu` girdisidir; "SON `hat durumu` girdisi" ölçüsünü bozuyordu. `open-team.md` 9: cevap iletimi girdileri sayılmaz.
- `lane-slices.md`'de yer açmak için üç kesinti (sınır 4.500 bayt; şimdi 4.479): tarihçe cümlesi; ikinci bakışta
  oturum sürdürülemezse ne verileceği (`lane-forms.md` 2'de yazılı, oraya atıf kaldı); uzun komuttan önce uyarı (L29'da
  yazılı, atıf kaldı). `lane-forms.md`'de "İkinci araç" satırına yer açmak için başlık cümlesi kısaldı, `belirti` alanının parantezi genelleşti (7.998 / 8.000).

Denenen (14 Aralık, ajan provası, o günkü gerçek kaydın kopyalarıyla; iki rol ajanı, dörder tur; her rol kuralı ilk kez
okuyan sohbet gibi çalıştı): gelen kutusu sohbetinde iki açık metinle "liste" (bir blok, öteki tek satır), cevabın
iletilmesi ve "iletildi" satırı, tur sonu haberinde "AT'nin haberi" ve bekleyen satırı, aynı cevabın yeniden
yapıştırılması (metin kapanmışken ve açıkken), "metnini göster" (bir ve iki metinle), süreç cevabının iletilmesi; AT'de
düzeltilmiş engelle kabul formu ve kutusu (takımın kendi test sayısı, "düzeltmeyi görmedi", üç seçenek), "İkinci araca
yeniden baktır" cevabı ve yeni metin, kabulden sonra arşive taşıma (iki turda on iki yol: dördü taşındı, biri `mktemp -d`
klasörünün içindeki tek kopya olarak; geçici klasörün kendisi, üst klasör, geçici klasör dışı, aynı yerin ikinci yazımı,
kayıtlı çalışma ağacı, iki kopyalı klasör, dilimden önce oluşmuş kopya ve oluşma zamanı ölçülemeyen kopya taşınmadı),
tur sonu haberinde AT'nin cümlesi kişiden bir şey isterken yazılan satır, İngilizce cevapla başlayan
turda Türkçe iki satır, "Canlı" kutusu. Denetçi cümlesi uydurma bir örnekte tek kez denendi: ölçütün tersini bekleyen
test engel olarak yazıldı. Provada çıkıp düzeltilenler: "INBOX'un altında" ölçüsü; "AT'nin haberi" satırındaki
"Çalışan:" etiketi; öteki metnin satırının yeri; seçeneğin sırası; yeniden baktırma metninin biçimi; arşivde ad
çakışması. Bağımsız denetçi: ilk bakış UYGUN DEĞİL (bir engel: sorulmadan taşımada yol denetimi yoktu; dört önemli
bulgu), ikinci bakış KOŞULLU (engel kapandı; iki önemli bulgu: kabul formunda ikinci seçenek yazmıyordu, kopya `mktemp -d`
klasörünün içine açılmışsa taşınmıyordu); ikisi de işlendi; üçüncü bakış UYGUN (iki küçük bulgusu da işlendi). Taşıma komutları uydurma klasörlerle ayrıca çalıştırıldı (yol
çözme, oluşma zamanı, taşıma, ölçüm); hedef klasör varken `mv -n`'nin kaynağı hedefin içine taşıdığı orada görüldü ve
altıncı koşula yazıldı.

Açık kalan: (1) "birleşik" testin kapsamı tanımsız (bütün çözüm mü, modülün testleri mi); kabul sorusu artık kapsamı
söylüyor ama hangisinin gerektiği yazılı değil. (2) Arşivin süresi ve boyut sınırı yok; bir dilim yaklaşık 2 GB bırakır;
kayıt klasörü ileride paylaşılırsa arşiv de gider; koşulu tutmayan kopya geçici klasörde kalır, işletim sistemi onu silebilir
(dilim raporu söyler); aynı anda çalışan başka bir AT'nin bu dilimde oluşmuş kopyası rapora yanlışlıkla girerse koşullar
onu ayırmaz. (3) Taşınacak metnin dosyasının ilk satırında modül adı parantezli
ekiyle yazılabiliyor (gerçek sohbet öyle yazdı; kural eksiz ister); gelen kutusu sohbeti "İş" satırında aynen gösterir.
(4) Modül kimliği taşımayan bir cevap, başka bir takımın aynı türden tek açık metnine sorulmadan iletilebilir; o AT
cevabı reddetmez, bulguları pakete ve koda karşı doğrular; kişi ayrıca uyarılmaz. (5) "AT'nin haberi" cümlesi aynen gösterildiği için AT'nin
yazdığı kısaltma ("DL-3") kişiye ulaşabilir. (6) Geçersiz kalan bir taşınacak metni AT'nin kendiliğinden kapatmasını
tetikleyen bir kural yok. (7) Ç16'nın "bir düzeltme"si hata başına mı, dilim başına mı, yazılı değil. (8) Ölçüm aracı
devirle bölünen dilimde tek oturum dosyası alıyor. (9) Gelen kutusu komutunda liste satırı tek "girdideki iş" taşıyor;
iki açık metinde en yenisi yazılıyor. (10) Haber iletisi (AT → gelen kutusu sohbeti) gerçek sohbette hiç gerekmedi. (11) Tur sonu haberinde AT kişiden bir şey
isterken açık bir metin de bekliyorsa seçilen satır yalnız metni söyler; istek yalnız "AT'nin haberi" satırında görünür.
(12) Kabul formunun bloğunda ikinci seçenek eklenince "Geri gönder"in üçüncü sıraya indiği yazılı değil (prova doğru
çıkardı); formda birinci seçenek "Kabul", kutuda "Sahibim, kabul ediyorum" diye geçer.

Denenmeyen: bu bölümdeki cümlelerin gerçek sohbetteki etkisi (rol ajanı kuralı sadakatle okur; gerçek sohbet adım
atlayabilir). Arşive taşıma gerçek bir depo kopyasıyla çalıştırılmadı (yalnız uydurma klasörlerle). Denetçi cümlesi gerçek bir dilimde denenmedi.

## Düzeltme 5 — 14 Aralık 2026 (sıradaki işin girişi: CT'de adıyla istenen AT ve gelen kutusu sohbetinde açılışı)

Sıradaki iş (UI Design System, MOD-0286'ya ek: eksik ortak sayfa parçaları ve yeni modüller için sayfa iskeleti) sahibe
verilmeden önce girişi baştan sona rol ajanlarıyla, gerçek kaydın kopyaları üzerinde denendi: CT'de açılış ve istek,
atama, gelen kutusu sohbetinde AT'nin açılması, AT'nin ilk iki turu (açılış, karşılaştırma tablosu, paket yazarının
soruları, "Kapsam" kutusu). Akış kuralla yürüdü; kişiyi yanlış yere götüren ya da gereksiz ikinci kutu açtıran üç yer
bulundu ve düzeltildi:

1. **Atamadan sonraki "Sohbet" satırı** (`ct-summary.md`). Satır "önce yapılması gereken" takımı gösterdiği için, kişi
   planda olmayan bir takımı yeni açtırdığında CT onu planın ilk sırasındaki başka takımı açmaya yönlendiriyordu
   ('sıradakini aç'). Atama cevabından sonraki mesajda satır artık o cevapla kayda açılan takım içindir ve onu
   numarasıyla açtırır ('MOD-nnnn AT'sini aç').
2. **Adıyla istenen takımın seçeneği** (`ct-summary.md`). Atama kutusu açılabilecek bütün takımları birlikte sorar (CT
   komutu "Hat açılırken" 2) ve tek takımı ayrı seçenek olarak sunmuyordu (provada: "Eksikleriyle birlikte hepsi
   açılsın" ve "Şimdi değil"). Yazıyla ayırınca "eksikleriyle açılsın" sözü eksik kaldığı için ikinci bir kutu
   gerekiyordu. Kişi isteğinde tek bir takımı adıyla ya da numarasıyla istediyse, o takım listedeyse ve listede başka
   takım da varsa kutunun ilk seçeneği artık odur: [Yalnız MOD-nnnn] ya da [Yalnız MOD-nnnn, eksikleriyle], önerisiz;
   bu seçenek varken plan alt kümesi seçeneği gösterilmez.
3. **Takımı numarayla isteme** (`open-team.md` 2). Gelen kutusu sohbeti takımı "adıyla" açar; kısmi adın nasıl
   eşleşeceği yazılı değildi. Takım modül numarasıyla da istenir; söz kişiye atanmış birden çok takıma uyuyorsa gelen
   kutusu sohbeti hangisi olduğunu sorar, açmaz.

Denenen (hepsi üst seviye, yüksek eforlu rol ajanı; gerçek kaydın kopyası): düzeltmeden önce CT (açılış, istek, serbest
yazılı cevap, "eksikleriyle" kutusu, hat kaydı), gelen kutusu sohbeti (yeni sohbet, "Yeniden aç" kutusuna "Şimdi değil",
adıyla açma) ve AT (açılış, tablo, sorular, "0286 Kapsam" kutusu). Düzeltmeden sonra CT yeniden, taze ajanla: kutunun
ilk seçeneği istenen takım oldu, mesajın son satırı 'MOD-0286 AT'sini aç' dedi, istekteki "seviye üst olsun" sözü brife
"sahibin sözüyle" yazıldı. Gelen kutusu sohbeti de yeniden denendi: iki takıma uyan söz
("Design") soruldu ve sohbet açılmadı; numarayla istenen takım ('MOD-0286 AT'sini aç') açıldı; brifteki seviye gelen
kutusu sohbetinin modeline eşit olduğu için AT o modelle ve eforla açıldı. Bağımsız bakışın bulgularından sonra değişen
cümleler de denendi: numarayla istenen takım ilk seçenek oldu ([Yalnız MOD-0286, eksikleriyle]); takım başkasına
atanınca ve "Şimdi değil" cevabında mesajın son satırı genel kurala döndü (planın sırasındaki takım, 'sıradakini aç').

Açık kalan (kişiyi durdurmuyor; sonraki tura): (1) "Var olan modül" tanımsız (CT komutu "Süreç ve plan"): provadaki
modül kayıt defterinde `planned`, paketi var, çalışan sayfası yok; ek işte araştırmanın istenip istenmediği iki yerde
farklı okunuyor. (2) Brif alanlarının şablonu yok (T29 ve eski takım kayıtları örnek alınıyor); kulenin kendi koyduğu
alanların (risk, ilk iş, sınır, efor) "yalnız hattı açan kişinin sözüyle" cümlesiyle nasıl bağdaştığı yazılı değil.
(3) Ortak sayfa parçalarının T30'da "modüller arası yazma" sayılıp sayılmadığı yazılı değil; prova riski "düşük" seçti.
(4) Seviye kararını nasıl vereceği kişiye söylenmiyor; istekte ya da cevapta yazarsa brife geçiyor. (5) Planda olmayan
takımın "sıradakini aç" sırasındaki yeri tanımsız. (6) Eski gelen kutusu sohbeti açıkken yenisi açılınca aynı adla iki
sohbet kalıyor; kural yalnız eskiyi susturuyor. (7) 200 karakteri aşan kararın bölünmesi ve eksik sözünün ayrı karar
olup olmadığı yazılı değil. (8) Atamadan sonraki mesaj rapor mu (12 satır sınırı, "son rapor saati" girdisi), yazılı
değil. (9) AT: ilk mesaj ile bekleyiş satırlarının aynı turda yazılıp yazılmayacağı açık değil; `ek` işinin tablo
sütunları brifteki ilk işle uymuyor; platform modülü 2 dil isterken ortak parçalar kiracı sayfalarında 7 dil ister
(Ç28), hangisinin geçtiği yazılı değil. (10) Paket künyesindeki sahip rolü ile işi yürüten geliştiricinin farklı olması
ve kayıt defteri `planned` iken paketin `ready-for-dev` olması için kural yok; AT ikisini de sormadı, tabloya not etti.
(11) `sync_adapters.py --check` takımın `.tmp/wt/` altındaki çalışma ağacını da tarıyor ve orada hata veriyor (14
Aralık'ta deneme klasöründe ölçüldü); denetimi yalnız EES değişiklik işi koşar (EC9), sohbetler koşmaz. (12) Gelen kutusu sohbetinde sözün takıma "uyması"nın ölçüsü (tam sözcük mü, sözcük parçası mı),
"hangisi" sorusunun biçimi ve kısa numaranın ("0286") geçip geçmediği yazılı değil. (13) Atama kutusu bir isteğin
cevabı olarak gelmiyorsa (örneğin plan teyidinden sonra, listede eski bir bekleyen istek varken) "bu kutuya yol açan
istek" sözü iki türlü okunabiliyor; seçim yine kişinin. (14) Takım başkasına atanınca mesaj, o kişinin sohbeti kendi
gelen kutusu sohbetinde açacağını söylemiyor; "takım başına kimde" sorusunun biçimi ve "Şimdi değil"den sonra
cevapsız kalan "Kimde" sorusunun kayda nasıl geçeceği yazılı değil.

Denenmeyen: bu bölümdeki cümlelerin gerçek sohbetteki etkisi (rol ajanı kuralı sadakatle okur; gerçek sohbet adım
atlayabilir). Plan belgesi, envanter dosyası, depo ve oturum araçları provada ölçülmedi (yerlerine olgu verildi); paket
yazarının soruları örnek cevaptı.

## Açık kararlar (sahibin sözünü bekleyenler)

25 Kasım'da cevaplananlar (sahibin sözü, aynen: "Hepsi evet"): ortak kart Ç6'daki yerel alma açıklaması kalır; dört güvenlik
sıkılaştırması kurulur; ayrı QA takımı yok, son dilimde modül turu; GitHub biçimi önerildiği gibi. Bu söz yalnız bu dört
kararı kapsar; gönderme, birleştirme isteği ya da başka bir ayar değişikliği izni değildir.

26 Kasım'da cevaplanan (sahibin sözü, aynen: "Evet, durdurmasın"): dilimden önce de kırmızı olan testler teslimi durdurmaz;
koşulu takım kartı L24'tedir (kırmızılar tabandakilerle içerikçe aynı ve adları kabul mesajında; yeni hata 0).

Bekleyenler:

- İkinci aracın turları: bekleyen tur yok; dört paketin dördü de "UYGUN" (26 Kasım).
- Ana daldayken yerel birleştirme, ileri sarma ya da `git reset` ana dalı oynatabilir; ne fren ne ana dal kancası tutar. Çözüm
  (frene metin kuralı ya da git'in başka bir kancası) tek birleştirme isteğinden önce sahibe sorulacak.
- Kopya sınırı: ajan kopyaları ve rol kartları sınıra dayandı (en büyük kopya 15.997 / 16.000 bayt). Sınırı büyütmek ya da
  kopyalara ortak kartın yalnız ilgili kısmını koymak sahibin kararıdır; sıfırdan denemesinden sonra sayılarla sorulacak.
- Canlıya geçişte sorulacaklar: `standards/github-form.md` G17.
- Eski düzen kapanırken sorulacaklar: yukarıda "Sahipten hangi aşamada ne istenecek".
