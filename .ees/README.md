# .ees — EES kaynak klasörü (yeniden kuruluyor)

**Durum:** yeniden kurulum sürüyor (Kasım 2026) ve yalnız bu dalda. Ana daldaki `.ees` bugüne kadarki pilot sürümüdür.

Bu klasörde yalnız insanın yazdığı metinler durur. Kökte yalnız bu tabela ve dağıtım listesi bulunur; her şey bir klasörün içindedir: `cards/` (kartlar), `skills/` (komut metinleri), `templates/` (şablonlar), `standards/` (çizelge ve standartlar). Araçların okuduğu kopyaları kopyalama aracı üretir (`python3 scripts/ees/sync_adapters.py`; denetim için `--check`); kopyalar elle
düzenlenmez. Dosya, klasör ve kimlik adları İngilizce, metinler Türkçedir.

| Yol | Ne | Durum |
|---|---|---|
| `cards/core.md` | Herkesin okuduğu ortak kart | taşındı; içeriği henüz gözden geçirilmedi |
| `cards/ct.md` | Kule kartı | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; T5 başlık 2'de değişti (iki araçla incelendi, 24 Kasım); T30 başlık 3'te paket kuralı MP33'ü gösteriyor (ikinci araçla incelendi, 25 Kasım) |
| `skills/ct/SKILL.md` | Kule komutu: sohbet açılınca yapılanlar | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; "Süreç ve plan" eki başlık 2'de yazıldı (ajan provasında denendi, iki araçla incelendi; sahip denemedi) |
| `skills/plan/SKILL.md` | Planlama komutu: "AT · Süreç ve plan" sohbeti (`/ees-plan`) | başlık 2'de yazıldı; ajan provasında denendi, iki araçla incelendi (24 Kasım); sahip denemedi |
| `skills/module-research/SKILL.md` | Modül araştırma talimatı | taşındı; henüz gözden geçirilmedi |
| `templates/ct-summary.md` | Kulenin sahibe raporu | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; MVP satırı ve süreç–plan kutuları başlık 2'de eklendi (iki araçla incelendi, 24 Kasım) |
| `templates/owner-question.md` | Sahibe soru biçimi | kulenin kullandığı kadarı denendi, incelendi; hatlarınki hat başlığında |
| `standards/module-pack.md` | Modül paketi kuralları (MP1…MP40) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/module-pack.md` | Paket şablonu: künye, yedi sabit bölüm | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `standards/module-pack-conditional.md` | Koşullu ek bölümler (13 tür) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `standards/module-pack-findings.md` | Sık çıkan paket bulguları (bugün yalnız biçim, liste boş) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/process-draft.md` | Kendi yazdığımız süreç taslağının biçimi | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `templates/pack-review-request.md` | Paketi karşı tarafa götüren isteğin kalıbı | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `scripts/ees/pack_fingerprint.py` | Paketin iki özet değerini ve uyum dökümünü hesaplar | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `scripts/pack_contract_check.py` | Yeni biçimli pakete bakan uyarı aracı (hiçbir işi durdurmaz) | yazıldı; ipucusuz denetim ve kırma denemesinden geçti; ikinci araç: metinler uygun, araç koşullu (engel yok) (25 Kasım); sahip denemedi |
| `standards/model-tiers.md` | Model seviyeleri çizelgesi | taşındı; henüz gözden geçirilmedi |
| `adapters.json` | Dağıtım listesi (kopyalama aracı okur) | 10 kayıt: eski düzen 7, kule 2 (komut, modül araştırması), planlama 1; 16 kopya |

Taşınan dosyaların içinde eski yollara ve eski kural numaralarına göndermeler durur; her dosya kendi başlığında gözden
geçirilirken düzeltilir.

Her başlık bitince bu dosyaya o başlığın bir sayfalık bölümü eklenir: hangi dosyalar o başlığa ait, her biri ne işe yarar ve
kim okur, bir şeyi düzeltirken hangi dosya değişir, hangi komut çalışır ve nasıl denenir, hangi kararlara dayanır.

## Ne nerede durur (süreç ve plan)

