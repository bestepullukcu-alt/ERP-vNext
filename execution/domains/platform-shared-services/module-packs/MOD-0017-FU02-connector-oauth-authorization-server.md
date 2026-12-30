---
id: MOD-0017-FU02
name: Connector OAuth authorization server
domain: platform-shared-services
service: Diten.AuthService
shell: tenant
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
runtime_code_allowed: false
revision: "r12 — DL-0'ın yayın bekleme kuralı yazıldı (AY-15), metin sadeleşti; tasarım değişmedi. r12 incelenmedi, onay satırı yok"
owner: MOD-0017 / Auth sahibi
author: module-pack-author (taslak)
approver: Auth sahibi (execution/approvals/approvers.tsv, yüksek risk yetkisi var; paketi yazmadı)
risk: HIGH
risk_reason: "Yeni dışa açık giriş kapısı; yeni belirteç türü ve anahtarlar; uzun ömürlü izin kaydı; Auth'a yeni kütüphane; bütün girişlerin kullandığı JWT kütüphanesi yükselir"
branch: docs/auth/mod0017-fu02-connector-oauth (yalnız paket; kod dalı açılmadı)
started: 2026-12-28
target: TBD
form_field_count: 0
parent: MOD-0017
measured_at: "origin/main cdb3af677 (2026-12-28); c47c22d7f'de (2026-12-29) atıf verilen Auth, Gateway, Platform güvenlik ve Web giriş dosyaları değişmedi"
---

# MOD-0017-FU02 — Bağlayıcı için OAuth yetkilendirme sunucusu

> **`ready-for-dev`, yalnız DL-0 için. Bu durum kod izni vermez** (`runtime_code_allowed: false`). DL-0 kodu için bu sürümün bağımsız incelemesi ve onay satırı gerekir; öteki dilimler yeni paket sürümü ve yeni onay ister. Kod iddiaları
> `cdb3af677` okunarak, kütüphane iddiaları OpenIddict 7.10.1 kaynağı okunarak yazıldı. Yalnız paket geri yüklemesi (`dotnet restore`) ölçüldü (Bölüm 7.1); hiçbir şey derlenmedi, hiçbir test koşulmadı.
>
> **İlk onay yalnız DL-0 için istenebilir.** DL-0 kapı kapalıyken çalışır, dışarıya uç açmaz ve iş sahibine sorulan soruları (AK-S) beklemez. **Onay, hemen başlama izni değildir:** kod, MOD-0018-FU36 kodu ana dala girince başlar (AY-1). Onay satırının notuna aynen yazılır:
> «Yalnız DL-0. Kapı kapalıdır, dışarıya uç açılmaz. Kod, MOD-0018-FU36 kodu ana dala girmeden başlamaz. Ana dala, Çalışan'ın (MOD-0251) ilk yayın sürümü belirlenmeden (yayın commit'i ya da etiketi yazılı), ana dalda yayınlanmamış başka Auth işi varken ve geri alma provası ile bütün giriş yolları (parola, MFA, yenileme, çıkış, mobil) yeşil olmadan girmez (AC-41, AC-59). DL-1 … DL-4 ve koşullu DL-5 bu onayın dışındadır; denemenin sonucu, Bölüm 18'deki dilim koşulları, yeni paket sürümü ve yeni onay ister.
> DL-0 kendi yayınında çıkar; DL-1 ile aynı yayına konmaz. DL-0 birleşince, yayını çıkana kadar başka Auth işi ana dala girmez; bu süre en çok iki gündür. DL-0 birleşeceği sırada hazır bekleyen MOD-0018-FU36, MOD-0360-FU03 ya da dizin servis işi (Ö-3) varsa önce o girer. Acil güvenlik düzeltmesi bu kuralın dışındadır. Yayın iki günde çıkmazsa DL-0 geri alınır. DL-0 canlıya, Çalışan'ın ilk canlı sürümünden sonra çıkar.
> Bu onay, `ProductIdentityEntitlementReconciliationCommandContractTests.cs` içindeki kapalı yazıcı listesine ve `AddPersistence` özetine DL-0'ın elle ve gerekçesiyle eklediği satırlar için sahip düzeltmesi sayılır; başka satır değişmez. whole_pack yok.»
>
> **Onaylayanın görmesi için, bedel:** DL-0'ın birleştiği an ile yayını arasında Auth'un ana dalı başka işe **kapalıdır, en çok iki gün** (AY-15). Öteki Auth işleri bu sürede yazılır ve incelenir ama birleşmez; acil güvenlik düzeltmesi beklemez. İki günde yayın çıkmazsa DL-0 geri alınır ve
> öteki işler sürer. DL-0 bu yüzden ancak yayın günü belli olunca birleştirilir.
>
> **Onaylayanın görmesi için, test kayıtları:** kapalı yazıcı listesinin test dosyası Auth'taki yetki ve oturum yazılarını sabitler ve sahip düzeltmesi olmadan değiştirilemez. DL-0 ve DL-1 onu kaçınılmaz olarak değiştirir (Bölüm 17.2). DL-1 ve DL-3'ün onay notuna aynı cümle kendi dilim adıyla yazılır.
>
> `SK` = iş sahibinin kararı, `AY` = Auth sahibinin yön kararı (paket onayı, ana dala alma ya da canlı izni değildir), `KR` = önceden alınmış karar, `CT` = Control Tower önerisi (Auth sahibi itiraz edebilir), `AK` = açık karar (Bölüm 20).

**Dilimler ve neyi bekledikleri**

| Dilim | Ne verir | Neyi bekler | Beklemediği |
|---|---|---|---|
| **DL-0** | Kütüphane denemesi, depo uyarlayıcıları ve kapalı kapı: yeni yollar Auth'ta 404 verir, kullanıcı bir şey görmez. JWT kütüphanesi burada yükselir | bu paketin onayı; MOD-0018-FU36 kodu ana dalda (AY-1). **Birleştirme** için ayrıca: Çalışan'ın ilk yayın sürümü belirlendi (AY-6), ana dalda yayınlanmamış başka Auth işi yok (AY-8), hazır bekleyen sıradaki Auth işi önce girdi (AY-15), geri alma provası ve bütün giriş yolları yeşil (AY-8). **Yayın** için: AY-2; birleşmeden sonra en çok iki gün (AY-15) | Ö-3 dizin çifti (AY-7), MOD-0360-FU03, Gateway, Web, integration-agent |
| **DL-1** | Bir **insan** test hesabı uçtan uca bağlanır: giriş → izin ekranı → belirteç → yenileme. MCP sunucusunun her çağrıda sorduğu durum ucu | DL-0 ana dalda ve denemesi yazılı (yayını DL-0'ınkinden ayrı ve sonradır); MOD-0360-FU03 (AY-1); **yeni servis kimliği satırı için Auth sahibinin ayrı onayı** (AY-12); AK-S3, AK-S4, AK-S6; integration-agent'ın tek rotası | ajan hesabı paketi, MCP sunucusu, dışa açık adres |
| **DL-2** | **Ajan** hesabı bağlanır | DL-1; MOD-0360-FU04 DL-1, DL-2 ve DL-3 (taslak, ana dalda yok); ajanın okuma anahtarının izin listesine girmesi (bugünkü yeri MOD-0024-FU04 DL-4; zinciri ve öneri Bölüm 7) | DL-3 |
| **DL-3** | "Bağlı uygulamalar": kullanıcı ve yönetici bir iznin bağlantısını tek adımda keser | DL-1; iki bölümün çizimi (AK-S2) | DL-2 |
| **DL-4** | İstemci elle tanımlanmadan bağlanır (dinamik kayıt) | DL-1; AK-A6 | DL-2, DL-3 |

**Koşullu DL-5** (belirteç değişimi) yalnız AK-A10'a "evet" denirse açılır; bugün teslim dilimi değildir ve hiçbir dilimi bekletmez.

DL-1 test istemcisi ve test kaynağıyla kapanır. **Gerçek** bir yapay zekâ istemcisiyle deneme ayrıca MCP sunucusunun dışa açılmasını (**MOD-0024-FU04** DL-3,
taslak) ve dışarıdan ulaşılan bir HTTPS adresi ister. MOD-0024-FU04'ün ilk dilimleri yalnız kendi bilgisayarımızda, uydurma veriyle ve kalıcı port almadan çalışır; bu paketi kullanmaz ve beklemez.
Canlıda DL-3 gelmeden bağlantı açılması önerilmez (AK-S1).

## 1. Module Summary

Bir yapay zekâ istemcisi (ör. Claude bağlayıcısı), Diten'in `/mcp` adresine kullanıcının parolasını **görmeden** bağlanır.
Kullanıcı Diten'in kendi giriş sayfasında girer, "bu uygulama işlerinizi okuyabilsin mi?" sorusunu yanıtlar; istemci yalnız kısa
ömürlü, sınırlı ve geri alınabilir bir belirteç alır. İzni veren sunucu Auth servisidir; veriyi MCP sunucusu (MOD-0024-FU04; Platform'dan ayrı bir süreç) verir.
MCP sunucusu yalnız **ajan** hesabını kabul eder; insan hesabı bu pakette DL-1'in denemesi içindir (canlıdaki durumu AK-S1).

Kullananlar: kiracı kullanıcısı (izin ekranı), kiracı yöneticisi (kesme), MCP sunucusu (belirteci doğrular ve durumu sorar).

**Neden ayrı bir belirteç.** Diten'in oturum belirteci Diten'in kendi uçları içindir. Dışarıdaki bir istemciye verilecek belirteç başka koşullar ister: açık anahtarla doğrulanır, yalnız MCP sunucusunda geçer,
izin taşımaz, kısa yaşar ve tek başına kesilir. Bu yüzden oturum belirteci değiştirilmez, yanına ikinci bir tür eklenir. Depoda bugün bir OAuth sunucusu ya da kütüphanesi yoktur (ölçüldü).

## 2. Ownership and Boundaries

**İş sahibinin kararı (2026-12-29)**

| No | Karar |
|---|---|
| SK-1 | MOD-0360-FU02 DL-2 canlıya çıkmadan canlıda ajan hesabı açılmaz. MOD-0360-FU04 SK-21 ile aynı karardır; kapısını o paket taşır (açma ayarı), bu paket ajan bağlantısını ondan önce canlıda açmaz. |

**Yön kararları (Auth sahibi; paket onayı değildir)**

| No | Yön |
|---|---|
| AY-1 | Auth sırası: MOD-0018-FU36 kodu → bu paketin DL-0'ı → bu paketin DL-1'i → ajan hesabı (MOD-0360-FU04). DL-1, MOD-0360-FU03'ü de bekler. (İlk sırada Ö-3 DL-0'dan önce, MOD-0360-FU03 sonraydı; AY-6 ve AY-7 ikisini gevşetti.) |
| AY-2 | DL-0 canlıya, Çalışan'ın (MOD-0251) ilk canlı sürümünden **sonra** çıkar. DL-0 ile DL-1 aynı yayında olmaz. |
| AY-3 | Onaydan sonra kodu, Auth ve Gateway dahil, bu paketi yazan ekip yazar. CT · Destek her PR'ı inceler, Auth sahibi karar verir. (`ocelot.json` yine yalnız integration-agent'ındır.) |
| AY-4 | MCP sunucusu Platform'un içinde değil, ayrı bir süreçtir. İlk dilimi yalnız kendi bilgisayarımızda, test ortamında, uydurma veriyle ve kalıcı port almadan çalışır; kalıcı portu canlıdan önce Auth sahibi `AGENTS.md` üzerinden verir. |
| AY-5 | Ajana kendine ait dar bir okuma izni verilir. Adı ve sahibi MOD-0024-FU04'tedir: `platform.tasks.agent.read`. |
| AY-6 | Çalışan'ın ilk canlı sürümünde MOD-0360-FU03 yoktur. DL-0 yazılır ve incelenir; Çalışan'ın ilk yayın sürümü belirlenmeden ana dala **girmez**. "Belirlendi" = yayın commit'i ya da etiketi yazılıdır. MOD-0360-FU03 DL-0'ı beklemez, hazır olunca önce girebilir. |
| AY-7 | Ö-3 DL-0'ı bekletmez, paralel gider. Tek şart: aynı Auth dosyasını aynı anda iki iş değiştirmez. |
| AY-8 | OpenIddict 7.10.1. **Koşulu:** kütüphane yükseltmesi ayrı bir sürümde çıkar; ana dala girmeden önce geri alma provası ve bütün giriş yolları (parola, MFA, yenileme, çıkış, mobil) yeşildir. Ölçütü AC-59. |
| AY-9 | İmza anahtarı, şifreleme anahtarı ve veren adresi bugünkü girişten ayrıdır. |
| AY-10 | Süresi dolan kod ve yenileme kayıtları, iznin bitişinden **sonra** kendiliğinden silinir. İzin kaydı ve denetim izi silinmez. |
| AY-11 | Erişim 10 dakika, yenileme 14 gün, izin en çok 90 gün; kiracının ayarı daha kısaysa o geçerlidir. |
| AY-12 | MCP süreci her çağrıda, kendi servis kimliğiyle (`Diten.Platform.McpServer`) sorar; ortak iç anahtar kullanılmaz. Auth yanıt vermezse çağrı reddedilir. Yeni servis kimliği satırı, **kodu başlamadan önce** Auth sahibinin ayrı onayını alır. |
| AY-13 | Kiracı askıya alınınca bağlantı biter, kullanıcı yeniden bağlanır. |
| AY-14 | `reference.read` ve `workitems.read` açık, `workitems.propose` ve `workitems.comment` kapalı başlar. Kapalı olanların açılması Auth sahibine **ayrıca** sorulur. |
| AY-15 | DL-0 ana dala girdikten sonra yayınlanana kadar Auth'a başka iş alınmaz; bu süre **en çok iki gündür**. DL-0 birleşeceği sırada hazır bekleyen MOD-0018-FU36, MOD-0360-FU03 ya da dizin servis işi (Ö-3) varsa önce o girer. Acil güvenlik düzeltmesi kuralın dışındadır. Yayın iki günde çıkmazsa DL-0 geri alınır, öteki işler beklemez. |

**Önceden alınmış kararlar**

| No | Karar |
|---|---|
| KR-1 | Yetkilendirme kodu akışı + PKCE, yalnız S256. |
| KR-2 | İstemci izin listesindedir; yönlendirme adresi tam eşleşir. |
| KR-3 | İzin ekranı 7 dildedir. |
| KR-4 | Token ucu `application/x-www-form-urlencoded` alır; yenileme belirteci her kullanımda değişir, eskisinin yeniden kullanımı bağlantıyı bitirir; hata `invalid_grant` olur. |
| KR-5 | Sunucu metaverisi yayımlanır; imza asimetriktir, açık anahtarlar JWKS ile verilir. |
| KR-6 | Kitle, MCP sunucusunun kaynak kimliğidir (CT-11); erişim belirteci kısa ömürlüdür ve **Diten'in öteki uçlarında geçmez**. |
| KR-7 | r4'te yerini CT-9'a bıraktı (eski tek kapsam adları artık geçmez). |
| KR-8 | Kapsam, kullanıcının kendi yetkisini büyütemez. |
| KR-9 | İnsan ve ajan hesabı bağlanabilir; başka hiçbir tür bağlanamaz (CT-10). Ajan MOD-0360-FU04'ün kapalı izin listesine tabidir ve izin ekranında kendi şifresiyle girer. |
| KR-10 | Kullanıcı ve yönetici bir istemcinin iznini tek adımda keser; hesap kapanınca bağlantı da biter. |
| KR-11 | v1'de istemciler dağıtım ayarında sabittir; açık kayıt ucu yoktur. |

**CT önerileri**

