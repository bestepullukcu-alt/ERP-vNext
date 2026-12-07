---
decision_id: MOD0147-D17-SUPPLIER-SCORECARD-UI-01
status: draft
drafted_at_local: 2026-12-03
drafted_by: CT (merkez, Beste adına; LL-3)
decided_by: TBD — Beste (LL-3: "CT taslak hazırlar, Beste onaylar"); modül sahipliği açık (LL-5), sahip Natig kalırsa karar Natig'e de sorulur (TBD)
decision_source: TBD — bu taslağa sahibin sohbetteki cevabı
scope: D-17 (K-168, K-169, K-170) — MOD-0147 Supplier Performance & Risk, tedarikçi karnesi ekranı
measured_against: origin/main @ 9ecce653c (2026-12-03); LL-* kararları çalışma ağacı HEAD aa25421a1'de (henüz main'de değil)
---

> **SUPERSEDED (CT, 2026-12-07) — kararlar MM-1, NN-7… ile verildi.** Bu taslağın soruları (Q-1…Q-9) sahip kararlarıyla kapandı:
> MM-1 (`ct-owner-decisions-2026-12-03-08.md`), NN-6…NN-10 (`…-12-03-09.md`), OO-1…OO-13 (`…-12-03-10.md`), WW-1…WW-12 (`…-12-04-06.md`),
> XX (`…-12-04-07.md`), YY (`…-12-04-08.md`), ZZ (`…-12-04-09.md`); paket D-17e (`origin/main` `approvals.tsv:155`). Bu dosya yalnız tarihsel
> kayıttır; bağlayıcı değildir, silinmez. Ön bilgi bloğu (YAML) bozulmasın diye not onun hemen altındadır.

# MOD-0147 — D-17 tedarikçi karnesi ekranı (sahip kararı TASLAĞI)

**Taslaktır; onay değildir, kod, commit ya da dağıtım izni değildir.** Sahip "evet" derse CT bu taslaktan kesin karar kaydını
üretir ve bu taslak dosyası o commit'te silinir ya da adı değiştirilir (taslak `main`'e çıkmaz; desen
`docs/records/decisions/2026-11/mod0186-docs-path-shipment-bundle-360-repin-owner-decision-01-DRAFT.md`). Karar onaylansa da
kod yalnız yeni paket revizyonu + bağımsız inceleme (CT-APR-02) + onay satırı (CT-APR-01, LL-3: Ali / GMG-ERP) ile başlar.

**D-17 bu satırdır:** `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:56`. MOD-0177 / MOD-0180
paketlerindeki aynı adlı "D-17" ile ilgisi yoktur.

## 1. Sorun (kaynak satırlarıyla)

