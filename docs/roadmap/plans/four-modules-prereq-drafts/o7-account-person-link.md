# Ö-7: hesap ile kişinin bağı

> **TASLAK, onay değil.** Kod izni vermez. Hazırlık tarihi: 2026-12-25. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Bu işi **kimlik tarafı** yapar (2026-12-24'te üstlendi). Bu dosya bizim beklediğimiz sözleşmedir; onlar değiştirebilir. **[öneri]** yazan adlar kesin değildir.

## Kimlik tarafına gönderilecek mesaj (kopyalayın)

> Merhaba. Kullanıcı hesabı ile kişi bağı (Ö-7) sizde. Çalışan ve İzin modülleri bunu bekliyor. Beklediğimiz sözleşme: `docs/roadmap/plans/four-modules-prereq-drafts/o7-account-person-link.md`.
> Kısaca beş uç: bağsız hesap arama, bağlama, bağı geri alma, hesaptan kişiyi okuma (toplu), kişiden hesabı okuma (toplu).
> Dört cevap rica ediyoruz:
> 1. Sözleşme böyle uygun mu? Değilse hangi satır değişsin?
> 2. Hangi dalda çalışıyorsunuz, hangi gün ana dala girer?
> 3. Uçlar iç anahtarla mı, servis belirteciyle mi açılacak?
> 4. Bizim iki küçük işimiz (servis kimliği Ö-3, üç izin Ö-6) aynı dosyalara dokunuyor. Hangisi önce girsin?
> Not: ilk bağlanacak hesaplar İK yetkililerininki olacak; onlar bağlanmadan kimse izin hakkı giremiyor.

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
- E-posta yalnız 1. uçta döner; seçilince formdaki iş e-postasını doldurur (AC-49). Aranan metin günlüğe yazılmaz.
- **İşlem anahtarı** (Ö-4b ile aynı): kayıt işlem türünü, hesabı, kişiyi ve ilk yanıtı tutar. Aynı anahtar ikinci kez hiçbir şeyi değiştirmez, ilk yanıtı verir. Farklı içerikle 409.
- Çift zaten bağlıysa ve başka anahtar geldiyse 200, `changedByThisKey: false`. Çalışan modülü böyle bir bağı geri almaz.
- **Geri alma** yalnız `linkOperationKey` ile kurulmuş, hâlâ aynı olan çifti çözer. Arada başka biri bağı değiştirdiyse hiçbir şeyi çözmez: 200, `changedByThisKey: false`.
- 4 ve 5: bağı olmayan, bilinmeyen ya da başka kiracıdaki kimlik yanıtta **yoktur**. Uç "yok" ile "yabancı"yı ayırmaz. Kapalı hesabın bağı da döner; 5'te `isActive` bunu söyler.
- **Silinen hesabın** bağı boşalır, kişi yeniden bağlanabilir. Kapatılan (pasif) hesabın bağı kalır.
- Kişinin rehberde olduğunu bu servis denetlemez; onu çağıran (İK servisi) bilir. Kimlik servisi rehbere bağlanmaz.

| Durum | Yanıt |
|---|---|
| Kimlik bilgisi yok ya da yanlış | 401; servis belirtecinde yanlış ad ya da kitle 403 |
| Boş kiracı, boş liste, sınır aşımı | 400 |
| Hesap yok, silinmiş ya da başka kiracıda | 404 |
| Hesap kapalı ya da uygun türde değil | 409 `ACCOUNT_NOT_LINKABLE` [öneri] |
| Hesap başka kişiye bağlı | 409 `USER_ALREADY_LINKED` [öneri] |
| Kişi başka hesaba bağlı | 409 `PERSON_ALREADY_LINKED` [öneri] |
| Aynı anahtar, farklı içerik | 409 `LINK_OPERATION_KEY_REUSED` [öneri] |
| Veri tabanı okunamadı | 503; boş liste dönmez |

Süre ve yineleme `o3-service-pairs.md` içindeki ortak tablodadır. İK servisi 503'ü ya da sessizliği "bağ yok" diye okumaz.

## Dosyalar (`services/Diten.AuthService/`, kimlik tarafı kesinleştirir)

`User` varlığına `PersonId`; kullanıcı deposu; tekil dizin; işlem anahtarı koleksiyonu; iki komut, üç sorgu ve işleyicileri; iç denetleyici; denetim olayları; testler.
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
| Geri al | `auth.user.person-unlinked` |

## Kabul maddeleri (öneri)

1. Aynı kişiye iki hesabı ya da aynı hesaba iki kişiyi aynı anda bağlayan iki istekten yalnız biri geçer.
2. Bağlama isteği yinelenince ikinci bağ ve ikinci denetim satırı oluşmaz; ilk yanıt döner.
3. Bağı bu anahtar kurduysa geri alma çözer; başkası kurduysa ya da sonradan değiştiyse çözmez.
4. Arama bağlı, kapalı, tedarikçi, servis ve platform hesaplarını göstermez.
5. Başka kiracının hesabı aramada ve iki toplu okumada görünmez; bağlama 404 döner.
6. 500 kimlik tek çağrıda okunur; 501 kimlik 400 alır; bağsız kimlik yanıtta yoktur.
7. Bağ kurulunca kullanıcının rolleri, izinleri ve belirteci değişmez.
8. Denetim satırı yazılamadığında ne olacağı seçilen yola göre yazılıdır ve ölçülür; satırda ad ve e-posta yoktur.

## Test ve sabotaj

| Bozulan | Kırılması gereken |
|---|---|
| Tekil dizin kaldırılır | 1 |
| Yinelemede bugünkü durum döner | 2 |
| Geri alma `linkOperationKey`'e bakmaz | 3 |
| Hesap türü ya da etkinlik süzgeci kaldırılır | 4 |
| Kiracı süzgeci kaldırılır (beş uçta ayrı ayrı) | 5 |
| Bağ kurulunca rol verilir | 7 |

## Saat ve sıra

3,5–5,5 saat (Çalışan paketinin tahmini). Toplu okumalar bunun üstüne +0,5 [öneri]: **4–6**. Süre kimlik tarafınındır; onlar doğrular.
Ö-3, Ö-6 ve Ö-7 aynı servisin aynı dosyalarına dokunur, **aynı anda yazılmaz**. Öneri: Ö-6, Ö-3'ün 1. çifti, Ö-7, Ö-3'ün kalanı; çünkü Çalışan DL-2 ve DL-3 ilk ikisini bekliyor.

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
