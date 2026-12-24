# Ö-5, Ö-6, Ö-9 ve E-5: dört küçük iş

> **TASLAK, onay değil.** Kod izni vermez. Hazırlık tarihi: 2026-12-25. Üçüncü sürüm: iki bağımsız inceleme ve Çalışan DL-2/DL-3 incelemelerinin iki bulgusu işlendi.
> Kod ve belgeler okundu, hiçbir şey çalıştırılmadı. Saatler ajan süresidir ve tahmindir. **[öneri]** yazan adlar kesin değildir.

## Paket mi, izin mi?

**Ayrı paket gerekmez; ama yalnız sahibin sözü de yetmez.** Ö-5, Ö-6 ve Ö-9 için üç şey birlikte gerekir:

1. Çalışan paketinin **sürüm 6**'sına (`c6cfa1f8…`) «onayla». Bugün onay satırı yok.
2. Her iş için **ayrı** başka modül izni (XMC-001). Sürüm 6 bunu açıkça yazar: "bu paket o izni vermez".
3. Dosyaları tek tek sayan izin kaydı ve dosyanın sahibi modülün incelemesi.

**Sürüm 6 onayı yeter mi?** Paket koşulu için evet, tek başına kod için hayır. Dayanak:

| Kaynak | Ne diyor |
|---|---|
| İşletim kartı §7c/2 | Başka modüldeki ek için önce paket önerisi, inceleme ve onay; sonra kod |
| Emsal: `hcm-leave-xmc001-authservice-consent-01.md` | MOD-0018 paketi listeyi anmadığı için öneri **isteyenin** paketine (İzin, sürüm 10) yazıldı; izin "onaylı paket sürümüyle birlikte" geçerli sayıldı |
| Çalışan sürüm 6, Ö tablosu | Ö-5, Ö-6 ve Ö-9'u ne, neden ve hangi dilim için diye yazıyor |

**Sürüm 6'da yazmayan, izin kaydında yazılması gereken parçalar:** Ö-5'in tam sözleşmesi; Ö-6'nın "dağıtım listelerine girmez" kuralı ve rol ekranındaki iki ad; Ö-9'da menü izninin `search` olması.
**Karşı okuma:** §7c/2 harfiyle okunursa öneri sahibi modülün paketine de yazılır. Emsal bunu istemedi; sahip isterse üç kısa ek yazılır.

E-5 farklıdır: sürüm 6'da hiç geçmez (aşağıda).

---

## Ö-5. Kiracının saat dilimi

**Ne ve neden.** Sunucu saati UTC'dir. İstanbul'da 5 Ocak 01:00 iken sunucuda hâlâ 4 Ocak'tır. İK servisi "bugün"ü kiracının saatine göre bilmezse
Ayşe'nin başlangıcını bir gün yanlış sayar.

**Ölçülen durum.** Saat dilimi `WorkingHoursProvider.ResolveTimeZone` içinde çözülüyor: kiracı ayarı, sonra kiracı varsayılanı, sonra UTC. Yöntem dışarı kapalı.
Aynı sınıf kiracıyı okuyamazsa **sessizce UTC** kullanıyor. İK servisi ise "okunamıyorsa işlem yapma" diyor. Yeni uç bu sessiz yolu **kullanmaz**.

**Bilinen sınır.** `TenantSettings.Timezone` alanının varsayılanı `"UTC"`. Hiç ayarlanmamış kiracıda uç `source: "setting"` ve UTC der; kiracı varsayılanı İstanbul olsa bile ona düşmez.
Takvim de böyle davrandığı için sıra değişmez. Gerçek kullanımdan önce kiracının değeri ayar ekranında gözle doğrulanır.

**Sözleşme** [öneri]: `GET /api/internal/tenants/{tenantId}/time-zone`, `X-Internal-Api-Key` ile. Emsal: `InternalTenantLoginSettingsController`.

