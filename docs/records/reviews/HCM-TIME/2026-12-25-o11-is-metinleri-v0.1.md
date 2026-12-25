# HCM-TIME — bağımsız iş metni incelemesi (Ö-11 şirket saati, dört metin, v0.1)

Model: claude-opus-5-6. Effort: verilemiyor. İnceleyen metinleri yazmadı. Tarih: 2026-12-25. Ağaç: `ba99a9ee2` (`chore/ct/mg-ct-02`).

Bu kayıt onay ya da dağıtım izni değildir. `scripts/prompt_gate.py` için gereken "PROMPT İNCELEME KAYDI v1" biçiminde de değildir: o kayıt, `<<DOLDUR>>` alanları doldurulmuş son metnin sha256'sına bağlanır ve ayrıca yazılmalıdır.

## İncelenen metinler

Klasör: `execution/domains/human-capital-management/work-packs/hcm-time-entry/prompts/`

| Metin | sha256 | Sonuç |
|---|---|---|
| `HCM-TIME-DL11A-v0.1.md` | `63bd66c7f49879a3aa34e6485c50b4e1616cf824ddaaab996bd61ec55d403457` | KOŞULLU |
| `HCM-TIME-M24DL1-v0.1.md` | `4493b7339eb1dd20ce0ca3e729107232ac09800ac8a60e0902f9458a525c1db3` | KOŞULLU |
| `HCM-TIME-M24DL2-v0.1.md` | `273d65b88d46d735c1589d54c65eb614961e9bc7582e011801cc412391b5dd42` | KOŞULLU |
| `HCM-TIME-DL11B-v0.1.md` | `b0d063bdcba17875ce851412c6f6eb130b10d7be62e2d49253550db36d455092` | UYGUN DEĞİL |

Paketler onaylı sürümle aynı: MOD-0280-FU01 `a5180089…`, MOD-0024 `a8cbf441…`.

Kısaltmalar: `TE` = services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry, `T` = services/Diten.Platform/tests/Diten.Platform.Application.Tests, `W` = frontend/Diten.Web. "satır" metnin kendi satırıdır.

## Bulgular — dört metnin ortak konuları

**G-1 | ENGEL (dağıtım) | dört metin; `CT-QUEUE.tsv`.** `hcm-time-entry` kuyruğu `execution/delivery/ct-queue-registry.tsv` içinde yok. Kapı DL11A'nın alanları doldurulmuş geçici kopyasında `--prepare` ile çıkış 1 verdi: "'hcm-time-entry' için kayıtlı görev kaynağı yok". Kardeş iki HCM kuyruğu `strict = yes`; bu kuyruk da öyle kaydedilirse kapı "Keşif:" satırı ister (`check_discovery`) ve dört metnin hiçbirinde bu satır yok.
Düzeltme: kuyruk satırı ana dala kaydedilir; dört metne commit'li keşif raporuna bağlı "Keşif:" ve "Keşif kararı n:" satırları eklenir.

**G-2 | YÜKSEK | dört metin, satır 1; DL11A 65, DL11B 80 ve 82.** SOP §17.4, `backend-architect` için hedef servis, varlık ve alanlar, komut/sorgu listesi, doğrulayıcı kuralları, izin anahtarları ve `Response<T>` alanlarını zorunlu sayar; eksikse iş `READY` olamaz. Örnek metin HCM-EMP-DL1 v0.9 bu bloğu taşıyor, dört metin taşımıyor. Aynı bölüm resx yolunun `backend-architect`'e verilmesini "BLOCKED — agent/scope mismatch" örneği olarak yazıyor; DL11A ve DL11B 7 dil resx, DL11B ayrıca sayfa yazdırıyor. Çevirilerin gerçek metni de verilmemiş.
Düzeltme: §17.4 bloğu eklenir. Resx ve sayfa için hedef ajan ya da rol dosyası açıkça belirlenir; anahtar listesi 7 dildeki metniyle verilir.

**G-3 | DÜŞÜK | DL11A 97, M24DL1 81, M24DL2 89, DL11B 117.** `git diff --check` yalnız commit edilmemiş değişikliğe bakar. Her adım commit edildiği için sonda boş çıkar ve hiçbir şey ölçmez.
Düzeltme: `git diff --check <Expected HEAD>..HEAD`.

**G-4 | DÜŞÜK | DL11A 93, DL11B 113.** "yalnız node_modules hazırsa" açıklaması `dotnet build frontend/Diten.Web/…` satırının da üstünde duruyor. Web derlemesi npm istemez ve paketin bitti koşuludur; işçi onu da atlayabilir.
Düzeltme: açıklama yalnız iki `npm` satırının üstüne taşınır.

