# CT sahip kararları — 2026-12-03 (06) (Beste) — MOD-0182 DL-4 açık konuları

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "1. … kalsın 2. … evet aç". Bu kayıt kod izni değildir; KK-12 işi onaylı paket MOD-0182 kapsamında bir düzeltme dilimi olarak açılır.
- **Kaynak:** MOD-0182 DL-4 teslimi (ayrık worktree `erp-vnext-wt-0182-dl4`, HEAD `4b4704dd0`, taban `dcb3685a1`); bağımsız kod denetimi 2026-12-03 sonuç UYGUN (F-1…F-4, düşük).

| # | Konu | Karar |
|---|---|---|
| KK-11 (DL-4 açık madde 8) | Etiket Şablonları / Etiket Basımları ekranlarında sunucu tarafı CSV dışa aktarma (BL-452 emsali) | **Kalır.** İzin denetimli, 2000 satır sınırı (413), formül enjeksiyonu kaçışı (`WarehouseCsv.Cell`) denetimde doğrulandı. |
| KK-12 (DL-4 açık madde 4; denetim F-1, F-4) | zh / ar etiket kelimelerinin PDF'te İngilizce çizilmesi (yazı tipi kapsamı) ve önizlemenin PDF'ten farklı dilde görünmesi | **Ayrı düzeltme işi açılır** (MOD-0182 DL-4 FIX-01): (1) PDF yazı tipi zh / ar kapsar ya da önizleme ile PDF aynı çizilen dili kullanır ve cevapta görünür; (2) PDF indirmeye `X-Content-Type-Options: nosniff` (global değilse); (3) WP-0182-DL4 satır 201 pakete göre (gövde kaynakları 422 `LABEL_SOURCE_INVALID`, path kimlikleri 404) düzeltilir. Kod kuyruğunda MOD-0143 F-1'den sonra. |
| — (denetim F-2) | Başka şirket kaynağı: WP 404 / paket 422 | Kod paketi izliyor (422 gövde kaynakları, 404 path kimlikleri); paket WP'den üstün (Ç3). Soru kapandı; WP satırı KK-12 (3) ile düzeltilir. |
