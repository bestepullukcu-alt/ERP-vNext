# MOD-0191 DL-2 — CT canlı tur kaydı (mvp4-mod0191-dl2-01 / canlı tur 01)

- **Tarih:** 2026-12-07, 14:25–14:45 (yerel). **Yürüten:** merkez CT (Beste adına). Hesap girişlerini Beste kendisi yaptı; parola CT'ye
  geçmedi, erişim jetonları geçici klasörde tutuldu, hiçbir çıktıya basılmadı, tur sonunda silindi. Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-PORT-ROUTE-01-safety-stock-5069-gateway.md` §2.4 (C-1…C-9).
  Kayıt yeri sapması: WP `docs/records/audits/2026-12/mod-0191-dl2/canli-tur-01.md` diyor; o klasör DL-2 dalındaki başıboş kabul notudur
  (kabul kaydı S-1, PR'dan önce silinecek). Kayıt CT kabul kaydının yanına konuldu.
- **Sahip kararları:** CCC-50 (yol (b): ayrı kopyadan geçici Gateway, tur sonunda geri alınır), CCC-51 (iki hesap; e-posta kayda yazılmaz),
  CCC-6 (gerçek veri yok, sentetik kayıt). Tur sırasında F-1 için Beste kararı: **(a)** tur kopyasına geçici yama, commit yok.
- **Sonuç:** **GEÇTİ — tek bulgu F-1 (DL-2 kusuru, düzeltme SMALL-01'e).** C-3 ölçülmedi (izinsiz hesap yok).

## 1. Ortam

| Parça | Kaynak | Not |
|---|---|---|
| Gateway 5000 | tur kopyası `C:/Users/Ali/erp-vnext-wt-tour-gw`: MVP-1 hattı `ee02dfe11` + `cherry-pick -x --no-commit d5a383fef` (PORT-ROUTE rotası), `dotnet run --no-build` | filo Gateway'i (watch, ana checkout) tur süresince durduruldu |
| SafetyStock 5069 | tur kopyası `C:/Users/Ali/erp-vnext-wt-tour-ss`: DL-2 ucu `50f3a9c20`; yapılandırma yalnız süreç ortamıyla (adlar: `JwtSettings__*`, `Mongo__ConnectionString`, `Mongo__DatabaseName=diten_safetystock_dev`, `PlatformRegistration__*`, `Mdm__LegalEntitiesUrl`, `Mdm__ProductMasterUrl`) | F-1 sonrası tek satır geçici yama (§3), commit edilmedi, tur sonunda `git checkout` ile geri alındı |
| MDM 5059, Auth 5056, Platform 5057 | filo (ana checkout, watch) | değişmedi |
| Ürün ana verisi | geliştirme köprüsü `127.0.0.1:4010` | SKU `c3d4e5f6-…-0002`, `Active`, birim `EA` |
| Kiracı / şirket | GMG `97c59330…` / tüzel kişi `8d34a525…` (MDM lookup `referenceable: true`) | ikinci kiracı: Default Tenant `00000000-…-0001` |
| Depolar | sentetik GUID (`c9947c65…`, `71d3ab9a…`) | DL-2 kapsam okuyucusu şirketteki tüm serileri kabul eder (`MdmOnlyLegalEntityScopeReader`, geçici Ali kararı) |

Hesaplar: **yapan** (GMG, `sub c5769c62…`), **onaylayan** (GMG, `sub d27fa4a6…`), **kiraci2** (Default Tenant, `sub db2d465b…`). Üç jetonda da
7 `safety-stock.*` izni var. İzinler Auth kataloğunda kayıtlı (`diten_auth_v3.permissions`, 7 belge). E-posta yazılmadı.

## 2. Adımlar (hepsi `http://localhost:5000` üzerinden, aksi yazılmadıkça; kimlikler kısaltıldı)

