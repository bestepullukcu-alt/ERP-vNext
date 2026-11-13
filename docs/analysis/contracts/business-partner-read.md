# BUSINESS-PARTNER-READ 1.0.0 — MOD-0049-FU01 iş ortağı okuma sözleşmesi (FROZEN)

    contract       : BUSINESS-PARTNER-READ
    version        : 1.0.0
    x-status       : FROZEN 1.0.0 (2026-11-14, MVP-1 CT dondurma adımı; MOD-0049-FU01 DL-1 kabul kapısı) — değişiklik yalnız
                     yeni sürümle ve yalnız ekleme (§8); tüketici kodu bu dosyaya karşı yazılır. Taslak:
                     docs/analysis/contracts/drafts/business-partner-read-v1.0-proposal.md (`4cba4d69e`, sha256 `04418cdd…`);
                     alan, operasyon, hata kodu ve fikstür içeriği taslakla aynıdır
    x-gates        : DL-1 CT kabulü KOŞULLU 2026-11-14 — bu dondurma kalan kabul kapılarından biridir (docs/records/audits/2026-11/mvp1-ct-acceptance-batch-2026-11-13.md,
                     "Ek — MOD-0049-FU01 DL-1"); MOD-0179 DL-4 kapısının parçası (paket §24)
    x-owner        : MOD-0049-FU01 Business Partner Master Foundation (master-data-management, Diten.MdmService 5059)
    x-consumers    : MOD-0179 3PL Integration (Diten.InventoryService; DL-4) — yalnız okur
    x-decisions    : Q-1…Q-7, C-5 — docs/records/decisions/2026-11/mvp5-wms-ct-owner-decisions-2026-11-13.md:14-21, :28-30;
                     T-5, Q-10 — docs/records/decisions/2026-11/mod0179-3pl-owner-decisions-01.md
    x-source       : MOD-0049-FU01 paketi r4 §8.4 (execution/domains/master-data-management/module-packs/
                     MOD-0049-FU01-business-partner-master-foundation.md); bu dosya §8.4'ün donmuş hâlidir — pakette sonradan yapılan
                     değişiklik bu sözleşmeye yalnız yeni sürümle (§8) girer
    x-work-pack    : execution/domains/master-data-management/work-packs/WP-0049-FU01-DL1-partner-core.md (F-1 tel biçimi)

Bu dosya paketteki §8.4 tanımının sözleşme hâlidir. Alan tabloları (§3, §4) üretim DTO'larıyla
(`BusinessPartnerListItemDto`, `BusinessPartnerDetailDto`) bir sözleşme testiyle **kapalı** ölçülür: tabloda olup DTO'da
olmayan ya da DTO'da olup tabloda olmayan alan testi kırar.

## 1. Kimlik ve zarf

- Kimlik: kullanıcı token'ı (JWT) + Gateway kiracı çözümü. Kiracı yalnız doğrulanmış token'dan gelir; sorgu dizesi ya da
  gövdedeki kiracı değeri okunmaz.
- İzin: `mdm.business-partners.read` (iki operasyon da). İzinsiz çağrı 403.
- Zarf: MDM `Response<T>` — `{ data, statusCode, isSuccessful, errors }`.
- Ret gövdesi: `{ data: null, statusCode, isSuccessful: false, errors: [teknik İngilizce], errorCodes: [{ code }] }`.
  `errors` kullanıcıya gösterilmez ve değer içermez; tüketici `errorCodes[].code`'u okur.
- Kullanıcısız (servis kimliğiyle) okuma 1.0.0'da **yoktur**; gelirse eklemeli 1.1.0 (paket A-4).
- Değişiklik olayı yayını 1.0.0'da yoktur.

## 2. Operasyonlar

### 2.1 listBusinessPartners

`GET /api/mdm/business-partners`

| Parametre | Tip | Kural |
|---|---|---|
| `role` | string? | `BusinessPartnerRole` adı (1.0.0: `ThirdPartyLogistics`); bilinmeyen → 400 `MDM_BP_ROLE_UNKNOWN` |
| `status` | string? | `Active` \| `Inactive`; yoksa ikisi; bilinmeyen → 400 `MDM_BP_STATUS_UNKNOWN` |
| `search` | string? | ≤ 100; kod, kısa ad, ticari ad üzerinde içerir (normalleştirilmiş); uzun → 400 `MDM_BP_VALIDATION_FAILED` |
| `countryCode` | string? | `^[A-Z]{2}$`; uymuyorsa 400 `MDM_BP_VALIDATION_FAILED` |
| `page` | int | ≥ 1 (varsayılan 1); değilse 400 `MDM_BP_VALIDATION_FAILED` |
| `pageSize` | int | 1..100 (varsayılan 25); değilse 400 `MDM_BP_VALIDATION_FAILED` |
| `orderBy` | string? | beyaz liste: `code`, `shortName`, `legalName`, `status`, `updatedAt` (varsayılan `shortName`); başka değer 400 `MDM_BP_VALIDATION_FAILED` |
| `orderDir` | string? | `asc` \| `desc` (varsayılan `asc`); başka değer 400 `MDM_BP_VALIDATION_FAILED` |

