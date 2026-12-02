# Şablon — kendi yazdığımız süreç taslağı

> **Not:** Süreç mühendisliğinin son şablonu gelince bu dosya ona uyar. Bugün karşı tarafa gönderdiğimiz şablon taslağının
> (sürüm 0.1, 20 Kasım 2026) A–H kısımlarını izler; eski tek sayfalık şablondan yalnız roller, iş kuralları ve istisnalar
> eklendi; ikinci bir süreç şablonu tutulmaz.

## Kullanım
- **Ne zaman:** hiç süreç belgesi yok ve sahip "taslak yazılsın" dedi (`.ees/skills/plan/SKILL.md` "Üç iş", 3). Taslak
  öneridir: diğer birimin belgesi gelince taslağı geçer, fark sahibe sorulur.
- **Yer:** depo dışında, değişim kökünde `own/<mvp>/` (`.ees/standards/inbox.md` IB2); kayıttaki ad `<mvp>/process-<ad>`, MVP'ye bağlı olmayan süreçte `no-mvp/process-<ad>`.
- **İlk iki satır** planlama komutunun istediği gibidir: sınıf ve sürüm; sonra "EES pilot taslağı, diğer birimin onayı yok;
  öneridir."
- **Doldurma:** adım anahtarı `<SÜREÇ KISALTMASI>-<nn>` (ör. `SF-04`), değişmez, yeniden numaralanmaz, kaldırılanı tekrar
  kullanılmaz, yeni adım en büyük numaranın bir fazlası; düz iş dili; kişi adı yok, rol var; her eşik "örnek" diye
  işaretlenir; her adım tek satır. Hiçbir satır 4.096 karakteri geçmez: tarama daha uzun satırı keser ve belge
  kayda girmez; tabloya sığmayan metin tablonun altına yazılır.
- Modül kimliği uydurulmaz: Blueprint'te olmayan modül "aday" yazılır. Köşeli alanlar doldurulur, açıklama satırları silinir.

## Biçim (kopyala, doldur)

```markdown
Sınıf: Internal · Sürüm: <N>
EES pilot taslağı, diğer birimin onayı yok; öneridir.
Taslak · Tarih: <YYYY-AA-GG> · Süreç sahibi rolü: <rol>

# <Süreç adı, iş dilinde>

Blueprint'te / SAP'de / Oracle'da nasıl: <tek satır>

## A. Adım tablosu
"Kim": Kişi · Ajan · Ajan, kişi onayıyla. "Ajan": adımı yürüten ajanın kimliği ya da rolü; ajan yoksa "—".

| Adım anahtarı | Ne olur | Kim | Ajan | Modülün işlemi (iş diliyle) | Girdi ve çıktı | Kaydın sahibi modül |
|---|---|---|---|---|---|---|
| | | | | | | |

## B. Onay durakları ve eşikler
| Durak (adım anahtarı) | Koşul | Onaylayan rol | Süre aşımında ne olur |
|---|---|---|---|
| | | | |

## C. Ajanın asla yapmadıkları
- <her biri bir madde>

## D. Adım başına yazma düzeyi
Okuma · taslak · onaylı yazma; ilk aşamada yalnız okuma ve taslak. Onaylı yazma (onay kalemi açmak dahil) henüz açık değil.

| Adım anahtarı | Yazma düzeyi | Not |
|---|---|---|
| | | |

## E. Nöbetçi kip (yalnız kullanılıyorsa; yoksa "kullanılmıyor")
İki biçim: kişinin atadığı kalem (kişi talep eden kalır; yetki yalnız o kalem için) · kural ya da zamanlayıcı (talep eden,
kuralın adı belli sahibidir).

| Biçim | Tetikleyici (atama, olay ya da saat) | Talep eden rol | Günlük hacim sınırı | Taslak kime düşer |
|---|---|---|---|---|
| | | | | |

## Kim kullanabilir
Ajanı çağırabilecek roller ve şirketler; genel ajan herkese açıksa "herkes", kısıt varsa burada.

## F. Açık kabul senaryoları
Düz yol, hata, "ajan reddetmeli", "ajan kişiye sormalı". Bağımsız değerlendiricinin gizli test kümesi buraya yazılmaz.

| # | Senaryo | Beklenen |
|---|---|---|
| 1 | | |

## G. Kayıt ve veri
- Hangi adımlar iz kaydına hangi adım anahtarıyla yazılır:
- Süreçte geçen kişisel veriler:
- Model sağlayıcısına gitmemesi gereken veriler:
- Saklama süresi (konuşma ve taslak kayıtları; asıl kayıt iş kalemindedir):

## H. Sürüm ve sınıf
- Sınıf ve sürüm ilk satırdadır; tarih ve süreç sahibi rolü üçüncü satırdadır.
- Süreç değişirse belge yeni sürüm alır; fark EES sahibine gider, ek iş onun kararıdır. Var olan adım anahtarları
  değişmez; yeni adım en büyük numaranın bir fazlasını alır; kaldırılan adımın anahtarı bir daha kullanılmaz.

## Roller
| Rol | Ne yapar | Hangi izinle (iş dilinde) |
|---|---|---|
| | | |

## İş kuralları
- K1. <Adımlardan bağımsız, her zaman doğru kalan kural; kullanıcının gördüğü sonucu değiştiren kural da buradadır.>

## İstisnalar
Yalnız kullanıcının ya da işin gördüğü istisna; teknik istisna paketin kabul ölçütüdür.

| # | Hangi adımda | Durum | Ne olur |
|---|---|---|---|
| X1 | | | |
```
