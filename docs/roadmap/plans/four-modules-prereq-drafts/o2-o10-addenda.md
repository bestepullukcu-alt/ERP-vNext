# Ö-2 ve Ö-10: çalışan numarası ve şirket denetimi

> **TASLAK, onay değil.** İki paket ekinin hazırlığıdır; kod izni vermez. Hazırlık tarihi: 2026-12-25.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir.

## Kısa cevap

| | Ö-2 | Ö-10 |
|---|---|---|
| Ne | Ayşe'ye `GMG-EMP-000042` gibi (grup öneki) numara | Karar anında "Ayşe'nin şirketi hâlâ açık mı?" |
| Hangi pakete ek | MOD-0040-FU02 (`1dbd7180`, onaylı) | **MOD-0290-FU08**; Çalışan paketi MOD-0220 diyor |
| Yeni onay | Evet, iki tane (paket ve kural satırı) | Evet |
| Saat | 1,5–2,5 (pakette 1–2) | 0,5–1,5 (pakette 1,5–3), **FU08 ana dala girerse** |

---

# Ö-2. `EMP` kayıt kodu

**Ne ve neden.** İK uzmanı isteği ilk kez gönderince numara ayrılır. Numara gruba aittir; Ayşe şirket değiştirse de aynı kalır. Sahip kararı: A-5, 2026-12-24.

**Ölçülen durum.** Uç hazır: `POST /api/internal/record-codes/allocate`. Kapalı listelerde İK yok. Tür listesi testle kural dosyasına bağlı; bu yüzden **kural satırı ile kod birlikte girmeli**.

## Sözleşme

Uç, üç kimlik başlığı ve yanıt aynı kalır (sözleşme 1.0.0, yalnız ekleme).

- İstek: `{ "recordType": "EMP", "prefixScope": "Group", "legalEntityId": null, "idempotencyKey": "<istek kimliği>" }`. Gönderenin belirteci `Authorization` ile gider.
- Yanıt 200, `data` içinde: `{ "code": "GMG-EMP-000042", "sequence": 42 }`. Aynı anahtar aynı numarayı döndürür.

| Yanıt | Ne zaman | İK servisi ne yapar |
|---|---|---|
| 403 `RECORD_CODE_PERMISSION_MISSING` | Gönderende `mod0251.employee.submit` yok | Gönderme reddedilir |
| 403 `RECORD_CODE_FORBIDDEN` | Kimlik bilgisi `EMP` için izinli değil | Gönderme durur, işletime bildirilir |
| 409 `GROUP_PREFIX_MISSING` / `GROUP_PREFIX_MISMATCH` | Kiracının grup öneki yok ya da belgelerdekiyle farklı | Taslak kalır, neden gösterilir |
| 400 `IDEMPOTENCY_KEY_REUSED` | Aynı anahtar farklı içerikle | Hata; yeni anahtar üretilmez |
| 429, 503 | Geçici | Aynı anahtarla yinelenir |

**Katalog satırı:** `EMP`, "Çalışan", OTOMATİK, MOD-0251, yalnız `Group`, çağıran `Diten.HcmService`, izin `mod0251.employee.submit`.

**Kural dosyası satırı** (`.antigravity/rules/record-coding-standard.md` §3; ayrı sahip onayı):

> | Çalışan (MOD-0251) | OTOMATİK | `EMP` | yok — **yeni** (sahip kararı A-5, 2026-12-24; kod yok); kiracı geneli kayıt — şirket öneki yerine grup öneki; ortak servisten (MOD-0040-FU02, `prefixScope = Group`); numara ilk gönderimde ayrılır, iptal edilen istek boşluk bırakır |

## Dosyalar

Kök `services/Diten.Platform/src/`:

