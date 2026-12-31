---
id: MOD-0018-FU36
name: Employee Explicit-Grant Permission Keys
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-25
target: "TBD — sıra: FU36 DL-1 önce (K-2 (b), sahip kararı 2026-12-26, work-ledger.md@ce96210da:778); onaydan sonra; MOD-0251 DL-2'den önce main'de olmalı"
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0251]
risk: "HIGH — yetki: üç yeni izin anahtarı kataloğa girer ve otomatik verme yollarının dışında tutulur; anahtarlardan biri tüm kiracının çalışan kişisel verisini açar; tohum (seed) her ortamda çalışır"
---

# MOD-0018-FU36 — Employee Explicit-Grant Permission Keys

> **Sürüm: rev 1.4 (2026-12-29; rev 1.0 `07687fb1`, commit `5c9ca107d`; rev 1.1 `7e2e52eb`, commit `9bc53160d`; rev 1.2 `d683b623`,
> commit `77007b146`; rev 1.3 `82a605e5`, commit `6f644f274`). ONAY YOK, KOD İZNİ YOK. Sahibin 2026-12-26 sıra kararı (K-1, K-2, K-3) bu sürümün onayı değildir.** Künye
> `status: ready-for-dev` onay için hazırlıktır, onay değildir (S-49, `DRAFT_WARNING`, `scripts/pack_approval.py`: `draft` künyeli sürüme
> yazılan onay satırı kodu yetkilendirmez). Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur oturum) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. sahibin (MOD-0018 sahibi) bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (`execution/approvals/approvals.tsv`; yüksek risk: yetki, kiracı verisi; paketi
>    yazmamış, `high: evet` onaylayıcı);
> 4. dilimin kendi kapısı ("Açık kararlar" ilk tablosu: sıra FU36 DL-1 önce, K-1 (a), K-2 (b), K-3 (a), sahip kararı 2026-12-26,
>    `work-ledger.md@ce96210da:778`; kaynak kapısı K-6).
>
> **Kapsamın dayanağı.**
> - MOD-0251 **sürüm 9** (`execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md@e261e547c`,
>   sha256 `3eea05dece5dfb7f55169641bd60b9d7a8d9a5c55821773758d87493a6a68536`, dal `chore/ct/mg-ct-03`; main'de yok). **Bu kaynak
>   onaysızdır** (`@e261e547c:27`: "iki onaylayanın bu sürüme «onayla» sözü ve onay satırı olmadan kod yazılmaz"). İzin isteğinin
>   dayanağı kaynağın onayı değil, sahibin kararıdır:
>   - A-4 (`MOD-0251…md@e261e547c:1073`, sahip 2026-12-24): "Evet, yalnız açıkça verilen izinle. `cancel-any-draft` da kalsın";
>   - çalışma defteri `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md@bbcf42ba2:283` (sha256 `384e0c63…`): "Ö-6: evet. Üç izin
>     kataloğa girer, hiçbir role kendiliğinden verilmez."
>   İstek satırları: Ö-6 `@e261e547c:247`; izin tablosu `:577-579`; rol başına izin `:582-594` ("kiracı kendi rolüne verir, hazır rol
>   açılmaz"); A-14 `:599-600`; kiracı geneli kuralı `:312`; uçlar `:619`, `:622-623`; AC-24 `:653`; AC-51 `:680`; hesap bağı çağrısı `:291`.
> - MOD-0251 **sürüm 8** (aynı yol `@ac6c96423`, sha256 `200ee8f061617618718fe8aec30e901b0027429378b79432a1cf7b6883e4c050`, künye
>   `status: ready-for-dev`). **Dal düzeyinde onaylıdır:** `execution/approvals/approvals.tsv@ac6c96423:177` (`approve`, `HIGH`, sha256
>   `200ee8f0…`, 2026-12-25). Bu satır yalnız `feature/hcm/mod-0251-dl1-r2` dalındadır; `ac6c96423` main'in atası değildir
>   (`git merge-base --is-ancestor` → hayır) ve main'deki MOD-0251 onay satırları eski iki sürüme aittir (2026-10-29). Sürüm 8'de aynı
>   istek: Ö-6 `@ac6c96423:242`; üç anahtar `:571-573`; rol başına izin `:580-584`; adaylık ve A-14 `:593`; A-4 kararı `:1042`.
>   **Anahtar adları, sayısı (üç) ve "yalnız açık atama" kuralı sürüm 8 ile sürüm 9'da aynıdır** (ölçüldü: iki sürümün izin tablosu
>   satırları). Tarihçe: rev 1.1–1.3'te kod kapısı için açık kalan tek şey onayın main'e girmesi idi (K-6); K-6 (a) kararıyla
>   kapandı (2026-12-29, rev 1.4).
>   **Kaynak sürüm değişirse bu paket yeniden ölçülür** (K-6).
> - MOD-0251 **sürüm 10** (sha256 `00c4eef0915b…`) tarihçedir: rev 1.3'te geçerli sürümdü; sahip onaylamıştı (2026-12-25), ikinci
>   onaylayan bekleniyordu (`work-ledger.md@ce96210da:580`). Rev 1.3 ölçümünde dosya bu makinede bulunamadı; anahtar adları ondan
>   ölçülemedi. Rev 1.4'te yerini sürüm 11 aldı. Sürüm 8 / 9 satırları yukarıda tarihçe ve ölçülmüş kanıt olarak kalır.
> - MOD-0251 **sürüm 11** geçerli sürümdür (rev 1.4): aynı yol `@afd1d60ed` (dal `docs/hcm/mod-0251-rev11`; `afd1d60ed` main'in atası
>   değildir, `git merge-base --is-ancestor` → hayır), sha256 `4c30a8188a2066183c383e81fb47a1f333411d82899f7ed3eeec3c43ab8e62f6`.
>   Sahip 2026-12-29'da onayladı: "MOD-0251 4c30a818 sürümünü onaylıyorum. Altı iznin hepsine evet." (çalışma defteri
>   `work-ledger.md@d248b48a2:1144-1145`, dal `chore/ct/mg-ct-03`; `d248b48a2` main'in atası değildir). **Onay satırı main'de değildir**
>   (`approvals.tsv@e6ad6711d`'de `4c30a818` → 0 satır). Üç anahtar adı, sayısı ve "yalnız elle verilir" kuralı son sürümde aynıdır:
>   Çalışan kulesinin beyanı (2026-12-29, CT · 4Modul aktarımı) ve bu yazarın ölçümü (`git show afd1d60ed:<yol>`, sha256 eşleşti):
>   `mod0251.employee.read-tenant-wide` `:348`, `:352`, `:739`, `:1091`; `mod0251.employee.cancel-any-draft` `:352`, `:740`;
>   `mod0251.employee.link-account` `:352`, `:741`; "hiçbir role kendiliğinden verilmez, yalnız elle atanır" `:352` (üçü tam adıyla);
>   `ExplicitGrantOnlyPermissions` koşulu `:282`, `:1093`. Tarihçe: kule önce taslakta ölçmüştü (`3f955bfe1`, sha256 `ba301ab3f722`,
>   "son özet değil"; `work-ledger.md@d248b48a2:1137`; `3f955bfe1` bu makinede git nesnesi değildir). Sahibin K-6 (a) kararı: K-6 satırı.
> - Sahip sözü «İkisi de başlasın» (CT · Destek aktarımı, 2026-12-25): yalnız bu paket taslağının izni. Kod, commit, push ya da kayıt satırı
>   izni değildir.
>
> **DCP-002 kimlik notu.** 2026-12-25, kod tabanı origin/main `bbcf42ba2`:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU36 --name "Employee Explicit-Grant Permission Keys" --parent MOD-0018`
> → `OK  MOD-0018-FU36: proven against Blueprint/registry.` (çıkış 0; CT · Auth koştu, bu yazar yeniden koşmadı).
> `git log --all --oneline -S "MOD-0018-FU36"` → boş. Keşif: `docs/records/audits/2026-12/mod-0018-fu36/DISCOVERY.txt` (sha256 `09306d1d…`,
> rapor-sha256 `35d35efa…` (`:1217`), çıkış 3 (`:1216`), main `bbcf42ba2`'de koştu; dosya bu dalda henüz commit'lenmedi). İki bulgu ve
> kararları: Implementation Notes "Keşif bulguları". Mükerrer iş yok. `execution/registries/module-id-registry.md`'de `MOD-0018-FU36`
> satırı yok (`grep -c` → 0); satır bu paketin onayıyla açılmaz (K-5).
>
> **Golden Reference kararı.** İkisi de değil. İş, Auth'un izin kataloğu ve yetki listesidir; yeni sayfa, DataTable, form, rota yok. Var
> olan rol izinleri ekranına yalnız iki fiil etiketi eklenir. `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir
> (FU31 / FU33 / FU35 deseni); `data_mode` yazılmadı, yeni liste ekranı yok.
>
> **Ölçüm tabanı.** Çalışma ağacı dal `chore/ct/auth-ct-01`, HEAD `771d9f227` (rev 1.0); rev 1.1 HEAD `1779fa85d`'de yazıldı, origin/main
> hâlâ `bbcf42ba2`. Kod tabanı origin/main `bbcf42ba28b096ea7d4790b836c984aad5b23c3b`.
> `git diff HEAD origin/main -- services/Diten.AuthService` → boş: Auth kodu dalda ve main'de aynı. Bütün kod atıfları
> `git show origin/main:<yol>` ile **main**'den ölçüldü ve `dosya@bbcf42ba2:satır` biçimindedir (tam yollar Repo Scope'ta). FU32 / FU33
> paket atıfları bu dalın HEAD'indendir (`@771d9f227`). Test, derleme, `mongod` koşulmadı (sahip makineyi kullanıyor); test gerektiren
> her karar DL-1 işçisinin adımıdır ve öyle yazıldı. Ölçülemeyenler en sondadır.
>
> **Rev 1.1 revizyon notu.** Bağımsız inceleme `docs/records/reviews/MOD-0018-FU36/2026-12-25-07687fb1.md` (commit `1779fa85d`, KOŞULLU,
> F-1…F-8) ve CT kararları işlendi. Her bulgu kodda yeniden ölçüldü; yanlış çıkan bulgu yok.
>
> | Bulgu | Nerede kapandı |
> |---|---|
> | F-1 (ORTA) kaynak dayanağı | Künye notu "Kapsamın dayanağı" (sürüm 8 ve dal onay satırı); Dependencies sahip kararı satırı; K-6 daraltıldı; Follow-up MOD-0251; Ölçülemeyenler'deki "sürüm 9 onayı" satırı silindi |
> | F-2 (ORTA) sıra | Künye `target`; onay kapısı 4. madde; Dependencies FU33 / FU32 satırları; AC-11 tek değer 19 → 22, 17 → 20 yalnız K-2 kaydıyla; AC-14; K-2 önerisi "bekler"; dilim kapısı; Ready-for-dev; Follow-up FU33 |
> | F-3 (ORTA) öteki kiracılar | Runtime Constraints 4. madde; AC-8 ikinci kiracı (Admin, Viewer, özel rol) ve (iv) bütün veritabanında `GrantSource ≠ Manual` = 0 |
> | F-4 (ORTA) kiracılar arası 404 | AC-5 (iii) gerçek Mongo ve üretim `RoleRepository` / `RolePermissionRepository` / işleyici; S-7 (çapa ölçüldü); AC-5 (i) / (ii) kayıt tutan denetim sahtesi; Repo Scope test listesi; Protected Paths |
> | F-5 (DÜŞÜK) sayı ölçütü | AC-8 (i): `SourceModuleCode` ile 16, `Permission.Module` ile 14, Viewer 3 |
> | F-6 (DÜŞÜK) beklenen kırmızılar | S-1 → AC-8 (i) / (iv); S-2 / S-3 → AC-7 (ii); AC-4 Viewer vakasının boş geçtiği notu |
> | F-7 (DÜŞÜK) yol tablosu | Implementation Notes tablosu tamamlandı (25 yazma satırı); ölçüm: `AssignModuleGrantsAsync`'e giden listelerde `Keys` üyesi 0 → süzgeç DL-1'e girdi (Repo Scope, AC-7 (iii), S-8, AC-13) |
> | F-8 (DÜŞÜK) ortam sorgusu | AC-15 (ii) bütün kiracılar ve roller `GrantSource ≠ Manual` = 0; (iii) `IsSystem = false` → dur, sahibe sor |
>
> **Rev 1.2 revizyon notu (CT).** Dar kapanış denetimi `docs/records/reviews/MOD-0018-FU36/2026-12-25-7e2e52eb.md` (commit `1540c63f5`,
> UYGUN, tek DÜŞÜK F-1): AC-8'de B kiracısının kurulum yöntemi seçildi (rolleri izinsiz önce, izinleri ilk tohumdan sonra gerçek katalog
> kimlikleriyle). Künye `status: draft` → `ready-for-dev` (onaya hazırlık). Başka satır değişmedi.
>
> **Rev 1.3 revizyon notu (CT).** Sahip sırayı değiştirdi (2026-12-26 akşamı, CT · 4Modul sohbeti, CT · Destek aktarımı; kayıt
> `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md@ce96210da:778`, dal `chore/ct/mg-ct-03`). Soru: "Çalışan'ın izinlerini ekleyen
> işin (MOD-0018-FU36), sıradaki öbür yetki işlerinin (FU32, FU33, Ö-7) ve CRM öneri işinin (MOD-0149-FU03) önüne alınmasını onaylıyor
> musunuz?" Yanıt: "Okey, yapılsın o zaman. Tamam." Gerekçe: Çalışan'ın 6 Ocak canlı hedefi; `read-tenant-wide` yokken beş Çalışan sayfası
> ortak yetkisiz görünümü açar (`work-ledger.md@ce96210da:766`). Değişenler: K-1 (a), K-2 (b), K-3 (a) karara bağlandı; AC-11'in tek
> beklenen değeri 17 → 20 (19 → 22 kalktı) ve ona bağlı satırlar (Repo Scope test adı, Authorization Convention, Dependencies FU33 /
> FU32 / Ö-7 / FU03 satırları, AC-14, Ready-for-dev, Keşif bulguları, Follow-up FU33, dilim kapısı, künye `target`, onay kapısı 4. madde);
> K-6 metni MOD-0251 sürüm 10'a göre güncellendi (açık kalır), "Kapsamın dayanağı"na ve Ölçülemeyenler'e sürüm 10 satırı eklendi.
> Dağıtım kapısı (AC-15), K-4, K-5, K-7 değişmedi. `@bbcf42ba2` çapaları yeniden ölçüldü, kayan yok: Auth ve Web anahtar dosyaları
> `bbcf42ba2` ile 2026-12-26 origin/main `5796d6943` arasında değişmedi (`git diff --name-only bbcf42ba2 5796d6943 --
> services/Diten.AuthService frontend/Diten.Web` yalnız `ServiceIdentityTokens` ve `Meetings` dosyalarını verir). **Sıra kararı onay değildir; sürüm 1.3 onaysızdır** (onay kapısı yukarıda).
>
> **Rev 1.4 revizyon notu (CT).** Değişen tek şey K-6'dır: kaynak MOD-0251'in geçerli sürümü sürüm 11 (`4c30a818`) oldu ve sahip K-6'da
> (a)'yı seçti. Söz (2026-12-29, sahibin ikinci onaylayana gönderdiği metin, CT · 4Modul aktarımı): "Üç anahtar adı sürüm 11'de aynı;
> FU36 kodu MOD-0251 onayını beklemeden başlasın." Defter (`work-ledger.md@d248b48a2:1144`) yalnız sözün ikinci onaylayana gittiğini
> kaydeder, metni aynen değil; `:1137` sözün "yalnız FU36 DL-1 kodu" sınırıyla hazırlandığını kaydeder. Sınır: yalnız FU36 DL-1 kodu;
> birleştirme ve canlı ayrıca sorulur. MOD-0251'de anahtar adı, sayısı ya da "yalnız elle verilir" kuralı değişirse önce bu paket
> düzeltilir. Tarihçe: sahip 2026-12-26'da sürüm 10 için de K-6 (a)'yı seçmişti (`work-ledger.md@d248b48a2:796`, defter 480). Neden yeni
> sürüm: rev 1.3'ün inceleme ve onay satırlarını ekleyen hesap aynı PR'ı (#617) birleştirdiği için kontrol aracı o satırları saymıyor
> (main `e6ad6711d`'de ölçüldü); rev 1.4 yeni inceleme ve onay satırı alır. İşlenen yerler: sürüm satırı; "Kapsamın dayanağı" (sürüm 8
> maddesindeki K-6 cümlesi tarihçe, sürüm 10 maddesi tarihçe, sürüm 11 maddesi yeni); bu not; Ready-for-dev K-6 satırı; dilim kapısı
> DL-1 satırı; Kararlar K-6 satırı; Ölçülemeyenler MOD-0251 maddesi. Başka satır değişmedi: AC'ler, dilimler, anahtar adları, sayılar,
> K-1…K-5, K-7, V-1…V-3 ve künye aynıdır. **K-6 kararı onay değildir; sürüm 1.4 onaysızdır** (onay kapısı yukarıda).

## Module Summary

Üç yeni Auth izin anahtarı, **yalnız açık atamayla**:

| Anahtar | MOD-0251'de ne açar (`@e261e547c`) | `const` adı (V-1, CT önerisi) |
|---|---|---|
| `mod0251.employee.read-tenant-wide` | Bütün şirketlerde çalışma; `/me` dışındaki her kullanıcı ucunda ve onaylayıcı adaylığında öteki iznin yanında gerekir (`:577`, `:312`, `:599`) | `EmployeeReadTenantWide` |
| `mod0251.employee.cancel-any-draft` | Başkasının taslağını ve takılı isteğini nedenle iptal, `POST /drafts/{id}/cancel-any` (`:578`, `:619`) | `EmployeeCancelAnyDraft` |
| `mod0251.employee.link-account` | Profilden hesap arama ve bağlama, `POST /{id}/account-link`, `GET /{id}/account-options` (`:579`, `:622-623`) | `EmployeeLinkAccount` |

Tek dilim (DL-1) beş şey yapar:
1. Üç anahtar `ExplicitGrantOnlyPermissions`'a gerekçeli birer `const` ile girer ve `Keys` kümesine eklenir.
2. Üç anahtar Auth'un açılış tohumundaki kataloğa (`DataSeeder.BuildCanonicalPermissions`, mod0251 bloğu) girer. Kiracı kapsamlıdır
   (`Scope = Tenant`), modül kodu `mod0251`, kaynak `employee`. Tohumun mod0251 rol listelerine (`Mod0251AdminGrantKeys`,
   `Mod0251ViewerGrantKeys`) **girmez**.
3. Kapsam taban dosyası (`permission-scope-baseline.csv`) üç satır alır (ölçüm: Implementation Notes "Kapsam taban dosyası").
4. Rol izinleri ekranı iki yeni fiili (`cancel-any-draft`, `link-account`) yedi dilde söyler (ölçüm: "Yerelleştirme ölçümü").
5. Tohumun modül atama yöntemi (`DataSeeder.AssignModuleGrantsAsync`) seçimde `ExplicitGrantOnlyPermissions.Keys`'i süzer (rev 1.1,
   F-7). Bugün bu yönteme giden üç listenin hiçbiri `Keys`'ten anahtar taşımadığı için davranış değişmez (ölçüm: Implementation Notes
   "SuperAdmin ölçümü" tablosu); süzgeç, listeye gelecekte sızan bir anahtarın rol satırına dönüşmesini kodda durdurur.

