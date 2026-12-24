# Ö-3 B: MOD-0018 eki, tam metin (onaylayıcı soruları)

> **TASLAK, onay değil.** Paket değildir; kod, kimlik ayırma, izin tohumu ya da dağıtım izni vermez. Hazırlık tarihi: 2026-12-25.
> Kod okundu (`origin/main` `b321fb4b6`); derleme ve test koşulmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar «onayla» ile kesinleşir.
> İkinci sürüm: bağımsız incelemenin K-9 ve K-10 bulguları işlendi (`docs/records/reviews/four-modules/2026-12-25-critical-pack-drafts-review.md`).

## Kısa cevap

- **Ne:** kimlik servisine iki salt okunur iç uç: "bu izinleri kim taşıyor" ve "bu kişi bu izinleri taşıyor mu".
- **Nereye:** MOD-0018 altında **yeni ek paket** (**ID: ayrılacak**). Ana paket değişmez.
- **Yeni izin anahtarı, rol, tohum ve veri değişikliği yok.** Kimsenin yetkisi artmaz.
- İki 422 ayrı kod taşır: "çok fazla kişi" ile "böyle bir izin yok" karışmaz.
- **Saat:** 4–6. İzin'in beşinci çifti bu eki **etkilemez**.

**Örnek.** Ayşe'nin işe girişini kim onaylayabilir? Mehmet'in izni dün alındı; onay ona gitmemeli. Onay anında Mehmet'in elindeki eski belirteç de sonucu değiştirmemeli.

## Neden yeni ek paket

| Yol | Sonuç |
|---|---|
| **Yeni ek paket (öneri)** | Emsal: kimlik servisine dokunan MOD-0018 işleri (FU16…FU33) ayrı eklerdir |
| Ana paketi değiştirmek | Ana paket `services/Diten.AuthService/**` yolunu **korunan** sayar (satır 112) ve kimlik servisinin rol–izin yönetimini kapsam dışı bırakır (satır 43). Bu kuralı delmek ötekileri de açar |

---

## BÖLÜM 1 — Pakete girecek tam metin

`<ID>` yerine ayrılan numara yazılır; başka boşluk yoktur.

~~~~markdown
---
id: <ID>
name: User Permission Holder Read Endpoints
parent: MOD-0018
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: none
status: draft
owner: auth-owner
branch: feature/pss/<ID>-permission-holder-read
started: 2026-12-29
target: 2026-12-30
form_field_count: 0
---

# <ID>: İzni taşıyanları okuma

> Golden Reference: ikisi de değil. Ekran, form ve liste yok. Yeni varlık yok (`entity_base: none`).
> Bu metne onay; izin tohumu, rol ataması, sır, ayar ya da dağıtım izni vermez.

## Module Summary

İş modülleri bir onayı kime göndereceğini ve karar anında o kişinin hâlâ yetkili olup olmadığını sormalıdır. Bugün bunu yanıtlayan uç yok: `internal/roles/authorize` yalnız "bu kişide bu rol var mı" der.
Bu paket iki iç okuma ucu ekler. İlk kullanan İK servisidir (MOD-0251, DL-4 ve DL-5); uçlar İK'ya özel değildir.

## Ownership and Boundaries

- MOD-0018 "etkin izin" kuralının sahibidir. Bu paket o kuralı **okur**, değiştirmez.
- Onaylayıcıyı seçmek, göndereni ve konu kişiyi çıkarmak, 100 aday sınırını uygulamak çağıran modülün işidir.
- E-posta ve ad bu uçlardan dönmez; onlar için `internal/users/contacts` ve `internal/users/display-names` vardır.
- Çağıran servislere dokunulmaz (XMC-001).

## Owned Objects

- `GET` değil `POST`: kimlikler ve anahtarlar adreste, dolayısıyla erişim günlüğünde görünmesin.
- İki uç, iki sorgu, iki işleyici, iki doğrulayıcı, bir okuma arayüzü.
- Yeni koleksiyon, dizin, izin anahtarı, rol ve olay yok.

