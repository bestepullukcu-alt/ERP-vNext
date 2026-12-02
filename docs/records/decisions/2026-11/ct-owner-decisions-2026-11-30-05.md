# CT sahip kararları — 2026-11-30 (5) (Beste)

- **Tarih:** 2026-11-30. **Karar veren:** Beste, sohbette: "hepsi önerin gibi, PR açabilirsin, filoyu durdur birleştir". Bu kayıt kod izni değildir.

## 1. MOD-0190 r5 incelemesinden doğan üç karar

| # | Konu | Karar |
|---|---|---|
| S-A | Kaynağı `Superseded` olan planda önceden alınmış snapshot'a yeni imza | **Kabul edilir**; ekranda "yeni talep revizyonu var" uyarısı gösterilir. Yeni capture reddi (S-2) değişmez. |
| S-B | "Kaynağı geçersiz" işaretini hangi okuma koyar | Yalnız tek planın görüntülenmesi (`getSandopPlan`); liste uçları koymaz. |
| S-C | Yeni hata kodu ve `sourceInvalidated` alanı için sözleşme | SANDOP-CAPACITY için **eklemeli sürüm ayrı iş olarak** açılır (yalnız ekleme). O sürüm onaylanana kadar ona bağlı kabul ölçütleri pakette "kabul edilemez" diye listelenir; MOD-0190'ın geri kalanı ilerler. |

## 2. MOD-0141…0145 Revizyon 2 — altı karar

| # | Konu | Karar |
|---|---|---|
| R-1 | Yeni izinlerin rolleri | `procurement.requisitions.approve` ve `procurement.sourcing.evaluate` → **Satın Alma Yöneticisi** rolü; iki güncelleme izni → bugün ilgili oluşturma iznini taşıyan roller. Rol şablonu Auth'ta (Ali); Ali'ye bildirilir (XMC-001). |
| R-2 | Revizyondan önce gönderilmiş talepler (`SubmittedBy` boş) | Karar isteği **409** ile reddedilir; kullanıcı talebi yeniden oluşturur. |
| R-3 | Sipariş onayındaki sahte `WF-` kimliği | **Kaldırılır**, aynı revizyonda (talep ile aynı davranış). |
| R-4 | Boş para birimi | Sözleşmedeki kural **siparişte de** geçerli: reddedilir. |
| R-5 | Davranışı değişen mevcut komutlar | **Denetim kaydına bağlanır** (dokunulan komut denetlenir; bilinen borç yalnız küçülür). |
| R-6 | Ürün seçiciler | Geldiğinde bu paketlere **ikinci revizyon** kabul edilir ("paket başına tek revizyon" yalnız bu tur için). |

Kalan yazar soruları (kod adları, hata sıraları, sözleşme sürüm numaraları, dilim numaralaması, ekran adreslerinin koda göre düzeltilmesi, iş paketlerinde eski kod adı) CT tarafından kapatılır.

## 3. MOD-0180 DL-5 — dört teyit ve birleştirme

`from` / `to` ikisi de zorunlu; CSV virgül ayraçlı (BOM + CRLF); kesime yetişme oranı dalganın **kesim gününe** yazılır; oran sözleşmede 0…1, ekranda yüzde. CT kod doğrulaması (Inventory tam takım 2701 yeşil / 0 kırmızı / 4 atlanan) sonrası hatta `--no-ff` birleştirme için filo durdurulur. Canlı tur birleştirmeden sonra.

## 4. MOD-0140 DL-6 canlı turu

7 dilli hata metni (WP-PROC-COMMON-01 ilk dilimi) gelmeden canlı tur yapılmaz; DL-6 kodu ondan önce yazılıp birleşebilir.

## 5. Belge PR'ı

CT kayıtları, MOD-0189 r4 / MOD-0188 r4 / MOD-0140 Rev 9.5 paketleri, incelemeleri ve Ali için onay satırları için push ve PR izni verildi (birleştirme Ali'de).
