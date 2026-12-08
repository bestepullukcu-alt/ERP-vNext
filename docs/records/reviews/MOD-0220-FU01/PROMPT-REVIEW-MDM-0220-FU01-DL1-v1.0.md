PROMPT İNCELEME KAYDI v1
wp: MDM-0220-FU01-DL1
prompt: MDM-0220-FU01-DL1-P v1.0
prompt-sha256: 516da94bfea74988be42547f3832da5be14ea95e0f8054750b91690c0d260f25
kaynak-paketi-sha256: ölçülemedi (Expected HEAD yer tutucu; dolunca yeniden ölçülecek)
yazar: CT · Ürün ana verisi
inceleyen: bağımsız alt ajan a205c625e3c6bd8ab (S-54, geçmişsiz, talimatın yazarı değil), Opus 5.5
tarih: 2026-11-30
ölçüm tabanı: chore/ct/mdm-ct-02 @ 50a3ef58e; kabul betiği sha256 571ae54b…; MOD-0220-FU01 paketi 4688fe91…; MOD-0220 paketi 0227b308…; yalnız prompt_gate.py pack koşuldu

kontrol sözleşme: tamam — alıntılar execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md ile birebir (AC-1…12, 15, 17…20; DL-2 dışarıda); execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md §22.3, §22.3.1 B.6, §22.6a atıfları tutuyor.
kontrol dosyalar: tamam — İzinli yollar execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md §21 N-7 DL-1 yolları + kanıt dizini; betik kümeleri aynı.
kontrol ct-onayı: tamam — execution/approvals/approvals.tsv:103 (4688fe91, HIGH, bestepullukcu-alt, 2026-11-19); kuyruk READY, MDM-0220-DL1'e bağlı; inceleme UYGUN.
kontrol kabul: eksik — kapsam tabanı Expected HEAD'e eşit olamaz (F-1); sabotaj koşularında kendi Mongo denetimi yok (F-2); geri kalan yapı execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md §18 ile bire bir.
kontrol durma: eksik — betik commit'i ile Expected HEAD arasında MDM src commit'i olmaması koşulu yok (F-1); öbür koşullar execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md ile yeterli.
kontrol risk: tamam — HIGH; kiracı, yetki, denetim execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md ile uyumlu; açık sorular güvenli tarafta.

bulgu: engelleyici · açık · F-1 — Kabul betiğinin kapsam tabanı betik commit'inden sonraki ilk MDM commit'inin ebeveyni; MDM-0220-DL1 kodu sonra gireceği için taban Expected HEAD'e eşit olamaz, kabul her durumda kırmızı biter.
bulgu: kritik · açık · F-2 — Sabotaj koşularında OWNED_TEST_MONGO denetimi yok; kendi veritabanı başlamazsa sabotajlar ölçülmeden tuttu sayılır.
bulgu: diğer · açık · F-3 — Bir sabotaj işaretinin yeri belirsiz (etkinleştirme filtresi).
bulgu: diğer · açık · F-4 — Bir HTTP testinin oluşturma mı güncelleme mi ölçtüğü yazılı değil.
bulgu: diğer · açık · F-5 — Etkinleştirmenin onay durumuna dokunmadığını ölçen test yok.
bulgu: diğer · açık · F-6 — Ortak dosyalarda önceki işin satırlarının silinmediği ve çağrı sırası ölçülmüyor.
bulgu: diğer · açık · F-7 — İki ret yolunda ret kodu sırası tutarsız.
bulgu: diğer · açık · F-8 — İşlemsiz yol ölçümü için emsal yazılı değil.
bulgu: diğer · açık · F-9 — Betikte numara farkı.
kritik-açık: 1
engelleyici-açık: 1
sonuç: DÜZELT — açık engelleyici 1, kritik 1; dağıtım yok
