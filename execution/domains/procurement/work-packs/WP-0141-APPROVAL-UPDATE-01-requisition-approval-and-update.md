# WP-0141-APPROVAL-UPDATE-01 — MOD-0141: talep onayı (onay / red) ve talep / sipariş güncelleme — paket revizyon taslağı + iş paketi

> **TASLAK — başlama kapısı KAPALI** (Bölüm 3). Ölçüm sonucu: paket **güncellemeyi adıyla kapsıyor ama ayrıntısı eksik; talebin onay
> sonucunu (onay / red) uygulanabilir biçimde kapsamıyor.** Bu yüzden belge iki parçadır: (I) MOD-0141 paket revizyon taslağı (Bölüm 4;
> **pakete yazılmadı** — Beste'nin Bölüm 9'daki cevabına bağlı), (II) revizyon onaylanınca koşulacak iş paketi (Bölüm 5–8). Kod, commit
> ya da dağıtım izni değildir. Yeni MOD kimliği açılmadı.
>
> **Karar notu (2026-11-30).** Bölüm 4 taslağı MOD-0141 Revizyon 2 olarak pakete yazıldı ve sahip kararları R-1…R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2)
> ile CT kararlarına göre yerinde tamamlandı; çakışmada **paket kazanır**. Bu belgede yalnız kararlarla çelişen satırlar düzeltildi.
> Kısaca: (R-1) `procurement.requisitions.approve` → Satın Alma Yöneticisi rolü, iki `update` izni → bugün ilgili `create` iznini
> taşıyan roller; Auth rol şablonu güncellemesi Ali'nin işidir, bu iş Auth dosyasına dokunmaz (rolün koddaki adı Ali'den teyit edilir).
> (R-2) `SubmittedBy` alanı boş eski talepte karar 409. (R-3) sipariş onayındaki sahte `WF-` kimliği de kalkar (DL-2). (R-4) boş para
> birimi siparişte de 422. (R-5) davranışı değişen `SubmitRequisition` ve `ApprovePurchaseOrder` DL-2'de denetime bağlanır. CT kararları:
> `REQUISITION_SELF_APPROVAL_FORBIDDEN` (403); `If-Match` eksikse 422; farklı `supplierId` / `requisitionId` 422; red gerekçesi en çok
> 1000 karakter; dört göz her aktöre uygulanır; her yeni uçta hata önceliği 403 → 404 → 409 → 422; sözleşme 1.1.0 → 1.2.0.
>
> **Karar notu — paket Revizyon 3 (2026-11-30).** MOD-0141 Revizyon 2 bağımsız incelemeden geçemedi (KOŞULLU; `docs/records/reviews/MOD-0141/2026-11-30-a0b936b1.md`) ve onaylanmadı; paket Revizyon 3 olarak yeniden yazıldı (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-06.md`). Çakışmada **paket kazanır**; bu belgede yalnız çelişen satırlar düzeltildi: (F-1) pipeline doğrulayıcısı hata bulursa 400 döner — yeni dört komut için doğrulayıcı dosyası **yazılmaz**, kural handler'da uygulanır ve 422 döner (Bölüm 5 DL-1 ve DL-2; AC-4); sipariş oluşturmada boş para birimi bugün 400'dür, hedef 422 — davranış değişikliği (DL-1); (F-2) `version` zaten yanıttadır; (F-7) `CONCURRENCY_CONFLICT` için ayrı yanıt bileşeni (Bölüm 4 R-B). "Dört göz kuralına istisna yok" (V-4) ve "taslak siparişte tedarikçi / talep bağı değiştirilemez" (V-5) artık **sahip kararıdır**. Bu belgede yazılı olmayan Revizyon 3 kuralları — anahtarsız karar 422, onay gerekçesinde 1000 karakter, sipariş satır kimliklerinin korunması, liste dışa aktarma ucu (V-2), `CreatePurchaseOrder` denetimi (V-9) — için paket okunur.
>
> **Karar notu — Revizyon 6 (2026-12-01) — paket Revizyon 4.** MOD-0141 Revizyon 4 olarak yazıldı (onaysız): düzeltme planı `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md` **D-01** (siparişi oluşturan onaylayamaz ve reddedemez — 403 `PURCHASE_ORDER_SELF_APPROVAL_FORBIDDEN`; Reddet yolu; talepteki sahip kararı V-4'ün siparişe uygulanması) ve **K-160** (sipariş kapatma ve iptal; iki yeni izin). İkisi bu işin dilimlerinde **değildir**: paketin yeni dilimleri DL-9 (servis) ve DL-10 (Web + manifest); iş paketi yoktur, CT açar. Çakışmada **paket kazanır**; bu belgede yalnız çelişen satır düzeltildi: §4 / §8 R-3 satırındaki "kural ve izin değişmez" bu işin DL-2'si için geçerlidir; dört göz sipariş onayına paketin DL-9'unda eklenir. Bu işin "kapsam dışı" listesindeki `Cancelled` (talep) ve GRN'in sipariş durumunu güncellemesi (MOD-0142 DL-6) aynen kapsam dışıdır.
> **Karar notu — Revizyon 7 (2026-12-01) — paket Revizyon 5.** MOD-0141 Revizyon 5 olarak yazıldı (onaysız): inceleme `docs/records/reviews/MOD-0141/2026-12-01-5cf0b22b.md` (KOŞULLU) ve Revizyon 3 incelemesi `docs/records/reviews/MOD-0141/2026-11-30-f4274982.md` bulguları, sahip kararları **H-1…H-6** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-07.md`). Sahip kararı **H-4**: paketin Revizyon 5'i, Revizyon 4'ün ve 3'ün yerine geçer; tek onay. Çakışmada **paket kazanır**; bu belgede yalnız çelişen satırlar düzeltildi: sözleşme sürüm numarası sabit değildir — sözleşme yazan her dilim dilim başında `origin/main` + bir küçük sürüm alır (Revizyon 3 incelemesi F-4; CT önerisi); "1.2.0" geçen Bölüm 4 ve Bölüm 5 satırları buna göre işaretlendi. Bu işin dilimlerine düşen öteki ek: (DL-2 = paketin DL-7'si) talep `approve` / `reject` uçları gövde parametresini `EmptyBodyBehavior.Allow` ile bildirir — gövdesiz onay 200, gövdesiz red 422, 400 değil (Revizyon 3 incelemesi F-3; CT önerisi; paket §8, AC-6, S42). H-1…H-6'nın kuralları (sipariş ret / kapatma / iptal rolü, ret = `Cancelled`, `CreatedBy` boş taslakta 409, iptal ve mal kabul yarışı) paketin DL-9 / DL-10'undadır; bu işin dilimlerinde değildir.
>
> **Karar notu — Revizyon 8 (2026-12-01) — paket Revizyon 6.** MOD-0141 Revizyon 6 olarak yazıldı (onaysız): inceleme `docs/records/reviews/MOD-0141/2026-12-01-d5b74b43.md` (KOŞULLU) bulguları F-1…F-5, sahip kararları **J-1**, **J-2** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-08.md`) ve yeni taban `origin/main` `5d4b97957`. Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur. Bu işin dilimlerine düşen ek (CT önerisi): (DL-2 = paketin DL-7'si; DL-3 = paketin DL-8'i) gövdesiz POST'ta denetleyici `null` gövdeyi boş gerekçeye eşler (500 olmaz); uzunluk bildirmeyen boş gövdenin çerçeve sonucu (olası 415) dilim başında ölçülür; Web proxy'si gerekçesiz istekte `{}` gönderir; Gateway üzerinden ölçüm canlı turdadır (paket §8, AC-20 / AC-21 kalıbı, S48). J-1 (süren mal kabul varken kapatma 409 `PO_HAS_PENDING_RECEIPTS`), iptal / kapatma okuma sırası ve J-2'nin fatura etkisi paketin DL-9 / DL-10'undadır; bu işin dilimlerinde değildir. Denetim defteri ölçümü `5d4b97957`'de 27'dir; bu işin DL-2'si iki satır düşer (paket §5 ortak liste).
> **Karar notu — Revizyon 9 (2026-12-01) — paket Revizyon 7.** MOD-0141 Revizyon 7 olarak yazıldı (onaysız): inceleme `docs/records/reviews/MOD-0141/2026-12-01-f83faebf.md` (KOŞULLU) bulguları F-1, F-2 ve sahip kararları **L-1**, **L-2** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-09.md`). Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur. L-1 (kapatma ve iptal sayımında `ManuallyResolved` taslak mal kabul sayılmaz; çözüm bekleyen sayılır) ve L-2 (siparişte eşleştirilmemiş fatura ya da açık istisna varken kapatma 409 `PO_HAS_UNMATCHED_INVOICES` — ad CT önerisi; duyuru "sipariş kapatılmadan önce faturası girilmiş ve eşleştirilmiş olmalıdır") paketin DL-9 / DL-10'undadır; bu işin dilimlerinde değildir. Ortak denetim defteri paragrafı değişmedi (`5d4b97957`'de 27; bu işin DL-2'si iki satır düşer — paket §5 ortak liste).
> **Karar notu — Revizyon 8 (2026-12-01) — paket Revizyon 8 (dar).** MOD-0141 Revizyon 8 olarak yazıldı (onaysız): inceleme `docs/records/reviews/MOD-0141/2026-12-01-8351f9fd.md` (KOŞULLU) bulguları F-1…F-3; yeni sahip kararı yok, eklenenler CT önerisi. Çakışmada **paket kazanır**; bu belgede çelişen satır yoktur. Bu işin dilimlerine düşen ek (F-3; CT önerisi): (DL-1 = paketin DL-6'sı) yeni oluşturulmuş taslak `version` 0 ile doğar ve `If-Match: 0` ile ilk güncelleme 200 döner — servis testi, S65 (paket AC-3); (DL-3 = paketin DL-8'i) Edit sayfası gizli `version` alanını 0 değeriyle çizer ve giden `PATCH`'te `If-Match: 0` bulunur — Web proxy testi (emsal `CycleCountProxyControllerTests.cs:498`), görünüm testi ve vitest, S66…S68 (paket AC-13). F-1 (`ManuallyResolved` taslağın stoğu — bilinen sınır) ve F-2 (tek yetkili kullanıcılı kiracıda açık istisnalı faturanın siparişi kapatılamaz — bilinen sınır; AC-25 metni) paketin DL-9 / DL-10'undadır; bu işin dilimlerinde değildir. Ortak denetim defteri paragrafı değişmedi.

