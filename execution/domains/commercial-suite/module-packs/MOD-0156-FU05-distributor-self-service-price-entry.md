---
id: MOD-0156-FU05
name: Distributor Self-Service Price Entry
parent: MOD-0156
parent_name: Price Lists & Discount Guardrails
siblings: MOD-0156-FU04 (Distributor Price Lists — aynı liste kaydı, bizim ekibin girişi) · MOD-0168-FU02 (Distributor As Seller) · MOD-0156-FU03 (Destination Country And Distributor In Discount Rules)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yeni distribütör ekranı — mockup bekleniyor; mevcut fiyat listesi ekranına "geri al" ve "distribütör onayı bekliyor")
shell: tenant (mevcut iç ekran); distribütör ekranının kabuğu kararlaştırılmadı (S-D)
golden_reference: compact
data_mode: server
screens: DistributorPortal (distribütör, yeni) · PriceLists (mevcut; "geri al" ve süzgeç)
entity_base: EntityBase
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu05-distributor-price-entry
started: 2026-12-25
target: TBD (CT-APR-01 onay satırı ve kod izni sonrası)
form_field_count: 10
decision_ids: [K-DF-1, K-DF-6, K-DF-8, S-U, S-V, S-W, S-X, S-Z, S-AA, S-AA ek]
predecessor: MOD-0156 (fiyat listesi) · MOD-0156-FU04 DL-1 (listenin sahibi, `EntryOrigin`)
consumers: MOD-0156-FU04 (yayımlanan liste aynı kayıtta tutulur) · MOD-0168-FU02 (sipariş bu listeden fiyatlanır)
dependencies:
  - MOD-0156-FU04 (DL-1 — distribütör listesi; DL-2'den önce)
  - MOD-0360 (distribütör hesabı, girişi, hesap ↔ distribütör bağı, etkin hesap sorgusu — ayrı Auth paketi, henüz yok; DL-5'ten önce)
  - MOD-0033 (CRM'in servis kimliği: yeni izinli çift — ayrı Auth paketi, henüz yok; DL-5'ten önce)
  - MOD-0032 (Gateway rota, aktör izin listesi ve hız sınırı; DL-5)
  - MOD-0168 (ön sipariş ayarına bir adres alanı; yalnız DL-8, beyan edilmiş dokunuş)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-8), para birimi kümesi için iç okuma ucu (yalnız DL-9); beyan edilmiş dokunuş, XMC-001
  - MOD-0048 (BRD `currency-minor-units`; salt okuma)
  - MOD-0149 (Account — distribütör ve deposu; salt okuma)
  - MOD-0150 (hesap ilişkisi deposuna silinmiş bağı da gören tek okuma yöntemi; DL-2, beyan edilmiş dokunuş)
  - MOD-0290 (MDM ürün: MOD-0290-FU08 iç okuma uçları ve CRM'in izin listesine girmesi; DL-5'ten önce)
---

# MOD-0156-FU05 — Distribütörün kendi fiyatını girmesi

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya CT-APR-01 onay
> satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez. **Risk: yüksek** (şirket dışı kullanıcı, kiracı ve satır yalıtımı, Gateway).
>
> **Ne getirir:** distribütör kendi fiyatını ekrandan ya da Excel'le girer ve **kendisi yayımlar**. Bizden kimse onaylamaz; otomatik
> denetimden geçmeyen liste yayımlanmaz. Yalnız kendi listelerini görür ve yazar. Hatalı listeyi kendisi ya da bizim ekip geri alır.
> Listeyi **bizim ekip** girdiyse, ikinci kişimizin onayından sonra distribütörün onayı da istenir (§4.7).
>
> **Sahip kararları (2026-12-25):** «ikisi paralel ilerletelim» — bizim ekibin girişi (MOD-0156-FU04) ile birlikte yürür. "Distribütörün
> girdiği fiyat listesini yayımlanmadan önce bizden biri onaylasın mı?" → «gerek yok o onun fiyat listesi».
> **Karar kaydı:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md`.
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25; bbcf42ba2'ye kadar atıf yapılan kod değişmedi. Ölçülmeyen
> yerde "ölçülmedi" yazar.
>
> **Revizyon 10 (2026-12-26):** künye `ready-for-dev` oldu (sahip kararı: «geçir»). Kural, alan, dilim ve ölçüt değişmedi. Tur 5 (KOŞULLU, engel yok) incelemesinden kalan
> bulgular karar kaydının "Kodlama notları" bölümünde **zorunlu ek ölçüttür**: FU05 tur 5 F-1, F-2, F-3, F-4.
>
> **Revizyon 9 (2026-12-25):** bağımsız inceleme tur 4'ün 9 bulgusu işlendi (`docs/records/reviews/MOD-0156-FU05/2026-12-25-9738f6c0.md`; tablo
> §18'de). Başlıca değişiklikler: kopan yayımın onarımı onayları taslaktan okur ve tek kayıt bırakır; geri dönüş betiği dilim parametresi alır; dosyadan gelen
> ürün kodu bilgisini sunucu korur; bağı bitmiş alt distribütörün listesi de ana distribütöre görünmez; portal dışına çıkan depo 404 alır.
>
> **Revizyon 7–8 (2026-12-25):** tur 2 ve 3'ün 24 bulgusu: "son geçerli liste" tek tanım; kendisi satan olmayan distribütör yayımlayamaz; S-AA işlendi; geri
> dönüş yazıldı (§4.10); taslağın kapanması yayımın son adımıdır; yanıt kodlarının tek sırası.
>
> **Revizyon 2–6 (2026-12-25):** onaysız yayım, bizim girdiğimiz listeye distribütör onayı (§4.7), e-postalar (§4.8), geri alma (§4.5), para birimi seçimi
> (S-R), uyarı eşiği ayarı (S-T), Excel şablonu (S-Q), depo devrinde yalıtım (`DistributorAccountId`), distribütörün ürün kodu (K-DF-8).

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU05 --name "Distributor Self-Service Price Entry" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU05: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: en yeni 120 dal / uzak ref'te bu numara yok | `git grep`, 2026-12-25 |
| Mükerrer | `--discover`: "distributor portal" → çıkış 0, bulgu yok; "distributor self service" ve "distributor user" → çıkış 3, tek bulgu Gateway'deki `self-service` ve `users` sözcükleri (başka iş), mükerrer değil | 2026-12-25 |

**Neden ayrı paket (MOD-0156-FU04'ün dilimi değil).**
1. Şirket dışından kullanıcı getirir: hesap türü, giriş, bağ ve Gateway izni Auth güvenlik işidir ve ayrı onaylayıcı ister (Ali).
2. MOD-0156-FU04 dış kullanıcı içermeyen bir liste işidir; aynı pakette olsalar o iş bu onayı beklerdi.
3. İnceleme konuları ayrıdır: orada doğru liste seçimi, burada dış kullanıcının neyi görebildiği ve yazabildiği.

**Parçalar ve evleri.** Taslak, denetim, yayım, geri alma ve ekran bu pakettedir. Hesap, giriş ve bağ **MOD-0360'ın**, CRM'in servis
kimliği **MOD-0033'ün** ayrı takip paketidir; numaraları burada uydurulmadı (S-B, S-J), §7.1 yalnız onlardan bekleneni yazar.
Gateway kodu MOD-0032 sahibinin ve `integration-agent`'ındır.

Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Fiyatı bilen distribütördür. Bugün dosyayı bize gönderir, biz gireriz; gecikme ve yazım hatası buradan doğar.

**Hedef kullanıcı.** Distribütörün fiyat sorumlusu (şirket dışı). Bizim ekip yalnız izler ve gerekirse listeyi geri alır.

**Bugün.** Dış kullanıcı yok. CRM dış aktör türü tanımaz; Gateway `tenant_user` dışındaki aktörü kiracı uçlarında 403 ile durdurur
(`TenantResolutionMiddleware.cs:229-236`). Tedarikçi kullanıcısı için hesap türü ve bağ kaydı main'dedir; tedarikçi girişi, belirteci
ve Gateway izni değildir (MOD-0360-FU01 DL-2, DL-3).

**Akış.**
1. Distribütör taslak açar: elle, son listesinden kopyalayarak ya da Excel'le (şablonu portaldan iner). İlk listesini kendisi de girebilir.
2. "Denetle" hataları, son listeye göre farkı ve çok sapan fiyatları gösterir; hiçbir şey yayımlamaz.
3. "Yayımla" aynı denetimleri yeniden yapar; çok sapan fiyat ya da alışılmıştan farklı para birimi varsa açık onay ister. Hata yoksa liste o anda `published` olur; başlangıç günü gelince siparişler onu kullanır.
4. Bizim ekibe e-posta gider. Hata sonradan fark edilirse distribütör ya da bizim ekip listeyi geri alır; bir önceki geçerli liste
   yeniden kullanılır.

**İkinci akış — listeyi bizim ekip girdi.** İkinci kişimiz onaylar (MOD-0156-FU04) → distribütörün etkin hesabı varsa liste onun onayını
bekler, eski liste kullanılmaya devam eder → onaylarsa yayımlanır, gerekçeyle reddederse taslağa döner.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör hesabı, giriş, parola, e-posta kodu, bağ kurma ekranı | MOD-0360 takip paketi (S-B) |
| Auth'ta CRM'in servis kimliği; MDM'de CRM'e okuma izni | MOD-0033 ve MOD-0290 takip işleri (S-J) |
| Bizim ekibin girdiği liste, onun iki kişilik onayı ve hesapsız distribütöre bilgi e-postası | MOD-0156-FU04 (K-DF-6); bu paket yalnız **sonraki** adımı, distribütörün onayını ekler |
| İnternete açılma koşulları (hız sınırı, güvenilir vekil) | MOD-0032 takip işi (MOD-0360-FU01 §20 FU-A); DL-5'in ön koşulu |
| Distribütörün stok, sipariş ya da satış görmesi | yok; ayrı istek gerekir |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paket |
|---|---|---|
| Taslak ve satırları | MOD-0156 (bu paket) | yazar |
| Fiyat listesi | MOD-0156 | yayım adımında `seller` kaynaklı liste üretir; satıcılı listeyi geri alır (§4.5); `own-team` listede ayrıca §4.7'deki durum geçişleri |
| E-posta gönderimi, şablon, alıcı adresi çözme | Platform bildirim | olayı ve değişkenleri verir (DL-8) |
| Şirketimizin fiyat listesi, iskonto / MF kuralları | MOD-0156 | distribütör ucu hiçbir koşulda yazmaz ve göstermez |
| Hesap ↔ distribütör bağı, giriş, belirteç | MOD-0360 (Auth) | belirteçteki değeri okur, saklamaz |
| Hesap ↔ çalışan bağı | MOD-0360-FU03 (taslak) | ilgisiz: distribütör çalışan değildir; o paket tedarikçi hesabını reddeder, distribütör türü de o listeye girmeli |
| Distribütör ve depo; alt distribütör bağı | MOD-0149, MOD-0150; hangisinin satan olduğu ortak çözümleyicide (MOD-0156-FU04 §4.1.1) | okur; portal kapsamında ek süzgeç (§4.6) |
| Distribütör kodu → ürün kaydı `DistributorSkuCode` | MOD-0156-FU04 §4.6.1 | aynı kaydı okur ve yazar, ikinci kayıt açmaz |

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `DistributorPriceSubmission`, `DistributorPriceSubmissionRow` (distribütörün taslağı) | yeni; koleksiyonlar `commercial_distributor_price_submissions`, `…_rows` | DL-1 |
| Distribütör uçları `api/commercial/distributor-portal/**` (tablo §14.1) | yeni | DL-1, DL-2, DL-3, DL-7 |
| Dış aktör kapısı (CRM) | yeni: `distributor_user` yalnız bu uçlara girer; bu uçlara yalnız o girer | DL-1 |
| İzin anahtarları `commercial.distributor-prices.read`, `.submit` | yeni sabitler (`DistributorPricePermissions`) | DL-1 |
| Aynı anahtarların CRM izin bildirimine girmesi (Platform `CrmManifestProvider.cs`) | yeni; Auth kaydından **sonra** (§7) | DL-5 |
| Para birimi iç uç istemcisi (CRM; ucun kendisi DL-9) | yeni | DL-2 |
| Yayım adımı, `PriceList.SourceSubmissionId`. (`DistributorAccountId` ve tekil indeks MOD-0156-FU04 DL-1'den gelir) | yeni / eklemeli | DL-2 |
| `IPriceListFileParser`: isteğe bağlı para birimi sütunu ve sınırlar (§4.9); satırda distribütör kodu | eklemeli; mevcut içe aktarma değişmez | DL-3 |
| CRM servis kimliği istemcisi ve MDM iç ürün okuması | yeni | DL-2 |
| `PriceListStatuses.Withdrawn`, `WithdrawnBy`, `WithdrawnAt`, `WithdrawReason`; geri alma ucu | yeni | DL-2 (distribütör), DL-4 (bizim ekip) |
| `PriceListStatuses.AwaitingSeller` (`awaiting_seller`); `PriceList` alanları `AwaitingSellerAt`, `SellerCheckPending`, `SellerRemindersSent`, `SellerDecision`, `SellerDecisionBy`, `SellerDecisionAt`, `SellerDecisionReason` | eklemeli | DL-7 |
| Etkin hesap sorgusu istemcisi (Auth) ve zamanlayıcı | yeni | DL-7 |
| Beş fiyat listesi e-posta olayı; `PreOrderSettings.PriceListNoticeEmail` | yeni / eklemeli | DL-8 |
| `DistributorPriceSettings` (distribütörün uyarı eşiği) | yeni; koleksiyon `commercial_distributor_price_settings`; uç `distributor-portal/price-settings` | DL-2 |
| Platform iç okuma ucu `api/internal/reference-data/consumable-sets/{setCode}/published-values` | yeni; `X-Internal-Api-Key`; yalnız `currency-minor-units` | DL-9 |
| `PriceLists` ekranı | kaynak süzgeci, "geri al", kullanılan eşik; onay bekleyen liste | DL-4; DL-7 |
| `DistributorPortal` ekranı | yeni | DL-6 |

## 4. Entity Fields

### 4.1 Taslak

| Alan | Tür | Zorunlu | Kaynak ve kural |
|---|---|---|---|
| `TenantId`, `LegalEntityId`, `DistributorAccountId`, `BindingId` | Guid | evet | **yalnız belirteçten**; gövdede ya da başlıkta gelen değer kullanılmaz |
| `SellerAccountId` | Guid | evet | listenin kimin için olduğu: distribütörün kendisi ya da portal kapsamındaki deposu (§4.6) |
| `Currency` | string | evet | distribütör seçer; etkin kümeden, hazır değerle gelir (§4.3.1) |
| `ValidFrom`, `ValidTo` | DateOnly, DateOnly? | evet, hayır | §4.3 |
| `Note` | string? | hayır | en çok 500; yalnız distribütör görür |
| `Status` | string | sunucu | `draft`, `published`, `discarded` |
| `PublishedBy`, `PublishedAt`, `PriceListId` | string?, DateTimeOffset?, Guid? | sunucu | yayımlayan hesabın kimliği, oluşan liste |
| `DeviationConfirmedAt`, `DeviationRowCount` | DateTimeOffset?, int | sunucu | sapan fiyat onayı (§4.3.2); onaylayan `PublishedBy`'dır |
| `DeviationThresholdPercent` | int? | sunucu | yayımda kullanılan eşik; sapan satır olmasa da yazılır (§4.3.3) |
| `CurrencyConfirmedAt` | DateTimeOffset? | sunucu | farklı para birimi onayı (§4.3.1) |
| `PublishClaimUntil` | DateTimeOffset? | sunucu | yayım sürerken kısa kilit (§4.2) |
| `FileName`, `FileSha256` | string? | sunucu | dosyanın kendisi saklanmaz (`PriceListImport` gibi) |

**Satır:** `RowNo`, `SkuCode` (bizim ürün kodumuz), `DistributorSkuCode` (isteğe bağlı, yalnız dosyadan; DL-3, §4.9), `SkuFromRecord` (bizim kodumuz dosyada yoktu, kayıttan bulundu; DL-3), `DepotPrice`, `PharmacistPurchasePrice`, `PublicPrice`, `VatRate`.
Ürün adı saklanmaz; ekranda koddan okunur (önce CRM'in liste kalemleri, yoksa §4.4'teki ürün okuması). Görünen kayıt kodu yoktur; liste, sahibi ve başlangıç tarihiyle anılır (`PriceList` gibi).

**Neden taslak ayrı kayıt.** Taslakta hatalı satır durabilir; `PriceList` kaydına yalnız denetimden geçmiş veri girer. `PriceList` ve
DTO'su iç bilgi de taşır (`CreatedBy`, onay turları, karar notları); dış kullanıcı ona hiç dokunmaz.

### 4.2 Yayım

- **Onay yok.** Dört göz akışı (`COM-PRICING-PUBLISH`, MOD-0023) bu yolda hiç başlatılmaz. Bugünkü akış zaten kullanılamazdı: iş akışı
  çağıranın belirteciyle başlar ve servis kimliği bilerek yoktur, yoksa "gönderen onaylayamaz" kuralı kapanırdı
  (`GatewayClaimWorkflowClient.cs:12-16`). Burada ikinci kişi olmadığı için o kurala gerek de yoktur.
- **Dar kapı.** Onaysız `published` liste yalnız tek bir alan metodundan doğar ve metot şunları zorlar: `EntryOrigin = seller`,
  `SellerAccountId` dolu ve belirteçteki distribütörün kapsamında, `SourceSubmissionId` dolu. `SellerAccountId = null` (şirketimizin
  listesi) bu yoldan geçemez. Bizim ekibin yolu değişmez.
- **Şirket adı ve kodu.** `PriceList` bunları saklar; bizim ekibin yolu MDM'den çağıranın belirteciyle okur
  (`PriceListCommandHandlers.cs:93-107`), dış kullanıcıda o yol kapalıdır. Burada CRM'in **kendi kaydından** kopyalanır: aynı kiracı ve
  şirketin en son güncellenen, adı dolu fiyat listesi (taslak dahil), yoksa fiyat kuralı (`PriceList.cs:15-17`; `PricingRule.cs:14-15` yalnız adı taşır, bu
  yolda kod boş kalır). Yeni MDM izni
  gerekmez. Hiç kayıt yoksa yayım 503 `legal_entity_name_unavailable` döner, liste oluşmaz, günlüğe yazılır; bizim ekip o şirket için bir
  liste taslağı açınca düzelir. Portal açılmadan önce her şirketin en az bir yayımlı listesi ya da kuralı olması DL-5'in ön koşuludur (§7), böylece bu
  durum distribütörün karşısına çıkmaz. Portaldaki şirket adı aynı kaynaktandır; orada bulunamazsa alan boş kalır, istek durmaz.
- **Distribütör kendisi satan olmalı.** Denetleme ve yayım, belirteçteki distribütörün ortak çözümleyicide **kendisinin satanı** olduğunu arar. Değilse 409
  `distributor_account_not_seller`, liste oluşmaz. Üst hesabı ana distribütör olan bir alt distribütörün bağı girilmemiş ya da süresi dolmuşsa çözümleyici
  onu ananın deposu sayar; listesi yayımlansa bile siparişte kullanılmazdı. Bağların girilmesi DL-5'in ön koşuludur (§7).
- Mevcut yayım denetimlerinden çakışma ve "boş liste" aynen kullanılır (`PricingApproval.cs:90-101`); yalnız görev ayrılığı atlanır.
- Liste: ülke hesaptan (MOD-0156-FU04 §4.2), `Kind = company`, `CreatedBy` ve `PublishedBy` = distribütör hesabının kimliği. Adı
  sunucu üretir (hesap kodu ve başlangıç tarihi); distribütörün metni ada girmez, çünkü ad temsilciye döner (`PriceListRef.Name`).
- **Yineleme.** Listenin kimliği taslağın kimliğidir: yarım kalan yayım yinelenince ikinci liste oluşmaz, biten yayımın yinelemesi 409 ve
  listenin kimliğini alır. Yayım taslağı kısa süre kilitler (`PublishClaimUntil`, 2 dk; koşullu yazım); kilit sürerken düzenleme ve ikinci
  yayım 409 alır, süre dolunca yinelenebilir; kilidi düşmüş istek listeyi yazamaz. Onay alanları ve kullanılan eşik (§4.1) denetimler tutunca, kalemlerden
  önce, **kilitle aynı yazımda** taslağa yazılır; sonraki yayım üzerine yazar. Yazım sırası: kilit, kalemler, distribütör ürün kodu eşleşmeleri (DL-3), liste,
  değişiklik kaydı ve bildirim, **en son** taslağın kapanması (`published`, `PriceListId`). Liste görünmeden fiyat kullanılmaz.
- **Listeden sonra kopma.** Liste yazılıp taslak kapanmadan istek koparsa liste yürürlüktedir. Bu yüzden taslağı yazan, silen ve yayımlayan her istek
  önce taslağın kimliğiyle liste var mı bakar (geri alınmış olsa da). Varsa taslağı kapatır ve 409 `distributor_submission_published` ile listenin kimliğini
  döner; taslak ne düzenlenir ne silinir ne ikinci kez yayımlanır. Denetleme aynı 409'u döner ama taslağı kapatmaz. Onaran istek onay alanlarını taslaktan okur,
  CRM değişiklik kaydını ve bildirimi (§4.8) kapanıştan önce yazar. Değişiklik kaydının kimliği, normal yayımda da, listenin kimliğinden ve olaydan türetilir
  (bugün rastgeledir, `PricingChangeLogWriter.cs:30-36`) ve yinelenen ekleme yok sayılır; e-postanın yineleme anahtarı da listenin kimliğidir. Böylece eşzamanlı
  onarımda ikinci kayıt ya da e-posta oluşmaz. Liste arada geri alındıysa yayım e-postası gitmez. Kopan istek başarılı bitmediği için merkezi denetim satırı
  üretmez (§21).
- **Kalemler taslakla eşitlenir.** Liste kaydı yokken önceki denemeden kalem kalmış olabilir; bugünkü depo yalnız ekler
  (`PricingRepositories.cs:105-106`) ve (liste, ürün) tekildir (`DependencyInjection.cs:2407-2414`). Yineleme taslakta olmayan kalemi soft
  delete eder, değişeni günceller, eksiği ekler; liste ancak kalem kümesi taslakla aynıysa yazılır.
- **Ürün kodu eşleşmesi (DL-3; K-DF-8).** Eşleşme burada, tek yazıcı sınıfla ve MOD-0156-FU04 §4.6.1 sırasıyla yazılır: bütün denetimler, kodlar, son okuma,
  liste. Eşleşme yalnız onu taşıyan bir liste `published` iken yaşar. Bu yüzden indekse takılan, ikinci kodunda çakışan ya da kopan yayımdan kalan ve geri
  alınan (§4.5) listenin getirdiği eşleşme yok sayılır; temizlik gerekmez. Kod, yaşayan bir listeyle başka ürüne bağlanmışsa ya da kayıttan bulunan
  (`SkuFromRecord`) eşleşme artık yaşamıyorsa 409 `price_list_distributor_code_conflict` ve satır numaraları döner; liste oluşmaz, taslak durur. Yaşayan
  ama yanlış eşleşmeyi bizim ekip gerekçeyle kaldırır (o paketin DL-3'ü); bu, DL-5'in ön koşuludur.
- **Yarış.** Aynı (kiracı, şirket, satıcı, distribütör, başlangıç günü) için iki yayımlı listeyi kısmi tekil indeks engeller; ikincisi 409
  `price_list_overlap`. İndeks (`ux_commercial_price_lists_tenant_le_seller_distributor_from_published`) satıcısı dolu **bütün** yayımlı listeleri kapsar ve
  MOD-0156-FU04 DL-1 ile gelir (o paketin §4.6'sı); bu paket indeks açmaz, yayım adımında çakışmayı 409'a çevirir.
- Yayımlanan taslak değişmez; yeni fiyat yeni listedir.

### 4.3 Yayımı engelleyen otomatik denetimler

| Denetim | Kural | Kaynak |
|---|---|---|
| Ürün | kod var ve ürün emekli değil; en çok 100 bilinmeyen kod (§4.4) | MDM, CRM'in servis kimliğiyle (§4.4) |
| Tekrar | aynı ürün bir kez | satırlar |
| Fiyat | en az bir fiyat; yazılan her fiyat **sıfırdan büyük**, en çok 4 ondalık | `PriceListItemValidator` sıfırı kabul eder (`PriceListValidators.cs:65`); bu yolda ek kural |
| KDV | 0–100 | aynı doğrulayıcı |
| Para birimi | kiracıda etkin (§4.3.1) | BRD `currency-minor-units`, Platform'un iç ucundan (§4.4) |
| Tarih | başlangıç bugünden önce olamaz; bitiş ≥ başlangıç; bu distribütörün aynı satıcı ve gün için yayımlı listesi yok | — |
| Distribütör | kendisinin satanıdır (§4.2) | ortak çözümleyici |
| Distribütör ürün kodu (DL-3) | dosyada ve yaşayan kayıtta tek ürüne gider; kayıttan bulunan eşleşme hâlâ yaşar | `DistributorSkuCode` |
| Satıcı | ülkesi dolu ve tanınıyor (portal kapsamı dışına çıkan ya da silinmiş depo: 404) | Account |
| Satır sayısı | 1–2.000 | §8 |

Bir satır bile tutmazsa **hiçbir şey yayımlanmaz**; bütün hatalı satırlar numarasıyla döner. "Denetle" ucu aynı denetimi yapar, son geçerli
listeye göre eklenen, çıkan, değişen ve çok sapan fiyatları gösterir ve hiçbir şey yazmaz.

**Yanıtın sırası (denetleme ve yayımda aynı).** İlk tutmayan basamak döner. Ondan önce taslağın kendisi (listesi var mı, kilit, sürüm; §4.2) bakılır; okunamayan
bağımlılık bulunduğu basamakta 503 döner.

1. 404: satıcı silinmiş ya da artık portal kapsamında değil (§4.6).
2. 409 `distributor_account_not_seller`.
3. 400: `distributor_list_too_many_unknown_codes`, yoksa `distributor_list_invalid` ve tablodaki öteki bulguların hepsi.
4. 409 `price_list_overlap` (aynı gün).
5. 409 `price_list_distributor_code_conflict` (tablonun distribütör kodu satırı). Dosya yüklemede ise aynı durum **400**'dür: dosya alınmaz.
6. Yalnız yayımda: sapma ve para birimi onayı, 409 (§4.3.1, §4.3.2). Denetleme bunları yanıtın içinde bilgi olarak verir.

#### 4.3.1 Para birimi seçimi ve ilk liste

"Distribütörün ilk listesini bizim ekip mi girsin?" Sahip: «sıra farketmez» (S-H). **CT yorumu:** ilk listeyi distribütör de bizim ekip de
girebilir; bizim girmemiz şart değildir.

Soru: ilk liste ülkesinin para birimiyle girilsin, başka para birimindeki ilk listeyi bizim ekip girsin; amaç yanlış para birimini önlemek.
Sahip: «neden seçilebilir olsun para birimi». CT dört maddeyi yazıp teyit istedi; sahip: «tamamdır» (S-R): (1) hazır gelen değer son listenin,
yoksa ülkenin para birimidir; (2) distribütör başka birim seçebilir, bizi beklemez; (3) hazır gelenden farklıysa yayımlarken bir kez daha
sorulur, onaylarsa yayımlanır; (4) bir listede tek para birimi olur. **Aşağıdaki öteki ayrıntılar CT'nin teknik kararıdır.**

- **Seçenekler:** kiracıda etkin para birimleri, yani bizim ekibin formunun da kullandığı `currency-minor-units` kümesi
  (`PricingCurrencyReference.cs:17`). Yeni küme ve kodda liste yok. Kümede olmayan ya da etkin olmayan kod 400; küme okunamazsa 503.
- **"Son geçerli liste" bu pakette tek tanımdır:** `LastValidOn`, yalnız `DistributorAccountId`'si **ele alınan taslağın ya da listeninkine** eşit listeler
  arasında. Portal isteğinde bu değer belirteçteki distribütördür; bizim ikinci kişimizin onayında, distribütörün kararında ve zamanlayıcıda listenin kendi
  alanıdır (§4.7, §4.8). Hazır para birimi, fark, sapma, şablon ve değişen ürün sayısı hep bunu kullanır. Koşul siparişteki S-V kuralından bağımsızdır:
  devredilmiş deponun yeni distribütörü, eskisinin listesi olduğunu ya da para birimini hiçbir yanıttan öğrenmez. Ele alınan listenin kendisi hiçbir
  karşılaştırmaya girmez (onarımda liste zaten yayımlıdır).
- **Hazır gelen değer:** satıcının son geçerli listesinin para birimi (deponun listesi yoksa satan distribütörünki); o yoksa satıcının ülkesininki (`Account.CountryRef` →
  `CountryCodes.Normalize` → `RegionInfo.ISOCurrencySymbol`). Kümede etkin olmayan aday atlanır. Hiçbiri yoksa alan boş gelir ve seçim
  zorunludur. Ülke verisi yalnız öneridir: sunucunun kültür verisi eskiyse distribütör doğrusunu seçer.
- **Farklı seçim onay ister:** seçilen birim hazır gelen değerden farklıysa ya da hazır değer yoksa yayım durmaz, "Fiyatlar USD olarak
  yayımlanacak. Doğru mu?" sorulur. Sunucuda zorunludur: onaysız istek 409 `distributor_currency_unconfirmed` alır; yanıt seçilen ve hazır
  gelen birimi döner. Hazır değeri sunucu hesaplar, istekten almaz.
- **Onay neye verilir:** denetlenen taslak sürümüne ve o para birimine. Biri değiştiyse onay geçersizdir ve 409 yeniden döner.
- **Sapma onayıyla birlikte:** istek iki onayı birden taşıyabilir; iki eksik varsa tek 409 ikisini de kendi koduyla döner. Bugünkü kurallarla
  ikisi aynı listede doğmaz: son listeden farklı para biriminde oran hesaplanmaz (§4.3.2). Sözleşme yine de ikisine açıktır.
- **Dosya:** dosyada `currency` sütunu isteğe bağlıdır. Doluysa her satırda taslağın para birimiyle aynı olmalıdır; değilse 400 ve satır
  numaraları. Bir listede iki para birimi olmaz.

#### 4.3.2 Çok sapan fiyat

Soru: "Fiyat eskisinden çok farklıysa (örneğin %50) sistem yayımı durdursun mu? Önerim: hayır, yalnız uyarsın ve 'Doğru, devam et' onayı
istesin." Sahip: «tamam» (S-K).

- **Karşılaştırma:** aynı satıcının son geçerli listesi (`LastValidOn`); deponun kendi listesi yoksa satan distribütörün son geçerli listesi, çünkü o
  güne kadar siparişler ondan fiyatlanır (MOD-0156-FU04 §4.3). "Son geçerli liste" §4.3.1'deki tanımdır. Ana distribütörün listesi (S-X) ne karşılaştırmaya ne hazır para birimine girer:
  alt distribütör onun fiyatını göremez (§4.6). Aynı ürün, üç fiyatın her biri ayrı. Eşik T ise (§4.3.3) **artış** T'den,
  **düşüş** `min(T, 50)`'den **büyükse** satır sapmıştır; tam sınır uyarmaz.
- **Düşüşe neden ayrı sınır (CT teknik kararı):** fiyat sıfırdan büyük olduğu için düşüş %100'e hiç ulaşamaz; tek eşikle 100 seçen distribütör
  hiçbir düşüşte uyarı almazdı. Böylece varsayılan 50 onaylandığı gibi kalır; 100 seçilince iki katından fazlaya çıkan ya da yarısından aza inen
  fiyat uyarır ve uyarı hiçbir yönde kapanmaz.
- **Oran hesaplanmayan durumlar:** eski fiyat yok ya da sıfır, karşılaştıracak liste yok, para birimi değişti. Eski fiyatı olup yeni listede boş
  bırakılan fiyat farklarda "kaldırıldı" diye görünür, uyarı sayılmaz.
- **Sunucuda zorunlu:** sapan satır varken onaysız yayım isteği 409 `distributor_price_deviation_unconfirmed` alır; yanıt sapan her satırın
  numarasını, kodunu, eski ve yeni fiyatını ve oranını, ayrıca karşılaştırılan listenin kimliğini döner. Yayım olmaz.
- **Onay neye verilir:** istek üç şeyi taşır: denetlenen taslak sürümü (`expectedVersion`), karşılaştırılan listenin kimliği ve denetimde
  kullanılan eşik. Biri değiştiyse onay geçersizdir ve 409 yeniden döner. Onay taslağa ve CRM'in değişiklik kaydına yazılır.
- Bizim ekibin girdiği listede (§4.7) bu onay istenmez; distribütör farkları ve kendi eşiğine göre sapan satırları görerek
  onaylar.

#### 4.3.3 Uyarı eşiği ayarı

Soru: "Fiyat uyarısı: Son listeye göre %50'den fazla değişimde çıkar." Sahip: «bunu da ayara eklesek onlar belirlese uyarının ne zaman
çıkacağını» (S-T). Ardından: "Her distribütör kendi portalından belirler. Belirlemezse %50 geçerli olur, 5 ile 100 arasında seçebilir."
Sahip: «tamam» (S-T ek). Bizim ekibin görüp değiştirememesi CT yorumudur.

- **Değer:** tam sayı, 5–100. Kayıt yoksa 50. Uyarı kapatılamaz; en geniş değer 100'dür. Düşüşte 50'nin üstündeki değer 50 sayılır (§4.3.2).
- **Kim:** distribütör portaldan belirler. Bizim ekip görür, değiştirecek ucu yoktur.
- **Yer:** `DistributorPriceSettings`, distribütör başına tek küçük kayıt: `TenantId`, `LegalEntityId`, `DistributorAccountId` (üçü de belirteçten),
  `DeviationThresholdPercent`, `UpdatedBy`, `UpdatedAt`, `Version`. Depoları da aynı eşiği kullanır.
- **Neden burada:** `PreOrderSettings` kiracı başına **tek** kayıttır (`ux_commercial_pre_order_settings_tenant`,
  `DependencyInjection.cs:2476`) ve bizim ekibin yetkisiyle yazılır; distribütör değeri orada tutulamaz. Hesap kaydı MOD-0149'undur ve dış
  kullanıcıya yazdırılmaz.
- **Kapsam:** uç kimlik almaz; kayıt yalnız belirteçteki kiracı, şirket ve distribütörle bulunur. Gövde ya da sorgudaki kimlik yok sayılır;
  kimlikli bir yol yoktur (404).
- **Eşzamanlılık:** `expectedVersion` ile koşullu yazılır, eskiyse 409. İlk kayıtta (kiracı, şirket, distribütör) üzerindeki tekil indeks ikinci
  yazmayı 409 yapar.
- **Silme:** silme ucu yok; okuma `IsDeleted = false` süzer. Varsayılana dönmek 50 yazmaktır. Bağ kaldırılınca kayıt durur.
- **Yetki:** yazma `commercial.distributor-prices.submit`, okuma `.read`. Yeni anahtar açılmaz: yalnız kendi yayımının uyarısını etkiler, o
  yayımı da aynı anahtar yapar; ayrı anahtar kimseyi ayırmazdı.
- **Denetim:** merkezi kayıt kimin ne zaman hangi kaydı değiştirdiğini yazar, **değer taşıyamaz** (`ICentralAuditDeclaration.cs:24-30`,
  `ICentralAuditFieldCatalog.cs:3-8`). Eski ve yeni değer CRM'in değişiklik kaydına yazılır (`PricingChangeLog.cs:7-28`, yeni tür
  `distributor-price-settings`).
- **Kullanım:** denetleme ve yayım eşiği sunucuda bu kayıttan okur; istekteki eşik yalnız onayın hâlâ geçerli olup olmadığını sınar. Eşik
  düşürülür ve yeni satırlar sapmış olursa, daha önce uyarısız geçen taslak da yayımda 409 alır.

### 4.4 Dış kullanıcı adına başka servise nasıl gidilir

**Sorun (ölçüldü).** CRM ürünü ve para birimini Gateway üzerinden **çağıranın belirteciyle** okur (`MdmPricingDirectories.cs:14-15`,
`:239-247`; `GatewayReferenceDataValidator.cs:485-490`). Dış kullanıcının belirteci orada geçmez ve geçmemelidir. CRM'in servis kimliği yoktur;
elindeki iç anahtar (`X-Internal-Api-Key`) MDM'de kullanılmaz.

| İhtiyaç | Çözüm | Neden bu |
|---|---|---|
| Ürün | CRM'in kendi servis belirteci: Auth `POST api/internal/v1/auth/service-tokens/issue` (main'de), hedef kitle `TRUSTED_MDM_REFERENCE_CONSUMER`; MDM'in iç okuma uçları (MOD-0290-FU08) | MOD-0033-FU05'in Platform için izlediği yolun aynısı |
| Para birimi | Platform'da iç okuma ucu, `X-Internal-Api-Key` ile (DL-9; sözleşme aşağıda) | Bugünkü uç kullanıcı belirteci ister (`ConsumableReferenceDataController.cs:26`, `:43-47`); servis belirteciyle açılan iç uçlar yalnız `Diten.MDM`'i kabul eder (`TrustedServiceTokenValidationExtensions.cs:18`, `:309`) ve Auth işi isterdi. İç anahtar CRM'de zaten var (`PlatformNotificationClient.cs:24`) |
| Onay | yok (§4.2) | — |

**Bugün eksik olan.** (Para birimi için eksik tek parça DL-9'daki Platform ucudur; CRM istemcisi DL-2'de bu sözleşmeye yazılır, uç yokken 503 döner. Aşağıdakiler ürün
okuması içindir.)
1. Auth'un kapalı çift tablosunda CRM yok (`ServiceIdentityTokenAudiencePolicy.cs:30-37`). `Diten.CRM` × `TRUSTED_MDM_REFERENCE_CONSUMER`
   eklemek kendi onayı olan bir Auth paketidir (`:26-29`) — **Ali**. Kimlik, sır ve kiracı izni ortam başına ayrıca girilir.
2. MOD-0290-FU08'in iç uçları main'de değil (paket onaylı). CRM'in izin listesine girmesi MDM sahibinin işidir: `skus/bulk-read` ve
   `stockable-items`.
3. MOD-0290-FU08 AK-10 açık: kapsamı `Enforced` olan kiracıda servis yolunun ürün okuması 403 döner.

**MDM çağrısının sözleşmesi** (MOD-0290-FU08 K-6, K-8, D-5, AC-7, AC-12). Çağrı `{MdmService:BaseUrl}/api/internal/v1/product-master/…` adresine
doğrudan gider. Başlıklar: servis belirteci, `X-Tenant-Id`, `X-Legal-Entity-Id` (zorunlu, tek değer) ve `X-Correlation-Id`; kiracı ve şirket değeri dış
belirteçteki `tenant_id` ve `legal_entity_id`'dir. Gövde 64 KB'ı aşamaz; 200 kimliklik parça sığar. MDM'in 400, 401,
403, 404, 413 ve 5xx yanıtı "ürün yok" sayılmaz: 503 döner, yayım olmaz.

**Platform ucunun sözleşmesi (DL-9).** `GET api/internal/reference-data/consumable-sets/{setCode}/published-values?tenantId={guid}`. Uç kendi dar
listesini açar; bugün listede yalnız `currency-minor-units` vardır. Genel okunabilir liste onlarca küme taşır
(`BusinessReferenceDataConsumableSetsOptions.cs:34-120`), burada kullanılmaz. Kiracı sorgudadır (örnek: `InternalDocumentRepositoryController.cs:68`),
çünkü kiracı bu kümeyi kendi üstünde tutuyorsa değer oradan okunur (`GetConsumableBusinessReferenceDataPublishedValuesQueryHandler.cs:101-106`).
Anahtar yok ya da yanlış, ya da istek kullanıcı belirteci taşıyor → 401; kiracı yok, boş ya da bozuk → 400 `tenant_context_required`; listede
olmayan küme → 404. CRM 200 dışındaki her yanıtı 503 sayar.

**CRM'deki davranış.** Belirteç kısa ömürlüdür ve bellekte tutulur; distribütörün belirteci hiçbir dış çağrıya konmaz. Kod önce CRM'in bildiği
eşleşmeden (o şirketin yayımlı listeleri) kimliğe çevrilir ve toplu okunur (200'lük). Bilinmeyen kod tek tek aranır; her biri en çok iki
çağrıdır (`MdmPricingDirectories.cs:75-94`). Bu yüzden bir istekte **en çok 100 bilinmeyen kod** ve arama için **en çok 30 saniye** vardır:
fazlası 400 `distributor_list_too_many_unknown_codes` (satır numaralarıyla, hiç arama yapılmadan), süre aşımı 503. İkisinde de yayım olmaz,
taslak durur. Şablondaki kodlar bilinen koddur; bu sınır ancak şirketimizin hiç listesi yokken yüzden çok yeni kodla girilen ilk listeyi durdurur,
o listeyi bizim ekip girer. Yayımdan sonra emekliye ayrılan ürün listeyi bozmaz (bugünkü davranış).

### 4.5 Geri alma

**Sahip kararı (S-I, 2026-12-25).** "Hatalı bir distribütör listesini bizden tek kişi geri alabilsin mi? Önerim: evet, nedenini yazarak." →
«tamam». Distribütör de kendi listesini nedenini yazarak geri alır: «tamam» (S-I ek). Onay kalktığı için hatalı fiyatı durduran bir yol gerekir; bugün yayımlı listeyi yürürlükten
kaldıran komut yoktur (`PricingControllers.cs:34-88`).

- `published` → `withdrawn`, dönüşü yok. Şirketimizin kendi (satıcısız) listesi geri alınamaz: 409 `price_list_not_withdrawable`.
- **Bizim girdiğimiz liste de (S-Z; sahip onayladı, karar kaydı Dokuzuncu tur).** Satıcılı `own-team` liste yanlışsa nedeni yazılarak hemen geri alınır; yeni sürüm
  aynı gün başlayamaz. "Bizden tek kişi" S-I'den alınmıştır.
- Kim: bizim ekipten `commercial.price-lists.publish` taşıyan **bir** kişi, satıcılı her liste için; distribütör yalnız `DistributorAccountId`'si kendisi olan
  `seller` liste için. **Neden ikisinde de zorunludur.**
- Geri alınan listenin getirdiği ürün kodu eşleşmesi, onu taşıyan başka yayımlı liste yoksa yok sayılır (§4.2).
- Etki: liste artık seçilmez, bir önceki geçerli liste kullanılır (MOD-0156-FU04 §4.3); hiç liste kalmazsa sipariş fiyatsız açılır
  (K-DF-3 ek). Gönderilmiş siparişler kendi fiyatını taşır, değişmez.
- Biz geri alınca, listeyi kim girmiş olursa olsun, distribütöre e-posta gider (§4.8); hesabı yoksa ya da liste ona görünmüyorsa (§4.6) bağlantı konmaz. Nedeni portalda görür; geri alan kişinin kimliğini görmez, "şirket" yazar.
- Yeniden yayımı da durdurmak için Auth'taki bağ kaldırılır (§7.1).

### 4.6 Distribütör ne görür, ne görmez

| Görür | Görmez |
|---|---|
| kendi taslakları ve denetim sonucu | başka distribütörün ya da şirketin hiçbir kaydı |
| kendisinin ve depolarının yayımlı ve geri alınmış listeleri: tarih, para birimi, kalemler, kaynağı (kendisi / şirket); **kendi onayını bekleyen** şirket listesi (§4.7) | bizim ekibin taslak ve iç onaydaki listeleri, onay turu, karar notu, kullanıcılarımızın kimliği |
| bağlı olduğu şirketimizin adı, kendi depolarının adı | şirketimizin fiyat listesindeki fiyatlar (şablonda yalnız ürün kodu ve adı, §4.9), iskonto / MF kuralı ve maliyet seçimi, siparişler, temsilci ve eczane adı |

**Listenin distribütörü (`PriceList.DistributorAccountId`).** Depo sonradan başka distribütöre bağlanabilir; satıcı kimliği (depo) tek başına
kimin fiyatı olduğunu söylemez. Bu yüzden satıcılı listeye yazıldığı andaki distribütör de yazılır: `seller` listede taslaktan; `own-team`
listede sunucu ortak çözümleyiciyle bulur (MOD-0156-FU04 DL-1). Alan o paketindir.

- Distribütör yalnız `DistributorAccountId`'si belirteçtekiyle aynı olan listeleri görür, kopyalar, dışa aktarır, onaylar ve geri alır. Alanı
  boş liste ona görünmez. Satıcısı kendisi olmayan `own-team` listede aşağıdaki geçmiş bağ süzgeci de uygulanır: bizim ekibin, bağı bitmiş alt distribütör ya da
  onun deposu için girdiği liste ana distribütöre bu uçların hiçbirinde görünmez (404).
- Depo devrinde yeni distribütör eskisinin listelerini görmez; farklar ve sapma da onlarla hesaplanmaz. Eskisi kendi listelerini görmeye ve
  geri almaya devam eder, o depo için yeni taslak açamaz, bekleyen taslağını yayımlayamaz.
- **Portal kapsamındaki depo:** satanı (ortak çözümleyici) belirteçteki distribütör olan hesap; kendisi ve satana kadar çıkılan
  hesapların, **satanın kendisi hariç**, hiçbiri hiçbir zaman `sub-distributor-of` bağının **kaynağı** (alt distribütör ucu) olmamış olmalıdır. Etkin alt distribütörün
  deposu bu yüzden onun kapsamındadır. Bağının süresi dolmuş, durumu kapatılmış ya da bağı silinmiş hesap **ve onun
  depoları**, üst hesap ana distribütör kalsa da ananın portalında depo sayılmaz: adı kapsamda görünmez,
  onun adına taslak, denetleme ve yayım 404 alır. Kural yalnız portaldadır; bizim ekibin girişinde ve siparişte çözümleyici değişmez. Yanlışlıkla
  girilip silinen bağ da depoyu portalda kapatır; o deponun listesini bizim ekip girer. Silinmiş bağ için ilişki deposuna yeni okuma yazılır (bugünkülerin hepsi
  silinmişi süzer, `AccountRelationshipRepository.cs:16-17`). Bilinen sınır: bağın türü yerinde değiştirilirse (`AccountRelationshipCommandHandlers.cs:230`) eski tür
  kalmaz ve kural onu göremez; bağ, türü değiştirilerek değil durumu kapatılarak bitirilir.
- **Alt distribütör (S-X)** ayrı distribütördür: kendi hesabıyla girer, kendi listesini yazar. Ana distribütör onun listelerini, o da ananınkileri görmez.
- Depo devredilince siparişte eski distribütörün depo listesi kullanılmaz (S-V, sahip onayladı, karar kaydı Onuncu tur). Kural değerlendirmededir
  (MOD-0156-FU04 DL-2). Eski distribütör kendi listesinde `seller-changed` evresini görür ("Bu liste artık kullanılmıyor"); kime geçtiği yazılmaz.

**Dış yanıtın kapalı alan listesi.** Ayrı DTO yazılır; `PriceListDto` bu uçlardan dönmez. Aşağıda olmayan alan dönmez:

| DTO | Alanlar |
|---|---|
| Kapsam | şirket adı; satıcılar (`id`, ad, kod, distribütör mü depo mu) |
| Taslak | `id`, `version`, `sellerAccountId`, satıcı adı, `currency`, `validFrom`, `validTo`, `note`, `status`, `priceListId`, satırlar (§4.1), dosya adı, oluşturma ve değişme zamanı |
| Denetim | bulgular (satır no, kod, alan), farklar (kod, ad, eski ve yeni fiyat, oran, "kaldırıldı"), sapan satırlar, karşılaştırılan listenin `id`'si, kullanılan eşik, seçilen ve hazır para birimi |
| Liste (satır ve ayrıntı) | `id`, `version`, satıcı adı, `currency`, `validFrom`, `validTo`, durum ve evre, kaynağı (`self` / `company`), yayım zamanı, kalem sayısı, geri alma zamanı, nedeni ve tarafı (`self` / `company`); ayrıntıda kalemler (kod, ad, distribütörün kendi ürün kodu, üç fiyat, KDV) ve bekleyen listede farklar |
| Ayar | `deviationThresholdPercent`, `version` |

### 4.7 Bizim ekibin girdiği liste: distribütörün onayı

**Sahip kararı (K-DF-6, 2026-12-25).** "Distribütörün listesini bizim ekip girerse ikinci bir kişi onaylasın mı?" → «evet hatta
distributöre de mail onay falan gitsin distributörde sonuçta sisteme girebilecek». Altıncı turda sahip
şunları da onayladı («tamam»): hesabı varsa onayını bekler, o sırada eski liste kullanılır; hesabı yoksa hemen yayımlanır (S-L); 3. ve 7. gün
hatırlatma, 7. gün bize haber, kendiliğinden yayım yok (S-M). Yedinci turda: distribütör nedenini yazarak reddeder, liste bizde taslağa döner;
onay ve ret e-postadan değil, yalnız portala girilerek verilir, «tamam» (S-L ek). Auth yanıt vermezse beklenmesi CT teknik kararıdır. Bizim
ekibin bekleyen listeyi taslağa alabilmesi de sahip kararıdır (S-U, «tamam»); gerekçe zorunluluğu CT yorumudur.

- **Ne zaman.** Ekran, yeni sürüm ya da Excel fark etmez: `own-team` ve satıcılı her liste önce bizim ikinci kişimizin onayından geçer.
  Bugün bu onay listeyi doğrudan yayımlar (`PricingApproval.cs:128-134`); DL-7 araya tek adım koyar.

| Distribütörün etkin hesabı | İkinci kişimiz onaylayınca |
|---|---|
| var | liste `awaiting_seller` olur; fiyatta **kullanılmaz**, eski liste sürer; distribütöre e-posta gider |
| yok, ya da liste geçmiş bağ süzgeciyle ona görünmüyor (§4.6) | bugünkü gibi hemen yayımlanır; bilgi e-postası MOD-0156-FU04 DL-5'indir |
| Auth yanıt vermedi | `awaiting_seller` ve `SellerCheckPending`; zamanlayıcı yeniden sorar, yanıta göre üst iki satırdan biri uygulanır. Yanıt gelmeden yayımlanmaz |
| sorgu kapalı (ayar yok) | hesap yok sayılır. Ayar **DL-6 ve DL-8 canlıya çıkınca** açılır: distribütör onaylayabileceği ekran olmadan liste bekletilmez |

- **Etkin hesap:** bu kiracı ve bu şirketimiz için listenin `DistributorAccountId`'sine bağlı, kapatılmamış hesap. CRM bunu bilmez, Auth'a
  sorar (§7.1).
- **Onay yalnız portalda.** E-postadaki bağlantı portalın giriş korumalı sayfasına götürür; bağlantıda belirteç ya da karar yoktur.
- **Yeniden denetim:** liste ister distribütörün onayıyla ister zamanlayıcının geç gelen "hesap yok" yanıtıyla yayımlansın, çakışma, boş liste,
  satıcının geçerliliği (depo hâlâ aynı distribütöre bağlı mı dahil) ve distribütör ürün kodları o anda yeniden denetlenir. Kod eşleşmeleri de o anda,
  liste `published` olmadan önce yazılır; `awaiting_seller` olurken yazılmaz. Kodlar MOD-0156-FU04 §4.6.2'dekilerdir (kalem özeti hariç:
  o, ikinci kişimizin onayında denetlenir). İkinci kişimizin onayı o tabloya aynen uyar: geri çevrilen liste `awaiting_seller`
  olmaz. Distribütörün onayında iş akışı turu yoktur: tutmazsa 409 döner,
  liste bekler. Zamanlayıcıda karşıda kimse yoktur: liste yayımlanmaz, `draft` olur, neden kodu değişiklik kaydına yazılır ve ayrıntıda görünür.
- **Onaylarsa:** denetim tutarsa `published`. Başlangıç günü geçmişse bugünkü
  geç onaydaki gibi davranılır (`:83-96` tarih denetlemez); gönderilmiş siparişler değişmez. Listeyi yalnız olduğu gibi onaylar, düzeltemez.
- **Reddederse:** gerekçe zorunlu; liste `draft` olur. Düzeltilen liste yeniden ikinci kişimizin, sonra distribütörün onayına gider.
- **Bizim ekip** bekleyen listeyi gerekçeyle taslağa alabilir (S-U). Distribütörün yerine onaylayamaz ve onayı atlayamaz.
- **Yanıt gelmezse (S-M):** 3. ve 7. gün hatırlatma; 7. gün bizim ekibe de haber. Kendiliğinden yayım ve kendiliğinden iptal yok:
  eski liste sürer, bizim ekip arar ya da listeyi taslağa alır.
- **Zamanlayıcı:** CRM'de Hangfire yok; `VisitNotificationHostedService` deseni (`PeriodicTimer`, 15 dk) izlenir. Aynı kaydı iki örnek
  işlerse sürüm denetimi ikincisini durdurur.
- Hesap beklerken kapatılırsa liste bekler; bizim ekip taslağa alıp yeniden gönderir, o zaman hesapsız yol işler.

### 4.8 E-postalar

Yol bugünküdür: `POST api/internal/notifications/events/dispatch`, CRM'in iç anahtarıyla (`PlatformNotificationClient.cs:21-116`);
kullanıcının belirteci gitmez. Hiçbir e-postada fiyat, ürün adı ya da ek yoktur. E-posta gitmezse iş durmaz, günlüğe yazılır.

| Olay kodu | Kime | İçerik |
|---|---|---|
| `commercial.pricelist.sellerpublished` (S-E, sahip: «tamam») | bizim ekip | distribütör adı, başlangıç tarihi, değişen ürün sayısı, bağlantı |
| `commercial.pricelist.sellerapprovalrequested` (ve iki hatırlatma) | distribütör | şirketimizin adı, başlangıç tarihi, değişen ürün sayısı, portal bağlantısı |
| `commercial.pricelist.sellerrejected` | listeyi giren ve onaylayan kişimiz | distribütör adı, başlangıç tarihi, bağlantı; gerekçe ekranda okunur |
| `commercial.pricelist.sellerlistwithdrawn` (S-O, sahip: «tamam»; yalnız **biz** geri alınca) | distribütör | şirketimizin adı, başlangıç tarihi, hesabı varsa portal bağlantısı; neden portalda okunur |
| `commercial.pricelist.sellerapprovaloverdue` (7. gün) | listeyi giren ve onaylayan kişimiz | distribütör adı, başlangıç tarihi, bağlantı |

Hesapsız distribütöre giden bilgi e-postası MOD-0156-FU04 DL-5'indir; distribütörün kendisi onayladığı listede gitmez.
DL-7 bildirimi bir arayüzden çağırır; gerçek gönderim DL-8'de bağlanır.

**Değişen ürün sayısı:** son geçerli listeye (§4.3.1; ölçü listenin kendi `DistributorAccountId`'sidir) göre eklenen, çıkan ve fiyatı değişen ürünlerin toplamı; "Denetle" ile aynı hesap.

**Bizim ekibin alıcısı (S-N, sahip: «tamam»: ayardaki tek adres, boşsa son listeyi giren ve onaylayan).** "Şu yetkiyi taşıyan kullanıcılar" sorgusu bugün yok; Platform alıcıyı yalnız kullanıcı
kimliği, onun yöneticisi ya da e-posta olarak alır (`VisitNotifications.cs:66`). Kiracı ayarında posta kutusu ise yerleşik desendir
(`VisitNotificationSettings`, `VisitNotification.cs:94-97`). Bu yüzden: (1) kiracı ayarındaki tek adres, `PreOrderSettings.PriceListNoticeEmail`;
(2) boşsa o satıcının son `own-team` listesini giren ve onaylayan kişi; (3) o da yoksa e-posta gitmez, günlüğe yazılır. Alan ön sipariş
ayarında durur, çünkü fiyat kaynağı ayarı da oradadır (MOD-0168-FU02) ve yeni ekran, izin ya da koleksiyon gerekmez.

**Distribütörün alıcısı:** Auth'un verdiği etkin hesaplar (kendi dilinde) ve hesap kartındaki e-posta (`Account.cs:36`, ülkesinin dilinde).
Platform aynı adresi tek gönderir (`InternalEventDispatchService.cs:523-538`). Platform'un dış hesabın adresini kimliğinden çözüp
çözemediği ölçülmedi; kart e-postası bu yüzden de listededir. Hiç adres yoksa iş yine portalda görünür.

### 4.9 Excel şablonu ve dışa aktarma

Distribütör ürün kodlarını bilmez; ilk listeyi kendisi girecekse kodlar hazır gelmelidir. Sahip: ürün kodu ve adı hazır,
fiyat sütunu boş gelir, «tamam» (S-Q). Hangi ürünlerin yazılacağı ve dolu şablon yazar yorumudur.

- **Hangi ürünler:** şirketimizin bugün yürürlükteki **kendi** yayımlı listelerindeki ürünler ve satıcının son geçerli listesindekiler. Kod ve ad
  liste kaleminde saklıdır (`PriceListItem.cs:12-15`); MDM çağrısı ve servis kimliği gerekmez. Emekli ürünü yayım denetimi yakalar.
- **Neden MDM araması değil:** `stockable-items` aynı ürünü üç düzeyde (`Gsku`, `Lsku`, `FinishedGood`) ve ham maddeleri de döner, `Preparation`
  kiracıda öteki şirketlerimizin ürünlerini de gösterir (`ProductMasterQueryHandler.cs:178-198`) ve 1.000 kayıtta kesilir (`:166`).
- **Sızmayan:** şirketimizin fiyatı, KDV'si, liste adı ve tarihi şablona girmez; fiyat sütunları boştur. Başka distribütörün listesindeki ürün
  şablona katılmaz.
- **Dolu şablon:** distribütör kendi son listesini fiyatlarıyla indirebilir. Görebildiği her liste aynı yazıcıyla Excel'e aktarılır.
- Sütunlar yükleme dosyasınınkilerle aynıdır: inen dosya doldurulup değiştirilmeden geri yüklenir.
- **Ayrıştırıcı.** Var olan `IPriceListFileParser` genişler: `PriceListFileColumns` ve `ParsedPriceRow`'a sonda, varsayılanlı `Currency` (bugün
  yok: `PricingPorts.cs:53-58`, `PriceListFileParser.cs:37-39`) ve isteğe bağlı `limits` parametresi. İkisini vermeyen mevcut içe aktarma aynı
  sonucu verir; onun sınırı 10.000 satırdır (`PricingCommon.cs:14`), distribütörünki 2.000.
- **Dosya dışarıdan gelir; sınır tablo belleğe alınmadan uygulanır.** Bugünkü okuyucu dosyayı bütün açar ve satır sınırına sonra bakar
  (`PriceListFileParser.cs:78-103`, `:60-63`). `limits` verilince dosya önce akış olarak okunur: açılmış toplam en çok 50 MB (başlıktaki değer
  değil, okunan bayt sayılır), hücre adresine göre en çok 2.001 satır ve 20 sütun. Aşan dosya 400 alır, tablo hiç kurulmaz.
- **Distribütörün kendi kodu (K-DF-8).** Sahip: «ama onları tutalım onların kodunu da tutabiliriz». Dosyada isteğe bağlı "distribütör kodu" sütunu vardır; şablona
  yaşayan eşleşme hazır yazılır. Kural ve kayıt MOD-0156-FU04 §4.6.1'dir: iki kod da varsa ürünü bizim kodumuz belirler; yalnız distribütör kodu
  varsa kayıttan bulunur, bulunamazsa satır numarasıyla 400. Aynı kod dosyada ya da yaşayan kayıtta başka ürüne gidiyorsa satır reddedilir. Yeni eşleşme
  **yayımda** kaydedilir, çünkü ürün ancak orada doğrulanır; kayıt yalnız belirteçteki distribütöre yazılır.
- **Dosyadan sonra ekranda düzenleme.** Satırın `DistributorSkuCode` ve `SkuFromRecord` alanlarını sunucu korur, gövdedeki değer yok sayılır. Anahtar satır numarası
  değil `SkuCode`'dur: kayıtlı taslakta aynı `SkuCode` varsa ikisi ondan alınır, yoksa boştur. Taslakta ürün yinelenmiş ve değerler farklıysa boş kalır.
- **Formül kabul edilmez:** formül taşıyan hücre 400 ve hücre adresiyle döner. **Dışa aktarmada** hücreler metin ya da sayı türündedir; `=`,
  `+`, `-`, `@`, sekme ya da satır başıyla başlayan metnin başına `'` konur (örnek: `ExpiryController.cs:636`).
- Şirketimizin yürürlükte listesi yoksa boş şablon yalnız başlık satırıyla iner; kodları bizim ekip iletir. Listelenmemiş ürün elle yazılabilir;
  yayım denetimi onu MDM'den doğrular.

### 4.10 Eski kayıtlar ve geri dönüş

- Bugünkü listeler, taslaklar ve ön sipariş ayarı yeni alanları boş okur; taşıma yok.
- CRM eşlemeleri katıdır: eski sürüm tanımadığı alanı taşıyan listeyi, ayarı ya da taslağı okuyamaz (`DependencyInjection.cs:768-772`, `:1465-1473`,
  `:1588-1600`). Bu yüzden `PriceList`, `PreOrderSettings` ve taslak satırına (DL-3) eklenen hiçbir alan boşken ya da varsayılan değerindeyken yazılmaz
  (`SetIgnoreIfNull`; `SellerCheckPending = false`, `SellerRemindersSent = 0` ve `SkuFromRecord = false` için `SetIgnoreIfDefault`). Yeni Guid alanları
  (`SourceSubmissionId` ve yeni kayıtlardakiler) **metin** olarak eşlenir: CRM'in genel ayarı ikili yazar (`:329-340`) ve metinle süzen okuma onu bulmazdı.
- **Sıra (dört pakette aynı): yazım durdurulur, yedek alınır, silme betiği çalışır, kalan yeni alan sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.**
- Betik MOD-0156-FU04'ünküdür (o paketin §4.5'i): geri alınan dilimleri parametre alır, yalnız onların alanlarını siler ve durumlarını çevirir. Satıcılı listeler
  yalnız o paketin DL-1'i de geri alınırsa taşınır; ör. DL-3'ten DL-2'ye dönüşte yerinde ve yürürlükte kalır.

| Geri alınan dilim | Silinen alanlar | Durum değeri |
|---|---|---|
| DL-2 | `SourceSubmissionId`, `WithdrawnBy`, `WithdrawnAt`, `WithdrawReason` | `withdrawn` listeler kalemleriyle ayrı koleksiyona alınır; hiçbir dönüşte yeniden yürürlüğe girmez |
| DL-3 | taslak satırında `DistributorSkuCode`, `SkuFromRecord` | — |
| DL-7 | `AwaitingSellerAt`, `SellerCheckPending`, `SellerRemindersSent`, `SellerDecision`, `SellerDecisionBy`, `SellerDecisionAt`, `SellerDecisionReason` | `awaiting_seller` → `draft`; liste ikinci kişimizin onayından yeniden geçer |
| DL-8 | `PriceListNoticeEmail` | — |

- Yeni koleksiyonlar yerinde durur; DL-1 öncesinin sürümü onları okumaz.

## 5. Repo Scope

`{crm}` = `services/Diten.CrmService/src/Diten.CrmService`, `{pricing}` = `{crm}.Application/Features/Commercial/Pricing`.

| Dilim | Yollar |
|---|---|
| DL-1 | `{crm}.Domain/Entities/Commercial/DistributorPriceSubmission.cs`; `{crm}.Domain/Repositories/Commercial/` (yeni arayüz); `{crm}.Persistence/Repositories/Commercial/` (yeni depo) ve `{crm}.Persistence/DependencyInjection.cs`; `{crm}.Application/Features/Commercial/DistributorPrices/` (`DistributorPricePermissions.cs` ve `DistributorPortalToken.cs` dahil); `{crm}.Api/Controllers/Commercial/DistributorPortalController.cs`; `{crm}.Infrastructure/Middleware/` (dış aktör kapısı) ve `{crm}.Api/Program.cs` |
| DL-2 | `{crm}.Domain/Entities/Commercial/PriceList.cs` (`SourceSubmissionId`, geri alma alanları, `Withdrawn`), `PricingChangeLog.cs` (yeni tür), `DistributorPriceSettings.cs`; `{crm}.Domain/Repositories/Commercial/IPricingRepositories.cs`; `{crm}.Persistence/Repositories/Commercial/PricingRepositories.cs` ve `DependencyInjection.cs` (eşleme, ayar indeksi); `{crm}.Domain/Repositories/IAccountRelationshipRepository.cs` ve `{crm}.Persistence/Repositories/AccountRelationshipRepository.cs` (yalnız yeni okuma; MOD-0150); `{pricing}/PricingCommon.cs`, `PricingChangeLogWriter.cs`, `PriceLists/`; `DistributorPrices/`; `DistributorPortalController.cs`; `{crm}.Infrastructure/Commercial/` (servis belirteci, MDM iç okuma istemcisi, para birimi iç uç istemcisi) ve `{crm}.Infrastructure/DependencyInjection.cs` |
| DL-3 | `{crm}.Application/Features/Commercial/DistributorSkuCodes/` (yalnız çağrı); `{crm}.Domain/Entities/Commercial/DistributorPriceSubmission.cs` ve eşlemesi (satır alanı); `{pricing}/PricingPorts.cs`; `{crm}.Infrastructure/Commercial/PriceListFileParser.cs`; `DistributorPrices/`; `DistributorPortalController.cs` |
| DL-4 | `{crm}.Api/Controllers/Commercial/PricingControllers.cs` (geri alma ucu); `{pricing}/PriceLists/` (kaynak süzgeci, DTO); `frontend/Diten.Web/` `Views/Commercial/PriceLists/`, JS, `CommercialPricingController.cs`, resx |
| DL-5 | `{crm}.Api/CentralAudit/CrmCentralAuditScope.cs` (`:59-64`); Platform `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` (iki anahtar) ve testi; Auth, Gateway ve Building.Blocks kendi sahiplerinde |
| DL-6 | `frontend/Diten.Web/Views/DistributorPortal/`, denetleyicisi, JS, resx |
| DL-7 | `{crm}.Domain/Entities/Commercial/PriceList.cs` (yedi alan, `AwaitingSeller`), `IPricingRepositories.cs`; `{crm}.Persistence/Repositories/Commercial/PricingRepositories.cs` ve `DependencyInjection.cs`; `{pricing}/PricingApproval.cs`; `DistributorPrices/` (dört handler); `DistributorPortalController.cs`, `PricingControllers.cs`; `{crm}.Infrastructure/Commercial/` (Auth sorgusu, zamanlayıcı); `frontend/Diten.Web/` `PriceLists` ekranı |
| DL-8 | `{pricing}/` (e-posta); `DistributorPrices/` (yayım, geri alma ve karar handler'larından gönderim); `{crm}.Domain/Entities/Commercial/PreOrderSettings.cs` ve ayar yazma yolu (tek alan); `frontend/Diten.Web/` ön sipariş ayar ekranı; Platform: `CrmManifestProvider.cs`, `NotificationTemplateSeed.cs` ve yanına fiyat listesi şablonları |
| DL-9 | `services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/` altında tek yeni denetleyici (mevcut `GetConsumableBusinessReferenceDataPublishedValuesQuery` ile) ve testi |
| DL-2, DL-3, DL-7, DL-8 | `scripts/golive/` (MOD-0156-FU04'ün geri dönüş betiğine alan) |
| hepsi | `services/Diten.CrmService/tests/`, `tests/architecture/audit-ledger/Diten.CrmService.md` |

## 6. Protected Paths

`gateway/**` (yalnız `integration-agent`), `services/Diten.AuthService/**` (MOD-0360, MOD-0033), `services/Diten.Building.Blocks/**` ve
`services/Diten.Platform/**` (XMC-001 izniyle; DL-5, DL-8 ve DL-9'da yalnız §5'teki dosyalar), `services/Diten.MdmService/**`,
`Features/Commercial/PreOrders/**` (tek istisna: DL-8'in ayar alanı),
`_Layout.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Durum | Bekleyen |
|---|---|---|
| MOD-0156-FU04 DL-1 (`SellerAccountId`, `DistributorAccountId`, `EntryOrigin`, tekil indeks, ortak çözümleyici) | taslak paket | DL-2, DL-3, DL-7 |
| Alt distribütör bağları girilmiş (`sub-distributor-of`, MOD-0156-FU04 §4.1.1) ve portal hesabı verilecek her distribütörün satanı kendisi | veri; ölçülmedi | DL-5'in canlı ön koşulu |
| Portala açılacak her şirketimiz için en az bir yayımlı fiyat listesi ya da fiyat kuralı | veri; ölçülmedi. Yeğlenen liste: ürün kodları da ondan bilinir, yalnız kural varsa ilk dosyada 100 yeni kod sınırı sürer (§4.4) | DL-5'in canlı ön koşulu |
| MOD-0156-FU04 DL-3 (`DistributorSkuCode`, tek yazıcı, dosyada distribütör kodu) | taslak paket | DL-3, DL-7 |
| MOD-0156-FU04 DL-3 **canlıda**: yaşayan ama yanlış ürün kodu eşleşmesini gerekçeyle kaldırma ucu (o paketin §4.6.1'i) | taslak paket | DL-5: dış kullanıcı eşleşmeyi onaysız yazar, düzeltme yolu ondan önce hazır olmalıdır |
| MOD-0156-FU04 DL-2 (son geçerli liste, ana distribütör) ve DL-4 (fiyat ekranları) | taslak paket | DL-2'nin geri alma ölçümü; DL-4 |
| Auth: `Diten.CRM` servis kimliği çifti (§4.4) | **yok; açılmadı** (MOD-0033, Ali) | DL-5 |
| MOD-0290-FU08 DL-1 ve CRM'in izin listesi satırı | kod main'de değil; satır yok (MDM sahibi) | DL-5 |
| MOD-0290-FU08 AK-10 (`Enforced` kiracı) | açık karar | yalnız öyle bir kiracıda DL-5 |
| MOD-0360 distribütör hesabı paketi (§7.1) | **yok; açılmadı** | DL-5, DL-6 |
| MOD-0360-FU01 DL-2 ve DL-3 (kapı deseni, Gateway izin listesi, `actor_type`'sız belirteç açığı) | main'de değil | DL-5 (örnek alınır) |
| Denetimde dış aktör türü: `CentralAuditActorTypes` platform, ortak, kiracı kullanıcısı, sistem ve servis türlerini tanır, dış kullanıcıyı tanımaz (`ICentralAuditScope.cs:35-42`); CRM bilmediği aktörü kiracı kullanıcısı yazar (`CrmCentralAuditScope.cs:59-64`) | Building.Blocks + Platform işi, XMC-001 | DL-5 |
| İki anahtarın Auth'un `ExplicitGrantOnlyPermissions` listesine girmesi (**Ali**). Bildirimden **önce** main'de olmalı: modül eşitlemesi listede olmayan anahtarı Admin'e, okuma anahtarını Viewer'a da verir (`EntitlementPermissionSyncService.cs:336-351`); sonradan listeye almak eski satırı silmez (`ExplicitGrantOnlyPermissions.cs:38-39`). Emsal: `:108-116`, MOD-0360-FU01 SQ-17 | Auth işi, açılmadı | DL-5'in izin bildirimi adımı |
| Gateway hız sınırı ve güvenilir vekil (MOD-0360-FU01 §20 FU-A) | **yok**; Gateway kodunda sınır bulunmadı | DL-5 |
| Distribütör ↔ depo bağı (`Account.ParentAccountId`; bir depo kaydı tek distribütör, S-W) | alan var; doluluk ölçülmedi | DL-2'nin depo ayağı |
| Auth: etkin hesap sorgusu (§7.1, S-P) | **yok** | DL-7'nin açılması; kodu beklemez |
| MOD-0156-FU04 DL-5 (hesapsız distribütöre bilgi e-postası) | taslak paket | DL-8 (aynı şablon dosyası) |
| MOD-0168-FU02 DL-6 (ön sipariş ayar ekranı) | taslak paket | DL-8 (aynı ekran) |
| Platform bildirim kataloğu: CRM'in olmayan olayı 403 alır (`InternalEventDispatchService.cs:227-236`) | XMC-001 izni; Platform CRM'den **önce** çıkar | DL-8 |
| Platform iç para birimi ucu (§4.4) | **yok**, DL-9 yazar; XMC-001 izni; Platform CRM'den önce çıkar | DL-9; o ana kadar denetleme ve yayım 503 döner |
| Denetim izi | var, `crm-merkezi-iletim`, yol b — engel yok | — |

**Neden izin bildirimi DL-5'te.** DL-1 uçları anahtar bildirime girmeden yazılabilir (ölçüldü): `HasPermission` belirteçteki izne bakar, CRM'in
bildirimi Platform'dadır (`CrmManifestProvider.cs`) ve CRM uçlarındaki anahtarı bildirimde arayan bir bekçi testi yoktur. Var olan iki test
yalnız eski anahtar ailelerini sabitler (`PricingStructureAndMongoTests.cs:34-72`, `CrmManifestCommercialPricingTests.cs:15-39`); yeni
anahtarlar bu yüzden `PricingPermissions.All`'a değil ayrı `DistributorPricePermissions` sınıfına yazılır. Bildirimde olmayan anahtar eşitlemeye
hiç girmez; böylece DL-1 Ali'yi beklemez.

### 7.1 Auth paketlerinden beklenen (bu paket kodlamaz)

Servis kimliği için beklenen §4.4'tedir (MOD-0033). Distribütör hesabı için emsal MOD-0360-FU01'dir; kararları Ali'nindir.
Bu paket yalnız şu sonuca dayanır.

**Ortak tasarım (S-AA).** Sahip: «distribütör portalı yaparken tedarikçi portalı müşteri portalı ajan girişi bunları da göz önünde bulundurarak auth tarafında
yapacağımız düzeltmeleri onlaraa göre yapalım». Giriş, e-posta kodu ve hesap bağı bütün şirket dışı portallar için ortak tasarlanır; her portalın yetkisi
ayrıdır. "Ajan" Claude gibi bir yapay zekâ ajanıdır (S-AA ek); kendi girişinin **paketi henüz yok**: MOD-0024-FU01 yalnız Work Center okuma sözleşmesidir ve girişi
kapsam dışı sayar. Burada yalnız tasarıma girdidir. Karar Ali'nindir (S-B) ve şu dilimleri etkiler: DL-1 (kapı), DL-5, DL-6, DL-7 (hesap sorgusu),
DL-8 (distribütör alıcıları aynı sorgudan gelir). Bu yüzden aktör türü ve belirteç alan adları CRM kaynağında **tek** sınıfta durur
(`DistributorPortalToken`, DL-1; AC-54); ad değişirse yalnız o sınıf ve testi değişir. DL-1 yanıtı beklemez: yeniden iş riski bilinerek alınır.

- Ayrı hesap türü: kiracı kapısından giremez, kiracı rolü alamaz, çalışana bağlanamaz.
- Bağ: bir hesap ↔ kiracı × tek şirketimiz × tek distribütör hesabı. Birden çok bağı olan kişi girişte seçer.
- Belirteç: `actor_type = distributor_user`, `tenant_id`, `legal_entity_id`, `distributor_account_id`, `binding_id`; izin olarak **yalnız**
  `commercial.distributor-prices.read` ve `.submit`; rol yok; ömrü kısa.
- Bağ kaldırılınca yeni belirteç verilmez. Onay kalktığı için bu artık yayımı durdurmanın tek yoludur; kalan ömür S-C'dedir.
- **Etkin hesap sorgusu (DL-7):** iç uç; girdi kiracı, şirketimiz ve distribütör hesabı, çıktı etkin hesapların kimlikleri (e-posta yok).
  CRM Auth'a bugün de iç anahtarla sorar (`AuthUserDisplayNameClient.cs:8-19`); aynı desen yeter, servis kimliği gerekmez.

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Kapsam **yalnız belirteçten** gelir. `tenant_id`, `legal_entity_id`, `distributor_account_id` ya da `binding_id` yoksa veya geçersizse 403.
- **Kiracı bağlamı.** CRM bağlamı `X-Tenant-Id` başlığından kurar; başlık yoksa boşaltır, belirteçle çelişirse 400 döner
  (`TenantResolutionMiddleware.cs:37-59`). Depolar ve denetim bu bağlamı kullanır. Dış aktör kapısı ondan **sonra** çalışır (`Program.cs:146`
  ile `:147` arası) ve `distributor_user` için bağlamı belirteçteki `tenant_id` ile kurar: başlıksız istek de doğru kiracıda çalışır, çelişen
  başlık bugünkü 400'ü alır. `tenant_user` davranışı değişmez.
- Distribütörün belirteci CRM'den dışarı çıkmaz; distribütör uçlarının üç dış çağrısı vardır: servis
  kimliğiyle MDM ürün okuması, iç anahtarla Platform'dan para birimi kümesi ve Platform bildirimi (§4.8).
- Dosya 5 MB, en çok 4 ondalık (`PricingCommon.cs:13`). Satır 2.000: kodla arama bundan sonrasını sessizce atlar
  (`MdmPricingDirectories.cs:30`, `:75`) ve atlanan kod "tanınmayan ürün" görünürdü.
- DL-1…DL-4 canlıya çıksa da distribütör ucu erişilmezdir: Gateway rotası DL-5'e kadar yoktur ve kapı `tenant_user`'ı geri çevirir.
  Servis kimliği verilene ve DL-9 çıkana dek yayım 503 döner.
- Soft delete; kiracı süzgeci her okumada.

## 9. Layout & Shell Contract

- İç ekran mevcut `PriceLists`'tir: `Layout = "_LayoutTenantShell"` korunur. UAS-001: yetkisiz kullanıcıya iskelet çizilmez.
- Distribütör ekranı: kiracı kabuğunu **kullanmaz** (menü, kullanıcı ve şirket bilgisi taşır). Kabuk ve adres S-D yanıtını bekler; DL-6
  bu yazılmadan başlamaz.

## 10. Backend File Convention

```text
Features/Commercial/DistributorPrices/
├── Commands/                     (sealed record)
├── Queries/
├── Handlers/CommandHandlers/     Create…, Update…, UploadFile…, Discard…, PublishDistributorPriceSubmissionHandler, WithdrawSellerPriceListHandler,
│                                 UpdateDistributorPriceSettingsHandler (DL-2)
│                                 ApproveSellerPriceListHandler, RejectSellerPriceListHandler, RecallSellerPriceListHandler, ResolveSellerApprovalCheckHandler (DL-7)
├── Handlers/QueryHandlers/       GetDistributorPortalScopeHandler, GetDistributorPriceSubmissionListHandler, …ByIdHandler, …CheckHandler,
│                                 GetDistributorPriceTemplateHandler, GetDistributorPriceListFileHandler (DL-3), GetDistributorPriceSettingsHandler (DL-2),
│                                GetDistributorPriceListListHandler, GetDistributorPriceListByIdHandler, GetDistributorCurrencyOptionsHandler (DL-2)
├── Validators/
├── DistributorPricePermissions.cs
├── DistributorPortalToken.cs     (aktör türü ve belirteç alan adları; tek yer, §7.1)
└── DistributorPriceModels.cs     (dış DTO'lar, §4.6)
```

Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>`.

## 11. Frontend File Contract

| Ekran | Dosyalar (compact) | Dilim |
|---|---|---|
| Mevcut `Views/Commercial/PriceLists/` | `_Filter` ve `_DataTable`: "fiyatı giren" süzgeci (şirketimiz / distribütör) ve "Geri alındı" rozeti; `Details`: "Geri al" düğmesi ve neden; kalemler salt okunur; distribütörün yayımladığı listede kullanılan uyarı eşiği, onaylanan sapan satır sayısı ve distribütörün bugünkü eşiği (salt okunur) | DL-4 |
| Aynı ekran | "Distribütör onayı bekliyor" rozeti ve süzgeci; `Details`: bekleme süresi, "Taslağa al"; reddedilen listede distribütörün gerekçesi | DL-7 |
| Mevcut ön sipariş ayar ekranı | "Fiyat listesi bildirim adresi" alanı | DL-8 |
| Distribütör `Views/DistributorPortal/PriceSubmissions/` | `Index`, `Create`, `Edit`, `Details`, `_Form`, `_Filter`, `_DataTable`, `_IndexL10n`; `Index` üstünde "Onayınızı bekleyen liste", ayrıntısında farklar, "Onayla" ve gerekçeli "Reddet"; yayım penceresinde sapan fiyatlar ve "Doğru, devam et", farklı para biriminde "Fiyatlar USD olarak yayımlanacak. Doğru mu?"; şablon indirme | DL-6 |
| Distribütör `Views/DistributorPortal/PriceSettings/` | `Index`, `_IndexL10n`: tek alan "Fiyat uyarısı eşiği (%)", açıklaması ve "Kaydet"; yeri mockup'la kesinleşir | DL-6 |

**İç gelen kutusu gerekmiyor.** Distribütörün kendi girdiği listede bizi bekleyen iş yoktur; yayımlanan liste mevcut fiyat listesi ekranında
salt okunur görünür. Distribütörün taslakları bizim ekibe gösterilmez.

Distribütör form alanları 10: kimin listesi, para birimi, başlangıç, bitiş, not; satırda ürün kodu, üç fiyat, KDV. `_CreateEditOffcanvas` ve
`_DetailsQuickView` kullanılmaz. Metinler 7 dil + nötr = 8 resx. **Distribütör ekranı yenidir:
mockup yaptırılıyor (sahip, «evet yaptırayım»); DL-6 mockup gelene kadar bekler.** Brief:
`execution/domains/commercial-suite/work-packs/mockups/distributor-portal/BRIEF-distributor-price-portal.md` (ekran A…H) ve
aynı klasöre konacak güncel düzeltme `BRIEF-DUZELTME-02-distributor-portal.md` (01'in yerine geçer). Oradaki **I ekranı (ortak giriş) bu paketin değildir**, MOD-0360
işidir (S-B). Yayımlı liste ayrıntısındaki arama ürün kodu, ad ve distribütörün kendi kodunda çalışır. "Yanlış dosya" hâli (100'den fazla tanınmayan kod)
denetlemenin yanıtıdır: ekran dosya yüklenince denetlemeyi kendisi çağırır. `PriceLists`'e
dokunulurken liste ekranı dokunma protokolü (BL-440) uygulanır.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `sellerAccountId` | belirteçteki distribütör ya da portal kapsamındaki, silinmemiş deposu (§4.6) | 404 (başkasınınki ile olmayan aynı) |
| dosyadaki distribütör kodu (dosya yükleme) | tek ürüne gider; bizim kodumuz yoksa yaşayan kayıtta bulunur | 400, satır numaralarıyla; dosya alınmaz |
| denetim ve yayım, distribütör kodu | dosyadan sonra yaşayan bir listeyle başka ürüne bağlanmamış; kayıttan bulunan eşleşme yaşıyor (§4.2) | 409 `price_list_distributor_code_conflict`, satır numaralarıyla |
| denetim ve yayım, distribütör | kendisinin satanı (§4.2) | 409 `distributor_account_not_seller` |
| `currency` (taslak) | zorunlu, üç büyük harf | 400 |
| `currency` (denetim ve yayım) | kiracıda etkin küme | 400; küme okunamazsa 503 `pricing_reference_data_unavailable` |
| yayım, farklı para birimi | hazır gelen değerden farklı ya da hazır değer yok; onay yok ya da taslak / para birimi değişti (§4.3.1) | 409 `distributor_currency_unconfirmed`; iki birim |
| dosyadaki `currency` | boş ya da taslağınkiyle aynı | 400, satır numaralarıyla |
| `validFrom`, `validTo` (taslak) | biçim; bitiş ≥ başlangıç | 400 |
| yayım ve denetim | §4.3 tablosu; **kendi kodu olan üç satır hariç** (distribütör, distribütör ürün kodu, aynı gün) | 400 `distributor_list_invalid`; bütün bulgular satır numarasıyla. Sıra: §4.3 |
| yayım, sapan fiyat | onay yok ya da taslak, karşılaştırılan liste veya eşik değişti (§4.3.2) | 409 `distributor_price_deviation_unconfirmed`; sapan satırlar |
| denetim ve yayım, aynı gün | §4.2 | 409 `price_list_overlap` |
| yayım, `expectedVersion` | denetlenen taslak sürümü | 409 (değiştiyse yeniden denetlenir) |
| taslak yazma, silme, denetleme ya da yayım; yayım kilidi sürüyor | `PublishClaimUntil` (§4.2) | 409 `distributor_submission_publishing` |
| taslak yazma, silme, denetleme ya da yayım; taslağın listesi var | §4.2 "Listeden sonra kopma"; denetleme yazmaz | 409 `distributor_submission_published` ve listenin kimliği |
| denetim ve yayım, bilinmeyen kod | en çok 100; arama en çok 30 sn (§4.4) | 400 `distributor_list_too_many_unknown_codes`, satır numaralarıyla; süre aşımı 503 |
| yayım, şirket adı | CRM kaydında bulunur (§4.2) | 503 `legal_entity_name_unavailable` |
| dosya | 5 MB; açılmış 50 MB; 2.000 veri satırı, 20 sütun; formül yok (§4.9) | 400; formülde hücre adresi |
| yayım, ürün okunamadı | servis kimliği, MDM ya da yetki sorunu; MDM'in 400, 401, 403, 404, 413 ve 5xx yanıtı | 503 `pricing_reference_data_unavailable` |
| `note` | isteğe bağlı, en çok 500 | 400 |
| `withdrawReason` | bizim ekipte de distribütörde de zorunlu, en çok 500 | 400 |
| `deviationThresholdPercent` (ayar) | zorunlu, tam sayı, 5–100 | 400 |
| ayar, `expectedVersion` | kayıtlı sürüm; kayıt yoksa 0 | 409 |
| distribütörün ret gerekçesi; bizim "Taslağa al" gerekçemiz | zorunlu, en çok 500 | 400 |
| distribütör kararı ve "Taslağa al" | liste `awaiting_seller` değil, `SellerCheckPending` (yalnız kararda) ya da sürüm eski | 409 `price_list_not_awaiting_seller` |
| distribütörün onayı, yeniden denetim (§4.7) | çakışma, boş liste, satan ve ürün kodları | 409 `price_list_overlap`, `price_list_empty`, `price_list_seller_changed`, `price_list_seller_invalid`, `price_list_distributor_code_conflict`; liste bekler |
| `priceListNoticeEmail` | boş ya da tek geçerli adres (`VisitNotificationRules.IsValidEmail`) | 400 |
| gövdede kiracı, şirket, distribütör, durum; satırda `distributorSkuCode`, `skuFromRecord` | yok sayılır (§4.9) | — |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| başka distribütörün taslağı ya da listesi (kimliği biliniyor), okuma ve yazma | 404, olmayanla aynı gövde |
| aynı distribütörün öteki şirketimizle olan kaydı | 404; belirteç tek şirket içindir |
| `tenant_user` belirteci distribütör ucunda | 403, izni olsa da |
| `distributor_user` belirteci başka CRM ucunda (`api/crm/resources/me` dahil) | 403; o uç bugün yalnız `[Authorize]` ister |
| belirteçte `distributor_account_id` yok | 403 |
| `distributor_user` isteğinde `X-Tenant-Id` yok | belirteçteki kiracıda çalışır |
| `X-Tenant-Id` belirteçle çelişiyor | 400 (mevcut kural) |
| bağ kaldırıldı, belirteç daha dolmadı | belirtecin kalan ömrü kadar **yayımlayabilir** (S-C); liste geri alınabilir |
| tanınmayan ya da emekli ürün, sıfır / negatif fiyat, tekrar satır, etkin olmayan para birimi, geçmiş tarih | 400, bütün hatalı satırlar; liste oluşmaz, taslak durur |
| servis kimliği verilmemiş, MDM kapalı ya da 403 döndü | 503, yayım yok |
| yayım kalemler yazıldıktan sonra koptu | liste görünmez, fiyat kullanılmaz; yineleme aynı listeyi tamamlar |
| yayım koptu, taslaktan satır silindi ve fiyat değişti, yeniden yayımlandı | liste yalnız taslaktaki satırları ve yeni fiyatı taşır |
| yayım liste yazıldıktan sonra koptu; sonra taslak düzenleniyor, siliniyor ya da yeniden yayımlanıyor | 409 `distributor_submission_published` ve listenin kimliği; taslak `published` olur, liste ve kalemleri değişmez |
| onay isteyen yayım liste yazıldıktan sonra koptu, taslağı bir düzenleme isteği kapattı | onay alanları ve eşik yayımdaki değerlerdir; değişiklik kaydı tektir |
| denetlemeden ya da yayımdan önce depo başka distribütöre geçti ya da silindi | 404; liste oluşmaz |
| şirketimizin CRM'de yalnız kural kaydı var | yayımlanır; şirket kodu boş kalır |
| şirketimizin CRM'de hiç liste ya da kural kaydı yok | 503 `legal_entity_name_unavailable`; liste oluşmaz |
| küçük ama açılınca çok büyüyen dosya; tek hücresi çok uzak satırda olan dosya; formüllü hücre | 400; tablo kurulmaz |
| 101 bilinmeyen kod | 400, hiç arama yapılmaz; yayım yok |
| aynı güne iki yayım aynı anda | biri olur, öteki 409 |
| aynı güne bizim ekip de liste giriyor | bizimki onayda 409 alır (mevcut kural) |
| distribütör yayımlarken aynı anda ikinci kişimiz aynı satıcı ve güne listeyi onaylıyor | yalnız biri yayımlanır, öteki 409 |
| distribütör hatalı listeyi aynı gün düzeltmek istiyor | geri alır, yenisini yayımlar |
| bizim ekibin girdiği distribütör listesi yanlış | bizden tek kişi nedeniyle geri alır; önceki geçerli liste kullanılır |
| alt distribütörün ana distribütörü giriş yaptı | alt distribütörün listesi 404 |
| dosyada aynı distribütör kodu iki ürüne gidiyor | 400, iki satır da; dosya alınmaz, kayıt değişmez |
| geri alınan listeyle gönderilmiş sipariş | değişmez |
| satıcının hiç yayımlı listesi yok, ülkesinin para birimi seçili | yayımlanır; onay istenmez, sapma uyarısı çıkmaz |
| ilk listede ya da sonraki listede başka bir etkin para birimi seçildi | onaysız 409; onayla yayımlanır |
| hesabın ülkesinden para birimi bulunamadı, liste de yok | alan boş gelir; seçim zorunlu ve onay ister |
| para birimi onayından sonra taslakta birim değişti | onay düşer, 409 |
| dosyada satırların bir kısmı AZN, bir kısmı USD | 400, hatalı satırlar; dosya alınmaz |
| Platform'dan para birimi kümesi okunamadı | 503, yayım yok, taslak durur |
| fiyat eskisinin üç katı (en geniş eşikte de sapar), onaysız yayım isteği | 409 ve sapan satırlar; liste oluşmaz |
| eşik 100, fiyat 100'den 40'a indi | 409; düşüşte sınır 50'dir |
| eski listede olan eczacı fiyatı yeni listede boş | farklarda "kaldırıldı"; uyarı yok |
| deponun ilk listesi, distribütörün listesinden %80 farklı | 409; distribütörün listesiyle karşılaştırılır |
| onaydan sonra karşılaştırılan liste değişti | 409, sapma yeniden hesaplanır |
| denetimden sonra eşik değişti (aynı distribütörün ikinci kullanıcısı) | onay düşer, 409; yeni eşikle yeniden denetlenir |
| iki kullanıcı eşiği aynı anda değiştiriyor | biri yazılır, öteki 409 |
| eşik 4, 101, 7,5 ya da boş | 400, eski değer durur |
| distribütör geri alma nedenini yazmadı | 400, liste yürürlükte kalır |
| şablonda olmayan ürün kodu elle yazıldı | MDM'de varsa kabul |
| ikinci kişimiz onayladı, distribütörün hesabı var | liste bekler; aynı gün verilen sipariş eski listeyle fiyatlanır |
| ikinci kişimiz onayladı, Auth kapalı | liste bekler, yayımlanmaz; Auth dönünce zamanlayıcı sonuçlandırır |
| Auth "hesap yok" dedi ama beklerken aynı güne liste yayımlandı ya da satıcı silindi | yayımlanmaz; `draft` olur, neden kodu görünür |
| distribütör başka distribütörün bekleyen listesini onaylıyor | 404 |
| distribütör bizim iç onayımız bitmemiş listeyi (kimliği biliniyor) onaylıyor | 404 |
| beklerken distribütör aynı güne kendi listesini yayımladı | onaylarken 409 `price_list_overlap`; bizim ekip taslağa alır |
| distribütör onaylarken bizim ekip taslağa alıyor | biri olur, öteki 409 |
| distribütör hiç yanıt vermiyor | iki hatırlatma, bizim ekibe haber; yayım olmaz |
| Platform kapalı ya da alıcı yok | yayım, onay ve ret geçerlidir; yalnız e-posta gitmez |
| depo sonradan başka distribütöre bağlandı | yeni distribütör eskisinin listelerini görmez, kopyalamaz, indirmez, geri almaz (404); eskisi o depoya yeni taslak açamaz, kendi eski listelerini görür ve geri alabilir |
| aynı durumda yeni distribütör, eskisinin yayımladığı günle aynı güne liste yayımlıyor | yayımlanır; eskisinin listesi olduğu hiçbir yanıtta görünmez |
| aynı durumda hazır para birimi ve karşılaştırma | eskisinin listesinden gelmez; yeni distribütörün kendi listesi, yoksa ülke |
| aynı durumda ikinci kişimiz yeni distribütörün listesini onaylıyor | e-postadaki değişen ürün sayısı eski distribütörün listesiyle hesaplanmaz |
| alt distribütörün bağı girilmemiş ya da süresi dolmuş, üst hesabı ana distribütör | kendisi: denetleme ve yayım 409 `distributor_account_not_seller`, liste oluşmaz |
| bağı bitmiş alt distribütör için **ana** distribütör taslak açıyor ya da yayımlıyor | 404; adı ananın kapsamında görünmez, bizim ekibin onun için girdiği liste de |
| denetimden sonra aynı distribütör kodu, yaşayan bir listeyle başka ürüne bağlandı (bizim içe aktarmamız ya da ikinci yayım) | 409 `price_list_distributor_code_conflict`; liste yok, taslak durur |
| yayım ikinci kodda çakıştı ya da indekse takıldı | 409; ilk kodun eşleşmesi tanınmaz ve başka ürüne verilebilir |
| eşleşmeyi getiren liste geri alındı; aynı eşleşmeyi taşıyan ikinci yayımlı liste yok / var | yok: kod tanınmaz, bizim kodumuzla yeniden verilir; var: tanınmaya devam eder |
| bizim ekip yanlış eşleşmeyi kaldırdı, distribütörün bekleyen taslağı onu kayıttan almıştı | 409; eşleşme geri gelmez |
| yayım eşleşmeler yazıldıktan sonra koptu | liste görünmez; yineleme eşleşmeyi aynen bulur ve listeyi tamamlar |

## 14. Authorization Convention

| Uç | Anahtar | Aktör |
|---|---|---|
| distribütör okuma, şablon ve kendi listesini dışa aktarma | `commercial.distributor-prices.read` | yalnız `distributor_user` |
| distribütör taslak yazma, denetleme, dosya, uyarı eşiği, yayım, kendi listesini geri alma, bekleyen listeyi onaylama / reddetme | `commercial.distributor-prices.submit` | yalnız `distributor_user` |
| iç liste ve ayrıntı | `commercial.price-lists.read` (mevcut) | `tenant_user` |
| iç geri alma | `commercial.price-lists.publish` (mevcut) | `tenant_user` |
| bekleyen listeyi taslağa alma | `commercial.price-lists.submit` (mevcut) | `tenant_user` |
| bildirim adresi | `commercial.pre-order-settings.update` (mevcut) | `tenant_user` |

### 14.1 Dış uçlar

Kök `api/commercial/distributor-portal`; hepsi yalnız `distributor_user`. Buradaki tablo kapalıdır; envanter testi (AC-3) buna göre yazılır.

| Yöntem ve yol | Ne | Anahtar | Dilim |
|---|---|---|---|
| `GET scope` | şirket adı, kendisi ve depoları | `.read` | DL-1 (depolar DL-2) |
| `GET submissions`, `GET submissions/{id}` | kendi taslakları | `.read` | DL-1 |
| `POST submissions`, `PUT submissions/{id}`, `DELETE submissions/{id}` | taslak yazma, silme | `.submit` | DL-1; `copyFromPriceListId` DL-2 |
| `POST submissions/{id}/check` | denetleme (yazmaz) | `.submit` | DL-2 |
| `POST submissions/{id}/publish` | yayım | `.submit` | DL-2 |
| `GET currencies?sellerAccountId=` | seçilebilir para birimleri ve hazır değer | `.read` | DL-2 |
| `GET price-lists`, `GET price-lists/{id}` | yayımlı ve geri alınmış listeler; DL-7'den sonra bekleyenler | `.read` | DL-2 |
| `POST price-lists/{id}/withdraw` | geri alma | `.submit` | DL-2 |
| `GET price-settings`, `PUT price-settings` | uyarı eşiği | `.read`, `.submit` | DL-2 |
| `POST submissions/{id}/file` | dosya yükleme | `.submit` | DL-3 |
| `GET template`, `GET price-lists/{id}/file` | şablon, dışa aktarma | `.read` | DL-3 |
| `POST price-lists/{id}/approve`, `POST price-lists/{id}/reject` | bekleyen liste kararı | `.submit` | DL-7 |

İç uçlar: `POST api/commercial/price-lists/{id}/withdraw` (DL-4) ve `POST api/commercial/price-lists/{id}/recall` (DL-7).

PKS-001: üç parça, küçük harf. İki yeni anahtar yalnız dış belirteç içindir. Her uç `[HasPermission]` taşır; aktör denetimi onun yerine
geçmez, ona eklenir.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gerekli**; `integration-agent` görevidir, bu paket yazmaz. Bizim ekibin geri alma ucu mevcut `/api/commercial/price-lists/{everything}`
rotasından geçer (`ocelot.json:3654`); MDM iç okuması Gateway'den geçmez (MOD-0290-FU08 K-8).

| Rota | Neden | Dilim |
|---|---|---|
| `/api/commercial/distributor-portal/{everything}` → CRM 5061 | distribütör ekranı; bekleyen listenin onayı da bu yoldadır, ek rota yok | DL-5 |
| `TenantResolutionMiddleware`: `distributor_user` yalnız bu yola ve kendi oturum uçlarına geçer | bugün 403 (`:229-236`) | DL-5 |

`actor_type` taşımayan belirteç bugün kiracı kullanıcısı gibi geçer; bunu MOD-0360-FU01 DL-3 kapatır ve DL-5 ondan önce açılmaz.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Kapsam yalnız belirteçten gelir: gövde ve sorgudaki kiracı, şirket ya da distribütör değeri sonucu değiştirmez; eksik belirteç alanı 403; `X-Tenant-Id` olmayan istek belirteçteki kiracıda çalışır, çelişen başlık 400 (S-1).
- [ ] AC-2 (zorunlu) — Başka distribütörün, başka şirketimizin ve başka kiracının kaydı 404 alır (gerçek Mongo ile): DL-1'de taslak okuma ve yazma; DL-2'de liste okuma, yayım ve geri alma. Depo devrinden sonra yeni distribütör eskisinin depo listelerini görmez ve geri alamaz. Ana distribütör alt distribütörün listesini, o da ananınkini görmez (S-2).
- [ ] AC-3 (zorunlu) — `distributor_user` bu uçlar dışındaki bütün CRM uçlarında 403 alır (uç envanteri reflection ile); `tenant_user` ve aktör türü olmayan belirteç distribütör uçlarında 403 alır (S-3).
- [ ] AC-4 (zorunlu) — `sellerAccountId` yalnız distribütörün kendisi (DL-1) ya da kendi deposudur (DL-2); başkası 404 (S-4).
- [ ] AC-5 (zorunlu) — Yayımlanmış ya da silinmiş taslak değişmez (DL-1) ve yeniden yayımlanmaz (DL-2): 409, kayıt aynı kalır; listesi yazılmış ama kapanmamış taslakta yazma, silme ve yayım taslağı kapatır, 409 `distributor_submission_published` ve listenin kimliğini döner (DL-2) (S-5).
- [ ] AC-6 (zorunlu) — Aynı satıcı, distribütör ve başlangıç günü için ikinci yayım, eşzamanlı istekte de 409 alır; öteki taraf bizim ekibin onayıysa da tek yayımlı liste kalır; devredilmiş depoda eski distribütörün aynı güne listesi yeni distribütörü engellemez (gerçek Mongo ile) (S-6).
- [ ] AC-7 (zorunlu) — Dış yanıtlar yalnız §4.6'daki kapalı alan listesini taşır (DL-1: kapsam ve taslak; DL-2: denetim, liste, ayar); hiçbirinde iç kullanıcı kimliği, onay turu, karar notu, kural, maliyet ya da bizim ekibin yayımlanmamış listesi yoktur (tek istisna: distribütörün onayını bekleyen liste) (S-7).
- [ ] AC-8 (zorunlu) — Distribütörün belirteci hiçbir dış isteğe konmaz; ürün okuması yalnız servis kimliğiyle, para birimi okuması yalnız iç anahtarla yapılır; çağıranın belirteciyle çalışan mevcut istemciler ve iş akışı istemcisi çağrılmaz (S-8).
- [ ] AC-9 (zorunlu) — Yayım, onay turu açmadan `published` ve `EntryOrigin = seller` liste oluşturur; sahibi, kaynak taslağı, yayımlayanı ve sunucunun ürettiği adı taşır; yineleme ikinci liste oluşturmaz; listeden önce kopan yayımdan sonra taslak değişip yeniden yayımlanınca listenin kalemleri taslakla birebir aynıdır; listeden sonra kopan yayımda liste ve kalemleri sonraki hiçbir taslak isteğiyle değişmez; onaylı yayım böyle kopup düzenleme isteğiyle onarılınca dört onay alanı yayımdaki değerlerdir ve eşzamanlı iki onarımda yayımın değişiklik kaydı tektir (gerçek Mongo ile) (S-9).
- [ ] AC-10 (zorunlu) — §4.3'teki her denetim tek başına yayımı engeller; bütün hatalı satırlar döner ve liste oluşmaz; kendi kodu olan denetimler §4.3'teki sırayla ve kendi koduyla döner, denetleme ile yayım aynı yanıtı verir; listesi olan taslakta denetleme 409 döner ve taslağı değiştirmez; kapsam dışına çıkan depoda ikisi de 404 alır (S-10).
- [ ] AC-11 (zorunlu) — Distribütör yolu şirketimizin listesini ya da bir kuralı yazamaz: satıcısı boş ya da kapsam dışı liste yayım metodundan geçmez; bizim ekibin listesi onaysız yayımlanamaz (S-11).
- [ ] AC-12 (zorunlu) — Geri alınan liste değerlendirmede kullanılmaz ve bir önceki geçerli liste seçilir; gönderilmiş siparişler değişmez (S-12).
- [ ] AC-13 (zorunlu) — Geri alma satıcılı yayımlı listede çalışır (`seller` ve `own-team`), şirketimizin listesinde 409 `price_list_not_withdrawable`; distribütör yalnız kendi `seller` listesini, bizim ekip hepsini geri alır; neden ikisinde de zorunludur, yoksa 400 (S-13).
- [ ] AC-14 (zorunlu) — Distribütör Excel dosyası elle girişle aynı satır denetiminden geçer; dosya saklanmaz; sınır aşımı 400; bizim ekibin mevcut içe aktarması aynı sonucu verir (S-14).
- [ ] AC-15 (zorunlu) — Son yayımlı listeden kopyalama yalnız `DistributorAccountId`'si kendisi olan listeden yapılır (S-15).
- [ ] AC-16 (zorunlu) — On bir yazma komutu denetim izi bırakır; başarılı biten her yayım, geri alma, distribütör kararı ve eşik değişikliği merkezi kayda nesne ve yapan kimlikle düşer, distribütör CRM değişiklik kaydına yazılır; AUD-001 kapısı yeşildir (S-16).
- [ ] AC-17 (zorunlu) — `PriceLists` ekranı `_LayoutTenantShell` atamasını korur, kaynağı süzer, geri alınanı rozetle gösterir; "Geri al" yalnız yetkiliye ve yalnız satıcılı yayımlı listede çıkar; metinler 8 resx dosyasındadır (S-17).
- [ ] AC-18 (zorunlu) — Gateway: `distributor_user` yalnız iki izinli yola geçer, başka her yolda 403; öteki aktörlerin sonucu değişmez (S-18).
- [ ] AC-19 (zorunlu) — Dış kullanıcının yazması merkezi denetimde kiracı kullanıcısı olarak görünmez (S-19).
- [ ] AC-20 (zorunlu) — İki dış anahtar hiçbir kiracı rolüne kendiliğinden verilmez; Auth kaydı, izin bildiriminden önce main'dedir (S-20).
- [ ] AC-21 (zorunlu) — Distribütör ekranı kiracı menüsü, kullanıcı ya da şirket seçici göstermez; yalnız kendi kayıtlarını listeler; 8 resx (S-21).
- [ ] AC-22 (zorunlu) — Servis belirteci alınamazsa, MDM yanıt vermezse ya da 400, 401, 403, 404 dönerse, ya da para birimi kümesi okunamazsa yayım ve denetim 503 döner; liste oluşmaz, taslak aynı kalır; MDM isteği belirteçteki şirketi `X-Legal-Entity-Id` olarak taşır (S-22).
- [ ] AC-23 (zorunlu) — Denetleme hiçbir şey yazmaz, son geçerli listeye göre farkı verir; denetlenen sürümden sonra değişen taslağın yayımı 409 alır (S-23).
- [ ] AC-24 (zorunlu) — Etkin hesabı olan distribütörün `own-team` listesi (form, sürüm, Excel) ikinci kişimizin onayından sonra `awaiting_seller` olur; değerlendirme onu kullanmaz, önceki geçerli liste sürer (S-24).
- [ ] AC-25 (zorunlu) — Auth yanıt vermezse liste yayımlanmaz ve bekler; hesap yoksa, sorgu kapalıysa ya da liste geçmiş bağ süzgeciyle distribütöre görünmüyorsa bugünkü gibi hemen yayımlanır; yanıt sonradan gelince zamanlayıcı sonuçlandırır; o anda çakışma, boş liste, geçersiz satıcı ya da başka ürüne bağlanmış distribütör kodu varsa liste yayımlanmaz, neden koduyla taslağa döner (S-25).
- [ ] AC-26 (zorunlu) — Distribütör yalnız kendi kapsamındaki, ikinci kişimizin onayladığı bekleyen listeyi onaylar; çakışma, satıcı ve ürün kodları o anda yeniden denetlenir, tutmazsa 409 döner ve liste bekler; kodların eşleşmesi beklerken yoktur, onaydan sonra tanınır; başkasınınki ve iç onayı bitmemiş liste 404 (S-26).
- [ ] AC-27 (zorunlu) — Ret gerekçesiz 400 alır; reddedilen ya da taslağa alınan liste yeniden yayımlanmak için iki onaydan da geçer, eski onay sayılmaz (S-27).
- [ ] AC-28 (zorunlu) — E-postadaki bağlantı belirteç ya da karar taşımaz; oturumsuz istek listeyi göstermez ve durumunu değiştirmez (S-28).
- [ ] AC-29 (zorunlu) — Yanıtsız liste hiçbir sürede kendiliğinden yayımlanmaz; 3. ve 7. gün hatırlatması ile 7. gün bizim ekibe haber birer kez gider (S-29).
- [ ] AC-30 (zorunlu) — Bizim ekip yalnız bekleyen listeyi, gerekçeyle taslağa alır; distribütörün yerine onaylayan uç yoktur (S-30).
- [ ] AC-31 (zorunlu) — Distribütörün her yayımında bizim ekibe tek e-posta gider; içinde yalnız distribütör adı, başlangıç tarihi, değişen ürün sayısı ve bağlantı vardır; bu paketin hiçbir e-postasında fiyat yoktur; distribütörün kendi onayladığı listede MOD-0156-FU04'ün bilgi e-postası ayrıca gitmez; ikinci kişimizin onayında ve hatırlatmada değişen ürün sayısı, devredilmiş depoda eski distribütörün listesiyle hesaplanmaz; kopan yayımın onarımında sayı listenin kendisiyle hesaplanmaz, geri alınmış listede e-posta gitmez (S-31).
- [ ] AC-32 (zorunlu) — Alıcı sırası: ayardaki adres, yoksa son `own-team` listeyi giren ve onaylayan; alıcı yokluğu ya da Platform hatası yayımı, onayı ve reddi bozmaz; adres değişiklik kaydına yazılmaz (S-32).
- [ ] AC-33 (zorunlu) — Beş olay Platform kataloğunda ve 7 dilde şablonuyla vardır; kodları CRM'dekilerle aynıdır (S-33).
- [ ] AC-34 (zorunlu) — `PriceLists` bekleyen listeyi rozetle, reddedileni gerekçesiyle gösterir; "Taslağa al" yalnız yetkiliye ve yalnız bekleyen listede çıkar; 8 resx (S-34).
- [ ] AC-35 (zorunlu) — Distribütör ekranı onayını bekleyen listeyi son listeye göre farklarıyla gösterir; onay ve gerekçeli ret oradan yapılır; listeyi girenin adı yerine "şirket" yazar (S-35).
- [ ] AC-36 (zorunlu) — Şablon yalnız şirketimizin yürürlükteki kendi listelerinin ve satıcının son listesinin ürün kodu ve adını taşır; şirketimizin fiyatı, KDV'si, başka distribütörün ürünü ve devredilmiş deponun eski listesi yoktur; dolu şablon ve dışa aktarma yalnız görebildiği listeden yapılır; inen dosya aynı ayrıştırıcıdan geçer (S-36).
- [ ] AC-37 (zorunlu) — Son geçerli listeye (yalnız belirteçteki distribütörün listeleri) göre artışı eşik T'yi ya da düşüşü `min(T, 50)`'yi aşan fiyat varken onaysız yayım 409 ve sapan bütün satırları döner; tam sınır iki yönde de uyarmaz; onay yalnız denetlenen taslak sürümü ve karşılaştırılan liste için geçerlidir ve kayda yazılır; ilk liste ve değişen para birimi uyarı vermez; deponun ilk listesi distribütörün listesiyle karşılaştırılır, devredilmiş deponun eski listesiyle karşılaştırılmaz; boş bırakılan fiyat "kaldırıldı" görünür, uyarı vermez (S-37).
- [ ] AC-38 (zorunlu) — Distribütör, önceki listelerinden ve ülkesinden bağımsız olarak kiracıda etkin her para birimini seçebilir; etkin olmayan ve tanınmayan kod 400 alır; hazır değer son geçerli listeden, yoksa ülkeden gelir, ikisi de yoksa boştur ve seçim zorunludur; devredilmiş depoda hazır değer ve 409 yanıtı eski distribütörün para birimini göstermez (S-38).
- [ ] AC-39 (zorunlu) — Uyarı eşiği 5 ve 100'ü kabul eder; 4, 101, kesirli ve boş değer 400 alır; kayıt yokken okuma, denetleme ve yayım 50 kullanır (S-39).
- [ ] AC-40 (zorunlu) — Eşik yalnız belirteçteki kiracı, şirket ve distribütör için okunur ve yazılır; istekte başka kimlik verilse de ötekinin kaydı değişmez; eski sürümle ve eşzamanlı ilk yazma 409 alır (gerçek Mongo ile) (S-40).
- [ ] AC-41 (zorunlu) — Denetimden sonra eşik değişirse sapma onayı geçersizdir ve yayım 409 alır; denetleme ve yayım eşiği sunucudaki kayıttan okur; yayımlanan taslak kullanılan eşiği saklar; eşik değişikliği eski ve yeni değeriyle CRM değişiklik kaydına düşer (S-41).
- [ ] AC-42 (zorunlu) — `PriceLists` ayrıntısı distribütör listesinde kullanılan eşiği ve distribütörün bugünkü eşiğini salt okunur gösterir; `tenant_user` için eşik yazan uç yoktur (S-42).
- [ ] AC-43 (zorunlu) — Bizim ekip distribütörün listesini geri alınca distribütöre tek e-posta gider; distribütör kendisi geri alınca gitmez; içinde fiyat ve neden metni yoktur, hesabı olmayan distribütörde bağlantı da yoktur; hatası geri almayı bozmaz (S-43).
- [ ] AC-44 (zorunlu) — Distribütör ekranı eşiği gösterir ve değiştirir; uyarı metni sabit sayı değil ayardaki değeri yazar; para birimi hazır değeriyle seçilir ve farklı seçimde onay sorulur; 8 resx (S-44).
- [ ] AC-45 (zorunlu) — Hazır değerden farklı ya da hazır değeri olmayan para birimiyle onaysız yayım 409 `distributor_currency_unconfirmed` alır ve liste oluşmaz; onay yalnız o taslak sürümü ve o para birimi için geçerlidir; hazır değeri sunucu hesaplar; istek sapma onayıyla birlikte taşınabilir (S-45).
- [ ] AC-46 (zorunlu) — Dosyada taslağınkinden farklı para birimi taşıyan her satır numarasıyla döner ve dosya alınmaz (S-46).
- [ ] AC-47 (zorunlu) — Platform iç ucu yalnız iç anahtarla ve yalnız kendi dar listesindeki kümeyi (`currency-minor-units`), verilen kiracı için döner; anahtarsız ya da kullanıcı belirteçli istek 401, eksik ya da bozuk kiracı 400, listede olmayan küme 404; Gateway bu yolu açmaz (S-47).
- [ ] AC-48 (zorunlu) — Dosya güvenliği: açılmış boyutu, satırı ya da sütunu sınırı aşan dosya tablo kurulmadan 400 alır; formül hücresi 400 ve adresiyle döner; dışa aktarmada formül gibi başlayan metin kaçışlıdır (S-48).
- [ ] AC-49 (zorunlu) — 100'den fazla bilinmeyen kod taşıyan denetim ve yayım, MDM'e hiç arama yapmadan 400 `distributor_list_too_many_unknown_codes` ve satır numaralarını döner; arama süresi aşılırsa 503; ikisinde de liste oluşmaz (S-49).
- [ ] AC-50 (zorunlu) — Yayımlanan liste şirket adını ve kodunu CRM'in kendi kaydından taşır (yalnız kural kaydı varsa adı; kod boş kalır), MDM'e şirket için istek gitmez; kayıt yoksa yayım 503 `legal_entity_name_unavailable` alır ve liste oluşmaz (S-50).
- [ ] AC-51 (zorunlu) — Dosyada bizim kodumuzla gelen distribütör kodu yayımda, liste görünmeden önce yazılır, sonraki dosyada tek başına tanınır ve şablonda hazır gelir; kayıtta yaşamayan ya da başka ürüne giden kod dosyada 400 alır; denetimden sonra yaşayan bir listeyle başka ürüne bağlanan kodla denetleme ve yayım 409 alır, liste oluşmaz ve yaşayan eşleşme değişmez; aynı kodu ayrı ürünlere yazan eşzamanlı iki yayımdan biri geçer; ikinci kodunda çakışan, indekse takılan ya da sonradan geri alınan yayımın eşleşmesi tanınmaz ve kod başka ürüne verilebilir, aynı eşleşmeyi taşıyan başka yayımlı liste varsa tanınır; yarım kalan yayım yinelenince tamamlanır; başka distribütörün eşleşmesi kullanılmaz; ekranda fiyatı ya da sırası değişen satırda iki kod alanı durur, ürün kodu değişen satırda silinir, gövdeden gelen değer yok sayılır (gerçek Mongo ile) (S-51).
- [ ] AC-52 (zorunlu) — Yeni alanlar boşken ya da varsayılan değerindeyken `PriceList`, ön sipariş ayarı ve taslak satırı belgesine yazılmaz; dolu alanlar aynen okunur; `SourceSubmissionId` belgede metindir ve süzgeç onu bulur; geri dönüş betiğinden sonra geri alınan dilimlerin §4.10 tablosundaki alanlarından kalan sayısı 0'dır, DL-3'te taslak satırlarında da; DL-3'ten DL-2'ye dönüşte satıcılı yayımlı listeler yerinde ve değişmemiştir; hiçbir dönüşte geri alınmış liste yayımlı olmaz, bekleyen liste taslak olur (gerçek Mongo ile) (S-52).
- [ ] AC-53 (zorunlu) — Ortak çözümleyicide kendisinin satanı olmayan distribütörün denetlemesi ve yayımı 409 `distributor_account_not_seller` alır ve liste oluşmaz: bağı hiç girilmemiş ve bağının süresi dolmuş alt distribütörde ayrı ayrı; bağı etkin olan kendisi ve kapsamındaki deposu için yayımlar. Bağının süresi dolmuş, durumu kapatılmış ya da bağı silinmiş hesap ve onun deposu ana distribütörün kapsamında görünmez; ananın onlar için taslağı, denetlemesi ve yayımı 404 alır; bizim ekibin aynı hesap için girişi değişmez, girdiği liste ananın liste uçlarında görünmez (S-53).
- [ ] AC-54 (zorunlu) — `distributor_user`, `distributor_account_id` ve `binding_id` CRM üretim kaynağında yalnız `DistributorPortalToken` içinde geçer; `actor_type` ve `legal_entity_id` bugünkü iki dosya (`CrmCentralAuditScope.cs:59`, `DocumentRepositoryCallerContext.cs:20`) dışında yalnız ondadır (kaynak taraması) (S-54).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: distribütörü gövdeden oku; ayrı koşuda eksik alanda 403'ü kaldır; ayrı koşuda kapının kiracı bağlamını kurmasını kaldır (başlıksız istek) | AC-1 |
| S-2 | Sabotaj: kiracı, şirket ve distribütör süzgecini ayrı koşularda çıkar; ayrı koşuda listeyi `DistributorAccountId` yerine deponun bugünkü üst hesabıyla süz; ayrı koşuda kapsama ana distribütörün alt distribütörlerini ekle | AC-2 |
| S-3 | Sabotaj: dış aktör kapısını kaldır; ayrı koşuda `resources/me`'yi muaf tut | AC-3 |
| S-4 | Sabotaj: hesap denetimini kaldır (DL-1); ayrı koşuda deponun üst hesap denetimini kaldır (DL-2) | AC-4 |
| S-5 | Sabotaj: durum denetimini kaldır; ayrı koşularda liste var mı denetimini taslak yazmadan, silmeden ve yayımdan kaldır | AC-5 |
| S-6 | Sabotaj: kısmi tekil indeksi kaldır; ayrı koşularda indeksi yalnız `seller` listelere daralt ve anahtardan `DistributorAccountId`'yi çıkar | AC-6 (gerçek Mongo ile) |
| S-7 | Sabotaj: dış uçtan `PriceListDto` dön; ayrı koşuda dış DTO'ya listede olmayan bir alan ekle | AC-7 |
| S-8 | Sabotaj: ürün okumasında, ayrı koşuda para birimi okumasında çağıranın `Authorization` başlığını ilet | AC-8 |
| S-9 | Sabotaj: listeyi `draft` yaz; ayrı koşularda adı distribütörün notundan üret, liste kimliğini rastgele ver, yinelemede kalem eşitlemesini kaldır, taslağı listeden önce kapat (araya kopma konur), onay alanlarını yalnız kapanışta yaz ve değişiklik kaydına rastgele kimlik ver | AC-9 (gerçek Mongo ile) |
| S-10 | Sabotaj: §4.3'teki denetimlerin her birini ayrı koşuda kaldır (sıfır fiyat ve emekli ürün dahil); ayrı koşularda aynı gün çakışmasını denetlemede 400 dön, kapsam dışı depoda 400 dön ve denetlemede taslağı kapat | AC-10 |
| S-11 | Sabotaj: yayım metodundan satıcı denetimini, ayrı koşuda `EntryOrigin` denetimini kaldır | AC-11 |
| S-12 | Sabotaj: değerlendirmede `withdrawn` listeyi `published` gibi oku; ayrı koşuda geri almada gönderilmiş siparişin fiyatını yeniden hesapla | AC-12 |
| S-13 | Sabotaj: şirketimizin listesinin de geri alınmasına izin ver; ayrı koşularda distribütöre `own-team` listeyi aç, bizim ekibin `own-team` satıcılı listeyi geri almasını reddet ve iki yolda neden zorunluluğunu kaldır | AC-13 |
| S-14 | Sabotaj: dosya yolunda satır denetimini atla; ayrı koşuda 2.000 sınırını mevcut içe aktarmaya da uygula | AC-14 |
| S-15 | Sabotaj: kopyalamada `DistributorAccountId` denetimini kaldır | AC-15 |
| S-16 | Sabotaj: bir komutta denetim yazımını sil | AC-16 |
| S-17 | Sabotaj: Arapça resx dosyasından bir anahtarı sil; ayrı koşuda düğmeyi yetkisiz göster | AC-17 (Diten.Web.Tests) |
| S-18 | Sabotaj: izin listesine `/api/commercial/*` yaz | AC-18 (Gateway testleri) |
| S-19 | Sabotaj: bilinmeyen aktörü kiracı kullanıcısına çevir (bugünkü davranış) | AC-19 |
| S-20 | Sabotaj: anahtarlardan birini açık atama listesinden çıkar | AC-20 (Auth testleri) |
| S-21 | Sabotaj: distribütör ekranına kiracı kabuğunu ver | AC-21 (Diten.Web.Tests) |
| S-22 | Sabotaj: okunamayan ürünü, ayrı koşuda okunamayan para birimini geçerli say; ayrı koşularda MDM'in 404 yanıtını "ürün yok" say ve `X-Legal-Entity-Id`'yi gönderme | AC-22 |
| S-23 | Sabotaj: `expectedVersion` denetimini kaldır; ayrı koşuda denetleme listeyi yazsın | AC-23 |
| S-24 | Sabotaj: hesap olsa da listeyi doğrudan yayımla; ayrı koşuda değerlendirmede `awaiting_seller`'ı `published` gibi oku | AC-24 |
| S-25 | Sabotaj: okunamayan yanıtı "hesap yok" say; ayrı koşularda zamanlayıcının yeniden denetimini, yalnız kod denetimini ve süzgeçten geçmeyen listenin istisnasını kaldır | AC-25 |
| S-26 | Sabotaj: kapsam süzgecini, ayrı koşularda durum, çakışma ve kod denetimini kaldır, onayda kod yazımını kaldır ve kodları `awaiting_seller` olurken yaz | AC-26 |
| S-27 | Sabotaj: gerekçe zorunluluğunu kaldır; ayrı koşuda reddedilen listeyi `awaiting_seller`'a döndür | AC-27 |
| S-28 | Sabotaj: bağlantıya onay parametresi ekle; ayrı koşuda onay ucunu oturumsuz aç | AC-28 |
| S-29 | Sabotaj: süre dolunca yayımla; ayrı koşuda gönderilen hatırlatma sayısını yazma | AC-29 |
| S-30 | Sabotaj: "Taslağa al"da durum denetimini kaldır | AC-30 |
| S-31 | Sabotaj: değişkenlere bir fiyat ekle; ayrı koşularda yineleme anahtarını rastgele ver, bilgi e-postası ayrımını kaldır, sayıda `DistributorAccountId` koşulunu (devredilmiş depo) ve listenin kendisini dışlamayı kaldır, geri alınmış listede gönder | AC-31 |
| S-32 | Sabotaj: gönderim hatasını dışarı fırlat; ayrı koşularda yedek alıcıyı sil ve adresi değişiklik kaydına yaz | AC-32 |
| S-33 | Sabotaj: katalogdaki bir kodu değiştir; ayrı koşuda bir dilin şablonunu sil | AC-33 (Platform testleri) |
| S-34 | Sabotaj: düğmeyi yetkisiz göster; ayrı koşuda bir resx anahtarını sil | AC-34 (Diten.Web.Tests) |
| S-35 | Sabotaj: dış yanıta listeyi girenin kimliğini ekle; ayrı koşularda "Onayla" düğmesini bağlama ve gerekçesiz reddi gönder | AC-35 |
| S-36 | Sabotaj: şablona şirketimizin fiyatını yaz; ayrı koşularda ürünleri bütün satıcıların listelerinden topla ve `DistributorAccountId` koşulunu kaldır (devredilmiş depo) | AC-36 |
| S-37 | Sabotaj: onaysız isteği geçir; ayrı koşularda karşılaştırılan liste denetimini kaldır ve sınırı `>=` yap; ayrı koşularda düşüşte de T'yi kullan, deponun ilk listesini karşılaştırmasız bırak, boş fiyatı sapma say ve karşılaştırmada `DistributorAccountId` koşulunu kaldır | AC-37 |
| S-38 | Sabotaj: seçimi eski listelerin para birimleriyle sınırla; ayrı koşularda tanınmayan kodu kabul et, hazır değerde ülkeyi listenin önüne al ve `DistributorAccountId` koşulunu kaldır (devredilmiş depo) | AC-38 |
| S-39 | Sabotaj: sınır denetimini kaldır; ayrı koşuda varsayılanı 100 yap | AC-39 |
| S-40 | Sabotaj: distribütör kimliğini gövdeden oku; ayrı koşularda sürüm koşulunu ve tekil indeksi kaldır | AC-40 |
| S-41 | Sabotaj: eşiği istekten oku; ayrı koşularda eşik eşitliği denetimini ve değişiklik kaydını kaldır | AC-41 |
| S-42 | Sabotaj: eşiği yazan ucu `tenant_user`'a aç; ayrı koşuda kullanılan eşik yerine bugünküyü göster | AC-42 |
| S-43 | Sabotaj: distribütörün geri almasında da gönder; ayrı koşuda gönderim hatasını dışarı fırlat; ayrı koşularda değişkenlere geri alma nedenini ve bir fiyatı, hesapsız distribütörde bağlantıyı ekle | AC-43 |
| S-44 | Sabotaj: uyarı metnine sabit 50 yaz; ayrı koşularda para birimi seçicisini kaldır ve farklı birimde soruyu gösterme | AC-44 (Diten.Web.Tests) |
| S-45 | Sabotaj: onaysız isteği geçir; ayrı koşularda para birimi eşitliğini kaldır ve hazır değeri istekten oku | AC-45 |
| S-46 | Sabotaj: dosyadaki para birimini yok say | AC-46 |
| S-47 | Sabotaj: anahtar denetimini kaldır; ayrı koşularda kullanıcı belirteçli isteği kabul et, bozuk kiracıda referans kiracıya düş, dar liste yerine genel okunabilir listeyi kullan ve geçerli kiracıyı yok sayıp referans kiracıyı oku | AC-47 (Platform testleri) |
| S-48 | Sabotaj: ön okumayı atla; ayrı koşularda formül hücresini değeriyle kabul et ve dışa aktarmada kaçışı kaldır | AC-48 |
| S-49 | Sabotaj: bilinmeyen kod sınırını kaldır; ayrı koşularda sınır aşımını aramadan sonra denetle ve arama süresi sınırını kaldır | AC-49 |
| S-50 | Sabotaj: şirket adını boş bırakıp yayımla; ayrı koşularda adı çağıranın belirteciyle MDM'den oku ve kural yedeğini kaldır | AC-50 |
| S-51 | Sabotaj: eşleşmeyi distribütörsüz ara; ayrı koşularda yaşayan kaydı üzerine yaz, kaydı dosya yüklenirken yaz, listeyi eşleşmeden önce yaz, tekil anahtar hatasını yok say, kaynağı yayımlanmamış ve geri alınmış eşleşmeyi yaşıyor say, kaynak olarak yalnız son listeyi tut, çakışmayı denetlemede 400 dön, `SkuFromRecord`'u gövdeden oku ve iki alanı satır numarasıyla koru | AC-51 (gerçek Mongo ile) |
| S-52 | Sabotaj: yazmama kuralını kaldır; ayrı koşularda `SourceSubmissionId`'nin metin eşlemesini, betikten §4.10 tablosunun her satırından bir alanı, iki durum çevirisini ve taslak satırı adımını çıkar, dilim parametresini yok say | AC-52 (gerçek Mongo ile) |
| S-53 | Sabotaj: denetimi yayımdan, ayrı koşuda denetlemeden kaldır; ayrı koşularda süresi dolmuş bağı etkin say, kapsamda geçmiş bağ süzgecini kaldır, süzgeci yalnız hesabın kendisine uygula (deposu), satanı da süzgece kat, silinmiş bağı yok say ve süzgeci liste uçlarından kaldır | AC-53 |
| S-54 | Sabotaj: kapıda alan adını düz metin yaz | AC-54 |

DL-5 ve DL-6 ayrıca iki ayrı distribütör hesabı ve gerçek servis belirteciyle canlı denenir. `PriceLists` için `verify_datatable_page.py`.

## 18. Ready-for-dev Checklist

- [x] Künye, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Sahip kararları: distribütörün kendi girişi paralel yürür; yayımdan önce bizim onayımız yok (2026-12-25).
- [x] Sahip kararları K-DF-6, S-A, S-E, S-H, S-I ve S-K işlendi (2026-12-25).
- [x] Sahip kararları S-L, S-M, S-N, S-O, S-I ek, S-Q, S-R ve S-T (ayar olması) işlendi (2026-12-25).
- [x] S-T ek ve S-L ek sahip sözüyle kapandı (karar kaydı "Yedinci tur", 2026-12-25).
- [x] S-W (K-DF-4 bununla kapandı), S-X ve S-Z sahip onayıyla (karar kaydı, Dokuzuncu tur), K-DF-8 ve S-U sahip yanıtıyla (Sekizinci tur) işlendi.
- [x] S-V ve S-AA ek sahip yanıtıyla kapandı (karar kaydı, Onuncu tur); S-AA işlendi (§7.1).
- [ ] Distribütör ekranının mockup'ı geldi — DL-6 öncesi.
- [ ] Açık soruların yanıtları (dilim bazında; DL-1 beklemez, S-B'nin belirteç alan adları onun bilinen riskidir, §7.1).
- [ ] MOD-0360 ve MOD-0033 takip paketleri açıldı ve onaylandı; MOD-0290-FU08 izin satırı (DL-5 öncesi).
- [ ] CT-APR-02 bağımsız inceleme (tur 1: UYGUN DEĞİL, 22 bulgu; tur 2: KOŞULLU, 14 bulgu; tur 3: KOŞULLU, 10 bulgu; tur 4: KOŞULLU, 9 bulgu revizyon 9'da işlendi; tur 5 bekliyor).
- [x] `ready-for-dev` sahip kararı (2026-12-26, karar kaydı).
- [ ] Aynı SHA'ya CT-APR-01 onay satırı.
- [x] Kayıt defteri satırı var (`module-id-registry.md:311`).

### Kararlar

| Karar | Kaynak | Pakette |
|---|---|---|
| Distribütör kendi fiyatını girer; bizim ekibin girişiyle paralel yürür | sahip, 2026-12-25 («ikisi paralel ilerletelim») | §1 |
| Excel ve elle giriş, ikisi de var | sahip, 2026-12-25 («2 türlü de olsun») | AC-14 |
| Yayımlanmadan önce bizden kimse onaylamaz | sahip, 2026-12-25 («gerek yok o onun fiyat listesi») | §4.2, AC-9 |
| Otomatik denetim (tanınmayan ürün, yanlış para birimi, sıfır fiyat) yayımı durdurur | sahip, 2026-12-25 (CT özetine «hepsi tamam»); S-R sonrası "yanlış" = tanınmayan ya da etkin olmayan, farklı birim yalnız onay ister | §4.3, AC-10 |
| K-DF-6: bizim ekibin girdiği listeyi ikinci kişimiz onaylar; distribütöre e-posta ve onay gider | sahip, 2026-12-25 («evet hatta distributöre de mail onay falan gitsin…») | §4.7, AC-24…AC-30 |
| S-L: distribütörün hesabı varsa onayını bekler, o sırada eski liste kullanılır; hesabı yoksa hemen yayımlanır | sahip, 2026-12-25 («tamam») | §4.7, AC-24, AC-25 |
| S-M: 3. ve 7. gün hatırlatma, 7. gün bize haber, kendiliğinden yayım yok | sahip, 2026-12-25 («tamam») | §4.7, AC-29 |
| S-L ek: distribütör nedenini yazarak reddeder, liste bizde taslağa döner; onay ve ret yalnız portala girilerek | sahip, 2026-12-25 («tamam») | §4.7, AC-27, AC-28 |
| Auth kapalıyken bekleme; yayım anında yeniden denetim | CT teknik kararı | §4.7, AC-25 |
| S-U: bizim ekip bekleyen listeyi taslağa alabilir | sahip, 2026-12-25 («tamam»); gerekçe zorunluluğu CT yorumu | §4.7, AC-30 |
| S-Z: bizim girdiğimiz yanlış liste nedeni yazılarak hemen geri alınır | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur); `seller-list` açılışının DL-4'ü beklemesi buradan gelir | §4.5, AC-13, Handoff |
| S-W (K-DF-4): depo hesabının üst hesabı distribütördür; bir depo kaydı tek distribütöre bağlıdır | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.1, §12 |
| S-X: alt distribütör ayrı distribütördür | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur); iki tarafın birbirinin listesini görmemesi CT kararı | §4.3.2, §4.6, AC-2 |
| K-DF-8: bizim ürün kodumuz ve distribütörün kodu birlikte tutulur | sahip, 2026-12-25 («ama onları tutalım onların kodunu da tutabiliriz»); eşleşme kuralı CT yorumu | §4.9, AC-51 |
| Listenin distribütörü yazıldığı anda saklanır; görme, kopyalama, dışa aktarma, onay ve geri alma ona bağlıdır | CT kararı (kiracı ve satır yalıtımı) | §4.6, AC-2, AC-15 |
| S-V: depo devredilince siparişte eski distribütörün depo listesi kullanılmaz | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.6; kural MOD-0156-FU04 DL-2'de |
| S-AA: şirket dışı kullanıcı girişi (distribütör, tedarikçi, müşteri, yapay zekâ ajanı) Auth'ta ortak tasarlanır; her portalın yetkisi ayrıdır | sahip, 2026-12-25 (sözü §7.1'de; karar kaydı Dokuzuncu ve Onuncu tur); uygulama kararı Ali'nin (S-B). Ajan girişinin paketi henüz yok | §7.1, DL-1, DL-5, DL-6, DL-7, DL-8, AC-54 |
| Satanı kendisi olmayan distribütör yayımlayamaz; bağı bitmiş alt distribütör ananın portalına girmez; portal öncesi veri koşulları | CT teknik kararı | §4.2, §4.6, §7, AC-53 |
| Eşleşme onu taşıyan yayımlı listeyle yaşar; yanlış olanı bizim ekip gerekçeyle kaldırır; taslağın kapanması son adımdır; yanıtların sırası | CT teknik kararı | §4.2, §4.3, AC-5, AC-9, AC-10, AC-51 |
| S-E: distribütör yayımlayınca bizim ekibe e-posta gider | sahip, 2026-12-25 («tamam») | §4.8, AC-31, AC-32 |
| S-A: distribütör ekranı için mockup yaptırılır | sahip, 2026-12-25 («evet yaptırayım mockup briefini ver») | §11, DL-6 |
| Distribütör kural, maliyet ve başka fiyat görmez; kapsam yalnız belirteçten | CT teknik kararı | §4.6, AC-1, AC-2, AC-7 |
| §4.3'ün öteki denetimleri (tekrar satır, KDV, tarih, satıcı, satır sayısı) | CT teknik kararı | §4.3, AC-10 |
| S-I: hatalı listeyi bizden tek kişi, nedenini yazarak geri alır | sahip, 2026-12-25 («tamam») | §4.5, AC-12, AC-13 |
| S-I ek: distribütör kendi listesini nedenini yazarak geri alabilir | sahip, 2026-12-25 («tamam») | §4.5, AC-13 |
| S-O: biz geri alınca distribütöre e-posta gider | sahip, 2026-12-25 («tamam») | §4.8, AC-43 |
| S-N: yayım e-postası ayardaki tek adrese; boşsa son listeyi girene ve onaylayana | sahip, 2026-12-25 («tamam») | §4.8, AC-32 |
| S-Q: şablonda ürün kodu ve adı hazır, fiyat sütunu boş | sahip, 2026-12-25 («tamam») | §4.9, AC-36 |
| S-R: distribütör para birimini kendisi seçer; hazır değer son listeden, yoksa ülkeden; farklıysa yayımda sorulur; bir listede tek birim | sahip, 2026-12-25 («neden seçilebilir olsun para birimi», ardından dört maddelik özete «tamamdır») | §4.3.1, AC-38, AC-45, AC-46 |
| Onaysız istekte 409, onayın taslak sürümüne ve birime bağlılığı, hazır değer yoksa da onay, etkin küme ve 503 | CT teknik kararı | §4.3.1 |
| S-T: sapma eşiği ayardır | sahip, 2026-12-25 («bunu da ayara eklesek onlar belirlese uyarının ne zaman çıkacağını») | §4.3.3, AC-39…AC-42, AC-44 |
| S-T ek: eşiği her distribütör kendi portalından belirler; varsayılan 50, 5–100 | sahip, 2026-12-25 («tamam»); bizim ekibin yalnız görmesi CT yorumu | §4.3.3 |
| Düşüşte sınır `min(T, 50)` | CT teknik kararı | §4.3.2, AC-37 |
| S-K: çok sapan fiyat durdurmaz; uyarı ve "Doğru, devam et" onayı ister | sahip, 2026-12-25 («tamam») | §4.3.2, AC-37 |
| S-H: ilk listeyi kimin girdiği fark etmez | sahip, 2026-12-25 («sıra farketmez»); "distribütör de girebilir, bizimki şart değil" CT yorumu. Şirketin en az bir liste ya da kural kaydının bulunması ayrı bir ön koşuldur (§7) ve bu söze engel değildir | §4.3.1 |
| Ayrı paket; ayrı taslak kaydı; ya hepsi ya hiçbiri; geçmiş tarihe yayım yok | CT teknik kararı | §0, §4.1, §4.3 |

### Bulgu → nerede kapandı

**Tur 4 (9738f6c0) — 9 bulgu, revizyon 9:**

| Bulgu | Nerede |
|---|---|
| F-1 onarım onay bilgisini kaybediyordu | §4.2 "Yineleme", "Listeden sonra kopma", §13, AC-9 |
| F-2 değişiklik kaydı yinelenebiliyordu; bildirimin içeriği | §4.2, §4.3.1 tanımı, §5, AC-9, AC-31 |
| F-3 geri dönüşte hedef dilim ve durum değerleri | §4.10; MOD-0156-FU04 §4.5; AC-52 |
| F-4 ekranda düzenlenen satırın kod alanları | §4.9, §12, AC-51; MOD-0156-FU04 §4.6.1 |
| F-5 satanın kendisi süzgece giriyor muydu | §4.6, AC-53 |
| F-6 ana distribütör bağı bitmişin listesini görüyordu | §4.6, §4.7, §13, AC-25, AC-53 |
| F-7 silinmiş bağı okuyan yöntem kapsamda değildi | künye, §4.6, §5 |
| F-8 kapsam dışı depoya iki yanıt; denetleme ve kapanış | §4.2, §4.3, §12, §13, AC-10 |
| F-9 DL-7'de kod denetimi ve yazımı ölçülmüyordu | §4.7, §12, AC-25, AC-26 |

**Tur 3 (43552d13) — 10 bulgu, revizyon 8:**

| Bulgu | Nerede |
|---|---|
| F-1 listeden sonra kopan yayım | §4.2 "Listeden sonra kopma", §12, §13, AC-5, AC-9 |
| F-2 yarım kalan, geri alınan ve yanlış eşleşme | §4.2, §4.5, §7, §13, AC-51; kural ve kaldırma ucu MOD-0156-FU04 §4.6.1 |
| F-3 bağı bitmiş alt distribütör ananın kapsamında | §4.6 "Portal kapsamındaki depo", §12, §13, AC-53 |
| F-4 geri dönüşte eksik alanlar | §4.10 tablosu, §5, AC-52 (DL-3 dahil) |
| F-5 kırmızı vermeyen sabotajlar | S-36, S-47, S-52, AC-36, AC-52 |
| F-6 belirteçsiz yerde "son geçerli liste" | §4.3.1 tanımı, §4.8, §13, AC-31 |
| F-7 aynı denetime iki yanıt | §4.3 "Yanıtın sırası", §12, AC-10 |
| F-8 tek belirteç sınıfı ölçülmüyordu | §5, §7.1, §10, AC-54; DL-8 listede |
| F-9 ajan girişinin paketi | §7.1, Kararlar: paketi henüz yok |
| F-10 mockup ile alan listesi | §4.6 (kendi kodu), §11 (I ekranı MOD-0360) |

**Tur 2 (4f530666) — 14 bulgu, revizyon 7:**

| Bulgu | Nerede |
|---|---|
| F-1 devirde para birimi sızıyordu | tek "son geçerli liste" tanımı, §4.3.1, §13, AC-37, AC-38 |
| F-2 kendisi satan olmayan distribütör | §4.2, §7 ön koşulu, §12, AC-53 |
| F-3 kod eşleşmesinin sırası ve çakışması | §4.2, §4.3, §4.7, §12, §21, AC-51 |
| F-4 S-AA pakette yoktu | künye, §7.1, Kararlar, S-B satırı |
| F-5 geri dönüş yoktu | §4.10, AC-52 |
| F-6 `seller-list` açılış koşulu | DL-4 satırı, Handoff; MOD-0168-FU02 §7 ve karar kaydıyla aynı |
| F-7 kuralda şirket kodu yok | §4.2, AC-50 |
| F-8 DL-8 klasörü | §5 |
| F-9 bozulan tablo | §12 |
| F-10 sorulmamış "teyit bekliyor" satırları | Kararlar: CT teknik kararı |
| F-11 ilk liste istisnası | §4.2, §7: her şirket için kayıt ön koşulu |
| F-12 indeks eskisinin gününü gösteriyordu | indekste `DistributorAccountId`, §4.2, §13, AC-6 |
| F-13 hazır para birimi sırası; istemcinin dilimi | MOD-0156-FU04 §4.2 ile aynı sıra; istemci DL-2'de |
| F-14 sabotaj boşlukları | S-13, S-43, S-47, S-49, AC-43 |

**Tur 1 (108c7de1) — 22 bulgu, revizyon 5:**

| Bulgu | Nerede |
|---|---|
| F-1 anahtarlar role kendiliğinden gidebilir | bildirim DL-5'e taşındı, Auth kaydından sonra; ölçüm ve gerekçe §7; AC-20 |
| F-2 DL-1 beklemesiz değildi | liste, yayım, geri alma ve depo ayakları DL-2'de; AC-2, AC-4, AC-5, AC-7, AC-15; dilim tablosu |
| F-3 depo devrinde sızma | `DistributorAccountId`, §4.6, §13, AC-2, AC-15 |
| F-4 şirket adının kaynağı | CRM'in kendi kaydı, §4.2, AC-50; MDM izni istenmedi |
| F-5 bayat kalem | kilit ve kalem eşitleme, §4.2, AC-9 |
| F-6 ayrıştırıcıda para birimi yok, sınır 10.000 | §4.9, §5 DL-3, §19, AC-14 |
| F-7 dosya güvenliği | §4.9, AC-48 |
| F-8 düşüş uyarmıyordu | `min(T, 50)`, §4.3.2, AC-37; brief H ve D |
| F-9 merkezi kayıtta distribütör alanı yok | AC-16 nesne ve yapanla sınırlı; distribütör CRM değişiklik kaydında |
| F-10 liste sorguları, uç ve alan listesi | §4.6 DTO tablosu, §10, §14.1; DL-2, AC-2, AC-7 |
| F-11 iki yol aynı güne yayımlayabilir | indeks satıcılı bütün yayımlı listelerde (MOD-0156-FU04 DL-1), §4.2, AC-6 |
| F-12 geç "hesap yok" yanıtı | §4.7 "Yeniden denetim", §13, AC-25 |
| F-13 dilimde ölçülemeyen AC | DL-3 artık DL-2'yi bekler (AC-14); bilgi e-postası ayağı AC-31'e, AC-28 DL-8'e geçti |
| F-14 Repo Scope | §5 dilim dilim, tam yollarla |
| F-15 iç uç geniş, kiracı sözleşmesi eksik | §4.4, AC-47 |
| F-16 sınırsız arama | 100 kod, 30 sn, §4.4, AC-49; hız sınırı DL-5 ön koşulu |
| F-17 sorulmamış öneriler | K-DF-4, K-DF-8, S-U, S-T ek ve S-L ek sahip yanıtıyla kapandı |
| F-18 boş fiyat ve deponun ilk listesi | §4.3.2, AC-37 |
| F-19 sabotaj boşlukları | S-12, S-35, S-43, S-44 yeni koşular |
| F-20 kiracı bağlamı başlıktan | §8, AC-1 |
| F-21 aktör türleri | §7 |
| F-22 MDM çağrı sözleşmesi | §4.4, AC-22 |

**Revizyon 2, 3 ve 4:**

| Bulgu | Nerede |
|---|---|
| Bizim kabulümüz ve onayımız zorunluydu | §4.2; kabul ve geri gönderme komutları, iç gelen kutusu çıktı |
| Denetim bizim kullanıcının belirtecine dayanıyordu; o adım kalktı | §4.4, DL-2, AC-8, AC-22 |
| 10.000 satır sınırı kodla aramanın 2.000 sınırını aşıyordu | §8 |
| Sıfır fiyat mevcut denetimden geçiyor | §4.3, AC-10 |
| Yayımlı hatalı listeyi durduran komut yok | §4.5, AC-12, AC-13 |
| Rev. 3: bizim ekibin girdiği listede distribütörün sözü yoktu | §4.7, DL-7, AC-24…AC-30, AC-34, AC-35 |
| Rev. 3: CRM distribütörün hesabı olup olmadığını bilmiyor | §7.1, AC-25, S-P |
| Rev. 3: "yetkiyi taşıyanlar" sorgusu yok; e-posta alıcısı seçilemiyordu | §4.8, AC-32, S-N |
| Rev. 3: para birimi denetimi hiç listesi olmayan satıcıyı kilitliyordu | §4.3.1, AC-38: seçim serbest |
| Rev. 3: sapan fiyat yalnız ekranda görünüyordu, sunucu bilmiyordu | §4.3.2, AC-37 |
| Rev. 4: eşik kodda sabitti | §4.3.3, AC-39…AC-42 |
| Rev. 4: doğrulama tablosu nedeni yalnız bizim ekipte zorunlu yazıyordu | §4.5, §12, AC-13 |
| Rev. 4: merkezi kayıt eski / yeni değeri taşıyamıyor | §4.3.3: değer CRM değişiklik kaydında |
| Rev. 4: distribütörün belirteciyle para birimi kümesi okunamıyor | §4.4, DL-9, AC-47 |

### Açık sorular

| No | Soru | Kime | Öneri | Bekleyen |
|---|---|---|---|---|
| S-B | Distribütör hesabı, girişi ve bağı hangi MOD-0360 paketinde ve kimde? Tedarikçi, müşteri ve yapay zekâ ajanı girişleriyle ortak tasarım (S-AA) nasıl kurulur; aktör türü ve belirteç alan adları ne olur? | Ali | giriş, e-posta kodu ve hesap bağı ortak; her portalın yetkisi ayrı | DL-5, DL-6; DL-7'nin hesap sorgusu ve DL-8'in distribütör alıcıları; DL-1'in bilinen riski (§7.1) |
| S-C | Bağ kaldırılınca belirtecin kalan ömrü kadar **yayım** yapılabilmesi kabul mü? Anlık kesmek için CRM'in Auth'a servis kimliğiyle sorması gerekir | Ali | kabul: ömür kısa, liste geri alınabilir | DL-5 |
| S-D | Distribütör hangi adresten girer, internete ne zaman açılır, hangi kabuk? | sahip + Ali | ayrı portal adresi; önce kapalı ağda deneme | DL-6 |
| S-J | CRM için `Diten.CRM` × `TRUSTED_MDM_REFERENCE_CONSUMER` servis kimliği verilir mi? MDM izin satırı MDM sahibinindir | Ali (Auth); MDM sahibi | evet, MOD-0033-FU05 deseniyle, yalnız ürün okuma | DL-5 |
| S-P | Auth, distribütörün etkin hesaplarını CRM'e iç uçtan bildirir mi (§7.1)? | Ali | evet, MOD-0360 paketinin içinde | DL-7'nin açılması |

S-A, S-E, S-H, S-I, S-I ek, S-K, S-L, S-L ek, S-M, S-N, S-O, S-Q, S-R, S-T, S-T ek, S-U, S-V, S-W (K-DF-4), S-X, S-Z, S-AA ek ve K-DF-8 sahip yanıtıyla kapandı (yukarıda). Önceki sürümün S-F (kaç iç kişi) ve S-G (ekibimiz fiyatı düzeltsin mi) soruları sahip kararıyla düştü; numaraları yeniden kullanılmaz.

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- MOD-0156-FU04 bu paketi beklemez; `seller` değerini yayım adımı yazar. Bizim ekip `seller` kaynaklı listeden yeni sürüm açarsa sürüm
  `own-team` olur (MOD-0156-FU04 AC-25), iki kişilik onaydan ve §4.7'den geçer.
- **Distribütörün kendi listesinde onayın yerine ne geçti:** otomatik denetim, dar yayım kapısı, merkezi kayıt, geri alma. Kalan risk: denetimden geçen, sapma uyarısı
  çıkarmayan ya da uyarıya rağmen onaylanan yanlış fiyat,
  geri alınana dek siparişe girer. Bunu yayım e-postası (§4.8) erken gösterir.
- E-posta göndermenin ayrı kuyruğu yoktur: `SendQuietlyAsync` deseni (`PreOrderNotifications.cs:159-169`) kullanılır. Hatırlatma dışındaki
  kayıp e-posta yeniden gönderilmez.
- Servis belirteci istemcisi için örnek MDM'dedir (`AuthTrustedSourceAuditServiceIdentityProvider.cs:14-18`); ortak kitaplıkta yoktur.
- Dış aktör kapısı tek yerdedir (kimlik doğrulamadan sonra, uçtan önce); CRM'e sonradan eklenen her uç kendiliğinden kapalıdır.
- `IActorContext.ActorName` kullanıcı kimliğidir (`HttpActorContext.cs:32`); `PublishedBy` distribütör hesabını gösterir.
- Distribütör dosyası var olan ayrıştırıcının genişletilmiş hâliyle (`IPriceListFileParser`, §4.9) okunur; eşleştirme adımı kullanılmaz, çünkü çağıranın belirteciyle MDM'e gider.
- Mimari kapı: dış ya da temsilciye dönen yanıtta kampanya ve strateji adı yok.

## 20. Follow-up Items

- Bağ değişikliğini anında denetleme (S-C). · MDM'de kodla toplu arama gelince satır ve bilinmeyen kod sınırını artırma. ·
  Aynı dosya sınırlarını bizim ekibin içe aktarmasına da verme (MOD-0156). ·
  Distribütörün stok bildirimi — ayrı istek.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. On bir **yeni** komut vardır (DL-1…DL-3'te yedi, DL-7'de dört); defterdeki sayı ve AUD-001 kapısı ilgili dilimde güncellenir. Merkezi kayda
değişen alan adı yazma yolu (PR 578) CRM'de kurulu değil (`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreateDistributorPriceSubmissionCommand` | Create | DistributorPriceSubmission | b | künye | — |
| `UpdateDistributorPriceSubmissionCommand` | Update | DistributorPriceSubmission | b | künye, satır sayısı | — |
| `UploadDistributorPriceSubmissionFileCommand` | Update | DistributorPriceSubmission | b | dosya özeti, satır sayısı | — |
| `DiscardDistributorPriceSubmissionCommand` | Delete | DistributorPriceSubmission | b | durum | — |
| `PublishDistributorPriceSubmissionCommand` | Create | PriceList | b | kaynak taslak, sahip, `entryOrigin`, durum, sapma onayı (satır sayısı), kullanılan eşik, para birimi onayı, distribütör, yeni kaydedilen ürün kodu eşleşmesi sayısı | — |
| `UpdateDistributorPriceSettingsCommand` | Update | DistributorPriceSettings | b | uyarı eşiği (eski → yeni, CRM değişiklik kaydında) | — |
| `WithdrawSellerPriceListCommand` | Update | PriceList | b | durum, neden | — |
| `ApproveSellerPriceListCommand` | Update | PriceList | b | durum, distribütör kararı | — |
| `RejectSellerPriceListCommand` | Update | PriceList | b | durum, distribütör kararı, gerekçe | — |
| `RecallSellerPriceListCommand` | Update | PriceList | b | durum, gerekçe | — |
| `ResolveSellerApprovalCheckCommand` (zamanlayıcı; sistem aktörü) | Update | PriceList | b | durum | — |

Ön sipariş ayarının mevcut yazma komutu bir alan daha taşır; değişiklik kaydına adres değil yalnız "var / yok" yazılır. Hatırlatma sayacı
teknik alandır. Zamanlayıcıdan gelen komutta CRM denetim kapsamının sistem aktörünü yazdığı ölçülmedi; DL-7 testle gösterir.

Merkezi kayıtta distribütör için alan yoktur (`CentralAuditOutboxRecord.cs:17-44`; CRM şirketi de boş yazar, `CrmCentralAuditScope.cs:33-34`):
orada nesne ve yapan bulunur, distribütör CRM'in değişiklik kaydına (`PricingChangeLog`) yazılır.

Listeden sonra kopan yayımın (§4.2) merkezi satırı yoktur: ilk istek başarılı bitmez, onaran istek 409 alır. Yayım CRM değişiklik kaydında, listede ve bildirimde
izlenir; onarım ayrıca günlüğe yazılır. Bilinen sınırdır.

Kayıt başarılı komuttan sonra CRM'in `central_audit_outbox` kutusuna yazılır ve oradan iletilir. Fiyat değerleri merkezi kayda yazılmaz.

## 22. Page Help (UXH-001)

| Sayfa kodu | Adımlar | Dilim |
|---|---|---|
| `COMMERCIALPRICING` (mevcut) | distribütörün girdiği liste onaysız yayımlanır; nasıl geri alınır ve ne olur; distribütör onayı bekleyen liste ne demektir | DL-4; DL-7 |
| `DISTPRICEPORTAL` (yeni) | nasıl girilir; Excel ve şablon; denetleme ve sapan fiyat; yayım hemen geçerlidir; geri alma; onayınızı bekleyen liste; para birimi seçimi; uyarı eşiği ayarı | DL-6 |

Metinler 7 dilde. Tur gerekiyor mu: mevcut ekranda yok; distribütör ekranında mockup'la birlikte karar verilir.

## Mobil notu

Mobil sözleşme değişmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Taslak kaydı ve uçları, dış aktör kapısı; distribütör yalnız kendisi için (AC-1…AC-5, AC-7, AC-16, AC-54; liste ve depo ayakları DL-2'de) | Entity Fields, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Denetim, para birimi seçimi, uyarı eşiği ayarı, onaysız yayım, listeleri görme ve kopyalama, depo listesi, servis kimliği istemcisi, distribütörün geri alması (AC-2, AC-4…AC-13, AC-15, AC-16, AC-22, AC-23, AC-37…AC-41, AC-45, AC-49, AC-50, AC-52, AC-53) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Distribütörün Excel dosyası, şablon, dışa aktarma ve distribütör kodu (AC-14, AC-16, AC-36, AC-46, AC-48, AC-51, AC-52) | Validation Rules, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Mevcut fiyat ekranında kaynak süzgeci ve bizim ekibin geri alması; **`seller-list` ayarının açılmasının ön koşulu** (AC-13, AC-17, AC-42) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Dışa açma: Gateway izni, denetim aktör türü, Auth kaydından sonra izin bildirimi, canlı servis kimliği (AC-18…AC-20) | Dependencies, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | Distribütör ekranı ve "onayınızı bekleyen liste", para birimi seçimi ve uyarı eşiği alanı (AC-21, AC-35, AC-44); **mockup gelene kadar bekler** | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | Bizim ekibin girdiği listede distribütörün onayı: durum, etkin hesap sorgusu, karar uçları, hatırlatma zamanı, iç ekran (AC-16, AC-24…AC-27, AC-29, AC-30, AC-34, AC-51, AC-52) | Entity Fields, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-8 | E-postalar: Platform olayları ve şablonları, CRM gönderimi, bildirim adresi ayarı (AC-28, AC-31…AC-33, AC-43, AC-52) | Repo Scope, Dependencies, Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-9 | Platform: para birimi kümesi için iç okuma ucu; CRM istemcisi DL-2'dedir (AC-47) | Repo Scope, Dependencies, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | hiçbir şey; bilinen risk S-B (§7.1) | orta (~18 dosya, ~1.150 satır) | ~1,75 saat |
| DL-2 | DL-1; MOD-0156-FU04 DL-1 ve DL-2. Kod Ali'yi ve DL-9'u **beklemez**: servis kimliği ya da para birimi ucu yokken 503 döner, sözleşmeler yazılıdır | büyük (~36 dosya, ~3.050 satır) | ~4,75 saat |
| DL-3 | DL-2 (satır denetimi, görülebilen listeler); MOD-0156-FU04 DL-3 (distribütör kodu) | orta (~16 dosya, ~1.100 satır) | ~2 saat |
| DL-4 | DL-2; MOD-0156-FU04 DL-4 | küçük (~14 dosya, çoğu resx) | ~45 dk |
| DL-5 | DL-2, DL-9; MOD-0156-FU04 DL-3 canlıda (eşleşme kaldırma); veri: alt distribütör bağları ve her şirket için bir liste ya da kural (§7); **Ali:** MOD-0360 paketi (S-B, S-C), MOD-0033 paketi (S-J), MOD-0360-FU01 DL-3; anahtarların `ExplicitGrantOnlyPermissions` kaydı (bildirimden önce); **MDM:** MOD-0290-FU08 DL-1 ve izin satırı; Gateway hız sınırı (FU-A), Gateway ve XMC-001 izinleri | orta; başka modüllerde | tahmin edilmedi |
| DL-6 | DL-3, DL-5, DL-7; **mockup** (brief yazıldı, §11); S-D | orta (~33 dosya, çoğu resx) | ~3 saat |
| DL-7 | DL-2, DL-4; MOD-0156-FU04 DL-1 ve DL-3. Kod Ali'yi beklemez: sorgu kapalıyken bugünkü akış sürer. Açılması: S-P, DL-6, DL-8 | orta (~21 dosya, ~1.400 satır) | ~2,25 saat |
| DL-8 | DL-2, DL-7; MOD-0156-FU04 DL-5, MOD-0168-FU02 DL-6; Platform için XMC-001 izni | orta (~15 dosya, 7 dil metin) | ~1,75 saat |
| DL-9 | Platform için XMC-001 izni | küçük (~3 dosya, ~180 satır) | ~30 dk |

Kod sırası: DL-1, DL-9, DL-2, DL-3, DL-4, DL-7, DL-8, DL-5, DL-6 (numara sıra değildir).

Bu paketin fiyat akışındaki dilimleri MOD-0156-FU04 ile yan yana yürür; ortak sıra: karar kaydı § "Dilim sırası". Süre tahmindir;
derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** S-D (DL-6). Öteki dilimler sahip yanıtı beklemez.
- **`seller-list` ayarı şu dördü tamam olmadan açılmaz:** MOD-0168-FU02 DL-6 canlıda; en az bir yayımlı distribütör listesi var; MOD-0156-FU05 DL-4 canlıda
  (yanlış liste hemen geri alınabilsin, S-Z); mobil sürüm yayımlandı. Seçenek ayrıca
  `Commercial:PreOrders:SellerListSelectionEnabled` sunucu kapısı açılmadan seçilemez (varsayılan kapalı, MOD-0168-FU02 §4.2).
- **Veri (DL-5'ten önce):** §7'deki iki veri koşulunu CT sayar; eksikleri kiracının yöneticisi doldurur.
- **Ali'ye:** S-B (S-AA ortak tasarımıyla), S-C, S-J, S-P, iki anahtarın açık atama kaydı (§7), §4.4 ve §7.1. Hesap paketi olmadan distribütör giremez; servis kimliği olmadan yayımlayamaz.
- **MDM sahibine:** MOD-0290-FU08 izin listesine CRM; AK-10.
- **CT'ye:** CT-APR-02 incelemesi; `integration-agent`
  görevi (§15); XMC-001 izinleri (§6; DL-8 ve DL-9 için Platform dahil).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
