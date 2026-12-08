# Mobil notu — Ziyaret bildirimleri (W5, "Gönderilen ziyaret e-postaları"): sözleşme eki (2026-12-07)

> **Kimden:** CRM (CT). **Kime:** mobil ekip (Android ve iOS).
>
> **Ölçülen kod:** `origin/main` = `84b0713e42f17c29b3bf74f2d26518c8999f7da7` (2026-12-07). Kanıtlar `KISALTMA:satır` biçiminde (§0).
>
> **Önceki not:** W5 için ayrı bir mobil not **yok**. W5 yalnız 2026-10-23 karşılaştırma isteminin §5 bölümünde kısa geçiyor (`PAR:240-266`) ve temsilci anahtar listesinde var (`PAR:358`). Bu not o bölümü **tamamlar**. §1'de neyin eksik olduğu, §2–§7'de tam sözleşme var.
>
> **Sahip kararı (bugün):** temsilci bu listeyi görecek; temsilci rolüne `crm.visit-notifications.read` verilecek.

## Kararlar (sahip, 2026-12-07) — AÇIK noktalara

| AÇIK | Karar | Ne zaman |
|---|---|---|
| AÇIK-1 Ayar okuması posta adreslerini gösteriyor | Mobil `GET /settings` ucunu çağırmaz. Backend, `settings.manage` izni olmayan kullanıcıya PV / MSL adreslerini maskeler | Faz C paketi |
| AÇIK-2 Rol hibesi | Temsilciye yalnız `crm.visit-notifications.read`; canlıda kiracı yöneticisi uygular | `ROL-VE-TEST-KULLANICISI.md` |
| AÇIK-3 Zarf sırası | Sıra değiştirilmez; kodu konumundan değil biçiminden tanıyın (`MOBILE-ANSWERS-2026-12-07.md` soru 10) | Şimdi |
| AÇIK-4 Temsilciye anlık bildirim / push | Açık ürün kararı; bugün kapsam dışı | — |
| AÇIK-5 / AÇIK-6 Advers olay notu | Temsilci kendi yazdığı notu görmeye devam eder; W5-AE main'e gelince yeniden bakılır | — |

## 0. Kısaltmalar (hepsi `origin/main` üzerinde)

| Kısaltma | Dosya |
|---|---|
| VNC | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/VisitNotificationsController.cs` |
| VN | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitNotifications/VisitNotifications.cs` |
| VNE | `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/VisitNotification.cs` |
| VNR | `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/VisitNotificationRepository.cs` |
| SCOPE | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitEvidenceFlags/VisitEvidenceFlagsHandlers.cs` |
| WAC | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` |
| VEC | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/VisitExecutionContract.cs` |
| MYN | `services/Diten.Platform/src/Diten.Platform.API/Controllers/MyNotificationsController.cs` |
| UNC / GMN | `services/Diten.Platform/src/Diten.Platform.Application/Features/Notifications/UserNotificationContracts.cs` / `…/Notifications/Handlers/QueryHandlers/GetMyNotificationsHandler.cs` |
| IEDS | `services/Diten.Platform/src/Diten.Platform.Application/Features/Notifications/Services/InternalEventDispatchService.cs` |
| TNS / NPF | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskNotificationService.cs` / `…/Features/Notifications/Services/NotificationPermanentFailureEffects.cs` |
| MANI | `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` |
| GRANT / MTX | `scripts/rbac/grant_w5_visit_notifications_97c5.py` / `scripts/rbac/w6_cfg_role_matrix.json` |
| OCE | `gateway/Diten.ApiGateway/ocelot.json` |
| WP5 / PAR | `execution/domains/commercial-suite/work-packs/WP-VW-W5-notifications.md` / `execution/domains/commercial-suite/work-packs/mobile/2026-10-23-parity-check/MOBILE-PARITY-CHECK-2026-10-23.md` |

## 1. 2026-10-23 notunda (§5) eksik ya da yanlış olanlar

