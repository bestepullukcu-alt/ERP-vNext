---
format: rep-001-v2
module: MOD-0033-FU04
work_package: AUTH-FU04-DL1
queue: auth
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0033-FU04-trusted-supplier-eligibility-consumer-audience.md@7ae2f63806410e134db9be401ef3cd791f028a72:602
decision: accepted
completion: WP Done
conditions: -
commit: 51a9f2a1df6b39ef6173896074c0ae13b41682ef
evidence: docs/records/audits/2026-12/mod-0033-fu04-dl1/kabul-01/kanit-01/run-record-v1.json@4bd9a34e2853099d518e8b959199b3ccb24834ae
acceptance_list: docs/records/audits/2026-12/mod-0033-fu04-dl1/kabul-01/LISTE.md@fd4706563fcc2f58024cf3e81795e6681d3fc853
date: 2026-12-14
supersedes: -
verifier: bağımsız inceleme alt ajanı (Claude Opus 5.5, ipucusuz, salt okunur, işi yazmayan; kayıt kabul-01/dogrulama-01.md) + CT · Auth kayıtlı koşusu kanit-01 (13 sabotajın CT tarafından kendi çapalarıyla bağımsız uygulanması dahil)
implementer: işçi oturumu local_81534d75 (Claude Opus 5.5; prompt PSS-AUTH-FU04-DL1-P v1.1, sha256 281d19d1…)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0033-FU04-trusted-supplier-eligibility-consumer-audience.md@7ae2f63806410e134db9be401ef3cd791f028a72
---

# Kabul kaydı 01 — AUTH-FU04-DL1

> **CT kararı (2026-12-14):** `accepted`, `WP Done`. Kanıtı CT · Auth kendisi koştu; kod incelemesini işi yazmayan bir alt ajan
> yaptı.

MOD-0033-FU04 DL-1 kabul edildi. Paket: rev 3.2, b9612b35…, HIGH, onaylı (approvals.tsv:157, main).

Kapsam:
- Tek üretim dosyası `ServiceIdentityTokenAudiencePolicy.cs` değişti:
  - Yeni hedef kitle `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` eklendi (kayıt 02 K-1, 03 K-2). Alıcısı Procurement.
  - Kapalı çift tablosuna tek satır girdi: (`Diten.SupplyChain`, yeni hedef kitle). Var olan `SupplyChainServiceName` kullanıldı.
  - Var olan dört hedef kitle ve altı çift aynen duruyor.
  - Joker, önek, harf katlama ya da yapılandırmadan genişleme yok.
  - `TryResolveIdentityAudience` değişmedi: boş değer hâlâ `TRUSTED_AUDIT_SOURCE_INGEST`'e çözülüyor.
- Çağıranlar değişmedi; hepsi tabloyu bu tek dosyadan okur: işleyici, doğrulayıcı, veren, kayıt doğrulayıcı, uzlaştırıcı, işletim
  servisi.
- K-3: istemci kodu `svc-supplychain-supplier-eligibility` (kayıt 08, CT dalı `09ca087ba`). DL-1'de bu kod yalnız testlerde
  kullanılır.

DL-1 dilimi paket :602'de tanımlıdır: AC-1…AC-11 ve AC-15, E4. AC-12…AC-14 DL-2'nindir: sahibin koşacağı pilot etkinleştirme,
depoda değişiklik yok. Bu yüzden listede yoktur.

- **Kod:**
  - İşçi dalı `feature/pss/mod-0033-fu04-trusted-supplier-eligibility-consumer-audience-dl1`. Taban `7ae2f6380` (prompt v1.1
    Expected HEAD, main'de, #532 birleştirmesi). Tek kod commit'i: `1c8d19cd2` (10 dosya, +754 −9).
  - Doğrulanan ağaç `51a9f2a1d`'dir: `1c8d19cd2` + yalnız kabul girdileri (`kabul-01/` altında kanıt betiği v01, izinli yollar,
    işçi raporu).
  - Kabul commit'leri CT'nin yerel dalındadır: `chore/ct/auth-fu04-dl1-kabul`. İşçinin dalına dokunulmadı.
  - FU03 DL-1'den farklı olarak taban doğrudan main'dir: iş dalı CT dosyası taşımaz (K-4 "her dal main'den açılır").
