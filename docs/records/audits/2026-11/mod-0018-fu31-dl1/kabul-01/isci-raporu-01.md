# MOD-0018-FU31 DL-1 — işçi raporu (SOP §22)

- **Dal:** `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`
- **HEAD:** `295548e8f8c883cb9b2fc29e658040851390fe52` (başlangıç `603802760`; iki yerel commit: `75479b7e9` iş, `295548e8f` test sıkılaştırma)
- **Agent Verdict:** HAZIR — CT kabulüne. Push / PR yok.
- Worktree: `<CT geçici çalışma alanı>` · `git status` temiz.

## 1. Değişen dosyalar
39 dosya; izinli 39 dosyalık listeyle birebir aynı (`git diff --name-only 603802760..HEAD` ile karşılaştırıldı). Korunan yollara dokunulmadı. `git diff --check` temiz. Platform'daki üç dosyada (`_IndexL10n.cshtml`, `AuditLogIndex` en/tr) yalnız `+` satırı var.

## 2. Akış ve hata yolları
- `DefaultRolePermissionTemplate`: `warehouse.outbound-shipments.read`, `EntitlementOnlyViewerPermissions` listesine girdi (43). Yeni `ViewerAutoGrantExcludedPermissions` listesinde yalnız bu anahtar var. `SelectForRole` Viewer dalı ve ürün Viewer planı bu anahtarı dışlıyor. `SelectFor` değişmedi.
- `PutawayPickingPackingEntitlementGrantProfile` saf bir sınıf. Ölçülen tablolar:
  - 20 anahtarlık fikstür: Admin 20 / Viewer 4 / WarehouseSupervisor 20 / ShippingPlanner 6 / WarehouseOperator 7.
  - Üretimdeki 23 anahtar: 23 / 7 / 23 / 9 / 7. Bu, InventoryService `WarehousePermissions.cs` kaynağı okunarak gerçek Mongo'da ölçüldü.
- Depo eşitleme yolu sırası:
  1. Katalog okunur.
  2. Viewer'ın kişisel veri okuması daraltılır (narrowing).
  3. K-3 ve tanım denetimi yapılır.
  4. Admin / Viewer planı uygulanır.
  5. Üç ayrılmış rol çözülür. Aynı adlı sistem dışı rol atlanır, `role_provisioning_skipped` olarak bir kez kaydedilir, istisna atılmaz.
  6. Tamamlama geçişi yapılır (K-C, K-D).
- Hak kaybında (revoke) özel rol atlanır ve kayıt yazılmaz.
- Bileşik özel modüller (composite special module) içinde depo hatası diğer modülleri durdurmaz; hata `RevokeStaleModulesAsync`'ten sonra atılır.
- Denetim (tasarım kaydı 01, K-A…K-D):
  - `RecordOnceAsync` yerel yazımı kesin; hata yukarı taşınır.
  - Platform'a iletim en iyi çaba; yalnız satırı yazan çağrı iletir; iletim hatası Warning olarak loglanır.
  - Silme öncesi kayıt sırası (write-ahead): granted → revoked_k → `TryRemoveByIdAsync` → hızlı denetim. Gerekirse F-3 `role_permission_retraction_not_applied` kaydı yalnız yerel yazılır.
- Ekranlar: üç rolün adı ve açıklaması 7 dilde var (`SharedResource`). Üç ekran köprüsü eklendi. Platform'a en/tr etiketi ve payload satırı eklendi.

## 3. Testler (temel → son)
| Koşu | Temel | Son |
|---|---|---|
| V1 | — | 1575 / 0 / 0 |
| V2 Auth Application | 2939 | 3032 / 0 / 0 (+93) |
| V3 build | — | 0 hata; 5 eski uyarı, hiçbiri benim dosyalarımda değil |
| V4 Web | 91 | build 0 hata, 97 / 0 / 0 (+6) |
| V5 | — | 566 / 0 / 0 |

