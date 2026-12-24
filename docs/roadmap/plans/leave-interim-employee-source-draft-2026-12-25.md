# İzin: geçici çalışan kaynağı (taslak, 25 Aralık 2026)

> **Öneri; onay değil.** Kod, paket değişikliği ya da canlıya çıkış izni vermez. Kod ve belgeler okundu; servis, test ve ekran çalıştırılmadı.
> Saatler ajan saatidir ve tahmindir. Paket: `MOD-0280-FU02`, revizyon 15 (`adb7ff27026ecff1418e80c15040fd7c8a1ec7b79aa4acae01f3817934123ce5`).
> Dayanak öneri: `four-modules-prerequisites-and-schedule-2026-12-25.md` §5.

## Kısa cevap

- **Teknik olarak yapılabilir.** Pozisyon ataması hesabı gösteriyor ve İzin çalışanı zaten tek bir arayüzden okuyor.
- **"Ana pozisyonu olan etkin hesap = çalışan" cümlesi olduğu gibi yetmiyor.** Danışman, geriye dönük izin ve hesap değişimi için ek kural gerekiyor (§2).
- **Gerçek bedeli 6–9,5 saat**, plandaki 3–5 değil: kaynak 3,5–5,5; sonradan aktarma 2,5–4. Eşitleme işi öne çekildiği için 0,5 saat başka dilimden düşer; pakete net ek 5,5–9 saat.
- **Öneri: şimdi yapılmasın.** İzin 10 Ocak'a kendi arayüzünün arkasında, deneme verisiyle hazır olsun; Çalışan DL-9 gelince açılsın (§5, §6).
  Bedeli açık: 10 Ocak'ta kimse gerçek izin isteyemez. Gerçek kullanım 10 Ocak'ta şartsa bu taslak uygulanır.

## 1. Kodda uygulanabilir mi

Evet. Ölçülenler:

| Soru | Kodda bulunan | Sonuç |
|---|---|---|
| Hesap ile pozisyon bağlı mı | `PositionAssignment.UserId`, `PositionId`, `EffectiveFrom`, `EffectiveTo`, `AssignmentType`, `IsCancelled` | Evet; atama açılırken hesap denetleniyor (`CreatePositionAssignmentCommandHandler`) |
| Şirket bulunur mu | Pozisyon → birim → `LegalEntityId`; `OrganizationSeatReader` aynı yolu yürüyor | Evet |
| Belli bir gün için sorulur mu | `ITaskSeatDirectory` yalnız "şu an" der. `IPositionAssignmentRepository.GetAllAsync` tarihli satırları verir | Evet, İzin tarafında gün hesabıyla |
| "Etkin hesap" bilinir mi | Kendi izninde evet: oturum açmış. Başkası için toplu okuma bulunmadı; var olan denetim tek hesaplık ve çağıranın yetkisiyle | Yalnız kısmen. Hesabı kapalı ama ataması açık kişi listede kalır |
| Danışman ayrılır mı | `PositionType`: `Permanent`, `Temporary`, `Contractor`, `Intern`. Varsayılan `Permanent` | Evet, ama yalnız doğru girildiyse |
| Ad bulunur mu | `PersonReference` hesap kimliği taşımıyor; hesap adı `IUserDisplayNameResolver` ile geliyor | Evet, başka yoldan |
| İşe giriş tarihi, çalışan no, kişi kimliği | Platform'da yok | Hayır; boş kalır |

**Arayüz.** `ILeaveEmployeeGateway` üç okuma ister: kendi özetim, kimlikle özet, liste. Üçü de atamalardan üretilebilir. Üretimde bugün kapalı bağdaştırıcı var
(AC-59); geçici kaynak onun yerine ayarla seçilir. İş kuralları, bakiye, onay ve ekran kodunun çoğu değişmez.

**Kaçırılması kolay iki nokta:**

- İK listeleri kopyadan okur; kopyayı dolduran eşitleme **DL-16'dadır**. Yalnız bağdaştırıcı yazılırsa İK'nın listesi boş kalır, kimseye hak giremez. Eşitleme öne çekilmeli.
- Görev Merkezi kartı kuralı (O-12) DL-4'ü durduruyor, çünkü gerçek talep orada başlıyordu. Geçici kaynakla gerçek talep daha erken başlar; kural ona taşınmalı.