- 200: `{ "tenantId": "…", "timeZoneId": "Europe/Istanbul", "source": "setting" }`; `source`: `setting`, `default` ya da `utc-fallback`.
- Askıdaki kiracı da 200 alır; başlamış işler günü bilmelidir. Silinmiş ya da bilinmeyen kiracı 404.
- 401 anahtar yok ya da yanlış; 503 kiracı okunamadı. Süre ve yineleme: `o3-service-pairs.md` tablosu.

**Dosyalar** (`services/Diten.Platform/`): yeni iç denetleyici; yeni sorgu; işleyicisi; çözme kuralı için yeni ortak sınıf; onu çağıran `WorkingHoursProvider.cs` (davranışı aynı kalır);
üç yeni test (uç, sorgu, ortak sınıf).

**Kiracı ve yetki.** Yalnız istenen kiracının saat dilimi döner; başka ayar dönmez. Gateway'e açılmaz. Yazma yok, denetim satırı gerekmez.

**Kabul.** (1) Ayar varsa ayar, yoksa varsayılan, o da yoksa UTC döner ve `source` doğrudur. (2) Bozuk ayar sıradakine düşer. (3) Kiracı okunamazsa 503; UTC dönmez.
(4) Anahtarsız istek 401. (5) Çalışma saati testleri değişmeden geçer. (6) Askıdaki kiracı 200, silinmiş 404.

**Sabotaj.** Okuma hatasında UTC döndürülür: 3 kırılır. Sıra ters çevrilir: 1 kırılır. Anahtar denetimi kaldırılır: 4 kırılır. Silinmiş kiracı süzgeci kaldırılır: 6 kırılır.

**Saat:** 1–1,5 (pakette 0,5–1). **Bekleyen:** Çalışan DL-3, DL-4, DL-5, DL-6.

---

## Ö-6. Üç yeni çalışan izni

**Ne ve neden.** "Bütün şirketlerin çalışanlarını gör" yetkisi kimseye kendiliğinden verilmemeli. Örnek: kiracı yöneticisi Can, biri ona bilerek vermedikçe Ayşe'nin kaydını görmez.

| Anahtar | Ne açar |
|---|---|
| `mod0251.employee.read-tenant-wide` | Bütün şirketlerde çalışma |
| `mod0251.employee.cancel-any-draft` | Başkasının taslağını nedenle iptal |
| `mod0251.employee.link-account` | Çalışana hesap bağlama |

