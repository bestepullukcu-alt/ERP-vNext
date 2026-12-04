# WP-0185-DL3 — MOD-0185 Routing & Load Planning DL-3: yük planı durum geçişi ekranı, durum geçmişi (kayıt anındaki kişi adıyla), sunucu taraflı sayfalı liste ve dışa aktarma + SHIPMENT-BUNDLE 3.9.0 / loads-semantics v3.3.0

Tarih: 2026-12-04 · Veren: CT (MVP-6 CT / merkez, Beste adına) · Durum: **TASLAK — kod izni değildir; §0 kapıları K-1, K-2, K-5…K-8 açık (DL-2 PR'ı hatta değil, P-5 yaması yazılmadı, Gateway iş notu yok); r4d onay satırı `main`'de (K-4 ölçümü §0'da)**

- Modül: **MOD-0185 — Routing & Load Planning**, servis `Diten.SupplyChainService` (5066, AGENTS.md §3), kiracı modülü (7 dil).
  Web 5001 servise yalnız Gateway 5000 üzerinden gider. `ocelot.json` bu WP'nin kapsamında **değildir** (iki yeni rota ayrı
  `integration-agent` iş notunda; paket LU-23).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md` **r4d**, LF sha256
  `590fe8827f8ca0a7d1d8ea7d752bade20edee8b6d9b348112c4226a20886f4e1`, 1577 satır (CT ölçümü 2026-12-04: `origin/main` @ `fa6b5d517`
  ve CT çalışma ağacı HEAD `c1d2390af`'ta aynı bayt). Künye `status: ready-for-dev`, `approval_status: pending` (S-49; paket 32.0
  "Künye neden `draft` değil"), `data_mode: server`.
- Onay: `origin/main`'deki `execution/approvals/approvals.tsv` **satır 154** — sha `590fe882…86f4e1`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-12-04, not "r4d: DL-2 + DL-3; RT şablonu Auth kulesinin paketinde (YY-1, YY-7);
  whole_pack yok". Satır 121 (r2, `02ac2e24…`) bırakılmıştır ve güncel paketle eşleşmez (SS-5). İnceleme: `reviews.tsv` satır 520 →
  `docs/records/reviews/MOD-0185/2026-12-04-590fe882.md` (**UYGUN**; F-1, F-2 DÜŞÜK, açık, sahip Beste (K2), son tarih 2026-12-11 —
  **bu WP'de kapatılır, §3**).
- Karar kayıtları: `docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md` (NN-1…NN-5);
  `ct-owner-decisions-2026-12-04-02.md` (SS-1…SS-7, SS-10, SS-11); `-04-03.md` (TT-1…TT-6); `-04-05.md` (VV-1); `-04-08.md` (YY-1…YY-3,
  YY-6, YY-7); `-04-09.md` (ZZ-2, ZZ-3); sıra `ct-owner-decisions-2026-12-03-07.md` LL-4.
- Dilim: **DL-3** (paket "Teslim dilimleri" satır 1532), kanıt seviyesi **E4**. Kapsar: **LU-1…LU-26** (satır 1049-1074), **LUC-1…LUC-26**
  (satır 1176-1201), 32.3 doğrulama tablosu, 32.4 T-1…T-8 (CT yamasının uygulanması), 32.6 dosyaları, 32.7 denetim satırları.
  **Kapsamaz:** alt madde RT (32.11, LUC-RT1 / LUC-RT2 — Auth kulesinin paketi, TT-6, YY-1); DL-2 (§31).
- Geliştiren: **merkez** (NN-5). Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse
  **paket geçerlidir**; çelişkiyi CT'ye yaz, kendin çözme. Bu WP push, PR, `.antigravity/**`, `ocelot.json` ya da Auth değişikliği izni değildir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

Ölçüm tarihi 2026-12-04, `origin/main` @ `fa6b5d517` (`git show` / `git grep origin/main`).

1. **K-1 — DL-2 PR'ı DL-3'ün hattında (LL-4; paket 32.8).** MOD-0187 DL-2 + MOD-0185 DL-2 tek PR (SHIPMENT-BUNDLE 3.8.0, §31.2) DL-3'ün
   dalının tabanında olmalı. Ölçüm:
   `git show <taban>:docs/analysis/contracts/shipment-bundle.openapi.yaml | sed -n 15p` → `version: 3.8.0` **ve**
   `git grep -n "CORRELATION_ROOT_MISMATCH" <taban> -- services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/Loads/LoadRepository.cs` → boş.
   **Bugün:** `origin/main` `info.version: 3.5.1` (LF sha256 `8f7564b3…e241`), `LoadRepository.cs:17` ve `:45` hâlâ
   `CORRELATION_ROOT_MISMATCH` döner; 3.6.0 yaması yalnız öneri, 3.7.0 / 3.8.0 yama dosyası yok. **K-1 açık.** LL-4 sırası: MOD-0186 DL-6 →
   MOD-0191 DL-2 → MOD-0188 DL-3 → MOD-0189 DL-2 → MOD-0023-FU05 DL-1 → MOD-0187 + MOD-0185 DL-2 → **DL-3**.
2. **K-2 — Dal ve CT kayıtları.** AA-12 deseni: `origin/main`'den (K-1 sağlandıktan sonraki hat) kısa dal; dal adı, taban ve CT
   kayıtlarının (bu WP, P-5 yaması, karar kayıtları) dala alınma yolu iş başlatılırken CT brifinde yazılır. O güne dek **açık**.
3. **K-3 — Paket sha'sı:** `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md | tr -d '\r' | sha256sum`
   → `590fe882…86f4e1`; raporun ilk satırına yaz. Farklıysa **dur** (r5 ve yeni onay gerekir). Bugün: **tutuyor**.
4. **K-4 — Onay satırı:** `approvals.tsv`'de bu paket yolu için **son** satır: 2. sütun `590fe882…86f4e1`, 3. sütun `approve` (bugün `main`
   satır 154; aynı yol için iki satır var: 121 ve 154). Ölçüm komutu:
   `python3 scripts/pack_approval.py check --ref origin/main execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md`
   (0 onaylı · 1 onaylı değil · 2 okunamadı; Windows'ta `PYTHONUTF8=1`). Not: görevde anılan `.antigravity/scripts/pack_approval.py`
   yolu yoktur; betik `scripts/pack_approval.py`'dir. **CT ölçümü 2026-12-04: satır 154 `main`'de var (elle okundu); betiğin çıkış kodu
   bu taslak yazılırken alınamadı (iki koşu: biri 2 dakikadan uzun sürüp durduruldu, ikincisi `timeout 280` ile çıktısız 124 döndü) —
   dilim başında yeniden koşulur, 0 değilse dur.**
5. **K-5 — P-5 yaması (3.9.0; T-1…T-8) yazıldı** (CT; aday yol `docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.9.0.patch`
   + `-PROPOSAL.md`) ve 3.8.0 sonucunun üstüne `git apply --check` temiz. Yama YY-6'nın iki `total` anlamını (T-3 Q satırları, T-5) ve
   YY-3 / ZZ-2'nin `actorDisplayName`'ini (T-3 `:150`, T-6) taşımalı. Yama sha'ları CT tarafından buraya yazılır. **Bugün açık** (dosya yok).
6. **K-6 — R185-C04 "dış tüketici yok" beyanı** bir CT kaydında, P-5 yayımından önce (paket 32.4 "Semver sınıfı", 32.8). **Açık.**
7. **K-7 — `integration-agent` iş notu** (iki Gateway rotası: `/api/shipment-bundle/loads/{loadId}/history` ve `/api/shipment-bundle/loads/export`,
   yalnız GET + OPTIONS; `Mvp6ExplicitRoutesTests` iki satır). Kod yazımını engellemez; **LUC-12 / LUC-23 canlı turundan önce** kapanmalı.
   **Açık** (depoda iş notu yok).
8. **K-8 — F-1 ve F-2 bu WP'de kapandı** (§3; Beste teyidi, açık soru Q-1, Q-2). Teyit gelmeden §3.1 fikstürü ve §3.2 yolu
   CT önerisi olarak uygulanır; teyit farklıysa **dur**.
9. **Kimlik ön kontrolü:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0185 --name "Routing & Load Planning"` →
   `OK  MOD-0185: proven against Blueprint/registry.` (CT ölçümü 2026-12-04). Değişirse **dur**.
10. **Ortam:** ana checkout'ta derleme / test **yok** (Inventory 5067 oradan `dotnet watch` ile koşar). Derleme, test ve sabotaj **ayrık
    (detached) worktree**'de, **LF** checkout ile (`git -c core.autocrlf=false worktree add --detach …`; CRLF kopyada DocsPathGuard ve
    sözleşme özetleri yanlış kırmızı verir). SupplyChain takımı: tek üyeli replica set, `C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe`,
    port **27022+**, yalnız loopback; sekiz değişken `scripts/test-env/supplychain-ci-mongo.sh:30-39` (WP-0186-DL6 §0 madde 7 tarifi).
    27017 kullanılmaz. Aynı anda tek SupplyChain koşusu.
11. **Dilim başı taban koşusu** (§5.3) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır.
12. **Paketi oku (r4d satır numaralarıyla):** 32.0 karar tablosu (966-1026), 32.1 (1027-1044), 32.2 LU-1…LU-26 (1045-1074), 32.3 (1076-1091),
    32.4 (1092-1167), 32.5 (1168-1201), 32.6 (1203-1244), 32.7 (1245-1256), 32.8 (1257-1275), 32.11 (1314-1350; yalnız sınır için),
    dilim notu (r4d paragrafı, dosya sonu).

## 1. Kapsam

### 1.1 Kapsamda (paket 32.1, LU-1…LU-26)

| İş | Kurallar | Özet |
|---|---|---|
| Geçiş ekranı | LU-1, LU-2, LU-3, LU-4, LU-7, LU-9, LU-12, LU-13 | Liste satır eylemi `CHANGE_STATUS` ("Durumu değiştir"); `_TransitionOffcanvas` (hedef, `occurredAt` + saat dilimi, not); iptalde zorunlu not + `window.showConfirm`; tarayıcıda 5 dakika gelecek payı (`OccurredAtFuture`); okuma izinleri eksikse referans okuyan hedefler gizli + açıklama notu |
| Geçiş — servis | LU-5, LU-6, LU-22 | İptalde not yok / `null` / yalnız boşluk → 400 `INVALID_REQUEST` (`LoadWire.TransitionValid`); `occurredAt` > sunucu saati + 5 dk → 400 (`TransitionLoadValidator` + `TimeProvider`, sabit `LoadWire.FutureOccurredAtTolerance`); ikisi de 5. aşamada (alım kaydı, yaşam döngüsü ve referans okumasından önce) |
| Geçiş — Web adaptörü | LU-8 | `POST api/{loadId:guid}/transition`, `[JsonAdapterEndpoint]`, `[ValidateAntiForgeryToken]`; izin → 415 → hedef okuma → okuma izinleri (Planned…Dispatched) sırası; gövde bayt bayt |
| Durum geçmişi | LU-16…LU-19 | `queryLoadHistory` (`GET /loads/{loadId}/history`, `supplychain.loads.read`); `loads_audit`'e `OccurredAt` ve **`ActorDisplayName`** (YY-3, ZZ-2: oluşturma satırı dahil); dizin `load_audit_history`; Web adaptörü gövdeyi değiştirmez, Auth'a çağrı yok; `_DetailsQuickView` (Golden Slim) |
| Sayfalı liste | LU-20, LU-21 | `queryLoads` `page`, `pageSize`, `search`, `orderBy`, `orderDir` (isteğe bağlı; geriye uyum; YY-6 `total` anlamları); adaptör DataTables sunucu sorgusu; `createList({ dataMode: 'server' })`; eylem sütunuyla 6 sütun |
| Dışa aktarma | LU-25, LU-26 | `exportLoads` (`GET /loads/export`), CSV + XLSX (VV-1), ortak `ListExport` yapı bloğu, 50 000 / 413, `LoadExport` resx 7 dil; Web `api/export` bayt geçişi; ekranda `export: { mode: 'server' }` |
| Sözleşme | 32.4 T-1…T-8 | **Yalnız** CT'nin P-5 yamasının `git apply`'ı, servis değişikliğiyle **aynı commit'te** |
| Liste ekranı protokolü | LU-15 | `verify_datatable_page.py … --format gaps` raporu; DL-3'ün kendi sapmaları (veri modu, Quick View, `Actions` / `QuickView`, dışa aktarma beyanı) kapanır; geri kalanlar numaralı listeyle sahibe |
| Bağımsız UI doğrulaması | LU-24 | Ekranı yazan oturumdan ayrı bir oturum; kayıt `docs/records/reviews/MOD-0185/` |
| İnceleme bulguları | F-1, F-2 | §3 |

### 1.2 Kapsam dışı (bağlayıcı)

- **Alt madde RT** — `LoadPlanner` rol şablonu (`supplychain.loads.read`, `.create`, `.transition`; görünen ad "Yük planlama"): Auth kulesi
  kendi paketinde yazar, Ali onaylar; Auth sırasında önce `LoadPlanner`, sonra `SupplierEvaluator`, ikisi de Auth'taki mevcut iki işten
  sonra (YY-1, YY-7). **Hiçbir Auth dosyası bu WP'nin değildir** (`EntitlementPermissionSyncService.cs`, `*EntitlementGrantProfile.cs`,
  Auth resx dahil). DL-3 kabulü RT'yi beklemez (TT-6). LUC-RT1 / LUC-RT2 bu WP'nin kanıtına girmez.
- YY-2 gereği `supplychain.carriers.read`, `supplychain.shipments.read`, `auth.users.lookup` hiçbir şablona yazılmaz; bu WP yalnız elle atama
  yolunu (LU-10 a/b/c) uygular.
- Detay sayfası, by-ID GET, düzenleme, silme, toplu geçiş, yeni durum ya da ok; geçmişte düzeltme / silme / dışa aktarma; `References` ve
  `CorrelationRoot` gösterimi; `occurredAt` / ad geri dolumu; 50 000 üstü arka plan dışa aktarma; ayrı dışa aktarma izni; dışa aktarma denetim kaydı.
- Servis `Program.cs`, `LoadPermissions.cs`, manifest sağlayıcısı ve M-01…M-08, izin kataloğu, `_Layout.cshtml`, `SharedResource`,
  `LoadLifecycle.cs`, `LoadReferenceReader.cs`, 3.8.0 yaması ve §31 kuralları (LU-14).
- `gateway/**` (`ocelot.json`, `Mvp6ExplicitRoutesTests.cs`) — `integration-agent` iş notu (K-7).
- `docs/reference/architecture/docs-path-authority.json` — CT'nin ayrı commit'i (§2 madde 3).

### 1.3 MOD-0187 (hasar talepleri) ile ilişki

- MOD-0187 DL-2 ve MOD-0185 DL-2 **tek PR**'dır (3.8.0; §31.2). **DL-3 o PR'a girmez** ve o PR'ı değiştirmez; DL-3 kodu o PR DL-3'ün
  hattına girdikten sonra başlar (K-1) ve 3.9.0 yaması 3.8.0 sonucunun üstüne kesilir.
- **Ortak dosyalar** (DL-2 / MOD-0187 DL-2 ile aynı yerler; DL-3 değişikliği yalnız onların birleşmiş haline yapılır):
  `S.Application/Common/ContractErrorCodes.cs` (MOD-0187 DL-2 `CorrelationRootMismatch` ve `ClaimCorrelationMismatch`'i kaldırır; DL-3 yalnız
  üç ortak dışa aktarma kodunu ekler), `ContractErrorCodeParityTests` (iki yönlü; MOD-0187'nin Claims kodları dahil yeşil kalmalı),
  `LoadRepository.cs` ve Loads Web dosyaları (DL-2 LR-2 / LR-9), `shipment-bundle.openapi.yaml` ve DocsPathGuard sabitlemesi (3.8.0 →
  3.9.0 sırası).
- **MOD-0187 dosyalarına dokunulmaz:** `Claims/**` kaynak ve testleri, `SupplyChainClaimsController.cs`, Claims `index.js` (yalnız
  `:731-736` `showConfirm` emsali okunur), `ReturnsClaimsHttpHost.cs`, `claims-semantics-*.md`. Claims takımında DL-3 kaynaklı bir kırmızı
  çıkarsa **dur**, CT'ye kanıtla yaz (XMC-001).
- **[Çıkarım]** DL-3'ün MOD-0187'ye işlevsel etkisi yok: 3.9.0 yalnız Loads işlemlerini ve SHIPMENT-BUNDLE'ın ortak `info.version`'ını
  değiştirir; `>= 3.x` sürüm kontrolü yapan tüketiciler (ör. MOD-0177 `ShipmentBundleHttpReader.cs`) dilim sonu takımında ölçülür.

## 2. Kararlar ve sıra

1. **Sözleşme ve servis aynı commit (paket 32.4 "Sıra ve tek commit"; LL-1 deseni).** P-5 yaması, LU-5, LU-17, LU-18, LU-20, LU-22 ve LU-25
   servis değişiklikleriyle **tek commit**'te `git apply` edilir. Geliştirici yamayı elle düzenlemez; uygulanmazsa **dur**.
2. **Commit sırası (CT önerisi).** (1) Servis: LU-5, LU-6, LU-17, LU-18 (+ F-2 yolu), LU-20, LU-22, LU-25 + P-5 yaması + servis testleri —
   **tek commit**; (2) Web adaptörü: LU-8, LU-19, LU-21, LU-26 + adaptör testleri; (3) Ekran: LU-1…LU-4, LU-7, LU-9, LU-10 (a), LU-12,
   LU-13, LU-15, LU-16, LU-21, LU-26 + 7 dil + JS / sunucu çizimi testleri. (2) ve (3) birleşebilir. Her commit derlenir ve SupplyChain
   takımı yeşildir (DocsPathGuard hariç, madde 3).
3. **DocsPathGuard yeniden sabitlemesi (LL-2 deseni).** Geliştirici `docs-path-authority.json`'a dokunmaz; (1) commit'inden sonra
   `DocsPathGuardTests` 1 beklenen kırmızı verir (adıyla rapora); CT hemen ardından aynı hatta **ayrı commit**'le sahip kaydını ve authority
   satırını (3.8.0 özeti → 3.9.0 özeti) yazar. Kırmızı pencere `main`'e çıkmaz.
4. **LUC-12 / LUC-23 (E4, gerçek Gateway)** canlı turdadır (K-7'den sonra); geliştirici filo başlatmaz, raporda "LUC-12 / LUC-23: canlı
   turda" yazar. DL-3 kabulü o zamana dek KOŞULLU kalır. LUC-24 (bağımsız UI doğrulaması) canlı turdan sonra, ayrı oturumda.
5. **Git:** `main`'e commit / push yok; **push ve PR yok** (modül sonunda ayrı onayla; geliştirici tarafı PR açar, Ali inceler); stage
   yalnız açık dosya yoluyla (`git add -A` / `git add .` yok); `--no-verify` yok; yıkıcı git komutu yok. Push / PR'dan önce `origin/main`
   dala alınır. Commit iletileri `feat(sce): MOD-0185 DL-3 — …`.

## 3. İnceleme bulgularının kapanışı (`2026-12-04-590fe882.md` F-1, F-2)

### 3.1 F-1 (DÜŞÜK) — canlı tur / süreç testi rol fikstüründe `supplychain.loads.create` yok

**Bulgu.** LUC-12'deki kullanıcı sayfadan yük oluşturur, ama LUC-12 ve LU-10 (c) fikstürü dört izin sayar
(`loads.read`, `loads.transition`, `carriers.read`, `shipments.read`); oluşturma formu `Perms.Has("supplychain.loads.create")` ile çizilir
(`frontend/Diten.Web/Views/SupplyChain/Loads/Index.cshtml:34-37`) ve adaptör aynı izni ister (`SupplyChainLoadsController.cs:66-67`).

**Madde F1-a — fikstür tanımı (bu WP bağlar).** DL-3 canlı turu (LUC-12) ve süreç testi için iki rol, kiracının Roles → Permissions
API'siyle (BL-652; emsal `services/Diten.SupplyChainService/tests/acceptance/real_role_probe.py:1-20`, `:52-56`) elle atanır:

| Rol | İzinler (tam küme) | Amaç |
|---|---|---|
| **P (planlayıcı)** | `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition`, `supplychain.carriers.read`, `supplychain.shipments.read` **+ `mdm.legal-entities.read`** | Oluştur → Planned → notla iptal; geçmiş; sayfalı liste; dışa aktarma |
| **R (okumasız geçiren)** | `supplychain.loads.read`, `supplychain.loads.transition`, `mdm.legal-entities.read` | Planned hedefini görmez, Cancelled'ı görür (LU-10 a) |

- Beş SupplyChain anahtarı F-1'in önerisidir. **`mdm.legal-entities.read` CT ölçümüdür:** her Loads isteği tüzel kişiyi çağıranın
  token'ıyla MDM'de doğrular (`LoadContextMiddleware.cs:73-78`); MDM 403'ü `Unavailable` → 503 `DEPENDENCY_UNAVAILABLE` olur
  (`Infrastructure/Common/MdmLegalEntityScopeValidator.cs:55-58`). Bu anahtar olmadan LUC-12 her çağrıda 503 alır. Paket kuralını
  değiştirmez (LU-10 "rol en az şu izinleri tutar" der); teyit Q-1.
- P rolünde `auth.users.lookup` **yoktur** (YY-3: geçmişte ad servisten gelir; LUC-12 r4d cümlesi).
- RT (`LoadPlanner`) bu fikstürün yerini tutmaz; LUC-RT2 Auth paketindedir.

**Kabul ölçütleri (F-1).**

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| F1-AC1 | Canlı tur kaydında P ve R rollerinin izin kümesi, Auth'un rol izin uçlarından okunmuş haliyle (istek + cevap) yer alır; P tam olarak altı, R tam olarak üç anahtar taşır | — (E4 kanıtı) |
| F1-AC2 | P kullanıcısı sayfada "Yük oluştur" düğmesini görür ve oluşturma 201 döner; aynı turda P ile Planned → 200 ve notlu iptal → 200 (LUC-12) | — (E4) |
| F1-AC3 | Sunucu çizimi testi (`frontend/Diten.Web.Tests`, LUC-8 testlerinin yanında): P'nin izin kümesiyle `Index.cshtml` hem create offcanvas'ını hem `offcanvasLoadTransition`'ı (son ad DL-3'te) çizer; R'nin kümesiyle create offcanvas'ı yok, geçiş offcanvas'ı var; `load-permissions` JSON'unda P için `canCreate`, `canTransition`, `canReadCarriers`, `canReadShipments` `true`, R için yalnız `canTransition` `true` | S-F1: test fikstüründen `supplychain.loads.create`'i çıkarmak P satırını kırmızıya çevirir |
| F1-AC4 | Teslim kaydının "LUC-12 rol fikstürü" satırı F1-a tablosuna atıf yapar; paketin dört izinli metni için CT'ye r5 notu düşülür (paket düzeltmesi bu WP'nin işi değildir) | — |

### 3.2 F-2 (DÜŞÜK) — görünen adın `LoadRequestContext`'ten depoya giden yolu tanımsız

**Bulgu.** LU-18 adın `LoadContextMiddleware`'de `LoadRequestContext`'e konduğunu söyler ama depoya hangi yoldan ulaştığını yazmaz.
Bugün depo yalnız `LoadScope` alır (`Domain/Features/Loads/ILoadRepository.cs:5-7`); `LoadScope` üç güvenilir kimlik taşır ve
`EnsureTrusted` yalnız onları denetler (`Domain/Features/Loads/LoadScope.cs:2-3`); iki handler depoyu `context.Scope` ile çağırır
(`Handlers/CommandHandlers/CreateLoadHandler.cs:8`, `TransitionLoadHandler.cs:8`).

**Madde F2-a — yol (bu WP bağlar; F-2'nin önerisi).** Önek `S = services/Diten.SupplyChainService/src/Diten.SupplyChainService.`

| Adım | Dosya | Değişiklik |
|---|---|---|
| 1 | `S.Api/Features/Loads/LoadContextMiddleware.cs` | Yetkilendirme ve kapsamdan **sonra**, `context.Scope` atandığı yerde (bugün `:88`): `context.ActorDisplayName` = `name` claim'i (boş / yalnız boşluk değilse), yoksa `given_name` + " " + `family_name` kırpılmış, ikisi de boşsa `null`. Kural `SupplyChainCentralAuditScope.cs:28-43` ile aynı; o dosya **değişmez** (BL-501; XMC-001). Ad istek gövdesinden ya da başlıktan okunmaz; `email` okunmaz |
| 2 | `S.Application/Features/Loads/LoadRequestContext.cs` | Yeni özellik `public string? ActorDisplayName { get; set; }` |
| 3 | `S.Domain/Features/Loads/LoadScope.cs` | **Değişmez** (ad güvenilir kimlik değildir; `EnsureTrusted` değişmezi ve kapsam eşitliği korunur) |
| 4 | `S.Domain/Features/Loads/ILoadRepository.cs` | `MutateAsync`'e ayrı parametre `string? actorDisplayName` (`note`'tan sonra, `observe`'dan önce; DL-2'nin birleşmiş imzasının üstüne) |
| 5 | `S.Application/Features/Loads/Handlers/CommandHandlers/CreateLoadHandler.cs`, `TransitionLoadHandler.cs` | `context.ActorDisplayName`'i yeni parametreye geçirir; başka değişiklik yok |
| 6 | `S.Persistence/Features/Loads/LoadRepository.cs` | Audit satırına (`:70`) `ActorDisplayName` (yoksa `BsonNull`); alım kaydına (`:68`) ve olay zarfına (`:72`) **yazılmaz**; tekrar (replay) yolu adı okumaz ve yazmaz |
| 7 | `S.Domain/Features/Loads/LoadAuditEntry.cs`, `S.Application/Features/Loads/LoadModels.cs` | `ActorDisplayName` / `LoadHistoryEntry.actorDisplayName` (LU-17, T-6) |

Handler'lar ve `LoadScope.cs` 32.6'da adıyla yoktur; bu WP onları F-2 gereği izinli dosya listesine ekler (§4, A6-A8). Uzunluk sınırı
konmaz, kırpma yapılmaz (paket 32.15 "Ölçülmeyenler"; Q-3).

**Test yardımcısı.** `Common/AuthServiceToken.Mint` her token'a `given_name` "Test" ve `family_name` "User" yazar
(`tests/…/Common/AuthServiceToken.cs:39-41`); farklı ad için `extraClaims` ile `name` verilir (öncelikli). **Adsız token** için
`AuthServiceToken.cs` değiştirilmez (12 test dosyası kullanır); `LoadHistoryTests.cs` içinde `AuthServiceToken.Issuer` / `Audience`
sabitleriyle Loads'a özgü küçük bir basıcı yazılır. Ortak dosyayı değiştirmek gerekirse önce sor.

**Kabul ölçütleri (F-2).** LUC-16'nın ad satırlarına ek olarak:

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| F2-AC1 | `LoadScope` yansıma testi: kayıt yapıcısı tam olarak `TenantId`, `LegalEntityId`, `ActorId` (üç `Guid`) taşır; `git diff <dilim başı>..<sonu> -- S.Domain/Features/Loads/LoadScope.cs` boş | S-F2a: adı `LoadScope`'a eklemek yansıma testini kırmızıya çevirir |
| F2-AC2 | Token adı "Ayşe Yılmaz" (`name`) olan istek, `X-Actor-Display-Name: Sahte` başlığıyla oluşturur ve geçirir → iki `loads_audit` satırında ve geçmiş cevabında `actorDisplayName` "Ayşe Yılmaz"; "Sahte" hiçbir koleksiyonda yok | S-F2b: adı istek başlığından okumak kırmızıya çevirir |
| F2-AC3 | Oluşturma (Draft) satırı da adı taşır (ZZ-2); A oluşturur, B geçirir → satır 1 A'nın, satır 2 B'nin adı | S-F2c: `CreateLoadHandler`'ın `null` geçirmesi oluşturma satırını kırmızıya çevirir (geçiş satırı yeşil kalır) |
| F2-AC4 | Aynı anahtar + gövdeyle tekrar, **farklı adlı** token'la → 200 `idempotentReplay: true`; audit satır sayısı değişmez, satırdaki ad ilk istekteki ad; `loads_receipts` ve `loads_outbox` belgelerinde `ActorDisplayName` alanı yok | S-F2d: tekrar yolunda audit adını güncellemek ya da alım kaydına ad yazmak kırmızıya çevirir |
| F2-AC5 | Adsız token (yerel basıcı; `name`, `given_name`, `family_name` yok) → satırda `ActorDisplayName: null`; yalnız `given_name` → o ad; `email` hiçbir satırda yok | (S-LUC-16d kapsar) |
| F2-AC6 | Aynı token için `LoadContextMiddleware`'in koyduğu ad ile `SupplyChainCentralAuditScope.ActorDisplayName` eşit (`name` var / yok / ikisi boş üç vaka) | S-F2e: middleware'de `given_name` + `family_name` sırasını çevirmek kırmızıya çevirir |

## 4. İzinli dosyalar (paket 32.6 + r4b + r4d + F-2)

Önek `S = services/Diten.SupplyChainService/src/Diten.SupplyChainService.`; `T = services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/`;
`W = frontend/Diten.Web/`.

| # | Dosya | DL-3 değişikliği | Dayanak |
|---|---|---|---|
| A1 | `S.Application/Features/Loads/LoadModels.cs` | `LoadWire.TransitionValid` (iptal notu), `FutureOccurredAtTolerance`, `LoadListResponse` isteğe bağlı alanlar, `LoadHistoryResponse` / `LoadHistoryEntry` (`actorDisplayName` dahil) | LU-5, LU-17, LU-20, LU-22 |
| A2 | `S.Api/Features/Loads/LoadsController.cs` | liste parametreleri, geçmiş ve dışa aktarma eylemleri (`[LoadPermission(LoadPermissions.Read)]`) | LU-17, LU-20, LU-25 |
| A3 | `S.Api/Features/Loads/LoadContextMiddleware.cs` | LU-20 / LU-25 sorgu doğrulaması; ad (F2-a 1) | LU-18, LU-20 |
| A4 | `S.Application/Features/Loads/LoadRequestContext.cs` | `ActorDisplayName` | F2-a 2 |
| A5 | `S.Domain/Features/Loads/{ILoadRepository.cs, LoadAuditEntry.cs}` | sayfalı sorgu, geçmiş okuması, `actorDisplayName` parametresi; `OccurredAt`, `ActorDisplayName` | LU-17, LU-18, F2-a 4 / 7 |
| A6 | `S.Application/Features/Loads/Handlers/CommandHandlers/CreateLoadHandler.cs` | yalnız adı geçirir | F2-a 5 |
| A7 | `…/Handlers/CommandHandlers/TransitionLoadHandler.cs` | yalnız adı geçirir | F2-a 5 |
| A8 | `S.Application/Features/Loads/{Queries/GetLoadListQuery.cs, Handlers/QueryHandlers/GetLoadListHandler.cs, Validators/GetLoadListValidator.cs, Validators/TransitionLoadValidator.cs}`; yeni `Queries/GetLoadHistoryQuery.cs`, `Handlers/QueryHandlers/GetLoadHistoryHandler.cs`, `Validators/GetLoadHistoryValidator.cs` | sayfalama, dışa aktarma satır sınırı, gelecek `occurredAt`, geçmiş | LU-17, LU-20, LU-22, LU-25 |
| A9 | `S.Persistence/Features/Loads/{LoadRepository.cs, LoadSchema.cs}` | sayfalı / sayımlı sorgu, geçmiş okuması, audit `OccurredAt` + `ActorDisplayName`; dizin `load_audit_history` | LU-18, LU-20, LU-25 |
| A10 | yeni `S.Api/Export/LoadExportColumns.cs`, yeni `S.Api/Resources/LoadExport{,.tr,.fr,.es,.zh,.ar,.ru}.resx`, `S.Api/Diten.SupplyChainService.Api.csproj` (yalnız tek `ListExport` proje başvurusu satırı) | dışa aktarma | LU-25 |
| A11 | `S.Application/Common/ContractErrorCodes.cs` | yalnız `EXPORT_FORMAT_INVALID`, `EXPORT_COLUMNS_INVALID`, `EXPORT_TOO_LARGE` (ortak değerlerle); DL-2 / MOD-0187 değişikliği birleştikten sonra | LU-25, §1.3 |
| C1 | `docs/analysis/contracts/shipment-bundle.openapi.yaml` ve yeni `docs/analysis/contracts/loads-semantics-v3.3.0.md` | **yalnız** P-5 yamasının `git apply`'ı (K-5); v3.1.0 ve v3.2.0 değişmez | 32.4 |
| T1 | `T/LoadContractTests.cs` | `TransitionBody`: Cancelled'da varsayılan not, varsayılan `occurredAt` geçmişte (bugün `2030-01-01…`, `:179`); `LoadTestContext`'e yalnız `TimeProvider` sahtesi | 32.6 |
| T2 | yeni `T/{LoadCancellationNoteTests.cs, LoadOccurredAtTests.cs, LoadHistoryTests.cs, LoadPagingTests.cs, LoadExportTests.cs}` | LUC-1…LUC-5, LUC-9, LUC-14…LUC-16, LUC-19, LUC-20, LUC-25; F2-AC1…AC6 | 32.5 |
| T3 | `T/{LoadLifecycleTests.cs, LoadAtomicityTests.cs, LoadConcurrencyTests.cs, LoadReplayTests.cs, LoadEventCorrelationTests.cs, LoadIsolationTests.cs}` | **yalnız** T1 yardımcısı yetmezse (notsuz iptal / gelecek tarih gönderen satırlar, paket 32.4 "Semver sınıfı" ölçümü) | 32.6 |
| W1 | `W/Controllers/SupplyChainLoadsController.cs` | `api/{loadId}/transition`, `api/{loadId}/history`, sayfalı `api`, `api/export`; dosya başı açıklaması | LU-8, LU-19, LU-21, LU-26 |
| W2 | `W/Views/SupplyChain/Loads/{Index.cshtml, _DataTable.cshtml, _IndexL10n.cshtml}`, yeni `_TransitionOffcanvas.cshtml`, yeni `_DetailsQuickView.cshtml` | UAS koşulları, `load-permissions` bayrakları, `data-dt-data-mode="server"` | LU-1, LU-9, LU-16, LU-21 |
| W3 | `W/wwwroot/assets/js/SupplyChain/Loads/{index.js, index.l10n.js}` | eylem sütunu, geçiş formu, geçmiş, sunucu modu, `export` beyanı, `:503-505` süzgecinin kaldırılması | LU-1…LU-4, LU-7, LU-16, LU-21, LU-26 |
| W4 | `W/Resources/Views/SupplyChain/Loads/LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx` | LU-13 anahtarları, 7 dil birlikte | LU-13 |
| W5 | `frontend/Diten.Web.Tests/{Controllers/SupplyChainLoadsControllerTests.cs, Forms/LoadFormContractTests.cs, JavaScript/LoadIndexBehaviorTests.cs}`, gerekirse yeni `JavaScript/LoadTransitionBehaviorTests.cs`, yeni `JavaScript/LoadHistoryBehaviorTests.cs`; yeni `W/tests/supplychain-loads-export-labels.test.js` | LUC-6…LUC-8, LUC-10, LUC-17, LUC-18, LUC-21, LUC-22, LUC-26; F1-AC3 | 32.6 |

**Değişmez (bağlayıcı):** `S.Domain/Features/Loads/LoadScope.cs` (F-2); `S.Api/CentralAudit/SupplyChainCentralAuditScope.cs` (BL-501);
`tests/…/Common/AuthServiceToken.cs`; `S.Infrastructure/Features/Loads/{LoadPermissions.cs, LoadReferenceReader.cs}`; `LoadLifecycle.cs`;
servis `Program.cs`; manifest sağlayıcısı ve testleri; `ContractErrorCodeParityTests.cs` (yeşil kalır, düzenlenmez); `W/Models/Quarantine/QuarantinePeople.cs`
(r4d ile Web'de ad yardımcısı yok); `services/Diten.Building.Blocks/**` (`ListExport` dahil); `W/wwwroot/assets/js/{diten-datatable.js, dt-defaults.js}`;
`W/tests/{list-export-labels-match-screen.test.js, procurement-list-export-labels.test.js}`; `SharedResource*.resx`; `_Layout.cshtml`;
`gateway/**`; `.antigravity/**`; `docs/reference/architecture/docs-path-authority.json`; bütün Auth, Shipments, Carriers, Returns, Claims kaynakları.

**XMC-001 (dokunmadan önce sor):** MOD-0187 Claims dosyaları (§1.3); MOD-0183 / MOD-0186 dosyaları; BL-501 merkez denetim dosyaları;
Auth (RT dahil); ortak liste bileşeni ve `ListExport` yapı bloğu; MOD-0177 `ShipmentBundleHttpReader.cs`. Birinde kırmızı ya da düzeltme
gerekirse **dur**, CT'ye kanıtla yaz.

## 5. Kurallar, test, sabotaj ve ölçüm

### 5.1 Kurallar

- **Kiracı izolasyonu (LU-11, `multi-tenancy`):** geçiş, geçmiş, sayfalı liste ve dışa aktarma sorgularının her biri `TenantId` +
  `LegalEntityId` (+ `IsDeleted: false`) ile sınırlıdır; başka kiracı / tüzel kişi / silinmiş yük → 404 `LOAD_NOT_FOUND`, gövde ve başlıkta
  yük bilgisi yok; `total` ve `filteredTotal` yalnız kapsamdan sayılır. Kapsam tarayıcı girdisinden seçilmez (adaptör imzalı taleplerden,
  servis middleware'den). Silme yok (soft delete dahil; kapsam dışı). Sabit ya da varsayılan kiracı yok.
- **Yetki (`security-jwt`, `permission-key-standard`, UAS-001):** yeni izin anahtarı yok. Servis: geçmiş ve dışa aktarma eylemleri
  `[LoadPermission(LoadPermissions.Read)]` taşır (öznitelik yoksa middleware bütün kapıları atlar, `LoadContextMiddleware.cs:43-44`;
  S-LUC-15c, S-LUC-25g); geçiş mevcut `LoadPermissions.Transition`. Web adaptörü: her yeni eylem izinden önce Gateway'i çağırmaz
  (403 yerel; LU-8, LU-19, LU-26). Ekran: `supplychain.loads.read` yoksa yalnız `_AccessDenied`; `supplychain.loads.transition` yoksa
  "Durumu değiştir" ve `_TransitionOffcanvas` sunucuda çizilmez; `supplychain.loads.create` yoksa create offcanvas'ı yok (değişmez).
  **[Not]** Paket "her eylem `[HasPermission]`" kuralını SupplyChain Loads'ta `LoadPermissionAttribute` + middleware ile, Web'de
  `HasPermission(...)` denetimiyle karşılar (bugünkü desen, `SupplyChainLoadsController.cs:51`, `:66`); DL-3 yeni bir yetki mekanizması getirmez.
- **Dil (7 dil, `localization-standard`):** yeni görünen metinler `LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx` yedisine birlikte (LU-13 öneri
  listesi + r4 ekleri); dışa aktarma başlıkları `LoadExport{,.tr,.fr,.es,.zh,.ar,.ru}.resx` (taban İngilizce) ve ekranın kelimesine eşit;
  hardcoded metin yok; yeni `SharedResource` ya da menü anahtarı yok. **Son anahtar listesi teslim kaydında sabitlenir** ve LUC-10 ad ad
  doğrular. Bir dil eksikse dilim bitmemiştir. `resx-check` becerisi yalnız `SharedResource` içindir; bu dilimde sayfa resx'i testle ölçülür.
- **Denetim (AUD-001, 32.7):** yeni yazma komutu yok; `CreateLoadCommand` ve `TransitionLoadCommand`'ın `loads_audit` satırı `OccurredAt`
  ve `ActorDisplayName` kazanır; merkez satırı (`central_audit_outbox`) değişmez; reddedilen istek (LU-5, LU-22) iz bırakmaz; okumalar
  (geçmiş, liste, dışa aktarma) denetim satırı yazmaz.
- **Kişisel veri:** yalnız görünen ad yazılır; `email` hiçbir koleksiyona, cevaba, dosyaya ya da günlüğe girmez.
- **Sözleşme:** tek yazıcı MVP-6 CT; geliştirici yamayı yalnız `git apply` eder.

### 5.2 AC → test eşlemesi (paket 32.5; satır 1176-1201) + F-1 / F-2

| AC | Test yeri | Not |
|---|---|---|
| LUC-1…LUC-4 | T2 `LoadCancellationNoteTests.cs` | 6 koleksiyon + `central_audit_outbox` değişmez; anahtar tüketilmez |
| LUC-5, LUC-14 | T2 `LoadOccurredAtTests.cs` | `TimeProvider` sahtesi; sınır + 5:00 kabul |
| LUC-6, LUC-17, LUC-21, LUC-26 | W5 `SupplyChainLoadsControllerTests.cs` | Gateway çağrısı yok satırları; bayt eşitliği (BOM dahil) |
| LUC-7, LUC-18, LUC-22 (JS) | W5 `LoadIndexBehaviorTests.cs` / `LoadTransitionBehaviorTests.cs` / `LoadHistoryBehaviorTests.cs` | sabit tarayıcı saati 10:00:00 |
| LUC-8 | W5 (sunucu çizimi) | F1-AC3 aynı yerde |
| LUC-9 | T2 + `LoadIsolationTests.cs` deseni | iki kiracı × iki tüzel kişi |
| LUC-10 | W5 `LoadFormContractTests.cs` | ad listesi testi + parite |
| LUC-11 | ölçüm (§5.4) | yama baytları, parite iki yön |
| LUC-12, LUC-23 | canlı tur (§2 madde 4) | F1-a fikstürü; F1-AC1, F1-AC2 |
| LUC-13 | dilim sonu takımları | §31.5 LC-1…LC-11, M-01…M-08, `LoadContractTests.cs:348-351` |
| LUC-15, LUC-16 | T2 `LoadHistoryTests.cs` | F2-AC1…AC6 aynı dosyada |
| LUC-19, LUC-20 | T2 `LoadPagingTests.cs` | YY-6: sayfasız arama `total == items.length`, `filteredTotal` yok |
| LUC-24 | inceleme kaydı | ayrı oturum, canlı turdan sonra |
| LUC-25 | T2 `LoadExportTests.cs` | 50 000 / 50 001 fikstürü doğrudan `InsertMany`; XLSX ClosedXML ile geri okunur |

### 5.3 Sabotaj

Paketin bütün sabotajları (S-LUC-1…S-LUC-26f; 32.5) + F-1 / F-2 sabotajları (S-F1, S-F2a…S-F2e; §3). Her biri: geçici değişiklik (üretim
kodunda ya da S-F1 için test fikstüründe) + kırmızı test adı + çıktı özeti → **bayt-eşit geri al** (sha256) → yeşil; `git status` temiz.
Hiçbiri commit'e girmez; ayrık worktree'de. "Kural, kendi kopyasıyla değil üretim koduyla ölçülür": testler gerçek middleware, handler ve
depoyu (`LoadTestContext`, gerçek Mongo) çalıştırır.

### 5.4 Ölçüm komutları (filtresiz; proje başına en fazla 2 tam koşu: dilim başı + dilim sonu)

- **SupplyChain:** `dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests` (`~filter` yok; §0 madde 10). Çıktı
  dosyaya yönlendirilir (boru yok).
- **Web.Tests:** `dotnet test frontend/Diten.Web.Tests`; **vitest:** `frontend/Diten.Web/tests` (yeni koruma testi + değişmeyen iki dışa
  aktarma testi).
- **Mimari:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests` — `DocsPathGuardTests` adıyla (repin öncesi 1 beklenen kırmızı).
- **Liste ekranı:** `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module Loads --api-profile proxy --format gaps`
  — dilim başı (CT ölçümü r4: 35 sapma) ve sonu; numaralı liste ve sahibin cevabı teslim kaydına (LU-15).
- **Sözleşme:** `tr -d '\r' < docs/analysis/contracts/shipment-bundle.openapi.yaml | sha256sum` önce 3.8.0 özeti / sonra CT'nin 3.9.0
  özeti (K-5); `git diff --stat <başı>..<sonu> -- docs/analysis/contracts/` yalnız iki dosya.
- **Kapsam kanıtı:** `git diff --name-only <başı>..<sonu>` — §4 tablosu dışında dosya yok; `LoadScope.cs` ve `ContractErrorCodeParityTests.cs` diff'te yok.

## 6. Rapor

1. Paket sha'sı (K-3), onay satırı ve `pack_approval.py check` çıkış kodu (K-4), K-1 ölçümü (sürüm satırı + `grep` boş), dal ve taban,
   dilim başı HEAD, sözleşme önce sha'sı.
2. Ortam: mongod (port, replica set, değişken adları), ayrık worktree yolu, LF checkout kanıtı.
3. Commit listesi (SHA + ileti); sözleşme ile servis kodunun aynı commit'te olduğu açıkça.
4. Takım sayıları: SupplyChain, Web.Tests, vitest, mimari (önce / sonra; kırmızılar adıyla; taban kırmızıları `main` ölçümüyle).
5. AC tablosu LUC-1…LUC-26 + F1-AC1…AC4 + F2-AC1…AC6 — test adı + sonuç; LUC-12 / LUC-23 / LUC-24 ayrı satırda "canlı turda".
6. Sabotaj tablosu (değişiklik, kırmızı test + çıktı, geri alma sha256, yeşil).
7. LU-13 son anahtar listesi; LU-15 sapma listesi ve sahibin cevabı.
8. `git diff --stat` / `--name-only` kanıtları; MOD-0187 / Claims takımının değişmeden yeşil olduğu.
9. Açık noktalar ve CT'ye sorular (XMC-001 bulguları yalnız gözlem).

## 7. Açık sorular

| # | Soru | Sahip | Son tarih | Durum |
|---|---|---|---|---|
| Q-1 | F-1: canlı tur / süreç testi fikstürü F1-a tablosundaki gibi mi (P = beş SupplyChain anahtarı + `mdm.legal-entities.read`; R = üç anahtar)? `mdm.legal-entities.read` CT ölçümüyle eklendi | Beste (K2) | 2026-12-11 | açık — CT önerisi uygulanır |
| Q-2 | F-2: ad yolu F2-a gibi mi (`LoadRequestContext.ActorDisplayName` → handler → `MutateAsync` ayrı parametre; `LoadScope` değişmez)? | Beste (K2) | 2026-12-11 | açık — CT önerisi (inceleme önerisiyle aynı) uygulanır |
| Q-3 | Görünen ad için uzunluk sınırı ya da kırpma gerekir mi? Auth'taki ad alanı sınırları ölçülmedi (paket 32.15) | Beste; Auth ölçümü Ali (GMG-ERP) | TBD | açık — varsayılan: sınır yok, olduğu gibi yazılır |
| Q-4 | `pack_approval.py check` çıkış kodu (K-4) bu taslakta alınamadı; ilk iş günü yeniden koşulacak | CT | dilim başı | açık |
| Q-5 | P-5 yaması (3.9.0) ve önerisi; DocsPathGuard 3.9.0 repin kaydı; "dış tüketici yok" beyanı (K-5, K-6, §2 madde 3) | CT | DL-2 PR'ı hatta girince | açık |
| Q-6 | `integration-agent` iş notu (iki rota; K-7) — yazan ve sıra | CT → `integration-agent` | canlı turdan önce | açık |
| Q-7 | Platform yöneticisi token'ının (`actor_type` `platform_admin`) Loads'a erişip erişmediği ve ad claim'leri (paket 32.15 "Ölçülmeyenler") — ad yoksa `null` yazılır; ayrı ölçüm gerekir mi? | Beste | TBD | açık |
| Q-8 | Paketin LUC-12 / LU-10 (c) "dört izin" metni r5 ile F1-a'ya hizalansın mı, yoksa WP bağı yeterli mi? | Beste | TBD | açık — paket r4d onaylı; WP düzeltmesi yeterli önerilir |
| Q-9 | RT (`LoadPlanner`) Auth paketinin tasarımı 32.11'den ayrılırsa paket r5 + dar bakış ister; Auth kulesinin sırası (YY-7) | Ali (GMG-ERP) | TBD | açık — DL-3'ü bekletmez (TT-6) |

## Ek A — "Ekle" penceresinin tüzel kişilik varsayılanı (sahip kararı BBB-3, 2026-12-04)

- **Kaynak:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-11.md` BBB-3. MOD-0186 iade ekranında bulunan kusurun (CT-T2) aynısı bu ekranda canlıda ölçüldü (2026-12-04, salt okunur): sayfa süzgecinde GMG seçiliyken "Yük Ekle" penceresi tüzel kişiliği listenin ilk öğesiyle (AZERBAIJAN RO) açıyor.
- **Kök neden (teşhis):** `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Loads/index.js` ~:233 seçimi yalnız `option.selected = true` ile yapıyor; ~:381 `form.reset()` select'i varsayılan seçili seçeneğe (yok → ilk öğe) döndürüyor.
- **Kapsam (bu dilimin öteki kapsamından ayrı ve dar):** reset'ten sonra formun tüzel kişilik alanı sayfanın seçili kapsamına ayarlanır; düzenleme penceresi davranışı değişmez. Çözüm MOD-0186 İş A'daki düzeltmeyle aynı yaklaşımı izler (İş A teslim raporuna bakın).
- **İzinli dosyalar (ek):** yukarıdaki `index.js` ve bu davranışı ölçen tek bir Web JS testi (vitest). Başka dosya bu ek kapsamında değişmez.
- **Kabul:** yeni test düzeltmeyle yeşil, düzeltme geri alınınca kırmızı (sabotaj; sha256 önce = sonra). Canlı turda süzgeç GMG iken pencere GMG ile açılır.
- **Not:** Bu ek, dilimin ana kapsamının ("paket 32.1") sahip kararıyla bilinçli genişletilmesidir; yalnız bu kusuru kapsar.
