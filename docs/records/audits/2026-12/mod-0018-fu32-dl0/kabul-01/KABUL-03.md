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
commit: f1693267bd9841f50cd4bb70fae232e36960e759
evidence: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/kanit-01/run-record-v1.json@f393ce698e154e4c856a9c906ec0e220fef75c29
acceptance_list: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/LISTE-02.md@a87f18508bcb3ecd0ae6533dacba89697ebc1922
date: 2026-12-07
supersedes: docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/KABUL-02.md
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-01 (iki işçi sabotajının CT tarafından bağımsız yeniden uygulanması ve bir CT sabotajı dahil) + main giriş ölçümü kabul-01/main-giris-01.txt
implementer: işçi oturumu local_cb1cef81 (Claude Opus 5.5; prompt PSS-AUTH-FU32-DL0-P v1.1, sha256 eb152e30…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895
---

# Kabul kaydı 01, sürüm 03 — AUTH-FU32-DL0

> **CT kararı (2026-12-07):** `accepted`, `WP Done`. Bu kayıt `kabul-01/KABUL-02.md`'yi (koşullu, 72722c0dd) geçersiz kılar.
> KABUL-02'nin tek koşulu (AC-31: main'e giriş commit'i ve CT · Destek'e canlı kapı bildirimi) karşılandı. Kanıt, kod ağacı ve
> AC-12 / AC-13 / AC-30 sonuçları KABUL-02 ile aynıdır; liste `LISTE-02.md`'dir (yalnız AC-31 satırı değişti).

## Koşulun kapanışı (AC-31)

- **Main'e giriş commit'i:** `ec07cf006580a68f96651fb947e6315981f2bd7d` — PR #497 (`feature/pss/mod-0018-fu32-role-grants-dl0` → main)
  birleştirmesi, 2026-12-07 10:41 UTC. Push ve PR sahibin bu oturumdaki sözüyle («Evet, aç») yapıldı; PR GitHub'da birleştirildi.
- **Ölçüm** (`main-giris-01.txt`): kod commit'i `7c90efe45` main'de; birleştirme ilk ebeveynine göre main'e tam üç dosya getirdi
  (şablon ve iki test dosyası); FU32'nin öteki dilimlerinin yeni dosyaları ve DL-6 (a)'nın anahtarı main'de yok. Yani DL-0, FU32'nin
  öteki dilimlerinden önce ve kendi PR'ıyla girdi.
- **PR dalı:** CI'daki tek kırmızı (`platform-app`, `SpentTimeReadSitesHttpMongoTests`, duvar saatine bağlı test) FU32 ile ilgisizdi;
  düzeltmesi #496 ile main'e girdi. Dal main'i alarak (force yok, `f6ffc50eb`) güncellendi; main'e göre fark yine üç dosyaydı, Auth
  dosyaları `7c90efe45` ile birebir aynıydı ve DL-0 süzgeci 226 / 0 / 0 koştu. CI 40 / 40 yeşil (CT · Destek ölçümü).
- **Canlı kapı bildirimi:** 2026-12-07'de CT · Destek'e gönderildi (MVP-1 sahibine iletilmek üzere): bir ortamda DL-0'ı içeren Auth
  sürümü çalışmadan `crm.account-ship-to.read` taşıyan Platform sürümü (main'den yapılan bütün Platform yayınları) o ortama çıkmaz;
  ikisi aynı anda ya da Auth önce (kayıt 15 karar 17; kayıt 17 koşul 3: yalnız canlı yayın).

## Değişmeyenler

Kapsam, kanıt koşusu (`kanit-01`, 12 / 12), bağımsız inceleme (`dogrulama-01.md`, UYGUN), K-15 sayımı (`k15-sayim-01.md`: yerel 0;
ortak dev / test / canlı ölçülmedi) ve "Sapmalar" ile "Bilinen, kapsam dışı kalanlar" bölümleri KABUL-02'deki gibidir.

Bu kayıt commit'ten sonra değiştirilmez.
