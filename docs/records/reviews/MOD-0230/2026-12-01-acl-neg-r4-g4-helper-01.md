# G4 helper ölçüm sonucunun bağımsız incelemesi

**UYGUN — 1 Aralık 2026 saat 12:45–12:47 UTC’de tamamlanan tek helper ölçümü için.** Kritik 0, engelleyici 0, diğer bulgu 0. R3 sonucu REWORK ve 0/8 geçerli çift. Sonraki gözlemde helper çalışma dizini H ve eski G3 case 01–03 fiziksel olarak bulunamadı. Bu inceleme sekiz yeni çalışma ağacına güncel fiziksel uygunluk vermiyor.

## Tek çalışma ve çıktıları

Launcher PID 10260, araç PID 10256. Gözlenen başlama 12:45:51.037864Z, tamamlanma 12:47:30.874620Z, gerçek exit 0. Başlatma, başladı ve sonuç dosyalarında gerçek argv, cwd, launcher ve dondurulmuş araç/inceleme pinleri eşleşti. Ölçüm aralığı dış makbuzların içinde. stdout 254 bayt ve iki ayrı çıktı satırı içeriyor, stderr 0 bayt. Sonuçta outer_error null ve retry false.

| Asıl çıktı | Bayt | SHA-256 |
|---|---:|---|
| Ölçüm manifesti | 17 503 830 | e2b268040e29abccc6dd997d416691a7cbf01dacfd133db836805844ad0a9daa |
| Ölçüm proof | 7 871 | 66715ea27bfef7f8778390e40089e698d2ee0cdac85e8c4b12bc084698df9dc3 |
| Ölçen işçinin raporu | 2 804 | 0677f565f7edb05265ad1e5998307746d48782cf3a06c08cebdbeaf5d897f1c3 |
| Ölçen işçinin teslim proof’u | 9 681 | e7bde48f7d5be0b6f574fb460efb0d3d134d1ea4b1e92ce4458ec099935f03f3 |

Dört dosyanın tamamını ve launch/started/result/stdout/stderr asıllarını yeniden okudum. Proof’un manifest bağı, stdout’taki iki ad/boyut/hash, araç ve önceki kaynak inceleme pinleri ile dış proof’un on dosya pini eşleşti.

## Git ve fiziksel envanter

Yerel Git deposundaki commit, tree ve gereken blob nesnelerini bağımsız olarak açtım. Pack delta varsa çözülmüş nesneye tür ve boyut ekleyerek Git OID’yi tekrar hesapladım. Beş tam ağaç ve tam ham ls-tree vektörleri eşleşti. F/G/G2/G3/G4 takipli yol sayıları sırasıyla 27 150, 27 160, 27 161, 27 162 ve 27 163. Her yedi karşılaştırmada union üzerinden yol/mode/type/OID farkını yeniden türettim. Ham Git diff kayıtlarında iki taraftaki mode, OID, işlem türü ve yol ile birebir aynı sonuç çıktı. Beş ağaçta ortak ve eş kalan tam 27 149 üye hem G4 hem önceki G3 manifestiyle eşleşti.

G4 b50d3822bd747ba4e05deb93fd0aac71328e9547, tree e9c06a07ee36d1b7509afcc3d392fb90a4bbda09, tek parent G3 c194df82d92bc55113375a0f444f2ecd7097898d. Tek G3→G4 yönlü fark, 100644 blob 775793832ae4d7f07115e5c17725d9843b790e89 olan carrier ekidir. Tam G4 ağaç düzeninden 27 163 sıfır-stage satırının ve 27 163 normal H flag satırının ham vektörlerini ürettim. Boyut/hash değerleri makbuzdaki iki index vektörüyle eşleşti. Ölçüm sırasında kaydedilen baş/son HEAD, branch, tree, index ve boş ignored/untracked/staged/unstaged alanlarının tamamı eş.

