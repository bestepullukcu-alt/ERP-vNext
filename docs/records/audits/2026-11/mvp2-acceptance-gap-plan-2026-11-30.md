# MVP-2 kabul ölçüm planı — MOD-0141 / 0142 (FU01 dışı) / 0143 / 0144 / 0145 (2026-11-30)

- **Tür:** tarihli ölçüm ve plan kaydı. Karar, kabul kaydı, kod ya da commit izni değildir. Yeni MOD kimliği açılmadı; önerilen
  iş paketi adları **çalışma adıdır**.
- **Amaç:** bu modüllerin "ekranı var, kabul kaydı yok" durumunu kapatmak için CT'nin koşacağı plan: paketin AC'si → bugün kodla
  ve testle karşılanan → taklide dayandığı için koşullu kalan → karşılanmayan → canlı tur → modül başına eksik iş ve önerilen
  kabul seviyesi.
- **Sahip kararları:** MVP-2'yi merkezi ekip yürütür (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` madde 3,
  B-4). Önceki durum: `docs/records/audits/2026-11/mvp2-mvp3-ct-handoff-01/MVP-2-DEVIR.md` §2 (Ö7 kabul puanı 0 ya da 0,5).
- **Kaynaklar (okundu):** paketler `execution/domains/procurement/module-packs/MOD-0141…0145*.md` (§3, §12–§17, §19, §20);
  servis kodu ve testler `services/Diten.ProcurementService/**`; Web `frontend/Diten.Web/Controllers/*`, `Views/Procurement/**`;
  manifestler; `tests/architecture/audit-ledger/Diten.ProcurementService.md`; dört sözleşmenin yanıt tabloları.
- **Ölçüm tabanı:** hat dalı `feature/sce/mod-0173-inventory-ledger-valuation` `aa3ea53d3`; `origin/main` `2cea20b67` (2026-11-30
  `git fetch`). İki dal arasında bu modüllerin farkı: beş manifest dosyası + `ProcurementModuleManifestsTests.cs` + `Program.cs`
  (yalnız hat dalında). Handler, denetleyici, görünüm, betik ve RESX dosyaları iki dalda aynı.
- **Kısmi inceleme:** build ve test **koşulmadı** (test adları dosyadan okundu, yeşil oldukları ölçülmedi). Canlı tur yapılmadı.
  Depo sınıflarının Mongo süzgeçleri, `index.js` / `form.js` / `details.js` içerikleri ve MOD-0142-FU01 paketi okunmadı (FU01'de
  yalnız sözcük sayımı yapıldı). RESX'te yalnız dosya ve anahtar **sayısı** ölçüldü; anahtar adı eşliği ve çeviri ölçülmedi.

## 1. Kabul seviyeleri (bu belgede)

- **Tam:** bütün AC'ler gerçek bağımlılıkla karşılanır, canlı tur geçer.
- **Koşullu:** karşılanmayan AC yok; bir kısmı taklide ya da açık bir sahip kararına dayanır ve kabul kaydında adıyla yazılır.
- **Bekler:** en az bir AC karşılanmıyor; eksik iş kapanmadan (ya da sahip onu yazılı olarak takip işine almadan) kabul kaydı açılmaz.

## 2. Özet

| Modül | AC | Karşılanıyor | Koşullu | Karşılanmıyor | Önerilen seviye |
|---|---|---|---|---|---|
| MOD-0141 Requisition & Purchase Orders | 9 | 1 | 4 | 3 (talep onayı, `PATCH`, doğrulayıcı) + 1 kısmi (para birimi) | **Bekler** |
| MOD-0142 Receiving (GRN), FU01 dışı | 10 | 0 | 8 | 2 (`UNKNOWN_LOCATION`, doğrulayıcı) | **Koşullu** — FU01'e bağlı AC'ler adıyla; ortak işler (E-1…E-4) sonrası |
| MOD-0143 Invoice Capture & 3-Way Match | 10 | 3 | 6 | 1 (doğrulayıcı) | **Koşullu** — OD-2 ve onay bağı adıyla; ortak işler sonrası |
| MOD-0144 Contracting & Clause Library | 8 | 1 | 5 | 2 (InReview / Expired, doğrulayıcı) | **Bekler**; sahip iki geçişi takip işine alırsa **Koşullu** |
| MOD-0145 Sourcing (RFQ/RFP) | 10 | 4 | 3 | 3 (Evaluating, `evaluationScore` + denetim, doğrulayıcı) | **Bekler**; sahip bunları takip işine alırsa **Koşullu** |

