# PVG CT — yerel paket incelemeleri ve kayıtları, 2026-12-21

Kullanıcı 21 Aralık'ta main'i yalnız CT dalına yerelde alma, MOD-0231/0232'nin resmî ve HIGH incelemelerini ayrı geçmişsiz Codex ajanlarıyla yürütme ve yerel commitleri tamamlama izni verdi. Push ve PR açıkça kapsam dışındadır. Yetki: `docs/records/decisions/2026-12/pvg-mod0231-0232-codex-review-selection-2026-12-21.md`.

## Sonuç

İki resmî diyalog ve iki bağımsız HIGH son bakış tamamlandı; son exact sürümlerin dördü de **UYGUN**, açık bulgu yok. İlk iki KOŞULLU yanıt ham biçimde korunmuştur; MOD-0231'in beş ve MOD-0232'nin bir bulgusu kaynak/kimlik girdileri ve dar belge düzeltmesiyle kapandı. Bunlar çalışma testi, klinik kabul veya uygulama GO değildir.

| Paket | Son exact SHA-256 | Resmî bulgu dosyası | Ayrı HIGH bulgu dosyası |
|---|---|---|---|
| MOD-0231 Case Processing | b5a0eec6b9865b6c5175bed1a010196787ac7165ed4a402a6c2058a8a645c12c | docs/records/reviews/MOD-0231/2026-12-21-b5a0eec6-formal-02.md | docs/records/reviews/MOD-0231/2026-12-21-b5a0eec6-high-03.md |
| MOD-0232 MedDRA Coding | 63a574a4cdd8e37dfabff26ad5faccc48efecc144d511e6289d40af60c3d10f3 | docs/records/reviews/MOD-0232/2026-12-21-63a574a4-formal-02.md | docs/records/reviews/MOD-0232/2026-12-21-63a574a4-high-03.md |

Resmî inceleyenler `/root/pvg_mod0231_formal_10` ve `/root/pvg_mod0232_formal_10`; HIGH inceleyenler `/root/pvg_mod0231_high_10` ve `/root/pvg_mod0232_high_10`. Her ilk oturum geçmişsiz açıldı; yalnız S-94 prompt'u ve normal araç ZIP'i verildi. Diyalog inceleyenleri kendi kapanış turunu yeniden okudu. HIGH inceleyenler önceki bulguları, sonuçları ve CT hükmünü almadı; sık bulgu listesi verilmedi. Gerçek araç Codex; exact model/effort ölçülemediğinden ledger'da unknown/unmeasured. Yazar oturumlarından ayrılık kayıtlıdır.

Dört gerçek `pack_approval.py review-row` üretimi 0 geçti. Bulgu dosyaları satır üretiminden önce commit edildi; satırlar yalnız `execution/approvals/reviews.tsv` sonuna eklendi. Dört satırın tamamı `daa80090105d77c8f7f595b0053f90de4aae9a43` içinde kayıtlıdır. Aynı sürümlere bağlı normal row üretimi, bağımsız oturumlar, sıfır açık engel, exact pack/findings hashleri ve eski defter önekinin korunması [bütünlük kaydında](REVIEW-INTEGRITY-04.json) doğrulandı. Son kapsamlı append-only kontrolünün exact ref/taban/komut/çıkışı [HISTORY-FINAL.json](HISTORY-FINAL.json) içindedir; bu ayrı ölçümün yerine statik hash kontrolü konmadı.

## Yapılan belge düzeltmeleri

Ali'nin 14 öneri kabulü kaynak hashleriyle kayda geçti. İki pack'te owner alanı mevcut AT rolüyle hizalandı, kabul edilmiş hazırlık politikası ve teslim dilimleri işlendi. AT kişi/hesap değildir; QPPV/QA/Hukuk ve diğer kişi adları TBD. Gerçek lisans, klinik kabul veya enabler imzası türetilmedi.

