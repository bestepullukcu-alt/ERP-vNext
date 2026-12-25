# MOD-0018-FU35 — karar kaydı 01 (2026-12-21): MDM ürün okuma anahtarları — Viewer ve operasyonel rol şablonları

**Sınıf:** CT kaydı — sahip sözünün aktarımı ve paket yazımının yönü. Bu kayıt paket onayı değildir; kod, push, PR, birleştirme ya da kayıt
satırı (registry) izni vermez.

## Kaynak (aktarılan)

- **Aktaran:** CT · Destek, 2026-12-21, CT · Auth'a. Sahip bu sözü bu sohbette doğrudan yazmadı.
- **Sahip:** Ali (Auth sahibi; MOD-0018 sahibi; onaylayıcı listesinde GMG-ERP).
- **Sorulan soru, aynen:** "`mdm.product-master.read` bugün yalnız Admin/Viewer'a gidiyor (BL-592 karar A). Kalıcı çözüm: stok, satın alma,
  reçete ve sevkiyat rol şablonlarına eklensin (küçük Auth işi) mi?"
- **Sahibin cevabı, aynen:** «İkisi de önerin gibi». Bu soru için anlamı: **Evet**. Sorunun öbür maddesi bu kaydın konusu değil.
- **CT · Destek'in ek isteği:** MDM MOD-0290-FU07'nin DL-2 ön koşulu K-16'nın (`mdm.product-identifiers.read` → Viewer'ın hak gerektiren
  okuma kümesi, `EntitlementOnlyViewerPermissions`) aynı işe alınıp alınamayacağını CT ölçsün.

## Kararlar

