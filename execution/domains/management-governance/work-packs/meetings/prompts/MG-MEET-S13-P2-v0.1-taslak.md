@[.antigravity/agents/orchestrator.md]
WP: MG-MEET-S13 · Prompt P2 v0.1
Repository: C:\dev\ERP-vNext · Branch: chore/ct/mg-ct-01 · Expected HEAD: d53e32dce25725ce14ef3b2077e53cc5703dbe97 · Worktree: C:/dev/ERP-vNext/.claude/worktrees/mg-ct-01
Risk: MEDIUM · §9.1 sinyalleri: yok
Görev sınıfı: ürün · Paket: execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md
İzinli yollar: frontend/Diten.Web/Resources/PageHelpResource.en.resx, frontend/Diten.Web/Resources/PageHelpResource.tr.resx, frontend/Diten.Web/Resources/PageHelpResource.fr.resx, frontend/Diten.Web/Resources/PageHelpResource.es.resx, frontend/Diten.Web/Resources/PageHelpResource.zh.resx, frontend/Diten.Web/Resources/PageHelpResource.ar.resx, frontend/Diten.Web/Resources/PageHelpResource.ru.resx, frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour-catalog.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/index.js, frontend/Diten.Web/Views/Meetings/Index.cshtml, frontend/Diten.Web/Views/Meetings/Details.cshtml, frontend/Diten.Web/tests/diten-tour-targets.test.js, frontend/Diten.Web/tests/meetings-tour.test.js
Korunan yollar: services/**, execution/**, .antigravity/**, AGENTS.md, .github/**, gateway/Diten.ApiGateway/ocelot.json, gateway/**, frontend/Diten.Web/Views/Shared/_Layout.cshtml, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/Archive/**, frontend/Diten.Web/Controllers/**, frontend/Diten.Web/Resources/SharedResource*.resx, frontend/Diten.Web/Resources/Views/**, frontend/Diten.Web/Services/**, frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour.js, frontend/Diten.Web/wwwroot/assets/js/shared/diten-help.js, frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/calendar.js, frontend/Diten.Web/wwwroot/assets/vendor/**, frontend/Diten.Web/wwwroot/assets/css/**, frontend/Diten.Web/Views/Meetings/_Filter.cshtml, frontend/Diten.Web/Views/Meetings/MinutesEditor/**, frontend/Diten.Web/tests/diten-tour.test.js, docs/**, tests/architecture/**, tests/known-failures.tsv
Kapsanan dilim: DL-13

> **TASLAK v0.1 — DAĞITIMA HAZIR DEĞİL. Bu metin kod, commit ya da dağıtım izni değildir.**
> - Kuyruk satırı `PLANNED`, `READY` değil. Kayıt satırı `origin/main`'de değil.
> - **Başlangıç noktası P1'in commit'idir; bugün bilinmez.** Repository, Branch, Expected HEAD ve Worktree, kapının iskeletinden gelir (CT dalının bugünkü ucu). Dağıtımda CT bunları işçi klasörü, işçi dalı ve P1 commit'iyle yeniden yazar. Aşağıdaki satır numaraları d53e32dc'de ölçüldü; `Details.cshtml` P1'de bir satır aldığı için orada bir kayar, CT yeniden ölçer.
> - Tek dal, tek birleştirme isteği (DL-13). Bu prompt S13'ün son prompt'udur. Sonunda CT tarayıcıda ölçer (paket satır 3315).
>
> **CT okumaları (paket yetkisi altında; paket değişmez):**
> - **K-0 — "draft" sözcüğü.** Paket §24.8 satır 1589 "draft / not approved" der. Paket düzenlenmez: özet değişir, onay düşer. Aynı paket bağlayıcı olanın onay satırı olduğunu söyler (satır 1147–1148). İşe başlarken `py -3 -I -B -X utf8 scripts/pack_approval.py check execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md` koşulur (d53e32dc: çıkış 0); çıkış 0 değilse kod yazılmaz, DUR.
> - **K-1 — iki hedef betikle çizilir; `_Filter.cshtml` değişmez.** Paket §24.8 "Files" işaret için `_Filter.cshtml`'i anar. Ölçüm: süzgeç kutusu kapalı bir `collapse`'tır (`_Filter.cshtml:7`), kapalıyken yüksekliği yoktur; görünen denetim `index.js:278–283`'ün çizdiği `dt-filter-btn` düğmesidir. Yeni düğmesi de `dt-defaults.js:1501–1508` ile `index.js:277`'den çizilir. Paket "`index.js` only if a target is drawn by script" der: `mt-create` ve `mt-filter` `index.js`'te, kalan üçü `Index.cshtml`'dedir.
> - **K-2 — `mt-invites` hedefi takvim düğmesidir.** Davet kartı `aside.mc-invites` (`Index.cshtml:65`) varsayılan liste görünümünde `d-none` kapsayıcıdadır (`:63`). `DitenTour.targetOf` (`diten-tour.js:62`) `querySelector` kullanır: gizli öğe bulunur, adım atlanmaz, balon ekranda boş bir yere düşer. Oysa aynı dosyanın `:102` yorumu "hidden control … skipped" der. Paket hedefin hangi öğe olduğunu söylemez, adı verir. `diten-tour.js` paket kapsamı dışındadır ve üç başka turu etkiler; bu yüzden değişmez. `data-tour="mt-invites"` görünümden bağımsız görünen takvim düğmesine (`Index.cshtml:34`) konur; metin "bekleyen davetler takvim görünümünün sol kartındadır" der. S13-6 ile tutarlıdır.
> - **K-3 — takvim görünümünden başlatılan tur (açık boşluk).** `?view=calendar` açıkken `[data-mc-list-section]` `d-none` olur (`calendar.js:330`): `mt-create`, `mt-filter`, `mt-list` hedefleri gizlidir ve K-2'deki aynı nedenle adım atlanmaz. Aynı şey `mtd-*` için bulunamayan toplantıda (`form.js:404–405`) ve `mtd-minutes` için iptal toplantıda (`form.js:271`) olur. Bu prompt bunu düzeltmez. Known gaps'e yazılır; karar sahibin (`diten-tour.js` değişikliği).
> - **K-4 — S13-5 için düğme de kalkar.** Bugün `Meetings/` betiklerinde hiçbir izin kontrolü yoktur (`platform.meetings.create` eşleşmesi yok), "Yeni" düğmesi herkese çizilir. UAS-001 §6 "Tıklanamayacak buton gösterilmez" der; emsal Görev Merkezi (`diten-tour-targets.test.js:102–105`). Tek değişiklik: `create` hakkı yoksa `exportButtons` metinsiz çağrılır; `dt-defaults.js:1501` düğmeyi çizmez, hedef de olmaz, tur adımı atlanır. İzin bilgisi Razor'dan veri özniteliğiyle gelir (emsal `MinutesEditor/Index.cshtml:25`), çünkü `_PermissionBootstrap` tenant kabuğunda otomatik yüklenmez. Bu görüntüleme kararıdır; yetki kararı sunucudadır.
> - **K-5 — koruma testi değişir.** `diten-tour-targets.test.js` iki yerde bugünkü üç turu sabitler (`:63`) ve her tur kodunu `navCodes`'ta arar (`:64`). `MEETINGDETAIL` için `Nav.Page` yoktur (paket "PageHelpResource only", satır 1650) ama üretimde manifest kodudur (`MeetingManifestProvider.cs:37`). Satır 64, yalnız `Nav.Page` ∪ `MeetingManifestProvider.cs`'in sayfa kodları olacak biçimde genişler; diğer sabitler gevşemez. `STATIC_PAGES` (`:38–41`) tek görünüm okur; `MEETINGS` iki dosyaya yayıldığı için ayrı test yazılır.
> - **K-6 — betik dosya başına bir kez yüklenir.** `meetings-att-fix1.test.js:27–30`. İki izin durumu için yeni test `meetings-tour.test.js` ayrı dosyadır; `index.js`'in dışa açtığı `init` ikinci durumda yeniden çağrılır.

Önce oku (sırayla):
1. execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md (§24.8 satır 1587–1651; §24.7 satır 1540; §26 DL-13 satır 4850; satır 3315)
2. AGENTS.md
3. execution/domains/management-governance/domain-config.md
4. docs/records/audits/2026-10/mg-meetings-discovery-01/RECORD.md
5. .antigravity/rules/page-help-and-keyboard.md
6. .antigravity/rules/localization-standard.md
7. .antigravity/rules/frontend-standards.md
8. .antigravity/rules/frontend-js-standard.md
9. .antigravity/rules/frontend-datatable-template.md
10. .antigravity/rules/views-organization.md
11. .antigravity/rules/unauthorized-surface-standard.md
12. .antigravity/rules/multi-tenancy.md
13. .antigravity/rules/security-jwt.md
14. .antigravity/rules/code-style.md
15. .antigravity/rules/git-safety.md
16. .antigravity/rules/docs-organization.md
17. .antigravity/rules/cross-module-change-consent.md
18. frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour.js
19. frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour-catalog.js
20. frontend/Diten.Web/wwwroot/assets/js/shared/diten-help.js
21. frontend/Diten.Web/wwwroot/assets/js/Meetings/index.js
22. frontend/Diten.Web/wwwroot/assets/js/Meetings/calendar.js
23. frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js
24. frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js (yalnız :1350 ve :1500–1512)
25. frontend/Diten.Web/Views/Meetings/Index.cshtml
26. frontend/Diten.Web/Views/Meetings/Details.cshtml
27. frontend/Diten.Web/Views/Meetings/MinutesEditor/Index.cshtml (yalnız :25)
28. frontend/Diten.Web/Services/Navigation/CurrentPage.cs
29. frontend/Diten.Web/tests/diten-tour-targets.test.js
30. frontend/Diten.Web/tests/diten-tour.test.js
31. frontend/Diten.Web/tests/meetings-att-fix1.test.js
32. frontend/Diten.Web/tests/meetings-calendar-view.test.js
33. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/SelfRegistration/MeetingManifestProvider.cs
34. docs/guides/operations/control-tower-operating-card.md

Sözleşme yüzeyleri:
- API: N/A — S13 sunucu ucu, istek ya da yanıt değiştirmez; hedefler ve tur metni istemcidedir.
- İzin: «S13-5 — For a reader without `platform.meetings.create`, the tour skips the `mt-create` step without an error.» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1632), «⚠ **Tıklanamayacak buton gösterilmez.** Yetkisiz kullanıcıya "+ Yeni" göstermek, onu» (.antigravity/rules/unauthorized-surface-standard.md:92), «data-can-write="@(Perms.Has("platform.meetings.minutes-write") ? "true" : "false")"» (frontend/Diten.Web/Views/Meetings/MinutesEditor/Index.cshtml:25), «public const string Create = "platform.meetings.create";» (services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/MeetingModels.cs:14)
- Test: «S13-4 — `diten-tour-catalog.js` registers `MEETINGS` and `MEETINGDETAIL`. Every target exists in the page» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1630), «expect(Object.keys(tours).sort()).toEqual(["MYTIMESHEET", "TIMEAPPROVALS", "WORKCENTER"]);» (frontend/Diten.Web/tests/diten-tour-targets.test.js:63), «Object.keys(tours).forEach((code) => expect(navCodes.has(code), code).toBe(true));» (frontend/Diten.Web/tests/diten-tour-targets.test.js:64), «buttons: window.DtDefaults.exportButtons(L.AddNew, { href: '/Meetings/Create' }, {» (frontend/Diten.Web/wwwroot/assets/js/Meetings/index.js:277)
- Sabotaj: «delete one `data-tour` mark, then the tour target test goes red. Delete one `Help.MEETINGS.Step3Title` in `ar`, then» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1647), «sabotaj kanıtı olmayan guard, guard değildir» (AGENTS.md:34)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/mg-meetings-discovery-01/MOD-0357-management-review-cadence.txt@4105c8167f4a1822b1c592e1a79767f55e175b2e · sha256 f541fd3109e7518ea5987df5a2bb50cda64b804d4177c1ba12a96b65d6d1fbc6
Keşif kararı 1: parent — blueprint `MOD-0357 'Management Review & Cadence'` işin kendi modülüdür; yeni kimlik açılmaz.
Keşif kararı 2: parent — SoR `management review cycles; review instances; agendas; …` sahibi MOD-0357'dir; bu dilim aynı kaydın ekranını ve yanıtını değiştirir, yeni kayıt sahibi doğurmaz.
Keşif kararı 3: parent — kimlik kaydı satırı `MOD-0357 (planned)` işin kimliğidir; `planned` durumunun eşitlenmesi iş listesi 0.2 takibindedir ve bu işi engellemez.
Keşif kararı 4: parent — `MOD-0357-management-review-cadence.md` işin onaylı paketidir; 207 ref aynı dosyanın dallardaki kopyasıdır, ayrı bir iş değildir.
Keşif kararı 5: parent — gateway `meetings` → 5057 (Platform Service) modülün var olan rotasıdır; bu iş yeni rota ve port eklemez, `ocelot.json` değişmez.
Keşif kararı 6: parent — görev `MG-MEET-S28` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 7: parent — görev `MG-MEET-S13` bu işin kendi kuyruk satırıdır.
Keşif kararı 8: parent — görev `MG-MEET-S14` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 9: parent — görev `MG-MEET-S25` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 10: parent — görev `MG-MEET-S15` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 11: parent — görev `MG-MEET-S16` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 12: parent — görev `MG-MEET-S17` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 13: parent — görev `MG-MEET-S18` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 14: parent — görev `MG-MEET-S26` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 15: parent — görev `MG-MEET-S27` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 16: parent — görev `MG-MEET-S19` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 17: parent — görev `MG-MEET-S20` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 18: parent — görev `MG-MEET-S21` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 19: parent — görev `MG-MEET-S22` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 20: parent — görev `MG-MEET-S23` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 21: parent — görev `MG-MEET-S24` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.

Hedef ajan giriş alanları (§17.4, orchestrator; tek çalışma hattı):
- **Paket ve durum:** yol yukarıda · `status: ready-for-dev` · `pack_approval.py check` çıkış 0 (d53e32dc; dağıtımda yeniden ölçülür).
- **Alan ve servis:** management-governance · Diten.Web (sunucu servisi değişmez) · `shell: tenant` · `golden_reference: compact`, `form_field_count: 11` (bu prompt liste kurmaz; `index.js` yalnız iki öznitelik ve bir koşul alır).
- **Dal:** P1'in işçi dalı; CT yazar.
- **Alt ajan zinciri (sırayla, aynı dalda):** frontend-ui-ux (işaretler, katalog, `index.js`) → l10n-agent (tur metni, 7 dil) → testing-agent (koruma, sabotaj).
- **frontend-ui-ux girdileri:** Alan ve modül Meetings · `compact` · `_LayoutTenantShell` · kolon ve süzgeç değişmez · L10n: yalnız `Tour.*`. `verify_datatable_page.py` istenmez: kolon, süzgeç, iskelet değişmez.
- **l10n-agent girdileri:** kiracı modülü, 7 dil; `PageHelpResource`; anahtarlar ve İngilizce öz NASIL'da; tam metni uygulayan yazar (paket satır 1602).
- **testing-agent girdileri:** akış DOĞRULA'da; kiracı senaryosu yok; test yeri `frontend/Diten.Web/tests/`.
- **İzin anahtarları:** yeni anahtar yok; `platform.meetings.read`, `.create`.

NE: MOD-0357 Toplantılar, S13 P2. Toplantı listesinde ve ayrıntı sayfasında "?" panelinden "Turu başlat" çalışır; `create` hakkı olmayan okuyucu "Yeni" düğmesini görmez, tur o adımı hatasız atlar. İşler:
- `diten-tour-catalog.js`: `MEETINGS` ve `MEETINGDETAIL`, sürüm 1.
- Beş liste, beş ayrıntı `data-tour` işareti.
- `Index.cshtml` ve `index.js`: `create` hakkına göre düğme ve hedef (K-4). `Index.cshtml` sayfa kodu.
- `Tour.{KOD}.Step{n}.Title|Text`: 20 anahtar, 7 dil.
- `diten-tour-targets.test.js` güncellemesi ve yeni `meetings-tour.test.js`.

Bu prompt'ta yok: `Help.*` metinleri, defter, katalog (P1, inmiş olmalı); `diten-tour.js` ve K-3 boşluğu; tutanak sayfasına sayfa kodu (S13-7 yalnız ölçüm ister); tarayıcı ölçümü (CT).

NEDEN:
- Paket §24.8 ve UXH-001 §5: "Toplantı" turu yapılan beş akıştan biridir. Tablo paket satır 1616–1619.
- "Yeni" düğmesi izinsiz çizilir: S13-5 bu yüzden bir düğme koşulu ister (K-4).

NASIL:
- **Makine yükü.** `npm ci` ve her `dotnet` komutundan önce ölç: `(Get-CimInstance Win32_Processor | Measure-Object -Property LoadPercentage -Average).Average`. 80'in üstündeyse 60 saniye bekle, yeniden ölç.
- **Ortam ön kontrolü (bir kez; SOP §20.3).**
  - `git status --short` boş; `git rev-parse HEAD` Expected HEAD; dal doğru.
  - `Test-Path frontend/Diten.Web/node_modules`. Yoksa `Push-Location frontend/Diten.Web; npm ci; Pop-Location`. `npm ci` başarısızsa DUR.
  - P1 inmiş: `Help.MEETINGS.Purpose` `PageHelpResource.en.resx`'te var, `page-help-ledger.md` başlığı 7 azalmış. Yoksa DUR.
- **Taban çizgisi.** DOĞRULA 1 ve 2'yi hiçbir dosya değişmeden koş, sonucu yaz. Kırmızıysa DUR.
- **Bayt kuralı (d53e32dc, ölçüldü).** `PageHelpResource.*.resx`: UTF-8 BOM var, LF. `diten-tour-catalog.js`, `index.js`, `Index.cshtml`, `Details.cshtml`, `diten-tour-targets.test.js`: BOM yok, LF. Hepsi sonda yeni satırla biter. Korunur.
- **`diten-tour-catalog.js`** (`CATALOG`, `:26–34`). `TIMEAPPROVALS` satırından sonra, sonuna virgül ekleyerek:
  ```js
  // /Meetings — find, view switch, filter, invitations, list. Marks in Views/Meetings/Index.cshtml; mt-create and mt-filter are drawn by Meetings/index.js.
  MEETINGS: { version: 1, targets: ['mt-create', 'mt-view-switch', 'mt-filter', 'mt-invites', 'mt-list'] },
  // /Meetings/{id} — agenda, attendees, tasks, minutes, follow-up. Marks in Views/Meetings/Details.cshtml.
  MEETINGDETAIL: { version: 1, targets: ['mtd-agenda', 'mtd-attendees', 'mtd-add-task', 'mtd-minutes', 'mtd-follow-up'] }
  ```
- **`Index.cshtml`.**
  - `:8` altına: `ViewData["PageCode"] = "MEETINGS"; // MOD-0357 S13 — the help panel / tour code, also when the menu did not load`.
  - `:30` `.mc-view-switch` grubuna `data-tour="mt-view-switch"`.
  - `:34` takvim düğmesine `data-tour="mt-invites"` (K-2).
  - `:57` `<div data-mc-list-section>` → `<div data-mc-list-section data-tour="mt-list" data-can-create="@(Perms.Has("platform.meetings.create") ? "true" : "false")">`.
- **`index.js`.**
  - `:277` `canCreate` okur: `document.querySelector('[data-mc-list-section]')?.dataset.canCreate === 'true'` (fail-closed: öznitelik yoksa düğme yok).
  - `exportButtons(canCreate ? L.AddNew : null, { href: '/Meetings/Create', 'data-tour': 'mt-create' }, { … })`.
  - `:281` `filterBtn.attr` içine `'data-tour': 'mt-filter'`.
  - `:292–295` değişmez (`?.` boş düğmede güvenli).
- **`Details.cshtml`** (P1 satırı sonrası yeniden say; d53e32dc numaraları):
  - `:81` gündem `<section class="card p-4">` → `data-tour="mtd-agenda"`.
  - `:108` katılımcı section → `data-tour="mtd-attendees"`.
  - `:93` bağlı görevler section → `data-tour="mtd-add-task"`. Düğme satırı `#taskAddRow`'a değil: o satır kapanmış toplantıda gizlidir (`form.js:278`).
  - `:35` `#btnOpenMinutes` → `data-tour="mtd-minutes"`.
  - `:39` `#btnScheduleFollowUp` → `data-tour="mtd-follow-up"`.
  - `form.js` değişmez.
- **`Tour.*` metinleri.** `Tour.MEETINGS.Step{1..5}.Title|Text`, `Tour.MEETINGDETAIL.Step{1..5}.Title|Text`. `Tour.WORKCENTER.*` biçiminde (`PageHelpResource.en.resx:147–150`), her dilde aynı sırayla. Düz metin; `DitenTour` kaçışlar.

  | Kod · adım | Hedef | Söyler (öz) |
  |---|---|---|
  | `MEETINGS` 1 | `mt-create` | Yeni toplantı oluşturma |
  | `MEETINGS` 2 | `mt-view-switch` | Liste ve takvim arasında geçiş |
  | `MEETINGS` 3 | `mt-filter` | Süzgeç: dönem, tür, düzenleyen, katıldıklarım, bağlı görev, tarih |
  | `MEETINGS` 4 | `mt-invites` | Bekleyen davetler takvim görünümünün sol kartında yanıtlanır |
  | `MEETINGS` 5 | `mt-list` | Satırdan toplantıyı açma |
  | `MEETINGDETAIL` 1 | `mtd-agenda` | Gündem maddeleri |
  | `MEETINGDETAIL` 2 | `mtd-attendees` | Katılımcılar ve yanıtları |
  | `MEETINGDETAIL` 3 | `mtd-add-task` | Toplantıdan görev oluşturma ya da bağlama |
  | `MEETINGDETAIL` 4 | `mtd-minutes` | Tutanak ayrı sayfada yazılır |
  | `MEETINGDETAIL` 5 | `mtd-follow-up` | Takip toplantısı planlama |

  S13-6 geçerlidir: kodda olmayan davranış yazılmaz, iç kod yazılmaz. İngilizce kopya yok. Metinler teslimden önce `l10n-agent` ile gözden geçirilir (paket satır 1651); değişenler Decisions'a yazılır.
- **`diten-tour-targets.test.js`** (K-5). `:63` beş kod. `:64` `Nav.Page` ∪ `MeetingManifestProvider.cs`'ten okunan sayfa kodları (`page-help-ledger.test.js:54–60` normalleştirmesi). `:75–79` `MEETINGS` ve `MEETINGDETAIL` görünüm satırlarını da ister. `STATIC_PAGES`'e `MEETINGDETAIL: ["Views", "Meetings", "Details.cshtml"]`. `MEETINGS` için ayrı test: üç hedef `Index.cshtml`'de `data-tour="…"` olarak, iki hedef `index.js`'te `'data-tour': '…'` olarak. Başka satır gevşemez.
- **`meetings-tour.test.js`** (K-6). Gerçek `index.js` ve DataTables ikizi (`meetings-att-fix1.test.js:31–54` deseni), `DtDefaults.exportButtons` casus:
  - `data-can-create="true"`: birinci argüman `L.AddNew` karşılığı, ikinci argümanda `'data-tour': 'mt-create'`.
  - `data-can-create="false"` ve öznitelik yok: birinci argüman boş.
  - Gerçek `dt-defaults.js`'in boş metinde düğme çizmediği `:1501` kaynağından ölçülür; kopya yazılmaz.
  - Gerçek `diten-tour.js` ve katalogla, sahte kütüphaneyle (`diten-tour.test.js:19–22`): `mt-create` işareti olmayan sayfada `start("MEETINGS")` hatasız çalışır, adım sayısı 4'tür. Hata günlüğü yok.
  - `Tour.MEETINGS.*` ve `Tour.MEETINGDETAIL.*` değerleri `tr…ru` dillerinde İngilizceyle aynı değil. Sabotaj: bir `fr` değerini İngilizceye eşitle → kırmızı; geri al → yeşil.
- **Test planı dondurma (SOP §20.3).** Seçenek (b): ilk hatada dur. Tek öngörülen var olan test değişikliği `diten-tour-targets.test.js`'tir (K-5). `meetings-calendar-view.test.js` ve `meetings-att-fix*.test.js` kırmızıya dönerse DUR.
- **Teslim.** Push ve PR yok. Bu prompt sahibin onayıyla dağıtılırsa aşağıdaki commit adımı commit onayıdır:
  1. DOĞRULA 1–5 temiz, sabotajlar geri alınmış.
  2. İşçi dalında tek yerel commit, P1'in üstüne. Yalnız İzinli yollar, açık yolla `git add`. Önce `git diff --cached --name-only`, `git diff --cached --stat`, `git diff --cached --check` çıktılarını rapora koy; tam içeriği `git diff --cached` ile gözden geçir.
  3. Mesaj: `feat(mg): MOD-0357 S13 P2 — Meetings tour on list and detail, data-tour marks, create button follows the permission`.
  4. CT'ye bildir ve dur (git-safety §7).
- **Satır sonu.** Rapor LF. Kod yorumları İngilizce.

YAPMA:
- Paket, `gateway/Diten.ApiGateway/ocelot.json`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, Archive ve `.antigravity/**` değişmez.
- `main`'e commit ya da push yok. Yalnız açık yolla stage (`git add -A` ve `git add .` yok). Yıkıcı git yok: `reset --hard`, `clean`, `git checkout -- <yol>`, force push, `stash`. Sabotaj geri alma elle yapılır.
- Port, kimlik, sayfa kodu ya da izin uydurma.
- Başka modülde düzeltme gerekirse dokunma: DUR ve sor (XMC-001). Diğer turların satırları, `WORKCENTER`, `MYTIMESHEET`, `TIMEAPPROVALS` değişmez.
- `diten-tour.js`, `diten-help.js`, `dt-defaults.js`, vendor dosyaları değişmez. K-3 boşluğunu `form.js` ya da `calendar.js`'e dokunarak kapatma; yaz.
- `_Filter.cshtml`'e işaret koyma (K-1). `aside.mc-invites`'e işaret koyma (K-2).
- Elle CSS seçici kurma; hedef yalnız `[data-tour="…"]` (UXH-001 §5).
- `SharedResource`, `Nav.Page.*` ekleme. `Help.*` metnine dokunma.
- `MinutesEditor/Index.cshtml`'e sayfa kodu ekleme.
- Test `skip` etme, iddia zayıflatma, kırmızı testi silme.

DOĞRULA: Komutlar çalışma ağacı kökünde, Windows PowerShell'de. Her ağır komuttan önce makine yükü ölçülür. `Web = frontend/Diten.Web/Diten.Web.csproj`. Gerekli son kanıt E3 ve tarayıcıda CT'nindir (paket satır 3315); bu prompt E2 üretir.
1. Kademe 1: `dotnet build Web -c Debug` → 0 hata (Razor derlenir); uyarı sayısı tabana göre yazılır.
2. Kademe 2: `Push-Location frontend/Diten.Web; npx vitest run tests/diten-tour-targets.test.js tests/diten-tour.test.js tests/driverjs-tour.test.js tests/meetings-tour.test.js tests/meetings-calendar-view.test.js tests/meetings-att-fix1.test.js tests/meetings-att-fix2.test.js tests/page-help-ledger.test.js tests/page-help-rule-contract.test.js tests/help-panel-v2.test.js tests/meetings-page-help.test.js; Pop-Location` → 0 kırmızı (`meetings-tour` tabanda henüz yoktur).
3. Kabul satırları: S13-4 (`diten-tour-targets` yeşil, `Tour.*` 7 dilde); S13-5 (`meetings-tour` satırları; tarayıcı CT'de).
4. Sabotaj. Her biri elle; önce ve sonra `Get-FileHash -Algorithm SHA256 <dosya>` aynı değeri verir. Kırmızı test adını yaz, geri al, yeşil.
   - `Details.cshtml`'den `data-tour="mtd-agenda"` sil → `diten-tour-targets` kırmızı (paket satır 1647).
   - `index.js`'ten `'data-tour': 'mt-filter'` sil → `diten-tour-targets` `MEETINGS` satırı kırmızı.
   - `PageHelpResource.ar.resx`'ten `Tour.MEETINGS.Step3.Text` sil → `every step's title and text exist` kırmızı.
   - `index.js`'te `canCreate ? L.AddNew : null` yerine `L.AddNew` yaz → `meetings-tour` kırmızı.
5. Kapsam ölçütleri, çıktıları rapora: `git diff --stat <Expected HEAD>` yalnız İzinli yollar; `git ls-files --others --exclude-standard` yalnız İzinli yollar; `git diff <Expected HEAD> -- services gateway execution .antigravity docs frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour.js frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js` boş; `git diff --check` temiz. Resx: `git diff --numstat <Expected HEAD> -- frontend/Diten.Web/Resources/PageHelpResource.*.resx` silme sütunu 0.

**CT kabul adımı (işçi koşmaz, sonuç DL-13 E3 kanıtıdır; paket satır 3315):**
- S13-5: tarayıcıda yalnız `platform.meetings.read` tutan kullanıcı: "Yeni" yok, tur 4 adım, konsolda hata yok.
- S13-7: `/Meetings/{id}/Minutes` panelindeki `data-page-code` ölçülür ve kayda yazılır. Kod okuması (d53e32dc): sayfa kodu yazılmadığı için `CurrentPage.Match` `MEETINGS` verir, `MEETINGDETAIL` değil.
- S13-8: sahip kontrol listesinin üç satırı: Enter kaydeder (bu sayfalarda yan panel yok; form sayfası ölçülür), "?" metni doğru, tur baştan sona çalışır. Listeden ve ayrıntıdan, ≥ `md` genişlikte, en az `en`, `tr`, `ar` (RTL).
- Denied sayfada yardım ve tur yok (`CurrentPage.MarkAccessDenied`).

Durma koşulları:
- Worktree HEAD, dal ya da temizlik beklenenden farklı.
- `pack_approval.py check` çıkış 0 değil. P1 inmemiş.
- Taban kırmızı, `npm ci` ya da `dotnet build` ortam yüzünden başarısız.
- Ölçülen satırlar bu prompt'taki öğeyle eşleşmiyor ve eşleme net değil.
- `data-can-create` eklemek `meetings-calendar-view` ya da başka bir Meetings testini kırıyor ve onarım iddia zayıflatmadan olmuyor.
- Herhangi bir hedefin `diten-tour.js` değişmeden gösterilemediği K-3 dışında yeni bir durum.
- Bir dilde terim belirsiz: DUR, sor.
- İzinli yolların dışına çıkmak ya da başka modülde düzeltme gerekiyor (XMC-001).
- 15 dakika boyunca işlemci yükü 80'in altına inmiyor.

Rapor formatı: SOP §22 yapılandırılmış rapor.
- Başlıklar: Agent Verdict · Branch / HEAD · Worktree status · Changed files · Golden/Contract flow · Sub-flows · Failure paths · Tests · Persistence evidence · Security/RBAC/Tenant evidence · Audit/Evidence · Observability · Migration/Rollback · Decisions · Blockers · Known gaps · Out-of-scope changes.
- Tests: taban ve son sayılar; yeni satırlar için dosya:satır; değişen `diten-tour-targets` satırları (önce / sonra iddia); sabotajlarda kırmızı test adları ve özet değerleri.
- Decisions: metin tercihleri. Sahip ve CT kararları buraya yazılmaz, yalnız anılır.
- Known gaps, en az: K-3 (gizli hedefte adım atlanmaz; `diten-tour.js:62` ile `:102` yorumu çelişir); tarayıcı ölçümü CT'de; S13-7 kod okumasıyla `MEETINGS`; tutanak sayfası `MEETINGS` yardımını gösterir.
- Her iddia için yol:satır ya da komut çıktısı verilir. Ölçmediğini yaz.

Senin PASS'in kapanış değildir; kabul CT'nindir.
