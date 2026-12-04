# WP-0140-CURSOR-FIX-01 — `listSuppliers` imleç sayfalaması: her tedarikçi tam bir kez

> **TASLAK — başlama kapısı KAPALI** (Bölüm 1): yol (AAA-1, B) ve onay biçimi (AAA-2) kararlandı; kalan kapılar sözleşme sürümü
> (K-3), dal (K-4) ve karar kaydının `main`'e girmesi (G-2). Bu belge kod, commit, push ya da dağıtım izni değildir.

- **Kimlik:** WP-0140-CURSOR-FIX-01 · **Modül:** MOD-0140 Supplier Onboarding (KYC/Sanctions/Docs) (procurement,
  `Diten.ProcurementService`, kiracı modülü). Kimlik ön kontrolü:
  `verify_module_id.py . --check-id MOD-0140 --name "Supplier Onboarding (KYC/Sanctions/Docs)"` → `OK MOD-0140: proven against
  Blueprint/registry.`, çıkış 0 (2026-12-04, bu worktree `c1d2390af`). Yeni kimlik açılmadı.
- **Paket:** `execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md` — `origin/main`'deki hâli **Revizyon 9.5**,
  LF sha256 `bb16e83b97ff331a98bed666f27ac3d7107fdd9d6fd6b764a1db31f4e1207b37` (ölçüldü: `git show origin/main:… | tr -d '\r' |
  sha256sum`). Onay satırı `execution/approvals/approvals.tsv:124` ("approve HIGH", aynı sha256). AAA-2 gereği paket **revize
  edilmez**.
- **Kusurun paketteki kaydı:** §20 `:755` — "Bu pack düzeltmez (davranışı 1.2.0 FROZEN `listSuppliers`'a ait; düzeltme imleç
  anlamını değiştirir) → ayrı iş, sahibi MOD-0140". §3.1 `:97` aynı kusuru tarif eder. Paketteki atıf (`GetSupplierListHandler.cs:29-37`)
  eskidir; bugünkü yer Bölüm 3'tedir.
- **Sahip kararları:**
  - `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-06.md:13` **WW-6**: MOD-0140'ta ayrı düzeltme işi, merkezde; iş notunu CT açar (`:21`).
  - `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md:15` **ZZ-1** (Beste): **yalnız canlıya çıkış kapısıdır**.
    MOD-0147 DL-4 geliştirmesi bu işi beklemez; düzeltme `main`'e girmeden DL-4 canlıya çıkmaz. Kapanma ölçütü bu işin kanıt testidir:
    *50'den fazla tedarikçili fikstürde her tedarikçiye tam bir kez erişilir.*
  - `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-10.md` **AAA-1** (Beste): yol **B**. Ad sırası kalır; imleç ad ve
    kodu birlikte taşır; süzgeç aynı ikili sırayı kullanır. Sözleşmede imlecin anlamı için eklemeli sürüm gerekir; tüketiciler sürüm
    notuyla bilgilendirilir, Inventory'ye XMC-001 bildirimi gider.
  - Aynı kayıtta **AAA-2** (Beste): karar kaydı yeter, paket revize edilmez. Kodlama yetkisi ZZ-1 + AAA kaydı + bu iş notudur.
    Bu, "onaylı paket olmadan kod yok" kuralının bilinçli istisnasıdır. Kapsam yalnız imleç/sıralama düzeltmesi, kapanış testi ve
    sözleşmenin eklemeli metnidir.
  - Kayıt bugün worktree'deki yerel commit `6794cf7cf`'dedir, `origin/main`'de **yoktur** (ölçüldü: `git ls-tree origin/main`, 0 satır) → G-2.
- **Kaynak inceleme:** `docs/records/reviews/MOD-0147/2026-12-04-fd8d4546.md:51` F-2 (ÖNEMLİ). Tüketici tarafı: MOD-0147 paketi
  `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md:912-918` (canlıya çıkış kapısı
  paragrafı) ve KA-12 `:901` (seçicinin kendi imleç izlemesi — bu işin konusu değil).
- **Sahip:** merkezi ekip geliştirici oturumu (MVP-2 sahibi Beste). **CT doğrulayıcı:** merkez CT. **Durum:** taslak.
- **Dil:** ekranda yeni metin yok. Yeni API hata kodu `INVALID_CURSOR` (Bölüm 4.3) bugün hiçbir ekranda gösterilmiyor (Bölüm 8).
- **Ölçüm tabanı:** `origin/main` `fa6b5d517` (2026-12-04 `git fetch`). Kod `git show` / `git grep origin/main` ile okundu. Build ve
  test **koşulmadı**; kusur çalışma anında **ölçülmedi**, kod okumasıyla tarif edildi (Bölüm 3).

