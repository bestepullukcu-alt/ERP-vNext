# Kural: docs-path bakımının CI koşulu kapandı — 2026-12-22

PR568 başı `acee50ebbc90208a82eb6c303ef55a9d838ddad6` üzerinde40/40 kontrol,7/7 workflow ve5/5 PVG kontrolü başarıyla tamamlandı. Phase1 run51020156632/job157517842468, attempt1: gerçek filtresiz Ubuntu Debug mimari süiti261/261 başarılı,0hata,0atlama. Resmî job: https://github.com/bestepullukcu-alt/ERP-vNext/actions/runs/51020156632/job/157517842468 . CI console kanıtıdır; yayımlanmamış bir CI TRX'i varmış gibi sunulmaz.

Gerçek test edilen ağaç saf dal checkout'u değil GitHub PR merge ref'i `fa1a0575d9825bc66204444c5e8e8a184bc27c9d` idi; parents `[de4e93f3b39cae02cfb2f1d9056a54d36c1c9b33, acee50ebbc90208a82eb6c303ef55a9d838ddad6]`. CT nesneyi salt okunur fetch etti; yerel dal veya PR merge yapmadı. Test ağacının guard SHA256'sı, işçi ve CT ile aynı `e247020199034becd85baa1d86ac58cec3e814aadef9adca3c4259b351ea49b4`; CI betiği/workflow da değişmemiştir. Snapshot, commit/parent/blob kimlikleri ve kaynak baytları arşivdedir.

Ham job logu692256byte/SHA25647744f47ec8081e54da7107e18c81e0993e03f8a01b75d74d5b4ac7e885cff7d. Raw2893–2900 mimari bölümü SHA2569e9800f6e038205b3d47f4422685d7cc75f7359ca5cad547ec9926d6d66df6eb; arşivdeki excerpt tam bu baytlarla eşittir. İmzalı indirme URL'si saklanmadı; Authorization depolama isteğine aktarılmadı.

Ayrı inceleyen /root/pvg_uri_code_review_12, yeni kanıtı ve gerçek merge Git nesnesini bağımsız okuyup CR-01'i kapattı. Eski iki kod raporu ve Windows261/251/10/0 RED geçmişi değiştirilmedi. Aynı symlink/python3 case'leri Linux filtresiz süitte gerçekten geçti; bu Windows'un yerel yetki/Python ortamını onarmaz. Engellemeyen CR-02/C1 IPv6/URI kapsam sınırı açık kalır; genel RFC parser desteği iddiası yoktur. HIGH inceleme kaynak kapsamı ve tam CI koşulu, bu kesin H1 kaynak/PR CI kanıtıyla karşılanmıştır.

Bitmiş işçi worktree'si b8fb3a959 HEAD/temiz status ve CT ancestry doğrulamasından sonra normal `git worktree remove` ile kaldırıldı; force kullanılmadı. CT, main ve eski başarısız çalışma ağaçlarına dokunulmadı. Yerel işçi dalı referansı/Git commit'i ve tüm kanıt baytları korunur.

CI ve temizlik ham arşivi `CI-VERIFIED-20261222-01.zip`: SHA256 `1d5e6e2e02e4e115481fedae69e40d164f57165bdc55e5063d69bb03be7d77b4`, 117948byte, MANIFEST dahil15üye. Her üyenin byte/hash eşliği doğrulandı; CI-VERIFIED-MANIFEST.json dosyası tüm envanteri verir. İlk taramanın kapsam/limitleri ve ayrı Root yayın kararı da bu arşivdedir. Kapanış kayıtları teknik guard kaynağını değiştirmez; final metadata başının CI sonucu önceden başarılı sayılmaz.

Kuyruk yalnız VERIFIED: bu dar ortak test bakımının kaynak/CI doğrulaması. Otomatik acceptance_record ACCEPTED kapısı, WP/Module/Release Done veya gerçek işletim kabulü iddia edilmez. DL-5 ve operasyon kapısı aynı sınırdadır. Mevcut taslak PR568 için insan merge adımı ayrı kalır; CT PR/main merge yapmaz.
