# CT sahip kararları — 2026-12-02 (1) (Beste)

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "1,2,3 önerilerin gibi". Bu kayıt kod izni değildir.
- **Kaynak:** D-28 düzeltmesi (worktree `erp-vnext-wt-d28`, commit `e667db5c5`, MOD-0176 Expiry / FEFO).

| # | Konu | Karar |
|---|---|---|
| N-1 | FEFO-BUNDLE sözleşmesi (FROZEN) 1.3.0 → **1.4.0**, yalnız ekleme: `UserRef` isteğe bağlı `name` | **Onaylandı** (sözleşme sahibi MOD-0176, merkez). Paket §4.2 `ChangedBy {userId, name}`; emsal RECALL 1.8.0. Ad merkezi denetim kuyruğunun işlem anındaki adından okunur (WP-MVP1-NAMES1 kalıbı); okuyanın `auth.users.lookup` izni gerekmez. Ad yoksa alan gönderilmez. |
| N-2 | Aynı belirtinin öteki Expiry yüzeyleri (istisna olayları, sorumlu, açan / çözen / kapatan; kanıt dışa aktarma kaydı; Kanıt Paketi önizlemesi `policyChanges`) | **Düzeltilir**, ayrı küçük iş **D-28b** (aynı kalıp). |
| N-3 | Ad yokken gösterim | Karantina D-KAR-1 biçimine hizalanır: "Bilinmeyen kullanıcı", kimlik yalnız ipucunda (`expiry-ui.js`); D-28b içinde. |