Süreç mühendisliğinden (iş süreci) ve DOM CT'den (MVP planı) gelen her belge ve bizim eklerimiz tek klasördedir:
`execution/portfolio/inputs/`, MVP başına bir alt klasör (ör. `mvp-1/`). `execution/portfolio/` altındaki eski dosyalar taşınmaz. Her bilginin tek yeri vardır.

| Ne | Nerede | Kim yazar | Kim okur |
|---|---|---|---|
| MVP planı | `execution/portfolio/inputs/<mvp>/plan.md` | "AT · Süreç ve plan" (`/ees-plan`), sahibin "geçerli"siyle | kule, takımlar |
| Plan eki | `…/<mvp>/plan-supplement-<n>.md` | aynı | kule, takımlar |
| İş süreci | `…/<mvp>/process-<ad>.md`; MVP'siz süreç `execution/portfolio/inputs/no-mvp/` | aynı | kule, takımlar |
| Süreç eki | `…/<mvp>/process-<ad>-supplement-<n>.md` | aynı | kule, takımlar |
| Modül paketi | alanın `module-packs/` klasörü; künye belgeyi ad, sürüm ve adımla anar, metni kopyalamaz | takım | kule, takım |
| Planlama sohbetinin kaydı (geçerlilik girdisi: yol, sürüm, kayıtlı değişiklik) | kayıt klasöründe `lanes/plan.md` (depo dışı) | `/ees-plan`; kule `dal`, `brif`, `teyit`, `cevap` | kule |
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
| `.ees/skills/ct/SKILL.md` | Kule komutu: açılış adımları, kayıt biçimi, yedek kişi, hat açma | kule | vardiya başı listesi |
| `.ees/templates/ct-summary.md` | Sahibe raporun düzeni ve örneği | kule | rapor formu |
| `.ees/templates/owner-question.md` | Sahibe soru sorma biçimi | kule, soru soran hat | "soru nasıl sorulur" notu |
| `.ees/skills/module-research/SKILL.md` | Yeni modülde salt okunur araştırma (kule başlatır) | yardımcı | arşive bakan stajyer |
| `.claude/skills/ees-ct/SKILL.md` | Üretilmiş kopya: iki kart + komut; elle düzenlenmez | Claude Code | fotokopi |
| `scripts/ees/sync_adapters.py` + `scripts/tests/test_sync_adapters_*.py` | Kopya üretir; testler | geliştirici | makine |
| `~/.config/ees/paths` (depo dışı) | Bu bilgisayarda kayıt klasörünün ve özel yerin yolu | kule | dolabın anahtarı |
| Kayıt klasörü (depo dışı): `ct.md`, `lanes/`, `requests/` | Kule kaydı; hat kayıtları; hatsız istekler | kule, hatlar | defter |
| Özel yer (depo dışı): `people.md`, `inventory.md` | Kod–kişi listesi (`G-02 · <ad>`); envanter | kule | kilitli dolap |

Kişi adları yalnız özel yerde durur; kayıtta ve depoda kişi yalnız rol ya da kodla görünür (ör. `G-02`). Neden: kayıt
sonra herkese açık depoya taşınabilir.

**Bir şeyi düzeltirken**

- Bir kural → `.ees/cards/ct.md` (sahibin onayıyla). Kartın sınırı 90 satır ve 10.000 bayttır, bugün neredeyse doludur;
  yeni ayrıntı bu yüzden komuta ya da şablona gider.
- Bir adım, bir kayıt türü ya da girdinin biçimi → `.ees/skills/ct/SKILL.md`.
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
- Hat komutu (`/ees-lane`) henüz kurulmadı: takımların sorunun alıcısını nasıl yazacağı ve cevabın nasıl döneceği açık.
- Kart sohbete yüklenen metindir, zorlama değildir; kule zorlayamadığını fark edip bildirir.

## İş süreci ve MVP planı (başlık 2)