## Entity Fields

Değişmez. Okunanlar: `users`, `userRoles`, `roles`, `rolePermissions`, `permissions`.

## Sözleşme

**1. `POST /internal/users/permission-holders`**

İstek: `{ "tenantId": "<guid>", "permissionKeys": ["mod0251.employee.approve", "platform.workflow.tasks.approve"] }`
Yanıt 200: `{ "userIds": ["<guid>"] }`. Anahtarların **hepsini** taşıyan etkin kullanıcılar; kimliğe göre sıralı. Kimse yoksa boş liste ve 200.

**2. `POST /internal/users/permission-check`**

İstek: `{ "tenantId": "<guid>", "userId": "<guid>", "permissionKeys": ["…"] }`
Yanıt 200: `{ "holdsAll": false, "missing": ["platform.workflow.tasks.reject"] }`. `missing` istekteki sırayı korur.

| Durum | Yanıt | `code` |
|---|---|---|
| İç anahtar yok ya da yanlış | 401 | yok (var olan iç uçlarla aynı gövde) |
| `tenantId` ya da `userId` boş; liste yok, boş, 10'dan uzun; anahtar boş ya da 200 karakterden uzun | 400 | yok |
| Katalogda olmayan ya da silinmiş izin anahtarı | 422 | `PERMISSION_KEY_UNKNOWN` |
| 500'den çok kişi (yalnız 1. uç) | 422 | `PERMISSION_HOLDERS_TOO_MANY` |
| Kullanıcı yok, pasif, silinmiş, platform ya da tedarikçi hesabı, başka kiracıda (yalnız 2. uç) | 404 | yok; altı hâlin gövdesi aynıdır |

- Hata gövdesi: `{ "message": "…", "code": "…" }`. Bilinmeyen anahtarlar `unknownKeys` alanında döner; kişi sayısı dönmez.
- Çağıran 422'nin iki kodunu ayrı okur: bilinmeyen izin bir kurulum hatasıdır (İK 503 der), çok kişi bir yetki düzeni sorunudur (İK "100'den çok aday" der). Tanımadığı kodu "kimse yok" saymaz.
- Çağıranın süresi 3 saniye, okumada tek yineleme. Yanıt yoksa sonuç "bilinmiyor"dur.

**Etkin izin kuralı (girişle aynı)**

1. Kullanıcının bu kiracıdaki canlı rol atamaları ve canlı rolleri alınır.
2. Rollerin canlı izinleri birleştirilir.
3. Sonuç var olan `ITenantEffectivePermissionResolver`'dan geçer. Bu sınıf izinleri tek tek ve kiracı düzeyinde eler; bu yüzden istekteki anahtarlar için **bir kez** sorulur. Elenen anahtar varsa kimse "hepsini taşıyor" sayılmaz.
4. "Etkin kullanıcı": `IsActive`, silinmemiş, `IsPlatformAccount` değil, `IsSupplierAccount` değil. Geçici parola kilidi kişiyi adaylıktan çıkarmaz.
5. Anahtarlar küçük harfe çevrilir ve tekilleştirilir.

## Repo Scope

Üretim (`services/Diten.AuthService/src/` altında):

- `Diten.AuthService.Api/Controllers/InternalUserPermissionsController.cs` (yeni; rota `internal/users`). `InternalUsersController.cs` değişmez.
- `Diten.AuthService.Application/Features/UserPermissions/Queries/GetPermissionHoldersQuery.cs`, `CheckUserPermissionsQuery.cs` (yeni)
- `Diten.AuthService.Application/Features/UserPermissions/Handlers/QueryHandlers/GetPermissionHoldersHandler.cs`, `CheckUserPermissionsHandler.cs` (yeni)
- `Diten.AuthService.Application/Features/UserPermissions/Validators/GetPermissionHoldersValidator.cs`, `CheckUserPermissionsValidator.cs` (yeni)
- `Diten.AuthService.Application/Features/UserPermissions/UserPermissionsModels.cs` (yeni)
- `Diten.AuthService.Application/Common/Interfaces/IPermissionHolderReader.cs` (yeni)
- `Diten.AuthService.Persistence/Repositories/PermissionHolderReader.cs` (yeni) ve Persistence'ın bağımlılık kaydına tek satır

