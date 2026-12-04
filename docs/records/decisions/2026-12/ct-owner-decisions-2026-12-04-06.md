# CT sahip kararları — 2026-12-04 (06) (Beste) — MOD-0147 D-17 açık soruları (O-147-1…O-147-15)

- **Tarih:** 2026-12-04. **Karar veren:** Beste, sohbette seçenekli yanıtlarla (AskUserQuestion). Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` D-17 revizyonu (LF sha256 `8db0c0ea…`, commit `2e9712ce0`) §22.11.

| # | Konu | Karar |
|---|---|---|
| WW-1 (O-147-1) | Menü yeri | Satın Alma grubunda "Tedarikçi Performansı" altında iki girdi (manifest `Domain` = `Procurement`). |
| WW-2 (O-147-2, O-147-11) | Dışa aktarma | Karne **ve** değerlendirme listelerinde; **CSV + Excel** (MOD-0185 VV-1 emsali; ortak liste bileşeni değişmez). |
| WW-3 (O-147-3) | `submittedAt` | Varsayılan pencere açılış anı, geçmiş serbest, **gelecek yasak, 5 dakika pay** (MOD-0185 TT-1 emsali); ekran ve servis. |
| WW-4 (O-147-4) | Sütun sıralaması | **Kabul** (E-8 sıralama eki). |
| WW-5 (O-147-5) | Şirket okuma izni olmayan okuyucu | Sayfada **tek açıklama**; liste çalışır. |
| WW-6 (O-147-6) | MOD-0140 `listSuppliers` imleç hatası | **MOD-0140'ta ayrı düzeltme işi** (merkezde, NN-6); MOD-0147 DL-4 canlıya ondan önce çıkmaz. |
| WW-7 (O-147-7) | Değerlendiren rol | **İki yol:** Roller → İzinler ile elle atama + modül **rol şablonu**. Şablon Auth değişikliğidir: XMC-001 onayı Ali'ye (GMG-ERP) yazılı sorulur; o gelene kadar ayrı kapılı alt madde (MOD-0185 TT-6 deseni). |
| WW-8 (O-147-8, O-147-12) | Satın alma sözleşmesi (D2) | Tek yazıcı **merkez CT**. Sürüm sınıfı ve numarası bu CT'de belirlenir ve paket revizyonuna yazılır. |
| WW-9 (O-147-9) | RCS-001 görünen kod | **Ayrı revizyon**; D-17 dışında. |
| WW-10 (O-147-13) | Natig'e bilgi (MM-1) | Beste: **verildi.** |
| WW-11 (O-147-14) | Önceki karneler | En çok **12** satır. |
| WW-12 (O-147-15) | Geliştirici | **Merkez.** |

Açık: O-147-10 (onay satırının notu — Ali / Beste; öneri "D-17: DL-3, DL-4; DL-1, DL-2 main'de"). WW-6 için MOD-0140 düzeltme iş notu CT tarafından açılır.
