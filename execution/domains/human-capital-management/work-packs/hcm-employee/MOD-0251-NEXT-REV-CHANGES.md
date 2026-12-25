# MOD-0251 sürüm 8: ne değişti

> Onaylanacak metin: `execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md`
> sha256: `200ee8f061617618718fe8aec30e901b0027429378b79432a1cf7b6883e4c050`
> **Onay bekliyor.** Son bağımsız inceleme (25 Aralık): **UYGUN**, `docs/records/reviews/MOD-0251/2026-12-25-200ee8f0.md`. Derleme ve test koşulmadı; henüz kod yok.
> İki düşük bulgu açık, onayı engellemez: F-60 (anahtar yenileme ayarı kapalı unutulursa uyarı çıksın; ilk parçanın iş metnine eklenecek) ve F-61 (sayım adımı iki belgede eksik).

**Kısaca.** Ayşe'nin doğum tarihi, kişisel e-postası ve telefonu veritabanında şifreli durur; veritabanını ele geçiren kişi okuyamaz. İK aynı doğum tarihini yazınca sistem Ayşe'yi yine bulur.

## İstekleriniz nerede karşılandı

| İstek | Karşılığı | Ölçen madde |
|---|---|---|
| Üç alan şifreli saklansın; A-13 değişsin | "Şifreli alanlar" bölümü. **A-13 artık karar** (sahip, 25 Aralık); ayrı izin de kalır | AC-84 |
| Taslak, çalışan ve geçmişin eski/yeni değeri | Üçünde de şifreli; değer başka kayda ya da kiracıya taşınırsa açılmaz | AC-84, 85, 91 |
| Doğum tarihi için arama özeti; açık dizin kalksın | Anahtarlı, kiracıya bağlı özet. Benzer kişi ölçütü olduğu için kişisel e-postanın da özeti var | AC-87, 90 |
| Anahtar nerede durur, nasıl değişir | Her ortamın gizli ayarında, iki ayrı anahtar; dört adımlı değişim yazılı. Anahtar yok ya da yanlışsa servis açılmaz. İkinci kopyanın yeri A-18'dir | AC-86, 88 |
| İlk parçanın süresi | 7–11 saatten **12,5–19,5** saate çıktı | — |
| İnceleme satırı onaydan önce ya da birlikte | Kontrol listesinde | — |
| Canlıda replica set birlikte ölçülsün | Kontrol listesinde; DL-1 canlıya çıkmadan | AC-78 |
| Veritabanı ve yedek diski yine doğrulansın | Kontrol listesinde; ad, soyad ve iş e-postası açık kalıyor | — |

## İnceleme ne değiştirdi

- **Eski kayıtların sayımı:** canlıda koşacak sorgu artık yazılı ve test ediliyor. Yalnız sayı yazar; canlıda koşması sahibin ayrı iznini ister.
- **Bozuk kayıt kilitlenmez:** bir değer okunamıyorsa istek iptal edilebilir, geri çekilebilir, geri çevrilebilir. Onay o sırada verilirse istek taslağa döner. Onarım aracı yoktur; sahibi isteği iptal edip yenisini açar.
- **"Aynı kişi" kararı:** doğum tarihi çalışandan taslağa geçerken yeniden şifrelenir.
- **Anahtar değişimi:** yenileme, bütün kopyalar yeni ayara geçtikten sonra başlar; bozuk kaydı atlar ve uyarır.
- **Sürüm 7'nin içeriği de burada:** numara onaydan önce kaydedilir, onay sırasında pozisyon silinemez. Ayrı onay gerekmez.

## Bilmeniz gerekenler

- Anahtar ve ikinci kopyası birlikte kaybolursa bu üç alan **geri getirilemez**.
- Canlıda bu alanları açık taşıyan eski kayıt varsa servis açılmaz. Sayı **ölçülmedi**; dağıtımdan önce sayılır.
- Kişisel e-posta aranırken sorguda açık geçer ve veritabanının yavaş sorgu günlüğüne düşebilir. Gerekçe kutusuna elle yazılan bilgi şifrelenmez.
- Hem veritabanını okuyabilen hem taslak açabilen kişi, tarih deneyerek bir çalışanın doğum tarihini bulabilir.

## Süre (saat, tahmin)

| Parça | Sürüm 6 | Sürüm 7'den | Şifreleme | Sürüm 8 |
|---|---|---|---|---|
| DL-1 | 7–11 | 0 | +5,5–8,5 | **12,5–19,5** |
| DL-2 | 5–7 | 0 | +0,25–0,5 | **5,25–7,5** |
| DL-3 | 5,5–8,5 | 0 | +0,5–1 | **6–9,5** |
| DL-4 | 7–10 | +1,5–2,5 | 0 | **8,5–12,5** |
| DL-5 | 7–11 | +2,5–4,25 | +0,5–0,75 | **10–16** |
| DL-6 | 4–6 | +0,5–1 | 0 | **4,5–7** |
| **Toplam** | 35,5–53,5 | +4,5–7,75 | +6,75–10,75 | **46,75–72** |

**DL-1 neden arttı:** ilk tahmin 11,25–17,75 idi. İnceleme, tek tek bozma koşularını ve yarışlı yenileme işini az saydığımızı gösterdi; aralığı kabul ettik. Windows'ta derleme 3,4, test 2 saniye ölçüldü. Bu yalnız beklemeyi kısaltır, tahminden düşülmedi.

**10 Ocak:** tarih tutabilir ama pay daralır. Şifreleme plana yaklaşık 11,4 saat ekler; pay 18,2 saatten yaklaşık 6,8 saate iner. Kodun bitişi 6 Ocak'tan 7 Ocak'a kayabilir (çıkarım; sıra yeniden hesaplanmadı). Onayın geciktiği her gün bunu da kaydırır.

## Sizden beklenen

1. **«onayla» (iki onaylayan):** yukarıdaki sha256 için; son inceleme UYGUN.
2. **A-18 (sahip):** canlı anahtarı kim üretir ve saklar? Öneri: yayın sorumlusu üretir; ikinci kopya parola kasasında, iki kişinin erişimiyle; yılda bir ve sızıntı şüphesinde hemen değişir. Kod yazımını bekletmez, canlıya çıkışı bekletir.