"Doğrulayıcı" = her paketin "`verify_datatable_page.py … --reference compact` PASS" maddesi; bugün altı ekranın altısında çıkış 1 (O-6).
Ortak bulgular (Bölüm 3) beş modülün hepsinde kabulün önündedir: O-4 ve O-5 çekirdek kural ihlalidir (yetkisiz yüzey, görünen metin).

## 3. Ortak bulgular (beş modül)

| # | Bulgu | Kanıt (ölçüm) | Etki |
|---|---|---|---|
| O-1 | **Testler işleyici düzeyinde ve sahte depolarla.** MOD-0141…0145 için gerçek ana makine (HTTP) ve gerçek Mongo testi yok | `ProcurementApiFactory` / `ProcurementMongoReplicaSet` kullanan dosyalar: yalnız `Suppliers/**` ve `ModuleRegistration/ProcurementModuleManifestsTests.cs`. Öteki test sınıfları `Fake*Repository` kurar; başlık notu: "The Mongo filter itself is pinned in …Repository.cs" | Şirket izolasyonu 404 sahte depoda ölçülüyor; **kiracılar arası** test ve **403** testi hiç yok. "unauthorized 403" AC'si bugün yalnız `[HasPermission]` özniteliğinin varlığına dayanıyor |
| O-2 | **Üç taklit üretim kaydında** | `Persistence/DependencyInjection.cs:72` `PermissiveProductReferenceValidator` (her kimliği bilinen sayar), `:78` `MockInventoryPostingClient`, `:84` `ZeroToleranceMatchPolicy` | "bilinmeyen ürün reddedilir", "stok INVENTORY'de artar", "tolerans içinde eşleşti" AC'leri üretimde gerçekleşmez → koşullu |
| O-3 | **Onaylar sahte kimlikle** — MOD-0023 çağrısı yok | `SubmitRequisitionHandler.cs:61`, `ApprovePurchaseOrderHandler.cs:61`, `ActivateContractHandler.cs:50,64` (`"WF-" + Guid`); `ResolveMatchExceptionHandler.cs:85` yerel iz | "onaya gönderir", "approval trail (MOD-0023)" AC'leri koşullu; talep için karşılanmıyor (Bölüm 4.1) |
| O-4 | **UAS-001: yalnız liste sayfası korunuyor** | Web denetleyicilerinde yalnız `[Authorize]` var; izin denetimi yok (beş dosyada `Forbid` / `permission` 0 geçiş; `InvoiceMatchController.cs:381-382` yalnız servisin 403 yanıtını metne çevirir). `Index.cshtml` okuma izni yoksa `_AccessDenied` çizer; `Create.cshtml` ve `Edit.cshtml` izin denetimi içermez (form iskeleti çizilir); `Edit` / `Details` kayıt okunamazsa `RedirectToAction(Index)` + hata iletisi (`PurchaseOrdersController.cs:99-109,126-133`). Liste düğmeleri (Yeni, Sil, Toplu sil) izne göre gizlenmiyor (görünüm ve betiklerde izin denetimi yok) | Çekirdek kural 3 ("iskelet çizme, yönlendirme yapma"). Canlı turda doğrulanır (T-3, T-4) |
| O-5 | **Servis hata kodu kullanıcıya ham gösteriliyor** (5 / 6 Web denetleyicisi) | `Requisitions`, `PurchaseOrders`, `Grn`, `Contracts`, `Sourcing` denetleyicileri servis `errors` dizisini ve istisna iletisini aynen `ModelState`'e yazar (`PurchaseOrdersController.cs:286-317`). Yalnız `InvoiceMatchController.cs:45-54` kodu 7 dilli anahtara çevirir (test: `InvoiceMatchErrorL10nTests`) | Çekirdek kural 4. `UNKNOWN_REFERENCE`, `INVALID_STATE` gibi kodlar ekranda görünür |
| O-6 | **DataTable doğrulayıcısı altı ekranda kırmızı** | `verify_datatable_page.py . --area Procurement --module {Requisitions, PurchaseOrders, Grn, InvoiceMatch, Contracts, Sourcing} --reference compact --format gaps` → çıkış 1, üçer sapma: (1) `data_mode` bildirilmemiş (pakette ve `<table>`'da), (2) eski iskelet bloğu (`_TableSkeleton` yok), (3) `personalizationClient` kiracı başlığı | Beş paketin "verifier PASS" maddesi bugün karşılanmıyor. Sessiz düzeltme yasak (BL-440): sahibe sorulur |
| O-7 | **Denetim izi yok** | `tests/architecture/audit-ledger/Diten.ProcurementService.md` "Bilinen borç": bu beş modülün yazma komutlarının hepsi listede | "audit'e yazılır" diyen AC'ler (0143 madde 4, 0145 madde 4) koşullu. BL-501 merkezi olarak ertelendi — kabul kaydında adıyla yazılır |
| O-8 | **Manifestler yalnız hat dalında** | Beş `*ManifestProvider.cs` `origin/main`'de yok | Menü girişleri ve rol ekranındaki izin anahtarları main'de oluşmaz; canlı tur hat dalından koşulur |
| O-9 | **Sözleşme testi yok** | Sözleşme testleri yalnız `Suppliers/Contract/**` | "sözleşme şekli değişmeden yanıt verir" maddeleri ölçülmüyor. Bilinen sapmalar: `createRfxEvent` sözleşmede yalnız 201 / 422 (`sourcing.openapi.yaml:37-38`), kod 404 döner (`CreateRfxEventHandler.cs:63,77`); MOD-0142 paketi `POST /api/grn/bulk-delete` der, kod `DELETE /api/grn/bulk` (`GrnController.cs:94`) |
| O-10 | **RESX:** 7 dil dosyası var, anahtar sayıları eşit | Requisitions 36, PurchaseOrders 48, Grn 58, InvoiceMatch 84, Contracts 60, Sourcing 63 (yedi dilde aynı sayı) | Ad eşliği ve çeviri için koruma testi yok (yalnız MOD-0143 hata anahtarları); canlı turda bakılır (T-2) |

## 4. Modül başına AC ölçümü

Durumlar: **K** karşılanıyor (test adıyla; testler işleyici düzeyinde, O-1) · **KŞ** koşullu · **X** karşılanmıyor · **T** canlı turda ölçülür.
Test sınıfları: `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/`.

### 4.1 MOD-0141 Requisition & Purchase Orders (`RequisitionPo/RequisitionBackendTests.cs`, `PurchaseOrderBackendTests.cs`)

| AC | Durum | Kanıt |
|---|---|---|
| 1. Talep: idempotent create, liste / tekil, `submit` onaya gönderir (MOD-0023) | **X** (onay) / K (kalanı) | K: `Create_requisition_starts_in_draft`, `Create_is_idempotent_on_key`, `Submit_moves_draft_to_submitted_then_409_on_repeat`, `Submit_is_idempotent_on_key_no_second_side_effect`. X: kimlik sahte (O-3) ve **talebi `Approved` / `Rejected` yapan kod yok** (`RequisitionStatus.Approved` yalnız okunur: `CreatePurchaseOrderHandler.cs:91`). Sonuç: talepten PO açmak her zaman 422 (`Create_with_non_approved_requisition_is_422`) |
| 2. PO: idempotent create; bilinmeyen tedarikçi / ürün 404 | KŞ | `Create_po_starts_in_draft_and_computes_money`, `Create_is_idempotent_on_key`, `Create_with_unknown_supplier_is_404_fail_closed`, `Create_with_unknown_item_is_404_fail_closed`. Ürün kısmı O-2 (üretimde hiçbir ürün bilinmeyen sayılmaz) |
| 3. `approve`: Draft → Approved; geçersiz geçiş 409 | K | `Approve_moves_draft_to_approved_then_409_on_repeat`, `Approve_is_idempotent_on_key_no_second_side_effect`. Not: onay MOD-0023'e bağlı değil (O-3); izni olan tek kişi onaylar |
| 4. Tutarlar sunucuda, ondalık metin; para birimi = şirketin taban para birimi | K / **X** (para birimi) | K: `Create_po_totalAmount_sums_all_lines`, `Validator_rejects_missing_fields_and_bad_decimals`. X: para birimi istekten aynen yazılır (`CreatePurchaseOrderHandler.cs:54,120`); taban para birimi denetimi yok |
| 5. G2A: onaylı PO, GRN ve fatura eşleştirmenin okuduğu üst belge | KŞ | `GrnBackendTests.Record_grn_unknown_po_is_422`, `InvoiceMatchBackendTests.Capture_unknown_po_is_404_fail_closed`. Not: GRN PO'nun **onaylı** olmasını istemiyor (yalnız varlık, `RecordGrnHandler.cs:86-93`); PO'nun `PartiallyReceived` / `Received` / `Closed` durumlarını yazan kod yok |
| 6. `PATCH` iyimser eşzamanlılık 409; soft delete + toplu silme | **X** (`PATCH`) / K (silme) | X: `RequisitionsController` ve `PurchaseOrdersController`'da güncelleme ucu yok; `UpdateRequisition` / `UpdatePurchaseOrder` (paket §3) yok; `procurement.requisitions.update` ve `procurement.purchase-orders.update` kodda yok; manifest Edit sayfaları `read` ile korunur (`RequisitionPurchaseOrdersManifestProvider.cs:61,113`); Web Edit POST "desteklenmiyor" der. K: `Delete_draft_soft_deletes_and_hides_it`, `Delete_non_draft_*_is_409`, `BulkDelete_removes_only_draft_*` |
| 7. Şirket izolasyonu 404; yetkisiz 403 (UAS-001) | KŞ + T | `Cross_legal_entity_read_returns_404`, `Cross_legal_entity_submit_is_blocked`, `Cross_legal_entity_approve_is_blocked` (sahte depo); 403 ve kiracılar arası test yok (O-1); O-4 |
| 8. Layout açık; doğrulayıcı PASS (iki ekran) | **X** | Layout satırı dört görünümde var (iki ekran); doğrulayıcı çıkış 1 (O-6) |
| 9. RESX 7 dil | KŞ + T | O-10 |

### 4.2 MOD-0142 Receiving (GRN), FU01 dışı (`Grn/GrnBackendTests.cs`)

| AC | Durum | Kanıt |
|---|---|---|
| 1. İdempotent kayıt; her satır INVENTORY'ye gider, `inventoryTransactionId` saklanır | KŞ | `Record_grn_posts_to_inventory_and_persists_transaction_id`, `Record_grn_is_idempotent_no_duplicate_movement` — taklit istemciyle (O-2); gerçek stok hareketi yok → MOD-0142-FU01 |
| 2. Gölge stok yok (kanıt: INVENTORY bakiyesi) | KŞ | Varlıkta bakiye alanı yok (ölçülmedi: test adı yok); INVENTORY kanıtı FU01 canlı kanıtıdır |
| 3. G2A dilimi (E4 + E5) | KŞ | FU01 |
| 4. `GoodsReceived` olayı yayınlanır | KŞ | `Record_grn_emits_goods_received_event_per_line` — olay GRN belgesine gömülü kayıttır, yayın yok (`GoodsReceipt.cs:89-94`, ASSUMPTION-GRN-EVENT) |
| 5. Bilinmeyen ürün 422; bilinmeyen konum 422; INVENTORY erişilemezse kayıt yok | KŞ / **X** (konum) | `Record_grn_unknown_item_is_422_fail_closed_no_post` (O-2). `UNKNOWN_LOCATION` kodda hiç geçmiyor; taklit hep başarılı → FU01 (pakette geçiyor) |
| 6. Ters kayıt | KŞ | `Reverse_grn_posts_reversal_and_is_idempotent` (taklit) |
| 7. İzolasyon 404 (okuma) / 403 (kayıt); yetkisiz 403 | KŞ + T | `Cross_legal_entity_read_returns_404`, `Cross_legal_entity_reverse_is_blocked`; `CROSS_LE_FORBIDDEN` kodda yok (FU01); O-1, O-4 |
| 8. GRN-EVENT yüzeyi değişmeden | KŞ | Sözleşme testi yok (O-9); toplu silme yolu paketten farklı (O-9) |
| 9. Layout; doğrulayıcı PASS | **X** | O-6 |
| 10. RESX 7 dil | KŞ + T | O-10 |

### 4.3 MOD-0143 Invoice Capture & 3-Way Match (`InvoiceMatch/InvoiceMatchBackendTests.cs`)

| AC | Durum | Kanıt |
|---|---|---|
| 1. Yakalama: idempotent, mükerrer 409, bilinmeyen referans 404 | K (ürün KŞ) | `Capture_happy_path_is_201_captured`, `Capture_is_idempotent_no_duplicate`, `Capture_duplicate_supplier_plus_invoicenumber_is_409`, `Capture_unknown_supplier_is_404_fail_closed`, `Capture_unknown_po_is_404_fail_closed`, `Capture_unknown_item_is_404_fail_closed` (O-2) |
| 2. Eşleştirme politika tabanlı; sabit tolerans yok | KŞ | `Match_happy_path_is_matched_no_variance`, `Match_qty_variance_is_exception_under_zero_tolerance_but_within_under_wide_tolerance`, `Match_price_beyond_tolerance_is_exception_with_queue_entry`. Üretimde tek politika sıfır tolerans (O-2); profil çözen gerçek politika yok → `MatchedWithinTolerance` yalnız elle "tolerance-override" ile oluşur. Karar OD-2 açık |
| 3. G2A kuyruğu: GRN'den sonra eşleştirme; tolerans içi ve istisna yolları | KŞ | `Match_without_receipt_is_no_receipt_exception`, `Match_is_idempotent_no_duplicate_exception`; GRN taklit envanterle (O-2) |
| 4. İstisna kuyruğu + çözüm; onay izi (MOD-0023) + denetim | KŞ | `Resolve_approve_clears_for_payment_and_records_trail_but_executes_no_payment`, `Resolve_reject_sets_invoice_rejected`, `Resolve_tolerance_override_sets_matched_within_tolerance`, `Resolve_closed_exception_again_is_409`, `Resolve_is_idempotent_replay_no_second_transition`. İz yerel (O-3), denetim yok (O-7). Kuyruk listesinin `reasonCode` + imleç davranışı için test adı bulunmadı → T |
| 5. Para birimi uyumsuz 422; ondalık metin | K | `Capture_currency_mismatch_with_po_is_422`, `Capture_line_amount_other_than_quantity_times_unit_price_is_422`, `Validator_rejects_missing_fields_and_bad_values` |
| 6. İzolasyon 404; yetkisiz 403 | KŞ + T | `Cross_legal_entity_read_returns_404`, `ListInvoices_does_not_leak_across_legal_entities`; O-1, O-4 |
| 7. Ödeme yürütülmez | K | `Resolve_approve_clears_for_payment_and_records_trail_but_executes_no_payment` |
| 8. MATCH sözleşme şekli değişmeden | KŞ | Sözleşme testi yok (O-9) |
| 9. Layout; doğrulayıcı PASS | **X** | O-6 |
| 10. RESX 7 dil | KŞ + T | Hata anahtarları: `InvoiceMatchErrorL10nTests.Every_mapped_key_exists_in_all_seven_languages_and_is_translated`; kalanı O-10 |

### 4.4 MOD-0144 Contracting & Clause Library (`Contracting/ContractingBackendTests.cs`)

| AC | Durum | Kanıt |
|---|---|---|
| 1. İdempotent create; liste / tekil; bilinmeyen tedarikçi / RFx 404 | K | `Create_happy_path_is_201_draft`, `Create_is_idempotent_no_duplicate`, `Create_unknown_supplier_is_404_fail_closed`, `Create_unknown_rfx_is_404_fail_closed`, `ListContracts_filters_by_supplier_and_status` |
| 2. `activate`: idempotent, Draft / InReview → Active + onay izi (MOD-0023); aktif → 409 | KŞ | `Activate_draft_transitions_to_active_with_approval_trail`, `Activate_from_in_review_transitions_to_active`, `Activate_already_active_is_409_state_conflict`, `Activate_is_idempotent_replay_no_second_transition`; kimlik sahte (O-3) |
| 3. Yaşam döngüsü Draft → InReview → Active → Expired / Terminated; madde sapması; `evidenceRef` | **X** (kısmen) | K: `Create_captures_clause_deviation`, `Create_stores_evidence_refs_only_no_binary`, `Terminate_active_transitions_to_terminated`. X: `InReview` ve `Expired` durumlarını **yazan kod yok** (`InReview` yalnız okunur, `ActivateContractHandler.cs:41`) |
| 4. Madde kütüphanesi: mükerrer 409; imleçli liste | KŞ | `CreateClause_duplicate_category_plus_title_is_409`, `CreateClause_is_idempotent_no_duplicate`, `ListClauseLibrary_filters_by_category`; imleç için test adı yok → T |
| 5. İzolasyon 404; yetkisiz 403; soft delete | KŞ + T | `Cross_legal_entity_read_returns_404`, `Cross_legal_entity_activate_returns_404`, `Delete_draft_soft_deletes_but_active_is_409`; O-1, O-4 |
| 6. L3 kalıcılık + E4 kanıt | KŞ + T | Gerçek Mongo testi yok (O-1); kanıt canlı turda toplanır |
| 7. Layout; doğrulayıcı PASS | **X** | O-6 |
| 8. RESX 7 dil | KŞ + T | O-10 |

Ek ölçüm: para birimi boşsa "şirketin taban para birimi" yerine sabit `"USD"` yazılır (`Features/Contract/ContractModels.cs:16`;
ASSUMPTION-0144-04). Güncelleme ve sonlandırma var ve testli (`Update_draft_applies_changes`, `Update_active_contract_is_409`).
Paket §19: Contracting'in MVP-2 içinde mi, hızlı takip mi olduğu (OD-4) açık.

### 4.5 MOD-0145 Sourcing (RFQ/RFP) (`Sourcing/SourcingBackendTests.cs`)

| AC | Durum | Kanıt |
|---|---|---|
| 1. İdempotent create (Draft); liste / tekil | K | `Create_rfx_starts_in_draft`, `Create_is_idempotent_on_key` |
| 2. `publish`: Draft → Published; aksi 409 | K | `Publish_moves_draft_to_published_then_409_on_repeat`, `Publish_is_idempotent_on_key_no_second_side_effect` |
| 3. Teklif: yalnız Published ve kapanıştan önce; bilinmeyen 404; idempotent | K (ürün KŞ) | `Bid_on_unpublished_rfx_is_409_and_records_nothing`, `Bid_on_closed_rfx_is_409`, `Bid_happy_path_on_published_is_201`, `Bid_unknown_supplier_is_404_fail_closed`, `Bid_from_uninvited_supplier_is_422_when_invited_list_present`, `Bid_is_idempotent_on_key` |
| 4. Ödül: tedarikçi tekliften çözülür; gerekçe + değerlendirme puanı denetime yazılır | **X** (kısmen) | K: `Award_happy_path_sets_award_and_resolves_supplier`, `Award_is_idempotent_on_key`, `Award_with_foreign_bid_is_404`. X: `EvaluationScore`'u yazan kod yok (yalnız alan ve DTO: `Bid.cs:36`, `SourcingMapping.cs:25`); denetim yok (O-7) |
| 5. Yaşam döngüsü Draft → Published → Evaluating → Awarded | **X** (kısmen) | `Evaluating`'i yazan kod yok (yalnız okunur, `AwardRfxEventHandler.cs:40`); `Closed` / `Cancelled` de yazılmıyor (paket §20 takip) |
| 6. Tedarikçi ve ürün yalnız tüketilir; bilinmeyen 404 | KŞ | `Create_with_unknown_invited_supplier_is_404_fail_closed`, `Create_with_unknown_item_is_404_fail_closed` (O-2) |
| 7. Para alanları ondalık metin | K | `Validator_rejects_empty_lines_missing_title_and_float_quantity`, `Create_handler_returns_422_on_float_quantity` |
| 8. İzolasyon 404; yetkisiz 403 | KŞ + T | `Cross_legal_entity_read_returns_404`, `Cross_legal_entity_publish_is_blocked`; O-1, O-4 |
| 9. Layout; doğrulayıcı PASS | **X** | O-6 |
| 10. RESX 7 dil | KŞ + T | O-10 |

Ek ölçüm: paket §17'deki "award → `RfxAwarded` olayı" kodda yok. **Güncelleme izni bu pakette yok** (§3, §14: `read`, `create`,
`publish`, `bid`, `award`, `delete`, `bulk-delete`) — MOD-0145'te `update`'in olmaması paket eksiği değildir; Edit sayfası dosya seti
gereği vardır ve kaydetmez ("RfxUpdateNotSupported"). Aynı durum MOD-0142 ve MOD-0143 Edit sayfalarında da var.

