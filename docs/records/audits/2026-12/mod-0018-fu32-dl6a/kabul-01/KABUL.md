---
format: rep-001-v2
module: MOD-0018-FU32
work_package: AUTH-FU32-DL6A
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895:1151
decision: conditional
completion: yok
conditions: DL-6 (a)'nın main'e giriş commit'i ve FU02 bildirim satırının CT Destek'e iletilmesi (AC-36 (iii)) · CT Auth · 2026-12-14
commit: ce66e0e0a476f2b62edb712c884f22207a6702f3
evidence: docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/kanit-02/run-record-v1.json@453cf7ab5a4c9dbb70c3c534ddee8588aa666f69
acceptance_list: docs/records/audits/2026-12/mod-0018-fu32-dl6a/kabul-01/LISTE-02.md@72e6f0581044ebca991b4002cd9f481e46f05b80
date: 2026-12-07
supersedes: -
verifier: bağımsız inceleme alt ajanı (Claude Opus, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-02 (işçinin dört sabotajının CT tarafından bağımsız yeniden uygulanması, AC-11 sabotajı, pozitif kontrol, CI ve sıra ölçümü dahil)
implementer: işçi oturumu local_0f82e618 (Claude Opus 5.5; prompt PSS-AUTH-FU32-DL6A-P v1.1, sha256 67a26140…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md@fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895
---

# Kabul kaydı 01 — AUTH-FU32-DL6A

> **CT kararı (2026-12-07):** `conditional`, tamamlanma `yok`. Kod, testler, sabotajlar, kapsam, paket onayı, CI satırları ve
> bağımsız inceleme geçti. Tek açık AC-36 (iii): teslim kaydı DL-6 (a)'nın main'e giriş commit'ini yazar ve FU02 bildirim satırını
> CT · Destek'e iletir; ikisi ancak PR birleşince yapılabilir. Push, PR ve birleştirme sahibin sözüyle olur. Birleşince bu kaydı
> geçersiz kılan (supersedes) sonraki kabul kaydı yazılır ve karar `accepted` / `WP Done` olur.

## Ne kabul edildi

- **İşçi commit'i** `0f0cba64a` (dal `feature/pss/mod-0018-fu32-role-grants-dl6a`, taban `ec07cf006`): `warehouse.layout-view.read`
  FU31 depo profilinin bilinen kümesine (doğrudan `KnownKeys` başlatıcısında, kayıt 17 koşul 2) ve `ShippingPlanner` ile
  `WarehouseOperator` şablonlarına eklendi; bilinen küme 23 → 24. FU31'in iki üretim beyanı testi iki durumlu (23 / 7 / 23 / 9 / 7 ya
  da 24 / 8 / 24 / 10 / 8); yeni iddialar `Fu32DepotLayoutViewKeyTests.cs`'te. Dört dosya, hepsi Repo Scope DL-6 (a)'da.
- **Kod commit'i** `ce66e0e0a` = işçi commit'i + yalnız `kabul-01/` altındaki kabul girdileri; Auth kodu birebir aynıdır (kanit-02
  adım 001: `ec07cf006`'ya göre kod farkı tam olarak dört izinli dosya).
- **Kanıt koşusu `kanit-02`** (`kabul-01/auth-fu32-dl6a-kanit-02.py`, kanıt commit'i `453cf7ab5`): 17 / 17, çıkış 0. D1 96, D2 417,
  D3 3381 (0 kaldı, 0 koşmayan, sahipli Mongo), Release 0 hata; pozitif kontrol (FU02 DL-1 benzetimi) yeşil; CT'nin bağımsız yeniden
  uyguladığı S1 / S2 / S3 / S4 ve AC-11 sabotajları adlandırılmış testleri kırmızıya çevirdi, geri koyunca yeşil, ağaç temiz.
- **Bağımsız inceleme** `dogrulama-01.md`: UYGUN, 0 kritik, 0 engelleyici, 4 bilgi notu.

## Sapmalar

- **kanit-01 (15 / 17) yerini kanit-02'ye bıraktı.** İki adım CT betiğinin hatasıyla kaldı, işçinin koduyla değil: 012 pozitif kontrol
  ölçümde yeşildi ama dosya denetimi `git diff --stat`'ın kısalttığı yolu karşılaştırıyordu; 017 AC-11 sabotaj metni kapanış `)`'ını
  yorum satırının içinde bıraktı, derleme hatası kırmızı sayılmadı. kanit-02 yalnız bu iki düzeltmeyle aynı betiktir; düzeltilmiş
  AC-11 sabotajı koşudan önce ayrıca tek başına denendi. kanit-01 değiştirilmeden kayıtta kalır (`9a3eca1ea`).
- **Liste `LISTE-02.md`** (`72e6f0581`) `LISTE.md`'nin (`49086e368`) yerine geçer: satırlar, sonuçlar ve kanıtlar aynı; yalnız "Ne
  kontrol edilir" sütunu paketin ölçüt metninden birebir kopyalandı (`acceptance_record.py check` metnin pakettekiyle aynı olmasını
  ister; LISTE.md kısaltılmış metinle ENGEL aldı).
- **AC-35 (iv) metni ile fark:** profil farkı yeni sabit, `KnownKeys` ve iki şablon satırına ek olarak sabitin iki yorum satırını ve
  `KnownKeys` `<summary>` metninin 23→24 güncellemesini içerir; `ShippingPlanner` eklemesi var olan satırın sonundadır. Davranış
  dışıdır, kanit-02 adım 001 her satırı tek tek listeler (dogrulama-01 bulgu 1). Sapma sayılmadı.

## Bilinen, kapsam dışı kalanlar

- DL-6 (b) (C-11…C-13 Envanter okumaları) bu iş paketinde değildir (kayıt 18 karar 20).
- Atalık ölçümü (`git merge-base --is-ancestor <DL-6 (a)> <FU02 DL-1>`) FU02 DL-1 kabulüne aittir; bu kayıt yalnız bildirim satırını
  iletir (AC-36 (iii)).
- FU02 bildirimi (kayıt 17 koşul 8): FU02 DL-1'de `LayoutViewRead` düz metin sabit olur ve `Implemented` liste gövdesinde yorum
  bulunmaz; FU31 profil testinin ayrıştırıcısı buna bağlıdır. Var olan kiracılar yeni anahtarı bir sonraki kesin hak olayında alır
  (K-19, kayıt 17 koşul 4).
- `Production_declaration_of_23_keys_…` test adları durum 2'de de aynı kalır; paket yeniden adlandırmayı yasaklar.

Bu kayıt commit'ten sonra değiştirilmez.
