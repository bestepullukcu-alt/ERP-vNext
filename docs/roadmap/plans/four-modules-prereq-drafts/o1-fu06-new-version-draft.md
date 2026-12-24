# Ö-1: MOD-0023-FU06 yeni sürüm metni (gizli içerik)

> **TASLAK, onay değil.** Paket değildir; dal açma, dosya taşıma, kod, kimlik ya da dağıtım izni vermez. Hazırlık tarihi: 2026-12-25.
> Kaynak yalnız okundu: `lane/mod-0023-restricted-content` @ `e604ddb08`. Ana dal: `origin/main` @ `b321fb4b6`. Derleme ve test koşulmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.
> İkinci sürüm: bağımsız incelemenin K-1…K-5 bulguları işlendi (`docs/records/reviews/four-modules/2026-12-25-critical-pack-drafts-review.md`); kapanış bölüm 11'dedir.

## Kısa cevap

- Yeni sürüm = eski paket + aşağıdaki **14 cümle değişikliği** ve **beş ek metin** (11 yeni ölçüt dahil). Eski paketin tamamı buraya kopyalanmadı; değişmeyen satırlar eskisi gibi kalır.
- Üç ekleme var: gönderenin kendi izni (**A-17**), **100 aday** sınırı ve devredilmiş işte **başlatma sonucu** (H-2).
- **Yeni bulgu:** H-2 motorda da küçük bir düzeltme ister. Onaylayıcı işi devredince motor başlatma sonucu sorusuna hep 409 veriyor; İK taslağı kilitlenir.
- **Saat:** 12,5–20 (önceki 12–19 + bu düzeltme 0,5–1). Üst yarıya yakın beklenmeli.
- **Sıra değişmez:** Ö-1b sözü gelmeden dal açılmaz, belge alınmaz. «onayla» gelmeden 39 kod dosyası alınmaz.

**Örnek.** Mehmet, Ayşe'nin işe girişini reddederken gerekçe yazar. O gerekçe bütün modüllerin ortak onay geçmişine düşmemeli. Göndermek için de İK uzmanına "her onayı başlatabilir" izni verilmemeli.

## 1. Kaynak ve sıra

| Belge | sha256 | Durum |
|---|---|---|
| `execution/domains/platform-shared-services/module-packs/MOD-0023-FU06-restricted-content.md` | `697a2af03b19f062dfcf2230b210084a76bfea7bb83adba6824911999b2dceff`, 228 satır | Ana dalda yok. Onay **satırı** hiçbir depoda görülmedi; yalnız bir commit notu onaydan söz ediyor (`7ed4bdd80`) |
| `…/module-packs/kararlar/MOD-0023-FU06-restricted-content.karar.md` | alınırken yazılır | Ana dalda `kararlar/` klasörü yok. Onay aracı bu yolu paket saymaz (yol kuralı ölçüldü) |

1. «Ö-1c» (numara) ve «Ö-1b» (iki belge) sözleri. 2. Bugünkü ana daldan yeni dal; **yalnız iki belge**, tek commit, mesajda kaynak. 3. Bu metindeki değişiklikler, ayrı commit. 4. Kayıt defterine FU06 satırı.
5. Bağımsız inceleme (risk YÜKSEK, ikinci araç denetimi). 6. «onayla». 7. Ancak bundan sonra 39 kod dosyası.

## 2. Bugünkü ana dala göre fark (25 Aralık'ta yeniden ölçüldü)

| Soru | Sonuç |
|---|---|
| Ana dal kıpırdadı mı | Hayır: `b321fb4b6` (yerel bilgiye göre; ağdan yenilenmedi) |
| Taşınacak dosya | 41: 9 yeni, 32 değişen. **2 belge + 39 kod ve test** (24 Platform üretim, 14 Platform test, 1 MDM test) |
| 32 değişen dosya ana dalda farklı mı | Hayır, 32/32 birebir aynı; metin çakışması yok |
| Dal birleştirilebilir mi | Hayır. Ortak ata `93cd3489c`; birleştirme 116 ilgisiz commit getirir. Dosyalar taşınır |
| Taşınan bölüm | DL-1, DL-2, DL-3. DL-4 ve DL-5 yazılmamış |

**Çakışma.** Tek gerçek çakışma `TrustedServiceTokenValidationExtensions.cs`: ana dala girmemiş beş dal (`chore/ct/wms-ct-01` ve dört `feature/sce/…`) aynı denetimi değiştiriyor. Sonra giren elle birleştirir ve FU06 AC-1, AC-3 yeniden koşar.
MOD-0023-FU05 (onaylı, kodu yok) aynı motor dosyalarına yazar; Ö-1 sürerken başlamaz. Tam dal listesi: `o1-transfer-list.md`.

## 3. Pakete girecek değişiklikler: eski ve yeni

Satır numaraları kaynak paketindir (`697a2af03b19…`). "Eski" sütunundaki söz o satırda aynen vardır.