## 5. Canlı tur (CT; hat dalından)

**Hazırlık:** Gateway 5000, Web 5001, Procurement 5065, Platform / Auth; hat dalı (O-8). Test kiracısı (CT Test AC15) + ikinci bir
kiracı; kiracıda iki şirket (A, B). Üç kullanıcı: tam yetkili satın alma rolü, yalnız `read` rolü, hiçbir satın alma izni olmayan
kullanıcı. `Suppliers:Model` değeri kayda yazılır. En az bir `Active` tedarikçi ve bir ürün kimliği.

| # | Adım | Beklenen | Bugünkü ölçüme göre beklenen sonuç |
|---|---|---|---|
| T-1 | Menü ve roller: altı liste sayfası menüde; rol ekranında her modülün izinleri etiketli (`submit`, `approve`, `reverse`, `match`, `resolve-exception`, `publish`, `bid`, `award`, `activate`) | görünür, ham anahtar yok | ölçülecek (manifestler yeni) |
| T-2 | 7 dil (en, tr, fr, es, zh, ar, ru): liste, filtre, form, ayrıntı, doğrulama iletisi, onay kutusu, bildirim; ar'da yön | ham anahtar, İngilizce kalıntı, ham kod yok | O-5 nedeniyle hata iletilerinde ham kod beklenir |
| T-3 | İzinsiz kullanıcı: `/X`, `/X/Create`, `/X/Edit/{id}`, `/X/Details/{id}` (altı ekran) | kabuk içinde yalnız erişim reddi; iskelet yok, yönlendirme yok | liste geçer; Create iskelet çizer; Edit / Details listeye yönlendirir (O-4) |
| T-4 | Yalnız `read` kullanıcı: düğmeler ve doğrudan istek | izinsiz eylem düğmesi yok / pasif; istek 403 | liste düğmeleri görünür; servis 403 döner (O-4) |
| T-5 | İzolasyon: şirket B ve ikinci kiracı kullanıcısıyla A'nın kaydı (liste, ayrıntı adresi, Gateway `GET`) | 404, listede yok, sızıntı yok | servis 404; Web'de yönlendirme + genel hata (O-4) |
| T-6 | Akış: talep → gönder → (onay) → PO → onayla → GRN → fatura → eşleştir → istisna → çöz; RFx → yayımla → teklif → ödül → sözleşme → etkinleştir → sonlandır | uçtan uca | talep onayda kalır, talepten PO açılamaz (4.1 madde 1); stok artmaz (O-2); eşleşme sıfır toleransla |
| T-7 | Hata yolları: mükerrer fatura, para birimi uyumsuz, geçersiz durum, bilinmeyen referans, eski sürümle güncelleme (sözleşme) | yerelleştirilmiş ileti, kayıt yok | MOD-0143 dışında ham kod (O-5) |
| T-8 | Silme: yalnız taslak; toplu silme; silinen listede yok | soft delete | ölçülecek |
| T-9 | Tarayıcı ağ ve konsol: servis portuna (5065) doğrudan çağrı yok; 500 yok; yenilemede veri kalıcı | temiz | ölçülecek |
| T-10 | Bloke tedarikçi (MOD-0140 DL-6 öncesi taban ölçümü): `Blocked` tedarikçiyle PO / fatura / RFx / sözleşme | (DL-6 sonrası) red | bugün oluşturulur — WP-0140-DL6 |

