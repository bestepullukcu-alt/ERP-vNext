# MOD-0033-FU04 — sahip kararları 01

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı
  (2026-12-03). Bu bir kapsam kararıdır, onay değildir. Paket bağımsız incelemeden geçer ve sahibin kendi «onayla» sözünü ister.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 / Auth sahibi. MOD-0140 tarafı "MVP-2 tarafı" diye anılır.

## Kimlik ön kontrolü

- `verify_module_id.py . --check-id MOD-0033-FU04 --parent MOD-0033 --name "Trusted Supplier Eligibility Consumer Audience"` → OK.
- **Keşif:** `--discover "supplier eligibility service identity audience"` (çıkış 3) dört bulgu verdi. Hiçbiri mükerrer iş değil:
  - MOD-0033-FU03, registry'de ve paket olarak. İlişkili bir paket; FU03 bu işi "ayrı takip" diye dışarıda bıraktı (FU03:117-119).
  - Gateway `suppliers` → 5065. Bu, üretici tarafı.
  - Q502 (MOD-0147). İlgisiz.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 1 | Tedarikçi uygunluk okuması (MOD-0140 DL-7, S-5) için ayrı bir servis audience'ı ve yeni, küçük bir Auth paketi açılır. Kimlik MOD-0033-FU04. | «Evet, açılsın» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Tedarikçi uygunluk okuması için ayrı izin adı ve yeni küçük Auth paketi açılsın mı?"
- **Bağlam:**
  - MOD-0140:375 ve :763 (S-5, AÇIK, sahibi Auth sahibi).
  - FU03'ün "bir audience = bir alıcı" ilkesi (FU03:105-125).

## Öteki tarafın bildirimi (aktarılan)

MVP-2 tarafı 2026-12-03'te şunu bildirdi: MOD-0148 FU01 DL-2 ile MOD-0140 DL-7'nin servis kimliği kısmını FU04'e bağladılar. Satın Alma
alıcı tarafının değişikliğini (XMC-001) kendileri hazırlayacaklar. FU04, Procurement dosyalarına dokunmaz.

## Açık kalanlar

Paketin açık kararları K-1…K-11'dir. Bunlardan biri, bu kaydı isteyen K-11'dir; bu kayıtla kapanır. Paketin öteki K satırları sahibe
ayrıca sorulur.

Bu kayıt commit'ten sonra değiştirilmez.
