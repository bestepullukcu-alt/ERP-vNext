# Doğrulama 01 — AUTH-FU03-DL1 bağımsız kod incelemesi

- inceleyen: bağımsız alt ajan (general-purpose, Claude Opus, ipucusuz, salt okunur; işi yazmayan; yazarla aynı oturum değil)
- aralık: 6fa866346a3b780fc38a29a20f7e365c91dec8c2 → a5284200dcef0ebf6ee044222b0640b2e90e378e (tek commit); kod yalnız git nesnelerinden okundu
- tarih: 2026-12-04
- inceleme sorusu: kapsam; üretim farkının doğruluğu ve güvenliği (kapalı tablo, çağıranlar, kiracı); AC-1…AC-12 için gerçek test; silinen satırlar; sızıntı

## Ölçülen (inceleyenin sözüyle, özet)

1. **Kapsam.** `git diff --name-only 6fa866346 a5284200d` 10 yol verir; 10'u da prompt v1.1 İzinli yollarında. Tek üretim dosyası
   ServiceIdentityTokenAudiencePolicy.cs. `git diff --check` 0; eklenen satırlarda BOM / görünmez karakter yok.
2. **Üretim farkı.** Altı satırlık kapalı tablo, her satır ordinal iki eşitlik (Policy.cs:27-33, :53-55): Diten.MDM × AUDIT /
   WORKFLOW / REFERENCE_DATA ve TRUSTED_MDM_REFERENCE_CONSUMER × Diten.Manufacturing / Diten.SupplyChain / Diten.GOAL.
   Diten.MDM × MDM_REF yok, Diten.Procurement yok, joker / önek / harf katlama / yapılandırma yok. Eski "MDM && IsAllowedAudience"
   formülünün yeni hedef kitleyle MDM'ye açacağı kapı kapalı. TryResolveIdentityAudience değişmemiş (:35-51); boş → AUDIT.
   Çağıranlar a5284200d'de okundu: validator :13-14, handler :71-82 (sıra aynı; kiracı izni :84), issuer :26-28, registry
   validator :41-44, reconciler :127, operational :184 / :235 (yeni işlem yok). Başka üretim çağıranı yok (`git grep`).
   Kiracı: izin sorgusu tenant + identity + audience + IsEnabled + !IsDeleted (GrantRepository.cs:16-23); jetondaki tenant_id
   izin bulunduktan sonra (Handler.cs:84-91). A'nın izninin B'ye hizmet ettiği yol bulunmadı.
3. **AC başına test** (hepsi üretim kodunu çalıştırır):
   AC-1 AudiencePolicyTests.cs:45, :49, :94 · AC-2 IssueTests.cs:197, SecurityContractTests.cs:136 · AC-3 MongoTests.cs:230,
   HandlerTests.cs:623, AuditMongoTests.cs:85 · AC-4 HandlerTests.cs:162, :557, :574 · AC-5 HandlerTests.cs:590, :608,
   RegistryValidationTests.cs:234, AudiencePolicyTests.cs:129 · AC-6 SecurityContractTests.cs:87, :111 · AC-7 HandlerTests.cs:650,
   :668, :434 · AC-8 RegistryValidationTests.cs:193, :215, ReconcilerTests.cs:139 · AC-9 RunnerTests.cs:254, :283 (gerçek servis,
   sahte depolar; RunnerHarness değil) · AC-10 IssueTests.cs:164, :232 · AC-11 HandlerTests.cs:705, AuditMongoTests.cs:29, :85;
   MDM regresyonu HandlerTests.cs:18, :68, :86, IssueTests.cs:20 · AC-12 süreç (diff). Gerçek testi olmayan AC yok.
4. **Silinen satırlar.** 1011 ekleme / 8 silme: 3 politika dosyasında (eski formül), 5 AuditMongoTests.cs'de (SeedIdentityAsync /
   SeedGrantAsync'e eski değerlerle aynı varsayılanlı parametre). Hiçbir assertion zayıflamamış.
5. **Sızıntı.** Denetim satırı yalnız clientCode, audience, dayUtc, result (Handler.cs:128, :156); kayıt hata mesajı yalnız sıra
   ve alan adı (RegistryValidator.cs:79-81); politika saf fonksiyon. Sır / hash / jeton yolu bulunmadı.

## Çıkarım (inceleyen ölçmedi)

Test, derleme ve sabotaj koşulmadı; sabotaj kırmızıları kod okunarak çıkarıldı. Kırmızı / yeşil kanıtı CT'nin kayıtlı koşusundadır
(`kanit-01`).

## Bulgular

bulgu: diğer · açık · AC-10'un "işleyici veren reddini 503'e çevirir" yarısı (IssueTests.cs:232) tablo dışı çiftle değil geçersiz PEM'li verenle kurulur. İşleyici çifti verenden önce denetlediği için (Handler.cs:77) tablo dışı çift işleyici üzerinden verene ulaşamaz; iki ret de aynı InvalidOperationException → 503 dalına düşer (Handler.cs:111-113). Pakete aykırı değil; kayıtta böyle yazılır.
bulgu: diğer · açık · Paketin izin verdiği davranış değişiklikleri: kalıcı AllowedAudience = MDM_REF olan bir Diten.MDM kimliği eskiden 409 (PurposeInconsistent), şimdi 403 (AudienceNotPermitted); (Diten.MDM, MDM_REF) beyanının başlatma hatası artık ServiceName alanını adlandırır (RegistryValidator.cs:43-44; RegistryValidationTests.cs:215). İkisi de paketin Validation Rules ve Failure Path tablolarıyla uyumlu.
bulgu: diğer · açık · İncelemede test / sabotaj koşulmadı; kırmızı → yeşil kanıtı ve Mongo testlerinin atlanmadan koştuğu başka kaynaktan doğrulanmalı.

kritik-açık: 0
engelleyici-açık: 0
sonuç: UYGUN

## CT notu

Üçüncü bulgu CT'nin kayıtlı koşusu `kanit-01` ile kapanır: 14 sabotaj CT tarafından bağımsız yeniden uygulandı, sahipli Mongo
(`DITEN_REQUIRE_OWNED_MONGO=1`) ile D1 / D2 / D3 0 atlanan. Birinci ve ikinci bulgu bilgi olarak KABUL.md'ye yazılır.
