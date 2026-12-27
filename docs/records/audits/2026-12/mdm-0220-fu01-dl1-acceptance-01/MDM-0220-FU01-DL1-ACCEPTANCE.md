---
format: rep-001-v2
module: MOD-0220-FU01
work_package: MDM-0220-FU01-DL1
queue: mdm
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md@65231bb4df0da4930027534492caaaa5d32c5163:485
decision: accepted
completion: WP Done
conditions: -
commit: 20f4655843da12585a689f3fb8444bb5684fb1bb
evidence: docs/records/audits/2026-12/mdm-0220-fu01-dl1/accept-run-5/run-record-v1.json@ab0f5b82a8acbdd3c07f9c79809859bd72c96af9
acceptance_list: docs/records/audits/2026-12/mdm-0220-fu01-dl1-acceptance-01/MDM-0220-FU01-DL1-ACCEPTANCE-LIST.md@7bda42a3637146f8c2abb41f3ddc8a0e40a2f30c
date: 2026-12-21
supersedes: -
verifier: Claude Opus 5.5 (claude-opus-5-5), bağımsız doğrulayıcı alt ajan; kule chore/ct/mdm-ct-02 oturumundan başlatıldı, kodu, testleri, talimatı ve kabul betiğini yazmadı, test, servis ve betik koşmadı
implementer: işçi oturumu local_2a33d5d8 (DTN MDM MOD-0220-FU01 Legal Entity Short Code Lock (worker))
module_pack: execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md@65231bb4df0da4930027534492caaaa5d32c5163
---

# Kabul kaydı — MDM-0220-FU01-DL1

**Karar: kabul (doğrulayıcının kanıt kararı). Tamamlanma: WP Done. Yalnız MOD-0220-FU01 DL-1'i kapsar; Module Done değildir, DL-2 ayrı iştir.**

MOD-0220-FU01 DL-1 şunları getirir:
- tüzel kişi kısa kodunun kalıcı kilidi ve kalıcı rezervasyonu;
- kod verilebilirlik kuralı;
- sürüm ve kod koşullu durum geçişleri;
- etkinleştirme ve güncellemede tek işlem;
- geri doldurma ve tutarlılık ölçümü;
- varsayılan kapalı anahtar;
- denetim.

Bu iş yalnız arka uçtur. Uçları MDM-0220-DL1 onay kapısının arkasındadır.

Sonuç:
- Paketin DL-1 zorunlu ölçütlerinin hepsi tek `run_record` koşusunda (`accept-run-5`) geçti: AC-1…AC-12, AC-15, AC-17…AC-20.
- 20 sabotajın 20'si tuttu.
- Aynı koşunun süzgeçsiz TAM SÜİT adımı iki MdmService süitini yeşil verdi.
- AC-13, AC-14 ve AC-16 DL-2'ye aittir. Listede "N/A — DL-2" olarak yazılıdır.

Liste: `MDM-0220-FU01-DL1-ACCEPTANCE-LIST.md`.

## Dayanak (doğrulayıcının kendi ölçümü)

**Dal ve commit'ler**
- Dal `feature/mdm/mdm-0220-fu01-dl1-r1`, taban `65231bb4d`.
- Kod commit'leri:
  - `d17c8d281`;
  - `94943bb7d`: yalnız işçinin kendi test mongod'unun bekleme süresi (120 s) ve önbelleği (0,25 GB).
- Kırmızı ölçüm commit'leri: accept-run-1…4. Kabul değildir. Kırmızıların nedeni makine yüküdür; run-4 hiç test koşmadı.
- Kanıt commit'i `ab0f5b82a`.
- Koşunun ölçtüğü commit `20f465584`. MdmService ağacı `94943bb7d`, `20f465584` ve `ab0f5b82a`'da aynı.

**Koşu kaydı**
- Çıkış 0, 80 artefakt.
- Doğrulayıcı 80 artefaktın baytını ve sha256'sını kanıt commit'inin baytlarıyla ölçtü: 80/80 eşit. Listede olmayan tek dosya `run-record-v1.json`'un kendisi.

**Paket, talimat ve betik**
- Paket `4688fe91…`, taban ve kanıt commit'inde aynı. Onay satırı: `approvals.tsv:103`.
- Talimat v1.5 `a9a2be62…`, kule commit'i `7b0253170`'te; ebeveyni taban.
- Kabul betiği `07cbe128…`: taban, kanıt commit'i ve kule HEAD'inde aynı blob.

**Testler** (doğrulayıcı TRX'i kendisi saydı; 116 kanıt girdisi, uyuşmazlık 0)
- Süzgeçli taban ve son koşu: app 408/408, api 48/48, mimari 24/24.
- TAM SÜİT, Release:
  - Platform Release derlemesi çıkış 0.
  - app 3271/3271, Failed 0.
  - api 1299 test, 1298 Passed, Failed 0.
  - Tek atlama `S4_Fixture_v11…` (`CONTRACT_LINE_ABSENT`, izinli).
  - `Bl598` testleri ve `First_answer_after_start_is_approved` Passed.
- known_failures çıktılarında YENİ=0.

**Kapsam**
- 209 yol değişti; 179'u kanıt dosyası.
- Kalan 30 yolun (23 src, 7 test) hepsi talimatın İzinli yollarında; silinen dosya yok.
- Korunan 18 dosya blob olarak aynı.
- LegalEntitiesController kapı özniteliği tabanda da, kanıt commit'inde de tam bir kez var.
- Auth, Platform, Inventory, frontend, gateway, `.antigravity` ve `execution/` değişmedi.

**Program.cs sırası**
- Kapı başlatma :645 < FU01 bakım koşucusu :651 < UseSwagger :654.

**Yük**
- Koşudaki 32 adımın en yükseği 11,97.
- MDM sessiz penceresi Destek kararıyla verildi. Betik başlamadan önce 5 dk ortalama 12'nin altına inene kadar beklendi.

## Engellemeyen gözlemler

- `LockLegalEntityShortCodeHandler` iki yeni İngilizce düz metin taşır. Metinler HTTP'ye açık değildir, yalnız koşucunun günlüğüne gider (DÜŞÜK).
- api TRX özet sayacı `notExecuted=0` yazıyor, ama sonuçlarda bir atlama var. Sayılar sonuçlardan alındı.
- `tests/known-failures.tsv:2–3`'teki iki `AuditTrailStandardTests` satırı (BL-615) artık geçiyor (mimari DÜZELDİ=2). Bu düzelme FU01'den gelmiyor; aynı sonuç MDM-0220-DL1 accept-run-2'de de vardı. Dosya kule işidir, ayrı commit'le güncellenir.
- İşçinin açık kayıtları (AK-3, N-1, P-2(d), BL595 port sabiti düzeltmesi, standalone mongod sertleştirmesi, FU08 kesişimi) raporda yazılı. Kabulü değiştirmez.
