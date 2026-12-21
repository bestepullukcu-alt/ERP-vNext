# Denetim defteri — Diten.ProcurementService

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001) · Ölçen test: `AuditTrailStandardTests`

Bu dosyada yalnız **bildirim** durur; bir komutun denetlenip denetlenmediği buradan değil, `services/Diten.ProcurementService/src` altındaki
üretim kodundan okunur. Biçim ve bölümlerin anlamı: [README.md](README.md).

## İzler

| iz | yol | tür | belirteç |
|---|---|---|---|
| procurement-merkezi-iletim | b | işaret | ICentralAuditDeclaration |

Ölçüm notları (2026-11-10, MOD-0140 DL-3 / BL-501):

> **procurement-merkezi-iletim** — ortak iletici (`Diten.BuildingBlocks.CentralAudit`, kural §5 K4), Inventory ve SupplyChain ile aynı yol `b`: `CentralAuditBehavior` işaretli komut BAŞARIYLA bitince olayı servisin kendi `central_audit_outbox` koleksiyonuna, tedarikçi deposunun Mongo işleminde (`CentralAuditTransaction.EnlistAsync`) yazar; `CentralAuditDispatcher` onu Platform'a iletir. Kayıt bu serviste: `Program.cs` → `AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)`. İşaretli komutlar MOD-0140 §21'in sekiz komutudur (Create, Update, UpdateSupplierMaster, LinkSupplierToCompany, ChangeRelationshipStatus, SetRelationshipPaymentTerms, Delete, BulkDelete Supplier); `SubmitOnboardingCaseCommand` DL-4'e kadar borçta kalır. MOD-0141…0145 komutları işaretsizdir (bugünkü borç).

Ölçüm notları (2026-11-30, MOD-0142-FU01 DL-1):

> **GRN komutları** — `RecordGrnCommand`, `ReverseGrnCommand`, `DeleteGrnCommand`, `BulkDeleteGrnCommand` ve yeni `ResolveGrnCompensationCommand`, `RetryGrnPostingCommand` aynı izle işaretlidir (`GrnCentralAudit`: kategori `MasterData`, kaynak modül `procurement-grn`, nesne `GoodsReceipt`). Olay, komutun SON durum yazımıyla aynı Mongo işleminde yazılır (`GrnRepository` → `CentralAuditTransaction.EnlistAsync`); başarısız yanıtla biten ya da yazmayan komut (ör. `Completed` tekrar, N = 0 toplu silme) satır bırakmaz. Dört GRN satırı "Bilinen borç"tan çıkarıldı (paket C-4).

Ölçüm notları (2026-12-03, MOD-0143 DL-6):

> **Fatura eşleştirme** — `RunThreeWayMatchCommand` aynı izle işaretlidir (`InvoiceMatchCentralAudit`: kategori `MasterData`, kaynak modül `procurement-invoice-match`, olay `LifecycleTransition` · `Invoice`; paket §21, sahip kararları Y-2, R-5 / Q-3). Olay; faturanın önceki `Open` istisnalarının `superseded` kapanışı, yeni istisna ve fatura yazımıyla (D-04 `ClearedForPayment` dahil) aynı Mongo işleminde yazılır (`InvoiceMatchRepository.SaveMatchAsync` → `CentralAuditTransaction.EnlistAsync`); ret (403 / 404 / 409) ve aynı `Idempotency-Key` ile tekrar satır bırakmaz. Satır "Bilinen borç"tan çıkarıldı (27 → 26). Bayat istisnaları bir kez kapatan bakım işi (`StaleMatchExceptionCloser`, Q-2) komut değildir; merkezi günlüğe yazmaz (sahip kararı J-3 — iz iş raporu + dilim kabul kaydı + `ResolvedBy` bakım işareti). `CaptureInvoiceCommand` ve `ResolveMatchExceptionCommand` MOD-0143 DL-7'ye kadar borçta kalır.

Ölçüm notları (2026-12-08, MOD-0141 DL-6 + DL-7):

> **Talep ve sipariş komutları** — yeni `UpdateRequisitionCommand`, `ApproveRequisitionCommand`, `RejectRequisitionCommand`, `UpdatePurchaseOrderCommand` ve davranışı değişen `SubmitRequisitionCommand`, `ApprovePurchaseOrderCommand` (sahip kararı R-5) aynı izle işaretlidir (`RequisitionCentralAudit` / `PurchaseOrderCentralAudit`: kategori `MasterData`, kaynak modül `procurement-requisition-po`, nesne `Requisition` / `PurchaseOrder`; olay `Update` ya da `LifecycleTransition` — paket §21). Olay, iş verisinin sürüm koşullu yazımıyla aynı Mongo işleminde yazılır (`RequisitionRepository.UpdateAsync` / `PurchaseOrderRepository.UpdateAsync` → `CentralAuditTransaction.EnlistAsync`); ret (403 / 404 / 409 / 422), yarışı kaybeden yazım ve aynı `Idempotency-Key` ile tekrar satır bırakmaz. `SubmitRequisitionCommand` ve `ApprovePurchaseOrderCommand` "Bilinen borç"tan çıkarıldı (26 → 24); kalan altı talep / sipariş komutu (`Create`, `Delete`, `BulkDelete` × 2) borçta kalır.

