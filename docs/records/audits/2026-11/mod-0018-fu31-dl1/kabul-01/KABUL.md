---
format: rep-001-v2
module: MOD-0018-FU31
work_package: AUTH-FU31-DL1
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md@603802760e1cb51eff6e581a1138f7545daa13e3:1016
decision: accepted
completion: WP Done
conditions: -
commit: 3cce9806ebecc2e8ea076d0a87ddca0abfaf2051
evidence: docs/records/audits/2026-11/mod-0018-fu31-dl1/kabul-01/kanit-02/run-record-v1.json@f48df0bce648e2217c287b87ce6fcf05ac885fab
acceptance_list: docs/records/audits/2026-11/mod-0018-fu31-dl1/kabul-01/LISTE-02.md@c7718682b017da097377d1e02a40ed4c8cd82d22
date: 2026-11-17
supersedes: -
verifier: bağımsız doğrulama alt ajanı (Claude Opus, salt okunur, ipucusuz, işi yazmayan; iki tur, kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-02
implementer: işçi oturumu "Yetki · Depo izinleri, ilk parça (işçi)" (Claude Opus; prompt PSS-AUTH-FU31-DL1-P v1.3 ve CT düzeltme turu 1)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md@603802760e1cb51eff6e581a1138f7545daa13e3
---

# Kabul kaydı 01 — AUTH-FU31-DL1

MOD-0018-FU31 DL-1 kabul edildi. Kapsam:

- Viewer, `warehouse.outbound-shipments.read` iznini otomatik almaz.
- `putaway-picking-packing` hak profili ve üç sistem rolü (WarehouseSupervisor, ShippingPlanner, WarehouseOperator) kurulur.
- Güvenli daraltma uygulanır; aynı adlı sistem dışı rol atlanır ve bir kez kaydedilir.
- Yerel denetim kesin, merkezi iletim en iyi çabadır.
- Rol adları 7 dilde, Platform etiketi en/tr.

DL-1 dilimi paket :1016'da tanımlıdır: AC-1…AC-17 ve AC-21…AC-32.

- **Kod:** İşçi dalı `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`, taban `603802760`. Dört kod commit'i var:
  - `75479b7e9` — iş;
  - `295548e8f` — sıkı Mongo iddiaları;
  - `bf9f67944` ve `515abbf6b` — CT düzeltme turu 1.

  Doğrulanan ağaç `3cce9806e`'dir. Bu ağaç, kodun üstüne yalnız kabul girdilerini ekler: `cc7028466` ve `3cce9806e`, ikisi de yalnız `kabul-01/` altında. Kod dosyaları 39'dur ve izinli 39 yolla birebir aynıdır (AC-17).
- **Kanıt:** Kayıtlı koşu `kanit-02` (`run_record.py`, commit `3cce9806e`, ham çıkış 0, `zorunlu geçti 20 / 20`). İçeriği:
  - kapsam denetimi;
  - AC-16: dal onayı okuması çıkış 0; tek karakteri boşlukla değiştirilmiş paket kopyasında çıkış 1;
  - V2: Auth Application tam takım, 3042 geçti / 0 kaldı / 0 atlandı, sahipli Mongo;
  - V3: Auth API Release derlemesi, 0 hata;
  - V4: Web derlemesi ve Governance|RoleAssignments filtresi, 97/0;
  - V5: Platform Audit, 566/0/0;
  - CT'nin işçiden bağımsız seçtiği 12 sabotaj. Her birinde çapa tektir, beklenen testler kırmızıya döner, geri konunca yeşil olur ve ağaç temiz kalır: AC1-de, AC10, R1-4, AC9-ii, AC15, AC28-1, AC31-3, R1-1a, R1-2, AC29-granted, E1, AC14-ar.

  Örneklenmeyen sabotajların kanıtı işçinin tablosudur: `isci-sabotaj-tablosu-01.md` (58 satır) ve `isci-ct-tur1-01.md` (tur 1, 19 satır). Bunlar kayıtlı koşunun parçası değildir; işçinin raporudur.
- **Doğrulama:** `dogrulama-01.md`. Tur 0 KOŞULLU sonuçlandı (kritik 0, engelleyici 0; 13 diğer bulgu, altısı düzeltildi). Tur 1 UYGUN.
- **Gerekli kanıt seviyesi:** E4 (paket :1016). Sağlayan kanıtlar: gerçek Mongo, kiracı yalıtımı, denetim satırları ve hata yolları.
- **Liste:** `LISTE-02.md` geçerli listedir. `LISTE.md` (01) commit'li hâliyle durur ama kullanılmaz; denetimde AC-16/AC-17 kanıtında satır numarası ve AC-18…AC-20'de Nasıl / Beklenen eksikti.
- **Kayıt dışı kalan koşu:** `kanit-01` koşusu, ad listesi eklemek için hiçbir test başlamadan durduruldu. Çıktısı commit edilmedi; yerine `kanit-02` geçer.
- **Açık kalanlar (kabulü etkilemez):**
  - Doğrulama 01 tur 1'in N1 notu: B içerik özetinde `IsDeleted`, `DeletedAt`, `UpdatedAt` yok. DL-2'nin soft delete koşucusunda anlam kazanır, bu yüzden AUTH-FU31-DL2 brifine taşınır.
  - N2–N4 ve tur 0'ın bilgi notları kayıtlıdır.
  - V1 (dar filtre) işçide bir kez `ServiceClientOperationalProvisioning*` anonim pipe testlerinde 5 kararsız kırmızı verdi. Bu işle ilgisizdir; aynı testler V2 tam takımında yeşildir.
- **Kapsam dışı:**
  - DL-2: AC-18…AC-20 ve AC-26 (iv).
  - Modül PR'ı ve birleştirmesi. S-115 dal onayı gereği onay satırı ve inceleme satırları bu PR ile main'e girer ve ikinci kişi birleştirir; sahibin sözü gerekir.
  - Paketin katı onay okuması (main) PR birleşince ölçülür.
  - Modülün bütün olarak kapanışı.
