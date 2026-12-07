# WP-0190-SIGNOFF-SOD-01 — MOD-0190 DL-4: S&OP imzalarında rol başına izin, görev ayrılığı ve plan durumu (iş notu)

Tarih: 2026-12-07 (ilk taslak 2026-12-01, `6def2c7a0`; bu sürüm onu tamamen yerine koyar) · Veren: CT (merkez, Beste adına) · Sahip: **Beste** ·
Yürüten: geliştirici oturumu (MVP-6, merkez)
Durum: **taslak (draft) — kod yok.** Paket ve onay artık yerinde (r9d, `approvals.tsv:151`); kapanmamış başlama kapıları: K-3 (kod sırası),
K-4 (dal ve taban). Yayın kapıları (Y-1…Y-4) kodlamayı bloklamaz. Bu belge kod, commit, push ya da dağıtım izni değildir.

> **Eski taslaktan fark.** 2026-12-01 taslağı "önce r7 revizyonu gerekir" diyordu ve R-1…R-6 öneri kurallarını yazıyordu. O öneriler paket
> §27'ye (r7 → r9d) girdi; bazıları değişti: `.sign-off.record` kaldırılmaz, anlamı aynen kalır ve tek başına yeterlidir (AK-3, HH-6); kiracı
> Admin'i her rol adına imza atabilir, S-D2 ile sınırlıdır (HH-6 (a)); plan durumu kuralı sahip kararıdır (AA-11, GG-3). Bağlayıcı olan
> paketin §27'sidir; bu not yalnız kapıları ve işi sıralar.

