# PVG DL-5: #520 main bağımlılık güncellemesi

2026-12-09 (Asia/Baku). Kullanıcı, MOD-0021 Platform ekibinin FU03 DL-1 kodunu yazdığını ve PVG DL-5’in DL-1 main’e girip Ali açık PVG kod izni verene kadar donuk kaldığını bildirdi. İzin yalnız taslağı güncel tutmaktır; kod, push veya PR yok. DL-1 tamamlanmasını kullanıcı bildirecek; otomatik izleme başlatılmadı.

## Doğrulanan kaynak ve belge değişikliği

`git fetch origin main` ile #520 birleşmesi doğrulandı: `25dc611e635af4d6dde33274a9fc4f1d372fa1d4`, başlık “Merge pull request #520 from bestepullukcu-alt/claude/docs-mod0021-fu-pvg-audit-55f22c”; ebeveynler `a728bdab60dc62e3123166e24674187dedb3fff2` ve `2eac6de07cdd18832ba2481f147c362d0e0a0341`. Main’de FU03 status `ready-for-dev`; paket ham Git baytları SHA-256 `3dc65ab1a8c86b6f39f5d2d5d06db4f19a919e7ecff00d129c9d31bafca6e9ea`. Paket durumu PVG kod izni veya DL-1 kod teslimi değildir. Beste onay satırının ve sözleşme imzasının bağımsız kabul ölçümü yapılmadı.

Ayrı yazar `/root/pvg_dl5_dependency_note_author_05` DRAFT-02’nin yalnız 82 ve 84. satırlarını hazırladı. Root iki satırı bütünüyle okuyup kaynaklarla karşılaştırdı; diğer satırlar eşit. Tarihsel 9c5ae4953/3dc65ab1 pinleri korundu, main birleşme kanıtı ayrıca yazıldı. Eski “#520 birleşmesi bekleniyor” durumu kaldırıldı; kalan koşul DL-1’in main’e girişi VE Ali’nin açık PVG kod iznidir. Minimum başlama ile tam kabul/E5 için gereken DL-1…DL-6, imza, teslim/katalog/okuma/dağıtım kanıtları ayrımı korunur. Diğer aktör, korelasyon, TriageOutcome/Status kararları değişmedi; FIELD-LIST-02 değişmedi.

DRAFT-02: önce SHA-256 `063671482da664d80a257ad8e178226a3076768f7529c0366397af93507c981a`; sonra 24987 bayt, `a9916993e640fafa78292e4bb789e7c7f25c5ff5dae37459a661e03a31470f9e`. Konum `docs/roadmap/plans/pvg-mod0230-audit-event-v1-2026-12-08/DRAFT-02.md`. İstenen model/effort devralınan profil, fiilî unknown/unmeasured. Çalışma testi veya yeni resmî inceleme yapılmadı.

## CT main entegrasyonu ve append-only kapısı

S-99 kapsamında main, temiz kendi CT dalına yerel alındı; merge commit `18c40ce4ba77c5d62ad352ff8345e36631b0c5af`, ebeveynler `7a93cf4b36e182c4903aeca2b3620754f54cc304` ve `25dc611e635af4d6dde33274a9fc4f1d372fa1d4`. Yeni main commit’leri geldi; bunlar CT’nin yeni ürün geliştirmesi değildir. Ortak approvals.tsv ve reviews.tsv’de yalnız ekleme çakışması çıktı. Reponun `scripts/merge_append_only.py` çözücüsü gerçek stage1/2/3 bloblarıyla çalıştırıldı; main satırları önek olarak, tüm CT satırları da sıralarıyla korundu. Approvals: main163/CT162 → birleşik164 satır. Reviews: main535/CT528 → birleşik538 satır. Yeni onay/inceleme kararı üretilmedi. Diğer bütün gelen index blobları origin/main ile aynı doğrulandı. Klon için mevcut append-only merge driver ayarı yapıldı; kural dosyası değiştirilmedi.

Zorunlu `python scripts/pack_approval.py history --ref HEAD --base origin/main`, `HEAD=18c40ce4b` ve `origin/main=25dc611e6` için exit0: yalnız ekleme, yeni bozulma yok. Bu kapı ürün kabulü değildir. Ham kanıtlar writable kanıt alanındaki `pvg-dl5-dependency-note-20261209-05/merge/RECEIPT.json`, `HISTORY-RESULT.json` ve `CT-NOTE-VALIDATION.json` dosyalarındadır. Bu doğrulamadan sonra yalnız belge commit’i gelir; defterler yeniden değişmez.

Bu ortamda gh PATH’te ve bilinen kurulum yollarında bulunmadı; ayrı salt okunur yardımcı `/root/pvg_existing_gh_locator_05` de dar aramada mevcut exe bulamadı. Sürüm/auth unmeasured. Kurulum/indirme yapılmadı; #520 kanıtı mevcut Git uzak kimliğiyle alındı. Tarihçe kapısı mevcut ortamda exit0 tamamlandı; kapı değiştirilmedi veya atlanmadı.

## Durum

Bekliyor: Platform FU03 DL-1’in main’e girişi ve Ali’nin açık PVG kod izni (son durum 2026-12-09; 0 gün). DL-5 DRAFT-03 donmuş ve operasyonel kapı kapalı. Ayrı korelasyon FU’su, QPPV/okuyucu erişimi ve diğer kabul koşulları kapanmış sayılmaz. Yeni ZIP, Drive, e-posta, push veya PR yok; önceki ZIP-02 korunur. Bu tur CT’nin yeni yazdığı ürün kodu0/belge3; main’den gelen hazır değişiklikler yalnız entegre edildi. Ekranda yeni PVG davranışı yok.
