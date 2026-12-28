---
status: kayıt — sahip kararları alındı (Beste, 2026-12-07, 2026-12-08, 2026-12-25 ve 2026-12-26); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-07; 2026-12-08 (K-FU09-1…6); 2026-12-25 (K-FU09-8); 2026-12-26 (K-FU09-9…K-FU09-14); 2026-12-27 (K-FU09-15); 2026-12-28 (FU09 ready-for-dev)
module: MOD-0155, MOD-0168, MOD-0149
work_packages: MOD-0155-FU09 (Visit Mobile Contract Alignment), MOD-0168-FU01 (Pre-Order Mobile Hardening), MOD-0149-FU01 (CRM Mobile API Envelope and Account Version) — üçü de yazılacak taslak paket
decision_ids: K-FC-1…K-FC-17 (kapalı, birinci tur) — hepsi 2026-12-07; K-FU09-1…K-FU09-4 (kapalı, ikinci tur — 2026-12-08); K-FU09-5…K-FU09-6 (kapalı, üçüncü tur — 2026-12-08); K-FU09-8 (kapalı, dördüncü tur — 2026-12-25); K-FU09-9…K-FU09-10 (kapalı, beşinci tur — 2026-12-26); K-FU09-11…K-FU09-12 (kapalı, altıncı tur — 2026-12-26); K-FU09-13…K-FU09-14 (kapalı, yedinci tur — 2026-12-26); K-FU09-7 `crm-mobile-answers-2026-12-09-owner-decisions.md`'dedir
---

# CRM mobil backend Faz C — sahip kararları (2026-12-07)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sahip kararı koordinatör (CT) üzerinden iletildi: "hepsi önerin
> gibi" (2026-12-07).
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir. Her paket ayrı bağımsız inceleme (CT-APR-02)
> ve ayrı `ready-for-dev` onayı ister.

## Kaynak

- Mobil Backend İş Planı — CRM, Faz C (14 küçük CRM işi); Cihan'ın "Mobil Backend Beklentileri" belgesi repoda değildir,
  maddeler planın Faz C satırlarından ve mobil cevap belgelerinden alındı (PR #508,
  `execution/domains/commercial-suite/work-packs/mobile/2026-12-07-mobile-backend-answers/`).
- Salt-okunur Faz C araştırması, `origin/main` 108e6137e. Kimlik ön kontrolü (`verify_module_id.py --check-id`) üç
  kimlik için de çıkış 0; kimlikler hiçbir ref'te kullanılmıyor (MOD-0168-FU01 yalnız eski bir tasarım notunda ad olarak
  geçiyor, K-FC-17).
- CT'nin kendi teyidi (dört iddia): `PreOrderQueryHandlers.cs:197` eczane geçmişi kendi siparişinde bile 404;
  `ConfirmPlannedVisitHandler` tarih denetimi yok; `VisitExecutionCommandHandlers.cs:138`, `:169` konum ve başlangıç
  fotoğrafı kuralları türe bakmıyor; `PlannedVisitModels.cs:30` liste satırı `CampaignId` döndürüyor.

## Birinci tur — Faz C kapsamı (2026-12-07, Beste: on yedi sorunun hepsinde öneri)

