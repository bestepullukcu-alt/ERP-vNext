# VT-R5 — SDK onarım kapsamı önerisi 01

2026-12-03. Yazar: /root/pvg_sdk_repair_scope_01. Requested model/effort inherited; actual model/effort not exposed.
Durum: yalnız araştırma ve somut kapsam önerisi; sahip kararı, uygulama veya GO değildir. Bu görevde yalnız bu MD ve eş proof yeni yazılır.

## Yetki ve okunmuş dayanaklar

R = C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git (salt okunur).
V = C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d.
E = V/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01.
B = V/vt-compile03.
OldSDK = C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8.
Yeni önerilen sahipli alan A = V/sdk-repair-8.0.428-01; araç kökü A/dotnet.

R/AGENTS.md ve daima kuralları, configuration-safety ve status-reporting-and-evidence; R/docs/roadmap/plans/pvg-vstest-launcher-source-preparation-2026-12-02/{METHOD-SCOPE-03.md,GATE-ADDENDUM-01.md,CONTRACT-02.md}; R/docs/records/decisions/2026-12/pvg-mod0230-vstest-launcher-method-owner-approval-01.md okundu. CT operating card S-117 (446–455), §7 (774–800) ve SOP §19.4 kapsam sınırları ayrıca okundu. Tam input boyut/SHA256 değerleri proof içindedir. Kaynak ve planlar otorite sırasını değiştirmez.

Sahip kararındaki açık sınır: “Yeni privilege/kurulum/indirme veya acceptance waiver yoktur.” Aynı karar gerçek yeni kaynak/erişim/bütçe/kapsam farkını ayrı karara bağlar; GATE eki aynı onaylı yöntem içindeki normal Root kapıları için tekrar insan onayı istemez. Çıkarım: yeni resmi ZIP indirme ve A alanında yeni SDK kopyası, mevcut kaynak/compile GO'sunun içinde değildir. S-117/§7 gereği yalnız bu somut indirme/resource farkı ile aşağıda tanımlanan koşullu yol taşıma kapsamı sahip kararına sunulur. Yöntemin Job/ACK/exit semantiği yeniden onaylatılmaz. Bu belge yeni WP/Module Pack, pack revision, kural değişikliği, kuyruk/ledger kaydı veya kabul muafiyeti oluşturmaz.

## Ayrı kontrol — mevcut derleme ve dosya durumu

Gözlenen kayıt: B/COMPILE-RESULT-03.md = 1966 B, SHA256 0b3190ddd9671ebf54424f2215d7a67bf85aca6004d1daae3d7e687c233288db.
B/COMPILE-RESULT-03.proof.json = 36555 B, SHA256 223a12aabe295c9c95bdb010cd22cbf21422abf2a055491d99f753529046ca41.
E/VT-R5-SOURCE03-COMPILE-PLAN-01.json = 21226 B, SHA256 1565253f31c1c068b846562d23bddc188ff527de94cb573b45482f6afe919499.
Bu üç pin yeniden ölçüldü ve eşleşti. sdk-version exit0/8.0.428; Driver-restore exit1 FIRST_STOP; kalan beş komut SKIPPED. NuGet.targets(174,5) System.Security.Cryptography.X509Certificates Version=5.0.0.0 yükleyemedi. C# derleyici hedefi, kendi assembly üretimi/yüklenmesi veya runtime/test/ölçüm sonucu yoktur. Eski GO tüketilmiş/STOP durumunu korur; bu belge retry değildir.

E/VT-R5-SDK-RUNTIME-FILE-DIAGNOSIS-01.json = 17004 B, SHA256 3af2ef0e02678e51eb48e16353d25de8edfe940b5d4db982fd4ed62fecc90613. Dosya tanısı runtime 8.0.34 deps içinde 181 runtime/native girdi ve diskte 84 eksik bildiriyor; X509 dosyası bunlardan biridir. Deps SHA256 = 005e0a60d1ed8c9a0a4d32e1c708be7fef3af195ac2fc588612a50a8100dd198. Bu raporun içeriği okundu; 181 dosyalık tanı burada yeniden çalıştırılmadı. Eksik dosya bulgusu kaybolmanın nedeni veya tek yükleme hatasının kesin kök nedeni değildir. Version=5.0.0.0 isteği, rastgele .NET5 DLL kopyalama talimatı değildir.

