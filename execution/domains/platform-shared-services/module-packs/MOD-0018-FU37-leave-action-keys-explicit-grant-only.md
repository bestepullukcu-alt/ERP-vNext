---
id: MOD-0018-FU37
name: Leave Action Keys Explicit-Grant Only
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: feature/pss/mod-0018-fu37-leave-explicit-grant
started: 2026-12-28
target: "2026-12-31 — sıra (K-4): FU36 DL-1 main'e girer, FU37 DL-1 hemen arkasından; FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer (CT · Destek ve CT · 4Modul kararı; tetik kanıtı mod0018-fu37-fallback-order-trigger.md). Dağıtım kapısı DK-1: her ortamda PR 586'lı Platform'dan ÖNCE"
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0280-FU02]
risk: "HIGH — yetki: beş İzin işlem anahtarı otomatik verme yollarının dışına alınır; biri (leave.types.manage) main'deki Platform manifestinde ve [HasPermission] ucunda bugün var ve dağıtılırsa kiracı Admin'ine kendiliğinden gider; dağıtım sırası bozulursa verilen satır kendiliğinden silinmez"
---

# MOD-0018-FU37 — Leave Action Keys Explicit-Grant Only

> **Sürüm: rev 1.1 (2026-12-28; rev 0.1 `daaa57e8…`, rev 0.2 `a4170a3f…`, rev 0.3 `6fe11a76…`, rev 1.0 `26ade817…`). ONAY YOK, KOD İZNİ YOK.**
> Künye `ready-for-dev` yazıldı, çünkü onay aracı `status: draft` künyeli sürüme yazılan onay satırının kodu yetkilendirmediğini söyler
> (S-49, `DRAFT_WARNING`, `scripts/pack_approval.py`); bu onaya hazırlıktır, onay değildir. Onaydan sonra künye değişirse sha256 değişir ve
> onay düşer. Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. MOD-0018 sahibinin bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (yüksek risk: yetki; **paketi yazmamış** `high: evet` onaylayıcı, K-6);
> 4. "Açık kararlar" dilim kapısı.
> Dağıtım ayrıca DK-1 kapısını ister (DL-1 kabulünden ayrı).
>
> **Rev 1.1 revizyon notu.** Rev 1.0'ın (`26ade817…`) dar bağımsız kontrolü **KOŞULLU** verdi (CT aktarımı, 2026-12-28); CT kararlarıyla:
>
> | Bulgu | Nerede kapandı |
> |---|---|
> | F-11 taban ölçümü notu | Rev 1.0 notu düzeltildi: S-2…S-9 → 1; S-1 çapası işçi tarafından ekleme sonrası ölçülür (S-1'in çapası yeni `Keys` satırıdır, `102615700`'de yoktur) |
> | F-12 (ORTA) tetik dosyası sıradan ek kayıtla aynı adı taşıyordu | Tetik kanıtı ayrı adlı dosya: `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md`; `…-02` ve sonrası yalnız sıradan ek kayıtlar içindir. Tetik işlemiş sayılması için dosya VAR olmalı VE içinde ölçüm bulunmalı: 29 Aralık akşamı itibarıyla tarih-saat, origin/main commit'i ve origin/main'deki `approvals.tsv`'de FU36 paket yolunun onay satırının yokluğunu gösteren komut ve çıktısı. Target, Dependencies, AC-6, AC-11, Implementation Notes, Follow-up, K-4; karar kaydı "Yedek sıra tetiği" |
> | F-13 kararların hangi sürüme verildiği | Karar kaydı: "kararlar FU37 açıklamasına verildi (sürümden bağımsız); A-4 rev 0.3'e karşı" |
> | F-14 A-4'ün kaynağı | Açıkça aktarım: aktaran CT · 4Modul, 2026-12-28 ('Sahibe iş bölümü bu şekilde sunuldu, kabul etti'); defter maddesi ölçülmedi. Karar kaydı "İB" satırı; paket A-4 satırı |
> | F-15 yedek sıra koşulunun tek tanımı | Paket ve karar kaydında aynı cümle: "FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer". Target, Dependencies, AC-6, K-4; karar kaydı "S" satırı ve "Yedek sıra tetiği" |
>
> `pack_readiness`'in tetik dosyasına verdiği iki koşullu atıf uyarısı bilinçli kabul edilir: dosya ancak koşul gerçekleşirse yazılır.
> **Tetik dosyasının yokluğu = tetik işlemedi.**
>
> **Rev 1.0 revizyon notu (tarihçe; F-8 satırının son hali yukarıdaki rev 1.1 tablosundadır).** Rev 0.3'ün (`6fe11a76…`) dar bağımsız kontrolü **UYGUN** verdi (CT aktarımı, 2026-12-28); kalan üç DÜŞÜK
> bulgu ve bir açık nokta bu sürümde kapandı:
>
> | Kalan | Nerede kapandı |
> |---|---|
> | F-1 (DÜŞÜK) karar kaydı paketle birlikte değildi | Karar kaydı artık bu dalda (`docs/pss/mod-0018-fu37-pack-01`): `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md`. Paket kaydın yolunu verir: Dayanak, Dependencies, AC-11, "Açık kararlar", Implementation Notes "Karar kaydı" |
> | F-8 (DÜŞÜK) yedek sıra tetiği kodu yazan tarafın okuyamayacağı bir yerdeydi | Tetik karar kaydının "Yedek sıra tetiği" bölümündedir. Tetik işlediğinde CT · 4Modul bu kayda değil, ayrı bir dosyaya yazar (rev 1.1, F-12: `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md`). Paket o dosyayı tetik kanıtı olarak tanımlar; dört modül defteri ikincildir. Dependencies, AC-6, AC-11, Follow-up |
> | F-10 (DÜŞÜK) AC-9 ölçümü büyük-küçük harfe duyarlıydı ve önerilen metin ölçülen ifadeyle birebir değildi | AC-9 sayımı `grep -ci -F` (büyük-küçük harf duyarsız); Implementation Notes'taki önerilen madde metni ölçülen yedi ifadeyi birebir taşır (`otomatik silme yok` küçük harfle) |
> | A-4 kod PR'ını kim onaylar | **Kapandı:** kod PR'ını sahip onaylar; sunuluş biçimiyle kabul edildi (aktarım, F-14); birleştirme ayrı söz ister (karar kaydı, "İB" satırı) |
>
> Ayrıca: DCP-002 ön kontrolü ve keşif origin/main `102615700` tabanlı çalışma ağacında yeniden koştu (F-6), keşif raporu bu dalda;
> `MOD-0018-FU37` kimlik satırı bu dalda eklendi (K-5); K-6'daki hesap adı kaldırıldı (yalnız rol: K2, K3). Taban satırları `102615700`'de
> yeniden ölçüldü, değişmedi (S-2…S-9 çapaları `grep -c -x -F` → 1; S-1 çapası işçi tarafından ekleme sonrası ölçülür (F-11); `RoleRepository.cs` kiracı satırı 5, sayı testleri 17,
> `post-deploy-steps.md` `:324` / `:354`).
>
> **Rev 0.3 revizyon notu (tarihçe; F-1, F-8 ve F-10 satırlarının son hali yukarıdaki rev 1.0 tablosundadır).** Bağımsız inceleme rev 0.2
> (`a4170a3f`) için KOŞULLU verdi; CT kararlarıyla on bulgu işlendi:
>
> | Bulgu | Nerede kapandı |
> |---|---|
> | F-1 (ORTA) kararın kaynağı | (a) birincil kaynak karar kaydı `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md` (paket PR'ında): Dayanak, Kararlar tablosu başlığı, AC-11, Implementation Notes "Karar kaydı"; defter ve `4003ab53` ikincil. (b) Beş anahtarın adları defter 675'e (`:991`) bağlandı; 669'un (`:985`) adları saymadığı yazıldı. (c) K-4: "sahip sırayı kabul etti" kaldırıldı; sıra CT · Destek ve CT · 4Modul kararı (673, `:989`), `4003ab53` iş bölümünü kapsar |
> | F-2 (ORTA) dağıtım | Eski AC-10 DL-1 kabulünden ayrıldı → "Dağıtım kapısı" DK-1; ortamlar adıyla (paylaşılan dev, staging, canlı; geliştirici makineleri hariç); sıra bozulmuşsa dağıtım durur, satırlar sayılır ve raporlanır, temizlik ayrı sahip kararı; "izin bekleniyor" kabul değildir. AC-10 numarası boş bırakıldı |
> | F-3 (ORTA) sabotaj boşlukları | AC-5 (ii) için S-8 (`:76` koşulu); AC-12 (i) için S-9 (`RolePermission.cs`'e geçici alan); kırmızı testler adıyla |
> | F-4 ölçülmeyen üç madde | "Ölçülemeyenler"den çıktı, ölçüldü: `ModulePermissionResolver.cs:57-67`, `:93-103` (AC-4); `GlobalEntityBase.cs:5-15`, `EntityBase.cs:8` (Entity Fields, AC-12); `PlatformPermissionAutoRegistrationWorker.cs:56`, `:81` (Runtime tablosunda ikinci katalog yolu) |
> | F-5 atıf düzeltmeleri | `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` tam yol; `:38-40` artık "WorkReport anahtarının yorumu" (sınıf açıklaması `:3-7`); Repo Scope "Gerileme tanıkları" listesi AC-7 ile aynı |
> | F-6 keşif tabanı | DCP-002 notu: ön kontrol ve keşif paket PR günü origin/main tabanlı ağaçta yeniden koşulur; taban sha rapora yazılır |
> | F-7 aynı listeye yazan başka işler | Dependencies: MOD-0360-FU02 DL-4 (iki `auth.user-sessions.*`) ve MOD-0156-FU05 (`:578`, iki anahtar) satırları; AC-6 "taban + 5, başka değerde dur" kalır |
> | F-8 yedek sıra tetiği | Dependencies, AC-6, AC-11: tetik, CT · 4Modul'ün dört modül defterine yazdığı maddedir; teslim kaydı ona atıf verir |
> | F-9 dal, hedef, kod PR onayı | Künye `branch`, `target`; Açık kararlar A-4 (kod PR'ını kim onaylar / birleştirir; sahip kararı gerekir) |
> | F-10 AC-9 ölçümü | AC-9: madde başlığı ile sonraki başlık arası; beş anahtar, `102615700`, "otomatik silme yok" sayılır |
>
> **Dayanak.**
> - **Birincil kaynak (F-1):** karar kaydı `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md` — **bu dalda**
>   (`docs/pss/mod-0018-fu37-pack-01`), paket PR'ıyla main'e girer. K-1, iş bölümü (A-4 kapanışı dahil), sıra, yedek sıra tetiği, K-3 ve
>   CT kararları K-2, K-5, K-7'yi taşır. Kayıt main'e girmeden kod kapısı açılmaz (AC-11).
> - **İkincil kaynaklar:** çalışma defteri `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md@ce2307c12` (dal `chore/ct/mg-ct-03`,
>   yerel; main'de yok; sha256 `e2023ee331bd7da0be3dcf1fa5298a0363f5edd7b911c5c5e4cd579d656d19d1`):
>   - 488 (`:804`, Destek'in kod okuması): yayın sırası kuralı, ayrı MOD-0018 alt paketi;
>   - 489 (`:805`): numara `MOD-0018-FU37`; kod PR'ı `post-deploy-steps.md`'ye "Sıra" satırı ekler;
>   - 669 (`:985`): ikinci onaylayanın 28 Aralık «yayın sırası: tamam» yanıtı — "PR 586'yı içeren Platform, MOD-0018-FU37'li Auth
>     sürümünden önce hiçbir ortama kurulmaz". **Bu madde beş anahtarı adıyla saymaz;**
>   - 673 (`:989`): sıra (CT · Destek ve CT · 4Modul): FU36 önce, FU37 hemen arkasından, yedek kural;
>   - 674 (`:990`): sahibin 28 Aralık sözü «Dördünü de kabul» (`4003ab53`, aktaran CT · 4Modul): iş bölümü — kodu ikinci onaylayanın
>     tarafı yazar, paketi Destek yazar. Paket onayı, birleştirme ya da canlı izni değildir;
>   - 675 (`:991`): "İzin'in beş işlem yetkisi yalnız elle verilir (karar)" — **beş anahtar adıyla burada sayılır**; ikinci onaylayanın
>     26 Aralık kabulü ve 28 Aralık "tamam"ı, sahibin FU37'yi bu açıklamayla kabulü anılır. İkinci onaylayanın 26 Aralık kabulünün sonucu:
>     beş anahtar yalnız elle verilir ve kiracıdaki bütün şirketleri kapsar (metin bu pakete alınmadı).
> - **İzin paketiyle çelişki (izleme notu, paket değiştirilmez).** `MOD-0280-FU02…md@102615700` (sha256 `3f9a2275…`, rev 16) `:842`
>   "All other keys are given by the tenant's administrator or the module entitlement" der; İzin tarafının sonraki sürümünde düzeltilir
>   (`:991`). `:836` (K-İ20) zaten "An HR key covers every company of the tenant and is given explicitly" der.
> - Örnek paket: MOD-0018-FU36 rev 1.3, `…/MOD-0018-FU36-employee-explicit-grant-permission-keys.md@6f644f274`, sha256
>   `82a605e51f48bbb49ba6c87a4697f7be60c9401425e56ef5171322e86e6ab0cb` (yalnız yerel `chore/auth/mod0018-fu36-approval` dalında; uzak dalın
>   ucunda rev 1.2 `d683b623…`). FU36 metni bu paketle değişmez.
>
> **DCP-002 kimlik notu (rev 1.0, F-6).** 2026-12-28, bu dalın çalışma ağacında, HEAD = origin/main
> `1026157004882dc4d0260bae653951d559497a7b`, kimlik satırı eklenmeden **önce**:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU37 --name "Leave Action Keys Explicit-Grant Only" --parent MOD-0018`
> → `OK  MOD-0018-FU37: proven against Blueprint/registry.` (çıkış 0). Aynı ağaçta `--discover "Leave Action Keys Explicit-Grant Only"` →
> çıkış 3; rapor `docs/records/audits/2026-12/mod-0018-fu37/DISCOVERY.txt` (1264 satır, sha256
> `6696b73c8b84eb00bb6ab1e37f78035eb0093ac5a33c32f8894714b41efb28f0`, rapor-sha256
> `7ef3d9f53a12b74d0d5ae360d1036202c3e71e82872795bd5b0ed3542d907125`; özet: registry 1, paket 2, görev 6; mükerrer iş yok; sınıflandırma
> Implementation Notes "Keşif bulguları"). `module-id-registry.md@102615700`'de `MOD-0018-FU37` → 0 satır; satır bu dalda eklendi (K-5).
> Önceki taslak ölçümü (yerel main `976db2ea3`, rapor-sha256 `4d3e5250…`) yerini bu koşuya bıraktı.
>
> **Golden Reference kararı.** İkisi de değil: yeni sayfa, form, liste, rota yok. `shell: none`, `golden_reference: none`,
> `form_field_count: 0` bilinçlidir (FU36 deseni); `data_mode` yazılmadı, liste ekranı yok.
>
> **Ölçüm tabanı.** Kod atıfları `git show origin/main:<yol>` ile origin/main `1026157004882dc4d0260bae653951d559497a7b` (`102615700`, PR
> 586 birleşmesi) üzerinden numaralı okumayla ölçüldü; biçim `dosya@102615700:satır`. Test, derleme, `mongod` koşulmadı (ağır koşu
> yasak); test gerektiren her madde DL-1 işçisinin adımıdır. Ölçülemeyenler en sondadır.

## Module Summary

Beş İzin (MOD-0280-FU02) işlem anahtarı Auth'un "yalnız açık atamayla verilir" listesine (`ExplicitGrantOnlyPermissions`) girer. Adlar
İzin paketindeki adlarla sabitlenir (K-7) ve defter 675'teki (`:991`) adlarla aynıdır:

| Anahtar | İzin'de ne açar (`MOD-0280-FU02…md@102615700`) | Bugün kodda | `const` adı (V-1, öneri) |
|---|---|---|---|
| `leave.types.manage` | İzin türü kataloğu, pasif türler dahil (`:811`, `:830`) | **Var:** `LeaveModels.cs@102615700:12`; manifest sayfa izni ve dört eylem `LeaveManifestProvider.cs@102615700:33`, `:40-47`; uç `LeaveController.cs@102615700:49` `[HasPermission]` | `LeaveTypesManage` |
| `leave.settings.manage` | Onaylayıcı ayarları, her şirket (`:812`, `:831`) | Yok (`git grep` services → 0) | `LeaveSettingsManage` |
| `leave.entitlements.manage` | Hak girişi, toplu, yıl sonu, düzeltme (`:814`, `:833`) | Yok | `LeaveEntitlementsManage` |
| `leave.admin-requests.cancel` | İK: başkasının isteğini iptal, gün iadesi (`:808`, `:827`) | Yok | `LeaveAdminRequestsCancel` |
| `leave.admin-requests.reconcile` | İK: yeniden denetim (`:809`, `:828`) | Yok | `LeaveAdminRequestsReconcile` |

**Neden (ölçüldü).** Hak eşitlemesi (`EntitlementPermissionSyncService`) modülü verilmiş kiracının Admin rolüne modülün **bütün**
izinlerini, Viewer'a yalnız `read` eylemlilerini verir (`EntitlementPermissionSyncService.cs@102615700:94-97`, `:663-673`); süzdüğü tek
liste `ExplicitGrantOnlyPermissions.Keys`'tir (`:349-351`), yazma `:430-432` (`RolePermission.ModuleGrant`). Beş anahtarın hiçbiri
`read` değildir: bugün Admin'e gider, Viewer'a gitmez. Platform'un yarattığı katalog satırı tam katalog yoluyla varsayılan kiracının
SuperAdmin'ine de gider (`InternalPermissionsController.cs@102615700:79-96`; süzgeç `FullCatalogPermissionGrantService.cs@102615700:39-46`).

> **Uyarı.** Eşitleme, listeye **sonradan** eklenen bir anahtarın daha önce verilmiş satırını silmez: eşitleme var olan satırı atlar
> (`EntitlementPermissionSyncService.cs@102615700:424-428`); aynı ilke listede WorkReport anahtarının yorumunda yazılıdır
> (`ExplicitGrantOnlyPermissions.cs@102615700:38-40`: "it removes no existing role-permission row"); sınıf açıklaması (`:3-7`) yalnız
> otomatik yolları yasaklar. PR 586 (`leave.types.manage`) main'dedir. **Yayın sırası kuralı bu yüzden kalır** (DK-1, AC-9).

**Kapsam: kiracı düzeyi, bütün şirketler.** Bir anahtarı tutan rol kiracının **bütün** şirketlerinde çalışır; şirket kapsamı daraltılmaz
(ikinci onaylayanın 26 Aralık kabulü, `:991`; İzin K-İ20, `MOD-0280-FU02…md@102615700:836-837`: `legalEntityId` süzgeçtir, hak değildir).
Auth'ta rol izni satırının şirket alanı yoktur (ölçüldü: `RolePermission.cs@102615700:3`, `:29-38`; taban `EntityBase.cs@102615700:8`
`TenantId`, `GlobalEntityBase.cs@102615700:5-15`). AC-12 ölçer. İzin uçlarının davranışı A-1.

**Tek dilim (DL-1) dört şey yapar:**
1. Beş anahtar `ExplicitGrantOnlyPermissions`'a gerekçeli birer `const` ile girer ve `Keys`'e bir satır eklenir (yalnız ekleme).
2. İki sayı testi "taban + 5" olur; yeni birim test dosyası dört yolu (şablon, tam katalog, hak eşitlemesi, açık atama) üretim
   sınıflarıyla ölçer.
3. Gerçek Mongo testi açık atamanın kiracı sınırını ve kiracı düzeyi satırı ölçer (FU36 kalıbı; K-2).
4. Aynı PR `docs/guides/operations/post-deploy-steps.md`'ye dağıtım sırası maddesi ekler (AC-9).
Dağıtım (her ortamda Auth önce) DL-1 kabulünden ayrı DK-1 kapısıdır.

**Hiçbir hazır role kendiliğinden verilmez:** SuperAdmin, Admin, Viewer dahil. Kiracı yöneticisi İK rollerine rol ekranından elle verir.
Auth tohum kataloğuna (`DataSeeder`) **girmez** (Implementation Notes "Neden tohum yok").

**Bilinen sonuç (kabul edilmiş tasarım).** İzin modülü verilmiş bir kiracının Admin'i izin türü sayfasını (`/Leave/Types`, sayfa izni
`leave.types.manage`) ancak elle verilen izinle görür.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**
- `ExplicitGrantOnlyPermissions.cs`: beş `const` (son İzin `const`'u `LeaveSyncRunsRead`'den, `:106`, sonra) ve `Keys`'e bir satır. Var
  olan hiçbir satır değişmez.
- Testler: yeni `Roles/LeaveActionExplicitGrantPermissionTests.cs` (birim) ve `Roles/LeaveActionExplicitGrantMongoTests.cs` (gerçek
  Mongo); `Users/AccountKindTests.cs` ve `Roles/SupplierPortalExplicitGrantPermissionTests.cs`'te yalnız sayı, test adı, yorum ve
  `Contains` satırları.
- `docs/guides/operations/post-deploy-steps.md`: bir madde.
- **Paket PR'ında (kod PR'ından ayrı; dal `docs/pss/mod-0018-fu37-pack-01`):** bu paket dosyası, karar kaydı
  `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md` (F-1), `module-id-registry.md`'de `MOD-0018-FU37` satırı (K-5) ve
  keşif raporu `docs/records/audits/2026-12/mod-0018-fu37/DISCOVERY.txt` (F-6). Dördü de bu dalda yazıldı.

**Kapsam dışı (değişmez):**
- **Platform ve İzin kodu** (`services/Diten.Platform/**`; `LeaveModels.cs`, `LeaveManifestProvider.cs`, `LeaveController.cs`,
  `PlatformPermissionAutoRegistrationWorker.cs`): başka modülün (XMC-001).
- **İzin paketi** (`MOD-0280-FU02…md`): `:842` düzeltmesi İzin tarafının sonraki sürümündedir; bu paket yazmaz.
- Auth tohumu (`DataSeeder.cs`), varsayılan şablon, tam katalog servisi, hak eşitlemesi, açık atama ve geri alma işleyicileri, rol
  deposu, `RolePermission` varlığı: içerik olarak değişmez (sabotajlar geçici uygulanır, teslim farkında yoktur).
- Rol izinleri ekranı: değişmez. Fiiller `manage` / `cancel` / `reconcile` köprüde var
  (`frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml@102615700:176`, `:200`, `:217`); bu paket kataloğa satır eklemez.
- **Var olan rol satırları:** sayılır ve raporlanır; **otomatik silme yok** (K-3, DK-1). Temizlik ayrı sahip kararıdır.
- Paylaşılan dev, staging, canlı: bu paket oraya elle hiçbir şey yazmaz; oraya bakmak ayrı sahip izni ister (DK-1). Gateway: rota yok.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `ExplicitGrantOnlyPermissions.LeaveTypesManage` = `"leave.types.manage"` | Auth `Domain/Authorization/ExplicitGrantOnlyPermissions.cs` | Gerekçe yorumu: Authorization Convention |
| `…LeaveSettingsManage` = `"leave.settings.manage"` | aynı | aynı |
| `…LeaveEntitlementsManage` = `"leave.entitlements.manage"` | aynı | aynı |
| `…LeaveAdminRequestsCancel` = `"leave.admin-requests.cancel"` | aynı | aynı |
| `…LeaveAdminRequestsReconcile` = `"leave.admin-requests.reconcile"` | aynı | aynı |
| Dağıtım sırası maddesi | `docs/guides/operations/post-deploy-steps.md` "Bekleyen adımlar" | Metin: Implementation Notes |
| Karar kaydı | `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md` | Paket PR'ında, bu dalda (F-1) |
| Kimlik satırı `MOD-0018-FU37` | `execution/registries/module-id-registry.md` | Paket PR'ında, bu dalda (K-5) |
| Keşif raporu | `docs/records/audits/2026-12/mod-0018-fu37/DISCOVERY.txt` | Paket PR'ında, bu dalda (F-6) |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç, ekran, katalog satırı yoktur. Açık atama var olan `AssignPermissionCommand`
yoludur (`POST api/roles/{id}/permissions`); bu paket onu değiştirmez.

## Entity Fields

Yeni varlık ya da alan yok. Künyedeki `EntityBase` FU36 desenidir. Anahtarların katalog satırını Platform eşitlemesi `IsSystem = false`
ile yaratır (`InternalPermissionsController.cs@102615700:85-91`). `RolePermission : EntityBase` (`RolePermission.cs@102615700:3`) alanları
(ölçüldü): `Id`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt` (`GlobalEntityBase.cs@102615700:5-15`),
`TenantId` (`EntityBase.cs@102615700:8`), `RoleId`, `PermissionId`, `AssignedAt`, `AssignedBy`, `GrantSource`, `SourceModuleCode`
(`RolePermission.cs@102615700:29-38`). Şirket alanı yoktur.

## Repo Scope

Kod PR'ının ölçümü: `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` (FU36 deseni). Taban, işçinin başladığı main
commit'idir. Paket PR'ı ayrıdır (Ownership and Boundaries).

**Auth üretim kodu:**
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs`
  - Beş `const`, `LeaveSyncRunsRead`'den (`@102615700:102-106`) sonra, İngilizce gerekçeli XML yorumuyla (desen `:89-106`).
  - `Keys`'te İzin satırının (`@102615700:143`, tam metin `            LeaveAdminRequestsRead, LeaveEntitlementsRead, LeaveSyncRunsRead,`,
    `grep -c -x -F` → 1) **hemen ardına** yeni satır:
    `            LeaveTypesManage, LeaveSettingsManage, LeaveEntitlementsManage, LeaveAdminRequestsCancel, LeaveAdminRequestsReconcile,`
    (12 boşluk). FU36 de yeni satırını `:143`'ün ardına koyar (FU36 `@6f644f274:202-204`); FU36 main'deyse FU37 satırı İzin satırı ile
    FU36'nın `Employee…` satırı arasına girer. İşçi çapayı başlangıçta yeniden ölçer.
  - Sınıf açıklaması (`:3-7`) ve var olan satırlar değişmez; farkta `-` satırı yoktur.

**Auth testleri** (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/`):
- `Roles/LeaveActionExplicitGrantPermissionTests.cs` — **yeni**, birim. Emsal `Roles/SupplierPortalExplicitGrantPermissionTests.cs@102615700`
  (küme `:54-66`, şablon (a) `:68-90`, tam katalog (b) `:92-113`, hak eşitlemesi (c) `:115-144`, açık atama (d) `:146-178`, elle
  yazılmış depolar `:187-266`; Moq yok). Anahtarlar testte harfiyen yazılır. Açık atamada `NoOpRbacAuditRecorder` yerine kayıt tutan
  denetim sahtesi (emsal `Users/AccountKindTests.cs@102615700:502` `CapturingAudit`, `Testing/RoleAuditForTests.cs@102615700:13-17`).
  Hak eşitlemesinde modül kodu üretimdeki İzin kodudur (`"leave"`, `LeaveManifestProvider.cs@102615700:17`); yanında kardeş
  `leave.types.read`. Kapsadığı maddeler: AC-1…AC-4, AC-5 (i) (ii).
- `Roles/LeaveActionExplicitGrantMongoTests.cs` — **yeni**, gerçek Mongo (K-2, FU36 AC-5 (iii) kalıbı, FU36 `@6f644f274:247-252`,
  `:491-506`). `[Trait("Category", "Mongo")]`, `AccountKindAcceptance.AuthTestHost` (kendi geçici `mongod`'u; emsal
  `Roles/DefaultRoleTemplateOnceTests.cs@102615700:29-37`). 27017 yasak; sahte ya da bellek içi depo bu maddeyi kapatmaz; test atlanmaz.
  Üretim sınıfları: `new RoleRepository(db, tenant)`, `new RolePermissionRepository(db, tenant)`, `AssignPermissionCommandHandler`,
  üretim denetim zinciri (emsal `Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs@102615700:28-32` `Recorder`, işleyici kurulumu
  `:464`). Katalog satırı Platform eşitlemesinin kurduğu biçimdedir (`moduleOverride: "leave"`, `IsSystem = false`). Kapsadığı maddeler:
  AC-5 (iii), AC-12.
- `Users/AccountKindTests.cs` — yorum bloğuna (`@102615700:50-61`) bir satır, test adı (`:63`), beş `Contains` satırı (`:76-78`'in
  yanına), sayı (`:85`). Sayı kuralı: AC-6.
- `Roles/SupplierPortalExplicitGrantPermissionTests.cs:65` — yalnız sayı ve bir yorum satırı.

**Gerileme tanıkları (değişmez, AC-7 ile aynı liste):** `Roles/LeaveExplicitGrantPermissionTests.cs`, `Roles/DefaultRolePermissionTemplateTests.cs`,
`Roles/DefaultRoleTemplateOnceTests.cs`, `Roles/SupplierPortalExplicitGrantPermissionTests.cs` (`:65` dışında), FU36'nın testleri (main'deyse).

**Belge:**
- `docs/guides/operations/post-deploy-steps.md` — "Bekleyen adımlar" altına yeni madde, son bekleyen maddeden (`### 8 ·`, `@102615700:324`)
  sonra, "Tamamlananlar"dan (`:354`) önce. Metin: Implementation Notes "Dağıtım sırası maddesi".

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — yalnız paket PR'ında, yalnız `MOD-0018-FU37` satırı eklenir (K-5); kod PR'ında yoktur.
- `execution/approvals/approvals.tsv`, `reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.Platform/**`, `services/Diten.HcmService/**` — başka modülün (XMC-001).
- `MOD-0280-FU02…md`, `MOD-0018-FU36…md`, `MOD-0018-FU33…md`, `MOD-0360-FU02…md`, `MOD-0156-FU05…md` — başka paketler; bu iş değiştirmez.
- Auth: `DefaultRolePermissionTemplate.cs`, `FullCatalogPermissionGrantService.cs`, `EntitlementPermissionSyncService.cs`,
  `AssignPermissionCommandHandler.cs`, `InternalPermissionsController.cs`, `Persistence/Seed/DataSeeder.cs`,
  `Persistence/Repositories/RoleRepository.cs`, `RolePermissionRepository.cs`, `Domain/Entities/RolePermission.cs` — değişmez. S-2…S-6,
  S-8, S-9 sabotajları bunlardan altısına geçici uygulanır ve geri alınır; teslim farkında yoktur.
- `ExplicitGrantOnlyPermissions.cs`'in var olan satırları (S-7 geçici olarak `:143`'ü bozar ve geri alınır).
- `docs/records/**` — commit'ten sonra değişmez (karar kaydı dahil).

## Dependencies

| Bağımlılık | Durum (origin/main `102615700`) |
|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Yok |
| Karar kaydı (F-1) | **Bu dalda:** `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md`; paket PR'ıyla main'e girer; main'de değilse kod kapısı açılmaz (AC-11) |
| Kapsam kararı: beş anahtar yalnız elle, kiracının bütün şirketleri | **Var (K-1):** birincil kaynak karar kaydı (K-1 satırı); ikincil defter 669, 674, 675 (`:985`, `:990`, `:991`) |
| İzin paketi `:842` cümlesi | **İzleme notu:** İzin tarafının sonraki sürümünde düzeltilir (`:991`). FU37 kodu bunu beklemez; İzin paketini değiştirmez (Follow-up) |
| FU36 DL-1 ile sıra (aynı `ExplicitGrantOnlyPermissions.cs`, aynı iki sayı testi) | **Karar (K-4):** FU36 DL-1 önce main'e girer, FU37 DL-1 hemen arkasından — CT · Destek ve CT · 4Modul kararı (defter 673, `:989`). FU36 metni değişmez (rev 1.3, `82a605e5`). FU36 bugün main'de değil: `Keys` 17 üye (`ExplicitGrantOnlyPermissions.cs@102615700:138-145`), sayı testleri 17 (`AccountKindTests.cs@102615700:85`, `SupplierPortalExplicitGrantPermissionTests.cs@102615700:65`) |
| **Yedek sıra ve tetiği (F-8, F-12, F-15)** | FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer (karar kaydı, "S" satırı; defter `:989`). **Tetik kanıtı ayrı adlı dosyadır:** `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md` (CT · 4Modul yazar; içeriği karar kaydı 01'in "Yedek sıra tetiği" bölümünde; `…-02` ve sonrası yalnız sıradan ek kayıtlar içindir). Tetik işlemiş sayılması için dosya **vardır ve** içinde ölçüm bulunur: 29 Aralık akşamı itibarıyla tarih-saat, origin/main commit'i ve origin/main'deki `execution/approvals/approvals.tsv`'de FU36 paket yolunun onay satırının yokluğunu gösteren komut ve çıktısı. FU37 teslim kaydı ona atıf verir. **Tetik dosyasının yokluğu = tetik işlemedi;** ölçümsüz dosya da tetik değildir; dört modül defterindeki madde ikincildir, tek başına tetik değildir. Yedek işlerse taban 17, yeni değer 22 (AC-6); FU36 işçisi kendi AC-11'inde 22 ölçüp durur (FU36 `@6f644f274:570`); FU36'nın yeni sayısı FU36'nın konusudur |
| FU33 DL-1 (iki `procurement.*` anahtarı, aynı dosyalar) | FU36 rev 1.3'e göre FU33 FU36'dan sonra (`@6f644f274:300`). FU37 ile sırası yazılı değil (A-3) |
| **MOD-0360-FU02 DL-4 (F-7)** | `auth.user-sessions.read`, `auth.user-sessions.revoke` aynı listeye girer (`MOD-0360-FU02-tenant-user-session-revocation-and-password-recovery.md@102615700:278`, `:664`, `:1002`; AC-32 [DL-4] `:720`); paket künyesi `ready-for-dev` (`:9`). FU37 ile sırası yazılı değil (A-3). Önce girerse taban değişir |
| **MOD-0156-FU05 (F-7)** | İki anahtar aynı listeye girer (`MOD-0156-FU05-distributor-self-service-price-entry.md@102615700:578`; künye `ready-for-dev`, `:15`). FU37 ile sırası yazılı değil (A-3). Önce girerse taban değişir |
| Sayı kuralı (yukarıdaki dört iş için) | "Taban + 5, başka her değerde dur" (AC-6) kalır; işçi sayıyı tahminle yazmaz |
| Platform PR 586 (MOD-0280-FU02 DL-1) | **Main'de** (`102615700`). Kural: bu Auth sürümünden önce hiçbir ortama kurulmaz (`:985`); DK-1, AC-9 |
| İzin'in sonraki dilimleri (dört anahtarı getiren) | Kodda yok. Dilim adlarından çıkarım: `entitlements.manage` DL-2 / DL-18, `admin-requests.reconcile` DL-7, `admin-requests.cancel` DL-8, `settings.manage` DL-19 (`MOD-0280-FU02…md@102615700:1057-1074`). Liste bunlardan **önce** girer (desen: `ExplicitGrantOnlyPermissions.cs@102615700:108-116`). Ad değişirse o İzin dilimi FU37 satırını da günceller (K-7) |
| Kodu kim yazar | **Karar (K-6):** ikinci onaylayanın tarafı (karar kaydı, "İB" satırı; sahip sözü `4003ab53`, `:990`); o tarafın kabulü bekleniyor |
| Kod PR'ını kim onaylar / birleştirir | **Karar (A-4 kapandı):** kod PR'ını sahip onaylar (karar kaydı, "İB" satırı). Birleştirme ayrı söz ister; kod PR'ının onayı birleştirme izni değildir |
| Gerçek Mongo test ana makinesi | Var: `AccountKindAcceptance.AuthTestHost` (kendi `mongod`'u) |

## Runtime Constraints

**Otomatik yollar (ölçüm, kod).** Bir role izin yazan otomatik yollardan İzin anahtarlarına değenler (bütün yazma satırlarının sayımı FU36
`@6f644f274:646-666`):

| Yol | Bugün (liste yokken) | DL-1'den sonra | Kanıt |
|---|---|---|---|
| Katalog yolu 1: Platform manifest eşitlemesi → katalog satırı | Satır `IsSystem = false` yaratılır; aynı çağrı tam katalog yolunu tetikler | Aynı; satır yaratılır | Platform `CatalogPermissionSyncService.cs@102615700:63` → Auth `InternalPermissionsController.cs@102615700:46-47`, `:79-96`; yeniden etkinleştirme `:116-117` |
| **Katalog yolu 2 (F-4):** Platform `[HasPermission]` otomatik kaydı → aynı Auth uç | Uçlardaki anahtarlar toplanır (`leave.types.manage` dahil, `LeaveController.cs@102615700:49`) ve modül / kapsam boş gönderilir; satır yoksa yaratılır ve tam katalog yolu tetiklenir | Aynı; satır yaratılır, SuperAdmin'e gitmez | `PlatformPermissionAutoRegistrationWorker.cs@102615700:56` (toplama), `:81` (`SyncPermissionAsync(key, …, null, null, …)`) → `InternalPermissionsController.cs@102615700:79-96` |
| Tam katalog (varsayılan kiracının SuperAdmin'i, `SystemGrant`) | Verir | Vermez | `FullCatalogPermissionGrantService.cs@102615700:39-46`, yazma `:78-80` |
| Hak eşitlemesi (İzin modülü verilmiş kiracı; Admin tümü, Viewer `read`) | Admin'e verir | Vermez | `EntitlementPermissionSyncService.cs@102615700:349-351`, `:402-434`, `:663-673`; modül seçimi `ModulePermissionResolver.cs@102615700:57-67` (`"leave"` → `"leave"`, geçersiz kılma sözlüğü boş `:36-37`), `:93-103` (`Module` eşitliği, platform kapsamı hariç) |
| Varsayılan şablon (yeni rol / kiracı / ilk tohum) | SuperAdmin tam katalog; Admin yalnız `AdminModules` (İzin yok, `:66`); Viewer `read` | SuperAdmin de almaz | `DefaultRolePermissionTemplate.cs@102615700:203-210`, `:218-235` |
| Açık atama (kişi) | Verir, `Manual`, denetimli | Aynı | `AssignPermissionCommandHandler.cs@102615700:81-82`, `:94-95` |

**Var olan satırlar (K-3): sayılır ve raporlanır, otomatik silme yok.** Liste yalnız **yeni** otomatik verme satırını durdurur (Module
Summary "Uyarı"). PR 586'lı Platform FU37'den önce bir ortamda koştuysa orada `leave.types.manage` satırları olabilir: varsayılan kiracının
SuperAdmin'inde `System`, İzin modülü verilmiş kiracıların Admin'inde `Module`. Ölçüm ve davranış DK-1'dedir.

**Kiracı.** Açık atama çağıranın kiracısıyla yazar; başka kiracının rolü 404 (`AssignPermissionCommandHandler.cs@102615700:47-48`; kiracı
süzgeci `RoleRepository.cs@102615700:15-24`, `:19`). AC-5 (iii) gerçek Mongo'da ölçer.

**Token bayatlığı.** Elle verilen izin bir sonraki tokenda geçerli olur (rol sürümü artar, `AssignPermissionCommandHandler.cs@102615700:89-90`).

## Layout & Shell Contract

`shell: none`. Yeni ya da değişen `.cshtml` yok; yazılacak `Layout = "..."` satırı yok.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur; Golden Reference klasör yapısı uygulanmaz. Emsal: `ExplicitGrantOnlyPermissions.cs`'e
`const` + `Keys` (MOD-0280-FU02 DL-0, commit `5bdf42fa4`, `MOD-0280-FU02…md@102615700:409`; MOD-0360-FU01; MOD-0149-FU02). Testler
`tests/Diten.AuthService.Application.Tests/Roles/` ve `Users/` altındadır.

## Frontend File Contract

Yok. Kullanıcıya görünen yeni metin yok; fiil köprüsü değişmez.

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| Beş anahtar `Keys`'te, büyük-küçük harf duyarsız | `Keys` (`OrdinalIgnoreCase`, `ExplicitGrantOnlyPermissions.cs@102615700:139`) | `LEAVE.TYPES.MANAGE` de süzülür |
| Adlar İzin paketindeki ve defter 675'teki adlarla aynı | `MOD-0280-FU02…md@102615700:807-815`; `work-ledger.md@ce2307c12:991` | Testte harfiyen yazılır (K-7) |
| Kardeşler listede değil: `leave.types.read`, `leave.requests.read`, `.create`, `.cancel`, `leave.approvals.read` | aynı | Çalışanın kendi işi ve onaylayıcı okuması bugünkü gibi (`MOD-0280-FU02…md@102615700:839-841`) |
| Var olan üç İzin okuma anahtarı yerinde | `:94`, `:100`, `:106`, `:143` | Değişmez (AC-7) |
| Otomatik yolların hiçbiri yazmaz | şablon `:204`, tam katalog `:39`, hak eşitlemesi `:349-351` | Satır yok |
| Kiracı düzeyi, şirket daraltması yok | `RolePermission.cs@102615700:29-38` + tabanlar | Satır kiracı ve rol taşır, şirket taşımaz (AC-12) |
| Kiracı sınırı | açık atama çağıranın kiracısıyla | Kiracılar arası satır yok, 404 (AC-5 (iii)) |

## Failure Path to Verify

- **Mükerrer:** aynı anahtar aynı role ikinci kez elle verilir → 409 `PermissionAlreadyGranted`, denetim satırı yok
  (`AssignPermissionCommandHandler.cs@102615700:75-77`, `:84-86`). AC-5 (ii), S-8.
- **Eksik:** anahtarın katalog satırı yoksa (Platform o dilimi henüz dağıtmadı) açık atama 403 `PermissionNotTenantAssignable` (`:65-69`).
  Beklenen durumdur; liste yine de önceden durur.
- **Yetkisiz:** rol ekranında izin vermek var olan yetkiyi ister (değişmez). İzin tarafında anahtarsız kullanıcı 403 alır (İzin paketi).
- **Eşzamanlılık:** iki yönetici aynı izni aynı anda verir → biri 204, öteki 409 (`:79-87`).
- **Sıra bozulması:** Platform (PR 586) FU37'den önce bir ortama kurulur → SuperAdmin `System` ve Admin `Module` satırı oluşabilir ve
  kendiliğinden silinmez. DK-1: dağıtım durur, satırlar sayılır ve raporlanır, temizlik ayrı sahip kararı.
- **Ad kayması:** İzin'in bir dilimi anahtarı başka adla getirirse o dilim FU37 satırını da günceller (K-7); güncellemezse liste ölü ad
  taşır ve yeni ad korumasız kalır.
- **Kiracılar arası:** A kiracısının bağlamında B'nin rolüne atama 404, satır ve denetim kaydı yok (AC-5 (iii), S-6).

## Authorization Convention

**Beş `const` (gerekçe yorumu zorunlu; metin öneri, İngilizce, var olan yorumların dilinde).** Ortak öz: "MOD-0018-FU37 (MOD-0280-FU02,
Leave and Absence Management) — an HR action over other people's leave in every company of the tenant. If the module-entitlement sync,
the SuperAdmin full-catalog path or the default role template handed it out, every tenant Admin of an entitled tenant would hold it the
moment the module was assigned. A person grants it explicitly (decision record mod0018-fu37-owner-decisions-01, 2026-12-28)."

| `const` | Anahtar | Yorumun ayrı kısmı |
|---|---|---|
| `LeaveTypesManage` | `leave.types.manage` | the leave-type catalogue, inactive types included; already declared by the leave manifest (PR 586) |
| `LeaveSettingsManage` | `leave.settings.manage` | reading and changing the approver settings of every company; enrolled before the slice that declares it |
| `LeaveEntitlementsManage` | `leave.entitlements.manage` | setting, bulk-entering, year-end and adjusting everybody's entitlement; enrolled before its slice |
| `LeaveAdminRequestsCancel` | `leave.admin-requests.cancel` | cancelling another person's request and returning days; enrolled before its slice |
| `LeaveAdminRequestsReconcile` | `leave.admin-requests.reconcile` | re-checking another person's request; enrolled before its slice |

`Keys` toplamı = taban + 5 (AC-6).

**Rol → anahtar:**

| Rol | Beş anahtardan aldığı | Nasıl |
|---|---|---|
| SuperAdmin (varsayılan kiracı) | Hiçbiri | Şablon ve tam katalog `Keys`'i süzer |
| Admin (her kiracı) | Hiçbiri | Hak eşitlemesi `Keys`'i süzer; şablonda İzin modülü yok |
| Viewer (her kiracı) | Hiçbiri | Eylemler `read` değil; ayrıca liste |
| Kiracının İK rolleri | Yöneticinin elle verdikleri | Yalnız `POST api/roles/{id}/permissions` (`Manual`); kiracı düzeyi, bütün şirketler |

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok; `ocelot.json`'a yazılmaz.

## Acceptance Criteria

Ürün maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "çapa bir kez · taban yeşil · boz · adı verilen test kırmızı ·
geri koy · yeşil" biçiminde gösterilir. Çapa uygulanmadan önce `grep -c -x -F '<tam satır>' <dosya>` ile **1** ölçülür; değilse sabotaj
uygulanmaz, işçi durur ve sorar. Sabotaj derlenebilir kalır (`if (false)` yazılmaz). Testler üretim sınıflarını çağırır. Test adları
öneridir (V-2); işçi farklı ad seçerse teslim kaydı eşleştirmeyi yazar. **AC-10 numarası boş bırakıldı** (rev 0.3, F-2: DK-1'e taşındı).

**DL-1:**

- [ ] AC-1 (zorunlu) — Liste: (i) beş `const` tam ad ve değerle vardır; (ii) `Keys` beşini büyük-küçük harf duyarsız içerir; (iii) kardeşler
  (`leave.types.read`, `leave.requests.read`, `leave.requests.create`, `leave.requests.cancel`, `leave.approvals.read`) `Keys`'te
  değildir; (iv) `ExplicitGrantOnlyPermissions.cs` farkında `-` ile başlayan satır yoktur.
  **S-1:** çapa yeni `Keys` satırı (Repo Scope tam metni) → sondaki `LeaveAdminRequestsReconcile,` silinir. Beklenen kırmızı: (ii), AC-6'nın
  iki sayı testi, AC-2 / AC-3 / AC-4'ün `reconcile` vakaları.
- [ ] AC-2 (zorunlu) — Varsayılan şablon: `DefaultRolePermissionTemplate.SelectFor` SuperAdmin, Admin, Viewer için beş anahtarı
  döndürmez. Anahtarlar Admin'in eriştiği modülle kurulur (`moduleOverride: "access-governance"`, emsal
  `LeaveExplicitGrantPermissionTests.cs@102615700:15-24`); yanındaki `leave.types.read` SuperAdmin ve Admin'de **vardır**. Viewer vakası
  eylem kuralıyla zaten kapalıdır; teslim kaydı bunu böyle yazar.
  **S-4:** çapa `DefaultRolePermissionTemplate.cs@102615700:204` `                                           && !ExplicitGrantOnlyPermissions.Keys.Contains(p.Key)`
  (ölçüldü: 1) → `…Contains(p.Key + "#")`. Beklenen kırmızı: SuperAdmin ve Admin vakaları.
- [ ] AC-3 (zorunlu) — Tam katalog: `GrantToFullCatalogRolesAsync` beş anahtar için satır yazmaz; kardeş `leave.types.read` için yazar
  (emsal `SupplierPortalExplicitGrantPermissionTests.cs@102615700:92-113`).
  **S-3:** çapa `FullCatalogPermissionGrantService.cs@102615700:39` `        if (ExplicitGrantOnlyPermissions.Keys.Contains(permission.Key))`
  (ölçüldü: 1) → `…Contains(permission.Key + "#"))`. Beklenen kırmızı: beş vaka.
- [ ] AC-4 (zorunlu; paketin asıl gerekçesi) — Hak eşitlemesi: katalogda modülü `"leave"` olan `leave.types.read` + beş anahtar;
  `GrantModuleAsync(tenant, "leave", …)` sonrası Admin'in anahtar kümesi **tam olarak** `{ leave.types.read }`, Viewer'ınki
  `{ leave.types.read }`; bütün satırlar `GrantSource.Module` (emsal `:115-144`). Modül seçimi ölçüldü: `"leave"` normalize edilip
  geçersiz kılma olmadan `"leave"` kalır ve `Module` eşitliğiyle seçilir (`ModulePermissionResolver.cs@102615700:57-67`, `:93-103`); İzin
  anahtarları `platform.*` olmadığı için platform hariç tutması onları dışarıda bırakmaz. Kardeşin gelmesi eşitlemenin koştuğunu gösterir.
  **S-2:** çapa `EntitlementPermissionSyncService.cs@102615700:350` `            .Where(permission => !ExplicitGrantOnlyPermissions.Keys.Contains(permission.Key))`
  (ölçüldü: 1) → `…Contains(permission.Key + "#"))`. Beklenen kırmızı: Admin vakası; Viewer vakası yeşil kalır (eylem kuralı) ve kayda
  böyle yazılır. Var olan emsal testlerin hak eşitlemesi vakaları da kırmızı olabilir; adlarıyla kayda yazılır.
- [ ] AC-5 (zorunlu) — Açık atama:
  - (i) `AssignPermissionCommandHandler` beş anahtarın her birini kiracının bir rolüne verir: 204, `GrantSource = Manual`, `AssignedBy`
    kişi, kayıt tutan denetim sahtesinde tam **bir** `role_permission_granted` (`RoleAuditEvents.cs@102615700:21`), kiracı kimliği
    çağıranınki, `permissionKey` anahtarın kendisi;
  - (ii) ikinci atama 409 `PermissionAlreadyGranted` döner; depoda satır sayısı 1, denetim kaydı sayısı 1 kalır (birim test
    `Assigning_the_same_leave_action_key_twice_answers_409_and_writes_nothing_more`);
  - (iii) **gerçek Mongo** (`LeaveActionExplicitGrantMongoTests`; K-2, FU36 AC-5 (iii) kalıbı): A kiracısının bağlamında B kiracısının rol
    kimliğiyle `leave.types.manage` ataması 404 `NotFound` döner; `rolePermissions`'ta o rol kimliğine yeni satır, `authAuditLogs`'ta yeni
    `role_permission_granted` yoktur; B'nin rol kümesi değişmez. Kontrol vakası: aynı işleyici A'nın kendi rolüne 204 döner.
  **S-5:** çapa `AssignPermissionCommandHandler.cs@102615700:75` `        var held = await _rolePermissionRepository.GetByRoleAsync(request.RoleId, _tenantContext.TenantId, ct);`
  (ölçüldü: 1) önüne `Keys` üyesi için 403 döndüren bir satır eklenir → (i) ve (iii)'ün kontrol vakası kırmızı.
  **S-6:** `RoleRepository.cs`'te kiracı süzgeci satırı `            Builders<Role>.Filter.Eq(r => r.TenantId, tenantId),` dosyada **5** kez
  geçer (ölçüldü); çapa yöntem imzasıdır: `    public async Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct)`
  (`RoleRepository.cs@102615700:15`, ölçüldü: 1). Sabotaj: çapadan sonraki ilk kiracı satırı (`:19`) silinir. Beklenen: (iii) kırmızı
  (B'nin rolü bulunur, 204, satır yazılır); kontrol vakası yeşil. Geri alınır.
  **S-8 (rev 0.3, F-3; 409 yolu):** çapa `AssignPermissionCommandHandler.cs@102615700:76` `        if (held.Any(g => g.PermissionId == request.PermissionId))`
  (ölçüldü: 1) → `        if (held.Any(g => g.PermissionId == Guid.Empty))`. Elle yazılmış depo benzersizlik denetimi yapmadığı için ikinci
  satır yazılır ve 204 döner. Beklenen kırmızı: `Assigning_the_same_leave_action_key_twice_answers_409_and_writes_nothing_more`. Not: gerçek
  Mongo'da benzersiz dizin ikinci eklemeyi yine 409'a çevirir (`:84-86`); bu yüzden sabotajın tanığı birim testtir. Geri alınır.
- [ ] AC-6 (zorunlu) — Sayı kuralı: işçi **başlangıçta** tabanı ölçer: `N` = `AccountKindTests.cs`'teki
  `Assert.Equal(N, ExplicitGrantOnlyPermissions.Keys.Count)` = `SupplierPortalExplicitGrantPermissionTests.cs`'teki aynı satır = `Keys`
  başlatıcısındaki ad sayısı (üçü eşit olmalı). Yeni değer **N + 5**.
  - **Beklenen (K-4 sırası): FU36 main'de, öteki üç iş (FU33, MOD-0360-FU02 DL-4, MOD-0156-FU05) değil → N = 20, yeni değer 25.** Bugün
    N = 17 (`AccountKindTests.cs@102615700:85`, `SupplierPortalExplicitGrantPermissionTests.cs@102615700:65`); 20, FU36 AC-11'in 17 → 20'sidir
    (FU36 `@6f644f274:564-568`).
  - **Yedek sıra (F-8, F-12, F-15): FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer. Yalnız tetik dosyası `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md` varsa, içinde
    ölçüm (29 Aralık akşamı itibarıyla tarih-saat, origin/main commit'i, origin/main `approvals.tsv`'de FU36 paket yolunun onay satırının
    yokluğunu gösteren komut ve çıktısı) bulunuyorsa ve teslim kaydı ona atıf veriyorsa: N = 17, yeni değer 22.** Tetik dosyasının yokluğu =
    tetik işlemedi; defter maddesi tek başına yetmez.
  - Başka her N'de işçi **durur ve sorar**; sayı tahminle yazılmaz.
  - İki testte yalnız sayı, test adındaki sayı sözcüğü (FU36 sonrası `twenty` → `twenty_five`; yedekte `seventeen` → `twenty_two`), bir
    yorum satırı ve `AccountKindTests`'te beş `Contains` satırı değişir.
  **Sabotaj:** S-1 iki sayı testini kırmızı yapar.
- [ ] AC-7 (zorunlu) — Gerileme: Repo Scope "Gerileme tanıkları" listesindeki testler (`LeaveExplicitGrantPermissionTests`,
  `DefaultRolePermissionTemplateTests`, `DefaultRoleTemplateOnceTests`, `SupplierPortalExplicitGrantPermissionTests` `:65` dışında,
  FU36'nın testleri main'deyse) değişmeden yeşil. Tam AuthService takımı ve Auth API Release derlemesi DL-1 işçisinin koşusudur; gerçek
  sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla raporlanır.
  **S-7:** çapa `ExplicitGrantOnlyPermissions.cs@102615700:143` `            LeaveAdminRequestsRead, LeaveEntitlementsRead, LeaveSyncRunsRead,`
  (ölçüldü: 1) → `            LeaveAdminRequestsRead, LeaveEntitlementsRead,`. Beklenen kırmızı: `LeaveExplicitGrantPermissionTests` `sync-runs`
  vakası ve `The_three_keys_are_in_the_explicit_grant_set_by_their_exact_names`, iki sayı testi.
- [ ] AC-8 (zorunlu, süreç) — Kapsam: kod PR'ında `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` yalnız Repo Scope'taki
  altı dosyayı gösterir. Listede `services/Diten.Platform`, `services/Diten.HcmService`, `DataSeeder.cs`, `DefaultRolePermissionTemplate.cs`,
  `FullCatalogPermissionGrantService.cs`, `EntitlementPermissionSyncService.cs`, `AssignPermissionCommandHandler.cs`, `RoleRepository.cs`,
  `RolePermission.cs`, `module-id-registry.md`, `frontend/`, `gateway/` yoktur. **Sabotaj (süreç):** listeye bir Platform dosyası
  eklenmiş bir denemede ölçüm farkı gösterir ve kabul durur; çıktı kayda.
- [ ] AC-9 (zorunlu, süreç) — Dağıtım maddesi: aynı kod PR'ında `post-deploy-steps.md` "Bekleyen adımlar" altında `MOD-0018-FU37` başlıklı
  madde vardır. **Ölçüm (F-10, rev 1.0):** madde başlığı satırı ile ondan sonraki ilk `### ` ya da `## ` başlığı arasındaki metin alınır
  ve her ifade **büyük-küçük harf duyarsız** sayılır:
  `awk '/^### .*MOD-0018-FU37/{f=1;print;next} f&&/^##/{exit} f' docs/guides/operations/post-deploy-steps.md | grep -ci -F '<ifade>'`.
  Yedi ifadenin her biri için sonuç **≥ 1**: `leave.types.manage`, `leave.settings.manage`, `leave.entitlements.manage`,
  `leave.admin-requests.cancel`, `leave.admin-requests.reconcile`, `102615700`, `otomatik silme yok`. Implementation Notes'taki önerilen
  metin yedisini de birebir taşır (ölçüldü: önerilen metin üzerinde yedi sayım ≥ 1). Madde "Tamamlananlar" başlığından önce durur.
  **Sabotaj (süreç):** metinden bir anahtarın çıkarıldığı kopyada o anahtarın sayısı 0 olur ve ölçüm durur; çıktı kayda.
- [ ] AC-11 (zorunlu, süreç) — Kod kapısı: kod, bu sürümün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten sonra yazılır;
  onaylayan paketin yazarı değildir (K-6). Paket PR'ı (paket, karar kaydı `mod0018-fu37-owner-decisions-01.md`, `MOD-0018-FU37` kimlik
  satırı, origin/main tabanlı keşif raporu) main'dedir. Teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0),
  paket sha256'sını, karar kaydının yolunu ve — yedek sıra işlediyse — F-8 tetik kanıtı olan dosyanın yolunu
  (`docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md`; dosya var ve içinde AC-6'daki ölçüm bulunur) taşır. Tetik dosyasının yokluğu = tetik işlemedi.
  **Sabotaj (süreç):** paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; ret çıktısı kayda.
- [ ] AC-12 (zorunlu; "kiracıdaki bütün şirketler") — Auth tarafında izin kiracı düzeyindedir, şirkete daraltılmaz:
  - (i) gerçek Mongo'da AC-5 (iii)'ün kontrol vakasında yazılan `rolePermissions` belgesinin alan adları **tam küme** olarak yazılır ve
    beklenen kümeyle eşittir (test `A_leave_action_grant_row_is_tenant_wide_and_carries_no_company_field`). Beklenen küme ölçülen sınıf
    alanlarından gelir (Entity Fields; `Id` belgede `_id`); şirket ya da tüzel kişilik alanı yoktur. Auth'ta yalnız "fazla öğeyi yok say"
    kuralı kayıtlıdır (`Persistence/DependencyInjection.cs@102615700:63-67`); boş değerli alanı atlatan bir kural yoktur, yani yeni bir
    alan belgeye boş değerle de yazılır;
  - (ii) aynı rol ve izin için tek satır vardır; ikinci atama 409 döner (AC-5 (ii)), yani şirket başına ayrı satır kurulamaz.
  **S-9 (rev 0.3, F-3):** çapa `RolePermission.cs@102615700:38` `    public string? SourceModuleCode { get; private set; }` (ölçüldü: 1)
  ardına geçici satır `    public string? LegalEntityId { get; private set; }` eklenir. Beklenen kırmızı:
  `A_leave_action_grant_row_is_tenant_wide_and_carries_no_company_field` (belgede fazladan `LegalEntityId`). Geri alınır.
  (ii) için S-8.
  **Açık not (A-1):** İzin uçlarının şirket kapsamını daraltmaması Platform davranışıdır ve FU37'de ölçülemez; İzin paketinin kendi
  kabulünde ölçülür (K-İ20, `:836-837`).

## Dağıtım kapısı (DL-1 kabulünden ayrı)

- [ ] **DK-1 (zorunlu; F-2, K-3)** — Her ortam için ayrı satır. **Ortamlar adıyla:** paylaşılan dev, staging, canlı. Geliştirici makineleri
  hariçtir. Her ortamın satırı tamamlanmadan o ortama PR 586'lı (`102615700` ya da sonrası) Platform kurulmaz.
  - (i) **Sıra:** o ortamda FU37'li Auth'un dağıtım zamanı, PR 586'lı ilk Platform'unkinden öncedir.
  - (ii) **Salt okunur sayım** (Auth'tan sonra, Platform'dan önce ve Platform'dan sonra): izni beş anahtardan biri olan ve
    `GrantSource ≠ Manual` olan `rolePermissions` satırları, kiracı, rol, `GrantSource` ve `SourceModuleCode` kırılımıyla; beklenen 0.
  - (iii) **Sıra o ortamda zaten bozulmuşsa** (PR 586'lı Platform Auth'tan önce kurulmuşsa) ya da (ii) 0 değilse: o ortamda dağıtım
    **durur**; o ortamda verilmiş bütün `leave.*` rol satırları (`Manual` dahil, kırılımla) sayılır ve sahibe raporlanır; **satır silinmez,
    yazılmaz** (otomatik silme yok). Temizlik ayrı sahip kararıdır; dağıtım o karardan sonra sürer.
  - (iv) **İzin:** paylaşılan dev, staging ve canlıya bakmak ayrı sahip izni ister. **"İzin bekleniyor" kabul sayılmaz:** izin yoksa o
    ortamın satırı açık kalır ve o ortama Platform kurulmaz.
  Sorgu metni, tarih, ortam adı ve sonuç kayda yazılır. **Sabotaj (süreç):** (ii) sorgusu, Admin rolüne `leave.types.manage` `Module`
  satırı yazılmış bir test veritabanında 1 ve doğru kırılımı döner; çıktı kayda.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Liste birim | Tam adlar, büyük-küçük harf, kardeşler dışarıda, yalnız ekleme (AC-1) |
| Üç otomatik yol | Şablon, tam katalog, hak eşitlemesi; elle yazılmış depolar üzerinden üretim sınıfları; hak eşitlemesinde üretim modül kodu `leave` (AC-2…AC-4) |
| Açık yol | Verir, tek denetim kaydı, 409 tekrar ve yeni satır / kayıt yok (AC-5 (i), (ii); S-5, S-8) |
| Gerçek Mongo | Kiracılar arası 404 üretim `RoleRepository` ile; belge alan kümesi, şirket alanı yok (AC-5 (iii), AC-12; S-6, S-9) |
| Sayı | Taban ölçümü, N + 5 (AC-6) |
| Gerileme | Gerileme tanıkları değişmeden yeşil; tam Auth takımı, Release derlemesi (AC-7) |
| Süreç | Kapsam farkı, dağıtım maddesi, onay aracı (AC-8, AC-9, AC-11) |
| Dağıtım | Ortam başına sıra ve sayım (DK-1) |

Sabotajlar S-1…S-9 üretim kodunu bozar; AC-8, AC-9, AC-11 ve DK-1 süreç sabotajlıdır.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok.

## Ready-for-dev Checklist

- [x] Golden Reference kararı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları; `parent`, `consumer_module`, `risk`, `branch`, `target` yazılı.
- [x] Kimlik ön kontrolü (çıkış 0) ve keşif (çıkış 3) origin/main `102615700` tabanlı ağaçta koştu; bulgu kararları Implementation Notes'ta.
- [x] Layout & Shell Contract: `.cshtml` yok.
- [x] Validation Rules, Failure Path, Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok.
- [x] Acceptance Criteria kimlikli, her maddede sabotaj ya da açık not; dağıtım kapısı ayrı.
- [x] K-1…K-7 kararları yazıldı; bağımsız inceleme bulguları F-1…F-10 işlendi (rev 0.3); rev 0.3 dar kontrolü UYGUN, kalan üç DÜŞÜK
  kapandı (rev 1.0).
- [x] Paket PR'ının dört dosyası bu dalda yazıldı: paket, karar kaydı (F-1), `MOD-0018-FU37` kimlik satırı (K-5), origin/main tabanlı keşif
  raporu (F-6). (Main'e girmesi paket PR'ıyla; AC-11.)
- [x] Künye `ready-for-dev` (S-49; onaya hazırlık, onay değil).
- [x] Kod PR'ını kim onaylar (A-4): sahip; birleştirme ayrı söz.
- [ ] CT-APR-02 ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin «onayla» sözü; CT-APR-01 satırı (onaylayan paket yazarı değil, K-6).
- [ ] Kodu yazacak tarafın kabulü (K-6).

## Implementation Notes

**Neden tohum yok (FU36'dan fark).** FU36'nın anahtarlarını kataloğa Auth tohumu yazar; İzin anahtarlarını Platform yazar: manifest
(`LeaveManifestProvider.cs@102615700:17-54`, `CatalogPermissionSyncService.cs@102615700:63`) ve `[HasPermission]` otomatik kaydı
(`PlatformPermissionAutoRegistrationWorker.cs@102615700:56`, `:81`). Üç otomatik yolun süzgeci anahtar adına bakar, satırı kimin yarattığına
bakmaz. İzin DL-0'ın üç okuma anahtarı da tohumsuz girdi (`git grep 'leave\.' origin/main -- services/Diten.AuthService` → yalnız liste
ve testler). Bu yüzden `DataSeeder.cs`, kapsam taban dosyası ve rol ekranı fiilleri değişmez.

**Yerelleştirme.** Rol ekranı fiilleri anahtardan türetir; `manage`, `cancel`, `reconcile` köprüde var
(`frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml@102615700:176`, `:200`, `:217`). Kataloğa satır eklenmediği için
Vitest etiket defteri testi etkilenmez (çıkarım: test tohum kataloğunu ve manifest dosyalarını okur,
`frontend/Diten.Web/tests/role-assignments-label-ledger.test.js@102615700:123`, `:156-158`; manifest bu paketle değişmez).

**Neden tek dilim.** Liste, sayı testleri, gerçek Mongo testi ve dağıtım maddesi aynı PR'da olmalı: liste sayı testlerini, dağıtım kuralı
Platform yayınını bağlar (`work-ledger.md@ce2307c12:805`).

**Dağıtım sırası maddesi (AC-9; öneri metni, işçi biçimi dosyanın var olan maddelerine uydurur; numara son bekleyen maddeden sonraki).**

```markdown
### 9 · MOD-0018-FU37 — İzin işlem anahtarları: Auth ÖNCE, sonra PR 586'lı Platform

| | |
|---|---|
| **Modül** | MOD-0018-FU37 (Auth) · MOD-0280-FU02 İzin (Platform) |
| **Ne zaman** | PR 586'yı (`102615700`) ya da sonrasını içeren İLK Platform dağıtımından ÖNCE: paylaşılan dev, staging, canlı (geliştirici makineleri hariç) |
| **Yapılmazsa** | Platform `leave.types.manage` anahtarını kataloğa yazar; Auth onu varsayılan kiracının SuperAdmin'ine ve İzin modülü verilmiş her kiracının Admin rolüne kendiliğinden verir. Auth sonradan gelse de bu satırlar silinmez. |
| **Kim** | Deploy operatörü |

1. FU37'li Auth sürümü.
2. Salt okunur sayım: `leave.types.manage`, `leave.settings.manage`, `leave.entitlements.manage`, `leave.admin-requests.cancel`,
   `leave.admin-requests.reconcile` için `GrantSource ≠ Manual` rol satırları, kiracı / rol / kaynak kırılımıyla. Beklenen 0.
3. Sonra Platform. Platform ortaktır: kural Toplantı ve Zaman yayınlarını da bağlar. Platform'dan sonra sayım yinelenir.
4. Sıra zaten bozulmuşsa ya da sayım 0 değilse: dağıtımı durdur, o ortamdaki bütün `leave.*` rol satırlarını say ve sahibe raporla;
   otomatik silme yok: satırı silme, yazma; temizlik ayrı sahip kararıdır. Paylaşılan ortama bakmak ayrı sahip izni ister;
   "izin bekleniyor" kabul değildir.
```

(F-10 ölçümü, rev 1.0: yukarıdaki blok AC-9'un `awk … | grep -ci -F` ölçümüne verildi; yedi ifadenin her biri ≥ 1.)

**Karar kaydı (F-1; bu dalda, paket PR'ında).** `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md`. Bölümleri: kaynak
ve aktaranlar; Kararlar tablosu (K-1 kapsam; "İB" iş bölümü — kodu ikinci onaylayanın tarafı yazar, kod PR'ını sahip onaylar, A-4 kapandı,
birleştirme ayrı söz; "S" sıra — CT · Destek ve CT · 4Modul kararı, sahibin sözü değil, yedek kural; K-3; CT kararları K-2, K-5, K-7);
"Yedek sıra tetiği"; "Sınırlar" ("Bu söz paket onayı, birleştirme ya da canlı izni değildir."). Kişi adı, e-posta, hesap adı ve konuşma
metni yoktur; ikinci onaylayanın 26 Aralık kabulünün yalnız sonucu yazılıdır. Kayıt commit'ten sonra değişmez; sonraki sıradan kararlar ek kayıttır
(`…-02`, `…-03`); yedek sıra tetiği ek kayıt değildir, ayrı adlı dosyadır (`docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md`, F-12). Kayıt kararların FU37
açıklamasına verildiğini (sürümden bağımsız), A-4'ün rev 0.3'e karşı verildiğini (F-13) ve A-4 kaynağının CT · 4Modul aktarımı olduğunu
(F-14) yazar.

**Kimlik satırı (K-5; bu dalda, paket PR'ında).** `module-id-registry.md`'de `MOD-0018-FU35` satırının ardına, FU33 / FU35 biçiminde
(`@102615700:98-99`) yalnız ekleme olarak; ön kontrol satır eklenmeden önce koştu (çıkış 0), keşif rapor dosyasının sha256'sı satırdadır.

**Keşif bulguları (DCP-002; `docs/records/audits/2026-12/mod-0018-fu37/DISCOVERY.txt`, sha256 `6696b73c…`, rapor-sha256 `7ef3d9f5…`,
çıkış 3, taban `102615700`; özet: blueprint 0, sor 0, registry 1, paket 2, gateway 0, görev 6).**
1. Registry `MOD-0018-FU33` ve paket `MOD-0018-FU33-procurement-approval-role-explicit-grants.md`. **Karar: mükerrer değil, sıra bağı.**
   Aynı desen, başka anahtarlar (`procurement.*`); ortak dosyalar `ExplicitGrantOnlyPermissions.cs` ve iki sayı testi (AC-6, A-3).
2. Paket `MOD-0018-FU36-employee-explicit-grant-permission-keys.md`. **Karar: mükerrer değil, sıra bağı.** Başka anahtarlar (`mod0251.*`);
   aynı dosyalar; sıra K-4.
3. Görev: `mvp6-process-pilot-01/CT-QUEUE.tsv` Q230, Q241, Q252, Q309, Q399 ve `pharmacovigilance/work-packs/CT-QUEUE.tsv`
   WP-0230-DL12-L10N. **Karar: ilgisiz.** Eşleşme yalnız genel sözcüklerden.
4. Keşfin dışında elle bakıldı: `hcm-leave/CT-QUEUE.tsv@102615700:10` (DL-0, öncül); MOD-0360-FU02 ve MOD-0156-FU05 (aynı listeye yazan
   işler, F-7) — mükerrer değil, sıra bağı.

## Follow-up Items

- **MOD-0280-FU02 (izleme notu):** `:842` İzin tarafının sonraki sürümünde düzeltilir; `:409`'daki "three keys" sayısı da güncellenir.
  Bu paket o dosyaya yazmaz.
- **MOD-0280-FU02 sonraki dilimleri (K-7):** anahtar adları İzin paketindeki adlarla sabittir; bir dilim adı değiştirirse FU37 satırını
  (liste, testler) da günceller.
- **MOD-0280-FU02 kabulü (A-1):** İzin uçlarının şirket kapsamını daraltmadığı İzin tarafında ölçülür.
- **FU36:** yedek sıra işlerse FU36 AC-11'in yeni sayısı FU36'nın konusudur.
- **FU33, MOD-0360-FU02 DL-4, MOD-0156-FU05 sahipleri (F-7, A-3):** aynı liste ve iki sayı testi; sonra gelen "taban + kendi sayısı" yazar.
- **CT · 4Modul (F-8, F-12):** yedek sıra işlerse tetik dosyası `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md` (içerik ve ölçüm
  karar kaydı 01'in "Yedek sıra tetiği" bölümünde); defter maddesi ikincil. Tetik dosyasının yokluğu = tetik işlemedi.
- **A-2:** ortam başına bakma izni 2–5 Ocak yayınından önce sahibe sorulur.
- **DK-1 raporu:** sahibe gider; temizlik ayrı sahip kararıdır.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` yol `b`; `auth-rbac-gunlugu` `aday`
(`tests/architecture/audit-ledger/Diten.AuthService.md@102615700:12`, `:14`). Rol izni olayları `IRbacAuditRecorder` ile yazılır.

**Bu paket yeni yazma komutu eklemez, var olanı değiştirmez.** Liste değişikliği denetim kaydı üretmez (kod sabiti). Açık atama
`role_permission_granted` (`AssignPermissionCommandHandler.cs@102615700:94-95`; `RoleAuditEvents.cs@102615700:21`), elle geri alma
`role_permission_revoked` (`RevokePermissionCommandHandler.cs@102615700:165`; `RoleAuditEvents.cs@102615700:22`) yazar; iz `aday`dır, bu
paket yeni borç eklemez, var olanı kapatmaz. DK-1 sayımı salt okunurdur, yazma değildir.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

Kayda yazılmayan: token, e-posta, ad-soyad, izin verisi.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — beş İzin işlem anahtarı `ExplicitGrantOnlyPermissions`'a; sayı taban + 5; dört yol testi; gerçek Mongo kiracı sınırı ve kiracı düzeyi satır; dağıtım sırası maddesi; AC-1…AC-9, AC-11, AC-12 | Module Summary, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 tek ve çekirdek dilimdir. E4: kalıcılık ve kiracı sınırı gerçek Mongo'da (K-2), RBAC yolları, denetim kaydı, hata yolları. Dağıtım
kapısı DK-1 dilimin kabulüne girmez; ortam başına ayrı tutulur. Plan satırı bu yazara verilmedi.

## Açık kararlar

**Dilim kapısı:**

| Dilim | Engelleyen |
|---|---|
| DL-1 | Kod kapısı (AC-11: inceleme, «onayla», CT-APR-01, paket PR'ı main'de); kodu yazacak tarafın kabulü (K-6) |
| Dağıtım | DK-1, her ortam için ayrı (paylaşılan dev, staging, canlı) |

**Kararlar (kapandı; birincil kaynak: karar kaydı `docs/records/decisions/2026-12/mod0018-fu37-owner-decisions-01.md`, bu dalda):**

| # | Konu | Karar | Kaynak (karar kaydı birincil; defter ikincil) |
|---|---|---|---|
| K-1 | Kapsam | Beş anahtar yalnız elle verilir; kiracının bütün şirketlerini kapsar. İzin paketi `:842` İzin tarafının sonraki sürümünde düzeltilir (izleme notu) | Karar kaydı K-1 satırı; defter 675 (`:991`, beş ad burada); ikinci onaylayanın 28 Aralık «yayın sırası: tamam» yanıtı yayın sırası kuralına (669, `:985`; adları saymaz); sahibin 28 Aralık «Dördünü de kabul» sözü, FU37 ona "beş İzin yetkisi yalnız elle verilsin" diye sunuldu (674, `:990`, `4003ab53`, aktaran CT · 4Modul); 488, 489 (`:804`, `:805`); ikinci onaylayanın 26 Aralık kabulü (yalnız sonuç, `:991`) |
| K-2 | Kiracı izolasyonu kanıtı | Gerçek Mongo, FU36 kalıbı (AC-5 (iii), S-6); E4 | CT kararı (koordinatör aktarımı, 2026-12-28) |
| K-3 | Zaten verilmiş satırlar | Sayılır ve raporlanır; otomatik silme yok. Paylaşılan dev, staging, canlıya bakmak ayrı sahip izni ister (DK-1) | CT kararı (aynı aktarım) |
| K-4 | Sıra | FU36 önce, FU37 hemen arkasından. Yedek sıra: FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer. **CT · Destek ve CT · 4Modul kararıdır;** sahibin `4003ab53` sözü iş bölümünü kapsar, sırayı değil. Yedek tetik kanıtı: `mod0018-fu37-fallback-order-trigger.md` (F-8, F-12; yokluğu = tetik işlemedi) | Karar kaydı "S" satırı ve "Yedek sıra tetiği"; 673 (`:989`); 674 (`:990`) |
| K-5 | Kimlik satırı | `module-id-registry.md`'de `MOD-0018-FU37` satırı paketle aynı PR'da | CT kararı (aynı aktarım) |
| K-6 | Kodu kim yazar | İkinci onaylayanın tarafı (sahip sözü `4003ab53`); onaylayan paketin yazarı olmaz: paket yazarı hesabı K3, onaylayan K2 hesabı | Karar kaydı "İB" satırı; 674 (`:990`); CT kararı |
| A-4 | Kod PR'ını kim onaylar / birleştirir (F-9) | **KAPANDI (rev 1.0):** kod PR'ını sahip onaylar; CT önerisi (rev 0.3) sahibe bu biçimde sunuldu ve kabul edildi. Birleştirme ayrı söz ister; kod PR'ının onayı birleştirme izni değildir | **Aktarım (F-14):** aktaran CT · 4Modul, 2026-12-28 ('Sahibe iş bölümü bu şekilde sunuldu, kabul etti'); defter maddesi ölçülmedi. Karar kaydı "İB" satırı |
| K-7 | Ad kayması | Adlar İzin paketindeki adlarla sabitlenir; ad değişirse İzin dilimi FU37 satırını da günceller | CT kararı (aynı aktarım) |

**Kalan açık noktalar (karar verilmedi):**

| # | Konu | Not | Sahip |
|---|---|---|---|
| A-1 | "Bütün şirketler" İzin uçlarında | Auth tarafı AC-12 ile ölçülür; İzin uçlarının şirket kapsamını daraltmaması Platform davranışıdır, FU37'de ölçülemez | MOD-0280-FU02 sahibi (kendi kabulünde) |
| A-2 | Ortam başına bakma izni | Paylaşılan dev, staging, canlıda DK-1 sayımı için ayrı sahip izni (karar kaydı K-3); 2–5 Ocak yayınından önce sorulur; verilmezse o ortama Platform kurulmaz | Sahip |
| A-3 | Aynı listeye yazan öteki işlerle sıra | FU33, MOD-0360-FU02 DL-4, MOD-0156-FU05'in FU37'ye göre yeri yazılı değil; taban değişirse AC-6 durdurur | MOD-0018 sahibi |

A-4 kapandı ve yukarıdaki Kararlar tablosuna taşındı.

**Yazarın varsayımları («onayla» ile kesinleşir):** V-1 `const` adları (Module Summary tablosu); V-2 yeni test dosyası ve test adları
(`LeaveActionExplicitGrantPermissionTests.cs`, `LeaveActionExplicitGrantMongoTests.cs`,
`Assigning_the_same_leave_action_key_twice_answers_409_and_writes_nothing_more`,
`A_leave_action_grant_row_is_tenant_wide_and_carries_no_company_field`); V-3 post-deploy maddesinin numarası ve metni. (Rev 0.3'teki V-4,
kimlik satırı ve karar kaydının metni, rev 1.0'da bu dalda yazıldı ve onayın konusu oldu.)

## Ölçülemeyenler

- PR 586'lı Platform'un bugün hangi ortamda koştuğu ve orada `leave.*` satırı olup olmadığı; veritabanına bakılmadı (DK-1, A-2).
- `[HasPermission]` otomatik kaydı modülü boş gönderdiğinde Auth'un `leave.*` satırına hangi `Module` değerini verdiği
  (`PermissionModuleAttribution.Derive`, `Permission.cs@102615700:57`) okunmadı; liste süzgeci ad üzerinden olduğu için sonucu değiştirmez.
- Mongo'daki öğe adlarının sınıf alan adlarıyla birebir olduğu (ad dönüştürme kuralı yok; yalnız `IgnoreExtraElementsConvention`,
  `Persistence/DependencyInjection.cs@102615700:63-67`) kod okumasıyla çıkarıldı; AC-12 (i)'in beklenen kümesini işçi ilk koşuda
  belgeden doğrular, fark varsa durur ve sorar.
- FU36 sonrası test adının tam biçimi (`…_twenty_…`) FU36 kodu yazılınca belli olur; işçi ölçer.
- `if (false)` biçimli sabotajın Auth derleme ayarında hata verip vermediği ölçülmedi; bu yüzden `+ "#"` ve `Guid.Empty` biçimleri seçildi.
- İkinci onaylayanın 26 Aralık kabulünün kendi metni bu yazara verilmedi; yalnız sonucu (`work-ledger.md@ce2307c12:991`) yazıldı.
- İzin paketinin anahtarları hangi dilimle getireceği yalnız dilim adlarından çıkarıldı.
- Defter `chore/ct/mg-ct-03` dalının yerel ucundan okundu (`ce2307c12`; dalın ucu ölçüm sırasında `117a30561`'e ilerledi, `:804`, `:805`,
  `:985`–`:991` satırları aynı, ölçüldü); aynı adlı uzak dal eskidir (`48ce483d0`).