Kanıt: ekran görüntüsü + ağ kaydı + servis günlüğü, modül başına. Yer önerisi:
`docs/records/acceptance-reports/<yıl-ay>/mvp2-acceptance-01/` (emsal: `2026-11/mvp6-q500-q504-01/VER-REPORT.md` + `CT-DISPOSITION.md`).

## 6. Eksik iş listesi ve önerilen iş paketleri (çalışma adları)

**Ortak (beş modül, altı ekran):**

| # | İş | Kapsam | Büyüklük | Not |
|---|---|---|---|---|
| E-1 | `WP-PROC-UAS-01` — yetkisiz yüzey | Altı Web denetleyicisi + Create / Edit / Details görünümleri: izin yoksa `_AccessDenied`, yönlendirme yok; kayıt bulunamazsa 404 yüzeyi; liste düğmeleri izne göre. Test + sabotaj (izin denetimini kaldır → kırmızı) | orta | T-3 / T-4 doğrularsa kabulün ön koşulu |
| E-2 | `WP-PROC-ERR-L10N-01` — hata kodu yerelleştirmesi | Beş denetleyicide kod → 7 dilli anahtar (MOD-0143 deseni); istisna iletisi gizlenir; MOD-0140 DL-6'nın red kodu dahil | küçük–orta | 5 × 7 RESX; MOD-0143 testinin kopyası |
| E-3 | `WP-PROC-DT-01` — doğrulayıcı sapmaları | Altı ekranda üç sapma; `data_mode` paketlere yazılır | küçük | BL-440: sahibe sorulur. **Paket metni değişirse beş paket yeni onay satırı ister** (bugün "eski onay geçerli") |
| E-4 | `WP-PROC-HOST-TESTS-01` — gerçek ana makine testleri | Modül başına: izin matrisi (403), kiracı ve şirket izolasyonu (404), soft delete; gerçek Mongo. Sabotaj: depo süzgecinden `TenantId` / `LegalEntityId` çıkar → kırmızı | orta | O-1'i kapatır; "unauthorized 403" ve "cross-tenant 404" AC'lerinin tek gerçek ölçümü |

