---
decision_id: MOD0183-D16-SHIPMENT-CARRIER-LOAD-ASSIGNMENT-01
status: draft
drafted_at_local: 2026-12-07
drafted_by: MVP-6 CT (Beste adına)
decided_by: TBD — Beste (bestepullukcu-alt; MVP-6 / MOD-0183 sahibi)
decision_source: TBD — bu taslağın §3 önerilerine ve §7 sorularına sahibin cevabı
mandate: docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md CCC-71 (satır 81; CT zinciri HEAD 22934b08d) ve CCC-70 (satır 80)
measured_on: origin/main 971652cb7 (2026-12-07 15:27) — ayrıca CT zinciri HEAD 22934b08d (yalnız işaretli satırlar)
---

# MOD-0183 — D-16 (K-045, K-057) sevkiyata taşıyıcı / yük atama (sahip kararı TASLAĞI)

**Taslaktır; onay değildir, kod izni değildir.** Beste onaylarsa CT bu dosyadan kesin kaydı üretir ve MOD-0183 r13'ü yazdırır; r13
bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01; yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP) olmadan
koda dönüşmez. Kod kuyruğuna giriş CCC-70'e göredir: "0183 D-16 kararları ve paket revizyonu bitince eklenir"
(`ct-owner-decisions-2026-12-07-01.md:80`, CT zinciri HEAD). Bu taslak `main`'e taslak adıyla çıkmaz.

**Ad çakışması:** buradaki D-16, `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:55` satırındaki düzeltme planı
maddesidir. MOD-0177, MOD-0180 ve WP-0180-DL4/DL5'teki aynı adlı D-16 kararlarıyla ilgisi yoktur.

**Okuma notu.** "Kaynak" diye verilen her satır, aksi yazılmadıkça `origin/main` `971652cb7` üzerinde okundu (yol:satır; `git fetch`
yapılmadı). CT zinciri (`.claude/worktrees/wms-ct-01`, HEAD `22934b08d`) `origin/main`'in atası değildir: main'in 995 commit
gerisinde, 642 commit önündedir. MOD-0183 (`13117762…`) ve MOD-0185 (`590fe882…`) paket dosyaları iki ref'te aynı özeti verir.
CCC-70 / CCC-71 yalnız CT zinciri HEAD'inde vardır (main'deki aynı dosya 68 satır, CCC-69'da biter). **[Çıkarım]** işaretli cümleler
koddan ya da belgelerden çıkarımdır, canlı ölçüm değildir. Çalıştırılmayanlar "ölçülmedi" diye yazılıdır.

## 1. Sorun

### 1.1 Talep

- D-16 = K-045, K-057: "Sevkiyata taşıyıcı / yük atama; hasar talebinde taşıyıcı seçimi bununla kendiliğinden açılır"; taşıyıcı
  "MOD-0183 atama yüzeyi revizyonu", etki orta, öncelik orta (`surec-fark-duzeltme-plani-2026-12-01.md:55`).
- Önerilen sırada D-15 ile birlikte 5. adım: "lojistik akışı uçtan uca açar; P-04 / P-05 süreç testleri için gerekli" (aynı dosya
  `:73`); sıra sahip kararıyla uygun (`ct-owner-decisions-2026-12-01-04.md:8`, Z-1).
- K-045 ve K-057'nin özgün metni depoda yok: kaynak karar listesi Beste'nin yerel klasöründedir (aynı plan `:3`). Bu taslak iki
  maddeyi yalnız D-16 satırındaki özetle bilir (§7 S-1).
- D-15 kaydı D-16'yı bağımlılık B-7 olarak anar: "D-15 teknik olarak D-16'ya bağlı değil … aynı hatta sözleşme isterse sürüm sırası
  CT kararı" (`mod0185-d15-load-plan-transition-ui-owner-decision-01.md:53`).

### 1.2 Bugünkü paket ne diyor (MOD-0183 r12)

| Ölçüm | Kaynak |
|---|---|
| Paket r12, LF sha256 `131177629f1ff2ed…`, 1651 satır; iki ref'te aynı | `execution/domains/supply-chain-execution/module-packs/MOD-0183-shipment-tracking-pod.md` |
| §3 kavramsal komut listesinde atama var: "Create, assign carrier/load references, dispatch, …" | paket `:80` |
| `CarrierId` "Optional MOD-0184 reference"; `LoadPlanId` "Optional internal MOD-0185 reference; wire projection is `loadId`; no new assignment API" | paket `:99-100` |
| Bağımlılık: MOD-0184 ve MOD-0185 "Optional reference only" | paket `:205-206` |
| "Carrier/load assignment commands listed conceptually in §3 are not implemented without an approved frozen assignment surface. `loadId`/`carrierId` remain nullable read-model references." | paket `:571-573` (§21) |
| İzinler: read, create, dispatch, pod.capture, cancel, reconcile — atama anahtarı yok | paket `:473-482` (§14) |
| Detay sayfası eylemleri: `CHANGE_STATUS`, `CANCEL`, `CAPTURE_POD` — atama eylemi yok | paket `:611-613` (§22) |
| r11 §26.3: Detay'daki ham taşıyıcı / yük kimliği satırları DL-9'da kaldırılır; "a later revision may show carrier name and load number" | paket `:1500` |
| Dilimler DL-1…DL-9; sıradaki boş dilim adı DL-10 | paket `:1617-1625` |

