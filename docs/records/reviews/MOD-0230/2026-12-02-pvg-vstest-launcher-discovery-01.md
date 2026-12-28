# VSTest launcher keşfi — bağımsız inceleme

## Somut API bulgusu

Keşif/proof tam okundu; verilen iki hash ve18 yerel proof pini eş. SDK TranslationLayer DLL'inin varlığı doğrulanır. İlk keşif, debugger gerektirmeyen callback üzerinden Process'i doğrudan başlatan tarafta tutmak için somut API yolu göstermiştir. Bir vakanın çalıştığı, full-CIM/native/live-parent edinimi veya temizlik başarısı gösterilmemiştir.

[RequestSender1294–1323](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.VsTestConsole.TranslationLayer/VsTestConsoleRequestSender.cs) senkron callback sonrası finally'de PID ACK gönderir. [Dotnet manager668–697](https://raw.githubusercontent.com/microsoft/vstest/v17.11.2/src/Microsoft.TestPlatform.TestHostProvider/Hosting/DotnetTestHostManager.cs) IsDebug=false özel launch yolunu ve sonrasında ayrı GetProcessById/exit callback'ini gösterir. Callback'in sakladığı Process, runner'ın sonradan açtığı Process ile aynı nesne değildir.

[Proxy kaynak181–257](https://raw.githubusercontent.com/microsoft/vstest/58dbd027217ac035a4e9114c9213b11dc0e988bd/src/Microsoft.TestPlatform.CrossPlatEngine/Client/ProxyOperationManager.cs) launch sonucu sonra bağlantı bekler. [Execution174–265](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.CrossPlatEngine/Client/ProxyExecutionManager.cs) SetupChannel sonrası test isteği yollar. Bu yeni-host yolu ön edinim penceresi çıkarımını destekler; child'ın startup/connect/parent-exit sırasında canlı kalacağını garanti etmez.

## Sürüm ve kaynak sınırı

Yerel sürüm kaynakları tekrar okundu: proje Test.Sdk17.11.1; cache nuspec commit58dbd027...; SDK bileşenleri17.11.2-hotfix-26528-32. FileVersion/ProductVersion kaynakları keşifle eş. .NET8.0.34 Windows kaynağında başarılı start HANDLE'ı Process'e bağlanır; runtimeconfig Major roll-forward içerir. Bunlar DLL yüklenebilirliği, fiilen seçilecek CLR veya exact hotfix davranışı ölçümü değildir.

Keşif bu farkı ve exact hotfix source-byte/commit bağının yokluğunu açıkça bildiriyor; yakın kaynaktan exact SDK garantisine taşınmış temel bir hüküm görmedim. Proof'taki proven_source_order ancak incelenen17.11.1/17.11.2 kaynak yolunun sırası olarak benimsenmeli. Resmî web metni yerel hash'li source-byte değildir; sürüm etiketleri immutable commit kanıtıyla karıştırılmamalı.

## Dar statik sözleşme önerisi

Önerilen sonraki çalışma yalnız kaynak uygunluğunu değerlendiren sözleşmeyse gerekçelidir; feasibility veya mimari onay değildir. Tek sözleşme şu kararları somut kapatmalıdır: exact SDK kaynak bağı; callback ile observer'ın aynı Process/SafeHandle referansına tek sahipliği; OS parent ile runner-parent ayrımı ve full-CIM/live-parent kabulü;14 argv/çalışma yolu/ortam/PE-PDB/TRX/assertion karşılıkları; completion olayından ayrı gerçek runner/driver exit bağı; ilk hata ve bütün kapanış sahipleri.

Özel ek sınır: kaynak TL ACK bekleyişinin süresiz olduğunu söyler. Callback exception'ında finally ACK göndermesi, callback hang/crash durumunda bounded stop sağlamaz. Sözleşme ACK öncesi/sonrası hata, driver/runner kaybı, streams/fixture ve son yokluğu mevcut gerçek duvar saati sınırlarında ele almalı; ek query/retry veya daha uzun bekleme izin sayılmamalı.

Observer340–376/811–877/937 ve runner574–596 doğrudan okundu: aynı nesne, canlı bracket, tek owner/disposal, gerçek exit ve literal argv şartları sürüyor. PID/JSON üzerinden managed referans aktarımı bunları karşılamaz. Exact kaynak bağı veya bu karşılıklar kurulamazsa statik sonuç engelli kalmalıdır; kör ölçüm paketi üretilmez.

R4 0/8 REWORK ve tüketilmiş GO değişmez; debug-birth tasarımı kapalıdır. Root33c8bd.../clean bilgisi sağlanan durumdur, yeniden Git ölçülmedi.18 pin dışında tam cache/SDK taraması yok. İstenen model/efor inherited; fiilî unknown. Yalnız rapor/proof CreateNew; SDK/dotnet/native/test/probe/import/compile/launch/query/Git çalıştırılmadı. READY/GO/ACCEPTED verilmedi.