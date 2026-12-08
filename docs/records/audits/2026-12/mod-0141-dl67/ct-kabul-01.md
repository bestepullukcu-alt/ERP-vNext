# MOD-0141 WP-0141-APPROVAL-UPDATE-01 DL-1 / DL-2 (pack DL-6 güncelleme + DL-7 talep onay / red) — CT kabul kaydı (01)

- **Tarih:** 2026-12-08. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir (MVP-2 push/PR kuralı: P-5, CCC-94).
- **Pack:** `MOD-0141-requisition-purchase-orders.md` Revizyon 8, LF sha256 `7ac4fb1a…` (`approvals.tsv:129`, GMG-ERP, PR #470).
  **Kararlar:** M-2, R-1…R-6, P-3, P-5, CCC-93. **Kapılar (CT ölçümü 2026-12-08):** G-1, G-2, G-3 açık; G-4 kapalı → Web/manifest (pack DL-8) bu işte yok.
- **Dal:** `feature/procurement/mod-0141-dl6-dl7-approval-update`, taban `108e6137e` (origin/main), uç `7829a05ac`, 3 commit.
- **Sonuç:** **KABUL.** Bloklayan bulgu yok.

## 1. Kapsam

- Yalnız `services/Diten.ProcurementService/**`, `docs/analysis/contracts/requisition-po.openapi.yaml` ve `tests/architecture/**`
  (CT ölçümü: bu üç kök dışında değişen dosya 0). `ocelot.json`, Auth, Web, `.antigravity/**` değişmedi.
- Sözleşme 1.2.0 → **1.3.0** (yalnız ekleme): PATCH talep / sipariş (`If-Match` zorunlu), talep approve / reject.
- Denetim defteri borcu **26 → 24** (`SubmitRequisitionCommand`, `ApprovePurchaseOrderCommand` denetime bağlandı). Sahte `WF-` kimliği kalktı (R-3).

## 2. Bağımsız CT ölçümü

Ayrık detached LF worktree @ `7829a05ac`; `DITEN_TEST_MONGOD` = yerel mongod 9.0 (suite kendi replica set'ini açar).

- Procurement tam suite (filtresiz): **779 / 0 / 0** (taban 709). Mimari: **232 / 0**.
- İlk CT koşusu geçersizdi: `DITEN_TEST_MONGOD` verilmediği için 465 test ortam hatasıyla kırmızıydı (kod koşmadı); değişken eklenip yeniden koşuldu.

| # | Değişiklik (üretim) | Kırmızı |
|---|---|---|
| CT-S1 | `RequisitionDecision.cs` dört göz denetimi kapatıldı (`&& false`) | `The_submitter_cannot_decide_their_own_requisition_not_even_a_tenant_admin_and_another_user_can` |
| CT-S2 | `MaxReasonLength` 1000 → 2000 | 2: `An_approval_reason_over_1000_characters…`, `Reject_needs_a_reason_of_at_most_1000_characters…` |
| CT-S3 | `PurchaseOrderRepository.cs` sürüm filtresi kaldırıldı | `A_purchase_order_writer_holding_a_stale_version_loses_and_changes_nothing` |

Her birinde sha256 önce = sonra, `git status` temiz, worktree kaldırıldı.

**Geliştirici ölçümü (CT tekrarlamadı):** 34 sabotaj koşusunun hepsi kırmızı; Gateway 462 / 0.

## 3. Açık

- R-2: DL-7 öncesinden kalan `SubmittedBy` boş `Submitted` talepler artık karar alamaz (409). Ortamlardaki sayısı ölçülmedi → canlı tur.
- DL-8 (Web / manifest) G-4'ü bekler (hat → main). Auth rol şablonu (R-1, rolün koddaki adı) Ali'de; DL-8 canlı turunu bekletir.
- Pack metni: "DL-7'de yalnız iki test değişir" ifadesi ölçümle uyuşmuyor (handler kurucusu ve R-3 beklentileri); eski matris
  testlerinde PATCH satırlarının beklentisi `If-Match` taşınamadığı için 422 — sonraki pack revizyonunda not (CCC-95 ile birlikte).
- Procurement test fixture'ının rastgele port alt sınırı 27022 (yasak aralık sınırı); düşük olasılık, ayrı küçük iş adayı.