| # | Satır | Eski | Yeni |
|---|---|---|---|
| 1 | 16 | `branch: lane/mod-0023-restricted-content` | `branch: feature/pss/mod-0023-fu06-restricted-content` [öneri] |
| 2 | 18 | `target: TBD` | `target: 2026-12-30` |
| 3 | 33 | `Kapsam: Motorda iki iş yapılır.` | `Kapsam: Motorda üç iş yapılır.` |
| 4 | 34 | `Güvenilir iş akışı belirtecinde sabit servis adı yerine yapılandırmadaki izin listesi kullanılır.` | Aynı cümle. Ardından yeni madde: `İzin listesi girdisi, gönderen kullanıcıda aranacak izni de söyleyebilir (RequiredPermission; bölüm 4, "Güvenilir başlatmada istenen izin").` |
| 5 | 41 | `→ MOD-0018 sahibine ayrı istek.` | `→ MOD-0033 sahibine ayrı istek (servis–alıcı çiftleri). Onaylayıcı soruları MOD-0018'dedir.` |
| 6 | 42 | `İK'nın izin listesi girdisi ve servis kimliği → plan Ek-6 (MOD-0251, sıra 2).` | `İK'nın izin listesi girdisi (RequiredPermission değeri dahil) ve servis kimliği → MOD-0251 DL-4, ayrı izinle. Bu paket yalnız alanı ve kuralı getirir.` |
| 7 | 60 | `iş akışı kitlesinde servis adı kaynağı; öteki üç kitle "Diten.MDM" kilidinde kalır` | Aynı satır. Ardından yeni satır: `\| TrustedWorkflowStartAuthorization girdisinde RequiredPermission \| sağlayıcı \| isteğe bağlı; başlatmada kullanıcıda aranacak izin \| DL-7 \|` |
| 8 | 92 | `yalnız KK (`position:` yok)` | `yalnız KK (position: yok); güvenilir başlatmada 1–100 benzersiz aday` |
| 9 | 99 | `(var olan yol; kullanıcı izni yok)` | `(var olan yol). start ucunda ayrıca gönderen kullanıcının izni aranır: bugün platform.workflow.instances.start; öteki dört uçta kullanıcı izni aranmaz` |
| 10 | 105 | `servis belirteci + izin listesi girdisi (Ek-6)` | `servis belirteci + X-Delegated-Authorization + izin listesi girdisi; kullanıcıda girdinin RequiredPermission izni, girdi boşsa platform.workflow.instances.start` |
| 11 | 128 | `İzin listesi girdisinin servis adı boş, joker ya da kontrol karakteri taşıdığında ya da girdi yinelendiğinde` | `İzin listesi girdisinin servis adı boş, joker ya da kontrol karakteri taşıdığında, girdi yinelendiğinde ya da aynı eşleşme iki ayrı RequiredPermission ile yazıldığında` |
| 12 | 172 | `Karşı taraf beklenirken başlayabilecek dilimler: DL-1, DL-2, DL-3.` | `DL-1…DL-3 taşınır, yeniden yazılmaz. Karşı taraf beklenirken DL-7, DL-4 ve DL-5 başlayabilir.` |
| 13 | 195 | `gerekmez: izin listesinde MDM girdileri aynen kalır` | `gerekmez: izin listesinde MDM girdileri aynen kalır; RequiredPermission yazılmayan girdi bugünkü gibi çalışır` |
| 14 | 220 | `bayrak kapatılamaz; denetim ve geçiş kayıtları değişmez` | `bayrak kapatılamaz; denetim ve geçiş kayıtları değişmez; kısıtlı şablon kurulduktan sonra kod geri alınmaz (bölüm "Geri alma")` |

**Neden 5. değişiklik:** çift tablosunun sahibi MOD-0033'tür. **Neden 9. değişiklik:** eski cümle koda uymuyor; başlatmada kullanıcı izni bugün de aranıyor (`TrustedWorkflowConsumerRequestExecutor.cs:294-299`).
**AC-15 (satır 139) değişmez:** o ölçüt **alan adıyla** 400 ister; 100 sınırını aşan istek ise kodda alan adı olmadan genel `WORKFLOW_TRUSTED_START_INVALID` alır. Sınırı AC-43 tek başına ölçer.

## 4. Pakete eklenecek yeni metin

### 4.1 Künyeden hemen sonra

~~~~markdown
> Sürüm 2. Sürüm 1 deneme deposunda yazıldı (`697a2af03b19…`) ve ana dala hiç girmedi. Eklenenler: A-17 (DL-7), 100 aday sınırı (AC-43), devredilmiş işte başlatma sonucu (AC-44…AC-46).
> `ready-for-dev` incelemeye hazır demektir. Bu sürümün sha256'sını taşıyan onay satırı olmadan DL-1…DL-3 kodu taşınmaz, DL-4, DL-5 ve DL-7 yazılmaz.
> `pack_standard: short-v1` ana dalın kural dosyasında tanımlı değildir; "Bölüm eşlemesi" bu farkı kapatır.
~~~~

