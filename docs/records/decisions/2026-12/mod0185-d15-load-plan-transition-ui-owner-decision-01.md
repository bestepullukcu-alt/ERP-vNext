---
decision_id: MOD0185-D15-LOAD-PLAN-TRANSITION-UI-01
status: approved — sahip kararı; paket onayı, iş dağıtımı ya da kod izni değildir
decided_at_local: 2026-12-03
decided_by: Beste (bestepullukcu-alt; MVP-6 / MOD-0185 sahibi)
decision_source: docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-09.md NN-1…NN-5 (sohbet — "D-15 b 2 istesin 3 geçmiş tarihi girilebilsin 4 evet Dl-3 biz geliştireceğiz"); devam kararı docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-11.md PP-3
draft: docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01-DRAFT.md (silinmedi; seçeneklerin ve ölçümlerin gerekçesi orada)
mandate: docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-07.md LL-3
measured_on: origin/main 9ecce653c (2026-12-03)
recorded_by: MVP-6 CT (Beste adına)
binding_text: execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md r3 §32 (DL-3)
---

# MOD-0185 — D-15 (K-043) yük planı durum geçiş ekranı (sahip kararı)

Bu kayıt taslağın (`…-01-DRAFT.md`) §6 sorularına Beste'nin 2026-12-03 cevaplarını bağlar. **Kod izni değildir.** Bağlayıcı metin MOD-0185
r3 §32'dir; r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP;
`ct-owner-decisions-2026-12-03-09.md` NN-9 deseni) olmadan koda dönüşmez. Kod sırası LL-4'tür (`ct-owner-decisions-2026-12-03-07.md`).

**Ad çakışması:** buradaki D-15, `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54` satırındaki düzeltme planı
maddesidir; MOD-0177 ve MOD-0180 paketlerindeki aynı adlı D-15 kararlarıyla ilgisi yoktur.

## 1. Karar

| Soru (taslak §6) | Karar | Kaynak |
|---|---|---|
| S-2 — seçenek | **B:** MOD-0185 r3 yeni dilim **DL-3** tanımlar: `/SupplyChain/Loads` listesinde satır eylemi olarak durum geçişi; DL-3, MOD-0187 DL-2 + MOD-0185 DL-2 ortak PR'ı (SHIPMENT-BUNDLE 3.8.0) birleştikten sonra gelir. A, C ve D seçilmedi (gerekçe taslak §2–§3) | NN-1 |
| S-3 — iptal | **İptalde ek onay penceresi ve zorunlu not**, ekranda ve serviste | NN-2 |
| S-4 — `occurredAt` | **Geçmiş tarih girilebilir.** Varsayılan "şimdi"; gelecek tarih ve alt sınır kuralı paketle hizalanır | NN-3 |
| S-5 — referans okuma izinleri | **Evet:** geçiş yapan rol `supplychain.carriers.read` ve `supplychain.shipments.read` alır; yeni anahtar yok | NN-4 |
| S-7 — geliştiren | **Merkez** | NN-5 |

## 2. r3'teki karşılığı (CT ölçümü, 2026-12-03)

| Karar | r3'te nasıl bağlandı | r3 yeri |
|---|---|---|
| NN-1 | Taslağın R3-1…R3-10, R3-12 ve R3-13 maddeleri kurallara (LU-1…LU-15) ve kabul satırlarına (LUC-1…LUC-13) çevrildi; ROOT-UI-01 DL-3'e bağlandı ve DL-3 kabulüyle kapanır | §32.1, §32.2, §32.5; §29, §30.1, §30.5, §31.3 notları |
| NN-2 | Ekran: Cancelled hedefinde not zorunlu, ardından paylaşılan `window.showConfirm` penceresi; reddedilirse istek gönderilmez. Servis: `targetStatus = Cancelled` iken `note` yok / `null` / yalnız boşluk → **400 `INVALID_REQUEST`** (var olan kod; `LoadWire.TransitionValid`). **Sözleşme etkisi ölçüldü:** şemada `note` isteğe bağlıdır (`shipment-bundle.openapi.yaml:3551-3558`) ve annex ek koşulları kendisinde yazılı iş kuralı sayar, yeni iş kısıtının küçük sürüm uyumluluğunu kanıtlamadığını söyler (`loads-semantics-v3.1.0.md:15`, `:192-196`). Bu yüzden **taslağın R3-11'i ("sözleşme ve servis kodu değişmez") NN-2 ile değişir**: DL-3 kendi SHIPMENT-BUNDLE sürümünü ister — 3.8.0'dan sonraki ilk küçük sürüm (P-5), yeni annex dosyası; şema değişmez, yeni hata kodu yok. Numara ve semver sınıfı CT kararıdır; 3.8.0 ve §31.2 değişmez | LU-4, LU-5, LU-6, §32.4 |
| NN-3 | Varsayılan formun açıldığı an; geçmiş tarih kabul. Annex gelecek ya da geçmiş `occurredAt` için yasak koymaz (`loads-semantics-v3.1.0.md:151`) ve §22 aynısını söyler; bu yüzden **ne serviste ne ekranda gelecek tarih ya da alt sınır yasağı eklenir**. Yasak istenirse annex değişikliğidir (r3 O-185-9) | LU-3, LUC-5 |
| NN-4 | Depoda modüle özgü rol şablonu yok: varsayılan şablonlar Admin (bütün modül izinleri) ve Viewer (yalnız okuma), kiracı kurulumunda bir kez uygulanır; sonra rol içeriğine yönetici karar verir (`EntitlementPermissionSyncService.cs:575-577`; `DefaultRoleTemplateOnceTests.cs:20-21`). r3 Auth kodunu değiştirmez; NN-4'ü üç yerde bağlar: ekran, iki okuma izninden biri yoksa referans okuyan hedefleri (Planned, Tendered, Accepted, Dispatched) listelemez; Web adaptörü aynı durumda 403 döner; canlı tur ve süreç testi rol fikstürü dört izni birlikte tutar. Modül rol şablonu istenirse Auth değişikliğidir (XMC-001; r3 O-185-12) | LU-9, LU-10, LUC-6, LUC-12 |
| NN-5 | Geliştiren merkez; dal ve iş notu CT tarafından ayrıca verilir | §32.8 |