- **Kapsam (AC-11):**
  - `git diff --name-only 7ae2f6380..51a9f2a1d`, kanıt dizini dışında 10 dosya verir. Bu, prompt v1.1'in izinli 10 yolunun tamamıdır;
    izinli dışı 0, değişmeyen izinli yol 0. `git diff --check` temiz.
  - Sabotaj: listede olmayan dosya ekleyen sarkık commit izinli dışı diye raporlandı.
- **Alıcı ayrımı (AC-15):**
  - (1) `-G` farkı yalnız `services/Diten.AuthService/` altında 10 yol verir. Platform doğrulama dosyası farkta yoktur.
  - (2) `git grep -l` yalnız aynı 10 Auth dosyasını bulur.
  - Kayıt 04 koşul 7: `services/Diten.SupplyChainService`'te literal eşleşmesi yok (çıkış 1, boş).
- **Kanıt:** Kayıtlı koşu `kanit-01`, kabulün dayandığı tek koşudur.
  - Koşu bilgisi:
    - Araç `run_record.py`, kod ağacı `51a9f2a1d`, betik v01.
    - Ham çıkış 0, `zorunlu geçti 23 / 23`.
    - Zaman: 2026-12-14 13:42–14:38 UTC.
  - İçerik:
    - kapsam (AC-11) ve sabotajı; AC-15;
    - paket onayı: `pack_approval.py check --ref HEAD` çıkış 0, «onaylı — HIGH · onaylayan GMG-ERP · 2026-12-07», paket sha256
      `b9612b35…`. Bir karakteri boşlukla değiştirilmiş sarkık kopyada çıkış 1;
    - D5: Auth API Release derlemesi, 0 hata (5 uyarı, hepsi değişmeyen dosyalarda);
    - testler:
      - D1: Auth Application `~ServiceIdentityTokens` 489 / 0 / 0 (taban 390);
      - D2: ServiceClientRegistry.Tests 183 / 0 / 0 (taban 172);
      - D4: Platform `~TrustedServiceTokenValidation` 33 / 0 / 0; Platform kodu değişmedi;
      - D3: Auth Application tam takım 3480 / 0 / 0 (taban 3381);
      - hepsi sahipli Mongo'da koştu (`DITEN_REQUIRE_OWNED_MONGO=1`), 0 atlanan;
    - 13 sabotaj, işçinin tablosunu izleyerek CT'nin kendi yazdığı metin değişiklikleriyle uygulandı:
      - Her birinde çapa tam bir kez bulundu, derleme hatası olmadı ve adı geçen test kırmızıya döndü.
      - Sonra özgün baytlar geri yazıldı (sha eşit, mtime ileri alındı). Aynı proje / süzgeç yeşile döndü, ağaç temiz kaldı.
      - AC-3 çapası, izin deposundaki iki benzer filtreden yalnız `HasEnabledGrantAsync`'ı seçecek biçimde yazıldı. İşçinin ilk
        denemesindeki çift eşleşme tuzağı burada oluşmadı.
  - `AccountKindAcceptanceHost.Tests` koşulmadı. Prompt v1.1 bunu bilerek dışarıda bırakır: politika sınıfına başvurmaz, servis jetonu
    yolunu sınamaz.
