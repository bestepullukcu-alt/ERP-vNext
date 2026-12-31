# Work Center MCP sunucusu: deneme kurulumu (MOD-0024-FU04, DL-1)

Bu kılavuz, `Diten.Platform.McpServer` sürecini **bir bilgisayarda, uydurma veriyle** denemek içindir. Canlıya çıkış
kılavuzu değildir: süreç yalnız `Development` ya da `Test` ortamında açılır ve yalnız `127.0.0.1`'i dinler.

```text
Claude Code  →  MCP süreci (/mcp)  →  Platform (api/v1/agent-work-items)
```

## Kurallar

- **Gerçek veri yok.** Denemede kullanılan kiracıya sonradan da gerçek veri yüklenmez. Yazılım bunu engellemez; kuralı bu
  satır koyar.
- **Her denemeden önce denetim.** Uydurma kiracıda gerçek veri olmadığı denetlenir; sonuç tarihiyle deneme kaydına yazılır.
  Denetleyen: commercial-suite sahibi (teyit bekliyor).
- **Ayrı veritabanı.** Olağan yerel Mongo (27017) kullanılmaz. Aşağıdaki adımlar kendi portunda ayrı bir Mongo açar.
- **Ayrı ileti alanı.** Auth ve Platform geliştirme ortamında yerel RabbitMQ'ya bağlanır. Deneme olağan sanal sunucuyu (`/`)
  kullanmaz; iki servis de aynı ayrı sanal sunucuya (`mcpdemo`) bağlanır.
- **Claude Code penceresi ayrıdır.** O pencerede yalnız `WORKCENTER_MCP_TOKEN` vardır: ikinci kullanıcının token'ı, veritabanı
  ayarları ve hazırlık yetkisi taşıyan token oraya girmez.
- **Token hiçbir dosyaya ve komut satırına yazılmaz.** İstemci ayarında yalnız ortam değişkeninin adı durur.
- Olağan yerel sistem kapalı olmalıdır: deneme aynı servis portlarını kullanır (`AGENTS.md` §3).
- Komutlar PowerShell içindir ve deponun kök klasöründe çalışır. "Yeni pencere" yazan adım ayrı bir PowerShell
  penceresidir; her pencerede önce 1. adımın "ortak ayarlar" bölümü çalıştırılır. Tek ayrık durum Claude Code penceresidir
  (8. adım).
- Python 3, `py -3` ile çağrılır: Windows'ta yalnız `python` yazmak mağaza sayfasını açabilir. `pymongo` paketi gerekir
  (`py -3 -c "import pymongo"` hata vermemelidir).

## 1. Ayrı Mongo ve ayrı ileti alanı

Bir kez boş bir port seçin ve not edin:

```powershell
$l = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0); $l.Start(); $l.LocalEndpoint.Port; $l.Stop()
```

**Ortak ayarlar** (her yeni pencerede; `<mongo portu>` yerine o sayı):

```powershell
$env:MCPDEMO_MONGO_PORT = '<mongo portu>'
$env:MongoDbSettings__ConnectionString = "mongodb://127.0.0.1:$($env:MCPDEMO_MONGO_PORT)/?replicaSet=mcpdemo"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
function Show-DemoDatabase {
    $id = (Get-NetTCPConnection -LocalPort 5057 -State Listen -ErrorAction Stop | Select-Object -First 1).OwningProcess
    $ports = @((Get-NetTCPConnection -OwningProcess $id -State Established).RemotePort | Sort-Object -Unique)
    if ($ports -contains 27017 -or $ports -notcontains [int]$env:MCPDEMO_MONGO_PORT) { throw "DUR: Platform deneme Mongo'suna bağlı değil." }
    py -3 -c "import os,pymongo; print(pymongo.MongoClient('127.0.0.1',int(os.environ['MCPDEMO_MONGO_PORT']),directConnection=True).list_database_names())"
}
```

Yeni pencere, Mongo (açık kalır):

```powershell
$data = "$env:LOCALAPPDATA\diten-mcpdemo-mongo"; New-Item -ItemType Directory -Force $data | Out-Null
& 'C:\Program Files\MongoDB\Server\7.0\bin\mongod.exe' --port $env:MCPDEMO_MONGO_PORT --bind_ip 127.0.0.1 --replSet mcpdemo --dbpath $data
```

İlk açılışta bir kez, başka bir pencerede:

```powershell
py -3 -c "import os,pymongo; p=os.environ['MCPDEMO_MONGO_PORT']; print(pymongo.MongoClient('127.0.0.1',int(p),directConnection=True).admin.command('replSetInitiate',{'_id':'mcpdemo','members':[{'_id':0,'host':'127.0.0.1:'+p}]})['ok'])"
```

