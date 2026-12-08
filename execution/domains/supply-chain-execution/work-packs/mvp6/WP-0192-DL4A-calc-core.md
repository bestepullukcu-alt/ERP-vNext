# WP-0192-DL4A — MOD-0192 Capacity Planning DL-4, Adım A: gerçek kapasite hesap çekirdeği (sonsuz kapasite, darboğaz, kaydırma yok) — saf alan hesabı, okuyucu dikişiyle, E4

Tarih: 2026-12-08 · Veren: CT (merkez, Beste adına; CCC-90) · Durum: **HAZIR (Adım A)** — K-3 CCC-91, K-5 CCC-92 (Beste 2026-12-08), K-4 CT §2; K-6 iş başlarken CT ölçer. Push / PR izni değildir.

- Modül: **MOD-0192 — Capacity Planning**, servis `Diten.SupplyChainService` (5066, AGENTS.md §3; paket §8), kiracı modülü (7 dil).
  Bu adım ekran, Gateway, sözleşme ya da yerelleştirme değiştirmez; `ocelot.json` kapsam dışıdır (integration-agent).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0192-capacity-planning.md` **r4b**, LF sha256
  `328a4ba4efc6131db9006d4f150c83904e33e6ef49ae6463bdbb7961cd2fd44d`, 929 satır (CT ölçümü 2026-12-08: `origin/main` @ `108e6137e`,
  MVP-1 hattı `origin/feature/sce/mod-0173-inventory-ledger-valuation` @ `ee02dfe11` ve CT zinciri HEAD `28e6975ef`'te aynı bayt).
  Künye `status: ready-for-dev`.
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 152** — sha `328a4ba4…fd44d`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-12-03; not: "paketin bütün gövdesi … DL-3 ve DL-4 birlikte yayına çıkar (JJ-5),
  KK-7 ekran değişikliği aynı yayında (KK-8)". PR #487 (`eb70f11eb`) `GMG-ERP` tarafından birleştirildi. İnceleme: `reviews.tsv` satır 518
  → `docs/records/reviews/MOD-0192/2026-12-03-328a4ba4.md` (**UYGUN**; F-1, F-2 DÜŞÜK, açık, sahip CT — ikisi de Adım C'nin konusudur, §1.3).
- Karar kayıtları: Z-2 `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-04.md`; AA-13 `-12-02-04.md`; JJ-1…JJ-13
  `-12-03-02.md`; KK-4…KK-6 `-12-03-03.md`; KK-7 `-12-03-04.md`; CCC-58, CCC-80, CCC-81, CCC-90 `-12-07-01.md`.
- Dilim: **DL-4** (paket "Teslim dilimleri" satır 106), kanıt seviyesi paket için **E5**; bu adımın kanıtı **E4** (okuyucu dikişi; paket
  satır 108: "Okuyucu dikişiyle yapılan hesap testleri E4 kanıtıdır, canlı kanıt değildir").
- Geliştiren: **merkez**. Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket
  geçerlidir**; çelişkiyi CT'ye yaz, kendin çözme. Bu WP push, PR, `.antigravity/**`, `ocelot.json`, sözleşme dosyası ya da Auth
  değişikliği izni değildir. **Bu adım yayın değildir:** JJ-5 / AC-CL11 gereği DL-3 ve DL-4 birlikte yayına çıkar; Adım A hiçbir bileşik
  barındırıcıya bağlanmaz.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

Ölçüm tarihi 2026-12-08 (`git show` / `git grep`, `origin/main` @ `108e6137e`).

1. **K-1 — Paket sha'sı.** `git show <taban>:execution/domains/supply-chain-execution/module-packs/MOD-0192-capacity-planning.md | tr -d '\r' | sha256sum`
   → `328a4ba4…fd44d`; raporun ilk satırına yaz. Farklıysa **dur**. Bugün: **tutuyor** (main, hat, CT HEAD).
2. **K-2 — Onay ve kimlik.** `approvals.tsv:152` aynı sha ile; `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"`
   çıkış 0. Bugün: **tutuyor** (CT ölçümü 2026-12-08: "OK MOD-0192: proven against Blueprint/registry.").
3. **K-3 — DL-4'ün adımlara bölünmesi — KAPANDI (CCC-91, Beste 2026-12-08, CT önerisi gibi).** Paket DL-4'ü tek dilim yazar; adımlara
   bölme (A: hesap çekirdeği, B: kendi veri sözleşmesi + kalıcılık + ekran, C: DL-3 okuyucusu + gönderim/yürütücü bağlantısı + bileşim +
   yayın) CT okumasıdır ve sahip onayıyla geçerlidir. Adım A G-1 ve C-1'den bağımsızdır ve yayına hiçbir şey taşımaz.
4. **K-4 — Teknik tasarım notu — KAPANDI (CT, 2026-12-08, §2).** TN-C1 ondalık metni normalleştirilir; Adım A dönem metni üretmez (dönem
   anahtarı `weekStart`); JJ-7 metin biçimi Adım C'de G-1 ile.
5. **K-5 — Dal, taban, çalışma kopyası — KAPANDI (CCC-92, Beste 2026-12-08).** Kısa iş dalı (CCC-72 deseni):
   `feature/sce/mod-0192-dl4a-calc-core`, taban MVP-1 hattı yerel ucu `b47e216bf` (`CapacityPlans` yolları main ile hat arasında farksız: `git log origin/main..<hat>` ve tersi bu yollarda boş, 2026-12-08).
   Çalışma kopyası LF ile açılır (`git -c core.autocrlf=false worktree add …`; DocsPathGuard yanlış kırmızısı). Taban commit'i iş
   başlatılırken CT brifinde yazılır.
6. **K-6 — Eşzamanlı iş (CCC-81).** Başlarken SupplyChain'e dokunan başka kod işi koşmuyor olmalı (CCC-90: 0185 DL-2/DL-3, 0183 DL-5 ve
   0187 DL-2'nin arkasında; SupplyChain yeri MOD-0192'ye verildi). Başlangıçta CT ölçer.

## 1. Kapsam

### 1.1 Kapsamda (paket §26.2, §26.6, §26.8)

Saf alan hesabı: bir değerlendirme isteği için talep satırlarını, katsayıları, dönem kapasitelerini ve senaryo düzeltmelerini alıp
**ya** darboğaz listesini **ya da** açık bir "açılmaz" sonucunu döndüren, yan etkisiz, belleğe dayalı bir hesap bileşeni. Girdiler
arayüz/kayıt türleridir (okuyucu dikişi); gerçek okuyucu yoktur.

| # | Ölçüt (paket) | Bu adımda ölçülen kısım |
|---|---|---|
| A-1 | AC-CL01 | `yük(r,p) = Σ grossQuantityBaseUom × katsayı(skuId, r)`; yalnız `Known` satırlar; aynı SKU'nun depoları toplanır (JJ-9); başka haftanın satırı girmez (JJ-7); ondalık, kayan nokta yok; sonuç metni beklenenle bayt bayt aynı |
| A-2 | AC-CL02 | `yük > kapasite` ise tek `CapacityBottleneck` (`shortfall = yük − kapasite`); eşitlik ve altı satır üretmez |
| A-3 | AC-CL03 | Kaydırma yok: iki haftalı örnekte fazla sonraki haftaya geçmez |
| A-4 | AC-CL07 | İstenen kaynaklardan en az birinde katsayısı olan SKU'nun ufuktaki `Missing` / `Unknown` satırı → "açılmaz"; hiçbir istenen kaynakta katsayısı olmayan SKU'nun böyle satırı ret sebebi değildir; katsayısız `(skuId, r)` 0 katkı |
| A-5 | AC-CL08 (yalnız hesap kısmı) | `evaluationMode = Finite` → "açılmaz"; sonsuz gibi hesaplanmaz. Ret kodu C-1'de; bu adım yalnız iç sonuç türünü döndürür |
| A-6 | AC-CL09 | Kullanılabilir kapasite = dönem kapasitesi + aynı `resourceRef`, `period`, `uomId` düzeltmelerinin `availableCapacityDelta` toplamı; başka kaynak/hafta/birim düzeltmesi etkilemez; `constraintRefs` hesaba girmez (hesap alanı okumaz) |
| A-7 | AC-CL13 | Eksi kullanılabilir kapasite kırpılmaz; `availableCapacity` eksi metin, `shortfall` yükten büyük; yükü 0 olan haftada eksi kapasite darboğaz verir |
| A-8 | AC-CL14 | İstenen kaynağın ufuktaki herhangi bir haftası için dönem kapasitesi girilmemişse → "açılmaz" (yük olmasa da); girilmiş `0` girilmiştir; düzeltme girilmemiş kapasitenin yerini tutmaz |
| A-9 | TN-C2 | Ufuk: `weekStart` ∈ [`horizonStart`, `horizonEnd`] (iki uç dahil) olan haftalar hesaba girer (CT, K-4) |

İç sonuç türü (ad CT önerisi): `CapacityCalculationOutcome` = `Computed(IReadOnlyList<CapacityBottleneck>)` | `NotOpened(reason)`,
`reason` ∈ {`FiniteModeNotSupported`, `DemandValueNotKnown`, `PeriodCapacityNotEntered`}. Bu adlar **iç** türdür; HTTP kodu değildir ve
hiçbir yanıta yazılmaz (kodlar C-1'de, paket AC-CL07/08/14).

### 1.2 Kapsam dışı (bağlayıcı)

- Gerçek Demand v2 okuyucusu, Gateway çağrısı, `demand.plans.consume` denetimi (DL-3; G-1 bekler).
- `EvaluateCapacityScenarioHandler`, `CapacityRepository`, `CapacityEvaluationExecutor`, `ConstraintFixtureReader`, `DemandFixtureReader`,
  `Program.cs` ve `DemandConsumerComposition` değişikliği (Adım C; integration-agent bileşimi; F-1 Testing ayrımı).
- `CapacityResource` / `ResourcePeriodCapacity` / `ItemLoadFactor` kalıcılığı, koleksiyonları, yazma uçları, izin anahtarları, ekran
  (Adım B; JJ-12 sözleşmesi donmadan yazılmaz — paket §26.3 "adlar sözleşmeyle birlikte önerilir").
- `docs/analysis/contracts/**` (sözleşmeler; C-1 CT'nin işi, CCC-58), `ocelot.json`, `.antigravity/**`, Auth, Web, resx.
- Yeni hata kodu, yeni olay, yeni denetim satırı (§27 tablosu Adım A'da yazma komutu eklenmediği için değişmez).
- Sonlu kapasite, yük kaydırma, iyileştirici, tüm dönem yük tablosu (paket §26.9).

### 1.3 Kalan dilimin bütünü ve bu adımın yeri

| Adım | İçerik (paket) | Kapı |
|---|---|---|
| **A (bu WP)** | Hesap çekirdeği, okuyucu dikişi, E4 | §0 |
| B | JJ-12 MOD-0192 sözleşmesi (ayrı, sürümlü, tek yazarlı tanım işi) → kalıcılık + yazma uçları + izinler + Gateway + ekran + 7 dil + §24 + §27 satırları (AC-CL04, AC-CL06, AC-CL10) | Sözleşme dondurma; izin anahtarı kaydı (platform sahibi); Gateway rotaları (integration-agent); ekran yolları pakette yok (paket revizyonu ya da CCC-1 benzeri karar) |
| C | DL-3 (AC-CV01…CV07) + gönderimde okuma ve hesap bağlantısı (AC-CL05) + yürütücü + AC-CL08 kodu + AC-CL11/CL12 + F-1 (fikstür okuyucular yalnız `Testing`) + KK-7/CP-24 ekran değişikliği (DL2-1) + F-2 (`NOTES.md:52`) | G-1; C-1 (CCC-58); SANDOP-CAPACITY sabit taşıma (3.0.0 → 3.1.0+); `demand.plans.consume` rol ataması (Ali, XMC-001); `Program.cs` bileşimi ve §22 yeniden sabitleme (integration-agent); E5 Gateway üzerinden gerçek okuma; DL-3 + DL-4 birlikte yayın (JJ-5) |

## 2. Teknik tasarım notu (K-4 — CT, 2026-12-08, bağlayıcı)

- **TN-C1 ondalık.** CT önerisi: `System.Decimal`, `CultureInfo.InvariantCulture` ile ayrıştırma; çarpım ve toplam yuvarlamasız; çıktı
  metni yayımlı `^-?\d+(\.\d+)?$` desenine uyar. **Ölçek (S-1, CT kararı):** çıktı metni normalleştirilir — sondaki sıfırlar ve
  tek başına kalan nokta atılır (`80.000` → `80`, `80.50` → `80.5`, `-0` → `0`); değer kesilmez ya da yuvarlanmaz. Testler bayt bayt.
  Taşma (28 basamak) olursa "açılmaz" değil, açık bir iç hata; sessiz yuvarlama yok.
- **Dönem metni (JJ-7).** Bugünkü fikstür `2027-W03` kullanır (`CapacityEvaluationExecutor.cs:13`). Demand v2 taslağı `weekNumber`
  (1–52), `weekStart`, `weekEnd` taşır (`services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:1093-1104`).
  **CT kararı (S-2):** Adım A dönem metni **üretmez**; dönem anahtarı satırın `weekStart`'ıdır (`DateOnly`), kapasite ve düzeltme
  girdileri de `weekStart` ile eşleşir. Metin biçimi (ISO `YYYY-Www`, 53. hafta) Adım C'de G-1 sözleşmesiyle yazılır; MOD-0188'e soru
  olarak kalır.
- **Birim.** Katsayı "SKU'nun temel biriminin bir birimi başına kaynağın kapasite birimi"; birim dönüşümü yok (paket §26.2 CT önerisi).
  Düzeltmenin `uomId`'si kaynağın birimi değilse hesap o düzeltmeyi kullanmaz; senaryo oluşturmada 422 (TN-C8) Adım C'dedir.

## 3. İzinli dosyalar (paket §5 Repo Scope içinde)

| Yol | Tür |
|---|---|
| `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/CapacityPlans/CapacityLoadCalculator.cs` | yeni (ad CT önerisi) |
| `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/CapacityPlans/CapacityCalculationInputs.cs` | yeni: talep satırı, katsayı, dönem kapasitesi, sonuç türleri |
| `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/CapacityPlans/CapacityLoadCalculatorTests.cs` | yeni |

Başka her yol dokunulmazdır. Var olan `CapacityBottleneck` kaydı (`Domain/Features/CapacityPlans/CapacityEvaluation.cs:3`) okunur,
değiştirilmez. Bir dosya daha gerekirse dur, CT'ye yaz.

## 4. Kurallar, test, sabotaj ve ölçüm

### 4.1 Kurallar

- Kayan nokta yok (`double`/`float` yasak); `decimal` ve değişmez kültür.
- Girdi türleri r1 §16 yasak adlarını alan adı olarak kullanmaz (`DemandQuantity`, `ForecastSeries`, `Confidence`, `DemandConfidence`,
  `Quantity`, `Series`); talep satırı alanı Demand v2 adını taşır (`GrossQuantityBaseUom`). Hesap çekirdeği hiçbir şey saklamaz.
- `TenantId` / `LegalEntityId` hesaba girmez (saf hesap); kapsam süzgeci Adım B/C'nin depolarındadır. Üretim kodunda sabit kiracı yok.
- Kullanıcıya görünen metin yok (yerelleştirme gerekmez).

### 4.2 AC → test eşlemesi

| Ölçüt | Test (en az) |
|---|---|
| A-1 | iki depolu SKU; iki SKU tek kaynak; başka hafta satırı; bayt bayt ondalık metin |
| A-2 | yük > kapasite tek satır; yük = kapasite satır yok; yük < kapasite satır yok |
| A-3 | iki hafta: 1. aşar, 2. boş; 2. için satır yok |
| A-4 | katsayılı SKU `Unknown` → NotOpened; katsayısız SKU `Missing` → hesap sürer; katsayısız çift 0 katkı |
| A-5 | `Finite` → NotOpened(`FiniteModeNotSupported`), girdiler okunmadan |
| A-6 | pozitif düzeltme darboğazı kapatır; negatif açar; başka kaynak/hafta/birim etkisiz; `constraintRefs` değeri farklı iki senaryo aynı sonuç |
| A-7 | eksi kullanılabilir; yük 0 + eksi kapasite → satır, `shortfall` = |kapasite| |
| A-8 | girilmemiş hafta (yük yok) → NotOpened; girilmiş `0` → hesap; yalnız düzeltme satırı olan hafta → NotOpened |
| A-9 | ufuk dışı `weekStart` satırı yüke girmez |

### 4.3 Sabotaj (koruma kaldır → kırmızı, geri koy → yeşil; paket §26.7)

Çarpma toplamaya (A-1); yalnız ilk depo toplanır (A-1); eşitlik darboğaz sayılır ya da `shortfall` işareti ters (A-2); fazla sonraki
haftaya eklenir (A-3); `Unknown` 0 sayılır (A-4); katsayısız SKU hata verir (A-4); `Finite` sonsuz gibi hesaplanır (A-5); düzeltme
eklenmez ya da başka haftaya eklenir (A-6); farklı birimli düzeltme uygulanır (A-6); kapasite sıfıra kırpılır (A-7); girilmemiş kapasite
0 sayılır ya da hafta atlanır (A-8); girilmiş `0` "girilmemiş" sayılır (A-8); düzeltme girilmemiş kapasitenin yerine sayılır (A-8).
Her sabotajın kırmızı test adı ve geri dönüş yeşili rapora yazılır.

### 4.4 Ölçüm komutları (filtresiz; dilim başı + dilim sonu)

- SupplyChain test projesinin **tam** koşusu (filtre yok — CT kuralı), süitin kendi replika kümesiyle (27022, venv pymongo; LF çalışma
  kopyası). Çıktı dosyaya yönlendirilir, boru yok. Başlangıçtaki kırmızılar taban sayılır ve aynı gün main'de ölçülür.
- Komutun tam metni iş başlatılırken CT brifinde verilir (makinedeki tarif; uydurulmaz).

## 5. Rapor (beş satır + ekler)

1. Paket LF sha256 (K-1) ve taban commit'i. 2. Değişen dosyalar (yalnız §3). 3. Test sayıları başlangıç/son (geçen/kalan/atlanan) ve
taban kırmızıları. 4. Sabotaj tablosu (§4.3). 5. Açık kalanlar ve CT'ye sorular. Push / PR yok.

## 6. Açık sorular (sahip: Beste, CT önerisiyle)

| # | Soru (sade) | CT önerisi | Durum |
|---|---|---|---|
| S-0 | DL-4 adımlara bölünsün mü; Adım A (hesap çekirdeği) şimdi SupplyChain yerine başlasın mı? (K-3) | Evet | **kapandı CCC-91** |
| S-1 | Hesaplanan sayının metin biçimi: sondaki sıfırlar ne olsun? (TN-C1) | Normalleştir (sondaki sıfır yok, `80`/`80.5`); test bayt bayt | **kapandı (CT, §2)** |
| S-2 | Hafta metni ISO hafta yılıyla mı yazılsın (`2027-W03`)? 53. hafta? (JJ-7) | Adım A metin üretmez (`weekStart` anahtarı); biçim Adım C'de G-1 ile → MOD-0188'e soru | **Adım A için kapandı (CT, §2)**; Adım C'de açık |
| S-3 | Adım B için JJ-12 sözleşmesini kim, ne zaman yazar? | CT, C-1 ile paralel (CCC-58 deseni); Beste onaylar | açık (TBD) |
| S-4 | Kapasite planı UUID kutusu → seçici (CCC-1/CCC-2): SANDOP-CAPACITY'de kapasite planı listeleme işlemi yok; CCC-1 "yeni servis ucu bu istisnaya girmez" | Ayrı karar; C-1'e liste işlemi eklensin mi Beste sorulur | açık (TBD) |
