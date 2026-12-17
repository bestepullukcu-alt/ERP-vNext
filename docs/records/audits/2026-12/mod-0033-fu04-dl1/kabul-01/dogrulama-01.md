# AUTH-FU04-DL1 — bağımsız doğrulama 01

- **Kapsam:** `7ae2f6380..1c8d19cd2` (tek kod commit'i, 10 dosya). Sözleşme: MOD-0033-FU04 paketi (b9612b35…), DL-1 bölümü, AC-1…AC-11 ve AC-15; kayıt 04, 05, 08; prompt v1.1.
- **İnceleyen:** bağımsız salt-okunur alt ajan (Claude Opus 5.5, `claude-opus-5-5`), işi yazmayan, ipucusuz; 2026-12-14.
- **Not:** İncelemede test koşulmadı. Test sonuçları `kanit-01`'dedir (23 / 23).

## Sonuç

**UYGUN** — kritik 0 · engelleyici 0 · diğer 4.

## Bulgular (hepsi "diğer", kabulü etkilemez)

1. `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs:741`
   - `Assert.Equal(FromClientCode(EligibilityCode), identity.Id)` bir totolojidir: `NewClient` (:955) kimliği zaten bu değerle kurar.
   - Gerçek ölçüm başka yerlerde yapılıyor:
     - AC-2'nin `sub` ölçümü: `ServiceIdentityTokenIssueTests.cs:283`.
     - Kimliğin koddan türetilmesi: `ServiceClientRegistryReconcilerTests.cs:166`.
   - Öneri: satır silinsin ya da yorumla işaretlensin.
2. `ServiceIdentityTokenAudiencePolicyTests.cs:52-60` — `Pair_table_allows_exactly_the_expected_pairs` sıralı karşılaştırır.
   - Bu, küme eşitliğinden daha sıkıdır; gevşeme yoktur. Beklenen küme farkı +1, −0.
   - Etkisi: `KnownServices` ya da `Audiences` sırası değişirse test, politika değişmeden kırmızıya dönebilir.
   - İleride `SetEquals` düşünülebilir.
3. `ServiceIdentityTokenIssueTests.cs:320` — AC-9'un "ret 503'e eşlenir" yarısı geçersiz PEM ile ölçülür, çift reddiyle değil.
   - Neden: İşleyici çifti (:77) verenden önce denetler, bu yüzden tablo dışı çift işleyiciden verene ulaşamaz.
   - İki ret de aynı `InvalidOperationException` → 503 dalına düşer (işleyici :111-114).
   - Verenin kendi savunması doğrudan çağrıyla ölçülür (:172).
   - FU03'te de aynı not vardı (FU03 kabul-01 doğrulama-01 bulgu 1). Bilgi.
4. `ServiceClientRegistryReconcilerTests.cs:166` — Denetim satırlarında hash olmadığı ölçülüyor, ama uzlaştırıcının döndürdüğü bildirimler hash için taranmıyor.
   - Ham sır kayıt yolunda hiç yoktur; risk düşüktür.
   - Öneri: sonraki turda bildirimlere de `DoesNotContain(hash)` eklenebilir.

## Ölçümler

1. **Üretim değişikliği** paketin DL-1 tanımına birebir uyuyor.
   - Değişen tek üretim dosyası: `ServiceIdentityTokenAudiencePolicy.cs`.
   - Eklenenler:
     - bir sabit (:17);
     - `IsAllowedAudience` içine bir ordinal satır (:24);
     - `IsAllowedPair` içine bir satır (:37), var olan `SupplyChainServiceName` ile.
   - Değişmeyenler:
     - Dört hedef kitle ve altı çift aynen duruyor. Farktaki `-` satırları yalnız `;`'ün taşınmasıdır.
     - `TryResolveIdentityAudience` (:39-55) değişmedi.
     - Çağıranlara dokunulmadı.
   - Joker, önek, harf katlama ve yapılandırma okuması yok.
2. **Test adları:** Beklenen değerlerde gevşeme yok.
   - Yeniden adlandırılan iki testin gövdesi aynı kaldı.
   - Yeni `Audience_list_is_exactly_the_expected_literals` (:164) tamlık ölçütü getiriyor; bu öncekinden daha sıkı.
   - Beklenen kümeler: `AllowedPairs` +1 −0, `Audiences` +1 −0.
   - Sabit sayı varsayımı yok.
3. **Güvenlik**
   - **Kiracı izolasyonu:** Gerçek Mongo'da izin deposu testi var (`ServiceIdentityTokenMongoTests.cs:311`).
   - **Sızıntı:** Sır, hash ve jeton şu yerlerde yok:
     - denetim satırları: `ServiceIdentityTokenHandlerTests.cs:742`, `:930`; `ServiceIdentityTokenAuditMongoTests.cs:159-163`;
     - hata metinleri: `ServiceIdentityTokenHandlerTests.cs:931`; `ServiceClientRegistryValidationTests.cs:294-296`.
   - **Yeni hedef kitleyi alamayan adlar:** Diten.Procurement, Diten.MDM, Diten.Manufacturing, Diten.GOAL, Diten.SupplyChainService, harf ve boşluk türevleri, Treasury, `*` ve boş değer. Bu ret her katmanda ölçülüyor: politika, işleyici, veren, kayıt, işletim.
   - **Yeni kimlik:** Başka hedef kitle alamıyor; Diten.SupplyChain'in MDM_REF çifti de buna dahil (`ServiceIdentityTokenHandlerTests.cs:757`, `:790`).
4. **Kapsam:** `git diff --name-only` tam olarak izinli 10 yolu veriyor. Korunan yollarda değişiklik yok. `git diff --check` temiz.
5. **Davranış değişikliği:** Paketin izin verdiği tek davranış eklendi: Diten.SupplyChain yeni hedef kitle için jeton alabiliyor. Başka değişiklik yok.

## AC başına

| AC | Sonuç | Kanıt |
|---|---|---|
| AC-1 | karşılanıyor | `ServiceIdentityTokenAudiencePolicyTests.cs:26-35`, `:48`, `:52`, `:164`, `:195`, `:209`; fark +1, −0 |
| AC-2 | karşılanıyor | `ServiceIdentityTokenIssueTests.cs:283`; `ServiceIdentityTokenSecurityContractTests.cs:195`; `ServiceIdentityTokenHandlerTests.cs:729` |
| AC-3 | karşılanıyor | `ServiceIdentityTokenHandlerTests.cs:875`; `ServiceIdentityTokenMongoTests.cs:311`; `ServiceIdentityTokenAuditMongoTests.cs:125` |
| AC-4 | karşılanıyor | `ServiceIdentityTokenHandlerTests.cs:757`, `:774`, `:790`; `ServiceIdentityTokenMongoTests.cs:311` |
| AC-5 | karşılanıyor | `ServiceIdentityTokenHandlerTests.cs:826`; `ServiceClientRegistryValidationTests.cs:281` |
| AC-6 | karşılanıyor | `ServiceIdentityTokenHandlerTests.cs:845`; `ServiceClientRegistryValidationTests.cs:301` |
| AC-7 | karşılanıyor | `ServiceIdentityTokenSecurityContractTests.cs:88`, `:121`; `ServiceIdentityTokenAudiencePolicyTests.cs:122` |
| AC-8 | karşılanıyor | `ServiceClientRegistryValidationTests.cs:250`, `:281`; `ServiceClientRegistryReconcilerTests.cs:166`; `ServiceClientOperationalProvisioningRunnerTests.cs:308`, `:337` (gerçek işletim servisi) |
| AC-9 | karşılanıyor | `ServiceIdentityTokenIssueTests.cs:172`, `:320`, `:344` |
| AC-10 | karşılanıyor | `ServiceIdentityTokenAudiencePolicyTests.cs:52`, `:138`; `ServiceIdentityTokenHandlerTests.cs:862`, `:918`; `ServiceIdentityTokenAuditMongoTests.cs:125` (tam takım, Release derlemesi ve Platform sonuçları: `kanit-01`) |
| AC-11 | karşılanıyor | `git diff --name-only 7ae2f6380..1c8d19cd2` = izinli 10 yol |
| AC-15 | karşılanıyor | `-G` farkı yalnız `services/Diten.AuthService/`; Platform doğrulama dosyası farkta yok; `git grep -l` yalnız Auth; SupplyChain'de eşleşme yok |
