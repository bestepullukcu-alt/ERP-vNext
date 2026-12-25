# MOD-0251 sürüm 8: ne değişti

> **Taslaktır; bağımsız incelemesi yapılmadı.** Tam metin: `MOD-0251-NEXT-REV-ENCRYPTED-FIELDS-DRAFT.md`. Pakete girecek metnin sha256'sı: `33036bf6d7c5d2f84847826dcbaa7530a9c34470c1692664cb4532514a01ad00`.

**Kısaca.** Ayşe'nin doğum tarihi, kişisel e-postası ve telefonu veritabanında şifreli durur; veritabanını ele geçiren kişi okuyamaz. İK aynı doğum tarihini yazınca sistem Ayşe'yi yine bulur.

## İstekleriniz nerede karşılandı

| İstek | Karşılığı | Ölçen madde |
|---|---|---|
| Üç alan şifreli saklansın | "Şifreli alanlar" bölümü. **A-13 "sahip onayı bekliyor" yazar**; sahibin 24 Aralık kararını («ayrı izin yeterli») değiştirir | AC-84 |
| Taslak, çalışan ve geçmişin eski/yeni değeri | Üçünde de şifreli; değer başka kayda ya da kiracıya taşınırsa açılmaz | AC-84, 85, 91 |
| Doğum tarihi için arama özeti; açık dizin kalksın | Anahtarlı, kiracıya bağlı özet. Kişisel e-posta da benzer kişi ölçütü olduğu için onun da özeti var | AC-87, 90 |
| Anahtar nerede durur, nasıl değişir | Her ortamın gizli ayarında, iki ayrı anahtar; ikinci kopya parola kasasında. Dört adımlı değişim yazılı. Anahtar yok ya da yanlışsa servis açılmaz | AC-86, 88 |
| İlk parçanın süresi | 7–11 saatten **11,25–17,75** saate çıktı | — |
| İnceleme satırı onaydan önce ya da birlikte | Kontrol listesinde | — |
| Canlıda replica set birlikte ölçülsün | Kontrol listesinde; DL-1 canlıya çıkmadan | AC-78 |
| Veritabanı ve yedek diski yine doğrulansın | Kontrol listesinde; ad, soyad ve iş e-postası açık kalıyor | — |

## Başka ne değişti

- **Sürüm 7'nin içeriği de burada:** numara onaydan önce kaydedilir, onay sırasında pozisyon silinemez. Onu ayrı tutmanın tek nedeni sürüm 6'nın onayını korumaktı; o onay iptal edildi. Böylece ikinci bir onay gerekmez.
- **Numara neden 8:** 7 adı, incelenmiş başka bir metne aittir (`9a42a2aa…`). Aynı numara iki metni karıştırırdı.
- **Dokunulmadı:** ekranlar, izinler, uçlar, onay akışı, öteki modüller. Paket dosyası hâlâ sürüm 6'dır.

## Bilmeniz gerekenler

- Anahtar ve kasadaki kopyası birlikte kaybolursa bu üç alan **geri getirilemez**.
- Depoda hazır şifreleme kodu yok; HCM içinde yazılacak. Var olan parça, gizli ayar okuyucusudur.
- Canlıda bu alanları açık taşıyan eski kayıt varsa servis açılmaz. Sayı **ölçülmedi**; dağıtımdan önce sayılır.
- Gerekçe kutusuna elle yazılan kişisel bilgi şifrelenmez.

## Süre (saat, tahmin)

| Parça | Sürüm 6 | Sürüm 7'den | Şifreleme | Sürüm 8 |
|---|---|---|---|---|
| DL-1 | 7–11 | 0 | +4,25–6,75 | **11,25–17,75** |
| DL-2 | 5–7 | 0 | +0,25–0,5 | **5,25–7,5** |
| DL-3 | 5,5–8,5 | 0 | +0,5–0,75 | **6–9,25** |
| DL-4 | 7–10 | +1,5–2,5 | 0 | **8,5–12,5** |
| DL-5 | 7–11 | +2,5–4,25 | +0,5–0,75 | **10–16** |
| DL-6 | 4–6 | +0,5–1 | 0 | **4,5–7** |
| **Toplam** | 35,5–53,5 | +4,5–7,75 | +5,5–8,75 | **45,5–70** |

**10 Ocak:** tarih tutabilir ama pay daralır. Şifreleme plana yaklaşık 9,3 saat ekler; pay 18,2 saatten yaklaşık 8,9 saate iner. Kodun bitişi 6 Ocak'tan 7 Ocak'a kayabilir (çıkarım; sıra yeniden hesaplanmadı).
İlk parça 27 Aralık'ta başlayacaktı; onayın geciktiği her gün bunu da kaydırır. DL-1…DL-4 iş metinleri yeni metne göre yenilenmelidir.

## Karar isteyenler

1. **A-13 (sahip):** üç alan şifrelensin mi? Öneri: evet.
2. **A-18 (sahip):** anahtarı kim üretir ve saklar? Öneri: yayın sorumlusu üretir; ikinci kopya parola kasasında, iki kişinin erişimiyle; yılda bir ve sızıntı şüphesinde hemen değişir.