**Ne işe yarar.** İş süreci ve MVP planı bizde yazılmaz, hazır gelir: iş süreci süreç mühendisliğinden, MVP planı DOM
CT'den. Bu başlık, gelen belgenin depoya tek kapıdan, değiştirilmeden ve sahibin "geçerli" sözüyle girmesini sağlar;
eksik varsa ayrı dosyada ek yazılır, belge yeniden yazılmaz. Kapı "AT · Süreç ve plan" sohbetidir (komutu `/ees-plan`):
istenince açılır, modül takımı değildir, 12 takım sınırına sayılmaz. Karşı tarafla dosya alışverişini bir kişi yapar;
sohbet hiçbir şey göndermez. Benzetme: evrak kayıt masası; gelen evrakın önce etiketine bakar, değiştirmeden dosyalar,
eksikse yanına not iliştirir, giden evrakı listesiyle zarfa koyar; imzayı atmaz, postaya kendisi gitmez.

**Dosyalar**

| Yol | Ne işe yarar | Kim okur | İnsan benzetmesi |
|---|---|---|---|
| `.ees/skills/plan/SKILL.md` | Planlama komutu: üç iş (değiştirmeden koymak, ek, taslak), sınıf ve ad kontrolü, klasör ve dosya adları, asgari, "geçerli", kayıt, teslim | planlama sohbeti | kayıt masasının iş talimatı |
| `.ees/skills/ct/SKILL.md`, "Süreç ve plan" bölümü | Kulenin payı: geçerliliği sahibe teyit ettirir, MVP listesini ve geçerli belgeyi kendi kaydına yazar, plan dışı isteği sahibe sorar | kule | amirin evrak defteri |
| `.ees/templates/ct-summary.md`, süreç ve plan kutuları, MVP satırı | Raporda bekleyen teyit ve MVP ilerlemesi | kule | rapor formu |
| `.ees/cards/ct.md`, T5 | Belgenin hazır geldiğini, kulenin yazmadığını ve belgenin yeniden yazılmadığını söyleyen kural | kule | görev tanımındaki madde |
| `.claude/skills/ees-plan/SKILL.md` | Üretilmiş kopya: ortak kart + planlama komutu; elle düzenlenmez | Claude Code | fotokopi |
| `execution/portfolio/inputs/<mvp>/` | Gelen belgeler ve eklerimiz (adları "Ne nerede durur" tablosunda) | kule, takımlar | dosya dolabı |
| Kayıt klasörü (depo dışı): `lanes/plan.md` | Planlama sohbetinin tek kaydı: iş, soru, cevap, konan dosyanın özet değeri, geçerlilik | planlama sohbeti, kule | kayıt masasının defteri |
| Teslim klasörü (depo dışı; yerini kişi söyler) | Giden dosyaların kopyası, teslim listesi (`handover-list-<tarih>.tsv`) ve zip (`handover-<tarih>.zip`) | taşıyan kişi | giden evrak zarfı |

**Bir belge nasıl girer** (örnek: bir iş süreci belgesi)

1. Sahip belgeyi verir. Sohbet önce yalnız ilk satırı okur: sınıf Internal ya da Public değilse belgeyi açmaz.
2. Kişi adı ve sır taraması yapılır; ad varsa belge konmaz, adlar silinmez, rol adlı sürümü istenir.
3. Belgenin özet değeri (SHA-256) hesaplanır ve kayda yazılır; karşı tarafın listesindeki değerle tutmazsa belge konmaz.
4. Belge değiştirilmeden klasöre konur. Asgari eksikse sahibe sorulur: diğer birimden mi istensin, tamamlatılsın mı?
5. Sahip "geçerli" der. Sohbet kendi dalında kayıtlı değişiklik yapar ve kayda geçerlilik girdisi yazar; kule sahibe bir
   kez teyit ettirir ve kendi kaydına yazar. Takımlar kulenin bu girdisine dayanır.

**Bir şeyi düzeltirken**

- Planlama sohbetinin bir adımı, dosya adı, asgari ya da teslim kuralı → `.ees/skills/plan/SKILL.md`.
- Kulenin süreç ve plan davranışı ya da kayıt girdisinin biçimi → `.ees/skills/ct/SKILL.md`; raporda görünüşü →
  `.ees/templates/ct-summary.md`.
- T5 → `.ees/cards/ct.md` (sahibin onayıyla; kart 10.000 bayt sınırındadır, bugün 9.998).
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
- Sohbette "geçerli" deyip sonra kuleyi açmak → kule bekleyen belgeleri tek kutuda teyit ettirir.

