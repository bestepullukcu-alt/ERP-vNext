# AUTH-FU04-DL1 — işçi raporu (SOP §22)

Prompt PSS-AUTH-FU04-DL1-P v1.1. Başlamadan önce `git show 57e7e40c6:…/AUTH-FU04-DL1-v1.1.md` sha256'sı ölçüldü: `281d19d1…5320`, beklenene eşit.

- **Agent Verdict:** DONE. AC-1…AC-11 ve AC-15 karşılandı. Yalnız yerel commit var; push, PR ya da merge yok.
- **Branch / HEAD:** `feature/pss/mod-0033-fu04-trusted-supplier-eligibility-consumer-audience-dl1` · `1c8d19cd28f16efe03342e98acb19e2ed4f4d637`. Tek commit; ebeveyni Expected HEAD `7ae2f6380`.
- **Worktree:** commit'ten sonra temiz. TRX dosyaları ve öteki test çıktıları scratchpad'e yazıldı, ağaca girmedi.
- **Başlangıç denetimleri:** HEAD, dal ve temizlik beklenenle aynıydı. Politika dosyası FU03 DL-1 sürümündeydi (4 hedef kitle, 6 çift). `pack_approval check` çıkış 0 verdi.

## Değişen dosyalar (AC-11: `git diff --name-only 7ae2f6380..HEAD`; 10 dosya, +754 −9)
1. services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs (tek üretim dosyası)
2. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceClientOperationalProvisioningRunnerTests.cs
3. …/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs
4. …/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs
5. …/ServiceIdentityTokens/ServiceIdentityTokenIssueTests.cs
6. …/ServiceIdentityTokens/ServiceIdentityTokenMongoTests.cs
7. …/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs
8. services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryReconcilerTests.cs
9. …/ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs
10. …/ServiceClientRegistry.Tests/ServiceIdentityTokenAuditMongoTests.cs

On dosyanın hepsi İzinli yollar listesinde. Çağıranlar, izin deposu, appsettings, tools, Procurement, SupplyChain, MDM, Platform, gateway, docs ve execution değişmedi. `git diff --check` temiz.

## Sözleşme akışı (politika değişikliği)
- Yeni `public const TrustedSupplierEligibilityConsumer = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"` eklendi. `IsAllowedAudience` artık beş literal tanıyor; karşılaştırma ordinal.
- `IsAllowedPair` tablosuna tek satır eklendi: `IsPair(serviceName, audience, SupplyChainServiceName, TrustedSupplierEligibilityConsumer)`. Var olan `SupplyChainServiceName` kullanıldı; yeni servis adı sabiti yok. Altı FU03 çifti aynen duruyor.
- `TryResolveIdentityAudience` değişmedi: boş değer yine TRUSTED_AUDIT_SOURCE_INGEST'e çözülüyor.
- Joker, önek eşleşmesi, harf katlama ve yapılandırmadan okuma yok. Yeni izin anahtarı, uç, komut ya da şema yok.

## AC-1: beklenen küme ve hedef kitle farkı (tabana göre)
- **Beklenen çift kümesi:** +1 `("Diten.SupplyChain", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")`, −0.
  - Sıralı listede yeni çift `(Diten.SupplyChain, TRUSTED_MDM_REFERENCE_CONSUMER)` satırından sonra, Diten.GOAL satırından önce duruyor.
- **`Audiences` dizisi:** +1 `"TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"`, −0 (kabul koşulu 2).
- **`KnownServices`:** +`"Diten.SupplyChainService"`. Bu adın izinli çifti yok, bu yüzden beklenen küme değişmez.
- **Ad değişiklikleri (beklenen değer değişmedi):**
  - `Pair_table_allows_exactly_the_six_pairs` → `Pair_table_allows_exactly_the_expected_pairs`
  - `Audience_list_holds_exactly_the_four_literals` → `Audience_list_holds_each_expected_literal`
