# WP-0187-PICK-01 — CT kabul kaydı 01 (MOD-0187 Hasar Talepleri sevkiyat seçicisi)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (bağımsız kabul denetçisi, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-0187-PICK-01-claims-shipment-picker.md`; kararlar
  `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` CCC-1, CCC-3, CCC-15, CCC-16.
- **Dal:** `feature/sce/mod-0187-pick-01-claims-shipment-picker`, taban `c59cc459c` (MVP-1 hattı; `ee02dfe11` atası, `git merge-base --is-ancestor` çıkış 0;
  `ee02dfe11..c59cc459c` yalnız TENANT-SECRET-VAULT FROZEN, Web'e dokunmaz). Denetlenen commit'ler `a49b3b51a`, `abfc88fb7`, `a74f6db9b`.
- **Yöntem:** geliştirici raporuna güvenilmedi; kapsam, kod, testler ve sabotajlar CT tarafından ayrık detached LF kopyada
  (`C:/Users/Ali/erp-vnext-wt-0187-ct` @ `a74f6db9b`, `git ls-files --eol` → `i/lf w/lf`) ölçüldü. Ana checkout'a dokunulmadı. Mongo kullanılmadı.

## Sonuç: **KOŞULLU KABUL**

Kod ve testler iş notunu karşılıyor; taban dışı kırmızı yok; altı bağımsız sabotajdan beşi kırmızı. Koşullar:

1. **Canlı tur (kapsam dışı, CT/Beste):** Gateway 5000 üzerinden iki şirket; uygun / uygun olmayan sevkiyat; süzgeç seçicisi;
   `crm.account.read` olan ve olmayan kullanıcı; İadeler seçicisinin aynı davrandığı. Tur yazılmadan iş "canlıda doğrulandı" sayılmaz.
2. **zh terim tutarlılığı (Ç-1, düzeltme önerisi):** yeni zh satırları "发货", aynı sayfanın mevcut etiketleri "货运" kullanıyor. Hat birleşmesinden önce
   küçük l10n düzeltmesi önerilir (bloklayıcı değil; karar Beste'nin).
3. **S6 koruma boşluğu (gözlem, aşağıda):** İadeler tarafında paylaşılan kapının (`_gate`) verilmesini hiçbir test sabitlemiyor. İş notu K-AC-11 kanıtını
   "T-10 + kod okuması" saydığı için kabulü engellemez; kod okuması aşağıda. Test, İadeler test işine (açık soru 1) önerilir.

## 1. Kapsam

| Kontrol | Sonuç |
|---|---|
| `git diff --stat c59cc459c..a74f6db9b` | 20 dosya, +1143/−77; hepsi iş notu §3 F1–F5, F6–F12, F13, F14, F15, T1–T5 içinde. T6 değişmedi |
| Servis kodu, `docs/analysis/contracts/**`, `ocelot.json`, `.antigravity/**`, `approvals.tsv`, `_Layout*.cshtml`, `ClaimViewModels.cs` | dokunulmamış (diff'te yok) |
| `SupplyChainReturnsControllerTests.cs` LF sha256 | `d05228ad…db49c9a` — `ee02dfe11`, `c59cc459c`, `a74f6db9b` üçünde aynı (= K-5) |
| `SupplyChainReturnsController.cs` LF sha256 | taban `5bf1e8c2…2f32999` (= K-5) → uç `5f31d7c8…ff1b9c27`; fark yalnız §2.7 |
| Silinen anahtarlar (`ShipmentIdHelp`, `Resolve`, `ResolveFirst`, `btnResolveShipment`) | Claims görünüm / betik / resx'te `a74f6db9b`'de kullanım yok (`git grep` boş) |
| 7 `ClaimsIndex` resx yinelenen anahtar | yok; yedisinde 100 anahtar |

### 1.1 F15 (İadeler denetleyicisi) satır satır

Değişen satırlar: (a) `CrmAccountRead` sabiti artık `ShipmentCustomerNames.CrmAccountRead`'e eşit (metin aynı: `crm.account.read`); (b) `ReturnNames.CustomerAsync`
gövdesi, `ReturnNames`'in kendi `_gate`'i verilerek istek başına bir kez (kilit altında) oluşturulan `ShipmentCustomerNames`'e devredildi; okuma
`owner.GatewayGetAsync(path, scope, token)` ile — İadeler başlık politikası aynen. `LocationAsync`, `LotAsync`, `SkusAsync`, `Once`, `Gate`, `Label` değişmedi.

Kural karşılaştırması (eski `CustomerAsync` + `Once`/`Gate` ↔ yeni sınıf): `customerRef` boş → `oldRecord`; küçük harf GUID değil → `notFound`, CRM çağrısı yok;
404 → `notFound`; 200 + okunur gövde → `resolved {name, code}`; öteki → `unavailable`; istek içi tekilleştirme aynı anahtar başına bir okuma; kapı aynı
`SemaphoreSlim(4)` (müşteri + konum + parti toplam üst sınırı 4 kalır); iptal belirteci ilk çağıranınki (eskisi de öyleydi). **Davranış aynı**, tek fark:

- **İstisna yolunda `reference: null` alanı düştü** (eski `Gate` → `Unavailable(null)` = `{"state":"unavailable","reference":null}`; yeni
  `{"state":"unavailable"}`). **Ulaşılabilirlik ölçümü:** istisna filtresi `HttpRequestException`, `TaskCanceledException`, `JsonException`.
  `GatewayGetAsync` `HttpRequestException`'ı ve iptal istenmemişken `TaskCanceledException`'ı (zaman aşımı) kendisi yakalayıp `(0, "")` döner;
  `ShipmentCustomer.ReadDetail` `JsonException`'ı kendisi yakalayıp `null` döner. Geriye yalnız **istek iptal edilmişken** (`cancellationToken`
  tetiklenmiş, istemci bağlantıyı kesmiş) yükselen `TaskCanceledException` kalır; o durumda yanıt tarayıcıya hiç yazılmaz. Sonuç: fark
  **tarayıcıya ulaşan hiçbir yanıtta görünmez** — geliştiricinin "ulaşılamaz" iddiası kodla **doğrulandı**. (Ayrıca 200 / 5xx / 0 yollarında eski kod da
  `reference` yazmıyordu; yeni şekil o yollarla aynı.)

### 1.2 Yeni uç `GET /SupplyChain/Claims/api/eligible-shipments`

| Kontrol | Sonuç |
|---|---|
| Yetki | Sınıf `[Authorize]`; eylemde `[HasPermission]` özniteliği **yok**, yetki satır içi `HasPermission(...)` ile: `any=false` → `supplychain.claims.create` + `supplychain.shipments.read`, `any=true` → `.read` + `shipments.read`; eksikse Gateway'e gitmeden 403 `FORBIDDEN`. Bu, denetleyicinin öteki dört eyleminin ve İadeler emsalinin deseni ve iş notu §2.1'in öznitelik listesiyle aynı (koşullu iki izin özniteliğe sığmıyor); otorite servisteki `[HasPermission(ShipmentPermissions.Read)]` değişmedi. Sapma sayılmadı. |
| Kiracı / şirket | Kiracı JWT iddiasından (`TryResolveScopeClaim`, yoksa 403), şirket `?legalEntityId=`'den (`LegalEntityScopeRequest.TryResolve`, yoksa 400); Gateway'e yalnız `X-Tenant-Id` / `X-Legal-Entity-Id` başlığı; sorgu dizgisinde kapsam anahtarı yok (T-2 + S2 ile ölçüldü). |
| CRM | `crm.account.read` yoksa `ShipmentCustomerNames` hiç oluşturulmuyor → `customer: null`, CRM'e 0 çağrı (T-8 + S4). |
| Yanıt | yalnız `id, number, date, status, customer` + `hasMore`; UUID olmayan satır atılıyor; hata kodları yalnız yayımlı küme. Günlükte yalnız durum kodu + iz. |
| UAS-001 | Oluşturma ofcanvas'ı (seçici dahil) `permissions.CanCreate` (= `.create` + `shipments.read`) olmadan çizilmiyor; sayfa `.read` olmadan yalnız `_AccessDenied`. **Gözlem:** süzgeç seçicisi `.read` olan herkese çiziliyor; `shipments.read` olmayan kullanıcıda arama 403 → "Liste yüklenemedi". İadeler `_Filter.cshtml` emsaliyle aynı desen; iskelet/yönlendirme değil, kabulü engellemez. İstenirse çip `shipments.read`'e bağlanabilir (ayrı karar). |

## 2. Sayılar (CT koşusu, ayrık LF kopya, süzgeçsiz)

| Takım | Toplam | Geçen | Kalan | Atlanan | Kırmızılar |
|---|---|---|---|---|---|
| Diten.Web.Tests | 5603 | 5578 | 25 | 0 | 24 `PvgCaseIntakeTriageWebTests` + 1 `ReturnDetailsBehaviorTests.DetailsJs_shows_names_not_ids_gates_the_holds_request_and_separates_not_found_from_error` = **bilinen taban** |
| vitest (`vitest run`) | 6120 (347 dosya) | 6118 | 2 | — | `dialog-one-implementation`, `wcn-dialog-one-language` = **bilinen taban** |

Sınıf ayrıntısı (Web.Tests, hepsi yeşil): `SupplyChainReturnsControllerTests` 64/64 (`Rb3_Eligible_picker_…`, `Rb25_*`, `VerF2_*` dahil),
`SupplyChainClaimsControllerTests` 47/47, `ClaimFormContractTests` 44/44, `ClaimIndexBehaviorTests` 17/17, `ShipmentCustomerNamesTests` 4/4.
vitest: `claims-shipment-picker.test.js` 9/9, `claims-create-opens-on-page-company.test.js` 5/5, `returns-create-opens-on-page-company.test.js` 4/4.

## 3. Bağımsız sabotajlar (geliştiricinin PS-1…PS-21 listesinden farklı)

Her biri üretim dosyasına tek değişiklik; hedefli koşu (Claims/İadeler denetleyici, form, JS davranış, `ShipmentCustomerNames` sınıfları = 176 test);
geri alma bayt-eşit; sonunda `git status` temiz. sha256 dosyanın ham baytı (LF kopya).

| # | Dosya | Geçici değişiklik | Kırmızı | sha256 önce = sonra |
|---|---|---|---|---|
| S1 | `SupplyChainClaimsController.cs` | yetki bloğunun **tamamı** silindi (403 dönüşü yok) | T-1 `Eligible_shipments_needs_create_and_shipments_read` 7/7 satır | `32d22f73…e933b418` = ✓ |
| S2 | aynı | `X-Tenant-Id` başlığı kaldırıldı, kiracı `?tenantId=` olarak sorguya eklendi | T-2 `Eligible_shipments_scope_rides_headers_only` (+ T-3, T-8) | `32d22f73…e933b418` = ✓ |
| S3 | `Claims/index.js` | `ELIGIBLE_SHIPMENT_STATUSES`'tan `'Closed'` silindi (ön yüz listesi) | T-5 `Eligible_status_lists_agree`; vitest seçici dosyaları 14/14 **yeşil** | `a10fe82e…08178388b` = ✓ |
| S4 | `SupplyChainClaimsController.cs` | müşteri okuması `crm.account.read` yerine `shipments.read` ile açıldı (CRM yetkisi olmayana ad) | T-8 `Eligible_shipments_customer_follows_crm_permission_and_states` | `32d22f73…e933b418` = ✓ |
| S5 | `ClaimsIndex.ar.resx` | `PickerUnavailable` satırı silindi | `Seven_resources_have_identical_non_empty_non_echo_keys`, `Evidence_help_names_examples_and_old_keys_are_gone` | `7e91700e…e0952` = ✓ |
| S6 | `SupplyChainReturnsController.cs` (F15) | `ShipmentCustomerNames`'e `_gate` verilmedi (İadeler'de müşteri okumaları ayrı 4'lü kapı → üst sınır 8) | **yok — 176/176 yeşil** | `5f31d7c8…ff1b9c27` = ✓ |

S3 notu: ön yüz listesindeki durum eksilmesini yalnız T-5 parite testi yakalıyor; vitest (b) uygun olmayan durumu başka bir durumla sınıyor. T-5 yeterli koruma.
S6 notu: K-AC-11'in "İadeler'de üst sınır 4" maddesi bugün **kodla doğru** (kapı verilmiş), fakat testle sabitlenmemiş. `ShipmentCustomerNamesTests.A_caller_gate_is_the_one_used…`
yalnız sınıfın verilen kapıyı kullandığını sınar, İadeler'in kapıyı verdiğini değil.

## 4. Çeviri bulguları (ClaimsIndex, yeni / değişen 9 anahtar × 7 dil)

Tümü dolu, İngilizce bırakılmış değer yok; anlamlar doğru. Eylem düğmesi metni eklenmedi (silinen `Resolve` tek düğmeydi); yeni metinler yer tutucu /
yardım / durum cümlesi olduğundan Title Case kuralı uygulanmaz. ar değerlerinde yön sorunu görülmedi: görünümde `dir="ltr"` zorlaması seçiciden
kaldırılmış (eski UUID kutusundaydı), "CMR" gibi Latin parçaları nötr "/" ile ayrılıyor; Arapça paragraf yönüyle doğru dizilir. Sorunlu satırlar:

| # | Dil | Anahtar | Değer | Sorun | Önem |
|---|---|---|---|---|---|
| Ç-1 | zh | `ShipmentSelect`, `ShipmentPickerHelp`, `PickerNoResults` | 搜索并选择发货 / 按发货编号或来源单据搜索。 / 没有匹配的发货。 | Aynı sayfada sevkiyat "货运" (`ShipmentId` 货运 ID, `ShipmentNumber` 货运编号, `ShipmentStatus` 货运状态). Yardım "发货编号" derken alan etiketi "货运编号" — tutarsız. Öneri: 搜索并选择货运 / 按货运编号或来源单据搜索。 / 没有匹配的货运。 | Orta (tutarlılık) |
| Ç-2 | ar | `EvidenceHelp` | … رقم CMR / إشعار التسليم … | "إشعار التسليم" (teslim bildirimi) irsaliye için anlaşılır ama yerleşik terim "مذكرة التسليم" / "سند التسليم". | Düşük |
| Ç-3 | fr | `EvidenceHelp` | n° de constat de dommage | Anlaşılır; taşımacılıkta yerleşik terim "constat d'avarie". | Düşük |
| Ç-4 | zh | `EvidenceHelp` | 填写引用 … 引用按显示顺序发送 | "引用" mevcut `EvidenceReference` (证据引用) ile tutarlı; doğal Çince'de "参考编号" daha açık olurdu. Tutarlılık için kabul. | Bilgi |

en / tr / es / ru: sorun yok (ru `NameUnavailable` "Название недоступно" İadeler ile aynı; es "albarán", "acta de daños" doğru).

## 5. Geliştiricinin açık sorularına CT önerisi

1. **İadeler testlerinde CRM 404 durumu yok:** Ayrı, küçük bir İadeler test işi (yalnız `SupplyChainReturnsControllerTests.cs`, üretim kodu yok, XMC-001 onayı
   gerekir). Aynı işe S6 boşluğu eklensin: İadeler'de müşteri + konum okumalarının birlikte en çok 4 eşzamanlı çalıştığını ölçen test. Bu WP'yi bekletmez.
2. **`ShipmentCustomerNames` `public sealed` (iş notu `internal sealed` diyordu):** Kabul. Diten.Web'de `InternalsVisibleTo` yok (`git grep` boş); T-10
   doğrudan birim testi için public gerekir. Sınıf yan etkisiz, `HttpClient`/`Request`/`User` görmüyor; güvenlik yüzeyi artmıyor. Sapma kayda geçti.
3. **(5) Süzgeç seçicisi geri yükleme metni:** Kabul. Uygulanan seçimin satır metni (`appliedShipmentText`) saklanıp geri yüklemede gösteriliyor; metin yoksa
   GUID değil `ShipmentId` etiketi gösteriliyor (`setOption`: `text || t('ShipmentId')`) — "GUID metin olarak gösterilmez" kuralına uygun.
4. **(7) Odak yedeği değişikliği:** Kabul. Seçici gizli `<select>` arkasında olduğundan odak Select2'nin görünen kutusuna (`.select2-selection`), yoksa select'e
   gidiyor; Q122-D5 / CU-25 amacını koruyor. Canlı turda Esc / kaydet reddi sonrası odak bir kez elle bakılsın.

## 6. Sapmalar ve gözlemler

- Taban `c59cc459c` (iş notu `ee02dfe11` diyor): aradaki iki commit yalnız TENANT-SECRET-VAULT sözleşme dondurması; K-5 dosyaları iki tabanda bayt-eşit. Sapma zararsız.
- `ShipmentCustomerNames` public (yukarıda soru 2).
- Yeni uçta öznitelik değil satır içi yetki (bkz. §1.2) — denetleyici deseni.
- Süzgeç seçicisi `shipments.read` olmayan okuyucuya da çiziliyor (İadeler emsali; §1.2 gözlem).
- `pack_approval.py` CT tarafından koşulmadı; CCC-1 gereği PR açıklamasında istisna olarak yazılmalı.