| # | İstek | Hesap | Sonuç | Beklenen | |
|---|---|---|---|---|---|
| C-1 | `GET 127.0.0.1:5069/health` | — | 200, `migrationK1.state = Completed`, held 0/0 | 200, `Completed` | ✅ |
| C-2 | `GET /api/v1/safety-stock/policies` | kimliksiz | **401** | 401 (404/502 değil) | ✅ |
| C-3 | aynı uç, izinsiz jeton | — | **ölçülmedi** — izinsiz hesap yoktu | 403 | ⏸ |
| C-4 | `POST /policies` | yapan | 201, `Draft` v1 (`860d5a0c…`) | 201 | ✅ |
| C-4 | `POST …/revisions/{r}/submit` | yapan | 200, `InReview` v2 | 200 | ✅ |
| C-4 | `POST …/revisions/{r}/approve` (görev ayrılığı) | yapan | **409** `Policy state or version conflicts.` | ret | ✅ |
| C-4 | `POST …/revisions/{r}/approve` | onaylayan | 200, `Approved` v3 | 200 | ✅ |
| C-4 | `POST …/manual-quantities` (120, 2026-12-07…2027-01-06) | yapan | 201, `Draft` v1, `baseUomId EA` (`17f0465f…`) | 201 | ✅ |
| C-4 | `POST …/manual-quantities/{q}/submit` | yapan | 200, `InReview` v2 | 200 | ✅ |
| C-4 | `POST …/manual-quantities/{q}/approve` (görev ayrılığı) | yapan | **409** `Quantity state or period conflicts.` | ret | ✅ |
| C-4 | `POST …/manual-quantities/{q}/approve` | onaylayan | 200, `Approved` v3 | 200 | ✅ |
| C-5 | `POST …/manual-quantities/{q}/activate` — onaylayan (AC-S14) | onaylayan | **409** | ret | ✅ |
| C-5 | `POST …/manual-quantities/{q}/activate` | yapan | 200, **`Active`** v4 | 200, `Active` | ✅ |
| C-6 | `GET /policies/manual-quantities/effective?sku&warehouse=W1&asOf=2026-12-07` | onaylayan | 200, `quantity 120`, `source Manual`, `recordVersion 4` | `Active` kayıt, `Manual` | ✅ |
| C-6 | ikinci seri (W2) aynı zincir, etkinleştirmeden: effective | onaylayan | **404** | yalnız `Approved` → 404 | ✅ |
| C-7 | `GET /policies/860d5a0c…` | kiraci2 | **404** | 404 | ✅ |
| C-7 | C-6 effective sorgusu | kiraci2 | **404** | 404 | ✅ |
| C-7 | kontrol: aynı politika, aynı kiracı | yapan | 200 (`tenantId 97c59330…`, `state Approved`) | 200 | ✅ |
| C-8 | `OPTIONS /policies` (`Origin: http://localhost:5001`) | — | 204 | Gateway geçirir | ✅ |
| C-8 | `PUT /policies/860d5a0c…` | yapan | **404** | rota yok → 404 | ✅ |
| C-9 | `GET 127.0.0.1:5069/health` | — | 200, `Completed`, held 0/0 (değişmedi) | ayakta | ✅ |

Görev ayrılığı retleri 409 dönüyor (paket "409/403 (paketin kodu)" der); 403 değil. Sentetik kayıtlar `diten_safetystock_dev`'de kaldı (CCC-6).

## 3. Bulgu

**F-1 (DL-2 kusuru — orta):** SafetyStock `Program.cs` Kestrel istek başlığı sınırını yükseltmiyor (varsayılan 32 KB). Filodaki servisler
`builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestHeadersTotalSize = 64 * 1024)` kullanır (ör. Gateway `Program.cs:49`, Inventory
`Program.cs:30`, MDM `Program.cs:84`; Auth, Platform, CRM, HCM, DevEnablement, Manufacturing aynı). Gerçek hesapların jetonları 34–47 KB
(~1000 izin claim'i) → her istek **431**, hem Gateway üzerinden hem doğrudan 5069'a (ölçüldü). Kimliksiz istek (C-2) etkilenmiyor. Servis
testleri küçük jetonla koştuğu için yakalanmadı. Ortam değişkeni (`Kestrel__Limits__MaxRequestHeadersTotalSize`) etkisiz — sınır yalnız
kodla değişiyor (ölçüldü: yeniden başlatma sonrası yine 431).

- **Turda aşma:** Beste kararı (a) — tur kopyasının `Program.cs`'ine yukarıdaki satır eklendi, derlendi, tur koşuldu; commit yok, tur sonunda
  `git checkout` ile geri alındı (`git status` temiz).
- **Düzeltme:** DL-2 dalında, WP-MOD0191-SMALL-01'e ek madde: aynı satır + büyük jetonlu (≥ 40 KB `Authorization`) isteğin 431 değil
  normal yanıt aldığını ölçen bir test; sabotaj: satır kaldırılınca test kırmızı.

## 4. Geri alma (ölçüldü)

- Tur Gateway'i ve tur SafetyStock pencereleri kapatıldı; 5000 ve 5069 boşaldı.
- Filo Gateway'i özgün komutla yeniden açıldı: `cmd /k title Diten ERP - Gateway && cd /d "C:\Users\Ali\erp-vnext\gateway\Diten.ApiGateway" && dotnet watch run --non-interactive --launch-profile http`; 10 sn'de 5000 dinliyor.
- Filo Gateway'inde `GET /api/v1/safety-stock/policies` → 404 (rota hattta yok, beklenen); `GET /api/legal-entities/lookup` → 200.
- 5069 dinlemiyor. Jeton dosyaları silindi.

## 5. Açık kalanlar

- C-3 (izinsiz kullanıcıya 403, UAS-001) ölçülmedi — izinsiz hesapla ayrı kısa ölçüm ya da F-1 düzeltmesinden sonraki turda.
- F-1 düzeltmesi SMALL-01'de; ardından CT kabul kaydının "canlı tur" koşulu kapanır.
- Tur kopyaları (`erp-vnext-wt-tour-gw`, `erp-vnext-wt-tour-ss`) duruyor; silmek Beste onayı ister.
