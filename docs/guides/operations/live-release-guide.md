# Canlı yayın kılavuzu

Yayın aracının (MOD-0010-FU01) sunucuda kurulumu ve kullanımı. Kuralların kaynağı paketin kendisidir:
`execution/domains/platform-shared-services/module-packs/MOD-0010-FU01-live-release-automation.md`.
Elle yayın yolu (`post-deploy-steps.md`) yürürlüktedir; araç onu kaldırmaz.

Bu depo herkese açıktır: sunucunun adresi, klasörü, portu, site adı ve hesabı buraya **yazılmaz**.

## Nasıl okunur

- Adımları sırayla yapın, hiçbirini atlamayın.
- Her adımda **Görmeniz gereken** yazar. Ekranda **başka bir şey varsa durun**, sonraki adıma geçmeyin. Kodu bölüm 5'teki
  tabloda bulun; orada yoksa ekranın görüntüsünü alıp aracı yazan kişiye gönderin.
- `<...>` yerine sunucudaki gerçek değeri yazın (işaretler de silinir):
  `<arac>` aracın klasörü · `<ayar>` ayar dosyasının tam yolu · `<durum>`, `<ayarlar>`, `<paketler>`, `<surumler>`, `<yedekler>`,
  `<gizli>` ayardaki `paths.state`, `config`, `packages`, `releases`, `backups`, `secrets` klasörleri ·
  `<yayin-hesabi>` yayın görevinin hesabı · `<yayinci-grubu>` yayını başlatabilen kişilerin grubu.
- Bütün komutlar **Windows PowerShell 5.1** penceresinde yazılır (Başlat → "Windows PowerShell").

### Hangi komut hangi pencerede

| Pencere | Nasıl açılır | Komutlar |
|---|---|---|
| **Yönetici** | sağ tık → "Yönetici olarak çalıştır"; başlıkta "Yönetici" yazar | `Get-ReleasePackage`, `New-ReleasePlan` (`-Repair` olmadan), `Backup-Release`, `Protect-Backup`, `Set-ReleaseSecret`, `Resume-Release` ve 1. bölümdeki kurulum komutları |
| **Olağan** | normal tık; başlıkta "Yönetici" **yazmaz** | `Invoke-Release`, `Undo-Release`, `Clear-ReleaseHold`, `Confirm-ReleaseStep`, `New-ReleasePlan ... -Repair` |
| **Güvenli bilgisayar** | sunucu değil | `Confirm-BackupCopy`, `Test-Restore` |

Olağan penceredeki komutlar işi kendileri yapmaz; yayın hesabının görevine istek bırakıp yanıtını bekler. Yönetici penceresinden
gönderilen istek kişinin değil "Yöneticiler" grubunun adını taşır ve `NOT_OPERATOR` ile reddedilir. Windows'un **yerleşik
`Administrator` hesabı** her pencereyi yönetici açar; bu komutları o hesapla kullanamazsınız, kendi adınıza bir hesap gerekir.

---

## 1. Kurulum (bir kez, yönetici penceresinde)

### 1.1 Klasörler, hesaplar, izinler

1. Ayar örneğini (`scripts/release/server-settings.example.json`) sunucuya kopyalayın, değerleri doldurun.
   `mongoServers.writers` listesine o veri tabanına yazan **her** servisi yazın.
2. `paths` altındaki altı klasörü açın. `releases`, `packages`, `backups` ve `state` ayrı olmalı: biri ötekinin ya da canlı bir
   sitenin klasörünün içinde olamaz. `<durum>` içinde `istekler`, `yanitlar`, `planlar` klasörlerini de açın.
   **Görmeniz gereken:** altı klasör ve `<durum>` içinde üç klasör.
3. Yayıncı grubunu (`operatorsGroup`) kurun; kişileri **doğrudan** üye yapın (grup içinde grup sayılmaz):
   `New-LocalGroup '<yayinci-grubu>'` · `Add-LocalGroupMember '<yayinci-grubu>' -Member '<kisi>'`
   **Görmeniz gereken:** `Get-LocalGroupMember '<yayinci-grubu>'` kişilerin adını listeler.