**Modüle özel:**

| Modül | Eksik | Öneri |
|---|---|---|
| MOD-0141 | (a) Talebin onay sonucu yazılmıyor → talepten PO açılamıyor | Gerçek MOD-0023 bağı (MOD-0140 DL-4 deseni: şablon + atama kuralı MOD-0023 sahibinden). Küçük iş değil; paket revizyonu ve Ali. Aynı istemci PO onayı, sözleşme etkinleştirme ve istisna çözümünde de kullanılır (O-3) |
| MOD-0141 | (b) `PATCH` / `update` yok | `WP-0141-UPDATE-01`: `UpdateRequisition`, `UpdatePurchaseOrder` (yalnız Draft, `If-Match`), iki `update` izni, manifest Edit sayfaları `update`'e, Web Edit POST gerçek, sözleşmeye eklemeli not (ASSUMPTION-P2P-0141-02), rol köprüsü. **Ya da** paketten çıkarılır (revizyon + onay) — sahip kararı |
| MOD-0141 | (c) Para birimi = taban para birimi denetimi yok; (d) GRN PO durumunu güncellemiyor; GRN onaysız PO'ya da yazılıyor | (c) kaynağı (MDM şirket kaydı) karar ister; (d) paket §20'de takip — MOD-0142-FU01'de `PartiallyReceived` geçmiyor, sahipsiz |
| MOD-0142 | Gerçek stok, konum, şirketler arası red | MOD-0142-FU01 (`WP-0142-FU01-DL1`, kapısı kapalı). Olay yayını ve toplu silme yolu sapması kabul kaydına yazılır |
| MOD-0143 | Tolerans politikası; istisna çözümü onaya bağlı değil | OD-2 kararı (kim, hangi değer); MOD-0023 bağı (yukarıdaki ortak istemci) |
| MOD-0144 | `InReview` / `Expired` geçişleri; sabit `"USD"` | Küçük iş (`WP-0144-LIFECYCLE-01`) ya da sahip takip işine alır; OD-4 kararı önce |
| MOD-0145 | `Evaluating` geçişi; `RfxAwarded` olayı; `evaluationScore` | Küçük iş (`WP-0145-LIFECYCLE-01`) ya da takip (paket §20 puanlama motorunu zaten takip sayar) |
| hepsi | Ürün doğrulaması; denetim | `WP-PROC-PM-01` (var, kapısı kapalı); BL-501 merkezi erteleme — kabul kaydında adıyla |

