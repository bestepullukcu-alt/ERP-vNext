# WP-0190-SIGNOFF-SOD-01 — MOD-0190 DL-4: S&OP imzalarında rol başına izin, görev ayrılığı ve plan durumu (iş notu)

Tarih: 2026-12-07, akşam yeniden ölçüm (ilk taslak 2026-12-01, `6def2c7a0`; bu sürüm onu tamamen yerine koyar) · Veren: CT (merkez, Beste adına) ·
Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-6, merkez)
Durum: **HAZIR (ready-for-dev) — CT, 2026-12-07 gece.** K-1b **KAPALI**: r9e (`4e1c29a6…`, yalnız künye) onay satırıyla PR #501 ile `main`'de (`971652cb7`). K-3 **KAPALI**: CCC-70 kod kuyruğu (0190 DL-4) ve CCC-81 (aynı anda iki kod işi, farklı servis). Dal: `feature/sce/mod-0190-dl4-signoff-sod`, CT tarafından `origin/main`'den açılır.
Yayın kapıları (Y-1…Y-4) kodlamayı bloklamaz. Bu belge kod, commit, push ya da dağıtım izni değildir.

> **Kapı sözcükleri (bu sürümden itibaren).** **KAPALI** = kapı karşılandı, engel değil. **AÇIK** = engel sürüyor. Önceki sürümde "KAPALI"
> sözcüğü bazı satırlarda "engel var" anlamında kullanılmıştı (K-3, K-4, Y-1, Y-2); bu sürümde düzeltildi.

> **Eski taslaktan fark.** 2026-12-01 taslağı "önce r7 revizyonu gerekir" diyordu ve R-1…R-6 öneri kurallarını yazıyordu. O öneriler paket
> §27'ye (r7 → r9d) girdi; bazıları değişti: `.sign-off.record` kaldırılmaz, anlamı aynen kalır ve tek başına yeterlidir (AK-3, HH-6); kiracı
> Admin'i her rol adına imza atabilir, S-D2 ile sınırlıdır (HH-6 (a)); plan durumu kuralı sahip kararıdır (AA-11, GG-3). Bağlayıcı olan
> paketin §27'sidir; bu not yalnız kapıları ve işi sıralar.

