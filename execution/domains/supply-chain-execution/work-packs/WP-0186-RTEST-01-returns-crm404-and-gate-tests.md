# WP-0186-RTEST-01 — MOD-0186 İadeler: CRM 404 testi + "müşteri ve konum okumaları birlikte en çok 4 eşzamanlı" kapı testi (yalnız test)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu
Durum: **hazır (ready-for-dev) — CT önerisi 2026-12-07; açık karar yok (§9).** Kod sırası CT kod kuyruğundan gelir (CCC-30: kod işleri
tek kuyrukta sırayla; K-2). Bu WP yalnız test yazma iznidir; üretim kodu değişikliği, push, PR ya da dağıtım izni değildir.

- Modül: **MOD-0186 — Reverse Logistics (İadeler)**, Web adaptörü `/SupplyChain/Returns` (Web 5001 → Gateway 5000 → SupplyChain). Servis,
  Gateway, `ocelot.json`, görünüm, betik ve resx bu WP'nin kapsamında **değildir**.
- Kaynak: WP-0187-PICK-01 CT kabulü 01 (`docs/records/audits/2026-12/mod-0187-pick-01/ct-kabul-01.md`, PICK-01 dalı @ `df43d35a8`) —
  "Sorular 1" (İadeler testlerinde CRM 404 yok) ve **S6** (İadeler'de paylaşılan `ShipmentCustomerNames`'e `_gate` verilmediğinde
  176/176 yeşil; K-AC-11 "İadeler'de üst sınır 4" maddesi kodla doğru, testle sabit değil).