### 1.3 Kod ne yapıyor

| Ölçüm | Durum | Kaynak |
|---|---|---|
| Alanlar var | `Guid? CarrierId`, `Guid? LoadPlanId` | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/Shipments/Shipment.cs:19-20` |
| Dışarı veriliyor | `s.CarrierId`, `loadId = s.LoadPlanId` (liste ve detay) | `…/Application/Features/Shipments/ShipmentProjection.cs:17-18` |
| Olay yükünde var | `carrierId = s.CarrierId, loadId = s.LoadPlanId` | `…/Persistence/Features/Shipments/ShipmentRepository.cs:238` |
| Yazan kod | **Yok.** `origin/main` `services/Diten.SupplyChainService/src` altında iki alana atama yapan satır bulunmadı (git grep: yalnız tanım, izdüşüm ve olay yükü okuması) | git grep, `origin/main` |
| Oluşturma sözleşmesi taşıyıcı almaz | `CreateShipmentCommand` özelliklerinde `carrierId` / `loadId` yok | `docs/analysis/contracts/shipment-bundle.openapi.yaml:3392-3405` |
| Uçlar | 5 uç: liste, oluşturma, detay, geçiş, POD — atama yok | `…/Api/Controllers/ShipmentsController.cs:13-33` |
| Sözleşmede sevkiyat yolları | `/shipments`, `/{shipmentId}`, `/transition`, `/pod` | `shipment-bundle.openapi.yaml:36`, `:196`, `:233`, `:271` |
| Sözleşme sürümü | `info.version: 3.6.0` | `shipment-bundle.openapi.yaml:15` |
| Gateway | Sevkiyat rotaları tek tek yazılı (catch-all yok); atama rotası yok (yalnız okundu) | `gateway/Diten.ApiGateway/ocelot.json:6533`, `:6550`, `:6566`, `:6582` |
| Kiracı / şirket süzgeci | `TenantId`, `LegalEntityId`, `!IsDeleted`; görünmeyen kayıt 404 `SHIPMENT_NOT_FOUND` | `ShipmentRepository.cs:16`, `:78` |
| Durum makinesi | Draft→Planned/Cancelled; Planned→Dispatched/Cancelled; Dispatched→InTransit/Delivered/Exception; InTransit→Delivered/Exception; Exception→InTransit/Cancelled; Delivered→Closed | `…/Domain/Features/Shipments/ShipmentLifecycle.cs:6-11`; `ShipmentStatus.cs:2` |
| Denetim | SupplyChain yol `b` (BL-501); komut işlemi bildirir: `Create`, `Update`, `LifecycleTransition` | paket §25.11 `:1420-1441`; `…/Application/Common/SupplyChainCentralAudit.cs:31-33` |
| Web Detay | Ham kimlik hâlâ görünüyor: `Localizer["CarrierId"]` / `detailCarrier`, `LoadId` / `detailLoad`; `text('detailCarrier', data.carrierId)` (DL-9'un kaldırması `main`'de yok) | `frontend/Diten.Web/Views/SupplyChain/Shipments/Details.cshtml:27`; `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/details.js:183` |
| Web adaptörü | Atama rotası yok (GET sayfalar, `api`, `api/export`, okuma yardımcıları; POST `api`, `api/{id}/transition`, `api/{id}/pod`) | `frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:51-335` |

### 1.4 Komşu modüller

**MOD-0185 (Yükler).** Paket r4d, sha `590fe882…` (`approvals.tsv:154`, not "r4d: DL-2 + DL-3"):

- Bağımlılık satırı: "MOD-0183 Shipment | Required reference | Eligible shipment states only; **no shipment SoR mutation**" (paket 185 `:78`).
- D185-03: "… No Shipment mutation is allowed" (`:300`); "Shipment.loadId/carrierId changes, if later desired, require a separate
  approved integration contract/WP; they are not hidden in createLoadPlan." (`:309-310`).
- Yük, sevkiyatları `ShipmentIds` ile kendi tarafında tutar; bağlama kaydı yükün kendi koleksiyonundadır: `load_assignments`'a satır
  (`LoadRepository.cs:55`), benzersiz dizin `ShipmentId` (`LoadSchema.cs:13`), iptalde bırakma (`LoadRepository.cs:61`).
- Yük oluşturulurken sevkiyat okunur: durum yalnız Draft/Planned (`LoadReferenceReader.cs:69`), sevkiyatın taşıyıcısı doluysa yükünkiyle
  aynı olmalı → 422 `SHIPMENT_CARRIER_MISMATCH` (`:70`), sevkiyatın `loadId`'si doluysa ve başka yükse → 409 `SHIPMENT_ALREADY_ASSIGNED`
  (`:71`). **[Çıkarım]** `:71` bugün hiç tetiklenmez, çünkü `LoadPlanId`'yi yazan kod yoktur; `SHIPMENT_ALREADY_ASSIGNED` fiilen yalnız
  `/loads` tarafındaki `load_assignments` denetiminden gelir (`LoadRepository.cs:55`; sözleşmede yalnız `/loads` işlemlerinde,
  `shipment-bundle.openapi.yaml:847`, `:1349`).
- Taşıyıcı okuması: `api/shipment-bundle/carriers?status=Active` listesi, sonra kimliğe göre süzme (`LoadReferenceReader.cs:60-61`).
- Sözleşme sırası ve D-16 numarası: "Sıra 3.6.0 (MOD-0186 DL-6) → 3.7.0 (MOD-0183 DL-5) → 3.8.0 (MOD-0187 + MOD-0185 DL-2) → 3.9.0
  (MOD-0185 DL-3) … aynı hatta sözleşme isteyen başka iş (ör. D-16 …; bugün numarası yok) bir sonraki boş numarayı alır ve 3.9.0'ın
  üstüne kesilir. D-16 DL-3'ten önce hazır olursa numaraların değişimi ayrı bir CT kararıdır; bu paket kendini yeniden numaralamaz."
  (paket 185 `:1154-1158`; karar `ct-owner-decisions-2026-12-04-03.md:12`, TT-5).
- `queryLoads` yalnız `status` ve `carrierId` süzgeci alır (`shipment-bundle.openapi.yaml:512-530`); yük için kimlikle GET yok.

**MOD-0184 (Taşıyıcılar).** `GET api/shipment-bundle/carriers` (`?status=`), oluşturma ve durum değişikliği var
(`…/Api/Features/Carriers/CarriersController.cs:13-21`); durumlar Active, Suspended, Retired (`CarrierStatus.cs:2`). Paket ilk onay
satırı "onay bekliyor" (`approvals.tsv:150`).

**MOD-0187 (Hasar talepleri).** Paket r2 `18c65871…` (`approvals.tsv:120`):

- Talepte taşıyıcı verilmişse sevkiyatın taşıyıcısına eşit olmalı ve taşıyıcı Active/Suspended/Retired olmalı, yoksa 422
  `CLAIM_CARRIER_MISMATCH` (`…/Domain/Features/Claims/ClaimLifecycle.cs:11`); talep yalnız Dispatched, InTransit, Delivered, Exception,
  Closed sevkiyatta açılır (`:10`).
- Sevkiyatın taşıyıcısı `getShipment` yanıtından okunur (`…/Infrastructure/Features/Claims/ClaimReferenceReader.cs:125-126`).
- Web: "checkbox enabled only when the resolved Shipment has a carrier; never a lookup"
  (`frontend/Diten.Web/Views/SupplyChain/Claims/_CreateEditOffcanvas.cshtml:57-63`); `link.disabled = resolvedShipment.carrierId === null`
  (`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Claims/index.js:565`), gönderimde sevkiyatın taşıyıcısı kopyalanır (`:587`).
- **[Çıkarım]** Bugün hiçbir sevkiyatın taşıyıcısı dolu olamadığı için kutu her zaman kapalıdır; D-16 sevkiyata taşıyıcı yazınca kutu
  MOD-0187'de **kod değişikliği olmadan** açılır. WP-0187-PICK-01 seçicisinin (CCC-15) kutu davranışını koruyup korumadığı
  ölçülmedi (iş kendi dalında, `main`'de yok).

### 1.5 r12 onay satırı

| Ölçüm | Kaynak |
|---|---|
| Satır: paket `13117762…`, `approve`, `HIGH`, yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`, tarih 2026-11-27; not "**onay bekliyor** — Ali (GMG-ERP); yalnız sürüm 3.6.0→3.7.0 ve sıra; inceleme 13117762 UYGUN" | `execution/approvals/approvals.tsv:118` |
| Bağımsız inceleme r12 satırı var | `execution/approvals/reviews.tsv:425` (`docs/records/reviews/MOD-0183/2026-11-27-13117762.md`) |
| Satırı ekleyen commit `18c2078db` (yazan bestepullukcu-alt): "… pending Ali's approval of this PR" | git log, `origin/main` |
| Main'e giriş: PR #463 merge commit'i `e51672524`, birleştiren **GMG-ERP**, 2026-11-27 14:12 | git log, `origin/main` |
| Kural: yüksek riskli satırın insan adımı, satırı ekleyenden farklı birinin merge ettiği bir merge commit'idir | `execution/approvals/POLICY-START.md:15-17` |
| Aynı desen (not "onay bekliyor", onaylayan dolu) `approvals.tsv`'de 22 satırda var (116–153 arası) | awk sayımı, `origin/main` |
| Düzeltme emsali: append-only düzeltme satırı, not hücresi özgün sözü taşır | `docs/records/decisions/2026-12/mod-0018-approval-row-correction-01.md:28-38` |
| Söz taşıyan not emsali: "onayla — Ali (GMG-ERP) — 2026-11-25" | `approvals.tsv:115` |