| Kimlik | Soru | Karar |
|---|---|---|
| K-FC-1 | Paketleme | Üç paket, sahip modül başına bir: **MOD-0155-FU09** (uzaktan ziyarette konum A20-9 ve başlangıç fotoğrafı muafiyeti §5-5; geçmiş ziyarette onay 409 §5-12; planlı ziyaret liste satırına `workStatus` / `reportDeadline` A05-2.6; rapor listesinde tarih ve sayfa P-4; rakip listesi P-3; referans seti doğrulaması §5-9; bildirim ayarında adres maskeleme W5-1), **MOD-0168-FU01** (seçici uçları A05-2.3; eczane geçmişi A05-2.3b; tekrar anahtarı W6-1; geri çekme W6-5), **MOD-0149-FU01** (hesap güncellemesi yeni sürümü döner; CRM 403 zarfı G8). Her biri ayrı bağımsız inceleme ve ayrı `ready-for-dev` onayı alır. İlk yazılacak paket MOD-0155-FU09 |
| K-FC-2 | Uzaktan başlatma kötüye kullanımı (A20-9) | Konum ve başlangıç fotoğrafı muafiyeti yalnız planlı ziyaretin türü uzaktan / telefon / dijital detaylama ise geçer. Sahada (`field-visit`) planlanmış ziyaret uzaktan başlatılırsa 409 (yeni kod). Konum durumuna yeni kapalı değer `remote` eklenir ve mobile bildirilir |
| K-FC-3 | Uzaktan ziyarette cihaz işaretleri | Kaydedilmeye devam eder; ret sebebi olmaz (bugünkü gibi) |
| K-FC-4 | §5-12 kuralı | İptaldeki kuralın aynısı: planlanan gün bugünden (UTC) önceyse onay 409 `visit_confirm_past_day`. UTC "bugün" konusu Faz G'de değişir |
| K-FC-5 | A05-2.6 kapsamı | Yalnız `GET api/crm/planned-visits` liste satırı; rapor listesi ve ayrıntısı şimdi değil |
| K-FC-6 | P-4 varsayılanları | `from` / `to` (`ExecutedAt`, `yyyy-MM-dd`) ve `page` / `pageSize` isteğe bağlı. Parametre yoksa bugünkü tam liste döner (geriye uyum); `pageSize` en çok 100 |
| K-FC-7 | P-3 yorumu | CRM `competitor-usage` ucunda liste boşsa seçili dönemde raporlarda görülen rakipler döner (en çok 100); her satıra ad ve firma MDM'den eklenir. 50'yi aşan tekil okuma için MDM toplu okuması gerekirse MDM sahibine sorulur (XMC-001). Küçük hücre (<5) kuralı korunur |
| K-FC-8 | A05-2.3 seçici süzme | Eczane: temsilcinin bölge atamalarındaki kurumlar (`scope=mine` deseni). Depo: eczanenin bağlı distribütörleri (K-W13); bağ yoksa tür süzgeci. Ürün: aktif SKU, temsilciye göre süzme yok |
| K-FC-9 | A05-2.3b geçmiş satırları | `read-all` sahibi ve onaycı dışında geçmiş satırlar da `Sees` kuralıyla (kendisi + ekibi) süzülür; başka temsilcilerin siparişleri görünmez |
| K-FC-10 | W6-1 tekrar anahtarı | `Idempotency-Key` başlığı isteğe bağlı; kapsam kiracı + kullanıcı + uç; anahtar sipariş kaydında tekil indeksle tutulur. Aynı anahtar + aynı gövde → ilk sonuç; aynı anahtar + farklı gövde → 422 (yeni kod) |
| K-FC-11 | W6-5 geri çekme | Yalnız siparişin sahibi, mevcut `commercial.pre-orders.submit` izniyle (yeni anahtar yok). Temsilci rolüne Platform `platform.workflow.tasks.cancel` hibesi (RBAC, kod değil; canlıda kiracı yöneticisi uygular). E-posta onay bağlantısı geçersiz kılınır; imza "değişiklik iste" ile aynı biçimde silinir. Denetimli yeni komut (AUD-001) |
| K-FC-12 | §5-9 geçiş | Referans seti yayımlanmamışken bugünkü serbest metin kabul edilir; yayımlanınca bilinmeyen kod 400. Setin yayımı Faz F'de veri sahibi + MOD-0048 işi; mobilden değer listesi beklenir |
| K-FC-13 | W5-1 maske biçimi | Alan adı korunur, yerel kısım gizlenir: `***@alan.com`. Adres yoksa `null` (bugünkü anlam). Maske `crm.visit-notifications.settings.manage` olmayana uygulanır |
| K-FC-14 | Hesap güncelleme yanıtı | `{ accountId, version }` |
| K-FC-15 | G8 403 zarfı | CRM-yerel `IAuthorizationMiddlewareResultHandler`, yalnız 403; gövde CRM'in mevcut biçimiyle `[mesaj, "permission_denied"]`. 401 kapsam dışı; Gateway'in kendi 403'ü kapsam dışı. FU08 sağlayıcı uçlarının 403'ü durum koduyla okunur, FU08 paketine not düşülür |
| K-FC-16 | Birleşme sırası | Faz C dalları FU08 ve FU06'dan sonra birleşir (ortak denetim defteri `tests/architecture/audit-ledger/Diten.CrmService.md` ve CRM borç sayısı `AuditTrailStandardTests.cs:65`); aksi halde defter satırları elle birleştirilir |
| K-FC-17 | MOD-0168-FU01 adı | `DESIGN-GAP-W6-2026-10-19.md:110`'daki eski kullanım; ad yeniden kullanılır, pakete "eski etiket kullanılmadı, yerini ana paket aldı" notu düşülür |

