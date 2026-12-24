# Ö-3: İK servisinin kimliği ve onaylayıcı soruları

> **TASLAK, onay değil.** Paket değildir; kod, dağıtım ya da kimlik ayırma izni vermez. Hazırlık tarihi: 2026-12-25.
> **Pakete girecek tam metin:** `o3-pack-addendum-mod-0033.md` (çiftler) ve `o3-pack-addendum-mod-0018.md` (onaylayıcı soruları). Fark varsa onlar geçerlidir.
> İkinci sürüm: bağımsız inceleme işlendi. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Kısa cevap

- Bu iş **iki sahibe** ait. Servis–alıcı çiftleri **MOD-0033**'ün, "kim onaylayabilir" soruları **MOD-0018**'in.
  Çalışan paketi ikisini de MOD-0018'e yazıyor; düzeltilmeli.
- **Ayrı paket şart.** Koddaki kural açık: "Adding a client is a code change with its own approval" (`ServiceIdentityTokenAudiencePolicy.cs`).
- Aynı dosyayı bekleyen bir iş var: MOD-0033-FU05. İkisi aynı anda yazılmaz.

## Ne ve neden

İK uzmanı forma "Ayşe" yazar. İK servisi rehbere "bu kişi var mı?" diye sormalı. Uzmanın rehber izni yok, bu yüzden soruyu **servis kendi adıyla** sorar.
Bunun için kimlik servisinin İK servisini tanıması gerekir; bugün tanımıyor.

İkinci soru: Ayşe'nin işe girişini kim onaylayabilir? Mehmet'in izni dün alındıysa onay ona gitmemeli.

## Ölçülen durum

| Konu | Bulgu |
|---|---|
| Çift tablosu | 7 çift var (`Diten.MDM` 3, üretim, tedarik zinciri 2, GOAL). `Diten.HCM` ve `Diten.Platform` yok |
| Tablonun sahibi | MOD-0033: FU02 §2, FU03 §2, FU04 §2 |
| Bir istemci | Yalnız **tek** alıcı kitlesi alır. Dört yol için dört istemci gerekir |
| Belirli izni taşıyanları listeleyen uç | Yok. `internal/roles/authorize` yalnız "bu kişide bu rol var mı" der |
| Yakın emsal | `InternalUsersController`: `X-Internal-Api-Key`, `tenantId` zorunlu, en çok 500 kimlik |

