# Şablon — kulenin sahibe raporu

Kim yazar: kule (kart T37). Ne zaman: açılışta ve durum sorulunca; her seferinde tek mesaj. Sıra değişmez:
Sizden istenen · Kule · Hatlar · MVP · Biten · Sırada · Ayrıntı. Hat tablosu "Çalışan"ın yerini tutar.

## Doldurma kuralları
- **Sayılar elle yazılmaz, tahmin edilmez.** Hat başına sayılar hattın kayda yazdığı bildirimden aynen alınır; bildirilmeyen
  alana "bildirilmedi" yazılır (başka araçtaki hat yalnız ölçebildiğini bildirir). Hat sayısı ve MVP sayısı
  kayıttan okunur. Yaklaşık işareti (~) yok.
- **Sizden istenen:** tek iş, dosya yoluyla; onaysa cümlesi ve nereye yazılacağı da. Yoksa "Şu an sizden bir şey gerekmiyor."
- **Kule:** tek satır: izlenen hat sayısı, kaydın son okunduğu saat, devir yakın mı.
- **Hatlar tablosu:** hat başına bir satır.
  - Hat: modülün sade adı; kod yazılırsa ne olduğu da.
  - İlerleme: 8 kutulu çubuk ve "n/N parça", hattın bildirdiği gibi; bildirmediyse "bildirilmedi".
  - Durum: 🟡 sizi bekliyor · 🟢 çalışıyor · 🔴 haber alınamadı (kayıttaki süreden uzun sessiz; son girdi
    "bekliyor" ise "bekliyor (N saattir)") · ⏸ durdurma istendi (teyit gelene dek: durduranın "durduruldu" girdisi ya da
    sahibin aktarımıyla kulenin notu) · ✅ bitti (hattın "bitti" bildirimi; kabul değildir, kabulü adı belli kişi verir).
  - Son haber: hattın son bildiriminin saati.
  - Tahmini bitiş: yalnız hat bildirdiyse, "tahmini" diye; bitmiş adımların ölçülen süresine dayanır. Yoksa "—".
- **MVP:** grup varsa grup başına bir satır ("MVP-…: 3 modülden 1'i bitti"); grup yoksa bölüm yazılmaz.
- **Biten:** kayıttaki son rapor saatinden beri bitenler, saatiyle. **Sırada:** tabloda görünen her hat için bir satır.
- **Ayrıntı (isteyen için):** hat başına biten iş · hata · süre · token · maliyet, bildirimin dosya yoluyla; ayrıca kulenin kendi oturumunun süresi ve token'ı, ölçüm aracından. Altında tek satır
  pilot hedefleri: dilim (modülün bir iş parçası) ≤5 iş günü · ≤3 dokunuş (insanın araya girdiği an) · otomatik kontroller
  (CI) ilk denemede yeşil; her hat için hattın bildirdiği "tuttu", "tutmadı: <hangisi>" ya da "bildirilmedi".
- **Eski bilgi:** bu turda okunmayan bilgiye, geçtiği her yerde aynı biçimde "eski bilgi, <saat>" yazılır.
- **Dil:** sade Türkçe; kısaltma ilk geçtiği yerde açılır.

## Biçim

```
**Sizden istenen:** <tek iş> → <dosya yolu>
**Kule:** <n> hat izleniyor · ortak kayıt <saat>'te okundu · devir: <gerekmiyor | yakın, öneriyorum>

| Hat | İlerleme | Durum | Son haber | Tahmini bitiş |
|---|---|---|---|---|
| <modül adı> | ▓▓▓▓░░░░ n/N parça | <durum> | <saat> | <tahmini gün | —> |

**MVP:** <MVP adı>: <N> modülden <n>'i bitti
**Biten:** <iş> (<saat>) | yok
**Sırada:**
- <hat>: <bir sonraki adım>

Ayrıntı (isteyen için): <kurallardaki gibi>
```

## Örnek (uydurma değerler)

```
**Sizden istenen:** Kurullar hattının sorusunu cevaplamak: toplantı tutanağı zorunlu mu? → <hat kaydının yolu>
**Kule:** 3 hat izleniyor · ortak kayıt 14:20'de okundu · devir: gerekmiyor

| Hat | İlerleme | Durum | Son haber | Tahmini bitiş |
|---|---|---|---|---|
| Kurullar ve komiteler | ▓▓░░░░░░ 1/4 parça | 🟡 sizi bekliyor | 13:55 | — |
| İzin talepleri | ▓▓▓▓▓░░░ 5/8 parça | 🟢 çalışıyor | 14:05 | tahmini Perşembe |
| Masraf formu | bildirilmedi | 🔴 haber alınamadı | dün 22:10 | — |

**MVP:** MVP-Örnek: 3 modülden 0'ı bitti
**Biten:** İzin talepleri: onay ekranı parçası bitti (11:40).
**Sırada:**
- Kurullar ve komiteler: cevaptan sonra paket taslağı.
- İzin talepleri: raporlama ekranı.
- Masraf formu: geliştiriciye durum sorulur.

Ayrıntı (isteyen için):
İzin talepleri: 5 biten iş · 1 hata · 6 sa 40 dk · 2,1 milyon token · maliyet bildirilmedi (<dosya yolu>)
Kurullar ve komiteler: bildirilmedi
Masraf formu: bildirilmedi
Kule: 25 dk · 310 bin token
Pilot hedefleri: İzin talepleri: tuttu · Kurullar ve komiteler: bildirilmedi · Masraf formu: bildirilmedi
```