## 1. Başlama kapıları (fail-closed)

| # | Kapı | Bugün (ölçüm) | Kim |
|---|---|---|---|
| G-1 | Paket onaylı ve `main`'de: `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md --ref origin/main` → "onaylı", çıkış 0 | **var (2026-12-04 ölçüldü):** "sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-11-30", çıkış 0; bu sürüm için 1 inceleme (UYGUN); insan adımı PR #465 (açan `bestepullukcu-alt`, merge eden `gmg-erp`). Ölçüm ~10 dakika sürdü. Onay bu düzeltmeyi kapsamaz; yetki G-2'den gelir (AAA-2). İş başında yeniden ölçülür | CT |
| G-2 | **Kodlama yetkisi:** onaylı paket bu düzeltmeyi kapsamıyor (§20 `:755`) | **AAA-2 ile kapandı** (Beste, 2026-12-04): karar kaydı yeter, paket revize edilmez. Kapsam yalnız imleç/sıralama düzeltmesi + kapanış testi + sözleşmenin eklemeli metni. Başka davranış değişikliği bu istisnaya giremez. **Koşul:** `ct-owner-decisions-2026-12-04-10.md` iş başlamadan `main`'de olmalı. Bugün yerel commit `6794cf7cf`'de, `origin/main`'de yok | CT (kaydın main'e girişi; push/PR açık onayla) |
| G-3 | Düzeltme yolu | **AAA-1 ile kapandı:** B (ad + kod ikili imleç) — Bölüm 4 | — |
| G-4 | Sözleşme eklemeli sürüm numarası ve metni (K-3) | **yok** — metin taslağı Bölüm 4.4'te; sürüm numarası CT kararı. Bugün `listSuppliers` için sıralama ve imleç anlamı sözleşmede yazılı değil (`docs/analysis/contracts/supplier.openapi.yaml:43-73`: `cursor` yalnız `{ type: string }` `:49`; `nextCursor` `:59`); `x-status: FROZEN` (`:31`), (A) dilimi "ŞEKLİ DEĞİŞMEZ" (`:9`) | merkez CT (WW-8 sözleşme yazıcısı) |
| G-5 | Dal kararı (K-4) | **yok** — DL-6 emsali P-5 (`origin/main`'den kısa dal + ayrı PR); bu iş için karar yazılı değil | Beste |
| G-6 | Aynı dosyada açık iş çakışması | **yok (ölçüldü):** `SupplierQueryHandlers.cs` ve `GetSupplierListHandler` `execution/domains/procurement/work-packs/` altında başka iş notunda geçmiyor (`git grep`, 0 satır). Dosyanın `origin/main`'deki son değişikliği `4f5dbdf45` (MOD-0140 DL-3). `origin/feature/mvp2/mod-0140-dl6` bu dosyaya dokunuyor mu, **ölçülmedi**; iş başında `git diff origin/main...origin/feature/mvp2/mod-0140-dl6 --stat` ile ölçülür | CT |

**Kapı durumu: KAPALI.** Açılması için G-2'nin koşulu (karar kaydı `main`'de), G-4 (sürüm numarası) ve G-5 (dal) gerekir. G-1 iş
başında yeniden ölçülür. ZZ-1 gereği bu kapı MOD-0147 DL-4 **geliştirmesini** bloklamaz; yalnız DL-4'ün canlıya çıkışını bloklar.

## 2. Kapsam (AAA-2 ile sınırlı)

- `listSuppliers` (`GET /api/suppliers`, `SuppliersController.GetAll`) imleçle bütün sayfalar okunduğunda çağıran şirketin (Tenant + LE)
  silinmemiş her tedarikçisi **tam bir kez** döner: atlanan yok, tekrar eden yok; son sayfada `nextCursor = null`. `status` süzgeci
  verildiğinde aynı kural süzülmüş küme için geçerlidir.
- **Sıra değişmez:** `Name` (ordinal), eşitlikte `SupplierId` (ordinal). İlk sayfa bugünküyle bayt bayt aynıdır.
- İki depo modelinde aynı sonuç: `Suppliers:Model = PerLegalEntity` (`PerLegalEntitySupplierStore`) ve `TenantShared`
  (`TenantSharedSupplierStore`).
- Yanıt şekli (`items`, `nextCursor`, `contractVersion`), öğe alanları, sayfa boyu (50), izin ve kiracı süzgeci değişmez.
- Sözleşmenin eklemeli metni (Bölüm 4.4): `listSuppliers`'a açıklama ve yeni `400` yanıtı.
  `SupplierContract.Version` (`SupplierModels.cs:8`, `"v1"`) değişmez.

