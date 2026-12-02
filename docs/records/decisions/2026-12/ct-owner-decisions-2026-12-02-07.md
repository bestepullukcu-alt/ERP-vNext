# CT sahip kararları — 2026-12-02 (7) (Beste) — DL-8 kapsamı, MOD-0188 F-5 ve R5c, FU05 CRM / Inventory ve T-21

- **Tarih:** 2026-12-02. **Karar veren:** Beste, soru formunda (DL-8: "Dört commit"; F-5: "Bu revizyonda ekle"; CRM rol: "Yalnız paralel adım"; beş karar: "Hepsi önerdiğin gibi"). Bu kayıt kod izni değildir.

| # | Konu | Karar |
|---|---|---|
| DD-1 | DL-8'in main'e taşınması (AA-12) | **Dört commit, DL-8'in tamamı:** `20aaffc78`, `9b89fd8c3`, `43e880b67` (R11-8 intake, CR-9), `c0636fa99` (R11-7 Web `details.js`, CR-7). |
| DD-2 | MOD-0188 F-5 | **Bu revizyonda:** düzeltme yüklemesi iade ve iptal satırını da kabul eder; talep hesabındaki karşılığı pakette tanımlanır (paket büyür, ek inceleme turu). |
| DD-3 | MOD-0023-FU05 CRM / Inventory şablonları | Yalnız `decision` (paralel / n'de m) yasak; `role:` adımı serbest. |
| DD-4 | MOD-0188 R5c-1 | Gerçek talebi olmayan hariç satırın haftası şimdilik `IncompleteAcceptance` kalır; "sıfır satırla tamamlama" sonra. |
| DD-5 | MOD-0188 R5c-3 | Satırı hariç tutan kişi yüklemeyi reddedebilir, onaylayamaz. |
| DD-6 | MOD-0188 R5c-4 | Düzeltme yüklemesi ayrı dilim DL-5, DL-4 ile aynı onay turu. |
| DD-7 | MOD-0188 R5c-5 | Düzeltme ekranı D-11'e eklenir; DL-5 yalnız API. |
| DD-8 | MOD-0023-FU05 T-21 | Paralel adımda eskale kardeşi genel yoldan kapatma girişimi 409 `WORKFLOW_TASK_INVALID_STATE`. |