- **Yeni testler:**
  - `Audience_list_is_exactly_the_expected_literals`: hedef kitle listesini tam eşitlikle ölçer.
  - `Supplier_eligibility_audience_is_refused_to_every_other_service_name`: 16 vaka. Kapsananlar Diten.Procurement, Diten.MDM, Diten.Manufacturing, Diten.GOAL, Diten.SupplyChainService, diten.supplychain ve harf / boşluk / önek türevleri.
  - `Supply_chain_with_a_variant_of_the_supplier_eligibility_literal_is_refused`: 9 vaka.

## Testler (taban → son; her koşuda failed 0, notExecuted 0)
| Koşu | Taban | Son |
|---|---|---|
| DOĞRULA 1 · App `~ServiceIdentityTokens` | 390 | 489 (+99) |
| DOĞRULA 2 · ServiceClientRegistry.Tests | 172 | 183 (+11) |
| DOĞRULA 3 · App tam takım | 3381 | 3480 (+99 = taban + yeni) |
| DOĞRULA 4 · Platform `~TrustedServiceTokenValidation` (düzenlenmedi) | – | 33/33 |
| DOĞRULA 5 · Auth API Release derleme | – | 0 hata, 5 uyarı |

- Release uyarılarının beşi de dokunulmamış dosyalarda:
  - DependencyInjection.cs:33 ve :87 — CS0618
  - ServiceClientIdentityRepository.cs:39 — CS8619
  - ServiceClientOperationalPersistenceRegistration.cs:36 — CS0618
  - TenantPasswordLink.cs:47 — CS8604
- Tabanda kırmızı yoktu. Bilinen boru / FIFO kararsızlığı görülmedi.
- AccountKindAcceptanceHost.Tests prompt gereği koşulmadı. Nedeni: politika sınıfına doğrudan başvurmuyor, servis jetonu yolunu sınamıyor ve CI'da macOS işinde koşuyor.
- Makine yükü: her dotnet komutu, 1 dakikalık yük 12'yi geçtiği sürece bekleyen bir kapı betiğinden geçti. Bazı adımlar 17–21 yükte birkaç dakika bekledi. 15 dakikalık durma sınırına hiç ulaşılmadı.

## Kalıcılık kanıtı (gerçek Mongo)
- Testler `DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod` ve `DITEN_REQUIRE_OWNED_MONGO=1` ile koştu. Hiçbir test atlanmadı (notExecuted 0).
- Yeni Mongo testleri dosyaların kendi veritabanlarını kullandı: `diten_auth_service_identity_itest` ve kayıt projesinin OwnedMongo veritabanı. Yeni veritabanı adı açılmadı; 27017 kullanılmadı.
  - `Supplier_eligibility_client_grants_keep_tenants_apart_for_the_new_audience`: A/B kiracı ayrımını ve Diten.SupplyChain'in iki kimliğini, çapraz yanlış amaçlı izin satırlarıyla birlikte ölçer.
  - `Supplier_eligibility_client_issued_and_denied_rows_carry_its_code_and_audience_and_nothing_secret`: gerçek authAuditLogs satırlarını ölçer.

## Güvenlik / RBAC / kiracı kanıtı
- Kiracılar arası istek 403 alıyor (kayıtlı istisna); jeton verilmiyor; red satırının sonucu tenant-grant-missing.
- Son koşuların log ve .trx dosyaları tarandı: test sırrı, hash ya da jeton metni çıkmadı.
- İşleyicide logger yok. Denetim satırları bellek içi ve gerçek Mongo testlerinde ölçülüyor.
- Kayıt hata mesajları değer taşımıyor; testler bunu doğruluyor.

## Sabotajlar (boz → kırmızı → geri al → yeşil; derleme hatası olan yok)
Her sabotajda iki takım koştu (App `~ServiceIdentityTokens` ve Registry). Geri almadan sonra kırmızı testler yeniden koşuldu ve yeşil döndü. Geri alınan her dosyanın sha256'sı tabana eşit; korunan dosyalar ayrıca `git show HEAD:<dosya>` ile karşılaştırıldı ve eşit çıktı.