4. Yayın hesabını kurun: yerel Yöneticiler üyesi olmalı (IIS'i yönetir), oturum açamamalı
   (yerel güvenlik ilkesi → "Yerel olarak oturum açmayı reddet").
5. İzinler. Her satır bir klasörün üstten gelen izinlerini kapatır ve yalnız adı yazılanlara izin verir. Satırları teker teker
   çalıştırın. **Görmeniz gereken:** her satırdan sonra "1 dosya başarıyla işlendi" (İngilizce Windows'ta "Successfully processed
   1 files; Failed processing 0 files"). Hata sayısı 0 değilse durun.

```powershell
$yonetici = '*S-1-5-32-544:(OI)(CI)F'; $sistem = '*S-1-5-18:(OI)(CI)F'; $hesap = '<yayin-hesabi>:(OI)(CI)F'
icacls '<ayarlar>'  /inheritance:r /grant:r $yonetici $sistem $hesap
icacls '<durum>'    /inheritance:r /grant:r $yonetici $sistem $hesap
icacls '<paketler>' /inheritance:r /grant:r $yonetici $sistem $hesap
icacls '<yedekler>' /inheritance:r /grant:r $yonetici $sistem $hesap
icacls '<gizli>'    /inheritance:r /grant:r $yonetici $sistem $hesap
# Sürüm klasörünü sitelerin uygulama havuzları da okur (IIS_IUSRS grubu).
icacls '<surumler>' /inheritance:r /grant:r $yonetici $sistem $hesap '*S-1-5-32-568:(OI)(CI)RX'
# Yayıncı grubu istek bırakır (değiştirme izni gerekir, yalnız yazma yetmez), planı ve yanıtı okur.
icacls '<durum>\istekler' /grant '<yayinci-grubu>:(OI)(CI)M'
icacls '<durum>\planlar'  /grant '<yayinci-grubu>:(OI)(CI)RX'
icacls '<durum>\yanitlar' /grant '<yayinci-grubu>:(OI)(CI)RX'
```

   Bu klasörlerden biri ya da `<ayarlar>` ve `<durum>` içindeki bir klasör bütün kullanıcılara açık kalırsa plan ve yayın
   `FOLDER_OPEN` ile durur ve klasörün adını yazar.
   Bir uygulama havuzu kendi özel hesabıyla çalışıyorsa o hesabı `IIS_IUSRS` grubuna ekleyin.

### 1.2 Aracı doğrulama (her araç kurulumunda)

Aracın kendi imzasını araç denetleyemez; bunu **kişi, aracın dışında** yapar. GitHub'ın `gh` programı kurulu ve oturumu açık bir
bilgisayar gerekir.

1. GitHub → Actions → `release-package` → son **yeşil** koşu → en altta `yayin-paketi`. İnen dosya: `yayin-paketi.zip` (dış zip).
2. **Dış zip'i açın** (sağ tık → "Tümünü ayıkla"). İmzalı olan dış zip değil, içindekidir.
   **Görmeniz gereken:** klasörde iki dosya — `yayin-paketi.zip` (iç paket) ve `yayin-paketi.imza.jsonl`.
3. Pencereyi o klasörde açıp iç paketi doğrulayın (tek satırdır):

```powershell
gh attestation verify yayin-paketi.zip --bundle yayin-paketi.imza.jsonl --repo <sahip>/<depo> --signer-workflow <sahip>/<depo>/.github/workflows/release-package.yml --source-ref refs/heads/main --deny-self-hosted-runners
```

   **Görmeniz gereken:** `Verification succeeded!`. Başka bir şey yazıyorsa **durun**: paketi açmayın, sunucuya götürmeyin.
4. İç paketi açın, içindeki `yayin-araci.zip` dosyasını sunucuda `<arac>` klasörüne açın.
5. Windows inen dosyaları işaretler ve çalıştırmaz; işareti kaldırın:
   `Get-ChildItem '<arac>' -Recurse -File | Unblock-File` — **görmeniz gereken:** hiçbir şey yazmaz.
6. Aracın özetini alın: `Import-Module '<arac>\DitenRelease.psm1' -DisableNameChecking; Get-ToolSha256`
   **Görmeniz gereken:** 64 harf ve rakamdan oluşan tek satır. Bunu ayardaki `toolSha256` alanına yazın.
7. Aracı ve ayar dosyasını yayın hesabına karşı kapatın (yayıncı grubu yalnız okur):

```powershell
icacls '<arac>' /inheritance:r /grant:r '*S-1-5-32-544:(OI)(CI)F' '*S-1-5-18:(OI)(CI)F' '<yayin-hesabi>:(OI)(CI)RX' '<yayinci-grubu>:(OI)(CI)RX'
icacls '<arac>' /deny '<yayin-hesabi>:(OI)(CI)(WD,AD,WEA,WA,DE,DC,WDAC,WO)'
icacls '<ayar>' /inheritance:r /grant:r '*S-1-5-32-544:F' '*S-1-5-18:F' '<yayin-hesabi>:R' '<yayinci-grubu>:R'
icacls '<ayar>' /deny '<yayin-hesabi>:(WD,AD,WEA,WA,DE,WDAC,WO)'
```

   **Görmeniz gereken:** her satırda 0 hata. `<ayar>` dosyası `<ayarlar>` klasörünün **dışında** dursun.

### 1.3 Bakım sitesi

1. IIS'te ayrı bir uygulama havuzuyla yeni bir site açın; adı ayardaki `maintenanceSite` olsun.
2. Klasörüne `<arac>\maintenance-site` içindeki iki dosyayı koyun.
3. Bağlantısı **yalnız** `127.0.0.1` ve boş bir port olsun.
4. Deneyin: `Invoke-WebRequest -UseBasicParsing http://127.0.0.1:<port>/`
   **Görmeniz gereken:** kırmızı bir hata ve içinde **503**. Burada doğru sonuç budur. 200, 404 ya da "bağlanılamadı" yazıyorsa durun.
5. Web ve Gateway sitelerinin de `127.0.0.1` adresli bir `http` bağlantısı olmalı; bakımda araç onları buradan yoklar.

### 1.4 Servislerin dosyaları

Her servis için:

1. `<ayarlar>\<servis>` klasörünü açın, çalışan sürümün `web.config` ve `appsettings.Production.json` dosyalarını oraya kopyalayın.
   Bundan sonra ayar değişikliği **iki yere** yapılır: çalışan klasöre ve buraya. Aynı değillerse plan `CONFIG_DRIFT` ile durur.
2. Ayardaki `persistentRoot`: içinde `Data\uploads` ve `logs` klasörleri olan kalıcı klasör. Araç bu iki klasörü yeni sürüme bağlar,
   içindekilere dokunmaz. Servisin havuzu buraya yazabilmeli:
   `icacls '<kalici>' /grant 'IIS AppPool\<havuz>:(OI)(CI)M'`
3. Her site kendi uygulama havuzunda olmalı.
4. Yüklenen dosyalar hâlâ çalışan sürümün klasöründeyse plan `PERSISTENT_DATA_ELSEWHERE` ile durur. O zaman **1.5**'i yapın.

### 1.5 Yüklenen dosyaları kalıcı klasöre geçirme (`PERSISTENT_DATA_ELSEWHERE`)

Site birkaç dakika kapalı kalır; kullanıcısız bir saat seçin. **Hiçbir dosya silinmez ve taşınmaz, kopyalanır.**
`<canli>` sitenin şu an çalıştığı klasör, `<kalici>` ayardaki `persistentRoot`.

1. **Boş yere bakın (site açıkken).** Dosyalar, siz eski klasörü silene kadar iki kez yer kaplar:
   `(Get-ChildItem '<canli>\Data\uploads' -Recurse -File -Force | Measure-Object Length -Sum).Sum / 1GB`
   `(Get-PSDrive ('<kalici>'.Substring(0, 1))).Free / 1GB`
   **Görmeniz gereken:** ikinci sayı (boş yer) birinciden (dosyaların boyutu) **en az 5 fazla**. Değilse **başlamayın**; önce yer açın.
2. **Siteyi durdurun:** IIS Yöneticisi → Uygulama Havuzları → servisin havuzu → Durdur. **Görmeniz gereken:** durum "Durduruldu".
3. **Kopyalayın:** `robocopy '<canli>\Data\uploads' '<kalici>\Data\uploads' /E /COPY:DAT /DCOPY:T /R:2 /W:2`
   Komuta `/MOVE` ya da `/MIR` **eklemeyin**. **Görmeniz gereken:** sondaki tabloda BAŞARISIZ (FAILED) sütunu 0.
4. **Karşılaştırın:**
   `'<canli>','<kalici>' | ForEach-Object { Get-ChildItem "$_\Data\uploads" -Recurse -File -Force | Measure-Object Length -Sum } | Select-Object Count, Sum`
   **Görmeniz gereken:** iki satırda **aynı** sayı (`Count`) ve **aynı** boyut (`Sum`). Kalıcı klasör önceden doluysa ikinci satır daha
   büyük olabilir; o zaman ve farkı açıklayamıyorsanız durun, havuzu yeniden başlatın: hiçbir şey değişmemiştir.
5. **Eskiyi yeniden adlandırın, silmeyin:** `Rename-Item '<canli>\Data\uploads' 'uploads-eski'`
6. **Bağlayın:** `New-Item -ItemType Junction -Path '<canli>\Data\uploads' -Value '<kalici>\Data\uploads'`
   **Görmeniz gereken:** `Get-ChildItem '<canli>\Data\uploads'` kalıcı klasördeki dosyaları gösterir.
7. **Siteyi açın:** havuzu başlatın. **Görmeniz gereken:** durum "Başlatıldı", site açılıyor.
8. **Deneyin:** ekranda eskiden yüklenmiş bir dosyayı açın, sonra küçük bir deneme dosyası yükleyin.
   **Görmeniz gereken:** eski dosya açılır, yeni dosya `<kalici>\Data\uploads` içinde belirir.

Dosya açılmıyorsa geri dönün: havuzu durdurun, `cmd /c rmdir "<canli>\Data\uploads"` (yalnız bağlantıyı kaldırır),
`Rename-Item '<canli>\Data\uploads-eski' 'uploads'`, havuzu başlatın. `uploads-eski` klasörünü en az bir başarılı yedekten ve
birkaç haftalık kullanımdan önce silmeyin.

### 1.6 Gizli değerler

Değer hiçbir dosyaya yazılmaz; ayarda yalnız adı durur:

`& '<arac>\Set-ReleaseSecret.ps1' -SettingsPath '<ayar>' -Name paket-belirteci`

**Görmeniz gereken:** değer sorulur (yazarken yıldız görünür), sonra `Kaydedildi: paket-belirteci`. Aynı komutla posta ve veri
tabanı parolaları da girilir. Paket belirteci: GitHub, yalnız bu depo, yalnız okuma, 90 gün.

### 1.7 Yayın görevi

Komutlar sırayla. Yayın hesabının parolasını Windows ayrı bir pencerede sorar; parola ekranda görünmez, komuta yazmayın:

```powershell
New-EventLog -LogName Application -Source DitenYayin   # görevin hataları ve gitmeyen bildirimler buraya yazılır
$is = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument '-NoProfile -ExecutionPolicy Bypass -File "<arac>\Invoke-ReleaseTask.ps1" -SettingsPath "<ayar>"'
$acilis = New-ScheduledTaskTrigger -AtStartup; $acilis.Delay = 'PT2M'   # veri tabanı ve IIS açılsın
$tekrar = New-ScheduledTaskTrigger -Once -At (Get-Date) -RepetitionInterval (New-TimeSpan -Minutes 5)
$kural = New-ScheduledTaskSettingsSet -MultipleInstances IgnoreNew -ExecutionTimeLimit (New-TimeSpan -Hours 12)
$kimlik = Get-Credential -UserName '<yayin-hesabi>' -Message 'Yayın hesabının parolası'
Register-ScheduledTask -TaskName 'DitenYayin' -Action $is -Trigger $acilis, $tekrar -Settings $kural -RunLevel Highest -User $kimlik.UserName -Password $kimlik.GetNetworkCredential().Password
Remove-Variable kimlik
$s = New-Object -ComObject Schedule.Service; $s.Connect(); $g = $s.GetFolder('\').GetTask('DitenYayin')
$sid = (Get-LocalGroup '<yayinci-grubu>').SID.Value
$g.SetSecurityDescriptor($g.GetSecurityDescriptor(4) + "(A;;GRGX;;;$sid)", 0)
```

Görev açılışta ve **beş dakikada bir** koşar: yarım kalmış yayın varsa toparlar, bekleyen istek varsa işler, yoksa hiçbir şey yapmaz.
Önceki koşu sürüyorsa yenisi başlamaz. Süre sınırı yedek aracınınkinden uzundur; kısaltmayın.

**Görmeniz gereken:** beş dakika sonra
`Get-ScheduledTaskInfo DitenYayin | Select-Object LastRunTime, LastTaskResult` → `LastTaskResult` **0**. Değilse nedeni:
`Get-EventLog -LogName Application -Source DitenYayin -Newest 5 | Format-List TimeGenerated, Message`

### 1.8 Kısayollar (yayıncı grubundaki kişinin masaüstünde)

Sağ tık → Yeni → Kısayol. Hedef (tek satır):

`powershell.exe -NoProfile -NoExit -ExecutionPolicy Bypass -File "<arac>\Invoke-Release.ps1" -SettingsPath "<ayar>"`

Aynı biçimde `Undo-Release.ps1` ve `Clear-ReleaseHold.ps1` için de birer kısayol yapın. "Yönetici olarak çalıştır" **işaretli olmasın**.

### 1.9 Yedek anahtarı (sunucuda değil, güvenli bilgisayarda)

```powershell
$k = New-SelfSignedCertificate -Subject 'CN=Diten yedek' -KeyAlgorithm RSA -KeyLength 3072 -KeyExportPolicy Exportable -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddYears(5)
Export-Certificate -Cert $k -FilePath yedek.cer
Export-PfxCertificate -Cert $k -FilePath yedek-ozel.pfx -Password (Read-Host 'Parola' -AsSecureString)
```

**Görmeniz gereken:** iki dosya. `yedek.cer` sunucuya gider (`backupCertificate`). `yedek-ozel.pfx` ve parolası **sunucuya hiç
gitmez**; kaybolursa sunucu dışındaki yedekler açılamaz, iki ayrı yerde saklayın.

### 1.10 İlk deneme: zararsız istek

Araçla henüz hiç yayın yapılmamışken **geri alma** isteği gönderin. Dönülecek sürüm olmadığı için araç yalnız "olmaz" der; site
kapanmaz, hiçbir şey değişmez. Ama kısayolun, grubun, izinlerin ve görevin birlikte çalıştığını gösterir.

1. **Olağan** pencerede: `& '<arac>\Undo-Release.ps1' -SettingsPath '<ayar>'` → `EVET` yazın.
2. **Görmeniz gereken** (bir dakika içinde):

```text
Dönülecek önceki sürüm yok.
SONUÇ: UNDO_NOT_POSSIBLE
```

Başka bir kod ya da bir dakikadan uzun sessizlik varsa Ctrl+C ile çıkın ve **yayına geçmeyin**. `NOT_OPERATOR`: pencere yönetici ya da
kişi grupta değil. `İSTEK GÖNDERİLEMEDİ`: 1.1'deki izinler. Yanıt yok: görev çalışmıyor, 1.7'nin son komutuna bakın.
Araçla bir kez yayın yapıldıktan sonra bu denemeyi **yapmayın**: o zaman gerçekten geri alır.

---

## 2. Yedek ve geri yükleme denemesi

Gerçek çalışan verisi olan ortamda önce: yerel yedeğin durduğu diskin şifreli olduğunu ve klasörü kimlerin okuyabildiğini
denetleyin, sonucu ayardaki `backupProtection` alanına yazın. `employeeData` açık ve bu alan boşsa plan çıkmaz.

1. Yedek (yönetici penceresi): `& '<arac>\Backup-Release.ps1' -SettingsPath '<ayar>'`
   Veri tabanı tek sunucuysa (oplog yoksa) `-StopServices` ekleyin; **site yedek bitene kadar kapanır** ve araç önce `EVET` ister.
   İlk yedek bütün belgeleri kopyalar, en uzun süren ve en çok yer isteyen odur. Sonrakiler yalnız yeni ve değişen belgeleri alır.
   **Görmeniz gereken:** sunucu başına koleksiyon sayısı ve boyut, sonra `Yedek alındı ve sonuna kadar okundu: <yedek adı>`.
2. Şifreli kopya (yönetici penceresi): `& '<arac>\Protect-Backup.ps1' -SettingsPath '<ayar>'`
   **Görmeniz gereken:** `Şifreli kopya hazır: ...\sunucu-disi`. Bu klasörü güvenli yere kopyalayın.
3. Güvenli yerde: `.\Confirm-BackupCopy.ps1 -Folder <kopya>` → oluşan `alindi.json` dosyasını sunucudaki **aynı adlı** yedek klasörüne koyun.
   Alındısı olmayan yedek sunucudan hiçbir zaman silinmez.
4. Deneme, anahtarın durduğu bilgisayarda, henüz var olmayan bir çalışma klasörünün tam yoluyla:
   `.\Test-Restore.ps1 -Folder <kopya> -KeyFile yedek-ozel.pfx -Mongod <mongod.exe> -Mongorestore <mongorestore.exe> -WorkFolder <yeni-klasor>`
   Araç kendi boş veri tabanını açar, yükler, sayar ve yüklenen veriyi siler. Süreyi özel kayda yazın.
   **Hata yazarsa** yedeğe güvenmeyin ve yayına geçmeyin.

Değişen belgenin önceki hâli `<yedekler>\eski` altında durur. Ondan daha eski yedek kalmadığında, yani hiçbir geri yükleme için
gerekmediğinde, araç onu başarılı bir yayından sonra kendisi siler. Siz silmeyin.

---

## 3. Yayın

1. Paket (yönetici penceresi): `& '<arac>\Get-ReleasePackage.ps1' -SettingsPath '<ayar>'`
   **Görmeniz gereken:** `Paket hazır: ...`. Paketi GitHub her gün kendiliğinden üretir; siz yalnız indirirsiniz.
2. Plan (yönetici penceresi): `& '<arac>\New-ReleasePlan.ps1' -SettingsPath '<ayar>' -Service <servis>` — canlıda hiçbir şeyi değiştirmez.
   **Görmeniz gereken:** `Yayın planı: ...` ile başlayan liste ve sonda `Plan dosyası: ...`. `PLAN ÇIKMADI` yazarsa altındaki
   `[KOD]` satırlarının **hepsini** giderip yeniden deneyin.
   Planı baştan sona okuyun. Beklemediğiniz bir servis, `UYARI` ya da `unsafe` varsa durup sorun.
3. Planda ilk aşamada elle adım varsa yapın, sonra bildirin (olağan pencere):
   `& '<arac>\Confirm-ReleaseStep.ps1' -SettingsPath '<ayar>' -Key <planda yazan kod>` → **görmeniz gereken:** `Kaydedildi: ...`
4. Başlatma (olağan pencere ya da kısayol), saat aralığında: `& '<arac>\Invoke-Release.ps1' -SettingsPath '<ayar>'`
   Planı yeniden gösterir, `EVET` ister, sonucu bekler. Pencereyi kapatsanız da yayın sürer; sonuç postayla gelir.
   **Görmeniz gereken:** `Succeeded: Yayın bitti.` · `RolledBack`: araç eski sürüme döndü, site açık; nedeni okuyun, düzelmeden yeniden
   yayınlamayın · `Idle` ve bir kod: yeni sürüme geçilmedi, çalışan sürüm değişmedi. Yedek servisler durdurularak alınıyorsa ve
   yedekte bir sorun çıktıysa site kısa süre kapanmış, sonra eski sürümle açılmıştır · `NeedsOperator`: bölüm 4.
5. Siteyi kendiniz açıp bakın. Bildirimdeki "Kontrol edin" satırlarını yapıp aynı kodla bildirin.

Araç siteyi kapatmadan hemen önce saate yeniden bakar: hazırlık ya da yedek uzun sürdüyse site hiç kapanmaz, `OUTSIDE_WINDOW` yazar.
Aşama arasında elle adım varsa yayın bakımda bekler ve posta gelir; **10 dakika** içinde bildirilmezse geri döner.
Tatilde ya da kapatmak istediğinizde `<durum>\DURDUR` adlı boş dosya koyun: plan çıkmaz, yayın başlamaz; süren yayın bitirilir.

### Geri alma

`& '<arac>\Undo-Release.ps1' -SettingsPath '<ayar>'` (olağan pencere) son yayını bir önceki **koda** döndürür; veri tabanına dokunmaz.
Son yayın `unsafe` ise reddeder. **Görmeniz gereken:** `RolledBack: ...`.

**Yayından sonra ayar değiştirdiyseniz dikkat.** Geri alma eski sürümün klasörünü olduğu gibi açar; o klasördeki `web.config` ve
`appsettings.Production.json` **o sürüm yayınlanırkenki** hâldedir. Sonradan değişen parola, adres ya da anahtar orada eskidir ve
servis açılmayabilir; araç bunu denetlemez, yalnız sağlık yoklamasında görür. Bu yüzden:

1. Geri almadan **önce** `<ayarlar>\<servis>` içindeki iki dosyayı **bir önceki** sürümün klasörüne kopyalayın (değişikliğin eski
   kodla da geçerli olduğundan emin olun; yalnız yeni sürümün istediği ayarı eklemeyin). O klasör:
   - servisin araçla yapılan **ilk** yayınından sonra: sitenin araçtan önce çalıştığı **eski klasörü**. `<surumler>` altında değildir.
   - **sonraki** yayınlarda: `<surumler>\<servis>` altındaki bir önceki sürümün klasörü.
2. Sonra geri alın.
3. Kopyalamadan geri aldıysanız ve servis açıldıysa, sonraki plan `CONFIG_DRIFT` der: iki yeri eşitleyin.

---

## 4. Müdahale (`NeedsOperator`)

Bildirim "müdahale gerekiyor" diyorsa dış giriş kapalıdır, ziyaretçiler bakım sayfasını görür; araç kendiliğinden bir şey yapmaz.
Sunucu yeniden açılırsa bildirim bir kez yinelenir.

1. Bildirimdeki nedeni ve sitelerin sürümlerini okuyun. Ayrıntı: `<durum>\yayin-gunlugu.jsonl`, servislerin `logs` klasörü.
2. Olağan pencerede `& '<arac>\Clear-ReleaseHold.ps1' -SettingsPath '<ayar>'`: aracın durdurup açamadığı havuzları açar, bütün siteleri
   yoklar ve listeler. **Görmeniz gereken:** her servis için bir satır.
   - Hepsi `sağlıklı` ise onayınızı ister; `EVET` derseniz dış giriş açılır: `Idle: Dış giriş açıldı.`
   - `SAĞLIKSIZ` ya da `havuzu açılamadı` varsa açmaz. Nedeni giderin (ayar, eksik yetki, veri tabanı) ve yeniden çalıştırın.
   - `araç kapatmadı, dokunulmadı`: o havuzu bir kişi kapatmış; açık olması gerekiyorsa IIS Yöneticisi'nden siz açın.
3. Servis yeni kod istiyorsa onarım (olağan pencere):
   `& '<arac>\New-ReleasePlan.ps1' -SettingsPath '<ayar>' -Service <servis> -Repair`, sonra `Invoke-Release.ps1`.
   Onarım bitince dış giriş **hâlâ kapalıdır**; 2. adıma dönün.
4. Veri tabanını yedekten geri yükleme kararı yalnız kişinindir; araç bunu hiçbir zaman yapmaz.

Bozuk olduğu bilinen servis ayarda `knownDown: true` ile işaretlenir; yayınlar onu atlar ve bildirimde adını yazar.

---

## 5. Kodlar

Kodun yanındaki ileti hangi servis, klasör ya da ayar olduğunu yazar. "Kurulum eksiği" kodlarında site etkilenmez.

### Yayın ve istek

| Kod | Anlamı | Yapılacak |
|---|---|---|
| `PLAN_REQUIRED` | plan yok | önce plan çıkarın |
| `PLAN_STALE` | plan eskidi, kullanıldı ya da bir şey değişti | yeniden plan çıkarın |
| `OUTSIDE_WINDOW` | saat aralığının dışında ya da bitişe az kaldı | aralık açılınca yeniden deneyin |
| `STOP_FILE_PRESENT` | `<durum>\DURDUR` dosyası var | yayın serbestse dosyayı kaldırın |
| `MANUAL_STEP_PENDING` | bildirilmemiş elle adım var | yapın, `Confirm-ReleaseStep` ile bildirin |
| `MANUAL_STEP_TIMEOUT` | elle adım 10 dakikada bildirilmedi | adımı hazırlayıp yeniden yayınlayın |
| `STEP_NOT_EXPECTED` | kod yanlış ya da adım şu an beklenmiyor | kodu plandan yeniden okuyun |
| `RELEASE_ALREADY_RUNNING` | başka bir komut sürüyor | bitmesini bekleyin |
| `RESUME_REQUIRED` | önceki yayın yarıda kalmış | beş dakika bekleyin, görev toparlar; toparlamazsa yönetici penceresinde `Resume-Release.ps1` |
| `NEEDS_OPERATOR` | müdahale bekleniyor | bölüm 4 |
| `NOT_ON_HOLD` | müdahale bekleyen bir durum yok | bir şey yapmayın |
| `SECOND_CONFIRMATION_REQUIRED` | saat aralığı dışında site kapanacak | yazan kesintiyi göze alıyorsanız `EVET` |
| `NOT_OPERATOR` | yönetici penceresi ya da grupta olmayan kişi | olağan pencere; 1.1'deki grup |
| `REQUEST_EXPIRED` | istek 10 dakikada işlenmedi | görevi denetleyin (1.7), yeniden gönderin |
| `REQUEST_INVALID` | istek okunamadı | komutu kılavuzdaki gibi yeniden yazın |
| `TASK_NOT_STARTED` | görev başlatılamadı | 1.7'deki görev izinleri |
| `NO_ANSWER` | görev yanıt vermedi | olay günlüğü (1.7) ve gelen postalar |
| `UNDO_NOT_POSSIBLE` | dönülecek sürüm yok | bir şey yapmayın |
| `UNDO_UNSAFE` | son yayın geri alınamaz | sorun varsa düzelten yeni sürüm yayınlayın |

### Yayın sırasında (araç kendisi toparlar, bildirimi okuyun)

| Kod | Anlamı | Yapılacak |
|---|---|---|
| `BACKUP_FAILED` | yedek alınamadı; geçiş yapılmadı | iletideki nedeni giderin |
| `OUTAGE_LIMIT` | kesinti süresi doluyordu | servisi daha küçük grupla ya da daha hızlı yedekle yayınlayın |
| `SERVICE_UNHEALTHY` | servis doğru yanıt vermiyor | servisin `logs` klasörüne bakın |
| `SERVICE_NOT_REOPENED` | yedekten sonra bir servis açılmadı | bölüm 4 |
| `PROCESS_STILL_RUNNING` | eski süreç kapanmadı | bölüm 4; süreci neyin tuttuğuna bakın |
| `NEW_VERSION_NOT_RUNNING` | servis yeni klasörden çalışmıyor | sitenin yolunu ve havuzunu denetleyin |
| `POOL_START_FAILED` | havuz açılmadı | IIS Yöneticisi'nde havuzun hatasına bakın |
| `BINDING_NOT_RESTORED` | dış bağlantı eski hâline dönmedi | bölüm 4; bağlantıyı IIS'te denetleyin |

### Kurulum eksiği (plan çıkmaz, site etkilenmez)

| Kod | Anlamı | Yapılacak |
|---|---|---|
| `SETTINGS_INVALID` | ayar dosyası eksik ya da yanlış | iletide adı yazan alanı düzeltin |
| `FOLDER_OPEN` | klasör bütün kullanıcılara açık | 1.1'deki o klasörün satırını çalıştırın. İletide `<ayarlar>` ya da `<durum>` içindeki bir klasör yazıyorsa önce `icacls '<o klasör>' /reset`, sonra 1.1'de satırı varsa o satır |
| `FOLDER_MISSING` | aracın klasörü yok | açın, 1.1'deki izni verin |
| `SECRETS_FOLDER_OPEN`, `SECRETS_FOLDER_MISSING` | gizli değer klasörü açık ya da yok | 1.1'deki `<gizli>` satırı |
| `SECRET_EMPTY`, `SECRET_NAME_INVALID` | değer boş ya da ad yanlış | 1.6'yı yeniden yapın |
| `TOOL_NOT_VERIFIED` | aracın dosyaları kayıtlı özetle tutmuyor ya da yayın hesabı araca yazabiliyor | aracı 1.2'deki gibi yeniden kurun |
| `CONFIG_DRIFT` | çalışan ayar ile ayar klasöründeki farklı | hangisi doğruysa ötekine kopyalayın |
| `CONFIG_MISSING`, `CONFIG_INVALID` | ayar klasöründe dosya yok ya da okunamıyor | 1.4 |
| `SETTING_MISSING` | yeni sürümün istediği ayar sunucuda yok | iletideki ayarı iki yere de ekleyin |
| `PERSISTENT_DATA_ELSEWHERE` | yüklenen dosyalar hâlâ sürümün klasöründe | 1.5'i adım adım yapın; **dosya taşımayın, silmeyin** |
| `PERSISTENT_FOLDER_MISSING` | bir servisin yüklenen dosya klasörü ya da belge kökü yok | iletideki klasörü açın ya da ayarı düzeltin |
| `DOCUMENT_ROOT_NOT_SET`, `DOCUMENT_ROOT_TEMPORARY`, `DOCUMENT_ROOT_NOT_BACKED_UP` | belge kökü yazılı değil, geçici klasörde ya da yedek ayarında başka | servisin ayarı ile `documentRoots` aynı kalıcı klasörü göstersin |
| `DISK_SPACE_LOW` | yer yetmiyor; araç yer açmak için dosya silmez | aracın dışındaki gereksiz dosyaları kişi siler. **Yedek, sürüm, paket ve kalıcı klasörlere dokunmayın**; yer çıkmıyorsa disk büyütülür |
| `BACKUP_TARGET_NOT_WRITABLE` | yedek klasörüne yazılamıyor | 1.1'deki `<yedekler>` satırı |
| `BACKUP_PROTECTION_NOT_CONFIRMED` | yedeğin korunması doğrulanmamış | bölüm 2'nin başı |
| `MONGO_UNREACHABLE`, `DATABASE_MISSING`, `DATABASE_SIZE_UNKNOWN` | veri tabanına ulaşılamadı, adı yanlış ya da boyutu ölçülemedi | adres, parola (1.6) ve yedek kullanıcısının yetkisi |
| `SITE_NOT_FOUND`, `IIS_NOT_AVAILABLE` | site ya da IIS bulunamadı | ayardaki site adı; komut sunucuda mı koşuyor |
| `POOL_SHARED` | iki site aynı havuzda | her siteye kendi havuzunu verin |
| `LIVE_ASSEMBLY_NOT_FOUND` | sitenin klasöründe servisin dosyası yok | sitenin yolunu denetleyin |
| `INTERNAL_BINDING_MISSING`, `MAINTENANCE_SITE_MISSING` | iç bağlantı ya da bakım sitesi yok | 1.3 |
| `CERTIFICATE_EXPIRED`, `CERTIFICATE_UNREADABLE` | dış sertifika bitmiş ya da okunamıyor | sertifikayı yenileyin |
| `RUNTIME_MISSING` | .NET çalışma zamanı kurulu değil | iletideki sürümü kurun |

### Paket, not, yedek kopyası

| Kod | Anlamı | Yapılacak |
|---|---|---|
| `PACKAGE_SOURCE_UNAVAILABLE` | GitHub'a ulaşılamadı ya da belirteç geçersiz | belirteci yenileyin (1.6) ya da sonra deneyin |
| `PACKAGE_SIGNATURE_INVALID`, `PACKAGE_NOT_VERIFIED`, `PACKAGE_INVALID` | paket güvenilir değil ya da bozuk | kullanmayın; yeniden indirin, sürerse durun ve haber verin |
| `PACKAGE_OLDER` | paket, çalışan sürümden eski | yeni paketi indirin; eskiye dönüş `Undo-Release.ps1` iledir |
| `NO_GREEN_COMMIT` | bütün denetimleri yeşil sürüm yok | geliştiriciye haber verin |
| `NOTHING_TO_RELEASE`, `DUPLICATE_SERVICE` | servis seçimi boş, kapsam dışı ya da çift | servis adını düzeltin |
| `PREREQUISITE_NOT_LIVE` | önce başka servisin yeni sürümü gerekir | iletideki servisi önce yayınlayın |
| `INTERIM_STATE_NOT_OK` | servisler birlikte geçmeli | iletideki servisleri de seçin |
| `STAGE_CONFLICT`, `GIT_FAILED` | yayın notları çelişiyor ya da okunamıyor | geliştiriciye haber verin |
| `BACKUP_NOT_FOUND`, `BACKUP_KEY_INVALID` | yedek ya da sertifika yok | yedek adını, `backupCertificate` dosyasını denetleyin |
| `COPY_DAMAGED` | kopya bozuk | klasörü yeniden kopyalayın |
| `RESTORE_FOLDER_INVALID`, `RESTORE_TARGET_NOT_EMPTY`, `RESTORE_TARGET_IS_LIVE` | geri yükleme denemesinin hedefi uygun değil | yeni, boş bir klasör verin; denemeyi sunucuda yapmayın |
| `RESTORE_FAILED`, `RESTORE_COUNT_MISMATCH` | yedek tam geri gelmedi | yedeğe güvenmeyin; yeni yedek alıp yeniden deneyin |
