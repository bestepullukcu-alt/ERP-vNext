# CT: PVG AuditEvent-v1 ve alan listesi hazırlığı

**Tarih:** 2026-12-08 (Asia/Baku). **Durum:** MOD-0021 incelemesine sunulan belge taslakları; imza, kabul veya kod izni değildir.

Kullanıcı Ali adına iki çıktı istedi: ayrı küçük değer taşıma FU'su için alan bazında liste ve PVG'nin yazacağı `PVG-MOD0230-AuditEvent-v1` taslağı. Sağlık verisi/serbest metin listeye giremez; handler reddi ile ön yetki reddi ayrıdır; DL-5 dondurulmuş, kod/push/PR yok. Son aktarım saklama yılını QPPV'ye verdi; FU03'teki eski QA/ruhsat notu sayısal karar kabul edilmedi, yıl uydurulmadı.

## Kaynak ve üretilen belgeler

FU03 PR #520 başı `9c5ae4953d5a1476b7a10de304038460012f67da`; paket SHA-256 `3dc65ab1a8c86b6f39f5d2d5d06db4f19a919e7ecff00d129c9d31bafca6e9ea`. Son mekanik inceleme `2026-12-08-3dc65ab1.md` UYGUN, iki düşük not açık; çalışma testi yok. AC-39 işleme katılım/DeclareNoChange, AC-40 dağıtım/geri dönüş, AC-41 tekilleştirme ve AC-42 katalog sızıntısı taslağa kabul kanıtı olarak taşındı. F-8'in tasarım düzeltmesi uygulanmış ve test edilmiş sayılmadı. K-15 ön yetki reddi ayrı açık iştir; yeni FU kimliği verilmedi. Kaynak CT HEAD `f19600f40f337ea6e412998900994312cc94394b`, ölçülen main `7af2a36f7764aa2367e3adfc3f9e48c81272266e`; CT main'den sıfır commit gerideydi.

- `docs/roadmap/plans/pvg-mod0230-audit-event-v1-2026-12-08/FIELD-LIST-01.md` — 10184 bayt, SHA-256 `6ce275b9675a24bf5129d46d7d7866ff8b8903bef635a707c0bcc822e4d96c9c`. Değer talebi iki adayla sınırlı: Status ve TriageOutcome; domain kimliği sıfır. Update için tek değişim çifti IntakeCreated → IntakeUpdated. Triage/Route önceki durum değeri istenmez. TriageOutcome RegulatedSafety sınıfı korunur, üç idari simgesel kod iki sahibin incelemesine bağlıdır; klinik kod otomatik izin almaz.
- Aynı klasörde `DRAFT-01.md` — 19849 bayt, SHA-256 `692e49a3dd8e6f1c70b4230e56033f8650e65d41e584ef476752ffa8e0623282`. Beş olay, kimlik/sonuç/UTC/tekrar anlamı ve olay bazında sonlu ad katalogları önerilir. ProductLines üst düzey adı alt alan farkına çevrilmez. Standart olay/kimlik zarfı domain değer listesinden ayrıdır. İş korelasyonunun gerçek merkeze taşınması ve bilinmeyen aktör/sürüm davranışı tüketici önerileri ve kanıt koşullarıdır; bugünkü ortak koda teslim edilmiş sayılmaz.

Konum gerekçesi docs-organization sorusu3'tür: henüz uygulanmamış ve imzalanmamış tüketim önerileri `roadmap/plans` altında. Gerçekleşen bu hazırlık/inceleme kaydı soru2 ile `records/audits` altında. Sözleşmedeki FIELD-LIST göreli bağlantısı aynı klasöre çözülür. AC-33-a alan adı ve sızıntı kanıtını, AC-33-b ise ayrı FU ve onaylanmış iki alan listesini ayıran metin önerisidir. Beş mevcut test beklentisi ile AC-30/CRM/kişi rehberi bağımlılıkları korunur. Kanonik rev23 paket, AC-33 ve Audited Events değiştirilmedi; onaylı kapsam kendiliğinden daraltılmadı. Tüm gerekli parçalar veya yetkili açık kapsam kararı olmadan AC-33 kapanmaz.

## Yazarlık ve CT değerlendirmesi