Source03 dokuz dosyanın boyut/SHA256'sı ve planın dokuz benzersiz tool/reference pini yeniden dosya olarak okundu, hepsi planla eşleşti; çalıştırılmadı. Kaynak9, B, R, eski SDK ve eski kanıtlar değiştirilmedi. A başlangıçta yoktu. Yalnız V ve OldSDK'nin parent tools dizininde üst düzey *8.0.428* dosya adı keşfi yapıldı: eşleşme yok; alt dizin veya tüm kullanıcı dosyaları taranmadı. Yerelde arşiv bulunmadığı yönünde kapsam dışı genelleme yapılmaz.

## Ayrı kontrol — resmi paket pinleri

[Microsoft 8.0 release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/8.0/releases.json), releases[release-version=8.0.34], SDK version=8.0.428, runtime-version=8.0.34, release-date=2026-11-10; files RID=win-x64 ve name=dotnet-sdk-win-x64.zip alanları:

- Tek paket: https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.428/dotnet-sdk-8.0.428-win-x64.zip
- Dosya adı: dotnet-sdk-8.0.428-win-x64.zip; ZIP, win-x64.
- SHA512: cce1dc5cfb2c5b73ddd9d3658f6009deb85be3a58dbec44a6dfe3910bb32b044ad2fc6bb28c77aded70c73270a204d207fe790dcb82ffca6c7b42c1335b51c21.