| # | Eksik / yanlış | Doğrusu (`origin/main`) | Kanıt |
|---|---|---|---|
| 1 | Liste yanıtı `{items[…]}` diye yazılmış | `{ items, total, page, pageSize }` | `VN:736` |
| 2 | Satır alanlarında `resourceId` ve `notes` yok | var: `resourceId`, `notes[]` | `VN:732-734` |
| 3 | Sorguda `pageSize` yok | var: 1–100, varsayılan 25. **Aralık dışı değer 400 döner, kırpılmaz** | `VNC:37`, `VN:59-60`, `VN:782-789` |
| 4 | Ayrıntı yanıtının biçimi yok ("alıcı rolleri, değişkenler") | `{ row, recipients[], resolved[], variables{}, lastError }` (§3.3) | `VN:740-742` |
| 5 | Ayar yanıtında yalnız `{pvEmail, mslEmail, overdueReminders, reportSummary, version}` | + `isDefault`, `updatedAt`, `updatedBy`, `updatedByName` | `VN:570-575` |
| 6 | Okuma izni olarak yalnız `.read` | liste, ayrıntı ve ayar okuması `.read` **ya da** `.settings.manage` ile açılır; yazma yalnız `.settings.manage` | `VNC:31-57` |
| 7 | Hata kodları yok | §5 | `VN:34-39` |
| 8 | Zarf sırası yazılmamış; ortak kural "ziyaret uçları `[mesaj, kod]`" (`PAR:44`) | **Bu modülde karışık:** 400 / 404 `[kod, mesaj]`, 403 / 409 `[mesaj, kod]` (§5) | `WAC:74`, `VNC:59-63`, `VN:721-723` |
| 9 | Platform gelen kutusu (`api/v1/notifications`) ile ilişki ve push anlatılmamış | §6 | — |
| 10 | Eski (tireli) olay kodları anlatılmamış | eski kodla süzgeç de çalışır; yanıtta hep bugünkü kod döner | `VNE:127-136`, `VN:784`, `VN:830` |

Durum değerleri, olay kodları ve "e-posta adresi asla dönmez" kuralı 2026-10-23 notunda doğruydu ve değişmedi.

## 2. Ne oluyor (kısa)

- **CRM yalnız e-posta gönderir.** Gönderim Platform'un iç ucundan (`api/internal/notifications/events/dispatch`) yapılır. CRM her gönderimi kendi kayıt satırına yazar (`crm_visit_notifications`). Liste bu kayıttan okunur (`VN:19-24`, `VNE:3-12`).
- **Olaylar ve alıcılar** (`VN:339-417`):

| Olay kodu | Ne zaman | Kime | Bilgi (cc) |
|---|---|---|---|
| `crm.visitreport.submitted` | tamamlanmış ziyaret raporu gönderilince; kiracı ayarı `reportSummary` açıksa | temsilcinin yöneticisi | — |
| `crm.visitreport.adverseevent` | raporda advers olay = Evet (ayar kapatamaz) | PV posta kutusu | yönetici |
| `crm.visitreport.offlabelrequest` | raporda endikasyon dışı talep = Evet (yalnız hekim raporu) | MSL posta kutusu | yönetici |
| `crm.visitreport.overdue` | 48 saatlik rapor süresi doldu (zamanlayıcı; `overdueReminders` açıksa) | yönetici | — |

- Kodlar `VNE:113-120`'de. Posta kutusu adresi boşsa e-posta yalnız yöneticiye gider ve satıra `pv-route-pending` / `msl-route-pending` notu düşer (`VN:246-266`).
- **Temsilci hiçbir olayın alıcısı değildir.** Temsilci yalnız kendi ziyaretleri için **kimlere ne gittiğini** görür. Yanıt adresi temsilcidir (`VN:269-272`).
- Aynı rapor için aynı olay bir kez gönderilir (tekil kayıt) (`VNE:5-7`, `VN:124-126`). Başarısız gönderim en çok 5 kez yeniden denenir: 5, 10, 20, 40 dk (`VN:45-48`, `VN:183-198`).

## 3. Uç sözleşmesi (`api/crm/visit-notifications`)

Gateway rotası: `/api/crm/visit-notifications` (GET) ve `/{everything}` (GET, PUT); CRM'e (5061) gider (`OCE:3580-3612`).

