# WP-0184-DL3 — MOD-0184 Carrier Management DL-3: taşıyıcı için olay üretilmediğinin ölçümü + manifest testleri M-01…M-08 (yalnız test)

Tarih: 2026-12-04 · Veren: CT (MVP-6 CT / merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-6)
Durum: **hazır (ready) — 2026-12-07 CT ölçümü, `origin/main` @ `fa6b5d517`:** K-1 paket LF sha `a0e1362a…de77`, `approvals.tsv` satır 150 `approve` (tek satır); K-2 MOD-0186 DL-6 KABUL (`ct-kabul-01.md` + canlı tur `ct-canli-tur-01.md` RC-8; S-1 → Beste 2026-12-04: DL-3 sıradaki kod işi); K-3 dal `feature/sce/mod-0184-dl3-carrier-tests`, taban `fa6b5d517`, `merge-base --is-ancestor 9ecce653c` çıkış 0 (S-2 kesinleşti); K-4 beş dosyanın LF sha256'sı tablodakiyle aynı. Ek A (BBB-3) bu dilimin kapsamındadır.

- Modül: **MOD-0184 — Carrier Management**, servis `Diten.SupplyChainService` (5066, AGENTS.md §3), kiracı modülü. Gateway 5000 ve
  `ocelot.json` bu WP'nin kapsamında **değildir** (yeni uç yok).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0184-carrier-management.md` **r1b**, LF sha256
  `a0e1362a74e8ebfdc7b30c1d7003740f55430b463de6ac29b72709199918de77` (CT ölçümü 2026-12-04: `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `600d5ec27`; CT çalışma ağacı @ `380ce222b` aynı bayt; 686 satır). Künye `status: ready-for-dev`, `approval_status: pending`
  (künye alanı onay satırından önce yazıldı; geçerli onay aşağıdaki satırdır — açık soru S-6).
- Onay: `origin/main`'deki `execution/approvals/approvals.tsv` **satır 150** — sha `a0e1362a…de77`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-12-02 (satır commit'i `ff5f816de`; `main`'e PR #481 ile girdi, birleştiren GMG-ERP,
  merge commit `9ecce653c`, 2026-12-03). Satırın notu: "paketin ilk onay satırı (Revizyon 1b); DL-3 yalnız test". Bu paket yolu için tek satırdır.
  İnceleme: `execution/approvals/reviews.tsv` satır 509 → `docs/records/reviews/MOD-0184/2026-12-02-a0e1362a.md` (**UYGUN**, açık engel 0);
  önceki tur satır 508 → `2026-12-02-d38f5bd7.md` (KOŞULLU, F-1…F-6, kapanışı paket §33.8).
- Karar kayıtları: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-02.md` **SS-8** (testler var olan `Carriers/` test klasörüne;
  CT WP'yi ve kuyruk satırını yazar; kod sırası değişmez, önce MOD-0186 DL-6); dal deseni `ct-owner-decisions-2026-12-02-04.md` **AA-12**
  (MVP-6 işleri `origin/main`'den kısa dal); genel kod sırası `ct-owner-decisions-2026-12-03-07.md` **LL-4**.
- Dilim: **DL-3** (paket "Teslim dilimleri" satır 39), kanıt seviyesi **E4**, **yalnız test**. Kapsar: §33.2 Test A, §33.3 M-01…M-08,
  §33.4 AC-CR01…AC-CR04, §33.5 CR-S1…CR-S11. Kapanış hedefi: §16 üçüncü madde (satır 137, "no Carrier event is invented" — bugün PARTIAL) ve
  §31 açık boşluk 2 (satır 498, M-02 / M-03 iki yönlü testler yok).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz,
  kendin çözme. Bu WP push, PR, `.antigravity/**` ya da `ocelot.json` değişikliği izni değildir.

Önek: `S = services/Diten.SupplyChainService/src/Diten.SupplyChainService.`, `T = services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

1. **K-1 — Paket sha'sı ve onay satırı.**
   `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0184-carrier-management.md | tr -d '\r' | sha256sum` →
   `a0e1362a…de77`; raporun ilk satırına yaz. `approvals.tsv`'de bu paket yolu için **son** satır: 2. sütun `a0e1362a…de77`, 3. sütun `approve`
   (bugün `main` satır 150; satır numarası dala göre değişir, sha'yla eşle). Sha farklıysa ya da aynı yol için sonradan başka satır yazılmışsa **dur**.
2. **K-2 — Sıra (SS-8).** MOD-0186 DL-6 (WP-0186-DL6) CT tarafından kabul edilmiş ve kabul kaydı yazılmış olmalı. Bugün (2026-12-04) DL-6 kodu
   yazılmadı. LL-4 listesi MOD-0184 DL-3'ü adlandırmaz; DL-3'ün DL-6'dan hemen sonra mı, LL-4 listesinin neresinde mi geldiği **TBD** (S-1).
   CT bu WP'nin durum satırını "hazır" yapmadan kod yok.
3. **K-3 — Kısa dal (AA-12 deseni).** Dal **CT tarafından** `origin/main`'den açılır; geliştirici dal açmaz. Önerilen ad
   **`feature/sce/mod-0184-dl3-carrier-tests`** (S-2). Taban, CT'nin verdiği `origin/main` commit'idir (`<taban>`); doğrula (çıkış 0):
   `git merge-base --is-ancestor 9ecce653c HEAD` (onay satırı tabanda). Dal ana checkout'un hat dalı
   (`feature/sce/mod-0173-inventory-ledger-valuation`) **değildir**; o dala DL-3 commit'i girmez.
4. **K-4 — Ölçülen üretim dosyaları değişmemiş olmalı.** Paket §33.1 ölçümü `170cc09a2`'dedir; CT `170cc09a2..600d5ec27` aralığında aşağıdaki
   yollarda fark ölçmedi (2026-12-04). `<taban>`'da LF sha256 aynı olmalı; değilse satır atıflarını yeniden ölç, farkı rapora yaz, CT'ye sor:

   | Dosya | LF sha256 (`origin/main` @ `600d5ec27`) |
   |---|---|
   | `S.Persistence/Features/Carriers/CarrierRepository.cs` | `760af67636df272f66207cf4529fa2dbd4f9cd674521b6d9805cad83a25714d2` |
   | `S.Api/ModuleRegistration/CarrierManagementManifestProvider.cs` | `b34fa074e4e028d71c85890f711b4478205763f9ed84ce164d9c258ef9e12089` |
   | `S.Infrastructure/Features/Carriers/CarrierPermissions.cs` | `a4a2886358846808f8575eb5a393c913b1b93ceceebb43e4e340e5db171d5ea2` |
   | `T/Carriers/CarrierContractTests.cs` (yazılacak) | `953826277becc4c94abfc2eee3163a36fbb8ed9ff231314bb18081f19980fd4f` |
   | `T/Carriers/CarrierManagementManifestProviderTests.cs` (yazılacak) | `c6f5222569d2a207418f710bc1cc13097be595a3f62134be659dd05a8431a03a` |

5. **K-5 — LF worktree.** Derleme, test ve sabotaj **ana checkout'ta yapılmaz** (Inventory 5067 oradan `dotnet watch` ile koşar). İki ayrı worktree:
   (a) dal worktree'si `git -c core.autocrlf=false worktree add <yol> feature/sce/mod-0184-dl3-carrier-tests` (commit'ler burada);
   (b) sabotaj için ayrık worktree `git -c core.autocrlf=false worktree add --detach <yol> <dilim-sonu>` (sabotaj commit edilmez).
   Kanıt: `git ls-files --eol` örneğinde `w/lf`. CRLF kopyada DocsPathGuard ve sözleşme özetleri yanlış kırmızı verir.
6. **K-6 — Ortam (WP-0186-DL6 §0 madde 7 tarifi, aynen):** ana checkout'ta derleme / test **yok** (Inventory 5067 oradan `dotnet watch` ile koşar);
   derleme, test ve sabotaj **ayrık (detached) worktree**'de, **LF** checkout ile (`git -c core.autocrlf=false worktree add --detach …`; CRLF kopyada
   DocsPathGuard ve sözleşme özetleri yanlış kırmızı verir). `INVENTORY_TEST_MONGO` boş, 27017 kullanılmaz. SupplyChain takımı kendi mongod'unu
   açmaz: sekiz değişken (`MOD0183_TEST_MONGO`, `MOD0184_TEST_MONGO`, `MOD0185_TEST_MONGO`, `MVP6_MOD0190_MONGO_URI`, `MVP6_MOD0192_MONGO_URI`,
   `RETURNS_MONGO_URI`, `CLAIMS_TEST_MONGO`, `SUPPLYCHAIN_COMPOSITION_GUARD_MONGO_URI`; `scripts/test-env/supplychain-ci-mongo.sh:30-39`) tek üyeli
   replica set'e (`C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe`, `--replSet`, `--setParameter enableTestCommands=1`, port **27022+**, yalnız
   loopback) bağlanır — WP-0183-DL8 §2 madde 4 tarifi. `Diten.AuthService.AccountKindAcceptanceHost.Tests` koşulmaz.
   (DL-3 için: Test A `MOD0184_TEST_MONGO` ister, veritabanı `diten_mod0184_tests`, `T/Carriers/CarrierContractTests.cs:24-26`; paylaşılan
   geliştirme veritabanı kullanılmaz — paket §33.6.)
7. **K-7 — Dilim başı taban koşusu** (§4.3) koşulmadan test yazılmaz; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır.
8. **K-8 — Paketi oku (r1b satır numaralarıyla, özet yetmez):** Teslim dilimleri 33-41 (DL-3 satır 39); §16 satır 133-139 (üçüncü madde 137);
   §31 Identity / Pages / Actions 440-464, Tests 476-489, Open gaps 495-499; §33 tamamı 587-686 (§33.1 ölçüm 591-602, §33.2 604-614,
   §33.3 616-629, §33.4 631-636, §33.5 638-654, §33.6 656-661, §33.7 663-671, §33.8 673-686). Emsal:
   `T/ModuleRegistration/RoutingLoadPlanningManifestProviderTests.cs` (M-01…M-08 ayrı `[Fact]`, sabitler yansıtmayla).

## 1. Kapsam — yalnız test

### 1.1 İzinli dosyalar (paket §33.6 — başka yol yok)

| # | Dosya | DL-3 değişikliği |
|---|---|---|
| T1 | `T/Carriers/CarrierContractTests.cs` | Test A eklenir (§2.1); var olan testler değişmez. Gerekirse dosya içi özel yardımcı (koleksiyon sayımı) |
| T2 | `T/Carriers/CarrierManagementManifestProviderTests.cs` | Var olan tek test (`Declares_exact_tenant_page_and_three_existing_permissions`) kaldırılır; M-01…M-08 sekiz ayrı `[Fact]` (§2.2). Kaldırılan testin her iddiası M-01 / M-05'te karşılanır |

Yer kararı: SS-8 — testler var olan `Carriers/` klasöründe; §31 kimlik tablosundaki önerilen `ModuleRegistration/` yolu kullanılmaz (paket AÇ-2).

**Değişmez (bağlayıcı):** üretim kodu tamamen — `CarrierRepository.cs`, `CarrierManagementManifestProvider.cs`, `CarrierPermissions.cs`,
`CarrierContractError.cs`, `ContractErrorCodes.cs`, servis `Program.cs`, `.csproj`; sözleşme (`SHIPMENT-BUNDLE`, `docs/analysis/contracts/**`);
manifest, izin sabitleri, hata kodları, ekran (`frontend/**`); `T/Common/**` yardımcıları; `T/ModuleRegistration/**` (emsal yalnız okunur);
`services/Diten.Building.Blocks/**`; `gateway/**`, `ocelot.json`; `.antigravity/**`.

**Üretim hatası:** bir test üretim hatası gösterirse dilim **durur** ve CT'ye kanıtla yazılır; DL-3 içinde üretim kodu düzeltilmez (§33.6).
**XMC-001:** başka modülün dosyasında (Loads, Returns, Claims, Capacity, S&OP, Shipment) kırmızı ya da değişiklik gerekirse **dur**, CT'ye yaz.

### 1.2 Kapsam dışı

§31 açık boşluk 1 (denetleyici rota kaymasını ölçen test; M-04 sabit küme karşılaştırır, paket F-3) ve açık boşluk 3 (R-02…R-04); W-01…W-04;
Audited Events tablosu (§33.6: yazma komutu değişmez; tablo bu paketin yazma komutu değiştiren ilk işinde zorunlu); ekran ve canlı tur;
dev'e dağıtım.

## 2. Testler

### 2.1 Test A — taşıyıcı için olay üretilmez (AC-CR01; paket §33.2) — **gerçek MongoDB çoğaltma kümesi zorunlu**

- Yer: T1. Ad (paket önerisi): `No_carrier_lifecycle_event_is_written_for_create_transition_replay_or_refusal`.
- Host: dosyadaki var olan `Factory` (`WebApplicationFactory<Program>`, gerçek `CarrierRepository`, işlemli yazım); `MOD0184_TEST_MONGO`,
  veritabanı `diten_mod0184_tests`. Sahte depo, bellek içi Mongo ya da testin kendi yazım kopyası **yasak** (Çekirdek 10).
- Adımlar (tek yeni kiracı + şirket, `_tenant` / `_le`): oluşturma **201** → `Active→Suspended` **200** → `Suspended→Active` **200** →
  `Active→Retired` **200** → oluşturmanın aynı anahtarla tekrarı (`idempotentReplay: true`) → `Retired→Active` **422 `INVALID_CARRIER_TRANSITION`**
  → aynı anahtar, değişmiş gövde **409 `IDEMPOTENCY_KEY_REUSED`**. Her adımın durum kodu ayrıca iddia edilir.
- Ölçüm (doğrudan veritabanından; üç madde **üç ayrı iddia**, iletileri madde numarasını taşır):
  1. Koleksiyon adları **adımlardan önce** ve **sonra** veritabanından okunur (sabit liste yok); taranan küme iki okumanın **birleşimi**. Adında
     `outbox` geçen her koleksiyonda (`central_audit_outbox` hariç) sonraki belge sayısı = önceki (önce olmayanın öncesi 0); hiçbir belgenin JSON'u
     taşıyıcı kimliğini ya da test kiracı kimliğini içermez; önce olmayan bir outbox koleksiyonunun sonra var olması tek başına kırmızı (boş olsa bile).
  2. Test kiracısının belgeleri yalnız `carriers`, `carrier_idempotency`, `carrier_audit`, `central_audit_outbox`'ta; birleşimdeki öteki her
     koleksiyonda `TenantId` = test kiracısı olan belge sayısı 0.
  3. `central_audit_outbox`'ta bu kiracı için **tam 4** kayıt (oluşturma + üç geçiş), `SourceModule = carrier-management`, `RequestType`
     `CreateCarrierCommand` ya da `ChangeCarrierStatusCommand`; tekrar, ret ve çatışma kayıt bırakmaz.
- **"Önce" okuması:** host ayağa kalktıktan **sonra** alınır (istemci oluşturulmuş, şema hazırlığı bitmiş). Başka modülün şema hazırlığı
  koleksiyonu adımlar sırasında açıyorsa (madde 1 yanlış kırmızı) testi gevşetme — **dur**, CT'ye kanıtla yaz (risk R-1, S-4).
- Paralellik: test derlemesinde `CollectionBehavior(DisableTestParallelization = true)` var (`T/Loads/LoadContractTests.cs:30`); Test A buna dayanır.
  Bu öznitelik değişmez.

### 2.2 Test B — manifest testleri M-01…M-08 (AC-CR02; paket §33.3) — **MongoDB gerekmez** (saf birim testi)

Yer: T2. Biçim emsaldeki gibi: her M satırı kendi `[Fact]`'i, yorum `// M-0n`; `CarrierPermissions`'ın `public const string` alanları **yansıtmayla**
okunur (elle liste değil). Sağlayıcı sabitleri değil kendi özel metinlerini kullanır (`CarrierManagementManifestProvider.cs:7-9`); kaymayı yalnız
M-02 / M-03 yakalar.

| ID | Önerilen test adı | İddia (paket §33.3 satır 622-629) |
|---|---|---|
| M-01 | `M01_Identity_is_exactly_the_pack_values` | `carrier-management` / `CarrierManagement` / `Carrier Management` / `SupplyChainExecution` / `DitenSupplyChainService` / `1.0.0` / `IsTenantAssignable=true` / `IsBaseline=false` / `SortOrder=400` / `Icon=bx-truck` |
| M-02 | `M02_Every_manifest_key_is_a_reflected_constant` | yansıyan sabit sayısı **3**; her sayfa `RequiredPermission`'ı, her eylem `PermissionKey`'i ve varsa her `ApiPermissions` anahtarı bir sabit |
| M-03 | `M03_Every_reflected_key_is_declared` | her sabit manifestte (sayfa, eylem ya da `ApiPermissions`); gerekçeli yalnız-API listesi **boş**; `ApiPermissions` boş ya da `null`. M-02 ile birlikte: manifest anahtar kümesi = sabit kümesi |
| M-04 | `M04_Route_set_equals_the_carrier_view_route` | manifest rotaları = `{ /SupplyChain/Carriers }`, sayılar eşit, iki yönde (sabit küme; denetleyiciyi okumaz — F-3) |
| M-05 | `M05_Page_and_actions_equal_the_pack_table` | sayfa `CARRIERS` / `Carriers` / `List` / 10 / `supplychain.carriers.read`; eylemler tam olarak `CREATE` / `Create` / `supplychain.carriers.create` / `Toolbar` / tehlikesiz ve `CHANGE_STATUS` / `Change Status` / `supplychain.carriers.status.change` / `RowAction` / tehlikesiz; `IsToolbarAction` / `IsRowAction` yerleşimle tutarlı |
| M-06 | `M06_Codes_and_routes_are_unique_case_insensitive` | sayfa kodları, rotalar ve sayfa başına eylem kodları büyük / küçük harf duyarsız tekil |
| M-07 | `M07_Exactly_one_navigation_page_without_parent` | gezinmede görünen tam bir sayfa (`CARRIERS`), üstü yok; öteki her sayfanın üstü var |
| M-08 | `M08_Every_route_is_tenant_and_none_is_platform` | her rota `/SupplyChain/` ile başlar; hiçbiri `/Platform/` ile başlamaz |

Test adları öneridir; paket adları bağlamaz, M kimliği bağlar (yorum + ad öneki).

## 3. Kurallar

- **Kiracı (Çekirdek 2):** Test A tek yeni kiracı / şirketle koşar; ölçüm `TenantId` süzgeciyle yapılır. Var olan `TwoByTwoScopes…` (404) testi değişmeden yeşil.
- **Yetki / dil / ekran:** değişmez (yalnız test).
- **Denetim (AUD-001):** yazma komutu değişmez; Test A madde 3, merkezi kayıt sayısını **ölçer**, değiştirmez.
- **Korunan yollar (Çekirdek 6):** `.antigravity/**`, `ocelot.json`, `_Layout.cshtml`, Archive, `services/Diten.Building.Blocks/**` dokunulmaz.
- **Git (GIT-002):** `main`'e commit / push yok; stage **yalnız açık dosya yoluyla** (`git add -A` / `git add .` yok); hook / imza atlanmaz;
  yıkıcı komut yok. Yerel commit serbest, iletiler `test(sce): MOD-0184 DL-3 — …`. **Push ve PR yok** — Beste'nin açık onayıyla, öncesinde
  `origin/main` merge'i (merge commit; squash / rebase yok); PR'ı kim açar ve birleştirme kimde — S-3.
- **Commit sırası (öneri):** (1) T2 — M-01…M-08; (2) T1 — Test A. Her commit derlenir; SupplyChain takımı yeni kırmızısız.

## 4. Sabotaj ve ölçüm

### 4.1 Sabotajlar (paket §33.5 — hepsi **üretim koduna**; satırlar `origin/main` @ `600d5ec27`)

Ayrık worktree'de (K-5 b). Her biri: değişiklik → kırmızı test adı + çıktı özeti → **bayt-eşit geri al** (dosyanın LF sha256'sı önce = sonra, K-4
tablosu) → yeşil; `git status` temiz. Hiçbiri commit'e girmez. Testin kendi kopyasını bozmak sabotaj sayılmaz (Çekirdek 10).

| # | Üretim dosyası:satır | Geçici değişiklik | Kırmızı olması gereken (AC) |
|---|---|---|---|
| CR-S1 | `S.Persistence/Features/Carriers/CarrierRepository.cs:81-86` | `carrier_audit` yazımından (`:81-85`) sonra aynı işlemde yeni `carrier_outbox` koleksiyonuna bir olay satırı (`TenantId`, `CarrierId`, `EventType=CarrierCreated`) | Test A madde 1 ve 2 (AC-CR01) |
| CR-S2 | aynı yer | aynı satır, **kiracı alanı olmadan**, var olan `sce_shipment_outbox`'a | Test A madde 1 (sayı / koleksiyon değişimi; belgede taşıyıcı kimliği) |
| CR-S3 | `CarrierRepository.cs:86` | yalnız geçişte (`id` dolu) `central_audit_outbox`'a ikinci kayıt: önce ikinci `CentralAuditTransaction.EnlistAsync` çağrısı; Building.Blocks yinelemeyi yutuyorsa (ikinci kayıt oluşmuyorsa) aynı işlemde doğrudan bir kopya belge eklenir — hangisi kullanıldıysa rapora | Test A madde 3 |
| CR-S4 | `S.Api/ModuleRegistration/CarrierManagementManifestProvider.cs:9` | `supplychain.carriers.status.change` → `supplychain.carriers.status.update` | M-02 (ve M-03) |
| CR-S5 | `S.Infrastructure/Features/Carriers/CarrierPermissions.cs:6` sonrası | dördüncü sabit `Export = "supplychain.carriers.export"` | M-03 (ve M-02 sayı denetimi) |
| CR-S6 | `CarrierManagementManifestProvider.cs:38` | `Icon` değiştirilir | M-01 |
| CR-S7 | `CarrierManagementManifestProvider.cs:21-36` | ikinci bir sayfa eklenir | M-04 (ve M-07) |
| CR-S8 | `CarrierManagementManifestProvider.cs:35` | `CHANGE_STATUS` için `IsDangerous: true` | M-05 |
| CR-S9 | `CarrierManagementManifestProvider.cs:34-35` | bir eylem kodu yinelenir | M-06 (M-05 de kırmızı olabilir) |
| CR-S10 | `CarrierManagementManifestProvider.cs:29` | `IsNavigationVisible: false` | M-07 |
| CR-S11 | `CarrierManagementManifestProvider.cs:26` | rota `/Platform/Carriers` | M-08 (M-04 de kırmızı olabilir) |

Beklenen yan kırmızılar (bilgi; rapora adıyla): CR-S4…CR-S11 `T/Carriers/CarrierModuleRegistrationHostedServiceTests.cs` ve
`T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs`'i de kırmızı yapabilir; CR-S1…CR-S3 var olan merkezi kayıt testini
(`CarrierContractTests.cs:371`) kırmızı yapabilir. Yan kırmızı, hedef testin kırmızısının yerine geçmez: tabloda adı geçen test kırmızı olmalıdır.

### 4.2 AC → kanıt

| AC | Kanıt |
|---|---|
| AC-CR01 | Test A yeşil (gerçek replica set, port ve değişken rapora); CR-S1…CR-S3 kırmızı → geri al → yeşil |
| AC-CR02 | M-01…M-08 sekiz ayrı test yeşil; CR-S4…CR-S11 |
| AC-CR03 | §4.1 tablosu tam: her satır komut, kırmızı test adı, geri alma sha256, yeşil |
| AC-CR04 | `git diff --name-only <taban>..<dilim-sonu>` yalnız T1 ve T2; K-4 tablosundaki üç üretim dosyasının sha'sı dilim sonunda aynı; SupplyChain takımının tamamı koştu |

### 4.3 Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- **SupplyChain:** `dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests` (`~filter` yok; K-6 değişkenleri; çıktı dosyaya,
  boruya verilmez). Sabotaj koşuları hedef test adıyla süzülebilir; kabul koşusu filtresizdir.
- **Mimari:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests` — dilim başı ve sonu sayıları aynı (yalnız test değiştiği için değişmemeli).
- **Kapsam kanıtı:** `git diff --stat <taban>..<dilim-sonu>`; K-4 üretim dosyalarının LF sha256'sı dilim sonunda.
- **Taban kırmızıları:** adıyla; aynı gün `origin/main`'de ölçülerek DL-3'ten bağımsız olduğu gösterilir (CT tam takım kuralı).

## 5. Teslim raporu (bu sırayla)

1. Paket sha256 (K-1) ve onay satırı (satır no + sha); `<taban>` ve `git merge-base --is-ancestor 9ecce653c HEAD` çıktısı; dal adı.
2. K-2 kaydı: MOD-0186 DL-6 kabul kaydının yolu (CT'nin verdiği).
3. K-4: beş dosyanın LF sha256'sı tabanda (tabloyla aynı mı).
4. Ortam: mongod yolu, port, replica set adı, sekiz değişkenin adı (değer değil), worktree yolları ve LF kanıtı (`git ls-files --eol` örneği).
5. Commit listesi (SHA + ileti) ve `git diff --stat <taban>..<dilim-sonu>`.
6. Takım sayıları dilim başı / sonu: SupplyChain, mimari (geçen / kalan / atlanan); kırmızılar adıyla; taban kırmızılarının `main` ölçümü.
7. AC tablosu AC-CR01…AC-CR04 — test adı + sonuç; Test A'nın üç maddesi ayrı satır; M-01…M-08 ayrı satır.
8. Sabotaj tablosu CR-S1…CR-S11: dosya:satır, değişiklik, kırmızı test adı + çıktı özeti, yan kırmızılar, geri alma sha256 (önce = sonra), geri yeşil.
9. Üretim hatası gözlemi varsa (dilim durdu mu), XMC-001 bulguları, S-4 (şema hazırlığı) gözlemi.
10. Açık noktalar ve CT'ye sorular.

## 6. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| S-1 | DL-3'ün kod sırasındaki yeri: MOD-0186 DL-6'dan hemen sonra mı, yoksa LL-4 listesindeki (DL-6 → MOD-0191 DL-2 → MOD-0188 DL-3 → MOD-0189 DL-2 → MOD-0023-FU05 DL-1 → MOD-0187 + MOD-0185 DL-2) belli bir işten sonra mı? SS-8 yalnız "önce DL-6" der | Beste | **TBD** — CT önerisi: DL-6 kabulünden hemen sonra (yalnız test, başka dilimle dosya çakışması yok) |
| S-2 | Dal adı `feature/sce/mod-0184-dl3-carrier-tests` ve tabanı (`origin/main` commit'i) | CT | öneri; CT dalı açınca kesinleşir |
| S-3 | Push / PR: AA-12 kısa dalı için push izni, PR'ı kim açar (geliştirici tarafı mı, CT mi), birleştirme Ali'de mi (merge commit) | Beste; birleştiren Ali (GMG-ERP) | **TBD** — RR-3 deseni (yazar açar, Ali birleştirir) öneri; izin yalnız bu dal için |
| S-4 | Test A madde 1 "önce" okumasının zamanı: başka modülün şema hazırlığı outbox koleksiyonlarını tembel açarsa yanlış kırmızı riski (R-1) | CT | testi gevşetmek yok; gözlenirse CT, "önce" okumasını host ısındıktan sonraya almayı ya da paketin yorumunu karara bağlar |
| S-5 | M-04'ün denetleyici rotasını okumaması (sabit küme) — §31 açık boşluk 1 açık kalır | CT | kapsam dışı (paket F-3); ayrı iş olarak izlenir |
| S-6 | Paket künyesi `approval_status: pending` iken onay satırı `main`'de (PR #481, GMG-ERP) | CT | gövde onaylı baytlardır; künye düzeltmesi paket sha'sını değiştirir → yalnız sonraki revizyonda, ayrı onayla |
| S-7 | Kuyruk satırının yeri | CT | **kapalı** (CT 2026-12-04) — satır kayıtlı sce-mvp6 kuyruğuna yazıldı: `docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv` **Q506** (`execution/delivery/ct-queue-registry.tsv`), durum OPEN, bağımlılık MOD-0186 DL-6 CT kabulü |

## 7. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Test / kanıt:** `status-reporting-and-evidence`, `dev-runbook`; kendi kaydı testleri için DCP-009 §21 (M-01…M-08).
- **Denetim:** `audit-trail-standard` (AUD-001; yalnız ölçüm, yazma komutu değişmez).

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.

## Ek A — "Ekle" penceresinin tüzel kişilik varsayılanı (sahip kararı BBB-3, 2026-12-04)

- **Kaynak:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-11.md` BBB-3. MOD-0186 iade ekranında bulunan kusurun (CT-T2) aynısı bu ekranda canlıda ölçüldü (2026-12-04, salt okunur): sayfa süzgecinde GMG seçiliyken "Taşıyıcı Ekle" penceresi tüzel kişiliği listenin ilk öğesiyle (AZERBAIJAN RO) açıyor.
- **Kök neden (teşhis):** `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Carriers/index.js` ~:254 seçimi yalnız `option.selected = true` ile yapıyor; ~:408 `form.reset()` select'i varsayılan seçili seçeneğe (yok → ilk öğe) döndürüyor.
- **Kapsam (bu dilimin öteki kapsamından ayrı ve dar):** reset'ten sonra formun tüzel kişilik alanı sayfanın seçili kapsamına ayarlanır; düzenleme penceresi davranışı değişmez. Çözüm MOD-0186 İş A'daki düzeltmeyle aynı yaklaşımı izler (İş A teslim raporuna bakın).
- **İzinli dosyalar (ek):** yukarıdaki `index.js` ve bu davranışı ölçen tek bir Web JS testi (vitest). Başka dosya bu ek kapsamında değişmez.
- **Kabul:** yeni test düzeltmeyle yeşil, düzeltme geri alınınca kırmızı (sabotaj; sha256 önce = sonra). Canlı turda süzgeç GMG iken pencere GMG ile açılır.
- **Not:** Bu ek, dilimin ana kapsamının ("yalnız test") sahip kararıyla bilinçli genişletilmesidir; yalnız bu kusuru kapsar.