### Kapsam dışı

- **Ekranlar ve öteki tüketiciler** (bu iş onlara dokunmaz; ölçümler bilgi içindir):
  - MOD-0140 Tedarikçiler ekranı `GET /api/suppliers`'ı tek istekle okur
    (`frontend/Diten.Web/wwwroot/assets/js/Procurement/Suppliers/index.js:483-487`); dosyada `cursor` / `nextCursor` geçmiyor
    (`git grep`, 0 satır). Ekran en çok ilk 50 tedarikçiyi gösterir.
  - Inventory karantina arama listesi aynı biçimde yalnız ilk sayfayı okur (`frontend/Diten.Web/Controllers/QuarantineController.cs:314-318`).
  - **AAA-1 (B) sonucu:** sıra ve ilk sayfa değişmediği için bu iki ekranın gördüğü ilk 50 kayıt **değişmez**. Yalnız ilk sayfayı
    okumaları ayrı bir konudur (K-5).
  - MOD-0147 seçicisinin imleç izlemesi (MOD-0147 KA-12) MOD-0147'nin işidir.
- `listEligibleSuppliers` (`GET /eligible`): yalnız `SupplierId` ile sıralı ve doğru (`SupplierQueryHandlers.cs:99-116`; gerçek ana
  makine kanıtı `tests/…/Suppliers/Api/SupplierTenantSharedApiTests.cs:195-232`, 150 kayıt, sayfalar `[50, 50, 20]`). Değişmez; imleç
  biçimi ve kodu paylaşılmaz.
- Listeyi Mongo'da sayfalamak: bugün bütün küme belleğe okunup sayfalanıyor (`SupplierQueryHandlers.cs:16`). Bu bir başarım işidir,
  doğruluk için gerekmez; ayrı iş (K-6). AAA-2 istisnası bunu kapsamaz.
- Paket dosyası (AAA-2), `ocelot.json`, `.antigravity/**`, Web dosyaları, manifest, izin, `.resx` yazılmaz.

## 3. Ölçülen kök neden (kod okuması, `origin/main` `fa6b5d517`)

Kök: `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Supplier/Handlers/QueryHandlers/SupplierQueryHandlers.cs`.

| Satır | Ne yapıyor |
|---|---|
| `:16` | Bütün küme okunur: `store.ListAsync(request.Status, …)` |
| `:19-22` | **Sıralama anahtarı `Name` (ordinal), eşitlikte `SupplierId`** |
| `:25-28` | **İmleç süzgeci yalnız `SupplierId`'ye bakar:** `string.CompareOrdinal(x.SupplierId, request.Cursor) > 0` |
| `:30-33` | `PageSize + 1` alınır; `nextCursor` = sayfanın 50. öğesinin `SupplierId`'si |

**Kusur:** sıralama anahtarı (`Name, SupplierId`) ile imleç anahtarı (`SupplierId`) aynı değil. Sonraki sayfa, **ada göre sıralı**
listeden **kodu** imleçten büyük olanları alır. Sonuç:

- Adı sonraki sayfaya düşen ama kodu imleçten küçük tedarikçi **hiç dönmez** (atlanır).
- Adı önceki sayfada kalmış ama kodu imleçten büyük tedarikçi **yeniden döner** (tekrar).
- Uç durum: ad sırası kod sırasının tam tersiyse, ilk sayfanın son kodu en küçük kodlardan biri olur. Sonraki sayfalar büyük ölçüde
  ilk sayfayı tekrar eder.

**Destekleyen ölçümler:**

- Sözleşme `listSuppliers` için sıralama ya da imleç anlamı tanımlamıyor (`supplier.openapi.yaml:43-73`). `/eligible` için tanımlıyor
  (`:103`).
- `SupplierId` iki modelde de canlı kayıtlar arasında tekil:
  - `PerLegalEntity`: `SupplierIndexConfiguration.cs:26-29` (`ux_tenant_le_supplierid`, Unique).
  - `TenantShared`: `SupplierTenantModelIndexConfiguration.cs:25-31` (`ux_tenant_supplierid`, Unique, `IsDeleted = false` kısmi).
  - Bu yüzden `(Name, SupplierId)` çifti tam sıralama anahtarıdır; `Name` tek başına değildir (aynı adda iki tedarikçi olabilir).
- Depo sırası handler'ı etkilemiyor: `SupplierRepository.cs:41` `SortBy(Name)` yapsa da handler yeniden sıralıyor.
  `TenantSharedSupplierStore.cs:43-52` hiç sıralamıyor.