**Hiçbir hazır role kendiliğinden verilmez:** SuperAdmin, Admin, Viewer dahil. Kiracı yöneticisi anahtarları kendi rolüne rol ekranından
elle verir. Hazır İK rolü açılmaz (MOD-0251 `:582`).

**Kullanıcı.** Kiracı yöneticisi rol izinleri ekranında "Çalışan" satırında üç yeni izni kendi dilinde görür: "Görüntüle" + "Tüm kiracı"
işareti, "Herhangi Bir Taslağı İptal Et", "Hesap Bağla" (tr). İK uzmanı, onaylayıcısı ve süreç sahibi rollerini kendisi kurar.

**Bilinen sonuç (kabul edilmiş tasarım).** MOD-0251 DL-2 ile birlikte HCM her kullanıcı ucunda `read-tenant-wide` arar (`:312`). Bu paket o
anahtarı kimseye vermediği için, izin elle verilene kadar Admin ve Viewer (geliştirme ortamının tohum kiracısında 14 mod0251 anahtarlı
Admin dahil) çalışan listesini **boş** görür ve onaylayıcı adayı olmaz. Bu MOD-0251'in A-14 kararıdır (`:599-600`), hata değildir. SuperAdmin
de (platform hesabı dahil) anahtarı ancak açık atamayla alır (Implementation Notes "SuperAdmin ölçümü").

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- `ExplicitGrantOnlyPermissions.cs`'e üç gerekçeli `const` ve `Keys` kümesine bir satır ekleme. Yalnız ekleme: var olan anahtarların
  hiçbir satırı değişmez.
- `DataSeeder.cs`'in `BuildCanonicalPermissions` bloğuna bir yorum ve üç katalog satırı (yalnız ekleme) ve `AssignModuleGrantsAsync`'in
  seçim satırına (`:1255`) `Keys` süzgeci (bir satır değişir, bir yorum eklenir; rev 1.1, F-7).
- `permission-scope-baseline.csv`'ye üç satır.
- Rol izinleri ekranının fiil köprüsüne iki giriş ve yedi `RoleAssignmentsIndex.{lang}.resx` dosyasına ikişer satır.
- Testler: anahtar kümesi, üç otomatik yol, açık atama (kayıt tutan denetim sahtesiyle; kiracılar arası vaka gerçek Mongo'da), tohum
  kataloğu, tohum rol listeleri, gerçek Mongo'da iki kiracılı tohum, sayı sabitleyen iki test.

**Kapsam dışı (değişmez):**

- **MOD-0251 ve HCM kodu** (`services/Diten.HcmService/**`): uçların `[HasPermission]` satırları, kiracı geneli denetimi, MOD-0251 paketi.
  Bu paket HCM'e yazmaz (XMC-001).
- **Modül manifesti** `services/Diten.Platform/src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HcmEmployeeMasterManifestProvider.cs`
  (MOD-0251 Ö-9): başka modülün dosyasıdır (XMC-001); bu paket ona dokunmaz. Auth'un manifestsiz çalıştığı ölçüldü (Dependencies).
- **Ö-7 hesap–kişi bağı ve Çalışan rolü:** başka ekip üyesine devredildi (`work-ledger.md@bbcf42ba2:234`). Bu paket bağı, rolü ya da
  kullanıcı kaydını değiştirmez.
- **Ö-3** (servis kitleleri, onaylayıcı adayları ucu): MOD-0251'in ayrı Auth isteğidir; bu pakette değildir.
- Varsayılan rol şablonu (`DefaultRolePermissionTemplate.cs`), tam katalog servisi, hak eşitlemesi, açık atama işleyicisi: içerik olarak
  değişmez; üçü `Keys`'i zaten okur.
- Tohumun mod0251 rol listeleri ve atama yöntemleri (`DataSeeder.cs@bbcf42ba2:33-62`, `:1221-1245`): değişmez. `AssignModuleGrantsAsync`'te
  (`:1247-1275`) yalnız seçim satırı `:1255` değişir (Repo Scope).
- Auth'un rol deposu (`RoleRepository.cs`), izin satırı deposu: değişmez (S-7 sabotajı `RoleRepository.cs`'e geçici uygulanır).
- Rol ekranının etiket kuralı (`perm-label.js`) ve etiket defteri (`docs/roadmap/backlog/role-permission-label-ledger.md`): değişmez.
- Canlı ortam: bu paket canlıya elle hiçbir şey yazmaz. Kiracı rollerine canlıda izin vermek ayrı sahip iznidir (K-7).
- Gateway (`ocelot.json`): rota istenmez.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `ExplicitGrantOnlyPermissions.EmployeeReadTenantWide` = `"mod0251.employee.read-tenant-wide"` | Auth `Domain/Authorization/ExplicitGrantOnlyPermissions.cs` | Gerekçe yorumu Authorization Convention'da |
| `ExplicitGrantOnlyPermissions.EmployeeCancelAnyDraft` = `"mod0251.employee.cancel-any-draft"` | aynı dosya | aynı |
| `ExplicitGrantOnlyPermissions.EmployeeLinkAccount` = `"mod0251.employee.link-account"` | aynı dosya | aynı |
| Üç katalog satırı (`Permission`, `IsSystem = true`, `Scope = Tenant`, `Module = mod0251`) | Auth `Persistence/Seed/DataSeeder.cs` → Mongo `permissions` | Açılışta, yoksa eklenir (`DataSeeder.cs@bbcf42ba2:240-245`) |
| Üç kapsam taban satırı (`,0`) | `tests/…/Authorization/permission-scope-baseline.csv` | Test girdisi |
| İki fiil köprüsü girişi ve `ActionVerb_CancelAnyDraft`, `ActionVerb_LinkAccount` (7 dil) | Web `Views/Governance/RoleAssignments/_IndexL10n.cshtml`, `Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.{lang}.resx` | Kullanıcıya görünen metin |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç ya da ekran yoktur. Bu paket hiçbir `RolePermission` satırı yazmaz. Anahtarların
açık ataması var olan `AssignPermissionCommand` yoludur (`POST api/roles/{id}/permissions`); bu paket onu değiştirmez.

## Entity Fields

Yeni varlık ya da alan yok. Künyedeki `EntityBase` FU33 / FU35 desenidir. Dokunulan tek kalıcı nesne var olan `Permission`'dır; o
`GlobalEntityBase`'dir (`Permission.cs@bbcf42ba2:18`), yani kiracısız global katalog satırıdır. Kullanılan alanlar: `Key`, `Module`,
`Resource`, `Action`, `DisplayName`, `Description`, `IsSystem`, `Scope`. Anahtar ham argümanlardan küçük harfle kurulur, `Resource` /
`Action` biçim düzelticiden geçer, `Scope` modülden türetilir (`Permission.cs@bbcf42ba2:52-63`): `ClassifyScope("mod0251")` → `Tenant`,
çünkü `PlatformAdminModules` yalnız `platform` ve `reference-data`'dır (`DefaultRolePermissionTemplate.cs@bbcf42ba2:44-45`, `:91-92`).

## Repo Scope

Kök: `services/Diten.AuthService/` ve `frontend/Diten.Web/`. Dilim dışında hiçbir dosya değişmez (AC-13). Teslim kaydı
(`docs/records/**`) kapsam ölçümüne girmez: ölçüm `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` komutudur
(FU35 deseni).

