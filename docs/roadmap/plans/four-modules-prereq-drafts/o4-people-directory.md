# Ö-4: Kişi rehberini İK servisine açma

> **TASLAK, onay değil.** Tek ek paket önerisidir (4a, 4b, 4c üç dilim). Kod izni vermez. Hazırlık tarihi: 2026-12-25.
> Üçüncü sürüm: iki bağımsız inceleme (`docs/records/reviews/four-modules/2026-12-25-prereq-drafts-review.md` ve `…-v2.md`) ve Çalışan DL-3 incelemesinin G-4 bulgusu işlendi.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Kısa cevap

- Rehber **MOD-0288**'indir. Ana paketi `done` ve bu üç işi kapsamıyor: **tek ek paket şart.**
- 4a okuma, 4b kişi açma ve kapama, 4c kullanılan pozisyonu koruma.
- 4a ve 4b, Ö-1'in taşınmasından **sonra** başlar; ikisi de `TrustedServiceTokenValidationExtensions.cs` dosyasını değiştirir.

## Ne ve neden

- **4a.** İK uzmanı "Ayşe" yazar; rehberde Ayşe varsa uyarı çıkar ve aynı kişi ikinci kez açılmaz.
- **4b.** Ayşe'nin işe girişi onaylanınca rehber kaydı kendiliğinden açılır. İşe başlamadan iptal edilirse kaydı pasif olur.
- **4c.** Ayşe'nin çalıştığı pozisyonu biri silmek isterse sistem reddeder: "Bu pozisyonu 1 çalışan kullanıyor."

## Ölçülen durum

| Konu | Bulgu |
|---|---|
| Kişi uçları | `PersonsController`: bul, ara, doğrula. Yazma yok; `IPersonReferenceRepository`'de de yok |
| Arama izni | `platform.person.search`; kiracı rolüne verilemiyor |
| Arama davranışı | Ad ya da kodda metin arar; en çok 100 satır; toplam sayı vermez; durum yazılmazsa pasifler de gelir |
| Türkçe harf | Büyük-küçük harf farkını geçer, **"Ayse" ile "Ayşe"yi eşlemez** |
| Kişi alanları | Ad, kod, durum, profil işareti. Doğum tarihi ve e-posta **yok** |
| Servis kimliği | Platform alıcıları bugün yalnız `Diten.MDM` adını kabul eder |
| Giden servis çağrısı | Platform başka servise servis belirteciyle çağrı **yapmıyor**; belirteç alan istemci yalnız MDM'de var |
| Pozisyon yazma | Bütün belgeyi değiştirir (`ReplaceOneAsync`) ve sürüme bakmaz; aynı anda iki kayıt birbirini ezebilir |
| Elle atama | `PositionAssignment`: `UserId`, `AssignmentType`, `IsCancelled`, tarihler |

## Sözleşme

Ortak kök [öneri]: `/api/internal/v1/organization-directory`. Yalnız dizin kitlesi ve `Diten.HCM` adı. Gateway'e açılmaz. Yanıtlar `Response<T>` zarfındadır.

### 4a. Okuma

| Uç | İstek | Yanıt |
|---|---|---|
| `POST /persons/search` | `{ query, includeInactive: false, take ≤ 100, match: "contains", after: null }` | `{ items: [{ id, displayName, status }], hasMore, nextAfter }` |
| `POST /positions/read` | `{ ids ≤ 100 }` | Birim, durum, başlangıç, bitiş, arşiv |
| `POST /organization-units/read` | `{ ids ≤ 100 }` | Şirket, durum, başlangıç, bitiş, arşiv |
| `POST /position-assignments/read` | `{ positionIds ≤ 100, fromDate }` | `{ items: [{ positionId, userId, effectiveFrom, effectiveTo }] }` |