| Yöntem / yol | Gövde / sorgu | İzin | Mobil temsilci | Kanıt |
|---|---|---|---|---|
| `GET /` | `from`, `to` (`yyyy-MM-dd`), `eventCode`, `status`, `resourceId`, `page`, `pageSize` | `crm.visit-notifications.read` **veya** `crm.visit-notifications.settings.manage` | **evet** | `VNC:35-40` |
| `GET /{id}` | — | aynı | **evet** (önizleme) | `VNC:42-46` |
| `GET /settings` | — | aynı | **hayır önerilir** (→ AÇIK-1) | `VNC:48-52` |
| `PUT /settings` | §3.4 | yalnız `crm.visit-notifications.settings.manage` | hayır | `VNC:54-57` |

### 3.1 Görünürlük

Kapsam `VN:770-773` ve `SCOPE:54-80` ile belirlenir:

| Kim | Ne görür |
|---|---|
| `.settings.manage` sahibi | kiracının tüm satırları |
| Diğerleri (temsilci dahil) | **kendi** satırları (`resourceId` = kendi kullanıcı kimliği) + bölge ekibindeki temsilcilerin satırları |

- Ekip, çağıranın bugünkü bölge düğümleri ve alt düğümlerinde aktif birincil ataması olanlardır (`SCOPE:54-80`, özellikle `SCOPE:78`).
- Bölge yöneticisi olmayan temsilci yalnız kendini görür.
- Kapsam dışı `resourceId` süzgeci → **boş sayfa** (`items:[]`, `total:0`), hata yok (`VN:795-798`).
- Kapsam dışı ya da başka kiracının `{id}` değeri → **404 `visit_notification_not_found`** (`VN:815-820`).

### 3.2 Liste `GET /`

**Sorgu kuralları** (aykırıysa **400 `visit_notification_invalid`**) (`VN:782-789`):

| Parametre | Kural |
|---|---|
| `page` | ≥ 1, varsayılan 1 |
| `pageSize` | 1–100, varsayılan 25 |
| `from`, `to` | `from` ≤ `to`; **ziyaret tarihine** (`visitDate`) göre, iki uç dahil (`VNR:65-66`) |
| `eventCode` | §2'deki dört koddan biri; eski tireli kod da kabul edilir (`VNE:127-136`) |
| `status` | `queued` \| `sent` \| `failed` \| `no-recipient` \| `route-pending` (`VNE:146-157`); büyük / küçük harf duyarlı, küçük harf gönderin |
| `resourceId` | temsilci kullanıcı kimliği (metin) |

Sıra: oluşturma zamanı azalan (`VNR:73`).

**Yanıt** `VisitNotificationPageDto` = `{ items, total, page, pageSize }` (`VN:736`). Satır alanları (`VN:732-734`, `VN:829-832`):

| Alan | Tür | Not |
|---|---|---|
| `id` | Guid | |
| `eventCode` | string | hep bugünkü (tiresiz) kod |
| `status` | string | `queued`: gönderiliyor · `sent`: posta servisine teslim edildi · `failed`: yeniden denenecek / denemeler bitti · `no-recipient`: alıcı çözülemedi (ör. yönetici yok) · `route-pending`: PV / MSL adresi tanımlı değil, yalnız yöneticiye gitti (`VN:183-218`) |
| `plannedVisitId` | Guid | |
| `visitReportId` | Guid? | `overdue` olayında null (`VN:410-411`, `VN:466`) |
| `resourceId` | string | temsilci |
| `resourceName` | string? | e-postadaki `repName`, yoksa bölge atamasındaki ad, o da yoksa kimlik |
| `visitDate` | `yyyy-MM-dd` | |
| `createdAt`, `sentAt` | ISO zaman | `sentAt` teslimde dolar |
| `attempts` | int | |
| `notes[]` | string[] | `pv-route-pending`, `msl-route-pending`, `platform-unavailable`, `platform-uncertain`, `attempts-exhausted` (`VNE:178-188`) |

### 3.3 Ayrıntı (önizleme) `GET /{id}`

`VisitNotificationDetailDto` (`VN:740-742`, `VN:822-826`):

