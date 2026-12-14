# Şablon — takımın kısa formları

Kim kullanır: takım sohbeti (`.ees/cards/lane.md`). `<…>` alanları doldurulur. Örnekler Legal Entity (MOD-0220)
içindir, değerleri uydurma. Kayda giden satır 200 karakter kuralına uyar.

## 1. İşçi brifi
```text
Dilim: DL-<n> "<kısa ad>" · iş <i>/<toplam> · dal: <dilim dalı>-w<n> · çalışma ağacı: <yol> (takım açar)
Paket: <yol> · <ID> · yerel kayıt: evet (kişi açılışta "evet" dedi) | hayır
Hedef: <tek cümle>
Sınırlar: yalnız <dosya ya da klasör listesi>; paketin <bölüm adı>; kural haritası satırı: <satır>; başka modül gerekirse dur, takıma sor
Çıkış ölçütü: <AC-n listesi> testleri yeşil (test adında [<ID>:AC-n])
Canlı deneme: takım sohbeti yapar | <yok: neden>
Seviye ve efor: <üst|standart|hafif> · <efor>
[Hata girdisi: <kayıttaki belirti ve teşhis> (küçük düzeltme)]
```
Öteki ajanların brifi (tek satır; çalışma ağacı ve yerel kayıt alanları işçideki gibi; dal paket yazarında takım dalı, ötekilerde iş dalı):
- `ees-pack-author`: brif girdileri · süreç ve plan yolları (sürümüyle) · üst paket | yok · modül türü (platform | kiracı | ikisi) · ad ve kısa ad · karar dosyasına girecekler: karşılaştırma tablosu, kapsam sözü (yoksa brifteki; aynen)
- `ees-l10n`: dosyalar · modül türü: 2 dil (platform) | 7 dil (kiracı)
- `ees-integration`: rota · servis (port `AGENTS.md` §3'ten)
- `ees-docs`: belge listesi (`module-close.md` §1) · ekran görüntülerinin yolları · dil · denetim raporunun metni (denetçinin raporu, aynen) ve dosya adı

## 2. Denetçinin kapsam satırı (kip sözcüğüyle başlar)
```text
paket · <paket yolu> @ <kayıt kimliği> · çalışma ağacı <yol> · süreç <yol> · ek bölüm koşulları <yol> · ad taraması <sayı> · sır taraması <sayı>
dilim · <dal> @ <kayıt kimliği> · taban <kayıt kimliği> · çalışma ağacı <yol> · paket <yol> · standart <kiracı, yetki, dil …> [· taban kırmızısı: <test adları>] [· belirti: <…> (teşhis yazılmaz)]
```
Ad ve sır taramasını takım kayıttan önce koşar (planlama komutundaki iki komut; sır sayısı aracın "uyarı" ve "not" toplamıdır) ve sayıyı yazar. `dil` standardı çeviri denetimidir
(`.antigravity/rules/localization-standard.md`: her yeni anahtar her dilde, metin kaynak dosyasında); ayrı ajan yoktur.
İkinci bakış: aynı denetçi oturumu, yeni kayıt kimliğiyle; oturum sürdürülemiyorsa satıra denetçinin ilk bulgu tablosu eklenir, başka hiçbir şey.
Örnek: `dilim · lane/mod-0220-legal-entity-fu01-dl2 @ 3f2a9c1 · taban b4c5d6e · çalışma ağacı <yol> · paket …/MOD-0220-FU01-legal-entity-tax.md · standart kiracı, yetki, dil`

## 3. Beş satırlık teslim notu (ajan → takım; altıncı satır yok)
```text
1. İş <i>/<toplam> "<kısa ad>" — bitti | engel | durduruldu
2. <dal> @ <kısa kayıt kimliği> · <dosya sayısı> dosya · +<eklenen>/−<silinen>
3. Kanıt: <koşulan komut> → <sonuç>
4. Açık nokta: <tek cümle> | yok
5. <süre> dk · <token> token · seviye <üst|standart|hafif> · kullanılan model ve efor (ölçülemeyen: bildirilmedi)
```
Örnek 3. satır: `Kanıt: dotnet test …MdmService.Tests → 48/48; GET /api/v1/legal-entities kiracı A 200, kiracı B 404`

## 4. Paket onay mesajı (takımı yürüten kişiye)
```text
Paket: <ID> — <ad> @ <kayıt kimliği>
Özet değerleri: onaya bağlı kısım <değer> · süreç kısmı <değer>
Ön uygunluk: <engel sayısı> engel, <not sayısı> not — <notlar, tek satırda>
Riskli mi: evet (<neden>) · ikinci aracın sonucu: <…> | hayır
Açık soru: <n>
Paket onaylansın mı?
1 Onayla (önerilen: <tek cümlelik neden>) — künyeye `ready-for-dev`; başlayabilecek dilim: <liste | yok>, adım taşıyanlar karşı tarafı bekler (MP36); birleştirme değildir
2 İkinci araca baktır — onay yok; ikinci aracın metni hazırlanır
3 Geri gönder — onay yok; yazar bir kez düzeltir
```
Denemede "Onayla" yalnız bu kişi bu sohbette sahip olduğunu söylediyse geçer (MP34; INBOX açtıysa `open-team.md` 9); değilse takım `onay bekliyor` yazar, sözü yalnız sahip bu sohbette (kutu da olur) "sahibim" diyerek verir; kule onay taşımaz (`ct.md` T11).
Örnek: `Paket: MOD-0220-FU01 — Legal Entity vergi bilgisi @ a1b2c3d · 0 engel, 2 not · riskli değil · açık soru 0`

## 5. Dilim kabul mesajı (takımı yürüten kişiye)
```text
DL-<n> "<kısa ad>" teslime hazır · <dilim dalı> @ <kayıt kimliği>
Testler (birleşik): <komut> → <sonuç> [· taban kırmızısı <n>: <test adları>; yeni hata 0] · ölçütler: <AC-n listesi> her biri bir teste bağlı
Canlı deneme: <ne denendi, sonuç, ekran görüntüsünün yolu> | yapılmadı (<neden>)
Denetim: <UYGUN|KOŞULLU|UYGUN DEĞİL> · itiraz: <…> | yok
[İkinci araç: <sonuç>; 2. sıraya "İkinci araca yeniden baktır" (`owner-inbox.md` 4)]
[Son dilim: bağlantılar <var>/<gerekmez>/<eksik> · gerekmez: <satır: neden> · modül turu ve bütün modül denetimi: <sonuç> · belgeler <n>/6]
DL-<n> için sözünüz:
1 Kabul (önerilen: <neden> | önerilmiyor: <neden>) — dilim AT dalına yerelde alınır; GitHub'a bir şey gitmez
2 Geri gönder — kabul yok; bir düzeltme (Ç16)
```
Denemede "Kabul" de onay mesajındaki gibidir: yalnız sahibin bu sohbetteki kendi sözüyle geçer; kule taşımaz.
Taban kırmızısı = dilim başında tabanda ölçülen kırmızı (L22); karşılaştırma ad ve hata metniyle (`dotnet test … --logger "trx;LogFileName=<dosya>"`, geçici klasöre); taban sonucu yoksa (ör. devirde) tabanın kayıt kimliğinde yeniden ölçülür, ölçülemiyorsa dilim sunulmaz.
Küçük düzeltmede `DL-<n>` yerine `düzeltme <n>`, ölçüt listesi yerine yeniden üretme testi yazılır.

## 6. Küçük düzeltmenin beş girdisi (takım kaydına, ayrı ayrı)
```text
takım: · durum · <zaman> · belirti: <sayfa> · <…>
takım: · durum · <zaman> · teşhis: <kök neden>
takım: · durum · <zaman> · kapsam: <dosya sayısı> dosya, <klasör>; küçük düzeltme sınırının dört koşulu tutuyor
takım: · durum · <zaman> · yeniden üretme: <test adı> önce kırmızı
takım: · bitti · <zaman> · sonuç: <test adı> kırmızıdan yeşile, <kayıtlı değişiklik>
```
Örnek: `takım: · bitti · 2026-11-28 15:10 · sonuç: LE listesinde çift kayıt testi kırmızıdan yeşile, b4c5d6e`

## 7. Sahibe dilim raporu (her dilim sonunda, tek mesaj)
```text
<Modül adı> (<ID>) · <ne için, tek cümle> · ilerleme <n>/<N> dilim
Biten: <…>
Çalışan: <…> | yok
Sırada: <…>
Sizden istenen: <tek şey> | Şu an sizden bir şey beklenmiyor.
Ölçüm: <süre> · <token> · seviye <…> · <dokunuş> dokunuş · +<eklenen>/−<silinen> satır · denetim <bulgu>/<düzeltilen>/<itiraz> · uyarı <n>[: <adları>] (ölçülemeyen: bildirilmedi)
```
- Dokunuş = kişinin o dilimde yazdığı mesaj ve verdiği onay sayısı.
- Denetim = ilk bulgu tablosundaki tekil bulgu / ikinci bakışta kapandığı doğrulanan / itiraz (takımın ya da kişinin yanlış bulduğu bulgu; L26'ya göre kayıtta).
- Uyarı = ölçüm aracının kendi uyarıları; toplam token uyarısı ilk üç dilimde yalnız bilgidir, eşik o üç ölçümle yeniden konur (`.ees/standards/ees-change.md` yoluyla).
- Satır farkı = `git diff --shortstat <taban>..<dilim dalı>`; pakette `git diff --shortstat $(git merge-base HEAD main)..HEAD -- <paket> <karar dosyası>`.
- Satır kayda da `durum` girdisi olarak yazılır (örnek `.ees/templates/lane-record.md`'de).
- Paket aşaması aynı satırı "paket" adıyla kullanır; kendi dokunuş hedefi yoktur.

Örnek: `Legal Entity (MOD-0220) · vergi bilgisi eki · 1/3 dilim · Biten: DL-1 kabul edildi · Sırada: DL-2 · Sizden istenen: L-3 adımının sorusuna cevap`
Örnek ölçüm: `Ölçüm: 42 dk · 310 bin token · seviye standart · 3 dokunuş · +412/−37 satır · denetim 2/2/0 · uyarı 1: toplam token`