Alan yazarı `/root/pvg_independent_work_proposal_01`, sözleşme yazarı `/root/pvg_audit_event_v1_contract_author_01`; inceleyen `/root/pvg_fu03_contract_comparison_01`. İstenen profil gpt-6.2-astra/high; fiilen kullanılan model/effort unknown/unmeasured. Yazarlar yalnız repo dışı ayrı dosyalara yazdı; teknik geliştirme yapmadı. Yeni worktree açılmadı.

Root iki taslağı tam okudu; ilk iki orta ve bir düşük bulguyu kaynakla karşılaştırıp benimsedi. Kaynakta Update için Draft durumunun edit kümesinde olmadığı doğrulandı; Status yön listesi buna göre düzeltildi. Beş olayın kapalı alan adı katalogları eklendi, toplu ürün değişikliğinden alt alan türetilmedi. Deployment pin ile kuyruktan tüketici sürümünü okuma iddiası ayrıldı; FU03'te böyle bir sürüm alanı yoktur. Dar son kontrol üç bulgunun kapandığını UYGUN olarak bildirdi; Root son SHA/boyutları ve düzeltmeleri yeniden doğruladı. Bu yalnız MOD-0021'e sunulabilir belge görüşüdür; resmî FU03 paket incelemesi tekrarlanmadı ve reviews.tsv'ye satır yazılmadı.

Bekleyenler: Ali/MOD-0021 tüketim incelemesi ve imza; iki değer için ayrı FU + PVG kapsam kararı; aktör/korelasyonun desteklenen aktarım yolu ve gerçek merkez kanıtı; QPPV saklama yılı; FU03 DL-1…DL-6 kabulü ve doğru tam sürüm için Beste onayının main'e girmesi; ayrıca PVG kod izni ve E5. Dondurulmuş DL-5 DRAFT-03, operasyonel kapı, kuyruk, defter ve önceki kabul durumları değişmez. Kayıtlar yereldir; push/PR veya dış mesaj gönderilmedi. Kod, SDK, test, Mongo/host ve canlı veri koşusu yapılmadı. Bu tur ürün kodu0/belge4; ekranda yeni davranış yok.

## Bağımsız ilk kontrol — tarihsel

Özgün metin SHA-256 `920fb53a07c59689466ff118a6ac048d4e096f3bf0508d100915a936fdf3feb2`. Aşağıdaki kontrol erken adaylara aittir; güncel hüküm son bölümdeki REVIEW-02'dir.

# PVG olay sözleşmesi ve alan listesi · bağımsız belge kontrolü

**KOŞULLU · İncelenebilir taslak, 0 engel, 2 orta, 1 düşük.** MOD-0021'e görüş için gönderilebilir. Aşağıdaki iki izin listesi açıklığa kavuşmadan sözleşme imzaya hazır sayılmaz. FU03 için yeni bir resmî karar verilmedi.

**Girdiler.** 8 Aralık 2026. `fields/FIELD-LIST-01.md` SHA-256 `b9d9cc43927ee1dfbd30ea0a9846cd50340fad4756adda4d2de119f3c4e6996f`. `contract/DRAFT-01.md` SHA-256 `08fe01219db1fdee470f05fa4669651dbd0e5dabc9d3b53a88af2684592e2e39`. PVG kaynağı **P** `f19600f40f337ea6e412998900994312cc94394b`. PR #520 kaynağı **F** `9c5ae4953d5a1476b7a10de304038460012f67da`. FU03 paketi `3dc65ab1a8c86b6f39f5d2d5d06db4f19a919e7ecff00d129c9d31bafca6e9ea`. İnceleyici iki belgeyi yazmadı. İstenen model/effort `gpt-6.2-astra/high`, fiilî değerler `unknown/unmeasured`.

