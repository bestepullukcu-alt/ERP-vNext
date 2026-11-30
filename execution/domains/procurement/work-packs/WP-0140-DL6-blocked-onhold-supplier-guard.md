# WP-0140-DL6 — Blocked / OnHold tedarikçiye yeni işlem reddi (Procurement içi beş nokta)

> **TASLAK — başlama kapısı KAPALI** (Bölüm 1). Bu belge kod, commit ya da dağıtım izni değildir.

- **Kimlik:** WP-0140-DL6 · **Modül:** MOD-0140 Supplier Onboarding (KYC/Sanctions/Docs) (procurement, `Diten.ProcurementService`,
  kiracı modülü). Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0140 --name "Supplier Onboarding (KYC/Sanctions/Docs)"`
  → `OK`, çıkış 0 (2026-11-30). Yeni kimlik açılmadı.
- **Paket:** `execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md` **Revizyon 9.3**, LF sha256
  `6cb57a5a569600082c438f69949321e9b626200e37e9d90946380dffbaeb3dd6` (origin/main ve hat dalında aynı blob).
- **Dilim:** DL-6 (paket "Teslim dilimleri" DL-6 satırı ve DL-6 notu). **Kanıt seviyesi:** E4 (durum değiştiren uçta red + kayıt yok).
- **Sahip kararı:** `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` madde 6 (Beste, 2026-11-27): sıradaki adım
  DL-6, merkezi ekipçe alınır; yüksek riskli revizyon onayı Ali (GMG-ERP). MVP-2'yi merkezi ekip yürütür:
  `ct-owner-decisions-2026-11-30-02.md` madde 3 (B-4). Analiz: `docs/records/audits/2026-11/mod-0140-next-step-analysis-2026-11-27.md` §4.
- **Sahip:** merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste). **CT doğrulayıcı:** MVP-2 CT. **Durum:** taslak.
- **Dil:** bu dilim servis kodudur; ekran metni eklemez. Red kodunun kullanıcıya nasıl göründüğü Bölüm 11 D6-K3'tedir.
- **Ölçüm tabanı:** `origin/main` `2cea20b67` (2026-11-30 `git fetch`); hat dalı `feature/sce/mod-0173-inventory-ledger-valuation`
  `aa3ea53d3`. Beş handler iki dalda bayt düzeyinde aynıdır (`git diff` 0 satır). Kod okundu; build ve test koşulmadı.

## 1. Başlama kapısı

| # | Kapı | Bugün (ölçüm) | Kim |
|---|---|---|---|
| G-1 | Paket onayı: `python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md --ref origin/main` | **Geçiyor** — `sonuç: onaylı — HIGH · onaylayan gmg-10 · 2026-11-06`, çıkış 0 (Rev 9.3; `approvals.tsv:102`; "bu sürüm için 1 inceleme: UYGUN") | CT ölçer |
| G-2 | Aynı ölçüm, işin yapılacağı dalda | **Hat dalında geçmiyor** — `--ref feature/sce/mod-0173-inventory-ledger-valuation` → `onay dosyası güvenilmez — hiçbir onay geçmez`, çıkış 1 (`approvals.tsv` `aaf5214ee2aa`'da yalnız ekleme değil). Bu worktree'nin HEAD'inde (`be19215b2`) de çıkış 1 | Beste (D6-K0) |
| G-3 | D6-K1 (red kodu) ve D6-K2 (Inactive) kararları kayıtta | **yok** — paket yalnız "red, kayıt yok" der (§13 `:419`); HTTP durumu ve hata kodu yazılı değil | Beste (karar), Ali (onay) |
| G-4 | D6-K1 / D6-K2 paketin metnini değiştiriyorsa: Revizyon 9.4 + CT-APR-02 incelemesi + HIGH onay satırı (yazan ≠ onaylayan; onaylayan Ali) ve `check` main'de yeni sha için "onaylı" | **yok** (karar çıkınca belli olur; revizyonsuz yol Bölüm 11'de) | CT (revizyon), Ali (onay) |
| G-5 | Ön koşul dilim: DL-3 ilişki durumu main'de | **var** — PR #459; `Domain/Entities/Supplier.cs:6-12` (`Active`, `OnHold`, `Blocked`, `Inactive`); okuma uyarlayıcısı `Persistence/Suppliers/TenantSharedSupplierLookup.cs:35-49` `Status`'u taşır (`:40`) | — |
| G-6 | XMC-001 onayı (beş dosya başka modüllerin) | **var** — Bölüm 8 | — |
| G-7 | Aynı serviste açık işlerle dosya çakışması | WP-PROC-PM-01 DL-4 aynı beş handler'dan dördüne dokunur (`IProductReferenceValidator` imzası); WP-0142-FU01-DL1 farklı dosyalarda. Sıra CT'de belirlenir, aynı handler'lara aynı anda iki dal açılmaz | CT |

**Kapı durumu: KAPALI.** Açılması için: D6-K0 (dal), D6-K1 ve D6-K2 kararları; karar paketi değiştiriyorsa G-4.

## 2. Kapsam (paketten birebir)

- §5 Repo Scope `:328-332`: "DL-6 yalnız: Procurement içindeki beş tedarikçi doğrulama noktası, yalnız "Blocked / OnHold tedarikçiye
  yeni işlem yok" kontrolü için (K-7; XMC-001 sahip onayı 2026-10-23, MOD-0141/0143/0144/0145; başka davranış değişmez)".
- §8 Runtime Constraints `:368`: "Blocked / OnHold ilişki yeni işlemi reddeder (K-7): Procurement içi tüketiciler — PO, fatura,
  RFx/teklif, sözleşme (DL-6)."
- §13 Failure Path `:419`: "Blocked / OnHold ilişkiyle yeni PO / fatura / RFx-teklif / sözleşme → red, kayıt yok (K-7, DL-6)."
- §16 Acceptance Criteria `:482`: "Blocked / OnHold ilişkiyle PO, fatura, RFx/teklif, sözleşme oluşturma reddedilir (K-7)."
- §17 Test Expectations `:526` (sabotaj): "Blocked / OnHold kontrolü atlanınca tüketici testleri kırmızı."
- DL-6 notu `:782`: "yalnız Procurement içi tüketiciler (PO, fatura, RFx/teklif, sözleşme) ve yalnız "bloke tedarikçiye yeni işlem
  yok" kontrolü; başka davranış değişmez (XMC-001 onayı 2026-10-23). MVP-6, Treasury ve Inventory'ye sahip entegrasyonda bildirir."
- §8 `:364`: bloke / beklemedeki ilişki şirkette **görünür ve yönetilebilir kalır** — liste, detay, `validate` ve uygunluk uçları değişmez.

Bu dilim sözleşme dosyası yazmaz (§5: `supplier.openapi.yaml`'ı yalnız DL-1, DL-3 ve DL-7 yazar); yeni komut, yeni izin, yeni uç,
yeni koleksiyon ya da indeks açmaz; `Suppliers:Model` anahtarının iki değerinde de (`PerLegalEntity`, `TenantShared`) aynı sonucu verir.

## 3. Ölçülen durum — beş handler'da kontrol yok

Kök: `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/`. Hepsi yalnız "tedarikçi biliniyor mu"ya
bakar; dönen kaydın `Status` alanını okumaz. `Blocked`, `OnHold`, `SupplierStatus`, `SupplierEligibilityRule` sözcükleri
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
- Mevcut testlerde bloke / beklemedeki tedarikçi senaryosu yok; yalnız "bilinmeyen tedarikçi 404" var:
  `PurchaseOrderBackendTests.Create_with_unknown_supplier_is_404_fail_closed`,
  `InvoiceMatchBackendTests.Capture_unknown_supplier_is_404_fail_closed`,
  `SourcingBackendTests.Create_with_unknown_invited_supplier_is_404_fail_closed`,
  `SourcingBackendTests.Bid_unknown_supplier_is_404_fail_closed`,
  `ContractingBackendTests.Create_unknown_supplier_is_404_fail_closed`.
- Öneri belgesindeki satır numaraları (`PACK-CHANGE-PROPOSAL.md:154-155`) faturada kaymış (`:78` → `:86`); ötekiler aynı.

## 4. Yapılacak iş ve dosyalar

| Dosya | Değişiklik | Kimin |
|---|---|---|
| `Application/Features/Supplier/` altında tek kural (çalışma adı `SupplierTransactionGuard.cs`) | `Status` `Blocked` ya da `OnHold` ise "yeni işlem yok" diyen **tek** fonksiyon; red durumu ve kodu tek yerde (D6-K1). Beş nokta bunu çağırır; koşul kopyalanmaz | MOD-0140 (§5 `Features/Supplier/**`) |
| Bölüm 3'teki beş handler | "biliniyor mu" kontrolünden **hemen sonra** tek çağrı ve erken dönüş. Başka satır değişmez | MOD-0141 / 0143 / 0145 / 0144 — XMC-001 (Bölüm 8) |
| `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/**` | Bölüm 7 testleri (mevcut beş test sınıfına ek + gerçek ana makine testleri) | §5 `tests/**` |

Değişmeyecekler: `ISupplierRepository`, `ISupplierStore`, `SupplierEligibilityRule` (uygunluk uçlarının kuralı, S-1), denetleyiciler,
manifestler, `Response.cs`, sözleşme dosyaları, Web. `tests/architecture/audit-ledger/Diten.ProcurementService.md` değişmez: yeni komut
yok; beş komut "Bilinen borç"ta kalır (bu dilim onları denetime bağlamaz).

## 5. Davranış sözleşmesi

| Durum | Sonuç |
|---|---|
| Tedarikçi bilinmiyor (ilişki yok ya da silinmiş) | bugünkü gibi 404 `UNKNOWN_REFERENCE` — sıra korunur, ilişkisi olmayan şirkete durum sızmaz |
| İlişki `Blocked` ya da `OnHold` | **red** (durum ve kod D6-K1), kayıt yazılmaz, yan etki yok |
| İlişki `Active` | bugünkü akış, aynı yanıt |
| İlişki `Inactive` | D6-K2. Paket metnine göre (yalnız Blocked / OnHold) **bugünkü gibi geçer**; karar değişirse paket revizyonu |
| Aynı `Idempotency-Key` ile tekrar, tedarikçi sonradan bloke olmuş | mevcut kayıt döner — tekrar yeni işlem değildir; tekrar dönüşü tedarikçi okumasından öncedir (Bölüm 3) |
| RFx oluşturma, davetlilerden **biri** Blocked / OnHold | bütün istek reddedilir, RFx yazılmaz (kısmi davet listesi yazılmaz) |
| Teklif, tedarikçi davetli ama Blocked / OnHold | red, teklif yazılmaz; RFx durumu değişmez |
| Başka şirkette Blocked, çağıran şirkette Active | geçer (durum şirket bazındadır; ilişki sorgusu Tenant + LE) |
| Çağıran şirkette Blocked, başka şirkette Active | red |
| Eski (legacy) tedarikçi koduyla istek, ilişki Blocked (`TenantShared`) | red — uyarlayıcı istenen kodu ve ilişkinin durumunu döndürür (`TenantSharedSupplierLookup.cs:35-41`) |

## 6. Kabul kriterleri

- **AC-1:** Beş uçta (`POST /api/purchase-orders`, `POST /api/invoice-match/invoices`, `POST /api/sourcing/events`,
  `POST /api/sourcing/events/{rfxId}/bids`, `POST /api/contracts`) çağıran şirketle ilişkisi `Blocked` olan tedarikçi → red; ilgili
  koleksiyonda yeni belge yok (sayım öncesi = sonrası).
- **AC-2:** Aynı beş uçta `OnHold` → aynı red, kayıt yok.
- **AC-3:** `Active` ilişkide beş uç bugünkü yanıtı verir; mevcut testlerin hiçbiri değiştirilmeden yeşil kalır.
- **AC-4:** Bilinmeyen tedarikçi hâlâ 404 `UNKNOWN_REFERENCE` (red koduyla karışmaz); kontrol sırası: bilinmiyor → 404, sonra durum.
- **AC-5:** Şirket izolasyonu: A'da Blocked / B'de Active tedarikçiyle A'dan red, B'den başarı; ilişkisi olmayan C'den 404.
- **AC-6:** Kontrol `Suppliers:Model = PerLegalEntity` ve `TenantShared` altında aynı sonucu verir (gerçek ana makine, gerçek Mongo).
- **AC-7:** İdempotent tekrar: kayıt oluştuktan sonra tedarikçi bloke edilir; aynı anahtarla tekrar mevcut kaydı döner, ikinci kayıt yok.
- **AC-8:** RFx: davetlilerden biri Blocked → istek reddedilir, RFx yok; davetsiz (boş liste) RFx bugünkü gibi oluşur.
- **AC-9:** Liste, detay, `validate`, `GET /{supplierId}/eligibility`, `GET /eligible` ve ilişki uçları değişmez — bloke tedarikçi
  görünür ve durumu değiştirilebilir (mevcut MOD-0140 testleri değişmeden yeşil).
- **AC-10:** `Inactive` davranışı D6-K2 kararıyla aynıdır ve bir testle sabitlenir (bugün: geçer).
- **AC-11:** Kural tek yerdedir: beş handler aynı fonksiyonu çağırır (kaynak ölçümü: beş dosyada `Blocked` / `OnHold` sözcüğü
  geçmez, yalnız kural dosyasında geçer).
- **AC-12:** Procurement tam suite ve mimari testler: dilim başına göre yeni kırmızı yok; atlanan Mongo testi yok.

## 7. Testler ve sabotajlar

- **Handler testleri (mevcut desen, sahte depolar):** beş test sınıfına Blocked ve OnHold için test (`[Theory]`, iki durum) + her
  birinde "aynı istek Active ile başarılı" boşluk kontrolü + kayıt sayısı değişmedi denetimi. Red, D6-K1 kodu **adıyla** doğrulanır
  (başka bir 422 ile karışmasın).
- **Gerçek ana makine + gerçek Mongo (`ProcurementApiFactory`, `ProcurementMongoReplicaSet`):** beş uç × iki model için en az birer
  Blocked testi (AC-1, AC-6), şirket izolasyonu (AC-5), idempotent tekrar (AC-7), legacy kod (`TenantShared`). İstekler gerçek izin
  denetiminden geçer (`ClientFor(..., permissions)`).
- **Değişmezlik:** MOD-0140'ın mevcut uygunluk ve ilişki testleri dokunulmadan yeşil (AC-9).

| # | Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | `CreatePurchaseOrderHandler`'da kural çağrısı silinir | PO Blocked / OnHold testleri |
| S2 | `CaptureInvoiceHandler`'da çağrı silinir | fatura Blocked / OnHold testleri |
| S3 | `CreateRfxEventHandler`'da çağrı silinir | RFx davetli Blocked testi |
| S4 | `SubmitBidHandler`'da çağrı silinir | teklif Blocked testi |
| S5 | `CreateContractHandler`'da çağrı silinir | sözleşme Blocked testi |
| S6 | Kuraldan `OnHold` çıkarılır (yalnız `Blocked`) | beş OnHold testi |
| S7 | Kural hep "geçer" döner | bütün red testleri |
| S8 | `TenantSharedSupplierLookup.ToSupplier`'dan `Status = s.Status` silinir (varsayılan `Active` = 0 olur) | `TenantShared` gerçek ana makine testleri (AC-6) |
| S9 | RFx'te yalnız ilk davetli denetlenir | "ikinci davetli Blocked" testi |
| S10 | Kontrol tekrar dönüşünün önüne alınır | idempotent tekrar testi (AC-7) |
| S11 | Kontrol "bilinmiyor" kontrolünün önüne alınır | AC-4 testi |

Her sabotaj için: bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, kanıt dosyasında çıktıyla. Sabotajlar bittikten sonra
`git status` temiz olmalı (kalıntı kontrolü).

## 8. XMC-001 ve yapılmayacaklar

- **Onay kaydı:** `docs/roadmap/plans/mvp2-supplier-tenant-01/PACK-CHANGE-PROPOSAL.md:213-216` — "2026-10-23 ek kararlar: S4'teki beş
  doğrulama noktası (MOD-0141/0143/0144/0145, XMC-001) onaylandı — kapsam yalnız "bloke tedarikçiye yeni işlem yok" kontrolü, başka
  davranış değişmez. Bloke / beklemedeki tedarikçi şirkette görünür ve yönetilebilir kalır; yeni işleme yalnız aktif ilişki girer."
  Karar K-7 aynı belgede `:208`; etkilenen beş dosya `:153-155`. Pakette atıf: §5 `:328`, §19 `:577` ve `:605`, DL-6 notu `:782`.
- Onay **yalnız** bu beş dosyadaki bu kontrolü kapsar. Aşağıdakilere dokunulmaz; gerekirse durulur ve sorulur:
  `ApprovePurchaseOrderHandler`, `PublishRfxEventHandler`, `AwardRfxEventHandler`, `ActivateContractHandler`, `UpdateContractHandler`,
  `RunThreeWayMatchHandler`, `RecordGrnHandler` (MOD-0142 onayda yok), Web denetleyicileri ve görünümleri, dört tüketici sözleşmesi
  (`requisition-po`, `invoice-match`, `sourcing`, `contracting` — hepsi `x-status: FROZEN`), `ocelot.json`, `.antigravity/**`.
- **Bilinen sınır (kapsam dışı, rapora yazılır):** tedarikçi kayıt oluştuktan **sonra** bloke edilirse taslak PO onaylanabilir, RFx
  yayımlanıp ödüllendirilebilir, sözleşme etkinleştirilebilir, o PO'ya mal kabul ve fatura eşleştirmesi yapılabilir — bu geçişlerin
  hiçbiri tedarikçiyi yeniden okumuyor (ölçüldü: `ISupplierRepository` yalnız Bölüm 3'teki beş dosyada kullanılıyor). Paket bunları
  DL-6'ya almıyor; D6-K4.
- MVP-6, Treasury ve Inventory'ye bildirim sahibin işidir (DL-6 notu); bu WP başka servise dokunmaz.
- Push, PR, `main`'e commit yok; stage yalnız açık dosya yoluyla; commit kullanıcının açık onayıyla.

## 9. Test komutları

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
  (yoksa araç çıktıyı yazarken `UnicodeEncodeError` verir; sonuç okunamaz).

## 10. Teslim raporu

Dilim başı / sonu commit'leri; AC-1…AC-12 için test adı + sonuç; S1…S11 çıktıları; suite sayıları (önce / sonra, atlanan = 0);
`git diff --stat` ile beş handler + kural dosyası + testler dışında dosya olmadığının kanıtı; Bölüm 8 "bilinen sınır" listesi;
D6-K1…D6-K4'ün uygulanan hâli. Push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.

## 11. Açık kararlar (başlamadan önce kapanır)

- **D6-K0 — dal.** Onay ölçümü main'de geçiyor, hat dalında geçmiyor (G-2). Paket "her dilim ayrı commit, ayrı PR; push öncesi
  `origin/main` merge" der (`:784`). Öneri: `origin/main`'den kısa dal, ayrı PR (emsal: `ct-owner-decisions-2026-11-27-02.md`
  madde 10). Hat dalında yapılacaksa önce o daldaki `approvals.tsv` sıra bozulması giderilmelidir.
- **D6-K1 — red kodu.** Paket durumu ve kodu yazmıyor. Beş işlemin sözleşmesinde ortak tek hata durumu **422**'dir
  (`requisition-po.openapi.yaml:110-112`, `invoice-match.openapi.yaml:72-75`, `sourcing.openapi.yaml:37-38` ve `:111-114`,
  `contracting.openapi.yaml:38-40`); 409 beşinin hepsinde tanımlı değil. Seçenekler: **(a)** 422 + ayrı kod (çalışma adı
  `SUPPLIER_NOT_ELIGIBLE`) — testler reddi adıyla doğrular, çağıran nedeni ayırt eder; paket §13'e bir satır ister → **Revizyon 9.4 +
  Ali onayı**; kodun dört sözleşmeye eklemeli not olarak yazılması ayrı iştir (dosyalar FROZEN, DL-6 kapsamında değil).
  **(b)** 422 + mevcut `VALIDATION_FAILED` — revizyon gerekmez (MOD-0141 §12 `:132` "mevcut aktif supplier"ı doğrulama kuralı
  sayar), ama kullanıcı da test de nedeni ayırt edemez. **Öneri: (a).**
- **D6-K2 — `Inactive`.** Paket yalnız Blocked / OnHold der; 2026-10-23 kaydı "yeni işleme yalnız aktif ilişki girer" der; uygunluk
  kuralı (`Features/Supplier/Store/SupplierSnapshot.cs:70`) yalnız `Active`'i uygun sayar. Bugün Inactive tedarikçiyle PO
  açılabiliyor. Öneri: Inactive de reddedilsin (Revizyon 9.4'e bir cümle); karar çıkmazsa paket metni uygulanır (Inactive geçer, AC-10).
- **D6-K3 — ekrandaki metin.** Web denetleyicilerinden yalnız `InvoiceMatchController` servis kodunu yerelleştirir (`:45-54`;
  eşlenmeyen kod genel hata metnine düşer); `PurchaseOrders`, `Sourcing`, `Contracts` kodu ham gösterir
  (`PurchaseOrdersController.cs:301-317`). DL-6 Web'e dokunmaz; yeni kodun 7 dilde metni ayrı küçük işte çözülür (kabul planı
  `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md`, öneri E-2). O iş bitene kadar "kullanıcı ham kod görür"
  bilinen sapmadır.
- **D6-K4 — sonradan bloke edilen tedarikçi.** Bölüm 8'deki geçişler (onay, yayım, ödül, etkinleştirme, mal kabul, eşleştirme) DL-6
  dışında. İstenirse ayrı karar ve ayrı XMC-001 onayı (MOD-0142 dahil) gerekir.