- Modül: **MOD-0190 — S&OP Workflow & Sign-offs**, servis `Diten.SupplyChainService` (**5066**, AGENTS.md §3), kiracı modülü. Gateway 5000 ve
  `ocelot.json` kapsam dışı (yeni uç yok; sağlık ucu Gateway'e açılmaz).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0190-sop-workflow-signoffs.md` **r9d**, LF sha256
  `60b2272e8256137fb8f42130a9c67cb545b49f9acff5e4f92ae4a54ad6e934f6` (CT ölçümü 2026-12-07, `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `fa6b5d517`; 1386 satır; CT zincirindeki kopya `main` ile bayt-eşit). Künye `status: ready-for-dev`, **`approval_status: pending`** (S-5).
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 151** — sha `60b2272e…`, `approve`, HIGH, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-12-03, not "ilk onay … paketin bütün gövdesi (r1 gövdesi, DL-3, DL-4) … **DL-4 canlıya C-1 yayımından önce çıkmaz**". Bu yol için
  **son** satırdır (önceki: satır 125, r6 `542c251e`, 2026-11-30 — satır 151'in "ilk onay satırı" notu bu yüzden tam doğru değil; A-1).
  İnceleme: `docs/records/reviews/MOD-0190/2026-12-03-60b2272e.md` (**UYGUN**; `reviews.tsv` satır 515).
- Kararlar: S-D1, S-D2 (`ct-owner-decisions-2026-12-01-01.md` §5); AA-11 / S-D3 (`…-2026-12-02-04.md`); GG-1…GG-3 (`…-2026-12-02-10.md`);
  HH-1…HH-6 (`…-2026-12-02-11.md`).
- Dilim: **DL-4** (paket "Teslim dilimleri" satır 110), kanıt **E4**. Kapsam §27 (satır 946-1366) + §28 Audited Events. AC-SG01…AC-SG12 (§27.11),
  sabotaj SG-S1…SG-S26 (§27.12). DL-4, DL-1 ve DL-2'ye dayanır; **DL-3'ün G-1 / G-5 kapısına bağlı değildir** (dilim tablosu).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. Çelişkide paket geçerlidir; çelişkiyi CT'ye yaz.

## 0. Başlama kapıları (fail-closed — kod için)

| # | Kapı | Bugün (2026-12-07) | Durum |
|---|---|---|---|
| K-1 | Paket sha `60b2272e…` ve yolun son satırı `approve` (satır 151); `pack_approval.py check <paket> --ref <taban>` sonucu rapora | sha ve satır ölçüldü; araç koşusu sonuçsuz: ilk koşu GitHub API'ye ulaşamadı (fail-closed, çıkış 1), ikinci koşu 900 sn'de bitmedi (çıkış 124) | ölçüldü; araç yeniden koşulur |
| K-2 | DL-1 ve DL-2 `main`'de (DL-4 onların dosyalarına yazar) | ölçüldü: `services/Diten.SupplyChainService/src/**/SandopPlans/**` (Api, Application, Domain, Infrastructure, Persistence) ve `frontend/Diten.Web/**/SandopPlans/**` (görünüm 7, resx 7, js 3) `origin/main`'de; `SandopPermissions.cs` dört anahtar, `SandopRepository.cs:76` imza yazımı | **açık değil — karşılandı** |
| K-3 | **Kod sırası.** MOD-0190 DL-4 LL-4 listesinde yok (`ct-owner-decisions-2026-12-03-07.md:11`) | TBD | **KAPALI** (S-1) |
| K-4 | **Dal ve taban.** MVP-6 işi → AA-12 deseni: CT `origin/main`'den kısa dal açar. Öneri `feature/sce/mod-0190-dl4-signoff-governance`; `git merge-base --is-ancestor <satır 151'in main'e girdiği commit> HEAD` → 0 | TBD | **KAPALI** (S-2) |
| K-5 | Ölçülen dosyalar değişmemiş: §27.2 ölçümleri `170cc09a2` / `a778a32a9`'dedir (r9c / r9d notları) | `<taban>`'da `SandopRepository.cs`, `SandopSchema.cs`, `SandopPermissions.cs`, manifest sağlayıcısı, `Program.cs`, `BaselineGrantRetraction.cs` LF sha'ları ölçülüp rapora yazılır; fark varsa satır atıfları yeniden ölçülür, CT'ye sorulur | kod başında |
| K-6 | Ortam (WP-0184-DL3 §0 K-6 tarifi aynen): ana checkout'ta derleme / test yok; LF ayrık worktree; sekiz SupplyChain Mongo değişkeni tek üyeli replica set'e (27022+, loopback; `MVP6_MOD0190_MONGO_URI` dahil); `failCommand` için `enableTestCommands=1` (AC-SG12 (b)-(d)) | bilinen tarif | kod başında |

## 1. Yayın kapıları (kodlamayı bloklamaz; DL-4 bunlar kapanmadan canlıya çıkmaz)

| # | Kapı | Bugün | Kaynak |
|---|---|---|---|
| **Y-1** | **C-1 yayımı:** SANDOP-CAPACITY eklemeli küçük sürümü, parçalar (4) `SIGN_OFF_SAME_ACTOR` + rol 403'ünün sırası, (5) ek `:54` yerine otomatik durum kuralı, (6) `PlanConflict` tanımı; sözleşme sahipleri (`x-owner` MOD-0190, MOD-0192) onaylar; yayımlanan YAML + ek SHA-256'sı paket revizyonuyla AC-SG10'a yazılır | **KAPALI**: `docs/analysis/contracts/sandop-capacity.openapi.yaml` `origin/main`'de `version: 3.1.0`, `x-status: FROZEN` (C-1 yok). C-1 için iş notu ya da kuyruk satırı bu oturumda bulunmadı | satır 151 notu; §26.7 C-1; §27.13 r9 kapıları |
| Y-2 | **HH-2:** beş rol anahtarı `BaselineGrantRetraction.cs` G7 listesine (merkez yapar, XMC-001, Ali'ye bilgi) | **KAPALI**: `origin/main` `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs:172` yalnız `.sign-off.record`'u taşır; beş rol anahtarı yok | §27.13 r9 |
| Y-3 | **Dağıtım öncesi tekrar ölçümü (TN-5, TN-6):** her hedef veritabanında (i) aynı `(TenantId, LegalEntityId, SnapshotId, DecidedBy)` için birden çok etkin imza = 0 olmalı; (ii) güncel anlık görüntüsü beş `Approved` / bir `Rejected` taşıyan `InReview` planlar sayılır | ölçülmedi | §27.13 r8 |
| Y-4 | **HH-1 ölçümü:** yetkilendirilmiş kiracı yöneticisinde beş rol anahtarı + `.sign-off.record` (S&OP + Capacity 8/8 → 13/13) | ölçülmedi | §27.13 r9 |

Kabul (CT) için ayrıca: `Program.cs` "accepted composition" sha256'sının DL-4 sonrası yeniden sabitlenmesi (r9b, §22) — kod kapısı değil, kabul kapısı.

**Bekleyen kabul satırları (C-1'e bağlı "tek liste", §26.7):** AC-SG03'ün `SIGN_OFF_SAME_ACTOR` kodu kısmı ve AC-SG09'daki metni; AC-SG08'in rol
403 sırası; AC-SG04 / SG05 / SG06'nın geçiş kısmı, AC-SG09'un durum gösterimi, AC-SG07 Y-1 / Y-2 / Y-4 / Y-5'in durum sonuçları; AC-SG11;
AC-SG10. Bunların **kodu ve testi DL-4'te yazılır**; "kabul edildi" sayılmaları C-1 yayımını bekler. Ret ve sıfır yazma iddiaları beklemez.

## 2. Kapsam (paket §27; özet — bağlayıcı olan pakettir)

- **Arka uç (DL-1 yolları, §22):** rol başına imza izni (§27.3; `SandopPermissions` dokuz sabit; uç altı anahtardan herhangi biriyle açılır,
  gövdedeki rol anahtarla eşleşir — `.sign-off.record` her rolü açar); görev ayrılığı (§27.4; `sandop_actor_snapshot` dizini, 409
  `SIGN_OFF_SAME_ACTOR`); plan durumu (§27.5; yalnız güncel anlık görüntü, beş `Approved` → `Approved`, bir `Rejected` → `Rejected`, aynı işlemde
  durum + denetim, yeni olay türü yok); hata sırası (§27.6); eşzamanlılık (§27.7, Y-1…Y-5); GG-2 dizin göçü (`UniquenessRelease`,
  `sandop_active_horizon_demand_v2`; `SandopSchema.cs`, `SandopRepository.cs`); şema kurulum hatasında kapalı durum ve sınırlı yeniden deneme.
- **Manifest (§24):** beş rol anahtarı `ApiPermissions`'ta gerekçesiyle; M-02 / M-03 iki yönlü testler (AC-SG02).
- **Ekran (DL-2 "as built" dosyaları, §27.10; yeni dosya yok):** imza paneli rol seçimi, iki yeni metin × 7 dil (modülün kendi resx'i,
  `_IndexL10n`, `index.l10n.js`), AK-7 bilgi metni.
- **İki sınırlı ortak dokunuş (HH-3, HH-4; merkez yapar):** SupplyChain `Program.cs`'te yalnız S&OP sağlık etiketi ve ucu (`/health/central-audit`
  S&OP'u içermez); `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`'e beş `Perm.Entity.SANDOPPLANSSIGNOFF*` satırı, yalnız ekleme.
- **Testler:** `services/Diten.SupplyChainService/tests/**/SandopPlans/**` — `SandopTestHost.OpenIsolated`, `SandopIsolatedHttpHost` + paralelliği kapalı
  koleksiyon (r9c); paylaşılan `Common/SandopCapacityHttpHost.cs` **değişmez**; `SandopLifecycleTests.cs:13-18` beş kişi / beş anahtarla yeniden yazılır (§27.9).
- **Kapsam dışı:** sözleşme dosyaları (C-1 ayrı iş), Auth dosyaları (Y-2 merkezin ayrı XMC dokunuşu), MOD-0192, AUD-R (HH-5, ertelendi),
  H-6 (`.sign-off.record` emekliliği), DL-3.
- **Risk notu (CT belleği, ölçülmedi):** yeni izin fiili rol köprüsünü (`_IndexL10n`, RoleAssignmentsIndex 7 resx, `perm-label.js`) isteyebilir;
  paket ölçüm 14 "Governance köprüsü değişmez" der. Kod başında `role-assignments-label-ledger.test.js` ile ölçülür; köprü gerekirse **dur**, CT'ye (XMC-001).

## 3. Ölçüm ve teslim

- SupplyChain takımı filtresiz (taban + son), mimari takım, Web xUnit + vitest (ekran ve resx dokunulduğu için); her SG-S sabotajı ayrık worktree'de,
  geri alma LF sha256 önce = sonra. Teslim raporu WP-0184-DL3 §5 sırasıyla; ek olarak C-1'e bağlı satırlar "kod + test hazır, kabul C-1'i bekler" diye ayrı.

## 4. Açık soru — DL-3'ler ve G-1 (Demand v2 dondurulması)

**Durum (ölçüldü):** MOD-0190 DL-3, MOD-0192 DL-3 ve (JJ-5 ile birlikte yayına çıktığı için) MOD-0192 DL-4 **G-1**'e bağlıdır: "Demand v2 üretici
sözleşmesi merkezi kararla donduruldu". Bugün `services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml` `info.version: 2.0.0-draft.1`
("not frozen, published, routed"); MOD-0192 paketi satır 747 aynı ölçümü yazar; alan adı kararları (K-1…K-12, 2026-11-24) sözleşmeyi bilerek
**dondurmadı** (`mod0188-demand-v2-field-names-owner-decisions-01.md:67`); `docs/analysis/contracts/README.md:31` "süre / sıklık değerleri ve
A-1…A-8 açık" der. MOD-0190 §22 G-1 zinciri: **MOD-0188 r4 onayı → MOD-0188 DL-3 yeşil → merkezi dondurma kararı (G-1) → gerçek okuyucu (G-5) →
DL-3'ler.** MOD-0188 DL-3 LL-4'te üçüncü sıradadır (WP: `WP-MOD0188-DL3-BOUND-RUN-PRODUCER-EVIDENCE.md`, taslak, karar 1-4 QQ-1…QQ-4 ile alındı).

**Soru (G-1):** Demand v2'yi kim dondurur? Sözleşmenin sahibi MOD-0188'dir; MOD-0188 sahibi **Beste** (merkez; paket künyesi). CT önerisi:
MOD-0188 DL-3 kabul edilince **CT** dondurma adımını yazar (sözleşme dosyası `2.0.0` FROZEN, A-1…A-8 ve K-12 açık değerleri ya kapatılır ya
sözleşmede "açık nokta" olarak adlandırılır), **Beste** sahip olarak "dondur" der; tüketici sahipleri (MOD-0189, MOD-0190, MOD-0192) bilgilendirilir.
Bu soru DL-4'ü **bekletmez**.

## 5. Açık sorular

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | DL-4 kod sırası: LL-4'ün neresine? | Beste | LL-4 sonuna; C-1 aynı anda belge işi olarak ilerler |
| S-2 | Dal adı ve taban (AA-12 kısa dal) | CT | `feature/sce/mod-0190-dl4-signoff-governance`, CT'nin verdiği `origin/main` commit'i |
| S-3 | C-1'i kim yazar / onaylar? Sözleşme iki modülün (`x-owner` MOD-0190, MOD-0192); ikisinin sahibi de merkez | Beste | CT sözleşme adımını yazar, Beste iki modül adına onaylar; C-1 (1)-(3) DL-3 parçaları da aynı sürüme |
| S-4 | G-1: Demand v2'yi kim, ne zaman dondurur (§4) | Beste | MOD-0188 DL-3 kabulünden sonra CT adımı + Beste onayı |
| S-5 | Künyede `approval_status: pending` kalmış (onay satırı var). `ct_queue.py` `pack_approval_limit` bu değerde dağıtımı durdurur (MOD-0023-FU05 r6d notunun ölçümü) | CT | künye düzeltmesi sha'yı değiştirir → yalnız-künye revizyonu (r9e) + kısa kontrol + yeni satır (S-49 deseni) **ya da** kuyruğa yazmadan elle dağıtım. Öneri: r9e, C-1 sha'larını yazacak revizyonla birleştirilmez (o yayından sonra gelir) |
| S-6 | Y-2 (G7 listesi) Auth dosyasıdır; merkez yazar, Ali'ye bilgi — Ali'nin itirazı var mı? | Ali | bilgi |

**A-1 (CT kayıt notu):** satır 151 "paketin ilk onay satırı" der; `approvals.tsv` satır 125 (r6 `542c251e`, 2026-11-30) daha önce yazılmış. Son satır
151 olduğu için onay geçerlidir; not yalnız tarihçe hatasıdır, düzeltilmez (onay dosyası yalnız ekleme).

## 6. Tahmini boyut

DL-4 kodu (arka uç + göç + ekran + iki ortak dokunuş) + 26 sabotaj + fail point testleri: **6-8 iş günü**. C-1 sözleşme adımı (belge): ~1 gün +
onay. r9e (S-5): ~0,5 gün.