| Önem | Düzeltilmesi gereken nokta | Öneri ve dayanak |
|---|---|---|
| Orta | `FIELD-LIST-01.md:7–12` izin verilen **son** durumları sayıyor, `updated/triaged/routed` için **önceki** durumların kapalı listesini vermiyor. “Kalıcı kayıttan doğrulanır” tek başına hangi değerin audit yüküne girebileceğini belirlemiyor. | PVG olay ve yön başına simgesel kodları saymalı. Update için yalnız `IntakeCreated → IntakeUpdated` gerçek durum değişimidir. Triage ve Route için eski durum workflow kararına bağlıdır. Güvenilir kaynakta doğrulanmayan geçişi karar bekliyor olarak işaretleyin ve o değeri aktarmayın. `PvgIntakeStatus.cs:3–11@P`, `PvgIntakeDraftApplicationService.cs:184–188,312–323,408–419@P`. |
| Orta | `DRAFT-01.md:48,58` olaya göre izinli alan adlarına dayanıyor, ancak dört yazma için sonlu ad tablosu veya değişmez bir katalog kaynağı yok. İki değerlik liste bu soruyu yanıtlamıyor. | PVG, olay başına adları ve koleksiyonların kanonik yollarını öneri olarak vermeli veya eksik eşlemeleri açık imza koşulu yapmalı. Mevcut Update, ürün listesini topluca `ProductLines` diye bildiriyor. Buradan `ProductLines[].ProductRole` ya da başka bir alt alanın gerçekten değiştiği çıkarılamaz. Snapshot, bağlantı kaldırma ve arama adları korunmalı, dinamik anahtar ve indeks dışlanmalı. `PvgIntakeDraftApplicationService.cs:747–770@P`, `MOD-0230-case-intake-triage.md:2532–2536,2669@P`, FU03 `:125,540–545@F`. |
| Düşük | `DRAFT-01.md:41` başlangıç sürümünün sabitlenmesiyle, kuyruktaki kaydın **tüketici sözleşmesi sürümünün** tanınmasını birlikte anlatıyor. İkinci işlem için desteklenen ayırt edici bilgi belirtilmemiş. | Başlangıçta bilinmeyen sürümün reddi öneri olarak kalabilir. Kuyrukta yalnız desteklenen taşıma biçimi için doğrulanabilir davranış yazılmalı. İleride iki PVG sözleşmesi aynı taşıma biçimini kullanırsa ayrım veya birlikte dağıtım kuralı sahip kararı bekler. Yeni JSON alanı veya korunma mekanizması teslim edilmiş sayılmamalı. FU03 `:124–139@F`. |

**Doğrulananlar.** Beş istek türü ve izin üretim yoluyla, olay adları rev23 tablosuyla uyumlu. `LifecycleTransition=16` Triage ve Route için taslak eşlemesidir. ActorType ve sonuç enum değerleri doğru. `TriageOutcome` için yalnız üç simgesel idari sonuç önerilmiş, `RegulatedSafety` korunmuş. Değer listesi kişi/ürün kimliklerini, klinik kodları ve serbest metni dışlıyor. AC-33’ün beş mevcut test adı ve AC-30 bağımlılığı korunmuş. İki alanlık öneri geçerli rev23’ü değiştirmiyor. `PvgIntakeDraftApplicationService.cs:7–11@P`, `PvgIntakeFieldDefinition.cs:22@P`, `PvgTriageOutcome.cs:3–7@P`, `AuditEnums.cs:37–83@P`, `MOD-0230-case-intake-triage.md:2532–2536,2669@P`.

**Açık kararlar doğru sınırlandırılmış.** Geçersiz aktör/kimlikte ret, asıl korelasyonu son kayda kadar koruma ve sabit sürüm tüketici önerileridir. EventId yeniden teslimi ile yeni HTTP iş girişimi ayrılmış. K-1 önce yerel dayanıklı kayıt ister. GetById için bulunamadı/yabancı hedef 404, bugünkü genel Blocked eşlemesi 409’dur. Okuma yazısı düşürüldüğünde isteyene veri, hata içeriğine yüklenmiş nesne gitmemeli. Ön yetki reddi K-15’e kalır. AC-39’un gövde sonunda eksik Enlist’i yakalaması önceden commit edilmiş iş verisini geri alamaz. AC-39…42 tasarım ve kanıt hedefidir. QPPV’nin K-14 sayısal kararına yönelik son kullanıcı aktarımı ile paketteki eski sahiplik notu ayrılmıştır, yıl atanmadı. `PvgCaseIntakeTriageEndpoints.cs:121–146,228–235@P`, `PvgIntakeDraftApplicationService.cs:492–505@P`, FU03 `:499–505,659–662@F`.

