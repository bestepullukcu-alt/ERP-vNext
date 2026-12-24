# Ö-7: hesap ile kişinin bağı

> **TASLAK, onay değil.** Kod izni vermez. İkinci sürüm: kapanış incelemesi işlendi. Hazırlık tarihi: 2026-12-25. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Bu işi **kimlik tarafı** yapar (2026-12-24'te üstlendi). Bu dosya bizim beklediğimiz sözleşmedir; onlar değiştirebilir. **[öneri]** yazan adlar kesin değildir.

## Kimlik tarafına gönderilecek mesaj (kopyalayın)

```text
Merhaba,

Kullanıcı hesabı ile kişi bağını siz üstlenmiştiniz. Çalışan ve İzin modülleri bunu bekliyor.
Neden: Ayşe hesabıyla girip izin isteyince sistem "bu hesap hangi kişi?" diye soracak. Bugün kullanıcı kaydında kişi alanı yok.

İstediğimiz: kullanıcı kaydına PersonId alanı ve kimlik servisinde, Gateway'e açılmayan beş iç uç (adlar öneridir):

1. Bağsız hesap ara
   POST /internal/users/person-links/search-unlinked
   { tenantId, query, take (en çok 50) } -> { items: [{ userId, displayName, email }], hasMore }
   query en az 2 harf; boş ya da kısa ise 400. Kapalı, tedarikçi, servis ve platform hesapları gelmez.
2. Bağla
   POST /internal/users/person-links/link
   { tenantId, operationKey, userId, personId, requestedByUserId } -> { userId, personId, changedByThisKey }
3. Bağı geri al
   POST /internal/users/person-links/unlink
   { tenantId, operationKey, linkOperationKey, userId, personId, requestedByUserId } -> aynı yanıt
   Yalnız linkOperationKey ile kurulmuş ve hâlâ aynı olan bağı çözer; değilse changedByThisKey: false.
4. Hesaptan kişiye, toplu
   POST /internal/users/person-links/persons-by-users
   { tenantId, userIds (en çok 500) } -> { items: [{ userId, personId }] }
5. Kişiden hesaba, toplu
   POST /internal/users/person-links/users-by-persons
   { tenantId, personIds (en çok 500) } -> { items: [{ personId, userId, isActive }] }

Kurallar:
- Bir hesabın en çok bir kişisi, bir kişinin en çok bir hesabı olur; veri tabanında tekil dizinle korunur.
- Aynı operationKey ikinci kez hiçbir şeyi değiştirmez, ilk yanıtı döndürür. Aynı anahtar farklı içerikle 409.
- Hesap ya da kişi başkasına bağlıysa 409. Hesap yok ya da başka kiracıdaysa 404. Okunamıyorsa 503, boş liste değil.
- 4 ve 5'te bağı olmayan ya da başka kiracıdaki kimlik yanıtta yer almaz.
- Hesap silinince bağ boşalır, kişi yeniden bağlanabilir. Hesap kapatılınca bağ kalır.
- Bağ hiçbir rol ya da izin vermez. Bağlama ve geri alma denetim kaydına yazılır; ad ve e-posta yazılmaz.
- Erişim: bugünkü internal/users uçlarının iç anahtarı yeter; yazma (2 ve 3) için servis belirteci öneriyoruz. Seçiminizi 28 Aralık'a kadar yazarsanız bizim tarafı ona göre hazırlarız.

Sıra: aynı servise bizden iki küçük iş girecek (üç yeni çalışan izni ve İK servisinin kimliği). Hedefimiz 30 Aralık. Sizin işiniz onlardan sonra girerse çakışma olmaz.
Tarih: 4 Ocak 2027'de ana dalda olması gerekiyor. İlk bağlanacak hesaplar İK yetkililerininki; onlar bağlanmadan kimse izin hakkı giremiyor.

Bir de bağlı olduğumuz işiniz var: MOD-0033-FU05 (şirket adını okuyan servis kimliği). Onayı 18 Aralık'ta yazıldı; kodunu göremedik. Onun da 4 Ocak 2027'de ana dalda olması gerekiyor; ilk gerçek çalışan ondan önce aktif olamıyor.

Bu iki işi 4 Ocak'a yetiştirebilir misiniz?
```

## Ne ve neden

Ayşe sisteme hesabıyla girer. İzin isteyince sistem "bu hesap hangi çalışan?" diye sormalı. Bugün kullanıcı kaydında kişi alanı **yok**; bu soru yanıtsız.
Yol: **hesap → kişi → çalışan**. Sahip kararı (A-1, 2026-12-24): bağ MOD-0360'ta, kullanıcı kaydındaki `PersonId` alanında durur. Bağ kimseye yetki vermez.

## Kim ne bekliyor

| Bekleyen | Neye ihtiyacı var |
|---|---|
| Çalışan DL-8 | Bağsız hesap arama (formda ve profilde); karar anında ve profilden bağlama; telafide geri alma; liste ve profilde "hesabı var mı"; onaylayan kendi kişisi mi (K5: kişi → hesap) |
| Çalışan DL-9 | "Oturumdaki hesap hangi kişi?" (`/me/employment-summary`); bağ yoksa 404 |
| İzin DL-4 | Aynı `/me` yolu, DL-9 üzerinden. Bağ yoksa çalışan izin isteyemez |
| İzin'in geçici kaynağı seçilirse | Sonradan aktarma için **toplu "hesap → kişi"** okuması |

## Sözleşme

Kök [öneri]: `/internal/users/person-links`. Gateway'e açılmaz. Kimlik biçimini kimlik tarafı seçer: var olan `internal/users/*` uçları gibi `X-Internal-Api-Key` ya da servis belirteci.
**İki yazma ucunda servis belirteci daha güvenlidir** [öneri]: iç anahtar bütün servislerde aynıdır. O zaman Ö-3 tablosuna bir HCM çifti daha gerekir (+0,5–1 saat, Ö-3).

| # | Uç | İstek | Yanıt 200 |
|---|---|---|---|
| 1 | `POST …/search-unlinked` | `{ tenantId, query, take ≤ 50 }` | `{ items: [{ userId, displayName, email }], hasMore }` |
| 2 | `POST …/link` | `{ tenantId, operationKey, userId, personId, requestedByUserId }` | `{ userId, personId, changedByThisKey }` |
| 3 | `POST …/unlink` | `{ tenantId, operationKey, linkOperationKey, userId, personId, requestedByUserId }` | `{ userId, personId, changedByThisKey }` |
| 4 | `POST …/persons-by-users` | `{ tenantId, userIds ≤ 500 }` | `{ items: [{ userId, personId }] }` |
| 5 | `POST …/users-by-persons` | `{ tenantId, personIds ≤ 500 }` | `{ items: [{ personId, userId, isActive }] }` |
| 6 | `GET /internal/users/contacts` (var) | Değişmez | Değişmez; kişi alanı **eklenmez** |

**Kurallar**

- **İki yönde tek:** bir hesabın en çok bir kişisi, bir kişinin en çok bir hesabı olur. Veri tabanında tekil dizinle korunur (kiracı + kişi; yalnız dolu ve silinmemiş kayıtlar). Yalnız kodla bakmak yetmez.
- **Kim aranır:** etkin, bağsız, insan hesapları. Tedarikçi, servis ve platform hesapları listelenmez ve bağlanamaz. Türü boş (`Unknown`) hesap **listelenir**: kullanıcı ekleme formu türü boş bırakabiliyor.
- **Arama adres listesine dönüşmez:** boşluklar atıldıktan sonra en az 2 harf; boş ya da kısa sorgu 400. Sayfa yoktur, en çok 50 satır döner.
- E-posta yalnız 1. uçta döner; seçilince formdaki iş e-postasını doldurur (AC-49). Bütün uçlarda günlüğe yalnız **adet** yazılır; aranan metin ve kimlik listesi yazılmaz.
- **İşlem anahtarı** (Ö-4b ile aynı): kayıt işlem türünü, hesabı, kişiyi ve ilk yanıtı tutar. Aynı anahtar ikinci kez hiçbir şeyi değiştirmez, ilk yanıtı verir. Farklı içerikle 409.
- Çift zaten bağlıysa ve başka anahtar geldiyse 200, `changedByThisKey: false`. Çalışan modülü böyle bir bağı geri almaz.
- **Geri alma** yalnız `linkOperationKey` ile kurulmuş, hâlâ aynı olan çifti çözer. Arada başka biri bağı değiştirdiyse hiçbir şeyi çözmez: 200, `changedByThisKey: false`.
- 4 ve 5: bağı olmayan, bilinmeyen ya da başka kiracıdaki kimlik yanıtta **yoktur**. Uç "yok" ile "yabancı"yı ayırmaz. Kapalı hesabın bağı da döner; 5'te `isActive` bunu söyler.
- **Silinen hesabın** bağı silme ile aynı işlemde boşalır, kişi yeniden bağlanabilir; boşalma da denetime yazılır. Kapatılan (pasif) hesabın bağı kalır.
- Kişinin rehberde olduğunu bu servis denetlemez; onu çağıran (İK servisi) bilir. Kimlik servisi rehbere bağlanmaz.

| Durum | Yanıt |
|---|---|
| Kimlik bilgisi yok ya da yanlış | 401; servis belirtecinde yanlış ad ya da kitle 403 |
| Boş kiracı, boş liste, sınır aşımı, 2 harften kısa arama | 400 |
| Hesap yok, silinmiş ya da başka kiracıda | 404 |
| Hesap kapalı ya da uygun türde değil | 409 `ACCOUNT_NOT_LINKABLE` [öneri] |
| Hesap başka kişiye bağlı | 409 `USER_ALREADY_LINKED` [öneri] |
| Kişi başka hesaba bağlı | 409 `PERSON_ALREADY_LINKED` [öneri] |
| Aynı anahtar, farklı içerik | 409 `LINK_OPERATION_KEY_REUSED` [öneri] |
| Veri tabanı okunamadı | 503; boş liste dönmez |

Süre ve yineleme `o3-service-pairs.md` içindeki ortak tablodadır. İK servisi 503'ü ya da sessizliği "bağ yok" diye okumaz.

## Dosyalar (`services/Diten.AuthService/`, kimlik tarafı kesinleştirir)

`User` varlığına `PersonId`; kullanıcı deposu; tekil dizin; işlem anahtarı koleksiyonu; iki komut, üç sorgu ve işleyicileri; iç denetleyici; denetim olayları; testler.
Silme yolu da değişir: `DeleteUserCommandHandler.cs` bugün bağı bilmiyor.
Eski kayıtların doldurulması gerekmez: alan boş başlar.

## Kiracı ve yetki

- Her sorgu `tenantId` ile sınırlıdır; platform hesabı kiracı ucunda hiç görünmez.
- Kullanıcının iznini **çağıran** denetler: İK servisi formda `create_draft`, profilde `link-account`, ikisinde de `read-tenant-wide` ister. Kendi hesabını kimse kendine bağlayamaz (K5).
- **Bağ hiçbir rol ya da izin vermez**, belirtece yazılmaz.
- Denetim (AUD-001): iki yazma komutu için olay, yol `tests/architecture/audit-ledger/Diten.AuthService.md`'ye göre. O listede kabul edilmiş izler dar; hangi izin kullanılacağını kimlik tarafı seçer.
  Yalnız kimlikler, isteyen kullanıcı ve sonuç yazılır; ad ve e-posta yazılmaz.

| Komut | Olay [öneri] |
|---|---|
| Bağla | `auth.user.person-linked` |
| Geri al; hesap silinince boşalma | `auth.user.person-unlinked` |

## Kabul maddeleri (öneri)

1. Aynı kişiye iki hesabı ya da aynı hesaba iki kişiyi aynı anda bağlayan iki istekten yalnız biri geçer.
2. Bağlama isteği yinelenince ikinci bağ ve ikinci denetim satırı oluşmaz; ilk yanıt döner.
3. Bağı bu anahtar kurduysa geri alma çözer; başkası kurduysa ya da sonradan değiştiyse çözmez.
4. Arama bağlı, kapalı, tedarikçi, servis ve platform hesaplarını göstermez.
5. Başka kiracının hesabı aramada ve iki toplu okumada görünmez; bağlama 404 döner.
6. 500 kimlik tek çağrıda okunur; 501 kimlik 400 alır; bağsız kimlik yanıtta yoktur.
7. Bağ kurulunca kullanıcının rolleri, izinleri ve belirteci değişmez.
8. Denetim satırı yazılamadığında ne olacağı seçilen yola göre yazılıdır ve ölçülür; satırda ad ve e-posta yoktur.
9. Boş, yalnız boşluk ve tek harfli arama 400 alır; hiçbir hesap dönmez.
10. Bağlı hesap silinince bağ boşalır ve aynı kişi yeni hesaba bağlanır. Hesap yalnız kapatılınca bağ kalır ve kişi başka hesaba bağlanamaz.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Tekil dizin kaldırılır | 1 |
| Yinelemede bugünkü durum döner | 2 |
| Geri alma `linkOperationKey`'e bakmaz | 3 |
| Hesap türü ya da etkinlik süzgeci kaldırılır | 4 |
| Kiracı süzgeci kaldırılır (beş uçta ayrı ayrı) | 5 |
| Bağ kurulunca rol verilir | 7 |
| En az 2 harf kuralı kaldırılır | 9 |
| Silme yolu bağı boşaltmaz | 10 |

## Saat ve sıra

3,5–5,5 saat (Çalışan paketinin tahmini). Toplu okumalar bunun üstüne +0,5 [öneri]: **4–6**. Süre kimlik tarafınındır; onlar doğrular.
Ö-3, Ö-6 ve Ö-7 aynı servisin aynı dosyalarına dokunur, **aynı anda yazılmaz**. Sıra: Ö-6, **Ö-3'ün tamamı**, sonra Ö-7. Ö-3 bölünürse Çalışan DL-4 ve DL-5 kimlik tarafını bekler.
Tarih: Ö-7 en geç **4 Ocak 2027**'de ana dalda olmalı; olmazsa Çalışan DL-8, DL-9 ve gerçek izin kullanımı 10 Ocak'a yetişmez.

## Kapsam dışı: "Çalışan" rolü

Bağı olan etkin çalışana hazır bir rolün kendiliğinden verilmesi **ayrı iştir** ve sahibin ayrıntı onayını bekliyor. Kimlik tarafı onu da üstlendi, ama bu sözleşmeye karışmaz (madde 7).

## Kimlik ve keşif

- Kimlik: **ID: ayrılacak**, üst kimlik MOD-0360. FU01 ve FU02 dolu; ana paket `done`. Numarayı ve paketi kimlik tarafı açar.
- `--discover "account person link"`: çıkış 3, yalnız Gateway yolları çıktı. Rapor `1f961a12e4d0…`
- `--discover "user employee account linking"`: çıkış 3; Çalışan kuyruğundaki kendi iş satırımız çıktı, aynı işi yapan paket yok. Rapor `488e37716f29…`

## Sahibe düşen

Yukarıdaki mesajın kimlik modülü sorumlusuna iletilmesi. Kod onayı onların paketi yazılınca, onların tarafında istenir.

## Açık sorular

1. İç anahtar mı, servis belirteci mi? **Öneri:** okuma iç anahtar, yazma servis belirteci.
2. Kişi zaten bağlıyken hesap değişimi (Ayşe'nin yeni hesabı) nasıl yapılacak? İlk sürümde profilden bağ kaldırma yok; **öneri:** kimlik tarafında yetkili bir yönetici işlemi, sonraki sürüm.
3. Silinen hesabın bağı boşalsın mı? **Öneri:** evet; yoksa Ayşe bir daha bağlanamaz.