**Hangi kararlara dayanır**

- Yöneticinin kararı: iş süreçleri ve MVP planları hazır gelir; birimde ürün yönetimi takımı kurulmaz.
- Sahibin 20 Kasım kararları: tek klasör; tek kapı (her belge bu sohbetten geçer); belge yeniden yazılmaz; sınıf satırı
  ve kişi adı kuralları; "geçerli" yalnız sahibin sözüdür; bekleyen teyitler tek kutuda sorulur; planda olmayan yeni
  modül ya da kapsam sahibin açık sözü olmadan açılmaz.
- Sahibin 20 Kasım yön kararı: belgeler ve kayıtlar depoda durabilir; kişi adı, müşteri verisi ve sır girmez.
- Sahibin 24 Kasım kararı: süreç belgesi süreç mühendisliğinden gelir; gelen dosyanın özet değeri kayda yazılır; giden
  dosyalar için liste ve zip'i sohbet hazırlar; dışarı verilmiş dosya yerinde değişmez.
- Karşı tarafın kuralı: birimin ajanları karşı tarafın deposuna erişmez; dosyayı iki yönde bir kişi taşır.
- Nasıl sınandı: ajan provaları, ipucusuz denetimler ve ikinci aracın incelemesi ("UYGUN", 24 Kasım); teslim komutu on
  yedi senaryoda iki kabukta denendi. Sahibin kendi denemesi henüz yapılmadı.

**Bilinen sınırlar**

- Yalnız deneme biçimi: belgenin ve "geçerli"nin GitHub biçimi sonraki bir başlıktadır.
- İş analisti ajanının talimatı ajanlar başlığında kurulacak; o zamana dek eki ve taslağı sohbet kendisi yazar.
- Paketin süreç adımını nasıl anacağı ve paketin onaya gidişi paket başlığında; takımın belgeyi okuması ve brifteki
  yollar takım başlığında yazılacak.
- Karara bağlanmadığı için metnin sustuğu başlıca noktalar: karşı tarafın liste dosyasında sınıf satırı yoksa okunup
  okunmayacağı; düzeltme dosyasının sürüm adının biçimi; eksik notu ve itiraz taslağının teslimden önce durduğu yer;
  dosyayı sahibin yerine taşıyacak yedek kişi.
