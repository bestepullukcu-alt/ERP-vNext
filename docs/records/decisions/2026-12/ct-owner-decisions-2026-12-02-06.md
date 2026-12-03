# CT sahip kararları — 2026-12-02 (6) (Beste) — MOD-0023-FU05 r3 incelemesi, MOD-0188 r5b incelemesi, 3D rampa katmanı

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette (MDM bağı: "tamam"; TimeEntry / Tasks: "bu sayfa Ali'nin sayfası ona bilgi gönderelim, Platform tarafında ama Ali yaptı"; bağlam daraltması: "tamam"; MOD-0188: "önerin gibi"; rampa katmanı: "(a) böyle yapalım"). Bu kayıt kod izni değildir.
- **Kaynak:** bağımsız incelemeler `docs/records/reviews/MOD-0023/2026-12-02-0b19c432.md`, `docs/records/reviews/MOD-0188/2026-12-02-7a76d535.md`; MOD-0178-FU02 mockup turu.

| # | Konu | Karar |
|---|---|---|
| CC-1 | FU05 — MDM güvenilir tüketici bağı (ApprovalTaskId / TaskStatus) | DL-5 kapısı: çok görevli v2 tanım, ilgili tüketici paketi bu bağı gevşetmeden o tüketicinin güvenilir şablonuna bağlanamaz. MDM tarafı Ali'ye sorulur (XMC-001). BB-3 aynen kalır; iptal ve terminal kanıtında görev kimliğinin bilinen görevden farklı olabileceği açıkça yazılır. |
| CC-2 | FU05 — TimeEntry / Tasks tek görev varsayımı | Bu ekranlar Platform'da ama Ali'nin işi: **Ali'ye bilgi gönderilir** (XMC-001). Pakette risk ve öneri (bu şablonlarda paralel ve rol adımı şimdilik yasak) yazılır; uygulanması Ali'nin cevabına bağlı açık karar olarak kalır. |
| CC-3 | FU05 — genel (elle) başlatmada bağlam | Hiç kabul edilmez (400); U-4'ün genel yoldaki saklama / parmak izi kısmı bu kararla daraltıldı. Bağlam yalnız güvenilir tüketici başlatmasından gelir. |
| CC-4 | MOD-0188 — haftaya bağlanamayan hariç satır (R5b-2) | Böyle satır içeren batch'in bütün beyan haftaları `IncompleteAcceptance`. |
| CC-5 | MOD-0188 — çözen kişinin onayı | Dört göz: satırı hariç tutan, aynı batch'i onaylayamaz (işleyici + store süzgeci). |
| CC-6 | MOD-0188 — düzeltme yüklemesi (R5b-1) | **Şimdi r5c'ye eklenir:** düzeltme yüklemesi yalnız hariç tutulmuş satırları tamamlar; eksikler tamamlanınca hafta `Verified*` olabilir ve tahmin yeniden açılır. |
| CC-7 | MOD-0178-FU02 — rampa ve sevkiyat katmanı | Ayrı dilim (DL-5); #475 olduğu gibi onaya gider. Forklift / canlı konum kapsam dışı (O-4). Mockup daha kurumsal görünecek; çim ve ağaç yok. |
