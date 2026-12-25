# S28'in Kasım'da yazılmış kodu: bağımsız inceleme

- Tarih: 2026-12-25. İncelenen: `origin/feature/mg/mod-0357-s28-access` @ `45cc4c82bd0be7cfec0449733d4d3ed7a30390e2`, taban `743f42d1c`.
  Adımlar: P1 `3bd55fb6c`, P2 `4f69cbe3d`, P3 `d5a6acae8`, P4 `45cc4c82b`.
- Karşılaştırılan ana dal: `origin/main` @ `b321fb4b606493ae9991f861794c8a615f02c600`.
- Ölçüt sha256: MOD-0357 paketi `ee542bf99478a171661f8260b4ed56444c0b384354b714ba52ef703495ee3d57`;
  P1 v0.3 `b2f2ab35ba4a6129e6c250477414322c503702c65cdac17f2f9463cb1da264f0`;
  P2 v0.4 `7c2920538fc280a2f107adc473345e51b1097a3481b81a0009b7134586ab2c8e`;
  P3 v0.4 `d41aeaf76f63a686a46558892e6a09d1d43d6f72ed09ab215320d9d7451d5c51`;
  P4 v0.4 `c91b3bc5e7458ad58152aa951193b77a1b4e03345e258b7996c36bae68ea93ca`.
- Yöntem: yalnız `git show` / `git diff` ile okuma. Derleme, test, sabotaj, servis ve veri sayımı **denenmedi**.

## Sonuç: KOŞULLU — "şu eksikler tamamlanınca kullanılır"

Üretim kodunda düzeltilmesi gereken bir hata bulmadım; baştan yazmak gerekmez. Eksikler testlerde, kanıtta ve yayın kapısında.
"Hata bulmadım" okumanın sonucudur, koşunun değil.

Kısaltmalar: `M` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings`,
`T` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings`. Satır numaraları `45cc4c82b` içindir;
"paket" satırları MOD-0357 paketinindir.

## Tamamlanacaklar

| Kimlik | Önem | Bulgu ve kanıt | Yapılacak |
|---|---|---|---|
| F-1 | Yüksek | **Paketin devir satırı ölçülmüyor.** Paket 4246–4249: yeni düzenleyen, son toplantının ne düzenleyeni ne katılımcısı; ilk olay zincirsiz ve uyarılı, ikincisi yeni toplantıya zincirli. Test (`T/MeetingSeriesAccessSweepMongoTests.cs:134-152`) yeni düzenleyeni kaynağa **katılımcı** ekliyor, ilk olay zincirleniyor, uyarı yok. Saldırı satırı (`:110`) yalnız ilk yarıyı ölçüyor. | Paketteki kurulumla satır ekle; mevcut satır kalabilir. |
| F-2 | Orta | **Çakışma satırı başka durumu ölçüyor.** Paket 4251–4253: elle açılmış, beş değeri aynı, `FollowUpOfMeetingId` boş toplantı. Testte (`:179-202`) toplantı başkasının ve düzenleyene görünmüyor; yani "göremiyor" 409'u koşuyor, "görüyor ama bu kaynağın devamı değil" 409'u (`MEETING_FOLLOW_UP_CONFLICT`) değil. İkincisi yalnız devam toplantısı testlerinde var, süpürmede yok. | Aynı düzenleyenli satırı süpürmeye ekle. |
| F-3 | Orta | **K-21'in ikinci yarısı eksik.** HTTP'de platform aktörü 403 (`T/MeetingWriteMatrixHttpMongoTests.cs:189`) doğru. İşleyici düzeyinde yalnız ortak kapı sahte bağlamla ölçülmüş (`T/MeetingWriteAccessTests.cs:78`); 15 işleyici gerçek Mongo ile ölçülmemiş. | P4 v0.4'ün istediği işleyici satırlarını ekle. |
| F-4 | Orta | **Günlükte kişi verisi satırları yok.** Konak düz `AddLogging()` kuruyor (`T/MeetingAccessHttpMongoHost.cs:122`), günlüğü yakalamıyor. P2, P3 ve P4 v0.4'teki "Ek — günlük" satırları ve bunların sabotajları (P4 Ek-2 dahil) yok. | Konağa yakalayan sağlayıcı, üç adımın satırları ve sabotajları. |
| F-5 | Orta | **Kiracı satırları eksik.** Yazma matrisinde başka kiracı 404 var ve veri değişmiyor (`:190`, `:229-234`). Oluşturma yolunda (P2 Ek) ve raporda başka kiracı satırı yok; kiracı süzgecini kaldıran Ek-1 sabotajının kaydı yok. | İki satır ve Ek-1 sabotajı. |
| F-6 | Orta | **Eş zamanlı ilk çağrılar ölçülmüyor.** İki tamamlama yarışı var ve iyi kurulu (`T/MeetingFollowUpCarryMongoTests.cs:153-157`). İki eş zamanlı ilk oluşturma (P2 Ek) ve iki eş zamanlı ilk devam çağrısı (P3 Ek) yok. | İki satır; her biri üç kez koşulur. |
| F-7 | Yüksek (kanıt) | **P4'ün kanıtı depoda yok.** Kayıt yalnız gönderimi yazıyor; işçi raporu, test sonuç dosyası ve sabotaj tablosu yok. "35 sabotaj, hepsi kırmızı sonra yeşil" yalnız commit iletisinde. | Birleşmiş kodda tam koşu, 35 sabotajın yeniden koşulması, bağımsız doğrulama. |
| F-8 | Yüksek (yayın kapısı) | **Canlı veride mükerrer satır varsa servis açılmaz** (aşağıda soru 4). | Birleşmeden önce hazırlık ortamında, yayından hemen önce canlıda sayım; ikisi de 0 olmalı. |
| F-9 | Düşük | **Başarı satırları zayıf.** Matriste başarı yalnız 2xx ile ölçülüyor (`:223-225`), verinin gerçekten yazıldığı değil. Toplantıdan görev açma satırı yalnız tekrar yolunu ölçüyor. | En az birer veri iddiası ekle. |
| F-10 | Düşük | **Dal eski yönetim belgeleri de taşıyor**: `CT-QUEUE.tsv`, `mg-dor-01`, `mg-s13-s14-inspection-01`, S13/S14 taslakları. Birleşme çakışmasız olsa da eski içerik gelebilir. | Birleştirirken bu yolları CT tek tek karara bağlar. |

