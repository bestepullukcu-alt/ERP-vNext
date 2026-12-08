# MOD-0230 · Denetim kaydında istenen değerler ve AC-33 metin önerisi

**FIELD-LIST-02 · 8 Aralık 2026 · Ali/MOD-0021 incelemesi işlendi.** Ayrı küçük FU’da `Status` için aşağıdaki kapsam **KABUL**, `TriageOutcome` için **KOŞULLU**. Alan düzeyinde istenen kimlik sıfırdır. Sahip incelemesi bir arayüz teslimi veya imzalı sözleşme değildir. FU03 K-7 uyarınca yalnız alan adlarını taşır. Değer taşıma FU’suna kimlik verilmedi. [Tüketim sözleşmesi taslağı](DRAFT-02.md), bu ayrımı beş olaya uygular. [1–3]

## Ayrı FU için değer talebi

Tablo yalnız başarıyla gerçekleşen işlemleri kapsar. **Sonra** ilk oluşan değeri, **önce/sonra** kaydedilmiş değişikliği ifade eder. İlk atamada önceki değer yoktur. Boşluğu bir koda çevirmek, değişmeyen değeri tekrar etmek veya ham istek değerini aktarmak önerilmez. Olay adları PVG paketindeki önerilerdir. [1]

| Alan | Olay ve yön | Denetlenen kapalı kaynak | Neden değeri gerekli? | Gizlilik ve koşul |
|---|---|---|---|---|
| `Status` | `created`: önce yok, sonra yalnız `IntakeCreated`. `updated`: düzenlenebilir önceki durumlar yalnız `IntakeCreated` ve `IntakeUpdated`, sonraki yalnız `IntakeUpdated`. Değişiklikte tek yazılabilir çift `IntakeCreated → IntakeUpdated`; durum zaten `IntakeUpdated` ise iki değer de yazılmaz. `triaged`: önce yok, gerçek değişimde sonra yalnız `Triaged`. `routed`: önce yok, gerçek değişimde sonra yalnız `RoutePending`. | `PvgIntakeStatus`. Güncellemede önceki durum kalıcı kayıttan doğrulanır. `Draft` düzenlenebilir kümede yoktur. Triyaj ve yönlendirme geçişlerini iş akışı kapısı değerlendirir. [4, 5] | “Güncelleme yapıldı” bilgisi ilk düzenlemenin durumu değiştirmesi ile sonraki düzenlemede aynı kalmasını ayıramaz. Yönlendirme isteği de tamamlanmış teslim anlamına gelmez. | **KABUL.** Ali bu sınırlı iş akışı enum’unu AUD-001 ile uyumlu buldu. Kabul yalnız tablodaki yön ve simgesel değerler içindir. Triyaj veya yönlendirmede önceki durum, ancak iş akışı sahibi olay bazında izinli geçiş tablosunu onaylar ve alan listesi ayrıca güncellenirse ileride istenebilir. Bugünkü öneriye dahil değildir. |
| `TriageOutcome` | Yalnız `triaged`. İlk atamada önce yok, sonra yalnız izinli üç sonuçtan biri. Gerçek değişimde önce ve sonra ayrı ayrı aynı üçlü kümeden gelir. Değişmeyen sonuç yazılmaz. | `PvgTriageOutcome` üyeleri `Triaged`, `Rejected`, `Duplicate`. Bunlar kaynak adlarıdır. Dış temsil henüz kararlaştırılmadı. [4, 6] | Üç sonuçta da kayıt durumu `Triaged` olabilir. Yalnız durum tutulursa mükerrer veya reddedilmiş alımı idari triyaj sonucundan ayırmak mümkün olmaz. | Alan, kaynakta `RegulatedSafety` olarak sınıflıdır [4]. Bu sınıf korunur. **KOŞULLU.** (1) QPPV, bu üç kodun klinik anlam taşımadığını yazılı teyit eder. (2) Merkezi audit okuyucu rolünün bu değerleri görme yetkisinin PVG izinleriyle uyumlu olduğu doğrulanır. Bu ölçülmedi. (3) `TriageReason` değeri hiçbir zaman taşınmaz. K-7 kapsamında değişen alanın kanonik adı bulunabilir. Bu, gerekçe değerini taşıma izni vermez. Koşullar karşılanana kadar `TriageOutcome` değeri gönderilmez. Klinik sonuç eklenirse liste dışıdır. Klinik geçerlilik, gerekçe veya hasta bilgisi taşınmaz. API sayıyı enum’a çevirebilir. Kalıcı önceki veya yazılan sonraki değer kapalı kümede değilse değer eşlemesi reddedilir. Ham sayı/metin, dönüştürülmüş ikame veya yalnız bir tarafı gönderme yolu yoktur. |