- `Diten.Platform.Domain/Features/RecordCodes/RecordCodeTypeCatalog.cs`: `EMP` satırı
- `Diten.Platform.API/Security/TrustedRecordCodeCredentialAuthenticator.cs`: `Hcm` çağıranı, yalnız `EMP`
- `Diten.Platform.API/Configuration/TrustedRecordCodeCredentialOptions.cs`: `Hcm` bağı. **Çalışan paketinde yazmıyor.**
- `Diten.Platform.Application/Features/Audit/TransactionOwnedAuditSourceServices.cs`: `Diten.HcmService`
- Testler: `RecordCodeTypeCatalogTests`, `RecordCodeFormatTests`, `TransactionOwnedAuditSourceServiceTests`, kimlik bilgisi testleri
- `docs/analysis/contracts/record-code-allocate.md`: tür ve izin satırı

**Çakışma:** `origin/chore/ct/wms-ct-01` aynı çağıran listesine `BPT` ekliyor. Yan yana satırlar; sonra giren elle birleştirir.

## Kiracı ve yetki

Kiracı yalnız gönderenin belirtecinden gelir; `X-Tenant-Id` gönderilirse uç 403 verir. İK'nın kimlik bilgisi başka tür isteyemez, başka servisin bilgisi `EMP` isteyemez.
Numara ayırma var olan komutla denetlenir (`platform-islem-ici` yolu); yeni denetim komutu açılmaz. Sır depoya yazılmaz.

## Kabul maddeleri (öneri)

1. İzinli gönderim `{GRUP}-EMP-000001` alır; aynı anahtar aynı numarayı döndürür, sayaç ilerlemez.
2. Eşzamanlı iki farklı istek iki farklı numara alır.
3. `submit` izni olmayan gönderen 403 alır; sayaç ilerlemez.
4. İK bilgisi `BNK` isteyince, MDM bilgisi `EMP` isteyince 403.
5. `EMP` şirket önekiyle istenirse 422.
6. Grup öneki olmayan kiracıda 409; kayıt oluşmaz.
7. Kural dosyası ile katalog aynıdır; Finance ve MDM türleri değişmeden çalışır.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| İK bağına `BNK` eklenir | 4 |
| İstenen izin boş bırakılır | 3 |
| Kural satırı silinir | 7 |
| Kapsama şirket öneki eklenir | 5 |

**İşletim uyarısı.** Kimlik bilgisi yapılandırması bozuksa servis **bütün** çağıranları reddeder. İK bilgisi yanlış girilirse Finance ve MDM de numara alamaz. Kurulumdan sonra üçü birden denenir.

**Saat:** 1,5–2,5. Fark: ayar sınıfı, sözleşme belgesi ve öteki iki çağıranın yeniden ölçülmesi. **Bekleyen:** Çalışan DL-4.

---

# Ö-10. Şirket denetimi, servis kimliğiyle

**Ne ve neden.** İK uzmanı formu doldururken şirket denetimi kullanıcının izniyle yapılır. Onay kararı ise bazen kullanıcı yokken, arka planda işlenir.
O anda "Ayşe'nin şirketi hâlâ etkin mi?" sorusunu servis kendi adıyla sormalı.

## Ölçülen durum: iş büyük ölçüde yazılmış

`feature/mdm/mdm-fu08-dl1-r1` dalında (son commit 2026-12-21, **ana dalda değil**) şu uç hazır:
`GET /api/internal/v1/legal-entities/{id}/lookup-validation`. MOD-0290-FU08'in ilk dilimi; kendi kabul koşusu kaydı da o dalda.

- MDM bugün ana dalda tek kullanıcı şeması kabul ediyor; ikinci şemayı FU08 getiriyor.
- FU08'in izin listesinde üretim, tedarik zinciri ve GOAL var. **İK yok.**
- Aynı ucu MOD-0220 altında yeniden yazmak ikinci bir kapı açar. Bu yüzden ek, **FU08'e** yazılmalı; MOD-0220 verinin sahibi olarak anılır.

## Sözleşme (FU08'deki hâli, değişmez)

