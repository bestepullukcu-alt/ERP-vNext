# WP-0140-DL6 — İlişkisi `Active` olmayan tedarikçiye yeni işlem reddi (Procurement içi beş nokta)

> **TASLAK — başlama kapısı KAPALI** (Bölüm 1): tek eksik MOD-0140 **Revizyon 9.5**'in onay satırının main'de olmasıdır. Bu belge
> kod, commit ya da dağıtım izni değildir. Dosya adı ilk taslaktaki gibi kaldı ("blocked-onhold"); kapsam Revizyon 9.4 ile
> `Inactive`'i de içerir.

- **Kimlik:** WP-0140-DL6 · **Modül:** MOD-0140 Supplier Onboarding (KYC/Sanctions/Docs) (procurement, `Diten.ProcurementService`,
  kiracı modülü). Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0140 --name "Supplier Onboarding (KYC/Sanctions/Docs)"`
  → `OK`, çıkış 0 (2026-11-30). Yeni kimlik açılmadı.
- **Paket:** `execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md` **Revizyon 9.5** (taslak; yazar CT,
  `bestepullukcu-alt`; onaylayan Ali, `GMG-ERP`). Taslağın LF sha256'sı (2026-11-30, bu worktree)
  `bb16e83b97ff331a98bed666f27ac3d7107fdd9d6fd6b764a1db31f4e1207b37`; onay satırı main'deki son hâle yazılır ve iş başında yeniden
  ölçülür (`pack_approval.py check … --ref origin/main`). Önceki sürüm: Revizyon 9.3, LF sha256
  `6cb57a5a569600082c438f69949321e9b626200e37e9d90946380dffbaeb3dd6` (main'de "onaylı — HIGH · gmg-10 · 2026-11-06"). Revizyon 9.4 (`12ac4d11…`) onaylanmadı: bağımsız incelemesi KOŞULLU (`docs/records/reviews/MOD-0140/2026-11-30-12ac4d11.md`); bulguları Revizyon 9.5'te işlendi.
- **Dilim:** DL-6 (paket "Teslim dilimleri" DL-6 satırı `:817` ve DL-6 notu `:824`). **Kanıt seviyesi:** E4 (durum değiştiren uçta
  red + kayıt yok).
- **Sahip kararları:** `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3 (Beste, 2026-11-30): **P-1** 422 +
  ayrı hata kodu; **P-2** `Inactive` de reddedilir; **P-5** origin/main'den kısa dal + ayrı PR. Önceki: `ct-owner-decisions-2026-11-27-02.md`
  madde 6 (DL-6 merkezi ekipçe alınır; yüksek riskli revizyon onayı Ali), `ct-owner-decisions-2026-11-30-02.md` madde 3 (B-4: MVP-2'yi
  merkezi ekip yürütür). Analiz: `docs/records/audits/2026-11/mod-0140-next-step-analysis-2026-11-27.md` §4.
- **Sahip:** merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste). **CT doğrulayıcı:** MVP-2 CT. **Durum:** taslak.
- **MVP-2 sırası:** 2. iş (1: MOD-0142-FU01 DL-1; 3: `WP-PROC-COMMON-01`; 4: `WP-0141-APPROVAL-UPDATE-01`; 5: `WP-0144-0145-STATES-01`).
- **Dil:** bu dilim servis kodudur; ekran metni eklemez. Red kodunun 7 dildeki ekran metni `WP-PROC-COMMON-01` işindedir (Bölüm 11 D6-K3).
- **Ölçüm tabanı:** `origin/main` `2cea20b67` (2026-11-30 `git fetch`); hat dalı `feature/sce/mod-0173-inventory-ledger-valuation`
  `aa3ea53d3`. Beş handler iki dalda bayt düzeyinde aynıdır (`git diff` 0 satır). Kod okundu; build ve test koşulmadı.

## 1. Başlama kapısı