| # | Kaynak | Ne diyor |
|---|---|---|
| S-1 | `surec-fark-duzeltme-plani-2026-12-01.md:56` | D-17 = K-168, K-169, K-170: "Tedarikçi karnesi ekranı; önce Gateway rotası (integration-agent) ve izin tanımı", taşıyıcı "MOD-0147 sonraki revizyon", etki orta, öncelik orta. |
| S-2 | aynı dosya `:75` | Önerilen sırada D-17 7. grupta (D-07, D-09, D-17, D-06). |
| S-3 | aynı dosya `:3` | K satırlarının kaynak belgesi (BLK-04 / BLK-07 karar listesi) depoda değil; Beste'nin yerel klasöründe. **K-168…K-170'in tek tek ne istediği depodan okunamadı.** |
| S-4 | MOD-0147 paketi (origin/main, sha256 `f1c951bc…aa03`) `:48` | §0.0 v1 tablosu: "UI — none in v1 (backend first, as §9); a scorecard screen is a later revision with 7-language scope". |
| S-5 | paket `:532-534` (§9), `:543-546` (§11) | `shell: none`; ilk dilimde Razor UI, rota, menü, DataTable ya da yerelleştirme yüzeyi yok. Her UI; kiracı kabuğu, kesin alanlar, DataTable kararı, golden reference ve 7 dil kapsamı olan onaylı bir paket revizyonu ister. |
| S-6 | paket `:22-25`, `:65-75` | ready-for-dev (Natig, 2026-10-27): "enabling change" (manifest sağlayıcısı, izin tanımı, Gateway rotası) §0.0 etkinleştirme kapıları kapanmadan yapılmaz. DL-1 birleşmesi hiçbir şeyi açmaz: `ocelot.json`'da `/api/supplier-performance` yok, katalogda `supplychain.supplier-performance.*` yok; CI koruması için `KnownWithoutProvider` girdisi var. |
| S-7 | paket `:77-83` | Etkinleştirme kapıları: DC-02 (SUPPLIER 1.3.0 `main`'de donmuş **ve** MOD-0140 DL-3 uygunluk ucu `main`'de, Gateway üzerinden canlı 200 / 404 `UNKNOWN_SUPPLIER` / 403 ile kanıtlı — "a frozen contract alone is not enough"), PR #198 (karşılandı), bu revizyonun CT-APR-02 + CT-APR-01'i, **MOD-0140 DL-4 `main`'de**, değerlendiren rolde `mdm.legal-entities.read`. |
| S-8 | paket `:584-587` (§15), `:639` (§20) | Gateway değişikliği yalnız `integration-agent` iş paketiyle; "Future UI pack revision if an operator surface is approved". |
| S-9 | `execution/approvals/approvals.tsv:25` | Onay satırı pack `f1c951bc…aa03`, not: "only DL-1, DL-2; start-on-mock §0.0 (1)-(5)". Ekran ya da etkinleştirme için kod yetkisi yok. |
| S-10 | `ct-owner-decisions-2026-12-03-07.md:10` (LL-3), `:12` (LL-5) | LL-3: CT taslak, Beste onay; sonra MOD-0147 yeni revizyon, bağımsız inceleme, Ali (GMG-ERP) onay satırı. LL-5: sahiplik açık; künyede sahip Natig; cevap gelene kadar D-17 yalnız taslak. |

**Özet (çıkarım):** Arka uç v1 (DL-1 oluşturma + dört GET, DL-2 gönderim) `main`'de ve mock üzerinde kabul edildi, ama kullanıcıya
açılmadı: Gateway rotası, katalog izni ve ekran yok. D-17'nin istediği ekran, paketin kendi kuralı gereği hem yeni revizyon hem de
etkinleştirme değişikliği ister; ekran, Web → Gateway (5000) kuralı yüzünden rotasız çalışamaz.

## 2. Etkinleştirme kapılarının bugünkü durumu (yalnız depo kanıtı; canlı ölçüm yapılmadı)