- Son koşulardan sonra yalnız `PutawayPickingPackingPermissionOnboardingMongoTests` değişti (üç `strict: true`). O sınıf yeniden koşuldu: 13 / 0 / 0, atlanan 0.
- V2 temel koşusundaki kırmızı: kendi düzenlemelerimin kaynak okuyan bir testi kirletmesinden geldi. V1 temelinde aynı test yeşildi.

## 4. Kalıcılık kanıtı
- Mongo testleri kendi açtığı geçici mongod ile koştu: `DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod`, `DITEN_REQUIRE_OWNED_MONGO=1`, veritabanı `diten_auth_fu31_itest`. 27017 kullanılmadı. Atlanan test yok.
- AC-29 (iii): eşzamanlılığı üretimdeki benzersiz indeksler koruyor; gerçek Mongo'da ölçüldü.

## 5. Güvenlik / RBAC / kiracı
- Her sorgu `TenantId` ile sınırlı. `TryRemoveByIdAsync` silmeyi `Id + TenantId` ile yapıyor.
- AC-10 sabotajı (satır başka kiracıya yazılır) 12 test kırmızı.
- Kiracı B'nin grant ve rol kimlikleri artık strict karşılaştırılıyor.
- Yeni izin anahtarı, endpoint, rota, indeks, koleksiyon ya da şema yok. `RoleAuditEvents.Operations` içine yalnız `role_provisioning_skipped` (15) eklendi.

## 6. Sabotajlar
- 58 sabotajın hepsi kırmızı → geri koy → yeşil. Her satırdan sonra ağaç temiz; derleme hatası kırmızı sayılmadı.
- Tablo, her satırın kırmızı test adlarıyla: `auth-fu31-dl1-sabotage-table.md` (bu klasörde).
- İlk toplu koşuda üç satır başarısız oldu:
  - **AC30-ep:** `AC21_AC30_real_mongo` yeşil kaldı. Neden: strict olmayan `Assert.Equivalent`, gerçek koleksiyonda fazla öğeye izin veriyor. Düzeltildi (`295548e8f`), şimdi kırmızı.
  - **AC15:** 10 test kırmızıydı; yalnız beklenen listesinde fazladan `AC21_with_a_custom_WarehouseOperator` vardı. Başarılı yolda Viewer planı eski outbound satırını yine kaldırıyor. Bu yüzden narrowing sırası yalnız hata yollarında (AC-7, AC-8, AC-15) görülebiliyor. Beklenti ölçüme göre düzeltildi.
  - **AC10:** ilk koşuda derleme yerelleştirilmiş bir hatayla düştü, log tutulmadığı için nedeni bilinmiyor. Yeniden koşuda temiz derlendi ve 12 test kırmızı oldu.

## 7. AC durumu
- AC-1…AC-15, AC-17, AC-21…AC-32 ve E-1…E-4, T-1, T-2, T-4 ile iki sabitleme testi: test var, sabotaj kanıtı var (tablo).
- **AC-16:** `pack_approval check --deferred` çıkış kodu 0.
  - Çıktı: "sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-11-16 · dal onayı: insan adımı beklemede…"
  - Paket sha256: `07db37117210ccad6c4525341a5766163cfd5c7cda350b429562d0923e219c35`.
  - AC-16'nın sabotajı CT'nin kabul adımıdır.
- **AC-26 (iv):** DL-2'ye bırakıldı (paket gereği).

## 8. Notlar
- F-4 / F-5 ile MOD-0178 harfleri (de), (dx), (df): AC1-de, AC2-df ve AC3-dx sabotajlarıyla ölçüldü, hepsi kırmızı.
- WAVE-PLANNING `warehouse.waves.*` genel döngüde kalıyor. Profil yalnız modül koduyla tanınıyor; bu bir testle sabitlendi.
- Push, PR, merge, dal değiştirme, stash, reset ve rebase yapılmadı.
