# Saha temsilcisi rolü ve canlı test kullanıcısı (A05-3.1, A20-8) — 2026-12-07

> **Düzeltme (2026-12-21):** `crm.contact.create`, `crm.account-contact.manage` ve `crm.account.update` §1'den §2'ye taşındı. Kaynak: K-DCR-1 (`docs/records/decisions/2026-12/crm-rep-account-contact-proposal-approval-decision-01.md`) — 17 Aralık toplantı kararı; CRM sahibi üç anahtarı canlıdaki `CrmUser` rolünden 18 Aralık'ta kaldırdı. K-CC-1 (2026-12-10) geri alındı. Mobil: öneri akışı gelene kadar temsilciye müşteri / kişi ekleme ve düzenleme düğmeleri gösterilmez.

> **Kimden:** CRM (CT). **Kime:** mobil ekip (Android ve iOS) ve canlı kiracının yöneticisi.
>
> **Kaynak:** "Mobil Backend Beklentileri" rev 16 §3.15 (A05-3.1, A20-8); sahip kararları 2026-12-07 (A20-6a, A20-6b, W5).
> **Ölçülen kod:** `origin/main` @ `84b0713e4` (her anahtarın main'de tanımlı olduğu doğrulandı). Canlı roldeki **bugünkü** izinler ölçülmedi: giriş gerektirir.
>
> **Kim uygular:** canlı kiracıda rolü kiracı yöneticisi Rol Yönetimi ekranından günceller. CT canlı role yazmaz; betik çalıştırılmaz. Canlıda temsilci rolü olarak `CrmUser` kullanılıyor (WP-CRM-MOBILE-REQ-2026-10-21 kararı: ayrı rol açılmaz).

## 1. Temsilci rolünde olması gereken anahtarlar

| Alan | Anahtar | Ne açar | Kaynak |
|---|---|---|---|
| Planlı ziyaret | `crm.planned-visit.read` | Planlı ziyaret listesi ve ayrıntısı | W2 |
| | `crm.planned-visit.manage` | Oluştur, düzenle, iptal, arşiv | W2 |
| | `crm.planned-visit.confirm` | Ziyareti onayla | W2 |
| Hafta planı | `crm.visit-plan.read` | Takvim (`visit-workspace/calendar`), kendi kurumları ve doktorları, oturum okuma | W2 / FU02 |
| | `crm.visit-plan.generate` | Hafta önizlemesi, oturum güncelleme | FU02 |
| | `crm.visit-plan.apply` | Haftayı uygula / onayla, yeniden planla | FU02 |
| Ziyaret yürütme | `crm.visit-execution.read` | Yürütme kaydı, özet, sözleşme, fotoğraf ve imza okuma | W3 |
| | `crm.visit-execution.record` | Başlat, QR denetimi, yakalama, imza, bitir | W3 / W3E |
| Ziyaret raporu | `crm.visit-report.read` | Rapor okuma, sunum (`visit-presentation`), çalışma alanı sözleşmesi ve nedenler | W1 / W4 |
| | `crm.visit-report.record` | Rapor yaz | W1 / W4 |
| | `crm.visit-report.amend` | 60 dakikalık düzeltme penceresi | W4 |
| | `crm.visit-report.read-aggregate` | Rakip kullanım sayıları — **karar A20-6b (2026-12-07)**. Not: ekibin tamamının sayılarını açar | W4 |
| Ziyaret kanıtı | `platform.document-repository.visit-evidence.read` | Başlangıç fotoğrafı ve imzayı okuma | W3E |
| | `platform.document-repository.visit-evidence.write` | Fotoğraf, hekim imzası **ve ön sipariş imzası** yazma (yoksa ön sipariş imzası 400 `pre_order_store_unavailable`) | W3E / W6 |
| Ürün | `mdm.gskus.read` | Ürün (GSKU) okuma | MDM |
| | `mdm.global-products.read` | Global ürün okuma | MDM |
| Müşteri | `crm.account.read` | Müşteri listesi ve ayrıntısı | MOD-0149 |
| | `crm.contact.read` | Kişi (doktor) | MOD-0150 |
| | `crm.account-contact.read` | Müşteri ↔ kişi bağı | MOD-0150 |
| Doküman | `crm.knowledge.read` | Katalog; DOC-2 uçları gelince dosya indirme | DOC-2 |
| Ön sipariş | `commercial.pre-orders.read` | Kendi ve ekibinin siparişleri | W6 |
| | `commercial.pre-orders.create` | Taslak oluştur, güncelle, kopyala | W6 |
| | `commercial.pre-orders.submit` | İmza ve gönder | W6 |
| | `commercial.pre-orders.cancel` | İptal | W6 |
| | `platform.workflow.instances.start` | Gönderimde onay iş akışını başlatma (yoksa 403 `pre_order_workflow_unavailable`) | W6 |
| | `platform.workflow.instances.view` | İş akışı durumunu görme | W6 |
| Bildirim | `crm.visit-notifications.read` | Gönderilen ziyaret e-postaları listesi ve ayrıntısı — **karar W5 (2026-12-07)** | W5 |
| Ortak ziyaretçi | `platform.meetings.create` | Ortak ziyaretçi araması (`api/v1/meetings/lookups/attendees`) — **karar A20-6a (2026-12-07)** | A20-6a |
| Yan etki | `pvg.case-intake-triage.create` | Yan etki (advers olay) ön bildirimi | B-5.2 |

## 2. Temsilciye verilmeyecek anahtarlar

| Anahtar | Neden |
|---|---|
| `crm.visit-notifications.settings.manage` | Kiracıdaki bütün bildirim satırlarını ve ayar yazmayı açar |
| `crm.visit-plan.read-all`, `commercial.pre-orders.read-all` | Bütün temsilcilerin verisini açar (yönetici / merkez rolü) |
| `commercial.pre-orders.approve`, `commercial.pre-orders.record-depot-response`, `commercial.pre-orders.retry-transmission`, `commercial.pre-orders.export` | Onaylayıcı ve operasyon işleri |
| `crm.visit-evidence-policy.manage` | Kanıt politikası kiracı ayarıdır |
| `crm.knowledge.manage` | İçerik yazma |
| `crm.knowledge.path.read`, `crm.knowledge.path.manage`, `crm.knowledge.path.publish` | Lansmanı yapılmamış, ileride geçerli olacak yayımlanmış içeriği açar (MLR inceleyicisi ve yol yazarı rolü; MOD-0162-FU06 K-FU06-19) |
| `crm.territory.read` | Kampanya okuma uçları `crm.campaign.read` yerine bu yedek anahtarla korunuyor (`CampaignPermissions.cs:22`); temsilciye verilirse kampanyalar doğrudan okunur — temsilci kampanya görmez kapısı (MOD-0155-FU10). Ziyaret sıklık politikası okuma uçları da (`api/crm/visit-frequency-policies`, `/resolve`, `/{policyId}`, `/{policyId}/analysis`) aynı yedekle korunur ve politikanın `CampaignId` / `SegmentId`'sini döndürür; `/resolve` `campaignId` / `segmentId` sorgusu alır (`VisitFrequencyPoliciesController.cs:20-23`, `:43-96`; MOD-0155-FU10 inceleme F-3). Asıl düzeltme MOD-0165-FU-RBAC |
| `crm.visit-content.preview` | `POST api/crm/visit-content/preview` yanıtı strateji şablonu kimliğini (`StrategyTemplateId`) döndürüyor; temsilci oyun / şablon görmez kapısı (MOD-0155-FU10 K-FU10-8). Anahtar bir gün temsilciye verilecekse önce alan yanıttan çıkarılır |
| `crm.visit-performance.read-team` | Henüz yok (P-1 ile gelecek); yalnız ekip yöneticisine verilecek |
| `crm.contact.create`, `crm.account-contact.manage`, `crm.account.update` | K-DCR-1 (2026-12-17/18): öneri bölge yöneticisi onayına gider; doğrudan ekleme/düzenleme yok |

## 3. Canlı test kullanıcısı (A20-8)

Temsilci rolünde (`CrmUser`) bir test hesabı açılır; bilgileri mobil ekibe **güvenli kanaldan** verilir (bu belgeye ya da sohbete yazılmaz). Hesapta şunlar hazır olmalı:

| # | Veri | Neden |
|---|---|---|
| 1 | Bugün için onaylı bir planlı ziyaret (fiziksel, `kind=inPerson`) | Başlatma, QR, konum, fotoğraf |
| 2 | Bugün için uzaktan bir ziyaret (`kind=remote`) | A20-9 ve uzaktan fotoğraf muafiyeti geldiğinde kontrol |
| 3 | Dün planlanmış, 48 saati dolmamış, raporu yazılmamış bir ziyaret (`report_missing`) | Rapor ve süre |
| 4 | Taslak bir hafta, planlama oturumu ve aktif dönem | Hafta planı akışı |
| 5 | Planlanan ürün için onaylı sunum içeriği (yayımlanmış içerik zinciri) | Sunum ve "Doktora göster" |
| 6 | Temsilcinin bölgesinde bir eczane ve bir depo müşterisi, fiyat listesi yayımlanmış | Ön sipariş (W6) |
| 7 | Gönderimde onay verecek bir yönetici (pozisyon bağlı) | Ön sipariş onay iş akışı |
| 8 | Yayımlanmış en az bir PDF içerik | Katalog ve DOC-2 |
| 9 | Kiracının qrMode değeri ve bir müşteride etkin QR kodu | W3E |
| 10 | Atanmış bir eğitim ve bir anket | L-2 / L-3 — **bugün backend'de yok**; Faz H'ye kalır |
| 11 | Depo rolleri ve görevleri (A20-3), `hcm.*` izinleri | CRM dışı; ilgili modül sahibi |

Kabul ölçütü (A05-3.1): bu liste mobil ekibe yazılı verildi ve canlı rolde uygulandı. Uygulandığında kiracı yöneticisi rolün izin listesinin ekran görüntüsünü ya da dışa aktarımını paylaşır.
