---
decision_id: MOD0185-D15-LOAD-PLAN-TRANSITION-UI-01
status: draft
drafted_at_local: 2026-12-03
drafted_by: MVP-6 CT (Beste adına)
decided_by: TBD — Beste (bestepullukcu-alt; MVP-6 / MOD-0185 sahibi)
decision_source: TBD — bu taslağın §3 önerisine ve §6 sorularına sahibin cevabı
mandate: docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-07.md LL-3 (satır 10)
measured_on: origin/main 9ecce653c (2026-12-03)
---

# MOD-0185 — D-15 (K-043) yük planı durum geçiş ekranı (sahip kararı TASLAĞI)

**Taslaktır; onay değildir, kod izni değildir.** Beste onaylarsa CT bu dosyadan kesin kaydı üretir ve MOD-0185 r3'ü yazdırır; r3
bağımsız inceleme (CT-APR-02) ve Ali (GMG-ERP) onay satırı (CT-APR-01) olmadan koda dönüşmez
(`ct-owner-decisions-2026-12-03-07.md:10`). Bu taslak `main`'e taslak adıyla çıkmaz.

**Ad çakışması:** buradaki D-15, `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54` satırındaki düzeltme planı
maddesidir. MOD-0177 ve MOD-0180 paketlerindeki aynı adlı D-15 kararlarıyla ilgisi yoktur.

**Okuma notu.** "Kaynak" diye verilen her satır `origin/main` `9ecce653c` üzerinde okundu (yol:satır). **[Çıkarım]** işaretli cümleler
koddan ya da belgelerden çıkarımdır, canlı ölçüm değildir. İstisna: `ct-owner-decisions-2026-12-03-07.md` henüz `origin/main`'de
yok; CT çalışma ağacının HEAD'inde (`aa25421a1`) okundu.

## 1. Sorun

### 1.1 Talep

- D-15 = K-043: "Yük planı durum geçişleri için ekran düğmeleri (arka uç ve izin hazır)"; taşıyıcı "MOD-0185 ekran kapsam
  revizyonu", etki orta, öncelik orta (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54`).
- Önerilen sırada D-15, D-16 ile birlikte 5. adımda; gerekçe "lojistik akışı uçtan uca açar; P-04 / P-05 süreç testleri için gerekli"
  (aynı dosya `:73`).
- K-043'ün özgün metni depoda yok: kaynak karar listesi Beste'nin yerel klasöründedir ve satırlar yalnız K numarasıyla anılır
  (aynı dosya `:3`). Bu taslak K-043'ü yalnız D-15 satırındaki özetle bilir (§6 S-1).

### 1.2 Bugünkü paket ne diyor

- Ekran kapsamı (onaylı 2026-10-04) yalnız `queryLoads` ve `createLoadPlan`'ı bağlar: "**No transition UI** in this slice (ROOT-UI-01)"
  (`execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md:631-633`).
- Açık kalem: "**ROOT-UI-01:** a transition UI needs its own approved scope. Independent UI VER remains open." (aynı paket `:671`).
- r1/r2 bunu değiştirmez: "No transition UI is added (ROOT-UI-01 stays a separate scope)." (aynı paket `:785`).
- §29: geçiş izni ekran düğmesi için değil, anahtar atanabilsin diye `CHANGE_STATUS` satır eylemi olarak bildirildi; "a transition
  **button** still needs its own approved scope" (aynı paket `:579`, `:581-586`, `:619-620`).
- Paket r2 `ready-for-dev` / `approval_status: pending` (aynı paket `:9-10`); onay satırı "onay bekliyor — Ali (GMG-ERP)"
  (`execution/approvals/approvals.tsv:121`).

### 1.3 ROOT-UI-01'in nedeni

- Kapsam belgesi: "LoadSummary/LoadResponse immutable root'u vermez, by-ID GET yok. UI mevcut satır için root üretmez … Dolayısıyla
  transition UI bu scope dışında." (`docs/roadmap/plans/mvp6-loads-ui-scope-01/SCOPE.md:49`; geçiş satırı `:19`). Sahip kararı da aynı
  sınırı bağlar (`docs/records/decisions/2026-10/mvp6-carrier-loads-ui-scope-owner-decision-01.md:19`, `:39`).