## 7. CT koşu sırası

1. Hat dalında taban ölçümü: Procurement tam suite (süzgeçsiz; `DITEN_TEST_MONGOD`, 27017 kullanılmaz), mimari testler,
   `frontend/Diten.Web.Tests`; sayılar ve aynı gün `origin/main` karşılaştırması. Bu belgedeki test adlarının yeşil olduğu burada ölçülür.
2. Bölüm 4 tablolarındaki **K** satırları test çıktısıyla işaretlenir; **KŞ** satırlarına taklidin adı yazılır.
3. Canlı tur T-1…T-10 (Bölüm 5); O-4 ve O-5 canlı doğrulanır.
4. Sahip kararları (Bölüm 8) → E-1…E-4 ve modüle özel işlerin sırası.
5. İşler bittikçe modül başına kabul kaydı: seviye, koşul listesi (taklitler, açık kararlar), bilinen sapmalar, kanıt yolu.

Önerilen iş sırası: WP-0140-DL6 → E-2 (DL-6 kodu dahil) → E-1 → E-4 → E-3 → MOD-0141 (b) → MOD-0144 / MOD-0145 küçük işleri.
MOD-0023 bağı ve OD-2 / OD-4 Ali'nin cevabına bağlıdır.

## 8. Açık kararlar