## Faz C dışında tutulan bulgu

Planlı ziyaret liste satırı temsilciye `CampaignId` döndürüyor (`PlannedVisitModels.cs:30`). "Temsilci kampanya ve oynatma
görmez" mimari kapısına aykırı görünüyor; FU08 bu alanı yasak sayıyor. Karar: Faz C paketlerine alınmaz, ayrı küçük iş
olarak ele alınır (gizlemenin sunucuda mı, yalnız temsilci rolü için mi olacağı o işte sahibe sorulur).

## Sahiplik notları

- G8'in MOD-0149'a yerleşmesi commercial-suite sahibinin onayıdır (K-FC-1, K-FC-15).
- Rakip okuma (MDM) ve `platform.workflow.tasks.cancel` hibesi Platform RBAC / MDM sahibinin bilgisine sunulur.

## İkinci tur — FU09 paket yazımı sonrası (2026-12-08, Beste)

MOD-0155-FU09 taslak paketi (`execution/domains/commercial-suite/module-packs/MOD-0155-FU09-visit-mobile-contract-alignment.md`)
yazılırken birinci turun cevaplamadığı dört soru çıktı. Sahip (Beste) 2026-12-08'de cevapladı; koordinatör (CT) üzerinden
iletildi. K-FU09-1, K-FU09-2 ve K-FU09-4'te paketteki öneri aynen kabul edildi; K-FU09-3'te öneri değişti.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU09-1 | `event` türü ya da boş `VisitType` ile planlanmış ziyaret `kind=remote` ile başlatılırsa ne olur? (K-FC-2 yalnız `field-visit` için 409 diyordu) | `kind=remote` yalnız `remote-visit`, `phone` ve `digital-detailing` türünde geçerlidir. `event` ve boş tür dahil öteki her tür 409 `visit_remote_not_allowed`; her tür ayrı test |
| K-FU09-2 | §5-9 set kodları ne olsun? | `crm-visit-feedback-outcome` (`outcomeCode`) ve `crm-visit-sample-item-type` (`itemType`). Setlerin içeriği ve yayımı Faz F işidir (veri sahibi + MOD-0048) |
| K-FU09-3 | İki yeni set kodu Platform tüketilebilir set listesine (`BusinessReferenceData:ConsumableSets` — Platform ayarı ve kod varsayılanı) kim ekler? | FU09 kendisi ekler; Ali'ye düşmez. Beste: "bunu biz ekleyelim, platform tarafına da biz bakıyoruz." Bu, Platform servisindeki iki dosyanın yalnız bu satırları için XMC-001 başka modül dokunuş iznidir (sahip izni, 2026-12-08); Platform'un öteki satırları kapsam dışıdır |
| K-FU09-4 | Kod doğrulaması eklenen `SubmitVisitReportCommand` ve `AmendVisitReportCommand` denetim borcunda mı kalsın? | İkisi de `ICentralAuditDeclaration` ile yol b'ye alınır; K2 sınıfı değildir. FU09 defterin `## Bilinen borç` listesinden toplam üç satır siler (onay, gönderme, düzeltme); CRM borç sayısı 3 düşer |

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Üçüncü tur — FU09 bağımsız incelemesi sonrası (2026-12-08, Beste: "önerin gibi")

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU09/2026-12-08-f6328b33.md` (KOŞULLU) — F-1 ve F-7 sahip
kararı istedi; öteki bulgular paket yazarına düşer.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU09-5 (F-1) | Platform set listesi CRM'den sonra güncellenirse CRM seti süreç ömrü boyunca "tüketilemez" işaretler (`GatewayReferenceDataValidator.cs:97-99`, `ConsumableReferenceSetRouting`); FU09 sonrası bu, her v1 gönderme / düzeltmede 503 ve yeniden başlatmaya kadar sürer. Ne yapılsın? | Üçü birden: (1) dağıtım sırası **Platform → CRM** pakete ve sürüm notuna yazılır; (2) "tüketilemez" işareti kalıcı olmaz, kısa süre sonra kendiliğinden düşer — CRM yeniden başlatılmadan düzelir (süre paket yazarınca önerilir, CRM içi değişiklik; başka modüle dokunmaz); (3) bunu ölçen AC ve sabotaj satırı eklenir |
| K-FU09-6 (F-7) | Paket §19 "kararın doldurduğu boşluklar" listesi (set okunamadı → 503 ayrımı; P-4 `page` / `pageSize` 1 / 25, aralık dışı 400, sayfasız sıra aynen; P-3 "hepsi" sırası, 100 kesmesi, 1–4 tek grup; P-3 ad / firma her iki kipte; Confirm gün kuralı sırası; muaf uzak başlangıçta koordinat kaydı) onaylanıyor mu? | Kabul. Bağımsız inceleme F-1 dışında itiraz etmedi; F-1'in 503 tarafı K-FU09-5 ile güvenceye alındı. Paket Handoff'undaki onay satırı kalkar |

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Dördüncü tur — FU09 altıncı tur incelemesi sonrası (Beste, 2026-12-25)

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU09/2026-12-25-c5c5a62c.md` (KOŞULLU) — F-18 sahip kararı
istedi. Sahip kararı koordinatör (CT) üzerinden iletildi.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU09-8 (F-18) | Ziyaret başladıktan sonra `capture` / `finish` ile ziyaret türü (`kind`) değişebilir mi? (seçenekler: paket §18) | **A.** «Uzaktan başlayan ziyaret sonradan yüz yüzeye çevrilemez. Yüz yüzeden uzaktana geçiş yalnız izinli türlerde olur.» |

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Beşinci tur — FU09 tur 6 incelemesi sonrası (Beste, 2026-12-26)

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU09/2026-12-26-6851772c.md` (KOŞULLU) — F-26 ve F-27 sahip
kararı istedi. Sorular önerileriyle koordinatör (CT) üzerinden iletildi. Sahibin sözü, iki soru için birlikte:
«soruların önerilerin gibi». Aşağıdaki "Karar" sütunu kabul edilen önerinin metnidir; sahibin kendi cümlesi değildir. Sahibe giden metin (2026-12-26): (1) «Rapordaki
ziyaret türü gerçek ziyaretle aynı olmak zorunda mı?», öneri «Evet; başlatılmış ziyarette tür kilitli gelsin.» (2) «Yüz yüze
başlayıp "Uzaktan"a çevrilen ziyaret geri dönebilsin mi?», öneri «Evet; yalnız uzaktan başlayan dönemesin.» Tablodaki B seçenekleri
inceleme kaydındaki kapanış önerilerinden yazıldı.

| Kimlik | Soru ve seçenekler | Karar |
|---|---|---|
| K-FU09-9 (F-26) | Rapordaki ziyaret türü (`visitKindCode`) gerçek ziyaretten farklı olabilir mi? Sahibe gösterilen örnek: "Telefonla yapılan ziyaret bugün 'Yüz yüze' diye raporlanabiliyor." **A (öneri):** rapordaki tür gerçek ziyaretle aynı olmak zorunda. **B:** bugünkü gibi serbest kalır, kapsam dışı yazılır | **A.** Rapordaki tür gerçek ziyaretle aynı olmak zorundadır: yürütme kaydı varsa kayıttaki türe eşittir ve Web'de kilitli gelir |
| K-FU09-10 (F-27) | K-FU09-8 "uzaktan başlayan" diyordu; paket kayıttaki güncel türe bakıp yüz yüze başlayıp uzaktana alınan ziyareti de geri döndürmüyordu. **A (öneri):** yalnız uzaktan başlayan ziyaret yüz yüzeye dönemez. **B:** `remote` olan hiçbir ziyaret dönemez | **A.** Yalnız uzaktan BAŞLAYAN ziyaret yüz yüzeye dönemez. Yüz yüze başlayıp `remote`'a çevrilen ziyaret `in_person`'a dönebilir (konum ve fotoğraf başlangıçta alınmıştı) |

**CT uygulaması (sahibin sözü değildir; pakette böyle işaretli):**

- K-FU09-9: yürütme kaydı yoksa `remote` yalnız üç uzak plan türünde, `in_person` her türde kabul edilir. Kural taslak, gönderme
  ve gerekçeli düzeltmede aynıdır. Ret 409 `visit_report_visit_kind_mismatch`. Tür göndermeyen taslak kabul edilir. Dağıtımdan
  önce yanlış türle gönderilmiş rapor saklı hâliyle okunur; düzeltilirken kayıttaki tür istenir. Ön doldurma izinli türleri
  `allowedVisitKinds` olarak döner.
- K-FU09-10: ziyaretin uzaktan başladığı `location.status = remote`'tan anlaşılır, yeni alan eklenmez. Dağıtımdan önce başlamış
  ziyaretler yüz yüze başlamış gibi işlenir, çünkü o gün konum ve fotoğraf kuralı onlara uygulanmıştı.

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Altıncı tur — mobil yanıt ve başlamış ziyaretin korunması (Beste, 2026-12-26)

Sorular önerileriyle koordinatör (CT) üzerinden iletildi. Sahibin sözü, sorular için birlikte: «yedi karar da önerin gibi». Bu kayda
FU09'u ilgilendiren iki karar yazılır. "Karar" sütunu kabul edilen önerinin metnidir; sahibin kendi cümlesi değildir.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU09-11 | «Temsilci, ziyaret başladıktan sonra "yüz yüze / uzaktan" seçimini değiştirebilsin mi?» | Hayır, mobilde kapansın |
| K-FU09-12 | «Başlamış ya da bitmiş ziyaretin onaylanmasını ve arşivlenmesini sunucu da engellesin mi?» | Evet |

**Mobil ekibin yanıtı (2026-12-26; koddan okundu, canlıda denenmedi):** iOS ve Android `kind`'ı hem `capture` hem `finish`'te
gönderiyor; değer sunucudaki ziyaretin `kind`'ı, sabit değil; sunucu `kind` döndürmezse ya da tanınmayan değer dönerse `in_person`
gidebilir; temsilci bugün türü ziyaret sürerken değiştirebiliyor.

**CT uygulaması (sahibin sözü değildir; pakette böyle işaretli):**

- K-FU09-11: asgari mobil sürüm seçimi kapatır. Sunucu kuralları (K-FU09-8, K-FU09-10) aynen kalır; geri dönüş yolu eski sürümler ve
  eski kayıtlar için durur. Web de aynı kurala bağlanır: başladıktan sonra tür seçilemez, gövdede `kind` gönderilmez.
- K-FU09-12: yürütme kaydı varsa `confirm` ve `archive` 409 `planned_visit_execution_started` döner, hiçbir şey yazılmaz; read-all
  sahibi muaf değildir. Başlatma, kaydı yazmadan hemen önce planı yeniden okur. `ArchivePlannedVisitCommand` denetim borcundan çıkar.

**Açık (sahibe sorulacak) — K-FU09-13** (yanıtlandı: yedinci tur)**:** Web bugün her ziyareti yüz yüze başlatıyor ve tür ancak başladıktan sonra değişebiliyordu;
kilitle birlikte Web'den uzaktan ziyaret kaydedilemez. Seçenekler ve öneri paketin §18'indedir. Karar gelmeden DL-1'in Web kısmı
kodlanmaz.

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Yedinci tur — Web'de uzaktan başlatma ve bitirilmeyen ziyaret (Beste, 2026-12-26)

Sorular önerileriyle koordinatör (CT) üzerinden iletildi; her birine sahibin sözü «evet» oldu.

| Kimlik | Soru (öneri dahil) | Söz | Karar |
|---|---|---|---|
| K-FU09-13 | «Web her ziyareti yüz yüze başlatıyor. Tür başladıktan sonra kilitlenince telefon görüşmesi Web'den kaydedilemez. Başlatırken "yüz yüze / uzaktan" seçimi ekleyelim mi? Önerim: evet, yalnız plan türü izin veriyorsa.» | «evet» | **A.** Web'in başlatma penceresine, plan türü izin veriyorsa, tür seçimi eklenir |
| K-FU09-14 | «Başlatılıp bitirilmeyen ziyaret 48 saat sonra listede takılı kalır, çünkü arşivlemeyi de kapattık. Yöneticiye "kapat" yetkisi verelim mi? Önerim: evet, ayrı bir iş olarak.» | «evet» | Yönetici kapatabilir; ayrı iş, sahibi Beste. FU09'a kod eklemez |

**Mobil ekibin yanıtı (2026-12-26; veri):** raporda `visitKindCode` ön doldurmadan (`v2/prefill`, `body.general.visitKindCode`) geliyor;
temsilci iki uygulamada da formda değiştirebiliyor; sabit değer yok. `allowedVisitKinds` tek değerse alanın kilitlenmesi iOS'ta kodlandı,
test edilmedi; Android'de sırada. İki uygulama da artık ziyaret başladıktan sonra tür seçtirmiyor ve `capture` / `finish`'te `kind`
göndermiyor (derlendi, test edilmedi, telefonlarda değil; telefondaki 1.0 (43) hâlâ gönderiyor). Ricaları: `allowedVisitKinds` ön
doldurma yanıtının en üst düzeyinde, `reportKind` ile aynı kayıtta olsun; değerler `in_person` / `remote`.

**CT uygulaması (sahibin sözü değildir; pakette böyle işaretli):**

- K-FU09-13: seçim çizildiğinde hiçbir tür hazır seçili gelmez; "uzaktan" seçilince konum, fotoğraf ve QR istenmez ve gönderilmez. Hangi
  türlerde çizileceği sözleşmenin `remoteAllowedVisitTypes` listesinden okunur; takvim satırı bunun için planın türünü (`visitType`) taşır.
- K-FU09-14: kapsam taslağı paketin §20'sindedir (yönetici, gerekçe, denetim kaydı, rapor sayılmaz); modül kimliği verilmedi.
- Mobilin yer ricası kabul edildi (paket §3.6, AC-50).

**Açık (sahibe sorulacak; FU09'u bekletmez) — K-FU09-15** (yanıtlandı: sekizinci tur)**:** Web'in "Plan dışı ziyaret" penceresinde de tür seçilsin mi? Seçenekler ve
öneri paketin §18'indedir.

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Sekizinci tur — "Plan dışı ziyaret" penceresinde tür (Beste, 2026-12-27)

Soru önerisiyle koordinatör (CT) üzerinden iletildi.

| Kimlik | Soru (öneri dahil) | Söz | Karar |
|---|---|---|---|
| K-FU09-15 | «Web'deki "Plan dışı ziyaret" penceresine de "yüz yüze / uzaktan" seçimi ekleyelim mi? Önerim: evet, ayrı küçük bir iş olarak.» | «ekleyelim» | **A.** Seçim bu pencereye de eklenir; ayrı küçük iş, WP-VW-W4-FIX-g'den sonra, sahibi Beste. FU09'un kapsamına girmez, FU09'a kod eklemez (paket §20) |

"FIX-g'den sonra" sırası CT uygulamasıdır (sahibin sözü değildir): iki iş aynı pencereyi değiştirir.

Bu tur da push, PR, birleştirme, kod ya da dağıtım izni değildir; paket `draft` ve `runtime_code_allowed: false` kalır.

## Dokuzuncu tur — FU09 `ready-for-dev` (Beste, 2026-12-28)

| Soru | Söz | Karar |
|---|---|---|
| «Mobil ziyaret paketini (FU09) "geliştirmeye hazır" durumuna geçireyim mi?» | «geçir» | MOD-0155-FU09 künyesi `draft` → `ready-for-dev`. İncelemesi UYGUN bulunan sürüm: `7734c9de` |

Bu karar kod, push, PR, birleştirme ya da dağıtım izni değildir. Sıra: geçen sürümün bağımsız incelemesi → CT-APR-01 onay satırı →
sahibin ayrı kod izni. `runtime_code_allowed: false` kalır.