`pack_approval.py check` MOD-0183 için sıkı (main) okumayla **koşulmadı** (ölçülmedi): main checkout'a yazılmaz, araç bu çalışma
ağacında main'den farklı bir `approvals.tsv` görür.

## 2. Seçenekler, artı / eksi

### Karar 1 — Atamanın yeri

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 1-A | **Sevkiyatta yeni atama ucu** (MOD-0183 sahibi; ör. `POST /api/shipment-bundle/shipments/{shipmentId}/assignment`) | Sevkiyat kaydını yalnız sahibi yazar; MOD-0185 `:78`, `:300`, `:309-310` kuralları değişmez; yük olmadan da çalışır; MOD-0187 kodu değişmez | Yeni sözleşme işlemi, Gateway rotası, izin anahtarı, ekran ve 7 dil; yük bilgisini doğrulamak için `queryLoads` listesini okuma (kimlikle GET yok) |
| 1-B | **Yük kesinleşince MOD-0185 sevkiyata yazar** | Çift giriş yok: yük planlanınca taşıyıcı sevkiyata kendiliğinden geçer | MOD-0185'in "no shipment SoR mutation" kuralını bozar; `:309-310` ayrı entegrasyon sözleşmesi ve iş paketi ister; yük yerel Mongo işleminde, sevkiyat yazımı uzak HTTP — biri düşerse telafi gerekir; yük outbox'ı yayıncısız ("Pending-only outbox", paket 185 `:13`), olaya dayalı yol yok; yük iptalinde geri yazma da gerekir; MOD-0185 r5 + XMC benzeri koordinasyon |
| 1-C | **İkisi** (uç MOD-0183'te; MOD-0185 kesinleşince o ucu çağırır) | Tek yazıcı korunur, çift giriş kalkar | 1-B'nin bütün telafi ve iptal sorunları + iki paket revizyonu ve iki sözleşme sürümü; D-16'nın teslimini MOD-0185 DL-3 ve sonrasına bağlar |

**Yükün sevkiyata yazılması (her seçenekte alt soru).** **[Çıkarım]** Sevkiyata `loadId` yazıldığı anda `LoadReferenceReader.cs:71`
canlanır: yük iptal edilip `load_assignments` bırakıldığında (`LoadRepository.cs:61`) sevkiyattaki `loadId` eskir ve aynı sevkiyatla
yeni yük oluşturma 409 `SHIPMENT_ALREADY_ASSIGNED` alır. Yük üyeliğinin tek doğru kaynağı bugün `load_assignments`'tır
(benzersiz dizin, `LoadSchema.cs:13`); sevkiyata ikinci bir kopya yazmak, onu MOD-0185 bakmadıkça eskiyen bir gölge kayıt yapar.

### Karar 2 — Taşıyıcının kaynağı

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 2-A | Yalnız yükten | Yükle tutarlılık garanti; tek doğru kaynak | Yükü olmayan sevkiyat (parsiyel, kargo firmasıyla tek gönderi) taşıyıcı alamaz → hasar talebinde kutu kapalı kalır; 1-A ile yük okuması zorunlu |
| 2-B | Yük olmadan da doğrudan | Her sevkiyata hızlı atama | Sevkiyat sonradan başka taşıyıcılı yüke giremez (`LoadReferenceReader.cs:70`, 422) — bu bir koruma, ama kullanıcıya açık iletilmeli |
| 2-C | **İkisi:** doğrudan seçim ya da "yükten al" | Her akış kapsanır; yükteyse yükün taşıyıcısı tek doğru değer | İki giriş yolu, iki test kümesi; servis yük üyeliğini denetlemek için `queryLoads` okur |

### Karar 3 — Değiştirilebilirlik

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 3-A | Atama ve değişiklik yalnız Draft / Planned | Basit; sevk edilmiş sevkiyatın taşıyıcısı hiç değişmez; hasar talebi (yalnız Dispatched+, `ClaimLifecycle.cs:10`) açıldığında taşıyıcı sabittir | Bugün taşıyıcısız sevk edilmiş kayıtlar (yazan kod olmadığı için hepsi) hiç taşıyıcı alamaz → bu kayıtlarda hasar kutusu kapalı kalır |
| 3-B | **Değişiklik Draft / Planned; ilk atama (boşken doldurma) Dispatched / InTransit / Exception'da da, zorunlu notla; Delivered / Closed / Cancelled kilit** | Eski kayıtlar ve sevk sonrası öğrenilen taşıyıcı kapsanır; sevk sonrası değiştirme yok, böylece açılmış hasar talebinin taşıyıcısı (eşitlik kuralı `ClaimLifecycle.cs:11`) bozulmaz | Sevk sonrası ilk atamanın hasar sorumlusunu belirlemesi kötüye kullanılabilir **[Çıkarım]** — zorunlu not ve denetim iziyle karşılanır |
| 3-C | Teslime kadar her durumda değişiklik | Esnek (aktarma, taşıyıcı değişimi) | Açık hasar talebinin taşıyıcısı sevkiyatınkinden ayrılabilir; talep kaydı ile sevkiyat çelişir; yüke bağlı sevkiyatta yükle çelişir |

Her seçenekte: yükteki (Cancelled ya da Completed olmayan) bir sevkiyatın taşıyıcısı yükünkinden farklı yapılamaz; yeniden atama izi
tutulur (AUD-001, aşağıda §3).

### Karar 4 — Yetki anahtarı ve görev ayrılığı

Kural `.antigravity/rules/permission-key-standard.md` (PKS-001, `origin/main`): biçim `module.resource[.sub].action`, küçük harf, en
az 3 kesim (`:28-51`); yayımlanmış anahtarın anlamı donmuştur, genişletilemez (`:69-75`); `assign` Tier-2 kapalı kümededir (`:132-134`);
`supplychain.*` `Diten.SupplyChainService`'tedir (`:105` notu). `origin/main`'de `supplychain.*.assign` anahtarı yok (git grep).

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 4-A | Var olan `supplychain.shipments.dispatch`'i kullanmak | Yeni anahtar, katalog ve rol işi yok | PKS §2 (`:73`) "anlamı genişletme" yasağı: dispatch yetkisi olan herkes sessizce atama yetkisi kazanır — **kural dışı** |
| 4-B | **`supplychain.shipments.assign`** | Tier-2 `assign`, 3 kesim, standart sözlükte; eylemin adı açık | Yeni anahtar: manifest eylemi, katalog eşitlemesi, rol bağlama ve izin etiketi |
| 4-C | `supplychain.shipments.carrier.assign` | Kapsam yalnız taşıyıcıya daralır | Yük bağlantısı da aynı uçtaysa ad dar kalır; alt kaynak kesimi bu modülde emsalsiz (`pod.capture` dışında) |

**Görev ayrılığı:** (i) yok; (ii) atayan ≠ sevk eden; (iii) sevk sonrası atama ikinci kişi onayıyla. (ii) ve (iii) için ne iş akışı
altyapısı ne paket emsali ölçüldü; `.antigravity/rules/` altında görev ayrılığı kuralı bulunmadı (git grep "segregation", "görev ayrı").

### Karar 5 — Ekran kapsamı

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 5-A | **Sevkiyat Detay araç çubuğunda "Taşıyıcı ata" eylemi + yan panel; Detay'da taşıyıcı adı ve yük numarası (ham kimlik yerine)** | Tek ekran, var olan `_TransitionOffcanvas` deseni (`paket :361`); r11'in "a later revision may show carrier name and load number" (`:1500`) sözünü kapatır | Liste satırından toplu atama yok |
| 5-B | 5-A + liste satır eylemi | Çok sevkiyatta hızlı | Liste sayfasında yeni eylem ve izin dallanması; kapsam büyür |
| 5-C | 5-A + oluşturma formunda taşıyıcı alanı | Tek adımda | `CreateShipmentCommand`'a alan eklemek (sözleşme `:3392-3405`) ikinci bir yazma yolu açar; K1 formu (DL-3) yeniden açılır |

### Karar 6 — Sözleşme sürümü ve MOD-0187 kutusu

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 6-A | **Sıradaki boş numara: 3.10.0**, 3.9.0 sonucunun üstüne kesilir | TT-5 kuralıyla ve paket 185 `:1156-1158` ile birebir; hiçbir paket yeniden numaralanmaz | D-16 kodu 3.7.0 (MOD-0183 DL-5) → 3.8.0 → 3.9.0 zincirini bekler; bugün 3.7.0 yaması bile yazılmadı (`docs/roadmap/plans/mvp6-integration-wp-p1-01/` altında 3.7.0+ dosyası yok, `origin/main`) |
| 6-B | Yeniden numaralama (D-16 öne alınır, ör. 3.7.0) | Erken teslim | MOD-0183 r12, MOD-0185 r4d ve MOD-0187 r2 metinleri değişir → üç revizyon, üç inceleme, üç onay satırı; paket 185 "kendini yeniden numaralamaz" (`:1158`) |
| 6-C | Numara donma anında verilir (CCC-36 emsali: "önce donan sıradaki numarayı alır") | Kod sırası değişirse esnek | Bugün atanmış numaralı üç sürümle çakışabilir; CCC-36 WMS / sayım içindi, SHIPMENT-BUNDLE'da TT-5 geçerli |

MOD-0187 kutusu: **[Çıkarım]** her seçenekte kutu, sevkiyata taşıyıcı yazıldığı anda var olan kodla açılır (§1.4); MOD-0187
sözleşmesi, servisi ya da ekranı değişmez. CCC-13 (talep satırları) de bir SHIPMENT-BUNDLE sürümü isteyecek; numarası atanmadı
(ölçüm: `origin/main` ve CT zinciri HEAD'inde 3.9.0 üstünde numara yok).

### Karar 7 — r12 onay satırındaki "onay bekliyor" çelişkisi

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| 7-A | Olduğu gibi bırak; insan adımını PR #463 merge'ü say | Ek iş yok; `POLICY-START.md:15-17` merge'ü insan adımı sayar | Satırdaki tek yazılı söz "onay bekliyor"; okuyan herkes onaysız sanır; 22 satırlık desen çözülmeden kalır |
| 7-B | Ali'nin açık sözüyle append-only düzeltme satırı (mod-0018 emsali) | Söz kayda girer; r12 DL-5 kapısı kesinleşir | Ali'nin ayrı sözü ve ayrı belge PR'ı ister; yalnız bu satırı düzeltmek 21 benzerini bırakır |
| 7-C | **r12 satırına dokunma; r13 onay satırı notu Ali'nin sözünü taşır (`:115` biçimi); önce sıkı okuma; 22 satırlık desen Ali'ye tek soru olarak ayrı gider** | r13 r12'nin her şeyini (DL-5…DL-9) içerdiği için DL-5 kapısı r13 onayıyla da açılır **[Çıkarım]**; append-only bozulmaz; D-16 başka bir yönetişim sorununu üstlenmez | r13 onaylanana kadar r12'nin durumu yorumdur; sıkı okuma kırmızı çıkarsa 7-B'ye dönülür |

## 3. CT önerisi (karar başına tek)

**Karar 1 → 1-A.** MOD-0183 r13 sevkiyatta tek bir atama işlemi tanımlar (aday ad `assignShipmentCarrier`, aday yol
`POST /api/shipment-bundle/shipments/{shipmentId}/carrier-assignment`; ad r13'te kesinleşir). Sevkiyat kaydını yalnız MOD-0183 yazar;
MOD-0185'in "no shipment SoR mutation" kuralı (`:78`, `:300`, `:309-310`) **değişmez**, MOD-0185 dosyasına dokunulmaz. Yük üyeliğinin
tek kaynağı `load_assignments` kalır: **D-16 sevkiyata `loadId` yazmaz**; Detay'daki yük numarası `queryLoads`'tan okunarak gösterilir
(yazma değil). Gerekçe: tek yazıcı; `LoadReferenceReader.cs:71`'in eskiyen kopya yüzünden yeniden planlamayı 409 ile kilitlemesi riski
oluşmaz; 1-B / 1-C yayıncısız outbox ve uzak yazma telafisi ister. "Yük kesinleşince otomatik yazma" istenirse MOD-0185 revizyonu +
ayrı sözleşme kararı olarak sonraya kalır (§7 S-3).

**Karar 2 → 2-C.** İki giriş: (a) doğrudan taşıyıcı seçimi; (b) "yükten al": sevkiyatı içeren ve Cancelled / Completed olmayan yükün
taşıyıcısı kopyalanır. Servis her iki yolda aynı kuralı uygular: taşıyıcı aynı kiracı + şirkette ve **Active** olmalı (yük deseni,
`LoadReferenceReader.cs:60-62`; görünmüyorsa 404 `CARRIER_NOT_FOUND`); sevkiyat böyle bir yükteyse taşıyıcı yükünkine eşit olmalı,
değilse 422 `SHIPMENT_CARRIER_MISMATCH` (var olan kod, `ContractErrorCodes.cs:51`). Yük üyeliği `queryLoads?carrierId=` ve
`queryLoads` listesinden okunur; yük için yeni uç uydurulmaz (XMC-001). **[Çıkarım]** MOD-0185 r4d sunucu taraflı sayfalı listeyi
getirince bu okuma sayfa dolaşmalı; r13 bunu ölçer.

**Karar 3 → 3-B.** Değiştirme ve kaldırma (boşa çekme) yalnız Draft / Planned. İlk atama (taşıyıcı boşken) ayrıca Dispatched, InTransit
ve Exception'da, **zorunlu not** ile. Delivered, Closed ve Cancelled'da kilit → 422 (var olan kodlardan biri ya da yeni kod; r13 seçer,
yeni kod sözleşme maddesidir). Her atama ve değişiklik: BL-501 yol `b`, bildirilen işlem `Update`, nesne `Shipment`
(`SupplyChainCentralAudit.cs:32`; `CentralAuditDeclarationTests` sayısı bir artar, bugünkü sayı r13'te ölçülür); BL-501'in ayrıntı
alanı olmadığı için (paket `:1431-1432`) sevkiyat üstünde append-only bir atama geçmişi (önceki → yeni taşıyıcı, kaynak doğrudan / yük,
not, kişi, zaman, korelasyon) tutulur ve Detay'da gösterilir. Gerekçe: sevk sonrası değiştirme yasağı açık hasar talebinin taşıyıcı
eşitliğini (`ClaimLifecycle.cs:11`) korur; ilk atamaya izin bugünkü taşıyıcısız kayıtları kurtarır. Tekrar (aynı `Idempotency-Key`)
yeni geçmiş satırı ve denetim kaydı üretmez.

**Karar 4 → 4-B, görev ayrılığı yok.** Yeni anahtar `supplychain.shipments.assign` (PKS-001 Tier-2, `:134`); `dispatch` genişletilmez
(PKS §2). Manifest: `SHIPMENT_DETAILS` sayfasına `ASSIGN_CARRIER` eylemi, Toolbar, Dangerous: hayır (paket §22 tablosuna satır). Görev
ayrılığı istenmez: işlem finansal kayıt üretmez, sevk öncesi geri alınabilir, sevk sonrası yalnız boşu doldurur ve zorunlu not + iz
taşır. Ekranı kullanan rolün ayrıca `supplychain.carriers.read` ve ("yükten al" için) `supplychain.loads.read` alması gerekir
**[Çıkarım]** (okumalar çağıranın token'ıyla; D-15 NN-4 emsali); varsayılan şablonlar yalnız Admin / Viewer
(`mod0185-d15-…-01.md:40`), modül rol şablonu Auth değişikliğidir (XMC-001). Yeni fiilin izin etiketi köprüsü (`perm-label.js:56`
`assign` ailesinde var; 7 dil etiketi) r13'te ölçülür.

**Karar 5 → 5-A.** Sevkiyat Detay'da "Taşıyıcı ata" eylemi (yalnız `supplychain.shipments.assign` varken çizilir; yoksa düğme yok —
UAS-001), yan panelde "ara ve listeden seç" taşıyıcı seçicisi (CCC-1 deseni, UUID kutusu yok) ve "yükten al" seçeneği; Detay'da ham
`CarrierId` / `LoadId` satırları (`Details.cshtml:27`, `details.js:183`) taşıyıcı adı ve yük numarasıyla değişir; atama geçmişi bölümü.
Liste ve oluşturma formu değişmez. Bütün yeni metinler `ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` yedisine birlikte; bir dil eksikse
dilim bitmemiştir. Web adaptörüne tek POST rotası: `[ValidateAntiForgeryToken]`, izin denetimi, token ve `X-Tenant-Id` /
`X-Legal-Entity-Id` imzalı talepten, Gateway 5000 üzerinden.

**Karar 6 → 6-A.** SHIPMENT-BUNDLE **3.10.0**, küçük sürüm (yeni işlem + isteğe bağlı alanlar; var olan şema daralmaz), 3.9.0
sonucunun üstüne kesilir; yeniden numaralama yok. Kod sırası değişip D-16 3.9.0'dan önce hazır olursa numara değişimi ayrı CT
kararıdır (paket 185 `:1157-1158`). MOD-0187: kod değişmez; r13 kabulüne "taşıyıcılı sevkiyatta hasar kutusu açılır" uçtan uca satırı
ve P-04 / P-05 süreç testi adımı eklenir.

**Karar 7 → 7-C.** r12 satırına dokunulmaz (append-only). CT önce `pack_approval.py check` ile MOD-0183'ü sıkı okur (main'e yazmadan,
ayrık çalışma kopyasında). Yeşilse r13 onay satırının notu Ali'nin sözünü `approvals.tsv:115` biçiminde taşır; kırmızıysa 7-B'ye geçilir.
22 satırlık "onay bekliyor" deseni D-16'dan ayrı, Ali'ye tek soru olarak gider.

**Her öneride kiracı ve şirket kapsamı:** kiracı yalnız JWT'den, şirket `X-Legal-Entity-Id` + MDM doğrulamasıyla, istek gövdesinden asla
(paket `:93-94`); başka kiracının, başka şirketin ya da silinmiş sevkiyatın ataması 404 `SHIPMENT_NOT_FOUND` (`ShipmentRepository.cs:16`,
`:78`); başka şirketin taşıyıcısı ya da yükü görünmez (404 / üyelik yok); ekran 404'te "bulunamadı" der, varlık sızdırmaz. Silme yok.

## 4. Paket r13 — değişecek bölümler (öneri; r13 ve inceleme kesinleştirir)

| # | Bölüm | Değişiklik |
|---|---|---|
| R13-1 | Ön madde (`status_note`, `revision`) | r13: D-16 atama yüzeyi, DL-10, 3.10.0 |
| R13-2 | §3 Owned Objects (`:80`, `:84`) | "assign carrier/load references" → yalnız taşıyıcı atama komutu; izin listesine `supplychain.shipments.assign` |
| R13-3 | §4 Entity Fields (`:99-100`) | `CarrierId`: atama işlemiyle yazılır; `LoadPlanId`: "no new assignment API" yerine "D-16'da yazılmaz; yük üyeliği MOD-0185'tedir"; yeni append-only atama geçmişi alanı |
| R13-4 | §5 Repo Scope | DL-10 istisnası: sözleşme dosyası, Web dosyaları, manifest |
| R13-5 | §7 Dependencies (`:205-206`) | MOD-0184: Active taşıyıcı okuması; MOD-0185: `queryLoads` okuması, yazma yok |
| R13-6 | §12 Validation, §13 Failure Path | durum kuralları (Karar 3), 404 / 422 / 409 / 502 / 503 eşlemesi |
| R13-7 | §14 Authorization (`:473-482`) | yeni anahtar; Tier-2 gerekçesi |
| R13-8 | §15 Gateway | yeni rota, `integration-agent` işi |
| R13-9 | §21 (`:571-573`) | "not implemented without an approved frozen assignment surface" cümlesi DL-10'a bağlanır |
| R13-10 | §22 Self-registration (`:606-613`) | `ASSIGN_CARRIER` eylemi |
| R13-11 | §26.3 (`:1500`) ve DL-9 notu | ham kimlik satırlarının kaldırılması yerine ad / numara gösterimi (DL-9 ile DL-10 ilişkisi açık yazılır) |
| R13-12 | Yeni §28 (r13) | kurallar, sözleşme maddeleri (3.10.0), Audited Events satırı (`:1437-1440` tablosuna), kabul ve sabotaj, değişmeyenler (MOD-0185, MOD-0187, `ocelot.json` dışında Gateway, `_Layout.cshtml`) |
| R13-13 | Teslim dilimleri (`:1613-1625`) | yeni satır **DL-10** "sevkiyat taşıyıcı ataması (D-16)"; CT-APR-01 notu "only DL-10" (r12'nin DL-5…DL-7 notu korunur) |

**Kabul taslağı (r13'te numaralanır):** iki kiracı × iki şirket 404; başka şirketin taşıyıcısı 404; Suspended / Retired taşıyıcı 422;
yükteki sevkiyata farklı taşıyıcı 422; Draft / Planned değiştirme; Dispatched'de boşu doldurma zorunlu notla, doluyu değiştirme 422;
Delivered / Closed / Cancelled 422; tekrar yeni iz üretmez; denetim kaydı ve geçmiş satırı; izinsiz kullanıcıda düğme yok ve uç 403;
7 dil anahtar eşitliği; Detay'da GUID yok; taşıyıcılı sevkiyatta MOD-0187 kutusu açık. Her satır üretim kodu sabotajıyla kırmızıya döner.

## 5. İnceleme / onay adımları, dilim ve kapılar

| Adım | Kim | Not |
|---|---|---|
| 1. Bu taslağa sahip cevabı | Beste | §7 soruları |
| 2. Kesin karar kaydı + CT sahip kararları satırı | CT | taslak silinmez (D-15 deseni) |
| 3. MOD-0183 r13 yazımı | module-pack-author (CT) | §4 listesi |
| 4. Bağımsız inceleme (CT-APR-02) | yazmayan inceleyici | `reviews.tsv` satırı |
| 5. 3.10.0 önerisi + yaması (3.9.0 üstüne, `git apply --check`) | CT | LL-1 deseni: yama servis değişikliğiyle aynı commit'te; DocsPathGuard yeniden sabitleme ayrı kayıtla (LL-2) |
| 6. CT-APR-01 onay satırı | yazan `bestepullukcu-alt`, onaylayan Ali (GMG-ERP) | not Ali'nin sözünü taşır (Karar 7) |
| 7. Gateway rota iş notu | `integration-agent` | `ocelot.json`'a yalnız o |
| 8. İş notu (WP-0183-DL10) ve kod kuyruğu | CT | CCC-70: kararlar ve paket bitince eklenir |

**Dilim:** MOD-0183 **DL-10** — "sevkiyat taşıyıcı ataması (D-16)": servis işlemi, sözleşme 3.10.0, Web Detay + adaptör, 7 dil, manifest,
testler tek dilimde (MOD-0184 R-4a "UI aynı değişiklikte" deseni). Kanıt seviyesi önerisi E3 (ekran) — r13 kesinleştirir.

**Kapılar (DL-10 kodu başlamadan):** r13 onaylı (inceleme + onay satırı); DL-10'un birleşeceği hatta SHIPMENT-BUNDLE 3.9.0 (dolayısıyla
3.7.0 MOD-0183 DL-5 ve 3.8.0 MOD-0187 + MOD-0185 DL-2) var; Gateway rotası; CCC-70 sırası. **[Çıkarım]** belge işleri (adım 1–6) bu
zincirden bağımsız şimdi yürüyebilir (CCC-71).

## 6. Bağımlılıklar

| # | Bağımlılık | Durum (ölçüm) | Kaynak |
|---|---|---|---|
| B-1 | SHIPMENT-BUNDLE 3.6.0 | `origin/main`'de `info.version` 3.6.0 | `shipment-bundle.openapi.yaml:15` |
| B-2 | 3.7.0 (MOD-0183 DL-5) | numara atandı; yama dosyası `origin/main`'de yok; DL-5 kodu `main`'de yok (`intakeWarehouseOutbound` servis kodunda bulunmadı) | paket `:1582-1596` |
| B-3 | 3.8.0 (MOD-0187 + MOD-0185 DL-2) | yazılmadı; `LoadRepository.cs:45` kök karşılaştırması hâlâ `main`'de | paket 185 `:1154-1155` |
| B-4 | 3.9.0 (MOD-0185 DL-3) | yama yazılmadı | paket 185 `:1268` |
| B-5 | r12 onay durumu | Karar 7 | `approvals.tsv:118` |
| B-6 | MOD-0184 onay satırı | "onay bekliyor" | `approvals.tsv:150` |
| B-7 | D-15 (MOD-0185 DL-3) | D-16 teknik olarak D-15'e bağlı değil **[Çıkarım]**; yalnız sürüm sırası | `mod0185-d15-…-01.md:53` |
| B-8 | CCC-13 (MOD-0187 talep satırları) | ayrı SHIPMENT-BUNDLE sürümü isteyecek; numarası yok; D-16'yla sırası CT kararı | `ct-owner-decisions-2026-12-07-01.md:23` |

## 7. Açık sorular

| # | Soru | Kime |
|---|---|---|
| S-1 | K-045 ve K-057'nin özgün isteği yalnız taşıyıcı mı, sevkiyatın kendi ekranından yük seçimi de mi? Metinler depoda yok | TBD — Beste |
| S-2 | Karar 1–6 önerileri (1-A, 2-C, 3-B, 4-B + görev ayrılığı yok, 5-A, 6-A) onaylanıyor mu? | TBD — Beste |
| S-3 | "Yük kesinleşince taşıyıcı sevkiyata kendiliğinden yazılsın" (1-B / 1-C) ileride istenir mi? İstenirse MOD-0185 revizyonu + sözleşme kararı | TBD — Beste |
| S-4 | Sevk sonrası ilk atamada not zorunlu mu (öneri: evet), yeni bir olay türü (ör. "ShipmentCarrierAssigned") yayımlansın mı (öneri: hayır, r13'te yok)? | TBD — Beste |
| S-5 | Atama rolüne `supplychain.carriers.read` ve `supplychain.loads.read` verilir mi (NN-4 emsali)? | TBD — Beste |
| S-6 | DL-10'u kim geliştirir (merkez mi, MVP-6 hattı mı)? | TBD — Beste |
| S-7 | Karar 7: r12 satırı için sıkı okuma sonucu; 22 satırlık "onay bekliyor" desenine tek yanıt | TBD — Ali (GMG-ERP) |
| S-8 | MOD-0183 r13 onay satırı (CT-APR-01) | TBD — Ali (GMG-ERP) |

## 8. Sınırlar

Bu taslak paket, sözleşme, kod, çeviri, izin kataloğu, Gateway ya da onay kaydı değiştirmez; commit edilmedi. Seçenek ve öneriler
bağlayıcı değildir; bağlayıcı metin MOD-0183 r13 olur. Önerilen kapsam MOD-0185 ve MOD-0187 dosyalarına dokunmaz; dokunan bir gereklilik
çıkarsa XMC-001 ile sorulur. D-16 servis ucu ve sözleşme değiştirdiği için CCC-1 istisnasına (karar kaydı + iş notu) girmez
(`ct-owner-decisions-2026-12-07-01.md:11`: "yeni servis ucu bu istisnaya girmez").