F-3, F-4, F-5 ve F-6 bizim metinlerimizin sonradan eklediği koşullardır; Kasım'daki işçiden istenmemişti. F-1 ve F-2 paketin kendi satırlarıdır.

## Soruların yanıtı

**1. Kabul maddeleri.** Üretim kodu S28-1…S28-7, S28-10 ve S28-11'i okumaya göre karşılıyor. Eksik kanıt: S28-11'in devir ve
çakışma satırları (F-1, F-2). S28-8 matrisi var; koşulduğu doğrulanmadı (F-7). S28-9 kaydı CT'nin işidir, açık.
Önceki kayıt P1, P2 ve P3 için bağımsız koşu gösteriyor (Meetings 420/420, 468/468, 531/531); o sonuçlar okundu, yeniden koşulmadı.

**2. Bizim metinlerde olup kodda olmayan.** F-3, F-4, F-5, F-6. Adlar, neden kodları, dizin adı ve işlem sırası metinlerimizle aynı.

**3. Kiracı, yetki, ret kuralları.**
- 15 yazma işleyicisi, oluşturma ve seri süpürmesi `MeetingWriteAccess`'ten geçiyor (`AgendaItemCommandHandlers.cs:33,79,123,160`;
  `MeetingCommandHandlers.cs:130,162,177,269,361,429,500,581`; `MeetingFollowUpCommandHandlers.cs:60,79`;
  `MeetingTaskBridgeCommandHandlers.cs:136,312`; `MinutesCommandHandlers.cs:130,252,411`; `GenerateDueMeetingSeriesHandler.cs:169`).
  Davete yanıt işleyicisi kendi katılımcı satırıyla sınırlı; satırı olmayan, durum denetiminden önce "yok" yanıtı alıyor.
- Göremeyene "yok" gövdesiyle 404, anahtarsıza 403, oluşturma tekrarında sabit 409. Sıra paketle aynı: göremeyen, toplantının iptal
  ya da tamamlanmış olduğunu öğrenmiyor.
- K-21: ana daldaki kiracı ara katmanı yalnız yeni bir organizasyon yolu ekledi; platform aktörünün 403'ü geçerli.

**4. Mükerrer gündem satırı dizini.** Evet, bozabilir. `ux_meeting_agenda_items_tenant_meeting_carried_link`
(`PlatformSchemaManifest.Meetings.cs:132`) açılışta kurulur; aynı toplantıda aynı bağlantıyla iki taşınmış satır varsa kurulum
hata verir ve `SchemaCollection.cs` bunu `InvalidOperationException` olarak yükseltir, servis açılmaz. Dizin yalnız taşınmış ve
silinmemiş satırları kapsar; mükerrer, eski kodda tekrarlanan ya da yarıda kesilen taşımadan doğabilir. Canlıda olup olmadığı
**bilinmiyor**. Sayım betiği: `docs/records/audits/2026-10/mg-s28-inspection-01/duplicate-carried-lines-count.js`. Sıfırdan
büyükse yayın durur; temizlik ayrı karardır.