| # | Kapı | Bugün (ölçüm) | Kim |
|---|---|---|---|
| G-1 | **Revizyon 9.5 onaylı ve main'de:** CT-APR-02 bağımsız incelemesi (`reviews.tsv` + bulgu dosyası, araç biçiminde) ve CT-APR-01 HIGH onay satırı (`approvals.tsv`; yazar CT `bestepullukcu-alt`, onaylayan ve birleştiren Ali `GMG-ERP`) main'de; `python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md --ref origin/main` → "onaylı — HIGH", çıkış 0, **Revizyon 9.5'in sha256'sı için** | **yok** — main'deki paket Revizyon 9.3'tür (`6cb57a5a…`, onaylı). Revizyon 9.5 bu worktree'de taslaktır; inceleme ve onay satırı yazılmadı (Revizyon 9.4 incelemesi KOŞULLU; onaylanmadı) | CT (revizyon PR'ı, inceleme isteği), Ali (onay + merge) |
| G-2 | İşin dalı: `origin/main`'den kısa dal (P-5); onay ölçümü o dalda da geçer | Karar var (P-5). Hat dalında ölçüm geçmez (`onay dosyası güvenilmez`, çıkış 1) — iş hat dalında yapılmaz | geliştirici |
| G-3 | Red kodu ve `Inactive` kararları kayıtta | **var** — P-1, P-2 (`ct-owner-decisions-2026-11-30-03.md` §3); kodun adı: M-1 düzeltmesi (`ct-owner-decisions-2026-11-30-04.md` §3); paket Revizyon 9.5 §8 `:370`, §13 `:421`, §19 `:722` ve `:732` | — |
| G-4 | Ön koşul dilim: DL-3 ilişki durumu main'de | **var** — PR #459; `Domain/Entities/Supplier.cs:6-12` (`Active`, `OnHold`, `Blocked`, `Inactive`); okuma uyarlayıcısı `Persistence/Suppliers/TenantSharedSupplierLookup.cs:35-49` `Status`'u taşır (`:40`) | — |
| G-5 | XMC-001 onayı (beş dosya başka modüllerin) | **var** — Bölüm 8 | — |
| G-6 | Aynı serviste açık işlerle dosya çakışması | `WP-PROC-PM-01` DL-4 aynı beş handler'dan dördüne dokunur (`IProductReferenceValidator` imzası); `WP-0144-0145-STATES-01` `CreateContractHandler.cs`'e (para birimi) dokunur; `WP-0142-FU01-DL1` ve `WP-PROC-COMMON-01` farklı dosyalarda. Sıra MVP-2 sırasıdır (yukarıda); aynı handler'a aynı anda iki dal açılmaz | CT |

**Kapı durumu: KAPALI.** Açılması için yalnız G-1 (Revizyon 9.5'in onay satırı main'de). Ad Revizyon 9.5'te değişti (Bölüm 11 D6-K1): paket yeniden
yazıldı ve sha256 değişti — onay satırı son hâle yazılır.

## 2. Kapsam (paketten birebir — Revizyon 9.5)

- §5 Repo Scope `:330-334`: "DL-6 yalnız: Procurement içindeki beş tedarikçi doğrulama noktası, yalnız "ilişkisi `Active` olmayan
  (OnHold / Blocked / Inactive) tedarikçiye yeni işlem yok" kontrolü için (…) Kuralın kendisi tek yerde, yukarıdaki
  `…/Features/Supplier/**` altında yazılır; beş nokta onu çağırır, koşulu kopyalamaz. DL-6 sözleşme dosyası, Web dosyası, manifest,
  izin, uç, koleksiyon ya da indeks yazmaz".
- §8 Runtime Constraints `:370`: kural (`Status != Active` → 422 `SUPPLIER_NOT_TRANSACTABLE`), sıra (tekrar → bilinmiyor 404 → red),
  RFx'te bütün istek reddi, iki modelde aynı sonuç, kapsam dışı geçişler.
- §13 Failure Path `:421`: 422 `SUPPLIER_NOT_TRANSACTABLE`, kayıt yok; kod öteki 422'lerden ayrı; yanıt bugünkü zarfla.
- §16 Acceptance Criteria `:487-493` (yedi madde, "(DL-6)" etiketli: AC-DL6-1…AC-DL6-7).
- §17 Test Expectations `:537-539` (testler) ve `:540` (sabotajlar).
- DL-6 notu `:824`; "her dilim ayrı commit, ayrı PR; push öncesi `origin/main` merge" `:826`.
- §8 `:366`: kapalı ilişki şirkette **görünür ve yönetilebilir kalır** — liste, detay, `validate` ve uygunluk uçları değişmez.
- §19 `:722` kaydı: kararların atfı, 2026-10-23 kaydıyla farkın kapanışı, sözleşme etkisi ölçümü; `:732` kaydı: kodun adı ve ölçümü.