Tekil okuma, listeleme, ret ve hata kayıtları için **alan değeri talebi yoktur**. Olayın kimliğini, aktörü, sunucunun belirlediği kiracıyı, nesne anahtarını, korelasyonu ve sonucu taşıyan standart denetim alanları ayrı sözleşmenin konusudur. Bunlar bu iki alanlık listeyi genişletmez. Bir kayıt kimliği, çalışan kimliği veya bildiren kimliği alan yüküne kopyalanmaz. [1–3]

## Önceki paket listesinden değerini istemediğimiz alanlar

| Alan veya aile | Kararın gerekçesi |
|---|---|
| `IntakeChannel`, `SourceType`, `IntakePriority`, `RouteTargetQueue` | Modelde metindir. Doğrulamada boşluk denetimi kapalı bir değer kataloğunu kanıtlamaz. Öncelik ayrıca klinik bağlamı yansıtabilir. Kuyruk adı veya açıklaması taşınmaz. [4, 6] |
| `ReportType`, `TriageReasonCode`, `TriageReason` | Rapor türünde seçenek kümesi vardır, QPPV teyidi bekler. Gerekçe kodunun da yerel kümesi vardır. Geçerlilik ima eden veya idari sonucu yineleyen değer gerekli görülmedi. Gerekçenin serbest metni her durumda yasaktır. [1, 6] |
| `Seriousness`, `ValidityReporterIdentifiable`, `ValidityPatientIdentifiable`, `ValiditySuspectProduct`, `ValidityAdverseEvent`, `ValidityResult`, `ValidityMissingCriteria` | Ciddiyet, kişinin tanınabilirliği, şüpheli ürün, advers olay ve bunlardan türeyen klinik geçerlilik bilgisi. Kod, bayrak veya kod dizisi biçimi yasağı değiştirmez. [1] |
| `ReporterType`, `ReporterSource`, `ReporterSourceId`, `ReporterCrmSearchState`, `CompanyRecipientPersonId`, bildiren seçiminin dizini/kimliği, bildirenin ad/baş harf, meslek, ülke, iletişim veya kopya alanları, `EventCountry` | Bildiren/çalışan profiline, bağlantısına veya olaya ait konuma ihtiyaç yoktur. Bağ kaldırma ve CRM aramasında yalnız kanonik alan adları yeterlidir. [1, 4] |
| `ProductRole`, `GlobalProductId`, `PresentationGskuId`, ürün adı ve lot, hasta kodu, olay tarihi/anlatısı, kaynak ve kanıt referansları, alınma/farkına varma anları | Ürün bağını, sağlık verisini, kişisel veya ilişkilendirilebilir veriyi taşıyabilirler. Hiçbirinin değeri istenmez. Standart olay zamanı, bu iki vaka zamanı ile karıştırılmaz. [1, 4] |

Listede açıkça olmayan her alanın değeri kapsam dışıdır. Değişiklik ispatı gerektiğinde sözleşmedeki kanonik **alan adı** kullanılır. Alan adı, neden kodu, istek türü, log veya başka bir başlık üzerinden değer aktarılamaz. Şema dışı değerler kayıt ya da loga düşmez. [2, 3]

## AC-33 için önerilen metin

Aşağıdaki iki etiket tek AC-33’ün inceleme ve kanıt ayrımını gösterir. Ali bu ayrımı K-7 ile uyumlu buldu. Kanonik AC-33 ve “Audited Events” tablosu değişmedi. Bunları değiştirmek PVG paket sahibinin kararıdır. [1]

**AC-33-a · Gerçek denetim yolunda alan adları.** OD-PVG-9, gerekli K4/FU03 teslimi ve imzalı `PVG-MOD0230-AuditEvent-v1` altında, oluşturma, güncelleme, triyaj ve yönlendirme için ilgili değişiklikler sözleşmede tanımlanan alan adlarıyla gösterilir. Alan yükünde taşınan PVG alan değeri sıfırdır. Zorunlu standart olay ve kimlik zarfı (aktör, sunucunun belirlediği kiracı ve nesne anahtarı dahil) ayrı tüketim sözleşmesi kapsamındadır. Komutun yerel `PvgAuditIntent` sonucu veya bellek içi ikamesi kanıt sayılamaz. Alıcıdaki gerçek merkezi kayıt ölçülür. `Audit_payload_carries_no_reporter_snapshot_or_as_reported_text` özgün sızıntı yasaklarını korur. EK-4/KR-2/KR-4 için aşağıdaki dört mevcut test beklentisi aynen korunur. [1, 5]

