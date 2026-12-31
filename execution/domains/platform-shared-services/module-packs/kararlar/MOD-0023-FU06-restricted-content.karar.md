# MOD-0023-FU06 — karar dosyası (restricted-content)

> Sözleşme: `../MOD-0023-FU06-restricted-content.md`. Bu dosya onaya bağlı değildir; işçi okumaz (MP3).

## 1. Kapsam sözü (kişinin cevabı, G-01, kutuda; aynen)
- Soru 1 (kapsam) S: A — "Motor ve kendi ekranları (Önerilen)": FU06 motorda iki iş (kısıtlı içerik kuralı altı yazım noktasında + merkezi iz + okuma modelinde bayrak; servis adı kilidinin açılması) ve son dilim olarak motorun kendi görev ekranları. Görev Merkezi ve zaman çizelgesi ekranları dışarıda, ayrı istek; Ek-7'nin isteğe bağlı kısmı dışarıda.
- Soru 2: A — "İzin listesi, kimlik ayrı (Önerilen)".
- Soru 3: A — "Yalnız ürün kurar (Önerilen)".
- Soru 4: A — "Bağlansın, üçü önce (Önerilen)".
- İtiraz edilmeyen "kodlamada doğabilecekler" listesinin 9 maddesi pakete karar olarak değil öneri olarak girer.

## 2. Karşılaştırma tablosu (takımın ölçümü; HEAD a39b765e2, çalışma testi yapılmadı)
| Parça | Onay | Kod | Test | Not |
|---|---|---|---|---|
| Ana paket Batch 01–07 | onay kapsamı dışı | var | var | — |
| Ana paket Batch 08 (ön yüz) | — | kısmen var | ölçülmedi | — |
| §17 DL-1 | onaylı (approvals.tsv:31, paket sha256 ec942baa) | var | var (WorkflowRetentionReadMongoTests) | onay satırının girdiği kayıtta yoktu |
| §17 DL-2 | onaylı (tsv:31) | var | var (WorkflowStartRecoveryMongoTests.S17, WorkflowSameKeyHttpMongoTests) | onay kaydında yoktu |
| FU05 DL-1…DL-5 | onaylı (tsv:149, 153) | yok | yok | — |
| Ek-7 kısıtlı içerik | pakette yok | yok | yok | bu paket |
| Ek-7 servis yolunun İK'ya açılması | pakette yok | kilit tek ad Diten.MDM | kilidi sabitleyen testler var | bu paket |

Servis adı kilidi: Platform `TrustedServiceTokenValidationExtensions.cs:18`, `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`; kimlik servisi `ServiceIdentityTokenAudiencePolicy.cs:5, :29`, `DevTrustBootstrapCommand.cs:27`; Platform `appsettings.Development.json` 7 girdi. Kilidi sabitleyen testler: `TrustedServiceTokenValidationTests.cs:328`, `TrustedWorkflowConsumerSecurityTests.cs:491`.
Not: ana paket §17 başlığı rev 3'ü "proposed" diyor, bayat (bu paketin işi değil).

## 3. Yazarın ölçümü (yazım aşaması, salt okunur)
- `HasExactServiceClaims` dört kitlenin (denetim alımı, iş akışı, referans veri, belge deposu) ortak denetimidir ve servis adını `RequiredServiceName` sabitiyle karşılaştırır. İzin listesi yalnız iş akışı kitlesine uygulanmalıdır, bu yüzden AC-3 yazıldı.
- `TrustedWorkflowStartAuthorizationOptionsValidator.IsValid` girdinin servis adını "Diten.MDM"ye eşitliyor. İzin listesi bu doğrulayıcıyı değiştirir.
- Güvenilir sorgular ve iptal, örneği başlatan istemci kimliğine bağlı: `GetTrustedWorkflowStartResultHandler:36`, `GetTrustedWorkflowTerminalDecisionEvidenceHandler:48`, `TrustedWorkflowCancellationCoordinator:328`. AC-5 bunu gerilemeye karşı korur.
- Ürün kataloğu `Seed/workflow-templates/product-identity-templates.json` dosyasıdır ve `--ensure-workflow-templates` komutuyla kurulur (`WorkflowTemplateCatalog`).
- Varlık alanları `Diten.Platform.Domain/Entities/Workflow/*.cs` dosyalarından ve taban `BaseEntity`'den (`CreatedBy`, `UpdatedBy`) okundu. Takımın 5a ölçümüyle birlikte paketin Alanlar tablosunun kaynağıdır.
- Takımın 5b–5g ölçümleri (yazım noktaları, süreç içi çağıranlar, Görev Merkezi anahtarı, motor ekranları, ilişki kimliği, güvenilir iptal gövdesi, ağ geçidi) AC-14…AC-33'ün dayanağıdır. Satır numaraları burada tutulur, sözleşmeye yazılmadı.