**Auth üretim kodu:**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs`
  - Üç `const`, son `const`'tan (`ContactReadAll`, `@bbcf42ba2:132-136`) sonra. Her biri İngilizce gerekçeli XML yorumu taşır (öz:
    Authorization Convention). Desen `LeaveAdminRequestsRead` / `LeaveEntitlementsRead` (`:89-100`).
  - `Keys` kümesine (`:138-145`) **yeni bir satır**, son satırın (`:144`) **önüne** eklenir, tam metni:
    `            EmployeeReadTenantWide, EmployeeCancelAnyDraft, EmployeeLinkAccount,` (12 boşluk). Böylece var olan satır değişmez,
    fark yalnız eklemedir (AC-1 (v)). Bu satır S-1 sabotajının çapasıdır.
  - Sınıf açıklaması (`:3-7`) ve var olan satırlar değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs`
  - **Yalnız** `BuildCanonicalPermissions` bloğunda, `:661` (`view_status_history` satırı) ile `:662` (`data_quality` satırı) arasına bir
    yorum ve üç satır (V-2, CT önerisi):

    ```csharp
            // MOD-0018-FU36 (MOD-0251 Ö-6; owner decision A-4, 2026-12-24) — three EXPLICIT-GRANT-ONLY keys
            // (ExplicitGrantOnlyPermissions): seeded into the catalog so an authorized person can assign them. They are NOT in
            // Mod0251AdminGrantKeys / Mod0251ViewerGrantKeys, and no automatic pathway grants them.
            new("mod0251", "employee", "read-tenant-wide", "Read Employees Tenant-Wide", "Permission to work with MOD-0251 employee records in every legal entity of the tenant (explicit grant only; never granted automatically)"),
            new("mod0251", "employee", "cancel-any-draft", "Cancel Any Employee Draft", "Permission to cancel another user's MOD-0251 employee draft or stalled hire request with a reason (explicit grant only; never granted automatically)"),
            new("mod0251", "employee", "link-account", "Link Employee Account", "Permission to search for and link a user account to a MOD-0251 employee from the profile (explicit grant only; never granted automatically)"),
    ```

  - **`AssignModuleGrantsAsync` süzgeci (rev 1.1, F-7; CT kararı).** Seçim satırı `:1255`
    `            .Where(p => allowedPermissionKeys.Contains(p.Key))` (`grep -c -x -F` → 1, ölçüldü) şu olur:

    ```csharp
                // MOD-0018-FU36 — an explicit-grant-only key never becomes a seed Module grant, even if it lands in a list.
                .Where(p => allowedPermissionKeys.Contains(p.Key) && !ExplicitGrantOnlyPermissions.Keys.Contains(p.Key))
    ```

    `using Diten.AuthService.Domain.Authorization;` dosyada zaten vardır (`:2`). Koşulun ölçümü: bu yönteme main'de giden üç liste
    (`Mod0251AdminGrantKeys` 14, `Mod0251ViewerGrantKeys` 3, `Mod0251PlatformIntegrationGrantKeys` 2; çağrılar `:1231`, `:1232`, `:1244`;
    yöntemin başka çağıranı yok) `Keys`'in 17 üyesinden **hiçbirini** taşımaz (19 anahtar × 17 üye karşılaştırıldı → 0 kesişim). Bu yüzden
    süzgeç bugün hiçbir satırı değiştirmez (AC-8 (i) kontrol sayıları aynı kalır) ve CT kararına göre DL-1'e girer; kendi sabotajı S-8.
  - `Mod0251AdminGrantKeys` (`:33-49`), `Mod0251ViewerGrantKeys` (`:51-56`), `Mod0251PlatformIntegrationGrantKeys` (`:58-62`),
    `AssignMod0251ModuleGrantsAsync` (`:1221-1233`), `AssignModuleGrantsAsync`'in `:1255` dışındaki satırları ve dosyanın başka hiçbir
    satırı değişmez. `DataSeeder.cs` farkında `-` ile başlayan **tek** satır `:1255`'tir.