## Bulgular — HCM-TIME-DL11A

**A-1 | ORTA | satır 64–65.** Adım 2 `TIME_ZONE_INVALID` kodunu `TimeEntryModels.cs`'e ekler, metni adım 3'e bırakır. `W/tests/time-entry-reason-code-bridge.test.js` kodları doğrudan bu C# dosyasından okur; bu yüzden adım 2'nin commit'i köprü testini kırmızı bırakır. npm izni olmadığından bu görülmez de.
Düzeltme: kod sabiti, `core.js` eşlemesi, `_IndexL10n.cshtml` ve 7 resx aynı commit'te (DL11B satır 80'deki gibi).

**A-2 | ORTA | satır 101.** npm yokluğunda köprü testi "KOŞMADI" yazılıyor ve DL11B'de kapanıyor; CT kararı 4 açısından yeterli. Ancak DL11A ara kabulünde 7 dil metnini ölçen hiçbir şey kalmıyor; DL11B'deki salt-okunur resx karşılaştırması burada yok.
Düzeltme: aynı karşılaştırma DL11A'ya da eklenir. Anahtar `Err` ile başlamalıdır: ayar sayfası metinleri `W/Views/TimeEntry/_ErrorL10n.cshtml` üzerinden bu önekle alır.

**A-3 | DÜŞÜK | satır 75.** `UTC+3` sunucuda zaten bulunamaz, bu yüzden IANA denetimi kaldırılınca da 400 kalır. Kırmızıyı yalnız `Turkey Standard Time` verebilir.
Düzeltme: beklenen kırmızının `Turkey Standard Time` satırı olduğu yazılır; "Linux'ta `HasIanaId` ölçülür" ifadesi bu testle bağlanır.

Doğrulanan: yeni üç dosya dışındaki her izinli yol kodda var ve pakette sayılıyor. Var olan liste işleyicisi `WorkCategoryMapping.ToDto` kullandığı için üç alan onu değiştirmeden döner. Eski değer yolu (`ClosedReason` örneği) `AuditBehavior` ile uyumlu: aynı sözlük nesnesi işleyiciden sonra birleştiriliyor. Satır yokken yarış `TryCreateAsync`, varken sürüm koşuluyla 409 olur.

## Bulgular — HCM-TIME-M24DL1

**B-1 | ORTA | satır 50, 85.** CT kararı 3, Ö-5 iç ucunun ek 1–1,5 saatinin metinde ayrı yazılmasını istiyor. Metinde saat bilgisi yok.
Düzeltme: "D4 0,5–1 saat; Ö-5 ucu ayrıca 1–1,5 saat" yazılır.

**B-2 | ORTA | satır 6–7.** `WorkingHours/**` izinli, aynı klasördeki `WorkingHoursProvider.cs` ve `IWorkingHoursProvider.cs` korunan. Kapı bunu yakalamıyor; ölçümde iki dosya iki listede birden.
Düzeltme: izinli listeye klasör yerine üç yeni dosya adıyla yazılır.

**B-3 | ORTA | satır 58, 67.** Testte kiracı saati UTC seçilmiş. "Boş değer → kiracı saati" durumu saat olarak "UTC'ye düştü" ile aynı görünür; tabloda "saat doğru" ölçülmüş sayılır ama ölçülmez.
Düzeltme: boş değer durumunda kiracı ayarı ile varsayılanı UTC'den ve birbirinden farklı iki dilim olur.

**B-4 | ORTA | satır 68.** "Okunamadı" üç ayrı yoldan gelir: kiracı okuması, ayar okuması, tanınmayan yazılı değer. Tek bozma koşusu yalnız bozulan yolu ölçer.
Düzeltme: üç ayrı koşu yazılır.

**B-5 | DÜŞÜK | satır 58.** `PT` kısaltması tanımlı değil. Ayrıca `TimeEntryHost` yalnız Bearer başlığıyla istek atar ve iç anahtar ayarı taşımaz.
Düzeltme: tam yol yazılır; testin kendi sunucusunu bu dosyada kuracağı belirtilir.

Doğrulanan: denetleyici `LoginOnlyEndpointGuardTests` listesinde olduğu için yeni uç o testi değiştirmez. Anahtar denetimi sabit zamanlı ve ayar yoksa kapalı. Depo süzgeci kiracıyı sorgu anında okur, kiracı bağlamını önceden sabitlemek yeterlidir. `TaskCalendarGuardTests` yalnız iş günü saat alanlarını tarar; saat dilimi okuyan yeni sınıf onu kırmaz.

## Bulgular — HCM-TIME-M24DL2

