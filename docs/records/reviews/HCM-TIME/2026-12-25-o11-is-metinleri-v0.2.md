# HCM-TIME — bağımsız iş metni incelemesi, ikinci tur (Ö-11 şirket saati, dört metin, v0.2)

Model: claude-opus-5-6. Effort: verilemiyor. İnceleyen metinleri yazmadı. Tarih: 2026-12-25. Ağaç: `759eab336` (`chore/ct/mg-ct-03`).

Bu kayıt onay ya da dağıtım izni değildir. `scripts/prompt_gate.py` için gereken "PROMPT İNCELEME KAYDI v1" de değildir; o kayıt, yer tutucuları doldurulmuş son metnin sha256'sına ayrıca bağlanır.

## İncelenen metinler

Klasör: `execution/domains/human-capital-management/work-packs/hcm-time-entry/prompts/`. Önceki kayıt: `docs/records/reviews/HCM-TIME/2026-12-25-o11-is-metinleri-v0.1.md`.

| Metin | sha256 | Sonuç |
|---|---|---|
| `HCM-TIME-DL11A-v0.2.md` | `f21e69eb727a07ba3c89f01c2a6f25d621e539cd5077dffcfee5b9204113bc5b` | UYGUN (N-2 ve N-3 yer tutucularla birlikte düzeltilir) |
| `HCM-TIME-M24DL1-v0.2.md` | `431c5d62f9ea6aca6ee1f55046f146d0ce8774a7b3f5892d5388fc86f7c30cf8` | UYGUN (N-2 aynı biçimde) |
| `HCM-TIME-M24DL2-v0.2.md` | `c029690ea662f0dec5cb7541cd64cf29fd741da6a1d9928917eb366d4c5dceef` | UYGUN (N-2 aynı biçimde) |
| `HCM-TIME-DL11B-v0.2.md` | `b47374173c268139b8714ff0645ba1dbc709052eda18e6af35a3fa431623fe82` | KOŞULLU (N-1 dağıtımdan önce kapanır) |

UYGUN yalnız metnin içeriği içindir; aşağıdaki yer tutucular dolmadan hiçbiri dağıtılamaz. Paketler onaylı sürümle aynı: MOD-0280-FU01 `a5180089…`, MOD-0024 `a8cbf441…`.

Kısaltmalar: `TE` = services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry, `W` = frontend/Diten.Web. "satır" metnin kendi satırıdır.

## Birinci turun bulguları