Testler: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/InternalUserPermissionsControllerTests.cs` ve `PermissionHolderReaderMongoTests.cs` (yeni)

## Protected Paths

Repo Scope'ta sayılmayan her yol. Adıyla: `DataSeeder.cs`, `ExplicitGrantOnlyPermissions.cs`, `DefaultRolePermissionTemplate.cs`, `BaselineGrantRetraction.cs`, `TenantEffectivePermissionResolver.cs`, giriş ve yenileme işleyicileri,
`services/Diten.Platform/**`, `services/Diten.HcmService/**`, `gateway/**`, `frontend/**`, her `appsettings*.json`, `.antigravity/**`, `execution/approvals/**`, `execution/registries/**`, MOD-0018 ana paketi ve ekleri.

## Dependencies

- Yeni iş beklemez; MOD-0033 çiftlerini de beklemez (bu uçlar belirteç değil iç anahtar ister).
- Hesap–kişi bağı (Ö-7) aynı serviste ve aynı rota ailesindedir; ikisi aynı anda yazılmaz.
- `mod0251.employee.approve` ve `mod0251.employee.read-tenant-wide` katalogda yoksa uç 422 döner. İkincisini Ö-6 ekler.

## Runtime Constraints

- Yalnız okur. Hiçbir koleksiyona yazmaz, belirteç üretmez, oturum açmaz.
- Kiracı süzgeci **sorgunun içindedir**. Var olan `GetPermissionsByRolesAsync` bütün kiracıların satırlarını belleğe alır (`RolePermissionRepository.cs:28`, `:37`); yeni okuyucu onu kullanmaz ve değiştirmez.
- 500 sınırı süzmelerden **sonra** ölçülür; liste sessizce kesilmez.
- Günlükte yalnız kiracı, anahtar sayısı, sonuç durumu ve kişi **adedi** vardır. Kişi kimliği, ad ve e-posta yazılmaz.
- **Bilinen sınır:** iç anahtar bütün servislerde aynıdır ve kiracıyı çağıran yazar. Anahtarı ele geçiren, herhangi bir kiracının onaylayıcı listesini alabilir. Var olan iç uçlar da böyledir; bu paket onu düzeltmez.
  Karşılık: uç Gateway'e açılmaz, yanıt yalnız kimlik taşır, toplu döküm için anahtar ve kiracı bilinmelidir.
- **Bilinen sınır, PPM izinleri:** kiracının modül hakkı okunamazsa ortak çözücü PPM izinlerini **sessizce** eler (`TenantEffectivePermissionResolver.cs:45-48`; hak listesi eksik ya da çift ise `:55-58`). O anda bir PPM izni sorulursa yanıt "bilinmiyor" değil, "kimse taşımıyor" olur; girişte de böyledir.
  İK'nın sorduğu dört izin PPM izni değildir ve etkilenmez. PPM izniyle soran ilk modülden önce çözücü bu hâli ayrı bildirmelidir; o güne dek çağıran bu yanıtı kesin "yok" saymaz.

## Layout & Shell Contract

Uygulanmaz: ekran yok, Razor layout yok.

## Backend File Convention

`Queries/`, `Handlers/QueryHandlers/`, `Validators/`, tek `UserPermissionsModels.cs`. Komut yok, bu yüzden `CommandHandlers/` yok. İşleyici adında `Query` soneki yoktur.

## Frontend File Contract

Uygulanmaz.

## Validation Rules

| Alan | Kural | Hata |
|---|---|---|
| `tenantId` | boş olmayan GUID | 400 |
| `userId` | boş olmayan GUID (2. uç) | 400 |
| `permissionKeys` | 1–10 öğe; ölçüm tekilleştirmeden önce | 400 |
| her anahtar | dolu, en çok 200 karakter, katalogda canlı | 400; katalogda yoksa 422 |

## Failure Path to Verify

İç anahtar yok; kiracı boş; 11 anahtar; bilinmeyen anahtar; silinmiş izin; pasif kullanıcı; silinmiş rol; başka kiracının rolü; 500 ve 501 kişi; veritabanı yanıtsız (5xx, boş liste **değil**).

## Authorization Convention

Kullanıcı belirteci ve `[HasPermission]` kullanılmaz. Yetki `X-Internal-Api-Key` ile, var olan `IInternalEventAuthService.IsAuthorized` üzerinden; öteki `internal/*` uçlarıyla aynıdır. Yeni izin anahtarı yoktur.

## Gateway / API Routing Decision

Rota eklenmez. `ocelot.json` bugün `/internal` yolu taşımaz ve öyle kalır.

## Acceptance Criteria

- [ ] AC-1 (zorunlu) — [DL-1] Dört iznin dördünü taşıyan etkin kullanıcı listededir; üçünü taşıyan yoktur. İzinler iki ayrı rolden gelse de sayılır. Sabotaj: "hepsi" yerine "herhangi biri".
- [ ] AC-2 (zorunlu) — [DL-1] Pasif, silinmiş, platform ve tedarikçi hesapları listede yoktur; tek kişi sorusu 404 döner. Sabotaj: her denetim ayrı ayrı kaldırılır.
- [ ] AC-3 (zorunlu) — [DL-1] Mehmet'in rolü alınınca hemen sonraki soruda `holdsAll` false olur ve listeden çıkar; elindeki eski belirteç sonucu değiştirmez. Sabotaj: yanıt önbelleğe alınır.
- [ ] AC-4 (zorunlu) — [DL-1] A kiracısının sorusunda B'nin kullanıcısı, rolü ve ataması etkisizdir; B'nin kullanıcısı için tek kişi sorusu, hiç olmayan kimlikle **aynı** 404'ü verir. Gerçek Mongo. Sabotaj: kiracı süzgeci kullanıcı, rol, atama ve izin okumasından ayrı ayrı kaldırılır.
- [ ] AC-5 (zorunlu) — [DL-1] Silinmiş rol, silinmiş atama, silinmiş rol–izin satırı izin vermez. Sabotaj: silinmişlik süzgeci kaldırılır.
- [ ] AC-6 (zorunlu) — [DL-1] Katalogda olmayan ya da silinmiş izin 422 `PERMISSION_KEY_UNKNOWN` döner, boş liste değil. Sabotaj: bilinmeyen anahtar atlanır.
- [ ] AC-7 (zorunlu) — [DL-1] 500 kişi 200 döner; 501 kişi 422 `PERMISSION_HOLDERS_TOO_MANY` döner ve gövdede kimlik yoktur; 501'in biri pasifse 200 döner. Sabotaj: liste 500'de kesilir; ayrıca sınır süzmeden önce ölçülür.
- [ ] AC-8 (zorunlu) — [DL-1] İki 422'nin kodu farklıdır ve sözleşme testinde sabittir. Sabotaj: ikisi aynı koda indirilir.
- [ ] AC-9 (zorunlu) — [DL-1] **Girişle eşitlik:** aynı veri üzerinde, bir kullanıcının giriş belirtecindeki izin kümesi ile tek kişi sorusunun yanıtı aynıdır; ortak çözücünün elediği bir PPM izniyle de ölçülür. Sabotaj: çözücü atlanır.
- [ ] AC-10 (zorunlu) — [DL-1] İç anahtar yoksa ya da yanlışsa 401 döner ve veritabanı okunmaz; 11 anahtar, boş liste ve boş kiracı 400 döner. Sabotaj: iç anahtar denetimi kaldırılır.
- [ ] AC-11 (zorunlu) — [DL-1] Başarılı ve reddedilen çağrıların günlüğünde kişi kimliği, ad ve e-posta yoktur. Sabotaj: liste günlüğe yazılır.
- [ ] AC-12 (zorunlu) — [DL-1] Veritabanı yanıtsızken yanıt 5xx'tir; boş liste ya da `holdsAll: false` değildir. Sabotaj: hata yakalanıp boş liste dönülür.
- [ ] AC-13 (zorunlu) — [DL-1] Var olan `internal/users` ve `internal/roles` testleri değişmeden yeşildir; HTTP düzeyinde `internal/users/contacts` bugünkü yanıtı verir. Gateway'in rota dosyasında üst yolu `/internal` ile başlayan ya da alt yolu bu iki uca giden rota yoktur. Sabotaj, ayrı ayrı: yeni denetleyiciye aynı yöntem ve yolla (`GET contacts`) ikinci bir uç eklenir, var olan uç yanıt veremez; rota denetimine verilen **kopyaya** `/internal/{everything}` eklenir (`ocelot.json`'un kendisi değişmez).

## Test Expectations

HTTP düzeyinde denetleyici testleri ve gerçek Mongo testleri. AC-4, 5, 7 ve 9 bellek içi sahteyle kapanmaz. Her sabotaj ayrı koşulur, kırmızı görülür, geri alınır.

## Ready-for-dev Checklist

- [ ] Kimlik ayrıldı, ön kontrol yeşil, kayıt defterinde satır var
- [ ] İki uç adı ve iki hata kodu onaylandı; Çalışan DL-4 iş metni aynı adları kullanıyor
- [ ] Bağımsız inceleme tamam; onay satırı bu sürümün sha256'sını taşır

## Implementation Notes

Okuyucu önce rol–izin satırlarını kiracı ve izin kimliğiyle, sonra atamaları kiracı ve rolle, en son kullanıcıları kiracı ve kimlikle okur. Kullanıcı sayısı kadar sorgu atılmaz. Var olan dizinler yetmezse dilim durur; dizin eklemek kapsam değişikliğidir. Paketin plan satırı yoktur; iş MOD-0251'in ön koşulu Ö-3'ten gelir.

**Geri alma.** Şema ve veri değişikliği yoktur; commit geri alınır. Önce çağıran özellik kapatılır: İK servisi 404 görünce gönderme ve onayda "şu an denetlenemedi" demeli, "aday yok" dememelidir.

## Follow-up Items

- İç anahtarın servis başına ayrılması ya da servis belirtecine geçiş (bütün `internal/*` uçları için, ayrı iş).
- `GetPermissionsByRolesAsync`'in kiracı süzgecini sorguya alması.
- Ortak çözücünün "modül hakkı okunamadı" hâlini ayrı bildirmesi (PPM izinleri; bütün çağıranları etkiler, ayrı iş).

## Audited Events

Yazma komutu yoktur; iki sorgu da salt okunurdur. Denetim defterine satır eklenmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: iki okuma ucu | Sözleşme, Repo Scope, Validation Rules, Acceptance Criteria | otomatik test, gerçek Mongo | plan kimliği yok | plan satırı yok |
~~~~

---

## BÖLÜM 2 — Eski ve yeni cümleler

| Yer | Eski | Yeni |
|---|---|---|
| MOD-0018 ana paketi (`ce2f5f6749f8…`), satır 43, 112, 213 | "`Diten.AuthService` Roles/Permissions CRUD" kapsam dışı; "`services/Diten.AuthService/**` … bu pack disinda"; "Yeni public endpoint acilmaz" | **Değişmez.** Ek kendi kapsamını taşır; uçlar dışarı açık değildir |
| `module-id-registry.md`, MOD-0018 satırlarının sonu; onaydan önce ayrı commit | satır yok | `\| <ID> \| User Permission Holder Read Endpoints \| user-permission-holder-read-endpoints \| Follow-up \| draft \|  \| MOD-0018 \| platform-shared-services \| <ön kontrol çıktısı ve tarihi> \|` |
| `o3-service-pairs.md`, "Dosyalar", B | "`InternalUsersController.cs`" | Yeni denetleyici dosyası: var olanın kurucusu ve testleri değişmez, Ö-7 ile çakışma azalır |
| Aynı dosya, B tablosu | iki ayrı durumda kodsuz "422" | `PERMISSION_KEY_UNKNOWN` ve `PERMISSION_HOLDERS_TOO_MANY` |
| Aynı dosya, açık soru 3 | "Tedarikçi hesapları elensin mi?" | Kapandı sayılabilir: tedarikçi hesabına kiracı rolü zaten verilemiyor (`AccountKind.cs`, `AssignRole` reddi). Yine de ikinci kilit olarak elenir |

## Beşinci çift (İzin)

**Bu ekte karşılığı yoktur.** Beşinci çift yalnız MOD-0033 ekini büyütür. İzin aynı iki ucu kendi anahtarlarıyla kullanabilir; bunun için bu metin değişmez. B2'de gerekmez.

## Saat

| Parça | Saat |
|---|---|
| Uçlar, sorgular, okuyucu | 1,5–2 |
| HTTP ve Mongo testleri, girişle eşitlik | 1,5–2,5 |
| Sabotaj turu ve rapor | 1–1,5 |
| **Toplam** | **4–6** |

**Neden arttı (3,5–5 idi):** on üç ölçütün sabotajları tek tek koşulur (yalnız AC-2 ve AC-4 birlikte sekiz koşudur), dört ölçüt gerçek Mongo ister, girişle eşitlik iki yolu aynı veriyle kurar.
MOD-0033 ekiyle (3–5) birlikte **7–11**; plan 6–9 yazıyor, güncellenmeli.

## Bekleyen iş

Çalışan DL-4 (aday listesi) ve DL-5 (karar anında yeniden bakış).

## Kimlik ve keşif

**ID: ayrılacak**, üst kimlik MOD-0018. `--discover "User permission holder read endpoints"`: çıkış 3; kayıt 1, paket 1, Gateway 2, görev 2 bulgu. Rapor `eedd3e6cd67b…`. Bulgular bağımsız incelemede tek tek okunmalı.
FU33 kendi dalında dolu; FU35 adlı bir dal da var. Bu yüzden "sıradaki boş numara" varsayılmaz; numarayı kayıt defteri sahibi verir.

## Sahibe düşen onay

**29 Aralık sabahı** bu metne «onayla». Öncesinde: kimlik ayırma, kayıt satırı, bağımsız inceleme. MOD-0033 ekiyle aynı mesajda istenebilir ama iki ayrı onay satırıdır.

## Doğrulanmayanlar

- Test ve hız ölçümü yapılmadı. Var olan dizinlerin yeterli olduğu varsayımdır.
- Davetli ama henüz girmemiş hesabın `IsActive` değeri için koddaki iki açıklama çelişiyor (giriş işleyicisi "pasif", `contacts` ucu "etkin" diyor). Uç yalnız `IsActive`'e bakar; test iki hâli de yazar.
- Giriş, rol adından role gider; aynı adlı iki rol varsa sonuç ayrışabilir. AC-9 bunu da ölçmelidir.

## Açık sorular

1. Davetli hesap aday olsun mu? **Öneri:** `IsActive` ne diyorsa o; ayrı kural yazılmasın.
2. Her soru merkezi denetime yazılsın mı? **Öneri:** hayır; okuma ucudur, adetli günlük yeter.