**Auth testleri** (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/`):

- `Roles/EmployeeExplicitGrantPermissionTests.cs` — **yeni.** Emsal `Roles/LeaveExplicitGrantPermissionTests.cs` (şablon ve küme,
  `@bbcf42ba2:29-73`); üç otomatik yol ve açık atama için `Roles/SupplierPortalExplicitGrantPermissionTests.cs` vakaları (a) `:70-90`,
  (b) `:92-113`, (c) `:115-144`, (d) `:146-185` ve elle yazılmış depoları (`:187-266`; Moq yok). Anahtarlar testte harfiyen yazılır, `const`'tan
  okunmaz. Kapsadığı maddeler: AC-1…AC-4, AC-5 (i) ve (ii). **Fark (rev 1.1, F-4):** emsalin `NoOpRbacAuditRecorder`'ı (`:249-252`) AC-5'te
  kullanılmaz; yerine kayıt tutan bir `IRbacAuditRecorder` sahtesi (emsal `Users/AccountKindTests.cs@bbcf42ba2:502-508` `CapturingAudit`)
  `RoleAuditForTests.Over(...)` ile (`Testing/RoleAuditForTests.cs@bbcf42ba2:13-17`) işleyiciye verilir. Emsalin `SingleRoleRepository`'si
  kiracıyı okumadığı için (`:191-192`) kiracılar arası vaka bu dosyada değildir.
- `Authorization/EmployeeExplicitGrantPermissionSeedTests.cs` — **yeni.** Emsal `Authorization/AccountContactReadAllPermissionSeedTests.cs`
  (`@bbcf42ba2:13-70`, üretim tohum kataloğunu okur) ve tohum listesini yansıma (reflection) ile okuyan
  `Authorization/BrandsExportPermissionSeedTests.cs:43-45`. Kapsadığı maddeler: AC-6, AC-7.
- `Roles/EmployeeExplicitGrantSeedMongoTests.cs` — **yeni**, gerçek Mongo. Emsal `Roles/DefaultRoleTemplateOnceTests.cs`
  (`[Trait("Category", "Mongo")]`, `AccountKindAcceptance.AuthTestHost`, kendi geçici `mongod`'u; `@bbcf42ba2:19-37`, taze veritabanı `:221`).
  27017 yasak; sahte ya da bellek içi depo bu maddeyi kapatmaz; test atlanmaz. Kapsadığı maddeler: AC-8 ve AC-5 (iii). AC-5 (iii) için
  üretim sınıfları gerçek veritabanı üzerinde kurulur: `new RoleRepository(db, tenant)`, `new RolePermissionRepository(db, tenant)`,
  `AssignPermissionCommandHandler` ve üretim denetim zinciri (emsal `Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs@bbcf42ba2:28-32`
  `AuthSyncTestAudit.Recorder`, işleyici kurulumu `:464-465`).
- `Authorization/permission-scope-baseline.csv` — üç satır: `mod0251.employee.cancel-any-draft,0` (`attach_evidence` `:147`'den sonra),
  `mod0251.employee.link-account,0` ve `mod0251.employee.read-tenant-wide,0` (`export` `:152`'den sonra). Sıra önerisidir; test sırayı ölçmez.
- `Users/AccountKindTests.cs` — yorum bloğuna (`:55-61`) bir satır, test adı (`:63`; FU36 önce olduğunda "seventeen" → "twenty"), üç
  `Contains` satırı, sayı (`:85`). Sayı kuralı: AC-11. Satır numaraları main `bbcf42ba2`'dendir (origin/main `5796d6943`'te aynı); işçi
  başlangıçta yeniden ölçer.
- `Roles/SupplierPortalExplicitGrantPermissionTests.cs:65` — yalnız sayı ve bir satır yorum. Dosya MOD-0360-FU01'in testidir ama Auth
  projesindedir; başka satırı değişmez.

**Web (rol izinleri ekranı fiilleri):**

- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` — `ActionVerbs` sözlüğüne (`@bbcf42ba2:167-302`) iki giriş:
  `["cancel-any-draft"] = Localizer["ActionVerb_CancelAnyDraft"].Value` (öneri yer `["cancel"]` `:200`'ün yanı) ve
  `["link-account"] = Localizer["ActionVerb_LinkAccount"].Value` (öneri yer `["link"]` `:260`'ın yanı). Başka sözlük değişmez.
- `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` — her birine
  `ActionVerb_CancelAnyDraft` ve `ActionVerb_LinkAccount` (değerler Authorization Convention "Fiil etiketleri"). Öneri yer: `ActionVerb_Cancel`
  ve `ActionVerb_Link` satırlarının yanı (tr `:86`, `:132`).
- Etiket defteri (`docs/roadmap/backlog/role-permission-label-ledger.md`) değişmez: defter fiil satırı taşıyamaz (Implementation Notes).

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — K-5 sözü olmadan yazılmaz.
- `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.HcmService/**`, `services/Diten.Platform/**` (`HcmEmployeeMasterManifestProvider.cs` dahil) — başka modülün; XMC-001.
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs`,
  `…/Application/Common/Services/FullCatalogPermissionGrantService.cs`, `…/Application/Common/Services/EntitlementPermissionSyncService.cs`,
  `…/Application/Features/Roles/Handlers/CommandHandlers/AssignPermissionCommandHandler.cs` — değişmez. Bir istisna: S-6 sabotajı
  `AssignPermissionCommandHandler.cs`'e geçici olarak uygulanır ve geri alınır; teslim farkında bu dosya yoktur.
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RoleRepository.cs`,
  `…/Persistence/Repositories/RolePermissionRepository.cs` — değişmez. S-7 sabotajı `RoleRepository.cs`'e geçici uygulanır ve geri
  alınır; teslim farkında bu dosya yoktur.
- `DataSeeder.cs`'in katalog bloğu ve `:1255` süzgeç satırı dışındaki her satırı; özellikle `Mod0251AdminGrantKeys`,
  `Mod0251ViewerGrantKeys`, `Mod0251PlatformIntegrationGrantKeys` ve mod0251 atama yöntemleri (S-2, S-3 ve S-8 sabotajları bunlara geçici
  uygulanır ve geri alınır).
- `ExplicitGrantOnlyPermissions.cs`'in var olan anahtarları ve sınıf açıklaması.
- `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js`, `docs/roadmap/backlog/role-permission-label-ledger.md`.
- Paketler: MOD-0251 (HCM hattı), MOD-0018-FU32, MOD-0018-FU33, MOD-0149-FU03.
- `docs/records/**` — commit'ten sonra değişmez.

## Dependencies

| Bağımlılık | Durum (main `bbcf42ba2`) |
|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Yok |
| Sahip kararı: üç anahtar, yalnız açık atama | **Var:** A-4 (`MOD-0251…md@e261e547c:1073`; sürüm 8'de `@ac6c96423:1042`) ve defter `@bbcf42ba2:283`. Kaynak sürüm 8 dal düzeyinde onaylı (`approvals.tsv@ac6c96423:177`), onay main'de değil (K-6) |
| Ö-7 ile sıra (aynı kimlik servisi dosyaları; `work-ledger.md@bbcf42ba2:233-234`) | **Karar var (rev 1.3): FU36 önce, Ö-7 sonra** (K-1 (a), sahip kararı 2026-12-26, `work-ledger.md@ce96210da:778`). Ö-7 sonra gelir; ortak dosya olursa metni sonra gelen iş birleştirir |
| FU33 DL-1 ile sıra (aynı `ExplicitGrantOnlyPermissions.cs`, aynı iki sayı testi) | **Sıra (rev 1.3): FU36 DL-1 önce** (K-2 (b), sahip kararı 2026-12-26, `work-ledger.md@ce96210da:778`); FU33 DL-1 FU36'dan sonra gelir. FU33 `rev 1.1` (sha256 `8c42a907…`) main'de, onay satırı yalnız bu dalda (`approvals.tsv@1779fa85d:180`, `HIGH`); main'de onay satırı ve kodu yok. Ortak dosyalar (`ExplicitGrantOnlyPermissions.cs`, iki sayı testi): sonra gelen FU33 metni birleştirir ve sayıyı "taban + 2" ile yazar (Follow-up) |
| FU32 DL-1 ile sıra | **Sıra (rev 1.3): FU36 DL-1 önce** (K-2 (b), aynı karar); FU32 DL-1 FU36'dan sonra gelir. FU32 rev 5.2 (`d53a023e`) main'de, onay satırı yalnız bu dalda (`approvals.tsv@1779fa85d:177`); main'e girmesini #579 bekler (commit `771d9f227` mesajı). FU32 `ExplicitGrantOnlyPermissions`'a anahtar eklemez (`MOD-0018-FU32…md@771d9f227:1027`), `DataSeeder.cs`'i değiştirmez (`:605` yasak listesi); sayı kuralını etkilemez. Tek ortak dosya `RoleAssignments/_IndexL10n.cshtml`: FU32 `RoleNames` sözlüğüne, FU36 `ActionVerbs` sözlüğüne yazar (`:103`, `:483`); farklı sözlüklerdir, sonra gelen FU32 metni birleştirir |
| MOD-0149-FU03 ile sıra (aynı katalog dosyası) | **Karar var (rev 1.3): FU36 önce** (K-3 (a), sahip kararı 2026-12-26, `work-ledger.md@ce96210da:778`); sonra gelen FU03 metni birleştirir. FU03 taslağı `DataSeeder.cs`'e dört satır yazar (`MOD-0149-FU03…md@f0e2f6fbb:335`, `:393`); defter "sıra FU06, sonra bu iş… sahibin kararı bekleniyor" (`work-ledger.md@bbcf42ba2:374`) |
| HCM manifesti (MOD-0251 Ö-9) | **DL-1 için gerekmez.** Ölçüm: tohum satırı manifest beklemeden yazılır (`DataSeeder.cs@bbcf42ba2:240-245`); tohum satırı `IsSystem = true` (`Permission.cs@bbcf42ba2:62`) ve katalog silme eşitlemesi sistem satırını silmez (`InternalPermissionsController.cs@bbcf42ba2:177`, `:202`); açık atama yalnız katalog satırı ve kiracı kapsamı ister (`AssignPermissionCommandHandler.cs@bbcf42ba2:51`, `:65-69`). Bugünkü manifest yalnız `view` ve `create_draft` bildirir (`HcmEmployeeMasterManifestProvider.cs@bbcf42ba2:21-22`). Ö-9 ile tek bağ dağıtım sırasıdır (Runtime Constraints) |
| MOD-0251 DL-2 / DL-3 / DL-8 bu anahtarları bekler | Tersi yönde bağımlılık: MOD-0251 Ö-6 satırı (`@e261e547c:247`) bu paketi DL-2, DL-3, DL-8'in önüne koyar. Bugün HCM kodunda üç anahtar yok (`git grep` `services/` → 0) |
| l10n-agent'ın beş dil metni (fr, es, zh, ar, ru) | Yazılmadı; yolu K-4 |
| Gerçek Mongo test ana makinesi | Var: `AccountKindAcceptance.AuthTestHost` (kendi `mongod`'u). CI satırı: `service-tests.yml@bbcf42ba2:71` (Auth Application testleri) |

## Runtime Constraints

**Var olan kiracılar ve var olan veritabanı (ölçüm, kod).** Auth her açılışta tohumu koşar ve tohum her ortamda çalışır ("this is the
SYSTEM seed only: permissions, roles, role templates and grants, in every environment", `DataSeeder.cs@bbcf42ba2:135-139`). DL-1'li Auth
sürümünün ilk açılışında:
1. **Katalog:** üç satır, anahtarı yoksa eklenir; varsa dokunulmaz (`:240-245`). İkinci açılış yeni satır eklemez (idempotent).
2. **Tohum kiracısının hazır rolleri** (`00000000-…-0001`; `:26`): SuperAdmin, Admin, Viewer şablonu **yalnız yaratıldıkları açılışta**
   alır (`AssignBaselineAsync` `:1191-1219`; `DefaultRoleProvisioningRule.GrantsFor` var olan role boş döner,
   `DefaultRoleProvisioningRule.cs@bbcf42ba2:26-27`). Var olan rollere bu yoldan bir şey eklenmez.
3. **Tohumun mod0251 ataması** (`AssignMod0251ModuleGrantsAsync`, `:1221-1233`) **her açılışta** koşar ve var olan Admin / Viewer'a eksik
   satırı ekler (`AssignModuleGrantsAsync` `:1247-1275`, ekleme `:1273`). Main'de süzgeci yalnız anahtar listesidir; `ExplicitGrantOnlyPermissions`'a
   **bakmaz**. Üç anahtar listelerde olmadığı için eklenmez. DL-1 iki kat koruma kurar: listeler AC-7 ile sabitlenir ve yöntem `Keys`'i
   süzer (Repo Scope, F-7). Bir anahtar listeye girerse AC-7 kırmızıdır ama süzgeç rol satırını yine durdurur (S-2, S-3 AC-8'i yeşil
   bırakır); süzgeç de kaldırılırsa sonraki açılışta tohum kiracısında Admin / Viewer'a `Module` satırı yazılır (S-8, AC-8 kırmızı).
4. **Öteki kiracılar (rev 1.1, F-3).** Tohum öteki kiracıların rollerine de her açılışta yazar; yazan her adım ölçüldü ve hiçbiri üç
   anahtarı taşıyamaz (tablo: Implementation Notes "SuperAdmin ölçümü"):
   - `ReconcileTenantAdminSelfServiceGrantsAsync` (`DataSeeder.cs@bbcf42ba2:1287-1323`, yazma `:1310`): her kiracının Admin'ine yalnız
     `DefaultRolePermissionTemplate.TenantSelfServicePermissions` (`DefaultRolePermissionTemplate.cs@bbcf42ba2:101-113`: `platform.tenant-security.*`,
     `platform.tenant-navigation.manage`, `auth.users.lookup`) anahtarlarını verir (`TenantAdminSelfServiceReconciler.cs@bbcf42ba2:36`);
   - `ExportGrantBackfillRunner` (`DataSeeder.cs@bbcf42ba2:219-221`; `ExportGrantBackfillRunner.cs@bbcf42ba2:13-21`, yazma `:231-233`):
     yalnız üç çifti işler (`auth.users.export`, `auth.roles.export`, `mdm.brands.export`; `ExportGrantBackfill.cs@bbcf42ba2:78-87`);
   - tenant97c5 adımları (`DataSeeder.cs@bbcf42ba2:1325-2131`, yazmalar `:1360`…`:2040`): sabit anahtar listeleri; bu aralıkta `mod0251` → 0;
   - `SeedDefaultTenantEntitledModuleGrantsAsync` (`:2132`, yazma `:2172`): yalnız tohum kiracısı, `goldenslim` modülü ve workflow anahtarları
     (`:2151-2153`).
   Yeni kiracı rolleri şablonla kurulur; şablon listeyi okur (`DefaultRolePermissionTemplate.cs@bbcf42ba2:203-205`). AC-8 (ii) bunu ikinci
   bir kiracıyla gerçek Mongo'da ölçer.

Sonuç: **katalog satırı eklenir, kimsenin rolü değişmez.** AC-8 bunu gerçek Mongo'da ölçer. Kiracılar izni rol ekranından elle verir.

**Eşzamanlı açılış.** İki Auth aynı anda açılırsa ikisi de "yok" görüp ekleyebilir; anahtar dizini benzersizdir
(`PermissionRepository.cs@bbcf42ba2:29` yorumu) ve ikinci ekleme reddedilir. Tohum adımları tek `try` içindedir; hata o örnekte kalan
adımları atlar ve tür adıyla yazılır (`DataSeeder.cs@bbcf42ba2:208-212`); öteki örnek tamamlar. Bu, var olan 14 mod0251 satırı ve bütün
katalog için bugünkü davranıştır; bu paket değiştirmez.

**Dağıtım sırası (FU33 / MOD-0140 deseni).** Her ortamda (dev, test, canlı) FU36'lı Auth sürümü, HCM manifestinde (Ö-9) üç anahtardan
birini bildiren ilk Platform sürümünden **önce** dağıtılır. Neden: sıra ters olursa ve tohum satırı yoksa Platform eşitlemesi anahtarı
yeni satır olarak yaratır, tam katalog yolu onu SuperAdmin'e verir (`InternalPermissionsController.cs@bbcf42ba2:80-96`) ve hak eşitlemesi
sayfa eylemiyse Admin'e verir. Liste sonradan gelse bile var olan satırı silmez (sınıf açıklaması, `ExplicitGrantOnlyPermissions.cs@bbcf42ba2:3-7`;
FU33 aynı kuralı yazar). FU36 tohum satırını ve listeyi **aynı** sürümde taşıdığı için Auth tarafında aradaki bir boşluk yoktur. AC-15 ölçer.

**Modül etiketinin oynaması (bilgi, bu paketin sonucu değil).** Ö-9 manifesti üç anahtarı `HCM-EMPLOYEE-MASTER` koduyla bildirirse eşitleme
var olan satırın `Module`'ünü `hcm-employee-master` yapar (`InternalPermissionsController.cs@bbcf42ba2:140-143`), tohum her açılışta
`mod0251`'e geri çeker (`DataSeeder.cs@bbcf42ba2:994-1013`). Bu bugün `view` ve `create_draft` için de geçerlidir. Kapsam (`Scope`) bundan
etkilenmez. Ö-9 sahibine bilgi (Follow-up).

**HCM'de bilinen sonuç.** Module Summary "Bilinen sonuç". HCM'nin izin işleyicisi yalnız tam claim eşleşmesine bakar; SuperAdmin kısayolu
ya da joker yoktur (`HcmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs@bbcf42ba2:12-30`). Yani anahtarsız SuperAdmin
de HCM'de anahtarsız kullanıcı gibi davranılır (MOD-0251'in kurduğu kurala göre boş liste / 404).

**Token bayatlığı.** Elle verilen izin kullanıcının tokenına bir sonraki tokenda girer (açık atama rol sürümünü artırır,
`AssignPermissionCommandHandler.cs@bbcf42ba2:89-90`).

## Layout & Shell Contract

`shell: none`. Yeni `.cshtml` sayfası yok; yazılacak `Layout = "..."` satırı yok. Değişen `RoleAssignments/_IndexL10n.cshtml` kısmi
görünümdür; yalnız `ActionVerbs` sözlüğüne iki giriş eklenir, düzen satırı yoktur ve değişmez.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur (yeni yazma komutu yok). Golden Reference klasör yapısı uygulanmaz. Emsaller:
- liste: `Domain/Authorization/ExplicitGrantOnlyPermissions.cs`'e `const` + `Keys` (PR #466 deseni; MOD-0280-FU02 DL-0, MOD-0149-FU02);
- katalog: `Persistence/Seed/DataSeeder.cs` `BuildCanonicalPermissions` satırı (MOD-0149-FU02 `crm.account.read-all`, `@bbcf42ba2:521-524`).

Testler `tests/Diten.AuthService.Application.Tests/Roles/`, `Authorization/` ve `Users/` altındadır.

## Frontend File Contract

Yeni sayfa, JS ya da CSS yok. Yalnız rol izinleri ekranının fiil köprüsü (`_IndexL10n.cshtml`, iki giriş) ve yedi
`RoleAssignmentsIndex.{lang}.resx` dosyası (ikişer anahtar) değişir. Kullanıcıya görünen metin hardcoded değildir. Tohumdaki İngilizce
`DisplayName` / `Description` yalnız katalog meta verisidir; ekran etiketi anahtardan türetir, saklı `DisplayName`'i göstermez
(`wwwroot/assets/js/Governance/RoleAssignments/index.js@bbcf42ba2:52`).

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| Üç anahtar `Keys`'te, büyük-küçük harf duyarsız | `ExplicitGrantOnlyPermissions.Keys` (`OrdinalIgnoreCase`, `@bbcf42ba2:139`) | `MOD0251.EMPLOYEE.LINK-ACCOUNT` de süzülür |
| Kardeşler listede değil (`mod0251.employee.view`, `.search`, `.approve`, `.change_status`, `.create_draft`) | aynı | Kardeşler bugünkü gibi kalır |
| Anahtar biçimi: küçük harf, `-` ayraçlı, üç bölüm | `permission-key-standard.md` §1; Tier 3 eylem MOD-0251'de kayıtlı (§5) | Üç anahtar uyar; var olan alt çizgili 14 anahtar yeniden adlandırılmaz (MOD-0251 `:565`) |
| Kapsam `Tenant` | `ClassifyScope("mod0251")` | Kiracı rolüne açıkça atanabilir (`IsTenantAssignable`, `DefaultRolePermissionTemplate.cs@bbcf42ba2:253-255`) |
| İnsan rolüne verilebilir | `CanBeGrantedToHumanRole` (`:262`) | Üç anahtar insan dışı listede değil; açık atama 403 vermez |
| Otomatik yolların hiçbiri yazmaz | şablon `:204`, tam katalog `FullCatalogPermissionGrantService.cs@bbcf42ba2:39-46`, hak eşitlemesi `EntitlementPermissionSyncService.cs@bbcf42ba2:349-351` | Satır yok |
| Tohum mod0251 listeleri ∩ `Keys` = ∅ ve tohum atama yöntemi `Keys`'i süzer | AC-7 (listeler), `AssignModuleGrantsAsync` süzgeci (rev 1.1) | Statik test; davranış AC-8 (S-2 yeşil, S-8 kırmızı) |
| Kiracı | açık atama çağıranın kiracısıyla yazar (`AssignPermissionCommandHandler.cs@bbcf42ba2:47`, `:81-82`) | Kiracılar arası satır yok; başka kiracının rolü 404 |

## Failure Path to Verify

- **Mükerrer:** Auth ikinci kez açılır → yeni katalog satırı yok (AC-8). Aynı anahtar aynı role ikinci kez açıkça verilir → 409
  `PermissionAlreadyGranted`, denetim satırı yok (`AssignPermissionCommandHandler.cs@bbcf42ba2:75-77`, `:84-86`).
- **Eksik:** katalog satırı yoksa (ör. eski Auth sürümü) açık atama kiracı bağlamında 403 `PermissionNotTenantAssignable` döner (`:65-69`).
  FU36 dağıtıldıktan sonra bu yol kapanır.
- **Yetkisiz:** rol ekranında izin vermek var olan yetkiyi ister (bu paket değiştirmez). HCM tarafında anahtarsız kullanıcının
  davranışı MOD-0251'indir (boş liste, 404).
- **Eşzamanlılık:** iki Auth aynı anda açılır → benzersiz anahtar dizini ikinci eklemeyi reddeder (Runtime Constraints). İki yönetici
  aynı anda aynı izni verir → biri 204, öteki 409 (`:79-87`).
- **Sıra bozulması:** Ö-9 manifesti FU36'dan önce dağıtılır → SuperAdmin / Admin satırı oluşabilir ve kendiliğinden silinmez. AC-15 ölçer;
  bulunan satır rol ekranından denetimli yolla kaldırılır ve kayda yazılır.
- **Tohum listesine sızma:** bir anahtar `Mod0251AdminGrantKeys` ya da `Mod0251ViewerGrantKeys`'e eklenir → AC-7 kırmızı; süzgeç rol
  satırını durdurur, AC-8 yeşil kalır (S-2, S-3). Süzgeç de kaldırılırsa AC-8 kırmızı (S-8).
- **Kiracılar arası:** A kiracısının bağlamında B kiracısının rolüne atama 404, satır ve denetim kaydı yok; gerçek `RoleRepository`
  kiracı süzgeciyle ölçülür (AC-5 (iii), S-7).

## Authorization Convention

**Üç `const` (gerekçe yorumu kod için zorunlu; metin CT önerisi, İngilizce, var olan yorumların dilinde).**

| `const` | Anahtar | Gerekçe (XML yorumunun özü) |
|---|---|---|
| `EmployeeReadTenantWide` | `mod0251.employee.read-tenant-wide` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — working with employee records in every legal entity of the tenant. MOD-0251 asks for it on every user endpoint beside the function key and for HR approver candidacy; it reads the personal data of the whole tenant's workforce. If the default role template, the SuperAdmin full-catalog path or the module-entitlement sync handed it out, every Admin and Viewer would read every employee and become an approver candidate. A person grants it explicitly (owner decision A-4, 2026-12-24). |
| `EmployeeCancelAnyDraft` | `mod0251.employee.cancel-any-draft` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — cancelling ANOTHER user's employee draft or stalled hire request, with a reason (HR process owner). It overrides draft ownership, so by explicit assignment only (same decision). |
| `EmployeeLinkAccount` | `mod0251.employee.link-account` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — linking a user account to an employee from the profile. The link decides whose employment record a login is tied to; by explicit assignment only (same decision). |

`Keys` kümesine üç ad eklenir. Toplam = taban + 3; FU36 önce olduğu için 17 → 20 (AC-11).

**Rol → anahtar (beklenen kümeler buradan gelir):**

| Rol | Üç anahtardan aldığı | Nasıl |
|---|---|---|
| SuperAdmin (tohum kiracısı; platform hesabı aynı kiracıda) | Hiçbiri | Şablon `Keys`'i süzer (`:204`, `:210`); tam katalog yolu süzer (`:39`); token yalnız rol satırlarından kurulur |
| Admin (her kiracı) | Hiçbiri | Şablon: `mod0251` `AdminModules`'te değil (`:66`) ve liste süzer; tohum mod0251 listesinde yok; hak eşitlemesi süzer |
| Viewer (her kiracı) | Hiçbiri | Şablon: eylem `read` değil (`:231`) ve liste süzer; tohum mod0251 listesinde yok |
| Kiracının kendi rolleri (İK uzmanı, onaylayıcısı, süreç sahibi — MOD-0251 `:584-594`) | Kiracı yöneticisinin verdikleri | Yalnız `POST api/roles/{id}/permissions` (`GrantSource = Manual`) |

**Kapsam sınırı:** anahtarlar kiracı kapsamlıdır; `platform.*` değildir. Platform bağlamındaki açık atama kiracı-kapsam denetiminden
muaftır (`AssignPermissionCommandHandler.cs@bbcf42ba2:65`); bu da bir kişinin açık atamasıdır ve paket onu değiştirmez.

**Fiil etiketleri (rol izinleri ekranı; `RoleAssignmentsIndex.{lang}.resx`):**

| Anahtar (resx) | Köprü kodu | en | tr | fr, es, zh, ar, ru |
|---|---|---|---|---|
| `ActionVerb_CancelAnyDraft` | `cancel-any-draft` | Cancel Any Draft | Herhangi Bir Taslağı İptal Et | **Açık madde:** l10n-agent yazar (K-4); İngilizce kopya olamaz |
| `ActionVerb_LinkAccount` | `link-account` | Link Account | Hesap Bağla | **Açık madde:** l10n-agent yazar (K-4) |

`read-tenant-wide` yeni anahtar istemez: ekran onu "read" fiili + "Tüm kiracı" işareti olarak ayırır (`perm-label.js@bbcf42ba2:126`,
`:240-244`; `ScopeLabel_TenantWide`, `_IndexL10n.cshtml@bbcf42ba2:101-103`). Satır adı "Çalışan" (`Nav.Page.EMPLOYEE`,
`SharedResource.tr.resx@bbcf42ba2:974`) zaten vardır. Kiracı ekranı olduğu için 7 dil zorunludur (`localization-standard.md` §1);
bir dil eksikse dilim bitmemiştir.

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok. Açık atama var olan `POST /api/roles/{id}/permissions` (Auth) rotasını kullanır. Bu paket `ocelot.json`'a yazmaz.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "çapa bir kez · taban yeşil · boz · adı verilen test
kırmızı · geri koy · yeşil" biçiminde gösterilir. Her sabotajın çapası uygulanmadan önce `grep -c -x -F '<tam satır>' <dosya>` (ya da
belirtilen `grep -c`) ile **1** ölçülür; 1 değilse sabotaj uygulanmaz, işçi durur ve sorar. Testler üretim sınıflarını çağırır:
`ExplicitGrantOnlyPermissions`, `DefaultRolePermissionTemplate`, `FullCatalogPermissionGrantService`, `EntitlementPermissionSyncService`,
`AssignPermissionCommandHandler`, `DataSeeder`. Beklenen kümeler yalnız Authorization Convention tablolarından gelir.

**DL-1:**

- [ ] AC-1 (zorunlu) — Liste:
  - (i) `EmployeeReadTenantWide`, `EmployeeCancelAnyDraft`, `EmployeeLinkAccount` tam adları ve değerleriyle vardır;
  - (ii) `Keys` üçünü büyük-küçük harf duyarsız içerir;
  - (iii) `Keys.Count == taban + 3` (AC-11);
  - (iv) kardeşleri içermez: `mod0251.employee.view`, `.search`, `.approve`, `.change_status`, `.create_draft`;
  - (v) `ExplicitGrantOnlyPermissions.cs` farkında `-` ile başlayan satır yoktur.

  **S-1 (zorunlu):** çapa `            EmployeeReadTenantWide, EmployeeCancelAnyDraft, EmployeeLinkAccount,` (tam satır) →
  `            EmployeeReadTenantWide, EmployeeCancelAnyDraft,` yapılır. Beklenen kırmızı: (ii) ve (iii), AC-11'in iki sayı testi, AC-2…AC-4'ün
  `link-account` vakaları, AC-6'nın "explicit grant only" vakası ve **AC-8 (i)** (taze veritabanında şablon SuperAdmin'e tam katalogu
  verir, `link-account` artık süzülmez: `DefaultRolePermissionTemplate.cs@bbcf42ba2:203-210`, `DataSeeder.cs@bbcf42ba2:1191-1195`) ile
  AC-8'in bütün veritabanı koşulu.
- [ ] AC-2 (zorunlu) — Varsayılan şablon: `SelectFor` SuperAdmin, Admin ve Viewer için üç anahtarı döndürmez. Vaka boş geçmesin diye
  Leave emsalindeki gibi (`LeaveExplicitGrantPermissionTests.cs@bbcf42ba2:15-24`, `:33-50`) anahtarlar Admin'in eriştiği bir modülle
  (`moduleOverride: "access-governance"`, `Scope = Tenant`) kurulur; yanındaki sıradan kardeş SuperAdmin ve Admin'de **vardır**. Viewer
  vakası bugün eylem kuralıyla zaten kapalıdır (eylem `read` değil); bu vaka listeyi değil şablonu korur ve teslim kaydında böyle yazılır.
  Ayrıca üretim tohum kataloğuyla (`DataSeeder.BuildCanonicalPermissions()`) üç rolün hiçbiri üç anahtarı almaz. S-1 SuperAdmin ve Admin
  vakalarını kırmızı yapar.
- [ ] AC-3 (zorunlu) — Tam katalog: `GrantToFullCatalogRolesAsync` üç anahtar için satır yazmaz; kardeş için yazar (emsal
  `SupplierPortalExplicitGrantPermissionTests.cs@bbcf42ba2:92-113`). S-1 `link-account` vakasını kırmızı yapar.
- [ ] AC-4 (zorunlu) — Hak eşitlemesi: `GrantModuleWithKeysAsync(tenant, "hcm-employee-master", [view, create_draft, üç anahtar])` Admin'e
  ve Viewer'a üç anahtarı vermez; kardeş en az Admin'e gider (kontrol vakası; tam sonuç üretim davranışından ölçülür, emsal `:115-144`).
  S-1 Admin'in `link-account` vakasını kırmızı yapar. **Viewer vakası boş geçer (rev 1.1, F-6):** hak eşitlemesi Viewer'a yalnız eylemi
  `read` olan izni verir (`EntitlementPermissionSyncService.cs@bbcf42ba2:663-671`); üç anahtarın eylemi `read` değildir, yani Viewer vakası
  listeyi değil eylem kuralını ölçer ve S-1'de de yeşil kalır. Teslim kaydı bunu bu sözlerle yazar; listeyi koruyan vaka Admin vakasıdır.
- [ ] AC-5 (zorunlu) — Açık atama:
  - (i) `AssignPermissionCommandHandler` her anahtarı kiracının bir rolüne verir: 204, `GrantSource = Manual` satırı, aktör kişi, ve
    **kayıt tutan** denetim sahtesinde (Repo Scope; `NoOpRbacAuditRecorder` yasak) tam **bir** `role_permission_granted` kaydı: kiracı
    kimliği çağıranın kiracısı, `permissionKey` anahtarın kendisi (emsal `:146-185`; işleyicinin denetim çağrısı
    `AssignPermissionCommandHandler.cs@bbcf42ba2:94-95`);
  - (ii) aynı atama ikinci kez 409 `PermissionAlreadyGranted` döner; aynı denetim sahtesinde kayıt sayısı 1 kalır (yeni kayıt yok);
  - (iii) **gerçek Mongo** (`EmployeeExplicitGrantSeedMongoTests`; üretim `RoleRepository`, `RolePermissionRepository`,
    `AssignPermissionCommandHandler`, üretim denetim zinciri, Repo Scope): A kiracısının bağlamında B kiracısının rol kimliğiyle
    `link-account` ataması 404 `NotFound` döner; `rolePermissions`'ta o rol kimliğine yeni satır yoktur, `authAuditLogs`'ta yeni
    `role_permission_granted` yoktur, B'nin rol kümesi değişmez. Kontrol vakası: aynı işleyici A'nın kendi rolüne 204 döner (404 boş
    geçmesin diye). Kiracı süzgecinin yeri: `RoleRepository.cs@bbcf42ba2:15-24` (`:19`); işleyicinin çağrısı
    `AssignPermissionCommandHandler.cs@bbcf42ba2:47-48`.

  **S-6:** çapa `        var held = await _rolePermissionRepository.GetByRoleAsync(request.RoleId, _tenantContext.TenantId, ct);`
  (`AssignPermissionCommandHandler.cs@bbcf42ba2:75`, ölçüldü: 1) önüne `ExplicitGrantOnlyPermissions.Keys.Contains(permission!.Key)` ise
  403 döndüren bir satır eklenir → (i) kırmızı. Geri alınır; teslim farkında bu dosya yoktur.
  **S-7 (rev 1.1, F-4):** `RoleRepository.cs`'te kiracı süzgeci satırı `            Builders<Role>.Filter.Eq(r => r.TenantId, tenantId),`
  dosyada **5** kez geçer (`grep -c -x -F` → 5, ölçüldü); tek başına çapa olamaz. Çapa yöntem imzasıdır:
  `    public async Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct)` (`:15`, `grep -c -x -F` → 1, ölçüldü).
  Sabotaj: çapadan sonraki ilk `Filter.Eq(r => r.TenantId, tenantId),` satırı (`:19`, çapa + 4) silinir. İki satırlık blok
  (`:18` `Id` satırı + `:19`) de dosyada bir kez geçer (ölçüldü: 1); işçi silmeden önce bunu yeniden ölçer. Beklenen: (iii) kırmızı
  (B'nin rolü bulunur, 204 döner ve satır yazılır); kontrol vakası yeşil. Geri alınır; teslim farkında bu dosya yoktur.
- [ ] AC-6 (zorunlu) — Tohum kataloğu: her anahtar `BuildCanonicalPermissions()`'ta **tek** satırdır; `Scope = Tenant`, `Module = "mod0251"`,
  `Resource = "employee"`, `Action` = `read-tenant-wide` / `cancel-any-draft` / `link-account`, `IsSystem = true`, açıklama boş değil ve Türkçe
  harf içermez, `CanBeGrantedToHumanRole` doğru, anahtar `Keys`'te (emsal `AccountContactReadAllPermissionSeedTests.cs@bbcf42ba2:21-44`).
  **S-4:** çapa `"link-account"` (`grep -c '"link-account"' DataSeeder.cs` → 1) taşıyan katalog satırı silinir → bu vaka (`Assert.Single`),
  `PermissionScopePreservationTests.Baseline_covers_every_seeded_permission_and_nothing_else` ("in baseline but no longer seeded") ve AC-8
  kırmızı.
- [ ] AC-7 (zorunlu) — Tohum rol listeleri: yansıma ile okunan `Mod0251AdminGrantKeys` ve `Mod0251ViewerGrantKeys`
  (`BindingFlags.NonPublic | BindingFlags.Static`, emsal `BrandsExportPermissionSeedTests.cs@bbcf42ba2:43-45`):
  - (i) ikisinin de `ExplicitGrantOnlyPermissions.Keys` ile kesişimi boştur;
  - (ii) içerikleri bugünkü 14 ve 3 anahtarla tam eşittir (`DataSeeder.cs@bbcf42ba2:35-48`, `:53-55`);
  - (iii) (rev 1.1, F-7) `AssignModuleGrantsAsync`'in seçim satırı `ExplicitGrantOnlyPermissions.Keys`'i süzer (Repo Scope); davranışı AC-8
    ölçer.

  **S-2 (zorunlu):** çapa `        "mod0251.data_quality.resolve"` (tam satır, `:48`; ölçüldü: 1) →
  `        "mod0251.data_quality.resolve",` + yeni satır `        "mod0251.employee.read-tenant-wide"` → beklenen kırmızı: (i) Admin vakası
  **ve (ii)**. AC-8 **yeşil kalır** (süzgeç rol satırını durdurur); bu yeşil sonuç kayda süzgecin kanıtı olarak yazılır (S-8 ile çift).
  **S-3:** çapa `        "mod0251.employee.view_status_history"` (tam satır, `:55`; ölçüldü: 1; `:46`'daki virgüllü satır tam satır
  eşleşmesine girmez) → virgül + yeni satır `        "mod0251.employee.cancel-any-draft"` → beklenen kırmızı: (i) Viewer vakası **ve
  (ii)**; AC-8 yeşil kalır.
  **S-8 (rev 1.1, F-7; süzgecin kendi sabotajı):** çapa DL-1'deki yeni seçim satırı
  `            .Where(p => allowedPermissionKeys.Contains(p.Key) && !ExplicitGrantOnlyPermissions.Keys.Contains(p.Key))` (`grep -c -x -F` → 1
  beklenir; main'de bugün 0, eski satır 1, ölçüldü). Sabotaj iki adımdır ve birlikte uygulanır: süzgeç kaldırılır (satır main'deki
  `            .Where(p => allowedPermissionKeys.Contains(p.Key))` olur) **ve** S-2'nin liste eklemesi yapılır. Beklenen kırmızı: AC-8 (i)
  (tohum kiracısının Admin'inde `read-tenant-wide` `Module` satırı) ve AC-8'in bütün veritabanı koşulu; ayrıca AC-7 (i) ve (ii). S-2'nin
  AC-8'i yeşil bıraktığı kayıtla birlikte bu, AC-8'deki farkı süzgecin yarattığını gösterir. Geri alınır.
- [ ] AC-8 (zorunlu, gerçek Mongo) — Var olan veritabanında tohum (`EmployeeExplicitGrantSeedMongoTests`, kendi `mongod`'u, 27017 yasak).
  Taze veritabanında **ilk** `DataSeeder.SeedAsync`'ten **önce** ikinci bir kiracı B kurulur: Admin, Viewer ve bir özel rol (ör.
  `HR Specialist`; rol belgeleri doğrudan `roles`'a, **izinsiz**). B'nin oturmamış hâli ilk tohumda yerleşir (ör. kendi kendine hizmet
  izinleri, `DataSeeder.cs@bbcf42ba2:1287-1323`). **Kurulum yöntemi (rev 1.2, inceleme 7e2e52eb F-1):** taze veritabanında ilk tohumdan önce
  `permissions` boştur ve kimlikler her `BuildCanonicalPermissions()` çağrısında yeniden üretilir (`:238`, `:244`); bu yüzden B'nin
  izinleri ilk tohumdan **sonra**, gerçek katalogdaki kimliklerle yazılır: Admin ve Viewer'a `DefaultRolePermissionTemplate.SelectFor`
  seçimi, özel role bir `Manual` satır (ör. `mod0251.employee.view`). Kümeler bu yazımdan **sonra** kaydedilir (rev 1.1, F-3).
  - (i) ilk `SeedAsync`'ten sonra: tohum kiracısının SuperAdmin, Admin ve Viewer rollerinde ve B'nin üç rolünde üç anahtar için
    `rolePermissions` satırı yoktur. Kontrol sayıları (rev 1.1, F-5; ölçüt açık): tohum kiracısının Admin'inde
    `GrantSource = Module` ve `SourceModuleCode = "mod0251"` satırı **16**'dır (14 `mod0251.*` + `platform.person.lookup_validation` +
    `platform.audit.events.append`; `DataSeeder.cs@bbcf42ba2:58-62`, `:1162`, `:1235-1245`, katalog `:664-665`); bunlardan izni
    `Permission.Module == "mod0251"` olan **14**'tür. Viewer'da iki ölçütle de **3**'tür. Test iki sayıyı da ayrı `Assert` ile yazar;
  - (ii) her iki kiracının her rolünün izin kimliği kümesi kaydedilir; üç `permissions` belgesi silinir (FU36 öncesi katalog); `SeedAsync`
    ikinci kez: üç satır yeniden ve **birer kez** vardır (`IsSystem`, `Scope = Tenant`); iki kiracının bütün rollerinin kümesi
    değişmemiştir;
  - (iii) `SeedAsync` üçüncü kez: `permissions` ve `rolePermissions` belge sayıları değişmez; iki kiracının rol kümeleri yine aynıdır;
  - (iv) her tohum koşusundan sonra **bütün veritabanında** (bütün kiracılar, bütün roller) izni üç anahtardan biri olan ve
    `GrantSource ≠ Manual` olan `rolePermissions` satırı **0**'dır (sorgu izin kimliğiyle; (ii)'de silinen eski kimlikler de sorguya girer).

  Ön koşul (ii)'nin kümesi başka bir tohum adımıyla değişirse işçi durur ve bunu kayda yazar (Ölçülemeyenler). S-1 (i) ve (iv)'ü, S-4
  (ii)'yi, S-8 (i) ve (iv)'ü kırmızı yapar; S-2 ve S-3'te bu madde yeşil kalır (AC-7).
- [ ] AC-9 (zorunlu) — Kapsam taban dosyası: üç satır `,0` ile eklenir; `PermissionScopePreservationTests`'in iki testi yeşildir.
  **İşçinin ilk adımı** (Implementation Notes "Kapsam taban dosyası"): katalog satırları eklenip CSV eklenmeden odaklı koşu →
  `Baseline_covers_every_seeded_permission_and_nothing_else` kırmızı ve "seeded but not in baseline" listesinde tam bu üç anahtar; çıktı
  kayda yazılır; sonra CSV ile yeşil.
- [ ] AC-10 (zorunlu) — Yerelleştirme: köprüde iki giriş; yedi resx'te iki anahtar; en ve tr değerleri bu paketin tablosuyla eşit; beş dil
  dolu ve en ile aynı değil. Vitest `frontend/Diten.Web/tests/role-assignments-label-ledger.test.js` yeşil; adıyla: "the catalog's verbs
  are all said today: the ledger carries no verb" (`@bbcf42ba2:359-363`), "every bridged verb has its words in all seven languages, and the
  six others are not English copies" (`:345-357`), "every ActionVerbs key is the display form…" (`:330-335`), "every bridged verb … resolves
  to a family" (`:337-343`). Etiket defteri dosyası farksız.
  **S-5:** çapa `RoleAssignmentsIndex.ru.resx`'teki `ActionVerb_LinkAccount` satırı (`grep -c 'ActionVerb_LinkAccount' …ru.resx` → 1) silinir →
  yukarıdaki iki test kırmızı.
- [ ] AC-11 (zorunlu) — Sayı kuralı: işçi **başlangıçta** tabanı ölçer: `N = AccountKindTests.cs`'teki `Assert.Equal(N, ExplicitGrantOnlyPermissions.Keys.Count)`
  ile `SupplierPortalExplicitGrantPermissionTests.cs`'teki aynı satır (ikisi eşit olmalı) ve `Keys` başlatıcısındaki ad sayısı. Yeni değer
  **N + 3**'tür. **Beklenen tek değer (rev 1.3): 17 → 20.** Sahip FU36 DL-1'i FU33 DL-1 ve FU32 DL-1'in önüne aldı (K-2 (b), sahip
  kararı 2026-12-26, `work-ledger.md@ce96210da:778`); 17 bu kayda bağlıdır ve teslim kaydı kayıt yolunu taşır. FU33 (iki `Procurement…`
  `const`'u) sonra gelir ve "taban + 2" yazar; FU32 sayıyı değiştirmez. Rev 1.1'in 19 → 22 değeri kalktı.

  Başka bir N ölçülürse (19 dahil: FU33 DL-1 bu arada main'e girmiş demektir) işçi durur ve sorar. İki testte yalnız sayı, test adı
  (sayının İngilizce adı, "seventeen" → "twenty"), bir yorum satırı ve `AccountKindTests`'te üç `Contains` satırı değişir. S-1 iki testi
  kırmızı yapar.
- [ ] AC-12 (zorunlu) — Gerileme: var olan ExplicitGrantOnly testleri değişmeden yeşil (`LeaveExplicitGrantPermissionTests`,
  `SupplierPortalExplicitGrantPermissionTests` yalnız `:65` ile, `DoctorInsightsPermissionSeedTests`, `KnowledgePermissionSeedTests`,
  `AccountContactReadAllPermissionSeedTests`, `DefaultRolePermissionTemplateTests`); `PermissionSegmentNormalizerTests`,
  `PermissionModuleAttributionGuardTests`, `DefaultRoleTemplateOnceTests` yeşil. Tam AuthService takımı, Auth API Release derlemesi ve tam
  Vitest koşusu; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla raporlanır.
- [ ] AC-13 (zorunlu, süreç) — Kapsam: `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` yalnız Repo Scope dosyalarını
  gösterir. Listede `services/Diten.HcmService`, `services/Diten.Platform`, `gateway/`, `DefaultRolePermissionTemplate.cs`,
  `AssignPermissionCommandHandler.cs`, `RoleRepository.cs`, `perm-label.js`, `role-permission-label-ledger.md` yoktur.
  `ExplicitGrantOnlyPermissions.cs` farkında `-` satırı yoktur; `DataSeeder.cs` farkında `-` ile başlayan **yalnız** `:1255`'in eski metni
  vardır (`git diff -U0 … -- <DataSeeder.cs> | grep -c '^-[^-]'` → 1; rev 1.1, F-7). Sabotaj (süreç): listeye bir HCM dosyası eklenmiş
  dalda ölçüm farkı gösterir ve kabul durur.
- [ ] AC-14 (zorunlu, süreç) — Kod kapısı: kod, bu paket sürümünün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten ve
  "Açık kararlar" DL-1 kapısı kapandıktan sonra yazılır. Teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0),
  paket sha256'sını, sıra kararının kayıt yolunu (K-1 (a), K-2 (b), K-3 (a): `work-ledger.md@ce96210da:778`) ve K-6 kararının kayıt
  yolunu taşır. Sabotaj (süreç): paketin bir boşlukla değiştirilmiş kopyasında
  `check` çıkış 0 vermez; ret çıktısı kayda yazılır.
- [ ] AC-15 (zorunlu, süreç) — Dağıtım sırası ve salt okunur ölçüm, her ortam için ayrı satır:
  - (i) FU36'lı Auth sürümünün dağıtım zamanı, Ö-9 manifestinde üç anahtardan birini bildiren ilk Platform sürümününkinden öncedir
    (böyle bir sürüm yoksa "yok" yazılır);
  - (ii) dağıtımdan sonra salt okunur sorgu (rev 1.1, F-8): `permissions`'ta üç anahtar birer kez, `IsSystem = true`, `Scope = 0`; **bütün
    kiracıların bütün rollerinde** (hazır ve özel) izni üç anahtardan biri olan ve `GrantSource ≠ Manual` olan `rolePermissions` satırı
    **0**'dır;
  - (iii) üç anahtardan biri `IsSystem = false` bulunursa işçi **durur ve sahibe sorar**; satıra dokunmaz. Neden: Platform eşitlemesi
    tohumdan önce gelmişse satır kullanıcı tanımlı yaratılır (`InternalPermissionsController.cs@bbcf42ba2:90`), tohum var olan satırı
    düzeltmez (`DataSeeder.cs@bbcf42ba2:240-245`) ve katalog silme eşitlemesi kullanıcı tanımlı satırı silebilir (`:202`).

  Sorgu metni ve tarih kayıtta yer alır; sorgu yazmaz. Canlı ortamda ölçüm yalnız sahibin ayrı izniyle yapılır; paket canlıya yazmaz.
  Sabotaj (süreç): (ii) sorgusu, özel bir role `Module` satırı tohumlanmış bir test veritabanında koşulunca 1 döner; (iii) sorgusu
  `IsSystem = false` satırlı bir test veritabanında satırı gösterir; iki çıktı kayda yazılır.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Liste birim | Tam adlar, büyük-küçük harf, sayı taban + 3, kardeşler dışarıda, yalnız ekleme (AC-1, AC-11) |
| Üç otomatik yol | Şablon, tam katalog, hak eşitlemesi; elle yazılmış depolar üzerinden üretim sınıfları (AC-2…AC-4) |
| Açık yol | Verir ve kayıt tutan denetim sahtesinde tek `role_permission_granted`, 409 tekrar ve yeni kayıt yok (AC-5 (i), (ii)); kiracılar arası 404 gerçek Mongo'da üretim `RoleRepository` ile (AC-5 (iii)) |
| Tohum birim | Katalog satırı biçimi; mod0251 listeleri ∩ `Keys` = ∅, listeler aynen, atama yöntemi süzgeci (AC-6, AC-7) |
| Gerçek Mongo | İki kiracılı (tohum kiracısı + B: Admin, Viewer, özel rol) taze ve var olan veritabanında tohum; rol kümeleri aynı, bütün veritabanında `GrantSource ≠ Manual` = 0, idempotent (AC-8) |
| Kapsam tabanı | Kırmızı-önce koşu, sonra yeşil (AC-9) |
| Yerelleştirme | Vitest etiket defteri testi (AC-10) |
| Gerileme | Var olan liste ve tohum testleri, tam Auth takımı, Release derlemesi, tam Vitest (AC-12) |
| Süreç | Kapsam farkı, onay aracı, dağıtım sırası ve ortam ölçümü (AC-13…AC-15) |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil. Sabotajlar S-1…S-8: zorunlu olanlar S-1 ve S-2
(görev metni); S-3…S-6 AC-6, AC-7, AC-10 ve AC-5'in boş geçmediğini gösterir; S-7 (AC-5 (iii), `RoleRepository` kiracı süzgeci) ve S-8
(AC-8, `AssignModuleGrantsAsync` süzgeci) rev 1.1'de eklendi. Beklenen kırmızılar her sabotajın kendi satırındadır; S-2 ve S-3'te AC-8'in
yeşil kalması da beklenen sonuçtur ve kayda yazılır.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok, tur gerekmez. Var olan rol izinleri ekranına yalnız iki fiil etiketi eklenir.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `parent: MOD-0018`, `consumer_module: [MOD-0251]`, `risk` yazılı.
- [x] Kimlik ön kontrolü 2026-12-25 (çıkış 0) ve keşif (çıkış 3; iki bulgunun kararı Implementation Notes'ta).
- [x] Layout & Shell Contract: `.cshtml` sayfası yok, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path (mükerrer, eksik, yetkisiz, eşzamanlılık, sıra bozulması), Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; açık atamanın var olan denetim satırı yazılı.
- [x] Acceptance Criteria kimlikli; ürün maddelerinde üretim kodu sabotajı, çapa kuralı yazılı.
- [ ] Künye `ready-for-dev` yapılır (S-49), sonra bağımsız inceleme (CT-APR-02) ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin bu sürüme «onayla» sözü. V-1, V-2, V-3 kartta ayrı satırdır.
- [ ] CT-APR-01 onay satırı (yüksek risk; paketi yazmamış onaylayıcı).
- [x] Sıra: FU36 DL-1 önce (K-1 (a), K-2 (b), K-3 (a); sahip kararı 2026-12-26, `work-ledger.md@ce96210da:778`). Onay değildir.
- [x] K-6: karar (a), 2026-12-29 (MOD-0251 sürüm 11; K-6 satırı). Sınır: yalnız FU36 DL-1 kodu; birleştirme ve canlı ayrıca sorulur. Onay değildir.
- [ ] K-4 kararı ve beş dil metni (DL-1'in AC-10'unu engeller).
- [ ] K-5: kayıt satırı için ayrı söz.
- [ ] Bilgi notları gönderildi (Follow-up): FU33 sahibi (sayı), MOD-0149-FU03 sahibi (CSV), Ö-9 sahibi (dağıtım sırası), MOD-0251 sahibi.

## Implementation Notes

**SuperAdmin ölçümü (görev sorusu: anahtarları başka bir yoldan alıyor mu?).** Auth'ta bir role izin giden her yol tek tek açıldı:

| Yol | SuperAdmin'e (ve öteki hazır rollere) gider mi? | Kanıt |
|---|---|---|
| Varsayılan şablon (yeni rol / yeni kiracı / tohum ilk açılış) | SuperAdmin tam katalog alır, **eksi `Keys`**. Liste olmasaydı üç anahtar SuperAdmin'e giderdi (Admin'e `AdminModules` dışında olduğu için, Viewer'a eylem `read` olmadığı için gitmezdi) | `DefaultRolePermissionTemplate.cs@bbcf42ba2:203-210`, `:218-235`, `:66`; yazmalar `RoleProvisioningService.cs@bbcf42ba2:53`, `:83` ve `DataSeeder.cs@bbcf42ba2:1205` (ikisi de `DefaultRoleProvisioningRule.GrantsFor`) |
| Tam katalog yolu (Platform eşitlemesinin ilk yaratması / yeniden etkinleştirmesi) | Hayır, liste süzer. Tohum satırı ekleme bu yolu çağırmaz | `FullCatalogPermissionGrantService.cs@bbcf42ba2:39-46`, yazma `:79`; `InternalPermissionsController.cs@bbcf42ba2:80-96`, `:110-117` |
| Hak eşitlemesi (genel yol, yazma `EntitlementPermissionSyncService.cs@bbcf42ba2:431`) | Hayır, liste süzer. Ayrıca `HCM-EMPLOYEE-MASTER` kodu `hcm-employee-master` modülünü arar, tohum satırları `mod0251`'dir (çıkarım: bugün bu yoldan seçilmezler) | `EntitlementPermissionSyncService.cs@bbcf42ba2:349-351`; `ModulePermissionResolver.cs@bbcf42ba2:36-37`, `:93-103` |
| Tohumun mod0251 ataması (`AssignModuleGrantsAsync`, yazma `:1273`) | SuperAdmin'e hiç dokunmaz; Admin / Viewer'a yalnız listedeki anahtarları verir. Main'de `Keys`'e bakmaz (`:1254-1256`); üç liste (19 anahtar) `Keys`'in 17 üyesinden hiçbirini taşımaz (ölçüldü) → **DL-1 süzgeç ekler** (rev 1.1, F-7; S-8) | `DataSeeder.cs@bbcf42ba2:33-62`, `:1161-1162`, `:1221-1275` |
| Kiracı yöneticisi kendi kendine hizmet uzlaştırması (her açılış, her kiracının Admin'i) | Hayır. Yalnız `TenantSelfServicePermissions` (4 anahtar: `platform.tenant-security.read` / `.manage`, `platform.tenant-navigation.manage`, `auth.users.lookup`) | `DataSeeder.cs@bbcf42ba2:1287-1323`, yazma `:1310`; `TenantAdminSelfServiceReconciler.cs@bbcf42ba2:36`; `DefaultRolePermissionTemplate.cs@bbcf42ba2:101-113` |
| Dışa aktarma izni geri doldurma (her açılış, her kiracı) | Hayır. Yalnız üç çift: `auth.users.export`, `auth.roles.export`, `mdm.brands.export` | `DataSeeder.cs@bbcf42ba2:219-221`; `ExportGrantBackfillRunner.cs@bbcf42ba2:13-21`, yazma `:231-233`; `ExportGrantBackfill.cs@bbcf42ba2:78-87` |
| tenant97c5 tohum adımları | Hayır. Sabit anahtar listeleri (ör. `BrandProductPermissionKeys`, `WorkflowPermissionKeys`); aralıkta `mod0251` → 0 | `DataSeeder.cs@bbcf42ba2:1325-2131`, yazmalar `:1360`, `:1408`, `:1470`, `:1539`, `:1595`, `:1648`, `:1695`, `:1743`, `:1820`, `:1901`, `:1978`, `:2040` |
| Tohum kiracısının hak verilmiş modül izinleri | Hayır. Yalnız `goldenslim` modülü ve workflow anahtarları, yalnız tohum kiracısının Admin'i | `DataSeeder.cs@bbcf42ba2:2132`, `:2151-2153`, yazma `:2172` |
| Hak eşitlemesinin özel profilleri | Hayır. Yalnız ürün ve depo modül kodları; ikisi de `Keys` süzgecinden **sonra** çağrılır | `EntitlementPermissionSyncService.cs@bbcf42ba2:349-351` (süzgeç), `:358-363`, `:389` (çağrılar), yazmalar `:853`, `:1216` |
| Hak uzlaştırma işletim deposu (elle koşulan tek seferlik iş) | Hayır. Plan tek modüle (`product-item-sku-master`) ve tek kiracıya sabitlenmiştir | `EntitlementReconciliationOperationStore.cs@bbcf42ba2:127-133` (yazma `:129`); `EntitlementReconciliationPlan.cs@bbcf42ba2:45-46`, `:52` |
| Taban izin geri çekme koşucusu (Q358 / Q10a tanımları) | Hayır. Yalnız tanımındaki sabit anahtarların var olan satırlarını kaldırır ya da dönüştürür; `RolePermission` kuran satırı yok | `Q358ShipmentGrantRetractionRunner.cs@bbcf42ba2:125-128` (`definition.AllKeys`) |
| Açık atama (kişi) | Evet, yalnız bilerek verilirse: `GrantSource = Manual`, denetim kaydıyla | `AssignPermissionCommandHandler.cs@bbcf42ba2:82` |
| Joker / "tüm izinler" | Yok. Token izinleri rol satırlarından okunur | `PlatformLoginCommandHandler.cs@bbcf42ba2:135-139`; `LoginCommandHandler.cs@bbcf42ba2:248`; `git grep '"\*"'` Auth `src` → 0 |
| Platform kapsamı | Anahtarlar `Tenant` kapsamlıdır; platform-admin değildir | `Permission.cs@bbcf42ba2:63`; `DefaultRolePermissionTemplate.cs@bbcf42ba2:44-45` |
| HCM uç denetimi | SuperAdmin kısayolu yok; yalnız tam claim | `HcmService…/PermissionAuthorizationHandler.cs@bbcf42ba2:12-30` |

Sonuç: liste girdikten sonra SuperAdmin üç anahtarı **yalnız açık atamayla** alır. Tablo rev 1.1'de bir rolün `rolePermissions`'ına yazan
bütün üretim satırlarıyla tamamlandı (F-7). Ölçüm: `git grep -n -E "RolePermission\.(SystemGrant|ModuleGrant|ManualGrant)\(|new RolePermission\("`
Auth `src` @bbcf42ba2 → 25 satır; her biri tablodaki bir satıra düşer. Kapatılan tek gerçek açık varsayılan şablonun
SuperAdmin dalıdır (ve gelecekteki Ö-9 sonrası tam katalog / hak eşitlemesi yolları). Bilinen sonuç: geliştirme ortamının
SuperAdmin hesabı da MOD-0251 ekranlarını ancak elle verilen izinle görür (Procurement'taki gibi bir SuperAdmin kısayolu HCM'de
yoktur; FU33'ün Follow-up'ındaki sorun burada yoktur).

**Kapsam taban dosyası (`permission-scope-baseline.csv`) gerekli mi?** Ölçüldü (kod okuma): **gerekli.** Dosyayı okuyan test
`Authorization/PermissionScopePreservationTests.cs`. `Baseline_covers_every_seeded_permission_and_nothing_else` (`@bbcf42ba2:51-69`)
üretim tohum kataloğundaki her anahtarı dosyada arar; eksik anahtar "seeded but not in baseline" ile kırmızıdır. Dosya başlığı da yeni
anahtarın kapsamının yazılarak eklenmesini ister (CSV `:1-15`). Test koşulmadı; kesin kanıt DL-1 işçisinin ilk adımıdır (AC-9).

**Yerelleştirme ölçümü (izin adları resx'ten mi?).** Rol izinleri ekranı saklı `DisplayName`'i değil anahtarı okur: satır adı, fiil ve
kapsam işareti köprüden gelir, köprüde olmayan fiil İngilizce sözcüklere çevrilir (`perm-label.js@bbcf42ba2:26-28`, `:170-173`,
`:262-293`). `cancel-any-draft` ve `link-account` köprüde yoktur (`_IndexL10n.cshtml@bbcf42ba2:167-302`'de yalnız `cancel` `:200` ve
`link` `:260`), yani Türkçe ekranda "Cancel Any Draft" ve "Link Account" çıkardı. Daha önemlisi Vitest
`role-assignments-label-ledger.test.js` tohum kataloğunu `DataSeeder.cs`'ten okur (`@bbcf42ba2:122-132`) ve "the catalog's verbs are all
said today: the ledger carries no verb" (`:359-363`) her fiilin yedi dilde söylenmesini ister; defter fiil satırı taşıyamaz (defter
başlığı `Tavan: fiil 0`, `role-permission-label-ledger.md@bbcf42ba2:5`). `web-js-tests` iş akışı her PR'da koşar (`.github/workflows/web-js-tests.yml@bbcf42ba2:10-15`)
ve dosya başlığına göre main'de zorunlu denetimdir (`:6-7`). Bu yüzden yerelleştirme tohum satırlarıyla **aynı dilimde** gelir; ayrı
dilim main'i kırmızı bırakırdı. `read-tenant-wide` yeni metin istemez (Authorization Convention).

**Neden tek dilim.** Liste, katalog satırı, kapsam tabanı ve fiil etiketi aynı testlere bağlıdır: katalog satırı CSV'siz Auth takımını,
fiilsiz Vitest'i kırmızı yapar; liste katalogdan sonra gelirse ara sürümde şablon SuperAdmin'e verirdi. Hepsi DL-1'dedir.

**Keşif bulguları (DCP-002, `DISCOVERY.txt`, iki bulgu).**
1. `MOD-0018-FU33-procurement-approval-role-explicit-grants.md` (paket bulgusu, `:28`). **Karar: mükerrer değil, sıra bağı.** Aynı açık-atama
   desenidir ama başka anahtarlar (`procurement.*`) ve başka kaynak (MOD-0141 / MOD-0145). Ortak dosyalar `ExplicitGrantOnlyPermissions.cs`,
   `AccountKindTests.cs`, `SupplierPortalExplicitGrantPermissionTests.cs:65`. Sıra (rev 1.3): FU36 önce, FU33 sonra (Dependencies, K-2 (b)); sayı kuralı AC-11.
2. `docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv` Q241 (görev bulgusu, `:30`): MOD-0183 gateway rotaları ve izin anahtarları
   erişilebilirliği, durumu "NOT RUN". **Karar: ilgisiz.** Başka modül (sevkiyat izleme), başka anahtarlar; eşleşme yalnız "permission keys"
   sözcüklerindendir. İşlem yok.

**Kaynak paketteki satır kayması (bilgi).** MOD-0251 sürüm 9 var olan 14 anahtarı `DataSeeder.cs:34-57` (`:247`) ve `:34-50` (`:565`)
diye anar; main `bbcf42ba2`'de listeler `:33-49` ve `:51-56`, katalog satırları `:650-663`'tedir. İçerik aynıdır.

**Ö-3 / Ö-7 ve "aynı dosyalar".** Defter Ö-3 ve Ö-6'nın Ö-7 ile kimlik servisinin aynı dosyalarına dokunduğunu söyler (`:233-234`). Ö-6'nın
(bu paketin) dosyaları ölçüldü: Repo Scope. Ö-3 ve Ö-7'nin paketi ya da dalı yok ("Bitiş günü, dalı ve sözleşme cevabı henüz yok", `:234`),
bu yüzden ortak dosya listesi ölçülemedi. Ö-7'nin Çalışan rolü bir sistem rolüyse `DataSeeder.cs` ve rol testlerine dokunması olası
(çıkarım). K-1.

**Plan hizalaması.** Plan satırı verilmedi: dilim `plan kimliği yok` / `plan satırı yok`. Bağlam: dört modül çalışma defteri
(`four-modules-2027-01-10-work-ledger.md@bbcf42ba2`), MOD-0251 hedefi 2027-01-10 (`MOD-0251…md@e261e547c:14`). Paket yeni plan MVP'si ya
da yetenek kimliği getirmez; MOD-0251 Ö-6'nın Auth karşılığıdır.

**Tahmin.** MOD-0251 Ö-6 satırı 1–2 saat der (`:247`). Bu paket ona gerçek Mongo testi ve yerelleştirme ekler; yeni tahmin yazılmadı.

## Follow-up Items

- **FU33 sahibine bilgi (aynı Auth sahibi).** FU33 rev 1.1 metni `Keys.Count` için 15 → 17 der (`MOD-0018-FU33…md@771d9f227:104`, `:239`,
  AC-1 (iii) `:443`); main bugün 17'dir (MOD-0149-FU02 iki anahtar ekledi). Sahip FU36'yı FU33'ün önüne aldı (K-2 (b), 2026-12-26,
  `work-ledger.md@ce96210da:778`): FU33 DL-1 başlamadan sayı satırları dar revizyonla "taban + 2" kuralına geçmeli (FU36 main'e girdikten
  sonra 20 → 22) ve ortak dosyalarda FU36 metniyle birleşmeli.
- **MOD-0149-FU03 sahibine bilgi (XMC-001, yalnız bilgi).** FU03 `DataSeeder.cs`'e dört katalog satırı yazar (`@f0e2f6fbb:393`) ama paket
  metninde `permission-scope-baseline.csv` ve rol ekranı fiilleri yok (`grep` → 0). Aynı iki test onu da kırmızı yapar.
- **Ö-9 (HCM manifesti) sahibine bilgi.** Manifest üç anahtardan birini bildirecekse önce her ortamda FU36'lı Auth (Runtime Constraints);
  modül etiketinin `mod0251` ↔ `hcm-employee-master` oynaması `view` / `create_draft` için bugün de var.
- **MOD-0251 sahibine bilgi.** Anahtar adları sürüm 9 tablosundan alındı (`:577-579`) ve dal düzeyinde onaylı sürüm 8'le aynıdır
  (`@ac6c96423:571-573`). Main'e giren onaylı sürüm farklı yazarsa önce bu paket revizyonu (K-6). Kaynak satır kayması (Implementation Notes).
- **Canlıda kiracı rollerine izin verme** (K-7): hangi kiracıda, kimin rolüne, kim verir. Paketin dışındadır.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, kabul edilmiş); `auth-gunlugu` ve `auth-rbac-gunlugu` `aday`
(`tests/architecture/audit-ledger/Diten.AuthService.md@bbcf42ba2:12-14`). Rol izni olayları `IRbacAuditRecorder` ile yazılır.

**Bu paket yeni yazma komutu eklemez ve var olan bir yazma komutunu değiştirmez.**
- Liste değişikliği ve katalog satırları kendileri denetim kaydı üretmez; tohumun katalog eklemesi bugün de denetimsizdir (var olan 14
  mod0251 satırıyla aynı). Bu bir komut değildir, sistem açılışıdır.
- Üç anahtarın açık ataması var olan `AssignPermissionCommand` yoludur; o yol `role_permission_granted` yazar
  (`AssignPermissionCommandHandler.cs@bbcf42ba2:94-95`; `RoleAuditEvents.cs@bbcf42ba2:21`). Kayıt rol adını, izin kimliğini ve izin
  anahtarını taşır. Bu yolun izi `aday`dır; bu paket yeni borç eklemez, var olanı da kapatmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, çalışan verisi. Açık atama satırı yalnız kimlikleri, rol adını ve izin anahtarını taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — üç anahtar (`mod0251.employee.read-tenant-wide`, `.cancel-any-draft`, `.link-account`) `ExplicitGrantOnlyPermissions`'a gerekçeli `const` ile ve Auth tohum kataloğuna (`Tenant`, `mod0251`); tohumun Admin / Viewer listelerine girmez ve tohum atama yöntemi `Keys`'i süzer; hiçbir hazır role kendiliğinden gitmez, yalnız açık atamayla; kapsam taban dosyası üç satır; rol izinleri ekranında iki fiil 7 dilde; AC-1…AC-15 | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin tek ve çekirdek dilimidir (Implementation Notes "Neden tek dilim"). Kanıt seviyesi E4: kalıcılık (gerçek Mongo tohum),
RBAC / kiracı, denetim ve hata yolları; ayrıca ortam başına dağıtım sırası ve salt okunur ölçüm (AC-15). Paket tek «onayla» sözü ve tek
CT-APR-01 satırıyla onaylanır. İş notu `Kapsanan dilim: DL-1` satırı taşır. Dilimin engelleri "Açık kararlar" ilk tablosundadır.

## Açık kararlar

**Dilim kapısı:**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (AC-14); sıra: FU36 DL-1 önce (K-2 (b), K-1 (a), K-3 (a); sahip kararı 2026-12-26, `work-ledger.md@ce96210da:778`; kapandı); K-6 kapandı (a), 2026-12-29; K-4 ve beş dil metni (AC-10). Dağıtım kapısı: Ö-9 manifest sürümünden önce, her ortamda (AC-15) |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | Ö-7 (hesap–kişi bağı ve Çalışan rolü, başka ekip üyesine devredildi) ile sıra. Defter: "Kimlik servisinin aynı dosyalarına dokunan Ö-3 ve Ö-6 onunla aynı anda yazılmaz; sıra onunla kararlaştırılır" (`work-ledger.md@bbcf42ba2:233-234`) | (a) FU36 önce, Ö-7 sonra · (b) Ö-7 önce · (c) aynı anda, ortak dosya listesi önceden yazılarak | **(a):** FU36 küçüktür, yalnız ekleme yapar, MOD-0251 DL-2 / DL-3 / DL-8'in önündedir; Ö-7'nin dosyaları, dalı ve bitiş günü bilinmiyor (`:234`). Kararı sahip verdi (soru Ö-7'yi adıyla anar); Ö-7 sonra gelir ve ortak dosya olursa metni birleştirir | **Karar (2026-12-26): (a) FU36 önce, Ö-7 sonra.** MOD-0018 sahibi: "Çalışan'ın izinlerini ekleyen işin (MOD-0018-FU36), sıradaki öbür yetki işlerinin (FU32, FU33, Ö-7) ve CRM öneri işinin (MOD-0149-FU03) önüne alınmasını onaylıyor musunuz?" — "Okey, yapılsın o zaman. Tamam."; kaynak: CT · 4Modul sohbeti, CT · Destek aktarımı; kayıt `work-ledger.md@ce96210da:778`. Yalnız sıra kararıdır; sürüm onayı, push, kod, merge ya da canlı izni değildir | Hiçbiri (kapandı; önceden DL-1) |
| K-2 | FU33 DL-1 ve FU32 DL-1 ile sıra. Rev 1.1–1.2 varsayılanı "FU36 DL-1 ikisi main'e girdikten sonra başlar" (AC-11 19 → 22) idi; soru, sahibin bu sırayı değiştirmek isteyip istemediğiydi | (a) Bekler (rev 1.1–1.2 varsayılanı) · (b) Beklemez: **yalnız sahibin sırayı değiştiren açık kararıyla** geçerlidir; o zaman AC-11 17 → 20 olur ve bu sayı K-2 kararının kaydına bağlanır, FU33 sonra "taban + 2" ile yazar | **(a) Bekler.** İstenen sıra budur; FU33 rev 1.1 ve FU32 rev 5.2 main'de, ikisinin onay satırı bu dalda (`approvals.tsv@1779fa85d:180`, `:177`). (b) yalnız MOD-0251 hedefi (2027-01-10) bunu zorlarsa sahibe sorulur (rev 1.1 önerisi; sahip (b)'yi seçti) | **Karar (2026-12-26): (b) Beklemez, FU36 DL-1 önce.** MOD-0018 sahibi: "Çalışan'ın izinlerini ekleyen işin (MOD-0018-FU36), sıradaki öbür yetki işlerinin (FU32, FU33, Ö-7) ve CRM öneri işinin (MOD-0149-FU03) önüne alınmasını onaylıyor musunuz?" — "Okey, yapılsın o zaman. Tamam."; kaynak: CT · 4Modul sohbeti, CT · Destek aktarımı; kayıt `work-ledger.md@ce96210da:778`. Yalnız sıra kararıdır; sürüm onayı, push, kod, merge ya da canlı izni değildir. Gerekçe: Çalışan'ın 6 Ocak canlı hedefi (`work-ledger.md@ce96210da:766`). AC-11 17 → 20, 17 bu kayda bağlı; FU33 ve FU32 sonra gelir, FU33 "taban + 2" yazar | Hiçbiri (kapandı; önceden DL-1) |
| K-3 | MOD-0149-FU03 ile sıra (aynı `DataSeeder.cs` katalog bloğu; defter "sıra FU06, sonra bu iş… Sahibin kararı bekleniyor", `work-ledger.md@bbcf42ba2:374`) | (a) FU36 önce · (b) FU03 önce | **(a):** FU03 zaten FU06'yı bekliyor; FU36 bağımsız ve küçük. Çakışma yalnız metin birleşmesidir (farklı satırlar) | **Karar (2026-12-26): (a) FU36 önce.** MOD-0018 sahibi: "Çalışan'ın izinlerini ekleyen işin (MOD-0018-FU36), sıradaki öbür yetki işlerinin (FU32, FU33, Ö-7) ve CRM öneri işinin (MOD-0149-FU03) önüne alınmasını onaylıyor musunuz?" — "Okey, yapılsın o zaman. Tamam."; kaynak: CT · 4Modul sohbeti, CT · Destek aktarımı; kayıt `work-ledger.md@ce96210da:778`. Yalnız sıra kararıdır; sürüm onayı, push, kod, merge ya da canlı izni değildir. Sonra gelen FU03 metni birleştirir | Hiçbiri (kapandı; önceden DL-1) |
| K-4 | Beş dilin (fr, es, zh, ar, ru) fiil metni nasıl bağlanır | (a) DL-1 içinde l10n-agent yazar; en ve tr bu paketten; Vitest "İngilizce kopya değil" ve "yedi dil" denetler · (b) metin önce bu pakete revizyonla girer (FU33 F-4 yolu) | **(a):** FU33'te revizyon yolunun nedeni, korumanın değerleri onaylı paketten okumasıydı; burada koruma değeri paketten okumaz, varlık ve İngilizce-olmamayı ölçer | MOD-0018 sahibi | DL-1 (AC-10) |
| K-5 | Kayıt satırı `MOD-0018-FU36` (registry) | (a) satır açılır (FU32 `module-id-registry.md:96` biçimi, durum `draft`), ayrı commit · (b) şimdilik açılmaz | **(a)**, bu paketin onayından bağımsız; kimlik ön kontrolü satırsız da geçer | MOD-0018 sahibi; yazan CT · Auth | Hiçbiri (kod) |
| K-6 | Kaynak MOD-0251'in onayı main'de değil. **Geçerli sürüm (rev 1.4): sürüm 11** (`afd1d60ed`, sha256 `4c30a8188a2066183c383e81fb47a1f333411d82899f7ed3eeec3c43ab8e62f6`): sahip onayladı (2026-12-29, `work-ledger.md@d248b48a2:1144-1145`), onay satırı main'de değil. Üç anahtar adı, sayısı ve "yalnız elle verilir" kuralı sürüm 11'de aynı: Çalışan kulesi beyanı (2026-12-29, CT · 4Modul aktarımı) ve bu yazarın ölçümü (`@afd1d60ed:348`, `:352`, `:739-741`, `:1091`; koşul `:282`, `:1093`). Tarihçe: sürüm 10 (`00c4eef0915b5fc48bb936e5f23aa1b37ba7ec0435283372d609688b850773ba`) rev 1.3'te geçerli sürümdü, dosyası bu makinede bulunamadı (`work-ledger.md@ce96210da:573`, `:580`, `:767`); sürüm 11 taslağını kule ölçmüştü (`3f955bfe1`, "son özet değil"; `work-ledger.md@d248b48a2:1137`); sürüm 8 (`200ee8f0`) dal düzeyinde onaylı (`approvals.tsv@ac6c96423:177`, yalnız `feature/hcm/mod-0251-dl1-r2`); sürüm 9 (`3eea05de`) onaysız | (a) FU36 kodu A-4 ve defter `:283` sözüyle başlar; main'e giren onaylı sürüm anahtar adını, sayısını ya da "yalnız açık atama" kuralını değiştirirse önce FU36 revizyonu · (b) FU36 kodu MOD-0251 onay satırının main'e girmesini bekler | **(a):** anahtar adı, sayısı ve yalnız açık atama kuralı sürüm 8 ve sürüm 9'da aynıdır (`@ac6c96423:571-573`, `:580-584`, `:1042`; `@e261e547c:577-579`, `:582-594`, `:1073`) ve sürüm 11'de aynıdır (`@afd1d60ed:352`, `:739-741`). Açık kalan (K-6'yı engellemez): sürüm 11'in ikinci onayı ve main'e girmesi | **Karar (2026-12-29): (a) FU36 kodu MOD-0251 onayını beklemeden başlar.** MOD-0018 sahibi: "Üç anahtar adı sürüm 11'de aynı; FU36 kodu MOD-0251 onayını beklemeden başlasın."; kaynak: sahibin ikinci onaylayana gönderdiği metin, CT · 4Modul aktarımı; kayıt `work-ledger.md@d248b48a2:1144` yalnız sözün ikinci onaylayana gittiğini kaydeder, metni aynen değil (`:1137`: söz "yalnız FU36 DL-1 kodu" sınırıyla hazırlandı). Sınır: yalnız FU36 DL-1 kodu; birleştirme ve canlı ayrıca sorulur; MOD-0251'de anahtar adı, sayısı ya da "yalnız elle verilir" kuralı değişirse önce FU36 paketi düzeltilir. Yalnız K-6 kararıdır; sürüm onayı değildir (FU36 ya da MOD-0251), onay kapısının öteki maddeleri sürer. Tarihçe: sahip 2026-12-26'da sürüm 10 için de (a)'yı seçmişti (`work-ledger.md@d248b48a2:796`) | Hiçbiri (kapandı; önceden DL-1) |
| K-7 | Canlıda kiracı rollerine üç iznin elle verilmesi | Kim, hangi kiracıda, ne zaman | Paket dışıdır; MOD-0251'in "Kullanıma alma notu" (`@e261e547c:601-602`) ile birlikte ayrı sahip izniyle | **TBD** | Hiçbiri (kod); canlı kullanım |

**CT varsayımları («onayla» ile kesinleşir):**

- V-1: `const` adları `EmployeeReadTenantWide`, `EmployeeCancelAnyDraft`, `EmployeeLinkAccount` ve gerekçe yorumlarının özü.
- V-2: tohum satırlarının İngilizce `DisplayName` / `Description` metni ve yeri (`:661`'den sonra).
- V-3: fiil etiketlerinin en ve tr metni ("Cancel Any Draft" / "Herhangi Bir Taslağı İptal Et", "Link Account" / "Hesap Bağla").

## Ölçülemeyenler

- **Test koşusu yok.** Kapsam tabanının ve yerelleştirmenin gerekliliği kod okumasıyla ölçüldü; kırmızı-önce kanıtı DL-1 işçisinin ilk
  adımıdır (AC-9, AC-10). AC-8'in ön koşulu (ilk tohumdan sonra iki kiracıda da başka bir adımın rol kümesini değiştirmemesi) koşulmadan ölçülemedi;
  kodda ölçülen yazıcılar Implementation Notes tablosundadır.
- **Ö-3 ve Ö-7'nin dosya listesi ve takvimi:** paket ve dal yok (`work-ledger.md@bbcf42ba2:234`).
- **Başka dallarda `ExplicitGrantOnlyPermissions`'a anahtar ekleyen iş:** yalnız FU33, FU32 ve MOD-0149-FU03 paket metinleri okundu; öteki
  dallar taranmadı. AC-11'in "başka N ölçülürse dur" kuralı bunu kapatır.
- **Ortamların bugünkü kataloğu ve rolleri** (dev, test, canlı): üç anahtar bugün bir ortamda var mı (beklenmez: hiçbir manifest
  bildirmiyor, tohumda yok — çıkarım). AC-15 (ii) ölçer.
- **HCM'nin `read-tenant-wide` denetimini MOD-0251'in yazdığı gibi kurup kurmayacağı:** kod main'de yok (`git grep` → 0); MOD-0251'in işidir.
- **Beş dilin metni** (K-4).
- **MOD-0251 sürüm 10 metni ve sürüm 11 taslakları (rev 1.4):** geçerli sürüm 11 (`4c30a818`) bu makinede `afd1d60ed`'de ölçüldü
  ("Kapsamın dayanağı"; kule beyanıyla aynı). Ölçülemeyen yalnız tarihçedir: sha256 `00c4eef0915b…` (sürüm 10) taşıyan dosya bu makinedeki
  hiçbir dalda yok (MOD-0251 dosyasına dokunan 26 commit'in yalnız `afd1d60ed` sürüm 11 ile eşleşir); sürüm 11 taslakları `8cbc277b7` ve
  `3f955bfe1` burada git nesnesi değildir. Sürüm 10 için dayanak Destek beyanı "adlar aynı" idi (`work-ledger.md@ce96210da:767`). K-6 (a).
- **CI'nin `[Trait("Category", "Mongo")]` testlerini Auth PR'ında süzüp süzmediği:** `service-tests.yml`'de süzgeç satırı görülmedi
  (`:71` Auth projesi satırı), iş akışının tamamı okunmadı.