### 4.2 Bölüm 4'ün sonuna

~~~~markdown
Güvenilir başlatmada istenen izin (A-17)

`TrustedWorkflowStartAuthorization` girdisi isteğe bağlı `RequiredPermission` taşır. Boşsa gönderen kullanıcıda bugünkü gibi `platform.workflow.instances.start` aranır. Doluysa **onun yerine** yalnız yazılan izin aranır.

1. İstemcinin hiçbir girdisinde alan dolu değilse bugünkü denetim bugünkü yerinde, istek gövdesi okunmadan yapılır. MDM için sıra ve yanıtlar değişmez.
2. İstemcinin dolu girdisi varsa denetim, gövde okunup **tam eşleşen** girdi bulunduktan sonra yapılır. Eşleşme bugünkü alanlara bakar: istemci, servis adı, kitle, nesne türü, şablon. O istemcinin alanı boş girdisi eşleşirse yine `platform.workflow.instances.start` aranır.
3. Eşleşen girdi yoksa 403 `WORKFLOW_TRUSTED_START_FORBIDDEN`; izin yoksa 403 `WORKFLOW_DELEGATED_USER_FORBIDDEN`. İkisinde de kayıt oluşmaz.
4. Alan yalnız kısıtlı şablonda geçerlidir. Şablon okununca, kayıt oluşmadan önce denetlenir; dolu girdi kısıtlı olmayan şablona giderse 403 `WORKFLOW_TRUSTED_START_FORBIDDEN`.
5. İzin adının **herhangi bir yerinde** boşluk, joker ya da kontrol karakteri varsa ya da ad 200 karakteri aşarsa servis açılmaz (`WORKFLOW_TRUSTED_START_AUTHORIZATION_CONFIGURATION_INVALID`). Var olan `IsExact` yalnız baştaki ve sondaki boşluğu yakalar; içteki boşluk için **ayrı denetim** yazılır, `IsExact` öteki alanlar için değişmez. Adın katalogda bulunup bulunmadığı açılışta denetlenmez; yanlış ad herkese 403 verir.
6. Bu izin genel başlatma ucunda hiçbir şey açmaz. `start-result`, `cancel-preflight` ve `terminal-decision-evidence` kullanıcı izni aramaz. `cancel` izni değil, kişinin **başlatan** olmasını arar.
7. İzin belirteçten okunur: izni alınan kullanıcının eski belirteci süresi dolana dek geçer.

Aday sınırı

Güvenilir başlatma 1–100 benzersiz aday kabul eder. 101. aday, yinelenen aday ya da boş liste 400 `WORKFLOW_TRUSTED_START_INVALID` alır; yanıt alan adı taşımaz; liste **kesilmez**, hiçbir şey yazılmaz. Sınırı aşan isteği başlatmamak ve kullanıcıya söylemek çağıran modülün işidir.

Başlatma sonucu ve belirsiz yanıt (H-2)

1. Başlatmanın 400, 401 ya da 403 yanıtı yalnız "bu çağrı bir şey başlatmadı" demektir. Aynı anahtarla önceki bir çağrının iş açıp açmadığını söylemez. Bunu yalnız `start-result` söyler.
   **Yinelemede gelen 409 da "iş açılmadı" demek değildir;** `start-result` sorulur. İş açılmış, sonra devredilmiş, karara bağlanmış ya da kapanmışsa ya da şablonun yeni sürümü yayımlanmışsa aynı anahtarla `start` 409 döner. Bu yanıt değişmez.
2. `start-result` yanıtları:

   | Hâl | Yanıt |
   |---|---|
   | Başlamış iş; sonradan onaylanmış, geri çevrilmiş ya da iptal edilmiş olsa da | 200 ve işin durumu |
   | Hiç başlamamış | 404 |
   | Yarım kalmış başlatma | 409 `WORKFLOW_START_NOT_COMPLETED`; kurtarma kapatınca 404 |
   | Yarım kalmış, yinelemede **"onaylayacak kimse yok" diye kapatılmış** başlatma | 409 `WORKFLOW_START_NOT_COMPLETED`, **kalıcı**; 404'e dönmez, beklemek sonuç vermez |

   Son hâlde aynı anahtarla `start`, şablon sürümü ve izin değişmedikçe 400 `WORKFLOW_NO_ELIGIBLE_APPROVER` verir (yeni şablon sürümünde 409, izin alınmışsa 403); çağıran süresiz beklemez, bu retle ya da kendi süresiyle çıkar. Aynı ret **ilk** çağrıda gelirse hiçbir kayıt yazılmamıştır ve `start-result` 404 verir.
3. Kısıtlı işin görevi **devredilmişse** de yanıt 200'dür. Yalnız "görevin bugünkü atama kaydı ilk atama kaydıdır" eşitliği gevşer. İlk kayıt, başlatma günlüğü, gönderen, istemci ve nesne denetimlerinin hepsi kalır. Bugünkü kayıt ilk kayıt değilse şunların **hepsi** aranır:
   - kayıt vardır ve aynı kiracının, işin ve görevindir;
   - `ResolverSource` değeri tam olarak `delegate_request`'tir;
   - aynı iş ve görevde, bu kaydın kimliğini üreten `Delegate` günlük satırı vardır (kimlik; kiracı, görev, eylem ve o satırın yineleme anahtarından türer).

   Biri eksikse 409 `WORKFLOW_START_RECOVERY_CONFLICT`.