**Kaynak yolu anahtarı.** PVG sınıfları `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/`, `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/` ve endpoint için `services/Diten.PvgService/src/Diten.PvgService.Api/` altında. Enum dosyası `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs`. Paketler `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md` ve `execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md`. Güncel inceleme `docs/records/reviews/MOD-0021-FU03/2026-12-08-3dc65ab1.md:3–23@F` son mekanik fark için UYGUN’dur.

**Teslim sınırı.** Alan listesi sözleşme ile aynı klasöre konulmayacaksa taslaktaki bağlantı hedefi `../fields/FIELD-LIST-01.md` olmalı. Delil olarak yalnız sabit dosyalar ve Git nesneleri okundu. Ürün, repo ve yazarlara ait taslaklar değişmedi. Test, E5, ACCEPTED, S5, GO, imza, push, PR veya operasyonel açılış yok.


## Bagimsiz dar son kontrol - guncel

# PVG AuditEvent v1 · iki taslağın dar son kontrolü

**UYGUN · MOD-0021 sahibinin incelemesine sunulabilir.** REVIEW-01’deki iki orta ve bir düşük bulgunun üçü de aşağıdaki sürümlerde kapandı. Bu sonuç yalnız belge düzeltmeleri ve iki taslağın uyumu içindir.

| Yeniden ölçülen belge | Bayt | SHA-256 |
|---|---:|---|
| `fields/FIELD-LIST-01.md` | 10184 | `6ce275b9675a24bf5129d46d7d7866ff8b8903bef635a707c0bcc822e4d96c9c` |
| `contract/DRAFT-01.md` | 19849 | `692e49a3dd8e6f1c70b4230e56033f8650e65d41e584ef476752ffa8e0623282` |

| Önceki bulgu | Kapanış dayanağı |
|---|---|
| Durum değerleri ve yönleri | `FIELD-LIST-01.md:11–14,38` ve `DRAFT-01.md:64` aynı sınırları koyuyor. Create yalnız son değeri taşımayı öneriyor. Update için tek değişim çifti `IntakeCreated → IntakeUpdated`. Triage ve Route için önceki durum istenmiyor. `TriageOutcome` yalnız triyajda üç simgesel üye ile sınırlı, ilk atamada önce değeri yok ve `RegulatedSafety` sınıfı korunuyor. Değerler ayrı FU kararı bekliyor. |
| Olay bazında alan adları | `DRAFT-01.md:48–62` dört yazma için sonlu ad kümeleri veriyor. Tekil okuma ve Failed/Denied için alan kümesi boş. `ProductLines` ve `EvidenceLinkReferences` yalnız üst düzey adlardır. İndeks, dinamik anahtar ve toplu değişiklikten türetilen alt yol yasak. Create/Triage/Route’un bugünkü boş niyet listesi önerilen tüketici davranışından ayrılmış. Bu katalog, `FIELD-LIST-01.md:30–40` içindeki FU03’te sıfır PVG alan değeri kuralını koruyor. |
| Kuyrukta sözleşme sürümü | `DRAFT-01.md:41` sürüm sabitlemesini derleme/dağıtımla sınırlıyor. V2 taşıma durumlarından kaydın PVG sözleşme sürümü çıkarılamaz. Yeni wire alanı önerilmiyor. Gelecek katalog geçişinde bekleyen kayıtların doğru yorumlandığı gösterilmeden yeni eşleme açılamaz. |

**Açık kalan kararlar.** Sözleşme imzası, iş korelasyonunun gerçek merkez satırına kadar korunmasının kanıtı, iki alanın değerleri için ayrı FU ve PVG kapsam kararı bekleniyor. AC-33 ve E5 kapanmadı. QPPV saklama yılı belirlemedi. Tam sürüme bağlı FU03 onayı ile PVG’nin ayrıca vereceği kod izni ayrı kapılardır. `DRAFT-01.md:39,71–80`.

8 Aralık 2026. İstenen model/effort `gpt-6.2-astra/high`, fiilî değerler `unknown/unmeasured`. REVIEW-01’in özeti değişmedi (`920fb53a07c59689466ff118a6ac048d4e096f3bf0508d100915a936fdf3feb2`). FU03 resmî incelemesi tekrarlanmadı. Kod veya çalışma zamanı testi koşulmadı. DL-5 donmuş kalır.
