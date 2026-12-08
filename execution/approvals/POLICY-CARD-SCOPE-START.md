# F-6 — onay kartı Repo Scope'u kesmez (CT-APR-01 kart v2)

Bu dosyanın main'e girdiği commit, kuralın başladığı yerdir. Kaynak: MOD-0162-FU06 bağımsız incelemesi, bulgu F-6
(`docs/records/reviews/MOD-0162-FU06/2026-12-07-7286779b.md`, `docs/crm/mod0162-fu06-pack-01` dalında): kart Repo
Scope'un yalnız ilk 30 dolu satırını işaretsiz gösteriyordu; 34 satırlık kapsamda DL-3 Web dosyaları kartta hiç yoktu.
Araç: `scripts/pack_approval.py`. Tarih değil commit sırası ölçülür.

- **Kart v2:** `pack_approval.py card` ve `row` kartı paketin Repo Scope'unun **tamamıyla** üretir; `card_sha256` bu
  kartın özetidir. Repo Scope 30 satır ya da daha kısa olan pakette kart v1 ile v2 aynı baytlardır, özet değişmez.
- **Eski satırlar (kart v1):** bu dosyayı taşımayan bir merge ile main'e girmiş onay satırı kart v1 özetiyle geçerli
  kalır; `check` o satır için kesilen satır sayısını **uyarı (F-6)** olarak yazar. Geriye dönük düşürme yoktur.
- **Yeni satırlar:** dalda bekleyen ya da bu dosyayı taşıyan merge ile main'e giren satır kart v2 özeti taşır; kart v1
  özeti (kesik kapsam) reddedilir, satır `row` ile yeniden üretilir.
- **Bu dosya silinemez:** eklendikten sonra yokluğu kuralı kapatmaz; onay geçmez.