**5. Ana dalda değişenler.** Okumaya göre bozmaz:
- Toplantı kodu, testleri ve ekranları tabandan beri ana dalda hiç değişmedi; `DependencyInjection.cs` eklemeleri birbirinden ayrı.
- `ITaskSeatDirectory` bir yöntem kazandı. Dalın değiştirdiği test dosyalarında bu arayüzü uygulayan sınıf yok; derleme kırılması beklenmiyor.
- Şema listesine kayıt kodu bölümü eklendi, toplantı bölümüne etkisi yok. S28 yeni komut eklemiyor, denetim borcu listesi büyümüyor.
- Belge yolu ve iş akışı silme denetimleri: dalın servis ve ekran kodunda `docs/` ya da `execution/` başvurusu yok; iş akışı koduna dokunmuyor.
- Test projesi dalda `Microsoft.CodeAnalysis.CSharp` 5.9.0 ekliyor; ana dalda bu paket yok. Paket geri yüklemesi Windows'ta görülmeli.
- Bilinen arıza listesi değişti; eski taban kullanılmaz, bugünkü ana daldan yeni parmak izi alınır.

**6. Sabotaj ve denetim testleri.** Kaynak taraması üretim klasörünü, yansıma testi üretim derlemesini okuyor; matris gerçek
işleyicileri, gerçek depoları ve gerçek Mongo'yu kullanacak biçimde yazılmış. Yani ölçülen üretim kodu, testin kendi kopyası değil.
Sabotajların gerçekten kırmızı verdiği **doğrulanmadı** (F-7).

## Saat tahmini

Ölçülmüş değil, tahmindir. Alt sınır ilk koşuların temiz çıkmasını varsayar.

| İş | Alt | Üst |
|---|---|---|
| F-1, F-2, F-3, F-9 satırları | 2 | 4 |
| F-4, F-5, F-6 satırları ve sabotajları | 4 | 8 |
| Birleştirme, taban parmak izi, tam koşular | 2 | 4 |
| 35 sabotaj ve bağımsız doğrulama | 3 | 6 |
| **Toplam** | **11** | **22** |

Canlı sayım, onay beklemeleri ve bulunacak yeni hatalar dahil değil.

## Windows'ta koşulacak komutlar

PowerShell, çalışma ağacının kökünde. Bu komutlar talimatlardan derlendi, **denenmedi**. Birleştirme ve push ayrı izin ister.

