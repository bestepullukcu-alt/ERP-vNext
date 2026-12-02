# MOD-0018-FU31 — DL-2 tasarım kaydı 02: Viewer geri alma koşucusu ve tasarım kaydı 01'in DL-2 kuralları

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Tür:** CT tasarım kaydı. Sahip kararı değildir. Kapsam eki (D-9) için sahip kararı ayrı kayıttadır: `mod-0018-fu31-decisions-10.md` ("Evet, ekle", 2026-11-19 09:52).
- **Dayanak:**
  - Paket `MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md`, onaylı sürüm sha256 `07db3711…` (sahip kaydı 07). Paket değişmez.
  - Paketin DL-2 bölümleri:
    - Repo Scope (satır 271-300);
    - Runtime Constraints "DL-2 — Viewer geri alma koşucusu" (satır 419-440);
    - AC-18…AC-20 (satır 722-724);
    - Audited Events (satır 980-1011).
  - Sahip kaydı 02: K-4, K-5 (c), K-17 tanımı.
  - Sahip kaydı 03: yerel kesin, merkezi en iyi çaba.
  - Sahip kaydı 08: iki Auth denetim dosyası DL-1 ve DL-2 için kapsamda.
  - Tasarım kaydı 01 (`mod-0018-fu31-dl1-design-01.md`):
    - K-A…K-E ve F-3 dört silme yolunun hepsinde geçerlidir; bunlardan biri DL-2 koşucusudur.
    - Satır 94: koşucu K-C'yi kendi hedefi için yapar.
    - Satır 162: "canlı ama değişmemiş" dalın üretim yolu DL-2 başında ölçülür; yol yoksa dal ve T-3 kaldırılır.
    - E-5 ve T-3 DL-2 kabulüne kalmıştır.
- **Ölçüm tabanı:** kule dalı `0fed1ac3e` (DL-1 kabul edilmiş ve birleştirilmiş hâli).
- **Çelişkide:** F-1 / F-3 konularında tasarım kaydı 01 ve bu kayıt geçerlidir; öbür her konuda paket. DL-2 koşucusu için bu kayıt tasarım kaydı 01'e göre önceliklidir (iki kayıt da CT tasarım kaydıdır; bu kayıt 01'in kurallarını DL-2'ye uygular ve aşağıda adı geçen yerlerde inceltir). İki istisna sahip sözüyle bağlayıcıdır (sahip kaydı 11): D-6, paketin Audited Events'indeki (satır 993-997) koşucu cümlesinin; D-4/1, tasarım kaydı 01 K-B 1. adımının koşucu için yerine geçer.
- **Ön inceleme:** Her turda yeni ve ipucusuz bir kör alt ajan.
  - Tur 1: KOŞULLU (0 ENGEL, 5 ORTA, 5 DÜŞÜK).
  - Tur 2: KOŞULLU (3 ORTA, 6 DÜŞÜK).
  - Tur 3: KOŞULLU (3 ORTA, 7 DÜŞÜK).
  - Tur 4: KOŞULLU (1 ORTA, 7 DÜŞÜK).
  - İki turun bulguları bu sürümde kapatıldı; aşağıdaki "Ön incelemenin bulguları" tablolarında.

## Bugünkü kod (ölçüldü)

- **Plan:** `BaselineGrantRetraction.Plan` (satır 64-78) adayı yalnız `Source == System` ve tanımın anahtarıyla seçer. Hak okumasına göre `ConvertToModule` ya da `SoftDelete` verir.
- **Denetim kimliği:** `AuditId(definition, tenant, role, key, action)` (satır 81-82). Satırın kimliğini ve ömrünü içermez.
- **Koşucu** (`Q358ShipmentGrantRetractionRunner.cs`):
  - Yalnız `Admin` adlı sistem rolünü okur (satır 74-80).
  - Yalnız canlı satırı olan kiracıları gezer (satır 86-92, 108). Adayı olmayan kiracıyı atlar (satır 111).
  - Hak durumunu okur (satır 114).
  - Önce denetim satırı yazar, sonra koşullu günceller (satır 136-153). Satır değişmediyse ve kayıt bu çağrınınsa `…_not_applied` yazar (satır 163-167).
  - Test kancası tektir: `Func<Planned, Task>`, denetim satırından sonra (satır 63, 138).
- **Yazma çağrısı yerleri:**
  - tek `InsertOneAsync` (yardımcı `InsertOnceAsync`, satır 229-240);
  - tek `UpdateOneAsync` (satır 153);
  - tek `IncrementAsync` (satır 171).

  Kapalı yazıcı envanteri bu üç satırı sayar (`ProductIdentityEntitlementReconciliationCommandContractTests.cs:402-404`). Yardımcıya yapılan çağrılar sayılmaz. `AuthAuditLog`'a bağlı koleksiyon ve `IRoleAuditRecorder` türündeki alıcı "otorite yazıcısı değil" listesindedir (`:326-334`); onlara yapılan çağrılar da sayılmaz. İkinci bir otorite çağrı yeri (ör. ikinci bir `rpCol.UpdateOneAsync`) yeni bir envanter satırı doğurur.
- **Canlandırma:** Silinmiş bir satır yeniden atanınca `RolePermissionRepository.ReactivateAsync` (satır 61-80) aynı belge `Id`'sini canlandırır. `GrantSource`, `SourceModuleCode` ve `AssignedAt` yeni atamadan gelir.
- **DL-1'in sert silmesi:** `TryRemoveByIdAsync` yalnız `Id + TenantId` ile süzer (satır 112-120).
- **DL-1'in satır okuması:** DL-1 satırları `GetByRoleAsync` ile okur ve bu okuma `IsDeleted = false` süzer (satır 92-99). Bu yüzden DL-1 için yumuşak silinmiş satır "yok" demektir.
- **DL-1'in K-D'si** yalnız kendi kaynağının geri çekmelerini onarır (`EntitlementPermissionSyncService.cs:1568`).
- **`RoleAuditRecorder.RecordOnceAsync`** Platform'a yalnız yerel satırı kendisi yazdıysa iletir (satır 92-95).

## Tasarım kaydı 01 satır 162'nin ölçümü: "canlı ama değişmemiş" dal

**Soru:** Koşullu güncelleme `ModifiedCount == 0` dönerken satır aynı ömürde hâlâ canlı olabilir mi?

