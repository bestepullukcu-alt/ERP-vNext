# PVG DL-5 / FU03 bağımlılık kontrolü · 24 Aralık 2026

**Salt okunur hazırlık; DL-5 donuk.** Gelecek belge yeri: `docs/roadmap/plans/pvg-mod0230-dl5-audit-write-2026-12-07/FU03-DEPENDENCY-CHECK-2026-12-24.md`. Bu not sözleşme değişikliği, kabul, kod veya dağıtım izni değildir.

Kaynak çifti: tedarikçi main **86cec005202583977e711a194f2238f40d7190b7**; PVG yerel taslakları **6ff4349ca8d53f790b705c466da31b6621047316**. Bunlar ExpectedHEAD veya birlikte test edilmiş entegrasyon sürümü değildir. `SOURCE-PINS.json` anahtarları aşağıdaki satır atıflarını ham Git nesnesi ve SHA-256 ile sabitler.

## Kaynakta ne var, ne kapanmış sayılmıyor?

| FU03 dilimi | Bu main sürümünde gözlem | PVG DL-5 için anlamı |
|---|---|---|
| DL-1 | Public `ICentralAuditCommandRunner.RunAsync<T>` ve yaşam döngüsü uygulaması var. Kuyruk `ACCEPTED`; kabul belgesi E2 / accepted / WP Done bildiriyor. [RUNNER_API:16–28; RUNNER:48–132; QUEUE:2; ACCEPT1:1–26] | MediatR dışı desteklenen girişin taslak işlem sınırına eşlenmesi hazırlanabilir. PVG entegrasyonu ve aynı işlem kalıcılığı bu okumada kanıtlanmadı. |
| DL-2 | Runner düzenlenmiş komutta enlist/no-change koşulunu denetliyor; sonuç, neden, EventName ve V2 durumları kaynakta var. Kuyruk `INTEGRATION_READY`; buna karşılık main'deki kabul belgesi E4 / accepted / WP Done diyor. [RUNNER:136–215; OUTBOX:73–86,93–130; QUEUE:3; ACCEPT2:1–26] | Kod varlığı ve tarihsel kabul beyanı ayrı olgulardır. Kuyruk/kabul farkı burada giderilmez; normal kabul kapısının bugün geçtiği iddia edilmez. |
| DL-3 | Paket changed-field **adları** ve katalog/Enlist overload'ı istiyor. Seçili public recorder hâlâ üç parametreli Enlist sunuyor; outbox sınıfında `ChangedFields` yok. [PACK:99–106,859; RECORDER:14–44; OUTBOX:13–86] | Alan adı taşımasının kullanılabilir sözleşmesi ve gerçek merkez kaydı kanıtı bu kaynaklarda henüz görülmedi. |
| DL-4 | Paket read recorder/request ve `CentralAuditUnavailableException` istiyor. İlgili bildirimler bounded Core+Abstractions sorgusunda yok; gerçek Platform ve iletici enum eşlemelerinde `Read=17` yok. [PACK:107–111,656,860; ENUM:37–59; VALUES:35–53] | Tekil GetById izi ve kayıt yazılamadığında veri dönmemesi kabulü kapanmaz. |
| DL-5 | Paket `CentralAuditEntityKey.ParsePrefixedGuid` yardımcısını istiyor; aynı sınırlı kaynak sorgusunda bulunmadı. [PACK:861] | Taslaktaki `pvg-draft-` GUID dönüşümü uygulanmış varsayılamaz; PVG kendi dönüştürücüsünü icat etmez. |
| DL-6 | Paket PV kategorisi ve saklama ön koşulu istiyor; gerçek Platform/iletici kategori listeleri 19'da bitiyor, PV=20 yok. [PACK:653,862; ENUM:3–35; VALUES:11–33] | Kategori desteği, geçiş/geri dönüş ve saklama kabulü kapanmış sayılmaz. Sayısal saklama yılı bu notla belirlenmez. |

Audit CT kaydı REG:13'tedir. İncelenen kuyrukta yalnız DL-1/2 satırları var; bu, başka dal veya çalışma alanında DL-3…6 işi olmadığının kanıtı değildir. İki kuyruk atfının Git commit'leri bu main'in atasıdır; kayıtların bugünkü kapı geçerliliği ölçülmedi.

## Donuk taslaktan sürdürülebilecek hazırlık

[DRAFT-03](DRAFT-03.md):19–23'teki dört yazma + başarılı tekil okuma ve AC-11/18/33 kapsamını koru. 7 Aralık'taki “FU03 görülmedi / public yüzey yetmez” bulgularını tarihsel kabul et: public runner ve DL-2 artık mevcut; tüm tüketim ihtiyacı karşılanmış değildir. [AuditEvent DRAFT-02](../pvg-mod0230-audit-event-v1-2026-12-08/DRAFT-02.md):10–43,61–82 ile imza, işlem sınırı ve aşağıdaki kanıt matrisi taslağı hazırlanabilir; dağıtılmaz.

Korunan kabul bağları: AC-18 → FU03 AC-15/16/31/36 + AC-41; AC-33 → AC-10–12/34/35/37/42. Gelecek ölçümde AC-39 enlist/no-change, AC-40 dağıtım/geri dönüşte kayıpsızlık, AC-41 aynı EventId ile merkezde tek kayıt, AC-42 kapalı RequestType/FailureReason katalogları istenir. Bunlar şimdiki test sonucu değildir. [EVENTD2:61–82; PACK:664–667]

Politika değişmez: FU03 K-7 yalnız alan adlarıdır. Status değeri ayrı değer FU'suna; TriageOutcome değeri QPPV'nin klinik anlam taşımama teyidi ve okuma yetkisi hizalanmasına bağlıdır; koşullar yoksa yalnız alan adı. TriageReason taşınmaz. İş korelasyonu ayrı MOD-0021 FU'da açık; burada teslim edilmiş sayılmaz. Yalnız tenant_user; bilinmeyen aktör reddedilir, System varsayılmaz. [EVENTD2:36–43; FIELDS:1–53]

**Başlatma eşiği:** Root'un aktardığı son Ali kuralı, FU03 DL-3…DL-6 kapanışı **ve ayrıca Ali'nin açık PVG kod iznidir**; taslaktaki eski DL-1 eşiği yeni izin yerine geçmez. Bağımsız PVG sözleşme onayı/kanıtı ve operasyonel E5 ihtiyacı korunur. Şimdilik kod, push, PR ve merge yok. PR #568'in CI durumu bu bağımlılıkları kapatmaz.

Kısmi inceleme: seçili main Git kaynakları ve yerel taslaklar okundu; diğer dallar, tam Platform hattı, normal kapılar, çalışma zamanı, test/restore/build ve geçiş/sabotaj ölçümü yapılmadı. Tam kural/domain/pack denetimi değildir; yeni insan kararı istenmedi.