| Alan | İçerik |
|---|---|
| `row` | §3.2'deki satır |
| `recipients[]` | `{ role (to\|cc), kind (line-manager\|user\|mailbox), userId, mailbox (pv\|msl) }`: alıcı **tarifi** (`VNE:68-81`, `VNE:159-176`) |
| `resolved[]` | `{ role, userId, via (direct\|line-manager\|manager-chain\|email) }`: Platform'un çözdüğü alıcılar; posta kutusu için `userId` boş, `via:"email"` (`VNE:83-90`) |
| `variables{}` | e-posta değişkenleri, aşağıda |
| `lastError` | son hata metni ya da null |

**E-posta adresi hiçbir alanda dönmez** (`VNE:8-9`).

**Değişkenler** (`VN:428-441`):
- Ortak: `repName`, `doctorName`, `institutionName`, `visitDate`, `reportUrl`.
- `submitted` ek olarak: `products`, `note`, `adverseEvent` ("true" \| "false"), `offLabelRequest`, `followUpDate` (`VN:355-362`).
- `adverseevent` ek olarak: `products`, `adverseEventNote` (`VN:373-377`).
- `offlabelrequest` ek olarak: `products` (`VN:387`).
- `overdue` ek olarak: `deadline` (ISO, UTC) (`VN:406-409`).

`reportUrl` bir **Web** bağlantısıdır (`VN:471-476`); mobilde açmak yerine `plannedVisitId` ile kendi rapor ekranınızı açın.

### 3.4 Ayarlar `GET /settings`, `PUT /settings` (mobil için yalnız bilgi)

- **Yanıt** `{ pvEmail, mslEmail, overdueReminders, reportSummary, version, isDefault, updatedAt, updatedBy, updatedByName }` (`VN:570-575`). Kayıt yoksa varsayılanlar döner: `null, null, true, true, 0, isDefault:true` (`VN:622-626`).
- **PUT gövdesi** `{ pvEmail?, mslEmail?, overdueReminders?, reportSummary?, expectedVersion }` (`VN:577-578`):
  - gönderilmeyen alan korunur; e-posta alanına `""` göndermek onu siler (`VN:673`, `VN:701-704`);
  - adres tek bir adres olmalı, ≤ 254 karakter (`VN:592-618`);
  - `expectedVersion`: kayıt yokken `null` ya da `0`; varken mevcut sürüm. Uymazsa 409 (`VN:694-697`).
- Ayar değişikliği denetim kaydına yazılır; adres yazılmaz (`VN:714-717`).

## 4. İzinler

- Anahtarlar: `crm.visit-notifications.read` ve `crm.visit-notifications.settings.manage` (`VN:26-32`). **Başka anahtar yok.**
- Temsilcinin listesi, ayrıntısı (ve ayar okuması) için **yalnız `.read` yeter** (`VNC:31-33`).
- Platform menü kaydı: sayfa `CRM_VISIT_NOTIFICATIONS`, eylem `SETTINGS_MANAGE` (`MANI:305-307`).
- **Rol durumu:**
  - Hibe betiğinde temsilci rolü isteğe bağlı bir seçenek (`--rep-role`) (`GRANT:4-10`).
  - W6 rol matrisindeki `CrmUser` anahtarlarında `crm.visit-notifications.read` **yok** (`MTX:18-33`).
  - Bugünkü sahip kararıyla temsilci rolüne bu anahtar eklenecek (→ AÇIK-2).
- `.settings.manage` temsilciye **verilmez**: o anahtar kiracının bütün satırlarını açar (`VN:770-773`).
- **İki farklı 403:**
  - Anahtar yoksa liste, ayrıntı ve ayar okuması **gövdeli 403** döner: `["Reading the visit notifications needs crm.visit-notifications.read or .settings.manage.", "permission_denied"]` (`VNC:59-63`).
  - `PUT /settings` ise politika ile korunur; anahtar yoksa **gövdesiz 403** döner (`VNC:55`).

## 5. Hatalar ve zarf

Zarf `{ data, errors[], statusCode, isSuccessful }`. **Bu modülde sıra koda göre değişir.** Kodu konumdan değil, bilinen kod listesinden eşleyin.

