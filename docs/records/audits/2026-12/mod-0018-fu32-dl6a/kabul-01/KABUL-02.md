---
format: rep-001-v2
module: MOD-0018-FU32
work_package: AUTH-FU32-DL6A
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895:1151
decision: accepted
completion: WP Done
conditions: -
commit: 5629a937994f42e32cb3ec2ffaf569c77603bd17
evidence: docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/kanit-03/run-record-v1.json@62cca7b0febe03db2d8ef8a9b07592e4ae427650
acceptance_list: docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/LISTE-03.md@7cc6a25ccf11bbb5e5dd5178de310da2778d05b3
date: 2026-12-10
supersedes: docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/KABUL.md
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-03 (kanit-02'nin 17 adımı değişmeden, artı adım 018 AC-36 (iii) main giriş ölçümü)
implementer: işçi oturumu local_0f82e618 (Claude Opus 5.5; prompt PSS-AUTH-FU32-DL6A-P v1.1, sha256 67a26140…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895
---

# Kabul kaydı 01, sürüm 02 — AUTH-FU32-DL6A

> **CT kararı (2026-12-10):** `accepted`, `WP Done`. Bu kayıt `kabul-01/KABUL.md`'yi (d17b82e1c, `conditional`) geçersiz kılar.
> KABUL.md'nin tek koşulu (AC-36 (iii): DL-6 (a)'nın main'e giriş commit'i ve FU02 bildirim satırının CT · Destek'e iletilmesi)
> karşılandı.

## Ne değişti

- **Main'e giriş:** PR #516 sahibin bu sohbetteki sözüyle («Evet, aç») açıldı ve 2026-12-08'de birleştirme commit'i
  `e2348b1fa8e407f7c01a1e2c318d73e2d8a1b42e` ile main'e girdi (ebeveynler `cbc9db603`, işçi commit'i `0f0cba64a`).
- **Kanıt koşusu `kanit-03`** (`kabul-01/auth-fu32-dl6a-kanit-03.py`, kod commit'i `5629a9379`, kanıt commit'i `62cca7b0f`): 18 / 18,
  çıkış 0. İlk 17 adım kanit-02 ile aynıdır ve LISTE-02'nin başvurduğu 24 satırın hepsi kanit-03'te bayt bayt aynıdır. Adım 018: işçi
  commit'i birleştirmenin atası, birleştirme origin/main'in (`0bbb6eb33`) atası; birleştirme yalnız izinli dört yolu getirdi ve dördü
  işçiyle bayt eşit; origin/main'de Envanter `Implemented` gövdesi `warehouse.layout-view.read`'i adlandırmıyor (sıra doğru: FU02
  DL-1 bundan sonra girer).
- **FU02 bildirimi** 2026-12-10'da CT · Destek'e iletildi (düz metin sabit, `Implemented` gövdesinde yorum yok, atalık ölçümü
  `git merge-base --is-ancestor 0f0cba64a <FU02 DL-1>`, K-19). Destek aynı gün Beste'nin koşulları geliştiriciye ilettiğini aktardı
  (aktarılan); FU02 DL-1 dalı MVP-1 hattından açıldığı için atalık ölçümü hat main'le eşitlenince FU02 DL-1 kabulünde yapılır.
- **Liste `LISTE-03.md`** (`7cc6a25cc`): LISTE-02'nin satırları; kanıtlar kanit-03'e taşındı, AC-36 `geçti`.
- **Kod commit'i `5629a9379`** = kanit-02'nin kod commit'i `ce66e0e0a` + yalnız `kabul-01/` altında kanit-03 betiği; Auth kodu
  birebir aynıdır (adım 001).

## Önceki kayıttan aynen geçerli olanlar

KABUL.md'nin "Ne kabul edildi", "Sapmalar" ve "Bilinen, kapsam dışı kalanlar" bölümleri değişmeden geçerlidir; bu kayıt yalnız
kararı ve AC-36 (iii)'ün kanıtını değiştirir.

Bu kayıt commit'ten sonra değiştirilmez.