4. Yanıttaki atama kaydı kimliği **her zaman ilk kaydın** kimliğidir; iş, görev ve günlük kimlikleri de ilk yanıttakilerdir. Devralan kişi yanıtta görünmez.
5. Kısıtlı olmayan şablonda 3. madde uygulanmaz; bugünkü yanıt değişmez. Şablonun kısıtlı olup olmadığı okunamıyorsa 200 **verilmez**: şablon kaydı yoksa 409 `WORKFLOW_START_RECOVERY_CONFLICT`, okuma hatasında 5xx.
6. Gönderme izni sonradan alınmış kullanıcı, başlattığı açık işi güvenilir iptalle kapatabilir.
~~~~

### 4.3 Bölüm 5'in sonuna (yeni ölçütler)

~~~~markdown
- [ ] AC-36 (zorunlu) — Kullanıcı yalnız girdideki izni taşıdığında (İK için `mod0251.employee.submit`) kısıtlı iş güvenilir yoldan başlar; o izin yeni belirteçte yoksa 403 `WORKFLOW_DELEGATED_USER_FORBIDDEN` döner ve örnek, görev, atama, geçiş kaydı yazılmaz. Sabotaj: dolu alan yok sayılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-37 (zorunlu) — Aynı kullanıcı genel başlatma ucunda 403 alır. Sabotaj: genel ucun izin denetimi kaldırılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-38 (zorunlu) — Yalnız `platform.workflow.instances.start` taşıyan kullanıcı dolu girdili işi başlatamaz (403). Sabotaj: iki izinden biri yeterli sayılır · adım: CK-05 · dilim: DL-7 · test: entegrasyon
- [ ] AC-39 (zorunlu) — Alanı boş girdilerde var olan MDM testleri değişmeden yeşildir; izinsiz kullanıcı bozuk gövdeyle de 403 alır, 400 değil. Sabotaj: denetim bütün istemciler için gövdeden sonraya alınır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-40 (zorunlu) — Dolu girdinin izni yalnız o girdiye geçerlidir: istemcinin başka nesne türü ya da şablonla isteği `WORKFLOW_TRUSTED_START_FORBIDDEN` alır. Sabotaj: istemcinin herhangi bir girdisine bakılır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-41 (zorunlu) — Dolu girdi kısıtlı olmayan şablona giderse 403 döner ve kayıt oluşmaz. Sabotaj: şablon denetimi kaldırılır · adım: teknik · dilim: DL-7 · test: entegrasyon
- [ ] AC-42 (zorunlu) — Boş metin, başta, sonda ya da **içte** boşluk (`mod0251.employee submit`), joker, kontrol karakteri ya da 200 karakterden uzun izin adıyla servis açılmaz. Sabotaj: denetim atlanır; ayrıca içteki boşluk denetimi tek başına silinip yalnız `IsExact` bırakılır · adım: teknik · dilim: DL-7 · test: birim
- [ ] AC-43 (zorunlu) — 100 adaylı kısıtlı başlatma geçer ve 100'ü de atama kaydındadır; 101 aday 400 alır ve kayıt yazılmaz. Sabotaj: liste 100'de kesilir · adım: CK-05 · dilim: DL-4 · test: entegrasyon
- [ ] AC-44 (zorunlu) — Kısıtlı görev devredildiğinde; devredilip onaylandığında; devredilip güvenilir iptalle kapatıldığında `start-result` 200 döner, iş, görev ve **ilk atama kaydı** kimliği ilk yanıttakiyle aynıdır, durum günceldir. Devirden sonra yinelenen `start` 409 verir, `start-result` 200 döner. Atama kaydı bulunmayan, başka işe ait olan, `ResolverSource` değeri `delegate_request` olmayan ya da devir günlüğü bulunmayan görev 409 alır; şablon kaydı okunamazsa da 200 dönmez. Kısıtlı olmayan şablonda yanıt değişmez. Sabotaj, ayrı ayrı: eski eşitlik geri konur; denetim tümden kaldırılır; `ResolverSource` denetimi silinir; günlük denetimi silinir; yanıta bugünkü kaydın kimliği yazılır · adım: CK-05, CK-06 · dilim: DL-5 · test: entegrasyon
- [ ] AC-45 (zorunlu) — İş açıkken kullanıcının izni alınır: aynı anahtarla başlatma 403, `start-result` 200, ardından aynı kullanıcının güvenilir iptali 200 döner ve iş kapanır. Sabotaj: iptalde `RequiredPermission` aranır · adım: CK-25 · dilim: DL-7 · test: entegrasyon
- [ ] AC-46 (zorunlu) — Kısıtlı işte yarım kalmış başlatma `start-result`'ta 409 `WORKFLOW_START_NOT_COMPLETED` döner; kurtarma kapattıktan sonra hiç görülmemiş anahtarla aynı 404'ü verir. Yinelemede "onaylayacak kimse yok" diye kapatılan başlatma, kurtarma taramasından sonra da 409 `WORKFLOW_START_NOT_COMPLETED` kalır; aynı ret ilk çağrıda gelirse `start-result` 404'tür. Sabotaj: kapatılmış kayıt 200 döner; ayrıca kapatma nedeni ayrımı kaldırılır · adım: CK-05 · dilim: DL-4 · test: entegrasyon
~~~~

