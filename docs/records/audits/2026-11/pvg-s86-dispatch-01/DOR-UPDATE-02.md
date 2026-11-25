# WP-0230-S86-PRODUCER-01 — keşif üreticisi düzeltmesi

25 Kasım 2026, Asia/Baku. Kullanıcının v3 onayı, tek dosya teslimi, roller, ürün kaynağı M/rev22 ve önceki DoR kapsamı değişmedi. Uygulama işçisi başlamadı. Kuyrukta yalnız yeni WP READY; önceki 44 satır aynen korunur.

## Ölçülen ilk sonuçlar

- Gerçek `ct_queue.py require WP-0230-S86-PRODUCER-01 --queue pvg --in-force` 09:58:56–10:13:03 UTC, çıkış 0: yeni WP dağıtılabilir. Kuyruktaki altı tarihsel kabul hatası ayrıca bildirildi; çözülmüş sayılmadı.
- Gerçek normal HIGH v1.1 `prompt_gate.py check --review` 10:13:57–10:27:19 UTC, çıkış 1. Tek ENGEL keşif raporunun üretici araç özeti. Donmuş beş dosya ve üç ref değişmedi. Ham sonuç `DISPATCH-v1.1.stdout` ve makbuzu korunur. Bağımsız metin incelemesinin UYGUN olması bu engeli geçirmedi.
- İlk keşif gerçek Windows çalışma dosyasını çalıştırdı; CRLF fiziksel araç özeti `ae87a56615f581d6b648d31cfd636e97c0e8dba9f2b759d0ca1307b73482b51a`. Git'teki aynı aracın kanonik LF özeti `72d27f77dcf4aa6c40cf6bd6c44808fe79b15c9911f4cae835da637e0763368f`. İlk `--check-report` yalnız rapor bütünlüğünü kanıtladı; üretici sürüm bağını kanıtlamadı. Eski rapor veya hash satırı değiştirilmedi.

## Kaynağı değiştirmeden yeni ölçüm

`2cf830b80758cbc8d9cceab71175d527b1910d38` Git nesnelerinden özgün `.antigravity/scripts/verify_module_id.py` ve `scripts/ct_queue.py` ham baytları depo dışı özel `CANONICAL-DISCOVERY-TOOL/` dizinine çıkarıldı. İkisi de Git ile byte/hash/size eşit. Depodaki `.antigravity/**`, guard ve Git ayarları değiştirilmedi. Bu bir shim, monkeypatch, guard gevşetmesi veya yeniden yazılmış rapor değildir. Orijinal betik gerçek CT deposunu açık mutlak kök argümanıyla taradı. Üç ortak ayrıştırıcı `kunye_fields`, `one_line`, `nul_paths` kullanılır; dış helper'ın ROOT'u tarama kaynağı olmaz.

Tek teknik tekrarın gerçek argv/exit kaydı `DISCOVERY-CANONICAL.capture.json`, Git-bayt kit tanığı `CANONICAL-TOOL-MANIFEST.json`. Yeni rapor `discovery-report-canonical.txt`: fiziksel LF SHA-256 `e2c18b979f64e88044d7d57ead24253820381cd53955c71a3514d0cba018c02e`, iç rapor özeti `43472de6a5b9de340e38af889102cf660431d7ceaf9e7b21327d1e80137002f3`. Üretici commit'i `2cf830b8`, gerçek araç özeti Git LF ile aynı. Çıkış 3, 542 ref, 36 bulgu (önceki 35 + yeni gerçek üretici işi). Yeni WP bulgusu bu teslimin kendi hazırlık kaydıdır; başka bir işi tekrar dağıtmaz. Kalan bulguların parent/child/kapsam dışı kararları korunur; yeni prompt her gerçek bulguya sırayla karşılık verir.

Yeni raporun gerçek üretim `parse_report` ve `report_contract(body, GitRepo.file)` denetimi sorun vermedi. Sonuç `DISCOVERY-CANONICAL-VALIDATION.json` içindedir; bu dar denetim tam dağıtım kapısının yerine geçmez. Yöntem ayrıca bağımsız incelendi: `DISCOVERY-METHOD-REVIEW.md`, UYGUN. Kaynak/kayıt onaylarını, kuyruk durumlarını veya kapının kabul mantığını değiştirmek gerekmedi.

## Sonraki kapı

Hazırlık belgeleri temiz işçi ağacına alınır, gerçek yeni HEAD ölçülür. v1.2 promptu yeni raporun commit'ine ve 36 gerçek karara bağlanır. Yeni tam kaynak paketi ve bağımsız HIGH inceleme kaydı ölçülür; normal `check --review` yeniden çalışır. Önceki require 0 doğru tarihsel sonuçtur; yeni normal kapı kendi gerçek require kararını tekrar verir. 0 olmadan betik yazarı başlatılmaz. Gerçek RED, runtime GREEN ve altı ardıl kabul hâlâ ölçülmedi.