| Kapı (paket `:77-83`) | Depo kanıtı (origin/main `9ecce653c`) | Durum |
|---|---|---|
| SUPPLIER sözleşmesi `main`'de donmuş | `docs/analysis/contracts/supplier.openapi.yaml:30-31`: `version: 1.4.0`, `x-status: FROZEN` (1.3.0 → 1.4.0 yalnız eklemeli, MOD-0140 DL-3) | Karşılandı (depoda) |
| MOD-0140 DL-3 uygunluk ucu `main`'de | `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SuppliersController.cs:51-53` (`GET {supplierId}/eligibility`, `[HasAnyPermission("procurement.suppliers.eligibility.read", "procurement.suppliers.read")]`); `SupplierQueryHandlers.cs:80-86` (404 `UNKNOWN_SUPPLIER`); birleşme PR #459 `84052c60e` (2026-11-25) | Kod `main`'de |
| Uç Gateway'den erişilebilir | `gateway/Diten.ApiGateway/ocelot.json:630-638` `/api/suppliers/{everything}` → 5065 | Rota var; `/eligibility`'yi kapsadığı **çıkarım** |
| Canlı kanıt: Gateway üzerinden gerçek 200 / 404 `UNKNOWN_SUPPLIER` / 403 (Natig P2) | Depoda kayıt bulunamadı. `docs/records/acceptance-reports/2026-11/mvp6-q502-q505-01/CT-DISPOSITION.md`: DL-1/DL-2 "mock üzerinde kabul, canlı bağlantı açık (M7)"; "Canlı Gateway / MDM / MOD-0140 yolu (E4) ölçülmedi" | **Açık** (bu taslakta ölçülmedi) |
| PR #198 (denetim yolu b) | paket `:77-83` "met, PR #198 merged 2026-10-23" | Karşılandı |
| Bu revizyonun CT-APR-02 + CT-APR-01'i | `docs/records/reviews/MOD-0147/2026-10-28-f1c951bc.md`; `approvals.tsv:25` | Mevcut revizyon için var; **yeni revizyon kendi inceleme ve satırını ister** |
| MOD-0140 DL-4 `main`'de (MDM LE doğrulaması, `LEGAL_ENTITY_LOOKUP_FORBIDDEN`) | Procurement `src` altında `LEGAL_ENTITY_LOOKUP_FORBIDDEN` / `LegalEntityLookup` / `mdm.legal-entities` geçmiyor; `git log origin/main --grep` ile MOD-0140 DL-4 commit'i bulunamadı; MOD-0140 paketi `:815` DL-4 tanımı | **Açık** (yokluktan çıkarım) |
| Değerlendiren rolde `mdm.legal-entities.read` | Kiracı rol ataması çalışma zamanı verisi; depodan ölçülemez | Ölçülmedi |
| Etkinleştirme değişikliğinin kendisi | `ocelot.json`'da `supplier-performance` yok; `EnforcedPermissionDeclarationGuardTests.cs:34` `KnownWithoutProvider` girdisi; `SupplyChainCentralAudit.cs:28` "no manifest provider yet" | Yapılmadı (beklendiği gibi) |
| `[HasPermission]` deseni (Çekirdek 3) | `main`'deki `SupplierPerformanceController.cs` modüle özel `SupplierPerformancePermission` özniteliğini kullanıyor. Ev desenine geçiren `5b855c675` (2026-11-25) yalnız `feature/sce/mod-0173-inventory-ledger-valuation` hattında, `main`'de değil (`ct-owner-decisions-2026-11-30-02.md` madde 6) | Hat birleşmesini bekliyor |
| Web ekranı | `frontend/**` altında `supplier-performance` / `SupplierPerformance` ekranı yok (eşleşen `KpiScorecard*` görünümleri EnterpriseStrategy modülüne ait, ilgisiz) | Yok |

## 3. Seçenekler

### Seçenek A — Ekranı kapılardan önce yalnız okuma / taklit verisiyle açmak

Yeni revizyon şimdi; karne listesi + detay ekranı taklit veriyle yazılır, kapılar kapanınca gerçek uca bağlanır.

- Artı: süreç testi ve kullanıcı gözden geçirmesi erken başlar.
- Eksi (paket ve kural kaynaklı): Web servise değil Gateway'e gider (Çekirdek 5); rota kapılardan önce eklenemez (paket `:65-75`),
  dolayısıyla ekran canlıda veri alamaz. İzin katalogda olmadığından UAS-001 gereği sayfa hiçbir kullanıcıya iskelet çizmemeli;
  ekran fiilen ölü kalır (çıkarım). Üretim koduna taklit veri yolu girer; kapılar kapanınca ikinci bir değişiklik ve ikinci
  inceleme turu gerekir (çıkarım).

### Seçenek B — Revizyon şimdi, kod kapılar kapanınca: etkinleştirme dilimi + tam v1 ekranı

Yeni revizyon şimdi yazılır, incelenir ve onaylanır (kod izni değil). Kod iki yeni dilimle, sırayla:
**DL-3 etkinleştirme** (manifest sağlayıcısı + `AddSingleton`, izin tanımları, `KnownWithoutProvider` girdisinin kaldırılması;
Gateway rotası ayrı `integration-agent` iş paketiyle) → **DL-4 ekran** (karne listesi/detay, değerlendirme listesi/detay,
değerlendirme oluşturma ve gönderme — v1 arka ucunun tamamı).

- Artı: paketin kuralıyla birebir; tek inceleme turu; ekran ilk günden gerçek uçla ve gerçek izinle çalışır.
- Eksi: kod, MOD-0140 DL-4 ve canlı kanıt gelene kadar bekler; ikisi de başka sahibin işi (XMC-001).

