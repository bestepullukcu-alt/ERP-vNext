# MDM-0220-DL1 — işaretli kiracıda kalan taslak satır için çare (sahip kararı)

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
dayanak: §22 revizyonu tur 2 incelemesi docs/records/reviews/MOD-0220/2026-11-19-69402708-son-bakis.md, F-11

## Durum

Aktarım kiracı başına bir kerelikdir (tamamlanma işareti). Geri dönüş ya da dondurma ihlalinde eski kod işaretli bir kiracıda bir şirketi yeniden DRAFT yazabilir; satır kalıcı taslak kalır, Platform'da 422 alır ve yeniden yayın süresiz durur.

## Seçenekler

1. İşareti sil, yeniden aktar (önerilen)
2. Gerçek onay akışını bekle

## Karar

"İşareti sil, yeniden aktar (Önerilen)".

## Sonuç

- Çare bir işletme adımıdır, kod değişmez: sahibin kararı ve bir karar kaydıyla, adı verilen kiracının tamamlanma işareti elle silinir; servis bir sonraki açılışta o kiracı için aktarımı yeniden yapar ve her satır için makbuz yazar.
- Adım paketin canlı sırası bölümüne yazılır: kim siler (canlıda sürümü koşan kişi), hangi kayıtla, silmeden önce ve sonra sayım (`--dry-run` / `--verify`).
- Bu karar kod, commit, push ya da dağıtım izni değildir.