200 `data`: `{ items: BusinessPartnerListItem[], totalCount, page, pageSize }`. Başka kiracının satırı hiçbir zaman dönmez.

### 2.2 getBusinessPartner

`GET /api/mdm/business-partners/{id}` → 200 `data`: `BusinessPartnerDetail`.
404 `MDM_BP_NOT_FOUND`: kayıt yok, silinmiş ya da başka kiracının — **aynı gövde** (varlık sızdırmaz).

## 3. BusinessPartnerListItem

Kişi, adres satırı, ilçe, posta kodu ve açık vergi numarası **taşımaz**.

| Alan (JSON) | Tip | Değer |
|---|---|---|
| `id` | string (UUID) | kaydın kimliği — tüketicinin sakladığı iki alandan biri |
| `code` | string | RCS-001 kodu, `^[A-Z]{2,5}-BPT-\d{6,}$` (ör. `GMG-BPT-000001`); değişmez — tüketicinin sakladığı ikinci alan |
| `legalName` | string | ticari unvan |
| `shortName` | string | kısa ad (kiracıda tekil) |
| `displayName` | string | seçim listesinde görünen ad; 1.0.0'da `shortName` ile aynı |
| `countryCode` | string | ISO-3166 alpha-2 |
| `city` | string | şehir |
| `taxNumberMasked` | string \| null | **her zaman maskeli**; uzunluk > 6: ilk 4 + `•` + son 2 (`6140•••••21`); uzunluk ≤ 6: sabit `••••••`; vergi no yoksa `null` |
| `status` | string | `Active` \| `Inactive` |
| `roles` | string[] | rol adları (1.0.0: `ThirdPartyLogistics`) |
| `version` | integer | kaydın sürümü |
| `updatedAt` | string (ISO-8601) \| null | son yazma zamanı (UTC) |

## 4. BusinessPartnerDetail

| Alan (JSON) | Tip | Değer |
|---|---|---|
| `id` | string (UUID) | liste öğesiyle aynı |
| `code` | string | liste öğesiyle aynı |
| `legalName` | string | liste öğesiyle aynı |
| `shortName` | string | liste öğesiyle aynı |
| `displayName` | string | liste öğesiyle aynı |
| `countryCode` | string | liste öğesiyle aynı |
| `city` | string | liste öğesiyle aynı |
| `taxNumberMasked` | string \| null | liste öğesiyle aynı (her zaman maskeli) |
| `status` | string | liste öğesiyle aynı |
| `roles` | object[] | `[{ role, assignedAt }]` — tüketici `roles[].role`'u okur |
| `version` | integer | liste öğesiyle aynı |
| `updatedAt` | string (ISO-8601) \| null | liste öğesiyle aynı |
| `taxNumber` | string \| null | çağıran `mdm.business-partners.update` taşıyorsa açık, taşımıyorsa maskeli (§3 kuralı); yoksa `null` |
| `isTaxNumberMasked` | boolean | `taxNumber` maskeli döndüyse `true` |
| `address` | object | `{ countryCode, city, district, addressLine, postalCode }` |
| `contacts` | object[] | `[{ contactId, type, name, email, phone }]`; `type` ∈ `Integration` \| `Operations` \| `Finance` \| `Other` |
| `statusReason` | string \| null | son durum değişikliğinin gerekçesi |
| `statusChangedAt` | string (ISO-8601) \| null | son durum değişikliği zamanı |
| `createdAt` | string (ISO-8601) | oluşturma zamanı |

## 5. Tüketici kuralları (bağlayıcı)

1. Tüketici yalnız `id` ve `code`'u saklar; ad / adres / kişi / vergi no **saklanmaz** (önbellek ≤ 60 sn).
2. Bilinmeyen `roles` değeri ve bilinmeyen alan yok sayılır (ileri uyum).
3. 404 → "ana veride yok"; 503 / zaman aşımı → "ana veriye ulaşılamadı"; yeniden deneme tüketicinin kuralıdır.
4. **Yalnız GET** — tüketici MDM'ye yazmaz.

### 5.1 MOD-0179 port eşlemesi (`IBusinessPartnerDirectory`)

- `ListAsync(role: ThirdPartyLogistics, status: Active)` → §2.1 (`role=ThirdPartyLogistics&status=Active`).
- `GetAsync(id)` → §2.2; `{ id, code, displayName, status }` doğrudan.
- `roles` listede `string[]`, ayrıntıda `[{ role, assignedAt }]`.
- Liste öğesinde kişi yoktur → `ListAsync` sonucunda `contactSummary` **null** kalır; öğe başına `GetAsync` yapılmaz.
  `contactSummary` yalnız `GetAsync(id)`'de §4 `contacts`'tan türetilir ve saklanmaz.