- Ad gövdede gider; adres satırına ve günlüğe yazılmaz.
- Aramada harf farkı sayılmaz: ı, İ, I, i bir; ş-s, ğ-g, ü-u, ö-o, ç-c. Büyük-küçük harf ve art arda boşluk da sayılmaz.
- `match` isteğe bağlıdır: `contains` (varsayılan, bugünkü davranış) ya da `exact` (adın **tamamı** eşit; harf farkı yine sayılmaz).
- `after` isteğe bağlıdır: önceki yanıtın `nextAfter` değeri. Sıra kişi kimliğidir, bu yüzden sayfa kaymaz. Son sayfada `hasMore` yanlış, `nextAfter` boştur.
- **Atama yanıtı** yalnız iptal edilmemiş **ana** atamaları verir: `fromDate` günü geçerli olanlar **ve** sonra başlayacaklar. Bu yüzden tek gün (`onDate`) sorulmaz.
- Pozisyon ve birim yanıtında `changeInProgress` alanı **4a'dan başlayarak her zaman vardır**; 4c gelene dek `false` döner, 4c gerçek değeri verir [öneri]. Alan yoksa İK servisi yanıtı bozuk sayar ve onayı bekletir. Sunucu **önce işareti, sonra kaydı** okur.
- İstenen ama bulunmayan kimlik yanıtta yoktur; başka kiracınınki de aynı şekilde görünmez.

**Yaygın ad isteği takmasın.** Rehberde 101 "Ayşe Yılmaz" olsa ve sayfa bulunmasa istek hiç gönderilemezdi. İK servisi `exact` ile arar ve `hasMore` bitene kadar sayfaları okur.
Üst sınır 10 sayfadır (1000 kişi) [öneri] ve İK servisinin ayarıdır. Hiçbir durumda "benzer yok" sayılmaz; **kullanıcıya "atla" düğmesi verilmez** (K14). İki durum ayrı söylenir:

| Durum | Ne olur | Kullanıcı ne görür |
|---|---|---|
| Bir sayfa okunamadı ya da ekranda toplam 10 saniye doldu (geçici) | Yeniden denenir; karar anında istek "Onay bekliyor" kalır | "Benzer kişi denetimi şu an yapılamadı. Taslağınız kayıtlı, biraz sonra yeniden deneyin." |
| 1000 kişi okundu, daha var (kalıcı) `PERSON_SEARCH_LIMIT_EXCEEDED` [öneri] | **Yeniden denenmez**, işletime bildirilir. İşletim ayarı yükseltir, kullanıcı denetimi yeniler. Karar anında çıkarsa sürüm 7 ekinin M-5'i gelene dek istek **bekler** ve uyarı nedeni gösterir; M-5 ile nedeniyle taslağa döner | "Rehberde bu adla 1000'den çok kayıt var, denetim tamamlanamadı. Taslağınız kayıtlı. Destek ekibine bildirildi; sınır yükseltilince yeniden denetleyin." |

**Bilinen sınır:** sayfalar okunurken eklenen kişi atlanabilir. Karar anında arama yinelendiği için kabul edilir.

**Neden `userId`, neden yalnız "dolu mu" değil?** Kural K9: pozisyonda başkasının elle ataması varsa pozisyon doludur; atanan hesabın e-postası Ayşe'nin iş e-postasıyla aynıysa boş sayılır.
Rehber e-postayı bilmez, bu yüzden "dolu mu" sorusunu tek başına yanıtlayamaz. En az veri hesabın kimliğidir: ad, e-posta ve kişi kimliği dönmez.
İK servisi e-postayı var olan `internal/users/contacts` ucundan alır. O uç kapalı hesabı döndürmez; e-posta gelmezse pozisyon **dolu** sayılır.

**Çalışan DL-3 metniyle fark.** `HCM-EMP-DL3-v0.2.md` `{ query, includeInactive, take }` gönderir ve `{ items, hasMore }` okur. Yeni alanlar isteğe bağlı olduğu için o istek geçerli kalır.
Ama 100 sınırını aşmak için DL-3'ün "Dizin araması" maddesine **bir satır** gerekir: `match: "exact"` gönder, `nextAfter` ile sonuna kadar oku.
Öteki üç okuma karar anı içindir (Çalışan DL-5); DL-3'te form bunları kullanıcının izniyle okur.

### 4b. Kişi yazma

| Uç | İstek | Ne yapar |
|---|---|---|
| `POST /persons` | `{ operationKey, displayName, requestedByUserId }` | Etkin kişi açar |
| `POST /persons/{id}/activate` | `{ operationKey, requestedByUserId }` | Pasif kişiyi etkinleştirir |
| `POST /persons/{id}/deactivate` | `{ operationKey, requestedByUserId }` | Etkin kişiyi pasifleştirir |