- Modül: **MOD-0190 — S&OP Workflow & Sign-offs**, servis `Diten.SupplyChainService` (**5066**, AGENTS.md §3), kiracı modülü. Gateway 5000 ve
  `ocelot.json` kapsam dışı (yeni uç yok; sağlık ucu Gateway'e açılmaz).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0190-sop-workflow-signoffs.md` **r9d**, LF sha256
  `60b2272e8256137fb8f42130a9c67cb545b49f9acff5e4f92ae4a54ad6e934f6` (CT ölçümü 2026-12-07 akşam, `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ **`84b0713e4`**; yolun son commit'i `8b7984dd3`). Künye `status: ready-for-dev` (satır 9), **`approval_status: pending`** (satır 10).
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 151** — sha `60b2272e…`, `approve`, HIGH, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-12-03, not "ilk onay … paketin bütün gövdesi (r1 gövdesi, DL-3, DL-4)". Bu yol için **son** satırdır (önceki: satır 125, r6
  `542c251e`, 2026-11-30 — A-1). Satırı ekleyen commit `c1d825993`, `main`'e PR #485 birleştirmesi **`da1b9fe52`** ile girdi
  (`git merge-base --is-ancestor c1d825993 origin/main` → 0). İnceleme: `docs/records/reviews/MOD-0190/2026-12-03-60b2272e.md` (**UYGUN**; `reviews.tsv` satır 515).
- Kararlar: S-D1, S-D2 (`ct-owner-decisions-2026-12-01-01.md` §5); AA-11 / S-D3 (`…-2026-12-02-04.md`); AA-12 (MVP-6 dal kuralı,
  `…-2026-12-02-04.md:19`); GG-1…GG-3 (`…-2026-12-02-10.md`); HH-1…HH-6 (`…-2026-12-02-11.md`); LL-4 kod sırası (`…-2026-12-03-07.md:11`);
  CCC-2 ve CCC-30 (`…-2026-12-07-01.md:13`, `:40`; CT zincirinde, henüz `main`'de değil).
- Dilim: **DL-4** (paket "Teslim dilimleri" satır 110), kanıt **E4**. Kapsam §27 (satır 946-1366) + §28 Audited Events. AC-SG01…AC-SG12 (§27.11),
  sabotaj SG-S1…SG-S26 (§27.12). DL-4, DL-1 ve DL-2'ye dayanır; **DL-3'ün G-1 / G-5 kapısına bağlı değildir** (paket satır 110).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. Çelişkide paket geçerlidir; çelişkiyi CT'ye yaz.

## 0. Başlama kapıları (fail-closed — kod için)

Ölçüm tabanı: `origin/main` @ `84b0713e4` (2026-12-07 akşam `git fetch origin main`).

| # | Kapı | Bugün (2026-12-07 akşam) | Durum |
|---|---|---|---|
| K-1 | Paket sha `60b2272e…` ve yolun son satırı `approve` (satır 151); `pack_approval.py check <paket> --ref origin/main` | sha `origin/main`'de aynı; satır 151 yolun son satırı; araç **çıkış 0, "onaylı — HIGH · GMG-ERP · 2026-12-03"** (§7) | **KAPALI** |
| **K-1b** | **Dağıtım kapısı künyeyi okur.** `scripts/ct_queue.py:1306-1322` `pack_approval_limit`: ikinci onay alanı `approved` dışındaysa her kipte durur; `prompt_gate.py:916-927` aynı okuyucuyu kullanır | ölçüldü: r9d metniyle `ct_queue.pack_approval_decision(<r9d>, "dispatch")` → **`('stop', "paketin künyesinde approval_status: 'pending' — onaylı değil; status bunu aşmaz")`**. r9e adayı (§6) aynı çağrıda `('ok', None)` | **AÇIK** → r9e (§6) |
| K-2 | DL-1 ve DL-2 `main`'de (DL-4 onların dosyalarına yazar) | önceki ölçüm (`SandopPlans/**` servis ve Web dosyaları, `SandopPermissions.cs` dört anahtar, `SandopRepository.cs:76`) geçerli: `a778a32a9..84b0713e4` arasında `SandopPlans` adlı ya da SupplyChain `Program.cs` dosyası değişmedi (`git diff --name-only a778a32a9 origin/main \| grep -iE "sandop\|SupplyChainService/src/.*Program.cs"` → boş) | **KAPALI** |
| K-3 | **Kod sırası.** DL-4 LL-4 listesinde yok (`ct-owner-decisions-2026-12-03-07.md:11`); CCC-30 "devam" dedi, sıra vermedi (`…-2026-12-07-01.md:40`: "kod işleri tek kuyrukta sırayla") | CT önerisi §5 S-1'de; karar Beste'nin | **AÇIK** (S-1) |
| K-4 | **Dal ve taban (AA-12).** MVP-6 işi `origin/main`'den kısa dal (`…-2026-12-02-04.md:19`) | ölçüldü: onay satırı 151 `main`'de (`da1b9fe52`, PR #485; `84b0713e4`'ün atası). Dal adı (CT): `feature/sce/mod-0190-dl4-signoff-governance`. Taban: dağıtım günü CT'nin verdiği `origin/main` commit'i; koşul `git merge-base --is-ancestor <r9e onay satırının main birleştirmesi> <taban>` → 0 | **KAPALI** (kural ve ölçüm; taban commit'i dağıtımda yazılır) |
| K-5 | Ölçülen dosyalar değişmemiş: §27.2 ölçümleri `170cc09a2` / `a778a32a9`'dedir | `a778a32a9..84b0713e4`: `SandopPlans/**`, SupplyChain `Program.cs`, manifest sağlayıcısı ve `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs` değişmedi (yukarıdaki komut + `git diff --stat a778a32a9 origin/main -- <BaselineGrantRetraction.cs>` boş). SupplyChain `src`'de değişen 8 dosya yalnız Returns / Shipments / SourceIntake | **KAPALI** bugün için; taban `84b0713e4`'ten farklıysa kod başında aynı komutla yeniden ölçülür |
| K-6 | Ortam (WP-0184-DL3 §0 K-6 tarifi aynen): ana checkout'ta derleme / test yok; LF ayrık worktree; sekiz SupplyChain Mongo değişkeni tek üyeli replica set'e (27022+, loopback; `MVP6_MOD0190_MONGO_URI` dahil); `failCommand` için `enableTestCommands=1` (AC-SG12 (b)-(d)) | bilinen tarif | kod başı adımı (kapı değil) |
| G-1 | Demand v2 dondurulması DL-4'ü etkiliyor mu? | ölçüldü: **etkilemez.** Paket satır 110: DL-4 "DL-3'ün G-1 / G-5 kapısına bağlı değildir". `demand-v2.openapi.yaml` bugün `version: 2.0.0-draft.1`, `x-status: DRAFT` (`origin/main` satır 4, 10) — yalnız DL-3'leri bekletir. [Ç] §27'deki `sandop_active_horizon_demand_v2` dizin adı (paket satır 1117) Demand v2 sözleşmesine değil, var olan `sandop_active_horizon_demand` dizininin (`SandopSchema.cs:16`) ikinci sürümüne işaret eder | **KAPALI** (DL-4 için) |

## 1. Yayın kapıları (kodlamayı bloklamaz; DL-4 bunlar kapanmadan canlıya çıkmaz)

| # | Kapı | Bugün (`origin/main` @ `84b0713e4`) | Durum | Kaynak |
|---|---|---|---|---|
| **Y-1** | **C-1 yayımı:** SANDOP-CAPACITY eklemeli küçük sürümü, parçalar (4) `SIGN_OFF_SAME_ACTOR` + rol 403'ünün sırası, (5) ek `:54` yerine otomatik durum kuralı, (6) `PlanConflict` tanımı; sözleşme sahipleri (`x-owner` MOD-0190, MOD-0192) onaylar; yayımlanan YAML + ek SHA-256'sı paket revizyonuyla AC-SG10'a yazılır | `docs/analysis/contracts/sandop-capacity.openapi.yaml` satır 11 `version: 3.1.0`, satır 12 `x-status: FROZEN`, satır 15 `x-owner: [MOD-0190, MOD-0192]`; dosyanın son commit'i `7bdf0110f` (Q498). Ek dosyalar yalnız `sandop-capacity-semantics-v2.0.0.md` ve `-v3.0.0.md`. C-1 için iş notu ya da kuyruk satırı yok (`git grep -il "SANDOP-CAPACITY" HEAD -- execution/domains/supply-chain-execution/work-packs` → yalnız bu WP) | **AÇIK** | satır 151 notu; §26.7 C-1; §27.13 r9 kapıları |
| Y-2 | **HH-2:** beş rol anahtarı `BaselineGrantRetraction.cs` G7 listesine (merkez yapar, XMC-001, Ali'ye bilgi) | `origin/main` aynı dosya satır 164-172: G7 listesi `read`, `create`, `snapshot.capture`, `sign-off.record`; beş rol anahtarı yok | **AÇIK** | §27.13 r9 |
| Y-3 | **Dağıtım öncesi tekrar ölçümü (TN-5, TN-6):** her hedef veritabanında (i) aynı `(TenantId, LegalEntityId, SnapshotId, DecidedBy)` için birden çok etkin imza = 0; (ii) güncel anlık görüntüsü beş `Approved` / bir `Rejected` taşıyan `InReview` planlar sayılır | ölçülmedi (dağıtımdan önce yapılır) | **AÇIK** | §27.13 r8 |
| Y-4 | **HH-1 ölçümü:** yetkilendirilmiş kiracı yöneticisinde beş rol anahtarı + `.sign-off.record` (S&OP + Capacity 8/8 → 13/13) | ölçülmedi (kod sonrası) | **AÇIK** | §27.13 r9 |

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
  H-6 (`.sign-off.record` emekliliği), DL-3, **S&OP plan / senaryo UUID seçicisi (CCC-2; §5 S-2 — ayrı iş notu önerisi)**.
- **Risk notu (CT belleği, ölçülmedi):** yeni izin fiili rol köprüsünü (`_IndexL10n`, RoleAssignmentsIndex 7 resx, `perm-label.js`) isteyebilir;
  paket ölçüm 14 "Governance köprüsü değişmez" der. Kod başında `role-assignments-label-ledger.test.js` ile ölçülür; köprü gerekirse **dur**, CT'ye (XMC-001).

## 3. Ölçüm ve teslim

- SupplyChain takımı filtresiz (taban + son), mimari takım, Web xUnit + vitest (ekran ve resx dokunulduğu için); her SG-S sabotajı ayrık worktree'de,
  geri alma LF sha256 önce = sonra. Teslim raporu WP-0184-DL3 §5 sırasıyla; ek olarak C-1'e bağlı satırlar "kod + test hazır, kabul C-1'i bekler" diye ayrı.

## 4. DL-3'ler ve G-1 (Demand v2 dondurulması) — DL-4'ü bekletmez

**Durum (ölçüldü):** MOD-0190 DL-3, MOD-0192 DL-3 ve (JJ-5 ile birlikte yayına çıktığı için) MOD-0192 DL-4 **G-1**'e bağlıdır. Bugün
`services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml` satır 4 `version: 2.0.0-draft.1`, satır 10 `x-status: DRAFT`
(`origin/main` @ `84b0713e4`); alan adı kararları sözleşmeyi bilerek **dondurmadı** (`mod0188-demand-v2-field-names-owner-decisions-01.md:67`).
MOD-0190 §22 G-1 zinciri: **MOD-0188 r4 onayı → MOD-0188 DL-3 yeşil → merkezi dondurma kararı (G-1) → gerçek okuyucu (G-5) → DL-3'ler.**
MOD-0188 DL-3 LL-4'te üçüncü sıradadır; karar 5-8 CCC-26…CCC-29 ile alındı (`…-2026-12-07-01.md`).

**Soru (G-1, S-4):** Demand v2'yi kim dondurur? CT önerisi: MOD-0188 DL-3 kabul edilince CT dondurma adımını yazar, Beste sahip olarak "dondur" der.
DL-4'ü **bekletmez**.

## 5. Kod sırası önerisi ve açık sorular

**CT önerisi (S-1, tek öneri; karar Beste'nin):** CCC-30'un "devam" listesindeki üç kod işi için sıra:

1. **MOD-0191 küçük işler** (CCC-7: `MongoPolicyMutationStore.cs:107` saat soyutlaması + Read testlerinin `%TEMP%\mod0191-mongo-*` kalıntısı).
2. **MOD-0190 DL-4** (bu WP).
3. **MOD-0187 BRD işi** (CCC-4 neden kodu + CCC-8 para birimi açılır listeleri).

Gerekçe:
- MOD-0191 küçük işleri kararla açık (CCC-7), kapısı yok, birkaç saatlik iş [Ç]; DL-4'ten önce koşmak kuyruğu boş bekletmez — DL-4'ün tek kalan
  teknik kapısı r9e onay satırıdır (K-1b), o belge işi bu sırada paralel yürür.
- DL-4'ün paketi onaylı (satır 151, UYGUN inceleme); r9e yalnız künye, ~0,5 gün + Ali'nin satırı. MOD-0187 BRD işinin ise bugün iş notu yok
  (`git ls-files | grep -iE "WP-0187|BRD"` → yalnız `WP-0187-PICK-01-claims-shipment-picker.md` ve platform `WP-BRD-TENANT-CRM-SETS-…`), tüketim yolu
  (MOD-0048-FU01 sağlayıcı, `ConsumableSets`) "ayrı iş notunda ölçülür" ve "gerekirse paket revizyonu" der (CCC-4) — yani hazır değildir.
  Ayrıca BRD işi Hasar Talepleri seçicisinden (WP-0187-PICK-01) sonra gelir (CCC-4: "seçici işinden ayrıdır, ardından gelir").
- DL-4 canlıya C-1 yayımından önce çıkamaz (Y-1). Kodun erken bitmesi C-1 belge işini de öne çeker [Ç]; BRD işi ise MVP-1 ekranındadır ve hat → main
  birleştirmesinin (CCC-18) arkasından gelmesi doğaldır [Ç].
- LL-4 listesindeki önceki kod işleri ve Hasar Talepleri seçicisi (CCC-2) bu üçlünün önünde kalır; öneri yalnız bu üçünün kendi arasındaki sıradır.

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | DL-4 kod sırası (K-3) | Beste | yukarıdaki sıra: MOD-0191 küçük işler → MOD-0190 DL-4 → MOD-0187 BRD |
| S-2 | CCC-2: S&OP ekranındaki plan / senaryo UUID kutuları "MOD-0190'ın sıradaki işine ek olarak girer". DL-4'ün içine mi, ayrı bir iş notuna mı? | Beste | **ayrı iş notu** (WP-0190-PICK-01), DL-4'ten hemen sonra, aynı kısa dal deseninde: DL-4 paket kapsamıyla onaylı (§27), seçici CCC-1 istisnasıyla paket dışıdır; karıştırılırsa onay kapsamı ve kanıt ayrımı bulanıklaşır [Ç] |
| S-3 | C-1'i kim yazar / onaylar? Sözleşme iki modülün (`x-owner` MOD-0190, MOD-0192); ikisinin sahibi de merkez | Beste | CT sözleşme adımını yazar, Beste iki modül adına onaylar; C-1 (1)-(3) DL-3 parçaları da aynı sürüme. DL-4 koduyla paralel başlar |
| S-4 | G-1: Demand v2'yi kim, ne zaman dondurur (§4) | Beste | MOD-0188 DL-3 kabulünden sonra CT adımı + Beste onayı |
| S-5 | K-1b: r9e (yalnız künye) + kısa bağımsız kontrol + Ali'nin yeni onay satırı | CT → Ali | **r9e** (§6). Elle, kapıyı atlayarak dağıtım önerilmez |
| S-6 | Y-2 (G7 listesi) Auth dosyasıdır; merkez yazar, Ali'ye bilgi — Ali'nin itirazı var mı? | Ali | bilgi |

**A-1 (CT kayıt notu):** satır 151 "paketin ilk onay satırı" der; `approvals.tsv` satır 125 (r6 `542c251e`, 2026-11-30) daha önce yazılmış. Son satır
151 olduğu için onay geçerlidir; not yalnız tarihçe hatasıdır, düzeltilmez (onay dosyası yalnız ekleme).

## 6. K-1b çözüm planı — r9e (yalnız künye; paket dosyası bu WP ile değiştirilmedi)

Desen: MOD-0023-FU05 r6d (`approvals.tsv:153`; commit `083480368` künye + inceleme kaydı). Fark: r6d gövdedeki tepe notunu da değiştirmişti;
r9e'de **gövde r9d ile bayt-eşit** kalır (yalnız künye satırları), böylece bağımsız kontrol tek komutla yapılır.

**Diff (künye, `origin/main` r9d → r9e; `revision` satırı kısaltıldı, sonu r9d metniyle aynen devam eder):**

```diff
@@ -10,2 +10 @@
-approval_status: pending
-revision: "r9d (2026-12-03) — yalnız r9c doğrulama incelemesinin (… r9d metninin devamı …)"
+revision: "r9e (2026-12-07) — yalnız künye: approval_status: pending alanı kaldırıldı (paket standardında yok; onayın kaynağı execution/approvals/approvals.tsv; scripts/ct_queue.py pack_approval_limit approved dışı her değerde dağıtımı durdurur — S-49 / MOD-0023-FU05 r6d emsali, approvals.tsv:153). Gövde r9d (60b2272e, approvals.tsv:151, inceleme 2026-12-03-60b2272e UYGUN) ile bayt-eşit; metin, kapsam, AC, dilim ve sabotaj değişmedi. r9e kısa bağımsız kontrol (CT-APR-02) + yeni onay satırı (CT-APR-01, HIGH, yazan ≠ onaylayan, onaylayan Ali / GMG-ERP) bekler. r9d (2026-12-03) — yalnız r9c doğrulama incelemesinin (… r9d metninin devamı …)"
```

`status: ready-for-dev` (satır 9) ve `status_note` (satır 12) değişmez.

**CT ölçümü (aday, 2026-12-07):** yukarıdaki metinle üretilen adayın LF sha256'sı
`4e1c29a69a30050dd2c60dfacb1e9c958aa3ec514a84f864e46173b4bb70585f`; ilk `---` kapanışından sonraki gövde r9d ile bayt-eşit (`True`);
`ct_queue.pack_approval_decision(<aday>, "dispatch")` → `('ok', None)`. Sha yalnız bu metin için geçerlidir; metinde tek karakter değişirse yeniden hesaplanır.

**Sha ve gövde eşitliği komutları (r9e commit'inden sonra, CT zincirinde):**

```bash
P=execution/domains/supply-chain-execution/module-packs/MOD-0190-sop-workflow-signoffs.md
git show HEAD:$P | tr -d '\r' | sha256sum                                    # yeni sha (onay satırına bu yazılır)
diff <(git show origin/main:$P | tr -d '\r' | sed '1,/^---$/d') \
     <(git show HEAD:$P        | tr -d '\r' | sed '1,/^---$/d') && echo "gövde bayt-eşit"   # künye kapanışından sonrası
git diff -U0 origin/main HEAD -- $P                                          # yalnız künye satırları görünmeli
PYTHONUTF8=1 python3 scripts/pack_approval.py check $P --ref HEAD           # S-49 uyarısı ve 'pending' durması olmamalı
```

Sonra: kısa bağımsız kontrol kaydı (`docs/records/reviews/MOD-0190/2026-12-07-<sha8>.md`, CT-APR-02) → `reviews.tsv` satırı → onay satırı
(CT-APR-01; HIGH, yazan `bestepullukcu-alt`, onaylayan Ali / `GMG-ERP`) → `main`'e PR (önce `origin/main` alınır; Ali merge commit ile birleştirir).

## 7. Ölçüm notu — onay aracı (2026-12-07 akşam)

`PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/supply-chain-execution/module-packs/MOD-0190-sop-workflow-signoffs.md --ref origin/main`,
CT zinciri worktree'si `wms-ct-01`, `origin/main` @ `84b0713e4`: **çıkış 0** — "sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-12-03"; risk HIGH (korunan yol + §14 / §27.3 değişti); inceleme gerekli, bu sürüm için 1 inceleme `claude UYGUN` (başka sürümlere 9, UYGUN DEĞİL 0); insan adımı: satırı ekleyen `bestepullukcu-alt`, birleştiren `gmg-erp` (`da1b9fe5229c`, PR #485). **S-49 uyarısı yok** (künye `status: ready-for-dev`). Not: `pack_approval.py` `approval_status` alanını okumaz; o alanı dağıtım kapısı (`ct_queue.py` `pack_approval_limit`) okur ve durur — K-1 KAPALI iken K-1b AÇIK olmasının nedeni budur.

## 8. Tahmini boyut

DL-4 kodu (arka uç + göç + ekran + iki ortak dokunuş) + 26 sabotaj + fail point testleri: **6-8 iş günü**. r9e (K-1b): ~0,5 gün + Ali'nin satırı.
C-1 sözleşme adımı (belge): ~1 gün + onay.