- İstek: servis belirteci; kitle `TRUSTED_MDM_REFERENCE_CONSUMER`, ad `Diten.HCM`.
- 200: kullanıcı ucuyla aynı yanıt; şirket var ve etkin.

| Yanıt | Anlamı | İK servisi ne yapar |
|---|---|---|
| 404 | Şirket yok, pasif ya da başka kiracıda; ayırt edilmez | Karar işletilmez, istek taslağa döner |
| 401 `SERVICE_TOKEN_INVALID`, 403 `SERVICE_CONSUMER_NOT_ALLOWED` | Kimlik sorunu | İstek bekler, işletime bildirilir |
| 503 (ör. `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`) ya da yanıt yok | Şu an bilinmiyor | İstek "Onay bekliyor" kalır, yeniden denenir |

## Dosyalar

- `TrustedReferenceConsumerAllowlist.cs` (FU08 dalında): İK satırı, yalnız `LegalEntityReference` grubu. Satır, İK istemci kodundan türetilen sabit kimliği taşır; kod adı **Ö-3'te baştan sabitlenmeli**.
- İzin listesi ve HTTP testleri; FU08 paketinin K-7 tablosu ve ad sözleşmesi.
- MOD-0033-FU05 aynı tabloya Platform'u ekletecek: iki ek yan yana satırdır, sırayla girer.

## Kiracı ve yetki

Kiracı yalnız belirteçten gelir. İK servisi ürün uçlarına erişemez. Yazma yoktur, denetim komutu gerekmez; MDM her iç çağrı için günlük satırı yazar. Alıcı **kapalı doğar**; her ortamda ayrıca açılır.

## Kabul maddeleri (öneri)

1. İK belirteci etkin şirket için 200, pasif, bilinmeyen ve başka kiracınınki için 404 alır.
2. İK belirteci FU08'in üç ürün ucunda 403 alır.
3. `Diten.HCM` adı doğru, istemci kimliği yanlış belirteç 403 alır.
4. Kullanıcı belirteci iç uçta, servis belirteci kullanıcı ucunda 401 alır.
5. Var olan üç istemcinin sonuçları değişmez.

**Sabotaj.** İK satırına ürün grubu eklenir: 2 kırılır. İstemci kimliği denetimi kaldırılır: 3 kırılır. Kiracı süzgeci kaldırılır: 1 kırılır.

**Saat:** FU08 ana daldaysa 0,5–1,5. FU08 girmezse pakette yazan 1,5–3 geçerli kalır, ama o zaman aynı kapı iki kez yazılmış olur. **Bekleyen:** Çalışan DL-5. **Beklediği:** Ö-3'ün MDM çifti, FU08'in birleşmesi ve açılması.

---

## Kimlik ve keşif

- İkisi de var olan pakete ektir; yeni kimlik istenmez.
- `--discover "employee record code"`: çıkış 3, inceleme gerekli. Ortak servis olarak MOD-0040-FU02 çıktı; MOD-0298 ve MOD-0317 başka İK konuları. Rapor `0e50991f9689…`
- `--discover "legal entity validation service read"`: çıkış 3. MOD-0220 veri sahibi; MOD-0220-FU01 ve MOD-0033-FU05 yakın işler. Rapor `9ada659b2898…`

## Sahibe düşen onay

1. MOD-0040-FU02 ekine «onayla». 2. Kural dosyasına `EMP` satırı (ayrı onay). 3. MOD-0290-FU08 ekine «onayla».

## Açık sorular

1. Ö-10 MOD-0290-FU08'e mi yazılsın? **Öneri:** evet; Çalışan paketindeki "MOD-0220" satırı bir sonraki sürümde düzeltilir.
2. FU08 dalı ne zaman ana dala girecek? Bilinmiyor; o ekibe sorulmalı.
3. Deneme kiracısının grup öneki ayarlı mı? Ölçülmedi; Çalışan DL-4'ün denemesinden önce bakılmalı.
