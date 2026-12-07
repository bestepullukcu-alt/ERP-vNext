---
status: kayıt — sahip kararları alındı (Beste, 2026-12-02); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-02
module: MOD-0155
work_packages: MOD-0155-FU08 (Ziyaretlerin Work Center sağlayıcısı ve hafta planı yönetici onayı) — taslak paket
decision_ids: T8-1, T8-2, T8-3, T8-4, T8-5, T8-6, T8-AYAR (kapalı); K-FU08-2, K-FU08-4 (kapalı 2026-12-02); K-FU08-1, K-FU08-3 (kapalı 2026-12-07, Ali); K-FU08-5, K-FU08-6, K-FU08-7, K-FU08-8 (kilitli 2026-12-07, Beste — ikinci tur); K-FU08-9 (açık, Ali — pakette §18)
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

## Açık (paket §18'de izlenir) — bu tablodaki dört madde KAPALI (2026-12-07); kalan tek açık K-FU08-9, aşağıda

| # | Soru | Kime |
|---|---|---|
| K-FU08-1 | `CrmVisits_*` anahtarları WorkCenterNextIndex resx'ine CRM tarafından eklenebilir mi (XMC-001) — **KAPANDI: evet** ("Evet, eklesin"): yalnız `CrmVisits_` önekli anahtarlar, 7 dilin hepsinde; dosyadaki başka satırlara dokunulmaz; iptal etiketi mevcut `WorkAggregation_Action_Cancel` | Ali, 2026-12-07 |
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