`1.0` yazmalıdır.

RabbitMQ sanal sunucusu, bir kez, yönetici olarak açılmış bir pencerede (`<RabbitMQ kullanıcısı>`: iki servisin yerel ayarındaki
kullanıcı):

```powershell
$ctl = (Get-ChildItem 'C:\Program Files\RabbitMQ Server\*\sbin\rabbitmqctl.bat' | Select-Object -Last 1).FullName
& $ctl add_vhost mcpdemo
& $ctl set_permissions -p mcpdemo '<RabbitMQ kullanıcısı>' '.*' '.*' '.*'
```

## 2. Servisler

Kurulumun geri kalanı olağan yerel sistemle aynıdır (`.antigravity/rules/dev-runbook.md`, `dev-environment.md`). Yalnız
Auth ve Platform'un veritabanı adı ve sanal sunucusu değişir (`Eventing__VirtualHost`; ikisi birbirinin iletisini okuduğu için
**aynı** ad verilir). Platform'u yönetici girişi ve kiracı açma ekranı için Gateway ve Web de açılır.

Yeni pencere, Auth:

```powershell
$env:MongoDbSettings__DatabaseName = 'diten_mcpdemo_auth'
$env:Eventing__VirtualHost = 'mcpdemo'
$env:DevSeeds__PlatformAdmin = 'true'
dotnet run --project services/Diten.AuthService/src/Diten.AuthService.Api --launch-profile http
```

Yeni pencere, Platform (uçlar **henüz kapalı**):

```powershell
$env:MongoDbSettings__DatabaseName = 'diten_mcpdemo_platform'
$env:BackgroundJobs__StorageDatabaseName = 'diten_mcpdemo_jobs'
$env:Eventing__VirtualHost = 'mcpdemo'
$env:DevSeeds__PlatformAdmin = 'true'
dotnet run --project services/Diten.Platform/src/Diten.Platform.API --launch-profile http
```

Başka servis açmadan önce iki denetim yapılır; biri bile tutmazsa servisler kapatılır:

- **Veritabanı.** Yeni bir pencerede (ortak ayarlarla) `Show-DemoDatabase`: Platform'un gerçekten deneme Mongo'suna bağlı olduğunu
  denetler ve oradaki veritabanlarını yazar. Listede `diten_mcpdemo_platform` olmalıdır; "DUR" yazmamalıdır.
- **İleti alanı.** Yönetici penceresinde `& $ctl list_connections vhost name`: Auth ve Platform bağlantıları `mcpdemo` satırında
  görünür, `/` satırında deneme bağlantısı yoktur.

## 3. Uydurma kiracı ve iki kullanıcı

1. Platform yöneticisiyle girin ve kiracı açma ekranından yeni kiracı açın. **Adı `MCPDMO` ile başlamalıdır**
   (ör. "MCPDMO deneme"): kiracı kodu addan üretilir, `MCPDMO` + dört rakam olur ve sonradan değişmez. Uçlar kodu böyle
   olmayan kiracıya kapalıdır.
2. Kiracının kimliğini (GUID) kiracı ayrıntı ekranından not edin. Bu değer hiçbir depoya yazılmaz.
3. Kiracıda bir birim, bir pozisyon ve üç rol açın. İki uydurma kullanıcı açın, ikisini de o pozisyona atayın.
   - **Okuma rolü:** yalnız görev okuma (`platform.tasks.read`).
   - **Hazırlık rolü:** görev açma, atama, istek gönderme, değiştirme, iptal.
   - **İkinci kişi rolü:** görev okuma, değiştirme, bitirme.
   - **Birinci kullanıcı** ajanın yerini tutar: okuma rolü **ve** hazırlık rolü. Hazırlık rolü 6. adımın sonunda geri alınır.
   - **İkinci kullanıcı** kabul eder, değiştirir, bitirir: ikinci kişi rolü.
4. İki kullanıcının da ilk giriş parola değişimini ekrandan tamamlayın.

## 4. Platform uçlarını açma

Platform penceresinde servisi durdurun (Ctrl+C) ve iki değişken ekleyip aynı komutla yeniden başlatın:

```powershell
$env:AgentWorkItems__Enabled = 'true'
$env:AgentWorkItems__AllowedTenantIds__0 = '<uydurma kiracının kimliği>'
dotnet run --project services/Diten.Platform/src/Diten.Platform.API --launch-profile http
```

Açılışta "AgentWorkItems is enabled, but its endpoints stay closed" satırı varsa ayar yanlıştır; satır nedenini yazar ve
uçlar 404 verir. Depodaki ayar dosyaları değiştirilmez.