### 4.4 Bölüm 6'nın tablosu yerine

~~~~markdown
| dilim | ad | kapsadığı bölümler | süreç adımı | ölçütler | bağımlı | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|---|---|---|
| DL-1 | Güvenilir yol izin listesi (taşınır) | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | 1–6 | bağımsız | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-2 | Kısıtlı şablon ve alan kuralı (taşınır) | Sözleşme, Acceptance Criteria, K-veri-degisikligi. Veri değişikliği, K-hassas-veri. Hassas veri | teknik | 7–12 | DL-1'den bağımsız | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-3 | Okuma modelinde bayrak (taşınır) | Sözleşme, Acceptance Criteria, K-sozlesme-degisikligi. Sözleşme değişikliği | teknik | 13 | DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-7 | Başlatmada istenen izin (A-17) | Sözleşme, Acceptance Criteria | CK-05, CK-25 | 36–42, 45 | DL-1, DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-4 | Başlatma, güvenilir iptal, kurtarma | Sözleşme, Acceptance Criteria, K-gozlem. Gözlemlenebilirlik, K-durum-akisi. Durum değiştiren akış | CK-05, CK-25 | 14–20, 35, 43, 46 | DL-1, DL-2 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-5 | Görev eylemleri, yükseltme, merkezi iz, devredilmiş işte başlatma sonucu | Sözleşme, Acceptance Criteria, K-hassas-veri. Hassas veri, K-gozlem. Gözlemlenebilirlik | CK-05, CK-06, CK-25 | 21–30, 34, 44 | DL-4 | otomatik test | plan kimliği yok | hr-mvp-1 Ek-7 |
| DL-6 | Motorun görev ekranları | Acceptance Criteria, K-ekran. Ekran | CK-06 | 31–33 | DL-3, DL-5 | otomatik test ve görünüm | plan kimliği yok | hr-mvp-1 Ek-7 |

Kısıtlı bir şablon DL-4, DL-5 ve DL-7 kabul edilmeden hiçbir ortamda kullanıma açılmaz: işaret görünür ama motor metni hâlâ kabul eder.
~~~~

### 4.5 Paketin sonuna

~~~~markdown
## Repo Scope

DL-1…DL-3, taşınan 39 dosya (`ce376a66f..e604ddb08` farkı, tek commit, başka değişiklik yok):

- Platform üretim, 24: `services/Diten.Platform/src/` altında
  - `Diten.Platform.API/Security/`: `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs`, `TrustedServiceTokenValidationExtensions.cs`, `TrustedWorkflowConsumerRequestExecutor.cs`
  - `Diten.Platform.Application/Features/Workflow/`: `WorkflowModels.cs`, `WorkflowRestrictedContentReads.cs`
  - aynı klasörde `Commands/`: `CreateWorkflowDefinitionCommand.cs`, `PublishWorkflowDefinitionCommand.cs`, `WorkflowCatalogWrite.cs`
  - `Handlers/CommandHandlers/`: `CreateSlaEscalationRuleHandler.cs`, `CreateWorkflowDefinitionHandler.cs`, `PublishWorkflowDefinitionHandler.cs`
  - `Handlers/QueryHandlers/`: `GetMyWorkflowTasksHandler.cs`, `GetWorkflowInstanceByIdHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs`, `GetWorkflowInstanceListHandler.cs`, `GetWorkflowInstancesByObjectsHandler.cs`, `GetWorkflowTaskListHandler.cs`
  - `Operations/`: `EnsureWorkflowTemplatesCommandLine.cs`, `WorkflowTemplateCatalog.cs`; `Validators/`: `RestrictedWorkflowDefinitionRules.cs`
  - `Diten.Platform.Domain/`: `Entities/Workflow/WorkflowTemplate.cs`, `Entities/Workflow/WorkflowTemplateVersion.cs`, `Repositories/IWorkflowRepositories.cs`; `Diten.Platform.Infrastructure/Persistence/Repositories/WorkflowRepositories.cs`
