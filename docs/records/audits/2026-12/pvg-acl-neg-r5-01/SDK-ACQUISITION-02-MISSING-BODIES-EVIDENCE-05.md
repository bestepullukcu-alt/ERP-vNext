# SDK02 — DIALOGUE F5 için eksik özgün dosyalar

**17/17 dosya bulundu.** DIALOGUE incelemesinin `read_scope.missing_references` listesindeki her kayıt E altında kendi adı ve SHA256 değeriyle eşleşti. İki öncelikli F5 dosyası aşağıdadır.

| Özgün dosya | Bayt | SHA256 |
|---|---:|---|
| VT-R5-SDK-ACQUISITION-02-SOURCE16-STATIC-ADEQUACY-01.proof.json | 6936 | 626fdc75c5b80f102c0ffd05580b54a8cee001368ecdc283d5a7b2d53f4e4d9b |
| CRT-SETMODE.webbody.txt | 5729 | 0282a898bce42a8e960eab1edbb8ecdff50fd9bdbe5f8252a66ed4b278bd6cb1 |

Kaynak liste `VT-R5-SDK-ACQUISITION-02-PROTOCOL-DIALOGUE-REVIEW-01.proof.json` 76404 B, SHA256 `23d9d027b9e4d858bcec6d2c27179471e908c59c68367946e5894db6d2589d8f`. Listede 1 doğrudan preparation kanıtı, 3 tarihsel girdi ve 13 tarihsel yeniden kullanım dosyası vardı. Üç tarihsel girdi için kaynak listede yalnız SHA256 verilmişti. Listedeki diğer 14 kaydın boyutları da doğrulandı.

Özgün gövdelerin toplamı 1474468 B. Dosyalar byte olarak kopyalandı ve her kopyanın boyutu ve SHA256 değeri doğrulandı. Eski `.webbody.txt` dosyaları çıkarılmış metin biçimindedir. `SDK02-MISSING-BODIES-EVIDENCE-05/FILES-MANIFEST-05.json` her kopyayı E içindeki özgün yoluyla eşler. Tüm eşleşmeler belirtilen yollarda bulunduğu için arşivlerde ek arama gerekmedi.

Dondurulmuş scope ZIP01 bu teslimden ayrı kalır. Salt okunur son ölçümü 3913996 B / SHA256 `2b7cefe516d0c9f8ead1205bcf88117efe8fc3c54f2f3178c54d3e2be9cc5879`. Bu ek teslim dosyaların kullanılabilirliğini doğrular. İnceleme sonucu, kaynak kabulü, GO ya da yeni çalıştırma yetkisi vermez. Git, ağ, SDK ve native çalışma yapılmadı.