- Yetki: **CCC-32** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` satır 42) — ayrı küçük iş; **XMC-001 onayı yalnız
  `SupplyChainReturnsControllerTests.cs`** için: CRM 404 durumu ve müşteri + konum okumalarının birlikte en çok 4 eşzamanlı çalıştığı.
  Başka dosyaya dokunmak (yeni test yardımcı dosyası dahil) bu onayın dışındadır → §3.
- Paket: MOD-0186 paketi bu WP'de değişmez ve yeni hüküm eklenmez; test, mevcut kodda zaten uygulanan iki kuralı sabitler (RB-25 müşteri
  durumu; r10 §35.2 / §35.5 "istek başına en çok dört eşzamanlı okuma" — `ReturnNames` özet yorumu, denetleyici satır 459-464).

Önek: `W = frontend/Diten.Web/`, `WT = frontend/Diten.Web.Tests/`. Satır numaraları PICK-01 dalı `df43d35a8` LF kopyasından (CT ölçümü).

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

1. **K-1 — Taban ve dal.** Taban **PICK-01 dalı** `feature/sce/mod-0187-pick-01-claims-shipment-picker` @ **`df43d35a8`**.
   Gerekçe: test edilen paylaşılan sınıf `W/Models/SupplyChain/Shipments/ShipmentCustomerNames.cs` ve İadeler'in ona kapıyı verdiği satır
   (`ReturnNames.CustomerAsync`, denetleyici satır 475-487) **yalnız bu dalda** var; MVP-1 hattında (`ee02dfe11`) ve `main`'de yok — oradan
   açılan dalda T-1 / T-2 başka (eski) kodu ölçer ve S6 sabotajı uygulanamaz.
   Dal: **`feature/sce/mod-0186-rtest-01-returns-crm404-gate-tests`**, `df43d35a8`'den **CT açar**; geliştirici dal açmaz. Hat birleşmesi
   sırası: PICK-01 hatta girdikten sonra bu dal (bu dal PICK-01 commit'lerini içerir; PICK-01'den önce birleştirilmez).
   Doğrula (çıkış 0): `git merge-base --is-ancestor df43d35a8 HEAD`. PICK-01 dalı başlamadan önce ilerlemişse (yeni commit) CT tabanı yeniden
   söyler; K-3 sha'ları yeniden ölçülür.
2. **K-2 — Kod sırası.** CT kod kuyruğu tektir (CCC-30). Bu WP, CT'nin "sıra sende" işareti olmadan başlamaz; işaretin tarihi rapora.
3. **K-3 — Ölçülen dosyalar değişmemiş olmalı** (`git show HEAD:<yol> | tr -d '\r' | sha256sum`). Farklıysa satır atıflarını yeniden ölç,
   farkı CT'ye yaz:

   | Dosya | LF sha256 (`df43d35a8`) | Bu WP'de |
   |---|---|---|
   | `W/Controllers/SupplyChainReturnsController.cs` | `5f31d7c84be37da557bb5722fc3e5606855a1da0af1b9db5d3b9f054ff1b9c27` | **değişmez** |
   | `W/Models/SupplyChain/Shipments/ShipmentCustomerNames.cs` | `64345fc601d48371ffd6cee5d0ad56944dbfe945889e167625627e7ddf39587c` | **değişmez** |
   | `WT/Models/ShipmentCustomerNamesTests.cs` | `41ffbe4c9b5b6430978a448a6589ebf6365d4acd50d49b9a3f1e22317b818093` | **değişmez** |
   | `WT/Controllers/SupplyChainReturnsControllerTests.cs` | `d05228ade336f768cc44e8a4bccc3ab93535131b7a448393784e98984db49c9a` | tek değişen dosya |

4. **K-4 — Ayrık çalışma kopyaları (BBB-8 emsali).** Ana checkout (`C:/Users/Ali/erp-vnext`) **dokunulmaz** (Inventory 5067 oradan `dotnet watch`
   ile koşar). (a) dal worktree'si `git -c core.autocrlf=false worktree add <yol> feature/sce/mod-0186-rtest-01-returns-crm404-gate-tests`
   (commit'ler burada); (b) ölçüm ve sabotaj için ayrık kopya `git -c core.autocrlf=false worktree add --detach <yol> <dilim-sonu>`
   (sabotaj commit edilmez). Kanıt: `git ls-files --eol` örneğinde `w/lf`.

## 1. Amaç

İadeler Web adaptöründe bugün kodla doğru olan iki davranışı testle sabitlemek: (1) CRM müşteri okuması 404 döndüğünde satır "bulunamadı"
olur, sayfa yine döner; (2) bir istekteki müşteri ve konum okumaları **tek bir 4'lü kapıyı** paylaşır — toplam eşzamanlı okuma 4'ü aşmaz
ve gerçekten 4'e ulaşır. Üretim kodu değişmez.

## 2. Kodda ölçülen davranış (CT, `df43d35a8`)

### 2.1 CRM 404 yolu

- `ReturnNames.CustomerAsync` (denetleyici 475-487) istek başına bir `ShipmentCustomerNames` oluşturur; okuma `owner.GatewayGetAsync(path, scope, token)`
  ile (İadeler başlık politikası: `Authorization: Bearer <çerez belirteci>`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `X-Correlation-Id`;
  `GatewayGetAsync` 401-415). Yol: `/api/crm/accounts/{customerRef}`.
- `ShipmentCustomerNames.ReadAsync` (56-74): **404 → `{"state":"notFound"}`** (satır 60; yalnız `state` alanı, `name` / `code` / `reference` yok);
  200 + okunur gövde → `{"state":"resolved","name":…,"code":…}`; başka durum (500, 0 = ulaşılamaz) → `{"state":"unavailable"}`.
- Liste (`List`, 107-151): satırdan `customerRef` silinir, `crm.account.read` varsa `row["customer"]` yazılır, yanıt **200** ve tüm satırlar döner;
  CRM sonucu listeyi düşürmez.
- Ayrıntı (`Detail`, 251-279): `customerRef` silinir, `detail["customer"]` yazılır (satır 263); ardından sevkiyat, SKU ve parti okumaları
  sürer; yanıt **200**.
- Mevcut İadeler testlerinde CRM yanıtı her zaman 200 (`Names` yardımcısı, test dosyası satır 499-510); 404 yolu yalnız
  `ShipmentCustomerNamesTests` (sınıf düzeyi) ve PICK-01 Claims testlerinde ölçülüyor.

### 2.2 Kapı

- `ReturnNames` tek `SemaphoreSlim _gate = new(4)` taşır (satır 467) ve onu `ShipmentCustomerNames`'e verir (satır 484, `}, _gate);`). Konum
  (`LocationAsync` 489-497) ve parti (`LotAsync` 499-507) okumaları `Once` → `Gate` (527-543) ile **aynı** `_gate`'i kullanır.
- `ShipmentCustomerNames`'e kapı verilmezse kendi `new SemaphoreSlim(4)`'ünü kurar (sınıf satır 38) → müşteri okumaları için ayrı 4, konum / parti
  için ayrı 4 → **üst sınır 8** (S6).
- **Önemli ölçüm:** bugün **hiçbir uç nokta tek istekte müşteri ve konum/parti okumalarını eşzamanlı koşmuyor**:
  - `List` (137) ve `EligibleShipments` (209): `Task.WhenAll` ile yalnız müşteri okumaları;
  - `Detail`: müşteri (263) bekletilir, sonra parti okumaları `foreach` içinde sırayla (274);
  - `ResolveShipment`: parti okumaları sırayla (178); `Place` (238-246): tek konum okuması.
  Bu yüzden S6 **uç noktalardan gözlenemez**: müşteri okumaları yalnızken kendi varsayılan 4'lü kapısı da 4'te keser. PICK-01 kabulündeki
  176/176 yeşilin nedeni budur. "8" riski bugün **gizil** (yarın bir uç nokta müşteri ve konum okumasını birlikte koşarsa ortaya çıkar);
  CCC-32'nin istediği kuralı ölçmek için T-2b `ReturnNames`'e yansıma (reflection) ile doğrudan ulaşır (§4).

## 3. İzinli dosyalar (başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `WT/Controllers/SupplyChainReturnsControllerTests.cs` | yalnız **ekleme**: yeni testler (§4) ve aynı dosyada iç içe yeni yardımcı sınıf / metotlar |

- Mevcut testlerin gövdesi ve beklentileri **değişmez**. Mevcut yardımcılardan tek izinli değişiklik: `CreateController`'ın ilk parametresi
  `CaptureHandler handler` → `HttpMessageHandler handler` (tip genişletme; satır 739). Gerekçe: `CaptureHandler` `sealed` ve eşzamanlı-güvenli
  değil (`List<>.Add` kilitsiz); yeni bekletmeli handler aynı fabrikadan geçmeli. Mevcut çağrılar değişmeden derlenir. İstenirse genişletme
  yerine aşırı yükleme (overload) de olur; ikisinden biri.
- **Yeni test yardımcı dosyası açılmaz.** CCC-32'nin XMC-001 onayı yalnız bu dosya içindir; yardımcı (`GatedHandler`) iç içe sınıf olarak
  bu dosyaya yazılır (dosyadaki `CaptureHandler` / `ReturnsCapturingLogger` emsali). Ayrı dosya gerektiğine inanılırsa kod yazmadan CT'ye
  sorulur (yeni onay gerekir).
- **Üretim kodu değişmez** (`W/**` hiçbir dosya). `WT/Models/ShipmentCustomerNamesTests.cs` değişmez. Sabotaj değişiklikleri yalnız ayrık
  kopyada ve geçicidir (§6).

## 4. Testler (F1)

Ortak: ağ yok (sahte `HttpMessageHandler`), `Thread.Sleep` yok, her bekleme sınırlı (en çok ~2 s yoklama; dosyadaki `WaitUntil` deseni
`ShipmentCustomerNamesTests.cs` 132-136 ile aynı biçim — kopyalanır, o dosya değişmez). Negatif bekleme 50 ms (aynı dosyanın
`At_most_four_reads…` / `A_caller_gate…` emsali). Sabitler: test dosyasının `Account`, `AccountJson`, `CrmRead`, `Read`, `ShipmentRead`,
`ReturnIdValue`, `DetailRoute`, `Names` yardımcıları yeniden kullanılır.

### T-1 — CRM 404 → müşteri "bulunamadı", sayfa yine döner (RB-25)

Adı önerisi: `Rtest1_Crm_404_is_not_found_and_the_list_and_details_still_answer` (gerekirse liste ve ayrıntı iki ayrı `[Fact]`).

(a) **Liste** — `List(null, null)`, izinler `[Read, CrmRead]`. Liste gövdesi üç satır: `customerRef` = `Missing` (küçük harf GUID, ör.
`bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb`), `Account`, `Down` (küçük harf GUID). Handler: `/api/crm/accounts/{Missing}` → **404** (gövde
önemsiz, ör. `{"error":{"code":"ACCOUNT_NOT_FOUND"}}`); `/api/crm/accounts/{Down}` → **500**; geri kalan `Names(r, list)`. Beklenen, tam:
- sonuç `ContentResult`, durum **200**; `items` uzunluğu **3**, `rmaNumber` sırası korunur;
- `items[0].customer` **tam olarak** `{"state":"notFound"}` — nesnede **yalnız** `state` özelliği (`EnumerateObject().Count() == 1`);
- `items[1].customer` = `resolved`, `name` = `Acme`, `code` = `C-1`;
- `items[2].customer` = `{"state":"unavailable"}` (404 ile 500'ün ayrıldığının kanıtı);
- yanıt metninde `Missing`, `Account`, `Down` GUID'leri ve `customerRef` **yok**;
- `/api/crm/accounts/{Missing}` isteği **tam bir kez**, başlıklar: `Authorization` = `Bearer test-token`, `X-Tenant-Id` = `Tenant`,
  `X-Legal-Entity-Id` = `LegalEntity` (İadeler başlık politikası paylaşılan sınıftan geçerken korunur).

(b) **Ayrıntı** — `Detail(ReturnIdValue)`, izinler `[Read, ShipmentRead, CrmRead]`; handler `DetailRoute(r, Missing, null)`, yalnız
`/api/crm/accounts/{Missing}` → 404. Beklenen: durum **200**; `customer` tam olarak `{"state":"notFound"}`; `customerRef` alanı yok;
`shipmentNumber` = `SHP-2026-000001`; `lines[0].sku.label` = `LS-1 · Tablet 16`, `lines[0].lot.label` = `L-0042` (404 sonrası okumalar sürer);
CRM isteği tam bir kez.

### T-2a — Liste: müşteri okumaları aynı anda en çok 4, ve 4'e ulaşır

Adı önerisi: `Rtest2a_List_customer_reads_run_at_most_four_at_once_and_reach_four`.

- Yeni iç içe `GatedHandler : HttpMessageHandler` (F1 içinde): kilit altında istek kaydı; `/api/crm/accounts/` ve `/api/locations/` yolları için
  `Active++`, `MaxActive = Math.Max(...)`, sonra `await Release.Task` (`TaskCompletionSource`, `RunContinuationsAsynchronously`), `finally`
  `Active--`; geri kalan yollar hemen yanıt (verilen yönlendirici ile). Sayaçlar yalnız bekletilen (müşteri + konum) okumaları sayar.
- Liste gövdesi **8** satır, her biri farklı küçük harf GUID `customerRef`; izinler `[Read, CrmRead]`.
- Adımlar: `List` çağrılır, **beklenmez**; `WaitUntil(crm istek sayısı == 4)`; `await Task.Delay(50)`; **assert** CRM istek sayısı hâlâ **4**
  ve liste görevi tamamlanmamış; `Release.SetResult()`; liste beklenir.
- Son: durum 200; CRM istek sayısı **8** (her GUID bir kez); sekiz satırın hepsi `resolved`; **`MaxActive == 4`** (4'ten büyük değil — kapı
  gevşemedi; 4'ten küçük değil — test gevşek değil, okumalar gerçekten paralel).
- Not: bu test S6'yı **yakalamaz** (§2.2: müşteri okumaları yalnızken varsayılan kapı da 4); 4→5, 4→3 ve paralelliğin kaldırılmasını yakalar.

### T-2b — Müşteri ve konum okumaları tek 4'lü kapıyı paylaşır (S6 koruması)

Adı önerisi: `Rtest2b_Customer_and_location_reads_share_one_gate_of_four`.

- Uç nokta yolu yok (§2.2), bu yüzden `ReturnNames`'e yansıma ile ulaşılır (test projesinde emsal: `SupplyChainShipmentsListTests.cs:131`
  özel alan okuma, `BrandsWebTests.cs:621`, `GskuRefusalBridgeTests.cs:165`):
  - `var namesType = typeof(SupplyChainReturnsController).GetNestedType("ReturnNames", BindingFlags.NonPublic)`,
    `var scopeType = typeof(SupplyChainReturnsController).GetNestedType("Scope", BindingFlags.NonPublic)`; ikisi de `Assert.NotNull`
    (ad değişirse test **kırmızı** olur, atlanmaz);
  - `scope = Activator.CreateInstance(scopeType, "test-token", Trace, Tenant, LegalEntity)`;
    `names = Activator.CreateInstance(namesType, controller, scope)`; `controller` = `CreateController(gatedHandler, [Read, CrmRead])`
    (konum okuması `InventoryProxy.Gateway` ile denetleyicinin `Request` / `User`'ından geçer; fabrikadaki `tenant_id` iddiası ve
    `access_token` çerezi yeterli — CT kod okuması, `InventoryProxy.cs` 20-35);
  - `CustomerAsync(string?, CancellationToken)` ve `LocationAsync(string, CancellationToken)` `MethodInfo.Invoke` ile; dönüş `Task<JsonObject>`.
- Handler: CRM yanıtı `AccountJson`; `/api/locations/loc-1` → 200 `{"locationId":"loc-1","code":"LOC-1","name":"Raf 1"}`; ikisi de `Release`'i bekler.
- Adımlar: 4 farklı GUID ile `CustomerAsync` (beklenmez); `WaitUntil(crm istek sayısı == 4)`; `LocationAsync("loc-1")` (beklenmez);
  `await Task.Delay(50)`; **assert** `/api/locations/` isteği **gelmedi** ve konum görevi tamamlanmadı (dört slot müşteride);
  `Release.SetResult()`; hepsi beklenir.
- Son: konum isteği tam bir kez geldi, sonucu `{"state":"resolved","label":"LOC-1 · Raf 1"}`; dört müşteri `resolved`; **`MaxActive == 4`**
  (müşteri + konum birlikte).
- S6'da (kapı verilmez) konum okuması boş `_gate`'ten hemen geçer → "konum isteği gelmedi" ve `MaxActive == 4` kırmızı.
- Zamanlama notu: 50 ms negatif bekleme yalnız **sahte-yeşil** yönünde zayıftır (makine çok yavaşsa S6 altında konum isteği 50 ms'de
  gelmeyebilir); doğru kodda sahte-kırmızı üretmez. `MaxActive == 4` ikinci kanıttır: S6'da konum okuması, dört müşteri okuması
  `Release`'te beklerken girdiği için `MaxActive` 5 ölçülür (konum isteği `Release`'ten önce gelirse; ikisi aynı zayıflığı paylaşır,
  sabotaj koşusu S-1 bunu ölçer).

## 5. Kabul ölçütleri

| # | Ölçüt | Kanıt |
|---|---|---|
| R-AC-1 | CRM 404 → `{"state":"notFound"}` (yalnız `state`), liste ve ayrıntı 200, öteki satırlar etkilenmez, 500 ile ayrılır | T-1 + S-5, S-6 |
| R-AC-2 | Liste müşteri okumaları en çok 4 eşzamanlı ve 4'e ulaşır | T-2a + S-2, S-3, S-4 |
| R-AC-3 | Müşteri + konum okumaları tek 4'lü kapıyı paylaşır | T-2b + S-1 (= PICK-01 S6), S-2 |
| R-AC-4 | Üretim kodu ve öteki test dosyaları değişmedi | `git diff --stat df43d35a8..<dilim-sonu>` yalnız F1; K-3 sha'ları dilim sonunda aynı |
| R-AC-5 | Mevcut İadeler testleri değişmeden yeşil | `SupplyChainReturnsControllerTests` dilim başı 64/64 → dilim sonu 64 + yeni, hepsi yeşil |
| R-AC-6 | Tam koşuda yeni kırmızı yok | §7: kırmızılar = bilinen taban 25 |

## 6. Sabotaj listesi (üretim koduna tek değişiklik, ayrık kopyada; her biri kırmızı, sonra bayt-eşit geri al; commit edilmez)

Hedefli koşu yeterli: `SupplyChainReturnsControllerTests` + `ShipmentCustomerNamesTests` (+ istenirse PICK-01'in 176'lık kümesi).
Her sabotajdan sonra dosyanın LF sha256'sı **önce = sonra** (`5f31d7c8…ff1b9c27` / `64345fc6…ddf39587c`); en son `git status` temiz.

| # | Dosya / yer | Geçici değişiklik | Kırmızı olması gereken | Yeşil kalması beklenen |
|---|---|---|---|---|
| S-1 | denetleyici satır 484 | `}, _gate);` → `});` (**PICK-01 S6'nın aynısı**) | **T-2b** | T-2a (beklenen, §2.2) |
| S-2 | denetleyici satır 467 | `new(4)` → `new(5)` | T-2a **ve** T-2b | — |
| S-3 | denetleyici satır 467 | `new(4)` → `new(3)` | T-2a ("4'e ulaşır") **ve** T-2b (`MaxActive == 4`) | — |
| S-4 | denetleyici `List` satır 137-142 | `Task.WhenAll(...)` yerine satırları `foreach` içinde sırayla `await` | T-2a (`MaxActive` 1) | T-1 |
| S-5 | denetleyici satır 482-483 (İadeler tarafı) | `return (reply.Status == 404 ? 500 : reply.Status, reply.Body);` | **T-1** (notFound yerine unavailable) | T-2a, T-2b |
| S-6 | `ShipmentCustomerNames.cs` satır 60 | 404 → `State("unavailable")` | **T-1** (+ `ShipmentCustomerNamesTests` ve PICK-01 Claims testleri beklenen kırmızı) | — |

En az S-1, S-2, S-5 ve S-6 zorunludur (dördü); S-3, S-4 gevşeklik kanıtıdır, ikisi de koşulur. Testin kendi kopyasını bozmak sabotaj
sayılmaz. Bir sabotaj kırmızı vermezse test düzeltilir, CT'ye yazılır.

## 7. Ölçüm komutları (ayrık LF kopya, süzgeçsiz)

- `dotnet test frontend/Diten.Web.Tests` **süzgeçsiz** (`--filter` yok), çıktı **dosyaya** yönlendirilir (boru yok); aynı anda tek koşu.
  En fazla 2 tam koşu: dilim başı (`df43d35a8`) ve dilim sonu.
- Bilinen taban (PICK-01 kabulü, `a74f6db9b`, 5603 test): **25 kırmızı** = 24 `PvgCaseIntakeTriageWebTests` + 1
  `ReturnDetailsBehaviorTests.DetailsJs_shows_names_not_ids_gates_the_holds_request_and_separates_not_found_from_error`. Dilim başında
  `df43d35a8`'de yeniden ölçülür (yalnız zh resx farkı; sayı aynı beklenir). Dilim sonu: toplam = taban + yeni test sayısı, kırmızılar
  **aynı 25 ad**; başka kırmızı varsa iş bitmemiştir.
- vitest bu WP'de gerekmez (JS dosyası değişmez).
- `git diff --stat df43d35a8..<dilim-sonu>` yalnız F1'i göstermeli. K-3 tablosundaki üç değişmez dosyanın sha'sı dilim sonunda aynı.
- Kararlılık: yeni testler (T-1, T-2a, T-2b) hedefli olarak art arda **10 kez** koşulur, 10/10 yeşil (eşzamanlılık testinin titrek
  olmadığının kanıtı); sayı rapora.

## 8. Değişmezler

- Üretim kodu (`W/**`), `ShipmentCustomerNamesTests.cs`, PICK-01 Claims testleri değişmez.
- Mevcut İadeler testlerinin gövdesi / beklentisi değişmez; yalnız §3'teki tip genişletmesi.
- Testler gerçek ağa, Gateway'e, Mongo'ya ya da CRM'e gitmez; ortam değişkeni ya da dosya sistemi kullanmaz.
- Kiracı kuralı: T-1'de CRM isteğinin İadeler kapsam başlıklarıyla gittiği ölçülür (Çekirdek 2); yeni izin anahtarı yok.
- Hiçbir yeni testte `customerRef` / CRM GUID'i yanıt metnine sızmaz (RB-25 / RB-26 ile aynı).

## 9. Açık sorular

Yok. Kapanan noktalar (CT, CCC-32 kapsamında):

| # | Nokta | Karar |
|---|---|---|
| R-1 | Taban | PICK-01 dalı `df43d35a8` (paylaşılan sınıf yalnız orada) → K-1 |
| R-2 | S6 uç noktadan gözlenemiyor | T-2b yansıma ile `ReturnNames`'e ulaşır; üretim kodu değişmez (CCC-32 "üretim kodu yok"), test projesinde yansıma emsali var → §4 |
| R-3 | Yardımcı dosya | açılmaz; iç içe sınıf F1'de (XMC-001 yalnız F1) → §3 |

Kod sırasında çıkan yeni soru (ör. yansıma adları değişmiş, `InventoryProxy.Gateway` testte `null` dönüyor) CT'ye yazılır; geliştirici üretim
kodunu değiştirerek çözmez.

## 10. Git ve süreç kuralları

- Dal CT tarafından açılır (K-1); `main`'e, hat dalına ve PICK-01 dalına doğrudan commit yok. Stage **yalnız açık dosya yoluyla**
  (`git add frontend/Diten.Web.Tests/Controllers/SupplyChainReturnsControllerTests.cs`); `git add -A` / `git add .` yasak. Amend / rebase /
  force yok; sabotaj commit edilmez.
- **Push ve PR yok** — bu WP'nin izni değildir; yalnız Beste'nin açık onayıyla, PICK-01'in hat birleşmesinden sonra.
- Ana checkout dokunulmaz (K-4). Geliştirici filo / servis başlatmaz.
- Commit iletisi önerisi: `test(web): WP-0186-RTEST-01 — Returns CRM 404 is notFound; customer + location reads share one gate of four (CCC-32)`
  + boş satır + `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## 11. Büyüklük

**S** — tek dosya, tahmini +120-160 satır (3-4 `[Fact]`, bir iç içe handler, bir `WaitUntil`), 2 tam koşu + 6 sabotaj hedefli koşusu +
10'lu kararlılık koşusu. Tek dilim, tek commit.

## 12. Teslim raporu (bu sırayla)

1. K-1 `merge-base` çıktısı ve dal adı; K-2 sıra işareti tarihi; K-3 dört dosyanın dilim başı / sonu LF sha256'sı.
2. Commit (SHA + ileti) ve `git diff --stat df43d35a8..<dilim-sonu>`.
3. Web.Tests dilim başı / sonu sayıları (toplam / geçen / kalan / atlanan); kırmızıların adları (taban 25 ile karşılaştırma);
   `SupplyChainReturnsControllerTests` ayrı satır.
4. Kararlılık koşusu: 10/10.
5. Sabotaj tablosu: S-1…S-6 için kırmızı test adları, yeşil kalanlar, önce = sonra sha.
6. `CreateController` imza değişikliğinin diff'i (tek satır) ve yansıma ile kullanılan tip / metot adları.
7. Açık kalan / yeni sorular.

## 13. Kural haritası (AGENTS.md §6.1)

XMC-001 (CCC-32 onayı, yalnız F1), `git-safety` GIT-002 (§10), `multi-tenancy` (T-1 başlık ölçümü), Çekirdek 10 (kural üretim koduyla
ölçülür; sabotaj kanıtı olmayan guard guard değildir → §6), `docs-organization` (bu dosyanın yeri: emsal WP-0187-PICK-01 ile aynı
`work-packs/` kökü).
