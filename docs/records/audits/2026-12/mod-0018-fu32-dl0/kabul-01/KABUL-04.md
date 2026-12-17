---
format: rep-001-v2
module: MOD-0018-FU32
work_package: AUTH-FU32-DL0
queue: auth
evidence_level: E3
required_evidence_level: E3
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895:1173
decision: accepted
completion: WP Done
conditions: -
commit: e7a2e122f8454cbb2c3e37081ccf04a106028d80
evidence: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/kanit-02/run-record-v1.json@54a547b0b3c6681c74302ea49e3138c927887963
acceptance_list: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/LISTE-03.md@b6c696e4aee1977b8ddbb312d1a170e64d9ce9da
date: 2026-12-07
supersedes: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/KABUL-03.md
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-02 (kanit-01'in 12 adımı değişmeden, iki işçi sabotajının CT tarafından bağımsız yeniden uygulanması ve bir CT sabotajı dahil, artı adım 013 AC-31 main giriş ölçümü)
implementer: işçi oturumu local_cb1cef81 (Claude Opus 5.5; prompt PSS-AUTH-FU32-DL0-P v1.1, sha256 eb152e30…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895
---

# Kabul kaydı 01, sürüm 04 — AUTH-FU32-DL0

> **CT kararı (2026-12-07):** `accepted`, `WP Done`. Bu kayıt `kabul-01/KABUL-03.md`'yi (3446d4fd7) geçersiz kılar.
> KABUL-03'ün kararı aynıdır; yalnız AC-31'in kanıtı değişti. `acceptance_record.py check` KABUL-03'e ENGEL verdi: AC-31'in kanıtı
> `main-giris-01.txt` koşu kaydının artefaktı değildi (elle eklenen dosya). Bu kayıtta bütün kanıtlar tek bir koşu kaydındandır.

## Ne değişti

- **Kanıt koşusu `kanit-02`** (`kabul-01/auth-fu32-dl0-kanit-02.py`, kod commit'i `e7a2e122f`, kanıt commit'i `54a547b0b`): `kanit-01`'in
  12 adımı değişmeden yeniden koştu ve geçti; adım 013 (AC-31 main girişi) eklendi. 13 / 13, çıkış 0.
- **Kod commit'i** `e7a2e122f`, `kanit-01`'in kod commit'i `f1693267b`'den yalnız `kabul-01/` altındaki kabul belgeleri ve yeni betikle
  ayrılır; Auth kodu birebir aynıdır (adım 001: `fa6b5d517`'ye göre fark tam olarak üç izinli dosya).
- **Adım 013** şunu ölçtü: `ec07cf006` (PR #497 birleştirmesi) `origin/main`'in atası; kod commit'i `7c90efe45` onun atası; birleştirme
  ilk ebeveynine göre tam olarak üç izinli dosyayı getirdi ve üçü de `7c90efe45` ile bayt bayt aynı; FU32'nin öteki dilimlerinin yeni
  dosyaları ve DL-6 (a)'nın `layout-view` anahtarı main'de yok.
- **Liste** `LISTE-03.md`: satırlar ve sonuçlar `LISTE-02.md` ile aynı; kanıt yolları `kanit-02`'ye taşındı (gösterilen her satır
  `kanit-01`'dekiyle aynı içerikte), AC-31'in kanıtı adım 013'ün çıktısıdır. `main-giris-01.txt` bilgi olarak kalır.

## Değişmeyenler

Kapsam, bağımsız inceleme (`dogrulama-01.md`, UYGUN), K-15 sayımı (`k15-sayim-01.md`: yerel 0; ortak dev / test / canlı ölçülmedi),
canlı kapı bildirimi (2026-12-07, CT · Destek'e) ve KABUL-02'deki "Sapmalar" ile "Bilinen, kapsam dışı kalanlar" bölümleri aynıdır.

Bu kayıt commit'ten sonra değiştirilmez.