## 3. Bağımlılıklar (taslak §5'in güncel hali)

| # | Bağımlılık | Durum |
|---|---|---|
| B-1 | SHIPMENT-BUNDLE 3.5.1 | `origin/main` `9ecce653c`'de `info.version` 3.5.1 |
| B-2 | 3.6.0 (MOD-0186 DL-6) | yama izlenir, uygulanmadı |
| B-3 | 3.7.0 (MOD-0183 DL-5) | numara atandı, yama yazılmadı |
| B-4 | 3.8.0 = MOD-0187 DL-2 + MOD-0185 DL-2, tek PR | yazılmadı; **DL-3'ün kod kapısı** |
| B-5 | MOD-0185 r2 ve MOD-0187 r2 onay satırları | ikisi de "onay bekliyor — Ali (GMG-ERP)" (`approvals.tsv:120`, `:121`); r2 satırı ile r3 satırının ilişkisi r3 O-185-6 |
| B-6 | LL-4 kod sırası | DL-3, MOD-0187 + MOD-0185 DL-2'den sonra |
| B-7 | D-16 (MOD-0183 taşıyıcı / yük atama) | D-15 teknik olarak D-16'ya bağlı değil (**[Çıkarım]**); aynı hatta sözleşme isterse sürüm sırası CT kararı (r3 O-185-5) |
| B-8 (yeni) | P-5: 3.8.0'dan sonraki ilk küçük sürüm (DL-3 sözleşmesi) | numara atanmadı (ölçüm: 3.8.0 üstünde atanmış numara yok); yama CT işi, servis değişikliğiyle aynı commit'te uygulanır (LL-1 deseni); DocsPathGuard yeniden sabitlemesi ayrı kayıtla (LL-2 deseni) |

## 4. Açık kalanlar

| # | Soru | Kime |
|---|---|---|
| S-1 | K-043'ün özgün isteği yalnız düğmeler mi, geçiş geçmişi ya da not görüntüleme de mi? K-043 metni depoda yok. r3 yalnız geçiş eylemini kapsar (r3 O-185-7) | TBD — Beste |
| S-6 | Açık "Independent UI VER" DL-3 kabulüyle mi kapanır, ayrı mı? (r3 O-185-8) | TBD — Beste |
| S-8 | MOD-0185 r3 onay satırı (CT-APR-01) ve bekleyen r2 satırı (`approvals.tsv:121`) | TBD — Ali (GMG-ERP) |

r3'ün açtığı diğer sorular (O-185-4 semver sınıfı, O-185-5 sürüm numarası, O-185-9 gelecek tarih yasağı, O-185-10 "zorunlu not" tanımı ve
ret kodu, O-185-11 `data_mode`, O-185-12 rol şablonu) paketin §32.9'undadır.

## 5. Sınırlar

Bu kayıt paket, sözleşme, kod, çeviri, izin kataloğu, Gateway ya da onay kaydı değiştirmez. Taslak dosyası silinmez; bu kayıt onun
yerine geçer, ölçüm ve seçenek gerekçesi için taslak okunur. Başka modülün dosyasına dokunan bir gereklilik çıkarsa XMC-001 ile sorulur.