- Yani engel düğmenin kendisi değil, geçiş isteğinin yükün kök korelasyonunu taşıması zorunluluğuydu: depo, yükün `CorrelationRoot`'u
  istekteki korelasyona eşit değilse 409 `CORRELATION_ROOT_MISMATCH` döner
  (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/Loads/LoadRepository.cs:45`).
- r1/r2 bu karşılaştırmayı kaldırır: LR-2 "`transitionLoad` does not compare the request's correlation with the load's root
  (`LoadRepository.cs:45` removed)" (paket `:713`); Gateway arkasında bugün her `transitionLoad` 409 döner (paket `:698-699`; paketin
  kendi notuyla koddan çıkarım, canlı ölçüm değil, `:680-681`).
- **[Çıkarım]** ROOT-UI-01'in gerekçesi DL-2 ile ortadan kalkar; DL-2'den önce yapılacak bir geçiş ekranı Gateway arkasında her
  denemede 409 alırdı.

### 1.4 "Arka uç ve izin hazır" iddiasının ölçümü

| İddia | Durum | Kaynak |
|---|---|---|
| Geçiş ucu var | Var: `POST api/shipment-bundle/loads/{loadId}/transition`, `LoadPermissions.Transition` ile | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/Loads/LoadsController.cs:12`, `:17` |
| İzin anahtarı var | `supplychain.loads.transition` | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/Loads/LoadPermissions.cs:6` |
| Anahtar manifestte bildirili | `CHANGE_STATUS`, RowAction, `IsDangerous: false` | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/RoutingLoadPlanningManifestProvider.cs:40` |
| Durum makinesi kodda | Draft→Planned/Cancelled; Planned→Tendered/Cancelled; Tendered→Accepted/Cancelled; Accepted→Dispatched/Cancelled; Dispatched→Completed | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/Loads/LoadLifecycle.cs:4-9` |
| Sözleşmede işlem var | `transitionLoad`; `loadId`, `CorrelationId`, `IdempotencyKey`, `X-Tenant-Id`, `X-Legal-Entity-Id` zorunlu; gövde `TransitionLoadCommand` | `docs/analysis/contracts/shipment-bundle.openapi.yaml:1094-1130` |
| Gateway rotası var | `/api/shipment-bundle/loads/{loadId}/transition` (yalnız okundu; `ocelot.json`'a dokunulmaz) | `gateway/Diten.ApiGateway/ocelot.json:6640`, `:6648` |
| Web adaptöründe geçiş rotası | **Yok**: "No transition route (ROOT-UI-01 …)"; yalnız `GET api` ve `POST api` (create) | `frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs:13`, `:47`, `:61` |
| Geçiş için ekran metni | **Yok**: `LoadsIndex.en.resx` içinde geçiş, `LOAD_NOT_FOUND` ya da `INVALID_LOAD_TRANSITION` anahtarı bulunmadı (durum etiketleri `:38-44` var) | `frontend/Diten.Web/Resources/Views/SupplyChain/Loads/LoadsIndex.en.resx:38-64` |
| Gateway arkasında çalışır | **Hayır, DL-2'ye kadar** (bkz. 1.3) | paket `:698-699`, `:713` |

**[Çıkarım]** D-15'teki "arka uç ve izin hazır" servis, izin ve Gateway için doğru; Web adaptörü, ekran metinleri ve korelasyon
düzeltmesi (DL-2) için doğru değil.

## 2. Seçenekler

| # | Seçenek | Artı | Eksi |
|---|---|---|---|
| A | Değişiklik yok: ROOT-UI-01 açık kalır, geçiş yalnız API'den | Ek iş, inceleme, çeviri yok | K-043 kapanmaz; P-04 / P-05 süreç testleri yükü Draft'tan ileri götüremez (düzeltme planı `:73`); API de DL-2'ye kadar Gateway arkasında 409 döner |
| B | **Liste satırında geçiş eylemi, ayrı dilim (DL-3), DL-2 birleştikten sonra** | Kökten bağımsız geçiş DL-2 ile hazır olur (LR-2); sözleşme, servis, izin ve Gateway değişmez (1.4); var olan `CHANGE_STATUS` satır eylemi kullanılır; ortak 3.8.0 PR'ı büyümez | DL-2'ye bağlı: SHIPMENT-BUNDLE zinciri ve ortak PR beklenir (§5); yeni Web rotası, 7 dil metin ve testler gerekir; bağımsız UI VER açığı ayrıca kapanmalı |
| C | Geçiş ekranını DL-2'nin içine katmak (MOD-0187 + MOD-0185 tek PR) | Tek teslim; düzeltme ile ekran aynı anda canlıya çıkar | Paket "DL-2 only" onayını bağlar (`:12`, `:679`); paylaşılan PR'a MOD-0187 dışı yeni ekran kapsamı biner, inceleme ve geri alma ağırlaşır; r2 incelemesi yeniden açılır |
| D | Ayrı yük detay sayfası, geçiş düğmeleri orada | Durum geçmişi ve not için daha geniş yüzey | By-ID GET yok (paket `:489-490`; `SCOPE.md:49`): sözleşme değişikliği ve yeni servis ucu gerekir; kapsam D-15'ten büyük |

## 3. CT önerisi (tek)

**Seçenek B.** MOD-0185 r3, ROOT-UI-01'i kapatan yeni bir ekran dilimi **DL-3** tanımlar: `/SupplyChain/Loads` liste sayfasında satır
eylemi olarak durum geçişi. DL-3, MOD-0187 DL-2 + MOD-0185 DL-2 ortak PR'ı (SHIPMENT-BUNDLE 3.8.0) birleştiği hatta başlar.

Gerekçe:

1. Engelin nedeni korelasyon kökü karşılaştırmasıydı (`SCOPE.md:49`, `LoadRepository.cs:45`); LR-2 bunu kaldırır (paket `:713`).
   **[Çıkarım]** DL-2'den sonra geçiş ekranı için kök bilgisine gerek kalmaz; ROOT-UI-01'in koşulu kendiliğinden karşılanır.
2. Servis, izin anahtarı, manifest eylemi, sözleşme ve Gateway rotası var (1.4); r3 sözleşme ya da servis değiştirmez, yeni izin
   anahtarı açmaz.
3. C, onaylanmak üzere olan dar DL-2 kapsamını (paket `:12`; `approvals.tsv:121`) genişletir; B onu olduğu gibi bırakır.
4. D, D-15'in istediğinden büyüktür ve sözleşme değişikliği ister.
5. Sıra, LL-4'te Beste'nin koyduğu kod sırasıyla çakışmaz: MOD-0187 + MOD-0185 DL-2 o sıranın son kod işidir
   (`ct-owner-decisions-2026-12-03-07.md:11`); DL-3 onun ardından gelir.

## 4. r3'e girecek kapsam maddeleri (öneri; r3 ve inceleme kesinleştirir)

| # | Madde | Bağlayan kaynak |
|---|---|---|
| R3-1 | **Ekran.** Var olan `/SupplyChain/Loads` sayfası; satır eylemi `CHANGE_STATUS` ("Durumu değiştir"). Eylem bir form açar (offcanvas ya da modal; r3 seçer): hedef durum (yalnız o satırın durumundan izinli hedefler), `occurredAt` (yerel saat → UTC, §30.2'deki `plannedDepartAt` kuralıyla aynı), `note` (isteğe bağlı). Completed ve Cancelled satırlarda eylem yok. Detay, düzenleme, silme, toplu geçiş yok | paket `:631-633` (§30.1), `:640-646` (§30.2), `:221-223` (`TransitionLoadCommand`), `:85` (terminal durum), manifest `:40` |
| R3-2 | **Durum geçiş kuralları paketten.** İzinli oklar yalnız dondurulmuş açıklama: Draft→Planned\|Cancelled; Planned→Tendered\|Cancelled; Tendered→Accepted\|Cancelled; Accepted→Dispatched\|Cancelled; Dispatched→Completed; aynı duruma geçiş ve diğerleri geçersiz. Arka uç yetkilidir; ekrandaki süzme kolaylıktır, kural değildir. Ekranda yeni ok, yeni durum ya da ters geçiş yok | paket `:244-249`; `LoadLifecycle.cs:4-9`; sözleşme `:1099-1100` |
| R3-3 | **Web adaptörü.** `SupplyChainLoadsController`'a geçiş rotası (yol adı r3'te; örn. `POST SupplyChain/Loads/api/{loadId}/transition`): `[ValidateAntiForgeryToken]`, `HasPermission(supplychain.loads.transition)`, token ve `X-Tenant-Id` / `X-Legal-Entity-Id` yalnız imzalı taleplerden, `Idempotency-Key` ve `X-Correlation-Id` sayfadan (LR-8 kuralı: iz, kök değil); Gateway 5000 üzerinden | `SupplyChainLoadsController.cs:13`, `:61-64`; paket `:634-635`, `:719` (LR-8) |
| R3-4 | **Niyet ve tekrar.** Açılan bir geçiş formu = bir niyet: anahtar ve korelasyon form açılınca üretilir, form kapanana dek korunur; 409 `IDEMPOTENCY_KEY_REUSED`'da form durur, yeni anahtar üretmez; 200 `idempotentReplay: true` tamamlandı sayılır, liste yenilenir. `CORRELATION_ROOT_MISMATCH` eşlenmez (DL-2'de sözleşmeden çıkar) | paket `:648-659` (§30.3), `:716` (LR-5), `:718` (LR-7), `:720` (LR-9) |
| R3-5 | **İzin anahtarı (`permission-key-standard`).** Yalnız var olan `supplychain.loads.transition`; yeni anahtar yok, anlamı değişmez (PKS §2 değişmez anahtar kuralı). `transition` Tier-1/2 sözlüğünde değil; Tier-3 modül eylemi olarak paket §14'te kayıtlı | `.antigravity/rules/permission-key-standard.md:69-75`, `:136-138`; paket `:116-118`; `LoadPermissions.cs:6` |
| R3-6 | **UAS-001.** `supplychain.loads.read` yoksa yalnız `_AccessDenied` (değişmez). Geçiş eylemi yalnız `supplychain.loads.transition` varken çizilir; izinsize tıklanamayacak düğme gösterilmez. Web adaptörü izni ayrıca denetler; servis `[HasPermission]` ile son sözü söyler | `.antigravity/rules/unauthorized-surface-standard.md:20-26`, `:92-93`; paket `:663-665` (§30.4); `LoadsController.cs:17` |
| R3-7 | **Referans okuma izni (LIVE-185).** Planned/Tendered/Accepted/Dispatched hedefleri Carrier ve Shipment referanslarını yeniden okur. **[Çıkarım]** okuma çağıranın token'ıyla yapıldığı için geçiş yapan kullanıcı da `supplychain.carriers.read` ve `supplychain.shipments.read` ister; r3 bunu ölçüp ekranın 403 / 502 / 503 davranışını yazar | paket `:492-494`, `:670` (LIVE-185); `LoadLifecycle.cs:10`; `LoadRepository.cs:50` |
| R3-8 | **Kiracı izolasyonu ve 404.** Başka kiracının, başka tüzel kişinin ya da silinmiş yükün geçişi 404 `LOAD_NOT_FOUND`; ekran "bulunamadı" der ve listeyi yeniler, varlık sızdırmaz. Kapsam tarayıcı girdisinden seçilmez | `LoadRepository.cs:44`; paket `:713` (LR-2: 404 kuralı değişmez), `:263`, `:634-635` |
| R3-9 | **Hata eşlemesi.** 422 `INVALID_LOAD_TRANSITION` (satır eskimiş, başka kullanıcı ilerletmiş): ileti + liste yenileme; 400 / 403 / 404 / 502 / 503 kodla dallanır, ileti metniyle değil | paket `:266`, `:494`; annex kuralı `docs/analysis/contracts/loads-semantics-v3.1.0.md:111` (paket `:721`'de anılır) |
| R3-10 | **7 dil (`localization-standard`).** Yeni görünen metinler (eylem adı, form etiketleri, hata iletileri, onay metni) `LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx` yedisine birlikte; hardcoded metin yok; durum etiketleri var olanlardan (`StatusDraft`…`StatusCancelled`). Bir dil eksikse dilim bitmemiştir. Yeni menü anahtarı yok | `.antigravity/rules/localization-standard.md:9`, `:61`; `LoadsIndex.en.resx:38-44`; paket `:663` |
| R3-11 | **Değişmeyenler.** Sözleşme, servis kodu, izin kataloğu, Gateway (`ocelot.json`), manifest eylem tablosu (`CHANGE_STATUS` zaten var), `_Layout.cshtml`; MOD-0183 / MOD-0186 / MOD-0187 dosyaları | paket `:782-785` (§31.3 deseni); `AGENTS.md` §4 |
| R3-12 | **Kabul ve sabotaj.** Web denetleyici testi (izin, anti-forgery, başlık iletimi, 404 / 422 / 409 eşlemesi), JS davranış testi (izinli hedef süzmesi, terminal satırda eylem yok, form başına tek anahtar), iki kiracı × iki tüzel kişi 404 testi, 7 dil anahtar eşitliği; her satır üretim kodu sabotajıyla kırmızıya döner. Gateway-benzeri çağrı: her istek yeni korelasyon taşır | paket `:795-797` (§31.5 deseni) |
| R3-13 | **Paket bakımı.** §29 açık boşluk 2 (`:619-620`), §30.5 ROOT-UI-01 (`:671`) ve §31.3 son cümlesi (`:785`) r3'te kapanır ya da DL-3'e bağlanır; Web adaptörü dosya başı açıklaması (`SupplyChainLoadsController.cs:10-13`) DL-3'te güncellenir | ilgili satırlar |

## 5. Bağımlılıklar

| # | Bağımlılık | Durum (ölçüm) | Kaynak |
|---|---|---|---|
| B-1 | SHIPMENT-BUNDLE 3.5.1 (MOD-0183 DL-8) | `origin/main` `9ecce653c`'de `info.version` **3.5.1** (paket r2 `e51672524`'te 3.5.0 ölçmüştü; artık ana dalda) | `docs/analysis/contracts/shipment-bundle.openapi.yaml:15`; paket `:737` |
| B-2 | 3.6.0 (MOD-0186 DL-6) | Yama izlenir, uygulanmamış; LL-1/LL-2 ile DL-6 commit'inde uygulanır | paket `:738`; `ct-owner-decisions-2026-12-03-07.md:8-9` |
| B-3 | 3.7.0 (MOD-0183 DL-5 depo alımı) | Numara atanmış, yama yazılmamış (paket ölçümü 2026-11-30) | paket `:739` |
| B-4 | 3.8.0 = MOD-0187 DL-2 + MOD-0185 DL-2, tek PR | Yazılmamış; DL-2, B-1…B-3 o hatta sırayla yokken birleşmez; MOD-0186 DL-6'dan önce birleşmez | paket `:740-742`, `:765-775` |
| B-5 | MOD-0185 r2 ve MOD-0187 r2 onay satırları | İkisi de "onay bekliyor — Ali (GMG-ERP)" | `execution/approvals/approvals.tsv:120`, `:121` |
| B-6 | LL-4 kod sırası | DL-6 → MOD-0191 DL-2 → MOD-0188 DL-3 → MOD-0189 DL-2 → MOD-0023-FU05 DL-1 → MOD-0187 + MOD-0185 DL-2; hat birleştirmesi ve MOD-0182 DL-4 FIX-01'den sonra | `ct-owner-decisions-2026-12-03-07.md:11` |
| B-7 | D-16 (MOD-0183 taşıyıcı / yük atama) | Düzeltme planında D-15 ile aynı adımda; **[Çıkarım]** P-04 / P-05 uçtan uca akış ikisini birlikte ister, D-15 teknik olarak D-16'ya bağlı değildir | `surec-fark-duzeltme-plani-2026-12-01.md:55`, `:73` |

**[Çıkarım]** DL-3'ün kodu en erken B-4 birleştikten sonra başlar. r3 belgesi ve incelemesi bundan önce, paralel yazılabilir (LL-4:
"Belge işleri paralel ilerler", `ct-owner-decisions-2026-12-03-07.md:11`).

## 6. Açık sorular

| # | Soru | Kime |
|---|---|---|
| S-1 | D-15 satırındaki özet K-043'ün özgün isteğini tam karşılıyor mu (yalnız düğmeler mi, yoksa geçiş geçmişi ya da not görüntüleme de mi)? K-043 metni depoda yok | TBD — Beste |
| S-2 | Seçenek B (DL-3, DL-2'den sonra, liste satır eylemi) onaylanıyor mu; yoksa C ya da A mı? | TBD — Beste |
| S-3 | İptal (Cancelled) için ek onay penceresi ve zorunlu not istenir mi? Sözleşmede `note` isteğe bağlı (paket `:223`), manifestte eylem `IsDangerous: false` (manifest `:40`); iptal terminaldir ve atamayı bırakır (paket `:495-496`) | TBD — Beste |
| S-4 | `occurredAt` varsayılan "şimdi" mi, geçmiş tarihe izin var mı? Sözleşme yalnız `date-time` der; annex'teki kurallar r3'te ölçülür | TBD — Beste |
| S-5 | Geçiş yapan rol için `supplychain.carriers.read` ve `supplychain.shipments.read` rol şablonlarına eklenir mi (R3-7)? | TBD — Beste |
| S-6 | Açık "Independent UI VER" (paket `:671`) r3 / DL-3 kabulüyle birlikte mi kapanır, ayrı mı? | TBD — Beste |
| S-7 | DL-3'ü kim geliştirir (MVP-6 hattı mı, merkez mi)? | TBD — Beste |
| S-8 | MOD-0185 r3 onay satırı (CT-APR-01); ayrıca bekleyen r2 satırı (`approvals.tsv:121`) | TBD — Ali (GMG-ERP) |

## 7. Sınırlar

Bu taslak paket, sözleşme, kod, çeviri, izin kataloğu, Gateway ya da onay kaydı değiştirmez. Seçenek ve kapsam maddeleri öneridir;
bağlayıcı metin MOD-0185 r3'tür. Başka modülün dosyasına dokunan bir gereklilik çıkarsa XMC-001 ile sorulur.