**Ölçüm:** canlı bir satırın kaynağını değiştiren bütün üretim kodu, `grep` ile tarandı:

| Yer | Ne yapar | Viewer'daki `warehouse.outbound-shipments.read` satırına dokunur mu |
|---|---|---|
| `Q358ShipmentGrantRetractionRunner.cs:148` (`ConvertToModule`) | `System` → `Module` | Hayır. Yalnız Admin rolüne ve Q358 / G7 anahtarlarına dokunur. q10a'nın ilkesi `AlwaysRevoke` bu eylemi hiç üretmez |
| `ExportGrantBackfillRunner.cs:351` | `System` → `Manual` | Hayır. Yalnız `*.export` anahtarlarına dokunur (`ExportGrantBackfill.cs:78-84`) |
| `RolePermissionRepository.cs:71` (`ReactivateAsync`) | Silinmiş satırı canlandırır | Yalnız `IsDeleted = true` satırı canlandırır; `AssignedAt` da değişir, yani yeni ömür başlar |
| `EntitlementReconciliationOperationStore.cs:121-143` | Kendi modülü için ekler ve siler | Hayır. Kaynak değiştirmez |
| Canlı satıra elle atama | 409 (`AssignPermissionCommandHandler.cs:71-77`) | Yazmaz |

**Şart:** Güncelleme süzgeci, her geçerli aday için okunan değerle birebir eşleşir ve tanımın aday kümesiyle sınırlı kalır (D-4 3. adım). Böylece büyük/küçük harf farkı gibi bir okuma–süzgeç uyuşmazlığı da bu dalı açamaz.

**Sonuç:** Bugün hiçbir üretim yolu bu dala düşmez. Tasarım kaydı 01 satır 162'ye göre "canlı ama değişmemiş" dal ve T-3 testi **kaldırılır**.

K-C ise kalır, çünkü tasarım kaydı 01 satır 94 onu koşucu için açıkça ister. Üretimde tetiklenmez; D-5a'da bir fikstürle ölçülür ve derinlemesine savunma olarak durur.

## Tasarım

### D-1 — Tanım genişler; Q358 ve G7 aynen kalır

`BaselineGrantRetraction.Definition`, paketin istediği üç alanı **varsayılanlı isteğe bağlı parametre** olarak alır. Bu kayıt dördüncüyü ekler:

