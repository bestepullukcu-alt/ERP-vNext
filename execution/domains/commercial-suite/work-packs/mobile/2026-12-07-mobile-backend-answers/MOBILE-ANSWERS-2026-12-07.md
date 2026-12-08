# CRM backend cevapları — mobil ekibe (7 Aralık 2026)

Kaynak sorular: "Mobil Backend Beklentileri" rev 16 (3 Aralık), A05-§5 (12 soru), A05-2.3 (`pharmacy-history`), A20-6a, A20-6b, B-2/W5, DOC-8.
Ölçüm: `main` @ `84b0713e4` (7 Aralık). Kararlar: Beste, 7 Aralık 2026.
Her cevapta "Bugün" = main'deki davranış; "Değişecek" = karar verildi, henüz kodda değil (plan fazı yazılı).

## A. Rol ve izin kararları

| Konu | Karar | Mobil ne yapar |
|---|---|---|
| A20-6a Ortak ziyaretçi seçici | Temsilci rolüne `platform.meetings.create` verilir. Yeni CRM izni açılmaz | Bugünkü `GET api/v1/meetings/lookups/attendees` ucu kalır; izin canlı role eklenince seçici görünür |
| A20-6b Rakip kullanım sayıları | Temsilci `crm.visit-report.read-aggregate` iznini alır | Bölüm iki uygulamada da açık kalır (`GET api/crm/visit-report/v2/competitor-usage`) |
| B-2/W5 Ziyaret bildirimleri | Temsilci görür; rol izni `crm.visit-notifications.read` | Liste ekranı yazılabilir; uç canlıya çıkınca (REL-1) açılır. Ayrıntılı not ayrıca gelecek |

İzinlerin canlı role uygulanması kiracı yöneticisinin işidir; tam izin listesi (A05-3.1) ayrıca yazılı verilecek.

## B. A05-§5 sözleşme soruları

**1. `maxEvidenceBytes` kalıcı mı?** Evet. Değer **10 MB** (10 485 760 bayt) ve kalıcıdır; Platform tarafındaki kanıt deposu sınırı bunun altına indirilmez. Değeri yine de sabit gömmeyin, `GET api/crm/visit-execution/contract` yanıtındaki `maxEvidenceBytes`'tan okuyun.

**2. Fotoğrafın EXIF yönü sunucuda düzeltiliyor mu?** Hayır. Sunucu fotoğrafı yalnız tür (jpeg/png), uzantı ve boyut olarak denetler ve baytları olduğu gibi saklar. Yönü uygulama düzeltmeli: yönü piksele uygulayıp EXIF'i temizleyerek gönderin (web aynısını yapıyor: en uzun kenar 1600 px, JPEG 0,85).

**3. Sunumdaki `warnings` kapalı bir küme mi?** Evet, şu 6 değerden oluşan kapalı küme:

| Kod | Ne zaman |
|---|---|
| `no_content` | Ziyarette ürün içeriği yok |
| `no_steps` | Bir ürün satırında dondurulmuş adım yok |
| `path_version_missing` | Yol sürümü okunamadı; slayt başlık ve süreyle gelir, notsuz |
| `content_missing` | Bir adımın içeriği okunamadı; madde (bullet) gelmez |
| `objection_categories_unavailable` | İtiraz kategori seti yayımlanmamış |
| `asset_not_available` | Slayt görseli verilemiyor. Bugün en az bir slayt varsa **her zaman** gelir; slayt görselleri işi (FU-W3-SLIDE-ASSET) bitince kalkar |

Eski iki mobil notta liste eksikti (biri `asset_not_available`, diğeri `objection_categories_unavailable` içermiyordu); bu liste onların yerine geçer. Yeni bir değer eklenmesi gerekirse önce size bildirilir. Yine de tanımadığınız bir kodu hata saymayın, yok sayın.

**4. `reportDeadline` `planned` ziyarette de geliyor mu?** Evet. Kayıtlı her ziyarette durumdan bağımsız gelir (planlanan günün sonu UTC + 48 saat − 1 sn). Taslak hafta önizlemesindeki ziyaretlerde `null`. `GET api/crm/planned-visits` **liste** satırında bugün yok, yalnız ayrıntıda var. **Değişecek:** liste satırına `workStatus` ve `reportDeadline` eklenecek (A05-2.6).

**5. `kind=remote` fotoğraftan muaf mı?** Bugün değil: `photoMode=required` iken uzaktan ziyaret de fotoğrafsız başlarsa `400 visit_photo_required`. **Değişecek (karar):** uzaktan ziyaret başlangıç fotoğrafından **muaf** olacak; konum kararıyla (A20-9: konum kaydedilir, bayrak/409 yok) aynı pakette gelir. O pakete kadar uzaktan ziyarette fotoğraf göndermeye devam edin.

