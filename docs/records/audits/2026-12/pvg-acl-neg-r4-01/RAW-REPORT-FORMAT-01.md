# Özgün keşif raporunun korunmuş biçimi

Bu tek resmî keşfin discovery-report.txt dosyasında48 ve73. satırın sonunda üreticiden gelen birer boşluk vardır. Tam rapor/footer bütünlüğü için bu özgün baytlar korunur. Normal staged diff --check bu iki satırda exit2 verir; diğer staged metinlerde exit0 zorunludur. İstisna yalnız pinli73079 bayt/34707639… raporun bu iki kesin satırıdır. Hook, imza, Git attribute, üretici veya kural değişmez; --no-verify yoktur. Bu biçim kaydı dağıtım ya da ürün kabulü değildir.