**Etkilenen dilim ve kabul maddeleri:**

| Dilim | Ne değişir |
|---|---|
| DL-2, DL-3 | AC-59'un sözü. `PersonId` boş olabilir |
| DL-13, DL-15 | AC-95 (numarayla arama), AC-100 (işe giriş ve kıdem) geçici kaynakta eksik gösterilir |
| **DL-20 (yeni)** | Geçici kaynak ve eşitleme: AC-16, AC-120 buraya gelir; AC-121…AC-124 yeni |
| DL-4 | AC-120 çıkar; gerçek kaynak ancak aktarmadan sonra açılır |
| DL-16 | Eşitleme hazır olduğu için 2–3 yerine 1,5–2,5 saat |
| **DL-21 (yeni)** | Aktarma: AC-125, AC-126 |
| DL-1, 5, 6, 7, 8, 9, 10, 11, 12, 14, 17, 18, 19 | Kural değişmez |

## 2. Özel durumlar: kural ve bedel

Örnek kişi: Ayşe. Kaynakta üç kapı vardır: izin isteme yetkisi elle verilir, ana pozisyon gerekir, bakiyeden düşen türde İK hak girmiş olmalıdır.

| Durum | Kural | Bedel |
|---|---|---|
| **İşe giriş tarihi yok** | Boş kalır, "henüz bilinmiyor" yazar. Pozisyonun başlangıcı işe giriş diye **gösterilmez** | İK kıdemi ekranda göremez, hakkı kendi kaydından girer. Hakkı zaten İK elle giriyor; sistem kıdemden hesaplamıyor |
| **Geriye dönük izin** | İlk ve son günde ana pozisyon geçerli olmalı | Ayşe'nin pozisyonu "8 Ocak'tan geçerli" girilirse 5 Ocak izni reddedilir. Atamalar gerçek tarihle girilmeli |
| **Danışman** | `Contractor` türündeki pozisyon çalışan sayılmaz; yetki de verilmez | Pozisyon türü yanlışsa danışman izin isteyebilir. Atamadan önce bir kez gözden geçirme |
| **Stajyer, geçici çalışan** | Çalışan sayılır | Sayılmayacaksa yetkisi verilmez |
| **Pozisyonsuz kişi** | İzin isteyemez: "Pozisyonunuz girilmemiş, İK'ya başvurun" | İK önce pozisyon açar. Onaylayanı bulmak için pozisyon zaten gerekiyor |
| **Yalnız ikincil ya da vekil pozisyon** | Çalışan sayılmaz | Aynı: ana atama girilmeli |
| **İki ana pozisyon** | En erken başlayan sayılır; tek kimlik, tek hak | Kod bir kişiye iki ana atamayı engellemiyor (yalnız bir pozisyonda iki ana kişiyi engelliyor). Takvim ve onaylayan ilkinden gelir |
| **İki şirket** | Tek kimlik, tek hak; şirket seçilen pozisyondan | Şirket başına ayrı hak verilemez. Çalışan modülü de aynı anda tek istihdam tutuyor |
| **Şirket ya da pozisyon değişimi** | Kimlik ve hak aynı kalır; yeni talepte yeni şirketin onaylayanı | Eski atama bitip yenisi açılmazsa arada izin istenemez |
| **Ayrılan kişi** | Ataması bitince pasif olur; eski talepleri İK'da kalır | Atama kapatılmazsa çalışan görünür. Bekleyen talebi İK iptal eder |
| **Hesap değişimi** | Yeni hesap = yeni kimlik. Eski hak ve talepler eski kimlikte kalır | Kişi eski izinlerini görmez; İK kalan günü yeni kimliğe girer. Aktarmada iki kimlik elle birleştirilir. E-posta değişimi sorun değil, hesap aynı kalır |
| **Aynı kişinin iki hesabı** | Pozisyon yalnız birine girilir | İkisine de girilirse iki hak oluşur; aktarma bunu yakalar ve durur |
| **İK yetkilisi** | Ana pozisyonu olmalı; yoksa kendi kaydını ayırt edemediği için hak giremez | En az iki yetkilinin pozisyonu girilir |