```powershell
# 0. Hazırlık
$env:DITEN_TEST_MONGOD = 'C:/Program Files/MongoDB/Server/7.0/bin/mongod.exe'
$T  = 'services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj'
$A  = 'tests/architecture/TenantArchitecture.ArchitectureTests'
$C  = 'services/Diten.Platform/tests/Diten.Platform.BackgroundJobs.Tests/Diten.Platform.BackgroundJobs.Tests.csproj'
$S  = 'docs/records/audits/2026-12/mg-s28-acceptance-01/acceptance.py'
$R  = "$env:TEMP\mg-s28-merge"; $RB = "$R\base"
New-Item -ItemType Directory -Force $RB | Out-Null
Get-CimInstance Win32_Processor | Select-Object LoadPercentage   # her ağır komuttan önce

# 1. Taban: temiz origin/main çalışma ağacında
dotnet build $T -c Debug
dotnet test $T -c Debug --no-build --results-directory $RB --logger "trx;LogFileName=platform-all.trx"
dotnet test $A -c Debug --results-directory $RB --logger "trx;LogFileName=arch.trx"
py -3 -I -B -X utf8 scripts/known_failures.py fingerprint $RB\platform-all.trx --suite Diten.Platform.Application.Tests > $RB\platform-all.txt
py -3 -I -B -X utf8 scripts/known_failures.py fingerprint $RB\arch.trx --suite TenantArchitecture.ArchitectureTests > $RB\arch.txt

# 2. Derleme: bundan sonrası birleşmiş dalda
dotnet build $T -c Debug --no-incremental
dotnet build frontend/Diten.Web/Diten.Web.csproj -c Debug

# 3. Toplantı testleri: 0 kırmızı
dotnet test $T -c Debug --no-build --filter "FullyQualifiedName~Diten.Platform.Application.Tests.Meetings" --results-directory $R --logger "trx;LogFileName=meetings.trx"
py -3 -I -B -X utf8 scripts/known_failures.py check $R\meetings.trx --suite Diten.Platform.Application.Tests

# 4. Yarış testleri: üç kez (F-6'nın yeni satırları başka sınıftaysa süzgece eklenir)
1..3 | ForEach-Object { dotnet test $T -c Debug --no-build --filter "FullyQualifiedName~MeetingFollowUpCarryMongoTests" --results-directory $R --logger "trx;LogFileName=carry-$_.trx" }

# 5. Şema ve dizin
dotnet test $T -c Debug --no-build --filter "FullyQualifiedName~Schema|FullyQualifiedName~MongoSchemaResidue|FullyQualifiedName~MeetingCarriedLineIndexMongoTests" --results-directory $R --logger "trx;LogFileName=schema.trx"

# 6. Bütün proje: parmak izi tabanla aynı
dotnet test $T -c Debug --no-build --results-directory $R --logger "trx;LogFileName=platform-all.trx"
py -3 -I -B -X utf8 scripts/known_failures.py check $R\platform-all.trx --suite Diten.Platform.Application.Tests
py -3 -I -B -X utf8 scripts/known_failures.py fingerprint $R\platform-all.trx --suite Diten.Platform.Application.Tests > $R\platform-all.txt
Compare-Object (Get-Content $RB\platform-all.txt) (Get-Content $R\platform-all.txt)

# 7. Mimari testler: parmak izi tabanla aynı
dotnet test $A -c Debug --results-directory $R --logger "trx;LogFileName=arch.trx"
py -3 -I -B -X utf8 scripts/known_failures.py check $R\arch.trx --suite TenantArchitecture.ArchitectureTests
py -3 -I -B -X utf8 scripts/known_failures.py fingerprint $R\arch.trx --suite TenantArchitecture.ArchitectureTests > $R\arch.txt
Compare-Object (Get-Content $RB\arch.txt) (Get-Content $R\arch.txt)

# 8. Servis bağımlılıkları (kapsayıcı)
dotnet test $C -c Debug --filter "FullyQualifiedName~PlatformContainerValidationTests" --results-directory $R --logger "trx;LogFileName=container.trx"
py -3 -I -B -X utf8 scripts/known_failures.py check $R\container.trx --suite Diten.Platform.BackgroundJobs.Tests

# 9. Ekran testleri
Push-Location frontend/Diten.Web
npm ci
npx vitest run tests/meeting-report-screen.test.js tests/meeting-report-l10n-parity.test.js tests/meeting-report-markup-contract.test.js tests/meeting-report-export-disclaimer-consistency.test.js tests/meeting-report-export-placeholders-consistency.test.js tests/meetings-reason-code-bridge.test.js tests/task-not-accessible-sentence.test.js
Pop-Location
py -3 -I -B -X utf8 .antigravity/scripts/verify_datatable_page.py . --area Meetings --module Report --reference compact --format gaps

# 10. Kabul betiği ve kapsam
'p1','p2','p3','p4' | ForEach-Object { py -3 -I -B -X utf8 $S --stage $_ --base <birleştirilen origin/main commit'i> --trx $R\meetings.trx }
git grep -n "new MeetingSystemOrigin" -- services/Diten.Platform/src
git diff --check origin/main...HEAD
git status --short
```

Sabotajlar: P4 v1.1 tablosundaki 35 satır ile F-4 ve F-5'in yeni sabotajları tek tek. Her biri için: tek değişiklik →
`dotnet build $T -c Debug` → yalnız ilgili testin süzgeciyle `dotnet test $T -c Debug --no-build --filter "FullyQualifiedName~<test adı>"`
→ kırmızı → geri al → derle → yeşil. Ekran sabotajlarında ilgili `npx vitest run <dosya>`.

`acceptance.py` adım adım yazılmış iş için tasarlandı; dört adım birden gelince `--base` ile kırmızı verdiği satır olursa, önce
bunun betiğin varsayımından mı koddan mı geldiği ayrılmalı.

## Doğrulayamadıklarım

- Derleme, bütün testler, sabotajlar ve yukarıdaki komutlar: denenmedi.
- Deneme birleştirmesinin çakışmasız olduğu bana verilen bilgidir; ben yalnız dosya listelerini karşılaştırdım.
- Canlı ve hazırlık verisinde mükerrer satır sayısı: bilinmiyor.
- Bütün test dosyaları satır satır okunmadı; bir kısmında yalnız test adları ve ilgili bölümler okundu.
- Değişen mimari testlerin farklarının yalnız ilk bölümleri okundu.
