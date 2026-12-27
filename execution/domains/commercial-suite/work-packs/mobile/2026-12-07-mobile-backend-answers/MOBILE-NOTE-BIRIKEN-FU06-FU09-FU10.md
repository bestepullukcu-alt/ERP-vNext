---
status: taslak — mobil ekibe HENÜZ İLETİLMEDİ (biriken notlar)
updated: 2026-12-26 (FU10 bölümü ve özet tablo)
audience: mobil ekip (Cihan) — Android, iOS
sources:
  - MOD-0162-FU06 §11.4 (main, PR #505; dal docs/crm/mod0162-fu06-pack-02'de metin aynı, 2026-12-26)
  - MOD-0155-FU09 "Mobil notu" (bu dosyadaki metin: main, PR #523; güncel metin: dal docs/crm/mod0155-fu09-pack-02, bu dosyanın o daldaki kopyasında)
  - MOD-0155-FU10 "Mobil notu" (dal docs/crm/mod0155-fu10-pack-02, 2026-12-26)
---

# CRM → mobil: biriken sözleşme notları (Faz B ve Faz C)

> **Durum:** Bu dosya üç paketin mobil notlarını tek yerde toplar. Paketler henüz `ready-for-dev` değil; kod yazılmadı.
> Her bölüm, ilgili paketin kodu main'e girip canlıya çıktığında geçerli olur — o güne kadar bugünkü davranış sürer.
> **Tek doğru kaynak paketlerdir:** paket değişirse bu dosya yeniden üretilir. İletim sırası ve zamanı Beste'nindir.

## Sizden istenenler (özet)

| # | Konu | İstenen | Kaynak |
|---|---|---|---|
| 1 | Rapor kodları | İki uygulamanın `feedback.outcomeCode` ve `samples[].itemType` alanına bugün gönderdiği değerlerin listesi | FU09 madde 7 |
| 2 | Uzaktan ziyaret | `location.status = "remote"` değerini tanıyan **asgari / zorunlu mobil sürüm** numarası — FU09'un CRM dağıtımından ÖNCE yayımlanır | FU09 madde 2 |
| 3 | Kampanya / segment / şablon ve sıklık politikası alanları | (a) Android, (b) iOS bu alanlar yanıtta hiç yokken ayrıştırma hatası verir mi; (c) `?campaignId=` gönderiliyor mu; (d) `frequency` içindeki politika kodu, adı ya da gerekçesi ekranda gösteriliyor mu; (e) hafta planı önizlemesi çağrılıyor ve üç eski koda (`no-strategy`, `strategy_not_found`, `multiple-plays`) göre dallanılıyor mu. Cevap "hata verir" ise asgari sürüm FU10'un CRM dağıtımından ÖNCE | FU10 madde 5–7 |
| 4 | Doküman eşitleme | Oturumun ilk eşitlemesinin tam liste olması, sayfalı tam eşitlemede silme adayının tekil okumayla teyidi ve DOC-8 kuralının uygulanması | FU06 §11.4 |
| 7 | Plan dönemi listesi | Yeni hafta planı ve performansın dönem seçimi `GET api/crm/visit-plan/cycle-periods` ucuna geçer. (a) `year` / `sequenceInYear` ya da kapsam alanları kullanılıyor mu; (b) yeni ucu okuyan sürümün numarası. O sürüm telefonlara ulaşmadan `crm.territory.read` temsilci rolünden kaldırılmaz | FU10 madde 8 |

5 ve 6. satırlar FU09 dalındadır (`docs/crm/mod0155-fu09-pack-02`); iki dal main'de birleşince tablo tamamlanır.

## 1. Doküman erişimi ve katalog — MOD-0162-FU06 (Faz B)

Mobil ekibe yazılı iletilecek sözleşme (DL-2 kabulünden sonra; metni bu bölümdür, ayrı belge DL-2 E2'de üretilir):

- **Katalog:** `GET api/crm/knowledge/contents?contentStatus=published&includeArchived=false&effectiveAt=…` (bugünkü çağrı) +
  isteğe bağlı `productIds=a,b`, `page`, `pageSize`, `updatedSince`, `filePinned`. Satırda yeni alanlar: `file` (nesne ya da `null`),
  `hcpFacing` (bool), `hcpFacingSource` (`manual` | `mlr` | `none`). Eski alan `fileRef` kalır (belge kimliği; sürüm değil).
- **Görünürlük (FU06-K7):** `crm.knowledge.manage` olmayan çağıran (temsilci) katalogda ve tekil okumada
  (`GET api/crm/knowledge/contents/{contentId}`) yalnız yayımlanmış ve geçerlilik penceresindeki içeriği görür; ötekiler
  listede yoktur, tekil okumada 404'tür. Gönderilen `contentStatus` / `includeArchived` kuralı genişletemez. (Yol anahtarı
  istisnası — K-FU06-18, K-FU06-19 — yalnız `crm.knowledge.path.read` / `.manage` / `.publish` sahibine uygulanır; bu
  anahtarlar temsilci rolüne verilmez, temsilci rolünü etkilemez — §4.5.)
- **Dosya bilgisi:** `GET api/crm/knowledge/contents/{contentId}/file` → `file` nesnesi + `downloadPath`.
- **İndirme:** `GET api/crm/knowledge/contents/{contentId}/file/download`; `Range: bytes=…` → 206; `If-None-Match: "<sha256>"` →
  304; `ETag` = `"<checksum>"` (küçük harf onaltılık SHA-256); `If-Range` farklı ETag ya da tarih → `Range` yok sayılır, tam
  gövde 200 (yarım dosya yeni sürümle birleştirilmez). Platform `controlled-documents/*` uçları artık çağrılmaz. Video
  bu uçtan gelmez: Platform'un varsayılan dosya türü listesinde video uzantısı yok
  (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/DocumentRepository/ContentStorageOptions.cs:27-28`),
  video içerik `url` ile bağlanır ve oynatma CRM indirme ucunu kullanmaz.
- **Hata kodları:** 404 `knowledge_file_not_available` (yayımlanmamış / süresi geçmiş / arşiv / yok — ayrım yapılmaz),
  404 `knowledge_file_version_not_pinned`, 404 `knowledge_file_unavailable` (QMS'de arşivlenmiş / silinmiş, K-FU06-3), 502
  `knowledge_file_integrity_mismatch`, 503 `knowledge_file_dependency_unavailable`, 403 izin yok, 400 token'da kiracı yok.
- **Eşitleme:** `updatedSince` zamanla geçerlilik dışına düşen satırı getirmez; çevrimdışı kopya `effectiveTo`'ya göre
  istemcide silinir (DOC-8 kuralı: en çok 30 gün, onayı biten materyal ilk eşitlemede silinir). Görünürlük kuralı nedeniyle
  yayımdan geri çekilen ya da arşivlenen satır okuyucuya `updatedSince` yanıtında **gelmez** (artık görünmez).
- **Oturumun ilk eşitlemesi tam listedir (K-FU06-10, KARAR (b)):** her oturumun ilk katalog çağrısı `updatedSince` **olmadan**
  yapılır; istemci bu tam listede olmayan her yerel kopyayı (meta veri + indirilmiş dosya) siler. Aynı oturumdaki sonraki
  eşitlemeler `updatedSince` ile artımlı olabilir. Sunucu değişmez: kaldırılan kimlik listesi ya da silinme kaydı (mezar taşı)
  yoktur, görünmeyen kimlikler sızmaz. Sayfalama kullanılıyorsa "tam liste" bütün sayfaların birleşimidir; silme son sayfa
  alındıktan sonra yapılır. Sayfa sırası değişmezdir (`createdAt` artan, sonra `id`; K-FU06-13): sayfalar alınırken güncellenen
  satır yerinden oynamaz. Ama sayfalar arasında bir satır görünmez olur, başka bir eski satır görünür hale gelirse (yayımlanma,
  geçerlilik penceresine girme — kendi `createdAt` yerine girer, sona eklenmez) `total` değişmeden sınırdaki satır atlanabilir
  (F-2). Bu yüzden **sayfalı tam eşitlemede her silme adayı tek tek teyit edilir (K-FU06-17, KARAR (a)):** tam listede
  olmayan her yerel kimlik için `GET api/crm/knowledge/contents/{contentId}` çağrılır — **404** → yerel kopya (meta veri +
  dosya) silinir; **200** → korunur. Başka her yanıtta (5xx, zaman aşımı, ağ yok) silinmez, sonraki eşitlemede yeniden
  denenir. Sayfasız tam eşitleme tek yanıttır, teyit gerekmez. Sunucu değişmez: tekil okuma görünmeyen içerik için zaten 404,
  görünen için 200 döner (FU06-K7; AC-29). Ek önlem olarak sayfalar arasında `total` değişirse istemci turu silme yapmadan
  bırakıp baştan alabilir; tek başına yetmez.
- **Kabul edilmiş kalıntı risk (K-FU06-20, KARAR (a); inceleme b477c9af F-3):** teyit yalnız silme adaylarını kapsar.
  Dengeli değişimde atlanan sınır satırı istemcide **hiç yoksa** (ör. cihaz çevrimdışıyken yayımlanmış içerik) tam
  eşitlemede gelmez, silme adayı olmadığı için teyit onu görmez ve zamanları eski olduğu için sonraki `updatedSince`
  yanıtına da girmez; satır ancak **bir sonraki oturumun** tam eşitlemesinde gelir. Bu risk bir sonraki oturuma kadar
  sınırlıdır ve kabul edildi: sunucu değişmez, sayfalı tam eşitlemeden sonra ek sayfasız doğrulama istenmez. Silinmesi
  gereken bir kopya bu yüzden tutulmaz (silme tarafı teyitle kapalıdır); yalnız yeni görünür olmuş bir içeriğin cihaza
  gelişi bir oturum gecikebilir.
- **Doktora gösterilebilir:** sunucu `hcpFacing` gönderdiğinde mobil içerik türü sezgisini bırakır. `hcpFacing` değişikliği
  (MLR yayını, geri çekme, yolun pasifleşmesi / arşivi) `updatedSince` artımlı yanıtında da gelir (K-FU06-15); oturum içi
  eşitleme yeterlidir.

## 2. Ziyaret sözleşmesi hizalaması — MOD-0155-FU09 (Faz C)

> CRM'den mobil ekibe; FU09 main'e girdiğinde geçerli olur. O güne kadar bugünkü davranış sürer.

1. **Uzaktan ziyaret (A20-9, §5-5).** Planlı ziyaretin türü `remote-visit`, `phone` ya da `digital-detailing` ise
   `kind=remote` ile başlatın: konum ve başlangıç fotoğrafı istenmez; konum gönderirseniz kaydedilir, bayrak ya da 409
   üretmez. Yanıtta `location.status = "remote"` gelir — bu yeni kapalı değeri tanıyın. Sahada (`field-visit`) planlanmış
   ziyaret `kind=remote` ile başlatılırsa `409 visit_remote_not_allowed`. Etkinlik (`event`) ve türü boş ziyaret dahil
   öteki her tür için de aynı 409. **Plansız ziyaret** (`unplanned: true` ile yaratılan, `source=unplanned`) aynı kurala
   tabidir: uzaktan başlatılacaksa yaratırken `visitType` olarak `remote-visit`, `phone` ya da `digital-detailing` gönderin;
   türsüz plansız kayıt `kind=remote` ile 409 alır. Cihaz beyanını uzak ziyarette de göndermeye devam edin (kayıt edilir, ret
   sebebi değil). QR ön kontrolü (`qr-check`) başlangıçla aynı cevabı verir.
2. **Sözleşme ucu ve eski sürümler.** `GET api/crm/visit-execution/contract` yanıtı `locationStatuses` listesini (6 değer)
   ve `errorCodes`'ta yeni kodu taşır; sabit gömmeyin, buradan okuyun. `location.status = "remote"` saklanır: uzaktan
   başlatılmış yürütmeyi okuyan her istemci (`start`, `finish`, `by-plan`) bu değeri görür — yöneticinin ya da başka bir
   cihazın eski sürümü dahil. Kapalı kümeyi uygulamaya gömmüş eski sürüm bilinmeyen değerde çökebilir ya da yanlış durum
   gösterebilir; CRM'de istemci sürümü kapısı YOK (`appVersion` yalnız cihaz kanıtı olarak kaydedilir —
   `VisitExecutionController.cs:63`, `:94-101`), sunucu eski sürüme farklı değer döndürmez. Bu yüzden: (a) bilinmeyen
   `location.status` değerini hata değil "konum durumu yok" olarak gösterin; (b) `remote`'u tanıyan sürüm **asgari mobil
   sürüm** olarak FU09'un CRM dağıtımından ÖNCE yayımlanır ve zorunlu güncelleme olarak işaretlenir; sürüm numarasını siz
   belirleyip CRM'e bildirin (sürüm notuna yazılır).
3. **Geçmiş günün onayı (§5-12).** Planlanan günü bugünden (UTC) önce olan ziyaret onaylanırsa
   `409 visit_confirm_past_day`. İptal kuralıyla aynı (`visit_cancel_past_day`).
4. **Planlı ziyaret listesi (A05-2.6).** `GET api/crm/planned-visits` satırları artık `workStatus` ve `reportDeadline`
   taşır (ayrıntıdakiyle aynı anlam). Ayrıntıyı yalnız bunlar için çağırmanız gerekmez. Liste sayfasızdır: her zaman
   `plannedDateFrom` / `plannedDateTo` ile isteyin (süzgeçsiz istek erişilen bütün planları döner).
5. **Rapor listesi (P-4).** `GET api/crm/visit-report?from=yyyy-MM-dd&to=yyyy-MM-dd&page=1&pageSize=25`. Hepsi isteğe
   bağlı; hiçbiri yoksa bugünkü tam liste. Tarih `executedAt`'in UTC günüdür, iki uç dahil. `pageSize` 1–100; aralık
   dışı `400 visit_report_list_query_invalid` (kırpılmaz). Sayfalı istekte sıra `executedAt` azalan; `totalCount` toplam
   sayıdır.
6. **Rakip kullanımı (P-3).** `competitorIds` göndermezseniz seçili dönemde (`months`, varsayılan 3) raporlarda görülen
   rakipler gelir (en çok 100). Her satırda `name` ve `company` vardır; MDM okunamazsa ya da satır 50'yi aşarsa bu ikisi
   `null` olabilir ve gövdede `namesResolved: false` gelir — o zaman kimliği gösterin. Sayılar 1–4 ise `"<5"` (aynen).
7. **Rapor kodları (§5-9).** `feedback.outcomeCode` (`crm-visit-feedback-outcome`) ve `samples[].itemType` (`crm-visit-sample-item-type`)
   için set yayımlanınca (Faz F) bilinmeyen kod
   `400 visit_report_outcome_code_unknown` / `visit_report_sample_item_type_unknown`; set okunamazsa
   `503 reference_data_unavailable` (yeniden deneyin). Yayımdan önce bugünkü serbest metin geçerli. Dağıtım geçişinde
   (Platform'dan önce CRM çıkarsa) bu 503 birkaç dakika görülebilir ve CRM yeniden başlatılmadan kendiliğinden geçer
   (Platform dağıtımından sonra en çok 5 dk); 503'te hiçbir şey yazılmaz, aynı isteği yeniden gönderin. **Sizden istenen:**
   iki uygulamanın bu alanlara bugün gönderdiği değerlerin listesi (mobil cevaplar soru 9).
8. **Bildirim ayarı.** `GET api/crm/visit-notifications/settings`'i çağırmayın (W5 notu AÇIK-1); çağrılırsa
   `.settings.manage` olmayana adresler `***@alan.com` gelir.
9. **Hata dizisi.** Kodu konumundan değil biçiminden tanıyın (`^[a-z0-9_]+$`); bu uçlarda sıra `[mesaj, kod]`.
   Tanımadığınız yeni kodu genel hata olarak gösterin.

## 3. Temsilci kampanya / oyun görmez — MOD-0155-FU10

> CRM'den mobil ekibe; FU10 main'e girdiğinde geçerli olur (FU09'dan sonra). O güne kadar bugünkü yanıt sürer.
> 8. madde ayrı dilimdir ve daha önce canlıya çıkabilir; tarihi ayrıca bildirilir.

1. **Kalkan anahtarlar.** Aşağıdaki anahtarlar yanıttan **tamamen** çıkar (değer `null` olarak değil, anahtar olarak yok):
   - `GET api/crm/planned-visits` → `items[].campaignId`
   - `GET api/crm/planned-visits/{id}` → `campaignId`, `selection.segmentId`, `selection.campaignId`,
     `selection.strategyTemplateId`, `content.strategyTemplateId`, `frequency.selectedPolicyCode`,
     `frequency.selectedPolicyName`, `frequency.selectionReason`
   - `GET api/crm/visit-plan/sessions/{id}` → `segmentId`, `campaignId`
   `selection` ve `content` nesneleri kalır; öteki alanları (`selectionMode`, `decidedAt`, `decidedBy`; `journeyId`,
   `stageId`, `stageIndex`, `stageCode`, `contentSource`, `isOverridden`, `journeyDisplayName`, `stageDisplayName`,
   `resolvedAt`) aynen gelir. İçerik yolculuğu ve aşama alanları değişmez. `frequency` nesnesi de kalır
   (`frequencyStatus`, `selectedFrequencyPolicyId`, `frequencyType`, `requiredVisitCount`, `periodType`, `reasonCodes`,
   `resolvedAt`); `reasonCodes` içinde `campaign_context_missing` ve `segment_context_missing` artık gelmez. Politika adını
   gösteriyorsanız yerine durum + ziyaret sayısı + dönemi gösterin. `consent.selectionReason` değişmez.
2. **Android / iOS DTO'ları.** Bu alanlar DTO'larınızda **nullable ve varsayılanlı** olmalı (ör. Kotlin
   `val campaignId: String? = null`); kotlinx.serialization kullanıyorsanız varsayılan değer şarttır, aksi hâlde anahtar
   yokken ayrıştırma hata verir. En temizi alanları DTO'dan silmek: 2026-10-08 raporunuza göre üç kimlik yalnız
   ayrıştırılıyor, gösterilmiyor ve gönderilmiyor (`ANDROID-REPORT-2026-10-08.md:86`); `frequency` alanları için ölçüm yok.
3. **Liste süzgeci.** `?campaignId=` artık süzmez; gönderilirse yok sayılır (400 değil). `GET api/crm/planned-visits/contract`
   `supportedFilters` listesinde artık `campaignId`, `errorCodes` listesinde `planned_visit_campaign_not_found` yok.
4. **İstekler.** Oluşturma / güncelleme ve oturum isteklerinde bu üç anahtarı göndermeyin; gönderilirse bugünkü gibi yok
   sayılır (hata yok).
5. **Sizden istenen teyit (K-FU10-4):** (a) Android'in bugünkü sürümünde 1. maddedeki alanlar nullable ve varsayılanlı mı,
   yoksa anahtar yokken ayrıştırma hatası mı verir? (b) iOS'ta aynı soru. (c) Uygulamalardan biri `?campaignId=` gönderiyor
   mu? (d) `frequency` içindeki üç alandan birini ekranda gösteriyor musunuz? (e) Hafta planı
   önizlemesini çağırıyor ve 7. maddedeki üç eski koda göre dallanıyor musunuz?
   Cevap "hata verir" ise 6. madde uygulanır; sıralamayı birlikte belirleriz.
6. **Cihazda kalan eski sürümler.** Cevap "hata verir" ise yalnız yeni sürümü yayımlamak yetmez: eski sürüm kurulu kalan
   cihazlar FU10 canlıya alındığı gün liste / ayrıntı / oturum ekranında ayrıştırma hatası alır. Bu yüzden:
   (a) alanları nullable + varsayılanlı okuyan (ya da hiç okumayan) sürüm **asgari / zorunlu sürüm** olarak, **FU10'un
   CRM dağıtımından ÖNCE** yayımlanır; (b) uygulama bu sürümün altındaki kurulumları zorunlu güncellemeye yönlendirir
   (zorlama mobil taraftadır); (c) CRM, sizin "asgari sürüm yayımlandı" teyidinizden sonra dağıtılır. Sunucu eski
   kurulumu ayıramaz: CRM'de istemci sürümü kapısı yok — gönderdiğiniz `appVersion` yalnız ziyaret başlatmada cihaz
   kanıtı olarak saklanır, hiçbir uç sürüme göre farklı yanıt vermez. Geçiş döneminde anahtarı `null` değerle tutmayı
   değerlendirdik ve seçmedik: karar (K-FU10-4) anahtarın tamamen çıkmasıdır ve sürüme göre iki yanıt şekli CRM'de
   olmayan bir sürüm kapısı isterdi. Cevap "hata vermez" ise bu madde gerekmez.
7. **Hafta planı önizlemesinin kodları.** `POST api/crm/visit-plan/preview` yanıtında alanlar aynı kalır, üç değer değişir:
   - `content[].contentStatus` ve `scheduled[].contentStatus`: `no-strategy` → `no-content`
   - `content[].reasonCodes[]`: `strategy_not_found` → `content_not_available`; `multiple-plays` → `content_selected_by_rule`
   İlk ikisini "bu ziyaret için hazır içerik yok" diye gösterin; `content_selected_by_rule` bilgi amaçlıdır, göstermeniz
   gerekmez. Öteki kodlar (`no_products`, `resolved`, `no-journey` …) aynen gelir. Eski üç değere göre dallanan kodunuz varsa
   yenilerini ekleyin; tanımadığınız kodu genel bilgi olarak ele alın. 2026-10-08 raporunuza göre Android bu ucu çağırmıyordu
   (`ANDROID-REPORT-2026-10-08.md:25`); iOS için ölçüm yok.
8. **Plan dönemi listesi — yeni uç.** `GET api/crm/visit-plan/cycle-periods`; anahtar `crm.visit-plan.read` (temsilcide var).
   Bugün okuduğunuz `GET api/crm/cycle-periods/selector` temsilcide kapanacak bir anahtar ister. Yeni ucu iki yerde kullanın:
   yeni hafta planı ve performansın dönem seçimi.
   - Yanıt `data.items[]` ve `data.totalCount`. Satır: `cyclePeriodId`, `cycleCode`, `cycleName`, `startDate`, `endDate`,
     `cycleStatus` (`draft`, `active`, `closed`). Adlar, türler ve sıra `selector` ile aynıdır.
   - `year`, `sequenceInYear`, `scopeType`, `scopeRef`, `countryScope`, `legalEntityId`, `businessUnitId` **gelmez**. Parametre yok.
   - Kiracının bütün dönemleri gelir, geçmiş ve kapalı olanlar dahil. Yeni planda bitmiş ve
     `closed` dönemleri siz süzün (sunucu 409 `planning_session_period_not_open` döner, WP-VW-W4-FIX-k); performansta
     hepsini gösterebilirsiniz. Aynı adlı dönemler olabilir, adın yanında kodu da gösterin.
   - **Sizden istenen:** (a) gelmeyen alanlardan birini, özellikle `year` / `sequenceInYear`'ı, kullanıyor musunuz? (b) Yeni
     ucu okuyan sürümün numarası. Sıra: uç canlıya çıkar → sürümünüz telefonlara ulaşır → `crm.territory.read` temsilci
     rolünden kalkar. O günden sonra eski sürüm `selector`'dan 403 alır ve yeni plan açamaz.