| AC | Üretim kodu değişikliği | Kırmızı testler (sayı) | Geri alma sha256 |
|---|---|---|---|
| AC-1a | yeni hedef kitle her servise açıldı | Pair_matrix_… (5), Pair_table_allows_exactly_the_expected_pairs, Supplier_eligibility_audience_is_refused_to_every_other_service_name (16), Other_service_identity_holding_… (7), Issuer_defends_the_first_bounded_pair (6), Operational_service_refuses_a_supplier_eligibility_pair_… (5), Startup_WhenASupplierEligibilityDeclarationIsOutsideTheTable_… (5) = 45 | policy c9adfe8d… |
| AC-1b | IsAllowedPair "Diten.MDM × izinli her hedef kitle"ye döndü | Pair_matrix_… (6), Pair_table_…, Registered_supplier_eligibility_client_…, Supplier_eligibility_* ve FU03 vakaları = 54 | policy c9adfe8d… |
| AC-2 | yeni çift silindi | Registered_supplier_eligibility_client_gets_one_rs256_token_naming_the_procurement_receiver, Supplier_eligibility_client_with_enabled_exact_grant_…, Supplier_eligibility_token_validates_only_…, Operational_service_accepts_the_supplier_eligibility_pair (3), Startup_…AcceptsBoth, Pair_matrix_…, Pair_table_… ve ötekiler = 15 | policy c9adfe8d… |
| AC-3 | grant repo :19 kiracı yüklemi kaldırıldı | Supplier_eligibility_client_grants_keep_tenants_apart_for_the_new_audience, Supplier_eligibility_client_issued_and_denied_rows_…, Reference_client_grants_keep_tenants_apart_…, Fixed_database_enforces_…, Chain_FromBootstrap…, Sanitized_grant_read_… = 7 | b740e832… |
| AC-4 | işleyici :78 eşitlik koşulu kaldırıldı | Supplier_eligibility_identity_asking_another_audience_…_despite_a_matching_grant, Mdm_reference_supply_chain_identity_asking_the_supplier_eligibility_audience_…, Two_supply_chain_identities_each_get_only_their_own_audience_when_crossed, Supply_chain_identity_with_empty_audience_… (2) ve FU02/FU03 vakaları = 16 | 6dd5944a… |
| AC-5 | Diten.Procurement yeni satıra eklendi | Other_service_identity_holding_…(Diten.Procurement), Supplier_eligibility_audience_is_refused_to_every_other_service_name, Pair_matrix_…, Pair_table_…, Issuer_defends_…, Operational_…, Startup_WhenASupplierEligibilityDeclaration… = 7 | policy c9adfe8d… |
| AC-6 | boş değer TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER'a çözüldü | Supply_chain_identity_with_empty_audience_cannot_get_the_supplier_eligibility_audience (2), Empty_persisted_audience_still_resolves_to_the_audit_audience (2), Legacy_missing_or_empty_purpose_remains_audit_only (2) ve ötekiler = 14 | policy c9adfe8d… |
| AC-7 | doğrulayıcı :14 `.Must(IsAllowedAudience)` kaldırıldı, `;` kaldı | Validator_rejects_case_trim_and_multi_audience_drift (13; yeni SUPPLIER_ELIGIBILITY_READ, küçük harf, TRUSTED_SUPPLIER_ELIGIBILITY dahil), Validator_mirrors_transport_boundaries = 14 | 5c78f298… |
| AC-8a | kayıt doğrulayıcı :43-44 atlandı | Startup_WhenASupplierEligibilityDeclarationIsOutsideTheTable_Stops_NamingIndexAndFieldWithoutAValue (6), Startup_WhenADeclaredPairIsOutsideTheTable_… (5) ve 2 FU02 testi = 13 | 33098dc6… |
| AC-8b | işletim :235-236 atlandı | Operational_service_refuses_a_supplier_eligibility_pair_outside_the_table (6), Operational_service_refuses_a_pair_outside_the_table_… (7) = 13. Gerçek servis bellek içi depolarla kuruldu; RunnerHarness kullanılmadı. | dc3c8d37… |
| AC-9 | veren :27 çift denetimi kaldırıldı (Guid.Empty denetimi ve parantez kaldı) | Issuer_defends_the_first_bounded_pair (18; yeni 7 vaka dahil) | 2c799e36… |
| AC-10a | taban çifti silindi (Diten.GOAL × MDM_REF) | Pair_table_allows_exactly_the_expected_pairs, Pair_matrix_… ve GOAL vakaları = 8 | policy c9adfe8d… |
| AC-10b | işleyici :156 Metadata(request.ClientSecret, …) | Supplier_eligibility_denied_audit_row_carries_no_secret, Denied_audit_row_carries_no_secret, Supplier_eligibility_client_with_a_wrong_secret_is_401_…, Supplier_eligibility_client_issued_and_denied_rows_… ve ötekiler = 14 | 6dd5944a… |