- Platform test, 14: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/` altında
  - `Security/`: `TrustedServiceTokenValidationTests.cs`, `TrustedWorkflowConsumerSecurityTests.cs`, `TrustedWorkflowStartAuthorizationPolicyTests.cs`
  - `Workflow/`: `GetMyWorkflowTasksHandlerTests.cs`, `RestrictedContentDefinitionRulesTests.cs`, `RestrictedContentFieldsArchitectureTests.cs`, `RestrictedContentReadModelHttpMongoTests.cs`, `RestrictedContentTemplateMongoTests.cs`,
    `TrustedWorkflowCancellationMongoTests.cs`, `WorkflowCandidateDecisionMongoTests.cs`, `WorkflowCrossServiceTests.cs`, `WorkflowInstanceStartTests.cs`, `WorkflowRetentionReadMongoTests.cs`, `WorkflowStartRecoveryMongoTests.cs`
- MDM test, 1: `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Workflow/PlatformProductIdentityWorkflowClientTests.cs`

DL-7: `Diten.Platform.API/Configuration/TrustedWorkflowStartAuthorizationOptions.cs`, `Security/ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs`, `Security/TrustedWorkflowConsumerRequestExecutor.cs`, `Controllers/Internal/InternalTrustedWorkflowConsumerController.cs`;
`Features/Workflow/` altında `Services/ITrustedWorkflowStartAuthorizationPolicy.cs`, `Services/IWorkflowInstanceStartCoordinator.cs`, `Services/WorkflowInstanceStartCoordinator.cs`, `Commands/StartTrustedWorkflowInstanceCommand.cs`, `Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs`;
testler: `Security/` altındaki üç dosya, `Workflow/TrustedWorkflowStartAuthorizationTests.cs`, `Workflow/ItemActivationTrustedStartAuthorizationTests.cs`. `IsAuthorized` imzası ve `TrustedWorkflowStartAuthorizationRequest` kaydı değişmez: kimlik servisinin testleri de onları kullanır.

DL-4 ve DL-5: `Features/Workflow/` altında `Services/WorkflowInstanceStartCoordinator.cs`, `Services/TrustedWorkflowCancellationCoordinator.cs`, `Handlers/CommandHandlers/` içinde:

- DL-4: `StartTrustedWorkflowInstanceHandler.cs`, `StartWorkflowInstanceHandler.cs`, `CancelTrustedWorkflowInstanceHandler.cs`, `CloseAbandonedWorkflowStartHandler.cs`, `SupersedeWorkflowHalfStartHandler.cs`
- DL-5: `ApproveWorkflowTaskHandler.cs`, `RejectWorkflowTaskHandler.cs`, `DelegateWorkflowTaskHandler.cs`, `RequestInfoWorkflowTaskHandler.cs`, `CancelWorkflowTaskHandler.cs`, `RunWorkflowEscalationsHandler.cs`, `WorkflowTaskTransitionSupport.cs`

Ayrıca `Handlers/QueryHandlers/GetTrustedWorkflowStartResultHandler.cs` (yalnız AC-44), `WorkflowModels.cs`; `Diten.Platform.API` altında `Models/Workflow/` içindeki üç dosya (`TrustedWorkflowConsumerRequestParser.cs`, `TrustedWorkflowConsumerRequestModels.cs`, `WorkflowTaskTransitionTransportModels.cs`), `Controllers/Internal/InternalTrustedWorkflowConsumerController.cs`, `Controllers/WorkflowDefinitionsController.cs`; `Workflow/` ve `Security/` testleri (`TrustedWorkflowStartRecoveryMongoTests.cs` dahil).
Bunların dışında bir dosya gerekirse işçi durur ve sorar.

## Protected Paths

Şablon kataloğu (`Seed/workflow-templates/**`) ve her `appsettings*.json` (İK şablonu ve girdisi ayrı izindir); `services/Diten.AuthService/**`, `services/Diten.HcmService/**`, `services/Diten.MdmService/src/**`; ortak denetim kodu (MOD-0021);
Görev Merkezi, Görevler ve Zaman Çizelgesi dosyaları; `gateway/**`; `frontend/**` (DL-6 dışında); `.antigravity/**`; `execution/approvals/**`; `execution/registries/**`.

## Geri alma

1. DL-1…DL-3 tek commit'tir. Hiçbir ortamda kısıtlı şablon **kurulmadıysa** geri alınabilir; şema göçü yoktur, eklenen alanlar okunmaz.
2. DL-7 ayrı commit'tir; İK girdisi ayardan çıkarıldıktan sonra geri alınır. Girdi dururken geri alınırsa alan yok sayılır ve İK uzmanı 403 alır; yetki **artmaz**.
3. Kısıtlı şablon **kurulduktan sonra** eski koda dönülmez: eski kod işareti tanımaz ve metni kabul eder. Önce İK girdisi çıkarılır, açık kısıtlı işler sonuçlandırılır ya da güvenilir iptalle kapatılır; sonra ileri yönde düzeltme yapılır.
4. Geri alma denetim ve geçiş kayıtlarını silmez.

## Bölüm eşlemesi (`module-pack-standard`)

| Standart bölüm | Bu pakette |
|---|---|
| Module Summary; Ownership | 1; 2 ve 3 |
| Owned Objects; Entity Fields; Validation Rules | 4 (Nesneler, Alanlar) |
| Repo Scope; Protected Paths | aynı adla |
| Dependencies | 3; ayrıca MOD-0033 İK iş akışı çifti (uçtan uca kabul için), MOD-0023-FU05 aynı anda yazılmaz |
| Runtime Constraints; Failure Path to Verify | 4, K-hassas-veri, K-durum-akisi; 5 |
| Layout & Shell; Frontend File Contract | K-ekran; yeni ekran yok, DL-6 var olan iki ekranı değiştirir |
| Backend File Convention | Repo Scope; klasör ve adlar bugünkü `Features/Workflow` düzenidir |
| Authorization Convention | 4 (İşlemler, "Güvenilir başlatmada istenen izin") |
| Gateway / API Routing | Gerekmez; yeni uç yok, güvenilir uçlar dışarı açılmaz |
| Acceptance Criteria; Test Expectations | 5; her ölçütte test türü. Eşzamanlılık ve kayıt ölçütleri gerçek Mongo ister |
| Ready-for-dev Checklist | Numara sözü, kayıt satırı, inceleme, bu sürümün onay satırı, taramanın sonucu |
| Implementation Notes; Follow-up | 7 ve K bölümlerindeki öneriler; Ek-7'nin isteğe bağlı kısmı |
| Audited Events | 4 (Denetlenen olaylar) |
| Teslim dilimleri | 6 |
~~~~

## 5. Ölçülenler: 100 aday ve H-2

| Soru | Kodda bulunan | Sonuç |
|---|---|---|
| 100 sınırı var mı | Var: `TrustedWorkflowConsumerRequestParser.cs:68`; 101'de `false`, yürütücü 400 döner (`…RequestExecutor.cs:307-309`), kayıt öncesi | Kod değişmez; kural yazılır, test eklenir. 100/101 sınırını ölçen test **görülmedi** |
| Kısıtlı işte sınır yeter mi | Sınır yalnız güvenilir yolda. Şablon tanımındaki adaylar bu sayıma girmez | İK şablonunda aday listesi boş kalmalı (Ek-6'nın işi) |
| 504 neden belirsiz | Motorun bütün başlatmaya ayırdığı süre 2 saniye (`:230`); kayıt yazılmış olabilir | İK tarafı `start-result` sorar; kural 4.2'ye yazıldı |
| İzinsiz yineleme ne görür | 403, iş açık olsa bile; iş aranmadan önce | Kural 1 ve AC-45 |
| Kapanmış iş | `start-result` yalnız başlatma kanıtına bakar, durumu döndürür: 200 | Kod değişmez |
| **Devredilmiş iş** | Devir `task.AssignmentSnapshotId` değerini yeni kayda çevirir (`WorkflowTaskTransitionSupport.cs:515`); `start-result` ise ilk atamayla **eşitlik** ister (`GetTrustedWorkflowStartResultHandler.cs:85`) | **409.** Kodda değişiklik gerekir (AC-44) |
| Devredilmiş iş iptal edilebilir mi | Ön denetim ve iptal atama kaydına bakmıyor | Kod değişmez |

**Örnek.** Can gönderir, motor 504 verir ama iş açılmıştır. Onaylayıcı Mehmet işi Zeynep'e devreder. Can yeniden göndermek ister; İK servisi eski işi sorar ve hep 409 alır. Kural gereği bekler; taslak açılamaz.
Bugün MDM'de de aynı 409 döner; kısıtlı olmayan davranış değişmesin diye bu pakette düzeltilmez.

**İK tarafında yine gereken:** `UnconfirmedSubmissionNo` izi (Çalışan DL-4). Motor düzeltmesi onun yerine geçmez.
**DL-4 iş metnine not:** "Kimse onaylayamaz" reddi ilk çağrıda hiçbir kayıt bırakmaz (`WorkflowInstanceStartCoordinator.cs:153-165`), bu yüzden sonuç sorusu 404 olur; kapatılmış kayıt ve kalıcı 409 yalnız yarım kalmış başlatmanın yinelenmesinde oluşur (`:313-331`). İş metninin kuralı iki hâlde de doğrudur; yalnız "hep 409 döner" açıklaması eksiktir.
`HCM-EMP-DL4-v0.2` ve sürüm 7, yinelemedeki 409'u zaten belirsiz sayar ve kalıcı 409'a çıkış yazar; davranışları değişmez.

## 6. Test ve sabotaj

Taşımadan sonra: 39/39 dosya kimliği kaynakla aynı; Platform, MDM ve kimlik servisi testleri; sonra FU06'nın 1–13. ölçütleri ana dal tabanında yeniden. Yeni ölçütlerin sabotajı 4.3'te kendi satırındadır.

| Ayrıca bozulan | Kırılması gereken |
|---|---|
| Taşınan dosyalardan biri eski hâline döner | Kimlik karşılaştırması |
| İzin denetimi yalnız yürütücüde kalır, koordinatördeki şablon denetimi silinir | AC-41 (koordinatörün kendi testi) |
| `start-result` düzeltmesi bütün şablonlara açılır | AC-44'ün "kısıtlı olmayanda değişmez" kısmı |
| Şablon okunamadığında "kısıtlı" sayılır | AC-44'ün "200 dönmez" kısmı |

## 7. Saat

| Parça | Saat |
|---|---|
| Taşıma ve yeşil koşu | 2–4 |
| DL-7 (A-17) | 2–3 |
| DL-4 ve DL-5 (100 aday testi dahil) | 8–12 |
| Devredilmiş işte başlatma sonucu (AC-44, yeni) | 0,5–1 |
| **Toplam** | **12,5–20** |

Plan 12–19 yazıyor; fark 0,5–1 saattir ve Ö-1 uzun zincirdedir. Belgeleri alma ve bu metni işleme ayrıca yaklaşık 0,5–1 saat, inceleme beklemesi hariç.

## 8. Sahibe düşen onay

1. **27 Aralık sabahı:** «Ö-1b: evet» ve «Ö-1c: evet» (`owner-permissions-xmc001.md`). Gelmezse yeni sürüm yazılamaz.
2. **29 Aralık sabahı:** yeni sürüme «onayla». Yeni dalda oluşacak dosyanın sha256'sı kartta yazar; bu taslağın sha256'sı **değildir**.
3. "Devredilmiş işte başlatma sonucu düzeltmesi bu sürüme girsin." (öneri: evet) Kural, K-1…K-3 ile kesinleşti. Hayır denirse AC-44 ve 4.2'nin 3.–5. maddeleri çıkar; o zaman İK şablonunda devir de kapatılmalıdır, yoksa taslak kilitlenebilir.

## 9. Doğrulanmayanlar

- Hiçbir şey derlenmedi, test koşulmadı. Devir sonrası 409 **kod okumasıdır**; var olan bir test aynı satırın bozuk kayıtta 409 verdiğini gösteriyor, devirli test görülmedi.
- AC-36, DL-7'de kısıtlı başlatma ister. Okundu: taşınan 39 dosyada başlatma koordinatörü yok ve kısıt işaretini başlatmada denetleyen kod yok; bu yüzden DL-1…DL-3 tabanında kısıtlı şablon güvenilir yoldan başlar. Koşularak doğrulanmadı; başlamazsa AC-36 DL-4'ten sonra ölçülür.
- Deneme dalındaki 16 commit'te kişi adı taranmadı (`o1-transfer-list.md`).
- FU06'nın AC-27'si ortak denetim koduna dokunmadan kapanır mı bilinmiyor; kapanmazsa ayrı izin istenir.
- Süreç belgesi (`hr-mvp-1/process-hire-to-exit`) ana depoda yok; künye ve bölüm 3 ona atıf yapar. MOD-0251 de aynı durumu yazıyor.
- `hr-mvp-1 Ek-7` değeri eski paketin dilim tablosundan taşındı; plan depoda olmadığı için doğrulanmadı.

## 10. Açık sorular

1. Karar kaydı `module-packs/kararlar/` altında mı kalsın? **Öneri:** evet; paket ona göreli yolla bağlı, taşımak yeni fark üretir.
2. DL-7'nin adı A-17 ile karışır mı? Çalışan paketi "A-17" der; **öneri:** dilim adında ikisi de yazsın (yazıldı).
3. DL-6 (motorun kendi ekranları) Ö-1'de değil. O güne dek motor ekranında metin kutusu görünür, motor metni reddeder. **Öneri:** 11 Ocak'tan sonra.

## 11. İnceleme bulgularının kapanışı

Hepsi kaynaktan yeniden okundu; katılınmayan bulgu yok.

| Bulgu | Sonuç | Yer |
|---|---|---|
| K-1 | Kapandı. Devir günlüğü "tercihen" değil **zorunlu** yazıldı: kimlik o satırdan türediği için ek maliyeti küçük, yanlış kaydı kesin ayırır | 4.2 madde 3–5, AC-44 |
| K-2 | Kapandı. Doğrulandı: görevin atama kaydı ve durumu ilk hâliyle karşılaştırılıyor (`WorkflowInstanceStartCoordinator.cs:380-384`, `:457-463`). Yeni şablon sürümü de aynı sonucu verir (`:240-255`) | 4.2 madde 1, AC-44 |
| K-3 | Kapandı, bir daraltmayla: kalıcı 409 yalnız **kapatılmış** yarım başlatmadadır. İlk çağrıdaki aynı ret kayıt yazmaz, 404'tür (`:153-165`) | 4.2 madde 2, AC-46 |
| K-4 | 12 numaralı değişiklik çıktı; AC-15 değişmez | 3 |
| K-5 | Ayrı denetim yazıldı (`ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:86-90` yalnız `Trim` karşılaştırıyor) | 4.2 kural 5, AC-42 |
| Küçükler | AC-37'ye sabotaj, DL-4 ve DL-5'e dosya adları, AC-36'nın tabanı | 4.3, 4.5, 9 |
