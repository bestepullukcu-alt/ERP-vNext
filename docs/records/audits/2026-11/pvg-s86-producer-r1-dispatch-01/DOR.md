# WP-0230-S86-PRODUCER-01-R1 — aynı tek dosyanın düzeltme DoR'u

Tarih 2026-11-25, Asia/Baku. Kuyruk READY; dağıtım hazırlığı; tek başına dağıtım izni değildir. Profile B / DEV, testing-agent, risk HIGH (denetim, uyum, yetki, kiracı, gateway). İstenen model/çaba GPT-6.2-astra/high; fiilî model/çaba bağımsız ölçülemiyorsa unknown.

- **Kimlik/öncül:** mevcut MOD-0230 Case Intake & Triage; asıl `WP-0230-S86-PRODUCER-01` REWORK, yeni kimlik `WP-0230-S86-PRODUCER-01-R1`, depends_on asıl kimlik. Neden kod. İlk gerçek başarısız inceleme korunur, eski satıra READY verilmez.
- **Yetki:** `docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r1-scope-01.md`, decided ve tek tam work_packages bağı; mevcut doğrudan v3 insan onayının aynı ölçütleri. Module pack, domain, ürün, guard ve ledger değişmez; yeni insan onayı iddiası yok.
- **Teslim:** aynı `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1` dosyasının yedi kabul edilmiş statik kusurunu düzeltmek. Kaynak P'nin parent/diff/hash ve temizliği root tarafından doğrulandı. Yeni P yalnız bu dosyayı değiştirecek.
- **Kabul:** özgün v3 kaynak/tazelik, ilk hata STOP, iki host/süreç ve tüm host listener'ları, tam argv/dosya/zaman/ebeveyn/ret/TRX zinciri, dış yol ve çıktı gizliliği, tek değişkenli negatif koşulları korunur. Static-review ve CT-disposition yedi tekil kapanış ölçütüne bağlanır. Aynı 209 gerçek vaka/kimlik için mevcut M CI ve eski Windows envanteri tutarlı; bu, R1'in testi değildir.
- **Yazar ölçümü:** yalnız PowerShell Parser.ParseFile, BOM/CR yok, Git raw blob eşliği, tam izinli diff ve temiz son durum. Üreticiyi veya başka uygulama/test/host/bind/HTTP çalıştırmak yasak. Bir normal yerel tek dosyalı commit, sonra dur/rapor; push/PR yok.
- **Bağımsız doğrulama:** yeni P'de ayrı kaynak incelemesi; ardından root CT aynı sabit araçta iki gerçek eski kayıt ve dört yanlış gözlem için hedefe özgü RED'i ölçer, ayrı VER anlamını inceler. Yeni gerçek Collect/209 TRX ve beş E3/bir salt okunur Options E4 ancak sonra. Salt parse veya statik görüş bunları sağlamaz.
- **İzolasyon:** temiz mevcut yazar ağacı yeniden kullanılacak; eski P/ref korunarak ayrı R1 dalı açılacak, CT metadata kaynakları alınacak. Kesin worktree/dal/HEAD, yeni keşif raporu ve bütün alanları dolu prompt dağıtımdan önce ölçülür. Eski dirty Windows ve M ölçüm ağacına yazar dokunmaz.
- **Şu an eksik kapılar:** temiz R1 kaynak tabanı, yeni keşif/kararları, kesin kaynak paketi ve bağımsız HIGH prompt incelemesi, normal dağıtım kapısı. Üretim PQG'nin gerçek require kararı aynı kayıtlı PVG kuyruğundan alınır; isteğe bağlı erken require çağrısı geçiş yerine kullanılmaz.

Başka ürün, test, kural veya path ihtiyacı çıkarsa kapsam genişletilmez. Aynı kök neden iki ardışık turda kapanmazsa Y3/SOP §28.2 yeniden değerlendirme kapısı uygulanır. Yeni kimlik ve açık yöntem olmadan terminal asıl iş yeniden başlatılmaz.

## Kuyruk yazma önkoşulu

Gerçek guard 45 satır / 23c88b08db4ea744453761c601d5ad5049de8f841a8cee202eb1376ca8d33368 AYNI. Writers çıkış 1, özgün WP için CT IN_PROGRESS ile yazarın CT üzerinden miras READY içeriğini gördü. P yalnız tek PS1 değiştirdi; ikinci bağımsız kuyruk yazarı yok. CT tek kuyruk yazarıdır; yazarın salt okunur görüşü tamamlandı. Y1 gereği yeni R1 satırı READY açılır; DoR/HIGH normal kapı ve CT GO öncesi kod başlamaz.

CT diff incelemesi kaydedilmemiş kuyrukta önceki kendi lifecycle yazımından gelen UTF-8/Windows metin dönüşümü buldu. Bu kendi metadata hatası düzeltildi: ilk 44 satır doğrudan temiz CT HEAD Git baytlarından alındı, yalnız son üretici durumu/kanıtı güncellendi ve R1 eklendi. Önceki ham dosya dış kanıtta QUEUE-PRE-R1-ENCODING-ORIGINAL.bin olarak korunur; eski hash 23c88b08…33368. Yazar P ve hiçbir kullanıcı WIP dosyası değiştirilmedi. Bu işlem önceki hatalı dosyanın korunmuş 44 satırı olduğunu iddia etmez; düzeltilmiş dosya temiz HEAD ilk 44 satırına birebir eşittir.