**C-1 | YÜKSEK | satır 61, 94.** `T/TimeEntry/TimeEntryTestHost.cs` satır 499 sağlayıcıyı `AddScoped<IWorkingHoursProvider, WorkingHoursProvider>()` ile kurar ve uygulamanın `DependencyInjection.cs` kaydını kullanmaz. Sağlayıcı, DL-1 sınıfını kurucuda zorunlu isterse bu sunucuyu kullanan bütün zaman testleri düşer. Dosya ne izinli listede ne pakette olduğundan iş durma koşuluna takılır.
Düzeltme: tasarım metinde sabitlenir. Sağlayıcı kurucuda `ILegalEntityTimeSettingRepository` alır (sunucuda satır 468'de kayıtlı) ve ortak çözüm sınıfını kendisi kurar ya da sınıf durumsuz olur. `TaskPlanCalendarHttpMongoTests` içindeki elle kurulum (satır 1085) izinli dosyadadır.

**C-2 | ORTA | satır 72; DL11B satır 102.** "Pazar 22.30 UTC'de Madrid eski haftada" yalnız kışın doğrudur. Yaz saatinde Madrid Pazartesi 00.30'dur (ölçüldü: 2026-10-11 22.30 UTC → 12 Ekim 00.30). Zaman testlerinin hazır tarihi 7 Ekim 2026'dır; o haftanın Pazarı seçilirse ölçüt doğru kodda da düşer.
Düzeltme: iki metne kış tarihi yazılır (ör. 2027-01-10 Pazar 22.30 UTC).

**C-3 | ORTA | satır 77.** Tekli ve çoklu okuma sağlayıcıda iki ayrı yoldadır, iki ayrı `catch` vardır (`ResolveCalendarScopeAsync`, `ResolveCalendarScopesAsync`). Altı koşu hangi yolu bozduğunu söylemiyor; çoklu yolda hatanın yutulması yeşil kalabilir.
Düzeltme: D2-6 iki yolda da ölçülür; koltuk, pozisyon, birim ve ayar için çoklu yol koşuları eklenir.

**C-4 | ORTA | satır 63, 76.** D2-5 bozması "boş değerde UTC dönülür". Kiracı UTC ise yeşil kalır. Metin UTC'yi yalnız D2-1 ve D2-2 için istiyor ama D2-5 için tersini söylemiyor.
Düzeltme: D2-5'te kiracı saatinin UTC'den farklı olduğu yazılır.

**C-5 | DÜŞÜK | satır 73.** Haftayı bulan kod korunan `TE` altındadır; "hafta kiracı saatiyle bulunur" bozmasının hangi satırda yapılacağı yazılı değil.
Düzeltme: bozma yeri verilir ya da "geçici, korunan dosya commit edilmez" notu eklenir.

Doğrulanan: izinli yolların hepsi pakette sayılıyor ve kodda var. `ILegalEntityTimeSettingRepository`'yi uygulayan sahte sınıf yok, yeni yöntem test derlemesini kırmaz. `WorkingHoursResult`'a varsayılanlı ekleme var olan kurulumları derler; varsayılan `Unreadable` olmamalıdır.

## Bulgular — HCM-TIME-DL11B

**D-1 | ENGEL | satır 6, 10, 124.** CT kararı 1 metinde yok. Kişi adı `IUserDisplayNameResolver` ile gösterilecek ve paket düzeltmesi onaylanana dek metin dağıtılmayacak. Metin ise önkoşul olarak yalnız ilk üç metni sayıyor, konuyu "CT'ye sorulur" diye açık bırakıyor. `GetLegalEntityTimeSettingListHandler.cs` izinli listede değil. Ek etki: sayfa, `PUT` yanıtını doğrudan satırın yerine koyuyor (`Settings/index.js`, `putSwitch`). Ad yalnız liste yanıtında olursa her kayıttan ve her sayaç anahtarı değişikliğinden sonra kaybolur.
Düzeltme: önkoşula paket düzeltmesinin onayı eklenir. Yeni paket sha'sı, alıntı satır numaraları, liste işleyicisi ve ad alanı metne işlenir. Kayıttan sonra listenin yeniden okunacağı (ya da yanıtların ad taşıyacağı) yazılır.

**D-2 | YÜKSEK | satır 94.** "Denetim her işleyiciden tek tek kaldırılır" kaydetmede yeşil kalabilir: `SaveTimeEntriesHandler` haftayı iki kez yükleyip iki kez denetler (satır 95–98 ve 188–189). İlki kaldırılırsa ikincisi yine reddeder. `SubmitTimesheetWeekHandler` de iki kez denetler (78–79, 104–111); sayaç hücresi yoksa aynı sonuç çıkar.
Düzeltme: bu iki işleyicide bozmanın iki denetimi birlikte kaldırdığı yazılır.

**D-3 | YÜKSEK | satır 80.** Metin reddi `WriteRefusal`'a bağlıyor; `RequestTimesheetCorrectionHandler` ve `ReopenTimesheetWeekHandler` onu hiç çağırmıyor. Yeniden açmada `PrimarySeatAsync` haftadan önce okunuyor; koltuk okuması hata verirse yanıt 503 değil, yakalanmayan hata olur. Kabulde öneri listesi denetimden önce, `LocalToday` ile süzülüyor (`TimeSuggestionReader` satır 83); "okunamadı"da 503 yerine 404 dönebilir.
Düzeltme: düzeltme ve yeniden açmaya açık denetim yazılır. Kabulde denetim `LoadAsync`'in hemen ardına alınır. Yeniden açmada koltuk okuma hatası da 503 olur ve test edilir.

**D-4 | ORTA | satır 80, 99.** Koltuk ya da ayar okuması gerçekten hata verirse `IsEnabledForAsync` fırlatır. `StopTimerHandler` sayacı kapattıktan sonra `TimerReadModel.ReadAsync` bunu çağırır; sayaç durur ama yanıt hata olur. Testte yalnız `Unreadable` taklit edilirse açık görülmez. `TimerReadModel.cs` pakette yok.
Düzeltme: başlatma ve geri alma için `TimerService` içinde ayrı, "okunamadı" bildiren bir yol açılır; okuma modelinin kullandığı yöntem fırlatmaz. CZ-8 koltuk ve ayar hatasıyla da koşulur.

**D-5 | ORTA | satır 92.** CZ-6 bozması "bir dilden anahtar silinir". Var olan testler `SettingsIndex` için yalnız hatırlatma anahtarlarını denetliyor (`time-entry-t3-reminder-settings.test.js` satır 118); köprü testi yalnız `TimeEntryIndex`'e bakıyor. Yeni denetim yazılmazsa bozma yeşil kalır.
Düzeltme: adım 4'e, yeni `SettingsIndex` anahtarlarını 7 dilde denetleyen test açıkça yazılır.

**D-6 | DÜŞÜK | satır 80, 100.** Gelecek gün denetimi taslak satırlar okunmadan önce çalışıyor (`SaveTimeEntriesHandler` satır 114, okuma satır 120). Muafiyet için sıranın değişmesi gerekir; metin söylemiyor.
Düzeltme: denetimin, taslak satırlar okunduktan sonraya alınacağı yazılır.

Doğrulanan: var olan bant (`TimeEntry/index.js` satır 746) kodu `core.js` eşlemesinden okur, `index.js` değişmeden çalışır. Web vekili ve ağ geçidinin `{everything}` rotası yeni yolu taşır.

## Genel denetim sonuçları

- **Kabul ölçütü sahipliği:** CZ-1…CZ-5 DL11A; CZ-3 sayfa ve CZ-6…CZ-11 DL11B; D4-1, D4-2 M24DL1; D2-1…D2-8 M24DL2. Sahipsiz ölçüt yok.
- **Metinler arası dosya çakışması:** ortak dosyalar (`TimeEntryModels.cs`, `core.js`, `_IndexL10n.cshtml`, `TimeEntryIndex` resx, `DependencyInjection.cs`, `WorkingHours/`, üç test dosyası) sıralı tek hatta yazılıyor; sıra korunursa çakışma yok.
- **Ara durum:** M24DL2 sonrası dal dağıtılamaz; metin bunu söylüyor.
- **Ağ yasağı:** NuGet için yerel önbellek ve durma koşulu, npm için "KOŞMADI" yolu yazılı.
- **Biçim:** alanlar doldurulmuş geçici kopyalarda dört metnin biçimi, kaynak yolları, bütün alıntılar ve paket kimliği kapının kendi işlevleriyle hatasız.

## Ölçülmeyenler

- Test, `dotnet`, npm, sunucu ve ağ komutu çalıştırılmadı. Bozma testi yargıları kod okumasına dayanır.
- Kapının tam koşusu yalnız DL11A için tamamlandı; öteki üçünün sonucu bu kayıt yazılırken gelmemişti. DL11A koşusu ayrıca "onay dosyası güvenilmez — hiçbir onay geçmez" bilgisini verdi; nedeni incelenmedi, dağıtımdan önce CT bakmalıdır.
- WSL komutları okunarak değerlendirildi, WSL'de denenmedi.
- `appsettings*` ve öteki yasak dosyalar açılmadı.

Sonuç: DL11A KOŞULLU · M24DL1 KOŞULLU · M24DL2 KOŞULLU · DL11B UYGUN DEĞİL
