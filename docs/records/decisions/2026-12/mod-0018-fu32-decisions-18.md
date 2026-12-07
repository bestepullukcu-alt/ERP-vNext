# MOD-0018-FU32 — sahip kararları 18 (DL-6 (a) sırası)

Bu bir ek kayıttır. 01…17 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-07).
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi (onaylayıcı listesinde GMG-ERP).
- **Paket sürümü:** rev 4.2, sha256 `43130db8b940bff25d7d57ca34378e89d193505acc7d0e08669025ebbb162e2a` (main'de onaylı, approvals.tsv:156).

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 20 | DL-6 (a) (`warehouse.layout-view.read` FU31 depo profiline) **tek başına** bir iş paketi olur: AUTH-FU32-DL6A. DL-1'in C-1 / C-2 / C-10 kısmıyla birleştirilmez; kendi dalı ve kendi PR'ı olur. Auth kuyruğunda DL-0 (#497) main'e girdikten sonra ilk iştir; Yük planlama, Tedarikçi değerlendirme ve MOD-0033-FU04 DL-1'in önüne girer. | «Evet, tek başına» | CT · Destek sohbeti, aktarılan | 2026-12-07 |

## Soru nasıl soruldu

- **Soru:** "3D izni (DL-6a) #497'den hemen sonra tek başına sıraya girsin mi?" Seçenekler: "Evet, tek başına" / "DL-1 ile birlikte".
- **Dayanak:** paket "Teslim dilimleri" (DL-6 (a) DL-1'den bağımsızdır, FU02 DL-1'den önce main'e girer; MVP-1 sahibinin "tek Auth
  değişikliği" isteği kayıt 10'da bilgi notudur ve birleştirme seçimi CT dağıtımında sahibe sorulur).

## Sınırlar

- Bu karar işçi başlatma, push, PR ya da main'e birleştirme izni değildir; onlar sahibin ayrı sözüyle olur.
- DL-6 (b) (C-11…C-13) DL-1'e dayanır ve bu iş paketine girmez.
- Kayıt 17'nin DL-6 kabul koşulları (1, 2, 4, 7, 8) bu iş paketinde geçerlidir; K-19 DL-6 (a)'nın kodunu engellemez (paket dilim
  kapıları) ve açık kalır.

Bu kayıt commit'ten sonra değiştirilmez.