## 1. Künye

| Alan | Değer |
|---|---|
| Kimlik | WP-0141-APPROVAL-UPDATE-01 (çalışma adı) · Modül MOD-0141 Requisition & Purchase Orders (procurement, `Diten.ProcurementService`, kiracı modülü, 7 dil) |
| Kimlik ön kontrolü | `verify_module_id.py . --check-id MOD-0141 --name "Requisition & Purchase Orders"` → `OK  MOD-0141: proven against Blueprint/registry`, çıkış 0 (2026-11-30). Bağımlılık MOD-0023'ün Blueprint adı: "Workflow Designer (Approvals/SLAs/Escalations)" (aynı araç) |
| Paket | `execution/domains/procurement/module-packs/MOD-0141-requisition-purchase-orders.md` — `ready-for-dev`; `pack_approval.py check … --ref origin/main`: "kural başlangıcından beri değişmedi … eski onay geçerli", çıkış 0 (2026-11-30). **Metin değişince bu koruma düşer; yeni inceleme + onay satırı gerekir** |
| Sahip kararı | `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3 **P-3** ("MOD-0141 talep onayı ve güncelleme: yazılır — paket revizyonu / iş paketi"), MVP-2 sırası madde (4); P-5 dal kuralı. Ölçüm: `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` §4.1, §6 MOD-0141 (a), (b) |
| Sahip / CT | merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste) / MVP-2 CT. Revizyonun onaylayanı: öneri Ali (`GMG-ERP`); yazar CT |
| Ölçüm tabanı | `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `feature/sce/mod-0173-inventory-ledger-valuation` `aa3ea53d3`. Kod okundu; build ve test koşulmadı |
| Durum | **draft** |