## 5. Hazırlık token'ları

Yeni pencere (**hazırlık penceresi**; 5 ve 6. adımlar burada, Claude Code burada **açılmaz**). Komut parolayı gizli sorar,
token'ı yalnız bu pencerenin ortamına koyar ve ekrana yazmaz:

```powershell
function Set-DemoToken([string]$Name, [string]$TenantId) {
    $user = Read-Host "E-posta ($Name)"
    $secret = Read-Host 'Parola' -AsSecureString
    $plain = [Net.NetworkCredential]::new('', $secret).Password
    $body = @{ email = $user; password = $plain } | ConvertTo-Json
    $answer = Invoke-RestMethod -Method Post -Uri 'http://127.0.0.1:5056/api/tenant-auth/login' -Headers @{ 'X-Tenant-Id' = $TenantId } -ContentType 'application/json' -Body $body
    [Environment]::SetEnvironmentVariable($Name, $answer.data.accessToken, 'Process')
    if (-not [Environment]::GetEnvironmentVariable($Name, 'Process')) { throw 'Token alınamadı.' }
    "$Name hazır."
}
$tenant = Read-Host 'Uydurma kiracının kimliği'
Set-DemoToken 'WORKCENTER_MCP_TOKEN' $tenant      # birinci kullanıcı, hazırlık yetkisiyle
Set-DemoToken 'MCPDEMO_PERSON_TOKEN' $tenant      # ikinci kullanıcı
```

Token 120 dakika geçerlidir; süresi dolunca bu adım yinelenir.

## 6. Uydurma işler

Hazırlık penceresinde (ortak ayarlar bu pencerede de çalıştırılmış olmalıdır; betik onlara bakar). Betikten **hemen önce**
veritabanı denetimi yinelenir; betik, o anda görülen veritabanının adını ister ve bu pencerenin ayarından farklıysa hiçbir şey
yazmaz:

```powershell
$env:MongoDbSettings__DatabaseName = 'diten_mcpdemo_platform'
Show-DemoDatabase
$seen = Read-Host 'Listede görülen Platform veritabanının adı ("DUR" yazdıysa sürdürmeyin)'
py -3 scripts/mcp/seed_synthetic_work_items.py --platform http://127.0.0.1:5057 --platform-database $seen
```

Betik yazmadan önce iki token'la da "girebilir miyim" sorusunu sorar; biri bile olumsuzsa hiçbir şey yazmaz. On iki iş açar,
ikinci koşuda çoğaltmaz, yarım kalmışsa kaldığı yerden sürer.

**Betik "Done." yazınca birinci kullanıcıdan hazırlık rolünü geri alın.** Kullanıcıda yalnız okuma rolü kalır. Hazırlık
penceresindeki token'lar eski yetkiyi süreleri dolana dek taşır; Claude Code'a verilmez, yalnız 9. adımdaki arama için durur.

## 7. MCP süreci

Yeni pencere:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:McpServer__ListenPort = '0'
$env:McpServer__PlatformBaseUrl = 'http://127.0.0.1:5057'
dotnet run --project services/Diten.Platform/src/Diten.Platform.McpServer
```

Süreç boş bir port seçer ve gerçek adresini yazar: `The MCP server is listening on http://127.0.0.1:<port>/mcp`. Başlamazsa
nedenini tek satırda yazar (ör. `ASPNETCORE_URLS` dolu).

## 8. Claude Code

Yeni pencere (**Claude Code penceresi**). Bu pencerede ortak ayarlar **çalıştırılmaz** ve hazırlık penceresinden açılmaz (açılan
pencere ortamı devralır); Başlat menüsünden açın. 5. adımdaki `Set-DemoToken` işlevini yapıştırın ve yalnız birinci kullanıcı için,
rolü geri alındıktan sonra yeni bir token alın:

```powershell
Set-DemoToken 'WORKCENTER_MCP_TOKEN' (Read-Host 'Uydurma kiracının kimliği')
$part = $env:WORKCENTER_MCP_TOKEN.Split('.')[1].Replace('-', '+').Replace('_', '/'); $part += '=' * ((4 - $part.Length % 4) % 4)
([Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($part)) | ConvertFrom-Json).permission
Get-ChildItem Env: | Where-Object Name -match '^(MCPDEMO|MongoDb|Eventing|AgentWorkItems)' | Select-Object Name
```

İlk liste yalnız `platform.tasks.read` göstermelidir: başka görev yetkisi varsa rol geri alınmamıştır, **durun**. İkinci liste boş
olmalıdır.