**İlke sapması:** Çalışan paketinde "kullanıcı kimliği kişi yerine kullanılamaz" kuralı var (`bag-kisi`). Bu yüzden İzin, kullanıcı kimliğini çalışan kimliği diye
**yazmaz**; kendi anahtarını üretir ve küçük bir eşleme tablosunda tutar. Yine de sapmadır; sahibin kabulü gerekir (R-11).

## 3. Sonradan gerçek çalışana aktarma

**Eşleme yolu:** İzin anahtarı → hesap → kişi → çalışan.

| Adım | Nereden | Bugün var mı |
|---|---|---|
| Anahtar → hesap | İzin'in eşleme tablosu | Bu taslakla gelir |
| Hesap → kişi | MOD-0360 (Ö-7) | Yok. **Toplu okuma da gerekir**; sözleşmesine şimdiden eklenmeli |
| Kişi → çalışan | Çalışan DL-9'un listesi (`personId`, `employeeId`) | Yok. Liste o pakette "isteğe bağlı" |

DL-9'un kendi özetim ucu yalnız oturum açan kişiyi verir; tek başına aktarmaya yetmez.

**Sıra (bakım penceresi):** yedek → İzin yazmaya kapanır → önizleme (hiçbir şey yazmaz) → açık kalan kişi varsa dur → kişi başına tek işlemle taşı → toplamları
karşılaştır → gerçek kaynağı aç.

**Taşınan kayıtlar:** hak, bakiye, talep, çalışan kilidi, liste kopyası. **Taşınmayan:** denetim kayıtları; eski anahtarı taşır, eşleme tablosu köprü olarak kalır.
Onaydaki talepler etkilenmez: onay işi talep kimliğine ve hesaplara bağlı, çalışan kimliğine değil.

| Risk | Ne olur | Önlem |
|---|---|---|
| Çalışan kaydı ya da hesap bağı yok | Kişi gerçek kaynakta izin isteyemez, eski kaydı eski anahtarda kalır | Önizleme listeler; liste boşalmadan geçiş yapılmaz |
| İki anahtar aynı çalışana gider | İki hak toplanır ya da biri kaybolur | Kendiliğinden birleştirme yok; İK karar verir |
| Gerçek kimlikte zaten hak var | Tekil dizin çakışır | Kapı kapalıyken oluşamaz; önizleme yine de bakar |
| Yarıda kalma | Bazı kişiler taşınmış, bazıları değil | Kişi başına tek işlem; yeniden koşunca kaldığı yerden sürer |
| Danışman izin almış | Karşılığında çalışan yok | Bekleyen talebi iptal edilir, kaydı eski anahtarda arşiv olur. Geçiş için İK'nın "çalışan değil" kararı gerekir |
| Şirket farkı | Çalışan kaydındaki şirket, pozisyonunkinden farklı çıkar | Geçişi durdurmaz; İK "şirket farklı" etiketini görür |

Hak ya da talep kaybı riski düşük, çünkü veri aynı veritabanında ve az. **Asıl risk eşleşmeyen kişilerin geçişi bekletmesidir.**

| İş | Saat |
|---|---|
| DL-20: bağdaştırıcı 1–1,5; anahtar tablosu 0,5; eşitleme 1–1,5; ad ve "bilinmiyor" gösterimi 0,5–1; testler 0,5–1 | 3,5–5,5 |
| DL-21: önizleme 0,5–1; taşıma 1–1,5; yarıda kalma ve karşılaştırma testleri 1–1,5 | 2,5–4 |
| DL-16'dan düşen | −0,5 |
| **Pakete net ek** | **5,5–9** |
| MOD-0360'a toplu okuma | 0,5–1, kimlik tarafı (tahmin zayıf) |
| Canlıda pencere ve İK'nın eşleşmeyenleri çözmesi | Saat verilmedi; kişi sayısına bağlı |

