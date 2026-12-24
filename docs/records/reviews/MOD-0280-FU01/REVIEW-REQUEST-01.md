# MOD-0280-FU01 — bağımsız inceleme isteği 01 (SOP §20.4 / CT-APR-02)

- Hedef: `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md` @ sha256 `17f29160dedad8e0559ddba93295b424b5ba188d350e71b8f326a5a202a5db8f`
- Kaynak commit: 8e649acc2 (dal `chore/ct/hcm-time-ct-01`, yerel; push edilmedi) · paketin ilk onay satırı olacak → risk HIGH
- Önceki incelemeler: yok (`execution/approvals/reviews.tsv`'de MOD-0280-FU01 satırı yok). Paket kural başlangıcından önce
  `ready-for-dev` olmuş eski bir pakettir; bu sürüm (8e649acc2) yalnız CT-APR-02 `## 27. Teslim dilimleri` tablosunu ve §23
  altına DL eşleme paragrafını ekler, başka metin değişmedi (diff ölçüldü: 1 dosya, 15 ekleme, 0 silme; excerpts/MOD-0280-FU01-pack-diff-5a6d198c-to-17f29160.diff).
- Durum (ölçüldü, 2026-10-22): DL-1…DL-5 (T1a, T1b, T2a, T2b, T3) kodu `main`'de ve CT kabullü; DL-6 (T4 raporlar) planlanmadı.
  Bu inceleme bir "yazıldıktan sonra, onaydan önce" incelemesi değil, **uygulanmış bir paketin** incelemesidir: paketin
  iddiaları ZIP'teki main kodu ile karşılaştırılır; eksikler ve çelişkiler bulgu olur.
- Bu Control Tower'ın amacı (sahip, 2026-10-22): modülün nasıl çalıştığını, nasıl kullanılacağını ve eksiklerini bulmak; varsa
  tamamlamak. İnceleme bu yüzden "kullanıma hazırlık" eksiklerini de arar (aşağıda).
- İsteyen: depo sahibi (rol) · Hazırlayan: HCM-Time Control Tower oturumu · Tarih: 2026-10-22
- İnceleyen: sahibin seçimi; paketi Claude yazdığı için **yeni** bir Codex oturumu önerilir. Oturum kimliği yanıtın başına yazılır.
- Model · Effort (istenen): inceleyenin en güçlü mevcut modeli · high (§17.1 r5); kullanılan, oturumdan ölçülüp `reviews.tsv`
  satırına yazılır.
- ZIP: `MOD-0280-FU01-review-01-8e649acc2.zip` · sha256 `31b07cce8d424b904357540edde4293db716373b70b739328280d49a3109a452` · 864987 bayt · 260 dosya + `MANIFEST.sha256`
  - Yeri (S-29): CT worktree'sinde git'in izlemediği `.ct-teslim/MOD-0280-FU01-review-01/`; depoya girmez, sahip iletir.
  - 251 kaynak dosya `git archive 8e649acc2` baytlarıyla aynı (ölçüldü). E-posta taraması: yalnız test değeri noreply@pipeline.test (TimeEntryNotificationPipelineMongoTests.cs).
  - `excerpts/`: kayıt satırları (MOD-0280 / MOD-0280-FU01), Blueprint 8.8 satırları, `AGENTS.md` §3 portlar, ocelot
    `time-entry` route'ları, product-backlog DEC-002 ve MOD-0280-FU01 açık maddeleri (satır numaralı), ExplicitGrantOnly
    anahtarları, paketin önceki sürümle diff'i (`MOD-0280-FU01-pack-diff-5a6d198c-to-17f29160.diff`), zaman girişi commit geçmişi (`git log --all`).
- Beyanlar (inceleyen bilsin):
  - Teslim dilimleri tablosunu `module-pack-author` alt ajanı yazdı (uygulama ölçümü: oturum effort xhigh, ajan tanımı
    `effort: high`; ajanın kendi beyanı: ölçülemedi). Control Tower diff'i, ayrıştırıcıyı (`slices()` → DL-1…DL-6) ve
    `git diff --check`'i ölçtü; içerik denetimi bu incelemenin işidir.
  - Paketin §22 hukuk maddeleri cevapsızdır; sahip 2026-10-02'de canlı pilotu (sayaç kapalı, elle giriş) seçti; bu karar
    depoda kayıtlı değildir (yalnız oturum notu). İnceleme bunu olgu olarak alır, hukuk görüşü vermez.
  - `ready-for-dev` paketin kabul ölçütleri (§16) onay kutusu biçimindedir ve işaretlenmemiştir; kabuller commit
    mesajlarında ve backlog'dadır (excerpts). Hangi ölçütün kanıtsız kaldığı bulgu konusudur.
- Bulgu dosyası (inceleyenin çıktısı, olduğu gibi kaydedilir): `docs/records/reviews/MOD-0280-FU01/<YYYY-AA-GG>-17f29160.md`
- Kayıt adımları: bulgu dosyası commit → `python3 scripts/pack_approval.py review-row <paket> --findings <dosya> --verdict …
  --reviewer codex --model … --effort … --reviewer-session … --author K3 --author-session 6788cffc --requested-by GMG-ERP` →
  `reviews.tsv` satırı → UYGUN ise `pack_approval.py row --risk HIGH --author GMG-ERP --approver <sahibin seçimi>` → `check` →
  tek PR en sonda; onay satırının PR'ını onaylayan kişi merge eder (yazar değil).
- Kişi adı ve e-posta yazılmaz; roller kullanılır.

## İnceleme prompt'u (inceleyen oturuma olduğu gibi iletilir)

```text
Hedef: Codex — MOD-0280-FU01 module pack bağımsız incelemesi 01 (SOP §20.4 / CT-APR-02). İnceleyensin; paketi yazan ya da kodu yazan oturum değilsin.
Depoya erişimin yok: yalnız ekteki ZIP'i oku. Dosya düzenleme, kod yazma, commit yok. Tek çıktın aşağıdaki bulgu metnidir.

Kaynak: ZIP MOD-0280-FU01-review-01-8e649acc2.zip · sha256 31b07cce8d424b904357540edde4293db716373b70b739328280d49a3109a452 · kaynak commit 8e649acc2 (sahip beyanı) · MANIFEST.sha256 ZIP içinde; önce `shasum -a 256 -c MANIFEST.sha256` ile doğrula.
Hedef belge: execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md @ sha256 17f29160dedad8e0559ddba93295b424b5ba188d350e71b8f326a5a202a5db8f — tutmuyorsa dur ve bildir.
Model · Effort (istenen): <model> · high — kullandığın modeli, effort'u ve oturum kimliğini (UUID ya da araçtaki kimlik) yanıtın başına yaz (reviews.tsv beyanı).

Durum: bu paket 2026-09-29'da ready-for-dev oldu; dilimleri T1a, T1b, T2a, T2b, T3 (tabloda DL-1…DL-5) main'e girdi ve Control Tower kabulü aldı; T4 (DL-6) planlanmadı. Paket kodu yazılmadan önce incelenmedi (kural sonradan başladı). Bu yüzden görevin iki katmanlıdır: (1) paketin kendisi (kimlik, kapsam, yetki, bağımlılık, kabul ölçütlerinin ölçülebilirliği, Blueprint uyumu, dilim tablosu); (2) paketin iddiaları ile ZIP'teki main kodunun karşılaştırması — eksik, fazla ya da çelişen her şey bulgudur.

Önce oku (sırayla, hepsi ZIP'te): hedef paket (özellikle §2, §3, §4, §5, §12–§17, §19, §21–§23, §26, §27); excerpts/MOD-0280-FU01-pack-diff-5a6d198c-to-17f29160.diff (bu sürümün tek değişikliği); docs/records/decisions/2026-09/ADR-004-time-entry-mod-0280-fu01-lives-in-platform.md; execution/domains/human-capital-management/domain-config.md ve README.md; excerpts/module-id-registry-MOD-0280-rows.txt; excerpts/blueprint-8.8-MOD-0280-MOD-0315-rows.txt; docs/reference/modules/tenant/workcenter/workcenter-reporting-and-time-decisions.md; excerpts/product-backlog-DEC-002.txt ve excerpts/product-backlog-MOD-0280-FU01-open-items.txt; excerpts/git-log-time-entry-timesheet-all-refs.txt; kod: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/** (manifest sağlayıcı, komut/sorgu işleyicileri, doğrulayıcılar, Adapters), Domain/Entities/TimeEntry/**, Domain/Enums/TimeEntry/**, Domain/Repositories/ITimeEntryRepositories.cs, Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs, Infrastructure/Persistence/Schema/PlatformSchemaManifest.TimeEntry.cs, API/Controllers/TimeEntryController.cs, Infrastructure/Services/TimeEntryLinks.cs; testler services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/**; Web: frontend/Diten.Web/Controllers/TimeEntryController.cs, Views/TimeEntry/**, Models/TimeEntry/**, Resources/Views/TimeEntry/** (7 dil), wwwroot/assets/js/TimeEntry/**, frontend/Diten.Web/tests/time-entry-*.js, frontend/Diten.Web.Tests/Controllers/TimeEntry*.cs; excerpts/ocelot-time-entry-routes.txt; excerpts/ExplicitGrantOnlyPermissions-time-entry-keys.txt; komşu paketler: MOD-0024 (üç paket), MOD-0023-workflow-config-approval-templates.md, CAND-CAP-0008-working-calendar-public-holidays.md; kurallar: .antigravity/rules/module-pack-standard.md, multi-tenancy.md, security-jwt.md, permission-key-standard.md, localization-standard.md, audit-trail-standard.md, workcenter-bridge-standard.md; .claude/rules/agents-core.md; execution/approvals/POLICY-REVIEW-START.md ve POLICY-DISPATCH-REVIEW-START.md; excerpts/ altındaki bütün dosyalar.
Derleme ve test koşamazsın; paketin iddialarını ZIP'teki kaynak koda karşı statik olarak kendin ölç. Her bulguda paket satır numarasını ve dayanak dosya:satırı yaz.

İnceleme derinliği (§20.4-2, risk HIGH — ilk onay):
- Kimlik ve sınır: MOD-0280-FU01 / üst MOD-0280 / modül kodu time-entry / izin ailesi time-entry.* / koleksiyon öneki time_entry_ pakette, kayıtta, manifest sağlayıcısında, şema manifestinde ve ocelot'ta aynı mı? ADR-004 kuralları kodda tutuluyor mu: her kayıt TenantId+UserId; görev / toplantı / org deposuna yalnız port üzerinden (Features/TimeEntry içinde Adapters dışında başka modül deposu anılıyor mu — Features/Tasks, Features/Meetings, Features/TenantOrganization türlerine referans var mı); iki sözleşme arayüzü (ITaskTransitionObserver, ITaskSpentTimeSource) Application/Contracts altında mı; HcmService ve HumanCapitalService dosyalarına dokunulmamış mı (ZIP'te yoklar; paketin iddiası olarak değerlendir).
- Kiracı izolasyonu ve yetki: her sorgu ve endpoint TenantId ile sınırlı mı, kiracılar arası erişim 404 mü; §14'teki izin listesi ile [HasPermission] / politika kullanımı birebir mi; D11 görünürlük kuralı (başkasının taslağı, çalışan sayacı, segmentleri hiçbir uçtan dönmüyor; onaycı yalnız gönderilmiş haftaları görüyor) kodda ve testte ölçülmüş mü; iki T4 anahtarı ExplicitGrantOnly'de ve manifestte bildirilmiyor (paket beyanı doğru mu).
- Sayaç ve kayıt şekli: D2 (kişi başına tek çalışan sayaç; Start/Resume başlatır; Waiting/submit/complete/cancel/holder değişimi durdurur), D3 (gece yarısı kapanış işi ve okuma anında kapanış; sabah bildirimi tek), D4 (onayda StartedAtUtc/StoppedAtUtc temizleme), A2 yuvarlama ve 8 dakika tabanı, D12 anahtarı (ayar satırı yoksa ya da kapalıysa sayaç uçları reddeder; varsayılan kapalı) — her biri için işleyici + test var mı, yoksa hangisi kanıtsız.
- Hafta yaşam döngüsü: D5 (ISO hafta, 15 dakika adım, gelecek tarih reddi, > 960 dk/gün reddi, boş hafta gönderilemez, geri çekme, düzeltme = gerekçeli yeni revizyon, time-admin yeniden açma, 4 haftalık düzenleme penceresi), D6 (onaycı = birincil koltuğun ReportsToPositionId sahipleri; gönderimde çözülüp saklanır; boşsa ne olur), D7 (TaskTimeTotal yalnız finalizer yazar; tekrar koşunca aynı; gönderilmiş-onaysız dakikalar ayrı), sürüm kontrolleri (BL-533) — kod ve test eşleşmesi.
- Toplantı ve plan: D8 (toplantıdan öneri, kişinin eylemi olmadan giriş yok; tutanak katılımı rozetleri), D9 (plan dolgusu yalnız hayalet değer) — gerçekten böyle mi.
- Çalışma takvimi ve saatler: D13 (günlük hedef IWorkingHoursProvider'dan; 09–18 penceresi değil), R3 kiracı saat dilimi, tatil günleri CAND-CAP-0008'den — kodda nereden okunuyor, pakete uyuyor mu.
- Yerelleştirme: Resources/Views/TimeEntry altında 7 dilde (en, tr, fr, es, zh, ar, ru) aynı anahtar kümesi var mı; SharedResource Nav.* anahtarları iddiası ZIP'ten ölçülemiyorsa "ölçülemedi" de; hardcoded kullanıcı metni (.cshtml, .js) var mı; hata kodu köprüsü (reason-code bridge) 7 dilde mi.
- Denetim ve bildirim: her durum değişikliği AuditBehavior / IAuditableCommand üzerinden mi; §21.3 T3 kararları (haftalık hatırlatma, onaycıya günde bir e-posta, kiracı başına üst sınır, işler kapalıyken davranış) kod ve testle eşleşiyor mu; e-posta şablonları 7 dilde mi.
- Kabul ölçütleri ve kanıt: §16 onay kutularının hangileri koddaki bir testle ya da commit mesajındaki CT kabulüyle kapatılabilir, hangileri kanıtsız; §19.3 10 satırlık platform-bağlantıları tablosu "T2 sonunda ölçülmüş değerlerle doldurulur" demişti — dolduruldu mu; §18 "Per slice, before its code" kutusu açık — bu, paketin bitmiş dilimler için güncellenmediğini mi gösteriyor.
- Açık işler: excerpts/product-backlog-MOD-0280-FU01-open-items.txt'teki açık maddeler paketin hangi kararına dokunuyor; paket bunları §20'de ya da başka yerde "ertelendi" diye taşıyor mu, yoksa paket ile canlı durum ayrışmış mı.
- Kullanıma hazırlık (sahibin sorusu "nasıl kullanacağım"): bir kiracı yöneticisinin ilk kullanımdan önce yapması gerekenler — modül yetkisi (entitlement), rol izinleri (hangi anahtarlar kime), kategori kataloğu, organizasyon (pozisyon + bağlılık = onaycı), ayarlar ve tüzel kişi sayaç anahtarı, arka plan işleri (Hangfire anahtarları), gateway route'ları — paket bunları tek yerde ve doğru söylüyor mu; söylemiyorsa hangi adım nereden öğreniliyor; kodda bu adımlar için eksik bir ekran, uç ya da varsayılan var mı.
- Dilim tablosu: §27 DL-1…DL-6, §23 ve §21.2 ile tutarlı mı; hiçbir dilim teslim edilmiş gibi fazla ya da eksik gösteriliyor mu; T4 "planlanmadı" doğru mu; durum sütunundaki commit'ler excerpts/git-log… ile uyuşuyor mu.
- Hukuk ve işletim: R7 (sayaç her tüzel kişi için kapalı gelir) kodda varsayılan olarak doğrulanıyor mu; §22'nin cevapsız olduğu pakette açıkça duruyor mu; "effort allocation, not a statutory working-time record" ifadesi ekranda var mı (resx).
- Genel: paket hiçbir sözleşmeyi kapalı / onaylı göstermiyor mu; MOD-0024 / MOD-0023 / MOD-0357 / MOD-0288 / CAND-CAP-0008 okuma-yazma sınırları (XMC-001) tutuluyor mu; Blueprint 8.8 satırıyla (MOD-0280 SoR "Time Entry; Attendance; Schedule; Leave Balance", yerleşim "Domain App (HCM Time & Leave)") sapmalar §26'da kayıtlı mı.

Çıktı (başka bir şey yazma; kişi adı ve e-posta yok, rol yaz):
# MOD-0280-FU01 — bağımsız inceleme
hedef: execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md @ 17f29160dedad8e0559ddba93295b424b5ba188d350e71b8f326a5a202a5db8f
değerlendirilen olumsuz incelemeler: yok
F-1 | ENGEL | <bulgu; paket satır numarası ve dayanak dosya:satır> | açık | - | -
F-2 | ORTA | <bulgu> | açık | <rol> | <YYYY-AA-GG>
F-3 | DÜŞÜK | <bulgu> | açık | <rol> | <YYYY-AA-GG>
Sonuç: <UYGUN ya da KOŞULLU ya da UYGUN DEĞİL> (tek değer, | işareti yok)
Kurallar: seviye adını (engel, orta, düşük) bulgu satırı dışında büyük harfle yazma; `F-` ile başlayan satır yalnız bulgu satırıdır; kapanış yalnız açık / kapandı / kabul — onaylayan; "düzeltildi@commit" kapanış değildir; bulgu yoksa F satırı yazma ve "Sonuç: UYGUN" de; Sonuç satırı gerekçesiz, gerekçe bulgu satırlarındadır; düz metin açıklama satırlarında | işareti kullanma. ENGEL yalnız kiracı izolasyonu, yetki, veri kaybı ya da paketin yanlış bir iddiası (var olmayan davranışı var gösterme) için; eksik belge ve "kullanıma hazırlık" boşlukları ORTA ya da DÜŞÜK.
```

Ek dosya: `.claude/worktrees/hcm-time-ct-01/.ct-teslim/MOD-0280-FU01-review-01/MOD-0280-FU01-review-01-8e649acc2.zip` · sha256 `31b07cce8d424b904357540edde4293db716373b70b739328280d49a3109a452`