Ölçüm notları (2026-12-09, MOD-0144 DL-6):

> **Sözleşme komutları** — yeni `SubmitContractCommand`, `WithdrawContractCommand` ve davranışı değişen `CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand`, `TerminateContractCommand` (sahip kararı R-5) aynı izle işaretlidir (`ContractCentralAudit`: kategori `MasterData`, kaynak modül `procurement-contracts`, nesne `Contract`; olay `Create`, `Update` ya da `LifecycleTransition` — paket §21). Olay, sözleşmenin yazımıyla aynı Mongo işleminde yazılır (`ContractingRepository.CreateAsync` / `UpdateAsync` → `CentralAuditTransaction.EnlistAsync`; güncellemede yalnız sürüm koşullu yazım bir kayıt değiştirdiyse); ret (403 / 404 / 409 / 422), yarışı kaybeden yazım ve aynı `Idempotency-Key` ile tekrar satır bırakmaz. Dört satır "Bilinen borç"tan çıkarıldı (24 → 20); `DeleteContractCommand`, `BulkDeleteContractCommand` ve `CreateClauseCommand` borçta kalır (DL-6 kapsamı dışında).

Ölçüm notları (2026-12-10, MOD-0145 DL-6):

> **Kaynak bulma komutları** — yeni `RecordBidEvaluationCommand` (`Update` · `Bid`) ve davranışı değişen `AwardRfxEventCommand` (`LifecycleTransition` · `RfxEvent`; sahip kararı R-5) aynı izle işaretlidir (`SourcingCentralAudit`: kategori `MasterData`, kaynak modül `procurement-sourcing` — paket §21). Olay, iş verisiyle aynı Mongo işleminde yazılır (`RfxRepository.RecordBidEvaluationAsync`: önce teklif, ilk puanda sonra RFx durumu, sonra kayıt; `RfxRepository.AwardAsync`: ödül + gömülü `RfxAwarded` kaydı, yalnız sürüm koşullu yazım bir kayıt değiştirdiyse); ret (403 / 404 / 409 / 422), yarışı kaybeden yazım ve aynı `Idempotency-Key` ile tekrar satır bırakmaz. Puan değeri, gerekçe metni ve fiyatlar kayda yazılmaz. `AwardRfxEventCommand` satırı "Bilinen borç"tan çıkarıldı (20 → 19); `CreateRfxEventCommand`, `PublishRfxEventCommand`, `SubmitBidCommand`, `DeleteRfxEventCommand`, `BulkDeleteRfxEventCommand` borçta kalır (DL-6 kapsamı dışında; `CreateRfxEvent` ve `SubmitBid` için sahip kararı V-9).

Ölçüm notları (2026-12-04, MOD-0143 DL-7):

> **Fatura yakalama ve istisna çözümü** — `CaptureInvoiceCommand` (olay `Create` · `Invoice`) ve `ResolveMatchExceptionCommand` (olay `LifecycleTransition` · `MatchException`) aynı izle işaretlidir (`InvoiceMatchCentralAudit`: kategori `MasterData`, kaynak modül `procurement-invoice-match`; paket §21, sahip kararları R-5 ve D-03). Yakalamada olay, faturanın eklenmesiyle aynı Mongo işleminde yazılır (`InvoiceMatchRepository.CreateCapturedAsync` → `CentralAuditTransaction.EnlistAsync`); çözmede istisna, fatura ve olay tek işlemdedir (`InvoiceMatchRepository.SaveResolutionAsync`). Ret (403 — görev ayrılığı dahil, 404, 409, 422) ve aynı `Idempotency-Key` ile tekrar satır bırakmaz; kayıtta not, tutar, fiyat ve anahtar değeri yoktur. İki satır "Bilinen borç"tan çıkarıldı (26 → 24). Silme komutları (`DeleteInvoiceCommand`, `BulkDeleteInvoiceCommand`) borçta kalır (paket §21).

## İstisnalar

| komut | sınıf | gerekçe |
|---|---|---|

## Dolaylı

| komut | iz | üzerinden |
|---|---|---|

## Bilinen borç

Bu liste **yalnız küçülür**. Satır eklemek yasaktır; denetlenen ya da silinen komutun satırı çıkarılır (test bunu zorlar).

- BulkDeleteContractCommand
- BulkDeleteInvoiceCommand
- BulkDeletePurchaseOrderCommand
- BulkDeleteRequisitionCommand
- BulkDeleteRfxEventCommand
- CreateClauseCommand
- CreatePurchaseOrderCommand
- CreateRequisitionCommand
- CreateRfxEventCommand
- DeleteContractCommand
- DeleteInvoiceCommand
- DeletePurchaseOrderCommand
- DeleteRequisitionCommand
- DeleteRfxEventCommand
- PublishRfxEventCommand
- SubmitBidCommand
- SubmitOnboardingCaseCommand