- Kiracı süzgeci depoda: `SupplierRepository.cs:36` (`TenantFilter()`) ve `TenantSharedSupplierStore.cs:419-422` (TenantId +
  LegalEntityId + `IsDeleted = false`). Bu iş ona dokunmaz.
- Bugünkü testlerde `listSuppliers` için çok sayfalı test yok. Tek handler testi tek sayfalık (`SupplierBackendTests.cs:167`).
  `SupplierTenantSharedApiTests.cs:195-232` yalnız `/eligible`'ı sayfalıyor.
- Handler'ın başlık yorumu (`:8`) "the 1.2.0 cursor behaviour is kept as it is (§20)" — kusurun bilerek bırakıldığını kaydediyor.
- **Ölçülmedi:**
  - kusurun çalışma anında gözlenmesi (test koşulmadı);
  - MVP-6 tüketicilerinin (`x-front-loaded-for`, `:36`) `listSuppliers`'a bugün `SupplierId` imleci gönderip göndermediği;
  - `Name` alanında bir uzunluk sınırı olup olmadığı (imleç uzunluğu buna bağlı; Bölüm 4.2).

## 4. Düzeltme (AAA-1 — yol B)

### 4.1 Sıra ve süzgeç

- **Sıra aynı kalır** (`:19-22`): `OrderBy(Name, StringComparer.Ordinal).ThenBy(SupplierId, StringComparer.Ordinal)`. `Name == null`
  olursa `""` sayılır; aynı kural sıralamada, imleçte ve süzgeçte kullanılır.
- **Süzgeç ikili sıra** (`:25-28` yerine). İmleç `(cName, cId)` ise bir öğe şu koşulda sonraki sayfaya girer:
  `CompareOrdinal(Name, cName) > 0 || (CompareOrdinal(Name, cName) == 0 && CompareOrdinal(SupplierId, cId) > 0)`.
- **Sonraki imleç** (`:33`): sayfanın son (50.) öğesinin `(Name, SupplierId)` çiftinden kodlanır (4.2). Daha fazla öğe yoksa `null`.
- Karşılaştırma tek yardımcıda yazılır; sıralama ile süzgeç aynı karşılaştırıcıyı kullanır. İkisinin ayrı kodlanması bu kusurun ta
  kendisidir.

### 4.2 İmlecin taşınma biçimi (opak)

- **Biçim:** `c1.` öneki + base64url (dolgu `=` yok) + UTF-8 JSON `{"n":"<Name>","s":"<SupplierId>"}`.
  - Örnek: `Name = "Alfa"`, `SupplierId = "SUP-00000120"` → `c1.` + base64url(`{"n":"Alfa","s":"SUP-00000120"}`).
  - JSON yazımı `System.Text.Json` ile; alan adları sabit; çözümde bilinmeyen alan reddedilir.
- **Opaklık:** istemci imleci çözmez, üretmez, karşılaştırmaz; yalnız aldığı `nextCursor`'ı aynen geri gönderir (sözleşme metninde
  yazılır, 4.4). İçerik imzalanmaz. İmleç yalnız konum bildirir, yetki taşımaz. Kiracı süzgeci depoda uygulandığı için başka şirketin
  adını/kodunu taşıyan uydurma imleç yalnız "o konumdan sonra"yı seçtirir, başka veri açmaz.
- **Önek neden:** sunucunun verdiği kodlar `SUP-` ile başlar (paket §3.1 `:97`). Bu yüzden `c1.` ile başlayan değer yeni imleç, başka
  her değer eski tek-alanlı imleç sayılır. `c1` sürüm işaretidir; biçim değişirse `c2.` açılır.
- **Uzunluk:** çözülmüş imleç en çok 2048 karakter kabul edilir; üstü `400 INVALID_CURSOR`. `Name` alanının gerçek uzunluk sınırı
  **ölçülmedi**; sınır iş başında `SupplierUpsert` doğrulamasından ölçülüp gerekirse güncellenir.

### 4.3 Geriye uyum ve hatalı imleç

| Gelen `cursor` | Davranış |
|---|---|
| yok / boş / yalnız boşluk | ilk sayfa (bugünkü gibi) |
| `c1.` ile başlıyor, geçerli | 4.1 süzgeci |
| `c1.` ile başlıyor; base64url, UTF-8, JSON ya da alanlar (`n`, `s` ikisi de string, `s` boş değil) bozuk; ya da 2048'den uzun | **400**, `error.code = INVALID_CURSOR`. Hiçbir şey okunmaz, yazılmaz; yeniden denemek sonucu değiştirmez |
| `c1.` ile başlamıyor (**eski tek-alanlı `SupplierId` imleci**) | **Konuma çevrilir:** aynı çağrının okuduğu kümede (`status` süzgeci uygulanmış) `SupplierId == cursor` olan öğe aranır. Bulunursa onun `(Name, SupplierId)` çifti imleç sayılır ve 4.1 süzgeci uygulanır. Böylece eski istemcinin "sonraki sayfa" isteği doğru devam eder. Dönen `nextCursor` her durumda yeni biçimdedir; eski biçim bir sayfa içinde biter |
| eski biçim ama küme içinde yok (silinmiş, süzgece uymuyor ya da hiç yok) | **400 `INVALID_CURSOR`**. Konum bilinemez. Baştan başlatmak tekrar, boş dönmek atlama üretirdi; ikisi de bu işin kuralını bozar |

