# PVG yerel main birleştirmesi ve inceleme hazırlığı — 2026-12-21

Yetki: `docs/records/decisions/2026-12/pvg-mod0231-0232-codex-review-selection-2026-12-21.md` içindeki doğrudan insan cevabı. Yalnız CT dalı, yerel commit ve Codex resmî/HIGH incelemeleri; push/PR ve ürün kodu yok.

Başlangıç dalı `chore/ct/pvg-ct-01`, HEAD `0c0e06095aee6e5f64bccfefda1b55fa502d4946`, çalışma ağacı temiz. `git fetch origin main` başarılı, main kesin ref `de4e93f3b39cae02cfb2f1d9056a54d36c1c9b33`. `git merge --no-edit origin/main` çakışmasız 0, yerel merge `7f49bafa6851191dd5b594592bf1ca4a84c3c6a5`; main HEAD'e ancestor, ana dalın kendisine yazılmadı. Main'den gelen başka domain dosyaları bu merge'in içeriğidir; CT tarafından o domainlerde yeni düzeltme yapılmadı.

Normal geçmiş doğrulaması:

```text
python -B -X utf8 scripts/pack_approval.py history --ref 7f49bafa6851191dd5b594592bf1ca4a84c3c6a5 --base de4e93f3b39cae02cfb2f1d9056a54d36c1c9b33
APPEND-ONLY — 7f49bafa6851191dd5b594592bf1ca4a84c3c6a5 (yalnız de4e93f3b39cae02cfb2f1d9056a54d36c1c9b33'e göre yeni)
yalnız ekleme — bozulma yok
çıkış: 0
```

Kabul kaydı, araç seçimi, iki paket ve iki NONDISPATCH istem, korunmuş test-gap listesi/manifesti, iki dar kontrol raporu ve takip güncellemesi 11 açık yol ile stage edildi. Tam staged diff 82434 bayt, SHA-256 `fe7d1820e48e61d6fb1e3ab7c4527b7f78df3a4dee5a59078a78500be993bb88`; dosya listesi ve staged blobların uygulanan kaynak baytlarıyla eşliği doğrulandı. `git diff --cached --check` 0. Yerel commit `db64dde64ec7f7a0f4681fa1ea0c61a32adaa751`.

Normal `pack_readiness.py` her iki kanonik pack için bu commit tabanında 0: sıfır engel, sıfır önemli. Bu advisory hazırlıktır, resmî inceleme veya dağıtım kapısı değildir. Normal `pack_approval.py card --deferred` iki pack için ilk onay nedeniyle HIGH ölçtü. Kart özetleri: MOD-0231 `c209f4eba2a0a4f83099241f8e3b83ecb97ab5424a87de7f9df36655e3713720`; MOD-0232 `92386cd2b996bafc753ad9b6734415d0b9ae31210b32616a4f21376d7fad78bb`.

Normal `review_zip.py build` committen üretti. İlk MOD-0231 denemesinde mevcut olmayan dört öneri metadata/test yolu nedeniyle ZIP yazılmadı; bu dosyaların koşullu gelecek yollar olduğu pack ve insan kabul kaynağından doğrulandı. İkinci teslim yalnız bu dört açık `--allow-missing` yolu kullanır; mevcut bir kanıt atlanmadı. İlk MOD-0232 ZIP'i istem/gap hazırlık girdileri eklenmeden kurulmuştu ve hiçbir inceleyene verilmedi. Teslim edilen iki ZIP'in SHA, bayt, benzersiz entry, tüm MANIFEST ve hedef pack özeti CT tarafından doğrulandı; ilk resmî istekler S-94 sırasıyla ZIP → prompt → kayıt üretildi, `5caf558b9f84349714754a42214738e347b4fb7d` ile yerelde commit edildi.

Teslim edilen exact ZIP pinleri `docs/records/reviews/MOD-0231/REVIEW-REQUEST-01.md` ve `docs/records/reviews/MOD-0232/REVIEW-REQUEST-01.md` içindedir. Ayrı, geçmişsiz inceleyenler `/root/pvg_mod0231_formal_10` ve `/root/pvg_mod0232_formal_10`; araç Codex, istenen inherited, fiilî model/effort ölçülemiyorsa unknown/unmeasured. Bu hazırlık kaydı hiçbir resmî/HIGH sonucu önceden beyan etmez.

Kişi adları TBD, operational runtime kapalı, MOD-0230 DL-5 FU03 DL-3…DL-6 koşulunda bekler. Kuyruk veya onay satırı değiştirilmedi; yeni READY/uygulama GO, ürün kodu/test uygulaması, push veya PR yok. Dış ZIP'ler repoya eklenmedi.
