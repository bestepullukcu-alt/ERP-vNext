# Source19 F5 için iki özgün dosya

DIALOGUE-01 raporunun F5 maddesinde eksik bildirilen iki dosya, belirtilen özgün konumlarından alındı. Boyutları ve SHA-256 değerleri hem kaynaktan okunduğunda hem ayrı kanıt klasörüne kopyalandıktan sonra inceleme pinleriyle eşleşti.

| Kanıt dosyası | Byte | SHA-256 |
|---|---:|---|
| STATIC-CRT-GETTER-EXPORT-01.json | 770 | d249b8a83480a0c1b598bbe0d70f4d9db7030a60f607f622e876dc29e3044a50 |
| importlib-__init__.py (kurulu Lib/importlib/__init__.py) | 4.903 | b9db2f9b696913507da9fd83ecfc1f73cf6215d4c5a5cf4b4848688a8c710dc0 |

İki özgün gövde ve kaynak yollarını içeren FILES-MANIFEST-11.json ayrı SDK02-MISSING-BODIES-EVIDENCE-11 klasöründedir. Teslim, sonraki pakette kullanılacak toplam 5.673 byte sağlar. Dondurulmuş Source19 inceleme paketinin F5 bulgusu önceki pakete aittir.
