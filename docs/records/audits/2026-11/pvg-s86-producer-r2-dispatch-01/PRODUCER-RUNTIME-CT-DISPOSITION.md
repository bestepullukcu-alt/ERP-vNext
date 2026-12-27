# R2 üreticisi — ilk gerçek runtime başarısızlığı ve CT kararı

26 Kasım 2026 (Asia/Baku). **R2 REWORK.** KesinP c77ddc0b14eacbdc6e97379d0bcea039aa7743a0/rawSHA83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345 gerçek bounded Collect’i tamamlayamadı. Önceki tam statik UYGUN ve altı gerçek RED kendi sınırlarıyla korunur; bunlar Windows SDK restore başarısı değildi. İnceleme SDK’nın temizlenmiş child ortamındaki Windows dizin bağımlılığını kaçırmıştı. Gerçek koşu doğru biçimde durdu; GREEN veya kabul iddiası yoktur.

## Gerçek başarısız ölçüt, delil ve temizlik

RUNTIME-01.capture.json gerçek09:30:43.707484–09:30:53.721084UTC runner çağrısını taşır. Runner2: out dışında NuGet/Migrations/1 oluştuğundan tamamlanmış run-record yazmayı reddetti. SDK --version0, restore_api1. M/out/run-r2-20261126-01/attempt-index.json ilk16/TOOL_EXIT_restore_api,stage tool-exit:restore_api ve ayrı cleanupnull kaydını korur. Özel restore_api.out NuGet.targets174’te Value cannot be null,parameter path1 bildirir. Session-Settings’e geçilmedi; host/test/HTTP/kimlik üretimi başlamadı. Bu altı RED’in yeni çalışması veya test başarısı değildir.

Başlangıçta temiz M’de sonradan iki sıfır bayt dosya oluştu: NuGet/Migrations/1 ve services/Diten.PvgService/src/Diten.PvgService.Api/NuGet/Migrations/1. CreationUTC09:30:50.309402 ve09:30:52.892520, SDK restore aralığındadır. Git tracked diff boş, ignored bin/obj yoktur. İlk failed out/private ve bu iki dosya aynen korunur; temizlik/taşıma/silme yapılmadı. RUNTIME-01-POST-FAILURE-PROCESSES.json09:34:51’de önceki collector/SDK/restore PID’lerinin hiçbiri ve5000/5011 listener’ı yoktur; hiçbir PID öldürülmedi. Failed M artık temiz kaynak diye sunulmaz.

## Yeni kök neden ve yöntem sınırı

Yazar ile ayrı inceleyen aynı yeni kusuru kaynakla saptadı. P Start-Child Environment.Clear sonrası yedi değişkeni aktarır; NuGet’in doğrudan okuduğu PROGRAMFILES(X86),PROGRAMFILES,PROGRAMDATA,ALLUSERSPROFILE yoktur. Exact SDK NuGet.Common.dll SHA280c339143bf998e8222e413c1f62dfab7475f33a5c480bad36122cc65faa99c ve metadata/IL, machine-wide dizin hesabında null değerin Path.Combine(path1,NuGet)’e gittiğini gösterir. Parent ortamına eklemek P tekrar sileceğinden operator-only düzeltme değildir. Restore cache eksikliği veya tek başına PrivateRun215 uzunluğu diye etiketlenmez.

NuGet MigrationRunner ayrıca SDK8 System.Environment.GetFolderPath(LocalApplicationData) native yolunu kullanır. Exact runtime8.0.34 CoreLib SHAfcadcc41a95cd1dfc9116b336ef83ca4e9545850a42860b32e010f360ee490ce ve IL eki bu SHGetKnownFolderPath(flags0,token0) bağını gösterir. Boş dönüş göreli NuGet/Migrations üretir; gerçek failed child’ın HRESULT’ı kaydedilmemiştir. .NET10 managed probe SDK8 başarısı yerine geçmez.

CT’nin ayrı feasibility query’si aynı pinnedPython64bit ile canonical kısa aligned private profil ve yetkili native bağlamda iki native API çağrısını0/expected-private Local+Roaming ile ölçtü: R3-PYTHON-KNOWNFOLDER-PROBE-02.json. Önceki default bağlam/forward-slash Local03 denemesi dış arşivde korunur; iki koşuldan hangisinin tek başına düzeltme olduğu çıkarılmaz. Bu platform yapılabilirliğidir, yeni P veya SDK restore/Collect başarısı değildir. SDK locals all --list teşhis denemesi first-use/config/migration dosyaları oluşturdu; hepsi ayrı özel cwd altında kaldı. Bu deneme yan etkisiz salt-okuma diye sunulmaz ve P’ye eklenmesi varsayılmaz.

## Ayrı dar yeniden işleme

Tek sonraki öneri aynı PS1’in Windows child environment sözleşmesi: dört açık nonsecret OS dizin değişkenini dar doğrulama/allowlist ile koruma; özel profile/AppData Local+Roaming yerleşimi; ilk SDK başlamadan aynı gerçek child environment/token/architecture’de pinnedPython/native API ile HRESULT0 ve canonical var olan expected-private dizin bağı. Native gözlem/argv/cwd/process/raw/hash/zaman ile ortak offline karar da bağlanmalı. SDK/API/Gateway cwd, restore/build/test argv, özgün yedi/five/v3 sözleşmeleri genişlemez. Yeni helper dosyası, kurulum, indirme, ürün/guard/ledger/CI/ocelot/kural değişikliği yoktur.

Bu karar R3 dağıtımı değildir. SOP28.2/Y3’te aynı kök nedenin iki ardışık turda sürmesi bu yeni SDK kusuru için gösterilmedi; eski R1 beş bağından farklıdır. Yine de mekanik -R3 kuralı exact WP’ye bağlı yeni çözülmüş reassessment kaydı ister. Ayrı yöntem değerlendirmesi karara bağlanmadan R3 satırı/uygulama açılmaz; sonra yeni DoR/keşif/kesin prompt ve bağımsız HIGH inceleme/gerçek normal0 gerekir. Yeni P’nin tamamı statik UYGUN, altı yeni gerçek RED ve yeni runtime talimatı incelemesi olmadan SDK/Collect yeniden denenmez. İlk M korunur; sonraki ölçüm temiz aynı M commit/tree kopyası ve yeni özel dizin/out kullanır. PID negatifindeki SourceRoot/DLL yolları da yeni temiz kopyaya yeniden bağlanır, yalnız owner farkı korunur.

Altı tarihsel ACCEPTED ve parentDL12 IN_PROGRESS sürer; güncel kabul/genel kuyrukPASS/işletim/yayın/push/PR/main merge yoktur. CT kod yazmaz; yeni düzeltmeyi ayrı yazar ve ayrı inceleyenle yönetir.
