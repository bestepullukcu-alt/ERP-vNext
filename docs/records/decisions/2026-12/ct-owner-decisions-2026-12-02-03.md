# CT sahip kararları — 2026-12-02 (3) (Beste) — Platform: D-25, D-22, D-27, D-23

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "önerilen sırayla ilerleyelim … 6 … bunun için bir şey yapmayalım kalsın diğerleri önerin gibi". Bu kayıt kod izni değildir; kod yalnız onaylı paketle yazılır.
- **Kaynak:** salt okunur Platform hazırlık raporu (Plan alt ajanı, origin/main `8dd65d74e`), düzeltme planı `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md` D-22, D-23, D-25, D-27; kimlik ön kontrolü `verify_module_id.py . --check-id MOD-0023-FU05` → "OK proven against Blueprint/registry".

| # | Konu | Karar |
|---|---|---|
| U-0 | Sıra | **D-25 → D-22 → D-27 (paket taslağı hemen) → D-23.** |
| U-1 | D-27 paket şekli | Yeni takip işi **MOD-0023-FU05** (ana paketin onayı yalnız §17'yi kapsar; FU01…FU04 başka dallarda kullanılmış). Kod WF-S17-DL2 main'e girdikten sonra (aynı dosyalar). |
| U-2 | Rol onaycısı | `role:{kod}`; üyelik **karar anında canlı** denetlenir (doküman onayındaki `UserHasRoleAsync` emsali); rolden çıkan kişi karar veremez (403); Auth erişilemezse reddedilir. |
| U-3 | Talep edenin yöneticisi boşsa | Pozisyon zincirinde **yukarı çıkılır** (`ReportsToPositionId`, TimeEntry emsali); kökte kimse yoksa 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`. |
| U-4 | Koşul / tutar | Sınırlı karşılaştırma (gt, gte, lt, lte, eq, in); ifade motoru yok; **döviz çevirisi yok**, para birimi uyuşmazsa başlatma reddedilir; tutmayan adım atlanır ve kayda geçer. Bağlam başlatma isteğinde verilir, değişmez saklanır, idempotency parmak izine girer. |
| U-5 | Paralel / n'de m reddi | İlk ret adımı reddeder; çoğunluk artık sağlanamıyorsa da ret; kardeş görevler iptal. |
| U-6 | PR #49 (MOD-0023-FU01, gmg-10) | **Hiçbir şey yapılmaz, kalır.** FU05 onun üstüne kurulmaz. |
| U-7 | D-22 taşıyıcısı | MOD-0041 (Logging / Monitoring) kapsamı ölçüldü: gözlemlenebilirlik ve sağlık uçları standardı (§2, §3 `/health*`) — sürüm / build bilgisi ucu bu kapsama uyar. **MOD-0041'in küçük takip işi** olarak (kimlik ön kontrolüyle); uymazsa küçük Platform WP. İlk dilim: Platform `GET` build bilgisi (`AssemblyInformationalVersionAttribute`) + Web kabuğunda gösterim; gateway rotası integration-agent ile; "dirty" çalışma ağacı bilinen sınır. |
| U-8 | D-25 | **WP-PROC-COMMON-01'e ek dilim (DL-5)**, MVP-1 hattında: `_LayoutTenantShell.cshtml` statik Procurement bloğu kaldırılır, tek kaynak dinamik menü; önce altı manifestin `RequiredPermission` değerlerinin statik bloktaki `Perms.Has` anahtarlarıyla eşitliği kanıtlanır. Main'de yapılmaz (main'de yalnız Suppliers manifesti var; altı sayfa menüden kaybolur). |
| U-9 | D-23 | Parçalı ilerler (modül kataloğu, MOD-0023 tanım okuma, MOD-0048 referans verisi, BB manifest); parçalama ve taşıyıcılar D-22'den sonra önerilir. |