- `Edited_crm_snapshot_field_is_audited_by_field_name_only` ve `Edited_person_directory_snapshot_field_is_audited_by_field_name_only` değişen kopya alanının yalnız adını doğrular. AC-30 ve ilgili MOD-0150 / MOD-0288 okuma sözleşmeleri gerekir.
- `Removed_reporter_link_is_audited_by_field_name_only`, `RemoveReporterLink` ile kaldırmada `ReporterSource`, `ReporterSourceId`, `ReporterCrmSearchState` adlarını doğrular. Değer bulunmaz.
- `Reporter_crm_search_state_change_is_audited_by_field_name_only`, AC-30’a bağlı tek seferlik CRM aramasını yapan kayıtta yalnız `ReporterCrmSearchState` adını doğrular. Değer bulunmaz.

**AC-33-b · Seçili değerler.** Ancak ayrı küçük FU kabul edildikten ve ilgili sahipler olay/alan/yön/kod listesini onayladıktan sonra, gerçek merkezi kayıtta yalnız imzalı listedeki değerler ölçülür. Yalnız tabloda önceye izin verilen olaylarda önceki değer kalıcı kayıttan gelir. Sonraki değer gerçekten yazılan durumdan gelir. Yönü veya kodu izinli olmayan bir değer eşlemesi reddedilir. İzin verilmeyen olay, alan, tanımsız kod veya serbest metin merkezi kayıt ve logda bulunmaz. Kopya alanları, bağ kaldırma ve arama yalnız ad düzeyinde kalır. Okuma, ret ve hatada alan değeri yoktur. FU03’ün adlarla sınırlı işleyişinde değer gönderilmez.

**Kapanış.** İki kısım da ölçülmeden veya eski kapsam yetkili sahip kararıyla açıkça değiştirilmeden AC-33 tamamlandı denemez. FU03’ün AC-39–42 ölçütleri sırasıyla işleme katılma, dağıtım/geri dönüş, tekilleştirme ve katalog sızıntısı içindir. Bu ölçütler değer taşıma izni vermez. K-14 saklama yılı QPPV kararından ayrılamaz, burada yıl atanmaz. DL-5 kodu, operasyonel açılış ve denetim borcunun kapatılması bu taslağın dışındadır. [2, 3]

### Kaynaklar

Aşağıdaki konumlarda **P** = `f19600f40f337ea6e412998900994312cc94394b`, **F** = `9c5ae4953d5a1476b7a10de304038460012f67da` (FU03, PR #520). Dosya ön ekleri **D** = `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/` ve **A** = `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/`.

1. `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md:945–948,2513–2536,2556–2564,2669@P`.
2. `.antigravity/rules/audit-trail-standard.md:110–119,147–150@P`. `execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md:313–320,659–662,723,728,735,818–824@F`. FU03 paket SHA-256 `3dc65ab1a8c86b6f39f5d2d5d06db4f19a919e7ecff00d129c9d31bafca6e9ea`.
3. `docs/records/reviews/MOD-0021-FU03/2026-12-08-3dc65ab1.md:3–8,14–23@F`. Bağımsız inceleme sonucu UYGUN, 0 engel, 0 orta ve 2 düşük bulgu. Kod veya test çalıştırılmamış.
4. `D/SafetyCaseIntake.cs:33–75@P`, `D/PvgIntakeStatus.cs:3–11@P`, `D/PvgTriageOutcome.cs:3–7@P`, `D/PvgIntakeFieldDefinition.cs:22@P`, `D/PvgFieldSensitivity.cs:7–9@P`, `D/PvgIntakeOptionSets.cs:3–28@P`.
5. `A/PvgAuditIntent.cs:5–12@P`, `A/PvgIntakeDraftApplicationService.cs:113–123,183–189,241–262,312–324,337–358,408–420,433–454,714–728@P`. Yerel niyet işlem, durum ve değişen alan adlarını içerir. Genel bir önce/sonra sözlüğü yoktur.
6. `A/PvgIntakeDraftValidator.cs:20–25,113–145,170–205,303–307@P`, `services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs:402–436@P`.

**Taşınabilir kaynaklar.** ZIP kökündeki [kaynak kılavuzu](SOURCE-PINS.md) ve [SHA-256 dosya manifesti](SOURCE-MANIFEST.json) dosya yollarını, ham kaynakları ve bayt özetlerini ilgili Git nesnelerine bağlar. `f19600f40f337ea6e412998900994312cc94394b` PVG CT’nin tarihsel kaynak ölçümüdür. Ali bu commit’e yerel deposunda veya origin’de erişemedi ve incelemesini diskindeki dosyalarla yaptı. Çalışma ağaçlarının eşitliği iddia edilmiyor.
