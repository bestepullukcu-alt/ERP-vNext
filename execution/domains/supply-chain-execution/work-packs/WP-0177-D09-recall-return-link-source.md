# WP-0177-D09 — MOD-0177 Recall: iade kaydına (MOD-0186) doğrudan bağ ve doğru kaynak etiketi (KR-H) — RECALL 1.12.0

Tarih: 2026-12-07 · Veren: merkez CT (Beste adına) · Durum: **TASLAK — başlama kapısı KAPALI** (G-1 paket onay satırı / kodlama yetkisi
K-1; **G-3 sıra kapısı: RECALL 1.11.0 (MOD-0177-FU01 DL-3) hatta değil**; G-2 karar kaydı hatta değil; G-5 dal K-2).

> Bu belge kod, commit, push, PR ya da dağıtım izni değildir. Paket ile bu iş notu çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz,
> kendin çözme.

- **Kimlik:** WP-0177-D09 = düzeltme planının **D-09** maddesi (K-061): "Geri çağırmada iade kaydına (MOD-0186) doğrudan bağ ve doğru kaynak
  etiketi (KR-H) — MOD-0177 küçük iş paketi — küçük / düşük" (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:38`;
  dosya `origin/main` ve hatta var).
- **Modül:** **MOD-0177** Recall Readiness (supply-chain-execution, kiracı modülü, 7 dil). Servis `Diten.InventoryService`, port **5067**
  (AGENTS.md §3; Recall süreç içi) + `frontend/Diten.Web` (5001; Gateway 5000 üzerinden). MOD-0186 (Reverse Logistics, `Diten.SupplyChainService`)
  yalnız **okunan / bağlanan** taraftır; dosyalarına dokunulmaz (XMC-001).
