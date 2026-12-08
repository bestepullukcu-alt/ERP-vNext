# MOD-0140 S-3 — `PROC-SUPPLIER-ONBOARDING` iş akışı şablonu: öneri (01)

- **Tarih:** 2026-12-08. **Yazan:** merkez CT (Beste adına). **Onaylayacak:** Ali (`GMG-ERP`, MOD-0023 sahibi).
- **Girdi:** Ali'nin S-3 cevabı (2026-12-08; Beste aktardı). Şablonu merkez hazırlar. Kod `PROC-SUPPLIER-ONBOARDING`. Onaylayıcı kişiye değil, bir role ya da izne bağlanır. Sahibi Procurement. MDM ve CRM şablonlarının yolu izlenir. Yeni rol şablonu gerekmedikçe Auth'ta iş yok.
- Bu kayıt öneridir. Şablon oluşturma, yayımlama, kod, push ya da dağıtım izni değildir.

## 1. Okunan kaynaklar (origin/main, 2026-12-08)

- **MOD-0140 paketi** (`execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md`):
  - §20 S-3 (`:761`).
  - Başlatma isteği (`:372`): `objectType = procurement.supplier-relationship`, `objectId` = ilişki `Id`, `idempotencyKey = procurement:supplier-relationship:{id}:r{n}`.
  - Şablon yoksa 409 `WORKFLOW_TEMPLATE_MISSING` döner.
- **MOD-0023 aday çözücüsü** (`services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowCandidateResolver.cs`):
  - Adım adayı bugün yalnız `user:{id}` ya da `position:{id}` olabilir.
  - `position:` adayı, pozisyon `Active` ve ataması geçerli ise o anki sahibine çözülür. Doğrulanamayan pozisyon düşer (fail-closed).
  - `role:` ya da izin adayı **yok**.
- **MOD-0023-FU05** (`role:` onaycısı; Auth'tan canlı rol üyeliği):
  - Paket `ready-for-dev`, onay satırı var (`approvals.tsv:153`, PR #489).
  - **Kodu yazılmadı.** DL-1, `WF-S17-DL2` kuyruk satırının `DONE` olmasını bekliyor (FU05 `:38`).
- **CRM / MDM yolu:**
  - Şablonlar MOD-0023 konsolunda (`/Platform/Workflow`) betikle oluşturulup yayımlanır. Kaynaklar:
    - `scripts/golive/w6-cfg-workflow-templates.js`
    - `WP-VW-W3-authoring.md` W3-CFG
    - `WP-VW-W4-report-v2.md` W4-CFG
  - Betik varsayılan olarak kuru çalışır, idempotenttir ve pozisyonu koduyla bulur (yoksa DUR).
  - Aday her durumda bir **pozisyondur**, kişi değildir:
    - `CRM-OBJ-RESP` → MED-DIR
    - `MDM-COMP-PROPOSAL` ve `COM-PRICING-PUBLISH` → POS-SALES-OPS (canlıda ülke başına `<ÜLKE>-SALES-OPS`)
  - Dört göz Platform'dadır: başlatan kişi adaylardan çıkarılır.

## 2. Önerilen şablon

| Alan | Değer |
|---|---|
| Kod | `PROC-SUPPLIER-ONBOARDING` |
| Ad (tr / en) | Tedarikçi onboarding onayı / Supplier onboarding approval |
| Nesne türü | `procurement.supplier-relationship` (paket `:372`) |
| Sahip | Procurement (MOD-0140). Şablon kaydı ve yayımı MOD-0023 konsolunda yapılır |
| Adım | Tek aşama, tek adım "Tedarikçi onayı". `decision` / paralel yok (FU05 DD-3 ile uyumlu) |
| Dört göz | Onaya gönderen karar veremez (Platform başlatanı adaylardan çıkarır) |
| Red | Gerekçe zorunlu (`rejectCommentRequired`) |
| SLA | W3-CFG ile aynı: 4320 dk; 2880. dakikada aynı adaylara yükseltme (**CT önerisi**) |
| Onaylayıcı | §3'e bakın |
| Kurulum | `scripts/golive/proc-supplier-onboarding-workflow-template.js` (W6-CFG deseni; kuru varsayılan; `local` / `live`). Yerelde önce kuru, sonra uygula; canlı için ayrı onay |
| Procurement ayarı | `Procurement:Suppliers:Workflow:TemplateCode` = `PROC-SUPPLIER-ONBOARDING` (CRM `…:Workflow:TemplateCode` deseni) |

## 3. Onaylayıcı kuralı — açık karar (Ali)

İstenen bağ "rol ya da izin". Motor bugün bunu tanımıyor (§1). Üç yol var:

| Yol | Ne | DL-4 ne zaman | Auth işi |
|---|---|---|---|
| **A (öneri)** | Şimdi CRM/MDM gibi **pozisyon** (kişi değil). Her şirket için bir "Tedarikçi Onaylayıcı" pozisyonu (öneri kod `POS-PROC-SUPPLIER-APPROVER`). Kiracı, kişiyi pozisyona MOD-0288 organizasyon ekranından atar. FU05 `role:` gelince şablonun v2 sürümü `role:` adayına geçer; Procurement kodu değişmez (yalnız şablon koduna bakar) | Hemen başlayabilir | Yok |
| B | FU05 `role:` kodlanana kadar bekle; şablon doğrudan rol adayıyla kurulur | FU05 DL-1 → DL-3 sonrası (tarih yok; D-27 kapılarına bağlı) | Yok; rolü kiracı açar |
| C | İzin sahiplerini çalışma anında aday ver (Procurement, `procurement.suppliers.*` izni olanları Auth'tan okur) | Auth'ta yeni okuma ucu gerektirir | **Var** (Ali "gerekirse ayrıca konuşalım" dedi) |

**Öneri A:** DL-4 bugün başlar, onaylayıcı kişiye bağlanmaz ve CRM/MDM ile aynı yol izlenir. Rol bağına geçiş FU05 ile yapılır ve yalnız şablon sürümünü değiştirir.

## 4. Açık kalanlar (TBD)

- Canlıdaki şirketlerde Procurement pozisyonu var mı ve kodu ne olacak: canlı veri ölçülmedi. Pozisyon yoksa kiracı açar; betik bulamazsa DUR der.
- SLA süresi (CT önerisi, onay ister).
- Rollere `mdm.legal-entities.read` verilmesi (S-2, paket `:464`) DL-4 canlı turundan önce yapılır.
- Bu öneri onaylanınca MOD-0140 paketine S-3 kararı işlenir (yeni revizyon, bağımsız inceleme, onay satırı). Ardından DL-4 iş paketi yazılır.

## 5. Karar

**2026-12-08 — Ali onayladı (Yol A), Beste aktardı.** §2 tablosu ve §3 Yol A olduğu gibi; SLA 3 gün, 2. günde hatırlatma. Canlıya uygulama ayrıca Ali onayı ister. Karar satırı: `ct-owner-decisions-2026-12-07-01.md` CCC-104.