| No | Öneri | Neden |
|---|---|---|
| CT-1 | Hazır kütüphane: **OpenIddict** (Bölüm 7). Protokol ve kriptografi elle yazılmaz. | Kod, PKCE, döndürme ve metaveri hataları güvenlik açığı olur. |
| CT-2 | Belirtece rol, izin, ad ve e-posta **yazılmaz**; yalnız Bölüm 8.1'deki alanlar. | İzin belirteçte donmaz; istemci kişisel veri taşımaz. |
| CT-3 | Her istemci kaydı v1'de **tek kiracıya** bağlıdır. | Giriş sayfası Geliştirme dışında kiracı kimliği ister (`AccountController.cs:148-157`); istemci bunu bilemez. Başka kiracının kullanıcısı da kendiliğinden dışarıda kalır. |
| CT-4 | Yeni kapı `ConnectorAuth:Enabled` ile **kapalı doğar**. Kapalıyken uçlar 404 döner ve kütüphanenin sunucusu hiç kaydedilmez. DL-0'da kapı **açılamaz**: ayar açık olsa da yollar 404'tür. | Kod, canlıda kapı açmadan yayına çıkabilir. |
| CT-5 | Bağlayıcının imza ve şifreleme anahtarları servis kimliği anahtarından **ayrıdır**. | Platform o anahtarla imzalanan servis belirteçlerini kabul ediyor (`TrustedServiceTokenValidationExtensions.cs:220-231`). |
| CT-6 | İstemci herkese açık (public) türdedir: gizli anahtarı yoktur, PKCE zorunludur. | Dışarıda saklanan gizli anahtar sızar; tek istemcide PKCE yeterlidir. |
| CT-7 | Erişim belirteci 10 dakika, kod 2 dakika, yenileme 14 gün (kullanıldıkça uzar), izin en çok 90 gün. Kiracının ayarı daha kısaysa kısa olan geçerlidir. | AY-11 (kodun 2 dakikası CT önerisidir) |
| CT-8 | MCP sunucusu **her çağrıda** Auth'un tek iç ucuna sorar (Bölüm 8.2); yanıt saklanmaz, uç yanıt vermezse çağrı reddedilir. | Kesilen bağlantı ve alınan yetki bir sonraki çağrıda etkili olur; 10 dakika beklenmez. |
| CT-9 | Kapsam adları dörttür: `reference.read`, `workitems.read`, `workitems.propose`, `workitems.comment`. DL-1'de yalnız ilk ikisi **açıktır**; öteki ikisi ayrılmıştır, istenirse reddedilir, metaveride görünmez. | MOD-0024-FU04'ün araçları bu dört kapsama ayrılır (o paketin OQ-12'si). Adın, istemenin ve vermenin sahibi bu pakettir; **hangi aracın hangi kapsamı istediği** MOD-0024-FU04 §3.1'dedir, burada yinelenmez. AY-14 |
| CT-10 | Bağlanabilen türler **izin listesidir**: `Human` ve (DL-2) ajan kaydı dolu `Service`. `Unknown`, düz `Service`, `Supplier`, dış hesap türleri ve tanınmayan her değer reddedilir. | Ret listesi yazılsaydı, sonradan eklenen her dış tür kendiliğinden bağlanabilirdi. |
| CT-11 | Kaynak kimliği yalnız `ConnectorAuth:Resource` ayarından gelir; dinlenen adresten, porttan ya da istekten türetilmez. Kimlik değişirse eski bağlantılar biter. | AY-4: kalıcı port henüz yok, sonra verilecek. Kod ve test port bilmemelidir. |
| CT-12 | Durum ucunu yalnız MCP sürecinin **kendi** servis kimliği çağırır; `Diten.Platform` çağıramaz. | Süreç artık Platform'dan ayrıdır; soran tek yer odur. |

**Kapsam dışı**

| Konu | Yeri |
|---|---|
| MCP sunucusu, araçları, korunan kaynak metaverisi (RFC 9728), 401'deki `WWW-Authenticate` başlığı, durum ucunu çağıran istemci | MOD-0024-FU04 |
| MCP sunucusunun Platform'u hangi kimlikle çağıracağı; `/mcp` yolunun dışarıya nasıl açılacağı | MOD-0024-FU04 (OQ-25, OQ-6). OQ-25 kabul edilirse Auth tarafı koşullu DL-5'tir (AK-A10) |
| Ajan hesabının açılması, izin listesi, hesap türünün değer kümesi, sahip uygunluğunun kuralı (`AgentOwnerEligibility`) | MOD-0360-FU04 |
| Tedarikçi ve dış kullanıcı (distribütör, eczane, hekim) girişi; bu türlerin adları | MOD-0360-FU01, MOD-0360-FU05 |
| Ajanın okuma anahtarları (`platform.tasks.agent.read`, `platform.tasks.agent.read-text`) | MOD-0024-FU04 §14 |
| Dışa açık alan adı, sertifika, izinli IP aralığı | dağıtım işi; ayrıntısı depoya yazılmaz |
| Başka servislerin bu sunucuyla giriş yapması (SSO), OpenID Connect `id_token`, mobil uygulamanın bu sunucuyla girişi | yok. (Mobilin **bugünkü** girişi değişmez; DL-0'da çalıştığı ölçülür, AC-59) |

## 3. Owned Objects

| Tür | Ad | Dilim |
|---|---|---|
| Varlık | `ConnectorGrant` (verilmiş izin = bağlantı), `ConnectorToken` (kod, yenileme ve erişim kayıtları) | DL-0 |
| Varlık | `ConnectorConsentTicket` (tek kullanımlık karar bileti) | DL-1 |
| Ara katman | `ConnectorDoorMiddleware` (kapı; DL-1'de gövde ve hız sınırı eklenir) | DL-0 |
| Depo uyarlayıcısı | belirteç, izin ve istemci (istemci kayıtlarını ayardan okur, yazmaz) | DL-0 |
| Ayar | `ConnectorAuth` (kapı, veren, kaynak, anahtarlar, süreler, istemciler) | DL-0 |
| Ayar | `ConnectorAuth:AllowedOrigins` (tarayıcıdan çağırabilecek kaynakların açık listesi; boş doğar), `ConnectorAuth:ServiceTokenValidation` (durum ucunu çağıran servisin açık anahtarları), `ConnectorAuth:WebKey` (karar biletini yalnız Web'e vermek için) | DL-1 |
| Uç | `GET /.well-known/oauth-authorization-server` | DL-1 |
| Uç | `GET` ve `POST /api/auth/connector/authorize`, `POST /api/auth/connector/token`, `GET /api/auth/connector/jwks` | DL-1 |
| İç uç | `POST /internal/connector-tokens/status` | DL-1 |
| Ekran | `/connector/authorize` (izin ekranı, Web) | DL-1 |
| Komut | `ApproveConnectorGrantCommand`, `EndConnectorGrantOnClosedTenantCommand` | DL-1 |
| Sorgu | `GetConnectorTokenStatusQuery` | DL-1 |
| Ortak iç hizmet | `AccountPasswordReauthenticator` (şifreyi yeniden doğrulama ve hesap kilidi kuralı; e-imza ile ortak) | DL-1 |
| İç hizmet | `IConnectorGrantRevocationWriter` (bitirme; ad bilerek `Writer` ile biter, Bölüm 17.2), `IConnectorGrantEvaluator` (bağlantı geçerli mi; yenileme ve durum ucu aynı kuralı kullanır) | DL-1 |
| Komut | `RevokeConnectorGrantCommand` | DL-3 |
| Sorgu | `GetMyConnectorGrantsQuery`, `GetUserConnectorGrantsQuery` | DL-3 |
| Uç | `GET /api/auth/connector/grants`, `DELETE /api/auth/connector/grants/{id}`, `GET` ve `DELETE /api/users/{id}/connector-grants…`, `POST /api/auth/connector/revoke` (RFC 7009) | DL-3 |
| İzin | `auth.connector-grants.read`, `auth.connector-grants.revoke` | DL-3 |

## 4. Entity Fields

`ConnectorGrant : EntityBase` (kiracıya ait; kütüphanenin "authorization" kaydı):

| Alan | Tip | Kural |
|---|---|---|
| `Id` | Guid | rastgele; belirteçteki `grant_id` (Bölüm 8.1) |
| `UserId` | Guid | zorunlu |
| `ClientId` | string | zorunlu, 1–100; ayardaki kimlik |
| `Scopes` | string[] | zorunlu; kapalı listeden |
| `Resource` | string | zorunlu; izin verildiği andaki kaynak kimliği (CT-11) |
| `GrantedAtUtc`, `ExpiresAtUtc` | DateTime | bitiş = verildiği an + 90 gün; yenileme uzatmaz |
| `PasswordFingerprint` | string | zorunlu; var olan `SessionPasswordBinding` yöntemi (`SessionPasswordBinding.cs:19-20`) |
| `LastUsedAtUtc` | DateTime? | her yenilemede |
| `EndedAtUtc`, `EndedBy`, `EndReason` | — | dolu = bağlantı bitti; **geri açılamaz**. Kütüphanenin "iptal edildi" durumu da buraya yazılır |
| `ConcurrencyToken` | string | zorunlu; her yazımda değişir |

`ConnectorToken : EntityBase` (kiracıya ait; kiracı izin kaydından alınır, istekten değil):

| Alan | Tip | Kural |
|---|---|---|
| `GrantId` | Guid | zorunlu |
| `Type` | enum | `Code`, `Refresh`, `Access`. Kütüphane erişim belirteci için de kayıt açar |
| `Status` | enum | `Valid`, `Redeemed`, `Revoked` |
| `ReferenceHash` | string? | kod ve yenilemede zorunlu; kütüphanenin yazdığı SHA-256 özeti. **Ham değer saklanmaz** |
| `Payload` | string? | kod ve yenilemede zorunlu; belirtecin **şifreli** içeriği. Erişim kaydında boş |
| `ExpiresAtUtc`, `RedeemedAtUtc` | DateTime | — |
| `PurgeAtUtc` | DateTime | kod ve yenilemede **iznin** `ExpiresAtUtc` değeri; bağlantı erken bitse de öne çekilmez (AY-10). Erişim kaydında kendi bitişi |
| `ConcurrencyToken` | string | zorunlu; koşullu yazmanın anahtarı |

`ConnectorConsentTicket : EntityBase`: `UserId`, `ClientId`, `TicketHash`, `RequestHash` (isteğin bütün alanlarının özeti), `ExpiresAtUtc` (10 dakika),
`ConsumedAtUtc`. Tüketme tek koşullu yazmadır (emsal `IESignReauthTicketService.ConsumeAsync`).

**İndeksler:** `ConnectorToken (ReferenceHash)` tekil, yalnız dolu değerde; `ConnectorToken (TenantId, GrantId, Status)`; `ConnectorGrant (TenantId, UserId, EndedAtUtc)`;
`ConnectorConsentTicket (TicketHash)` tekil. Süre dolumu (TTL): `ConnectorToken (PurgeAtUtc)` ve `ConnectorConsentTicket (ExpiresAtUtc)`. TTL fiziksel silmedir ve
soft delete kuralının **adlı istisnasıdır**; emsali `TokenRevocation.cs:7-9` (AY-10). `ConnectorGrant` ve denetim izi koleksiyonunda TTL **yoktur**; silinmezler (AC-60). Erişim kayıtlarının ve karar biletlerinin kendi bitişinde silinmesi CT önerisidir.

**Kiracı bilinmeden yapılan arama: adlı tek istisna.** Token ucu (DL-3'te iptal ucu da) kiracı başlığı almaz; hangi kiracıya ait olduğu ancak kayıt bulununca bilinir. Kural:

1. Kiracı süzgeci olmadan arayan **tek** depo yöntemi `ConnectorTokenRepository.FindByReferenceHashAcrossTenantsAsync`'tir: yalnız okur, yalnız özetin tam eşitliğiyle arar, en çok bir kayıt döner. `ReferenceHash` indeksi bu yüzden `TenantId` ile başlamaz; öteki sorgu indeksleri başlar.
2. Kayıt bulununca kiracı bağlamı **o kayıttan** kurulur (`TenantScope.Begin`). İzin, hesap ve öteki kayıtlar bundan sonra ve kiracıyla süzülerek okunur.
3. **Her yazma kiracıyla süzülür.** Bağlam çözülmemişken yazma ve öteki okumalar hata verir; süzgeçsiz çalışmaz.
   Kod notu: yeni depolar eklemeden önce bağlamın çözülmüş ve kaydın kiracısıyla aynı olduğunu **kendileri** denetler; ortak `RepositoryBase` değişmez.

Durum ucu bu istisnayı kullanmaz: bağlamı servis belirtecinden gelir (Bölüm 8.2).

**Kayıt sayısı:** sürekli açık bir bağlantı 90 günde en çok ~13.000 yenileme kaydı bırakır (10 dakikada bir). **Veri taşıma yok:** var olan kayıtlara alan eklenmez.

## 5. Repo Scope

`A` = `services/Diten.AuthService/src`, `T` = `services/Diten.AuthService/tests`, `W` = `frontend/Diten.Web`, `G` = `gateway/Diten.ApiGateway`.

| Dilim | Dosyalar |
|---|---|
| DL-0 | değişen: `A/Diten.AuthService.Application/Diten.AuthService.Application.csproj`, `A/Diten.AuthService.Infrastructure/Diten.AuthService.Infrastructure.csproj`, `A/Diten.AuthService.Persistence/Diten.AuthService.Persistence.csproj`, `A/Diten.AuthService.Api/Diten.AuthService.Api.csproj` (sürüm satırları, tablosu Bölüm 7.1'de; ayrı ilk commit), `MongoDbIndexConfigurations.cs`, iki `DependencyInjection.cs`, `A/Diten.AuthService.Api/Program.cs` (kapı ara katmanı, `UseAuthentication`'dan önce), `A/Diten.AuthService.Api/appsettings.json` (yalnız kapalı kapı; anahtar yok) |
| DL-0 | yeni: `A/Diten.AuthService.Domain/Entities/ConnectorGrant.cs`, `ConnectorToken.cs` · `A/Diten.AuthService.Infrastructure/ConnectorAuthorization/**` (kütüphane kurulumu, ayar doğrulama, üç uyarlayıcı) · `A/Diten.AuthService.Infrastructure/Middleware/ConnectorDoorMiddleware.cs` · `A/Diten.AuthService.Persistence/Repositories/ConnectorGrantRepository.cs`, `ConnectorTokenRepository.cs` · `T/Diten.AuthService.Application.Tests/ConnectorAuthorization/**` |
| DL-0 sürüm bekçisi | yeni: `T/Diten.AuthService.Application.Tests/ConnectorAuthorization/ConnectorDependencyVersionGuardTests.cs`, `tests/tenancy/TenantArchitecture.TenancyTests/InstalledIdentityPackagesTests.cs` (AC-18) |
| DL-0 giriş yolları | yeni: `T/Diten.AuthService.Application.Tests/ConnectorAuthorization/SignInPathsAcrossUpgradeTests.cs` (AC-59), `ConnectorRecordRetentionMongoTests.cs` (AC-60) |
| DL-0 bekçi | değişen: `T/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs` (iki yeni deponun yazıcı satırları ve `AddPersistence` özeti; kural Bölüm 17.2) |
| DL-1 Auth | yeni: `A/Diten.AuthService.Domain/Entities/ConnectorConsentTicket.cs` ve deposu · `A/Diten.AuthService.Application/Features/ConnectorAuthorization/**` · `A/Diten.AuthService.Infrastructure/ConnectorAuthorization/**` (belirteç alanları, süre sonrası denetim, kapsam–izin eşlemesi) · `A/Diten.AuthService.Infrastructure/Services/PlatformTenantStatusClient.cs` · `A/Diten.AuthService.Infrastructure/Security/ConnectorStatusServiceTokenValidation.cs` ve `A/Diten.AuthService.Infrastructure/Settings/ConnectorStatusServiceTokenOptions.cs` (servis belirteci şeması) · `A/Diten.AuthService.Api/Controllers/ConnectorAuthorizationController.cs`, `InternalConnectorTokenStatusController.cs` |
| DL-1 Auth | değişen: `ConnectorDoorMiddleware.cs` (kapı ayara bağlanır; gövde ve hız sınırı), Auth `TenantResolutionMiddleware.cs`, `SessionRevocationWriter.cs` (bağlantıları bitirme), `SessionRevocationModels.cs` (olay adları), `ServiceIdentityTokenAudiencePolicy.cs` (bir servis adı, bir kitle, bir çift), `A/Diten.AuthService.Api/Program.cs` (bağlayıcı yolları için ayrı kaynak izni politikası), `A/Diten.AuthService.Infrastructure/DependencyInjection.cs` (ikinci, adlı doğrulama şeması; varsayılan şema değişmez) |
| DL-1 Auth, ortak kilit kuralı | yeni: `A/Diten.AuthService.Application/Features/Auth/Services/AccountPasswordReauthenticator.cs` · değişen: `A/Diten.AuthService.Application/Features/ESignReauth/ESignReauthHandlers.cs` (şifre ve kilit adımları bu dosyaya taşınır; yanıt kodları ve denetim satırları burada kalır) · taşımadan **önce** yazılan üç test: `T/Diten.AuthService.Application.Tests/ESignReauth/ESignReauthEndpointTests.cs` (AC-40) |
| DL-1 bekçi | değişen: `T/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs` (bilet deposu, bitirme yazıcısı ve çağrıları, ortak kilit dosyasına taşınan üç e-imza satırı, `AddPersistence` özeti; kural Bölüm 17.2) |
| DL-1 Web | yeni: `W/Controllers/ConnectorAuthorizationController.cs`, `W/Views/Account/ConnectorAuthorize.cshtml` · değişen: `W/Services/Auth/AuthGateway.cs`, `IAuthGateway.cs`, `W/appsettings.json` (boş `ConnectorAuth:WebKey`), `W/Resources/SharedResource.*.resx` (7 dil) |
| DL-1 Gateway | `G/Middleware/TenantResolutionMiddleware.cs` (dört tam yol) · `ocelot.json`: yalnız integration-agent, bir rota |
| DL-1 test | `T/Diten.AuthService.Application.Tests/ConnectorAuthorization/**`, `frontend/Diten.Web.Tests/Auth/**`, `gateway/Diten.ApiGateway.Tests/**`, Platform test projesinde yalnız test, `tests/architecture/**` (denetim defteri, kitle bekçisi) |
| DL-2 | `Features/ConnectorAuthorization/**` (ajan kolu; `AgentPermissionCeiling` ve `AgentOwnerEligibility` **çağrılır, değiştirilmez**) ve testleri; `W/Views/Account/ConnectorAuthorize.cshtml` (ajan metni), 7 dil resx. İzin ekranı ajana bu dilimde açılır; kilit kuralının dosyası değişmez |
| DL-3 | `Features/ConnectorAuthorization/**` (sorgular, kesme), `A/Diten.AuthService.Api/Controllers/UsersController.cs`, izin kataloğu ve `ExplicitGrantOnlyPermissions.cs` · **beşinci kiracısız yol** `POST /api/auth/connector/revoke`: Gateway ve Auth `TenantResolutionMiddleware.cs`, testleriyle · `W/Views/Profile/Index.cshtml`, `W/Views/Governance/Users/_DetailsQuickView.cshtml`, ilgili JS, denetleyici ve 7 dil resx · `T/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs` (kesme komutunun yazıcı satırı; Bölüm 17.2) |
| DL-3 sabit izin kayıtları | değişen, iki anahtar için: `T/Diten.AuthService.Application.Tests/Authorization/permission-scope-baseline.csv` (`auth.connector-grants.read,0` ve `auth.connector-grants.revoke,0`; 0 = kiracı kapsamı) · `T/Diten.AuthService.Application.Tests/Authorization/AccessGovernanceManifestSeedParityTests.cs`, `ApiOnlyKeys` (aynı iki anahtar; gerekçesi Bölüm 14) |
| DL-4 | `A/Diten.AuthService.Infrastructure/ConnectorAuthorization/**` (istemci belgesi okuyucusu) |

Dosya adları öneridir; dilimin ilk adımı listeyi ölçer ve değişeni pakete yazar.

## 6. Protected Paths

`.antigravity/**`, `ocelot.json` (yalnız integration-agent), `_Layout.cshtml`, Archive. Platform'un ve MCP sürecinin **üretim** koduna dokunulmaz; `AGENTS.md`'ye port yazılmaz. `TokenService.cs`,
giriş ve yenileme işleyicileri **değişmez**; insan girişi yalnız JWT kütüphanesinin sürümüyle etkilenir (AC-18, AC-27).

**Auth'un sabit test kayıtları** (kapalı yazıcı listesi, `AddPersistence` özeti, `permission-scope-baseline.csv`, `ApiOnlyKeys`) korunur: satırlar **elle ve gerekçesiyle** eklenir, liste yeniden üretilmez, var olan satır yalnız Bölüm 17.2'de yazılıysa değişir. Dilim onayı
bu satırlar için sahip düzeltmesi sayılır; 17.2'de yazmayan bir satır gerekirse kod durur.

## 7. Dependencies

| Dilim | Neye bağlı | Durum |
|---|---|---|
| DL-1 | MOD-0360-FU02 DL-1: oturum düşürme akışı | ana dalda (`SessionRevocationWriter.cs:94-152`) |
| DL-0 | MOD-0018-FU36 kodu (AY-1) | ana dalda yok; teknik bağ yok, yalnız sıra ve aynı servis |
| DL-0 (beklemez) | **Ö-3'ün dizin servis çifti.** Ö-3, Çalışan paketinin (MOD-0251) kimlik servisinden isteğidir: İK servisi kapalı servis–kitle tablosuna eklenir ki kişi ve birim dizinini kendi servis kimliğiyle okuyabilsin. Dört çiftin ilki dizin çiftidir. İsteyen MOD-0251, yapılacağı yer MOD-0018 | **kendi paketi yok**; MOD-0251'in taslağında yazılı, ana dalda yok. DL-0 ile teknik bağı ve ortak dosyası yok; ortak dosya (`ServiceIdentityTokenAudiencePolicy.cs`) DL-1'dedir. **DL-0'ı bekletmez**, paralel gider (AY-7) |
| DL-1 | MOD-0360-FU03 (AY-1) | taslak; teknik bağ yok, yalnız sıra ve ortak dosyalar |
| DL-1 | MOD-0360-FU02 DL-2 | ana dalda yok; aynı Gateway ara katmanına dokunabilir, **önce o girer** (CT) |
| canlıda ajan bağlantısı | MOD-0360-FU02 DL-2 **canlıda** (SK-1); MOD-0360-FU04 Bölüm 18 "Canlıda açılış" maddeleri | hiçbir dilimin kodunu bekletmez |
| — | MOD-0360-FU02 DL-3 ve DL-4 | ana dalda yok; DL-1'i bekletmez: test, bitirme yazıcısını bütün nedenlerle **doğrudan** çağırır (`SessionRevocationReasons.cs`) |
| DL-1 | MOD-0033-FU02 servis kimliği: yeni kitle ve MCP sürecinin servis adıyla tek çift | altyapı ana dalda; kapalı çift tablosu kod değişikliğidir (`ServiceIdentityTokenAudiencePolicy.cs`). **Ön koşul (AY-12):** eklenecek satır (`Diten.Platform.McpServer` → `TRUSTED_CONNECTOR_STATUS_CONSUMER`) DL-1 kodu başlamadan önce Auth sahibine ayrıca gösterilir ve ayrı onayını alır; dilim onayı bunun yerine geçmez |
| DL-1 | Platform'un kiracı durumu ucu `GET /api/internal/tenants/{id}/status` | ana dalda (`InternalTenantStatusController.cs:39-53`); yalnız `Active` açık sayılır |
| DL-1 | XMC-001 izni: Gateway ara katmanı, Web Account sayfaları | Gateway: kodu bizim yazmamız yön olarak verildi (AY-3); Web: AK-S3 |
| DL-1 | e-imzanın yeniden doğrulama dosyası (`ESignReauthHandlers.cs`): şifre ve kilit adımları ortak dosyaya taşınır | aynı servis, Auth sahibinin dosyası; değişiklik DL-1 onayının kapsamındadır, e-imzanın davranışı değişmez |
| DL-1 | `ocelot.json` rotası | integration-agent, Bölüm 15 |
| DL-2 | MOD-0360-FU04 DL-1 (ajan kaydı, izin listesi), DL-2 (sahip uygunluğu: `AgentOwnerEligibility`, `OwnedAgentSessionEnder`) ve DL-3 (bağlantı kesme, yeni şifre, sahip değişimi) | taslak (r11, aynı üç dilimi yazar); ana dalda yok |
| DL-2 | MOD-0024-FU04 DL-4: `platform.tasks.agent.read` anahtarı ve ajan izin listesine girmesi. **Zincir:** o dilim MOD-0024-FU03 DL-1, DL-4 ve DL-5'i, ayrıca MOD-0360-FU04 DL-1 ve DL-2'yi bekler | hepsi taslak (MOD-0024-FU04 r10); ana dalda yok |
| gerçek deneme | MOD-0024-FU04 DL-3 (kalıcı port ve OQ-25 dahil); dışa açık adres | ayrı işler; DL-1'i bekletmez |

**Öneri (karar değildir): anahtar ayrı ve küçük bir dilim olsun.** DL-2'nin o zincirden istediği tek şey `platform.tasks.agent.read` anahtarıdır: Platform'daki izin sabiti ve bildirimi, Auth'taki `AgentPermissionCeiling.cs` ile `ExplicitGrantOnlyPermissions.cs`
satırları ve onları sabitleyen testler. MOD-0024-FU04 bunu DL-4'ten ayırırsa DL-2 yalnız MOD-0360-FU04'ü ve o küçük dilimi bekler; MOD-0024-FU03'ü beklemez. Karar o paketin sahibinindir ve onun sonraki sürümüne yazılır; o güne kadar yukarıdaki zincir geçerlidir.

**Çakışma.** `MongoDbIndexConfigurations.cs` ve `SessionRevocationModels.cs` MOD-0360-FU03 ve FU04'ün, `ServiceIdentityTokenAudiencePolicy.cs` Ö-3'ün de dosyasıdır. DL-0'ın MOD-0360-FU03 ile ortak dosyaları: `MongoDbIndexConfigurations.cs`,
`A/Diten.AuthService.Persistence/DependencyInjection.cs`, `A/Diten.AuthService.Infrastructure/DependencyInjection.cs` ve kapalı yazıcı listesinin testi. **Kural (AY-7):** aynı Auth dosyasını aynı anda iki iş değiştirmez. Dal açılmadan önce iki işin dosya listesi karşılaştırılır; ortak dosya varsa o dosyada önce biri biter, öteki ana dalı alıp başlar. Ortak dosya yoksa işler paralel gider.

**Yayın sırası (AY-2, AY-6, AY-8).**

1. DL-0 yazılır ve incelenir, sonra Çalışan'ın yayın commit'i ya da etiketi yazılana kadar **bekler**. Beklerken dalında kod değişmez; bekleyen dal ortak dosyayı tutmaz sayılır (**AY-7'nin CT yorumudur**), yani MOD-0360-FU03 hazırsa önce girer.
2. **Birleşmeden önce** ana dalda yayınlanmamış başka Auth işi olmamalıdır: `git log <son yayın>..origin/main -- services/Diten.AuthService` boştur. Boş değilse önce o iş kendi yayınında çıkar. O sırada **hazır bekleyen** MOD-0018-FU36, MOD-0360-FU03 ya da dizin servis işi (Ö-3) varsa DL-0'dan önce o girer (AY-15). Denetim yayından önceye bırakılmaz: birleşmiş iki iş yayında ayrılamaz.
3. DL-0 ana dalı alır; AC-18, AC-41 ve AC-59 o son hâlde yeniden koşulur ve DL-0, yayın günü belliyken birleşir.
4. **DL-0 birleşince, yayını çıkana kadar başka Auth işi ana dala girmez** (AY-15); acil güvenlik düzeltmesi kuralın dışındadır. Böyle bir düzeltme girmedikçe yayında Auth'a dokunan tek iş DL-0 olur. 2. adımdaki `git log` ölçüsü, AY-8'deki "ayrı sürüm" koşulunun uygulanışıdır (CT); bedeli baştaki notta yazılıdır.
5. **Yayın, birleşmeden sonra iki gün içinde çıkmazsa DL-0 ana daldan geri alınır** (AY-15; Bölüm 19.1, 3. ve 4. sıra) ve öteki Auth işleri sürer.

### 7.1 Kütüphane seçimi

| Seçenek | Lisans, .NET 8 | Auth'ta ne değişir | Karar |
|---|---|---|---|
| **OpenIddict 7.10.1**, kayıtları **kendi depo uyarlayıcımızla** saklayarak | Apache-2.0, destekli | IdentityModel ≥ 8.23.0 ister; Auth 8.16.0'dan 8.23.0'a çıkar. Hazır MongoDB paketi (sürücü ≥ 3.14.0) **alınmaz**, sürücü 2.27.0'da kalır | **seçildi** (AY-8) |
| OpenIddict 7.5.0 | Apache-2.0, destekli | hiçbir sürüm yükselmez | hayır: aşağıdaki iki açık bu sürümde kapalı değil; ayrıca yenilemede "kullanıldı" yazımı düşse de istek sürer. Kapatmak için güvenlik kodunu biz yazarız |
| OpenIddict 5.8.0 | Apache-2.0, destekli | — | hayır; Ağustos 2024 sürümü |
| Duende IdentityServer | ölçülmedi | ölçülmedi | incelenmedi |
| Kendi kodumuz | — | — | hayır (CT-1) |

**Güvenlik uyarıları** (GitHub uyarı kaydından okundu, 2026-12-29):

| Uyarı | Ne olur | Etkilenen | Düzelten |
|---|---|---|---|
| GHSA-46m5-h4wg-43f6 (orta, 5.3) | yeniden kullanım yakalanınca o an süren yenileme isteği yeni belirtecini kurtarır | `OpenIddict.Server` < 7.10.0 | 7.10.0 |
| GHSA-7rcv-637m-gmc3 (orta, 5.3) | aynı kod ya da yenileme iki istekte üst üste gelirse ikincisi reddedilir ama bağlantı bitmez | `OpenIddict.Server` < 7.10.1 | 7.10.1 |

r1'deki "güvenlik uyarısı görülmedi" cümlesi yanlıştı: NuGet kaydına bakılmıştı, uyarılar GitHub'dadır. Aynı kayıtta 7.10.1'i etkileyen açık bir uyarı görülmedi.
Kod dalı açılırken bu denetim yinelenir.

7.10.1'in davranışı: yeniden kullanımda **belirteçleri ve bağlantıyı** bitirir; "kullanıldı" yazımı düşerse isteği reddeder. Dinamik kayıt ve istemci belgesi (CIMD) **yoktur**.

**IdentityModel yükselmesinin etkisi.** Auth'un bütün belirteçleri bu kütüphaneden geçer: kiracı ve platform girişi, MFA sonrası giriş, yenileme, servis belirteci, Auth'un kendi
belirteç doğrulaması. Kapı kapalıyken de yükselmiş olur. Bu yüzden DL-0'ın ilk commit'i **yalnız** bu yükseltmedir: sorun çıkarsa nedeni ayrılabilsin. Tek başına geri **alınmaz**: `OpenIddict.Server` 7.10.1, IdentityModel 8.23.0 ister; yalnız yükseltmeyi geri almak projeler arasında sürüm karışıklığı bırakır (Bölüm 19.1). Üç projede aynı sürüm yazılır (bugünkü sabitlemenin nedeni sürüm
karışıklığının yenilemeyi bozmasıdır, `Diten.AuthService.Infrastructure.csproj:16-19`). Belirteç biçimi değişmemelidir: AC-27.

**İlk commit'in sürüm satırları**

| Proje | Paket | Bugün → DL-0 |
|---|---|---|
| Application | `Microsoft.IdentityModel.Tokens` | 8.16.0 → 8.23.0 |
| Infrastructure, Api | `System.IdentityModel.Tokens.Jwt` | 8.16.0 → 8.23.0 |
| Application | `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.Extensions.DependencyInjection.Abstractions` | 8.0.1 → 8.0.2 |
| Persistence | `Microsoft.Extensions.DependencyInjection.Abstractions` | 8.0.1 → 8.0.2 |

8.0.2'ye çıkan üç sürüm **birlikte** değişir: OpenIddict 7.10.1 ve `Logging.Abstractions` 8.0.2, `DependencyInjection.Abstractions` 8.0.2 ister. Ölçüldü (`dotnet restore`, 2026-12-29, ana dalın geçici kopyası, SDK 11.0.100-rc.3, yeni ve eski çözücü): üçü 8.0.2 iken Auth, Auth test projeleri ve
`tests/tenancy/TenantArchitecture.TenancyTests` temiz yüklenir. Yalnız Application yükseltilirse Persistence `NU1605` (sürüm düşürme) hatası verir. OpenIddict yalnız Infrastructure'da kalırsa eski 8.0.1 satırlarıyla da yüklenir; Application onu doğrudan
alırsa yüklenmez. CI'nin SDK 8'iyle ölçülmedi; DL-0'ın ilk adımı yineler.

**Auth dışında etkilenen tek proje:** `tests/tenancy/TenantArchitecture.TenancyTests` Auth'un Infrastructure projesine başvurur; IdentityModel paketleri orada da 8.23.0'a çıkar (ölçüldü). Proje dosyası değişmez; tek yeni test eklenir (AC-18) ve bütün testleri DL-0'da koşulur.

**Kurulu paket ağacı.** Bekçi `.csproj` satırlarını değil, geri yüklemenin **gerçekten kurduğu** ağacı okur (`obj/project.assets.json`): bir sürüm hiçbir proje dosyasında yazmadan, başka bir paketin peşinden de değişebilir. Ağaç dosyası yoksa test geçmez, düşer. DL-0 satırlarıyla ölçülen ağaç
(aynı geçici kopya, 2026-12-29), geçişli paketler dahil:

| Paket | Api, Auth testleri, `TenancyTests` | Infrastructure | Application, Persistence |
|---|---|---|---|
| `Microsoft.IdentityModel.Tokens`, `.Logging`, `.Abstractions` | 8.23.0 | 8.23.0 | 8.23.0 |
| `Microsoft.IdentityModel.JsonWebTokens`, `System.IdentityModel.Tokens.Jwt` | 8.23.0 | 8.23.0 | yok |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 8.0.11 | 8.0.0 | yok |
| `Microsoft.IdentityModel.Protocols`, `.Protocols.OpenIdConnect` (JwtBearer getirir) | 7.1.2 | 7.0.3 | yok |
| `OpenIddict.Abstractions`, `.Server`, `.Server.AspNetCore` | 7.10.1 | 7.10.1 | yok |
| `Microsoft.Extensions.DependencyInjection.Abstractions`, `.Logging.Abstractions` | 8.0.2 | 8.0.2 | 8.0.2 |
| `MongoDB.Driver` | 2.27.0 | 2.27.0 | yalnız Persistence: 2.27.0 |

Canlıya giden ağaç Api'ninkidir. JwtBearer DL-0'da **yükselmez**, 8.0.x'te kalır; getirdiği `Protocols` paketlerinin ana sürümü IdentityModel'inkinden bugün de farklıdır ve bu fark DL-0'da değişmez. Bekçi ikisini de sabitler. Auth'un `tools` altındaki araç projeleri de aynı ağacı alır; onların
dökümü (`dotnet list package --include-transitive`) DL-0 PR'ına konur.

### 7.2 Değiştirilecek kütüphane varsayılanları

| Varsayılan (7.10.1) | Paketin istediği |
|---|---|
| Kullanılmış yenileme belirteci 30 saniye daha geçer | hoşgörü **yok** (`null`). Değer 0 yazılmaz: 0'da, kullanım zamanı boş olan kayıt yeniden kullanılabilir sayılır |
| Erişim belirteci şifrelidir | yalnız imzalı; MCP sunucusu JWKS ile okur |
| Yenileme belirteci uzun, kendi kendini taşıyan değerdir | kısa başvuru değeri; içerik veri tabanında şifreli |
| `plain` PKCE yöntemi açıktır | yalnız `S256`; PKCE her istekte zorunlu |
| Düz HTTP isteği reddedilir | Gateway'den gelen istek `http` olabilir; denetim kapatılır, veren ve ilan edilen bütün adresler `https` olmak zorundadır (AC-15) |
| `/.well-known/openid-configuration` da yayımlanır | yalnız `oauth-authorization-server` |
| Erişim belirtecine kendi `oi_` alanlarını ekler | `oi_` alanları çıkarılır; bağlantı `grant_id` ile taşınır |
| Toplu iptali uyarlayıcı yazar; hazır depolardaki koruma bize kendiliğinden gelmez | toplu iptal her kaydın `ConcurrencyToken` değerini de değiştirir (AC-28) |
| Süresi dolmuş belirtecin yeniden kullanımını aramaz: süre denetimi kayıt denetiminden önce koşar | önce kayda bakan küçük bir adım eklenir; kullanılmış kayıt süresi dolsa da bağlantıyı bitirir (AC-34) |
| Ham anahtarlarda listedeki ilk anahtar imzalar; sertifikada tarihe göre kendisi seçer | sertifika verilmez, ham RSA anahtarı verilir; etkin anahtar listede ilktir |

**Ölçülmedi:** birlikte derlenmesi; uyarlayıcının gerçek satır sayısı (arayüzler: belirteç 43, izin 32, istemci 42 üye; kullanılmayan üye açık hata verir); kapsam deposunun gerekip gerekmediği.
Metaveride Web adresinin gösterilmesi kaynakta mümkün görünüyor (listedeki ilk izin adresi ilan edilir), denenmedi. **DL-0 bu denemedir**; olmazsa iş durur ve Auth sahibine sorulur, elle
protokol yazmaya geçilmez.

## 8. Runtime Constraints

- Portlar: Gateway 5000, Web 5001, Auth 5056. Dışarıdan gelen istek Gateway'den, izin ekranı Web'den geçer; Auth doğrudan açılmaz. MCP sürecinin kalıcı portu yoktur (AY-4); bu pakette port numarası geçmez.
- **Kaynak kimliği (CT-11).** `ConnectorAuth:Resource` bir **kimliktir**, dinleme adresi değildir: MCP sürecindeki karşılığıyla harfi harfine aynı yazılır. Yerel testte uydurma bir ad kullanılır (ör. `https://connector.example.test/mcp`) ve test kaynağı
  boş bir porta açılır. Gerçek istemci kimliği bağlandığı adresle karşılaştırır; bu yüzden dışa açılırken değer dış HTTPS adresidir ve yalnız ayarda değişir.
- **İstek sırası.** Kütüphane metaveri, JWKS ve hatalı token isteklerini `UseAuthentication` içinde yanıtlar (Auth `Program.cs:215`); kiracı ara katmanı (`:216`) ve denetleyiciler (`:241`)
  sonra gelir. Bu yüzden kapı denetimi, gövde sınırı ve hız sınırı **tek ara katmanda, `UseAuthentication`'dan önce** koşar; denetleyici özniteliğine bırakılmaz.
- **Kapı (DL-0).** `ConnectorDoorMiddleware` kapalıyken metaveri yoluna, `/api/auth/connector` altındaki her yola ve `/internal/connector-tokens/status`'a 404 döner. Bu ara katman olmasa kiracısız istek Auth'un kiracı ara katmanından 400
  alırdı. DL-0'da ayara bakmaz, hep kapalıdır; ayara DL-1'de bağlanır. DL-0 Gateway'e dokunmaz: dışarıdan gelen kiracısız istek o yayında Gateway'de bugünkü 400'ü alır, Auth'a hiç ulaşmaz.
- **Hız sınırının sayacı.** Bulut istemcisinde bütün kullanıcılar aynı adresten gelir; adres başına toplam sayaç herkesi birden kapatır. Bu yüzden:
  - token ucu, belirteç başına: sunulan kodun ya da yenileme belirtecinin özeti başına dakikada 10 istek; aşılırsa istek kütüphaneye girmeden 429 alır. Sayaç bellekte en çok 50.000 özet tutar; dolunca en eski düşer;
  - token ucu, adres başına: 15 dakikada 30 **tanınmayan** istek (bozuk gövde ya da kayıtta hiç bulunmayan değer). Sınır aşılınca yalnız yeni tanınmayan istekler `invalid_grant` yerine 429 alır. **Geçerli yenileme hiçbir zaman adres sınırına
    takılmaz**; tanınan ama bitmiş bağlantı da sınırdan bağımsız `invalid_grant` alır ki istemci beklemeden yeniden bağlansın. Emsal: şifre bağlantısında geçerli bağlantı sayılmaz (`PasswordDoorRateLimiter.cs:98-111`);
  - izin ucu: oturum varsa kullanıcı başına, yoksa kaynak adresi başına;
  - kaynak adresi var olan `ClientAddressResolver`'dan gelir, istemcinin yazdığı başlıktan değil.
- **Kiracı:** token ucu kiracı başlığı istemez; kiracı, bulunan kayıttan okunur (adlı istisna, Bölüm 4). Geliştirme'deki varsayılan kiracı bu yollarda **iki tarafta da** kullanılmaz: Gateway onu açık uç denetiminden
  önce yazıyor (`gateway/Diten.ApiGateway/Middleware/TenantResolutionMiddleware.cs:204-213`), bu yüzden dört yol ondan önce ayrılır.
- **Kaynak (origin) izinleri.** Bağlayıcı yolları (metaveri ve `/api/auth/connector` altı) başka sitelerden, tarayıcıyla yalnız `ConnectorAuth:AllowedOrigins` listesindeki kaynaklara açılır. Liste açık yazılır, joker kabul edilmez ve **boş doğar**: ilk istemci
  sunucudan sunucuya çağırır, tarayıcı izni gerektirmez. Auth, kaynak politikasını yola göre **seçer**: bağlayıcı yolunda bu liste, öteki yollarda servisin kendi politikası geçerlidir. Zincire ikinci bir kaynak kuralı **eklenmez**; istek başına tek politika koşar, `UseAuthentication`'dan önce. Listede olmayan kaynağa izin başlığı dönmez (AC-56). Liste ileride doldurulursa Gateway'in açık listesi aynı değişiklikte ele alınır.
- **Kapsam ve yetki (KR-8).** İki okuma kapsamının ikisi de hesabın **okuma anahtarını** ister. İzin verilirken ve **her yenilemede** güncel yetki okunur; anahtar yoksa kapsam verilmez.

| Hesap | Aranan anahtar | Anahtarın sahibi |
|---|---|---|
| ajan (DL-2) | `platform.tasks.agent.read`. `platform.tasks.read` onun yerine **geçmez**: o, ekran yetkisidir | MOD-0024-FU04 §14 (DL-4 açar) |
| insan (yalnız DL-1 denemesi) | `platform.tasks.read` (`TaskModels.cs:13`); dar anahtar ajanındır ve DL-1'de henüz yoktur | MOD-0024 |

- **Metin okuma anahtarı** (`platform.tasks.agent.read-text`, MOD-0024-FU04 §14) bağlantı için aranmaz ve ayrı kapsam istemez; ajanda varsa durum ucunun izin listesinde görünür.
- **Hesap türü (CT-10).** İzin verirken, her yenilemede ve her durum sorusunda hesabın **kayıtlı** türüne bakılır; belirteçteki değere bakılmaz.
- **Ajanın sahibi (DL-2).** Kural MOD-0360-FU04'ündür: `AgentOwnerEligibility` (sahip aynı kiracıda, etkin, silinmemiş ve türü `Human`). Aynı işlev **üç yerde** geçerlidir: izin verme onu doğrudan, yenileme ve durum ucu ortak `IConnectorGrantEvaluator` üzerinden çağırır. Platform aynı kuralı
  `GET /internal/users/agent-identity` ucunda görür (uygun değilse 404 `AGENT_IDENTITY_INELIGIBLE`); iki yanıt aynı işlevden geldiği için ayrışmaz. Bu paket ikinci bir kural yazmaz. Sahip okunamazsa sonuç "uygun değil" değil, "bilinmiyor"dur.
- **Okuma tüketimden önce.** Yenilemede hesap, ajanın sahibi, kiracı, kiracı ayarı ve yetki, belirteç "kullanıldı" yazılmadan **önce** okunur. Okuma düşerse belirteç harcanmaz, istemci aynı belirteçle yeniden dener.
- **Süreler.** Yenileme ömrü = 14 gün, kiracının `RefreshTokenLifetimeDays` ayarı ve iznin kalan süresinden **en kısası**. Erişim ömrü = 10 dakika ile kiracının `SessionTimeoutMinutes` ayarından kısa
  olanı. 90 günlük izin süresinin kiracı ayarlarında karşılığı yoktur.
- **Kesmenin etkisi.** MCP sunucusunda **bir sonraki çağrı** (CT-8). 10 dakikalık belirteç ömrü yalnız durum ucuna sormayan bir okuyucu için üst sınırdır; v1'de böyle bir okuyucu yoktur.

**Anahtarlar** yalnız dağıtım ayarındadır; kapı açıkken biri eksikse servis **açılmaz**.

| Anahtar | Ne işe yarar | Kural |
|---|---|---|
| İmza | erişim belirtecini imzalar; açık yarısı JWKS'te | RSA en az 2048 bit; `active`, isteğe bağlı `next` ve `previous`, her biri ayrı `kid` |
| Şifreleme | kodun ve yenileme kaydının içeriğini şifreler; dışarı verilmez | zorunlu: kütüphane bu anahtar olmadan açılmaz. İmza anahtarından ayrıdır |

- **Planlı imza anahtarı değişimi, dört adım (CT önerisi):** (1) yeni anahtar bütün Auth örneklerinde `next` olarak JWKS'te **yayımlanır**; (2) en az 24 saat **beklenir**, okuyucular listeyi tazeler; (3) `active`
  yapılır, eskisi `previous` olur; (4) erişim belirtecinin ömrü dolunca `previous` **kaldırılır**.
- **Planlı şifreleme anahtarı değişimi:** yeni anahtar önce bütün örneklere yalnız çözen olarak eklenir, sonra şifreleyen yapılır; eskisi en uzun yenileme ömrü (14 gün) dolana kadar çözmeye devam eder.
- **Sızıntıda acil çıkarma:** sızan imza anahtarı bekleme olmadan ayardan ve JWKS'ten çıkarılır, okuyucuların anahtar listesi hemen tazelenir (MCP süreci yeniden başlatılır); eski belirteçler geçersiz olur, istemciler
  yeniler. Sızan şifreleme anahtarı çıkarılınca bütün kodlar ve yenilemeler okunamaz olur ve kullanıcılar yeniden bağlanır.
- Servis kimliği imzalayanı yalnız etkin anahtarı tanır (`ServiceIdentityTokenIssuerOptions.cs:3-9`); önceki anahtar düzeni doğrulayan taraftadır (`TrustedServiceTokenValidationExtensions.cs:205-218`). Örnek alınan ikincisidir.

### 8.1 Erişim belirtecinin içeriği (MOD-0024-FU04 ile ortak sözleşme; CT kararı 2026-12-29)

Belirteç **yalnız** şu 12 alanı taşır. Tek yazılı yeri burasıdır; MOD-0024-FU04 §7.1 buraya atıf yapar. İki paket ayrışırsa o paketin DL-3'ü başlamaz.

| Alan | Değer |
|---|---|
| `iss`, `aud` | ayardaki veren adresi; ayardaki kaynak kimliği (`ConnectorAuth:Resource`), `/mcp` dahil tam |
| `sub`, `tenant_id` | kullanıcı ve kiracı |
| `actor_type` | her zaman `tenant_user` |
| `account_kind` | hesap türünün adı. Alanın ve değer kümesinin tek kaynağı MOD-0360-FU04 Bölüm 10 DL-2'dir (dış türler MOD-0360-FU05). Bağlantı yalnız iki türle kurulabildiği için burada yalnız `Human` ve (DL-2) `Service` görülür |
| `client_id` | istemci |
| `grant_id` | bağlantının kimliği: rastgele, kişisel veri taşımaz. Bir kullanıcının aynı istemciyle iki bağlantısını yalnız bu ayırır |
| `scope` | verilen kapsamlar, boşlukla ayrılmış (CT-9) |
| `exp`, `iat`, `jti` | zamanlar; belirtecin kendi kimliği (çağrı kaydı için) |

**Yoktur:** rol, izin, ad, e-posta. MCP sunucusu imzayı (yalnız RS256, JWKS'teki `kid`), `iss`, `aud`, `exp` ve `scope`'u kendisi denetler, sonra durum ucuna sorar; bu belirteci başka uca **iletmez**.

**JWKS nereden okunur (iki pakette aynı).** MCP süreci, `GET /api/auth/connector/jwks`'i **iç Auth adresinden** okur; Gateway'den ve metaverideki dış adresten okumaz. `iss` yine ayardaki dış veren adresidir, okunan adresten türetilmez. Liste en geç 12 saatte
bir ve tanınmayan bir `kid` gelince tazelenir (en sık 5 dakikada bir); yeni imza anahtarı bu yüzden en az 24 saat önceden yayımlanır. Anahtar bilinmiyor ve liste okunamıyorsa çağrı 503 alır (MOD-0024-FU04 §7.1 ile aynı). Dış istemciler aynı listeyi metaverideki adresten, Gateway üzerinden okur.

### 8.2 Durum ucu (iç uç)

`POST /internal/connector-tokens/status` · gövde: `grant_id`, `sub`, `tenant_id`, `client_id`. Bağlantı `grant_id` ile bulunur; öteki üç alan kayıtla karşılaştırılır.

| Yanıt | Ne zaman | MCP sunucusunda (MOD-0024-FU04) |
|---|---|---|
| 200 `{ "active": true, "permissions": […] }` | hesap açık, türü bağlanabilir, ajansa sahibi uygun, kiracı açık, bağlantı sürüyor, istemci açık, parola ve kaynak kimliği değişmemiş. `permissions` = hesabın **şu anki** etkin izinlerinden yalnız **bağlayıcının anahtarları** (aşağıda); ajanda önce `AgentPermissionCeiling.Apply` uygulanır | çağrı sürer; araca izin yoksa `FORBIDDEN` |
| 200 `{ "active": false }` | bunlardan biri değilse; izin süresi dolmuşsa; `grant_id` tanınmıyorsa; öteki üç alandan biri kayıtla uyuşmuyorsa. Neden yanıtta yazmaz, Auth günlüğünde yazar | 401 |
| 400 | gövde eksik ya da biçimi bozuk | 503 |
| 401 / 403 | servis belirteci yok ya da geçersiz / kitlesi ya da servisi uymuyor | 503 |
| 404 | kapı kapalı; ya da gövdedeki kiracı servis belirtecininkinden farklı | 503 |
| 503, ya da süre dolarsa | hesap, ajanın sahibi, kiracı ya da yetki okunamadı. "Kapalı" ile "bilinmiyor" ayrıdır | 503; hiçbir sorgu çalışmaz |

- **Bağlayıcının anahtarları.** Yanıt şu kapalı listenin dışında izin taşımaz: `platform.tasks.read` (yalnız insan denemesi), `platform.tasks.agent.read`, `platform.tasks.agent.read-text`. Hesabın öteki izinleri MCP sürecine hiç gitmez. Liste kodda tek yerdedir
  (`ConnectorPermissionKeys`); öneri anahtarı MOD-0024-FU04 DL-5 ile, yeni sürümle eklenir.
- **Yalnız servis kimliğiyle** çağrılır: MOD-0033-FU02'nin verdiği, `actor_type = service` taşıyan 5 dakikalık belirteç; yeni kitle `TRUSTED_CONNECTOR_STATUS_CONSUMER`, tek izinli servis MCP sürecinin **kendi** adı (CT-12; `Diten.Platform.McpServer`, AY-12). Ortak iç anahtar
  (`X-Internal-Api-Key`) burada **geçmez**. Servis belirteci kiracıya bağlıdır; gövdedeki `tenant_id` onunla aynı olmak zorundadır.
- Gateway'den yayımlanmaz: `ocelot.json`'da `/internal` rotası yoktur ve eklenmez. Auth'ta `/internal` yolları kiracı başlığı istemez (`services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Middleware/TenantResolutionMiddleware.cs:141`).
- **Süre sınırları (iki pakette aynı).** MCP süreci → Auth durum sorusu **3 saniye**. Auth'un bu yanıt için Platform'a yaptığı okumaların **toplamı 2 saniye**; dolarsa Auth 503 döner. İçteki süre dıştakinden kısadır, böylece MCP süreci hep açık bir yanıt alır.
  Yeniden deneme yoktur. 3 saniye, gerekirse servis belirtecini almayı da kapsar; belirteç ömrü boyunca aynı kiracı için yeniden kullanıldığından bu seyrektir.
- **Kiracı bağlamı.** `/internal` yolunda kiracı bağlamı kurulmaz; depolar ise kiracıya göre süzer (`RepositoryBase.cs:18-20`). Bağlam, **doğrulanmış servis belirtecinin** `tenant_id` alanından, `TenantScope.Begin` ile kurulur; gövdeden ya da başlıktan
  kurulmaz. Gövdedeki kiracı farklıysa hiçbir kayıt okunmadan **404** döner (kiracılar arası erişim kuralı); neden Auth günlüğündedir.
- **Auth'taki doğrulama.** Platform'un doğrulayıcısı `Diten.Platform.API` içindedir, Auth kullanamaz; aynı kural Auth'ta ayrı bir adlı şemadır: `ConnectorStatusServiceToken`. Ayarı `ConnectorAuth:ServiceTokenValidation`: `Issuer`, `CurrentKeyId`,
  `CurrentPublicKeyPem`, isteğe bağlı üçlü `PreviousKeyId`, `PreviousPublicKeyPem`, `PreviousValidUntilUtc` (alan adları `TrustedServiceTokenValidationOptions.cs:7-12` ile aynı). Yalnız RS256. Servis kimliği anahtarı değişirken önce burada yeni anahtar
  etkin, eskisi önceki yapılır; sonra imzalayan değişir. Kapı açıkken etkin anahtar ya da üçlünün bir parçası eksikse servis açılmaz.
- **Yanıt saklanmaz**, önbelleğe alınmaz. Kiracı durumu Platform'dan her seferinde okunur (`GET /api/internal/tenants/{id}/status`).
- **Tek yazma: kapalı kiracı.** Platform kiracının açık **olmadığını** kesin olarak söylerse uç `active: false` döner ve o bağlantıyı `tenant-closed` nedeniyle bitirir (`EndConnectorGrantOnClosedTenantCommand`). Durum okunamazsa (503) hiçbir şey bitmez.
  Bitirme yazılamazsa yanıt yine `active: false`'tur; sonraki soru yeniden dener. Bitirme koşullu yazmadır: aynı anda gelen iki sorudan yalnız biri bitirir; `EndedAtUtc`, `EndedBy` ve `EndReason` ikinci yazmada **değişmez**.
  Denetimin deneme ve sonuç kimlikleri rastgele değildir, `grant_id` ile bitme nedeninden **türetilir**; yazıcı aynı kimliği ikinci kez yazmadığı için iki soru ya da yarıda kalıp yinelenen bir bitirme yine tek deneme ve tek sonuç satırı bırakır (Bölüm 21). Öteki olumsuz yanıtlar hiçbir şey yazmaz.
- MCP sunucusu servis belirtecini ömrü boyunca, yalnız aynı kiracı için, tekrar kullanabilir; **durum yanıtını saklayamaz**. Çağıran istemci MOD-0024-FU04 DL-3'ün işidir.
- Bir servis istemcisinin tek kitlesi vardır (`ServiceClientIdentity.cs:7`): MCP süreci için bir istemci kaydı ve bağlanan her kiracı için bir servis izni gerekir. İkisi de dağıtım ayarıdır.

## 9. Layout & Shell Contract

- **İzin ekranı:** `W/Views/Account/ConnectorAuthorize.cshtml`, **`Layout = null`**. Giriş sayfası gibi kabuksuzdur (`Login.cshtml:4`); menü ve başka bağlantı
  dikkat dağıtır. `_LayoutTenantShell` kullanılmaması bilinçli sapmadır.
- **DL-3:** yeni sayfa yok; var olan Profil ve Kullanıcılar ekranlarının `Layout = "_LayoutTenantShell"` satırı değişmez (`frontend/Diten.Web/Views/Governance/Users/Index.cshtml:7`).

## 10. Backend File Convention

`Features/ConnectorAuthorization/` altında `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`, `Validators/`, tek `ConnectorAuthorizationModels.cs`. Yeni
klasör olduğu için adlar standarttır: `ApproveConnectorGrantHandler`, `RevokeConnectorGrantHandler`. OAuth uçlarının yanıtı RFC biçimindedir (`error`, `error_description`); Diten'in
`Response<T>` zarfı yalnız DL-3 uçlarında kullanılır.

**Akış (DL-1)**

1. İstemci tarayıcıyı `/connector/authorize` adresine (Web) gönderir; metaveri bu adresi gösterir.
2. Web, sorguyu değiştirmeden Auth `GET /api/auth/connector/authorize`'a iletir (Gateway üzerinden, yönlendirme izlemeden). Auth isteği doğrular ve üç yanıttan birini verir:
   **giriş gerekli** (kiracı kimliğiyle), **izin gerekli** (istemci adı, dönüş adresinin alan adı, kapsamlar, hesap adı, **karar bileti**) ya da **hata**.
3. Oturum yoksa Web var olan giriş sayfasına kiracı kimliğiyle gönderir (`returnUrl` yolu hazır: `AccountController.cs:97-101`, `:181`). Kod doğrulama (MFA), kilit ve hız sınırı bugünkü gibidir.
4. Kullanıcı şifresini yeniden yazıp "İzin ver" der (AK-S4) ya da "Reddet" der. Web, kararı kullanıcının belirteci ve **karar biletiyle** `POST` eder; Auth **bütün denetimleri baştan yapar**, bileti harcar,
   denetim satırını ve izni yazar, kodu üretir (sıra aşağıda).
5. Web tarayıcıyı Auth'un verdiği adrese **olduğu gibi** yönlendirir; adresi yeniden kurmaz (`state` ve `iss` düşmesin). İstemci kodu token ucunda belirtece çevirir.

**Karar bileti.** Karar ucu, Web sayfasındaki sahtecilik korumasından ayrı olarak kendi korumasını taşır.
Bilet sunucuda tutulur; kullanıcıya, istemciye ve isteğin bütün alanlarına bağlıdır, 10 dakika yaşar, bir kez kullanılır. Biletsiz ya da başka isteğin biletiyle gelen `POST` reddedilir.

- **Bilet taşıyan yanıt yalnız Web'e verilir:** Web, Auth'a giderken `ConnectorAuth:WebKey` değerini `X-Connector-Web-Key` başlığında taşır. Anahtar yok ya da yanlışsa Auth 403 döner ve bilet üretmez. Emsal: kendi anahtarı olan iptal akışı (`InternalTokenRevocationsController.cs:10-15`).
- **"İzin ver" sırası:** (1) biletin geçerliliği okunur, harcanmaz; (2) bütün denetimler; (3) şifre; (4) bilet **tek koşullu yazmayla** harcanır; (5) denetim satırı, izin, kod. Yanlış şifre bileti harcamaz: kullanıcı aynı sayfada, biletin süresi ve hesap kilidi içinde yeniden dener.
- **"Reddet"** de bilet ister ve harcar, şifre istemez.
- **Şifre ve kilit kuralı tek dosyadadır:** `AccountPasswordReauthenticator` (DL-1). Sırası bugünkü e-imza kuralıdır:
  (1) kiracının kilit ayarı okunur; okunamazsa durur; (2) hesap kilitli mi; (3) şifre; yanlışsa ortak sayaç tek yazmayla artar; (4) hesap etkin mi; (5) **koşullu sahiplenme**: saklı kayıt o anda kilitli değilse ve sınırın altındaysa sayaç tek koşullu yazmayla sıfırlanır (`TryClaimSignInAsync`);
  yazma tutmazsa hesap bu arada kilitlenmiştir ve doğru şifre de geçmez; (6) giriş zamanı yazılır.
  İzin ekranı ve e-imza aynı dosyayı çağırır; ikinci bir kilit kuralı yazılmaz. **Ortak dosya yalnız sonuç döner** (doğrulandı, ayar okunamadı, hesap yok, kilitli, yanlış şifre ve kalan deneme, kapalı hesap, sahiplenme tutmadı); **yanıt kodu ve denetim satırı çağıranda kalır.**
- **DL-2'de izin ekranı ajana açıktır.** MOD-0360-FU04 e-imza için yeniden doğrulamayı ajana kapatır; o ret e-imzanın kendi kapısındadır, ortak dosyaya konmaz. Ajan izin ekranında kendi şifresini yeniden yazar (KR-9), e-imza ona kapalı kalır.

**Bitirme (DL-1).** `IConnectorGrantRevocationWriter` izni ve kayıtlarını bitirir. Üç yoldan çalışır:

- *İterek:* `SessionRevocationWriter.CloseAsync` içindeki ikinci tarama adımında (`SessionRevocationWriter.cs:106-121`). Bitiren nedenler: `deactivated`, `deleted`, `admin-reset`,
  `password-reset`, `user-revoked-all`, `admin-revoked`. Tek oturumdan çıkış bağlantıyı bitirmez.
  DL-2 **yeni neden eklemez**, çünkü MOD-0360-FU04 de eklemez: var olan hesap ajana çevrilmez, ajan insana devredilmez (o paketin SK-10, SK-11'i); tür değişimi diye bir oturum kapatma yoktur. Ajanda yeni şifre ve sahip değişimi yönetici
  sıfırlamasıdır (`admin-reset`); bağlantı kesme ve sahibin uygunluğunu yitirmesi `admin-revoked`'dur. Dördü de bu yoldan bağlantıyı **o an** bitirir.
- *Durum sorusunda:* yalnız kiracı kapalıysa (Bölüm 8.2).
- *Çekerek:* her yenilemede `IConnectorGrantEvaluator` bakar: hesap etkin mi, türü bağlanabilir mi, ajansa sahibi uygun mu, kiracı açık mı, parola parmak izi aynı mı, istemci açık mı, kaynak kimliği aynı mı, izin süresi doldu mu, kapsamın yetkisi sürüyor mu. Biri "hayır" ise bağlantı **biter**
  ve nedeni yazılır (tür ya da sahip için `account-not-eligible`; bu, bağlantı kaydının bitme nedenidir, oturum kapatma nedeni değildir). Kullanıcının kendi şifre değişikliği bu yoldan ve durum sorusunda, parola parmak iziyle yakalanır; şifre değiştirme akışına yeni bir bağ eklenmez.

Rol ya da izin değişikliği bağlantıyı **o an** bitirmez; MCP sunucusu bir sonraki çağrıda yeni yetkiyi görür. Bir sonraki yenilemede yetki hâlâ yoksa bağlantı biter ve kullanıcı yeniden bağlanır.

Yeni belirteç yazıldıktan sonra izin ve hesap **yeniden** okunur (emsal `IssuedSessionGuard`); arada bitmişse belirteç verilmez.

## 11. Frontend File Contract

DataTable yok (`golden_reference: none`).

**İzin ekranı (DL-1).** Gösterir: istemcinin adı; dönüş adresinin alan adı; hangi hesapla girildiği; ne yapabileceği ("Görev Merkezi'ndeki işlerinizi okuyabilir") ve yapamayacağı
("Hiçbir işi değiştiremez, onaylayamaz, silemez"); iznin 90 gün süreceği; şifre alanı (AK-S4); "İzin ver", "Reddet", "Başka hesapla gir".

- Sayfayı açmak izin vermez; yalnız sahteciliğe karşı korumalı ve karar biletli `POST` verir.
- Sayfa başka sitede çerçeve içinde açılamaz (`frame-ancestors 'none'`) ve önbelleğe alınmaz.
- Metinler ve hatalar 7 dilde, `SharedResource` içinde; ana renk `--bs-primary`. Sayfa yardım metnini kendi içinde taşır.
- İstemci ya da dönüş adresi geçersizse hata sayfası gösterilir ve **hiçbir yere yönlendirilmez**.
- Sayfa genel oturum süzgecinden muaftır: süzgeç oturumsuz isteği kiracı kimliği **olmadan** girişe yollar (`frontend/Diten.Web/Filters/ShellAccessFilter.cs:147-151`), akış ise kiracı kimliği ister. Denetimi Auth yapar.
- Giriş sırasında şifresini değiştirmek zorunda kalan kullanıcı Work Center'a gider (`AccountController.cs:455`); bağlantıyı **istemciden yeniden başlatır**. Yardım metni bunu söyler; giriş akışı değiştirilmez.

**Bağlı uygulamalar (DL-3).** Profil'de bir bölüm (ad, verildiği tarih, son kullanım, "Bağlantıyı kes") ve Kullanıcılar detay panelinde aynı liste. Kesme onay sorar.

## 12. Validation Rules

| Girdi | Kural | Yanıt |
|---|---|---|
| `client_id` | ayarda var ve açık | hata sayfası, yönlendirme yok |
| `redirect_uri` | istemcinin listesindekiyle harfi harfine aynı | hata sayfası, yönlendirme yok |
| `response_type` | yalnız `code` | `unsupported_response_type` |
| `code_challenge`, `code_challenge_method` | zorunlu; yalnız `S256` | `invalid_request` |
| `scope` | `reference.read`, `workitems.read`, isteğe bağlı `offline_access`; başkası (ayrılmış iki ad dahil) | `invalid_scope` |
| hesap türü (izin verme) | CT-10 | 403; bilet verilmez |
| istemcinin kiracısı (izin ucu ve izin verme) | hesabın kiracısıyla aynı | 404; bilet verilmez, istemcinin adı ve kiracısı açıklanmaz |
| ajanın sahibi (izin verme, DL-2) | `AgentOwnerEligibility` | 403 `AUTH_AGENT_OWNER_REQUIRED` (kod MOD-0360-FU04'ündür); bilet verilmez |
| `resource` | yoksa ayardaki kaynak kimliği; varsa ona tam eşit | `invalid_target` |
| `state` | varsa başarı ve hata dönüşünde aynen geri verilir | — |
| `X-Connector-Web-Key` (izin ucu, `GET`) | ayardaki değerle aynı; sabit süreli karşılaştırma | 403; bilet yok |
| karar bileti ("İzin ver" ve "Reddet") | bu kullanıcının, bu istemcinin ve bu isteğin; kullanılmamış; 10 dakikadan yeni | 400; kod üretilmez |
| şifre (izin ekranı, AK-S4) | hesabın şifresi; yanlış denemeler var olan hesap kilidine sayılır | alan hatası; kod üretilmez, bilet harcanmaz |
| token isteği gövdesi | form; JSON ya da sorgu dizesinde `code`, `refresh_token` yok; en çok 8 KB | `invalid_request` |
| `code`, `code_verifier`, `refresh_token` | geçerli, süresi dolmamış, aynı istemci ve dönüş adresi | `invalid_grant` |
| durum ucu gövdesi | dört alan zorunlu; `grant_id`, `sub`, `tenant_id` Guid | 400 |
| durum ucu, gövdedeki `tenant_id` | servis belirtecinin kiracısıyla aynı | 404 |
| Ayar: `AllowedOrigins` | tam kaynak (şema, ad, port); `https`, Geliştirme'de yerel `http`; joker yok; boş olabilir | servis açılmaz |
| Ayar: dönüş adresi | `https`; joker yok; `http` yalnız Geliştirme'de ve yalnız yerel makine | servis açılmaz |
| Ayar: bağlayıcının imza anahtarı, şifreleme anahtarı ve vereni (AY-9) | üçü de bugünkü girişin değerinden farklı (AY-9). CT önerisi (CT-5): servis kimliğinin değerinden de farklı; imza ve şifreleme anahtarı birbirinden de farklı | servis açılmaz |
| Ayar: imza ve şifreleme anahtarı, Web anahtarı, servis belirteci doğrulama anahtarı, veren, kaynak, istemcinin kiracısı | dolu ve biçimi doğru; veren ve kaynak `https` (Geliştirme'de yerel `http`, porta bakılmaz); anahtar kimlikleri birbirinden farklı | servis açılmaz |

## 13. Failure Path to Verify

| Durum | Beklenen |
|---|---|
| Aynı kod iki kez kullanılır (süresi içinde ya da sonra) | ikincisi `invalid_grant`; ilkinden doğan bağlantı biter |
| Eski yenileme belirteci yeniden kullanılır (süresi içinde ya da sonra) | `invalid_grant`; **yalnız o bağlantı** biter, kullanıcının Diten oturumları ve öteki bağlantıları sürer |
| Aynı yenileme iki istekte aynı anda gelir | en çok biri belirteç alır; bağlantı **biter**, alınan belirteç de sonraki kullanımda geçmez (KR-4) |
| Başka kiracının kullanıcısı izin ekranına gelir | 404; istemcinin adı ve kiracısı açıklanmaz |
| Durum sorusunun gövdesinde servis belirtecininkinden başka kiracı var | 404; hiçbir kayıt okunmaz |
| Kiracısı henüz bilinmeyen istekte kiracıya ait bir kayda yazılmak istenir | hata; süzgeçsiz yazma yoktur |
| Listede olmayan bir siteden tarayıcıyla token ya da metaveri isteği | izin başlığı yok; tarayıcı yanıtı sayfaya vermez |
| Platform yöneticisi oturumu | 403 |
| Şifresini değiştirmesi zorunlu kullanıcı | izin veremez; önce şifre değiştirme sayfası |
| Türü `Unknown`, düz `Service`, `Supplier`, dış tür ya da tanınmayan değer olan hesap | izin veremez; istemci adı ve kapsam gösterilmez |
| Bağlanmış insan hesabının türü sonradan değiştirilir | ilk yenileme `invalid_grant`, durum ucu `active: false` |
| Ajanın sahibi kapatılır, silinir ya da türü "Kişi" olmaktan çıkar (DL-2) | bağlantı o an biter; yeni sahip yazılınca ajan yeniden bağlanır |
| Ajanın sahibi okunamıyor (DL-2) | izin ve yenileme `temporarily_unavailable`, durum ucu 503; bağlantı bitmez |
| Kaynak kimliği ayarda değişir | eski bağlantının ilk yenilemesi `invalid_grant`; istemci yeniden bağlanır |
| Yönetici hesabı kapatırken yenileme sürüyor | iki sırada da kapanıştan sonra çalışan yenileme yok |
| Kapatılan hesap yeniden açılır | eski bağlantı geri **gelmez**; kullanıcı yeniden bağlanır |
| Kiracı askıya alınır ya da kapatılır | bağlantı biter (AY-13): yenileme `invalid_grant`, durum sorusu `active: false`; kiracı açılınca geri gelmez, kullanıcı yeniden bağlanır |
| Aynı adresten bozuk istek yağarken geçerli yenileme gelir | geçerli yenileme başarılıdır |
| İzin ekranında şifre yanlış yazılır | bilet harcanmaz; aynı sayfada yeniden denenir |
| Bilet harcandıktan sonra denetim satırı ya da izin yazılamaz | kod yok; kullanıcı istemciden yeniden başlatır |
| Denetim satırı yazılamaz | kod verilmez, izin yazılmaz; istemciye `temporarily_unavailable` |
| Hesap, kiracı, kiracı ayarı ya da yetki okuması başarısız | yenileme `temporarily_unavailable`; belirteç harcanmaz, bağlantı bitmez, aynı belirteçle ikinci deneme başarılıdır |
| "Kullanıldı" yazımı başarısız (veri tabanı) | istek reddedilir. Kütüphane bunu yeniden kullanım sayar ve bağlantıyı bitirebilir; güvenli taraf kabul edilir |
| Durum ucu 3 saniyede yanıt vermez ya da 200 dışında yanıt verir | MCP sunucusu çağrıyı 503 ile reddeder (MOD-0024-FU04) |
| İstemci ayarda kapatılır | sonraki yenileme `invalid_grant`; durum ucu `active: false` |

## 14. Authorization Convention

| Uç | Yetki |
|---|---|
| Metaveri, JWKS, token | anonim; hız sınırlı |
| İzin verme | geçerli kiracı oturumu (`actor_type = tenant_user`), istemcinin kiracısı (başka kiracı 404); hesap türü `Human` (DL-2: ya da ajan); kapsamın gerektirdiği izin; karar bileti. Bileti yalnız Web'in anahtarını taşıyan istek alır |
| Durum ucu | yalnız servis kimliği (Bölüm 8.2); kullanıcı belirteci, bağlayıcı belirteci ve ortak iç anahtar reddedilir |
| Kendi bağlantılarını görme ve kesme (DL-3) | oturum; yalnız kendi kaydı, başkasınınki 404 |
| Yöneticinin görmesi ve kesmesi (DL-3) | `auth.connector-grants.read`, `auth.connector-grants.revoke`; açıkça verilir, varsayılan rolde yoktur; başka kiracı 404 |

**İki yeni anahtarın yeri (DL-3).** İkisi Auth'un izin kataloğuna kiracı kapsamıyla yazılır ve `ExplicitGrantOnlyPermissions`'a eklenir: hiçbir role kendiliğinden gitmez, yetkili kişi açıkça verir. Platform'daki erişim yönetimi manifestine (`AccessGovernanceManifestProvider`) **yazılmaz**: Platform'un
üretim koduna dokunulmaz (Bölüm 6) ve manifest, anahtarların modül eşitlemesiyle dağıldığı yoldur. Manifestte olmayan anahtar `ApiOnlyKeys`'te adıyla yazılmak zorundadır; iki satırın gerekçesi budur.

**`Unknown` reddedilir** (r4'te değişti; r3 kabul ediyordu). Var olan ve kendiliğinden açılan her hesap bu türdedir (`AccountKind.cs:19-20`); bu yüzden DL-1'in insan test hesabına önce yetkili yönetici "Kişi" türünü verir. Bağlanacak asıl hesap ajan
olduğu için sıradan kullanıcıya etkisi yoktur. Ajan (DL-2): türü `Service` **ve** ajan kaydı dolu hesap; düz servis hesabı hiç bağlanamaz. Ajanın kapsamı ve durum ucundaki izinleri kapalı izin listesinden geçer; listeyi Auth uygular, uç yalnız izinli anahtarları döner.

## 15. Gateway / API Routing Decision

- `/api/auth/{everything}` rotası var (`ocelot.json:2277`); authorize, token ve JWKS için **yeni rota gerekmez**.
- **Yeni tek rota:** `/.well-known/oauth-authorization-server` → Auth, yalnız `GET`. İş integration-agent'ındır, ayrı committir.
- Gateway kiracısız isteği 400 ile keser (`gateway/Diten.ApiGateway/Middleware/TenantResolutionMiddleware.cs:213-226`); metaveri, JWKS, authorize ve token için dört **tam yol** varsayılan kiracı adımından
  önce ayrılır, ön ek eklenmez. DL-3 beşinci yolu ekler: `/api/auth/connector/revoke`.
- Durum ucu Gateway'de **yoktur**; servisten servise çağrılır.
- `/mcp`'nin dışarıya hangi yoldan açılacağı bu paketin kararı değildir; MOD-0024-FU04 OQ-6'da kararlaşır. Dışa açılırken kaynak kimliği o kararın adresi yapılır; yalnız ayar değişir.
- Form gövdesinin Gateway'den bozulmadan geçtiği ölçülmedi; AC-19 ölçer.

## 16. Acceptance Criteria

Numaralar r1 ile aynıdır; AC-27 … AC-41 r2 ve r3'te, AC-42 … AC-55 r4'te, AC-56 r5'te, AC-57 ve AC-58 r7'de, AC-59 ve AC-60 r8'de eklendi.

**DL-0 (kapı kapalı)**

- [ ] AC-18 (zorunlu) — Var olan giriş, MFA, yenileme, şifre değişimi ve servis belirteci testleri değişmeden geçer. **Kurulu paket ağacı** (geçişli paketler ve `JwtBearer` 8.0.x dahil) Auth'un dört projesinde, Auth testlerinde ve `TenantArchitecture.TenancyTests`'te Bölüm 7.1'deki tablonun aynısıdır; tablodaki her paket adıyla ölçülür, ağaç dosyası bulunamazsa test düşer.
- [ ] AC-27 (zorunlu) — Kütüphane yükselmesi belirteç biçimini değiştirmez: yükseltmeden önceki biçimde, kütüphanesiz kurulmuş kullanıcı belirteci kabul edilir; yeni üretilen kullanıcı ve servis belirteçlerinin alan adları, türleri ve başlığı bugünküyle aynıdır.
- [ ] AC-28 (zorunlu) — Üç uyarlayıcı gerçek Mongo ile kütüphanenin yöneticileri üzerinden çalışır: aynı kaydı değiştiren iki yazımdan biri eşzamanlılık hatası alır; toplu iptal ile tekil kullanım yarışırsa iki sırada da çalışan belirteç kalmaz ve eski değerle yazan hata alır; istemci deposu ayardan okur ve yazma denemesini reddeder; kullanılmayan üye sessizce boş dönmez, hata verir. **Kiracı bağlamı çözülmemişken** özetle arama kaydı bulur ve bağlam o kaydın kiracısı olur; aynı durumda başka okuma ve her yazma hata verir; bağlam A kiracısıyken B'nin kaydına yazma hiçbir kaydı değiştirmez.
- [ ] AC-29 (zorunlu) — DL-0 yayınında servis anahtar istemeden açılır ve kütüphanenin sunucusu **servis kayıtlarında yoktur** (404'ten çıkarılmaz, kayıt listesinden ölçülür). Dört dış yol ile durum ucu, **Geliştirme dışında ve kiracı başlığı olmadan** Auth'a doğrudan istekte 404 döner (400 değil); `ConnectorAuth:Enabled = true` yazılsa da 404'tür. Öteki yolların yanıtı değişmez.
- [ ] AC-41 (zorunlu) — Geri dönüş iki parçayla kanıtlanır. **Elle prova (DL-0 PR'ında, ana dala girmeden önce; AY-8):** iki ayrı çalışma ağacı, DL-0'dan önceki ve sonraki; ters sırayla geri alınmış hâl derlenir ve var olan testler geçer; aynı veri tabanıyla yeni sürümde açılan oturum eskide, eskide açılan yenide yenilenir; çıktı PR'a yazılır. **Kalıcı test:** eski sürümün belirteç biçiminin sabit örneği (başlık ve alanlar sabit, saat sabit, imza koşuda üretilen test anahtarıyla) yeni sürümde yenilenir.
- [ ] AC-42 (zorunlu) — Kütüphane denemesi yalnız **test sunucusunda** ve üç uyarlayıcıyla, gerçek Mongo'da koşar: kod → belirteç → yenileme çalışır, metaveri izin adresi olarak Web'i gösterir. Sonuç ve ölçülen farklar pakete yazılır. (Üretimde sunucu yine kayıtlı değildir: AC-29.)

- [ ] AC-59 (zorunlu, ana dala girme koşulu; AY-8) — Bütün giriş yolları yeşildir. Aynı test kümesi **üç ağaçta** koşar: DL-0'dan önce, DL-0'la, DL-0 ters sırayla geri alınmışken; üçünde de sonuç aynıdır. Test dosyası DL-0'ın getirdiği hiçbir türe başvurmaz, yalnız HTTP uçlarını ve ana daldaki test yardımcılarını kullanır; öteki iki ağaca **olduğu gibi kopyalanarak** koşulur. Yollar ve mobilin ölçüsü hemen aşağıdadır. Mobilin elle adımı geçmeden ölçüt yeşil sayılmaz.
- [ ] AC-60 (zorunlu; AY-10) — Gerçek Mongo'da, **DL-0'ın bağlayıcı koleksiyonlarında** (`ConnectorToken`, `ConnectorGrant`) TTL yalnız `ConnectorToken.PurgeAtUtc`'dedir; öteki koleksiyonların var olan TTL'leri bu ölçüte girmez: süresi dolmuş kod ve yenileme kaydı iznin bitişinden önce durur, sonra silinir; bağlantı erken bitince silinme öne gelmez. Süresi dolmuş `ConnectorGrant` ve denetim izi satırları durur; ikisinin koleksiyonunda TTL indeksi yoktur. Not: Mongo süresi dolanı varsayılan olarak 60 saniyede bir tarar; test sunucusunda aralık 1 saniyeye indirilir (`ttlMonitorSleepSecs`, emsal `TokenRevocationTtlTests`) ve test sabit bekleme yerine sonucu yoklar.

**AC-59'un giriş yolları**

| Yol | Ne koşulur (gerçek Auth `Program`'ı, gerçek Mongo, HTTP) |
|---|---|
| parola | iki kiracı kapısı ve platform kapısı (`api/platform-auth/login`): doğru şifre girer, yanlış şifre girmez. Mobil ve Web `api/tenant-auth/login` çağırır; `api/auth/login` açık bir uç olduğu ve başka çağıranı olabileceği için burada kalır |
| MFA | `api/tenant-auth/mfa/verify` ve `mfa/resend`: doğru kod oturum açar, yanlış kod açmaz |
| yenileme | `api/auth/refresh-token`: süresi dolmuş erişim belirteciyle yeni çift alınır; eski yenileme ikinci kez geçmez. İki kol: kiracı oturumu ve **platform oturumu** (`RefreshTokenCommandHandler` ikisini ayrı yürütür; platform kolunda yönetici kaydı servisinin yerine test karşılığı konur) |
| çıkış | `api/auth/logout`: çıkıştan sonra o oturumun yenilemesi reddedilir |
| şifre değiştirme | iki kol. **Zorunlu**, `api/tenant-auth/change-password/forced`: yeni belirteç çifti döner, yeni çiftle `me` çalışır, eski oturumun yenilemesi reddedilir, sonraki giriş şifre değişikliği istemez. **İsteğe bağlı**, `api/auth/change-password`: 204 döner, eski oturumun yenilemesi reddedilir, yeni şifre girer, eskisi girmez |
| mobil, **kendiliğinden** | aynı zincir tek testte, mobil istemcinin biçimiyle: **çerez yok**, `Authorization: Bearer` ve `X-Tenant-Id` başlıkları, JSON gövde: `POST api/tenant-auth/login` → `POST api/tenant-auth/mfa/verify` → `GET api/auth/me` → süresi dolunca `POST api/auth/refresh-token` → yeniden `me` → `POST api/auth/logout` → yenileme reddedilir |
| mobil, **elle** | gerçek uygulama (iPhone ve Android), DL-0 dalının çalıştığı **test** ortamına Gateway üzerinden bağlanır. Dört adım: (1) yükseltmeden önce açılmış oturum yükseltmeden sonra düşmeden yenilenir; (2) yeniden giriş, MFA'lı hesapla; (3) erişim belirtecinin süresi dolunca uygulama kendiliğinden yeniler; (4) çıkış |

Mobil uygulamanın kodu bu depoda yoktur, bu yüzden iki parça gerekir: kendiliğinden test sözleşmeyi, elle adım gerçek uygulamayı ölçer. Mobil ekibin bildirdiği uçlar iPhone ve Android'de aynıdır: giriş ve MFA (`mfa/verify`, `mfa/resend`) ile zorunlu şifre değiştirme `api/tenant-auth` altında; yenileme, çıkış, `me` ve isteğe bağlı şifre değiştirme `api/auth` altındadır. Uygulama `api/auth/login` çağırmaz.

**Elle adımı mobil ekip yapar. Test ortamı henüz yoktur.** Elle adımdan ve birleştirmeden önce dördü belirlenir; DL-0 PR'ı bunları beklemeden açılabilir: ortamın https adresi, kiracısı, MFA'lı test kullanıcısı ve oturum süresi (üçüncü adım bu sürenin dolmasını bekler). Bu bilgiler ve şifre herkese açık depoya yazılmaz, mobil ekibe özelden verilir; PR'a yalnız "ortam hazır" yazılır.
Yayındaki uygulama test ortamına bağlanmaz; mobil ekip o ortama bağlanan ayrı bir test sürümü hazırlar. Birinci adım için ortam önce DL-0'sız, sonra DL-0'la çalıştırılır. DL-0 PR'ına uygulamanın sürümü, platformu, tarih ve dört adımın sonucu yazılır.

**DL-1**

- [ ] AC-1 (zorunlu) — Metaveri, Geliştirme dışında, Gateway üzerinden ve kiracı başlığı olmadan okunur; veren, uç adresleri (izin adresi Web'dedir), yalnız `S256` ve `authorization_code` ile `refresh_token` gösterir. Kapı kapalıyken bütün yeni uçlar 404 döner.
- [ ] AC-2 (zorunlu) — Bilinmeyen ya da kapalı istemcide ve tam eşleşmeyen dönüş adresinde (ek yol, ek sorgu, büyük harf, alt alan adı) yönlendirme olmaz, kod üretilmez.
- [ ] AC-3 (zorunlu) — PKCE yoksa ya da `plain` ise, kaynak ayardaki kimlik değilse Bölüm 12'deki hata döner ve kod üretilmez.
- [ ] AC-4 (zorunlu) — Oturumsuz kullanıcı istemcinin kiracısının giriş sayfasından, MFA yolu dahil, izin ekranına döner. Başka kiracının kullanıcısı 404, platform yöneticisi 403 alır; onlar da şifre değiştirmesi zorunlu kullanıcı da izin veremez; doğrudan API çağrısında da. (Hesap türü: AC-44.)
- [ ] AC-5 (zorunlu) — Sayfayı açmak izin vermez; koruma belirteci olmayan `POST` reddedilir; "Reddet" `access_denied` döndürür; sayfa çerçeve içinde açılmaz; bütün metinler 7 dilde vardır.
- [ ] AC-6 (zorunlu) — Kod tek kullanımlıktır, 2 dakika yaşar ve istemciye, dönüş adresine, PKCE doğrulayıcısına bağlıdır; ikinci kullanım o koddan doğan bağlantıyı bitirir.
- [ ] AC-7 (zorunlu) — Token ucu yalnız form gövdesi alır; hata gövdesi RFC biçimindedir; yanıt önbelleğe alınmaz.
- [ ] AC-8 (zorunlu) — Erişim belirteci RS256'dır, JWKS'teki anahtarla doğrulanır, kitlesi ayardaki kaynak kimliğidir, 10 dakika yaşar ve **tam olarak** Bölüm 8.1'deki 12 alanı taşır; rol, izin, ad, e-posta ve `oi_` alanı yoktur.
- [ ] AC-9 (zorunlu) — Bu belirteç Auth, Gateway, Platform (varsayılan ve servis şemaları) ve Web oturum çerezi olarak **reddedilir**; öteki servislerin her birinin veren, kitle ve imzayı denetlediğini mimari test ölçer. Tersi de doğrudur: Diten kullanıcı belirteci test kaynağında geçmez.
- [ ] AC-10 (zorunlu) — İnsan hesabında `platform.tasks.read` yetkisi olmayan kullanıcı kapsamı alamaz (ajan: AC-51); yetki sonradan alınınca ilk yenileme `invalid_grant` döner ve bağlantı `permission-lost` nedeniyle biter.
- [ ] AC-11 (zorunlu) — Yenileme yeni belirteç verir ve eskisini geçersiz kılar; eskisinin yeniden kullanımı yalnız o bağlantıyı bitirir; eşzamanlı iki yenilemeden sonra çalışan yenileme belirteci kalmaz.
- [ ] AC-12 (zorunlu) — Hesap kapatma (iki kapı), silme ve yönetici sıfırlaması bağlantıyı **o an** bitirir: yenileme beklenmeden `EndedAtUtc` ve doğru `EndReason` yazılıdır. Şifre değişimi ve istemcinin ayarda kapatılması sonraki yenilemede bitirir. Kapanışla yarışan yenileme kazanamaz.
- [ ] AC-13 (zorunlu) — Kod ve yenileme belirtecinin ham değeri veri tabanında yoktur; saklanan içerik şifrelidir ve şifreleme anahtarı olmadan okunamaz. Günlüklerde kod, belirteç, doğrulayıcı, bilet ve anahtar geçmez.
- [ ] AC-14 (zorunlu) — İzin verme önce niyet satırını yazar; satır yazılamazsa izin ve kod yoktur. Başarılı izin sonuç satırıyla kapanır ve erişim geçmişinde `Succeeded` görünür. Yeniden kullanım ve kapanış, bitme nedenini yazar.
- [ ] AC-15 (zorunlu) — Kapı açıkken eksik ya da zayıf imza anahtarı, eksik ya da **boş** şifreleme anahtarı, Web anahtarı ve servis belirteci doğrulama anahtarı, `https` olmayan veren, joker ya da `http` dönüş adresi, joker kaynak izni, kiracısız istemci; bugünkü girişin anahtarıyla veya vereniyle aynı değer (AY-9), servis kimliğininkiyle aynı değer (CT önerisi, CT-5) servisi açtırmaz; hata alan adını söyler, değeri söylemez.
- [ ] AC-16 (zorunlu) — **İki Auth örneğiyle** dört adımlı anahtar değişiminin her adımında bir örneğin verdiği belirteç ötekinin JWKS'iyle doğrulanır, birinde üretilen yenileme ötekinde çalışır. JWKS'te özel anahtar parçası ve şifreleme anahtarı yoktur. Acil çıkarılan anahtarın belirteci reddedilir.
- [ ] AC-17 (zorunlu) — Token ve izin uçları sınırı aşan istemciye 429 ve `Retry-After` döner; kütüphanenin erken reddettiği bozuk istekler de sayılır. Aynı adresten gelen 50 ayrı kullanıcının geçerli yenilemesi sınıra takılmaz. **Aynı adresten sınırı aşan tanınmayan istek varken** geçerli yenileme başarılıdır ve bitmiş bağlantı `invalid_grant` alır. Giriş kapısının sayacı etkilenmez.
- [ ] AC-19 (zorunlu) — Test istemcisi yalnız metaveriden başlayarak, Gateway üzerinden, insan test hesabıyla girer, izin alır, test kaynağını okur (kaynak durum ucuna sorar), yeniler; hesap kapatılınca kaynağın **bir sonraki** çağrısı reddedilir.
- [ ] AC-30 (zorunlu) — Bölüm 7.2'deki her satır, kütüphanenin çalışan ayarından okunarak ölçülür: hoşgörü yok, erişim belirteci şifresiz, `plain` yok, `openid-configuration` 404, Gateway'den gelen `http` isteği kabul.
- [ ] AC-31 (zorunlu) — Başarı ve hata dönüşlerinin ikisinde de `iss` (RFC 9207) metaverideki verenle aynıdır ve `state` gönderildiği gibidir; Web'in yönlendirdiği adres Auth'un verdiğiyle harfi harfine aynıdır.
- [ ] AC-32 (zorunlu) — Karar biletsiz, yalnız oturum çerezi taşıyan Gateway `POST`'u reddedilir. Başka kullanıcının, istemcinin ya da isteğin bileti, kullanılmış ve süresi dolmuş bilet de reddedilir; hiçbirinde izin ya da kod oluşmaz. Web'in anahtarını taşımayan `GET` 403 alır ve yanıtında bilet yoktur. "Reddet" de bilet ister.
- [ ] AC-33 (zorunlu) — Hesap, kiracı, kiracı ayarı ya da yetki okuması düşerse yenileme `temporarily_unavailable` döner ve **aynı** belirteçle ikinci deneme başarılıdır.
- [ ] AC-34 (zorunlu) — Süresi dolduktan sonra ikinci kez gelen kod (2 dakika) ve kullanılmış yenileme (14 gün) de bağlantıyı bitirir; kayıtlar iznin bitişine kadar durur.
- [ ] AC-35 (zorunlu) — Kiracı `Active` değilse yenileme `invalid_grant`, durum sorusu `active: false` döner; bağlantı biter, kiracı yeniden açılınca geri gelmez ve yeni izin verilemez. Yenileme kolu ile durum sorusu kolu ayrı ayrı ölçülür. Kiracı durumu okunamazsa hiçbir bağlantı bitmez. Kiracının yenileme ya da oturum süresi daha kısaysa belirteçler kısa olanla verilir; daha uzunsa 14 gün ve 10 dakika aşılmaz.
- [ ] AC-36 (zorunlu) — Durum ucu Bölüm 8.2'deki yanıtları verir. Hesap kapanınca, kiracı kapanınca, şifre değişince, istemci kapanınca ve bağlantı bitince **hemen sonraki** soru `active: false` alır; alınan izin hemen sonraki yanıtta yoktur. Yanıttaki izinler yalnız bağlayıcının anahtarlarıdır: başka izinleri de olan hesapta onlar **görünmez**. Aynı kullanıcı ve istemcinin iki bağlantısından biri bitince öteki `active: true` kalır.
- [ ] AC-37 (zorunlu) — Durum ucu yalnız doğru kitleli, MCP sürecinin servis adını taşıyan ve aynı kiracıya bağlı servis belirtecini kabul eder; kullanıcı belirteci, bağlayıcı belirteci, başka kitleli servis belirteci ve ortak iç anahtar reddedilir; gövdesi başka kiracıyı söyleyen soru 404 alır. Gateway'den ulaşılamaz. Servis anahtarı değişirken önceki anahtarla imzalı belirteç süresi dolana kadar geçer, sonra geçmez. Okuma düşerse ya da 2 saniyeyi aşarsa 503 döner, `active: false` değil. Bozuk gövde 400 alır.
- [ ] AC-38 (zorunlu) — Kapatılan hesap yeniden açılınca eski yenileme belirteci çalışmaz ve durum ucu `active: false` verir.
- [ ] AC-39 (zorunlu) — Geliştirme'de varsayılan kiracı ayarlıyken bile dört yol o kiracıyı almaz: Gateway `X-Tenant-Id` eklemez, belirtecin kiracısı izin kaydındakidir.
- [ ] AC-40 (zorunlu, AK-S4 "evet" ise) — İzin, şifre yeniden doğrulanmadan verilmez; yanlış deneme var olan hesap kilidine sayılır ve bileti harcamaz: aynı biletle doğru şifre izin verir. İzin ekranındaki ve e-imzadaki yanlışlar **aynı** sayaca düşer. Aynı biletle eşzamanlı iki doğru istekten yalnız biri izin oluşturur. "Reddet" şifre istemez. **E-imza davranışı değişmez:** taşımadan önce üç e-imza testi yazılır ve bugünkü kodla yeşil görülür (kapalı hesap; kilit ayarı okunamadı; doğru şifre ama koşullu sahiplenme yarışta kaybedildi), her biri yanıt kodunu ve denetim satırını ölçer; taşımadan sonra aynı testler değişmeden yeşildir.
- [ ] AC-43 (zorunlu) — Metaveri ve izin ucu yalnız `reference.read` ile `workitems.read` kapsamını (ve `offline_access`'i) tanır; ayrılmış `workitems.propose` ve `workitems.comment` ile eski `workcenter.read` `invalid_scope` alır, metaveride görünmez.
- [ ] AC-44 (zorunlu) — İzin veren hesabın türü `Human` değilse 403 döner ve bilet üretilmez: `Unknown`, `Service`, `Supplier`, dış türler (MOD-0360-FU05'in ayırdığı 4, 5, 6) ve hiç tanımlı olmayan bir sayı ayrı ayrı ölçülür. (DL-2 yalnız ajanı ekler.)
- [ ] AC-45 (zorunlu) — Bağlandıktan sonra türü bağlanamaz olan insan hesabı yenileyemez (`invalid_grant`, neden `account-not-eligible`) ve ondan önce sorulan durum ucu `active: false` döner; belirtecin içindeki eski `account_kind` bunu değiştirmez.
- [ ] AC-46 (zorunlu) — Belirtecin kitlesi ayardaki kaynak kimliğidir, porttan bağımsızdır: test kaynağı iki ayrı boş portta açılınca aynı belirteç ikisinde de geçer.
- [ ] AC-47 (zorunlu) — Kaynak kimliği ayarda değişince eski bağlantının ilk yenilemesi `invalid_grant` alır ve bağlantı biter; yeni bağlantı yeni kimlikle kurulur.
- [ ] AC-48 (zorunlu; satırın kendisi AY-12'deki ayrı onayı ister) — Durum ucunun kitlesi için servis belirteci yalnız MCP sürecinin servis adına üretilir; `Diten.Platform` dahil öteki adlar alamaz.
- [ ] AC-49 (zorunlu) — Kapalı kiracıda aynı anda gelen iki durum sorusu `active: false` alır; bağlantı bir kez biter, ikinci yazma `EndedAtUtc`'yi değiştirmez, bir niyet ve bir sonuç satırı vardır. Bitirme sonuç satırından önce kesilip yinelenirse de satırlar çoğalmaz.
- [ ] AC-50 (zorunlu) — Belirteç başına sayaç 50.000'den çok özet tutmaz; sınırın üstünde farklı değer gelince en eski düşer, geçerli yenileme yine başarılıdır.

- [ ] AC-57 (zorunlu) — Kiracısız aramanın kiracılar arası ölçümü, token ucunda ve iki kiracıyla: A'nın yenileme belirteci, istekte B'nin kiracı başlığı olsa da yalnız A'nın bağlantısını yeniler ve yeni belirtecin kiracısı A'dır; B'nin istemcisi A'nın kodunu ya da belirtecini sunarsa `invalid_grant` alır ve iki kiracıda da hiçbir kayıt değişmez. Kiracı süzgeçsiz arama yöntemini üretim kodunda yalnız belirteç uyarlayıcısı çağırır.
- [ ] AC-56 (zorunlu) — Bağlayıcı yollarında tarayıcı izni yalnız listedeki kaynağa verilir: `AllowedOrigins` boşken hiçbir kaynağa, bir kaynak yazılıyken yalnız ona `Access-Control-Allow-Origin` döner; ön istek (`OPTIONS`) dahil, Auth'ta doğrudan ölçülür. Öteki yolların yanıtı değişmez.

**DL-2**

- [ ] AC-20 (zorunlu) — İzin listesinde ve rolünde okuma anahtarı olan ajan bağlanır; listesinde olmayan ajan, ajan kaydı olmayan servis hesabı ve Admin rollü ama listede okuması olmayan ajan kapsam alamaz. Durum ucu ajanın yalnız hem izin listesinde hem bağlayıcının anahtarlarında olan izinlerini döner.
- [ ] AC-21 (zorunlu) — Ajanın bağlantısı kesilince, yeni şifre verilince, sahibi değişince (MOD-0360-FU04 DL-3) ya da sahibi uygunluğunu yitirince (o paketin DL-2'si) OAuth izni yenileme beklenmeden biter; nedeni o paketin yazdığı nedendir (`admin-revoked` ya da `admin-reset`). Yeni bir oturum kapatma nedeni yoktur.
- [ ] AC-51 (zorunlu) — Ajanda aranan anahtar `platform.tasks.agent.read`'dir: yalnız `platform.tasks.read` taşıyan ajan kapsam alamaz, yalnız dar anahtarı taşıyan ajan alır ve yeniler.
- [ ] AC-52 (zorunlu) — Sahibi kapalı, silinmiş ya da türü `Human` olmayan ajan, elinde açık oturum olsa da **izin veremez**: 403 `AUTH_AGENT_OWNER_REQUIRED`, bilet yok.
- [ ] AC-53 (zorunlu) — Aynı durumda **yenileyemez**: `invalid_grant`, bağlantı `account-not-eligible` nedeniyle biter (sahibin durumu veri tabanına doğrudan yazılarak, oturum kapatma yolu hiç çalışmadan ölçülür).
- [ ] AC-54 (zorunlu) — Aynı durumda **durum ucu** `active: false` döner ve bir şey yazmaz; aynı anda `GET /internal/users/agent-identity` 404 `AGENT_IDENTITY_INELIGIBLE` döner.
- [ ] AC-55 (zorunlu) — Ajanın sahibi okunamazsa izin ve yenileme `temporarily_unavailable`, durum ucu 503 döner; bağlantı bitmez ve aynı belirteçle ikinci yenileme başarılıdır.

**DL-3**

- [ ] AC-22 (zorunlu) — Kullanıcı yalnız kendi bağlantılarını görür ve tek adımda keser; başkasının kaydı 404. Kesilen bağlantının sonraki yenilemesi `invalid_grant`, durum ucundaki sonraki sorusu `active: false`.
- [ ] AC-23 (zorunlu) — Yönetici izin anahtarlarıyla bir kullanıcının bağlantısını keser; anahtarsız 403, başka kiracı 404.
- [ ] AC-24 (zorunlu) — İstemci RFC 7009 ucunda, **Gateway üzerinden ve kiracı başlığı olmadan**, kendi yenileme belirtecini iptal eder ve bağlantı biter; başka istemcinin belirteci iptal edilmez ve yanıt bunu söylemez.
- [ ] AC-58 (zorunlu) — `auth.connector-grants.read` ve `auth.connector-grants.revoke` katalogda kiracı kapsamıyla vardır, manifestte yoktur; modül eşitlemesi ve varsayılan rol kurulumu koşunca Admin ve Viewer bunları **kazanmaz**, yetkili yöneticinin açık ataması kazandırır. Kapsam ve manifest eşliği testleri yeşildir; `git diff`'te iki sabit kayıtta yalnız bu iki anahtarın satırları eklidir.
- [ ] AC-25 (zorunlu) — İki ekran 7 dilde ve yardım metniyle çalışır; anahtarı olmayan yönetici bölümü görmez.

**DL-4**

- [ ] AC-26 (zorunlu) — Yalnız izinli alan adındaki istemci belgesi okunur; izinsiz alan adı hiç istek doğurmaz; yönlendirme izlenmez; **gerçekten bağlanılan** IP adresi denetlenir (yalnız ad çözümünün sonucu değil) ve iç ağ, yerel makine ya da bağlantı-yerel adresse bağlantı kurulmaz; belge 5 saniye ve 64 KB ile sınırlıdır.

## 17. Test Expectations

Mongo gereken testler gerçek veri tabanıyla koşar (Auth test projesinde EphemeralMongo var). Test anahtarları her koşuda üretilir, depoya girmez.

### 17.1 Ölçüt, test ve sabotaj

Her sabotaj tek başına denenir ve adı geçen testi kırmızı yapmalıdır.

| Ölçüt | Test | Sabotaj (kırmızı olmalı) |
|---|---|---|
| AC-18 | var olan Auth test takımı + `ConnectorDependencyVersionGuardTests` (Auth) + `InstalledIdentityPackagesTests` (tenancy) | sürücü sürümünü yükselt; bir projede IdentityModel'i eski sürümde bırak; test projesinde yalnız `JsonWebTokens`'i başka sürüme sabitle; Api'de `JwtBearer`'ı 8.0.0'a indir; yalnız geçişli gelen `Protocols`'u, Auth'un başvurduğu ortak bir projeden başka sürüme çek (Auth'un proje dosyalarını okuyan bir bekçi bunu görmez); ağaç dosyası yokken testi atla |
| AC-27 | `TokenFormatAcrossUpgradeTests` | kullanıcı belirtecine bir alan ekle; servis belirtecinin `iat` türünü değiştir |
| AC-28 | `ConnectorStoreAdapterMongoTests` | koşullu yazmayı koşulsuz yap; toplu iptalde `ConcurrencyToken`'ı değiştirme; kullanılmayan bir üyeyi boş döndür; bağlam çözülmemişken yazmadan kiracı süzgecini kaldır; eklemeden önceki bağlam denetimini kaldır |
| AC-29 | `ConnectorDoorClosedTests` (Production ortamı, gerçek `Program`) | ara katmanı sil (404 yerine 400 gelir); ara katmanı kiracı ara katmanından sonraya al; DL-0'da ayarla açılmasına izin ver; anahtar doğrulamasını kapı kapalıyken de koştur; kapı kapalıyken kütüphanenin sunucusunu kaydet (yollar yine 404'tür; servis kaydı ölçümü kırılır) |
| AC-41 | elle prova (iki çalışma ağacı) + kalıcı `SessionAcrossLibraryVersionTests` | yenilemenin eski belirteçten okuduğu bir alanın adını değiştir |
| AC-59 | `SignInPathsAcrossUpgradeTests` (her yol ayrı kol) + mobilin elle adımı | MFA'dan sonra belirteç üretimini atla (kırmızı: MFA ve mobil); yenilemenin süresi dolmuş erişim belirtecini okumasını boz (yenileme ve mobil); yenilemede platform oturumunu kiracı oturumu say (yenilemenin platform kolu); çıkışta oturumu bitirmeyi sil (çıkış ve mobil); zorunlu değişiklikte `ClearPasswordChangeRequirement` çağrısını sil (şifre değiştirmenin zorunlu kolu); isteğe bağlı değişiklikte `UpdatePassword` çağrısını sil (isteğe bağlı kol); belirteci başlıktan okumayı kapat (çıkış, şifre değiştirme ve mobil: bu uçlar başlıktaki belirteci ister) |
| AC-60 | `ConnectorRecordRetentionMongoTests` | `ConnectorGrant`'a TTL indeksi ekle; `PurgeAtUtc`'yi kaydın kendi bitişine kur; bağlantı bitince `PurgeAtUtc`'yi o ana çek |
| AC-42 | `ConnectorLibraryTrialMongoTests` (yalnız test sunucusu) | belirteç uyarlayıcısı saklı içeriği geri vermesin |
| AC-1 | `ConnectorMetadataEndpointTests` (Production ortamı, Gateway üzerinden) | Gateway'de metaveri yolunu listeden sil; `plain`'i ilan et; kapıyı ayardan koparıp hep açık yap |
| AC-2 | `ConnectorRedirectUriTests` | tam eşleşmeyi "ile başlar" yap |
| AC-3 | `ConnectorAuthorizeRequestTests` | PKCE zorunluluğunu kaldır; kaynak denetimini kapat |
| AC-4 | `ConnectorConsentAccountMongoTests`, `ConnectorAuthorizeLoginFlowTests` (Web; süzgeç muafiyeti dahil) | tek tek: kiracı eşitliğini, platform yöneticisi denetimini, zorunlu şifre değişimi denetimini sil; başka kiracıya 403 dön; MFA'dan dönüşte `returnUrl`'i düşür; süzgeç muafiyetini kaldır |
| AC-5 | `ConnectorAuthorizePageTests` (Web), resx kapısı | tek tek: koruma özniteliğini sil; `frame-ancestors` başlığını sil; izni `GET`'te ver; bir dilden bir anahtar sil |
| AC-6 | `ConnectorCodeExchangeMongoTests` | tek tek: kodu kullanılmış işaretlemeyi atla; doğrulayıcı denetimini kapat; kodun istemciye bağlılığını kapat |
| AC-7 | `ConnectorTokenEndpointFormTests` | JSON gövdeyi kabul et |
| AC-8 | `ConnectorAccessTokenContractTests` (alan kümesi tam eşitlik) | belirtece izinleri ekle; kitleyi Diten kitlesi yap; `oi_` alanlarını bırak; `grant_id`'yi çıkar |
| AC-9 | `ConnectorTokenForeignDoorTests` (Auth, Gateway, Platform, Web, test kaynağı), `EveryServiceValidatesAudienceGuardTests` | bağlayıcı anahtarını Auth'un varsayılan şemasına ekle; bir servisin kitle denetimini kapat; test kaynağına Diten anahtarını tanıt |
| AC-10 | `ConnectorScopePermissionMongoTests` | yenilemede yetki okumasını atla; bitirmeyi sil |
| AC-11 | `ConnectorRefreshRotationMongoTests` (sıralı ve eşzamanlı) | hoşgörüyü 30 saniyeye al; yeniden kullanımda bitirmeyi sil; koşullu yazmayı koşulsuz yap |
| AC-12 | `ConnectorGrantEndsWithAccountMongoTests`: her kapı, iki yarış sırası; yenileme yapmadan `EndedAtUtc` ve neden okunur; MOD-0360-FU02 DL-3 ve DL-4'ün nedenleri yazıcıya doğrudan verilir | tek tek: `CloseAsync` içindeki çağrıyı sil; son yeniden okumayı sil; **parola parmak izi denetimini sil**; istemci açık mı denetimini sil |
| AC-13 | `ConnectorSecretsAtRestMongoTests`, günlük taraması | ham değeri sakla; içeriği şifresiz sakla |
| AC-14 | `ConnectorGrantAuditMongoTests`: yazıcı düşer; geçmiş sorgusu okunur | niyet satırını izinden sonraya al; sonuç satırını sil |
| AC-15 | `ConnectorAuthOptionsValidationTests` | doğrulamayı açılıştan ilk isteğe ertele; şifreleme, Web ve servis doğrulama anahtarı denetimlerini ayrı ayrı sil; boş değeri dolu say; kaynak izni listesinde jokeri kabul et; bugünkü girişle aynı anahtar ve veren denetimini sil |
| AC-16 | `ConnectorKeyRotationTwoInstanceTests` | "yayımla" adımını atla (yeni anahtarla hemen imzala); önceki anahtarı erken çıkar; eski şifreleme anahtarını çözenlerden çıkar |
| AC-17 | `ConnectorDoorRateLimitTests` | sınırı `UseAuthentication`'dan **sonraya** taşı; token ucunun sayacını yalnız adrese bağla; adres sınırı dolunca bütün istekleri reddet; bitmiş bağlantıyı tanınmayan say |
| AC-19 | `ConnectorEndToEndTests` | Gateway'deki token yolunu sil; test kaynağının durum sorusunu sil |
| AC-30 | `ConnectorLibraryDefaultsTests` | Bölüm 7.2'deki her varsayılanı tek tek geri koy |
| AC-31 | `ConnectorAuthorizeReturnTests` (Auth ve Web) | Web'in dönüş adresini yeniden kurması; hata dönüşünden `iss`'i düşür |
| AC-32 | `ConnectorConsentTicketMongoTests`, `ConnectorConsentGatewayTests` | bilet denetimini sil; isteğe bağlılığı sil; harcamayı koşulsuz yap; Web anahtarı denetimini sil; "Reddet"te bilet isteme |
| AC-33 | `ConnectorRefreshReadFailureMongoTests` | okumayı tüketimden sonraya al |
| AC-34 | `ConnectorLateReuseMongoTests` (saat ileri alınır) | süre denetiminden önceki adımı sil; silinme zamanını kaydın kendi bitişine kur |
| AC-35 | `ConnectorTenantStateMongoTests` | yenilemedeki kiracı denetimini sil; durum ucundaki bitirmeyi sil; okunamayan durumu "kapalı" say; "kısa olan" kuralını sil |
| AC-36 | `ConnectorStatusEndpointMongoTests` | yanıtı 60 saniye sakla; bağlantıyı `sub` + `client_id` ile ara; kiracı denetimini sil; izinleri bağlayıcının anahtarlarıyla süzme |
| AC-37 | `ConnectorStatusEndpointAccessTests` | şemayı Auth'un varsayılanına çevir; kiracı eşitliğini sil **ve** kiracı bağlamını gövdeden kur (ikisi birlikte; ikincisi tek başına yeşil kalır); önceki anahtarı tanıma; süre sınırını kaldır; okuma hatasını `active: false` yap; kiracı uyuşmazlığında 403 dön |
| AC-38 | `ConnectorGrantEndsWithAccountMongoTests` | `CloseAsync` içindeki çağrıyı sil |
| AC-39 | `ConnectorDevelopmentTenantTests` (Gateway ve Auth) | yolu varsayılan kiracı adımından sonra ayır |
| AC-40 | `ConnectorConsentReauthenticationMongoTests`, `ESignReauthEndpointTests` (var olanlar ve üç yeni) | şifre denetimini atla; yanlış denemeyi kilide sayma; bileti şifreden önce harca. Ortak dosyada: koşullu sahiplenmenin sonucunu yok say (yarış testi kırılır); hesabın etkinlik denetimini sil (kapalı hesap testi kırılır). E-imza çağıranında: okunamayan ayarda varsayılan sınırla sürdür (ayar testi kırılır) |
| AC-43 | `ConnectorScopeListTests` | `workitems.propose`'u açık kapsamlara ekle |
| AC-44 | `ConnectorAccountKindMongoTests` (sayılar kayda doğrudan yazılır) | izin listesini ret listesine çevir ("servis ve tedarikçi değilse geçer") |
| AC-45 | `ConnectorAccountKindChangedMongoTests` | `IConnectorGrantEvaluator`'dan tür denetimini sil |
| AC-46 | `ConnectorResourceIdentityTests` | kitleyi kaynağın dinlediği adresten kur |
| AC-47 | `ConnectorResourceChangedMongoTests` | yenilemedeki kaynak eşitliğini sil |
| AC-48 | `ServiceIdentityTokenAudiencePolicyTests` | çift tablosuna `Diten.Platform` için ikinci bir satır ekle |
| AC-49 | `ConnectorTenantClosedRaceMongoTests` (eşzamanlı ve yarıda kesilip yinelenen) | bitirmeyi koşulsuz yazma yap (`EndedAtUtc` değişir); deneme ya da sonuç kimliğini rastgele üret (satır çoğalır) |
| AC-50 | `ConnectorTokenCounterBoundTests` | üst sınırı sil |
| AC-57 | `ConnectorTokenCrossTenantMongoTests` | bağlamı kayıt yerine istekteki kiracı başlığından kur; istemcinin kiracısı ile kaydın kiracısı eşitliğini sil; süzgeçsiz yöntemi ikinci bir yerden çağır |
| AC-56 | `ConnectorAllowedOriginsTests` | bağlayıcı yollarında her kaynağa izin ver; politikayı seçmek yerine zincire ikinci kural olarak ekle |
| AC-20 | `ConnectorAgentConsentMongoTests` | ajan kaydı denetimini sil; durum ucunda izin listesini uygulama (rolden gelen bağlayıcı anahtarı görünür) |
| AC-21 | `ConnectorAgentDisconnectMongoTests`: dört olay | `admin-revoked`'u bitirenler listesinden çıkar |
| AC-51 | `ConnectorAgentReadKeyMongoTests` | ajanda da `platform.tasks.read` ara |
| AC-52 | `ConnectorAgentOwnerConsentMongoTests`: üç durum | izin vermedeki `AgentOwnerEligibility` çağrısını sil |
| AC-53 | `ConnectorAgentOwnerRefreshMongoTests`: üç durum | `IConnectorGrantEvaluator`'dan sahip denetimini sil. **Tek sabotaj, AC-53 ve AC-54'ün testlerini birlikte kırar** |
| AC-54 | `ConnectorAgentOwnerStatusMongoTests`: üç durum | AC-53 ile aynı sabotaj; ayrı bir sabotaj yazılmaz |
| AC-55 | `ConnectorAgentOwnerReadFailureTests` | okuma hatasını "uygun değil" say |
| AC-22 | `MyConnectorGrantsMongoTests` | sahip süzgecini sil |
| AC-23 | `UserConnectorGrantsEndpointTests` | izin özniteliğini sil; kiracı süzgecini sil |
| AC-24 | `ConnectorRevocationEndpointTests` (Gateway üzerinden) | istemci eşitliğini sil; beşinci yolu Gateway listesinden sil |
| AC-58 | `PermissionScopePreservationTests`, `AccessGovernanceManifestSeedParityTests`, yeni `ConnectorGrantPermissionCatalogTests` | bir anahtarı CSV'den çıkar (kapsam testi); bir anahtarı `ApiOnlyKeys`'ten çıkar (eşlik testi); bir anahtarı `ExplicitGrantOnlyPermissions`'tan çıkar (yeni test) |
| AC-25 | `profile-connectors.test.js`, `governance-users-connectors.test.js` + ekran turu | bölümü herkese göster |
| AC-26 | `ConnectorClientDocumentTests`: her sabotajın ayrı kolu | (1) alan adı denetimini istekten sonraya al; (2) yönlendirmeyi izle; (3) IP denetimini yalnız ad çözümünde yap, bağlanılan adresi denetleme (test: ad önce dış, bağlanırken iç adrese çözülür); (4) süre ve boyut sınırını kaldır |

### 17.2 Bilerek değişecek testler

`EndpointAuthorizationClassificationTests` (yeni anonim uçlar), `ServiceIdentityTokenAudiencePolicyTests` (yeni kitle ve çift), `AuditTrailStandardTests` denetim defteri (yeni komut **borç eklemez**), DL-1'de `ConnectorDoorClosedTests`'in "ayar açık olsa da 404" kolu (kapı ayara bağlanır), DL-3'te izin kataloğu sayıları. Hiçbir borç sayısı artmaz.

**Kapalı yazıcı listesi ve kayıt özeti:** `ProductIdentityEntitlementReconciliationCommandContractTests.cs`. İki şeyi sabitler: Auth'un `Application`, `Api` ve `Persistence` projelerindeki veri yazan çağrıların listesini (`:121-138`, `:340-350`) ve `AddPersistence` metninin özetini (`:750-772`).

| Dilim | Listede ne değişir | Özet |
|---|---|---|
| DL-0 | eklenen: `ConnectorGrantRepository` ve `ConnectorTokenRepository`'nin yazıları. Kütüphane uyarlayıcıları `Infrastructure`'dadır, liste orayı taramaz | değişir: iki depo kaydı |
| DL-1 | eklenen: bilet deposunun yazıları, izin verme, bitirme yazıcısı ve onu çağıran yerler. **Taşınan:** e-imzanın üç satırı (`RecordLoginFailureAsync`, `RecordLoginOutcomeAsync`, `TryClaimSignInAsync`) `ESignReauthHandlers.cs`'ten `AccountPasswordReauthenticator.cs`'e; sayıları değişmez | değişir: bilet deposunun kaydı ve `AddPersistence`'a eklenen öteki kayıtlar |
| DL-3 | eklenen: kesme komutunun bitirme çağrısı | değişmez |

- Satırlar **elle ve gerekçesiyle** eklenir; liste yeniden üretilmez. Eklenen, çıkan ve taşınan satırların tam dökümü ile özetin eski ve yeni değeri PR metnine yazılır.
- **Bu paketin ilgili dilim onayı sahip düzeltmesi sayılır**; yalnız o dilimin yukarıdaki satırları için. Tabloda olmayan bir satır gerekirse iş durur ve sorulur.
- **Ad seçimi.** Tarayıcı, yazan nesneyi tür adından tanır (`:263`: `I…Repository`, `I…Service`, `I…Writer`, `I…Recorder`, `I…Client`); tanımadığı ad "sınıflandırılmamış" diye testi kırar. Bitirme arayüzü bu yüzden `IConnectorGrantRevocationWriter`, yöntemi `RevokeAsync`'tir: çağrıları görünür ve sayılır. Tarayıcıya yeni ad **eklenmez**, istisna listesi (`NonAuthorityBindings`) büyütülmez.
- **DL-3'ün iki izin anahtarı** iki sabit kayda daha girer; kural aynıdır. `permission-scope-baseline.csv`: iki satır, kapsam 0; gerekçesi PR metnindedir. `AccessGovernanceManifestSeedParityTests.ApiOnlyKeys`: iki satır, gerekçesi yanındaki açıklamada (Bölüm 14). AC-58 ölçer.
- Sabotaj: yeni bir depodaki bir yazma çağrısı ikinci kez yazılır; bu test kırmızı olur.

## 18. Ready-for-dev Checklist

**Bütün paket**

- [x] Kimlik ön kontrolü geçti; kayıt satırı eklendi.
- [x] Dilimlerin bağımlılıkları başta yazılı.
- [x] Her ölçütün testi ve sabotajı var.
- [x] Audited Events her yazma komutunu içeriyor.
- [x] Tur 1, tur 2 ve tur 3 bulguları işlendi (F-30: AC-41, F-31: AC-42, F-32: AC-37, F-33: AC-15, F-34: AC-49, F-35: AC-50; F-36 MOD-0024-FU04 r9'da kapandı).
- [x] r4 tam incelemesinin maddeleri (B-1 … B-14) ve r5 dar turunun maddeleri (B-15, B-16) işlendi.
- [x] r7 … r12 maddeleri işlendi (B-17 … B-23 dahil).

**DL-0 (ilk onay yalnız bunun için istenebilir)**

- [x] Auth sırası belli (AY-1).
- [x] DL-0'ın yön kararları yazılı: AY-6, AY-7, AY-8, AY-10, AY-15.
- [ ] Kod dalı açılmadan önce: MOD-0018-FU36 kodu ana dalda; aynı anda süren Auth işlerinin dosya listesiyle ortak dosya yok (AY-7).
- [x] Künye `ready-for-dev`, yalnız DL-0 için: sahip kararı, 2026-12-29. `runtime_code_allowed: false` kalır.
- [ ] Bu sürümün bağımsız incelemesi `UYGUN`; onay satırı baştaki notla (kapalı yazıcı listesi cümlesi dahil) yazıldı.

**DL-0'ın birleştirmesi ve yayını**

- [ ] Ana dala girmeden önce: Çalışan'ın (MOD-0251) ilk yayın commit'i ya da etiketi yazıldı (AY-6).
- [ ] Ana dala girmeden önce: ana dalda yayınlanmamış başka Auth işi yok (AY-8; ölçüsü Bölüm 7); hazır bekleyen MOD-0018-FU36, MOD-0360-FU03 ya da Ö-3 işi yok, varsa önce o girdi (AY-15).
- [ ] Ana dala girmeden önce: yayın günü belli, birleşmeden en çok iki gün sonra (AY-15).
- [ ] Ana dala girmeden önce: DL-0 ana dalı aldı; o hâlde geri alma provası (AC-41) ve bütün giriş yolları (AC-59; parola, MFA, yenileme, çıkış, mobil) yeşil, çıktıları PR'da (AY-8).
- [x] Mobil elle adımın yapanı belli: mobil ekip (AC-59).
- [ ] **Elle adımdan ve birleştirmeden önce:** test ortamı hazır (https adresi, kiracı, MFA'lı test kullanıcısı, oturum süresi) ve mobil ekibe özelden verildi; uygulamanın o ortama bağlanan test sürümü hazır (AC-59).
- [ ] Ana dala girmeden önce: mobil elle adım yapıldı, sonucu PR'da (AC-59).
- [ ] Birleştikten sonra: yayını çıkana kadar başka Auth işi ana dala girmedi (acil güvenlik düzeltmesi hariç); yayın iki günde çıktı ya da DL-0 geri alındı (AY-15).
- [ ] Canlıya çıkmadan önce: Çalışan'ın (MOD-0251) ilk canlı sürümü yayında (AY-2).
- [ ] Canlıya çıkmadan önce: geri almayı yapacak kişi ve dönülecek önceki sürüm yayın kaydında yazılı (Bölüm 19.1).

**DL-1 (yeni sürüm ve yeni onay)**

- [ ] DL-0 ve MOD-0360-FU03 ana dalda; denemenin ölçümleri pakete yazıldı, süre kesinleşti.
- [ ] DL-1'in **yayınından önce**: DL-0 kendi yayınında canlıya çıktı ve Bölüm 19.1'deki elle deneme geçti.
- [x] DL-1'in yön kararları yazılı: AY-9, AY-11 … AY-14.
- [ ] **Kod başlamadan önce:** yeni servis kimliği satırı için Auth sahibinin **ayrı** onayı alındı (AY-12).
- [ ] **Kod başlamadan önce:** açık bir konu özel kayıtta izleniyor; kapanışı DL-1 kodunun başlama kapısıdır.
- [ ] Sahip AK-S3, AK-S4 ve AK-S6'yı yanıtladı.
- [ ] MOD-0360-FU02'nin Gateway dalı ana dalda; integration-agent rota işini kabul etti.
- [x] Kapsam adları, okuma anahtarları, durum ucu, 3 saniyelik süre, 503 kuralı ve JWKS adresi MOD-0024-FU04 r10 ile aynı; o paketin DL-3 sürümünde yeniden karşılaştırılır.

**DL-2:** MOD-0360-FU04 DL-1, DL-2 ve DL-3 ana dalda; MOD-0024-FU04 DL-4 ana dalda (o da MOD-0024-FU03 DL-1, DL-4, DL-5'i bekler) ya da öneri kabul edilirse yalnız anahtar dilimi. **DL-3:** AK-S2 yanıtlandı; onay notunda sabit test kayıtları cümlesi var (Bölüm 17.2). **DL-4:** AK-A6 yanıtlandı. **Koşullu DL-5:** AK-A10'a "evet" ve yeni paket sürümü.

**Canlıda ajan bağlantısı**

- [ ] MOD-0360-FU02 DL-2 canlıda (SK-1).
- [ ] MOD-0360-FU04 Bölüm 18 "Canlıda açılış" maddelerinin hepsi bitti.
- [ ] Ajanın sahibinin hesabı önce "Kişi" (`Human`) türüne alındı; sahip uygunluğu bunu ister.
- [ ] MCP sürecinin kalıcı portu `AGENTS.md`'de; kaynak kimliği dış adres olarak ayarlandı.
- [ ] AK-S1 ve AK-S5 yanıtlandı.

## 19. Implementation Notes

**Kimlik.** `verify_module_id.py . --check-id MOD-0017-FU02 --name "Connector OAuth authorization server" --parent MOD-0017`: OK. `--discover` aynı adla ve "OAuth authorization server" ile:
Blueprint, kayıt, paket, Gateway ve görevlerde 0 bulgu (2026-12-28). **MOD-0017'nin kendi ana satırı kayıt defterinde yok**; yalnız FU01 satırı ve eski takma ad PSS-004 var. Kimlik Blueprint'ten kanıtlanıyor
(`--check-id MOD-0017 --name "SSO / MFA"`: OK); ana satırı eklemek bu paketin işi değildir. Modülün plan satırı verilmedi.

**Neden var olan yenileme ucu kullanılmıyor.** `POST api/auth/refresh-token` JSON'dur, süresi dolmuş erişim belirtecini de ister (`RefreshTokenCommandHandler.cs:99-108`) ve hatayı 401 zarfıyla döner. Yeniden kullanımda
kullanıcının **bütün** oturumlarını bitirir (`RefreshTokenCommandHandler.cs:92`); bir bağlayıcının hatası kişiyi Diten'den düşürmemelidir. Bu yüzden kayıtlar da ayrıdır.

**Neden okuma tüketimden önce.** Kütüphane "kullanıldı" yazımını belirteç üretiminin en başında yapar ve sonradan hata çıksa da geri almaz. Bizim okumalarımız token denetleyicisinde, üretim çağrılmadan önce koşar.

**Şifreyi yeniden sorma (AK-S4).** Emsal hazırdır: e-imza için şifre yeniden doğrulanıp tek kullanımlık bilet verilir (`TenantAuthController.cs:104-117`). E-imza bileti başka işte kullanılmaz; ortak olan yalnız şifre ve kilit kuralının dosyasıdır (`AccountPasswordReauthenticator`, DL-1).

**Neden dinamik kayıt v1'de yok (AK-A6).** Seçilen kütüphanede yoktur, kendimiz yazarız. Açık kayıt ucu (DCR) anonim bir yazma kapısıdır ve sınırsız kayıt biriktirir. İstemci belgesi (CIMD) kayıt yazmaz ama Auth'un dışarıya
istek atmasını gerektirir. İlk istemci tek olduğu için ikisi de gereksizdir. İstemci kimliğinin istemcide elle girilebildiği ve gizli anahtarsız kabul edildiği gerçek istemciyle ölçülmedi; edilmiyorsa CT-6 değişir.

### 19.1 Boyut, süre ve geri dönüş

**Tahmindir, ölçüm değildir.** Süre, ajanın kod yazma, yerel test ve sabotaj koşusudur; inceleme, onay ve bekleme içinde değildir. Sürenin çoğu derleme ve test turlarıdır; Auth test takımının koşu süresi ölçülmedi. DL-0 dışındaki süreler kabadır, DL-0 denemesinden sonra yeniden yazılır.

| Dilim | Dosya | Satır (test dahil) | Süre | Geri dönüş |
|---|---|---|---|---|
| DL-0 | ~29 | ~1950 | 2–3 saat; mobilin elle adımı içinde değildir | **Kapıyı kapatmak yetmez**, kapı zaten kapalıdır. **DL-0'ın tamamı, ters sırayla** geri alınır; yükseltme commit'i tek başına geri alınamaz. DL-1 girdiyse önce o geri alınır. Veri taşıma yoktur; belirteç biçimi değişmediği için (AC-27) açık oturumlar iki yönde de sürer (AC-41) |
| DL-1 | ~55 | ~3300 | 4–6 saat | `ConnectorAuth:Enabled = false`: bütün yeni uçlar 404, insan girişi etkilenmez. JWT kütüphanesi yükselmiş kalır. Koleksiyonlar zararsızdır |
| DL-2 | ~14 | ~650 | 45–75 dakika | kod geri alınır; verilmiş ajan izinleri önce kesilir |
| DL-3 | ~29 | ~1100 | 1–2 saat | kod geri alınır; bağlantı hesap ya da istemci kapatılarak bitirilir |
| DL-4 | ~8 | ~450 | 30–60 dakika | ayarda alan adı listesi boşaltılır |
| koşullu DL-5 (AK-A10) | ~12 | ~700 | 45–90 dakika; yalnız Auth tarafı, Platform ve MCP tarafı MOD-0024-FU04 DL-3'ün süresindedir | uç kapatılır; MCP süreci Platform'u çağıramaz, insan girişi etkilenmez |

DL-0'ın commit sırası: kütüphane yükseltmesi → kapı → varlıklar ve uyarlayıcılar → testler. DL-1 tek PR'dır ama ayrı commitlerle gider: Auth uçları → durum ucu → Gateway → Web → uçtan uca test.

**Geri alma: adımlar ve sorumlular.** Sorumlular öneridir; dilimin onayıyla kesinleşir. **Ne zaman:** yayından sonraki elle denemelerden (aşağıda) biri başarısızsa ya da girişte, yenilemede veya servis belirtecinde yeni bir hata görülürse. DL-0'da ayrıca: yayını birleşmeden sonra iki gün içinde çıkmazsa; o zaman yalnız 3. ve 4. sıra uygulanır, ayrı bir karar gerekmez (AY-15).

| Sıra | Adım | Sorumlu |
|---|---|---|
| 1 | Geri alma kararı | Auth sahibi |
| 2 | Canlıda: DL-1 ve sonrasında önce kapı kapatılır (`ConnectorAuth:Enabled = false`). DL-0'da ya da kapı yetmezse önceki sürüm geri konur; veri taşıma gerekmez | yayını yapan kişi; adı yayından **önce** yayın kaydına yazılır |
| 3 | Ana dalda: dilimin commitleri ters sırayla geri alınır, ayrı PR; bütün Auth testleri yeşil | dilimi yazan ekip |
| 4 | Geri alma PR'ının incelemesi ve birleştirme kararı | CT · Destek inceler, Auth sahibi karar verir (AY-3) |
| 5 | Elle denemeler yinelenir, sonuç yayın kaydına yazılır | dilimi yazan ekip |

**Yayın notu.** DL-0 canlıya çıktığında kapı kapalı olsa da bütün girişler yeni JWT kütüphanesiyle çalışır. DL-0 ile DL-1 **aynı yayına konmaz**: giriş bozulursa nedeni ayrılabilsin ve geri dönüş tek dilim olsun. DL-0, Çalışan'ın ilk canlı sürümünden sonraki bir yayındır (AY-2). Yayından sonra kiracı girişi, platform girişi, MFA, yenileme, çıkış, mobil uygulamayla giriş ve bir servis belirteci elle denenir.

## 20. Follow-up Items

- MOD-0024-FU04: MCP sunucusu. Yerel test dilimleri bu paketi beklemez; dışarıdan bağlantı (DL-3) bu paketin DL-1 ve DL-2'sini bekler.
- `workitems.propose` ve `workitems.comment` kapsamlarının açılması: MOD-0024-FU04 DL-5 ve DL-6 ile birlikte; Auth sahibine **ayrıca** sorulur (AY-14), yeni sürüm ve onay ister.
- MOD-0024-FU04'ün sonraki sürümünde: `platform.tasks.agent.read` anahtarının ayrı ve küçük bir dilime alınması (öneri, Bölüm 7).
- MongoDB sürücüsünü yükseltme: Auth işi, numarası yok; bu paket gerektirmez.
- Dağıtım: dışa açık alan adı, sertifika, izinli IP aralığı, imza ve şifreleme anahtarlarının üretimi ve saklanması, Web anahtarı, MCP sürecinin servis istemcisi kaydı ve kalıcı portu.
- Servis belirteci doğrulayıcısının Platform ve Auth'ta ortak pakete alınması; ayrı iş.
- Bir istemcinin birden çok kiracıya açılması (CT-3'ün sınırı).

### 20.1 Açık kararlar — Auth sahibi

Kapanan soruların kuralı: AK-A1 → AY-8, AK-A2 → AY-9, AK-A3 → AY-11, AK-A4 → AY-10, AK-A5 → AY-1 ve AY-2, AK-A7 → AY-12, AK-A9 → AY-14, AK-A11 → AY-6, AK-A12 → AY-7.

| No | Soru | Öneri |
|---|---|---|
| AK-A6 | Dinamik kayıt (DL-4) gerekli mi, hangisi? | Gerçek istemci denemesinden sonra karar. Gerekirse CIMD, alan adı izin listesiyle; açık DCR değil. **Bu karar verilmeden DL-4 kodu başlamaz.** |
| AK-A10 | MCP süreci dışa açılınca Platform'u **hangi kimlikle** çağırsın? (MOD-0024-FU04 OQ-25 ile aynı soru.) Bağlayıcı belirteci Platform'da bilerek geçmez (KR-6). | Karar değil, öneri: aşağıda. DL-0'ı, DL-1'i ve DL-2'yi bekletmez. |

**AK-A10'un önerisi (karar değildir).** Auth, geçerli bağlayıcı belirtecini **yalnız Platform için geçerli** ve çok kısa ömürlü (öneri: en çok 60 saniye) bir belirteçle değiştirir. Gerekçe: Platform'a giden kimlik, sürecin beyanıyla değil ajanın geçerli belirteciyle kanıtlanır.

- **Hangi dilim:** "evet" gelirse bu pakette yeni ve ayrı bir **DL-5**; DL-1 ve DL-2'den sonra, MOD-0024-FU04 DL-3'ten önce. Ölçütleri, testleri ve sabotajları o sürümde yazılır; ayrı onay ister.
- **Süreye etkisi:** Auth'ta 45–90 dakika. Yanıt MOD-0024-FU04 DL-3'ün süresini de belirler. "Hayır" gelirse DL-5 hiç açılmaz.
- **Yanıtlarken bilinmesi gereken:** yeni belirtecin yalnız Platform'da geçmesi için ayrı bir kitlesi olur ve Platform o kitleyi tanır; yani Platform tarafında da küçük bir değişiklik vardır (MOD-0024-FU04 DL-3).
- **İzinler:** yeni belirteç ajana hiçbir ek yetki vermez: verilen kapsamlar ile ajanın izin listesinin kesişimi.
- **Birleştirme olanağı:** değişim, durum ucunun baktığı her şeye zaten bakar. İkisi tek çağrı olursa her istekte bir Auth çağrısı eksilir; DL-5 sürümünde karşılaştırılır.

### 20.2 Açık kararlar — sahip

| No | Soru | Öneri |
|---|---|---|
| AK-S1 | (a) Canlıda gerçek kullanıcı verisiyle bağlantı, "Bağlı uygulamalar" (DL-3) gelmeden açılsın mı? (b) Canlıda **insan** hesabı bağlanabilsin mi? MCP sunucusu insanı zaten kabul etmez (MOD-0024-FU04 §7.1). | (a) Hayır; o zamana kadar yalnız test hesabı. (b) Hayır; insan hesabı yalnız testte. "Hayır" ise canlı ayarında tür listesi yalnız ajandır; kuralı ve ölçütü DL-2 sürümüne yazılır. |
| AK-S2 | "Bağlı uygulamalar" için Profil ve Kullanıcılar ekranlarına çizim yaptırılacak mı? (DL-3'ü bekletir.) | Evet, iki bölüm için kısa çizim. |
| AK-S3 | Web giriş alanında bu değişikliklere izin var mı? (Gateway kolu AY-3 ile kapandı.) | Evet; Bölüm 5'teki dosyalarla sınırlı. |
| AK-S4 | Kullanıcı 90 günlük izni verirken şifresini yeniden yazsın mı? | Evet, yalnız şifre. Açık bırakılmış bir bilgisayarda başkası tek tıkla üç aylık erişim veremesin. Bedeli üç ayda bir birkaç saniyedir. Kod (MFA) yeniden sorulmaz: MFA açık hesapta oturum zaten onunla açılmıştır. |
| AK-S5 | Gerçek iş verisinin dışarıdaki yapay zekâya gitmesine kim izin veriyor? Bu, MOD-0024-FU04 OQ-9 ile **aynı sorudur**; bir kez sorulur. | Yönetim, yazılı. Karar gelene kadar yalnız uydurma veri. DL-0 ve DL-1'i bekletmez. |
| AK-S6 | İzin ekranı eldeki çizime göre mi yapılsın? (DL-1'i bekletir; r4'te AK-S2'nin içindeydi.) | Evet, eldeki çizimle. |

## 21. Audited Events

Yol **c**: var olan `auth-oturum-erisim-gecmisi` izi (`ISessionAccessAuditWriter`). Üç komut da K2 sınıfıdır: önce niyet satırı; yazılamazsa işlem durur. İş bitince aynı denemenin **sonuç satırı** yazılır:
geçmiş ekranı sonucu olmayan denemeyi `Unresolved` gösterir (`GetUserAccessHistoryQuery.cs:84-86`).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `ApproveConnectorGrantCommand` | `auth.connector.grant-approved` (niyet + sonuç) | hesap (`User`) | c | izin kimliği, istemci kimliği, kapsamlar, bitiş | istisna yok |
| `RevokeConnectorGrantCommand` | `auth.connector.grant-ended` (niyet + sonuç) | hesap (`User`) | c | izin kimliği, istemci kimliği, neden, kim | istisna yok |
| `EndConnectorGrantOnClosedTenantCommand` | `auth.connector.grant-ended` (niyet + sonuç) | hesap (`User`) | c | izin kimliği, istemci kimliği, neden `tenant-closed`; kim = soran servis | istisna yok |

- `auth.connector.grant-ended` satırlarının deneme ve sonuç kimliği `grant_id` ile bitme nedeninden türetilir (sabit ad alanlı UUID; deneme ve sonuç ayrı ad). Yazıcının "yoksa oluştur" kuralı aynı olayı ikinci kez yazmaz.
- Hesap kapatma, silme ve sıfırlama komutlarının sonuç satırına biten bağlantı sayısı eklenir; komutların yolu değişmez.
- Yeniden kullanımla ya da yenilemedeki denetimle biten bağlantı komut değildir: önce bağlantı biter, sonra `auth.connector.grant-ended` satırı yazılır. Satır yazılamazsa bağlantı yine biter ve hata günlüğe düşer.
- Kod ve yenileme değişimi iş kaydı değiştirmez; güvenlik olayı olarak izin kimliğiyle `authAuditLogs`'a düşer. Reddedilen anonim istekler var olan bütçeyle yazılır (`AnonymousAuditBudget`).
- Durum sorusu iş kaydı değildir, satır yazmaz; tek istisnası yukarıdaki kapalı kiracı bitirmesidir. Niyet satırı yazılamazsa bağlantı o soruda bitmez, yanıt yine `active: false`'tur. Çağrının kaydını MCP sunucusu tutar (MOD-0024-FU04 DL-2).
- **Hiçbir satıra yazılmaz:** kod, belirteç, bilet, Web anahtarı, özetleri, PKCE değerleri, şifre, e-posta, ad.

## 22. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-0 | Kütüphane denemesi, depo uyarlayıcıları ve kapalı kapı; DL-1'den bağımsız (AC-18, AC-27 … AC-29, AC-41, AC-42, AC-59, AC-60) | Entity Fields, Dependencies, Runtime Constraints | E3 HTTP (404) + Mongo + bütün Auth testleri | plan kimliği yok | plan satırı yok |
| DL-1 | Çekirdek: insan hesabıyla uçtan uca bağlanma ve durum ucu (AC-1 … AC-17, AC-19, AC-30 … AC-40, AC-43 … AC-50, AC-56, AC-57) | Owned Objects, Entity Fields, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events | E3 HTTP + Mongo, E4 izin ekranı | plan kimliği yok | plan satırı yok |
| DL-2 | Ajan hesabı (AC-20, AC-21, AC-51 … AC-55) | Runtime Constraints, Authorization Convention | E3 HTTP + Mongo | plan kimliği yok | plan satırı yok |
| DL-3 | Bağlı uygulamalar ve kesme (AC-22 … AC-25, AC-58) | Frontend File Contract, Authorization Convention, Gateway / API Routing Decision, Audited Events | E3 HTTP, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-4 | Dinamik istemci kaydı (AC-26) | Validation Rules | E3 HTTP | plan kimliği yok | plan satırı yok |

Her dilim ayrı PR'dır; DL-0 ile DL-1 ayrı yayındır, DL-0 Çalışan'ın ilk canlı sürümünden sonradır (AY-2). Koşullu DL-5, AK-A10 yanıtlanana kadar teslim dilimi değildir. DL-0'da JWT kütüphanesinin yükseltmesi ayrı ilk commit'tir. Boyut, süre ve geri dönüş: 19.1.