## 4. Öneriler (karar değil; kişinin sözüyle 9 madde)
1. Ret kodu `WORKFLOW_RESTRICTED_CONTENT` ve yanıt alanı `workflowCorrelationId` ad önerisidir. Hata mesajları 2 dilde yazılır.
2. Yanıta ilişki kimliğinin eklenmesi sözleşme değişikliğidir. Tüketiciler: Görev Merkezi sağlayıcısı (`WorkflowApprovalWorkItemProvider`) ve MDM.
3. Ham değeri bastırmak için ortak denetim koduna dokunmak gerekirse önce XMC-001 sorulur.
4. Kurtarma ve toplu işlemlerin sistem aktör kodları ve türetilen anahtar biçimleri koddan alınıp "motorun ürettiği değer" listesine yazılır.
5. Yükseltme yönetimi ucu kısıtlı şablon için kural yazmayı reddeder (pakette AC-11).
6. FU05 sonradan kodlanırsa ona "kısıtlı + v2 tanım reddi" ölçütü eklenir. FU05 paketi değişmez; gerekirse FU05'e yeni sürüm açılır. Bu paketin AC-10 ve AC-16'sı FU05 öğelerini bugünden kapatır.
7. `appsettings.Development.json`'daki 7 girdi ve üretim yapılandırmasının sahibi (Platform mı, Ek-6 mı) Ek-6 işinde netleşir.
8. Ana paket §17 başlığı bayat; bu paketin işi değil.
9. Koşullu bölümler: `hassas-veri`, `sozlesme-degisikligi`, `gozlem`, `durum-akisi`, `veri-degisikligi`, `ekran` açıldı. Paket riskli (MP33): ikinci araç denetimi gerekir.

## 5. Yazarın notları
- Künyedeki `name` briften gelmedi. Brif yalnız kimliği ve kısa adı veriyordu. `name` değeri kimlik aracının kabul ettiği addır: `verify_module_id.py . --check-id MOD-0023-FU06 --parent MOD-0023 --name "Workflow restricted content and trusted service path for HR"` → `OK`. Takım değiştirebilir.
- `golden_reference: n/a` yazıldı, ana paketteki değerle aynı. Yeni ekran yok, var olan motor ekranları değişiyor.
- Güvenilir uçlarda kullanıcı izin anahtarı yok; var olan servis belirteci yolu kullanılıyor (ana paket ve FU05 §8.6.5). Yetki kuralına yeni istisna eklenmedi.
- Bölüm 7'de ilk yazımda açık karar yoktu; ön uygunluktan sonra bir karar eklendi (§6). Kodlamada çıkacak ölçümler (ör. `ActorRef` ve `TieBreakExplanation` içeriği) Alanlar tablosundaki kurala uymuyorsa işçi teslim notunda söyler; tabloyu kendisi gevşetmez (MP27).
- Ana paket §17 DL-1 ve DL-2'nin onay satırları, kodun girdiği kayıtta yoktu (karşılaştırma tablosu). Bu paket o dilimlere yeni yetki vermez.

## 6. Ön uygunluk (paket @ e3887693b) ve tek düzeltme (MP32)
Sonuç: 2 engel. Paket yalnız engeller için değişti.