| No | Durum | Dayanak |
|---|---|---|
| G-1 | AÇIK, beklenen | "Keşif:" ve "Keşif kararı" yer tutucuları dört metinde var. `ct-queue-registry.tsv` içinde kuyruk satırı hâlâ yok; kayıt CT işidir |
| G-2 | KAPANDI | §17.4 blokları her rol için dolu; anahtarlar 7 dildeki gerçek metniyle verilmiş; satır 1 rolleri taşıyor |
| G-3 | KISMEN | Komut `"$TABAN"..HEAD` oldu, ama değişken boş kalırsa denetim yine hiçbir şey ölçmez (N-2) |
| G-4 | KAPANDI | Açıklama yalnız iki `npm` satırının üstünde; Web derlemesi dışında ve npm'siz kabul listesinde |
| A-1 | KAPANDI | Kod, `core.js`, `_IndexL10n.cshtml` ve 7 resx DL11A adım 2'de aynı commit'te |
| A-2 | KAPANDI | Salt-okunur karşılaştırma eklendi; anahtar `ErrTimeZoneInvalid`, `_ErrorL10n.cshtml` `Err` önekini alıyor. Biçim eksiği: N-3 |
| A-3 | KAPANDI | Beklenen kırmızı `Turkey Standard Time` olarak yazıldı |
| B-1 | KAPANDI | M24DL1: D4 0,5–1 saat, Ö-5 ucu 1–1,5 saat (paket §23 ile aynı) |
| B-2 | KAPANDI | İzinli listede üç yeni dosya adı var; ölçüldü: izinli ve korunan yollar arasında çakışma yok |
| B-3 | KAPANDI | Kiracı ayarı `Europe/Istanbul`, varsayılanı `America/New_York` |
| B-4 | KAPANDI | Üç ayrı koşu tabloda |
| B-5 | KAPANDI | Tam yol yazıldı; test kendi sunucusunu kuruyor |
| C-1 | KAPANDI | Sağlayıcı `ILegalEntityTimeSettingRepository` alıyor (test sunucusunda satır 468'de kayıtlı); tek elle kurulum `TaskPlanCalendarHttpMongoTests` satır 1085, izinli dosyada |
| C-2 | KAPANDI | 2027-01-10 22.30 UTC ölçüldü: İstanbul 11 Ocak Pazartesi (2. hafta), Madrid 10 Ocak Pazar (1. hafta). İki metinde de var |
| C-3 | KAPANDI | Tekli yolda altı, çoklu yolda dört koşu; kiracı okuması iki yolda ortak `ReadTenantAsync` |
| C-4 | KAPANDI | D2-5'te kiracı saati UTC'den farklı |
| C-5 | KAPANDI | Bozma yeri `TimesheetWeekReader.LoadAsync`, geçici ve commit edilmez |
| D-1 | KAPANDI (metin) | "DAĞITILAMAZ" kaydı, önkoşul (1), liste işleyicisi, ad alanı ve listenin yeniden okunması yazıldı. Paket düzeltmesinin kendisi bekleniyor |
| D-2 | KAPANDI | Kaydet ve gönderde iki denetim birlikte kaldırılıyor |
| D-3 | KAPANDI | Düzeltme, yeniden açma ve kabuldeki denetim yerleri kodla uyumlu; koltuk hatası testi var |
| D-4 | KISMEN | Başlatma ve geri alma için ayrı 503 yolu doğru. Okuma yolunun `false` dönmesi yeni kusur getirdi (N-1) |
| D-5 | KAPANDI | Adım 4'te 7 dil denetimi açıkça yazıldı |
| D-6 | KAPANDI | Gelecek gün denetimi `existing` okunduktan sonraya alınıyor |

## Yeni bulgular

**N-1 | YÜKSEK | DL11B satır 123 (adım 1), 144 (CZ-8).** `IsEnabledForAsync` koltuk ya da ayar okuması hata verince `false` döner. Bu hata gizlenir ve "okunamadı", "sayaç kapalı" diye sunulur.
Kanıt:
- `TimerReadModel.ReadAsync` bu değeri `GET /timer` yanıtına koyar: `timerEnabled: false`, neden `TIMER_DISABLED_FOR_LEGAL_ENTITY`, durum 200.
- `W/wwwroot/assets/js/shared/timer-chip.js` 200 ve `timerEnabled: false` görünce çalışan sayaca bakmadan göstergeyi kaldırır (`apply`, satır 200) ve "kapalı" bilgisini 10 dakika saklar (`rememberOff`, `OFF_REMEMBER_MS`). Bugün aynı hata 5xx olur: gösterge yalnız gizlenir, sekmeye dönünce yeniden sorulur. Yani geçici bir okuma hatası, çalışan sayacı ve durdurma düğmesini 10 dakikaya kadar yok eder.
- Görev kancası (`TaskTransitionTimerObserver`) bugün hatayı yakalar ve uyarı olarak kaydeder. `false` dönerse hiçbir iz kalmaz. Metin kayıt satırı da istemiyor.
- Paketin 503 kuralıyla (başlatma ve geri alma) doğrudan çelişki yok, çünkü o iki komut ayrı yoldan gider. Ama §5.6'nın "'No value' is not 'could not be read'" ilkesine aykırıdır.

Düzeltme: `IsEnabledForAsync` fırlatmaya devam eder (görev başlatma gözlemcinin yakalamasıyla zaten başarılı kalır). Sayaç durdurma, `StopTimerHandler` içinde kapatma başarılı olduktan sonraki durum okumasını yakalayıp uyarı kaydıyla başarılı yanıt vererek korunur. `StopTimerHandler.cs` bugün ne pakette ne izinli listede olduğundan, zaten beklenen paket düzeltmesine ve izinli yollara eklenir. CZ-8'e bir satır eklenir: koltuk ya da ayar hatasında `GET /timer`, 200 ve `timerEnabled: false` dönmez.

**N-2 | DÜŞÜK | DL11A 118, M24DL1 96, M24DL2 101, DL11B 163.** `TABAN` hiçbir komutta atanmıyor, yalnız açıklamada geçiyor. Kabuk değişkenleri çağrılar arasında taşınmazsa komut `git diff --check ""..HEAD` olur; ölçüldü: çıktı boş, çıkış 0. Denetim ölçmeden yeşil görünür.
Düzeltme: `git diff --check "${TABAN:?başlangıç HEAD'i yok}"..HEAD` yazılır ya da CT dağıtımda Expected HEAD değerini komuta koyar.

**N-3 | DÜŞÜK | DL11A 85 ve 128–132, DL11B 123 ve 170–174.** Köprü testinin `resxValue` ifadesi `<data …><value>` arasında boşluk kabul etmez; metnin python karşılaştırması eder (`\s*`). Çok satırlı yazılmış yeni kayıt python'da "TAMAM" verir, köprü testinde düşer. npm izni olmadığından bu ancak DL11B sonunda görülür. Var olan 185 kaydın hepsi 7 dilde tek satırdır.
Düzeltme: "yeni `TimeEntryIndex` kayıtları var olanlar gibi tek satır yazılır" eklenir ve bu dosya için python ifadesindeki `\s*` kaldırılır.

**N-4 | DÜŞÜK | DL11B satır 114.** Arapça `TimeZoneChangedBy` ("غيّره {0}، {1}") eril zamir taşır; "المنطقة الزمنية" dişildir ve fiil kişiyi erkek varsayar.
Düzeltme: `تم التغيير بواسطة {0}، {1}`.

**N-5 | DÜŞÜK | DL11B satır 126, 180–184.** `SettingsIndex` için yer tutucu eşliğini ölçen bir şey yok; köprü testi yalnız `TimeEntryIndex`'e bakar. `TimeZoneSaved` ({0}) ve `TimeZoneChangedBy` ({0}, {1}) bir dilde yer tutucusuz kalırsa denetimler yeşil verir. (Metindeki tablo bugün doğru.)
Düzeltme: adım 4'ün denetimine "yer tutucular 7 dilde aynı" eklenir.

**N-6 | DÜŞÜK | DL11B satır 125.** Kayıt başarılı olup listenin yeniden okunması başarısız olursa ne gösterileceği yazılı değil. Sayfa kaydı hatalı gösterebilir ya da satırda eski sürüm numarası kalır ve sonraki kayıt 409 alır.
Düzeltme: "liste okunamazsa `PUT` yanıtı satıra konur, kayıt başarılı bildirilir" yazılır.

## Özel olarak bakılan üç seçim

1. **`IsEnabledForAsync` hatada `false`:** kabul edilmedi, N-1.
2. **Durumsuz (static) çözüm sınıfı ve `DependencyInjection.cs`'in çıkması:** sorun yok. Sağlayıcı üretimde türle kayıtlı (`DependencyInjection.cs` satır 105), depo Infrastructure'da kayıtlı (satır 394), MediatR işleyicileri derlemeden tarıyor (satır 45); elle kayıt gerekmez. MOD-0024 §23 dosyayı izinli sayar, değişmesini zorunlu kılmaz. "Tek ortak sınıf" kuralı korunur.
3. **Satır 1'de birden çok rol:** kapının biçim denetimi kabul ediyor. §17.4 bir hattın içinde sıralı uzman rolü yasaklamıyor; her rolün zorunlu alanları dolu ve işler tek sohbette sıralı. Resx yolu artık l10n rolünde olduğu için "agent/scope mismatch" doğmuyor.

## Çeviriler

DL11A'da 1, DL11B'de 10 anahtar 7 dilde okundu. Yer tutucular her dilde aynı, İngilizce kopya yok, yeni anahtarların hiçbiri var olan resx'lerde yok, `Cancel` ve `NeverChanged` gerçekten var. Anlam kusuru yalnız N-4.

## Metinler arası çakışma ve yeşil ağaç

- Ortak dosyalar: DL11A ile DL11B arasında yedi yol (`TimeEntryModels.cs`, `core.js`, `_IndexL10n.cshtml`, `TimeEntryIndex` resx, köprü testi, `TimeEntryAdminHttpMongoTests.cs`, `TimerHttpMongoTests.cs`); M24DL2 ile DL11B arasında `TimesheetHardeningHttpMongoTests.cs`. M24DL2'nin `WorkingHours/**` yolu M24DL1'in üç dosyasını da kapsar. Sıra korunursa çakışma yok; `CT-QUEUE.tsv` bağımlılıkları aynı sırada.
- Kod okumasına göre her adım derlenir ve var olan testleri kırmaz: DL11A adım 2 köprü testini bütün tutar; M24DL2 adım 2 kurucu değişikliğini ve elle kurulumu birlikte alır; DL11B adım 3'teki liste yenilemesi var olan ayar testlerinin beklentilerine değmez.
- M24DL2 ile DL11B arasında dal dağıtılamaz; metin bunu söylüyor.

## Beklenen açık yer tutucular (kusur sayılmadı)

Repository, Expected HEAD ve Worktree; kuyruğun ana dala kaydı; keşif raporu ve keşif kararları; "PROMPT İNCELEME KAYDI v1"; DL11B'nin beklediği onaylı paket özeti (ardından alıntı satır numaraları yeniden doğrulanır); `npm ci --ignore-scripts` sahip izni; test mongod yolu.

## Ölçülenler ve ölçülmeyenler

- Ölçüldü: kapının biçim ayrıştırıcısı, yer tutucuları bellekte doldurulmuş dört metinde hatasız; okuma listesindeki bütün yollar var; bütün alıntılar verilen satırda; izinli ve korunan yollar çakışmıyor.
- Tam kapı koşulmadı (CT koşacak). Test, `dotnet`, npm, sunucu ve ağ komutu çalıştırılmadı; bozma testi ve yeşil ağaç yargıları kod okumasına dayanır. WSL komutları WSL'de denenmedi.
- `appsettings*` ve öteki yasak dosyalar açılmadı.

Sonuç: DL11A UYGUN · M24DL1 UYGUN · M24DL2 UYGUN · DL11B KOŞULLU
