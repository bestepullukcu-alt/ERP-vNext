# MOD-0220-FU01 — açık kararlar AK-3, AK-4, AK-5 ve hedef tarihler için sahip kararı

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı, dört soru)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
dayanak: paket `execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md` @ 4688fe91d56a9997909cac0f9fe7fe6cdd7f2269d003de462129f5b8d0f5bb05; onay satırı #453 ile main'de (merge 7b87f4095, birleştiren bestepullukcu-alt). Beste, AK-3/4/5'in pakete değil karar kaydına yazılmasını istedi; paket değiştirilmez.

## AK-3 — Platform defteri ↔ MDM uzlaştırması

Karar: "İzin ver (Önerilen)".
Anahtar açılmadan önce Platform kayıt kodu defterinde yalnız okuma yapan uzlaştırma sorgusu koşulur. Sorguyu Platform sahibi koşar, sonucu Beste kabul eder; hiçbir kayıt değişmez. M1/M2/M3 türünden uyuşmazlık çıkarsa anahtar açılmaz (paket §23 adım 2–3b).

## AK-4 — kısa kod kalıbının MDM giriş kuralı olması

Karar: "Önce ölç, ayrı iş (Önerilen)".
Bu pakete girmez. Önce mevcut kiracı verisinde kalıba (`^[A-Z]{2,5}$`) uymayan kısa kod sayısı ölçülür; kural kararı ayrı bir takip işinde verilir.

## AK-5 — onaylayan ve ikinci kişi

Karar: "Onaylayan siz, ikinci Beste (Önerilen)".
Modül PR'ında onaylayan sahip (GMG-ERP), ikinci insan Beste (bestepullukcu-alt).

## Hedef tarihler

Karar: "24 Kasım / 4 Aralık (Önerilen)".
- MDM-0220-DL1 (MOD-0220 §22: şirket kaydı okuma yanıtına onay durumu alanı; dört finans DL-1'i bunu bekliyor): PR hazır 2026-11-24.
- MOD-0220-FU01: DL-1 (arka uç) PR hazır 2026-12-02; DL-2 (ekran + 7 dil) PR hazır 2026-12-04.
- Sıra: önce MDM-0220-DL1, sonra FU01. Tarihler PR'ın hazır olmasını gösterir; birleştirme ikinci kişiye bağlıdır.

Bu karar kod, commit, push ya da dağıtım izni değildir.
