# .ees — EES kaynak klasörü (yeniden kuruluyor)

**Durum:** yeniden kurulum sürüyor (Kasım 2026) ve yalnız bu dalda. Ana daldaki `.ees` bugüne kadarki pilot sürümüdür.

Bu klasörde yalnız insanın yazdığı metinler durur. Kökte yalnız bu tabela ve dağıtım listesi bulunur; her şey bir klasörün içindedir: `cards/` (kartlar), `skills/` (komut metinleri), `templates/` (şablonlar), `standards/` (çizelge ve standartlar). Araçların okuduğu kopyaları kopyalama aracı üretir (`python3 scripts/ees/sync_adapters.py`; denetim için `--check`); kopyalar elle
düzenlenmez. Dosya, klasör ve kimlik adları İngilizce, metinler Türkçedir.

| Yol | Ne | Durum |
|---|---|---|
| `cards/core.md` | Herkesin okuduğu ortak kart | taşındı; içeriği henüz gözden geçirilmedi |
| `cards/ct.md` | Kule kartı | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; T5 başlık 2'de değişti (henüz incelenmedi) |
| `skills/ct/SKILL.md` | Kule komutu: sohbet açılınca yapılanlar | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; "Süreç ve plan" eki başlık 2'de yazıldı (henüz denenmedi, incelenmedi) |
| `skills/plan/SKILL.md` | Planlama komutu: "AT · Süreç ve plan" sohbeti (`/ees-plan`) | başlık 2'de yazıldı; henüz denenmedi, incelenmedi |
| `skills/module-research/SKILL.md` | Modül araştırma talimatı | taşındı; henüz gözden geçirilmedi |
| `templates/ct-summary.md` | Kulenin sahibe raporu | yazıldı, 19 Kasım'da denendi, iki araçla incelendi; MVP satırı ve süreç–plan kutuları başlık 2'de eklendi (henüz incelenmedi) |
| `templates/owner-question.md` | Sahibe soru biçimi | kulenin kullandığı kadarı denendi, incelendi; hatlarınki hat başlığında |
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