Bu dilim sözleşme dosyası yazmaz (§5: `supplier.openapi.yaml`'ı yalnız DL-1, DL-3 ve DL-7 yazar; 1.4.0 değişmez); dört tüketici
sözleşmesine (`requisition-po`, `invoice-match`, `sourcing`, `contracting` — FROZEN) dokunmaz; yeni komut, yeni izin, yeni uç, yeni
koleksiyon ya da indeks açmaz; `Suppliers:Model` anahtarının iki değerinde de (`PerLegalEntity`, `TenantShared`) aynı sonucu verir.

## 3. Ölçülen durum — beş handler'da kontrol yok

Kök: `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/`. Hepsi yalnız "tedarikçi biliniyor mu"ya
bakar; dönen kaydın `Status` alanını okumaz. `Blocked`, `OnHold`, `Inactive`, `SupplierStatus`, `SupplierEligibilityRule` sözcükleri
`PurchaseOrder/`, `InvoiceMatch/`, `Sourcing/`, `Contract/` altında **hiç geçmiyor** (`git grep`, 0 satır).

| # | Dosya (modül) | Tedarikçi okuması | Bugünkü tek kontrol | Tekrar (idempotent) dönüşü |
|---|---|---|---|---|
| 1 | `PurchaseOrder/Handlers/CommandHandlers/CreatePurchaseOrderHandler.cs` (MOD-0141) | `:72` `GetBySupplierIdsAsync` | `:73-76` bilinmiyorsa 404 `UNKNOWN_REFERENCE` | `:42-49` |
| 2 | `InvoiceMatch/Handlers/CommandHandlers/CaptureInvoiceHandler.cs` (MOD-0143) | `:86` `GetBySupplierIdsAsync` | `:87-90` 404 `UNKNOWN_REFERENCE` | `:43-50` |
| 3 | `Sourcing/Handlers/CommandHandlers/CreateRfxEventHandler.cs` (MOD-0145) | `:73` `GetBySupplierIdsAsync` (davetliler) | `:74-78` biri bilinmiyorsa 404 | `:35-42` |
| 4 | `Sourcing/Handlers/CommandHandlers/SubmitBidHandler.cs` (MOD-0145) | `:81` `GetBySupplierIdsAsync` | `:82-85` 404 | `:41-48` |
| 5 | `Contract/Handlers/CommandHandlers/CreateContractHandler.cs` (MOD-0144) | `:61` `GetBySupplierIdAsync` | `:62-65` 404 | `:38-45` |

- Beşi de `ISupplierRepository` üzerinden okur (`Domain/Repositories/ISupplierRepository.cs:19,25`). `PerLegalEntity`'de bu
  `SupplierRepository` (şirket bazlı `suppliers`), `TenantShared`'de `TenantSharedSupplierLookup`'tur
  (`Persistence/DependencyInjection.cs:52-62`); ikisi de çağıran şirketin ilişkisinin `Status`'unu döndürür. Yani kontrol için
  yeni okuma, yeni depo metodu ya da arayüz değişikliği gerekmez.
- Uygunluk kuralı bugün tek yerdedir: `Features/Supplier/Store/SupplierSnapshot.cs:67-74` `SupplierEligibilityRule.IsEligible`
  (`relationship is not null && relationship.Status == SupplierStatus.Active`). DL-6'nın kuralı bunun tersidir (ilişki varken).
- Mevcut testlerde kapalı tedarikçi senaryosu yok; yalnız "bilinmeyen tedarikçi 404" var:
  `PurchaseOrderBackendTests.Create_with_unknown_supplier_is_404_fail_closed`,
  `InvoiceMatchBackendTests.Capture_unknown_supplier_is_404_fail_closed`,
  `SourcingBackendTests.Create_with_unknown_invited_supplier_is_404_fail_closed`,
  `SourcingBackendTests.Bid_unknown_supplier_is_404_fail_closed`,
  `ContractingBackendTests.Create_unknown_supplier_is_404_fail_closed`.
- Öneri belgesindeki satır numaraları (`PACK-CHANGE-PROPOSAL.md:154-155`) faturada kaymış (`:78` → `:86`); ötekiler aynı.
- Satır numaraları `origin/main` `2cea20b67` ölçümüdür; iş başında yeniden ölçülür (`WP-PROC-PM-01` aynı dosyalara dokunabilir).

## 4. Yapılacak iş ve dosyalar

| Dosya | Değişiklik | Kimin |
|---|---|---|
| `Application/Features/Supplier/` altında tek kural (çalışma adı `SupplierTransactionGuard.cs`) | İlişkinin `Status`'u `Active` değilse "yeni işlem yok" diyen **tek** fonksiyon; red durumu (422) ve kodu (`SUPPLIER_NOT_TRANSACTABLE`) tek yerde, sabit olarak. Koşul `Status != Active` biçiminde yazılır (ileride eklenen durum kendiliğinden reddedilir), durum listesi sayılmaz. `SupplierEligibilityRule` değiştirilmez; iki kuralın aynı kümeyi verdiği testle bağlanır (AC-11) | MOD-0140 (§5 `Features/Supplier/**`) |
| Bölüm 3'teki beş handler | "biliniyor mu" kontrolünden **hemen sonra** tek çağrı ve erken dönüş. Başka satır değişmez; handler'da durum adı geçmez | MOD-0141 / 0143 / 0145 / 0144 — XMC-001 (Bölüm 8) |
| `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/**` | Bölüm 7 testleri (mevcut beş test sınıfına ek + gerçek ana makine testleri) | §5 `tests/**` |

Değişmeyecekler: `ISupplierRepository`, `ISupplierStore`, `SupplierEligibilityRule` (uygunluk uçlarının kuralı, S-1), denetleyiciler,
manifestler, `Response.cs`, sözleşme dosyaları, Web. `tests/architecture/audit-ledger/Diten.ProcurementService.md` değişmez: yeni komut
yok; beş komut "Bilinen borç"ta kalır (bu dilim onları denetime bağlamaz).

## 5. Davranış sözleşmesi

| Durum | Sonuç |
|---|---|
| Tedarikçi bilinmiyor (ilişki yok ya da silinmiş) | bugünkü gibi 404 `UNKNOWN_REFERENCE` — sıra korunur, ilişkisi olmayan şirkete durum sızmaz |
| İlişki `OnHold`, `Blocked` ya da `Inactive` | **422 `SUPPLIER_NOT_TRANSACTABLE`** (zarf: `statusCode: 422`, `errors: ["SUPPLIER_NOT_TRANSACTABLE"]`), kayıt yazılmaz, yan etki yok |
| İlişki `Active` | bugünkü akış, aynı yanıt. Onboarding durumu ve `purchasingEnabled` sonucu değiştirmez (S-1) |
| Aynı `Idempotency-Key` ile tekrar, tedarikçi sonradan kapanmış | mevcut kayıt döner — tekrar yeni işlem değildir; tekrar dönüşü tedarikçi okumasından öncedir (Bölüm 3) |
| RFx oluşturma, davetlilerden **biri** kapalı | bütün istek 422, RFx yazılmaz (kısmi davet listesi yazılmaz) |
| Teklif, tedarikçi davetli ama kapalı | 422, teklif yazılmaz; RFx durumu değişmez |
| Başka şirkette kapalı, çağıran şirkette `Active` | geçer (durum şirket bazındadır; ilişki sorgusu Tenant + LE) |
| Çağıran şirkette kapalı, başka şirkette `Active` | 422 |
| Eski (legacy) tedarikçi koduyla istek, ilişki kapalı (`TenantShared`) | 422 — uyarlayıcı istenen kodu ve ilişkinin durumunu döndürür (`TenantSharedSupplierLookup.cs:35-41`) |

## 6. Kabul kriterleri

- **AC-1:** Beş uçta (`POST /api/purchase-orders`, `POST /api/invoice-match/invoices`, `POST /api/sourcing/events`,
  `POST /api/sourcing/events/{rfxId}/bids`, `POST /api/contracts`) çağıran şirketle ilişkisi `Blocked` olan tedarikçi → 422
  `SUPPLIER_NOT_TRANSACTABLE`; ilgili koleksiyonda yeni belge yok (sayım öncesi = sonrası).
- **AC-2:** Aynı beş uçta `OnHold` → aynı red, kayıt yok.
- **AC-3:** Aynı beş uçta `Inactive` → aynı red, kayıt yok (P-2).
- **AC-4:** `Active` ilişkide beş uç bugünkü yanıtı verir; mevcut testlerin hiçbiri değiştirilmeden yeşil kalır.
- **AC-5:** Bilinmeyen tedarikçi hâlâ 404 `UNKNOWN_REFERENCE` (red koduyla karışmaz); kontrol sırası: bilinmiyor → 404, sonra durum.
- **AC-6:** Şirket izolasyonu: A'da `Blocked` / B'de `Active` tedarikçiyle A'dan 422, B'den başarı; ilişkisi olmayan C'den 404.
- **AC-7:** Kontrol `Suppliers:Model = PerLegalEntity` ve `TenantShared` altında aynı sonucu verir (gerçek ana makine, gerçek Mongo).
- **AC-8:** İdempotent tekrar: kayıt oluştuktan sonra tedarikçi kapatılır; aynı anahtarla tekrar mevcut kaydı döner, ikinci kayıt yok.
- **AC-9:** RFx: davetlilerden biri kapalı → istek 422, RFx yok; davetsiz (boş liste) RFx bugünkü gibi oluşur.
- **AC-10:** Liste, detay, `validate`, `GET /{supplierId}/eligibility`, `GET /eligible` ve ilişki uçları değişmez — kapalı tedarikçi
  görünür ve durumu değiştirilebilir (mevcut MOD-0140 testleri değişmeden yeşil).
- **AC-11:** Kural tek yerdedir ve uygunluk kuralıyla aynı kümeyi verir: beş handler aynı fonksiyonu çağırır (kaynak ölçümü: beş
  dosyada `Blocked` / `OnHold` / `Inactive` sözcüğü geçmez); eşleme testi dört durumun her birinde "red" ⇔
  `SupplierEligibilityRule.IsEligible == false` olduğunu doğrular.
- **AC-12:** Red kodu **adıyla** doğrulanır (`SUPPLIER_NOT_TRANSACTABLE`, 422) — aynı uçların `VALIDATION_FAILED` 422'siyle karışmaz.
- **AC-13:** Procurement tam suite ve mimari testler: dilim başına göre yeni kırmızı yok; atlanan Mongo testi yok.

## 7. Testler ve sabotajlar

- **Handler testleri (mevcut desen, sahte depolar):** beş test sınıfına üç kapalı durum için test (`[Theory]`: `OnHold`, `Blocked`,
  `Inactive`) + her birinde "aynı istek `Active` ile başarılı" boşluk kontrolü + kayıt sayısı değişmedi denetimi. Red, kod **adıyla**
  doğrulanır.
- **Gerçek ana makine + gerçek Mongo (`ProcurementApiFactory`, `ProcurementMongoReplicaSet`):** beş uç × iki model için en az birer
  kapalı tedarikçi testi (AC-1, AC-7), şirket izolasyonu (AC-6), idempotent tekrar (AC-8), legacy kod (`TenantShared`). İstekler gerçek
  izin denetiminden geçer (`ClientFor(..., permissions)`).
- **Eşleme testi (AC-11):** dört `SupplierStatus` değeri × iki kural.
- **Değişmezlik:** MOD-0140'ın mevcut uygunluk ve ilişki testleri dokunulmadan yeşil (AC-10).

| # | Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | `CreatePurchaseOrderHandler`'da kural çağrısı silinir | PO kapalı tedarikçi testleri |
| S2 | `CaptureInvoiceHandler`'da çağrı silinir | fatura kapalı tedarikçi testleri |
| S3 | `CreateRfxEventHandler`'da çağrı silinir | RFx davetli kapalı testi |
| S4 | `SubmitBidHandler`'da çağrı silinir | teklif kapalı tedarikçi testi |
| S5 | `CreateContractHandler`'da çağrı silinir | sözleşme kapalı tedarikçi testi |
| S6 | Kural `OnHold`'u geçirir | beş `OnHold` testi + eşleme testi |
| S7 | Kural `Inactive`'i geçirir (Revizyon 9.3 davranışı) | beş `Inactive` testi + eşleme testi |
| S8 | Kural `Blocked`'u geçirir | beş `Blocked` testi + eşleme testi |
| S9 | Kural hep "geçer" döner | bütün red testleri |
| S10 | `TenantSharedSupplierLookup.ToSupplier`'dan `Status = s.Status` silinir (varsayılan `Active` = 0 olur) | `TenantShared` gerçek ana makine testleri (AC-7) |
| S11 | RFx'te yalnız ilk davetli denetlenir | "ikinci davetli kapalı" testi |
| S12 | Kontrol tekrar dönüşünün önüne alınır | idempotent tekrar testi (AC-8) |
| S13 | Kontrol "bilinmiyor" kontrolünün önüne alınır | AC-5 testi |
| S14 | Red kodu `VALIDATION_FAILED` yapılır | AC-12 testleri |

Her sabotaj için: bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, kanıt dosyasında çıktıyla. Sabotajlar bittikten sonra
`git status` temiz olmalı (kalıntı kontrolü).

## 8. XMC-001 ve yapılmayacaklar

- **Onay kaydı:** `docs/roadmap/plans/mvp2-supplier-tenant-01/PACK-CHANGE-PROPOSAL.md:213-216` — "2026-10-23 ek kararlar: S4'teki beş
  doğrulama noktası (MOD-0141/0143/0144/0145, XMC-001) onaylandı — kapsam yalnız "bloke tedarikçiye yeni işlem yok" kontrolü, başka
  davranış değişmez. Bloke / beklemedeki tedarikçi şirkette görünür ve yönetilebilir kalır; yeni işleme yalnız aktif ilişki girer."
  Karar K-7 aynı belgede `:208`; etkilenen beş dosya `:153-155`. `Inactive`'in kurala girmesi: P-2 (Beste, 2026-11-30); iki cümle
  arasındaki farkın kapanışı paket §19 `:722`.
- Onay **yalnız** bu beş dosyadaki bu kontrolü kapsar. Aşağıdakilere dokunulmaz; gerekirse durulur ve sorulur:
  `ApprovePurchaseOrderHandler`, `PublishRfxEventHandler`, `AwardRfxEventHandler`, `ActivateContractHandler`, `UpdateContractHandler`,
  `RunThreeWayMatchHandler`, `RecordGrnHandler` (MOD-0142 onayda yok), Web denetleyicileri ve görünümleri, dört tüketici sözleşmesi
  (`requisition-po`, `invoice-match`, `sourcing`, `contracting` — hepsi `x-status: FROZEN`), `ocelot.json`, `.antigravity/**`.
- **Bilinen sınır (kapsam dışı, rapora yazılır):** tedarikçi kayıt oluştuktan **sonra** kapatılırsa taslak PO onaylanabilir, RFx
  yayımlanıp ödüllendirilebilir, sözleşme etkinleştirilebilir, o PO'ya mal kabul ve fatura eşleştirmesi yapılabilir — bu geçişlerin
  hiçbiri tedarikçiyi yeniden okumuyor (ölçüldü: `ISupplierRepository` yalnız Bölüm 3'teki beş dosyada kullanılıyor). Paket bunları
  DL-6'ya almıyor (§20 `:783`); D6-K4.
- MVP-6, Treasury ve Inventory'ye bildirim sahibin işidir (DL-6 notu); bu WP başka servise dokunmaz.

## 9. Dal kuralı ve test komutları

- **Dal (P-5):** `origin/main`'den kısa dal (öneri: `feature/procurement/mod-0140-dl6-supplier-eligibility-guard`), ayrı PR. `main`'e
  commit yok; hat dalında çalışılmaz; stage yalnız açık dosya yoluyla (`git add -A` / `git add .` yok). Push ve PR bu iş için P-5
  kararıyla izinlidir; merge Ali / Beste onayıyla. Push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- **Mongo:** suite kendi tek üyeli replika kümesini açar (`ProcurementMongoReplicaSet`); `DITEN_TEST_MONGOD` bir `mongod` ikilisini
  göstermelidir. Port kuralı 27017–27021 ve 49152 üstünü dışlar; **27017'ye bağlanılmaz, ortak geliştirme Mongo'su kullanılmaz.**
  Değişken yoksa testler kırmızıdır (atlanmaz).
- **Çalışma yeri:** ana checkout'ta filo `dotnet watch` çalışıyorsa build ve sabotaj ayrı bir worktree'de yapılır; worktree
  `-c core.autocrlf=false` ile açılır (aksi halde `supplier*.yaml` CRLF gelir, sözleşme testleri sahte kırmızı verir).
- **Procurement tam suite (süzgeçsiz, `--filter` yok), çıktı dosyaya (boru yok):**
  `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=wp-0140-dl6.trx" > <kanıt klasörü>/procurement-suite.txt 2>&1`
- **Mimari testler (tam):**
  `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- Aynı anda ikinci bir Procurement suite koşusu başlatılmaz. Dilim başında (değişiklikten önce) aynı iki komut koşulur ve sayılar
  yazılır; dilim başında kırmızı varsa aynı gün `origin/main`'de ölçülür.
- Onay ölçümü (başlamadan önce ve push öncesi): Bölüm 1 G-1 komutu, işin dalına `--ref` ile. Windows'ta `PYTHONUTF8=1` gerekir
  (yoksa araç çıktıyı yazarken `UnicodeEncodeError` verir; sonuç okunamaz). Ölçüm ~2 dakika sürer.

## 10. Teslim raporu

Dilim başı / sonu commit'leri; AC-1…AC-13 için test adı + sonuç; S1…S14 çıktıları; suite sayıları (önce / sonra, atlanan = 0);
`git diff --stat` ile beş handler + kural dosyası + testler dışında dosya olmadığının kanıtı; Bölüm 8 "bilinen sınır" listesi;
onay ölçümünün çıktısı (Revizyon 9.5 sha256). Push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.

## 11. Kararlar

- **D6-K0 — dal. KAPANDI (P-5, Beste 2026-11-30):** `origin/main`'den kısa dal + ayrı PR (MOD-0360-FU01 DL-2.0 deseni); push / PR bu
  kararla izinli, merge Ali / Beste onayıyla.
- **D6-K1 — red kodu. KAPANDI (P-1, Beste 2026-11-30):** 422 + ayrı kod. Ad `SUPPLIER_NOT_TRANSACTABLE` — M-1 düzeltmesi (Beste, 2026-11-30; `ct-owner-decisions-2026-11-30-04.md` §3), paket Revizyon 9.5
  §19'da gerekçesi ve çakışma ölçümüyle; Ali'nin onay satırıyla bağlayıcı olur. (Revizyon 9.4'teki ad `SUPPLIER_NOT_ELIGIBLE` idi; hat dalında AuthService ve MOD-0360-FU01 aynı adı başka bir kural için kullandığından değişti.) Sözleşme etkisi
  ölçüldü: SUPPLIER 1.4.0 değişmez; dört tüketici sözleşmesinin şekli değişmez (422 tanımlı, `error.code` serbest metin); açıklama
  notu ayrı iş.
- **D6-K2 — `Inactive`. KAPANDI (P-2, Beste 2026-11-30):** reddedilir, aynı kural. 2026-10-23 kaydıyla fark paket §19'da kapandı.
- **D6-K3 — ekrandaki metin. YÖNLENDİRİLDİ:** DL-6 Web'e dokunmaz; `SUPPLIER_NOT_TRANSACTABLE`'ın 7 dildeki metni
  `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Parça B'dedir (MVP-2 sırası 3). O iş
  bitene kadar PO, RFx ve sözleşme ekranında "kullanıcı ham kod görür" bilinen sapmadır; fatura ekranı genel hata metni gösterir.
- **D6-K4 — sonradan kapatılan tedarikçi. AÇIK (sahip: Beste):** Bölüm 8'deki geçişler (onay, yayım, ödül, etkinleştirme, mal kabul,
  eşleştirme) DL-6 dışında. İstenirse ayrı karar ve ayrı XMC-001 onayı (MOD-0142 dahil) gerekir. DL-6'yı bekletmez.