- **Engel 1** (madde 1; künye `business_process`, §3 Bağlar süreç satırının "Girmeyen" hücresi). Süreçteki 11 adımdan 8'i ve motor dışı senaryolar pakette geçmiyordu.
  - Düzeltme: Bağlar'ın süreç satırındaki "Girmeyen" hücresine şunlar yazıldı:
    - CK-01, CK-02, CK-03, CK-04, CK-07, CK-08, CK-10, CK-19 → MOD-0251 (CK-07'de kişi kaydı MOD-0288);
    - CK-05, CK-06, CK-25'in motor dışı kısmı → MOD-0251;
    - senaryolar 1–7, 9–20 → MOD-0251;
    - sürüm 1'de ayrılmış anahtarlar (CK-09, CK-11–CK-18, CK-20–CK-24, CK-26, CK-27): bu sürümde adım değil.
  - Adım tablosundaki 11 adım yazar tarafından sayıldı: CK-01…CK-08, CK-10, CK-19, CK-25.
  - Künyedeki `business_process` adım listesi değişmedi: künye yalnız kapsanan adımları anar, kapsanmayanlar MP19 gereği "Girmeyen"dedir.
- **Engel 2** (madde 2; §4 İşlemler'de "Genel iptal" satırı, CK-06). Süreçte bulunmayan bir rol vardı; kısıtlı görevin metinsiz genel iptalle kapanmasına izin veriliyordu.
  - Düzeltme: satır `teknik` oldu, rol "genel iptal izni olan kullanıcı (süreçte rolü yok)" yazıldı.
  - AC-21'den genel iptal çıkarıldı. Metin kuralı genel iptal için ayrı bir teknik ölçütle korundu: AC-34, DL-5.
  - Metinsiz genel iptalin kapatıp kapatmayacağı yazarın tahmini olmasın diye bölüm 7'ye 1. karar olarak girdi: sahip karar verir, DL-5'i bekletir. Öneri (a): kısıtlı görevde genel iptal 409 ile reddedilir.
  - Plan Ek-7 genel iptali reddetmiyor; yalnız metni kapatıyor. Süreç B ve CK-25 ise onay işinin yalnız geri çekmeyle kapandığını söylüyor. Fark bu yüzden karar olarak yazıldı.

### Denetçinin notları (aynen; paket bunlar için değişmedi)
- N1. Senaryo 7 ve 10'un motor yanı ölçütsüz değil ama adı geçmiyor. Senaryo 7'deki "motor geçmişinde yalnız neden kodu" AC-21, AC-22 ve AC-29'da fiilen var; senaryo 10'daki devir AC-25'te. Bu iki senaryo Bağlar'ın "Giren" hücresinde de "Girmeyen" hücresinde de yok.
- N2. AC-27 zorunlu bir ölçüt: merkezi izde ham değer bulunmayacak. K-gozlem ise "ortak denetim kodu değişirse önce XMC-001" diyor. Ortak kod gerekirse DL-5 sahibi ve onayı yazılı olmayan bir bağımlılıkla kalır.
- N3. Bazı koşullu bölüm satırları, o bölümü listelemeyen dilime bağlanmış; o dilimin işçisi satırı okumaz: K-hassas-veri "Sır yönetimi" satırı → DL-1; K-hassas-veri "Sunucu tarafı denetim" satırı → DL-4; K-sozlesme-degisikligi "Öneri" satırı → DL-4; K-sozlesme-degisikligi "Tüketiciler" satırı → DL-5.
- N4. Açılan bölümlerde bazı "En az" soruları cevapsız: K-gozlem: metrik ve iz. K-durum-akisi: yeniden deneme sınırı; işlem (transaction) gerekip gerekmediği ve tekli Mongo'da ne olacağı. K-veri-degisikligi: temizlik ve saklama süresi. K-ekran: altın referans, data_mode, sayfa yardımı ve tur, menü anahtarı, yetkisiz durum. K-sozlesme-degisikligi: eski sürümün kaldırılma tarihi (cevap "gerekmez" ile örtülü).
- N5. Devir satırı İK onaylayıcısına platform.workflow.tasks.delegate anahtarını veriyor. Sürecin Roller bölümü bu rolü motorun yalnız onaylama ve geri çevirme izinleriyle tanımlıyor; devir ise K26'da ve senaryo 10'da geçiyor. Bu bir çelişki değil, kapsam farkı.
- N6. Bölüm 7'deki karar 1'in sonucu süreç sonucunu etkiliyor. Bu yüzden karar verilince ortaya çıkacak ölçüt (seçenek a'daki 409 ya da b'deki yol) `teknik` değil, bir adım taşımalı (CK-25 ya da CK-06). Aksi hâlde ölçüt MP35'e göre süreç kısmına girmez ve karşı tarafın onayına gitmez (MP17). DL-6, DL-5'e bağlı olduğu için o da bu kararı dolaylı olarak bekliyor.

### Bölüm 7, karar 1 — verildi
- Kişinin cevabı (G-01, kutuda): "Hayır, yalnız geri çekme (Önerilen)" = seçenek (a). Kısıtlı görevde genel iptal 409 ile reddedilir; görev yalnız güvenilir iptalle (geri çekme, CK-25) kapanır.
- Pakete işlenen değişiklik:
  - §7'deki açık soru kapandı.
  - §4 İşlemler'deki genel iptal satırı "ret" oldu. Satır `teknik` kaldı: genel iptal işlemi süreçte bir adım değil, rolü de süreçte yok (engel 2).
  - AC-34 yeniden yazıldı: metinli ya da metinsiz her genel iptal 409 alır, görev ve örnek değişmez.
  - AC-34 artık `adım: CK-25` taşıyor (N6) ve DL-5'in süreç adımı sütununa CK-25 eklendi. CK-06'yı seçmedim, çünkü süreçte CK-06 yalnız onay ve gerekçeli geri çevirmedir, iptal içermez.
- Sonuç: ön uygunluk ikinci bakışı (@ fdbd1af73) engel bulmadı. Bu kararla DL-5 ve ona bağlı DL-6'yı bekleten karar kalmadı.

## 7. İkinci araç incelemesi (paket @ c21393f5e; G-01 taşıdı ve cevabı AT sohbetine yapıştırdı, 2026-12-10)

Sonuç: 2 engel, 3 not, 2 tamam. Tur bütçesi: bir inceleme, bir düzeltme; yeni tur kişinin sözüyle.

### Cevap (aynen; dosya bağlantıları depo içi yola indirildi)
- engel · §4 Alanlar, AC-26/27, DL-5 · Bu hâliyle onaylanmamalı: başarılı kararın merkezi izi kullanıcı e-postasını ve görünen adını otomatik ekliyor; bunlar kısmen maskelenerek saklanıyor. Pakette bu alanların hiç yazılmaması ve başarı/ret testleri açık değil; “maskeleme yok” şartı sağlanmıyor (`services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditService.cs:137`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditOutboxPayload.cs:62`).
- engel · §4 `EvidenceRef`, AC-19/20, DL-4/5 · Paket alanı boş zorunlu kılıyor; güvenilir iptal ise tekrar doğrulama parmak izini buraya yazıp başarı yanıtında karşılaştırıyor. Alan boşaltılırsa iptal yazıldıktan sonra 409 dönebilir; korunursa alan sözleşmesi bozulur. Parmak izinin güvenli saklama yeri ve tekrar testi karara bağlanmalı (`services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/TrustedWorkflowCancellationCoordinator.cs:288`).
- not · §4 `Comment`, AC-21/29, DL-5 · Ara onay sonraki görev, atama ve ikinci geçiş kaydı oluşturuyor; ikinci kayda motor kendisi `next_step:…` yorumu yazıyor. Alan tablosu bunu yasaklıyor fakat çok adımlı akış testi açık değil; yalnız istek yorumunu reddetmek yeterli olmaz (`services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTaskTransitionSupport.cs:319`).
- not · §2 kapsam dışı, AC-2, DL-1 · Auth bugün iş akışı belirtecini yalnız `Diten.MDM` için üretiyor. Platform izin listesine İK eklemek tek başına çalışan yol sağlamaz; MOD-0018 teslimi gerçek belirteçle uçtan uca kabulün bağımlılığı olmalı. Bu durum yetkisiz erişim açmıyor, izinli İK erişimini engelliyor (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs:27`).
- not · §6 DL-2 → DL-4 → DL-5 · Kısıtlı şablon kurulumu DL-2’de, başlatma ve karar korumaları sonraki dilimlerde. Dilimler ayrı devreye alınacaksa katalog/izin listesi aktivasyonunu DL-5 tamamlanmasına bağlayan kapı eksik; ara sürüm korumasız şablon çalıştırabilir.
- tamam · AC-1/3/5, DL-1 · Servis adı kontrolünün yanında mevcut başlatma politikası istemci–servis–kitle–nesne türü–şablon eşleşmesini denetliyor; bu korunursa yalnız servis adını listeye almak başka istemciye başlatma yetkisi vermez (`services/Diten.Platform/src/Diten.Platform.API/Security/ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:32`).
- tamam · İnceleme sınırı · Tek salt-okunur inceleme yapıldı; dal, `c21393f5e` HEAD ve temiz çalışma ağacı değişmedi. Bulgular kod okumasına dayanıyor; çalışma zamanı testi koşulmadı.

### Takımın doğrulaması (kod @ c21393f5e, salt okunur)
- Engel 1: kod doğru okunmuş — merkezi iz her denetlenen komutta yapan kullanıcının e-postasını ve görünen adını maskeli yazıyor (`AuditService.cs:137-138`, `AuditOutboxPayload.cs:62-63`). İtiraz (kısmi): süreç K8'in koruduğu veri işe girenin kişisel verisi ve gerekçedir; yapan kullanıcının maskeli kimliği platformun ortak denetim kuralıdır. Ancak paketin "Maskeleme: yok" satırı ve AC-27 bu ayrımı yazmıyor ve başarı yolunu kapsamıyor; engel paket metni için geçerli.
- Engel 2: geçerli — paketin alan tablosu `EvidenceRef` için "boş" diyor; güvenilir iptal parmak izini bu alana yazıp tekrarda karşılaştırıyor (`TrustedWorkflowCancellationCoordinator.cs:182, :288`).
- Notlar paket için değişiklik doğurmaz (MP32); burada aynen durur.

### Düzeltme (yazar; paket yalnız iki engel için değişti, kişinin kararları değişmedi)
- **Engel 1** (merkezi izde maskeleme ve başarı yolu):
  - K-hassas-veri "Maskeleme" satırı iki şeyi ayırıyor:
    - Yapan kullanıcının kimliği merkezi izde platformun ortak kuralıyla, maskeli yazılır; bu paket bunu değiştirmez.
    - İşe giren kişinin verisi, yorum, kanıt ve çağıranın ilişki değeri hiçbir kayda yazılmaz, maskeli olarak da yazılmaz.
  - Satır AC-27 ve DL-5'e bağlandı.
  - AC-27 başarı ve ret yolunu birlikte kapsıyor. Merkezi iz kaydının Metadata, BeforeState ve AfterState alanlarında yorum, kanıt, imza kimliği, ham değer ve `ClientCorrelation` bulunmaz. Sabotaj testi başarı ve ret yolunda ayrı yazılır.
  - Yazarın ölçümü: Metadata, BeforeState ve AfterState iş akışı komutlarının kendi denetim üst verisinden gelir; ortak koda dokunmadan yazılabilir. `ClientCorrelation` anahtarını ise ortak denetim kapısı ekliyor (`AuditService.cs:86-89`, aynı mantık `CanonicalTransactionalAuditOutboxWriter.cs:145-148`).
  - K-gozlem öneri satırı bu ölçümle yeniden yazıldı. O parça ortak koda dokunmadan kapanmazsa işçi durur ve önce XMC-001 sorulur.
  - Ayrıca: kaydın kendi ilişki alanı `AuditCorrelation.Resolve` ile istek ilişkisinden geliyor. Gelen değer GUID ise aynen kullanılıyor (`AuditCorrelation.cs`). Bu alan da ortak koddadır; pakete ölçüt olarak yazılmadı (engel bunu istemedi). Aynı XMC-001 sorusunun konusudur; takım karar versin.
- **Engel 2** (`EvidenceRef`):
  - Alan tablosu kodla uyumlu yazıldı: güvenilir iptalin geçiş kaydında yalnız motorun türettiği tekrar parmak izi bulunur; öteki eylemlerde alan boştur; çağırandan gelen kanıt başvurusu reddedilir. Satır DL-4'e bağlandı.
  - Parmak izinin girdisinde serbest metin yok, çünkü kısıtlı türde yorum reddedilir (AC-19).
  - Saklama yeri değişmedi (`TrustedWorkflowCancellationCoordinator.cs:182, :288`). Bu yüzden §17 DL-2 tekrar sözleşmesi etkilenmez.
  - Yeni AC-35 (adım CK-25, DL-4, entegrasyon): kısıtlı örnekte aynı anahtar ve aynı gövdeyle güvenilir iptal tekrarı ilk başarılı yanıtın aynısını alır (409 değil). İkinci geçiş kaydı yazılmaz. Parmak izi karşılaştırması kaldırılırsa test kırmızı olur. DL-4'ün ölçütleri: 14–20, 35.
- Notlar pakette değişiklik doğurmadı.

## 8. Sürüm 2 (2026-12-25; yazar kaydı, onay değildir)

**Neden.** Sürüm 1 (`697a2af03b19…`) gönderenin kendi izniyle başlatmayı (A-17) taşımıyordu ve devredilmiş işte başlatma sonucunu yanlış varsayıyordu.

**Dayanak.** Yeni sürüm taslağı (`o1-fu06-new-version-draft.md`, `288e90cffbb2…`), MOD-0251 sürüm 8 (`200ee8f06161…`), MOD-0280-FU02 sürüm 16 (`3f9a22750ac0…`), ana dal kodu `b321fb4b6`. Kod yalnız okundu; derleme ve test yok.

**Verilmiş sahip sözleri** (iş yeri defteri): A-17 ve A-2 (2026-12-24); Ö-1b, iki belgenin bu dala alınması (2026-12-25, yerel).

**Verilmemiş olanlar.** Ö-1c FU06 numarası; bu sürümün «onayla»sı (risk YÜKSEK: sahip ve ikinci onaylayan); paketin bölüm 7'sindeki 3–7. kararlar; başka modüle yazma izinleri (MOD-0021, MOD-0024, MOD-0033, şablon kataloğu ve ayar).

**Taslaktan sapmalar**

| Konu | Taslak | Pakette | Neden |
|---|---|---|---|
| Devir ve bilgi isteme yapan | İK onaylayıcısı | ilgili iznini taşıyan aday | MOD-0251 sürüm 8 bu rolü yalnız onay ve geri çevirme izniyle tanımlar |
| Karar kanıtı | ölçüt yok | AC-47 | sürüm 8 kararı arka planda buradan okur |
| Süreç içi akış | genel "değişmez" sözü | AC-48 | sürüm 16 bu davranışlara dayanır |
| Yarım başlatma | kurtarma kapatınca 404 | iş varsayılan kapalı; karar 4 | `PlatformRecurringJobRegistrar.cs:214-229` |
| Çağıranın ilişki değeri | açık nokta | karar 5 | değeri ortak denetim kapısı ekler; iş akışı dosyalarından kapanmaz |
| Denetlenen olaylar | değişmez | 14 komutun hepsi, üç eski borç adıyla | AUD-001 |
| `shell` | `platform` | `tenant` | `platform` geçerli değer değil; iki ekran `_LayoutTenantShell` kullanır |
| DL-6 dili | 2 dil | karar 7 | ekran kaynakları 7 dildedir |
| AC-4 | DL-1 | iki ayrı izin hâli DL-7'de ölçülür | alan DL-1'de yoktur |

## 9. Sürüm 3 (2026-12-25; yazar kaydı, onay değildir)

**Neden.** Sürüm 2 bağımsız incelemede UYGUN DEĞİL çıktı (1 engel, 5 orta, 4 düşük). Kayıt: `docs/records/reviews/MOD-0023-FU06/2026-12-25-53d64dcd.md`. Her bulgu kodda yeniden okundu (`b321fb4b6`); derleme ve test yok.

**Numara (Ö-1c).** Sahip numaranın gizli içerikte kalmasını 2026-12-25'te kabul etti (iş yeri defteri, "Sahip kararları" 57). 8. bölümdeki "verilmemiş" kaydı o andaki durumdur. İptal kuralının yeni numarasını ön sipariş ekibi ayırır. Kayıt defteri satırı ayrı değişikliktir.

| Bulgu | Koddaki durum | Pakette |
|---|---|---|
| F-01 | doğru | "Merkezi izde ham değer" kuralı, beş komut kapsamda, AC-27 yeniden yazıldı. Ek ölçüm: `AuditBehavior` üst veriyi işleyiciden önce alır (`:47`) ama sözlüğü sonra kopyalar (`:225`); bu yüzden ortak kod değişmeden kapanır |
| F-02 | doğru | (b) yolunun dosya listesi düzeltildi; işlemli yazıcı listeden çıktı |
| F-03 | doğru | "kapatılamaz" kalktı; dört yol, bedelleri, öneri (a) |
| F-04 | doğru | karar 4'ün etkisi ve süre sınırı. Ek ölçüm: iş 10 dakikada bir koşar; üst sınır "süre + 10 < HCM süresi" |
| F-05 | doğru | AC-48 genel yolda donmuş formül ve eski kayıtla yineleme ister |
| F-06 | doğru | dört tahmin eklendi; toplam 16,5–27, işe giriş onayı için 15,5–25 |
| F-07 | doğru | AC-47 iki hâli ayırır (409 ve 404) |
| F-08 | doğru | AC-26 tamamlanma olayını da ölçer |
| F-09 | doğru, üçü de bugünkü davranış | AC-48'e adıyla eklendi |
| F-10 | doğru | AC-32 dili karar 7'ye bağlar; cevap yeni sürüm gerektirmez |

**İncelemede istenmeyen değişiklikler.** AC-48 ayrı dilime (DL-8) alındı: yalnız testtir, 10 Ocak için gerekmez. AC-26 daraltıldı: merkezi iz kaydının kendi ilişki alanı isteğin kimliği olarak kalır, okunur metin taşıyamaz. Bulunamayan görevin ret kaydı artık ham neden kodunu taşımaz; bugünkü izden tek fark budur.