**6. İmzada `context` varsayılanı ne?** Gönderdiğiniz değer saklanmaz. Sunucu kendisi belirler: ziyarette bir ürün `sample_request` işaretliyse `sample`, değilse `approval`. Alan isteğe bağlı; gönderirseniz yalnız `approval|sample` olabilir (başka değer 400). Göndermemeniz önerilir.

**7. W1 `visit-report/calendar` ve `contract` uçları ne zamana kadar?** Şimdilik kalıyorlar (web'in eski sayfası ve yeni takvim içeride onlara bağlı). **Kullanmayın:** yeni geliştirmede `api/crm/visit-workspace/calendar` ve `api/crm/visit-execution/contract`. Kaldırma tarihi, web'in eski sayfası taşındıktan sonra ayrıca bildirilecek.

**8. Eski `cancellationReason` iptal gövdesi hâlâ kabul ediliyor mu?** Evet, bugün tek başına kabul ediliyor. Kaldırılacak: iki uygulama `reasonCode` (+ isteğe bağlı `note`) gönderdiğini teyit ettikten sonra `reasonCode` zorunlu olur. **Sizden istenen:** iki uygulamanın da `reasonCode` gönderdiğini yazılı teyit edin.

**9. `feedback.outcomeCode` ve `samples[].itemType` hangi referans setinden?** Bugün hiçbirinden; ikisi de en çok 80 karakterlik serbest metin. **Değişecek (karar):** iki yeni referans seti açılacak (ziyaret geri bildirim sonucu, numune kalemi türü; 7 dil etiketli), ardından sunucu bu setlere karşı doğrulayacak. Değer listesi sizin bugün gönderdiğiniz kodlardan çıkarılacak. **Sizden istenen:** iki uygulamanın bu alanlara bugün gönderdiği değerlerin listesi.

**10. `errors[]` sırası sabit mi?** Hayır, modüle göre değişir ve **değiştirilmeyecek** (çalışan istemcileri bozar):

| Uçlar | Sıra |
|---|---|
| Ziyaret yürütme, planlı ziyaret, ziyaret raporu v1/v2 | `[mesaj, kod]` |
| Ön sipariş, fiyatlama, onay, doktor içgörüleri | `[kod, mesaj]` (ön siparişte 422'de ardından `L{n}:{kod}` satırları) |
| İstisna: sunum 404 (`visit_presentation_not_found`), hafta planı oturumu | `[kod, mesaj]` |
| Kodsuz hatalar (ör. kiracı yok, bazı 404'ler) | `[mesaj]` |

**Kural:** kodu konumundan değil biçiminden tanıyın: dizide `^[a-z0-9_]+$` biçimindeki öğe koddur (ön siparişteki `L{n}:{kod}` satırları satır hatasıdır). Ekranda kodun kendi dilinizdeki metnini gösterin; `mesaj` geliştirici içindir.

**11. Fazladan gelen `X-Tenant-Id` yok sayılıyor mu?** Token'daki kiracıyla aynıysa zararsız (gateway zaten token kiracısıyla yeniden yazar). Farklı bir kiracıysa yok sayılmaz: `400 Tenant mismatch` (gateway'de ve CRM'de). GUID olmayan değer okunmaz. Giriş yapılmış isteklerde başlığı göndermeyin; gönderirseniz token kiracısıyla aynı olsun.

**12. Süresi geçmiş ziyarette onay, iptal, arşiv, düzenleme?**

| Eylem | Bugün | Karar |
|---|---|---|
| İptal | `409 visit_cancel_past_day` | Böyle kalır (geçmiş gün için "yapılmadı" ya da "ertele" kullanılır) |
| Onay | İzinli | **Değişecek:** `409` alacak (geçmiş bir ziyareti onaylamak anlamsız). Kod adı pakette belirlenip bildirilecek |
| Arşiv | İzinli | Böyle kalır (temizlik için) |
| Düzenle | Tarih geçmişte kalırsa `400 planned_visit_date_in_past`; bugüne ya da ileri taşımak izinli | Böyle kalır (yeniden planlama) |

## C. Ön sipariş — eczane geçmişi (A05-2.3)

Bugün `GET api/commercial/pre-orders/{id}/pharmacy-history` yalnız `read-all` sahibine ya da siparişin onaycısına açık; temsilci **kendi siparişinde bile 404** alır. **Değişecek (karar):** temsilci kendi siparişlerinde ve ekibinin siparişlerinde görebilecek (sipariş listesindeki görünürlük kuralıyla aynı). O zamana kadar temsilci ekranında bu bölümü gizleyin ya da 404'ü "erişim yok" olarak değil "henüz yok" olarak gösterin.

## D. Çevrimdışı doküman saklama kuralı (DOC-8)

- Telefona indirilen tanıtım/eğitim materyali **en çok 30 gün** saklanır; 30 günü dolan kopya bir sonraki eşitlemede silinir ya da yeniden doğrulanır.
- Onayı biten (katalogda artık yayımlanmamış ya da süresi geçmiş) materyal **ilk eşitlemede** silinir.
- Çıkışta bütün kopyalar silinir (bugünkü davranışınız doğru).