Ek okuma yok: eski imleç, handler'ın zaten okuduğu küme (`:16`) içinde çözülür.
400 gövdesi mevcut `Error` biçimindedir (`Response<…>.Fail("INVALID_CURSOR", 400)`, servisin bugünkü `Fail` deseni).

### 4.4 Sözleşme eklemeli metin taslağı (K-3 — yazıcı merkez CT, WW-8)

**Sürüm önerisi (karar CT'nin):**
- `info.version` bugün `1.4.0`; paket §5 `1.5.0`'ı DL-7 servis token'ı şemasına ayırmış.
- Önerim **`1.4.1`**: yalnız açıklama ekleniyor ve `listSuppliers`'a yeni `400` yanıtı geliyor; yol, parametre, şema ve mevcut yanıt
  değişmiyor. Böylece `1.5.0` DL-7'ye kalır, numaralar çakışmaz.
- Yeni durum kodunu yama sürümüne sığdırmak istemeyen bir CT kararı çıkarsa öteki seçenek **`1.6.0`**. Bu durumda `1.5.0` DL-7'ye
  ayrılmış kalır, sürümler birleşme sırasına göre değil numaraya göre okunur. Bu seçeneğin bedeli: `1.6.0`, `1.5.0`'dan önce
  `main`'e girebilir.

Metin taslağı (yalnız ekleme; mevcut satırlar aynen kalır):

```yaml
info:
  version: 1.4.1                    # 1.4.0 → 1.4.1: WP-0140-CURSOR-FIX-01 (AAA-1) — listSuppliers sıralama ve imleç kuralı, yalnız eklemeli
  description: >
    (… mevcut metin aynen …)

    1.4.1 (eklemeli): listSuppliers sırası ad (ordinal, artan), eşitlikte kanonik SupplierId'dir (ordinal, artan). cursor opaktır:
    istemci yalnız bir önceki yanıtın nextCursor değerini aynen gönderir, içeriğini çözmez ve üretmez. Sonraki sayfa sıra bakımından
    imleçteki konumdan sonra gelen öğelerdir; imleçle bütün sayfalar okunduğunda her tedarikçi tam bir kez döner. 1.4.0 ve öncesinin
    tek-alanlı imleci (son dönen SupplierId) kabul edilmeye devam eder ve doğru konumdan devam eder; o kod çağıranın kümesinde yoksa
    400 INVALID_CURSOR döner. Bozuk imleç 400 INVALID_CURSOR döner; hiçbir şey okunmaz, yazılmaz.
paths:
  /:
    get:
      operationId: listSuppliers
      description: "Sıra: ad (ordinal), eşitlikte SupplierId (ordinal). cursor opaktır; bir önceki yanıtın nextCursor değeri aynen gönderilir. Eski tek-alanlı SupplierId imleci kabul edilir. Bozuk ya da çözülemeyen imleç 400 INVALID_CURSOR."   # yeni alan (işlem nesnesine ekleme)
      responses:
        '400': { $ref: '#/components/responses/InvalidCursor' }    # yeni durum kodu = ekleme
components:
  responses:
    InvalidCursor:                                                  # yeni nesne
      description: "cursor çözülemedi ya da konumu çağıranın kümesinde yok"
      content:
        application/json:
          schema: { $ref: '#/components/schemas/Error' }
          example: { error: { code: INVALID_CURSOR, message: "cursor is not valid" } }
```

- `cursor` parametresinin şeması (`{ type: string }`, `:49`) ve `nextCursor` şeması değişmez.
- `Error` şemasına enum eklenmez (paket §3.3 `:108` tekniği).
- Aynı PR'da sürüm fikstürü eklenir (`Suppliers/Contract/Fixtures/supplier-v1.4.0.openapi.yaml`). Bugün `origin/main`'de yalnız
  `v1.2.0` ve `v1.3.0` fikstürleri var (ölçüldü); `1.4.0` fikstürünün neden olmadığı **ölçülmedi**. `1.4.0`'a karşı fark testi
  sıfır kırıcı olmalıdır.
- `Error` şemasındaki örnek alan adları (`message`) iş başında `:276` civarındaki gerçek şemaya göre düzeltilir.
- **Tüketici bildirimi (AAA-1):** sürüm notu MOD-0147, MOD-0148, MOD-0119, MOD-0289 sahiplerine ve Inventory karantina seçicisinin
  sahibine (XMC-001) gider. İçerik: sıra aynı, imleç opak, eski imleç çalışır, yeni `400`.

## 5. Değişecek dosyalar

| Dosya | Değişiklik |
|---|---|
| `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Supplier/Handlers/QueryHandlers/SupplierQueryHandlers.cs` | `GetSupplierListHandler`: 4.1 süzgeci, 4.3 eski imleç çözümü, `nextCursor` kodlaması; `:8` ve `:18` yorumları. `ListEligibleSuppliersHandler` değişmez |
| `…/Application/Features/Supplier/` altında tek yardımcı (çalışma adı `SupplierListCursor.cs`) | İmleç kodla/çöz (`c1.` + base64url JSON), ikili karşılaştırıcı. Yalnız `listSuppliers` kullanır |
| `docs/analysis/contracts/supplier.openapi.yaml` | 4.4 metni, K-3 sürümüyle |
| `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Suppliers/**` | Bölüm 7 testleri + sözleşme sürüm fikstürü ve fark testi girdisi |

**Değişmeyecekler:** paket dosyası (AAA-2), `ISupplierStore` ve iki uygulaması, `SupplierRepository`, `SuppliersController` (izin
`procurement.suppliers.read`, `:99`; `cursor` zaten `string`), DTO'lar, `SupplierContract.Version`, `/eligible`, Web, manifest,
`ocelot.json`.

## 6. Kabul ölçütleri

- **AC-1 (ZZ-1 kapanış):** fikstür 120 tedarikçi, ad sırası kod sırasının tersi. `GET /api/suppliers` imleçle sonuna kadar okunur:
  - sayfa boyları `[50, 50, 20]`;
  - birleşik listede 120 farklı `supplierId`; tekrar 0, eksik 0;
  - son `nextCursor = null`;
  - iki modelde (`PerLegalEntity`, `TenantShared`), gerçek ana makine + gerçek Mongo.
- **AC-2 (sıra):** birleşik liste `(Name, SupplierId)` ordinal sırasındadır. İlk sayfa düzeltme öncesindeki ilk sayfayla aynıdır;
  aynı fikstürde, değişmeden önceki handler'ın çıktısıyla karşılaştırılır.
- **AC-3 (ad eşitliği):** ikinci fikstürde ad eşitliği sayfa sınırına denk gelir:
  - 120 tedarikçi, yalnız 3 farklı ad (her adda 40 kayıt; kodlar karışık sırada eklenir);
  - her tedarikçi tam bir kez döner;
  - aynı adlılar kendi içinde `SupplierId` ordinal sırasındadır;
  - 50. ve 51. öğe aynı adı taşır.
  - İki modelde.
- **AC-4 (`status` süzgeci):** `?status=Active`, araya `Blocked` / `OnHold` serpiştirilmiş fikstür. Süzülmüş kümenin her öğesi tam bir
  kez döner; süzgece uymayan öğe dönmez.
- **AC-5 (sınırlar):** tam 50 tedarikçide tek sayfa ve `nextCursor = null`; 51'de `[50, 1]`.
- **AC-6 (geriye uyum):**
  - Birinci sayfanın 50. öğesinin `SupplierId`'si eski biçim imleç olarak gönderilir. Dönen sayfa, yeni imleçle dönen ikinci sayfayla
    aynıdır; dönen `nextCursor` `c1.` ile başlar.
  - Kümede olmayan bir kodla eski imleç → 400 `INVALID_CURSOR`.
- **AC-7 (bozuk imleç):** 400 `INVALID_CURSOR` dönen durumlar:
  - `c1.` + base64 olmayan değer;
  - `c1.` + JSON olmayan değer;
  - `s` alanı eksik ya da boş;
  - 2049 karakterlik değer.
  - Hiçbirinde yazma ya da yan etki yok. Hata kodu **adıyla** doğrulanır.
- **AC-8 (izolasyon):** başka şirketin ya da kiracının tedarikçisi hiçbir sayfada yok. Başka şirketin tedarikçisinin ad/koduyla
  üretilmiş imleç yalnız çağıranın kümesinde konum seçer. Silinmiş tedarikçi dönmez; mevcut `Soft_deleted_supplier_is_not_returned`
  değişmeden yeşil kalır.
- **AC-9 (sözleşme):** yanıt şekli ve öğe alanları değişmez. Yeni sürümün bir önceki sürüme karşı fark testi sıfır kırıcıdır.
  SUPPLIER sözleşme testleri (`Suppliers/Contract/**`) yeşildir.
- **AC-10:** Procurement tam suite ve mimari testler: iş başına göre yeni kırmızı yok; atlanan Mongo testi yok.

## 7. Testler ve sabotajlar

- **Kapanış testi (ZZ-1 kanıtı):** `SupplierTenantSharedApiTests.cs:195-232` desenine `listSuppliers` eşi.
  - AC-1 fikstürü: adlar kodun tersi, `Name {1000 - i:D4}` deseni.
  - AC-3 fikstürü: ad eşitliği.
  - İki model için `[Theory]` ya da ayrı test.
  - Test adları teslim raporunda ve MOD-0147 kapı kaydında aynen geçer.
- **Handler testleri** (`SupplierBackendTests.cs` sahte depo deseni): AC-2, AC-4, AC-5, AC-6, AC-7.
- **İmleç birim testi:** kodla → çöz gidiş-dönüşü; Türkçe karakter, tırnak ve ters bölü içeren adlarla.
- **Değişmezlik:** mevcut MOD-0140 testleri (liste, `/eligible`, sözleşme) dokunulmadan yeşil.

| # | Sabotaj (üretim kodunda tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | **Düzeltme geri alınır:** süzgeç yeniden yalnız `CompareOrdinal(SupplierId, cId) > 0` | kapanış testi AC-1 (iki model; atlanan/tekrar eden kodlar) |
| S2 | Süzgeç yalnız ada bakar: `CompareOrdinal(Name, cName) > 0` (eşitlik dalı silinir) | AC-3 (sınırdaki aynı adlıların kalanı atlanır) |
| S3 | Eşitlik dalında `> 0` yerine `>= 0` | AC-3 (sınırda tekrar) |
| S4 | Sıralamadan `ThenBy(SupplierId)` silinir (ad eşitliğinde sıra kararsız) | AC-3 sıra kontrolü |
| S5 | Sıralama ve süzgeç farklı karşılaştırıcı kullanır: sıralama `StringComparer.InvariantCulture`, süzgeç ordinal | AC-1/AC-2 (fikstürde büyük/küçük harf ve Türkçe karakter karışık adlar olmalı) |
| S6 | `nextCursor` sayfanın son öğesi yerine `pageList[PageSize]`'dan (bir sonraki) kodlanır | AC-1 (her sınırda bir atlama) |
| S7 | Eski imleç dalı silinir (`c1.` olmayan değer → 400) | AC-6 birinci madde |
| S8 | Eski imleç bulunamayınca ilk sayfa döner (400 yerine) | AC-6 ikinci madde |
| S9 | Bozuk `c1.` imleç ilk sayfaya düşer (400 yerine) | AC-7 |
| S10 | Eski imleç çözümü `status` süzgecinden önceki kümede aranır | AC-4 + AC-6'nın süzgeçli varyantı (süzgece uymayan kodla eski imleç 400 olmalı) |

Her sabotaj için bozuk hâlde kırmızı test adı ve geri alınmış hâlde yeşil, kanıt dosyasında çıktıyla. Sabotaj bittikten sonra
`git status` temiz olmalı (kalıntı yok).

## 8. Dil, yetki, kiracı

- **Dil:** ekran metni eklenmez; `.resx` değişmez.
  - `INVALID_CURSOR` bir API hata kodudur. Bugün hiçbir ekran `cursor` göndermiyor (Bölüm 2: `index.js` ve `QuarantineController.cs`'te
    `cursor` geçmiyor), bu yüzden kullanıcıya görünmez.
  - Bir ekran bu kodu gösterecekse metni o ekranın işinde 7 dilde (en, tr, fr, es, zh, ar, ru) yazılır. MOD-0147 seçicisi için bu,
    MOD-0147'nin işidir (sürüm notunda yazılır).
- **Yetki:** değişmez — `[HasPermission("procurement.suppliers.read")]` (`SuppliersController.cs:99`); yeni izin ya da uç yok.
- **Kiracı:** süzgeç depoda kalır (Bölüm 3). İmleç kiracı ya da şirket bilgisi taşımaz ve yetki vermez (AC-8). Sabit ya da varsayılan
  kiracı yok. Soft delete davranışı değişmez.
- **Denetim:** okuma ucu; merkezi denetim satırı yazmaz (değişmez).
- **Bilinen sınır:** sayfalar arasında bir tedarikçinin adı değişirse, o kayıt ikili sırada yer değiştirir. O kayıt için bir atlama ya
  da tekrar olabilir; ad sırasıyla anahtar kümeli sayfalamanın doğal sınırıdır. Kapanış ölçütü (ZZ-1) durağan fikstürle ölçülür.
  Bu sınır sözleşme metnine eklenip eklenmeyeceği K-3 ile birlikte CT'ye sorulur.

## 9. Dal, çalışma yeri, test komutları

- **Dal:** K-4 kararıyla. Öneri DL-6 emsali (P-5): `origin/main`'den kısa dal (örn. `feature/procurement/mod-0140-list-cursor-fix`),
  ayrı PR.
  - `main`'e commit yok; stage yalnız açık dosya yoluyla.
  - Push / PR / merge yalnız açık onayla.
  - Push öncesi `origin/main` birleştirilir ve G-1 yeniden ölçülür.
- **Çalışma yeri:** ana checkout'ta filo `dotnet watch` çalışıyorsa build ve sabotaj ayrı worktree'de yapılır. Worktree
  `-c core.autocrlf=false` ile açılır; aksi halde `supplier*.yaml` CRLF gelir ve sözleşme testleri sahte kırmızı verir.
- **Mongo:** suite kendi replika kümesini açar (`ProcurementMongoReplicaSet`, `DITEN_TEST_MONGOD`). 27017'ye ve ortak geliştirme
  Mongo'suna bağlanılmaz.
- **Procurement tam suite (süzgeçsiz), çıktı dosyaya:**
  `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=wp-0140-cursor.trx" > <kanıt klasörü>/procurement-suite.txt 2>&1`
- **Mimari testler:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt klasörü>/architecture.txt 2>&1`
- İş başında (değişiklikten önce) aynı iki komut koşulur ve sayılar yazılır. Aynı anda ikinci Procurement suite koşusu başlatılmaz.

**Teslim raporu:**
- commit'ler;
- AC-1…AC-10 için test adı + sonuç;
- S1…S10 çıktıları;
- suite sayıları (önce / sonra, atlanan 0);
- `git diff --stat` ile Bölüm 5 dışında dosya olmadığının kanıtı;
- G-1 ölçüm çıktısı;
- sürüm notu metni.

Birleşmeden sonra CT, MOD-0147 canlıya çıkış kapısının (ZZ-1) kapandığını kapanış testinin adı ve `main` commit'iyle kayda yazar.

## 10. Açık sorular

| # | Soru | Durum / CT önerisi | Sahip | Tarih |
|---|---|---|---|---|
| K-1 | Düzeltme hangi onayla kodlanır? | **KAPANDI — AAA-2** (Beste, 2026-12-04): karar kaydı yeter, paket revize edilmez; kapsam Bölüm 2. Koşul: kayıt `main`'de (G-2) | — | 2026-12-04 |
| K-2 | Düzeltme yolu | **KAPANDI — AAA-1** (Beste, 2026-12-04): B, ad + kod ikili imleç (Bölüm 4) | — | 2026-12-04 |
| K-3 | Sözleşme eklemeli sürüm numarası, 4.4 metninin son hâli ve Bölüm 8 "bilinen sınır"ın metne girip girmeyeceği | Öneri `1.4.1` (1.5.0 DL-7'ye ayrılmış, paket §5); öteki seçenek `1.6.0`. CT bu iş notunda karar vermez | merkez CT (WW-8) | TBD |
| K-4 | Dal | DL-6 emsali P-5 (kısa dal + ayrı PR) | Beste | TBD |
| K-5 | İlk sayfayı tek istekle okuyan iki ekran: MOD-0140 Tedarikçiler (`index.js:483-487`) ve Inventory karantina (`QuarantineController.cs:314-318`) en çok 50 tedarikçi görüyor | B seçildiği için gördükleri ilk 50 kayıt **değişmez**. Tüm listeyi okumamaları ayrı iş; karantina için XMC-001 | Beste; karantina için Inventory sahibi | TBD |
| K-6 | Listenin Mongo'da sayfalanması (bugün bütün küme belleğe okunuyor, `SupplierQueryHandlers.cs:16`) | Ayrı başarım işi; AAA-2 istisnasına girmez. Ad + kod ikili indeks gerekir | MOD-0140 sahibi | TBD |
| K-7 | Tüketicilerin bilgilendirilmesi | **Bilgilendirme maddesi** (AAA-1): sürüm notu MOD-0147, MOD-0148, MOD-0119, MOD-0289 sahiplerine; Inventory karantina seçicisi için XMC-001 bildirimi. Tüketicilerin bugün `SupplierId` imleci gönderip göndermediği **ölçülmedi**; eski imleç 4.3 ile çalışmaya devam eder | merkez CT | sürüm notuyla |
