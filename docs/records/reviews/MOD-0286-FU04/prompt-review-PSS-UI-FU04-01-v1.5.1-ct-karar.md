CT KARARI — PSS-UI-FU04-01-P v1.5.1 inceleme kaydının koşulları
kayıt: docs/records/reviews/MOD-0286-FU04/prompt-review-PSS-UI-FU04-01-v1.5.1.md
prompt-sha256: bd221a2d8ab9314ed1de79eaf333accc56991b24a44608c4b70e6a66a1641b93
yazan: CT · Destek · 2026-12-29

Koşul 2 (çalışma ağacının yeri H5'ten farklı): kabul edildi.
- Uygulayıcının çalışma ağacı klonun içinde, `.claude/worktrees/` altında açıldı; H5 klonun dışını tarif ediyordu.
- İncelemenin ölçümü: ağacın kendi `git status` çıktısı boş kalır; 0a, 0f ve kayıt döngüsü bozulmaz. Etki yalnız klonun kendi durum çıktısında izlenmeyen klasör görünmesidir; promptta klonun temizliğini ölçen adım yoktur.
- Uygulama: v1.5.1 dosyası ve RAPOR klasörü klonun üst klasörüne yazılır (H8c ve :29'daki "üst klasör" klonun üst klasörü olarak okunur). H6 kaydına ağacın yeri ve açılış komutu yazılır.
- Ağaç yeniden açılmaz; 6. satır ve prompt-sha256 değişmez.

Koşul 1 (kaydın commit'lenmesi, gönderilmesi ve Windows'ta kapının geçmesi): kayıt bu commit'le dala girer; dal gönderimi FU04 dalı için verilmiş izinle yapılır. Kapı sonucu Windows'ta ölçülür; 0 değilse kod başlamaz.
