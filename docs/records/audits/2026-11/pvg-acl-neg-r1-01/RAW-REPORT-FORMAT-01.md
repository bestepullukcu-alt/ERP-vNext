# Özgün keşif raporunun biçim bulgusu

2026-11-28 Asia/Baku, PVG CT. Normal `git diff --cached --check` actual2 yalnız yeni discovery-report.txt:48 üretici satırının sondaki tek boşluğunu işaretledi. Aynı satır önceki canonical keşif raporunda da vardır; yeni ürün veya kod whitespace hatası değildir.

Rapor üreticisinin parse_report:986–1004 sözleşmesi tam UTF-8/LF baytlarını ve report_hash:978–979 özetini okur. Satırı trim etmek özgün footer hashini bozar. Rapor44799dddbfb881c703d41822eabef940b197b8a4c81725af8b27f43f8293a6f3 ve footer05addac0cd041bed6e38bb2e3dbb9f83a9bc23331446313c8e19916e62fbb17f değiştirilmeden korunmuştur; üretim check-report actual0.

Root bu tek ham çıktı biçim bulgusunu açıkça kaydeder; diff-check0 iddia etmez. Hiçbir repo kuralı, araç, Git config/attribute, hook veya imza değiştirilmez; normal commit --no-verify kullanılmadan yapılır. Bu not ürün/test/dispatch kapısını, STOP davranışını veya ölçüm sonucunu geçirmez. İlk metadata stage/exit2 kanıtı E/ACL-NEG-STOP-R1-RECORDS-stage.json içinde korunur.