**MOD-0033-FU05 ile çakışma.** FU05, `Diten.Platform` → MDM çiftini ekler. Paketi ve **onay satırı** kimlik tarafının dalında (24 Aralık'tan beri `chore/auth/batch-2026-12-24-approvals`); ana dalda değil, kodu yazılmamış. Gecikirse izlenecek yol: `o3-pack-addendum-mod-0033.md`, "FU05 ve dördüncü çift".

- Aynı üretim dosyası ve aynı testler değişir. FU05'in kendi kuralı: bu dosyada bir seferde bir değişiklik.
- FU05 "Platform başka kitle alamaz" diye ölçer (AC-2). Bizim Platform → HCM çiftimiz (4) önce girerse bu onaylı metin değişmek zorunda kalır; bu yüzden 4. çift FU05'ten sonra girer. İlk üç çift FU05'i bozmaz.
- `Diten.Platform` adı bir kez tanımlanır: FU05 ekler, 4. çift onu kullanır.
- Aynı dosyayı MOD-0262-FU01, MOD-0012-FU01, MOD-0040-FU02 (DL-9), MOD-0126 ve MOD-0290-FU08 da anıyor.

## Sözleşme

### A. Çiftler (MOD-0033)

| Sıra | İstemci kodu [öneri] | Servis adı | Kitle | Bekleyen dilim |
|---|---|---|---|---|
| 1 | `svc-hcm-directory` | `Diten.HCM` | `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` [öneri, yeni] | Çalışan DL-3 |
| 2 | `svc-hcm-workflow` | `Diten.HCM` | `TRUSTED_WORKFLOW_CONSUMER` | DL-4 |
| 3 | `svc-hcm-mdm` | `Diten.HCM` | `TRUSTED_MDM_REFERENCE_CONSUMER` | DL-5 |
| 4 | `svc-platform-hcm-usage` | `Diten.Platform` | `TRUSTED_HCM_DIRECTORY_USAGE_CONSUMER` [öneri, yeni] | DL-6, Ö-4c |
| 5 | `svc-platform-hcm-summary` | `Diten.Platform` | `TRUSTED_HCM_EMPLOYEE_SUMMARY_CONSUMER` [öneri, yeni] | DL-9, İzin DL-4 |

- İstek ve yanıt değişmez: var olan `POST /api/internal/v1/auth/service-tokens/issue`. Belirteç 300 saniye yaşar ve tek kiracı içindir.
- Tabloda olmayan çift, yanlış harf büyüklüğü ya da kiracı izni olmayan istek bugünkü hata yanıtını alır; yeni hata kodu açılmaz.
- İstemci kodu değişirse belirteçteki `sub` da değişir (koddan türetilir). MDM bu değeri sabit yazar; **ad baştan sabitlenmeli**.

### B. Onaylayıcı soruları (MOD-0018)

İkisi de `X-Internal-Api-Key` ister; yalnız okur.

`POST /internal/users/permission-holders` [öneri]

- İstek: `{ "tenantId": "…", "permissionKeys": ["mod0251.employee.approve", "…"] }`, en çok 10 anahtar.
- Yanıt 200: `{ "userIds": ["…"] }`. Yalnız **bütün** anahtarları taşıyan, **etkin** kullanıcılar.

`POST /internal/users/permission-check` [öneri]

- İstek: `{ "tenantId": "…", "userId": "…", "permissionKeys": ["…"] }`
- Yanıt 200: `{ "holdsAll": false, "missing": ["platform.workflow.tasks.reject"] }`

| Durum | Yanıt |
|---|---|
| Anahtar yok ya da yanlış | 401 |
| `tenantId` boş, liste boş ya da 10'dan çok | 400 |
| Kullanıcı yok, pasif ya da başka kiracıda | `permission-check` 404 |
| İzin anahtarı katalogda yok | 422 `PERMISSION_KEY_UNKNOWN`; "kimse yok" denmez, yazım hatası gizlenmesin |
| 500'den çok kişi | 422 `PERMISSION_HOLDERS_TOO_MANY`; liste sessizce kesilmez |

Adaylık için dört izin birlikte sorulur: `mod0251.employee.approve`, `mod0251.employee.read-tenant-wide`, `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject`.

**Bilinen sınır.** İç anahtar bütün servislerde aynıdır ve kiracıyı çağıran yazar. Anahtarı ele geçiren herhangi bir kiracıda "kim onaylayabilir" listesini alabilir.
Var olan iç uçlar da böyledir; bu iş onu düzeltmez. Karşılık: uç Gateway'e açılmaz ve her çağrıda kiracı, sonuç ve **adet** günlüğe yazılır; kimlik listesi yazılmaz.

### C. Bütün uçlar için süre ve "yanıt yok" kuralı

Ö-4, Ö-5, Ö-7 ve Ö-10 da bu tabloya uyar. Emsal: İzin paketi 3 saniye ve tek yineleme yazar.

| Çağrı | Süre | Anında yineleme | Yanıt yoksa |
|---|---|---|---|
| Okuma, kullanıcı ekranda beklerken (Ö-4a arama, Ö-5, Ö-7 arama) | 3 sn | 1 | Ekran "şu an denetlenemedi" der; "benzer yok" ya da "bugün şu gün" demez |
| Okuma, karar anında (Ö-3 B, Ö-4a, Ö-5, Ö-10) | 3 sn | 1 | İstek "Onay bekliyor" kalır, arka plan yeniden dener (Çalışan AC-56) |
| Yazma (Ö-4b, Ö-7 bağ) | 3 sn | Yok; arka plan **aynı anahtarla** yineler | İşlem sürüyor sayılır; sonuç bilinmeden telafi yapılmaz |
| Kullanım sorusu (Ö-4c, Platform → HCM) | 3 sn | Yok | 503, dizin değişmez |

400, 401 ve 403 yinelenmez; işletime bildirilir. Hiçbiri "yok" ya da "temiz" diye okunmaz. Sayfalı aramada süre sayfa başınadır.

## Dosyalar

- **A:** `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs` ve FU05'in saydığı 9 test dosyası.
- **B:** `…/Diten.AuthService.Api/Controllers/InternalUsersController.cs`, `Application` altında iki yeni sorgu ve işleyicisi, HTTP ve Mongo testleri.
  Etkin izin var olan `ITenantEffectivePermissionResolver` / `TenantEffectivePermissionResolver` ile hesaplanır; depolar (`IPermissionRepository`, `IRolePermissionRepository`,
  `IUserRoleRepository.GetUserIdsByRoleAsync`) yalnız ona girdi verir. Rolleri ve izinleri elle birleştiren ikinci bir kural yazılmaz.
- **İşletim:** istemci bildirgesi ve kiracı listesi (`docs/guides/operations/service-trust-chain-runbook.md`). Sır depoya yazılmaz.
- Alıcı taraf bu işte **değil**: Platform dizini Ö-4a'da, MDM Ö-10'da, onay motoru Ö-1'de, HCM Çalışan DL-6'da.

## Kiracı ve yetki

- Her belirteç tek kiracıya bağlıdır; istemcinin o kiracı için kayıtlı hakkı olmalıdır.
- Alıcı hem kitleye hem servis adına bakar. Onay motorunun belirteci rehberde geçmez.
- B uçlarında kiracı gövdeden gelir; bu yüzden uçlar Gateway'e açılmaz ve kullanıcı belirteciyle çalışmaz.
- İzin hesabı girişte belirtece yazılan kuralla aynıdır: aynı çözücü sınıf çağrılır.
- Yazma komutu yoktur. Belirteç verilişini kimlik servisi bugün denetler.

## Kabul maddeleri (öneri)

1. Beş çift için belirteç verilir; tablodaki her başka birleşim reddedilir.
2. `diten.hcm` ve `Diten.HcmService` reddedilir.
3. Dizin istemcisi iş akışı kitlesini, iş akışı istemcisi dizin kitlesini alamaz.
4. Kiracı hakkı olmayan istemci o kiracı için belirteç alamaz.
5. Dört iznin üçünü taşıyan ve pasif olan kullanıcılar aday listesinde yoktur.
6. İzni alınan kullanıcı hemen sonraki soruda "hayır" yanıtını alır; eski belirteci sonucu değiştirmez.
7. Başka kiracının kullanıcısı listede çıkmaz; tek kişi sorusu 404 döner.
8. Katalogda olmayan izin 422, iç anahtarsız çağrı 401 döner.
9. Rolünde izin yazan ama ortak çözücünün elediği kullanıcı aday değildir (çözücü bugün yalnız PPM izinlerini eliyor; ölçüm öyle bir izinle yapılır).

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Çift tablosuna `Diten.HCM` × her kitle eklenir | Madde 1 ve 3 |
| Servis adı karşılaştırması harf duyarsız yapılır | Madde 2 |
| "Bütün izinler" yerine "herhangi biri" | Madde 5 |
| Kiracı süzgeci kaldırılır | Madde 7 |
| Etkin kullanıcı denetimi kaldırılır | Madde 5 |
| Bilinmeyen izinde boş liste döner · iç anahtar denetimi kaldırılır | Madde 8 |
| Ortak çözücü yerine rol izinleri doğrudan okunur | Madde 9 |

## Saat

| Parça | Saat |
|---|---|
| Dizin çifti (1) | 1,5–2,5 |
| Öteki üç çift ve B | 5,5–8,5 |
| **Ö-3 toplamı** | **7–11** (Çalışan paketi 6–9 yazıyor; neden iki ek metnin "Saat" bölümünde) |
| İzin için 5. çift | +0,5–1 |

1. çift ve 2–4 aynı anda onaylanırsa tablo bir kez açılır; ayrı ayrı girerse her seferinde aynı 9 test yeniden ölçülür.

## Bekleyen iş

Çalışan DL-3 (1. çift), DL-4, DL-5, DL-6, DL-9; İzin DL-4 ve DL-16.
Ö-7 (hesap–kişi bağı) aynı servisin aynı dosyalarına dokunur ve kimlik tarafındadır; aynı anda yazılmaz (`o7-account-person-link.md`).

## Kimlik ve keşif

- Kimlik: **ID: ayrılacak**. Aday üst kimlikler: A için MOD-0033, B için MOD-0018. FU05 ve FU33 numaraları dolu.
- `--discover "HCM service identity audience pairs"`: çıkış 3, inceleme gerekli. MOD-0033-FU03 çıktı; kardeş iş, aynı tablo. Rapor `3589b818ea90…`
- `--discover "approver candidates permission check"`: çıkış 3. Yalnız sözcük benzerliği; aynı işi yapan paket yok. Rapor `a2e126a03ce7…`

## Sahibe düşen onay

İki ek paketin «onayla» sözü (A ve B), ve FU05 ile sıranın seçimi. İki paket tek onay mesajında istenebilir.

## Açık sorular

1. İki paket mi, tek paket mi? **Öneri:** iki ek; sahipleri farklı, A tek başına DL-3'ü açar.
2. FU05 önce mi girsin? **Öneri:** ilk üç çift önce, çünkü DL-3 1. çifti bekliyor; 4. çift FU05'ten sonra.
3. Aday listesinde tedarikçi hesapları elensin mi? **Öneri:** evet. Kodda hesap türü var (`AccountKind.Supplier`), ama bu soru için kural yazılı değil.