## AC durumu
- **AC-1:** karşılandı. Kanıt: matris, tam eşitlik testi ve +1/−0 farkı.
- **AC-2:** karşılandı. Kanıt: RS256, kid, aud, service_name, tenant_id, sub = FromClientCode, iat == nbf, exp − nbf = 300 ve tam on claim.
- **AC-3:** karşılandı. Bellek içi testte 403 ve tenant-grant-missing satırı görüldü; gerçek Mongo'da A/B ayrımı ölçüldü.
- **AC-4:** karşılandı.
- **AC-5:** karşılandı. İşleyici 403 veriyor; (Diten.Procurement, yeni hedef kitle) beyanı başlangıcı durduruyor.
- **AC-6:** karşılandı.
- **AC-7:** karşılandı.
- **AC-8:** karşılandı. İki beyan birlikte doğrulanıyor ve iki kimliğe uzlaşıyor (bir servis adı, iki kimlik). İşletim okuma ve döndürme yeni çifti kabul ediyor, tablo dışı çifti reddediyor.
- **AC-9:** karşılandı.
- **AC-10:** karşılandı.
- **AC-11:** karşılandı.
- **AC-15:** karşılandı.
- AC-12…AC-14 DL-2'nindir (sahip koşar); bu işin parçası değildir.

## pack_approval check
`python3 scripts/pack_approval.py check …MOD-0033-FU04…md --ref HEAD` → «sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-12-07», «çıkış: 0».

## AC-15 çıktıları (B = 7ae2f6380)
1. `git diff --name-only -G "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" B..HEAD -- services` → yukarıdaki 10 dosyanın hepsi, tümü `services/Diten.AuthService/` altında.
2. `git diff --name-only B..HEAD services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs` → boş.
3. `git grep -l "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" HEAD -- services` → yalnız aynı 10 Auth dosyası. Procurement ve SupplyChain'de henüz geçmiyor; bu, izinli küme içinde.
4. Koşul 7: `git grep -n -e "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" HEAD -- services/Diten.SupplyChainService` → eşleşme yok (exit 1). Dolayısıyla ValidAudience ya da JwtSettings:Audience satırı da yok.

## Sapmalar (dürüstçe)
1. **AC-3 sabotajının ilk denemesi tutmadı.** Çapa iki kez eşleşti, çünkü kiracı filtre satırı grant repo :46'da da var. Sürücü dosyaya dokunmadan durdu. Çapa `HasEnabledGrantAsync` imzasını içerecek biçimde daraltıldı ve AC-3…AC-10b baştan koşuldu. AC-1a, AC-1b ve AC-2 ilk koşudandır.
2. **Yeşil koşu sayıları kırmızı sayılardan büyük.** Yeşil koşu `FullyQualifiedName~Sınıf.Yöntem` filtresiyle seçildi; bu filtre aynı önekli komşu testleri de seçer. Hepsi geçti.

Açık kalan: yok. Push ve PR sahibin ayrı sözüyle yapılacak. Kabul (kanıt koşusu, kabul listesi, kabul kaydı) CT · Auth'tadır.
