# Şablon — takımın kısa formları

Kim kullanır: takım sohbeti (`.ees/cards/lane.md`). `<…>` alanları doldurulur. Örnek satırlar Legal Entity (MOD-0220)
içindir; FU01, L-3, kayıt kimlikleri ve özet değerleri uydurmadır. Kayda giden her satır kule komutunun 200
karakter kuralına uyar.

## 1. İşçi brifi
```text
Dilim: DL-<n> "<kısa ad>" · iş <i>/<toplam> · dal: <işçinin yerel dalı>
Hedef: <tek cümle>
Sınırlar: yalnız <dosya ya da klasör listesi>; paketin <bölüm adı>; kural haritası satırı: <satır>; başka modül gerekirse dur, takıma sor
Çıkış ölçütü: <AC-n listesi> testleri yeşil (test adında [<ID>:AC-n])
Canlı deneme: takım sohbeti yapar | <yok: neden>
Seviye ve efor: <üst|standart|hafif> · <efor>
```
Örnek: `Dilim: DL-2 "LE düzenleme ekranı" · Hedef: düzenleme ekranı · Sınırlar: _Layout.cshtml'e dokunma · Çıkış: AC-4…AC-6 yeşil · Canlı deneme: takım`

## 2. Denetçinin kapsam satırı
```text
Kapsam: <dal> @ <kayıt kimliği> · paket <yol> · standart: <ölçüldüğü standart> [· hata kaydı ya da paket satırı: <…> (küçük düzeltme)]
```
Örnek: `Kapsam: lane/mod-0220-legal-entity-fu01-dl2 @ 3f2a9c1 · paket …/MOD-0220-FU01-legal-entity-tax.md · standart: kiracı, yetki, dil`

## 3. Beş satırlık teslim notu (işçi → takım)
```text
1. İş <i>/<toplam> "<kısa ad>" — bitti | engel | durduruldu
2. <dal> @ <kısa kayıt kimliği> · <dosya sayısı> dosya · +<eklenen>/−<silinen>
3. Kanıt: <koşulan komut> → <sonuç>
4. Açık nokta: <tek cümle> | yok
5. <süre> dk · <token> token · seviye <üst|standart|hafif> (ölçülemeyen: bildirilmedi)
```
Örnek 3. satır: `Kanıt: dotnet test …MdmService.Tests → 48/48; GET /api/v1/legal-entities kiracı A 200, kiracı B 404`

## 4. Paket onay mesajı (sahibe)
```text
Paket: <ID> — <ad> @ <kayıt kimliği>
Özet değerleri: onaya bağlı kısım <değer> · süreç kısmı <değer>
Ön uygunluk: <engel sayısı> engel, <not sayısı> not — <notlar, tek satırda>
Riskli mi: evet (<neden>) · ikinci aracın sonucu: <…> | hayır
Açık soru: <n>
Paket onaylansın mı?
1 Onayla (Önerilen: <tek cümlelik neden>) · 2 İkinci araca baktır · 3 Geri gönder
```
Örnek: `Paket: MOD-0220-FU01 — Legal Entity vergi bilgisi @ a1b2c3d · 0 engel, 2 not · riskli değil · açık soru 0`

## 5. Dilim kabul mesajı (sahibe)
```text
DL-<n> "<kısa ad>" teslime hazır · <dilim dalı> @ <kayıt kimliği>
Testler (birleşik): <komut> → <sonuç> · ölçütler: <AC-n listesi> her biri bir teste bağlı
Canlı deneme: <ne denendi, sonuç, ekran görüntüsünün yolu> | yapılmadı (<neden>)
Denetim: <UYGUN|KOŞULLU|UYGUN DEĞİL> · itiraz: <…> | yok
DL-<n> için sözünüz: Kabul · Geri gönder
```
Örnek: `DL-1 "LE vergi alanları" teslime hazır · 48/48 yeşil · AC-1…AC-3 bağlı · denetim UYGUN · Kabul · Geri gönder`

## 6. Küçük düzeltmenin beş girdisi (takım kaydına, ayrı ayrı)
```text
takım: · durum · <zaman> · belirti: <…>
takım: · durum · <zaman> · teşhis: <kök neden>
takım: · durum · <zaman> · kapsam: <dosyalar>; küçük düzeltme sınırının dört koşulu tutuyor
takım: · durum · <zaman> · yeniden üretme: <test adı> önce kırmızı
takım: · bitti · <zaman> · sonuç: <test adı> kırmızıdan yeşile, <kayıtlı değişiklik>
```
Örnek: `takım: · bitti · 2026-11-28 15:10 · sonuç: LE listesinde çift kayıt testi kırmızıdan yeşile, b4c5d6e`

## 7. Sahibe dilim raporu (her dilim sonunda, tek mesaj; kalıcı şablonu 12. başlıkta)
```text
<Modül adı> (<ID>) · <ne için, tek cümle> · ilerleme <n>/<N> dilim
Biten: <…>
Çalışan: <…> | yok
Sırada: <…>
Sizden istenen: <tek şey> | Şu an sizden bir şey beklenmiyor.
Ölçüm: <süre> · <token> · seviye <…> · <dokunuş> dokunuş (ölçülemeyen: bildirilmedi)
```
Örnek: `Legal Entity (MOD-0220) · vergi bilgisi eki · 1/3 dilim · Biten: DL-1 kabul edildi · Sırada: DL-2 · Sizden istenen: L-3 adımının sorusuna cevap`