Saklı fiziksel envanterin dosya kümesi G4 artı .git pointer ile tam eşleşti. 27 164 fiziksel dosya ve kök dahil 4 681 dizin var. Dizinleri Git yol bileşenlerinden ayrıca türettim. Dosya boyut toplamı, her girişte reparse bitinin yokluğu ve tüm fiziksel hash haritası doğrulandı. Windows metadata nanosaniyelerini tam sayı olarak koruyarak entry haritasından 69d9763a265b8a9119f75f869c00cdd5b55ce85d52b12fa13063befbd41c2c91, tam RAW haritasından 553ba818e709ea3edb3a8c920c9fa07764b611b48b7cc46a031bcdc00a80735b elde edildi. Yeni carrier çıkarılınca kalan fiziksel SHA haritası eski 17 455 819 bayt/d0be6e97… G3 aslıyla tam eş. Ölçüm kilitsiz bir zaman aralığını kapsar.

## Üyelik ve RAW/kanonik eşliği

Yedi seçiciyi beş tam Git ağacının ve saklanan fiziksel envanterin yol adlarından ayrı ayrı türettim. Üyelik listelerinin tamamı aynı. Ana ve committed configuration için 59/59, onaylı reference Markdown için 302, PVG src ve tüm projeler için 5/10, API options C# için 8, sabit dosyalar için 6 üye var. Kararlar alt ağacının 321 dosyasının mode/type/OID satırları eş. Carrier hiçbir seçiciye girmiyor.

G4 kanonik CSProj XML’lerini bağımsız XML okuyucusuyla kök test projesinden transitif dolaştım. Sekiz proje, 16 ProjectReference, sıfır açık Import, sekiz kökten 149 üye ve aynı göreli köklerden türetilen 21 gerçek ölçüm-ata yolu çıktı. Makbuzda ilgili atalarda adlandırılmış build metadata eşleşmesi yok. Beş seçici kaynak tanığının kanonik ve fiziksel pinleri ayrı doğrulandı.

Seçici, karar, proje-alt-ağacı ve açık ek girdi kümelerinin birleşimi, saklanan sıralı 546 üyeye eş. Her birinde beş ağacın yol/mode/type/OID’si, G4’ün gerçek kanonik blob baytları, önceki F/G3 RAW pinleri ve tarihli H hash’i karşılaştırıldı. Ayrıca hâlen erişilen eski G3-08 checkout’undaki aynı 546 fiziksel dosyayı okudum. G3-08 HEAD’i c194df82… olarak doğrulandı. 543 dosyada fiziksel CRLF ile kanonik LF açıklaması, kalanlarda birebir bayt eşliği çıktı. G3-08 bu dosyalar için bağımsız bir bayt tanığıdır. Bu kontrol H’nin yerini veya yeni case kimliğini değiştirmez.

66 mevcut G3 doğrudan yol ve ek carrier 67 ayrı girdi olarak bağlanmış. İlk 66 için fiziksel G3-08 ve kanonik G4 baytları, ek carrier için fiziksel frozen asıl ve kanonik G4 blobu RAW/canonical makbuzlarına uydu. Normal üretici beklemede, normal N ve digest null. Matris ve sekiz yeni case-root bağı null. 75257ae5… içindeki d3292672… yalnız metadata yöntem kararı. Kaynak veya ölçüm GO’su verilmedi.

## Sonraki fiziksel durum

İnceleme sırasında özgün H çalışma dizini ve H’yi gösteren Git worktree yönetim dizini ENOENT döndürdü. H üstünde yalnız .codex-worktree-name görüldü. Root’un 14:06:21.947088Z tarihli çapraz makbuzu 6 889 bayt/48c094dd54dd6c103948834551423646b51036dd51a4a7fa4873cb313bdc57c3. Bu makbuz H ile eski G3 case 01–03’ün yokluğunu, o andaki G3 04–08 ile G4 01–06 varlığını, G4 commit/dal bağı ve korunan R3 arşivini kaydediyor. Yokluğun nedeni bilinmiyor. İnceleme sırasında çalışma ağacı yaratılmadı, taşınmadı veya restore edilmedi.

Ölçüm anındaki fiziksel gözlemin kaynağı pinli asıl manifest, pre/post makbuzu ve önceki G3 haritasıdır. Bugünkü H index’i, yeniden okunmuş H dosyaları, yeni sekiz case’in fiziksel eşliği veya güncel çalıştırılabilirlik iddiası bu hükme dahil değildir. Her yeni case için gerçek HEAD/tree, root, index, reparse, RAW/kanonik girdiler ve özel çıktı bağları kendi aşamasında ölçülmelidir. Dondurulmuş utility, SDK veya subject yeniden çalıştırılmadı. Fiilî model/efor ölçülmedi.
