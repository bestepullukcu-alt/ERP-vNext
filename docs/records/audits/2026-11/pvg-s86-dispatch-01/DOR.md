# WP-0230-S86-PRODUCER-01 — yönetişim DoR

Tarih: 2026-11-25, Asia/Baku. Risk HIGH (`denetim`, `uyum`, `yetki`, `kiracı`, `gateway`); yazma yalnız yeni audit betiğidir, ürün yüzeyi değişmez. Profile B / DEV: ayrı `testing-agent` kanıt yazarı. İstenen model/çaba GPT-6.2-astra/high; fiilî çalışma zamanı bağımsız gözlenemiyorsa unknown kaydedilir.

- **Kimlik:** mevcut MOD-0230 Case Intake & Triage. Yeni WP gerçek tek üretici teslimidir. Yeni MOD/FU veya on üçüncü ürün dilimi yok.
- **Yetki:** `docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md`, status decided ve tam work_packages bağı. Kullanıcının doğrudan onayı, CT yönetimi ve ayrı yazarı kapsar.
- **Görev kaynağı:** `pvg` kayıtlı, confirmed, strict yes/sop7, baseline `c27686ff31d88e09f8aefa08796a9921e903bd22`; registry main'de yürürlükte. Kayıt profili değişmez.
- **Kapsam:** yalnız `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1`. Yazma bağımlılığı yok; tarihsel altı kabul dosyası yalnız okuma girdisidir. Hatalı eski kabulün doğrulanması bu betiğin hazırlanmasının önkoşulu sayılmaz; yeni WP'nin gerçek require kararı yine ölçülür.
- **Kaynak:** v3 PLAN/SOURCES, bağımsız final inceleme, üç eski Bash helper, scripts/run_record.py ve scripts/known_failures.py, MOD-0230 rev22 AC8/9/10/16/34. Tam plan değişmez; sayıları PASS olarak taşımak yok.
- **Doğrulama:** bu üretici tesliminde yalnız sözdizimi/izinli dosya farkı ve bağımsız sözleşme incelemesi. Yazar parse dışı ölçüm yapmaz. Sabit P'den bağımsız ölçücü Faz 0'da iki özgün eski başarılı run'ı M/rev22 kaynak/tazelik iddiasında gerçek RED görmelidir; dört ayrı yanlış gözlem hedef iddiasında reddedilir. Canlı runtime prompt'u bu RED'den sonradır.
- **İzolasyon:** ayrı temiz yönetilen worktree, kendi dalı, kesin Expected HEAD ve tek dosya yazarı; dağıtımdan önce ölçülür. Eski kirli Windows ağacına dokunulmaz. Bu yazarın portu yok.
- **Kabul ayrımı:** yazar kendi teslimini bağımsız kabul etmez. CT kararından önce ayrı inceleme. Bu WP'nin teslimi E3/E4 veya altı eski ACCEPTED'in güncel doğrulaması değildir.
- **Eksik kapılar:** yeni WP satırı/guard, gerçek require, kesin işçi ağacı, prompt kaynak paketi, HIGH bağımsız prompt incelemesi, PQG. Bu belge tek başına dağıtım izni değildir; gerçek sonuçlar ayrı kayıtlanır.

## Keşif ve kararlar

Üretim keşfi `a030929b602de0fac616f17c35641a7cec6f2c32` HEAD'inde bir kez çalıştı. Çıkış 3, rapor bütünlük kontrolü 0. `discovery-report.txt` Git-LF SHA-256 `d4a062f83ff8bce25537ffbf0bfd11352fe214515e21a5826df2958f1f047392`; rapor iç özeti `e3d2f887004350c3205cf89a49b13e9f21f646f1e9b1237b84c59562a5c9255d`. 541 ref metadata'sı raporda tutuldu; keşif kapsamı eski/yerel ref'lerle sınırlıdır. Başka makine/commit edilmemiş/kayıtsız sohbet işleri görülmedi. Ref listesi salt envanterdir, uzak güncellik kanıtı değildir.

Blueprint ve registry bulguları aynı MOD-0230 parent'ıdır. Paket bulgusu mevcut rev22 parent'ıdır; eski dallardaki künye/TBD ayrı onay veya yeni owner değildir. İsim benzeri hr-case-management Gateway kaydı farklı domain ve kapsam dışıdır. PVG5011 aynı modülün mevcut rotasıdır, yazılmaz. Görev bulgularının her biri mevcut parent/child envanteridir: PVG-M1-01/02/03 aynı modülün tarihsel keşif/işletim kayıtları; 27 WP bulgusu mevcut teslimlerdir. INTEGRATED işler referans olarak kalır; SUPERSEDED/REWORK yeniden dağıtılmaz; altı ACCEPTED'in sürüm hatası korunur; DL12 IN_PROGRESS'tir. Yeni üretici bu işlerden hiçbirinin ürün kapsamını üstlenmez. Tam sıra ve her tekil karar dağıtılacak prompt'ta rapordaki BULGU sırasıyla yer alacaktır.