| # | Karar | Açtığı adım |
|---|---|---|
| 1 | `mdm.product-master.read` stok, satın alma, reçete ve sevkiyat rollerine verilir (sahip sözü). Araç: yeni Auth eki MOD-0018-FU35; FU32 / FU33 / FU34 revize edilmez (CT kararı, aşağıda gerekçe). | Kimlik ön kontrolü + paket taslağı |
| 2 | K-16 aynı pakete alınır, çekirdek dilim DL-1 olarak (CT ölçümü: FU32'den bağımsız, tek satır + testler; ürün profili ve Platform değişmez). K-16'nın kendi sahip izni zaten vardır: `docs/records/decisions/2026-11/mdm-fu07-auth-viewer-xmc001-owner-decision-01.md` (main; "İzin ver, ayrı küçük iş"). | DL-1 |
| 3 | Yöntem (CT önerisi): rol satırları MOD-0018-FU32 DL-1'in çapraz kural tablosuna (`CrossModuleRoleGrantRules`) satır olarak girer; iki hak (ürün modülü + rolün modülü) şartı, rol yaratılmaz, Viewer'a verilmez. Tek düzenek, ikinci kopya yok. | DL-2…DL-6 |

**Neden revizyon değil.** FU32 rev 5.2 (sha256 `d53a023e…`) bu dalda onaylıdır (`execution/approvals/approvals.tsv:173`) ve DL-1 istemi
sabitlenmiştir; FU33 (`8c42a907…`, `:176`) ve FU34 (`67d12298…`, `:174`) profilleri yalnız kendi modüllerinin kapalı kümesini taşır (FU34 YY-2,
pack :95-96). Üçünü revize etmek üç onayı yeniden açar ve FU32 DL-1'i geciktirir.

## Ölçüm (2026-12-21, salt okunur; Auth kodu dal `55b2faeab` = main `de4e93f3b`; MDM / Platform / Inventory main'den)

- **Kimlik ön kontrolü (DCP-002, fail-closed):** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU35 --name "MDM Product
  Read Keys for Viewer and Operational Role Templates" --parent MOD-0018` → `OK  MOD-0018-FU35: proven against Blueprint/registry.`, çıkış 0
  (CT ölçtü; paket yazarı yeniden koştu). `git log --all --oneline -S "MOD-0018-FU35"` → boş. Kayıt satırı yok (açık karar K-1).
- **Keşif:** `docs/records/audits/2026-12/mod-0018-fu35/DISCOVERY.txt` (sha256 `9302f5fc…`, rapor-sha256 `a9046e01…`, çıkış 3). Sınıflandırma:
  MOD-0290 anahtarın üreticisi; MOD-0290-FU06 üretici (manifest beyanı, DL-1 kabul), MOD-0290-FU08 servis kimliğiyle tüketici (kullanıcı rolü
  değil); MOD-0018-FU34 kardeş rol şablonu paketi; MOD-0049, MOD-0167-FU04, MOD-0029-FU02, MDM-007/025/042/045/049, MOD-0290-FU01 ad
  benzerliği; gateway bulguları var olan rotalar; görev Q354 canlı ön koşul, Q477 ilgili ama değişmez, Q327 / TRM-10 / TRM-13 ilgisiz,
  MDM-FU06-DL1 üretici kabulü. Mükerrer iş yok. CT'nin okuması doğrulandı.
- **K-16 — ürün profili kapalı kümesi:** `ProductIdentityLifecycleEntitlementGrantProfile.ValidateExactDeclaredPermissionSet` (`:284-359`) yalnız
  yaşam döngüsü önekleri (`:408-428`), `mdm.items.` (`:297-298`), `mdm.product-master.` (`:299-300`) ve birkaç sabit aileyi denetler;
  `mdm.product-identifiers.*` reddedilmez. DL-1 profili genişletmez; FU07 manifest adımı rol eşitlemesini kırmaz. Bildirilen anahtar genel
  kümeye düşer (`EntitlementPermissionSyncService.cs:703-710`): Admin hepsini, Viewer yalnız `.read`'i alır (`:749-769`).
- **K-16 — Platform listesi:** K-16'nın kendisi Platform istemez. FU07'nin FG / LSKU tanımlayıcı uçları `Enforced` kiracıda Platform'un güvenilir
  kapsam çözümüne `mdm.product-identifiers.read` / `.assign` / `.retire` ile gider (`GetProductIdentifierListHandler.cs:48`,
  `AssignProductIdentifierHandler.cs:54`, `RetireProductIdentifierHandler.cs:39`; `GetGlobalProductsHandler.cs:191-204`); Platform listesinde
  (`TrustedLegalEntityScopeCredentialAuthenticator.cs:15` = 38, `:35-56`, `:97-101`) bu anahtarlar yok → 403 (`TrustedLegalEntityScopeRequestExecutor.cs:68-71`);
  liste ekranında satırlar sessizce gizlenir. Bu FU07 / Platform bulgusudur (üç anahtar, 38 → 41); pakette açık karar K-2.
- **FU31 eşitlemesi ile çapraz satır:** depo yolu yalnız `SourceModuleCode = putaway-picking-packing` satırlarını siler
  (`EntitlementPermissionSyncService.cs:1200`, `IsSourceGrant` `:1540-1542`); `product-item-sku-master` kaynaklı satıra dokunmaz. Çatışma yok.
- **Kim çağırır:** Inventory (depo, sayım, geri çağırma) ürün ana verisini çağıranın tokenıyla okur (`Diten.InventoryService.Infrastructure/DependencyInjection.cs:54-59`,
  `ForwardCallerHeadersHandler.cs:21-27`); Procurement `Permissive` (`Diten.ProcurementService.Persistence/DependencyInjection.cs:70-72`); SupplyChain
  çağırmaz; Manufacturing varsayılan `Permissive` (`Diten.ManufacturingService.Infrastructure/DependencyInjection.cs:31`). Reçete / BOM rolü yok
  (`docs/records/analysis/roles/2026-10-09-canli-rol-onerisi.md:173`).

## Paket

`execution/domains/platform-shared-services/module-packs/MOD-0018-FU35-mdm-product-read-keys-viewer-operational-role-templates.md` (rev 1.0,
`status: ready-for-dev`, "ONAY YOK — KOD İZNİ YOK"). Dilimler: DL-1 K-16 (hemen, FU32'den bağımsız); DL-2 depo ve giden sevkiyat rolleri (FU32 DL-1
main'de); DL-3 sayım (FU32 DL-3); DL-4 geri çağırma (FU32 DL-4); DL-5 `ProcurementManager` (FU33 DL-2); DL-6 `LoadPlanner` (FU34 DL-1). Açık
kararlar K-1…K-6 paketin "Açık kararlar" bölümündedir (kayıt satırı, Platform listesi, reçete satırı, çağırmayan roller, güvenlik incelemesi,
operasyonel rollere tanımlayıcı okuması).

## Sınırlar

- Bu kayıt yalnız yöndür: paket onayı değildir; kod, push, PR, birleştirme ya da kayıt satırı izni değildir. Paket onayı ayrıca bağımsız
  incelemeyi (CT-APR-02), sahibin bu sürüme «onayla» sözünü ve CT-APR-01 satırını ister.
- «İkisi de önerin gibi» sözü yalnız yukarıdaki soruyu kapsar; açık kararların (K-1…K-6) hiçbirini kapsamaz.

Bu kayıt commit'ten sonra değiştirilmez.