Yanıt 200: `{ personId, previousStatus, currentStatus, changedByThisKey }`.

**İşlem anahtarı.** Aynı anahtar ikinci kez hiçbir şeyi değiştirmez ve **ilk** yanıtı döndürür. Arada başka biri kişiyi değiştirmiş olsa da böyledir.
Örnek: bağlantı koptu, İK servisi aynı isteği yineledi; ikinci bir Ayşe açılmaz.
Anahtarın kaydı, kişi değişikliği ve denetim satırı aynı işlemde yazılır.

- Kayıt şunları tutar: kiracı, anahtar, **işlem türü**, **kişi kimliği**, içerik özeti, ilk yanıt. Aynı anahtar başka işlemle, başka kişiyle ya da başka adla gelirse 409.
- Kişi zaten istenen durumdaysa 200 ve `changedByThisKey: false`. Telafi buna dayanır: İK servisi yalnız kendi açtığını geri kapatır.
- `Deprecated` ya da `Deleted` durumundaki kişi etkinleştirilmez: 409 `PERSON_NOT_ACTIVATABLE` [öneri].

### 4c. Kullanım koruması

| Kayıt | Açık istihdam varsa reddedilen |
|---|---|
| Pozisyon | Arşiv, silme, durumu "açık" dışına alma, bitiş yazma, başlangıcı istihdamdan sonraya alma, birim değiştirme |
| Birim | Arşiv, silme, durum değiştirme, bitiş yazma, şirket değiştirme |

**Yarış.** Can pozisyonu silerken İK Ayşe'yi aynı pozisyona alabilir. "Önce sor, sonra yaz" yetmez: yanıt "kimse yok" iken Ayşe araya girer.
Kural: **iki taraf da önce niyetini yazar, sonra ötekine bakar.** Böylece en az biri ötekini görür.

| Adım | Platform | İK servisi |
|---|---|---|
| 1 | "Değişiklik sürüyor" işaretini yazar (tekil: kiracı + kayıt; işlem kimliği, 30 saniyelik süre sonu) | İsteği "karar işletiliyor" yapar; bu niyetin süresi yoktur |
| 2 | Kaydı okur; korunan alan değişiyorsa `GET /api/internal/hcm/directory-usage` ile sorar | Pozisyonu ve birimi 4a ile okur |
| 3 | Kullanan yoksa **aynı işlemde** kendi işaretini siler ve değişikliği yazar; silinen işaret sayısı 1 değilse işlem geri alınır, 409 | `changeInProgress` doğruysa bekler, yeniden dener; kapalıysa kural reddi |
| 4 | Kullanan varsa ya da yanıt yoksa yalnız işareti siler, 409 ya da 503 döner | Açıksa kesinleştirir |

- **Okuma sırası.** İşaret kayıttan **önce** okunur. Ters sırada İK servisi pozisyonu "açık" okur, Platform o anda silip işaretini kaldırır, İK "işaret yok" der ve Ayşe silinmiş pozisyona girer.
  Kullanım yanıtında da sıra vardır: **önce istekler, sonra istihdamlar**. Yoksa tam o anda istihdama dönüşen istek ikisinde de görünmez.