- **Kimlik ön kontrolü:** `PYTHONUTF8=1 python3 -P .antigravity/scripts/verify_module_id.py . --check-id MOD-0177 --name "Recall Readiness"` →
  `OK  MOD-0177: proven against Blueprint/registry.`, çıkış 0 (2026-12-07, worktree `wms-ct-01`). Yeni kimlik açılmadı; FU değil (aşağı).
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0177-recall-readiness.md`, `status: ready-for-dev` ("WP-0177-P0
  CT-ACCEPTED 2026-10-13"). LF sha256 ilk 16 hane `e8808a54604e4ec3` — `origin/main` `fa6b5d517` ve hat `ee02dfe11`'de **aynı**.
- **Paketteki dayanak (KR-H):** §19.1 `:1097` "Recall return: from MOD-0186 (MVP-6) once connected; in MVP-1 also manual `CUSTOMER_RETURN`";
  §8.6 `:618-631` iki yol: elle `CUSTOMER_RETURN` ve "**MOD-0186 path** … posts `CUSTOMER_RETURN`; 0177 links it automatically by the
  reference (or by candidate list as above)"; varlık `RecallReturnLink` "MOD-0186 return or manual `CUSTOMER_RETURN` transaction ↔ case"
  (`:172`); denetim `recall.return.linked` "transaction, quantity, **source**" (`:807`). Yani iki kaynağın **ayrı etiketlenmesi** paketin
  kendi kuralıdır → bu iş bir **hata düzeltmesidir**, FU gerekmez. Otomatik bağlama ("by the reference", RECALL nedeni §8.11.4) **kapsam dışı**.
- **Karar (sahip Beste):** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-08.md` **EE-4**: "Yeni alan, **RECALL 1.12.0**
  (`returnId` ve kaynak alanları, yalnız ekleme; **1.11.0 MOD-0177-FU01 DL-3'e ayrılı kalır**); eski yanlış etiketli bağlar **okuma anında
  düzelir, veri göçü yok**." Kayıt "kod izni değildir" der ve bugün **yalnız CT zincirinde** (`origin/main`, `ee02dfe11`'de yok) → G-2.
- **Ölçüm tabanı:** hat `ee02dfe11` (`C:/Users/Ali/erp-vnext-wt-line-1204`), `origin/main` `fa6b5d517` (hattın atası). Kaynaklar `git show` /
  `git grep`; build, test, canlı ölçüm **koşulmadı**. Satır numaraları `ee02dfe11`'dendir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

| # | Kapı | Bugün (ölçüm 2026-12-07) | Kim |
|---|---|---|---|
| G-1 | **Paket onaylı / kodlama yetkisi** | **KAPALI.** `execution/approvals/approvals.tsv`'de `MOD-0177-recall-readiness.md` için **satır yok** (yalnız `MOD-0177-FU01-…` satırları 66, 91, 115; `115` = FU01 r10 `6181b276…`, bugünkü FU01 baytlarıyla aynı). Ana paket `approvals.tsv` öncesi `ready-for-dev`. EE-4 işin yolunu seçer, "kod izni değildir". BBB-7 emsali → **K-1** | Beste (yetki); onay satırı istenirse Ali (yazan ≠ onaylayan) |
| G-2 | **Karar kaydı hatta** | **KAPALI.** `ct-owner-decisions-2026-12-02-08.md` yalnız CT zincirinde | CT |
| G-3 | **Sıra: RECALL 1.11.0 önce** | **KAPALI.** `recall.openapi.yaml` `origin/main` ve hatta **1.10.0** (`:14`). 1.11.0 MOD-0177-FU01 **DL-3**'e ayrılı (EE-4; paket FU01 r10 §8.11 "RECALL 1.10.0 → 1.11.0"; WP `WP-0177-FU01-DL3-read-reason.md` **draft**, kod yok: `git grep CustomerSourceReason` → hat ve main'de 0). Bu iş 1.12.0'ı **ancak 1.11.0 hatta birleştikten sonra** yazar; 1.11.0 fikstürü o işten gelir. Sıra değişirse (D-09 önce) EE-4 yeniden karar ister → **K-3** | CT (sıra), Beste (K-3) |
| G-4 | **Okunacak alanlar var** | **Karşılandı (kod okuması).** Defter hareketi `InventoryTransaction.SourceModule` / `SourceType` / `SourceDocumentId` taşır (`Domain/Entities/InventoryTransaction.cs:56-58`). MOD-0186 teslim alma hareketi `sourceModule = "MOD-0186"`, `sourceType = "CUSTOMER_RETURN"`, `sourceDocumentId = returnId` yazar (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Returns/Receipt/CustomerReturnMovementMapper.cs:15-47`, `:39`). Recall'ın defter okuması bugün `SourceDocumentId`'yi alır, **`SourceModule`'ü almaz** (`Application/Features/Recall/Ports/IRecallLedgerReader.cs:10-23`, `Persistence/Recall/RecallLedgerReads.cs:62`) | — |
| G-5 | **Dal ve çalışma yeri** | Yazılı karar yok. Öneri: tek çalışma dalı, MVP-1 hattı; derleme / test / sabotaj ayrık worktree'de → **K-2** | Beste |
| G-6 | **Aynı dosyada açık iş** | **Çakışma var:** MOD-0177-FU01 DL-3 aynı dosyalara dokunur (`recall.openapi.yaml`, Recall modelleri, `case-detail.js`, `Recall.*.resx`). G-3 sırası bunu çözer. İş başında `git log -1 --format=%h -- <§3 dosyaları>` yeniden ölçülür | CT |

**Kapı durumu: KAPALI.** Açılması için G-1 (K-1), G-2, G-3 (DL-3 hatta) ve G-5 (K-2) gerekir.

## 1. Belirti ve kök neden (kod okuması, `ee02dfe11`)

| Yer | Ne oluyor |
|---|---|
| `Application/Features/Recall/Handlers/R3Handlers.cs:445` (linkReturn) | Her bağ **sabit** `Source = RecallReturnSource.ManualCustomerReturn` ile yazılır; hareketin hangi modülden geldiğine bakılmaz |
| `Domain/Recall/Enums/RecallEnums.cs:116-117` | `Mod0186Return` değeri **tanımlı ama hiç yazılmıyor** |
| `R3Handlers.cs:359-362` (bağ eşlemesi) | Yanıt saklanan `l.Source`'u döner → MOD-0186 iadesinden gelen bağ ekranda "Müşteri iadesi (elle)" görünür (`Recall.tr.resx:284`) |
| `R3Handlers.cs:449-451` (denetim / olay `refs`) | `["source"] = link.Source` → denetim satırı da yanlış etiketi taşır (salt ekleme; değişmez, §2.3) |
| `docs/analysis/contracts/recall.openapi.yaml:1594-1608` `ReturnLink` | `source` enum `[Mod0186Return, ManualCustomerReturn]`; **iade kimliği yok**; `ReturnCandidate` (`:1609-1617`) kaynak bilgisi taşımaz |
| `frontend/Diten.Web/wwwroot/assets/js/Recall/case-detail.js:445-451` | Bağ satırı: hareket numarası (bağsız), kaynak rozeti, karantina kaydına bağ (D-28, RECALL 1.7.0). **İade kaydına bağ yok**; aday satırında kaynak yok |

Sonuç: kullanıcı geri çağırma vakasında bir müşteri iadesinin MOD-0186 iade kaydından mı yoksa elle girilmiş harekettan mı geldiğini
göremez ve iade kaydına geçemez.

## 2. Kapsam

### 2.1 Servis (RECALL 1.12.0, yalnız ekleme)

- **Defter okuması:** `RecallLedgerMovement`'e `SourceModule` (ve `SourceType`) eklenir; `RecallLedgerReads` doldurur (salt okuma, kapsam
  aynı: kiracı + şirket).
- **Tek kural (okuma anında):** bir bağın ya da adayın kaynağı, bağlı hareketin **bugünkü** defter kaydından türetilir:
  `SourceModule == "MOD-0186"` (ordinal) → `source = Mod0186Return`, `returnId = SourceDocumentId` (Guid olarak çözülürse `D` biçimi; çözülmezse
  `returnId` gönderilmez); aksi → `source = ManualCustomerReturn`, `returnId` yok. Saklanan `RecallReturnLink.Source` **okunmaz** (eski
  yanlış etiketli bağlar böylece düzelir — EE-4; veri göçü yok, varlık değişmez).
- **Yazma:** linkReturn yeni bağı aynı kuralla doğru `Source` ile yazar (saklanan değer artık doğru; okumada yine türetilir). Denetim / olay
  `refs["source"]` yeni bağlarda doğru değeri taşır.
- **Yeni alanlar (isteğe bağlı, yalnız ekleme):**
  - `ReturnLink`: `returnId` (uuid, yalnız MOD-0186), `sourceModule` (string), `sourceDocumentId` (string).
  - `ReturnCandidate`: `source` (aynı enum), `returnId`, `sourceModule`, `sourceDocumentId` — kullanıcı bağlamadan önce kaynağı görür.
- **Kanıt Paketi:** `5_returnsAndEffectiveness` bölümünün iade tablosu kaynak sütunu **taşımıyor** (`Features/Recall/Evidence/RecallEvidence.cs:329-330`:
  `transaction, customer, lot, quantity, unit, holds, date`) → bu işte **değişmez**. Kanıt dosyasına kaynak sütunu eklemek ayrı karar (K-7).
- **Sözleşme:** `recall.openapi.yaml` 1.11.0 → **1.12.0**; changelog: "additive (D-09, KR-H; owner decision EE-4): ReturnLink gains
  returnId / sourceModule / sourceDocumentId, ReturnCandidate gains source / returnId / sourceModule / sourceDocumentId; `source` is derived at
  read time from the ledger movement (MOD-0186 → Mod0186Return), so links stored with the wrong label read correctly; no data migration. No
  existing path, parameter, property, type, required list, status code or enum value changed." 1.11.0 fikstür olarak saklanır
  (`Contract/Fixtures/recall-v1.11.0.openapi.yaml`, DL-3 eklemediyse bu iş ekler).
- **MOD-0175 `listHoldsBySource` (hat `f60f16965`):** bu işte **kullanılmaz**. Bağın karantina kaydı zaten hareket kimliğinden bulunur
  (`holdId` / `holdNumber`, RECALL 1.7.0) ve Recall süreç içi okur. İade başına bütün karantina kayıtlarını listelemek ayrı bir istek olur
  (WP-0175-Q5-03 K-11 / BBB-10: "Recall ekranına bağlanması ayrı iş").

### 2.2 Web

- `case-detail.js` bağ satırı: `returnId` varsa hareket numarası ya da ayrı bir hücre **İade kaydına** bağ olur:
  `/SupplyChain/Returns/Details/{returnId}` (rota `frontend/Diten.Web/Controllers/SupplyChainReturnsController.cs:99`). Bağ **yalnız**
  okuyanda `supplychain.returns.read` varsa çizilir (`Models/SupplyChain/Returns/ReturnViewModels.cs:20`); yoksa düz metin (UAS-001: yetkisiz
  kullanıcıya gidemeyeceği sayfanın bağı verilmez). İzin bilgisi Recall sayfasının mevcut `ui.can` / eylem deseniyle taşınır (iş başında ölçülür).
- Aday satırına kaynak rozeti eklenir (mevcut `Recall.Ret.Source.*` anahtarları).
- Yeni metin: bağ ipucu / sütun başlığı gerekiyorsa **tek** anahtar (`Recall.Ret.OpenReturn` "İade kaydını aç"), **7 dil**
  (`Resources/Views/Recall/Recall.{en,tr,fr,es,zh,ar,ru}.resx` + `Views/Recall/Recall.cs` anahtar listesi) → K-5.

### 2.3 Değişmeyenler (bağlayıcı)

- Varlık `RecallReturnLink` alanları ve saklanan eski satırlar (göç yok); denetim / olay satırları (salt ekleme; eski satırlardaki
  `source` değeri yerinde kalır — geçmiş kayıt değiştirilmez).
- linkReturn'ün kabul kuralları (uygunluk, karantina, tek vaka, müşteri), hata kodları, izinler (`recall.returns.link`, `recall.cases.read`).
- MOD-0186 / SupplyChain kodu, SHIPMENT-BUNDLE, `listHoldsBySource`, QUARANTINE sözleşmesi, `QuarantineApplyEngine.cs`.
- MOD-0177-FU01 DL-3'ün getirdiği her şey (1.11.0); bu iş onun üstüne ekler.

## 3. İzinli ve yasaklı dosyalar

Önek `S = services/Diten.InventoryService/src/Diten.InventoryService.`, `T = services/Diten.InventoryService/tests/Diten.InventoryService.Tests`,
`W = frontend/Diten.Web`.

| # | Dosya | Değişiklik |
|---|---|---|
| A1 | `S.Application/Features/Recall/Ports/IRecallLedgerReader.cs` | `RecallLedgerMovement` + `SourceModule`, `SourceType` |
| A2 | `S.Persistence/Recall/RecallLedgerReads.cs` | İki alanı doldurur |
| A3 | `S.Application/Features/Recall/Handlers/R3Handlers.cs` | Okuma kuralı (bağ + aday), linkReturn doğru `Source` |
| A4 | `S.Application/Features/Recall/RecallModels.cs` | `RecallReturnLinkDto`, `RecallReturnCandidateDto` yeni isteğe bağlı üyeler |
| A6 | `S.Application/Features/Recall/Services/` altında küçük bir kural sınıfı (ör. `RecallReturnSourceRules.cs`) | Tek kural, tek yerde |
| C1 | `docs/analysis/contracts/recall.openapi.yaml` | 1.11.0 → 1.12.0 |
| C2 | `T/Contract/Fixtures/recall-v1.11.0.openapi.yaml` | Yalnız DL-3 eklemediyse |
| W1 | `W/wwwroot/assets/js/Recall/case-detail.js` | §2.2 |
| W2 | `W/Resources/Views/Recall/Recall.{7 dil}.resx`, `W/Views/Recall/Recall.cs` | Yalnız K-5 "yeni anahtar" derse |
| W3 | `W/Controllers/RecallController.cs` | Yalnız izin bilgisi bugünkü desenle sayfaya taşınamıyorsa (iş başında ölçülür; gerekirse CT'ye sor) |
| T1 | `T/Recall/RecallReturnSourceTests.cs` (yeni) | AC-1…AC-6 |
| T2 | Recall sözleşme sürümünü sabitleyen mevcut test(ler) | 1.12.0 + 1.11.0 fikstür adımı |
| T3 | `frontend/Diten.Web.Tests/` altında Recall Web testi (mevcut dosya ya da yeni Node testi) | AC-7 |

**Yasak (dokunmadan dur, CT'ye yaz):** `services/Diten.SupplyChainService/**`, `SupplyChainReturnsController.cs` ve MOD-0186 Web dosyaları;
`Domain/Recall/Entities/RecallEntities.cs` (varlık alanı eklenmez); Quarantine dosyaları ve `QuarantineController.cs`; öteki sözleşmeler;
izin anahtarları / manifest; `gateway/**`, `ocelot.json`; `.antigravity/**`; paket dosyaları; `execution/approvals/**`.

## 4. Kabul ölçütleri

Gerçek host + gerçek Mongo (Inventory takımının kendi replica set'i).

- **AC-1 (MOD-0186 iadesi):** fikstür: vaka kapsamında bir lot; onaydan sonra `sourceModule = MOD-0186`, `sourceDocumentId = R1` (Guid) taşıyan
  `CUSTOMER_RETURN` → `QUARANTINE`. getCaseReturns: aday `source = Mod0186Return`, `returnId = R1`; linkReturn → 201, yanıt ve sonraki
  getCaseReturns `links[0].source = Mod0186Return`, `returnId = R1`, `sourceModule = MOD-0186`.
- **AC-2 (elle iade):** 0173 formundan elle `CUSTOMER_RETURN` → `source = ManualCustomerReturn`, `returnId` **yok**.
- **AC-3 (eski bağ okuma anında düzelir):** depoya doğrudan `Source = ManualCustomerReturn` ile yazılmış, hareketi MOD-0186'dan gelen bir bağ
  (bugünkü hatalı durum) → getCaseReturns `source = Mod0186Return`, `returnId = R1`; depodaki satır **değişmemiş** (bayt / alan karşılaştırması).
- **AC-4 (Guid olmayan belge kimliği):** `sourceModule = MOD-0186`, `sourceDocumentId` Guid değil → `source = Mod0186Return`, `returnId` yok,
  `sourceDocumentId` aynen.
- **AC-5 (izolasyon):** başka şirketin / kiracının hareketi aday olarak görünmez (mevcut kural; yeni okuma kapsamı bozmaz).
- **AC-6 (Kanıt Paketi değişmez):** previewEvidence bölüm 5 iade tablosunun sütunları ve satırları iş öncesiyle aynı (`RecallEvidence*`
  testleri değişmeden yeşil).
- **AC-7 (Web):** `returnId`'li bağ satırında `supplychain.returns.read`'li kullanıcı için `/SupplyChain/Returns/Details/{returnId}` bağı var;
  izinsiz kullanıcıda bağ **yok**, metin var; aday satırında kaynak rozeti.
- **AC-8 (sözleşme):** `recall.openapi.yaml` 1.12.0; 1.11.0 → 1.12.0 yalnız ekleme; 1.11.0 fikstürü bayt bayt hattaki 1.11.0; sözleşme testleri
  yeşil.
- **AC-9 (gerileme):** Inventory **tam** takımı + mimari testler + `frontend/Diten.Web.Tests`: iş başına göre yeni kırmızı yok; atlanan Mongo
  testi yok; resx parite bekçisi yeşil (anahtar eklendiyse).
- **AC-10 (canlı, CT):** MOD-0186 DL-6 turundaki iade (`23d0dc4a-…`, ya da yeni bir RECALL vakası kapsamındaki iade) bir vakaya bağlanır;
  Geri dönüşler sekmesinde "İade lojistiği" rozeti ve iade kaydına bağ çalışır.

## 5. Sabotaj listesi (üretim kodunda tek değişiklik → kırmızı → bayt-eşit geri al → yeşil)

| S | Geçici değişiklik | Kırmızıya dönmesi gereken |
|---|---|---|
| S1 | Okumada saklanan `l.Source` kullanılır (türetme yok) | AC-3 |
| S2 | linkReturn yeniden sabit `ManualCustomerReturn` yazar | AC-1 (yazılan satır denetimi) |
| S3 | `SourceModule` karşılaştırması büyük/küçük harf duyarsız ya da `StartsWith` olur (ör. `MOD-0186X`) | kural testi (yakın değer satırı) |
| S4 | `returnId` Guid çözülmeden aynen konur | AC-4 |
| S5 | Web bağı izinden bağımsız çizilir | AC-7 izinsiz durum |

## 6. Test ortamı

- Ana checkout'ta derleme / test / sabotaj yok; ayrık worktree, LF (`git -c core.autocrlf=false worktree add --detach <yol> <taban>`).
- Inventory takımı kendi replica set'i; `INVENTORY_TEST_MONGO` boş; **27017 kullanılmaz**; aynı anda tek Inventory koşusu. Çıktı dosyaya, boru yok.
- İş başında ve sonunda aynı koşular; taban kırmızıları adıyla, aynı gün `origin/main`'de ölçülerek ayrılır. Kanıt klasörü
  `docs/records/audits/2026-12/wp-0177-d09/` (ay değişirse o ayın klasörü).

## 7. Kurallar

- **Git:** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; push / PR / merge yalnız açık onayla; yıkıcı git komutu yok.
- **Dil:** yeni metin varsa 7 dil; API hata kodu eklenmez.
- **Kiracı:** yeni okuma mevcut `TenantId` + `LegalEntityId` kapsamıyla; sabit kiracı yok.
- **XMC-001:** MOD-0186 / SupplyChain, Quarantine, Recall FU01 DL-3 dosyalarında beklenmeyen değişiklik gerekirse dur ve sor.
- **Port:** yalnız §3 tablosu (Inventory 5067, Gateway 5000, Web 5001).

## 8. Açık sorular

| # | Soru | Sahip | CT önerisi | Durum |
|---|---|---|---|---|
| K-1 | **Kodlama yetkisi:** geri çağırma ana paketinin (MOD-0177) onay satırı yok; EE-4 yolu seçti ama "kod izni değildir". Karantina işindeki gibi (BBB-7) "karar kaydı + bu iş notu yeter" mi, onay satırı mı? | Beste (yetki); satır istenirse Ali | Karar kaydı + bu iş notu yeter (BBB-7 emsali). Kapsam paketin KR-H kuralının düzeltmesidir; yeni davranış yok | açık |
| K-2 | Hangi dalda yazılır? | Beste | Tek çalışma dalı (MVP-1 hattı), ayrık worktree'de derleme / test | açık |
| K-3 | **Sıra:** bu iş sözleşmenin 1.12.0 sürümünü yazar; 1.11.0 müşteri kimliği işinin (FU01 DL-3) — o iş henüz başlamadı. DL-3'ü mü bekleyelim, yoksa sırayı değiştirip bu işe 1.11.0'ı mı verelim? | Beste | **Bekleyelim** (EE-4 aynen). Bu iş küçük ve önceliği düşük (plan: "düşük"); DL-3 başlayınca arkasına sıralanır | açık |
| K-4 | Elle girilen müşteri iadesi de bir iade kaydına (MOD-0186) bağlanmalı mı? (ör. kullanıcı `returnReference`'a RMA numarası yazdıysa) | Beste | Hayır; bağ yalnız MOD-0186'nın kendi yazdığı hareketten gelir. Serbest metinden eşleştirme yanlış bağ üretebilir | açık |
| K-5 | İade kaydına bağ için yeni bir ekran metni ("İade kaydını aç") eklensin mi, yoksa hareket numarası bağ olsun mu? | merkez CT | Hareket numarası bağ olur, ipucu metni için tek yeni anahtar (7 dil) | açık |
| K-6 | İade numarası (RMA-…) da gösterilsin mi? Recall bugün MOD-0186'yı okumuyor; numara için SupplyChain'e okuma gerekir | Beste | Bu işte **hayır** (yeni servis bağımlılığı); bağın hedef sayfası numarayı gösterir. Gerekirse ayrı iş | açık |
| K-7 | Kanıt Paketi (PDF / CSV) iade tablosuna "kaynak" sütunu eklensin mi? Bugün yok | Beste | Bu işte hayır; ekran düzeltmesi yeter. İstenirse ayrı küçük iş (7 dil sütun başlığı) | açık |

## 9. Ölçüm kaydı ve boyut

- `verify_module_id.py --check-id MOD-0177 --name "Recall Readiness"` → OK, çıkış 0.
- `approvals.tsv` (`origin/main`, `ee02dfe11`): MOD-0177 ana paket satırı yok; FU01 satırı 115 (`6181b276…`) bugünkü FU01 baytlarıyla aynı.
- `recall.openapi.yaml`: main ve hat 1.10.0. `git grep CustomerSourceReason` (src): main 0, hat 0 → DL-3 kodu yok.
- `git grep -n "Mod0186Return\|ManualCustomerReturn" ee02dfe11 -- services/…/src` → yalnız `R3Handlers.cs:445` (sabit Manual) ve enum.
- EE-4 kaydı yalnız CT zincirinde.

**Tahmini boyut: küçük (S).** Üretim kodu ~60-100 satır (defter okuması, kural, iki DTO), sözleşme + fikstür, Web ~20-30 satır
(+ isteğe bağlı 7 resx); testler ~200-250 satır. ~1 geliştirici günü + iki tam Inventory koşusu + Web takımı + sabotajlar; CT canlı turu ~30 dk.
Başlangıç DL-3'ün hatta birleşmesine bağlıdır.

## 10. Teslim raporu

1. G-1…G-6 ölçümleri (1.11.0'ın hattaki commit'i dahil), dilim başı HEAD, ayrık worktree yolu, LF kanıtı.
2. Commit listesi (`fix(recall): D-09 … — RECALL 1.12.0`).
3. Inventory, mimari ve Web sayıları (önce / sonra; kırmızılar adıyla; atlanan 0).
4. AC-1…AC-9 test adı + sonuç; AC-10 "canlı turda".
5. S1…S5 çıktıları.
6. `git diff --name-only` (yalnız §3 tablosu).
7. Açık noktalar ve CT'ye sorular.
