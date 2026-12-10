---
status: kayıt — sahip kararları alındı (Beste, 2026-12-02); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-02
module: MOD-0155
work_packages: MOD-0155-FU08 (Ziyaretlerin Work Center sağlayıcısı ve hafta planı yönetici onayı) — taslak paket
decision_ids: T8-1, T8-2, T8-3, T8-4, T8-5, T8-6, T8-AYAR (kapalı); K-FU08-2, K-FU08-4 (kapalı 2026-12-02); K-FU08-1, K-FU08-3 (kapalı 2026-12-07, Ali); K-FU08-5, K-FU08-6, K-FU08-7, K-FU08-8 (kilitli 2026-12-07, Beste — ikinci tur); K-FU08-9 (kapalı 2026-12-07, Ali — üçüncü tur); K-FU08-10 (kilitli 2026-12-07, Beste — üçüncü tur); K-FU08-11 (açık, Ali — pakette §18); K-FU08-12 (sahip kararı (a) 2026-12-07, Beste — dördüncü tur; Ali'nin teyidi bekleniyor)
---

# MOD-0155-FU08 — T8 sahip kararları (2026-12-02)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Platform / Work Center tarafı: Ali (MOD-0024).
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir.

## Kaynaklar

- 1 Aralık 2026 toplantısı, madde T8 "Ziyaretleri Work Center'a besleme — tek takvim (8 Ekim yön kararı), Ali ile ortak
  tasarım".
- CRM önerisi (CT, Beste adına Ali'ye, 2026-12-02): `crm-visits` uzak sağlayıcı; kalemler, eylemler, iş bölümü, ARCH GATE.
- **Ali'nin cevabı (2026-12-02)** — CT · CRM oturumunda (780dee5f) sahip tarafından yapıştırıldı; repoda dosyası yok.
  Özeti (Ali'nin main ölçümüne dayanır; CT 170cc09a2'de kodla doğruladı):
  1. Kayıt yapılandırma satırıyla: Platform `WorkAggregation:RemoteProviders` (ProviderCode, ContractVersion "1.0",
     BaseUrl, ProjectionPath, ActionPathTemplate, Actions eylem → izin); yeni sınıf yok; main'de yalnız `dev-reference`
     satırı var, MDM satırı eklenmemiş.
  2. Takvim (`GET api/v1/work/calendar`) bugün yalnız kullanıcının görev / toplantı / çalışma pencerelerini gösterir;
     sağlayıcı kalemleri için Work Center işi gerekir → Ali MOD-0024 altında ayrı paket yazacak (BL-015 kaydı eskimiş).
  3. Eylemler Work Center içinde tamamlanabilir (POST CRM'e iletilir; izin satırdaki eşlemeyle, CRM `[HasPermission]` ile
     yeniden denetler); "Ziyarete başla" ve "İptal et" Work Center'da, "Raporu aç" bağlantı olabilir.
  4. Mobil: `work-items` uçları Gateway'de, Bearer JWT ile; mobil doğrudan bağlanabilir; takvim ucunun Gateway rotası
     MOD-0024 paketinde.
  5. Zaman: CRM paket ekini hazırlayabilir; MOD-0024 paketinin tarihi taslak çıkınca bildirilecek.
  Ali temsilci kalemlerinde strateji şablonu / kampanya olmaması kuralına katıldı.
- CT araştırması (2026-12-02, `origin/main` 170cc09a2): `verify_module_id.py` keşif (çıkış 3; yalnız MOD-0024-WC1 —
  üretici sözleşmesi, mükerrer değil; rapor-sha256 `93c119376300e6ad7d6ba46bb7ba524005dc76ef5d77768919c032cc899129ca`),
  `--check-id MOD-0155-FU08` OK; kod ölçümleri paket §0, §19'da.
- Sahip cevapları: CT oturumundaki sorulara (2026-12-02) Beste'nin seçimleri.

## Kararlar

| # | Konu | Karar | Tarih / sahip |
|---|---|---|---|
| T8-1 | Zamanlama | Paket şimdi yazılır; kodun zamanı Ali'nin MOD-0024 takvim paketine bağlanır. 2026-11-13 "Görev Merkezi MVP-5'ten sonra" kararının (`docs/records/decisions/2026-11/workcenter-integration-analysis-2026-11-13.md`) sahip onaylı istisnası | 2026-12-02, Beste |
| T8-2 | Work Center içindeki eylemler | Yalnız "İptal et" satır içi (`crm.planned-visit.manage`, neden kodu + not, `requiresReason`, sürüm belirteci = ExpectedVersion). "Ziyarete başla" (kanıtlı çok parçalı form, `crm.visit-execution.record`) ve "Raporu yaz" Ziyaret Çalışma Alanı'na bağlantı. **Ali'nin önerisinden sapma:** başlatma kanıt (konum, fotoğraf, QR) ister; Work Center eylem gövdesi taşımaz | 2026-12-02, Beste (CT önerisi) |
| T8-3 | Yönetici hafta planı onayı | **İlk sürüme girer, kiracı ayarına bağlı.** Ayar kapalı → bugünkü davranış (temsilci kendi haftasını onaylar). Ayar açık → "Onaya gönder" → hafta "onay bekliyor" → MOD-0023 turu (WorkflowApprovalCore kalıbı, şablon `CRM-VISIT-PLAN-WEEK`) → onay "onaylı"; iade gerekçeyle "iade edildi" (`returned`, düzenlenebilir ve yeniden gönderilebilir; K-FU08-2 ile hizalandı, 2026-12-07 — yalnız ifade düzeltmesi). Onay kalemleri Work Center'a mevcut Workflow sağlayıcısıyla gelir (`crm-visits` ile değil). Beklerken ziyaretler yapılabilir; hafta temsilci düzenlemesine kapalı. Onaycıyı Workflow şablonu pozisyonla belirler (CRM'de ekip eşlemesi yok). Ayar v1'de yalnız kiracı düzeyi | 2026-12-02, Beste |
| T8-4 | Paket kimliği | `MOD-0155-FU08` (kontrol aracı OK; FU06B §0'da yalnız "kullanılmadı" diye anılır) | 2026-12-02, Beste (CT önerisi) |
| T8-5 | Kalem etiketlerinin 7 dil çevirisi | CRM kendi anahtarlarını ekler (en, tr, fr, es, zh, ar, ru). Work Center etiketleri WorkCenterNextIndex resx'inden çözdüğü için anahtarların o dosyaya eklenmesi Ali'nin onayına bağlı (paket K-FU08-1) | 2026-12-02, Beste |
| T8-6 | Platform satırı ve geçici satır | `crm-visits` yapılandırma satırı, servisler arası adres ve geçici `dev-reference` satırının kaldırılması Ali / Platform'un işi | 2026-12-02, Beste (CT önerisi; Ali cevap 1 ile uyumlu) |
| T8-AYAR | Ayar ekranı | **Kapalı karar:** "Hafta planı yönetici onayı" ayarı için mockup YOK; standart Golden Compact; yeni bağımsız sayfa YOK; mevcut Ziyaret Kanıt Ayarları (`/CRM/VisitEvidenceSettings`) emsaliyle küçük bir bölüm | 2026-12-02, Beste |
| ARCH GATE | Temsilci yüzeyi | Temsilci kalemlerinde strateji şablonu / kampanya / segment bilgisi yok (mevcut mimari kapı; Ali katıldı) | yürürlükte |

## Açık (paket §18'de izlenir) — bu tablodaki dört madde KAPALI (2026-12-07); K-FU08-9 üçüncü turda, K-FU08-11 ve K-FU08-12 beşinci turda (2026-12-09) kapandı. Açık karar yok; açık dış bağımlılık yalnız `crm-visits` Platform satırını kimin yazacağı ("Beşinci tur")

| # | Soru | Kime |
|---|---|---|
| K-FU08-1 | `CrmVisits_*` anahtarları WorkCenterNextIndex resx'ine CRM tarafından eklenebilir mi (XMC-001) — **KAPANDI: evet** ("Evet, eklesin"): yalnız `CrmVisits_` önekli anahtarlar, 7 dilin hepsinde; dosyadaki başka satırlara dokunulmaz; iptal etiketi mevcut `WorkAggregation_Action_Cancel` — **yerine geçti:** iptal etiketi kısmı K-FU08-8 (Beste, 2026-12-07) ile değişti; ziyaret kaleminde yeni `CrmVisits_Action_Cancel` kullanılır, `WorkAggregation_Action_Cancel` kullanılmaz. K-FU08-1'in önek izni geçerli | Ali, 2026-12-07 |
| K-FU08-2 | İadede raporu olmayan ziyaretler iptal edilsin mi — **KAPANDI: evet**, yeniden açma mekaniği, neden kodu `week_returned`; raporlananlar kalır | Beste, 2026-12-02 |
| K-FU08-3 | `actionDepth: deeplink` kalemde satır içi `cancel` Work Center'da çizilir mi — **KAPANDI (Ali, main'de ölçtü):** çizilir; listede satır menüsünde, detayda "CRM'de tamamla" bağlantısının altındaki kırmızı bölümde. Work Center eylemi derinliğe göre gizlemez. Şart: iptal ana eylem (`primary`) işaretlenmez. Canlıda denenmedi → kabulde Work Center'da canlı deneme | Ali, 2026-12-07 |
| K-FU08-4 | MOD-0023 sonuç uygulayıcısının merkezi denetim kaydı yolu — **KAPANDI (CT ölçümü):** uygulayıcı komut hattı dışında çalışır, emsallerde denetim yok (`WorkflowApprovalCore.cs:420-516`); FU08'de açık yayın (paket §21 notu, AC-24, S-21) | CT, 2026-12-02 |

## İkinci tur (inceleme 9f25cf03 sonrası)

Kaynak: bağımsız inceleme `docs/records/reviews/MOD-0155-FU08/2026-12-07-9f25cf03.md` (F-1…F-15). Her konu için seçenekler
ve tek öneri yazıldı; Beste'nin seçimi CT oturumunda iletildi: dördünde de öneri (a). Bu kayıt push, PR, birleştirme, kod ya da dağıtım
izni değildir.

| # | Konu | Karar | Bulgu | Tarih / sahip |
|---|---|---|---|---|
| K-FU08-5 | `[RequireTokenTenant]` iki yeni sağlayıcı ucunda | (a) MOD-0149 `AC_AR_15` beklenen listesi iki eylemle genişler; öznitelik notu güncellenir; paket Repo Scope satırı. BL-324 kararı genişlemez | F-5 | 2026-12-07, Beste |
| K-FU08-6 | İadede iptal kapsamı | (a) Yalnız bugün ve sonrası, başlamamış (raporsuz) ziyaretler iptal edilir; başlamış ve geçmiş günün ziyaretleri kalır; AC-14 başlamış + geçmiş gün testleri alır | F-6 | 2026-12-07, Beste |
| K-FU08-7 | Workflow sonucunun denetim yolu | (a) Sonuç işaretli iç komutla uygulanır (`ICentralAuditDeclaration`, AUD-001 yol b); AC-24 merkezi denetim kaydı üzerinden ölçülür. K-FU08-4'ün "açık yayın" kararının yerine geçer (K-FU08-4 ölçümü geçerli) | F-8 (F-11'i tamamlar) | 2026-12-07, Beste |
| K-FU08-8 | Work Center iptal etiketi | (a) Yeni `CrmVisits_Action_Cancel` anahtarı 7 dilde (K-FU08-1'in `CrmVisits_` izni içinde); `WorkAggregation_Action_Cancel` ("Görevi iptal et") kullanılmaz; Ali'ye bildirilir | F-12 | 2026-12-07, Beste |

Açık (Ali'ye): **K-FU08-9** — Work Center tarafında üç ölçülmüş boşluk: 9-A neden etiketlerinin dili (köprü
`Accept-Language` iletmez), 9-B Kanban hızlı düğmesinin yıkıcı eyleme düşmesi, 9-C `CRM_VISIT_WI_*` ret metinlerinin
eşlenmesi. Seçenekler ve öneriler paket §18'de.

## Üçüncü tur (Ali cevapları ve sahip onayı, 2026-12-07)

Kaynak: Ali'nin (Work Center / MOD-0024 sahibi) K-FU08-9 cevabı ve Beste'nin onayı — ikisi de CT · CRM oturumunda
iletildi; repoda metin dosyaları yok. Kod ölçümleri `origin/main` 971652cb7'de yeniden yapıldı. Bu kayıt push, PR,
birleştirme, kod ya da dağıtım izni değildir.

| # | Konu | Karar | Bulgu | Tarih / sahip |
|---|---|---|---|---|
| K-FU08-9-A | Neden etiketlerinin dili | Work Center köprüsü (`RemoteWorkItemGateway`) sağlayıcı çağrılarına kullanıcının `Accept-Language` başlığını iletir; başka başlık eklenmez. Değişiklik Ali'de hazırlanıyor (PR gelecek) → paket §18 dış bağımlılığı. CRM iptal nedenlerini `visit-outcome-reason` setinden `{ kind: "display", text }` olarak kullanıcının dilinde gönderir; başlık gelmezse CRM kendi varsayılanını (`en`) kullanır. Paket AC-32: `Accept-Language: tr` → Türkçe etiket; başlıksız → varsayılan. İptal nedeni dilinin canlı kabulü (AC-23) Ali'nin değişikliğine bağlı | F-1 (dil kuyruğu) | 2026-12-07, Ali |
| K-FU08-9-B | Kanban hızlı düğmesi | Work Center Kanban'ı satırla aynı kurala getirir (yıkıcı eylem asla ana değil) — Ali'nin PR #503'ü (testler yeşil, birleşme bekliyor). CRM planlandığı gibi `cancel`'ı `riskLevel: destructive` ile ve `primaryActionCode` göndermeden projekte eder. AC-23 Kanban canlı denemesi yalnız #503 main'e girdikten sonra → paket §18 dış bağımlılığı | F-3 (Kanban kuyruğu) | 2026-12-07, Ali |
| K-FU08-9-C | Ret metinleri | (1) Sürüm çakışmasına ayrı kod eklenmez: 409 ortak `TASK_CONCURRENCY_CONFLICT` `reason_code`'uyla döner (Work Center eşzamanlılık sayar, listeyi yeniler, mesaj 7 dilde var; Platform modül kodunu `IWorkItemActionDispatcher` / `HttpWorkItemActionDispatcher` ile değiştirmeden iletir). CRM'e özgü sürüm çakışması kodu (`CRM_VISIT_WI_VERSION_CONFLICT`) paketten kaldırıldı. (2) Öteki `CRM_VISIT_WI_*` kodları: CRM yalnız `CRM_VISIT_WI_` önekli kod / anahtarları `frontend/Diten.Web/wwwroot/assets/js/Tasks/api.js` `REASON_CODE_MESSAGE_KEYS`'e ve `frontend/Diten.Web/Resources/Views/Tasks/TasksIndex.{en,tr,fr,es,zh,ar,ru}.resx`'e ekleyebilir; başka satıra dokunulmaz. Kabul: anahtar Work Center sayfasında `TasksL10n` ile çözülür (ham anahtar yok) — paket AC-33, S-44 (eksik eşleme → test kırmızı), S-45 (öneksiz satır değişikliği → fark denetimi kırmızı) | F-4 (ret metni kuyruğu) | 2026-12-07, Ali |
| K-FU08-9 teyit | Taşıma ve etiket | Work Center `taskType.cancellationOutcomes`'ı `{ code, label, requiresReason }` olarak değiştirmeden taşır; `CrmVisits_Action_Cancel` (K-FU08-8) kabul | F-1, F-12 | 2026-12-07, Ali |
| K-FU08-10 | Türetilmiş sonuç kurallarının onayı | Onaylandı: geri çekme → hafta `reopened`, kapsamdaki ziyaretler `week_withdrawn` ile iptal; zaman aşımı → `returned` (`approval_timed_out`); görev ayrılığı reddi → `returned` (`crm_visit_plan_week_sod`); hepsi K-FU08-6 kapsamıyla (yalnız bugün ve sonrası, başlamamış, raporsuz). Paket §19'daki "türetilmiş" çekincesi kaldırıldı | F-7 (sonuç tablosu) | 2026-12-07, Beste |

**FU06 ayna notu (MOD-0162-FU06 incelemesi 7286779b F-3).** Paket AC-30 ve S-40 artık sabit "beş eylem" demez: K-11
yerleşim testinin beklenen listesi = MOD-0149'un eylemleri + FU08'in iki eylemi + main'e o ana kadar birleşmiş öteki
dalların eylemleri (MOD-0162-FU06, dal `docs/crm/mod0162-fu06-pack-01`, iki eylem ekler); ikinci birleşen dal listeyi,
dosya başı yorumu (`AccountLookupApiTests.cs:31-33`), testin `<summary>`'sini (`:176-179`, "on no other endpoint") ve
adını (`AC_AR_15_K11_filter_is_on_u1_u3_and_u4_only_and_never_global`, `:181`) birleştirir; `Assert.Equal` listesi
`:199-206`. Karşılıklı birleştirme notu paket §5 ve §18'de.

**İnceleme 9f25cf03 bulgularının kapanışı (bu turla tamamlanan).**

| Bulgu | Kapanış | Pakette nerede |
|---|---|---|
| F-1 (ENGEL) | İkinci turda gövde eşlemesi (`reasonCode` / `note`), `taskType.cancellationOutcomes` ile neden seçimi ve `requiresReason: false` yazılmıştı; açık kalan dil kuyruğu K-FU08-9-A ile kapandı (CRM `Accept-Language`'dan okur, yoksa `en`; köprü değişikliği Ali'de, dış bağımlılık). Ali `cancellationOutcomes`'ın değişmeden taşındığını teyit etti | §4.1 (`taskType` satırı, "Gövde (ölçüldü)", "Etiket dili — KAPANDI"), §12, AC-7, AC-32, AC-23 dil adımı, S-24, S-25, S-46, §18 dış bağımlılık satırı |
| F-3 (ORTA) | İkinci turda `riskLevel: destructive`, `semanticType: cancel`, `requiresConfirmation: true`, `primaryActionCode` yok ve S-22 riskLevel sabotajı yazılmıştı; açık kalan Kanban kuyruğu K-FU08-9-B ile kapandı (Ali PR #503; AC-23 Kanban adımı #503 main'deyken) | §4.1 iptal eylemi tablosu (`riskLevel` satırı), AC-23, AC-25, S-22, §18 dış bağımlılık satırı |

F-4'ün Work Center'daki metin kuyruğu da K-FU08-9-C ile kapandı; yalnız üçüncü halka (`Views/Tasks/_IndexL10n.cshtml` yükü)
izin dışında kaldı → K-FU08-11.

**Açık (Ali'ye): K-FU08-11** — Üçüncü tur ölçümü: Work Center ret metni köprüsünün dört halkası vardır (sunucu sabiti →
`Tasks/api.js` haritası → `Views/Tasks/_IndexL10n.cshtml` yükü → `TasksIndex.{7}.resx`; emsal ölçüm
`frontend/Diten.Web/tests/self-approval-code-bridge.test.js:5-9`, `:30-46`). 9-C izni yükü kapsamaz; yük satırı yoksa
`TasksL10n.t` ham anahtar döndürür (`frontend/Diten.Web/wwwroot/assets/js/Tasks/index.l10n.js:28-40`) ve 9-C'nin kendi
kabul ölçütü geçemez. Sorular: (1) CRM `_IndexL10n.cshtml`'e yalnız `CrmVisitWi*` yük satırlarını ekleyebilir mi; (2) resx
/ yük adı `CrmVisitWi<Ad>` (harita değeri `crmVisitWi<Ad>`) "`CRM_VISIT_WI_` önekli anahtar" izni içinde mi. Öneri: (a)
ikisine de evet; olmazsa (b) Ali bu satırları yazar. Seçenekler paket §18'de.

## Dördüncü tur (inceleme 7b93bfff sonrası, 2026-12-07)

Kaynak: ikinci bağımsız inceleme `docs/records/reviews/MOD-0155-FU08/2026-12-07-7b93bfff.md` (F-16…F-24); kod ölçümleri
`origin/main` 108e6137e. Beste'nin K-FU08-12 seçimi CT · CRM oturumunda iletildi; repoda metin dosyası yok. Bu kayıt push,
PR, birleştirme, kod ya da dağıtım izni değildir.

| # | Konu | Karar | Durum | Bulgu | Tarih / sahip |
|---|---|---|---|---|---|
| K-FU08-12 | CRM okuma izni olmayan Work Center kullanıcısında "crm-visits erişilemiyor" şeridi (Platform her uzak sağlayıcıyı her kullanıcı için çağırır; satırda okuma izni alanı yok — `RemoteWorkItemProviderOptions.cs:20-77`; başarısız yanıt hata kaynağı — `HttpWorkItemProvider.cs:86-91`, `GetMyWorkItemsHandler.cs:139-150`) | **(a)** Platform sağlayıcı satırına (`RemoteWorkItemProviderOptions`) zorunlu okuma izni alanı; Platform `crm-visits`'i yalnız `crm.planned-visit.read` taşıyan kullanıcı için çağırır ve atlanan sağlayıcıyı hata saymaz; CRM projeksiyon ucu `[HasPermission]`'ı korur (çekirdek kural 3 bozulmaz). Platform değişikliği Ali'nin işi → paket §18 dış bağımlılığı; CRM tarafı paket AC-34, S-53. **(b) kayıtlı, seçilmedi:** CRM ucu özniteliği bırakır, izni handler içinde denetler, izinsiz çağırana 200 + boş liste (emsal `ReferenceWorkItemProviderController.cs:63`); "her eylem `[HasPermission]`" kuralına açık istisna gerektirir; yalnız Ali (a)'yı reddederse yeniden açılır | sahip kararı; **Ali'nin teyidi bekleniyor**; F-16 teyide kadar açık | F-16 | 2026-12-07, Beste |

Aynı turda: PR #503 (Kanban hızlı düğmesi, K-FU08-9-B) main'e birleşti (6d496a32c, 2026-12-07); K-FU08-9-B satırındaki
"birleşme bekliyor" ifadesi tarihsel kayıttır, bağımlılık kapandı. F-17…F-24 paket metninde mekanik düzeltmelerle
işlendi (paket §19 "Dördüncü tur"); F-17'deki 503 için yeni kapalı küme kodu `CRM_VISIT_WI_REASON_LIST_UNAVAILABLE`
(K-FU08-9-C'nin `CRM_VISIT_WI_` öneki izni içinde; yeni sahip kararı değil).

## Beşinci tur (Ali cevapları, 2026-12-09)

Kaynak: Ali'nin K-FU08-11 ve K-FU08-12 cevapları, CT · CRM oturumunda Beste tarafından iletildi (2026-12-09); repoda
metin dosyası yok. Kod ölçümleri `origin/main` a728bdab6. Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir.

| # | Karar | Durum | Paket | Tarih / sahip |
|---|---|---|---|---|
| K-FU08-11 | **Evet, ekleyebilir.** (1) CRM ekibi `Views/Tasks/_IndexL10n.cshtml` dosyasına yalnız `CrmVisitWi*` ile başlayan yük satırlarını ekler; başka satıra dokunulmaz. (2) resx ve yük adlarının `CrmVisitWi<Ad>` biçimi (haritadaki değer `crmVisitWi<Ad>`) daha önce verilen `CRM_VISIT_WI_` izninin (K-FU08-9-C) içindedir. Şart: değişiklik PR'da Ali'nin incelemesinden geçer | kapalı | §2, §5, §6, §7, §11.3, AC-33, S-45 | 2026-12-09, Ali |
| K-FU08-12 | **(a) Platform'da yapıldı, PR #518 main'de** (21cfe090a). Uzak sağlayıcı satırında `RequiredPermission` alanı var (`RemoteWorkItemProviderOptions.cs:91`); izni olmayan kullanıcı için kaynak çağrılmaz ve hata sayılmaz, şerit çıkmaz (`HttpWorkItemProvider.cs:94-111`). Alan var olan satırlar bozulmasın diye isteğe bağlıdır; **`crm-visits` satırında zorunludur** → paket AC-35 (kabul ölçütü), S-54. Platform ayarlarında bugün `crm-visits` satırı yok; satırı kimin ekleyeceğini Ali ayrıca bildirecek. CRM ucundaki `[HasPermission]` kalır | kapalı; F-16 kapandı; satır yazımı dış bağımlılık | §2, §3.1, §7, §13, §14, §18, AC-34, AC-35, S-54 | 2026-12-07 Beste (a) · 2026-12-09 Ali teyidi |

Aynı ölçümde: PR #518 köprünün kullanıcının `Accept-Language` başlığını iletmesini de (K-FU08-9-A) main'e getirdi
(`RemoteWorkItemGateway.cs:137-140`); AC-23'ün dil adımı artık denenebilir.
