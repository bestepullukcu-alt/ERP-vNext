# WP-0176-D28B — MOD-0176 Expiry / FEFO: kişiler adıyla (istisna olayları, sorumlu, açan / çözen / kapatan; kanıt dışa aktarma kaydı; Kanıt Paketi önizlemesi `policyChanges`) — FEFO-BUNDLE 1.5.0

Tarih: 2026-12-07 · Veren: merkez CT (Beste adına) · Durum: **TASLAK — başlama kapısı KAPALI** (G-1 paket onay satırı / kodlama yetkisi
K-1; G-2 karar kayıtları hatta değil; G-5 dal K-2). Kapsam ve kararlar hazır: sahip "Başla" dedi (EE-3).

> Bu belge kod, commit, push, PR ya da dağıtım izni değildir. Paket ile bu iş notu çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz,
> kendin çözme.

- **Kimlik:** WP-0176-D28B = düzeltme planının **D-28b** maddesi (D-28'in devamı). **Modül:** **MOD-0176** Expiry / FEFO Management
  (supply-chain-execution, kiracı modülü, 7 dil). Servis `Diten.InventoryService`, port **5067** (AGENTS.md §3; Expiry süreç içi) +
  `frontend/Diten.Web` (5001; Gateway 5000 üzerinden). Paketin ön bilgisi de 5067 yazar.
- **Sahip modül doğrulaması:** D-28 düzeltmesi (`e667db5c5`) yalnız MOD-0176 dosyalarına dokundu (`Features/Expiry/**`, `fefo.openapi.yaml`,
  Expiry testleri); karar kaydı "sözleşme sahibi MOD-0176, merkez" der (N-1). Paket ön bilgisi `owner: supply-chain-execution / mvp-1
  control-tower`. Bu iş de yalnız Expiry yüzeylerine dokunur → **MOD-0176** (doğrulandı).
- **Kimlik ön kontrolü:** `PYTHONUTF8=1 python3 -P .antigravity/scripts/verify_module_id.py . --check-id MOD-0176 --name "Expiry / FEFO Management"`
  → `OK  MOD-0176: proven against Blueprint/registry.`, çıkış 0 (2026-12-07, worktree `wms-ct-01`). Yeni kimlik açılmadı.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0176-expiry-fefo-management.md`, `status: ready-for-dev`
  ("WP-0176-P0 CT-ACCEPTED 2026-10-12"). LF sha256 ilk 16 hane `4cb9314e86dc9051` — `origin/main` `fa6b5d517` ve hat `ee02dfe11`'de **aynı**
  (`git show <ref>:… | tr -d '\r' | sha256sum`).
- **Paketteki dayanak:** §4.2 `ExpiryPolicyHistory … ChangedBy {userId, name}` (`:182`); §4.3 `OpenedBy` (`:198`), `AssigneeUserId` "set by
  İncele (take)" (`:200`), `ResolvedBy / ClosedBy` (`:203`); §4.7 `ExportedBy` (`:223`); §19.16 FIX-LIVE2 "0176 kişi adları A … merkezi denetim
  kuyruğu, `CorrelationId` + `ChangedBy` … Expiry varlıklarına alan EKLENMEDİ" (`:1117-1122`). Paket kişileri adla göstermeyi yalnız politika
  geçmişi için **alan olarak** yazar; öteki yüzeyler için ad bir **gösterim** gereğidir (N-2) → kapsam sorusu K-1'de.
- **Kararlar (sahip Beste):**
  - `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-01.md` (commit `528f10cba`): **N-1** FEFO-BUNDLE 1.4.0 `UserRef.name`
    onaylandı (D-28); **N-2** öteki Expiry yüzeyleri "**düzeltilir**, ayrı küçük iş D-28b (aynı kalıp)"; **N-3** ad yokken gösterim
    "Karantina D-KAR-1 biçimine hizalanır: 'Bilinmeyen kullanıcı', kimlik yalnız ipucunda (`expiry-ui.js`); D-28b içinde".
  - `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-08.md`: **EE-3** "FEFO-BUNDLE **1.5.0** (yalnız ekleme); hangi `UserRef`
    üyelerinin ad taşıdığı changelog'a yazılır. '**Başla**' bu kararla verildi (N-2, N-3 kapsamı)."
  - İki kayıt da "Bu kayıt kod izni değildir" der; ikisi de bugün **yalnız CT zincirinde** (bu worktree); `origin/main` ve hat `ee02dfe11`'de
    **yok** (`git cat-file -e` → yok) → G-2.
- **Emsal:** D-28 `e667db5c5` (hatta; main'de yok): `ExpiryUserRefDto(string UserId, string? Name = null)` (`ExpiryModels.cs:10`),
  `Services/ExpiryPolicyPeople.cs` (merkezi denetim kuyruğu `IAuditActorNames`, korelasyon + kullanıcı + şirket; yanıt başına **tek** kuyruk
  okuması), `ExpiryPolicyNameTests.cs` (3 test + sabotaj A/B/C), sözleşme 1.3.0 → 1.4.0 ve `fefo-v1.3.0.openapi.yaml` fikstürü.
- **Ölçüm tabanı:** hat `ee02dfe11` (`C:/Users/Ali/erp-vnext-wt-line-1204`), `origin/main` `fa6b5d517` (hattın atası; hat 226 commit önde).
  Kaynaklar `git show` / `git grep`; build, test, canlı ölçüm **koşulmadı**. Satır numaraları `ee02dfe11`'dendir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

| # | Kapı | Bugün (ölçüm 2026-12-07) | Kim |
|---|---|---|---|
| G-1 | **Paket onaylı / kodlama yetkisi** | **KAPALI.** `execution/approvals/approvals.tsv`'de `MOD-0176-expiry-fefo-management.md` için **satır yok** (`origin/main` ve `ee02dfe11`; `grep -n MOD-0176` → 0). Paket `approvals.tsv` öncesi dönemde `ready-for-dev` oldu. EE-3 "Başla" işin **açılmasıdır**; kayıt "kod izni değildir" der. WP-0175-Q5-03 **BBB-7** emsali: sahip "karar kaydı + iş notu yeter (bilinçli istisna, `pack_approval.py` kırmızı kalır)" diyebilir → **K-1** | Beste (yetki); onay satırı istenirse Ali (yazan ≠ onaylayan) |
| G-2 | **Karar kayıtları hatta** | **KAPALI.** `ct-owner-decisions-2026-12-02-01.md` ve `-08.md` yalnız CT zincirinde. Kod hatta yazılacağı için iki kayıt hatta (ya da main'de) olmalı | CT (kayıtları hatta birleştirir) |
| G-3 | **Sözleşme sürümü** | 1.4.0 hatta FROZEN (`fefo.openapi.yaml:12-13`, changelog `:23`); main'de 1.3.0. Bu iş **1.5.0** (yalnız ekleme) yazar — EE-3 onaylı. Sözleşme sahibi MOD-0176 (merkez) → bu iş sözleşme dosyasına dokunabilir. 1.4.0 fikstürü eklenir | — |
| G-4 | **Ad kaynağı gerçekten yazılıyor** | **Kodda karşılandı:** Expiry komutlarının hepsi merkezi denetim bildirir (`Commands/ExpiryCommands.cs:13-94` `ICentralAuditDeclaration`: Open, Take, Comment, PrepareResolution, Resolve, Close; `ExpiryEvidenceCommands.cs:12-23` Export). Olay satırı `FefoExceptionEvent.CorrelationId` taşır (`Domain/Expiry/Entities/ExpiryEntities.cs:215`); denetim satırı `ExpiryAuditRecord.CorrelationId` (`:241`). **Ölçülmedi:** olay satırındaki korelasyon kimliğinin kuyruk satırınınkiyle aynı olduğu (D-28'de politika geçmişi için testle kanıtlandı) → AC-1…AC-4 testle sabitler | geliştirici |
| G-5 | **Dal ve çalışma yeri** | Yazılı karar yok. Öneri: tek çalışma dalı, MVP-1 hattı `feature/sce/mod-0173-inventory-ledger-valuation` (D-28 de hatta); derleme / test / sabotaj **ayrık worktree**'de → **K-2** | Beste |
| G-6 | **Aynı dosyada açık iş** | İş başında `git log -1 --format=%h -- <§3 dosyaları>` ve `git grep -n "ExpiryPolicyPeople\|expiry-ui.js" -- execution/domains/supply-chain-execution/work-packs` ölçülür. Bilinen: `ExpiryQuarantineTypeExemptionTests` `QuarantineApplyEngine` satırını sabitler — bu iş o dosyaya **dokunmaz** | CT |

**Kapı durumu: KAPALI.** Açılması için G-1 (K-1), G-2 ve G-5 (K-2) gerekir.

## 1. Belirti ve kök neden (kod okuması, `ee02dfe11`)

- Servis kişi alanlarını yalnız kimlikle döner: `ExpiryUserRefDto` `Name` yalnız politika okumalarında dolar (`ExpiryModels.cs:8-10`, D-28).
  Kimlikle dönen üyeler: `ExceptionRef.Assignee` (`:59`), `PendingResolution.SetBy` (`:75`), `ExceptionEvent.Actor` (`:80`),
  `ExceptionDetail.Assignee / OpenedBy / ResolvedBy / ClosedBy` (`:104-115`), `EvidenceExport.ExportedBy` (`ExpiryEvidenceModels.cs:26`),
  `EvidencePreview.PolicyChanges[].ChangedBy` (`:15`, adsız `ExpiryMapping.History`).
- Web adı okuyanın token'ıyla AuthService `display-label`'dan çözer (`frontend/Diten.Web/Controllers/ExpiryController.cs:477-487`
  `PeopleAsync` → `QuarantinePeople`); bu `auth.users.lookup` ister, Expiry rolleri almaz → 403 → ad yok. Çağrı yerleri `:298` (istisna
  listesi), `:317` (istisna ayrıntısı), `:333` (politika), `:397` (önizleme `policyChanges`), `:410` (dışa aktarma kaydı).
  `QuarantinePeople.Fill` servis adını korur (`Models/Quarantine/QuarantinePeople.cs:66-77`: "a service name wins").
- Gösterim: `wwwroot/assets/js/Expiry/expiry-ui.js:127-128` `person` = ad, yoksa "`<kısa kimlik>` · bilinmeyen kullanıcı". Karantina D-KAR-1
  (`Quarantine/quarantine-ui.js:258-266`, ortak `Inventory/StockMovements/people.js`): ad, yoksa "Bilinmeyen kullanıcı", kimlik **yalnız
  ipucunda** (`title`). Çağrı yerleri: `exception-detail.js:36,37,75,89,105`, `exceptions.js:102`, `policy.js:33,61`, `evidence.js:73,99`.
- Kanıt dosyaları (CSV / PDF) zaten adlı (FIX-LIVE2, `ExpiryEvidenceModels.cs` `PolicyChangedByNames`, `SignerName`); **değişmez**.

## 2. Kapsam

### 2.1 Servis (FEFO-BUNDLE 1.5.0, yalnız ekleme)

`UserRef.name` (1.4.0'da var) şu üyelerde de doldurulur — kural D-28'in aynısı: **merkezi denetim kuyruğunun o işlem anında kaydettiği ad**,
anahtar (korelasyon kimliği, kullanıcı kimliği), **yalnız bu şirket** (`IAuditActorNames.NamesAsync(keys, LegalEntityId)`); kayıt yoksa alan
**gönderilmez**; hiçbir zaman kimlik ya da canlı dizin etiketi değil; okuyanın AuthService anahtarı gerekmez; **yanıt başına tek kuyruk okuması**.

| Üye | İşlem(ler) | Adın anahtarı |
|---|---|---|
| `events[].actor` | getException | olayın `CorrelationId` + `ActorUserId` (sistem olayı: actor yok, değişmez) |
| `openedBy` | getException | `Opened` olayı |
| `assignee` | listExceptions, getException, previewEvidence `exceptions` / `fefoBypasses` | **son** `Taken` olayı, aktörü `AssigneeUserId` ile aynı (sorumlu yalnız "İncele" ile, kişinin kendisi olur — `ExceptionCommandHandlers.cs:265`) |
| `resolvedBy` | getException | `Resolved` olayı |
| `closedBy` | getException | `Closed` ya da `Cancelled` olayı |
| `pendingResolution.setBy` | getException | `expiry.exception.resolution-prepared` denetim satırı (`ExpiryAuditRecord`, konu = vaka, kullanıcı = `SetBy`) — **K-3** |
| `exportedBy` | listEvidenceExports, createEvidenceExport yanıtı | `expiry.evidence.exported` denetim satırı (konu = dışa aktarma kimliği) |
| `policyChanges[].changedBy` | previewEvidence | `ExpiryPolicyPeople.NamesAsync` (D-28; politika geçmişi satırının korelasyonu) |

- Eşleşme bir **başka kullanıcının** ya da **başka işlemin** satırından ad almaz (D-28 "no borrowing across saves" kuralı).
- Liste okumalarında (listExceptions, listEvidenceExports, previewEvidence) sayfanın bütün anahtarları **tek** olay / denetim okuması ve **tek**
  kuyruk okumasıyla toplanır (sayfa başına N+1 yok); `ExpiryReadPerformanceTests` yeşil kalır.
- Varlıklara **alan eklenmez** (FIX-LIVE2 kuralı); veri göçü yok; eski kayıtlar da okunurken adlanır (kuyrukta ad varsa).
- Sözleşme: `fefo.openapi.yaml` `version: 1.5.0`, changelog satırı: hangi `UserRef` üyelerinin ad taşıdığı (yukarıdaki tablo, EE-3) ve "No
  existing path, parameter, property, type, required list, status code or enum value changed." `UserRef` şeması **değişmez** (1.4.0'da `name`
  var); yalnız açıklaması 1.5.0 üyelerini anar. 1.4.0 fikstür olarak saklanır (`Contract/Fixtures/fefo-v1.4.0.openapi.yaml`); 1.4.0 adımı
  fikstürden fikstüre, 1.5.0 1.4.0'a karşı ölçülür (D-28 deseni).

### 2.2 Web (N-3)

- `expiry-ui.js` `person` D-KAR-1'e hizalanır: ortak `people.js` kuralı (kopya yok) — ad, yoksa "Bilinmeyen kullanıcı"; kimlik **metin olarak
  hiç** gösterilmez, adsız kişinin `title` ipucunda durur. `personHtml` eklenir; §1'deki çağrı yerleri `esc(ui.person(…))` yerine
  `ui.personHtml(…)` kullanır. `people.js` Expiry sayfalarına eklenir (emsal `Views/Quarantine/_QuarantineL10n.cshtml:13-14`).
- `Expiry.Common.UnknownUser` değeri cümle başı büyük harfe geçer (tr bugün "bilinmeyen kullanıcı", `Expiry.tr.resx:151`) — **7 dil**
  (`Resources/Views/Expiry/Expiry.{en,tr,fr,es,zh,ar,ru}.resx`). Yeni anahtar yok.
- `ExpiryController.PeopleAsync` **kalır** (servis adı yoksa ve okuyanda `auth.users.lookup` varsa yedek yol); değişmez.

### 2.3 Değişmeyenler (bağlayıcı)

- Kanıt dosyası üretimi (CSV / PDF), `ExpiryEvidenceText_*` resx, imza (MOD-0022) yolu, politika okumaları (D-28), `QuarantinePeople`,
  `people.js` (yalnız kullanılır), Karantina / Recall dosyaları, `QuarantineApplyEngine.cs`.
- İzin anahtarları, manifest, `ocelot.json`, `gateway/**`, `.antigravity/**`, `_Layout.cshtml`, paket dosyaları, `execution/approvals/**`.

## 3. İzinli ve yasaklı dosyalar

Önek `S = services/Diten.InventoryService/src/Diten.InventoryService.`, `T = services/Diten.InventoryService/tests/Diten.InventoryService.Tests`,
`W = frontend/Diten.Web`.

| # | Dosya | Değişiklik |
|---|---|---|
| A1 | `S.Application/Features/Expiry/Services/ExpiryPolicyPeople.cs` (ya da yeni `ExpiryCasePeople.cs` aynı klasörde) | Vaka / olay / dışa aktarma adlandırması (2.1) |
| A2 | `S.Application/Features/Expiry/Handlers/ExceptionQueryHandlers.cs` | listExceptions, getException adları |
| A3 | `S.Application/Features/Expiry/Handlers/EvidenceHandlers.cs` | previewEvidence (`policyChanges`, vaka `assignee`), listEvidenceExports, createEvidenceExport yanıtı |
| A4 | `S.Application/Features/Expiry/Handlers/ExceptionCommandHandlers.cs` | **Yalnız** komut yanıtının (`ExceptionDetail`) aynı adlandırmadan geçmesi gerekiyorsa; gerekmiyorsa dokunulmaz |
| A5 | `S.Domain/Expiry/Repositories/IExpiryRepository.cs`, `S.Persistence/Expiry/ExpiryRepository.cs` | Sayfa için toplu olay / denetim satırı okuması (yalnız okuma, `TenantId` + `LegalEntityId` + `IsDeleted = false` kapsamı zorunlu) |
| A6 | `S.Api/Expiry/ExpiryServiceCollectionExtensions.cs` | Yeni servis kaydı (varsa) |
| C1 | `docs/analysis/contracts/fefo.openapi.yaml` | 1.4.0 → 1.5.0 (2.1) |
| C2 | `T/Contract/Fixtures/fefo-v1.4.0.openapi.yaml` (yeni) | 1.4.0 baytları |
| W1 | `W/wwwroot/assets/js/Expiry/expiry-ui.js`, `exception-detail.js`, `exceptions.js`, `policy.js`, `evidence.js` | 2.2 |
| W2 | `W/Views/Expiry/_ExpiryL10n.cshtml` (ya da Expiry sayfalarının ortak betik kısmı) | `people.js` |
| W3 | `W/Resources/Views/Expiry/Expiry.{en,tr,fr,es,zh,ar,ru}.resx` | `Expiry.Common.UnknownUser` değeri |
| T1 | `T/Expiry/ExpiryCasePeopleNameTests.cs` (yeni; emsal `ExpiryPolicyNameTests.cs`) | AC-1…AC-6 |
| T2 | Sürüm sabitleyen mevcut testler (`ExpiryRulesAndShapeTests.cs`, `FefoRecalledContractTests.cs`, `ExpiryF4ContractTests.cs`, `ExpiryF5ContractTests.cs` — hangisi 1.4.0'ı sabitliyorsa) | Sürüm 1.5.0 + 1.4.0 fikstür adımı |
| T3 | `frontend/Diten.Web.Tests/JavaScript/Node/expiry-people.test.mjs` (yeni; emsal `quarantine-people.test.mjs`) | AC-7 |

**Yasak (dokunmadan dur, CT'ye yaz):** `QuarantineApplyEngine.cs` ve Karantina / Recall dosyaları; `Inventory/StockMovements/people.js`;
`Models/Quarantine/QuarantinePeople.cs`; `ExpiryController.cs` (Web proxy değişmez — gerekirse sor); öteki sözleşmeler ve fikstürleri;
`QuarantinePermissions` / Expiry izin anahtarları ve manifest; AuthService; `gateway/**`, `ocelot.json`; `.antigravity/**`; paket dosyaları;
`execution/approvals/**`.

## 4. Kabul ölçütleri

Gerçek host + gerçek Mongo (Inventory takımının kendi replica set'i). Okuyan kullanıcı yalnız ilgili Expiry okuma anahtarına sahiptir
(`auth.users.lookup` **yok**).

- **AC-1 (olaylar ve açan / çözen / kapatan):** A kullanıcısı vakayı açar, B "İncele" der, B yorum yazar, B çözer (imzalı), A kapatır (ya da
  iptal). getException: `openedBy.name` = A'nın o andaki adı, `assignee.name` = B, `events[*].actor.name` her olayın kendi aktörünün adı,
  `resolvedBy.name` = B, `closedBy.name` = A. Sistem olayı (`SlaBreached`) aktörsüz kalır.
- **AC-2 (ödünç ad yok):** aynı korelasyonda başka kullanıcının kuyruk satırı ya da aynı kullanıcının başka işlemi ad vermez; kuyrukta kayıt
  yoksa `name` **yok** (alan gönderilmez, boş dize değil).
- **AC-3 (şirket sınırı):** aynı kiracının başka şirketine ait kuyruk satırı ad vermez; başka kiracının satırı hiç okunmaz.
- **AC-4 (dışa aktarma kaydı):** createEvidenceExport sonrası listEvidenceExports → `exportedBy.name` = dışa aktaranın adı.
- **AC-5 (önizleme):** previewEvidence `policyChanges[*].changedBy.name` (D-28 kuralı) ve vaka satırlarında `assignee.name` dolu.
- **AC-6 (liste ve tek okuma):** listExceptions sayfasında her `assignee.name` doğru; sayfa başına kuyruk okuması **1** (sayaç ya da sahte
  `IAuditActorNames` ile ölçülür); `ExpiryReadPerformanceTests` yeşil.
- **AC-7 (Web gösterimi, N-3):** adsız kişi için metin "Bilinmeyen kullanıcı" (7 dil), kimliğin ilk 8 hanesi metinde **yok**, `title`'da tam
  kimlik var; adlı kişi adıyla görünür (Node testi `quarantine-people.test.mjs` deseni).
- **AC-8 (sözleşme):** `fefo.openapi.yaml` 1.5.0; 1.4.0 → 1.5.0 farkı yalnız ekleme (açıklama + changelog); 1.4.0 fikstürü bayt bayt hattaki
  1.4.0; mevcut sözleşme testleri yeşil.
- **AC-9 (gerileme):** Inventory **tam** takımı (süzgeçsiz) + mimari testler + `frontend/Diten.Web.Tests`: iş başına göre yeni kırmızı yok;
  atlanan Mongo testi yok; resx parite bekçisi yeşil.
- **AC-10 (canlı, CT):** GMG'de bir istisna vakası ve bir dışa aktarma üzerinden: Ayrıntı, liste, Kanıt Paketi sayfaları kişileri adla gösterir;
  yalnız Expiry rolü olan kullanıcıyla.

## 5. Sabotaj listesi (üretim kodunda tek değişiklik → kırmızı → bayt-eşit geri al → yeşil)

| S | Geçici değişiklik | Kırmızıya dönmesi gereken |
|---|---|---|
| S1 | Ad anahtarından kullanıcı kimliği çıkarılır (yalnız korelasyonla eşleşir) | AC-2 |
| S2 | `NamesAsync(keys)` şirketsiz sürüm çağrılır | AC-3 |
| S3 | `assignee` için "son `Taken`" yerine ilk olay kullanılır | AC-1 (vaka iki kez alındığında) |
| S4 | Liste okumasında satır başına ayrı kuyruk okuması | AC-6 sayaç |
| S5 | Adsız kişide boş dize gönderilir | AC-2 (alan yok beklenir) |
| S6 | `expiry-ui.js` eski "kısa kimlik · …" biçimine döner | AC-7 |

"Sabotaj kanıtı olmayan guard, guard değildir": S1-S3 kırmızıya dönmezse iş **bitmemiştir**.

## 6. Test ortamı

- Ana checkout'ta derleme / test / sabotaj yok (Inventory 5067 oradan `dotnet watch` ile koşar). Ayrık worktree, LF:
  `git -c core.autocrlf=false worktree add --detach <yol> <taban>`.
- Inventory takımı kendi replica set'ini başlatır; `INVENTORY_TEST_MONGO` boş; **27017 kullanılmaz**; aynı anda tek Inventory koşusu; Platform
  testleriyle paralel koşturma yok. Çıktı dosyaya, boru yok:
  `dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Diten.InventoryService.Tests.csproj -c Release > <kanıt>/inventory-suite.txt 2>&1`.
- Web: `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt>/web.txt 2>&1` + Node testleri (vitest / node --test,
  mevcut koşucu).
- İş başında ve sonunda aynı koşular; taban kırmızıları adıyla, aynı gün `origin/main`'de ölçülerek ayrılır. Kanıt klasörü
  `docs/records/audits/2026-12/wp-0176-d28b/`.

## 7. Kurallar

- **Git:** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; push / PR / merge yalnız açık onayla; yıkıcı git komutu yok.
- **Dil:** yeni anahtar yok; değişen değer 7 dilde (kiracı modülü). API hata kodu eklenmez.
- **Kayıt kodu (RCS-001):** yeni kayıt türü yok.
- **Denetim (AUD-001):** okuma işi; denetim satırı yazmaz.
- **XMC-001:** Karantina, Recall, AuthService, Web ortak `people.js` / `QuarantinePeople` değişikliği gerekirse dur ve sor.
- **Port:** yalnız §3 tablosu (Inventory 5067, Gateway 5000, Web 5001).

## 8. Açık sorular

| # | Soru | Sahip | CT önerisi | Durum |
|---|---|---|---|---|
| K-1 | **Kodlama yetkisi:** MOD-0176 paketinin onay satırı yok; "Başla" (EE-3) işi açtı ama karar kaydı "kod izni değildir" diyor. Karantina işinde olduğu gibi (BBB-7) "karar kaydı + bu iş notu yeter" diyelim mi, yoksa paket için onay satırı mı isteyelim? | Beste (yetki); satır istenirse Ali | Karar kaydı + bu iş notu yeter (BBB-7 emsali, bilinçli istisna; `pack_approval.py` kırmızı kalır, PR'da açıklanır). Kapsam paketin §4.2 / §4.3 / §4.7 kişi alanlarının gösterimidir; yeni alan yok | açık |
| K-2 | Hangi dalda yazılır? | Beste | Tek çalışma dalı (MVP-1 hattı; D-28 de orada), ayrık worktree'de derleme / test | açık |
| K-3 | Hazırlanan karar (imza bekleyen) "kim hazırladı" (`setBy`) da adla görünsün mü? N-2 listesinde açıkça yok | Beste | Evet — aynı ekranda, aynı kural; denetim satırından okunur, alan eklenmez | açık |
| K-4 | Kimlik yalnız ipucunda: tam kimlik mi, ilk 8 hane mi? | merkez CT | Tam kimlik (Karantina D-KAR-1 ile aynı) | **CT kararı** — öneri kabul |
| K-5 | Web yedek yolu (`PeopleAsync`, AuthService `display-label`) kalsın mı? | merkez CT | Kalsın: servis adı her zaman kazanır; kuyrukta kaydı olmayan eski işlemlerde `auth.users.lookup`'u olan kullanıcıya ad gösterir. Kaldırmak ayrı karar | **CT kararı** — öneri kabul |

## 9. Ölçüm kaydı ve boyut

- `verify_module_id.py --check-id MOD-0176 --name "Expiry / FEFO Management"` → OK, çıkış 0.
- `approvals.tsv` (`origin/main`, `ee02dfe11`): MOD-0176 satırı yok.
- `git merge-base --is-ancestor e667db5c5 ee02dfe11` → evet; `… origin/main` → hayır (D-28 yalnız hatta).
- `fefo.openapi.yaml`: main 1.3.0, hat 1.4.0, CT zinciri 1.3.0.
- İki karar kaydı (`-01`, `-08`): yalnız CT zinciri.

**Tahmini boyut: küçük-orta (S/M).** Üretim kodu ~150-220 satır (adlandırma servisi, üç handler, toplu okuma), sözleşme + fikstür, Web ~40 satır
+ 7 resx değeri; testler ~300-400 satır. ~1,5-2 geliştirici günü + iki tam Inventory koşusu + Web takımı + sabotajlar; CT canlı turu ~1 saat.

## 10. Teslim raporu

1. G-1…G-6 ölçümleri, dilim başı HEAD, ayrık worktree yolu, LF kanıtı.
2. Commit listesi (`fix(expiry): D-28b … — FEFO-BUNDLE 1.5.0`).
3. Inventory, mimari ve Web sayıları (önce / sonra; kırmızılar adıyla; atlanan 0).
4. AC-1…AC-9 test adı + sonuç; AC-10 "canlı turda".
5. S1…S6 çıktıları.
6. `git diff --name-only` (yalnız §3 tablosu).
7. Açık noktalar ve CT'ye sorular.