- Adında `*`, `?`, `[` ya da `\` olan dosya teslim listesine girmez (araç sınırı).
- Kule kaydı kaybolursa (dosyalar duruyor, `ct.md` yok) kurtarma yolu henüz yok.
- Komutlar uzadı (planlama komutu 9,2 KB, kule komutu 17,6 KB); kural eksiltmeden kısaltılmaları ayrı bir iş olarak bekliyor.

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
   kendiliğinden çalışır (MP33–MP34). Onay özet değerine bağlıdır (MP35).
5. Karşı tarafa istek: GitHub bağlantısı ve prompt; karşı taraf kabul edene dek liste ve zip (MP37–MP38). Beklerken yalnız
   adım taşımayan, bekleyen dilime bağlı olmayan teknik dilimler başlar (MP36).
6. Kod: yalnız bu sıradan sonra. Kimlik uydurulmaz, önce `verify_module_id.py` (MP40).

**Bir şeyi düzeltirken**

- Bir paket kuralı ya da denetçinin listesi → `.ees/standards/module-pack.md`. Sınırı 14.336 bayttır ve bugün 14.333'tedir:
  her ekleme bir kesinti ister. Sonra `wc -c` ile bayta bakın.
- Paketin biçimi → `.ees/templates/module-pack.md`. Ek bölüm → `module-pack-conditional.md`. Bulgu → `module-pack-findings.md`.
- Süreç taslağının biçimi → `process-draft.md`; karşı tarafa giden isteğin kalıbı → `pack-review-request.md`.
- Risk tanımı → `ct.md` T30 (kart sınırı 10.000 bayt, bugün 9.996) ve MP33. Özet değerinin sayma kuralı → `pack_fingerprint.py`
  ve MP35 birlikte; kuralı gevşetince kırma denemesi gerekir.

**Nasıl denenir** (depo klasöründe; sayılar bu yazıda ölçüldü, araç yazarı yeni test ekledikçe artar)

```bash
PYTHONDONTWRITEBYTECODE=1 python3 scripts/tests/test_pack_fingerprint.py       # 72 test
PYTHONDONTWRITEBYTECODE=1 python3 scripts/tests/test_pack_contract_check.py    # 36 test
python3 scripts/ees/pack_fingerprint.py fingerprint <paket.md>   # iki özet değeri
python3 scripts/ees/pack_fingerprint.py sheet <paket.md>         # karşı tarafa giden uyum dökümü
python3 scripts/ees/pack_fingerprint.py diff --base <kayıt> <paket.md>   # kime ne gider (iki dosya da verilebilir)
python3 scripts/ees/sync_adapters.py --check
```

Denemede bakmaya değer: pakette bir harf değiştirip `diff` koşmak (açıklamada iki değer aynı çıkar); tablo satırını alıntı bloğuna saklamak (çıkış 2).

**Hangi kararlara dayanır** (25 Kasım 2026, sahibin sözü; ayrıntı karar kaydında)

- T-1 temel altı öneri: her pakette ön uygunluk, kapalı liste, bir denetim bir düzeltme, riskli pakette ikinci araç, onay özet değerine bağlı, karşı taraftan bakacağı listenin önceden istenmesi.
- T-2 paket karşı tarafa GitHub bağlantısı ve prompt ile gider. T-3 onay ve ön uygunluk grubu (kim onaylar, sabit liste, altı soru).
- T-4 paket nedir ve ne kadar kısa. T-5 paket süreçle birebir. T-6 ajanların kullanacağı kısım. T-7 kural dosyaları, araçlar, eski paketler, kimlik. T-8 dört iyileştirme (süreç kısmının tanımı, adımın bütün satırları). T-9 denetimden çıkan yedi nokta (onay paketin tamamına, "Kim (rol)" sütunu, sınır 14 KB, ölçülebilir risk). T-10 riskli pakette ikinci araç kendiliğinden. T-11 ek bölüm listesi içerikle uyuşmuyorsa engel (liste sekiz madde). T-12 araç için üçüncü dar ikinci araç turu. T-13 başlık kapatıldı.

**Bilinen sınırlar**

- Onay cümlesinin biçimi ve onay mesajındaki üç seçenek başlık 4'tedir; `core.md` Ç23'teki "H5" göndermesi ve Ç27'deki `TBD` ortak kart gözden geçirilirken düzelir.
- Karşı tarafın altı cevabı bekleniyor: o zamana dek teslim bağlantı ve prompt yerine liste ve zip iledir, her yeni sürüm onlara gider, listenin ilk dört maddesi geçicidir.
- "Sürecin her adımı pakette var mı" elle denetlenir (gerçek süreç belgesi henüz yok); araç ilk gerçek belgeyle gelecek.
- Boşluk sayılmaz: yalnız girintiyle değişen anlam (iç içe liste düzleştirilirse) aynı değeri verir.
- Dilim numarası değişirse adım taşıyan satırlar değişir; karşı taraf da sorulur. İki ayrı yerde değişiklik varsa aradaki adımlar da gider (fazla gider, eksik gitmez).
- Araç şablonda olmayan yapıyı reddeder (alıntı ya da listedeki tablo, kod çiti, HTML tablo, tanınmayan tablo, denetim karakteri, desteklenmeyen künye biçimi); adım anahtarının önekinde rakam varsa "bütün adımlar" sayılır.
- Uyum dökümü onay duraklarını göstermez; onlar süreç belgesindedir.
- İkinci aracın son sözü: metinler "uygun", araç "koşullu" (dört turdan sonra engel yok; iki küçük uyumluluk notu sonradan düzeltildi ve yönetim sohbetinin denemesiyle doğrulandı, ikinci araca yeniden gösterilmedi).
- Kurallar dosyası 14.333 / 14.336, kule kartı 9.996 / 10.000 bayttadır; her ekleme bir kesinti ister.
- Sık çıkan bulgular listesi boştur; sahibin sözünü bekleyen on tohum madde önerisi var.
- Paket yazarı ve denetçi ajanların talimatı 5. başlıkta gelir; o zamana dek kurallar elle uygulanır.
