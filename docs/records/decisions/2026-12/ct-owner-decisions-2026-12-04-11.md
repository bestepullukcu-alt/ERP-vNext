# CT sahip kararları — 2026-12-04 (11) (Beste) — iade turu kusurları, MOD-0143 DL-7 paket sapmaları, kardeş ekranlar

- **Tarih:** 2026-12-04.
- **Karar veren:** Beste, sohbette seçenekli yanıtla (AskUserQuestion). Sorular sade dille ve seçeneklerin bedeliyle soruldu.
- Bu kayıt push, PR ya da merge izni değildir.
- **Kaynak:**
  - `docs/records/audits/2026-12/mod-0186-dl6/ct-canli-tur-01.md` §4.1 (dal `feature/sce/mod-0186-dl6-correlation-root`, `4f54ec3c7`)
  - `docs/records/audits/2026-12/mod-0143-dl7/ct-kabul-01.md` §5 (dal `feature/procurement/mod-0143-dl7-sod-po-invoiceable`, `6839b40d0`)

| # | Konu | Karar |
|---|---|---|
| BBB-1 | CT-T1 — iade karantina kutusu 503 (Inventory `listHoldsBySource` sunulmuyor) | **İş B açılır:** MOD-0175 FU-0175-Q5-03 iş notu yazılır, kod İş A'dan sonra sırayla. XMC-001 onayı bu karardır. |
| BBB-2 | CT-T4 — `returns_outbox` satırları `Pending` | **Tasarım gereği, kapandı.** Paket yayımcı öngörmez; olay yayımı paketin açık maddesi olarak kalır. |
| BBB-3 | Kardeş ekranlarda tüzel kişilik varsayılanı | Canlıda salt okunur ölçüldü (2026-12-04): Taşıyıcılar (MOD-0184), Hasar Talepleri (MOD-0187), Yükler (MOD-0185) "Ekle" penceresini sayfa süzgecindeki GMG yerine ilk öğeyle (AZERBAIJAN RO) açıyor. **Karar:** düzeltme MOD-0184 DL-3 ve MOD-0185 DL-3 işlerine eklenir; MOD-0187 için küçük ayrı bir düzeltme işi açılır. XMC-001 onayı bu karardır. |
| BBB-4 | MOD-0143 DL-7 AC-X14 — geçersiz karar 400 mü 422 mi | **400 kalır.** Procurement'ın genel doğrulama düzeni (MediatR `ValidationBehavior`) korunur. Paket metni ("422 `VALIDATION_FAILED`") bir sonraki revizyonda düzeltilir; kod işi yok. |
| BBB-5 | MOD-0143 DL-7 — iptal ve ret ayrı durum mu | **Tek durum yeter.** Ret de `Cancelled`'dır; `PoStatus`'a yeni değer eklenmez, MOD-0141'e dokunulmaz. Paket metni bir sonraki revizyonda hizalanır. |
| BBB-6 | Tüm MVP'lerin baştan canlı testi | **Ertelendi** ("şimdilik kalsın, daha sonra yaparız"). Önerilen biçim: MVP başına 3–5 uçtan uca akış turu. Sıra: önce iade kusurları. |
| BBB-7 | MOD-0175 FU-0175-Q5-03 (`listHoldsBySource`) kodlama yetkisi — ana paketin `approvals.tsv` satırı yok, paket FU'yu yalnız adlandırıyor | **Karar kaydı yeter.** Yetki: BBB-1 + bu kayıt + `WP-0175-Q5-03-list-holds-by-source.md`. CT notu: "onaylı paket olmadan kod yok" kuralının sahip kararıyla bilinçli istisnasıdır (AAA-2 emsali); `pack_approval.py` kırmızı kalır ve PR açıklamasında belirtilir. Kapsam yalnız iş notundaki uç nokta, testleri ve indekstir. |
| BBB-8 | FU-0175-Q5-03 dalı | Tek çalışma dalı (MVP-1 hattı); derleme, test ve sabotaj ayrık worktree'de. |
| BBB-9 | İade karantina kutusunda kapanmış / iptal edilmiş kayıtlar | **Hepsi listelenir**; durum sütunu açık olanı gösterir. |
| BBB-10 | WP-0175-Q5-03 K-10, K-11 | Öneriler kabul: canlıda iadeye bağlı kayıt çıkmazsa ayrı teşhis işi; Recall ekranına bağlama ayrı iş. Teknik sorular K-3, K-4, K-6…K-9 CT tarafından öneri yönünde kapatıldı. |