- **Doğrulama:** `dogrulama-01.md`, tek tur (`7ae2f6380..1c8d19cd2`). Sonuç UYGUN: kritik 0, engelleyici 0. Dört "diğer" bulgu var:
  1. `ServiceIdentityTokenHandlerTests.cs:741`'de totoloji bir assert. Gerçek ölçüm `ServiceIdentityTokenIssueTests.cs:283` ve
     `ServiceClientRegistryReconcilerTests.cs:166`'da yapılıyor.
  2. Çift tablosu testi sıralı karşılaştırır. Bu daha sıkıdır, ama sıra değişirse politika değişmeden kırmızı verebilir.
  3. AC-9'un 503 yarısı geçersiz PEM ile sınanır. Tablo dışı çift işleyiciden verene ulaşamaz. FU03'te de aynı not vardı.
  4. Uzlaştırıcı bildirimleri hash için taranmıyor. Ham sır kayıt yolunda yoktur.

  Hiçbiri ölçütü düşürmez; ileride iyileştirme olarak not edilir.
- **Gerekli kanıt seviyesi:** E4 (paket :602). Sağlayan kanıtlar:
  - gerçek, sahipli Mongo: AC-3 kiracı A / B ayrımı; AC-10 denetim satırında sır yok;
  - kiracı sınırı: AC-3 (sabotaj: izin sorgusundan TenantId yüklemi kalkınca kırmızı);
  - hata yolları: AC-4, AC-5, AC-6, AC-7, AC-8, AC-9;
  - denetim: AC-3 red satırı, AC-10 (sızıntı sabotajı).
- **Liste:** `LISTE.md`. Bu WP'nin ölçütleri AC-1…AC-11 ve AC-15; on ikisi de `geçti`.

## Sapmalar

- **Davranış değişikliği:** yalnız paketin istediği. Diten.SupplyChain yeni hedef kitle için jeton alabilir. Başka davranış
  değişmedi (dogrulama-01 ölçüm 5).
- **İşçinin kayda geçen kendi sapmaları** (isci-raporu-01.md "Sapmalar"):
  - AC-3 sabotajının ilk denemesi çapa iki kez eşleştiği için dosyaya dokunmadan durdu. Çapa daraltıldı ve AC-3…AC-10b baştan koşuldu.
  - Yeşil koşu sayıları komşu testleri de seçtiği için kırmızı sayılardan büyüktür.

  Kabul, işçinin tablosuna değil, CT'nin `kanit-01`'deki bağımsız uygulamasına dayanır.
- **Test adı değişiklikleri** (prompt v1.1 izin verir; beklenen değer değişmedi, dogrulama-01 ölçüm 2):
  - `Pair_table_allows_exactly_the_six_pairs` → `Pair_table_allows_exactly_the_expected_pairs`
  - `Audience_list_holds_exactly_the_four_literals` → `Audience_list_holds_each_expected_literal`
- **Prompt'tan sapma:** ölçülmedi.
  - Kalıcı fark yalnız izinli yollardadır.
  - Sabotaj için geçici düzenlenen korunan dosyalar farkta yoktur: doğrulayıcı, işleyici, veren, kayıt doğrulayıcı, işletim servisi,
    izin deposu.

## Bilinen, kapsam dışı kalanlar (kabulü etkilemez)

- **main'e giriş:** İşçi commit'i ve kabul dalı yereldir. Push, PR ve birleştirme sahibin ayrı sözüyle olur. main, Expected HEAD'den
  sonra `efc564020`'a ilerledi; Auth ya da SupplyChain koduna dokunan değişiklik yok (yalnız iki mimari test dosyası).
- **DL-2 (AC-12…AC-14):** Pilot etkinleştirmeyi sahip koşar; DL-1 dağıtıldıktan sonra. K-9 ve K-10 açık.
- **MOD-0360-FU01 DL-2 ile ilişki:** Tedarikçi bağı satırı FU04'ten sonra ayrı küçük bir Auth paketiyle gelir (sahip kararı
  2026-12-14). Bu kayıtla ilgisi yoktur.
- **Kanıt dosyalarında yerel yol:** `006-D5-auth-api-release-build.stdout.txt` derleme uyarılarının mutlak yerel yollarını taşır.
  Gizli bilgi değildir; FU03 DL-1 kabulünde de aynı durum vardı.
- **Modülün bütün olarak kapanışı** (Module Done) bu kaydın konusu değildir.