## 6. Hata kodları (okuma)

| HTTP | `errorCodes[].code` | Ne zaman |
|---|---|---|
| 400 | `MDM_BP_ROLE_UNKNOWN` | tanımsız `role` |
| 400 | `MDM_BP_STATUS_UNKNOWN` | tanımsız `status` |
| 400 | `MDM_BP_VALIDATION_FAILED` | `search`, `countryCode`, `page`, `pageSize`, `orderBy`, `orderDir` kuralı |
| 404 | `MDM_BP_NOT_FOUND` | §2.2 |

## 7. Fikstürler

**F-1 — etkin 3PL ortağı** (`role=ThirdPartyLogistics&status=Active` listesinde döner):

```json
{ "id": "5b0c8f0e-2f0a-4c57-9d0f-6f3f5f0a1c11", "code": "GMG-BPT-000001", "legalName": "Kuzey Lojistik A.Ş.",
  "shortName": "Kuzey Lojistik", "displayName": "Kuzey Lojistik", "countryCode": "TR", "city": "İstanbul",
  "taxNumberMasked": "6140•••••21", "status": "Active", "roles": ["ThirdPartyLogistics"], "version": 0,
  "updatedAt": "2026-11-13T09:00:00+00:00" }
```

**F-2 — pasif 3PL ortağı** (`status=Active` süzgecinde **dönmez**; `status=Inactive` ile döner):

```json
{ "id": "0a4e7a51-93c1-4b7e-8a36-0d6f1d2b7c22", "code": "GMG-BPT-000002", "legalName": "Güney Depo Ltd. Şti.",
  "shortName": "Güney Depo", "displayName": "Güney Depo", "countryCode": "TR", "city": "Mersin",
  "taxNumberMasked": null, "status": "Inactive", "roles": ["ThirdPartyLogistics"], "version": 1,
  "updatedAt": "2026-11-13T10:00:00+00:00" }
```

**F-3 — başka rollü ortak** (ileri uyum; 1.0.0 API'si üretemez — test belgesi doğrudan Mongo'ya yazılır).
`role=ThirdPartyLogistics` süzgecinde **dönmez**; süzgeçsiz listede `roles` bilinmeyen değerle döner ve tüketici onu yok sayar:

```json
{ "id": "c2f6f3b0-7e44-4a0b-b1f0-3c9e8d7a6b33", "code": "GMG-BPT-000003", "legalName": "Batı Taşıma A.Ş.",
  "shortName": "Batı Taşıma", "displayName": "Batı Taşıma", "countryCode": "TR", "city": "İzmir",
  "taxNumberMasked": null, "status": "Active", "roles": ["Carrier"], "version": 0,
  "updatedAt": "2026-11-13T11:00:00+00:00" }
```

**F-4 — başka kiracının kaydı** (`GET …/{id}`; var olmayan kimlikle aynı gövde):

```json
{ "data": null, "statusCode": 404, "isSuccessful": false, "errors": ["Business partner not found."],
  "errorCodes": [{ "code": "MDM_BP_NOT_FOUND" }] }
```

**F-5 — maskeli vergi no** (uzun ve ≤ 6 karakter; `mdm.business-partners.update` taşımayan çağıran, ayrıntı):

```json
{ "taxNumberMasked": "6140•••••21", "taxNumber": "6140•••••21", "isTaxNumberMasked": true }
{ "taxNumberMasked": "••••••", "taxNumber": "••••••", "isTaxNumberMasked": true }
```

`mdm.business-partners.update` taşıyan çağıran ayrıntıda: `{ "taxNumberMasked": "6140•••••21", "taxNumber": "61401234521", "isTaxNumberMasked": false }`;
listede bu çağıran için de yalnız `taxNumberMasked` vardır.

**F-6 — bilinmeyen rol sorgusu** (`GET …?role=Supplier`; sessiz boş liste değil):

```json
{ "data": null, "statusCode": 400, "isSuccessful": false, "errors": ["role is not a defined business partner role."],
  "errorCodes": [{ "code": "MDM_BP_ROLE_UNKNOWN" }] }
```

**F-7 — MDM kapalı**: Gateway 502 / 503 (gövde Gateway'indir, bu sözleşmenin zarfı değildir) → tüketici kuralı 3
("ana veriye ulaşılamadı").

## 8. Sürüm kuralı

- 1.0.0'dan sonraki değişiklik yalnız eklemedir (yeni isteğe bağlı alan, yeni rol adı, yeni isteğe bağlı parametre, servis
  kimliğiyle okuma). Alan kaldırma, anlam değişikliği ya da bir durum kodunun anlamının değişmesi büyük sürümdür.
- Yeni rol adı sözleşme değişikliği değildir (tüketici kuralı 2).