## 2. Kapsam ölçümü (paket §3, §12–§16; sözleşme; kod)

| Konu | Pakette yazan | Sözleşme (`requisition-po.openapi.yaml` 1.1.0, FROZEN) | Kod | Yargı |
|---|---|---|---|---|
| Talebi onaya gönderme | §3 `SubmitRequisition`; §12 `:135`; §16 madde 1 "`POST /submit` → onaya gönderir (MOD-0023 workflowInstanceId)" | `submitRequisition` `:84` | Var; `Draft → Submitted`; kimlik sahte (`SubmitRequisitionHandler.cs:47,60-61`, `"WF-" + Guid`) | Kapsamda, yazılmış; MOD-0023 çağrısı yok (gap planı O-3) |
| **Talebin onay sonucu (`Approved` / `Rejected`)** | Yaşam döngüsü kapsamda (§2 `:26`, §4 `:44`) ve akış "Requisition → (onay, MOD-0023) → PurchaseOrder" (§1 `:23`). **Ama:** §3'te onay / red komutu yok, uç yok, izin yok (`procurement.requisitions.{read\|create\|update\|delete\|bulk-delete\|submit}` `:37`); §12'de kural satırı, §13'te hata yolu, §16'da ölçüt yok; sonucun MOD-0023'ten nasıl geleceği (uzlaştırma, olay, uç) yazılı değil | Onay / red işlemi yok (`:20-169`); `Requisition` şemasında karar alanı yok (`:192-200`) | **Yazan kod yok** — `RequisitionStatus.Approved` yalnız okunur (`CreatePurchaseOrderHandler.cs:91`); talepten PO açmak her zaman 422 | **Paket kapsamıyor → revizyon gerekir** (Bölüm 4, R-A) |
| Onayın MOD-0023'e bağı | §1, §4 `:52` "submit'te MOD-0023'ten atanır", §7 `:102`, §16 madde 1 — paket onayı MOD-0023'e bağlar | — | Bağ yok. Gerçek bağ için MOD-0023'te yayımlı şablon + atama kuralı gerekir; sahibi Ali. Bugünkü kayıt: Ali yalnız **tedarikçi onboarding** şablonu için "ayrıca dönecek" (`docs/records/decisions/2026-11/ali-mdm-auth-answers-2026-11-30.md` §2, B satırı); talep şablonu hiçbir kayıtta istenmemiş | **Açık — Ali'de.** Bölüm 9 Soru 1 |
| Talep güncelleme | §3 `:32` `UpdateRequisition`; izin `update` `:37`; §8 `:110` "update optimistic concurrency (`If-Match`/rowVersion) → 409"; ASSUMPTION-P2P-0141-02 `:81` (`PATCH /api/{res}/{id}`, eklemeli), -03 `:82`; §13 `:142`; §16 madde 6 `:161` | `PATCH` işlemi yok (1.1.0'a yalnız delete / bulk-delete katıldı, `:11`); `Requisition` şemasında sürüm alanı yok | Yok: denetleyicide `PATCH` yok, `Update*` komutu yok, `procurement.requisitions.update` kodda geçmiyor; Web Edit POST "desteklenmiyor" der (`frontend/Diten.Web/Controllers/RequisitionsController.cs:121`); manifest Edit sayfası `read` ister | **Kapsamda (adıyla).** Eksik ayrıntı: hangi durumda, hangi alanlar, sürümün istemciye nasıl verileceği, sözleşmeye eklemeli işlem, denetim olayı → aynı revizyonda yazılır (R-B) |
| Sipariş güncelleme | §3 `:32` `UpdatePurchaseOrder`; izin `:37`; aynı §8, ASSUMPTION, §13, §16 satırları | `PATCH` yok; `PurchaseOrder` şemasında sürüm alanı yok | Yok (Web `PurchaseOrdersController.cs:121` "desteklenmiyor") | **Kapsamda (adıyla)**; aynı eksikler (R-B) |
| Repo Scope | §5 `:84-92` | Sözleşme dosyası için yazım satırı yok (§2 "Owned contract" der, §6 korunanlar listesinde değil) | — | Web denetleyicileri, Web modelleri, testler, manifest ve sözleşme dosyası yazılı değil → revizyonda eklenir (R-C; `WP-PROC-COMMON-01` Bölüm 5 ile **tek revizyonda** birleşmeli) |
| Denetim | §21 "Audited Events" yok (paket AUD-001'den eski) | — | `tests/architecture/audit-ledger/Diten.ProcurementService.md` "Bilinen borç **yalnız küçülür**, satır eklemek yasaktır" — yeni komut ya denetlenir ya da mimari test kırmızıdır | Yeni dört komut BL-501 yol `b` ile denetlenmek zorunda → §21 revizyonda yazılır (R-D) |

**Ek ölçümler:** (1) Sözleşmedeki ortak 409 `StateConflict` (`INVALID_STATE`) dışında eşzamanlılık kodu yok. (2) MOD-0144'ün mevcut
güncellemesi istemciden sürüm **almaz** (`ContractsController.cs:125-140`; sürüm aynı istekte okunup yazılır) — MOD-0141 paketi `If-Match`
ister; kopyalanacak desen MOD-0140'tır (`SuppliersController.cs:25,136-144,236-238`; `UpdateSupplierHandler.cs:20-42`). (3) Rol ekranı
köprüsünde `update`, `approve`, `reject`, `submit` fiilleri `origin/main`'de var (`Views/Governance/RoleAssignments/_IndexL10n.cshtml:168,192,193,195`)
— yeni fiil gerekmez. (4) Manifest (`RequisitionPurchaseOrdersManifestProvider.cs`) yalnız hat dalında; `origin/main`'de yok (gap planı O-8).

**Kapsam dışı / bilinen sınır (bu iş yazmaz, rapora yazılır):** `Converted` ve `Cancelled` durumlarını yazan kod yok (aynı onaylı
talepten birden çok PO açılabilir); PO para birimi = şirketin taban para birimi denetimi (kaynağı karar ister — `WP-0144-0145-STATES-01`
Soru 1 ile aynı konu); GRN'in PO durumunu güncellemesi (`PartiallyReceived` / `Received`); PO onayının MOD-0023'e bağı; ürün seçiciler
(`WP-PROC-PM-01`); UAS-001 kapıları ve hata kodu çevirisi (`WP-PROC-COMMON-01`).

## 3. Başlama kapısı

| # | Kapı | Bugün | Kim |
|---|---|---|---|
| G-1 | Bölüm 9 Soru 1 (onay yolu) cevaplandı ve karar kaydında | **yok** | Beste (gerekirse Ali) |
| G-2 | MOD-0141 revizyonu (Bölüm 4) pakete işlendi; CT-APR-02 bağımsız incelemesi + CT-APR-01 onay satırı **main'de**; `pack_approval.py check … --ref origin/main` yeni sha için "onaylı" | **yok** (taslak bu belgede) | CT (yazar), Ali (onay — öneri) |
| G-3 | Önceki işler: `WP-0140-DL6` (aynı `CreatePurchaseOrderHandler.cs`) ve `WP-PROC-COMMON-01` DL-1 / DL-2 (aynı Web denetleyicileri ve Edit / Details sayfaları) birleşmiş ya da CT sırayı yazılı değiştirmiş | yok | CT |
| G-4 | DL-3 için (manifest ve Web): beş manifest dosyası `origin/main`'de (bugün yalnız hat dalında) | **yok** | Beste / Ali (hat dalının birleşmesi) |
| G-5 | (yalnız Soru 1 = (b) ise) MOD-0023'te talep onayı şablonu yayımlı + atama kuralı belli | yok | Ali |

**Kapı durumu: KAPALI.** DL-0 (revizyonun pakete yazılması) G-1'den sonra başlar; kod G-2'den sonra.

## 4. Paket revizyon taslağı — MOD-0141 (öneri metni; pakete yazılmadı)

Aşağıdaki taslak Soru 1'in **(a) "MOD-0023 gelene kadar modül içi basit onay"** cevabına göredir. (b) seçilirse R-A, MOD-0140 DL-4
desenine göre yeniden yazılır (şablon + atama kuralı, okuma anı uzlaştırması, `RecordDecision` iç komutu; HTTP onay ucu olmaz) ve G-5 eklenir.

**R-A — talep onayı ve reddi**

| Yer | Taslak |
|---|---|
| §3 Commands | + `ApproveRequisition`, `RejectRequisition` |
| §3 API | + `POST /api/requisitions/{requisitionId}/approve`, `POST /api/requisitions/{requisitionId}/reject` (gövde: `reason`, red için zorunlu) |
| §3 / §14 Permissions | + `procurement.requisitions.approve` (tek izin, iki eylem; ayrı `reject` izni açılmaz) |
| §4 Requisition | + `SubmittedBy`, `SubmittedAt`, `DecidedBy`, `DecidedAt`, `DecisionReason` (sunucu yazar; yükte gelmez). `WorkflowInstanceId`: modül içi onayda **boş kalır** — sahte `WF-` kimliği üretimi kalkar (uydurma kimlik); MOD-0023 bağlanınca dolar |
| §8 / §12 | Yalnız `Submitted` → `Approved` / `Rejected`; başka durumdan 409 `INVALID_STATE`. `Idempotency-Key` zorunlu; aynı anahtarla tekrar mevcut durumu döner. Red gerekçesi boşsa 422 `VALIDATION_FAILED`. (Soru 2 = "hayır" ise) talebi gönderen kendi talebini onaylayamaz / reddedemez → 403 |
| §13 | Onaylı / reddedilmiş talebe ikinci karar → 409; izinsiz → 403; başka şirketin / kiracının talebi → 404; taslak talebe karar → 409 |
| §16 | "Onaylanan talepten PO açılır (201); onaylanmamış / reddedilmiş talepten PO 422 `VALIDATION_FAILED`" + karar ölçütleri. Madde 1'deki "(MOD-0023 workflowInstanceId)" ifadesi "modül içi onay; MOD-0023 bağı takip işi" olarak değişir |
| §19 / §20 | Karar atfı (P-3 + Soru 1 cevabı). Takip: MOD-0023 bağı (şablon ve atama kuralı Ali'den gelince; ayrı revizyon ya da takip paketi — kimlik gerekiyorsa ön kontrolle, burada açılmadı) |
| §4 / §8 (sahip kararı R-3) | Sipariş onayı (`ApprovePurchaseOrder`) da sahte `WF-` kimliği üretmez: `WorkflowInstanceId` boş kalır (talep ile aynı davranış); kural ve izin bu işte değişmez (Karar notu — Revizyon 6: dört göz — D-01 — paketin DL-9'unda eklenir) |
| §8 (sahip kararı R-2) | `SubmittedBy` alanı boş (bu işten önce gönderilmiş) `Submitted` talepte karar 409 `INVALID_STATE`; kullanıcı talebi yeniden oluşturur |
| Sözleşme | `requisition-po.openapi.yaml` 1.1.0 → **1.2.0, yalnız eklemeli** (Karar notu — Revizyon 7: numara sabit değildir, dilim başında `origin/main` + bir küçük sürüm): iki yeni işlem; `Requisition` şemasına isteğe bağlı karar alanları. Mevcut işlem, parametre, alan, enum ve yanıt kodu değişmez (`RequisitionStatus` enum'ında `Approved` / `Rejected` zaten var) |

**R-B — güncelleme (paketteki iki komutun ayrıntısı)**

| Yer | Taslak |
|---|---|
| §3 API | + `PATCH /api/requisitions/{requisitionId}`, `PATCH /api/purchase-orders/{poId}` (ASSUMPTION-P2P-0141-02'nin somut hâli) |
| §8 / §12 | Yalnız `Draft` güncellenir; başka durum 409 `INVALID_STATE`. `If-Match` (kaydın sürümü) **zorunlu**: eksik ya da sayı değilse 422 `VALIDATION_FAILED`; eski sürüm 409 `CONCURRENCY_CONFLICT`, sessiz üzerine yazma yok. Gövde tam değiştirmedir: talepte `lines`, `justification`; siparişte `lines`, `currency`, `sourceSystem`, `externalRef`. **Siparişte `supplierId` ve `requisitionId` değiştirilemez** (değişecekse taslak silinir, yenisi açılır — tedarikçi uygunluk kuralı yalnız oluşturmada kalır, MOD-0140 DL-6). Doğrulama oluşturmayla aynı (≥1 satır, miktar > 0, birim fiyat ≥ 0, ondalık metin, ürün fail-closed); tutarlar sunucuda yeniden hesaplanır |
| §4 / sözleşme | `Requisition` ve `PurchaseOrder` **sözleşme şemasına** isteğe bağlı `version` (tamsayı) — istemci `If-Match` için okur; alan yanıtta bugün de vardır (`RequisitionModels.cs:29`, `PurchaseOrderModels.cs:34` — paket Revizyon 3, F-2). Sözleşmenin DL-1 sürümüne (Karar notu — Revizyon 7: numara dilim başında ölçülür) iki `PATCH` işlemi; `CONCURRENCY_CONFLICT` ortak 409 bileşeninin açıklamasına yazılmaz — iki `PATCH` işlemi için **ayrı yanıt bileşeni** eklenir (paket Revizyon 3, F-7; kod adı SUPPLIER sözleşmesindekiyle aynı) |
| §16 | Madde 6 ölçülebilir hâle gelir: taslak güncellenir (200); gönderilmiş / onaylı kayıt 409; eski sürüm 409 ve kayıt değişmez; `If-Match` yoksa 422 |
| Manifest / Web | Edit sayfalarının izni `read` → `update`; Edit POST gerçek kaydeder |

**R-C — Repo Scope:** `WP-PROC-COMMON-01` Bölüm 5 R-2 satırları + `docs/analysis/contracts/requisition-po.openapi.yaml` (sahip olunan
sözleşme; yalnız eklemeli). **R-D — §21 Audited Events:** dört yeni komut (`UpdateRequisition`, `UpdatePurchaseOrder`,
`ApproveRequisition`, `RejectRequisition`) BL-501 yol `b` (`ICentralAuditDeclaration`; iş verisiyle aynı Mongo işleminde
`CentralAuditTransaction.EnlistAsync`; servis genelinde `RequireEnlistment = true`); olay adları ve kategori revizyonda yazılır
(tedarikçi komutları `MasterData` kullanır — satın alma belgesi için uygun Platform `AuditCategory` değeri revizyon sırasında ölçülür,
burada varsayılmadı — CT kararı 2026-11-30: kategori `MasterData`, MOD-0140 emsali). Sahip kararı R-5 (2026-11-30): davranışı değişen `SubmitRequisition` ve `ApprovePurchaseOrder` DL-2'de denetime bağlanır, satırları defterden çıkar ve `AuditTrailStandardTests` içindeki `Debt` sabiti iki azalır; kalan altı mevcut komut "Bilinen borç"ta kalır. **R-E — standart bölümler:** `data_mode` / `screens`,
`## Teslim dilimleri` tablosu (teslim edilmiş kapsam + bu işin dilimleri; plan satırı CT'ye verilmediyse `plan satırı yok`), revizyon
notu. Risk: yeni izin + yeni uçlar + sözleşme sürümü → **HIGH**.

## 5. Yapılacak iş (revizyon onaylandıktan sonra) ve dosyalar

Kök: `services/Diten.ProcurementService/`. Her dilim ayrı kısa dal ve ayrı PR (Bölüm 8).

| Dilim | İş | Dosyalar |
|---|---|---|
| DL-0 (kodsuz) | Bölüm 4 taslağı pakete işlenir; inceleme + onay satırı | `execution/domains/procurement/module-packs/MOD-0141-requisition-purchase-orders.md`; `execution/approvals/{reviews,approvals}.tsv`; `docs/records/reviews/MOD-0141/**` |
| DL-1 | Güncelleme — servis | `src/…Application/Features/Requisition/Commands/UpdateRequisitionCommand.cs`, `Handlers/CommandHandlers/UpdateRequisitionHandler.cs` (doğrulayıcı dosyası **yazılmaz** — paket Revizyon 3, F-1: kural handler'da, 422); `Features/PurchaseOrder/` altında aynı ikili (`UpdatePurchaseOrder…`) + `Validators/CreatePurchaseOrderValidator.cs` (yalnız para birimi kuralı çıkar) ve `PurchaseOrderModels.cs` içindeki istek kaydı (para birimi boş geçilebilir) — sipariş oluşturmada boş para biriminin 400 → 422 olması (R-4); `RequisitionModels.cs`, `PurchaseOrderModels.cs`, iki `…Mapping.cs` (`version`); `src/…Api/Controllers/RequisitionsController.cs`, `PurchaseOrdersController.cs` (`PATCH`, `[HasPermission("procurement.requisitions.update" / "procurement.purchase-orders.update")]`); `Persistence/**` (sürüm koşullu yazma + denetim için işlem); `docs/analysis/contracts/requisition-po.openapi.yaml` (DL-1 eklemeli sürümü; numara dilim başında — Karar notu Revizyon 7); testler |
| DL-2 | Talep onayı / reddi — servis | `Features/Requisition/Commands/{Approve,Reject}RequisitionCommand.cs`, `Handlers/CommandHandlers/{Approve,Reject}RequisitionHandler.cs` (doğrulayıcı dosyası **yazılmaz** — paket Revizyon 3, F-1); `Domain/Entities/Requisition.cs` (karar alanları); `SubmitRequisitionHandler.cs` (`SubmittedBy` / `SubmittedAt`; sahte `WF-` üretimi kalkar); `Features/PurchaseOrder/Handlers/CommandHandlers/ApprovePurchaseOrderHandler.cs` (sahte `WF-` üretimi kalkar — sahip kararı R-3); `SubmitRequisitionCommand` ve `ApprovePurchaseOrderCommand` denetim işareti, `tests/architecture/audit-ledger/Diten.ProcurementService.md` (iki satır çıkar) ve `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (`Debt` iki azalır) — sahip kararı R-5; `RequisitionsController.cs` (iki uç, `procurement.requisitions.approve`); sözleşme (DL-1 ile aynı PR'da değilse ayrı eklemeli sürüm; numara dilim başında `origin/main` + bir küçük sürüm — Karar notu Revizyon 7); testler |
| DL-3 | Web + manifest (7 dil) | `frontend/Diten.Web/Controllers/{Requisitions,PurchaseOrders}Controller.cs` (Edit POST gerçek; onay / red proxy eylemleri); `Views/Procurement/Requisitions/{Edit,Details,_Form}.cshtml`, `Views/Procurement/PurchaseOrders/{Edit,_Form}.cshtml`; `wwwroot/assets/js/Procurement/{Requisitions,PurchaseOrders}/{form,details}.js`; `Resources/Views/Procurement/{Requisitions,PurchaseOrders}/*.{en,tr,fr,es,zh,ar,ru}.resx`; `src/…Api/ModuleRegistration/RequisitionPurchaseOrdersManifestProvider.cs` (Edit → `update`; `APPROVE` / `REJECT` eylemleri); `frontend/Diten.Web.Tests/Procurement/**` |

Değişmeyecekler: öteki modüllerin handler'ları; `ocelot.json` (`/api/requisitions/{everything}` ve `/api/purchase-orders/{everything}`
rotalarının yeni alt yolları ve `PATCH` fiilini taşıdığı **iş başında ölçülür**; taşımıyorsa integration-agent işi açılır, bu WP yazmaz);
`.antigravity/**`; Governance rol köprüsü (yeni fiil yok). Denetim koruma testi (`Features/Supplier` kapsamlı, MOD-0140'ın) yeni
komutları kapsayacak biçimde genişletilecekse MOD-0140 test dosyasına dokunulur — XMC-001: önce sorulur.

## 6. Kabul kriterleri

**Güncelleme (DL-1)**

- **AC-1:** `PATCH /api/requisitions/{id}` taslak talebi günceller (200; satırlar ve gerekçe tam değişir); `Submitted` / `Approved` /
  `Rejected` talepte 409 `INVALID_STATE`, kayıt değişmez.
- **AC-2:** `PATCH /api/purchase-orders/{id}` taslak siparişi günceller; `lineAmount` / `totalAmount` sunucuda yeniden hesaplanır;
  `Approved` siparişte 409; gövdede farklı `supplierId` / `requisitionId` 422 `VALIDATION_FAILED` alır, kayıt değişmez (CT kararı 2026-11-30); boş para birimi 422 (sahip kararı R-4).
- **AC-3:** `If-Match` eksik → 422; eski sürüm → 409 `CONCURRENCY_CONFLICT`, kayıt değişmez; doğru sürümle iki ardışık güncelleme
  ikincide yeni sürümü ister (yanıttaki `version` artar).
- **AC-4:** Güncelleme, oluşturmanın gövde kurallarını uygular: boş satır, sıfır / negatif miktar, kayan noktalı sayı → 422 `VALIDATION_FAILED` (oluşturma uçları aynı ihlalde bugün 400 döner — paket Revizyon 3 §8); bilinmeyen ürün → 404 `UNKNOWN_REFERENCE`, sahte doğrulayıcıyla ölçülür (paket Revizyon 3, F-6).
- **AC-5:** İzin: ilgili `update` izni olmadan 403; başka şirketin / kiracının kaydı 404 (gerçek ana makine, gerçek Mongo).

**Talep onayı (DL-2)**

- **AC-6:** `approve`: `Submitted → Approved`; `reject`: `Submitted → Rejected` (gerekçe zorunlu). `Draft`, `Approved`, `Rejected`
  talepte 409 `INVALID_STATE`; `SubmittedBy` alanı boş (bu dilimden önce gönderilmiş) `Submitted` talepte de 409 (sahip kararı R-2). Aynı `Idempotency-Key` ile tekrar ikinci geçiş yapmaz.
- **AC-7:** Onaylı talepten `POST /api/purchase-orders` 201; gönderilmiş ama onaylanmamış ya da reddedilmiş talepten 422 (mevcut
  `Create_with_non_approved_requisition_is_422` yeşil kalır; onaylı yol için yeni test).
- **AC-8:** `procurement.requisitions.approve` olmadan 403; `submit` izni tek başına onaya yetmez. (Soru 2 = "hayır" ise) gönderen kişi
  kendi talebinde 403, başka yetkili kullanıcıda 200.
- **AC-9:** Karar izi kayıtta: kim, ne zaman, (red için) gerekçe; `workflowInstanceId` boş (sahte kimlik yok); sipariş onayı da sahte kimlik üretmez (sahip kararı R-3).
- **AC-10:** Şirket ve kiracı izolasyonu: başka şirketin / kiracının talebine karar 404.

**Denetim ve sözleşme (DL-1, DL-2)**

- **AC-11:** Dört yeni komut BL-501 ile denetlenir: başarılı komut, iş verisiyle aynı Mongo işleminde bir denetim kaydı bırakır;
  başarısız komut ve yazmadan biten tekrar kayıt bırakmaz. `AuditTrailStandardTests` yeşil; "Bilinen borç" listesine satır **eklenmez**; sahip kararı R-5: `SubmitRequisitionCommand` ve `ApprovePurchaseOrderCommand` de denetlenir, iki satır defterden çıkar.
- **AC-12:** `requisition-po.openapi.yaml` yeni sürümü yalnız eklemelidir: önceki sürüme karşı fark ölçümünde silinen / değişen yol,
  işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu **0**; `x-status` ve sürüm notu güncel.

**Web (DL-3)**

- **AC-13:** Requisitions ve PurchaseOrders Edit sayfaları taslağı gerçekten kaydeder; taslak olmayan kayıtta form salt okunur / Edit
  eylemi yok; eski sürümle kayıt "kayıt değişti, yeniden yükleyin" metnini 7 dilde gösterir.
- **AC-14:** Talep Details sayfasında `Submitted` talep için Onayla / Reddet (gerekçe alanı) yalnız `approve` izni olana çizilir; onay
  kutusu, başarı ve hata metinleri 7 dilde; ham kod yok.
- **AC-15:** Manifestte Edit sayfaları `update` ister; rol ekranında `update` ve `approve` izinleri etiketli (ham anahtar yok).
- **AC-16:** Edit / Create / Details UAS-001 kapıları (`WP-PROC-COMMON-01` Parça A) yeni izinlerle çalışır: `update` izni olmayan Edit'te yalnız erişim reddi.

**Ortak**

- **AC-17:** Procurement tam suite, mimari testler, Web testleri ve vitest: dilim başına göre yeni kırmızı yok; atlanan Mongo testi yok.

## 7. Testler ve sabotajlar

- **Handler testleri** (mevcut desen): `RequisitionPo/RequisitionBackendTests.cs`, `PurchaseOrderBackendTests.cs`'e ek.
- **Gerçek ana makine + gerçek Mongo** (`ProcurementApiFactory`, `ProcurementMongoReplicaSet`; 27017–27021 ve ≥49152 dışı, ortak
  geliştirme Mongo'su yok): izin matrisi (yeni dört uç), izolasyon, `If-Match`, denetim kaydı sayımı (`central_audit_outbox`).
- **Sözleşme fark testi** (AC-12) — emsal: MOD-0140 1.2.0 ↔ 1.3.0 fark testi (`Suppliers/Contract/**`).
- **Web:** `frontend/Diten.Web.Tests/Procurement/**` + vitest (Enter / birincil düğme kuralı BL-586: Onayla / Reddet `chord`).

| # | Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | `UpdateRequisitionHandler`'dan durum denetimi (`Draft`) silinir | gönderilmiş talep 409 testi |
| S2 | Güncellemede sürüm koşulu depo sorgusundan çıkarılır | eski sürüm 409 testi (AC-3) |
| S3 | `UpdatePurchaseOrderHandler` tutarları yeniden hesaplamaz | tutar testi (AC-2) |
| S4 | Güncelleme `supplierId`'yi gövdeden yazar | "tedarikçi değişmez" testi (AC-2) |
| S5 | `ApproveRequisitionHandler` durum denetimini atlar | taslak / onaylı talepte 409 testleri (AC-6) |
| S6 | Onay ucundan `[HasPermission("procurement.requisitions.approve")]` silinir ya da `submit` yapılır | 403 testleri (AC-8) |
| S7 | (Soru 2 = "hayır") gönderen = onaylayan denetimi silinir | kendi talebini onaylama testi |
| S8 | Red gerekçesi doğrulaması silinir | gerekçesiz red 422 testi |
| S9 | Onay tekrar denetimi (`Idempotency-Key`) silinir | ikinci geçiş yok testi |
| S10 | Bir komuttan `ICentralAuditDeclaration` ya da enlist çağrısı silinir | denetim kaydı testi / `AuditTrailStandardTests` (AC-11) |
| S11 | Depo süzgecinden `LegalEntityId` (ve ayrı koşuda `TenantId`) çıkarılır | izolasyon testleri (AC-5, AC-10) |
| S12 | `SubmitRequisitionHandler`'a sahte `WF-` üretimi geri konur | AC-9 testi |
| S13 | Web Edit POST "desteklenmiyor" dalına döndürülür | Web kaydetme testi (AC-13) |
| S14 | Details'te Onayla düğmesinin izin koşulu silinir | düğme testi (AC-14) |

Her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz.

## 8. Dal kuralı ve test komutları

- **Dal (P-5):** her dilim `origin/main`'den ayrı kısa dal + ayrı PR (öneri: `docs/procurement/mod-0141-rev-approval-update`,
  `feature/procurement/mod-0141-{dl1-update | dl2-requisition-approval | dl3-web}`). `main`'e commit yok; hat dalında çalışılmaz; stage
  yalnız açık dosya yoluyla. Push ve PR P-5 kararıyla izinli; merge Ali / Beste onayıyla. Push öncesi `origin/main` birleştirilir, ölçüm yenilenir.
- **Procurement tam suite (süzgeçsiz), çıktı dosyaya:**
  `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=wp-0141-approval-update.trx" > <kanıt klasörü>/procurement-suite.txt 2>&1`
  — `DITEN_TEST_MONGOD` gerekli; **27017 kullanılmaz**; aynı anda ikinci Procurement suite koşusu yok.
- **Mimari testler:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- **Web:** `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt klasörü>/web-tests.txt 2>&1`; `frontend/Diten.Web` altında
  `npx vitest run > <kanıt klasörü>/vitest.txt 2>&1` (rol etiketi defteri: `npx vitest run tests/role-assignments-label-ledger.test.js`).
- **Doğrulayıcı (liste dosyalarına dokunulursa):** `PYTHONUTF8=1 python3 .antigravity/scripts/verify_datatable_page.py . --area Procurement --module {Requisitions|PurchaseOrders} --reference compact --format gaps`
- **Onay ölçümü (her dilim başında ve push öncesi):** `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/MOD-0141-requisition-purchase-orders.md --ref origin/main`
- Build ve sabotaj, ana checkout'ta filo `dotnet watch` çalışıyorsa ayrı worktree'de (`-c core.autocrlf=false`).

## 9. Beste'ye sorular (öneriyle)

1. **Talep onayı, iş akışı modülü (MOD-0023) hazır olana kadar modülün kendi içinde basit onayla mı çalışsın?**
   (a) Evet — talep ekranında "Onayla / Reddet"; `procurement.requisitions.approve` izni olan kişi karar verir; MOD-0023 şablonu
   gelince ona bağlanır. (b) Hayır — MOD-0023 şablonu ve atama kuralı (Ali) beklenir; o güne kadar talepten sipariş açılamaz.
   **Öneri: (a).** Gerekçe: bugün talepten sipariş hiç açılamıyor; sipariş onayı zaten aynı basit kuralla çalışıyor; MOD-0023'te talep
   şablonu için kayıtlı bir tarih yok.
2. **Talebi gönderen kişi kendi talebini onaylayabilsin mi?** Öneri: **hayır** (dört göz).
3. **Reddedilen talep yeniden düzenlenip gönderilebilsin mi, kapalı mı kalsın?** Öneri: **kapalı kalsın**, yeni talep açılsın (basit;
   istenirse sonra eklenir).
4. **Revizyonu kim onaylasın?** Öneri: Ali (`GMG-ERP`); yazar CT — MOD-0140 ile aynı.

## 10. Teslim raporu (her dilim)

Dilim başı / sonu commit'leri; AC'ler için test adı + sonuç; S1…S14 çıktıları; suite sayıları (önce / sonra, atlanan = 0); sözleşme fark
ölçümü; `git diff --stat` (revize paketin Repo Scope'u dışında dosya yok); onay ölçümü çıktısı; Bölüm 2 "bilinen sınır" listesi; canlı
tur (gap planı T-6: talep → gönder → onayla → PO).
