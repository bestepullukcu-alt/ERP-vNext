# MDM-0220-DL1 — mevcut şirketlerin onay durumu aktarımı için sahip kararı

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı, iki soru)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
dayanak: Beste'nin yerel ölçümü ve önerisi (CT · Destek aracılığıyla, 2026-11-19); karar kaydı mdm-0220-dl1-platform-reader-owner-decision-01.md

## Durum

Beste yerelde ölçtü: `mdm_legal_entities` içinde 42 şirket (41 Active, 1 Suspended); hiçbirinde `ApprovalStatus` alanı kayıtlı değil. `LegalEntity.ApprovalStatus` varsayılanı Draft olduğundan MDM-0220-DL1 sonrası hepsi DRAFT okunur ve Platform `MdmLegalEntityShortCodeReader` (MOD-0040-FU02) tüm mevcut şirketlerde kayıt kodu, birim ve pozisyon oluşturmayı 422 `LEGAL_ENTITY_NOT_ELIGIBLE` ile reddeder. Beste'nin önerisi: bir kerelik eski kayıt aktarımı ve salt-okunur sayım betiği DL-1 PR'ında. FU-RCS-15 PR'ı 24 Kasım'da hazır; birleştirme DL-1'den sonra, ikisi aynı sürümle canlıya.

## Karar 1 — aktarımın yeri

Seçenekler: "Pakete ekle, aynı işte (Önerilen)" · "Ayrı küçük paket".
Karar: "Pakete ekle, aynı işte (Önerilen)".
MOD-0220 §22 aktarım ve sayım betiğiyle revize edilir, bağımsız incelemeden geçer ve Beste yeniden onaylar; işçi tek seferde yapar. MDM-0220-DL1 PR hedefi 24 Kasım'dan 26 Kasım'a kayar; FU-RCS-15 aynı güne alınır.

## Karar 2 — askıdaki ve arşivlenmiş şirketler

Seçenekler: "Onaylı yaz (Önerilen)" · "Taslak bırak".
Karar: "Onaylı yaz (Önerilen)".
Aktarım, silinmemiş ve onay durumu alanı kayıtlı olmayan her şirketi, işletme durumu Active, Suspended ya da Archived ise APPROVED yazar; hiç etkinleşmemiş (Draft işletme durumlu) kayıtlar DRAFT kalır. Onay durumu ile işletme durumu ayrı kalır; askıdaki şirket Platform'un etkinlik şartı yüzünden yine kod alamaz. DRAFT, SUBMITTED ve REJECTED yalnız yeni akıştan gelir. Aktarım denetim kaydına "eski kayıt aktarımı" notuyla sistem aktörüyle düşer.

## Sonuç

- Talimat v1.4 dağıtılmaz; paket revizyonu ve yeniden onaydan sonra talimat v1.5 yazılır, yeniden incelenir ve kapıdan geçer.
- Sayım betiği "kaç şirket aktarıldı / kaç gerçekten onay bekliyor" sayısını verir; yerel ve test ortamında Beste'nin ekibi, canlıda Beste koşar.
- Bu karar kod, commit, push ya da dağıtım izni değildir.