| Alan | Değerler | Varsayılan |
|---|---|---|
| Hedef rol adı | — | `Admin` |
| İlke | `EntitlementAware`, `AlwaysRevoke` | `EntitlementAware` |
| Aday kaynak kümesi | `System` (alan yoksa da), isteğe bağlı `Module` + kaynak modül kodu | yalnız `System` |
| Denetim şeması (bu kaydın eki) | `PerDecision` (bugünkü `AuditId` / `NotAppliedAuditId`), `RowLifetime` (tasarım kaydı 01'in K-A kimlikleri) | `PerDecision` |

Q358 ve G7 tanımları bu yüzden değişmez; `Q358ShipmentGrantRetraction.cs` dosyasına dokunulmaz. Onların okuması, planı, kimlikleri, gövdeleri ve sırası bayt bayt bugünkü gibidir. Kanıt AC-19'dur: iki test dosyası yeşil kalır. Testlerde yalnız `Grant` kurucu çağrıları güncellenir; mevcut `hook` parametresi ve onun çağrıları değişmez.

`Grant` kaydı iki alan alır. İkisi de varsayılanlı isteğe bağlı parametredir; böylece Q358 / G7 testlerindeki yardımcılar (ör. `G(...)`) değişmez:
- `SourceModuleCode` (paket);
- `AssignedAt` (ömür damgası, K-A; bu kaydın eki).

`RowLifetime` şeması depo kimlik ailesine (`PutawayPickingPackingAuditIds`) bağlıdır ve yalnız q10a içindir. Başka bir tanım bu şemayı kullanacaksa kendi ailesi ayrıca tasarlanır.

**`IsCandidate(definition, grant)`** paketteki tek aday koşuludur:
- anahtar tanımın anahtarıdır;
- kaynak aday kümededir;
- kaynak `Module` ise `SourceModuleCode` tanımdaki kodla büyük/küçük harf duyarsız eşittir. Karşılaştırma yalnız ASCII harflerde duyarsızdır; ASCII dışı bir karakter varsa sıradan (ordinal) eşitlik aranır. Böylece süzgecin düzenli ifadesiyle (`i` seçeneği) aynı sonucu verir. Paket ve DL-1 de büyük/küçük harf duyarsız karşılaştırır; depo kodu ASCII'dir.

Rol koşulu `Grant`'ta değil, koşucunun rol sorgusundadır: tanımın rol adında sistem rolü, `TenantId ≠ Guid.Empty`, `IsDeleted = false`. Koşucu yalnız bu rollerin satırlarını okur.

`Plan` ve koşucunun kiracı atlama koşulu (bugün satır 111) aynı `IsCandidate`'i kullanır.

**Q358 / G7 gövdeleri ve paketin R2-2'si:** Paket (Repo Scope :200) `before.grantSource` / `before.sourceModuleCode`'un satırın gerçek kaynağından yazılmasını ister. `PerDecision` tanımlarının adayı yalnız `System`'dir; gerçek kaynak hep `System`'dir ve bugünkü gövde bunu zaten yazar. Bu yüzden Q358 / G7 gövdelerine yeni anahtar eklenmez; R2-2 onlar için bugünkü gövdeyle karşılanır. Yeni alanlar yalnız `RowLifetime` gövdelerindedir.

### D-2 — q10a tanımı

| Alan | Değer |
|---|---|
| Ad | `q10a` |
| Ayar | `Q10aViewerRetraction:Mode` (yoksa `Off`) |
| Denetim kaynağı | `q10a-viewer-outbound-read-retraction` |
| `DecisionRef` | `docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md` (K-17) |
| Rol | `Viewer` |
| Anahtar | yalnız `warehouse.outbound-shipments.read` (`putaway-picking-packing` modülü) |
| İlke | `AlwaysRevoke`: hak okunmaz, bilinmeyen kiracı dalı yoktur, her aday `SoftDelete`'tir |
| Adaylar | `System`, alanı olmayan eski belge, `Module` + `putaway-picking-packing`. `Manual` ve başka modül kaynaklı satır aday değildir |
| Denetim şeması | `RowLifetime` |

### D-3 — Kimlikler: DL-1 ile aynı aile

q10a, DL-1'in ömür kimliklerini kullanır: `PutawayPickingPackingAuditIds.Revoked` / `NotApplied` / `Lifetime` / `LifetimeText` (`PutawayPickingPackingEntitlementGrantProfile.cs:216-240`). Dosya değişmez, yalnız çağrılır. Persistence projesi Application'a zaten başvurur.

**Neden aynı aile:** Viewer'daki `Module` + `putaway-picking-packing` satırını iki yol silebilir: DL-1 daraltması (sert silme) ve koşucu (yumuşak silme). Ayrı ailelerle aynı silme iki geçerli "revoked" kaydı alabilirdi; bu, güvenlik özelliği 3'ü bozar. Aynı ailede hangisi önce yazarsa kayıt onundur; öbürü `false` alır (`ownRow = false`).

**Neden ömür damgası (E-5):** Koşucu satırı yumuşak siler. Yönetici anahtarı yeniden atarsa aynı `Id` canlanır. Ömür damgası olmayan kimlik yeni ömrü eski ömürle karıştırır (tasarım kaydı 01, F-2).

**İletim (ön inceleme tur 2, bulgu 3):** Aynı ailede kaydı ilk yazan yol iletir. Bu yüzden koşucunun "revoked" kayıtları da Platform'a iletilir (D-6).
- Böylece kaydı hangi yol önce yazarsa yazsın, her silme merkezi günlüğe bir kez gider. Sahip kaydı 03'ün (b) ölçümü ("merkezi iletim çağrılıyor") iki yolun yarışında da tutar.
- **Kalan sınır yalnız atıftır.**
  - Örnek: Koşucu `Revoked(L, 0)`'ı yazar ve iletir. Bu arada DL-1 daraltması aynı satırı sert siler; DL-1'in yazımı `false` döner.
  - Kayıt koşucunun gövdesini taşır (`source = q10a…`, `after.isDeleted = true`), ama satır sert silinmiştir.
  - Gövdedeki `source`, satırı hangi yolun sildiğini değil, kaydı hangi yolun önce yazdığını söyler. Yerel kayıt ve merkezi kayıt vardır; güvenlik özelliği 1 tutar.
  - Kabul kaydı bu sınırı anar.

### D-4 — Silme sırası (tasarım kaydı 01 K-B), q10a için

Plan'daki her aday satır için, `Apply` kipinde, kiracının `try` bloğunun içinde şu adımlar uygulanır.

**1. "granted" kaydı yazılmaz** (tur 1, bulgular 1 ve 10).
- Koşucunun sildiği satırlar FU31 eklemesi değildir: şablondan gelmiş `System` satırıdır, ya da FU31'den önce genel döngüyle verilmiş `Module` satırıdır.
- Bunların "granted" kaydını, olay geldiği kiracıda DL-1'in ilk koşusu yazar ve iletir (F-4).
- Paketin Audited Events'i de koşucu için "granted" saymaz.

**2. "revoked" kaydı yazılır.**
- **Nesil seçimi:** DL-1'deki gibidir. revoked_k ya yoktur, ya da vardır ama geri çekilmemiştir; bulunan en küçük k kullanılır. Üst sınır DL-1 ile aynıdır: 1024 nesilden sonra fırlatılır (`MaxRevocationGenerations`).
- **Varlık okuması:** `new AuthAuditService(database).ExistsAsync(id, tenantId)` ile yapılır. Bu, kimlik + kiracı ile okur (sahip kaydı 08'in okuma üyesi); yazma değildir.
- **Yazım:** `IRoleAuditRecorder.RecordOnceAsync(Revoked(L, k), role_permission_revoked, tenant, roleId, gövde)` ile yapılır. Yerel kayıt kesindir, iletim en iyi çabadır (D-6). Dönüş `ownRow`'dur.
- **Gövde:** koşucunun bugünkü alanlarına (satır 195-207) şu DL-1 uyumlu alanlar eklenir:
  - `roleName = Viewer`;
  - `grantId`, `permissionId`, `roleId`;
  - `assignedAt` (`LifetimeText`);
  - `generation`;
  - `recordedLate = false`;
  - `before.grantSource` ve `before.sourceModuleCode`: satırın gerçek kaynağı (alan yoksa `System`).

**3. Koşullu yumuşak silme yapılır** (tur 2 bulgular 1 ve 6, tur 4 bulgu 1). Süzgecin kaynak kısmı okunan değerden **bağımsızdır** ve yalnız tanımdan kurulur; her planlanan satır için aynı süzgeç kullanılır, okunan kaynak ne olursa olsun (`Manual` okunsa da güncelleme denenir):
- `Id` ve `TenantId` okunan değer;
- `IsDeleted = false`;
- `AssignedAt` okunan değer. Mongo milisaniye saklar ve okuduğunu geri verir.
- Kaynak: `Or(SystemCümlesi, ModuleCümlesi)`, tanımın aday kümesine göre:
  - `SystemCümlesi` = `Or(Eq(GrantSource, System), Exists(GrantSource, false))` (bugünkü koşucu süzgeci; alan yokken tipli okuma da `System` verir);
  - `ModuleCümlesi` = `Eq(GrantSource, Module)` ve `SourceModuleCode` için tanımın kodundan kurulmuş, kaçışlı, iki ucu bağlı (`^…$`), `i` seçenekli düzenli ifade (`Filter.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(kod) + "$", "i"))`). Tanımın aday kümesinde `Module` yoksa bu cümle yoktur.

Süzgeç yalnız tanımın aday kaynaklarını kabul eder ve `IsCandidate`'ten bağımsızdır. Bu yüzden `IsCandidate`'teki bir hata aday olmayan bir satırı silemez; güncelleme `0` döner. Bu, `Manual` satırlar ve başka modül kaynaklı satırlar için de geçerlidir. Paketin istediği ikinci koruma budur ("hâlâ aday kaynaklı", Repo Scope :140-144; AC-20 sabotajı).

Güncellenen alanlar: `IsDeleted`, `DeletedAt`, `UpdatedAt`, `UpdatedBy`.

**4. Silme olduysa hızlı kontrol yapılır.** revoked_k bu arada geri çekildiyse revoked_{k+1} yazılır (`recordedLate = true`, aynı recorder ile).

**5. Silme olmadıysa** satır yeniden okunmaz (ölçüm: canlı aynı ömür dalı yok). F-3'ün katalog kuralı uygulanır.
- Geri çekme yalnız `ownRow == true` **ve** izin katalogdan kalkmışsa yazılır. "Kalkmış": `Permission` kimliğiyle okunamıyor ya da `IsDeleted = true`.
- Başka bir koşu sildiyse (ikinci koşucu, DL-1 daraltması) kayıt doğrudur ve geri çekme yazılmaz.
- **Geri çekme yalnız yereldir:** koşucunun mevcut `InsertOnceAsync` yardımcısıyla yazılır, recorder'dan geçmez.
- **Geri çekme gövdesi DL-1 ile uyumludur:** `grantId`, `permissionId`, `roleId`, `permissionKey`, `assignedAt`, `generation`, `withdraws`, `source`, `recordedLate`; ayrıca `before.grantSource` ve `before.sourceModuleCode`.

**Yerel yazım hatası:** 2. adım fırlarsa silme yapılmaz ve kiracı başarısız sayılır (bugünkü satır 177-182).

**Kabul edilen sınır (tur 4, bulgu 5):** "revoked" güncellemeden önce iletilir. Süzgeç planlanan bir satırı reddederse (bugün hiçbir üretim yolu bunu yapmaz; yalnız `IsCandidate` ile süzgeç ayrışırsa olur) K-C onu yalnız yerelde geri çeker ve Platform'da yanlış bir "revoked" kalır. `IsCandidate`'in ASCII kuralı bu ayrışmayı önler. Kabul kaydı bu sınırı anar.

**Rol atama sürümü** (tur 2 bulgu 7, tur 3 bulgu 7): Kiracıda bir satır değiştiyse (`changedAny`) sürüm artar.
- Artış, kiracının dış `try/catch`'inin **içindeki** bir iç `try/finally`'nin `finally` kısmındadır. `changedAny` iç bloğun dışında tanımlanır.
- Böylece silmeden sonraki bir hata sürüm artışını atlatmaz.
- `IncrementAsync`'in kendi hatası dış `catch`'e düşer ve öbür kiracıları durdurmaz.
- Sürüm artışı bugünkü tek `IncrementAsync` yerinden yapılır.

### D-5 — Tamamlama: önce K-C, sonra K-D

Bu adımlar yalnız `RowLifetime` tanımlarında ve `Apply` kipinde çalışır; Q358 ve G7 için hiç çalışmaz. Her kiracıda planın uygulanmasından sonra, aynı kiracının `try` bloğunun içinde koşar. Böylece başarısız bir kiracıda ya da fırlatan bir test kancasında atlanır ve çökme vakaları gerçekten oluşur.

Kancanın fırlattığı istisnayı kiracının `catch`'i yakalar. O kiracının işi durur (plan, K-C, K-D) ve kiracı başarısız sayılır; öbür kiracılar sürer. Testlerdeki "durdurur" bu anlamdadır; çökme fikstürleri tek kiracılıdır.

**Gezilen kiracılar** (tur 1, bulgu 3): tanımın rolünde sistem rolü olan bütün kiracılar, canlı satırı olsun olmasın.
- Bugünkü "canlı satır yoksa ya da aday yoksa atla" kuralı yalnız plan adımı içindir.
- Bugünkü erken dönüş (satır 81: izin katalogda yoksa) `RowLifetime` için de geçerlidir. Katalogda olmayan izin için onarım yazılmaz; bu, katalog istisnasının aynısıdır.

**K-C — sarkan kayıt** (tur 2, bulgu 4).
- Plan adımından sonra kiracının Viewer rolündeki **bütün** canlı `warehouse.outbound-shipments.read` satırları yeniden okunur ve taranır (her kaynak). Okuma süzgeci: `RoleId` kiracının Viewer rolü, `PermissionId` hedef izin, `TenantId` rolün kiracısı, `IsDeleted = false`. Kiracısı rolünkinden farklı satır atlanır ve günlüğe yazılır (D-8).
  - Planın sildiği satırlar artık canlı değildir.
  - Planlanmış ama canlı kalmış bir satır aynı ömürde ise, başka bir koşucunun elinde değildir; ona ait kayıt sarkan kayıttır.
- Satırın **bu ömrüne** ait en son revoked_k geri çekilmemişse geri çekme yazılır (`recordedLate = true`, yalnız yerel).

**K-D — kalıcı onarım.**
- Kiracının `role_permission_retraction_not_applied` kayıtları `AuthAuditService.ListByEventAsync(eventName, tenantId)` ile okunur. Bu okuma kiracıyla sınırlıdır (sahip kaydı 08).
- Gövde `TryGetProperty` ile ayrıştırılır. Q358 / G7 geri çekmelerinde `permissionId`, `assignedAt` ve `generation` yoktur; bu alanları eksik olan kayıt sessizce geçilir, kiracıyı başarısız saymaz.
- Seçim bellekte yapılır. Üç koşul aranır:
  - `permissionId` hedef iznin kimliği;
  - `roleId` kiracının Viewer rolü;
  - `withdraws == Revoked(grantId, assignedAt, generation)`.

  DL-1 gövdelerinde `permissionKey` boş olabildiği için seçim anahtar adıyla yapılmaz.
- **Kaynak alanına bakılmaz.** Neden:
  - DL-1'in K-D'si yalnız kendi kaynağının geri çekmelerini onarır (`:1568`), koşucunun yazdığı geri çekmeyi onarmaz.
  - DL-1'in yazdığı bir geri çekme koşucunun yumuşak sildiği satırı gösteriyorsa, DL-1 bunu ancak o kiracıya bir sonraki depo olayı geldiğinde onarır; koşucu kendi koşusunda onarır.
  - Kimlik aynıdır; kayıt bir kez yazılır ve yazan iletir.
- Her geri çekmenin adını taşıdığı revoked_k(L) için:
  - revoked_{k+1}(L) zaten varsa geçilir;
  - L ömrü bittiyse revoked_{k+1}(L) recorder ile yazılır (`recordedLate = true`). Ömrün bitmesi: satır yok, ya da `IsDeleted = true`, ya da `AssignedAt` farklı. Satır `Id + TenantId` ile okunur.
  - Onarımın gövdesi "revoked" gövdesidir (D-4/2). Kimlik alanları ve `before` kaynağı geri çekme kaydından alınır; ayrıca `generation = k+1`, `recordedLate = true`, `roleName = Viewer`. Geri çekme kaydı bu yüzden `before.grantSource` ve `before.sourceModuleCode` taşır (D-4/5). DL-1'in geri çekmesinde bu alanlar yoksa onarım `before`'u boş bırakır.
- Katalog istisnası tasarım kaydı 01 ile aynıdır.

`Off` ve `DryRun` kiplerinde K-C ve K-D çalışmaz; `DryRun` hiçbir şey yazmaz (AC-18 (ii)).

**Sonuç sayaçları:** `Result` ve özet satırı ayrıca şunları sayar: yazılan geri çekmeler (plan + K-C) ve K-D onarımları.

### D-6 — İletim: "revoked" iletilir, geri çekme iletilmez

**Bu, paketten bir ayrılıktır; sahip kaydı 11 ile bağlayıcıdır.** Paketin Audited Events bölümü (satır 993-997) koşucu satırlarını doğrudan `AuthAuditLog`'a yazdırır ve iletmez. Bu kayıt `RowLifetime` tanımları için bunu değiştirir:
- "revoked" kayıtları ve K-D onarımları `IRoleAuditRecorder.RecordOnceAsync` ile yazılır: yerel kesin, iletim en iyi çaba, yalnız yazan iletir. `role_permission_revoked` zaten `RoleAuditEvents.Operations`'tadır; Platform etiketi gerekmez.
- Geri çekmeler yalnız yereldir: koşucunun `InsertOnceAsync` yardımcısıyla yazılır (güvenlik özelliği 4). `RoleAuditEvents.Operations` değişmez.
- Q358 ve G7 (`PerDecision`) bugünkü gibi iletmez.
- **Bağlantı:** Barındırılan servis `IRoleAuditRecorder`'ı kendi kapsamından alır ve koşucuya verir. Recorder Application DI'da zaten scoped kayıtlıdır. DI dosyası değişmez.
  - Koşucuya yeni bir isteğe bağlı parametre eklenir.
  - Parametrenin türü `IRoleAuditRecorder?`'dır (arayüz türü). Somut `RoleAuditRecorder` türü ya da türü belirsiz bir alan kapalı yazıcı envanterinde sınıflanamaz ve testi kırar.
  - `RowLifetime` tanımında bu parametre boşsa koşu fırlatır: kip `Apply` ise iletimsiz ya da yarım kayıtla silme yapılmaz.
  - İletilen gövde `RecordOnceAsync`'in deseniyle metadata olarak gider. İç içe `before` / `after` alanları Platform'da `Metadata` içinde kalır. Uçtan uca Platform kabulü canlı ortamda MOD-0178 CT'nindir.
  - Her silme iletimi bekler (en çok 30 sn). Bu, yarış pencerelerini genişletir; üç inceleme turunda bundan doğan bir kırılma bulunmadı.

**Neden:** Ayrılık olmadan, kaydı önce koşucu yazdığında DL-1'in bir depo silmesi merkezi günlüğe hiç gitmez. Bu, MOD-0178 sahibinin K-1 şart 4 (b) ölçümünü bozar (tur 2, bulgu 3). İletimle bu boşluk kapanır ve depo ekibinin ayrıca onayı gerekmez.

### D-7 — Yazıcı envanteri ve test kancaları

- **Yazma çağrıları:** Koşucu dosyasında yeni yazma çağrısı yeri yoktur.
  - Geri çekmeler mevcut `InsertOnceAsync` yardımcısından, silme mevcut `UpdateOneAsync` yerinden, sürüm mevcut `IncrementAsync` yerinden geçer.
  - "revoked" kayıtları recorder'dan geçer. Recorder'ın yazma yeri mevcut ve envanterdedir.
  - Denetim günlüğü okumaları yazma değildir.
  - Kapalı yazıcı envanteri testi değişmeden yeşil kalmalıdır; kalmazsa DUR. Alıcı `IRoleAuditRecorder` türüyle bildirildiği sürece recorder çağrısı "otorite yazıcısı değil" listesine düşer (`ProductIdentity…ContractTests.cs:326-334`).
- **Aday seam'i** (tur 4, bulgu 1): Koşucuya isteğe bağlı, yalnız test için bir parametre eklenir: `Func<BaselineGrantRetraction.Definition, BaselineGrantRetraction.Grant, bool>? candidateOverride`, üretimde `null`. Verilirse yalnız `Plan`'a ve kiracı atlama koşuluna `IsCandidate` yerine geçer. Koşullu güncelleme süzgecine ve K-C / K-D'ye **hiç** geçmez. `Plan` saf Domain yöntemidir; seam ona isteğe bağlı bir aday işlevi olarak verilir, varsayılanı `IsCandidate`'tir. D-4d bu seam'i kullanır.
- **Kanca** (tur 1, bulgu 4): Mevcut `hook` parametresi ve yeri değişmez. Yeni, isteğe bağlı ikinci bir kanca eklenir: adlandırılmış noktalarla, DL-1'deki `WarehouseSyncPoint` deseninde. Gereken noktalar:
  - plan sonrası, denetim yazımından önce;
  - denetim yazımından sonra, silmeden önce;
  - silme sonrası, hızlı kontrolden önce.

### D-8 — Kip, kiracı sınırı, günlük

- **Kipler:** `Off` / `DryRun` / `Apply`; bilinmeyen değer `Off` sayılır. Bugünkü gibi.
- **Kiracı sınırı:** Satırlar kiracıya göre gruplanır. Rolüyle kiracısı uyuşmayan satıra dokunulmaz, günlüğe yazılır. Bir kiracının hatası öbürünü durdurmaz.
- **Günlük:** Özet satırını barındırılan servis yazar. Rol adını tanımdan alır ve `Clean` durumunu söyler. Satır günlüğü kişisel veri taşımaz: kiracı ve rol kimliği, anahtar, eylem.
- **Ayarın kaldırılması** (tur 1 bulgu 5, tur 2 bulgu 9):
  - `Apply` ayarı yalnız `Clean` biten bir `Apply` koşusundan sonra kaldırılır (`FailedTenants = 0`).
  - Birden çok AuthService örneği varsa bütün örneklerin özet satırı okunur. Ayar, öbür bütün koşular bittikten sonra başlayan son bir `Clean` `Apply` koşusundan sonra kaldırılır.
  - Değilse `Apply` yeniden koşulur.
  - **Sıra** (tur 4, bulgu 8): `Apply` yalnız bütün AuthService örnekleri DL-2 sürümünü (D-9 dahil) çalıştırdıktan sonra açılır. Eski DL-1 sürümünü çalıştıran bir örnek, canlanmış bir `Manual` satırı sert silebilir (D-9'un sorunu).
  - Neden: Başarısız bir kiracıda "revoked" kaydı yazılmış ama satır canlı kalmış olabilir (güvenlik özelliği 2). Bunu yalnız koşucunun yeniden koşusu düzeltir; DL-1 `System` satırına dokunmaz.

### D-9 — DL-1'in sert silmesi ömre bağlanır

**Karar:** Sahip kaydı 10'da (a) seçeneği kabul edildi: "Evet, ekle", 2026-11-19.

**Sorun** (tur 1, bulgu 2):
1. DL-1, Viewer'daki `Module` satırını (ömür L1) okur ve `Revoked(L1, 0)`'ı yazar. Bu yazım Platform iletimini bekler ve saniyeler sürebilir.
2. Bu arada koşucu L1'i yumuşak siler.
3. Yönetici anahtarı yeniden atar. Satır aynı `Id` ile, `Manual` ve yeni ömür L2 olarak canlanır.
4. DL-1 sürer. `TryRemoveByIdAsync` yalnız `Id + TenantId` ile süzdüğü için `Manual` L2 satırını sert siler.

**Değişiklik** (sahip kaydı 10'un dosyaları):

| Dosya | Değişiklik |
|---|---|
| `IRolePermissionRepository.cs` | `TryRemoveByIdAsync` ömrü (`AssignedAt`) alır |
| `RolePermissionRepository.cs` | Süzgece `IsDeleted = false` ve `AssignedAt = ömür` eklenir |
| `EntitlementPermissionSyncService.cs` | Çağrı yerleri satırdan okunan `AssignedAt`'ı geçirir. DL-1 bütün silme çağrılarında satırı Mongo'dan `GetByRoleAsync` ile okur; eşitlik bu yüzden tutar |
| `tests/…/Roles/EntitlementPermissionSyncServiceTests.cs` | Yalnız sahte deponun `TryRemoveByIdAsync` uygulaması (satır 2541) imzaya uyar |

- Sahte depo **yalnız imzaya uyar**: ömrü parametre olarak alır, davranışı değişmez. Sahip kaydı 10 "sahte depolardaki uygulamalar yalnız imzaya uyacak kadar güncellenir" der; bu test dosyası onun kapsamıdır.
- Ömür koşulu gerçek Mongo'da D-9a…D-9c ile ölçülür.
- DL-1'in silme `0` dönünce F-3 kuralı değişmez. Satır canlanmışsa L1 gerçekten bitmiştir; `ownRow` ve katalog kuralına göre geri çekme yazılmaz.
- T-1 ve T-2 değişmez. Yazıcı envanterindeki çağrı sayıları değişmez.

**Test (D-9):** Gerçek Mongo, depo düzeyinde, yeni q10a test dosyasında yazılır.
- `L1` testte elle kurulmaz, saklanan belgeden okunur.
- Neden: elle kurulan `Unspecified` türlü bir `DateTime`'ı sürücü yerel saatten UTC'ye çevirir; test bu yüzden yanlış nedenle `0` görür.

## Testler (paketin AC-18…AC-20'sine ek)

Saf birim testleri dışında hepsi gerçek, sahipli Mongo ile koşar. Sahte forwarder, iletim sayısını ölçer.

| # | Vaka | Beklenen | Sabotaj (kırmızı vermeli) |
|---|---|---|---|
| E-5 | Koşucu yumuşak siler. En az 1 ms sonra yönetici aynı anahtarı Viewer'a elle atar; satır aynı `Id`, yeni `AssignedAt` ve `Manual` ile canlanır. Koşucu yeniden koşar. | Eski ömrün revoked kaydı geçerli kalır, geri çekme yok. Canlanan `Manual` satıra kayıt yazılmaz ve dokunulmaz. | Kimlikten `AssignedAt` çıkarılır |
| D-4a | Koşucu revoked_0'ı yazar. Kanca "denetim sonrası, silme öncesi" noktasında bütün koşuyu durdurur. "Satır canlı, revoked_0 var" iddia edilir. Koşu yeniden yapılır. | Aynı revoked_0 ile silinir; tek revoked kaydı vardır ve bir kez iletilir | Nesil seçimi "yazılmışsa k+1" yapılır |
| D-4b | `Module` + `putaway-picking-packing` Viewer satırı ve `System` Viewer satırı (iki kiracıda) | Her biri için yalnız `Revoked(L, 0)`, her biri bir kez iletilir; hiçbir `role_permission_granted` kaydı yok | Koşucuya "eksik granted" adımı eklenir |
| D-4d (ikinci koruma) | Gerçek Mongo. Test, D-7'deki `candidateOverride` seam'i ile adayları bozar. İki vaka: (i) `Manual` satır da aday sayılır; (ii) kaynak modül kodu yok sayılır ve `Module` + `other-module` satırı aday sayılır. | Plan iki satırı da içerir, ama koşullu güncelleme ikisinde de `0` döner; satırlar canlı kalır | Süzgecin kaynak koşulu okunan değerlere bağlanır (ör. `Eq(SourceModuleCode, okunan kod)`) ya da kaldırılır: satır silinir ve test kırmızıya döner |
| D-5a (K-C) | revoked_0 yazılır ve kanca durdurur. Test, satırın kaynağını doğrudan Mongo'da `Manual` yapar, ömrü aynı bırakır. Bu bir fikstürdür, üretim yolu değildir; amacı K-C'yi ölçmektir. Koşu yeniden yapılır. | Satır canlıdır ve `NotApplied(revoked_0)` yazılır, iletilmez | K-C taraması kaldırılır |
| D-5b (K-D) | Koşucu revoked_0'ı yazar ve "denetim sonrası" noktasında durur. DL-1 kaynaklı bir geri çekme kaydı yazılır (fikstür, DL-1 gövdesi). Koşucu sürer ve siler; kanca "silme sonrası, hızlı kontrol öncesi" noktasında bütün koşuyu durdurur. Kiracının artık canlı satırı yoktur. Bir koşu daha yapılır. | revoked_1 yazılır (`recordedLate = true`) ve bir kez iletilir. Kiracı canlı satırı olmadan da gezilir | K-D süzgeci kaynak alanına bağlanır (yalnız q10a), ya da tamamlama yalnız canlı satırlı kiracılarda koşturulur |
| D-5c (DL-1 ile aynı ömür) | Viewer'da `Module` + depo satırı. Koşucu planlar ve "plan sonrası, denetim öncesi" noktasında durur. DL-1'in yazdığı gibi `Revoked(L, 0)` (DL-1 gövdesi) yazılır ve satır sert silinir (fikstür). Koşucu sürer. | Tek `Revoked(L, 0)` vardır (DL-1'in). Koşucunun yazımı `false` döner, iletmez, geri çekme yazmaz | q10a kimliği Q358 `AuditId`'ye döndürülür: koşucu ikinci bir geçerli revoked yazar |
| D-6 (iletim) | Koşucu `Revoked(L, 0)`'ı yazar ve "denetim sonrası" noktasında durur. Satır DL-1 gibi sert silinir; DL-1'in yazımı `false` döner (fikstür). | Forwarder'a tam bir `role_permission_revoked` çağrısı yapılır (koşucunun) | Koşucunun "revoked" yazımı recorder yerine `InsertOnceAsync` ile yapılır: sıfır çağrı |
| D-9a | Depo düzeyinde: satır yumuşak silinir; en az 1 ms sonra `Manual` L2 olarak canlanır. `L1` ve `L2` saklanan belgeden okunur ve `L2 ≠ L1` iddia edilir. `TryRemoveByIdAsync(Id, tenant, L1)` | `0` döner; `Manual` L2 satırı durur | Süzgeçten `AssignedAt` çıkarılır |
| D-9b | Depo düzeyinde: satır yumuşak silinmiştir (canlanmamış, ömür L1; `L1` saklanan belgeden). `TryRemoveByIdAsync(Id, tenant, L1)` | `0` döner; yumuşak silinmiş belge (geçmişi) durur | Süzgeçten `IsDeleted = false` çıkarılır |
| D-9c (olumlu kontrol) | Depo düzeyinde: canlı satır, `L1` saklanan belgeden. `TryRemoveByIdAsync(Id, tenant, L1)` | `true` döner; satır silinir | — (D-9a ve D-9b'nin yanlış nedenle yeşil kalmadığının kanıtı) |
| N1 (DL-1 kabulü, doğrulama 01 notu) | Kiracı C'de yalnız aday olmayan satırlar var: Viewer'da `Manual` outbound satır, Admin'de `System` outbound satır, Viewer'da başka bir anahtar. `Apply` öncesi ve sonrası C'nin rolleri ve satırları içerikle karşılaştırılır: `IsDeleted`, `DeletedAt`, `UpdatedAt`, `UpdatedBy`, `GrantSource`, `SourceModuleCode`, `AssignedAt` | C aynen kalır; C için denetim satırı ve iletim yok; C'nin rol atama sürümü artmaz | Aday kümesine `Manual` eklenir ve süzgeç buna uyar: C'nin `Manual` satırı yumuşak silinir ve içerik karşılaştırması kırmızıya döner |
| T-4 | Geri çekme iletilmez. D-5a'da forwarder'a geri çekme için sıfır çağrı yapılır. DL-1'in T-4 testi ve `Operations` sabitleme testi yeşil kalır | Sıfır çağrı | Geri çekme recorder üzerinden yönlendirilir ve olay `Operations`'a eklenir |
| Sürüm | Silme olur, sonra "silme sonrası" noktasında kanca fırlar | Kiracı başarısızdır ama rol atama sürümü artmıştır | Sürüm artışı `finally`'den çıkarılır |
| Envanter | Kapalı yazıcı envanteri | Değişmeden yeşil | İkinci bir otorite çağrı yeri eklenir: ikinci bir `rpCol.UpdateOneAsync`; envanter bunu `rpCol.UpdateOneAsync` için 2 olarak görür. `auditCol` çağrıları `AuthAuditLog`'a bağlı olduğu için sayılmaz; sabotaj o yolla kurulmaz |

T-3 kaldırıldı (yukarıdaki ölçüm).

## Ön incelemenin bulguları ve kapanışı

**Tur 1:**

| # | Bulgu | Önem | Kapanış |
|---|---|---|---|
| 1 | Ortak kimlik ailesinde kaydı ilk yazan sahiplenir; DL-1'in silmesi ya da granted kaydı iletilmeyebilir | ORTA | Koşucu "granted" yazmaz (D-4/1); "revoked" iletilir (D-6, tur 2 bulgu 3) |
| 2 | Yumuşak silme ve aynı `Id` ile canlanma, DL-1'in sert silmesini `Manual` satır için tehlikeli kılar | ORTA | D-9 (sahip kaydı 10) |
| 3 | K-C ve K-D'nin koştuğu kiracılar tanımsızdı | ORTA | D-5: rolü olan her kiracı, `try` içinde, yalnız `RowLifetime` + `Apply` |
| 4 | D-5c kırmızı veremezdi; kanca yeri tanımsızdı | ORTA | D-7: adlandırılmış ikinci kanca; D-5c'nin sırası düzeltildi |
| 5 | `Clean` olmadan ayar kaldırılırsa `System` satırında özellik 2 açık kalır | ORTA | D-8 |
| 6 | K-D gerekçesi yanlıştı | DÜŞÜK | D-5 düzeltildi |
| 7 | Okuma ile süzgeç arasında büyük/küçük harf farkı | DÜŞÜK | D-4/3 ve `IsCandidate` |
| 8 | K-C üretimde tetiklenmiyor | DÜŞÜK | Tasarım kaydı 01 satır 94 ister; derinlemesine savunma |
| 9 | İşçinin tahmin edeceği ayrıntılar | DÜŞÜK | D-4, D-5 ve testlerde yazıldı |
| 10 | Koşucunun "granted" yazması pakette yoktu | DÜŞÜK | Yazmaz |

**Tur 2:**

| # | Bulgu | Önem | Kapanış |
|---|---|---|---|
| 1 | Süzgeç yalnız okunan değerlerden kurulursa paketin ikinci koruması ("hâlâ aday kaynaklı") düşer | ORTA | D-4/3: tanımın aday kümesiyle sınırlı süzgeç; D-4d testi |
| 2 | D-9 eksikti: test dosyası, D-9 testinin yeri, sahte deponun ömür karşılaştırması, `IsDeleted` sabotajı | ORTA | D-9 tablosu; D-9a/D-9b testleri |
| 3 | D-3'ün kabul edilen sınırı MOD-0178 sahibinin (b) ölçümünü daraltıyordu | ORTA | D-6: "revoked" recorder ile iletilir; kalan sınır yalnız atıf |
| 4 | K-C planlanmış satırları atlıyordu | DÜŞÜK | D-5: plan sonrası bütün canlı satırlar |
| 5 | `IsCandidate` sıradan karşılaştırıyordu; paket ve DL-1 duyarsız | DÜŞÜK | `OrdinalIgnoreCase` |
| 6 | "Alan yok" tipli okumayla ayırt edilemez | DÜŞÜK | D-4/3: kesin süzgeç cümleleri |
| 7 | Silmeden sonraki bir hata sürüm artışını atlatıyordu | DÜŞÜK | D-4: `finally`; "Sürüm" testi |
| 8 | Ayrıştırma, okuma yolu, nesil sınırı, K-C eşleşmesi, sayaçlar | DÜŞÜK | D-4, D-5 |
| 9 | `Clean` örnek başınadır | DÜŞÜK | D-8: son `Clean` koşu bütün örneklerden sonra |

**Tur 3:**

| # | Bulgu | Önem | Kapanış |
|---|---|---|---|
| 1 | `Module` dalının süzgeci okunan koda bağlıydı; `IsCandidate` hatası başka modül satırını silebilirdi | ORTA | D-4/3: tanımın kodundan duyarsız, iki ucu bağlı eşleşme; D-4d (ii) |
| 2 | Kaydın öncelik kuralı D-6 ve D-4/1'i paketin ve kayıt 01'in altında bırakıyordu | ORTA | Sahip kaydı 11 (D-6 ve D-4/1); öncelik cümlesi düzeltildi |
| 3 | Envanter sabotajı yeşil kalabilirdi (`AuthAuditLog` sayılmaz) | ORTA | Sabotaj: ikinci `rpCol.UpdateOneAsync`; ölçüm cümlesi düzeltildi |
| 4 | Recorder alıcısının türü envanter için önemli | DÜŞÜK | D-6: `IRoleAuditRecorder?` |
| 5 | D-9'un olumlu kontrolü yoktu; `DateTime` türü tuzağı | DÜŞÜK | D-9c; `L1` saklanan belgeden okunur |
| 6 | Sahte depo güncellemesi kayıt 10'un sözünü aşıyordu | DÜŞÜK | Sahte depo yalnız imzaya uyar |
| 7 | `finally` yeri ve kanca istisnasının anlamı belirsizdi | DÜŞÜK | D-4: iç `try/finally`; D-5: kanca cümlesi |
| 8 | K-D okuması ve onarım gövdesi tanımsızdı | DÜŞÜK | D-5; geri çekme gövdesine `before` eklendi |
| 9 | İletilen gövdenin biçimi ve iletim beklemesi | DÜŞÜK | D-6'da yazıldı |
| 10 | `Grant` alanları, şemanın kapsamı, E-5 zamanı | DÜŞÜK | D-1; E-5 |

**Tur 4:**

| # | Bulgu | Önem | Kapanış |
|---|---|---|---|
| 1 | D-4d'nin seam'i ve `Manual` okunan satırın süzgeci tanımsızdı | ORTA | D-7 `candidateOverride` (yalnız `Plan` ve atlama koşulu); D-4/3 süzgeç okunan değerden bağımsız, her planlanan satırda denenir |
| 2 | Kayıt 01 ile 02 arasında öncelik belirsizdi | DÜŞÜK | Öncelik cümlesi: DL-2 koşucusu için 02 önceliklidir |
| 3 | D-9a aynı milisaniyede kararsız olabilirdi | DÜŞÜK | En az 1 ms; `L2 ≠ L1` iddiası |
| 4 | Q358 / G7 gövdeleri ile paketin R2-2'si | DÜŞÜK | D-1: `PerDecision` gövdeleri değişmez; R2-2 onlar için bugünkü gövdeyle karşılanır |
| 5 | Süzgeç planlanan satırı reddederse Platform'da yanlış "revoked" kalır | DÜŞÜK | ASCII karşılaştırma kuralı; kabul edilen sınır |
| 6 | K-C okuma süzgeci tanımsızdı | DÜŞÜK | D-5 K-C |
| 7 | Sahte deponun test dosyası kayıt 10'un tablosunda yok | DÜŞÜK | Kabul kaydı AC-17'de kayıt 10'un "sahte depolar" cümlesini anar |
| 8 | Örnekler arası sürüm sırası | DÜŞÜK | D-8: `Apply` bütün örnekler DL-2 sürümündeyken |

## Açık kalan (bu kayıt kapatmaz)

- **Dev DryRun sayımı** (paket satır 433-437): CT kabul adımıdır.
  - AuthService dev ortamında `Q10aViewerRetraction__Mode=DryRun` ile bir kez başlatılır.
  - Özet satırı teslim kaydına yazılır.
  - Ardından ayar kaldırılır.
- **`Apply`** hiçbir ortamda bu kayıtla açılmaz. Her ortam için ayrı sahip sözü gerekir (K-17). Ayarın kaldırılması D-8'e uyar.
- **Paket ayrılıkları:** Kabul kaydı şunları anar:
  - D-1: denetim şeması alanı ve `AssignedAt`;
  - D-4/1: "granted" yazılmaz (sahip kaydı 11);
  - D-6: "revoked" iletilir (sahip kaydı 11);
  - D-9: sahip kaydı 10;
  - D-3: atıf sınırı;
  - D-4: süzgecin reddettiği planlanmış satırda iletilmiş "revoked" (tur 4, bulgu 5);
  - AC-17: `EntitlementPermissionSyncServiceTests.cs` sahip kaydı 10'un "sahte depolar" cümlesiyle kapsamdadır;
  - T-3 kaldırıldı.

Bu kayıt commit'ten sonra değiştirilmez.