| HTTP | `errors` | Ne zaman | Kanıt |
|---|---|---|---|
| 400 | `["visit_notification_invalid", mesaj]` (**kod önce**) | sayfa / tarih / olay / durum kuralı | `VN:787-788`, `WAC:74` |
| 400 | `["visit_notification_email_invalid", mesaj]` (kod önce) | (ayar PUT) geçersiz adres | `VN:684-685` |
| 400 | `[mesaj]` (**kod yok**) | kiracı bağlamı yok | `VN:655-656`, `VN:779` |
| 403 | `[mesaj, "permission_denied"]` (**kod sonra**) | okuma anahtarı yok | `VNC:59-63` |
| 403 | gövde yok | `PUT /settings`, anahtar yok | `VNC:55` |
| 404 | `["visit_notification_not_found", "Not found."]` (kod önce) | yok, başka kiracının ya da kapsam dışı | `VN:817-820` |
| 409 | `[mesaj, "visit_execution_concurrency_conflict"]` (**kod sonra**) | (ayar PUT) sürüm çakışması | `VN:721-723`, `VEC:39` |

Bu karışıklık backend tarafında bir tutarsızlıktır (→ AÇIK-3).

## 6. Platform gelen kutusu (`api/v1/notifications`) ile farkı

| | CRM `api/crm/visit-notifications` | Platform `api/v1/notifications` |
|---|---|---|
| Nedir | **Gönderilmiş ziyaret e-postalarının kaydı** ("kime ne gitti") | **Kullanıcının kendi uygulama içi bildirimleri** (zil) |
| Kimin satırları | ziyaretin temsilcisi; alıcı temsilci değildir | yalnız çağıranın kendisi; kullanıcı kimliği hiçbir biçimde alınmaz |
| İzin | `crm.visit-notifications.read` | izin anahtarı yok, yalnız oturum (`[Authorize]`) |
| Uçlar | `GET /`, `GET /{id}` (+ ayarlar) | `GET ?page&pageSize` (varsayılan 20; aralık dışı değer **kırpılır**, en çok 100), `POST /{id}/read`, `POST /read-all` |
| Yanıt | §3.2 / §3.3 | `{ items[{ id, eventCode, title, body, targetUrl, severity, createdAt, readAt, isRead }], unreadCount, page, pageSize }`; okunmamışlar önce, sonra en yeni |
| Kim yazar | CRM ziyaret raporu ve zamanlayıcı | Platform Görev (Task) bildirimleri ve toplantı daveti teslim edilemedi bildirimi |
| Kanıt | `VNC:10-19`, `VNE:3-12` | `MYN:35-74`, `MYN:43-48`, `GMN:23`, `GMN:54-55`, `UNC:16-42`, `TNS:429-440`, `NPF:304-316` |

- **Çift kayıt yok:** CRM'in kullandığı iç gönderim yalnız **e-posta** kuyruğuna yazar (`IEDS:103-104`, `IEDS:364-401`; dosyada kullanıcı bildirimi deposu yok). Gelen kutusuna satır ekleyen yalnız Görev bildirimleri (`TNS:429-440`) ve toplantı daveti teslim edilemedi bildirimidir (`NPF:25`, `NPF:304-316`). Bu yüzden ziyaret e-postaları zilde görünmez. Zildeki bir öğe de bu listede görünmez.
- **Ne nereye:**
  - "Raporum yöneticime / PV'ye gitti mi?" → **CRM listesi**.
  - "Bana atanmış bir görev var / okunmamış bildirimim var" → **Platform gelen kutusu**.
  - Bu liste yalnız dört ziyaret raporu olayını taşır (`VNE:113-120`). Ön sipariş (W6) gibi başka CRM e-postaları burada görünmez. CRM'in yalnız Platform iç gönderimini kullanması kararı: `WP5:11` (K-N1).
- **Push yok:** depoda mobil push altyapısı (FCM / cihaz kaydı) bulunamadı (`services/`, `gateway/` taraması, 2026-12-07). Mobil iki kaynağı da çekerek (poll) okur. → AÇIK-4

## 7. Örnek istek / yanıt

Değerler örnektir; alan adları koddaki gibidir.