**Ölçülen tehlike.** `DataSeeder.cs` içinde üç dağıtım listesi var: `Mod0251AdminGrantKeys` (14 anahtar), `Mod0251ViewerGrantKeys` (3) ve `Mod0251PlatformIntegrationGrantKeys` (2, Admin'e).
Servis her açılışta bu listeleri varsayılan kiracının Admin ve Viewer rolüne **doğrudan** yazar (`AssignModuleGrantsAsync`) ve "yalnız elle verilir" listesine **bakmaz**.
Yeni bir anahtar alışkanlıkla oraya eklenirse yönetici bütün çalışanları kendiliğinden görür.

**Kural.** Üç anahtar yalnız iki yere girer: katalog satırları (kiracı kapsamı) ve `ExplicitGrantOnlyPermissions`. **Hiçbir dağıtım listesine, hazır role ve şablona girmez.**

**Dosyalar** (kök `services/Diten.AuthService/`, aksi yazılmadıkça)

- `src/Diten.AuthService.Persistence/Seed/DataSeeder.cs` (yalnız üç katalog satırı) ve `src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs`
- `permission-scope-baseline.csv` (üç satır) ve listedeki sayıyı sabit yazan iki test: `SupplierPortalExplicitGrantPermissionTests.cs`, `AccountKindTests.cs`
- **Yeni** `EmployeeExplicitGrantPermissionTests.cs` [öneri]; örnek: `Roles/LeaveExplicitGrantPermissionTests.cs`. Açılış yolu üretimdeki `DataSeeder.SeedAsync` ile, gerçek Mongo'da ölçülür; liste teste kopyalanmaz.
- Rol ekranında iki yeni eylemin adı: `cancel-any-draft` ve `link-account` sözlükte yok (`read-tenant-wide` var). `role-assignments-label-ledger.test.js` bu yüzden kırılır.
  Yeri: `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` ve 7 dil dosyası.

**Kabul.** (1) Üç anahtar katalogda, kiracı kapsamında. (2) **Servis açıldıktan sonra varsayılan kiracının Admin ve Viewer rolü üçünü de taşımaz;** ikinci açılışta da taşımaz.
(3) Yeni kiracıda ve modül yeniden açıldığında Admin üçünü de almaz. (4) Yönetici elle verebilir, geri alabilir; elle verilen izin açılışta silinmez.
(5) Rol ekranında üçü 7 dilde sözcükle görünür. (6) Var olan 14 anahtarın dağılımı aynıdır.

**Sabotaj.**

| Bozulan | Kırılması gereken |
|---|---|
| Üç anahtardan biri `Mod0251AdminGrantKeys` listesine eklenir (üçü için ayrı) | 2 |
| Biri `Mod0251ViewerGrantKeys` listesine eklenir | 2 |
| Biri `Mod0251PlatformIntegrationGrantKeys` listesine eklenir | 2 |
| Biri `ExplicitGrantOnlyPermissions`'tan çıkarılır | 3 |
| Bir dilden sözcük silinir | 5 |

**Çakışma.** MOD-0018-FU33 aynı dosyada sayıyı 15'ten 17'ye çıkarır; ana dalda değil, kodu yazılmamış. Bizimki 15'ten 18'e çıkarır.
Son sayı birleştirme anında ölçülür (18 ya da 20). Rol sözlüğüne Toplantı OC-01 de dokunur. Ö-3 ve Ö-7 ile aynı anda yazılmaz.

**Sıra.** Ö-6, bu anahtarları kullanan kod ana dala girmeden **önce** girer. Platform her izin anahtarını açılışta kataloğa ittiği için ters sırada anahtar yanlış kapsamla açılabilir.

**Saat:** 1,5–2,5 (pakette 1–2). **Bekleyen:** Çalışan DL-2, DL-3, DL-8.

---

## Ö-9. Menü ve izin listesi

**Ne ve neden.** Rol ekranı bir modülün yetkilerini manifestinden okur. Bugün yalnız "görme" ve "taslak açma" yazılı; yönetici ötekileri orada bulamaz.

**Ölçülen durum.** `HcmEmployeeMasterManifestProvider.cs`: tek sayfa (`EMPLOYEE_MASTER`, `/HCM/Employees`, izin `view`) ve tek eylem (`CREATE_DRAFT`).
Liste ucu ise `search` ister; yalnız `view` taşıyan kişi menüyü görür ama liste açılmaz.

**Sözleşme** [öneri]. Tek sayfa kalır. Ucu olmayan yetki ekranda gösterilmez; her satır onu kullanan dilimle eklenir.

| Eklenir | Kayıt | İzin (`mod0251.employee.` ile) |
|---|---|---|
| DL-2 | `EMPLOYEE_MASTER` sayfasının izni | `view` yerine `search` |
| DL-2 | Aynı sayfanın eylemleri | `view`, `view_sensitive`, `view_status_history`, `read-tenant-wide` |
| DL-3 | Eylem | `cancel-any-draft` |
| DL-4, DL-5 | Eylemler | `submit`, `approve` |
| DL-6, DL-8 | Eylemler | `change_status`, `link-account` |

**Ayrı profil sayfası yazılmaz** (önceki sürümde vardı, çıktı). `page-help-ledger.test.js` sayfa kodlarını bütün manifestlerden toplar, menüde görünmeyenleri de.
Yeni kodun 7 dilde yardım metni yoksa test kırılır. Paket de liste ve profil için tek kod sayar (`EMPLOYEEMASTER`). Form sayfası bir kod isterse DL-3'ün yardım metniyle **aynı birleştirmede** girer.

**Dosyalar:** `services/Diten.Platform/src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HcmEmployeeMasterManifestProvider.cs` ve **yeni** bir manifest testi; bugün testi yok. Menü adının 7 dili var.

**Kiracı ve yetki.** Modül lisanslı kalır (`IsBaseline: false`). **Ö-6 mutlaka önce girer;** yoksa yeni anahtarlar modül açılışında Admin'e verilir.
**Bilinen sonuç:** `approve` ve `view_sensitive` "elle verilir" listesinde değildir; yeni kiracının Admin'ine kendiliğinden gider. Admin yine bir şey göremez, çünkü her uç `read-tenant-wide` de ister ve o elle verilir.

**Kabul.** (1) Manifestteki her izin bir uçta gerçekten kullanılır. (2) Yalnız `view` taşıyan kişi listeyi menüde görmez; `search` taşıyan görür. (3) Modül hakkı olmayan kiracıda menü yoktur.
(4) Kayıttan sonra Admin üç yeni anahtarı almaz. (5) Manifestte tek sayfa kodu vardır; `page-help-ledger.test.js` değişmeden geçer.

**Sabotaj.** Uçta olmayan bir anahtar manifeste yazılır: 1 kırılır. Sayfa izni `view`'a döner: 2 kırılır. Ö-6 listesi boşaltılır: 4 kırılır. Yardım metni olmayan ikinci sayfa eklenir: 5 kırılır.

**Saat:** 1–1,5 (pakette 0,5–1; fark yeni test). **Bekleyen:** Çalışan DL-2.

---

## E-5. Kayıtlı görünüm aranan adı saklamasın

**Ne ve neden.** İK uzmanı listede "Ayşe" arar, sonra "Görünümü kaydet"e basar. Aranan ad görünümle birlikte Platform'daki kişisel ayar kaydına yazılır ve orada kalır.
Kaydı yalnız kendisi görür; ama çalışan adı, Çalışan modülünün dışında bir yerde kalır; onu sonradan silen bir kural görülmedi.

**Ölçülen durum.** Ortak liste dosyası `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`: `captureView` arama metnini alır, `createSavedViewStore.save` onu `visibility: 'private'` ile yazar.
Kapatan bir seçenek yok. Bu bir hata değil, yazılı standarttır. Kural **beş** `.antigravity` dosyasında duruyor (ölçüldü):

| Dosya | Ne diyor | Ne gerekir |
|---|---|---|
| `rules/frontend-datatable-template.md:189` | Kaydedilenler arasında arama var | İstisna cümlesi (asıl yer) |
| `rules/frontend-js-standard.md:67` | Kayıt en az "filters + search + …" **içermelidir** | İstisnaya gönderme |
| `workflows/quality-gate-datatable.md:41, :47` | Kabul listesi aramanın kaydını ve geri gelişini sorar | İki satıra istisna; yoksa Çalışan listesi kendi kabulünden kalır |
| `workflows/migrate-datatable-v2.md:39` | Kapsamda arama var | İstisnaya gönderme |
| `agents/orchestrator.md:31` | Açılışta arama **geri uygulanmalıdır** | İstisnaya gönderme; ardından üretilmiş kopyalar eşitleyici betikle yenilenir |

Sayfa denetleyicisi `verify_datatable_page.py` yalnız sıfırlamada boş aramayı ölçüyor; değişiklik gerektiren bir satır görülmedi.

**Sahibi.** Standart **MOD-0286**'nındır (paketinde UIC-24). Dosyanın kendisi ortak bileşendir: XMC-001 §2 gereği her zaman sorulur ve liste fabrikası planı (BL-440) CT'dedir. 68 sayfa betiği `createList` kullanıyor.
Emsal: `createList({ root })` seçeneği 2026-11-14'te sahip kararıyla, paket eki olmadan eklendi (`crm-sync-s1b-uic-01.md` §5).

**Sözleşme** [öneri]. `createList({ savedView: { …, persistSearch: false } })`. Yazılmazsa `true`: öteki sayfalarda hiçbir şey değişmez.
`false` ise arama metni kaydedilmez, kayıttan okunmaz ve "değişti mi" hesabına girmez. Yoksa kaydettikten sonra düğme açık kalırdı. Süzgeç, sütun ve sıralama eskisi gibi saklanır.

**Dosyalar.** `diten-datatable.js`; `frontend/Diten.Web/tests/list-factory-state.test.js` ve `list-factory-wiring.test.js`; yukarıdaki beş kural dosyası. Çalışan sayfasının bir satırı DL-2'nin kendi dosyasındadır.

**Kabul.** (1) Seçenek kapalıyken kaydedilen istekte aranan ad yoktur. (2) Eski kayıtta ad varsa sayfa onu aramaya yazmaz. (3) Yalnız arama yapılınca "Görünümü kaydet" düğmesi çıkmaz.
(4) Seçeneği yazmayan sayfada istek gövdesi bugünküyle aynıdır. (5) Çalışan listesinde seçenek yazılıdır.

**Sabotaj.** Seçenek kaydederken yok sayılır: 1 kırılır. Okurken yok sayılır: 2 kırılır. Varsayılan `false` yapılır: 4 kırılır. Çalışan sayfasından satır silinir: 5 kırılır.

**İstisna cümlesi** [öneri]: "İstisna: aranan metin kişi adı olabilen listede sayfa `savedView.persistSearch: false` yazar; arama kaydedilmez ve geri yüklenmez. Bu istisna sahip izniyle kullanılır."

**İzin.** İki ayrı söz gerekir: ortak dosya için başka modül izni (E-5a, metni hazır) ve beş kural dosyası için `.antigravity` onayı (E-5b, tam metni hazırlanınca sorulur). MOD-0286'nın incelemesi gerekir. Çalışan sürüm 6 bu işi anmaz; izin kaydı onun yerine geçer, emsaldeki gibi.

**Saat:** 1,5–2 (kod 1–1,5; kural metinleri 0,5). **Zaman:** DL-2'yi bekletmez; **ilk gerçek çalışan kaydından önce** biter. O güne kadar DL-2 raporu bunu açık risk diye yazar. Aynı seçeneği İzin'in İK listesi de kullanabilir; o ayrı iştir.

---

## Kimlik ve keşif

- Yeni kimlik istenmez. Ö-5 için sonradan paket istenirse: **ID: ayrılacak**.
- `--discover "tenant time zone service read"`: çıkış 0, eşleşme yok. Rapor `731b7f9898f1…`
- `--discover "employee permission onboarding"`: çıkış 3, inceleme gerekli. MOD-0018-FU16…FU28 çıktı: başka modüllerin izin ekleme paketleri; paketle yapma emsali de var.

## Sahibe düşen onay

Ö-5, Ö-6, Ö-9 ve E-5a'nın izin metinleri `owner-permissions-xmc001.md` dosyasındadır; E-5b'ninki henüz yok. Ö-5, Ö-6 ve Ö-9 ancak Çalışan sürüm 6 da onaylanınca koda döner.

## Açık sorular

1. Ö-5'in sahibi hangi modül olsun? **Öneri:** kiracı ayarları; alan orada tutuluyor. Çözme kodu MOD-0024'ün takvim işiyle geldiği için izin onu da anar.
2. Menü izni `view`'dan `search`'e geçsin mi? **Öneri:** evet. Yalnız `view` verilmiş kişi menüyü kaybeder; o kişi listeyi bugün de açamıyor.
