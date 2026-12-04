# CT araçlarının Blueprint bağımlılıkları

İki sabit paket önceki CT makbuzunda gösterilen yerel ZIP dosyalarında mevcut. Kurulum veya ağ erişimi gerekmiyor.

| Paket | Bayt | SHA-256 | Doğrulanan RECORD girdisi |
|---|---:|---|---:|
| openpyxl 3.1.5 | 250910 | 5282c12b107bffeef825f4617dc029afaf41d0ea60823bbb665ef3079dc79de2 | 194 |
| et-xmlfile 2.0.0 | 18059 | 7a91720bc756843502c3b7504c77b8fe44217c85c537d85037f0f536151b2caa | 9 |

Her ZIP'in bütün dosya özetleri, uzunlukları, METADATA kimliği ve sürümü doğrulandı. Python'un ZIP import bulucusu iki modülün kaynağını aynı arşivlerde çözdü. Bu ölçüm paketleri yüklemeden yapıldı.

**Normal CT kullanımı.** Root önce `ACL-NEG-BLUEPRINT-ARCHIVE-READ-01.json` içeriğinin SHA256'sını `3f1676a9afe9910eb5f491819a2ee1bf0b179e8051124510973b03043fe9652d` ile, ardından iki arşiv dosyasını tablodaki pinlerle doğrular. Yalnız normal CT metadata alt sürecine gönderilecek ortam sözlüğünün `PYTHONPATH` anahtarına bu makbuzdaki `child_only_PYTHONPATH` değerini verir. Eski başarılı koşudaki Python yolu `C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe`. `scripts/ct_queue.py` kendi kayıtlı `verify_module_id.load_blueprint` okuyucusuna gider. Bu okuyucu olağan `import openpyxl` ve `load_workbook(read_only=True, data_only=True)` kullanır. Tam ZIP yolları, Python yolu ve iki eski runner'ın pinleri proof dosyasında.

Önceki CT metadata ön kontrolündeki gerçek MOD-0230 doğrulama çıkışı 0. Bu tanıdaki arşiv denetiminin gerçek çıkışı 0. Güncel Blueprint, kuyruk veya gate sonucu bu görevde üretilmedi. Tarihsel altı S-5 bulgusunun GitHub doğrulaması ayrı bir koşuldur. İstenen efor HIGH, fiilî model/efor unknown/unmeasured.
