# R4 G4 dağıtım öncesi dosya kontrolü

**UYGUN · 0 kritik, 0 engelleyici, 0 diğer bulgu.** Sekiz çalışma ağacında 4.776 seçili dosya, üç araç ve çevrimdışı önbelleğin tamamı beklenen baytlarla eşleşti. Root’un temiz HEAD’i sabit kaldı. R4 kaynak hazırlığı ve ölçüm için ayrı GO kararları bekleniyor. R4 test sonucu 0/8.

## Çalışma ağaçları

1 Aralık 2026, 15.31.57–15.35.30 UTC. Sekiz gerçek `pvg-acl-neg-r4-g4-01..08` çalışma ağacı kendi `feature/pvg/mod-0230-acl-neg-r4-g4-01..08` dalında, G4 `b50d3822bd747ba4e05deb93fd0aac71328e9547`, tree `e9c06a07ee36d1b7509afcc3d392fb90a4bbda09` üzerindeydi. Her ağacın `.git` dosyası gerçek Git dizini ve önceki kayıtla eşti. Kaynak olarak kullanılan helper, tarihli e2b26804… manifestiydi.

| Her ağaçta | Gözlem |
|---|---|
| HEAD, tree, index ve çalışma alanı | Başlangıç ve sonda doğru dal ve commit, 27.163 index girdisi, her girdide stage 0 ve H bayrağı. İzlenen değişiklik, untracked veya ignored dosya yok. |
| Fiziksel envanter | 27.164 dosya, kök dahil 4.681 dizin. Tüm adlar, tür, öznitelik, uzunluk ve mtime_ns değerleri önceki envanterle iki kez eşleşti. Reparse, symlink, özel dosya ve büyük/küçük harf çakışması bulunmadı. |
| Seçili dosya içerikleri | 546 etkin yol ve 67 doğrudan yolun birleşiminde 597 dosya. Her dosyanın gerçek baytları, boyutu ve SHA-256’sı doğrulandı. Kanonik karşılaştırma gerçek G4 Git nesnesiyle yapıldı. |
| Projeler ve üst dizinler | Sekiz proje kökü ve proje grafiği eş. 21 üst dizin başlangıç ve sonda doğrulandı. Yedi build metadata adı görülmedi. |

Sekiz alanda seçili toplam 189.532.528 RAW bayt okundu. G4’ün 594 farklı kanonik Git nesnesi, doğrulanmış nesne kimliği üzerinden ağaçlar arasında tekrar kullanıldı. Her ağaçta 67 normal ZIP kaynak üyesiyle kanonik bayt eşliği kuruldu. Normal ZIP’in 68 üyesinin CRC denetimi geçti ve prompt baytları eşleşti. `SCRATCH-INPUTS-01` manifest ve proof’u, etkin dosya köprüsü, ata kayıtları ve tarihli helper manifest/proof dosyalarının gerçek boyut ve SHA-256 değerleri kanıt JSON’unda bulunur.

**Kapsam sınırı.** 217.312 fiziksel dosya konumunun tamamında tür ve metadata karşılaştırıldı. Bu turdaki çalışma ağacı içerik okuması 4.776 seçili dosya ve sekiz `.git` dosyasıyla sınırlıdır. Önceki tüm gövde ölçümü ayrıca tarihli kalır. Kontroller sırasında işletim sistemi genelinde yazma kilidi alınmadı.

## Araçlar, önbellek ve ortam

| Dosya | Bayt | SHA-256 |
|---|---:|---|
| dotnet.exe | 157.480 | `d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2` |
| pwsh.exe | 301.360 | `2a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233` |
| mongod.exe | 65.378.304 | `4c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003` |

15.33.55–15.34.10 UTC arasında önbellekteki 7.578 dosyanın 1.325.445.325 baytı yeniden okundu. Dosya satırları önceki kayıtlarla eş. Ön ve son envanterde kök dahil 5.014 dizin ve sabit metadata gözlendi. Ortak içerik SHA-256 `c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8`, metadata SHA-256 `364b6d588808e05d1b2ef26bf6316456a7545787b4f6e8c4f50b4759b1180733`.

Olağan Windows kullanıcı profilinde dört profil dizini ve HOME yokluğu başlangıç ve sonda doğrulandı. 22 Git ortam adı ve on yapılandırma KEY’i tarihli R2 ilkesiyle eşleşti. Git alt süreçleri için ortam kopyasından 21 ad çıkarıldı. VALUE içeriği kaydedilmedi. Başlangıç ve bitişte Root `chore/ct/pvg-ct-01`, HEAD `2033753a3daf590d67c45de6885ab9e5ad5da02b` ve temiz durumdaydı. O4 her iki kontrolde de yoktu. SDK, veri tabanı, observer veya ürün testi başlatılmadı.

## Süreç ve teslim

Root’un okuduğu yeni araç 11.578 bayt/SHA-256 `b9a90458b5ad359772e5d39203c4a5c45e198b544848712722e2041f0f3031a6`. Daha önce incelenmiş scratch utility 02’nin doğrulanmış salt okunur işlevlerini kullandı. Başlatıcı PID 8388, tek çocuk PID 33584, gerçek çıkış 0. Popen gözlemi 15.31.57.381056 UTC, bitiş 15.35.30.373512 UTC. Dış hata yok, stdout 374 bayt, stderr boş. Çalıştırılan komut, cwd, PID ve çıkış gerçek dış makbuzlarda korunur. İstenen model/efor inherited, fiilî bilinmiyor.

`ACL-NEG-R4-G4-PRE-DISPATCH-FILES-01.proof.json` 59.190 bayt, SHA-256 `f2d42e814c986d47bf9a75a170de8df0414b6dda6808fb08245605fdb1d719df`. Aynı önekteki `.result.json` 1.818 bayt, SHA-256 `2027e3ac24099de9fb26496c76c1045152a850cc4ad29843e128b4814b997d3c`. Ayrı registered check’in sonucunu Root değerlendirecek.
