---
status: decided
work_packages: WP-0230-DL12-ACL-NEG-01-R3
phase: measurement-only
decision: MEASUREMENT_GO
prompt_sha256: 8ab7db50986feb6193f2675621b5cb78aa903ae59c5ad4eb24ea037a9f4846cb
matrix_sha256: fcf0b5077ea00dcfc0fc573060b42c69660cb78e9907b55ee28d977cb016cfd4
prepared_manifest_sha256: d405684346f2a6a9fb29c1448d1d2132f319b16b9a5f5f164cf679c363dc8f71
---

# R3 G3 — ayrı Root MEASUREMENT GO

1 Aralık 2026 Asia/Baku; UTC 2026-12-01T11:52:01.539072+00:00. PVG CT Root, mevcut doğrudan owner3af onayı, approved rev23 ve Y3 kapsamında yalnız aynı sekiz bağımsız AC45 RED/exact RAW restore-GREEN çiftinin ölçüm fazını açar. Bu karar kaynak kapanışından ayrı dosyadır. Normal yerel commit tamamlanıp gerçek commit ve bu dosyanın gerçek SHA-256'sı ayrı ölçüm işçisine iletildikten sonra uygulanır. Gelecek hash tahmini ve kendi özetine döngü yoktur.

## Dayanak ve alıcı

Kaynak kapanışı docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-SOURCE-CLOSURE-CT-02.md: aday02 tam bağımsız UYGUN0/0/0, Root benimsemesi ve taze fiziksel önkontrol. Bu kayıtla aynı commit'te korunur. Tam rapor docs/records/reviews/MOD-0230/2026-12-01-acl-neg-r3-g3-source-02.md 7925/95ab02e6279fa1c8e2b70a764d174bbcc1c860ccef5b501d33c63031add4dcb0, proof55470/2f5465f8d173d6003d4efa84e7127e480836ab149cb51fd2675b63fbb8089fbe; taze dosya raporu 6210/06d211662a9074e96aad3a25a0c43f7ae361a6b12dd9ade870578a6f66ce8cf4, proof37162/ade04109561cd93dfe0a478f0cec5ce115a65e1d0f4a350d6c596cedaacd9b22. Kaynak frozen02 ZIP115131/69b7550ebd8bd10d2027b9a2943706374d7c6c43dd88db6308f0b35b7df77b68, manifest19936/d405684346f2a6a9fb29c1448d1d2132f319b16b9a5f5f164cf679c363dc8f71. İlk adayın olumsuz incelemesi @81ed7e46'da korunur; yalnız ikinci kaynak seçilir.

Exact v1.1 prompt8ab7db50…, normal66 kaynak4c82ff9a…, normal ZIP565b9a69…, normal HIGH ve registered CHECK/integrity actual0, PREPARATION GO21b87cb7…@24b904be ve Y3ed30c235 değişmez. c4bf sonrası yalnız CT kayıtları/kaynak paketlemesi vardır; kapı tekrar çalışmış sayılmaz. R3 güncel satırı IN_PROGRESS. Bu karar yeni READY dağıtımı veya yeni ürün kapsamı değildir.

Alıcı /root/pvg_r3_g3_measurement_01, kaynak yazarından ayrı testing-agent/DEV/PVG-ACL-NEG-R3-01; istenen gpt-6.2-astra/high, fiilî unknown. Root ürün/test/observer/runner kodu geliştirmez ve ölçüm çalıştırmaz. İşçi tam exact prompt/matris/kaynak okuyucularını ve bu kararı yeniden doğrular. Tek yerel Windows runtime yazıcısı; en çok iki işçi lane, paralelde yalnız salt okunur işler.

## Tek gerçek koşu

Olağan gerçek Windows hostunda mevcut Python313 -X utf8 -B ile O3/run_matrix.py yalnız BİR kez çağrılır. O3=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3. CLI --measurement-go bu dosyanın mutlak yolu, --measurement-go-sha256 commit sonrası Root'un ölçtüğü gerçek64hex, --prepared-manifest-sha256 d405684346f2a6a9fb29c1448d1d2132f319b16b9a5f5f164cf679c363dc8f71. Cwd gerçek G3-01 çalışma ağacı, shell=false ve native çocuk gizli. Dış başlatıcının argv/cwd/PID/start/end/actualexit/stdout/stderr kayıtları E/ACL-NEG-R3-G3-MEASUREMENT-01.* create-new olarak korunur. Donmuş altı dosya ve manifest değişmez.

Outer runner gerçek 22 Git değişkenini miras alır. 21 config adını yalnız kendi çocuk ortamı kopyasında kaldırır; GIT_PAGER kalır. Genuine profil/HOME yokluğu korunur; CT-only PYTHONPATH/GODEBUG, S86 private-profile veya ek env override aktarılmaz. Kurulum/indirme/feed/globalconfig/cache/profil değişmez. İşçi/runner fiziksel kaynaklar, araçlar ve tam cache ön/son kontrollerini tekrar yapar; SDK --version yalnız kendi olağan konumunda bir kezdir.

G3 c194df82d92bc55113375a0f444f2ecd7097898d/treefe451b738c06d0666cd772f56f2ba865cf7e01cf, F c97efc9b3683f90dfa09650f9be875deb9b26cfc. Matrisin sekiz gerçek scratch/çıktı yolu ve 16 sıralı stage'i NEG01→08. Her RED freshbuild0/doğru named assertion/test1/productionknown1/zeroSkip ve native/fixture cleanup; ancak sonra exact özgün RAW restore/freshbuild0/aynı named GREEN/test0/known0/zeroSkip/cleanup. PE/PDB/current sourcechecksum, gerçek RED ErrorInfo/stack ve IL bağları korunur; GREEN stack uydurulmaz. #1–4 fixture0/Mongo0; #5–8 gerçek kendi fixture create/delete/finalAbsent/Mongo0. Tam snapshot, sahipli parent/continuous retained handle/TCP/FSW ve eski tekil nesne cleanup koşulları sürer. Yalnız Y3 S1–S4 normal listener istisnası seçilir; ekstra getter/sorgu/edinim/bekleme veya bütçe artışı yoktur. Sekiz çift için tam456 süiti tekrar edilmez; F'nin tarihsel GREEN'i kendi sürümündedir.

## İlk hata ve sınır

İlk beklenmedik kaynak/pin/profil/cache/SDK/build/setup/assertion/TRX/classifier/kimlik/gap/cleanup/timeout hatasında STOP. İlk ham hata, gerçek child/observer/outer çıkışları, mevcut mutant/diff, CORE ve ayrı cleanup/secondary/final kayıtları korunur. Retry/resume/fix/sonraki vaka veya guard muafiyeti yok. Eksik hamlar açıkça bildirilir; beklenen negatif sayılmaz.

Geçerli R3 çiftleri 0/8'den başlar; eski R2 1/8 eklenmez. Salt okunur E2 ve Root sonuç değerlendirmesi sonradır. Ürün F/G3'ün teslim dalına erken entegrasyonu, stage/commit/push/PR/main merge, worktree temizliği, üretici/Unix/parentE4/Done ve gerçek hasta verisiyle operasyon bu kararla açılmaz. Kaynak hazırlığı ve mevcut tüm başarısız tarihçe değişmeden korunur.