```http
GET /api/crm/visit-notifications?from=2026-12-01&to=2026-12-07&page=1&pageSize=25   (Authorization: Bearer …)
→ 200 { "data": { "items": [ {
          "id": "5a0e…", "eventCode": "crm.visitreport.adverseevent", "status": "sent",
          "plannedVisitId": "7ff6…", "visitReportId": "b19c…", "resourceId": "3c2d…", "resourceName": "Ali Temsilci",
          "visitDate": "2026-12-05", "createdAt": "2026-12-05T11:20:03+00:00", "sentAt": "2026-12-05T11:20:04+00:00",
          "attempts": 1, "notes": [] } ],
        "total": 1, "page": 1, "pageSize": 25 }, "statusCode": 200, "isSuccessful": true, "errors": null }

GET /api/crm/visit-notifications/5a0e…
→ 200 { "data": {
          "row": { …yukarıdaki satır… },
          "recipients": [ { "role": "to", "kind": "mailbox", "userId": null, "mailbox": "pv" },
                          { "role": "cc", "kind": "line-manager", "userId": "3c2d…", "mailbox": null } ],
          "resolved":   [ { "role": "to", "userId": null, "via": "email" },
                          { "role": "cc", "userId": "9e41…", "via": "line-manager" } ],
          "variables": { "repName": "Ali Temsilci", "doctorName": "Dr. …", "institutionName": "…", "visitDate": "2026-12-05",
                         "reportUrl": "https://…", "products": "GP-000000000063", "adverseEventNote": "…" },
          "lastError": null }, … }

GET /api/crm/visit-notifications?pageSize=500
→ 400 { "errors": [ "visit_notification_invalid", "page ≥ 1, pageSize 1–100, from ≤ to, eventCode / status from their lists." ], "statusCode": 400, … }

GET /api/crm/visit-notifications          // anahtar yok
→ 403 { "errors": [ "Reading the visit notifications needs crm.visit-notifications.read or .settings.manage.", "permission_denied" ], "statusCode": 403, … }
```

Kaynaklar: `VN:732-742`, `VN:787-788`, `VNC:59-63`; değişken adları `VN:428-441`, `VN:373-377`.

## 8. AÇIK noktalar

- **AÇIK-1 — Ayar okuması posta kutusu adreslerini gösterir.** `GET /settings` `.read` ile açık ve `pvEmail` / `mslEmail` adreslerini döndürür (`VNC:48-52`, `VN:622-626`). Temsilciye `.read` verilince temsilci de bu adresleri okuyabilir. Öneri: mobil bu ucu çağırmasın. Backend'in `.read` için adresi maskelemesi gerekir mi? Sahip / KVKK kararı gerekir.
- **AÇIK-2 — Rol hibesi.** `crm.visit-notifications.read` bugün `CrmUser` matrisinde yok (`MTX:18-33`). Hibe betiğinde temsilci rolü isteğe bağlı (`GRANT:9-10`). Bugünkü karar kimin hangi betikle (yerel geliştirme kiracısı / canlı kiracı) uygulayacağını söylemiyor.
- **AÇIK-3 — Zarf sırası tutarsız.** 400 / 404 `[kod, mesaj]`, 403 / 409 `[mesaj, kod]`, kiracı hatası yalnız `[mesaj]` (§5). Backend tek sıraya çekilsin mi? Mobil şimdilik kodu bilinen listeyle eşlemeli.
- **AÇIK-4 — Push ve temsilciye bildirim yok.** Temsilci hiçbir olayın alıcısı değil (§2). Platform gelen kutusuna ziyaret olayı yazılmıyor (§6). Push altyapısı yok. Temsilcinin "raporun yöneticiye gitti / PV'ye gitti" bilgisini anında alması isteniyorsa yeni bir iş gerekir. Ürün kararı gerekir.
- **AÇIK-5 — Advers olay akışı değişecek (W5-AE).** 2026-10-21 PV kararları (rapordan bağımsız "Advers olay bildir", farkına varma anı, şüpheli ürün, CRM'in notu saklamaması) `origin/main`'de **yok**. Kodda yalnız rapordaki `adverseEvent` / `adverseEventNote` var (`VN:371-382`; plan `PAR:259-264`). Gelince `adverseevent` satırının değişkenleri ve tetikleyicisi değişecek.
- **AÇIK-6 — Temsilci kendi advers notunu ayrıntıda görür.** `variables.adverseEventNote` temsilcinin kendi ziyaretinde ona açık (`VN:373-377`, `VN:822-826`). AÇIK-5 ile birlikte KVKK / PV açısından onaylanmalı.
