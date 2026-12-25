# MOD-0230 AC45 · R4 ölçüm teslimi

**STOP · 0/8 geçerli çift.** NEG01’in kasıtlı değişikliği doğru RED sonucunu verdi. Kaynak geri yüklenince aynı test geçti. Gözlemci kısa ömürlü testhost sürecini açamadı ve koşucu durdu. NEG02–NEG08 çalıştırılmadı. Bağımsız E2 ve Root’un değerlendirmesi bekleniyor.

## İlk hata

1 Aralık 2026 UTC 16.48.44.1902381–16.48.44.3482321 arasındaki CIM sorgusu 8, testhost.exe için bir tam satır döndürdü. PID 36856, parent PID 352, oluşturulma saati 16.48.43.6610360 UTC. Normal test gözleminin yeni çocuk ediniminde `GetProcessById(36856)` çağrısı sürecin çalışmadığını bildirdi. İlk hata 16.48.44.4732964 UTC’de `Acquire-Owned` satır 353’te kaydedildi. Bu noktada süreç nesnesi ve handle edinilemedi. Kaydın ham dosyası [first-observer-error.json](C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/observer-restore-green/first-observer-error.json).

Test çocuğu 16.48.45.4277047 UTC’de 0 döndü. Son yokluk denetimi 16.48.46.9446096 UTC’de ayrı bir kapsam boşluğu kaydetti: benzersiz canlı testhost kimliği eksikti. Gözlemci çıkışı 98 oldu. Koşucu, 574. satırdaki kapsam/temizlik koşulunun traceback’ini 16.48.47.213270 UTC’de CORE’a yazdı. İşletim sisteminin iki gözlem arasındaki kesin çıkış anı ölçülmedi. İlk hata, sonraki kapsam boşluğu ve temizlik olguları ayrı ham kayıtlardadır.

## Gerçek vaka sonuçları

| Vaka | Ulaşılan aşama | Geçerli çift |
|---|---|---:|
| NEG01 | RED tamamlandı. Özgün RAW geri yüklendi. Restore-green taze derleme 0, test 0, gözlemci 98. Classifier başlamadı. | 0 |
| NEG02 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG03 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG04 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG05 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG06 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG07 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |
| NEG08 | Yalnız çıktı dizinleri ve özel NuGet.Config hazırlandı. | 0 |

NEG01’de Windows argüman seçimi için test harness’ının tek kaynak aralığı değişti. RED taze derleme 0, test 1, gözlemci 1, üretim classifier 1. Gerçek TRX tek hedef için 1 Failed / 0 Skipped kaydetti. Hedef `Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation`. Gerçek hata çerçevesi PvgPersistenceBoundaryScanTests.cs:207, `Assert.DoesNotContain("--nounixsocket", windowsArguments)`. O derlemenin PDB haritasında statik IL aralığı 45–57. RED TRX SHA-256 `b14531e5ee501e0b99cda210bb97ae06103e5e740ffadda92f2030365ee4594c`. Geri yüklenen kaynakla oluşan ikinci TRX tek hedef için 1 Passed / 0 Skipped kaydetti, SHA-256 `ed279f027058e0c01b61529619de76e8249a08c3d46f722344442b9e1cc1d1ae`. Her iki derlemenin ayrı DLL/PDB, MVID, belge checksum’ları ve gerçek TRX depolama yolu proof’ta bulunur. Yalnız RED için gerçek hata çerçevesi vardır.

## Süreç ve kaynak kanıtı

RED’de altı süreç tam kimlikle edinildi. Restore-green’de dört süreç edinildi ve beşinci edinim girişimi testhost PID 36856 için başarısız oldu. Bu girişimin makbuzunda processCreated, fullyValidatedAlive ve handlePinned false, disposeAttempts 0. İki aşamada edinilen altı ve dört handle birer kez bırakıldı. Edinilmiş kimlikler ve onların listener’ları için son yokluk kaydedildi. Testhost 36856’nın canlı native kimliği doğrulanamadı. Her aşamada unresolved_native_count 0, cleanup_errors ve diagnostic_errors boş, watcher disposal 2, silinen abonelik 8, son kuyruk 0 ve stream flush tamam. Edinilmiş süreçler arasında mongod bulunmadı. Fixture kökü sayısı iki aşamada da 0. Sahipli listener RED’de PID 26972/127.0.0.1:53145, geri yüklemede PID 352/127.0.0.1:53153. Y4’ün TCP öncesi tam kimlik kayıtları iki aşamada sırasıyla 12 ve 6 kez görüldü. İlk STOP yeni çocuk ediniminde gerçekleşti.

STOP sonrası gerçek harness kaynağı, korunmuş özgün RAW ile bayt eş: 15.302 bayt / `f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053`. Mutant 15.277 bayt / `eae1208c4dc15b6fbbeeafa6723eaeb4805ee7755de73642968d6201f25ffe03`; diff 430 bayt / `509468f5eef5dafe65241dbc49d38f838114926f15869e701f6dfca53a6aaaf3`. Koşucunun son kaynak gözlemi ve teknik teslimi korundu. Önbellekte 7.578 dosyanın koşu öncesi ve sonrası ortak özeti `c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8`. Ek secondary/final hata kaydı oluşmadı. NEG05–08’e ait ACL fixture ve AI vektörleri bu koşuda çalışmadı.

## Çağrı ve teslim

WP-0230-DL12-ACL-NEG-01-R4 · testing-agent / DEV / PVG-ACL-NEG-R4-01 · oturum /root/pvg_r3_g3_measurement_01. İstenen model/efor inherited, fiilî bilinmiyor. Root kararı a48b5cb25e9e59ddd0dfbb8904f98e652ae2d631, karar SHA-256 d4831f9b…, seçili manifest 65d3b25b…, matris a0c8a2b0…, prompt 160bfc8a…. G4 b50d3822 ve tree e9c06a07. Tarihsel F sonucu 456/35, ilk SUPERSEDED 0/8, R1 REWORK 0/8, R2 REWORK 1/8 ve R3 REWORK 0/8 kendi sürümlerinde kaldı.

Başlatıcı PID 17968. UTC 16.47.25.294516 başlangıç, 16.47.25.307167 Popen dönüşü ve runner PID 4264, 16.49.04.054811 bitiş. Tek subject çağrısı çıkış 98. Başlatıcı hata kaydetmedi. Dış stdout ve stderr 0 bayt; aşamalara ait ayrı akışlar korunuyor. İlk observer hata SHA-256 `a5ed11579f949f382324260d8cfe6823eef2704724f19f41ec889a9e107c3bb9`, CORE SHA-256 `ca1e3cee9d1cead73eed66ac14621c895c2773ce6203ff9b768b6ff7ab6d606a`, dış sonuç makbuzu SHA-256 `c4fa5018bd0bb2ef12d5db60930a70aa849edbd94a1d8e798c0cd4db417f4151`.

Tam proof 294648 bayt / SHA-256 `b159070e28000bbc3fb0bcba91a442a768bd8c23866799942cced14b9e451249`. O4’teki 169 dosyanın gerçek yolu, boyutu ve hash’i ile koşucunun 168 satırlık indeksinin doğrulaması, beş dış makbuzun pinleri, tam argv, stage çıkışları, olaylar ve ilk hata bağlamı bu kayıttadır. E2 ve üst düzey kabul ayrı aşamalardır.