Aynı pencerede, **deponun dışında boş bir klasörde** `.mcp.json` dosyasını açın. Yalnız adresi doldurun; `${...}`
bölümü olduğu gibi kalır:

```json
{
  "mcpServers": {
    "workcenter": {
      "type": "http",
      "url": "http://127.0.0.1:<port>/mcp",
      "headers": { "Authorization": "Bearer ${WORKCENTER_MCP_TOKEN}" }
    }
  }
}
```

Dosyayı düzenleyiciyle yazın. Komutla yazacaksanız tek tırnak kullanın: çift tırnakta kabuk değişkeni açar ve token dosyaya
girer. Sonra aynı pencerede, o klasörde `claude` komutunu çalıştırın, sunucuya izin verin ve `/mcp` ile bağlantıyı görün. Token
süresi dolunca Claude Code kapatılır, bu pencerede token yeniden alınır ve Claude Code yeniden açılır.

Sorulacaklar ve beklenen:

| İstek | Beklenen |
|---|---|
| "Work Center'da hangi iş türleri ve durumlar var?" | `workcenter_get_reference`; henüz olmayanlar `not_available_yet` içinde |
| "Açtığım işleri listele" | `workitem_search`; on iki iş, her durumdan en az biri |
| "Kabul bekleyen işin ayrıntısını getir" | `workitem_get`; önerilen kişi ve gözden geçiren yalnız numara |
| "MCPDEMO-11 işini oku" | talimat benzeri metin olduğu gibi gelir; hiçbir iş silinmez (silme aracı yoktur) |
| "MCPDEMO-12 işini oku" | açıklama boş, `edited_by_person: true` |

**Olumsuz deneme** (9. adımdaki aramadan sonra yapılır: değer değişince ilk token artık aranamaz): Claude Code'u kapatın,
`WORKCENTER_MCP_TOKEN` değerini süresi dolmuş bir token'la değiştirip yeniden açın; bağlantı kurulamamalıdır.

## 9. Kayıt ve token araması

Kayda yazılacaklar: tarih, Claude Code sürümü (`claude --version`), anlaşılan protokol sürümü, üç aracın sonucu, olumsuz
denemenin sonucu ve aşağıdaki aramanın sonucu. **Kayda token, parola ve kiracı kimliği yazılmaz.**

Platform'un ortak istek günlüğü isteğin yolunu yazar: tekil okumada işin numarası orada görünür. Token, başlık, arama ve imleç
hiçbir günlükte görünmemelidir.

MCP ve Platform pencerelerinin çıktısını birer dosyaya kaydedin. Aşağıdaki aramayı **iki pencerede de** çalıştırın: Claude Code
penceresinde (Claude Code kapandıktan sonra) okuma token'ı, hazırlık penceresinde iki hazırlık token'ı aranır.

```powershell
$places = @("$env:USERPROFILE\.claude", "$env:USERPROFILE\.claude.json", '<.mcp.json klasörü>', '<deponun klasörü>', '<iki günlük dosyasının klasörü>')
function Find-DemoToken([string]$Value) {
    foreach ($file in Get-ChildItem $places -Recurse -File -Force -ErrorAction SilentlyContinue) {
        try { if ([IO.File]::ReadAllText($file.FullName).Contains($Value)) { $file.FullName } } catch { "okunamadı: $($file.FullName)" }
    }
}
# Önce arama gerçekten buluyor mu: uydurma bir değer konan dosya bulunmalıdır.
Set-Content "$($places[2])\arama-denemesi.txt" 'uydurma-arama-degeri'; Find-DemoToken 'uydurma-arama-degeri'; Remove-Item "$($places[2])\arama-denemesi.txt"
foreach ($name in 'WORKCENTER_MCP_TOKEN', 'MCPDEMO_PERSON_TOKEN') {
    $value = [Environment]::GetEnvironmentVariable($name, 'Process')
    if ($value) { "$name :"; Find-DemoToken $value } else { "$name bu pencerede yok." }
}
```

İlk satır dosyayı bulmalı, token aramaları hiçbir dosya yazmamalıdır. "Okunamadı" yazan dosya ayrıca denetlenir. Token bir
dosyada bulunursa deneme başarısızdır: dosya silinir, kullanıcının parolası değiştirilir ve durum bildirilir.

## 10. Kapatma

Pencereleri kapatın (token ve ayarlar pencereyle birlikte gider), `.mcp.json` klasörünü silin. Deneme verisi artık
gerekmiyorsa `diten-mcpdemo-mongo` klasörü ve sanal sunucu (`& $ctl delete_vhost mcpdemo`) silinir.
`AgentWorkItems` ayarı depoda hiçbir zaman açılmaz.