MOD-0231'de tarihsel AT ataması gerçek DISC:59 kaydına, kabul kararı db64dde64 commit'i/ef8a… hashine bağlandı. Yasak yüzey kanıtı yalnız MOD-0231'in eklediği/bağlandığı source/composition sınırına netleştirildi; mevcut MOD-0230 altyapısı korundu. Eski AC/alan/izin/runtime ve birleşik dört koşullu yol tavanı değişmedi. Üretim veya test kodu yazılmadı.

Blueprint master/registry, OD-5 ve DISC sabit kaynak baytları normal inceleme ZIP'lerine eklendi. `IDENTITY-PREFLIGHT.json` güncel iki kimlik ön kontrolünün 0 sonucunu kaydeder; bu geçmiş Ağustos koşusunu yeniden kanıtlama iddiası değildir. Dar kaynak hükmü `CT-DISPOSITION-01.md`, ham ilk yanıtlar aynı dizindedir. Mevcut sık bulgu haritasında §2 kodla tutmayan iddia, §3 ölçülemeyen kabul ve §6 eksik inceleme girdisi türleri zaten bulunduğundan ortak kural dosyasına yeni tür eklenmedi.

İki gelecek istemin yalnız inceleme-durumu metadata'sı güncellendi; NONDISPATCH kalırlar. MOD-0231 DL-1 önce mevcut alan eşlemesini önerir; yeni tipler koşulludur. MOD-0232 DL-2 yalnız sözlük gerektirmeyen mevcut iki test dosyası için gelecek öneridir. Bu istemlerin normal gate/READY/ExpectedHEAD ve kayıtlı WP bağları oluşturulmadı.

## Git ve doğrulama sınırı

Dal `chore/ct/pvg-ct-01`. Başlangıç HEAD `0c0e06095aee6e5f64bccfefda1b55fa502d4946`; alınan main `de4e93f3b39cae02cfb2f1d9056a54d36c1c9b33`; çakışmasız yerel merge `7f49bafa6851191dd5b594592bf1ca4a84c3c6a5`. Merge sonrası normal history denetimi 0, ham kayıt `MERGE-AND-PREPARATION.md`. Ana dalın yerel ref'i `039877ee3bd73b46cf61581974e5b60aa9eaa3b4` değiştirilmedi. Main'den gelen başka domain değişiklikleri merge içeriğidir; CT bu alanlarda yeni düzeltme yapmadı.

Kabul/paket/istem başlangıç commit'i db64dde64; ilk istekler 5caf558b9; ham bulgular/kimlik kanıtı 583af9dd0; MOD-0231 dar düzeltmesi c82a7b043; ikinci istekler 598418cb8; resmî kapanış/HIGH istekleri ac5d77f21; resmî satırlar 6904e88a4; HIGH bulgular cacf33843; HIGH satırlar daa800901. Sonraki kapanış commit'i yalnız bu raporu/kanıtlarını ve üç takip/istem metadata dosyasını içerir; pack veya ledger sürümünü değiştirmez.

Normal pack_readiness iki kanonik pakette 0; değişen MOD-0231 son b5a0… sürümünde tekrar 0. Bu advisory kontrol onay/dağıtım kapısı değildir. Normal araç ZIP'lerinin tüm manifest/target hashleri CT ve bağımsız inceleyenlerce doğrulandı. Kaynak/çalışma ağacı diff kontrolleri ve açık yolla staging yapıldı; hook atlanmadı.

Sınırlar: yeni ürün kodu0; build/test/runtime veya klinik ölçüm yok. Approvals.tsv ve CT-QUEUE.tsv değişmedi; sürüme bağlı yeni insan paket onayı, READY, Root kod GO veya E5 yok. Operational runtime kapalı. MOD-0230 DL-5'in FU03 DL-3…DL-6 koşulu devam eder. Push/PR yapılmadı. Bu işte yeni işçi Git worktree'si oluşturulmadığından birleştirilecek/silinecek yeni işçi worktree'si yoktur.
