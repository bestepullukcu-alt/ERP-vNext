---
format: rep-001-v2
module: MOD-0021-FU03
work_package: AUDIT-FU03-DL1
queue: audit
evidence_level: E2
required_evidence_level: E2
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md@57d1b48fbadab5b652c8a7937e017831cde0a0a4:852
decision: accepted
completion: WP Done
conditions: -
commit: 0ba015c3a4922a645446c2af28b9cac25787ce37
evidence: docs/records/audits/2026-12/mod-0021-fu03-dl1/kabul-01/kanit-02/run-record-v1.json@7333d7ab70d5837f1916aacef17f60464ad49fd1
acceptance_list: docs/records/audits/2026-12/mod-0021-fu03-dl1/kabul-01/LISTE-02.md@b3a9c18940359068a45b4585c50d8de33ab5ebd2
date: 2026-12-10
supersedes: -
verifier: bağımsız doğrulama alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kabul-01/dogrulama-01.md KOŞULLU, dogrulama-02.md UYGUN) + CT · Denetim kayıtlı koşusu kanit-02 (18/18; CT sabotajları S-A AC-5, S-B AC-1, S-C AC-38, S-D AC-3)
implementer: işçi oturumu local_99eaffb2 (Claude Opus 5.5, effort medium; prompt PSS-AUDIT-FU03-DL1-P v1.3, sha256 3d45c308…; kod commit'i f0c9338ae)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md@57d1b48fbadab5b652c8a7937e017831cde0a0a4
---

# Kabul kaydı 01 — AUDIT-FU03-DL1 (MOD-0021-FU03 DL-1)

> **CT kararı (2026-12-10):** `accepted`, `WP Done`. DL-1, yani MediatR'sız merkezi denetim koşucusu ve ince MediatR
> bağdaştırıcısı (G-a), pakete ve prompt v1.3'e uygun. AC-1, AC-2, AC-3, AC-4, AC-5, AC-24, AC-30 ve AC-38 kanıtla geçti.
> Öteki dilimlerin ölçütleri N/A. Bu kayıt push, PR, birleştirme ya da dağıtım izni değildir; modülü "Module Done" yapmaz.

## Kanıt

- **İşçi kodu:** `f0c9338ae` (dal `feature/pss/mod-0021-fu03-dl1`, taban `57d1b48fb`). 21 dosya değişti, hepsi izinli yollarda.
  10 tür dosyası Core'a birebir taşındı.
- **Koşu `kanit-02`** (betik `audit-fu03-dl1-kanit-02.py`; koşu HEAD'i `0ba015c3a` = işçi kodu + kabul girdileri). 18 adımın 18'i geçti:
  - kapsam ve onay kapısı;
  - kütüphane testleri 39/39, mimari testler 24/24;
  - CRM tam takım 3547/3547;
  - Inventory tam takım: 2214 geçti, 4 atlanan performans testi (kaynakta Skip), 0 başarısız;
  - SupplyChain CentralAudit 14/14 (koşunun kendi replica set'iyle), Procurement CentralAudit 3/3;
  - Platform CentralAuditAppendMongoTests 5/5;
  - dört API'nin Release derlemesi çıkış 0;
  - dört CT sabotajı: her birinde adı verilen test kırmızı oldu, geri alınınca yeşile döndü.
- **İlk koşu `kanit-01`:** 13 adımın 13'ü geçti. Bağımsız doğrulama 01 bunu AC-4 için eksik buldu; `kanit-02` eksiği kapattı.
- **Bağımsız doğrulama:** `dogrulama-01.md` KOŞULLU (AC-4), `dogrulama-02.md` UYGUN.

## CT teknik kararı (DL-3 ve Phase 1.5 dondurması için)

`changedFields` parametresi DL-1'de açılmadı: `CentralAuditEnding` yalnız `Succeeded(Guid? entityId)` ya da `NotSucceeded` verir.
Paketin §3 metni (`Succeeded(entityId, changedFields?)`) ile arasındaki bu fark bilinçlidir. DL-3, parametreyi
`CentralAuditChangedFields` türüyle ekler (G-d). Phase 1.5 dondurma notu bu kararı içermelidir.

## Bilinen, kapsam dışı kalanlar (DL-1'e yüklenmedi)

- **Ortam:** SupplyChain tam takımı şerit Mongo değişkenleri tanımlı olmadan kırmızı (taban da aynı). Procurement tam takımında
  sahipli mongod "Too many open files" ile çöküyor (taban da aynı). İkisi CT · Destek'e ayrı bildirildi.
- **Sonraki dilime öneri:** `classify` istisna atarsa açık olay kaydedicinin yığınında kalıyor (koşucu :60). Eski davranışta da
  böyleydi, gerileme değil. Ancak artık public bir API ve MediatR'sız çağıranlar (PVG) `classify`'ı kendisi veriyor.
- **CT sabotajı olmayanlar:** AC-2 ve AC-30. AC-38'in ölçüm dalı sabotajının (S8) kanıtı yalnız işçi raporunda.
- **Betik notu:** Kanıt betiğinin yeşil denetimi TRX sayacına bakıyor. Atlanan testler sonraki betiklerde sonuç satırlarından da sayılmalı.

Bu kayıt commit'ten sonra değiştirilmez.