Aynı tam dosya adı/hash çifti [Microsoft 8.0.34 checksum listesi](https://builds.dotnet.microsoft.com/dotnet/checksums/8.0.34-sha.txt) içinde de görüldü (web metninde 1-based satır290). SHA512 yöntemi [Microsoft doğrulama belgesinde](https://raw.githubusercontent.com/dotnet/core/main/Documentation/verifying-binaries.md) açıklanıyor. JSON SDK ve sdks alanındaki aynı kayıtlar tutarlı. Paket binary'sine GET/HEAD yapılmadı; metadata/checksum belgeleri yalnız web üzerinden okundu. Uzak metadata ham byte dosyası bu görevde saklanmadığından ona yerel SHA atanmıyor.

## Tek dar öneri — yalnız gelecekte onaylanırsa edinim ve dosya doğrulaması

Tek exact resmi ZIP'i yeni A alanına, host dosya/ağ/hash/ZIP/JSON araçlarıyla almak ve A/dotnet içine açmak önerilir. SDK executable, MSBuild, derleyici, dotnet --version dahil hiçbir paket binary'si bu edinim fazında çalıştırılmaz. Installer/script/package manager kullanılmaz. OldSDK'ye onarım, silme, rename, overwrite, link veya kopyalama yapılmaz. Başka sürümden DLL birleştirilmez.

İzin verilebilecek yazılar yalnız A altında: release-metadata-8.0.json (en çok 2097152 B), 8.0.34-sha.txt (en çok 131072 B), dotnet-sdk-8.0.428-win-x64.zip.partial (en çok 536870912 B), doğrulamadan sonra aynı alandaki dotnet-sdk-8.0.428-win-x64.zip, dotnet/ altındaki doğrulanmış resmi ZIP girdileri, ACQUISITION-RESULT-01.md ve ACQUISITION-RESULT-01.proof.json (toplam en çok 16777216 B). Ayrı helper/script/temp/log/report yolu açılmaz; host tool cell orchestration yeterlidir. Başarısız partial/alan korunur, otomatik yeniden deneme veya temizleme yapılmaz; tamamlanmış ZIP'e rename yalnız A içindeki exact iki ad arasında ve hedef yoksa yapılır.

Edinim ön koşulları ve sıra:

1. A yok, canonical parent V ve her yazı hedefi A içinde; ancestor/destination reparse/symlink/junction yok; exclusive create/no overwrite. R, source03, B, eski kanıtlar ve OldSDK salt okunur. Eski dokuz araç pini, source9 ve mevcut üç compile belge/plan pini önce/sonra eşleşir. En az 4294967296 B boş alan gerektiği dosya/volume bilgisiyle edinimden önce ölçülür; burada ölçülmedi.
2. Resmi metadata/checksum iki exact HTTPS URL'si yeniden alınır, yukarıdaki sürüm/RID/ad/URL/SHA512 eşleşmesi ve exact checksum satırının tekliği doğrulanır. Binary için yalnız yukarıdaki exact HTTPS URL kabul edilir; redirect, alternate host/URL, kimlik doğrulama talebi veya metadata/pin farkında STOP. Proxy/sertifika doğrulaması aşılmaz; admin/ACL/env düzeltmesi yapılmaz.
3. Tek streaming binary GET; Content-Length varsa 1..536870912 B aralığında olmalı; gerçek alınan byte de aynı üst sınırda kalmalı. Content-Length yoksa yalnız bounded stream kabul edilir ve gerçek boyut kaydedilir; varsa gerçek boyutla tam eşitlik gerekir. Bağlantı yarım kalırsa, HTTP başarısızsa, süre/byte sınırı aşılırsa veya SHA512 tam eşleşmezse STOP; arşiv açılmaz. Resmi metadata exact byte length yayımlamadığından burada boyut uydurulmaz; SHA512 exact içerik pinidir. Daha büyük paket/bütçe sessizce kabul edilmez.
4. Açmadan önce central directory dosya olarak okunur: en çok 50000 entry, toplam declared açılmış veri en çok 2147483648 B, tek dosya en çok 268435456 B. Her entry canonical full path'i A/dotnet içinde olmalı; absolute/drive/UNC/device, parent traversal, ADS/colon, null/control, trailing dot/space, Windows reserved device segment, case-insensitive duplicate, file-directory collision, encrypted, symlink/reparse girdileri reddedilir. Mevcut hedef/ancestor reparse, bilinmeyen ZIP özelliği veya boyut taşması STOP. Tüm yollar önce doğrulanır; sonra yalnız yeni dosya yaratılır. Açma sırasında actual streamed byte sayısı entry ve toplam declared boyutlarla eşit, CRC/decompression hatasız olmalı; yalnız central directory'ye güvenilmez.
5. Tüm extracted dosyalar resmi hash'i doğrulanmış archive entry içeriğiyle boyut/SHA256 eşleşir; entry listesi ve A/dotnet gerçek dosya listesi birebir olmalı. SDK/RID/runtime sürümleri dosya JSON/deps/runtimeconfig/.version ve PE file-version metadata olarak incelenir, assembly yüklenmez. SDK8.0.428, runtime/reference pack8.0.34 ve eski hedef sürümler dışında seçim/roll-forward yok.
6. Hedef runtime shared/Microsoft.NETCore.App/8.0.34/Microsoft.NETCore.App.deps.json SHA256 eski005e0a60...d198 ile exact eşleşmeli. Declared runtime/native 181 unique girdinin tümü archive+disk içinde regular file ve byte/hash eşit olmalı; eksik0. Eski runtime içindeki mevcut 97 declared dosya için de eski regular file byte/hash = resmi entry = yeni dosya karşılaştırması gerekir; eksik84 sadece resmi exact archive'ten gelir. Deps değişmesi, count farkı, surviving-file byte/version farkı STOP.
7. Aşağıdaki dokuz mevcut tool/reference byte/SHA256 pininin her biri için eski dosya = resmi archive relative entry = yeni dosya tam eşliği gerekir. Eski runner/vendor hotfix pinleri resmi ZIP ile uyuşmazsa STOP; eski dosyalar yeni ZIP üstüne kopyalanmaz, farklı vendor sürümü kabul edilmez. Çakışma için ayrı somut Root/sahip değerlendirmesi gerekir.
8. Actual plan komutlarının hedeflediği host/fxr8.0.34, shared runtime8.0.34, SDK8.0.428 MSBuild/NuGet/Roslyn/NET.Sdk imports, net8 ref-pack8.0.34 ve pinned VSTest references için static .deps.json/.runtimeconfig.json/import/reference/native-import dosya closure'u targeted olarak çıkarılır. Her seçili non-OS dependency archive+diskte regular/byte-equal olmalı; static çözümleme belirsizse STOP veya açık eksik girdi olarak raporlanır; load/probe ile kapatılmaz. OS inbox dependency çözümünün yerelde başarılı olduğu iddia edilmez; yeni DLL indirme/kopyalama yok. Tüm vendor kaynağının insanla denetlenmesi ön şart değildir. Bu dosya closure'u runtime davranışı veya sonraki restore başarısını kanıtlamaz.
9. Salt okunur eski/source pinleri son kez karşılaştırılır; actual byte sayıları, hash, provenance, safe-path/closure sonuçları ve eksikler A'daki iki acquisition raporuna yazılır. Başarı yalnız dosya doğrulamasının tamamlandığını ve inceleme beklediğini bildirir; READY/RUN/BUILD/measurement verdict verilmez.

Edinim bütçesi, sahibin onaylayacağı yeni ve ayrı üst sınırlardır: metadata/checksum toplam60s (istek başına30s), tek binary transfer300s, hash+ZIP preflight180s, extraction+closure300s, rapor60s; bütün faz toplam900s, orchestration outer960s. Her adım kalan toplam süreyle sınırlıdır; timeout ilk STOP, retry yok. Beklemeler en çok60s parçalarda raporlanır. Disk yazısı ZIP512MiB + tree2GiB + metadata ve evidence üst sınırlarıyla 3GiB'dan azdır; en az4GiB boş alan koşulu ek paydır. Eski compile300/outer420s ve ölçüm/deadline/cleanup limitleri değişmez. Bütçe yetersizse artırılmaz; STOP.

Global PATH, registry, kalıcı/process env değişimi, profil, SDK install kayıtları, kullanıcı NuGet/cache/CLI home, admin/elevation, ACL, güvenlik yazılımı, proxy/sertifika ayarı değiştirilmez. Bu host edinim fazında subprocess SDK/own-code/import/probe çalıştırılmaz. Public network test/restore/feed, assembly load, native/Job/IPC, process/live observation, port/veri ve ürün/harness/classifier/CI/Git işleri kapsam dışıdır.

## Exact eski tool/reference koşulları

| OldSDK'ye göre relative yol | B | SHA256 |
|---|---:|---|
|dotnet.exe|157480|d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2|
|sdk/8.0.428/MSBuild.dll|841512|7a842f692cef72d058a8f0adb2c5e114fab9b82550fbbb421d476c20d23cc465|
|sdk/8.0.428/Roslyn/bincore/csc.dll|141096|deb0288d0aadc70bb43bda943401e7a8e4cd284e2645f90141a91378f9dc493b|
|sdk/8.0.428/Sdks/Microsoft.NET.Sdk/Sdk/Sdk.props|2483|42878b86cad87994fc6341bc1dd37a2dbef2942a719f7d7573d5a5cfb792ea36|
|sdk/8.0.428/Sdks/Microsoft.NET.Sdk/Sdk/Sdk.targets|4698|308cd0c7350110cb84bf1bf3a4d62b62721ef52243446dfdfe84c5f10deb53bb|
|sdk/8.0.428/Microsoft.TestPlatform.VsTestConsole.TranslationLayer.dll|268072|d758dee18209f7c1fbd5b3b34108431956e9e2aecef68ff552c3c96b0f5798c0|
|sdk/8.0.428/Microsoft.VisualStudio.TestPlatform.ObjectModel.dll|706344|0c9f928ac7b907d7f993cf3a91bd848f880dfeae95742e590f1ddc55ec3e2be2|
|sdk/8.0.428/Microsoft.TestPlatform.CrossPlatEngine.dll|698152|9ba56af181e71b88aa7ad8a4d8adf37d4080fd37793445052160e756c4a9c941|
|sdk/8.0.428/vstest.console.dll|669520|ed5326a21a80efa547f22563306b6e3f72d053861e50b90e286aa1159cd50845|

## Ayrı kontrol — güncel ve gelecek GO sınırı

Bugün onaylanan tek eylem bu iki araştırma çıktısıdır. İndirme, extraction ve SDK execution yapılmadı. Bu önerinin sahipçe kabulü dahi source03 veya B'yi değiştirmez; önce exact acquisition prompt/normal kayıtlı review-gate ve ayrı Root acquisition-only GO gerekir.

Aynı sürüm ve aynı mevcut vendor byte'larıyla tek yeni SDK yolunu ileride kullanmak yöntemin Job/ACK/exit semantiğini değiştirmez; fakat yeni resource/path farkını açıkça kaydetmek gerekir. TLAdapter.csproj:6 literal OfflineVSTest=OldSDK/sdk/8.0.428 içerir. run-matrix.py:486 tool_pins==history.tool_pins ve :491 baseline version path eşliğini ister; :571–591 actual exe/vendor byte pinlerini ve observe-case.ps1:772 pinned image path'ini uygular. Mevcut fresh/runtime matrices yeni köke sessizce bağlanamaz; tarihsel pin/kayıtlar düzenlenemez ve eski ölçümler yeni SDK için kullanılamaz.

Önerilen sahip kararı, verified tek A/dotnet kopyasını sonraki normal fazlarda kullanmak için yalnız bu exact path relocation farkına izin verebilir. Bu, şimdi source/guard/matrix edit yetkisi değildir: exact affected-source/manifest/plan/matrix değişiklik listesi ayrıca hazırlanıp bağımsız tam inceleme + Root adoption almalı; historical equality yerine explicit approved relocation attestation gerekiyorsa aynı byte/version/security/identity şartları korunup somut kaynak farkı yeniden incelenmelidir. Yeni kaynak alanı/derleme çıktı alanı ileride exact ve fresh ayrılmalıdır; bugün bunlar tahsis edilmedi. Eski source03/B üzerine yazılmaz. Owner scope decision ve normal gates olmadan relink, property override, source guard zayıflatma veya consumed compile GO replay yoktur.

Her gelecek compile, local native/Job/crash ve16-stage test/measurement fazı için exact argv/env/dependency/source/owned-resource/budget pinleri ve yeni ayrı Root phase GO gerekir. Edinim başarı raporu bu kapıların yerine geçmez; V proof yok, F2 OPEN, DL12/WindowsR1/kabul/cleanup/fixture/actual TRX ve sekiz mutant16 stage şartları korunur. Bu proposal build/runtime/test/native/Job/IPC/ölçüm GO vermez ve AC-45'i kapatmaz.

## Eksik girdiler ve çıkarım sınırı

Resmi URL/SHA512 bulundu; eksik paket pini yok. Binary indirilmediği için gerçek ZIP boyutu, entry inventory/expanded size, official-entry ile eski vendor hotfix/runtime97/SDK dosyalarının eşliği, disk boşluğu ve static command-dependency closure henüz ölçülmedi. Bunlar gelecekteki edinim GO'sunun fail-closed koşullarıdır, varsayım değildir. Full process/startup/native çözümleme veya restore başarısı bu raporda ölçülmedi. Dosyaların neden eksildiği araştırılmadı.

S-117/§7 burada doğrudan okundu. İlk filename keşfinde mevcut olmayan docs/guides/control-tower yolu arandı; ardından gerçek docs/guides/operations/control-tower-operating-card.md ve SOP yolu bulunup ilgili bölümler okundu; eksik yetki boşluğu kalmadı. Geniş modül/Blueprint keşfi yapılmadı: yeni modül/pack/kod talebi değil, mevcut MOD-0230 fazı için external dosya araştırmasıdır. Archive varlığı keşfi üst düzey iki dizinle sınırlıdır. Repo/Git, eski SDK veya source yürütülmedi; sistem çapında yazı/yokluk garantisi verilmez.

## Sahibin önüne konulacak tek somut karar metni

“VT-R5-SDK-REPAIR-SCOPE-01'deki exact URL/SHA512 ile yalnız .NET SDK8.0.428 win-x64 ZIP'inin V/sdk-repair-8.0.428-01 altında, belirtilen900/960s ve disk/byte sınırlarıyla edinilmesini; güvenli ZIP açılışı, runtime8.0.34 tam181-file closure ve mevcut SDK/runtime/vendor byte eşliği doğrulanarak tek ayrı A/dotnet kopyası hazırlanmasını kapsam farkı olarak onaylıyorum. OldSDK, source03, B ve tarihsel kanıtlar değişmez. Yalnız bu doğrulanmış kopyaya sonraki fazlarda açık path relocation kapsamına izin veriyorum; exact kaynak/manifest/guard/matrix farkı bağımsız inceleme ve Root adoption almadan değişmez. Edinim ve her sonraki faz normal kayıtlı kapıdan ve ayrı Root GO'dan geçer; bugün build/runtime/test/native/Job/IPC/ölçüm izni vermiyorum. Eşlik veya closure sağlanmazsa STOP; yeni sürüm/vendor, global ayar, privilege, yeni API veya acceptance muafiyetine izin vermiyorum.”

Bu metin önerilen karar olup alınmış onay değildir. CT yalnız bu somut yeni resource/indirme/yol farkını sahibine sorar; genel yeni araç ya da sınırsız yetki istemez.