1. MOD-0141 güncelleme: yazılsın mı (öneri), paketten mi çıkarılsın?
2. Talep onayı ve öteki onaylar: gerçek MOD-0023 bağı için şablon ve atama kuralı — Ali (MOD-0140 S-3 ile birlikte sorulabilir). Tarih: TBD.
3. OD-2 (eşleştirme toleransı: sahibi ve değeri) — TBD. OD-4 (Contracting MVP-2 içinde mi) — TBD.
4. MOD-0144 ve MOD-0145'in eksik geçişleri: şimdi mi yazılsın, yazılı takip işi olarak mı kabul edilsin (seviye buna göre Bekler / Koşullu)?
5. Kaydetmeyen Edit sayfaları (MOD-0142, 0143, 0145; MOD-0141'de (b) kararına bağlı): kalsın mı, menüden / listeden kaldırılsın mı?
6. Paket düzeltmeleri (`data_mode`, toplu silme yolu, sözleşme notları) beş pakette yeni onay ister — onaylayan kim (Ali)?
7. DataTable sapmaları (O-6): bu işte düzeltilsin mi (BL-440 sorusu)?
8. MOD-0141…0145 paketlerinde sahip `procurement / control-tower`, dal `feature/procurement-mvp-2` yazıyor; B-4 sonrası sahip ve dal satırı güncellenecek mi?