## 4. Pakete girecek metin (yalnız sahip "evet" derse)

- 25 değişiklik. Satır numaraları revizyon 15'e göre; işlenirken **aranan metin** esas alınır, numara değil.
- O-12'nin hazır metniyle birlikte uygulanabilir: önce A ya da B, varsa D, sonra bunlar. Rev 15, A, B, A + D ve B + D üstünde bellekte uygulandı: 22 dilim, 126 kabul maddesi,
  her madde tek dilimde, toplam 40,5–67 saat (DL-17 ve DL-18'siz 37–61,5).
- K-İ31, karar iş defterine yazılınca geçerli bir addır. 1. ve 2. değişiklikteki yeni tablo adları öneridir.
- D ile birlikte işlenince D bloğundaki "DL-4 waits for" da DL-20 için geçerli olur.

**1. satır 80** (sahiplik satırı; satırın yalnız bu parçası)

Eski:

````text
its employment summary (its slice DL-9) through `ILeaveEmployeeGateway`; never writes |
````

Yeni:

````text
its employment summary (its slice DL-9) through `ILeaveEmployeeGateway`; never writes. Until DL-21 has run, the interim seat source of §Runtime Constraints 13 |
````

**2. satır 118: altına eklenir** (yeni varlık)

Şununla başlayan satır:

````text
| `LeaveEmployeeSnapshot` | `leave_employee_snapshots`
````

Eklenecek:

````text
| `LeaveInterimEmployee` | `leave_interim_employees` | One per account while the interim source is on: its own id (the `EmployeeId` of all leave data), `UserId`, and later the real `EmployeeId` or HR's mark "not an employee". Unique index (`TenantId`, `UserId`). It stays as the bridge to old audit records |
````

**3. satır 137** (aktarma komutu; satırın yalnız bu parçası)

Eski:

````text
- **System:** `SyncLeaveEmployeeSnapshots`;
````

Yeni:

````text
- **System:** `SyncLeaveEmployeeSnapshots`; `PreviewLeaveEmployeeKeyMigration`, `MigrateLeaveEmployeeKeys` (operations only, no endpoint);
````

**4. satır 143** (ayar; satırın yalnız bu parçası)

Eski:

````text
Production registers the closed `UnavailableLeaveEmployeeGateway` until DL-4. `FakeEmployeeGateway` comes
````

Yeni:

````text
Setting `Leave:EmployeeGateway`: `Closed` (default, `UnavailableLeaveEmployeeGateway`) · `Seat` (DL-20) · `Real` (DL-4; after `Seat` only when DL-21 has run). `FakeEmployeeGateway` comes
````

**5. satır 216** (kimlik; satırın yalnız bu parçası)

Eski:

````text
| `EmployeeId` | uuid | yes | MOD-0251 employee id |
````

Yeni:

````text
| `EmployeeId` | uuid | yes | MOD-0251 employee id; under the interim source the id of `LeaveInterimEmployee`, never a user id |
````

**6. satır 240** (kişi kimliği boş olabilir; satırın yalnız bu parçası)

Eski:

````text
`PersonId` is only the id with which the name is read when shown |
````

Yeni:

````text
`PersonId` is only the id with which the name is read when shown; empty under the interim source, then the name is read by `RequesterUserId` |
````

**7. satır 301** (izin kapsamı; satırın yalnız bu parçası)

Eski:

````text
every slice DL-1…DL-9 and DL-16…DL-19 with
````

Yeni:

````text
every slice DL-1…DL-9 and DL-16…DL-21 with
````

**8. satır 341** (hazırlık listesi; satırın yalnız bu parçası)

Eski:

````text
their person records (K-İ25), and MDM's
````

Yeni:

````text
their person records (K-İ25; under the interim source instead: with an active primary seat), and MDM's
````

**9. satır 365** (kart kuralı DL-20'ye çekilir; satırın yalnız bu parçası)

Eski:

````text
Before DL-4 no real request can exist.
````

Yeni:

````text
**DL-20 opens the interim source earlier: everything this section says of DL-4 then holds for DL-20,** and AC-120 is shown there. Before DL-20 no real request can exist.
````

**10. satır 413: altına eklenir** (dış okuma)

Şununla başlayan satır:

````text
| `GET /api/internal/hcm/employment-summaries?updatedSince=`
````

Eklenecek:

````text
| Interim employee source (DL-20): position assignments, positions and units (MOD-0288, in process) and `LeaveInterimEmployee` | the caller's own account for `/me`; else system read after this module's own key check | exception → 503 `LEAVE_EMPLOYEE_SERVICE_UNAVAILABLE`, nothing written | read only; the key row is written once per account | data yes, adapter no |
````

**11. satır 503: üstüne eklenir** (yeni kural 13)

Şununla başlayan satır:

````text
### Approval Protocol
````

Eklenecek:

````text
13. **Interim employee source (DL-20, K-İ31).** Only with `Leave:EmployeeGateway = Seat`. It ends with DL-21.
    - **Who is an employee:** an account with a `Primary`, not cancelled position assignment that covers the asked local day, on a position whose `PositionType` is not
      `Contractor`. Several → the earliest `EffectiveFrom`, as `PrimarySeatsAsync`. `Secondary`, `Acting` and `Delegated` alone do not count.
    - **Answers:** no such seat at any time → `LEAVE_EMPLOYEE_NOT_LINKED`; one that does not cover the first and the last day → `LEAVE_EMPLOYEE_NOT_ACTIVE`. The panel says
      "No position is entered for you. Contact HR." The account state of other people is not checked; the caller's own sign-in proves the own one.
    - **Key:** the first read of an account writes one `LeaveInterimEmployee`; its id is the `EmployeeId`. It does not change with the seat. Another account is another key.
    - **Company:** the seat's company stands for the employee record's too, so "company differs" never appears.
    - **Not known and never guessed:** hire date, first hire date, years of service, employee number, person id. The screens say "not known yet"; search by number is off; names come
      from `IUserDisplayNameResolver`. `EffectiveFrom` of a seat is not shown as a hire date.
    - **Lists:** the sync of the employee list reads the seats through the same gateway; an ended seat makes the row inactive.
    - **Who gets the right:** `leave.requests.create` is given by hand, only to employees.

````

**12. satır 870: altına eklenir** (denetim olayı)

Şununla başlayan satır:

````text
| SyncLeaveEmployeeSnapshotsCommand |
````

Eklenecek:

````text
| MigrateLeaveEmployeeKeysCommand | leave.employee-key.migrated | LeaveInterimEmployee | a | old and new `EmployeeId`, number of rows changed | — |
````

**13. satır 916** (eşitleme DL-20'ye gelir; satırın yalnız bu parçası)

Eski:

````text
- [ ] AC-16 (zorunlu) — [DL-16]
````

Yeni:

````text
- [ ] AC-16 (zorunlu) — [DL-20]
````

**14. satır 959** (kapalı varsayılan; satırın yalnız bu parçası)

Eski:

````text
[DL-2] Until DL-4 production registers the closed employee adapter and
````

Yeni:

````text
[DL-2] Without the setting production registers the closed employee adapter and
````

**15. satır 1020** (kart kanıtı DL-20'de; satırın yalnız bu parçası)

Eski:

````text
- [ ] AC-120 (zorunlu) — [DL-4]
````

Yeni:

````text
- [ ] AC-120 (zorunlu) — [DL-20]
````

**16. satır 1020: altına eklenir** (yeni kabul maddeleri)

Şununla başlayan satır:

````text
- [ ] AC-120 (zorunlu)
````

Eklenecek:

````text
- [ ] AC-121 (zorunlu) — [DL-20] With `Seat` an account with a primary seat submits and gets an approval; without one, with only a `Secondary` or `Acting` seat, or on a `Contractor` position → `LEAVE_EMPLOYEE_NOT_LINKED`; a seat that starts after the first day or ends before the last → `LEAVE_EMPLOYEE_NOT_ACTIVE`; a sent employee id is ignored; sabotage evidence for the `Contractor` rule.
- [ ] AC-122 (zorunlu) — [DL-20] One key per account and tenant: two first reads at once leave one row; a new seat, a second primary seat and another company keep key, entitlement and requests; no leave record holds a user id as `EmployeeId` or `PersonId`.
- [ ] AC-123 (zorunlu) — [DL-20] Without the setting the source is closed, an unknown value stops the start of the service, and `Real` is refused while a `LeaveInterimEmployee` row has neither a real `EmployeeId` nor the mark "not an employee"; hire date, years of service and number are shown as "not known yet".
- [ ] AC-124 (zorunlu) — [DL-20] AC-67, AC-95, AC-98 and AC-100 are shown with seats instead of test data, except search by number, hire date and years of service.
- [ ] AC-125 (zorunlu) — [DL-21] The preview writes nothing and puts every key in one class: matched · no employee · two keys for one employee · the employee already has leave rows; the run is refused while a key of the last three classes is open; the mark "not an employee" closes a key and leaves its rows as they are.
- [ ] AC-126 (zorunlu) — [DL-21] After the run every person, year and type has the same entitled, opening, reserved, taken and remaining days and the same number of requests; a pending request is still decided once; a run stopped halfway goes on without a double change and a second run changes nothing; writes answer 503 during the run; sabotage evidence for the comparison.
````

**17. satır 1034** (kanıt kuralı; satırın yalnız bu parçası)

Eski:

````text
- Until DL-4 every evidence runs on the fake employee data and says so;
````

Yeni:

````text
- Until DL-20 every evidence runs on the fake employee data and says so;
````

**18. satır 1058: altına eklenir** (dilim tablosu)

Şununla başlayan satır:

````text
| DL-15 | screen: leave entitlements
````

Eklenecek:

````text
| DL-20 | interim employee source: seats as employees, employee list sync | Runtime Constraints, External Calls, Owned Objects | E5 | plan kimliği yok | plan satırı yok |
````

**19. satır 1060: altına eklenir** (dilim tablosu)

Şununla başlayan satır:

````text
| DL-16 | employee list sync
````

Eklenecek:

````text
| DL-21 | moving the leave data to real employees | Owned Objects, Test Expectations | E5 | plan kimliği yok | plan satırı yok |
````

**20. satır 1086: altına eklenir** (dilim notu)

Şununla başlayan satır:

````text
| DL-15 | DL-2, DL-12, DL-13, DL-14 |
````

Eklenecek:

````text
| DL-20 | DL-8, DL-12, DL-15; what §Task Center card names under "DL-4 waits for" | 3.5–5.5 | about 18 files; adapter with three reads, key table, the sync pulled forward from DL-16, names by account, seven special cases | AC-16, AC-120, AC-121, AC-122, AC-123, AC-124 |
````

**21. satır 1087** (AC-120 DL-20'ye geçti; satırın yalnız bu parçası)

Eski:

````text
AC-15, AC-101, AC-102, AC-120 |
````

Yeni:

````text
AC-15, AC-101, AC-102 |
````

**22. satır 1088** (iş DL-20'ye kaydı; satırın yalnız bu parçası)

Eski:

````text
| 2–3 | about 14 files; repeats five results with real data | AC-16, AC-30, AC-103, AC-104, AC-118 |
````

Yeni:

````text
| 1.5–2.5 | about 10 files; the sync exists since DL-20; repeats five results with real data | AC-30, AC-103, AC-104, AC-118 |
````

**23. satır 1088: altına eklenir** (dilim notu)

Şununla başlayan satır:

````text
| DL-16 | P-2 (list)
````

Eklenecek:

````text
| DL-21 | DL-4, DL-16; one read "account → person" for many accounts from MOD-0360 (addition to P-3) | 2.5–4 | about 10 files; preview, run, comparison, interruption tests | AC-125, AC-126 |
````

**24. satır 1092** (toplam; satırın yalnız bu parçası)

Eski:

````text
**Total: 35–58 agent hours; without DL-17 and DL-18 31.5–52.5.**
````

Yeni:

````text
**Total: 40.5–67 agent hours; without DL-17 and DL-18 37–61.5.**
````

**25. satır 1216: altına eklenir** (sapma)

Şununla başlayan satır:

````text
| R-10 |
````

Eklenecek:

````text
| R-11 | MOD-0251 `bag-kisi`: account → person → employee; a user id never stands in for the person | under the interim source an account with a seat stands for an employee; leave keeps its own key, not the user id | §Runtime Constraints 13; ends with DL-21 |
````

## 5. Karşı seçenek: arayüzün arkasında hazır bekletmek

İzin'in bütün dilimleri bugünkü paketle yazılır. Kanıtlar deneme çalışanlarıyla alınır (paketin bugünkü kuralı). Üretimde kapalı bağdaştırıcı durur; Çalışan DL-9, Ö-7 ve
servis belirteci gelince DL-4 ve DL-16 yazılır, İzin açılır.

| | Geçici kaynak | Arayüzün arkasında bekletmek |
|---|---|---|
| 10 Ocak'ta | Gerçek izin istenir ve onaylanır | Bütün ekranlar deneme ortamında çalışır; canlıda izin istenmez, hak girilmez |
| Gerçek kullanım | 10 Ocak (plan tutarsa) | Çalışan zinciri bitince; plan en erken Ocak'ın üçüncü haftasını veriyor |
| Pakete ek iş | 5,5–9 saat; 3,5–5,5'i 10 Ocak'tan önce | Yok |
| 10 Ocak öncesi pay | Bugünkü 8,60 saat; üst uçta azalır | Plandaki 3–5 saat boşalır |
| Aktarma | Gerekir; eşleşmeyen kişi geçişi bekletir | Yok |
| Yanlış kişi | Danışman, kapanmamış atama, çift hesap mümkün | Çalışan kaydı belirler |
| Paket işi | Yeni kural, 2 dilim, 6 madde; daha uzun inceleme | O-12 metni yeter |
| İki seçenekte de gerekli | Pozisyonlar, bağlı yöneticiler, onaylayan pozisyonlar, takvim | Aynı |

10 Ocak ile açılış arasındaki izinler bugünkü yöntemle tutulur. Açılışta İK 1 Ocak'tan beri kullanılan günleri düşülmüş olarak hak girer ya da 30 güne kadar geriye
dönük talep açılır.

## 6. Tek öneri

**Karşı seçenek (§5): İzin'i arayüzünün arkasında hazır tut, gerçek çalışan gelince aç.**

- Kazanç yaklaşık iki haftalık erken kullanım. Bedel 5,5–9 saat ek kod, bir veri taşıma ve eşleşmeyen kişileri elle çözme.
- 10 Ocak planının payı zaten az (8,60 saat). Boşalan 3–5 saat, inceleme ve düzeltmeye kalır.
- Kapı kapanmıyor. Geçici kaynak aynı arayüze sonradan da takılır; metni §4'te hazır.
- **Tetik:** 15 Ocak'ta Çalışan DL-9'un biteceği gün 31 Ocak'tan sonraya kaymışsa sahibe yeniden sorulur.
- **Şimdiden yapılacak iki küçük iş:** MOD-0251'e DL-9 listesinin zorunlu olduğu yazılsın (P-2); pozisyonlar gerçek başlangıç tarihleriyle girilsin.

**Sahibe soru:** 10 Ocak'ta çalışanlar gerçekten izin istemeye başlasın mı, yoksa modül o gün deneme verisiyle hazır görünsün, gerçek kullanım Çalışan modülüyle birlikte mi
açılsın? Önerimiz ikincisi.

## Doğrulanamayanlar

- Üretim ve deneme verisindeki pozisyonların tarihleri, türleri ve kaç kişinin pozisyonu olduğu bilinmiyor. İki ana ataması olan hesap sayısı ölçülmedi.
- Hesap kapanınca pozisyon atamasını da kapatan bir iş Platform kodunda aramayla bulunamadı; olmadığı kesin değildir. Taslak "yok" varsayar.
- Ö-7'nin toplu okuma verip vermeyeceği belli değil; sözleşmesi yazılmadı.
- Saatler ölçülmedi. Takvim karşılaştırması `four-modules-prerequisites-and-schedule-2026-12-25.md` tahminlerine dayanır.
