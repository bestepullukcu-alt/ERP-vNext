# Ö-4: Kişi rehberini İK servisine açma

> **TASLAK, onay değil.** Tek ek paket önerisidir (4a, 4b, 4c üç dilim). Kod izni vermez. Hazırlık tarihi: 2026-12-25.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Kısa cevap

- Rehber **MOD-0288**'indir. Ana paketi `done` ve bu üç işi kapsamıyor: **tek ek paket şart.**
- 4a okuma, 4b kişi açma ve kapama, 4c kullanılan pozisyonu koruma.
- 4a ve 4b, Ö-1'in taşınmasından **sonra** başlar; ikisi de `TrustedServiceTokenValidationExtensions.cs` dosyasını değiştirir.

## Ne ve neden

- **4a.** İK uzmanı "Ayşe" yazar; rehberde Ayşe varsa uyarı çıkar ve aynı kişi ikinci kez açılmaz.
- **4b.** Ayşe'nin işe girişi onaylanınca rehber kaydı kendiliğinden açılır. İşe başlamadan iptal edilirse kaydı pasif olur.
- **4c.** Ayşe'nin çalıştığı pozisyonu biri silmek isterse sistem reddeder: "Bu pozisyonu 1 çalışan kullanıyor."

## Ölçülen durum

| Konu | Bulgu |
|---|---|
| Kişi uçları | `PersonsController`: bul, ara, doğrula. Yazma yok; `IPersonReferenceRepository`'de de yok |
| Arama izni | `platform.person.search`; kiracı rolüne verilemiyor |
| Arama davranışı | Ad ya da kodda metin arar; en çok 100 satır; toplam sayı vermez; durum yazılmazsa pasifler de gelir |
| Türkçe harf | Büyük-küçük harf farkını geçer, **"Ayse" ile "Ayşe"yi eşlemez** |
| Kişi alanları | Ad, kod, durum, profil işareti. Doğum tarihi ve e-posta **yok** |
| Servis kimliği | Platform alıcıları bugün yalnız `Diten.MDM` adını kabul eder |

## Sözleşme

Ortak kök [öneri]: `/api/internal/v1/organization-directory`. Yalnız dizin kitlesi ve `Diten.HCM` adı. Gateway'e açılmaz. Yanıtlar `Response<T>` zarfındadır.

### 4a. Okuma

| Uç | İstek | Yanıt |
|---|---|---|
| `POST /persons/search` | `{ query, includeInactive: false, take ≤ 100 }` | `{ items: [{ id, displayName, status }], hasMore }` |
| `POST /positions/read` | `{ ids ≤ 100 }` | Birim, durum, başlangıç, bitiş, arşiv |
| `POST /organization-units/read` | `{ ids ≤ 100 }` | Şirket, durum, başlangıç, bitiş, arşiv |
| `POST /position-assignments/read` | `{ positionIds ≤ 100, onDate }` | Pozisyon, atama türü, başlangıç, bitiş |

- Ad gövdede gider; adres satırına ve günlüğe yazılmaz.
- Arama Türkçe harf ve büyük-küçük harf farkını geçer. `hasMore: true` ise İK servisi "benzer yok" diyemez.
- İstenen ama bulunmayan kimlik yanıtta yoktur; başka kiracınınki de aynı şekilde görünmez.

### 4b. Kişi yazma

| Uç | İstek | Ne yapar |
|---|---|---|
| `POST /persons` | `{ operationKey, displayName }` | Etkin kişi açar |
| `POST /persons/{id}/activate` | `{ operationKey }` | Pasif kişiyi etkinleştirir |
| `POST /persons/{id}/deactivate` | `{ operationKey }` | Etkin kişiyi pasifleştirir |

Yanıt 200: `{ personId, previousStatus, currentStatus, changedByThisKey }`.

**İşlem anahtarı.** Aynı anahtar ikinci kez hiçbir şeyi değiştirmez ve **ilk** yanıtı döndürür. Arada başka biri kişiyi değiştirmiş olsa da böyledir.
Örnek: bağlantı koptu, İK servisi aynı isteği yineledi; ikinci bir Ayşe açılmaz.
Anahtarın kaydı, kişi değişikliği ve denetim satırı aynı işlemde yazılır.

### 4c. Kullanım koruması

Platform, değişiklikten önce İK servisine sorar: `GET /api/internal/hcm/directory-usage` (Çalışan DL-6 yazar).

| Kayıt | Açık istihdam varsa reddedilen |
|---|---|
| Pozisyon | Arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan sonraya alma, birim değiştirme |
| Birim | Arşiv, silme, durum değiştirme, bitiş yazma, şirket değiştirme |

- Kiracının çalışan modülü hakkı yoksa İK servisine sorulmaz, değişiklik geçer.
- Hak var ama İK servisi yanıt vermiyorsa değişiklik **reddedilir**.
- Korunan yollar: iki denetleyicinin `PUT`, `archive` ve `DELETE` uçları.

### Hatalar

| Durum | Yanıt |
|---|---|
| Belirteç yok, geçersiz, yanlış kitle ya da yanlış servis adı | 401 ya da 403 (var olan alıcı kuralı) |
| Kişi yok ya da başka kiracıda | 404 |
| Biçimsiz istek, boş ad, 100'den çok kimlik | 400 |
| Aynı anahtar, farklı içerik | 409 `DIRECTORY_OPERATION_KEY_REUSED` [öneri] |
| Kullanılan pozisyon ya da birim | 409 `DIRECTORY_ITEM_IN_USE` [öneri] ve çalışan sayısı |
| İK servisine sorulamadı | 503 `DIRECTORY_USAGE_UNAVAILABLE` [öneri] |
| Veri tabanı okunamadı | 503; boş liste dönmez |

