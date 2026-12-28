# Resmî GitHub CLI — yerel araç hazırlığı

Gözlem/kapanış: 2026-12-24T11:39:54.471691+00:00. Ajan `/root/pvg_real_gh_tool_prep_26`; istenen inherited Codex, fiilî model/effort unknown/unmeasured; override yok. Windows AMD64 üzerinde yalnız kendi dış `cli-tool` alanı yazıldı. Bu, sistem kurulumu veya ürün geliştirmesi değildir.

## Gerçek sonuç

- Public `cli/cli` releases/latest kaynağı stable `v2.108.0` seçti; draft/prerelease değil, API immutable bildirdi. Resmî kaynak/asset URL'leri SOURCE-METADATA.json'dadır; yayın tarihi 2026-12-16T21:45:37Z.
- `gh_2.108.0_windows_amd64.zip` 15420133 bayt indirildi. SHA-256 `fbf16c540c4c167fd0b55da15e52cd62ee47a36bdb54e3092583699eff301ef7` resmî checksums satırıyla ve GitHub asset digest'iyle eşleşti. Checksums dosyasının kendi API digest'i de eşleşti. TLS doğrulaması gevşetilmedi; kimlik/Authorization başlığı kullanılmadı, signed redirect URL'leri kaydedilmedi.
- ZIP'in 2 üyesi (toplam 42446713 bayt) incelendi: göreli güvenli isimler, sınırlı boyutlar, şifreleme/symlink yok. Yalnız tek gerçek `bin/gh.exe` ve LICENSE yeni yerel dizine çıkarıldı; arşiv betiği çalıştırılmadı.
- Executable 42445624 bayt; SHA-256 `0f91a3524706cd8dd4842ba269d972952683e5380dbf73c86330195e7a6e8cab`. Authenticode **Valid**, yayıncı `GitHub, Inc.`; imza parmak izi `7F8A5478145B1FB1B06D522CA672D9E22F366DAF`. Bu sonuç SIGNATURE.json'da saklıdır.
- Doğrulanmış executable ile yalnız bir kez `--version` çalıştırıldı: exit0, stderr0, `gh version 2.108.0 (2026-12-16)` ve resmî release URL'si. Tam beklenen iki satır biçimi doğrulandı; beklenmeyen çıktı veya hassas materyal yazılmadı.
- Python `shutil.which`'e yalnız gerçek bin dizini arama yolu verildiğinde aynı executable çözümlendi. Bu mevcut global/default PATH'te çözümleme veya normal kapı başarı iddiası değildir.

## Sınırlar

Auth/API/gate/run-rerun komutu çalıştırılmadı. Token/credential-helper/auth/config/secret değerleri okunmadı; ortam dökümü yapılmadı. Sürüm alt süreci normal ortamı miras aldı; yalnız GH_NO_UPDATE_NOTIFIER geçici tool sürecinde ayarlanıp restore edildi. Kalıcı PATH, global kurulum, registry, UAC, authlogin, extensions veya update işlemi yok. Normal kapı için gelecekte gerçek alt-süreç PATH seçimi ve ayrıca gerçek kimlik/kapsam doğrulaması gerekir.

R/W repo kaynakları, Git/index/ref, pack/domain/queue/approval, test/workflow/skip ve PR değiştirilmedi; bu görevde hiçbir Git komutu çalıştırılmadı. Geçmiş E24 CLI bulunamadı notu o andaki sınırlı aramanın tarihî kaydı olarak aynen kalır; yeni binary'nin bu özel klasörde hazırlanması onu geriye dönük yanlış yapmaz. Normal approval/require/prompt PASS, insan HIGH onayı, kod GO veya runtime/ürün kabulü üretilmedi. Bu araç ZIP/exe'si gelecekteki belge PR'ının kapsamına alınmamalıdır.

## Kanıt

SOURCE-METADATA.json, yayımlanmış checksums dosyası, DOWNLOAD-RECEIPT.json, SIGNATURE.json ve VERSION.json gerçek seçilen kaynak/özet/çıktı kayıtlarıdır. LOCAL-INVOKE.md yalnız gelecekte gerçek CLI yolunu koruyarak normal araçların alt ortamını kurma önerisidir; yeni wrapper veya sahte gh yapılmadı. Metadata indirme, archive hazırlama ve sürüm doğrulama yardımcıları yalnız bu dış alandadır. Otomatik inceleme reddi yaşanmadı. Geniş makine/zararlı yazılım denetimi, GitHub servis kimliği, normal kapılar veya uygulama build/test ölçülmedi.