### Seçenek C — Revizyon şimdi, kod kapılar kapanınca, yalnız okuma ekranı

B ile aynı yol; DL-4 yalnız karne ve değerlendirme okumalarını kapsar; oluşturma/gönderme ekranı sonraki revizyona kalır.

- Artı: daha küçük ekran dilimi.
- Eksi: kapı bağımlılığı B ile aynı (rota ve izin yine gerekir), bekleme süresi kısalmaz (çıkarım). K-168…K-170'in oluşturma
  ekranı isteyip istemediği bilinmiyor (S-3).

## 4. CT önerisi (tek öneri): **Seçenek B**

Gerekçe:

1. Paket ekranı ve etkinleştirmeyi aynı kapılara bağlıyor (`:22-25`, `:77-83`); A bu kapıyı aşamaz, yalnız ölü bir ekran üretir.
2. Kapıların bir kısmı depoda kapandı (sözleşme donmuş, DL-3 ucu `main`'de, PR #198); açık kalanlar MOD-0140 DL-4, canlı kanıt ve
   rol izni. Revizyonu şimdi yazmak, bu kapılar kapandığı gün kodun başlamasını sağlar.
3. v1 arka ucu oluşturma + gönderme + dört GET'i zaten taşıyor (paket `:39-48`); ekranı yalnız okumaya bölmek (C) bir revizyon
   turunu daha doğurur, kazancı yok (çıkarım).
4. Sıra: D-17 kodu LL-4 kod kuyruğunda yok; LL-4'teki işlerin ve hat birleştirmesinin arkasına girer (`5b855c675` ev deseni
   `main`'e ondan sonra ulaşır — DL-3 bu desen üzerine yazılmalı).

## 5. Yeni revizyona girecek kapsam (onaydan sonra paket yazarı yazar; bu taslak paket değildir)

| Konu | Kapsam |
|---|---|
| Künye | `shell: none` → kiracı kabuğu; `form_field_count` ekran alanlarına göre; `status_note` ve `owner` LL-5 sonucuna göre güncellenir. |
| Ekran (§9, §11) | Karne listesi (DataTable kararı: sunucu tarafı sayfalama mı — sözleşmedeki liste parametreleri ölçülerek), karne detayı, değerlendirme listesi/detayı, değerlendirme oluşturma formu (3-4 metrik, ağırlık 25, değer 0..100 — paket §12), gönderme eylemi. Kesin alanlar sözleşme `docs/analysis/contracts/supplier-performance.openapi.yaml`'dan. Golden reference seçimi (TBD). Menü girdisi dinamik menüden. |
| İzin (PKS-001, `permission-key-standard`) | Var olan üç anahtar korunur, yeni anahtar uydurulmaz: `supplychain.supplier-performance.read` (sayfa ve okumalar), `.evaluate` (oluşturma), `.publish` (gönderme). Biçim `module.resource.action`, `evaluate` / `publish` Tier-3 eylemi olarak pakette kayıtlı (§14 `:569-582`). Tanımlar, sağlayıcı ve `KnownWithoutProvider` kaldırma DL-3'te; tek yazıcı MVP-6 CT (D2). Rol ekranı etiket köprüsü: `perm-label.js:54` (`publish`) ve `:57` (`evaluate`) ailelerde var; `_IndexL10n` ve 7 dil rol etiketi satırları ölçülmedi — revizyonda doğrulanır. Atama Roller → İzinler'den; varsayılan rol şablonuna eklenmez (§14). |
| Dil | Kiracı modülü: 7 dil (en, tr, fr, es, zh, ar, ru); biri eksikse dilim bitmemiştir (Çekirdek 4). ar sağdan sola düzen. |
| UAS-001 | `.read` olmayan kullanıcıya sayfa iskeleti, düğme ya da boş tablo çizilmez, yönlendirme yapılmaz; `.evaluate` / `.publish` yoksa ilgili düğmeler çizilmez. |
| Kiracı ve şirket sınırı | Her okuma Tenant + LE ile sınırlı; yabancı kiracı ya da şirketin kaydı 404, varlık bilgisi sızmaz (T-0147-ISO-01, paket `:236`). Ekran detay sayfası yabancı kimlikte 404 gösterir. Silme yok (soft delete kuralı değişmez). |
| Gateway | `/api/supplier-performance` rotası yalnız `integration-agent` iş paketiyle (§15 `:584-587`); `ocelot.json`'a başka kimse dokunmaz. Port §3 tablosundan; uydurulmaz. |
| Testler | Sabotajla kanıtlı: UAS-001 (izinsiz kullanıcıda iskelet yok), yabancı kiracı/LE 404, 7 dil anahtar tamlığı, rota testi (`OcelotConfigurationTests`), izin bildirim koruması (`EnforcedPermissionDeclarationGuardTests` girdisiz geçer). |
| Dışarıda kalan | Risk kısmı (MOD-0216 TPRM sonrası), v1.1 hesaplanan metrikler, MOD-0140 DL-7 / S-5 servis kimliği (`ct-owner-decisions-2026-12-03-01.md` II-6). |

## 6. Sahiplik

- Künye: modül sahibi Natig (`status_note`, paket `:9`; ready-for-dev 2026-10-27). Paketin `owner` alanı
  "supply-chain-execution / control-tower".
- LL-5: merkeze alındığına dair kayıt yok. Karşılaştırma: MOD-0148 için açık devralma kaydı var
  (`ct-owner-decisions-2026-12-02-09.md` FF-1); MOD-0147 için eşi yok.
- D2 (2026-10-26): `supplychain.supplier-performance.*` ve SupplyChain kompozisyonunun tek yazıcısı MVP-6 CT (paket `:56-58`).
  Sahiplik değişirse bu tek yazıcı kuralının da yeniden yazılması gerekir (çıkarım).

## 7. Açık sorular

| # | Soru | Kime |
|---|---|---|
| Q-1 | MOD-0147 merkeze mi alınıyor, Natig'de mi kalıyor? Kalırsa bu kararı Natig de onaylamalı mı? (LL-5) | Beste (TBD) |
| Q-2 | Seçenek B onaylanıyor mu? | Beste (TBD); Q-1'e göre Natig |
| Q-3 | K-168, K-169, K-170 tek tek ne istiyor (yalnız görüntüleme mi, oluşturma/gönderme de mi, dışa aktarma)? Kaynak belge depoda değil. | Beste (TBD) |
| Q-4 | MOD-0140 DL-4 (MDM LE doğrulaması) ne zaman `main`'e girer? XMC-001 ile sorulur. | MOD-0140 tarafı (Cihan / MVP-2, TBD) |
| Q-5 | Canlı kanıt (Gateway üzerinden 200 / 404 `UNKNOWN_SUPPLIER` / 403, M7) kim koşar ve ne zaman? Servisleri çalıştırmak ayrı onay ister. | Beste (TBD) |
| Q-6 | D2 tek yazıcı (MVP-6 CT) sahiplik değişikliğinde kimde kalır? | Beste (TBD) |
| Q-7 | Yeni revizyonun onay satırı: LL-3 "Ali (GMG-ERP)" diyor; mevcut satır `:25` yazan `gmg-10`, onaylayan `bestepullukcu-alt`. Yazan ≠ onaylayan kuralıyla kim yazar, kim onaylar? | Ali (TBD) |
| Q-8 | Ekran için önce bir mockup / BRIEF istenir mi? | Beste (TBD) |
| Q-9 | Golden reference ve DataTable kararı (sunucu tarafı mı, dışa aktarma var mı)? | Revizyonda paket yazarı önerir, Beste karar verir (TBD) |

## 8. Ölçülmeyenler

- Hiçbir servis, Gateway ya da test koşulmadı; canlı uç yanıtı ölçülmedi.
- `_IndexL10n` ve rol ekranı 7 dil etiketleri, sözleşmedeki liste parametreleri ve DataTable uygunluğu okunmadı.
- MOD-0140 DL-4'ün `main` dışındaki bir dalda yazılıp yazılmadığı aranmadı (yalnız `origin/main`).