## Dosyalar (kök `services/Diten.Platform/`)

- **4a:** `src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs`; yeni iç denetleyici; `Features/TenantOrganization/Queries` ve işleyicileri; dört depo okuması.
- **4b:** `IPersonReferenceRepository.cs`, `PersonReferenceRepository.cs`, üç komut ve işleyicisi, işlem anahtarı koleksiyonu, `PlatformSchemaManifest.Organization.cs` (tekil dizin: kiracı + anahtar).
- **4c:** `UpdatePosition`, `ArchivePosition`, `DeletePosition`, `UpdateOrganizationUnit`, `ArchiveOrganizationUnit`, `DeleteOrganizationUnit` işleyicileri; İK istemcisi;
  `ITenantModuleAccessService` okuması; organizasyon ekranlarının 7 dilde iki mesajı.
- Var olan kişi ve pozisyon uçlarının davranışı **değişmez**; ana paketin MOD-0007 eki bunu istiyor. 4c'nin reddi bilinen tek istisnadır.

## Kiracı ve yetki

- Kiracı yalnız belirteçten gelir. Gövdede kiracı kabul edilmez.
- Kullanıcının rehber izni aranmaz; İK servisi kendi ucunda `create_draft` ve kiracı geneli izin ister.
- Üç yazma komutu denetim satırı ister (AUD-001), `tests/architecture/audit-ledger/Diten.Platform.md` içindeki `platform-islem-ici` yoluyla.
  Aktör servis, isteyen kullanıcı ayrı alandadır. Denetime kişinin **adı yazılmaz**, yalnız kimliği.

| Komut | Olay (öneri) | Yol |
|---|---|---|
| Kişi aç | `Create` | a, işlem içi |
| Etkinleştir, pasifleştir | `Update` | a, işlem içi |

## Kabul maddeleri (öneri)

**4a.** (1) Kullanıcı belirteci, iş akışı belirteci ve `Diten.MDM` reddedilir. (2) Pasif kişi varsayılan aramada yoktur. (3) "ışık özgür" araması "IŞIK ÖZGÜR"ü, "ayse" araması "Ayşe"yi bulur (Çalışan AC-21 birincisini ister).
(4) 101 eşleşmede `hasMore` doğrudur. (5) Başka kiracının kişisi, pozisyonu ve birimi görünmez.

**4b.** (6) Aynı anahtarla eşzamanlı iki açma isteği tek kişi üretir. (7) Aç, başkası pasifleştirsin, aç isteği yinelensin: kişi pasif kalır, ilk yanıt döner.
(8) Aynı anahtar farklı adla 409. (9) Denetim satırı yazılamazsa kişi de yazılmaz.

**4c.** (10) Tablodaki on bir yolun her biri ayrı ayrı reddedilir ve sayı döner. (11) Modül hakkı olmayan kiracıda İK servisine çağrı gitmez, değişiklik geçer.
(12) İK servisi yanıt vermezse kayıt değişmez. (13) Yalnız adı değişen pozisyon kaydedilir.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Servis adı denetimi kaldırılır | 1 |
| Kiracı süzgeci kaldırılır | 5 |
| İşlem anahtarı dizini kaldırılır | 6 |
| Yinelemede ilk yanıt yerine bugünkü durum döner | 7 |
| "Yanıt yok" durumunda geçiş verilir | 12 |
| `DELETE` yolu korumadan çıkarılır | 10 |

## Saat

| Dilim | Çalışan paketi | Bu taslak | Fark nedeni |
|---|---|---|---|
| 4a | 3–4 | 3,5–5 | Türkçe harf eşlemesi bugünkü aramada yok; ek ad alanı ve eski kayıtların doldurulması gerekebilir |
| 4b | 3,5–5,5 | 3,5–5,5 | — |
| 4c | 3–4 | 3–4 | 7 dilde iki mesajın bu tahminde olup olmadığı yazmıyor |
| **Toplam** | **9,5–13,5** | **10–14,5** | |

## Bekleyen iş

4a: Çalışan DL-3 ve DL-5. 4b: DL-5 ve DL-6. 4c hiçbirini durdurmaz, DL-6'dan sonra yazılır ve **ilk gerçek çalışandan önce** biter.
4a, Ö-3'ün dizin çiftini ve Ö-1'in taşınmasını bekler.

## Kimlik ve keşif

- Kimlik: **ID: ayrılacak**, üst kimlik MOD-0288.
- `--discover "person directory service access"`: çıkış 3, inceleme gerekli. Rapor `9e1333784e33…`. Sahip olarak MOD-0288 çıktı.
- **Dikkat:** `origin/hr-future` dalında başka bir MOD-0288-FU02 var: "Person Reference Directory Projection" (kişi kaydını İK'dan besleme, 2026-08-10).
  Konusu 4b'ye çok yakın ve ana daldaki FU02 ile numarası çakışıyor. Yeni paket bu eski taslağın yerini aldığını açıkça yazmalı.

## Sahibe düşen onay

Paket yazılıp incelendikten sonra tek «onayla». Paket üç dilimi de kapsar.

## Açık sorular

1. `hr-future` dalındaki eski FU02 taslağı bırakılsın mı? **Öneri:** evet, bu paket yerini alır.
2. Türkçe harf eşlemesi rehberde mi, İK servisinde mi yapılsın? **Öneri:** rehberde; İK servisi yalnız gelen satırları karşılaştırabilir, gelmeyeni göremez.