- Bu okumalar birincil sunucudan, işaret ve niyet yazmaları çoğunluk onayıyla yapılır (`OrganizationUnitRepository` bugün birincilden okuyor).
- **Süresi dolan işaret, silinene dek "sürüyor" sayılır.** Yoksa süre tam yazma sırasında dolarsa İK "yok" sanar. Platform'un son adımı süreye değil, kendi işaretinin hâlâ durmasına bakar.
- **Süre 30 saniyedir:** belirteç alma ve kullanım sorusu (3'er saniye) ile kaydın kendisine bol bol yeter; çöken işlemden sonra kullanıcıyı uzun bekletmez. Süre veri tabanı saatiyle ölçülür.
- **Temizlik:** aynı kayda gelen sonraki değişiklik süresi dolmuş işareti devralır; kimse gelmezse veri tabanının süre dizini siler (yaklaşık bir dakikada bir). İK en geç bununla açılır.
- İşaret ayrı koleksiyondadır. Pozisyon yazımı bütün belgeyi değiştirdiği için kaydın içine konan işaret ezilirdi.
- Altı işleyici de işareti **kaydı okumadan önce** alır; yalnız ad değişse bile. İK servisine ise yalnız korunan alan değişiyorsa sorulur.
- Kullanım sorusu 3 saniye bekler; yanıt gelmezse değişiklik reddedilir.
- Kiracının çalışan modülü hakkı **hiç yoksa ya da kaldırıldıysa** sorulmaz, değişiklik geçer. Hak **geçici askıdaysa** çalışanlar durduğu için koruma sürer [öneri]; hak okunamazsa 503.

**İK tarafından istenen üç şey** (Çalışan DL-5 ve DL-6 metnine girmeli; bugün yok): (1) kullanım sorgusu **kararı işletilen istekleri** de sayar, önce onları okur;
(2) İK servisi niyetini yazdıktan **sonra** pozisyonu ve birimi okur, `changeInProgress` görürse bekler; (3) son adımdaki kural denetimi dizini **yeniden okur**, eski yanıtı kullanmaz.

**Korunan yollar:** iki denetleyicinin `PUT`, `archive` ve `DELETE` uçları. `PUT {id}/reporting-lines` aynı işleyiciye gider ama durum, tarih ve şirketi depodan okur, değiştirmez;
bu yüzden İK servisine sorulmaz, adı testte yazılıdır.

### Hatalar

| Durum | Yanıt |
|---|---|
| Belirteç yok, geçersiz, yanlış kitle ya da yanlış servis adı | 401 ya da 403 (var olan alıcı kuralı) |
| Kişi yok ya da başka kiracıda | 404 |
| Biçimsiz istek, boş ad, 100'den çok kimlik, bilinmeyen `match`, bozuk `after` | 400 |
| Aynı anahtar, farklı işlem, kişi ya da ad | 409 `DIRECTORY_OPERATION_KEY_REUSED` [öneri] |
| Kullanılan pozisyon ya da birim | 409 `DIRECTORY_ITEM_IN_USE` [öneri] ve sayı: "1 çalışan ya da süren işe giriş kullanıyor" |
| Aynı kayıtta başka değişiklik sürüyor | 409 `DIRECTORY_CHANGE_IN_PROGRESS` [öneri] |
| İK servisine sorulamadı | 503 `DIRECTORY_USAGE_UNAVAILABLE` [öneri] |
| Veri tabanı okunamadı | 503; boş liste dönmez |

Süre ve yineleme: `o3-service-pairs.md` içindeki ortak tablo.

## Dosyalar (kök `services/Diten.Platform/`)

- **4a:** `src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs`; yeni iç denetleyici; `Features/TenantOrganization/Queries` ve işleyicileri; dört depo okuması.
  Ad eşlemesi için: `PersonReference`'a sadeleştirilmiş ad alanı, `PlatformSchemaManifest.Organization.cs` içinde dizini (kiracı + sade ad + kimlik) ve **eski kayıtları dolduran**, yinelenebilir bir kerelik iş.
- **4b:** `IPersonReferenceRepository.cs`, `PersonReferenceRepository.cs`, üç komut ve işleyicisi, işlem anahtarı koleksiyonu ve tekil dizini (kiracı + anahtar).
- **4c:** `UpdatePosition`, `ArchivePosition`, `DeletePosition`, `UpdateOrganizationUnit`, `ArchiveOrganizationUnit`, `DeleteOrganizationUnit` işleyicileri; işaret koleksiyonu, tekil dizini ve süre dizini;
  `PositionRepository.cs` ve `OrganizationUnitRepository.cs` (pozisyon yazımı bugün işlem içinde değil);
  **yeni giden istemci**: kimlik servisinden belirteç alma (örnek: MDM'deki `AuthProductIdentityWorkflowServiceIdentityProvider.cs`), adres ve süre ayarı, ayar eksikse değişikliği reddetme;
  `ITenantModuleAccessService` okuması; organizasyon ekranlarının 7 dilde iki mesajı.
- Var olan kişi ve pozisyon uçlarının davranışı **değişmez**; ana paketin MOD-0007 eki bunu istiyor. Bilinen iki istisna 4c'dendir: kullanılan kaydın reddi ve aynı kaydı aynı anda değiştiren iki kişiden birinin 409 alması.

## Kiracı ve yetki

- Kiracı yalnız belirteçten gelir. Gövdede kiracı kabul edilmez.
- Kullanıcının rehber izni aranmaz; İK servisi kendi ucunda `create_draft` ve kiracı geneli izin ister.
- Üç yazma komutu denetim satırı ister (AUD-001), `tests/architecture/audit-ledger/Diten.Platform.md` içindeki `platform-islem-ici` yoluyla.
  Aktör servis, isteyen kullanıcı ayrı alandadır. Denetime kişinin **adı yazılmaz**, yalnız kimliği.

| Komut | Olay (öneri) | Yol |
|---|---|---|
| Kişi aç | `Create` | a, işlem içi |
| Etkinleştir, pasifleştir | `Update` | a, işlem içi |

## Kabul maddeleri (öneri)

**4a.** (1) Kullanıcı belirteci, iş akışı belirteci ve `Diten.MDM` reddedilir. (2) Pasif kişi varsayılan aramada yoktur. (3) "ışık özgür" araması "IŞIK ÖZGÜR"ü, "ayse" araması "Ayşe"yi bulur (Çalışan AC-21 birincisini ister).
(4) Aynı adda 101 kişi varken ilk sayfada `hasMore` doğrudur; `nextAfter` ile 101'inin hepsi **birer kez** okunur. (5) Başka kiracının kişisi, pozisyonu, birimi ve ataması görünmez.
(6) `exact` "Ayşe Yılmaz" araması "AYSE YILMAZ"ı bulur, "Ayşe Yılmazer"i bulmaz. (7) Gelecek ay başlayacak ana atama döner; iptal edilen, biten ve ikincil atama dönmez.
(8) Atama yanıtında ad, e-posta ve kişi kimliği yoktur. (9) Eski kayıtlar doldurma işinden sonra da bulunur.

**4b.** (10) Aynı anahtarla eşzamanlı iki açma isteği tek kişi üretir. (11) Aç, başkası pasifleştirsin, aç isteği yinelensin: kişi pasif kalır, ilk yanıt döner.
(12) Aynı anahtar farklı adla, başka işlemle ya da başka kişiyle 409. (13) Denetim satırı ya da anahtar kaydı yazılamazsa kişi de yazılmaz.
(14) Zaten etkin kişide `changedByThisKey` yanlıştır. (15) `Deprecated` ve `Deleted` kişi etkinleştirilemez.

**4c.** (16) Tablodaki on bir yolun her biri ayrı ayrı reddedilir ve sayı döner. (17) Modül hakkı olmayan kiracıda İK servisine çağrı gitmez, değişiklik geçer; askıdaki kiracıda çağrı gider.
(18) İK servisi 3 saniyede yanıt vermezse 503; kayıt değişmez, işaret kalmaz. (19) Yalnız adı değişen pozisyon kaydedilir ve İK servisine çağrı **yapılmaz** (çağrı sayacıyla).
(20) Yarış: Platform kullanım yanıtını beklerken İK aynı pozisyona işe girişi işletir. İki sırada da ikisi birden geçmez.
(21) Değişiklik yarıda çöker: işaret 30 saniye sonra devralınabilir ya da silinir, kayıt yeniden değiştirilebilir. İşareti alınmış eski işlem geç uyanırsa yazamaz.
(22) Süresi dolmuş ama silinmemiş işaret varken `changeInProgress` doğrudur. (23) Okuma tam işaret ile kayıt arasında durdurulur, Platform o anda siler: İK pozisyonu kapalı görür, işe giriş geçmez.

İK tarafında (DL-3): 101 aynı adlı kişinin hepsi aday olur, karar verilince gönderim açılır. 1000 kişi geçer; **1001 kişide** gönderim kapalıdır, kalıcı durumun iletisi görünür, arka planda yineleme olmaz;
sınır yükseltilince aynı taslak denetimden geçer.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Servis adı denetimi kaldırılır | 1 |
| Harf eşlemesi kaldırılır | 3, 6 |
| `hasMore` hep yanlış döner · `after` yok sayılır | 4 |
| `exact` "içinde geçer" gibi çalışır | 6 |
| Kiracı süzgeci kaldırılır (dört okumanın her birinde) | 5 |
| Atama yalnız `fromDate` gününe bakar · iptaller de döner | 7 |
| İşlem anahtarı dizini kaldırılır | 10 |
| Yinelemede ilk yanıt yerine bugünkü durum döner | 11 |
| Anahtar karşılaştırmasından işlem türü ya da kişi çıkarılır | 12 |
| Denetim satırı işlemin dışına alınır | 13 |
| On bir korunan yolun her biri sırayla çıkarılır (11 ayrı bozma) | 16, yalnız o yolun testi |
| "Yanıt yok" durumunda geçiş verilir | 18 |
| İşaret hiç yazılmaz · işaret kullanım sorusundan sonra yazılır · `changeInProgress` hep yanlış döner | 20 |
| Son adım silinen işaret sayısına bakmaz | 21 |
| Süresi dolan işaret "yok" sayılır | 22 |
| 4a'da önce kayıt, sonra işaret okunur | 23 |
| Kullanım yanıtında önce istihdam, sonra istek okunur | 20'nin İK yarısı |
| Pozisyon ve birim yanıtından `changeInProgress` çıkarılır (4a kabulü: alan vardır, değeri `false`) | 4a'nın alan testi [eklenecek] |
| 1001 kişide sınır yok sayılır · kalıcı durum geçici gibi yinelenir | DL-3'teki 1001 kişi testi |
| İK istemcisi ikinci sayfayı okumaz | DL-3'teki 101 kişi testi |

20'nin İK yarısı (niyetten sonra okuma) HCM'de ölçülür; Çalışan DL-5 metnine de yazılır.

## Saat

| Dilim | Çalışan paketi | Bu taslak | Fark nedeni |
|---|---|---|---|
| 4a | 3–4 | 4,5–6,5 | Harf eşlemesi, yeni ad alanı, dizin, eski kayıtların doldurulması; tam ad ve sayfalama +0,5 |
| 4b | 3,5–5,5 | 3,5–5,5 | — |
| 4c | 3–4 | 6–8,5 | Giden servis istemcisi yok; yarışı kapatan işaret; 11 yolun ayrı bozulması. İncelemenin 5–7'si işareti içermiyor |
| **Toplam** | **9,5–13,5** | **14–20,5** | |

## Bekleyen iş

4a: Çalışan DL-3 ve DL-5. 4b: DL-5 ve DL-6. 4c hiçbirini durdurmaz, DL-6'dan sonra yazılır ve **ilk gerçek çalışandan önce** biter.
4a, Ö-3'ün dizin çiftini ve Ö-1'in taşınmasını bekler. 4c, Ö-3'ün Platform → HCM çiftini de bekler.
Hesap–kişi bağı bu işte değildir: `o7-account-person-link.md`.

## Kimlik ve keşif

- Kimlik: **ID: ayrılacak**, üst kimlik MOD-0288.
- `--discover "person directory service access"`: çıkış 3, inceleme gerekli. Rapor `9e1333784e33…`. Sahip olarak MOD-0288 çıktı.
- **Dikkat:** `origin/hr-future` dalında başka bir MOD-0288-FU02 var: "Person Reference Directory Projection" (kişi kaydını İK'dan besleme, 2026-08-10).
  Konusu 4b'ye çok yakın ve ana daldaki FU02 ile numarası çakışıyor. Yeni paket bu eski taslağın yerini aldığını açıkça yazmalı.

## Sahibe düşen onay

Paket yazılıp incelendikten sonra tek «onayla». Paket üç dilimi de kapsar.

## Açık sorular

1. `hr-future` dalındaki eski FU02 taslağı bırakılsın mı? **Öneri:** evet, bu paket yerini alır.
2. Türkçe harf eşlemesi rehberde mi, İK servisinde mi yapılsın? **Öneri:** rehberde; İK servisi yalnız gelen satırları karşılaştırabilir, gelmeyeni göremez.
3. Karar anında yönetici (K13) servis kimliğiyle hesaplanacak mı? Öyleyse pozisyon yanıtına `reportsToPositionId` eklenmeli. Çalışan DL-5 yazarına sorulmalı.
4. Birimin başlangıcını ileri almak korunsun mu? Pozisyonda korunuyor, birimde iki belgede de yok. **Öneri:** evet; paket yazılırken karara bağlanır.
