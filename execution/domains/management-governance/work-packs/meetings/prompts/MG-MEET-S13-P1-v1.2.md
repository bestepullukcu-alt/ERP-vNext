@[.antigravity/agents/orchestrator.md]
WP: MG-MEET-S13 · Prompt P1 v1.2
Repository: C:\dev\ERP-vNext · Branch: feature/mg/mod-0357-s13-help · Expected HEAD: 8551d1fcd83004bf949603e76ea095ac6676934f · Worktree: C:/dev/ERP-vNext/.claude/worktrees/mg-s13-01
Risk: LOW · §9.1 sinyalleri: yok
Görev sınıfı: ürün · Paket: execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md
İzinli yollar: frontend/Diten.Web/Resources/PageHelpResource.en.resx, frontend/Diten.Web/Resources/PageHelpResource.tr.resx, frontend/Diten.Web/Resources/PageHelpResource.fr.resx, frontend/Diten.Web/Resources/PageHelpResource.es.resx, frontend/Diten.Web/Resources/PageHelpResource.zh.resx, frontend/Diten.Web/Resources/PageHelpResource.ar.resx, frontend/Diten.Web/Resources/PageHelpResource.ru.resx, frontend/Diten.Web/Services/Help/PageHelpCatalog.cs, frontend/Diten.Web/Views/Meetings/Create.cshtml, frontend/Diten.Web/Views/Meetings/Edit.cshtml, frontend/Diten.Web/Views/Meetings/Details.cshtml, frontend/Diten.Web/tests/meetings-page-help.test.js, docs/roadmap/backlog/page-help-ledger.md, frontend/Diten.Web/tests/page-help-ledger.test.js
Korunan yollar: services/**, execution/**, .antigravity/**, AGENTS.md, .github/**, gateway/Diten.ApiGateway/ocelot.json, gateway/**, frontend/Diten.Web/Views/Shared/_Layout.cshtml, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/Archive/**, frontend/Diten.Web/Controllers/**, frontend/Diten.Web/Resources/SharedResource*.resx, frontend/Diten.Web/Resources/Views/**, frontend/Diten.Web/Services/Navigation/**, frontend/Diten.Web/wwwroot/assets/js/shared/**, frontend/Diten.Web/wwwroot/assets/js/Meetings/**, frontend/Diten.Web/wwwroot/assets/vendor/**, frontend/Diten.Web/wwwroot/assets/css/**, frontend/Diten.Web/Views/Meetings/MinutesEditor/**, frontend/Diten.Web/tests/page-help-rule-contract.test.js, frontend/Diten.Web/tests/help-panel-v2.test.js, frontend/Diten.Web/tests/diten-tour-targets.test.js, docs/records/**, tests/architecture/**, tests/known-failures.tsv
Kapsanan dilim: DL-13

> **v1.2. Sahibin başlatma sözüyle dağıtılır; bu metin tek başına kod ya da dağıtım izni değildir.**
> - Agent Lane: MG-S13-DEV-01 (DEV). Model · Effort (istenen): claude-sonnet-5-5 · medium.
> - Parça S13 tek dal, tek birleştirme isteğidir (DL-13). İki prompt ara adımdır; bu prompt sonunda tur yoktur (P2).
>
> **CT okumaları (paket yetkisi altında; paket değişmez):**
> - **K-0 — "draft" sözcüğü.** Paket §24.8 satır 1589 "draft / not approved" der. Paket düzenlenmez: özet değişir, onay düşer. Aynı paket bağlayıcı olanın onay satırı olduğunu söyler (satır 1147–1148). İşe başlarken `py -3 -I -B -X utf8 scripts/pack_approval.py check execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md` koşulur (d53e32dc: çıkış 0, "onaylı — HIGH"); çıkış 0 değilse kod yazılmaz, DUR.
> - **K-1 — üç görünüm satırı pakette yok, ama şart.** Paket §24.8 "Files" `Create.cshtml` ve `Edit.cshtml`'i anmaz, `Details.cshtml`'i yalnız işaret için anar. Ölçüm: `DynamicModuleMenuViewComponent.cs:184–187` yalnız menüdeki sayfaları eşler; bu üç sayfa `IsNavigationVisible: false`'tır (`MeetingManifestProvider.cs:98, 109, 120`). `CurrentPage.Match` en uzun öneki seçtiği için üç adres de bugün `MEETINGS`'e düşer. Görünümde kod yazılmazsa `Help.MEETINGCREATE.*`, `Help.MEETINGDETAIL.*` ve `Help.MEETINGEDIT.*` hiç gösterilmez ve S13'ün "yedi sayfa" sözü tutmaz. Bu yüzden her görünüme tek satır eklenir (emsal `Views/Traceability/Lots/Create.cshtml:8`). Başka değişiklik yoktur.
> - **K-2 — düzenleme sayfasında katılımcı yok.** Paket tablosu `MEETINGEDIT` amacını "Change time, place or people" diye verir. Ölçüm: katılımcı bölümü yalnız oluşturmada görünür (`_Form.cshtml:93–94`, `form.js:87`), katılımcılar ayrıntı sayfasında yönetilir (`Details.cshtml:113`). İptal düğmesi de ayrıntı sayfasındadır (`Details.cshtml:41`). S13-6 ("kodda olmayan davranış yazılmaz") ve "the reviewer checks each step against the page" bağlayıcıdır: metin, kişilerin ve iptalin ayrıntı sayfasından yapıldığını söyler.
> - **K-3 — `MEETINGEDIT → MEETINGDETAIL` satırı ekranda çizilmez.** `PageHelpCatalog.RelatedFor` (`:101–105`) yalnız menüdeki sayfayı listeler; `MEETINGDETAIL` menüde değildir, adresi `{id}` taşır. Paket satırı yazılır (S13-3: `Help.MEETINGEDIT.Related.MEETINGDETAIL` 7 dilde), ama kart boş kalır. Rapora yaz; `RelatedFor` değiştirilmez.
> - **K-4 — panel başlığı.** Üç gizli sayfada `Nav.Page.{KOD}` yoktur (`SharedResource.en.resx:958–965`). Panel başlığı `Help.Panel.Title` yedeğine düşer (`_PageHelpPanel.cshtml:46`). Paket "7 languages: `PageHelpResource` only" der (satır 1650); emsal: `LOTDETAILS` da aynı. `Nav.Page.*` eklenmez.
> - **K-5 — iç atıf ekrana yazılmaz.** Paket tablosundaki "BL-536" ve "S14's honest note" iş notudur. Ekran metninde `BL-`, `MOD-`, `S13` gibi iç kod ya da `§` olmaz. `MEETINGTYPES` adım 4 S14 inmeden de inince de doğru olacak biçimde yazılır: bayraklar türe kaydedilir; bugün toplantının işleyişini değiştirmez. "Yanındaki nota bakın" denmez, çünkü S14 bu parçadan önce inmeyebilir.
> - **K-6 — tablo ve dosya.** Adım ikonları NASIL'daki tabloda sabittir; hepsi depoda ölçülmüştür. Yeni test dosyası `frontend/Diten.Web/tests/meetings-page-help.test.js` paket dosya listesinde yoktur; korumayı üretim dosyasından ölçmek için gereklidir. Var olan dört koruma değişmez.

Önce oku (sırayla):
1. execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md (§24.8 satır 1587–1651; §24.7 satır 1540; §26 DL-13 satır 4850; satır 3315)
2. AGENTS.md
3. execution/domains/management-governance/domain-config.md
4. docs/records/audits/2026-10/mg-meetings-discovery-01/RECORD.md
5. .antigravity/rules/page-help-and-keyboard.md
6. .antigravity/rules/localization-standard.md
7. .antigravity/rules/dynamic-localization-standard.md
8. .antigravity/rules/frontend-standards.md
9. .antigravity/rules/views-organization.md
10. .antigravity/rules/unauthorized-surface-standard.md
11. .antigravity/rules/multi-tenancy.md
12. .antigravity/rules/security-jwt.md
13. .antigravity/rules/code-style.md
14. .antigravity/rules/git-safety.md
15. .antigravity/rules/docs-organization.md
16. .antigravity/rules/cross-module-change-consent.md
17. frontend/Diten.Web/Services/Help/PageHelpCatalog.cs
18. frontend/Diten.Web/Services/Navigation/CurrentPage.cs
19. frontend/Diten.Web/Views/Shared/_PageHelpPanel.cshtml
20. frontend/Diten.Web/tests/page-help-ledger.test.js
21. frontend/Diten.Web/tests/page-help-rule-contract.test.js
22. frontend/Diten.Web/tests/help-panel-v2.test.js
23. frontend/Diten.Web/Views/Meetings/Index.cshtml
24. frontend/Diten.Web/Views/Meetings/_Filter.cshtml
25. frontend/Diten.Web/Views/Meetings/_Form.cshtml
26. frontend/Diten.Web/Views/Meetings/Details.cshtml
27. frontend/Diten.Web/Views/Meetings/MeetingTypes/_Form.cshtml
28. frontend/Diten.Web/Views/Meetings/Series/_Form.cshtml
29. frontend/Diten.Web/Views/Meetings/Report/Index.cshtml
30. frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js
31. frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.en.resx
32. frontend/Diten.Web/Resources/Views/Meetings/Report/MeetingReportIndex.en.resx
33. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/SelfRegistration/MeetingManifestProvider.cs
34. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/BackgroundJobs/MeetingSeriesSweepJob.cs
35. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Services/MeetingIcsBuilder.cs
36. docs/guides/operations/control-tower-operating-card.md

Sözleşme yüzeyleri:
- API: N/A — S13 sunucu ucu, istek ya da yanıt değiştirmez; yalnız durağan metin, katalog satırı ve görünümde sayfa kodu ekler.
- İzin: «**L10n.** 7 languages: `PageHelpResource` only. **Permissions:** none new. **Tenant isolation:** not applicable» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1650), «A related page the reader cannot open is not shown (menu permission rule).» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1629), «&& (string.IsNullOrWhiteSpace(page.RequiredPermission) || holds(page.RequiredPermission!)))» (frontend/Diten.Web/Services/Help/PageHelpCatalog.cs:103)
- Test: «S13-1 — `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}` and `.Step{n}Title` (1 ≤ n ≤ 5, no gaps) exist for the» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1624), «S13-2 — The seven ledger rows are removed and the header ceiling is lowered by exactly 7 (246 → 239 at» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1626), «expect(tenantRows.length, "tenant rows ≠ the header's count").toBe(ceiling.tenant);» (frontend/Diten.Web/tests/page-help-ledger.test.js:223), «test("every catalog row has its reason text in every language the page owes", () => {» (frontend/Diten.Web/tests/page-help-rule-contract.test.js:84)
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
- **Alan ve servis:** management-governance · Diten.Web (sunucu servisi değişmez) · `shell: tenant` · `golden_reference: compact`, `form_field_count: 11` (bu prompt liste ya da form kurmaz).
- **Dal:** işçi dalı; CT yazar. AGENTS §9 biçimi `feature/mg/mod-0357-…`.
- **Alt ajan zinciri (sırayla, aynı dalda):** l10n-agent (metin, 7 dil) → frontend-ui-ux (katalog satırları, üç görünüm satırı, defter) → testing-agent (yeni koruma, sabotaj).
- **l10n-agent girdileri:** kiracı modülü, 7 dil; dosyalar `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx`; `SharedResource` değil. Anahtar listesi NASIL tablosundan türer; İngilizce özet paket tablosundadır, tam metni uygulayan yazar (paket satır 1602). Bilinmeyen çeviride sor, İngilizce bırakma.
- **testing-agent girdileri:** akış ve beklenti DOĞRULA'da; kiracı senaryosu yok (durağan metin); test yeri `frontend/Diten.Web/tests/`.
- **İzin anahtarları:** yeni anahtar yok. Var olan: `platform.meetings.read`, `.create`, `.update`, `.types-manage`, `.series-manage`, `.read-all`.

NE: MOD-0357 Toplantılar, S13 P1. Yedi toplantı sayfasının "?" panelinde sayfanın ne işe yaradığı, kimin kullandığı ve adım adım nasıl kullanıldığı 7 dilde görünür; ilgili sayfa bağlantıları çizilir. İşler:
- `PageHelpResource` 7 dil: yedi kod için `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}`, `.Step{n}Title`, `.Related.{REL}`.
- `PageHelpCatalog`: ilgili sayfa satırları ve adım ikonları.
- `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`: tek satır sayfa kodu (K-1).
- Borç defteri: yedi satır çıkar, tavan 246 → 239.
- Yeni koruma: `meetings-page-help.test.js`.

Bu prompt'ta yok: tur, `data-tour` işaretleri, `Tour.*` metinleri, `Index.cshtml`, `index.js`, tarayıcı ölçümü (P2).

NEDEN:
- Paket §24.8 ve iş listesi A7: kullanıcı önce sayfayı anlar (`Help` kullanım öncesidir). §24.7 sıra 2, bağımlılık yok.
- UXH-001 §1: her sayfa kendi metnini taşır ya da defterde adıyla durur; bu yedi sayfa bugün defterdedir (`page-help-ledger.md:134–140`).
- Sahip kuyruk onayı metni kod izni değildir.

NASIL:
- **Makine yükü.** Her `dotnet build`, `dotnet test` ve `npm ci` komutundan önce ölç: `(Get-CimInstance Win32_Processor | Measure-Object -Property LoadPercentage -Average).Average`. 80'in üstündeyse 60 saniye bekle, yeniden ölç. Çözüm geneli `dotnet test` yok.
- **Ortam ön kontrolü (bir kez, test bütçesinden önce; SOP §20.3).**
  - `git status --short` boş; `git rev-parse HEAD` Expected HEAD; dal doğru.
  - `Test-Path frontend/Diten.Web/node_modules`. Yoksa `Push-Location frontend/Diten.Web; npm ci; Pop-Location`. Ölçüm (d53e32dc, bu klasör): `node_modules` yok, yani ilk koşuda `npm ci` gerekir. `npm ci` başarısızsa DUR.
- **Taban çizgisi (hiçbir dosya değişmeden).** DOĞRULA 1 ve 2'yi koş, sonucu yaz. Aşağıdaki dört kodlu kırmızı dışında taban kırmızıysa kod yazma, DUR.
- **Başka modülün dört sayfası (sahip sözü «Sahipli listeye ekle», 2026-11-01; XMC-001).** `CAPACITYPLANS`, `CAPACITYPLANDETAILS` (MOD-0192 Kapasite) ve `SANDOPPLANS`, `SANDOPPLANDETAILS` (MOD-0190 S&OP) ne yardım metninde ne defterde var; `page-help-ledger.test.js:167` tabanda bu yüzden kırmızı. Taban koşusunda listenin tam bu dört kod olduğunu ölç; başka kırmızı ya da farklı liste varsa DUR. Sonra yalnız `page-help-ledger.test.js` değişir, MOD-0188 listesi (`:146–149`, `:170–178`) deseninde:
  - `MAIN_SYNC_4_PAGE_KEYS` altına `MAIN_SYNC_5_PAGES` ve `MAIN_SYNC_5_PAGE_KEYS`: dört kod, `owner: SCE` (`main-sync-owners.js:12`), `why` bu dosyada sabit `"başka modülün sayfası; yardım metni sahibinin işi (XMC-001)"`.
  - `:165–166` süzgecine `&& !MAIN_SYNC_5_PAGES[code]`.
  - Yeni test: anahtarlar pine eşit, her satır bu sahip ve gerekçede, metni yazılan ya da artık olmayan ya da defterde bulunan kod kırmızı (liste yalnız küçülür).
  - Bu sayfaların metni, kodu, defter satırı ve defter tavanı değişmez. Sabotaj: pine beşinci kod ekle → yeni test kırmızı; geri al → yeşil.
- **Bayt kuralı (d53e32dc, ölçüldü).** `PageHelpResource.*.resx`: UTF-8 BOM var, satır sonu LF, sonda yeni satır var. `page-help-ledger.md`, `PageHelpCatalog.cs`, üç görünüm: BOM yok, LF, sonda yeni satır. Bu üçü korunur. Düzenleyici BOM'u düşürür ya da CRLF yazarsa bütün dosya fark olur. `git diff --stat` her resx için yalnız ekleme göstermelidir (silme 0). Var olan hiçbir anahtar sıralanmaz, yeniden biçimlenmez.
- **Resx biçimi** (`PageHelpResource.en.resx:213` örneği): `<data name="…" xml:space="preserve">`, alt satırda dört boşlukla `<value>…</value>`, alt satırda `</data>`. Bütün yeni anahtarlar her dilde aynı sırayla `</root>`'tan hemen önce eklenir. `&`, `<`, `>` kaçışlanır. Metin düz metindir; HTML olmaz.
- **Anahtar tablosu.** Her dilde tam olarak bu küme; `Immediate` yazılmaz.

  | Kod | Adım | `Step{n}Title` (İngilizce öz, paket tablosu) · ikon | `Related` · ikon |
  |---|---|---|---|
  | `MEETINGS` | 5 | Find a meeting `bx-filter-alt` · Switch to the calendar `bx-calendar` · Answer invitations `bx-envelope` · Create a meeting `bx-plus-circle` · Open a meeting `bx-show` | `MEETINGTYPES` `bx-purchase-tag` · `MEETINGSERIES` `bx-repeat` · `MEETINGREPORT` `bx-bar-chart-alt-2` · `WORKCENTER` `bx-task` |
  | `MEETINGCREATE` | 5 | Choose the type `bx-purchase-tag` · Set the time `bx-calendar` · Invite people `bx-user-plus` · Place or link `bx-map-pin` · Save `bx-save` | `MEETINGS` `bx-calendar` · `MEETINGTYPES` `bx-purchase-tag` |
  | `MEETINGDETAIL` | 5 | Agenda `bx-list-ul` · Attendees and answers `bx-group` · Open a task from the meeting `bx-task` · Write the minutes `bx-file` · Schedule the follow-up `bx-calendar-plus` | `MEETINGS` `bx-calendar` · `MEETINGREPORT` `bx-bar-chart-alt-2` |
  | `MEETINGEDIT` | 3 | Change the time `bx-calendar` · Change place or description `bx-map-pin` · Cancel instead of delete `bx-x-circle` | `MEETINGDETAIL` `bx-show` |
  | `MEETINGTYPES` | 4 | Create a type `bx-plus-circle` · Agenda template `bx-list-ul` · Default action task type `bx-task` · Flags `bx-toggle-right` | `MEETINGS` `bx-calendar` |
  | `MEETINGSERIES` | 4 | Create a series `bx-plus-circle` · Frequency and lead time `bx-time-five` · Follow-up chaining `bx-git-branch` · Background generation `bx-history` | `MEETINGS` `bx-calendar` · `MEETINGTYPES` `bx-purchase-tag` |
  | `MEETINGREPORT` | 5 | Choose the period `bx-calendar` · Read the tiles `bx-grid-alt` · Decisions `bx-check-double` · Action register `bx-list-check` · Export `bx-download` | `MEETINGS` `bx-calendar` |

  Toplam 89 anahtar, dil başına; 7 dilde 623 değer. Görev Merkezi'nin kodu `WORKCENTER`'dır (`WorkAggregationManifestProvider.cs:44`).
- **`PageHelpCatalog.cs`.** `Related` sözlüğüne (`:18–24`) ve `StepIcons` sözlüğüne (`:27–81`) satırlar, var olan biçimde: `["MEETINGS"] = [new("MEETINGTYPES", "bx-purchase-tag"), …],`. `page-help-rule-contract.test.js:42` bu biçimi kaynaktan okur; başka biçim koruma dışında kalır. Yalnız kaynak sözlükleri değişir, yöntemler değişmez. Yorum İngilizce: `// MOD-0357 S13 (UXH-001): the seven Meetings pages — one icon per step, the same count as Help.{CODE}.Step{n}`.
- **Görünümler (K-1).** Üç dosyada `Layout = "_LayoutTenantShell";` satırının hemen altına, birebir:
  - `Create.cshtml`: `ViewData["PageCode"] = "MEETINGCREATE"; // MOD-0357 S13 (UXH-001): the "?" panel shows THIS page's help (a child route never borrows its parent's)`
  - `Edit.cshtml`: aynı yorumla `"MEETINGEDIT"`.
  - `Details.cshtml`: aynı yorumla `"MEETINGDETAIL"`.
- **Defter.** `page-help-ledger.md`:
  - Satır 5 `kiracı 246` → `kiracı 239`. Satır 30 `## Kiracı sayfaları (246)` → `(239)`.
  - Satır 134–140 silinir: `MEETINGCREATE`, `MEETINGDETAIL`, `MEETINGEDIT`, `MEETINGREPORT`, `MEETINGS`, `MEETINGSERIES`, `MEETINGTYPES`. Satır numaraları d53e32dc'de ölçüldü; işçi tabanında sayı farklıysa kendi tabanından hesapla, farkı rapora yaz (S13-2: "recompute against the slice's own base").
  - Başka satır değişmez.
- **Metin doğrusu: kodda olanı yaz (S13-6).** Her adım sayfayla karşılaştırılır. Ölçülen noktalar (d53e32dc):
  - `MEETINGS`: düzenlediğin ya da katıldığın toplantılar; "View All Meetings" (`MeetingManifestProvider.cs:86`) tutan herkes tümünü görür. Süzgeç alanları `_Filter.cshtml:13–51`. Liste varsayılan, takvim `?view=calendar` (`calendar.js:6`). Bekleyen davetler takvim görünümünün sol kartındadır (`Index.cshtml:65–71`).
  - `MEETINGCREATE`: formda gündem alanı yok (`_Form.cshtml`). Tür şablonu ilk açılışta ayrıntı sayfasında uygulanır (`form.js:196, 433`); S25 inmeden "gündem formda belirlenir" yazılmaz (S13-6). Yer alanı oda ya da görüntülü toplantı bağlantısı alır (`MeetingsIndex.en.resx:32`), takvim davetine `LOCATION` olarak gider (`MeetingIcsBuilder.cs:70–72`). Katılımcı ve takip seçimi yalnız oluşturmadadır (`_Form.cshtml:93`).
  - `MEETINGEDIT`: K-2. Değişiklik e-postası `platform.meetings.change` olayıdır; `IMeetingInviteMailer.cs:32` zaman ve yer değişimini söyler; metin bu kapsamı aşmaz.
  - `MEETINGDETAIL`: iptal ve tamamlanmış toplantıda düzenleme denetimleri kalkar, tutanak düğmesi iptalde kalkar (`form.js:267–278`). Adım metni "yetkin ve toplantı açıksa" der. Tutanak adımı zorunludur (S13-7).
  - `MEETINGTYPES`: K-5. Tür şablonu ve varsayılan görev türü `_Form.cshtml`'de ölçülür.
  - `MEETINGSERIES`: sıklık yalnız haftalık, aylık, üç aylık, yıllık (`Series/_Form.cshtml:72–75`); "günlük" yazılmaz (S21). Arka plan üretimi: zamanlayıcı kapalıysa toplantı üretilmez (`MeetingSeriesSweepJob.cs:26–30`). Metin: "yeni toplantı çıkmıyorsa yöneticinize sorun"; iş kodu yazılmaz.
  - `MEETINGREPORT`: dışa aktarım anlık görüntüdür, kontrollü kopya değildir (`MeetingReportIndex.en.resx:101`, aynı sözcükler).
  - Sayfada yan panel yoktur (`Views/Meetings/**`, `offcanvas` eşleşmesi yok). Metinde Enter ya da Ctrl+Enter kısayolu vaat edilmez.
- **Etiket biçimi.** Düğme ya da alan adı tırnakla yazılırsa `“…”` en, tr, zh; `«…»` fr, es, ar, ru (`PageHelpCatalog.cs:112`). Tırnak içi metin o dilde ekranın kendi metnidir: `MeetingsIndex.{dil}.resx` ve `SharedResource.{dil}.resx`'ten kopyalanır. Terimler aynı dosyalardan alınır.
- **Yedi dil.** İngilizce kopya yok: `help-panel-v2.test.js:54–60` `Audience`, `Step{n}Title`, `Related` için dil başına reddeder. Çeviri belirsizse DUR, sor (`localization-standard` §1).
- **Yeni koruma** `frontend/Diten.Web/tests/meetings-page-help.test.js`, üretim dosyalarını okur (`page-help-rule-contract.test.js:22–43` deseni):
  - Yukarıdaki tablodaki adım sayısı 7 dilde aynı; anahtar kümesi dilden dile eşit; `Immediate` yok.
  - `PageHelpCatalog.cs` kaynağında her kodun ikon sayısı adım sayısına eşit, `Related` listesi tabloya eşit.
  - Üç görünümde `ViewData["PageCode"] = "{KOD}";` satırı var.
  - Yedi kodun bütün metinlerinde, 7 dilde, ham resx üzerinde `/BL-\d|MOD-\d|§|\bS\d{2}\b|&lt;/` geçmez.
  - `MEETINGDETAIL`'ın adımlarından biri tutanak adımıdır: `Step4Title` boş değil (S13-7).
  - Yedi kodun `Purpose` ve `Step{n}` değerleri `tr…ru` dillerinde İngilizceyle aynı değil (mevcut koruma bunları denetlemez). Sabotaj: bir `fr` değerini İngilizceye eşitle → kırmızı; geri al → yeşil.
- **Test planı dondurma (SOP §20.3).** Seçenek (b): ilk hatada dur. Yedek kapsam yok. Bu prompt fikstür onarımı beklemez: ana korumalar eklemeli metni kırmızıya çevirmez.
- **Teslim.** Push ve PR yok. Bu prompt sahibin onayıyla dağıtılırsa aşağıdaki commit adımı commit onayıdır:
  1. DOĞRULA 1–5 temiz, sabotajlar geri alınmış.
  2. İşçi dalında tek yerel commit. Yalnız İzinli yollar, açık yolla `git add`. Önce `git diff --cached --name-only`, `git diff --cached --stat`, `git diff --cached --check` çıktılarını rapora koy; tam içeriği `git diff --cached` ile gözden geçir.
  3. Mesaj: `feat(mg): MOD-0357 S13 P1 — page help text for the seven Meetings pages, catalog rows, page codes, ledger shrinks by 7`.
  4. CT'ye bildir ve dur (git-safety §7). P2 bu commit'in üstünden başlar.
- **Satır sonu.** Rapor LF. Kod yorumları İngilizce.

YAPMA:
- Paket, `gateway/Diten.ApiGateway/ocelot.json`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, Archive ve `.antigravity/**` değişmez.
- `main`'e commit ya da push yok. Yalnız açık yolla stage (`git add -A` ve `git add .` yok). Yıkıcı git yok: `reset --hard`, `clean`, `git checkout -- <yol>`, force push, `stash`. Sabotaj geri alma elle yapılır.
- Port, kimlik, sayfa kodu ya da izin uydurma. Bu metindeki kodlar ölçülmüştür; başkası gerekiyorsa DUR.
- Başka modülde düzeltme gerekirse dokunma: DUR ve sor (XMC-001). Defterde başka modülün satırına, `PageHelpResource`'ta başka modülün anahtarına dokunma.
- `SharedResource` değişmez; `Nav.Page.*` eklenmez (K-4). `CurrentPage.cs`, `RelatedFor`, `_PageHelpPanel.cshtml` değişmez.
- Var olan korumaları (`page-help-ledger`, `page-help-rule-contract`, `help-panel-v2`) düzenleme, gevşetme, atlama. Defter tavanı dışında sayı değiştirme. Deftere satır ekleme.
- `MinutesEditor/Index.cshtml`'e sayfa kodu ekleme: paket ölçüm ister, değişiklik istemez (S13-7; ölçüm P2'de).
- Tur işi yapma: `data-tour`, `Tour.*`, `diten-tour-catalog.js`, `Index.cshtml`, `index.js` P2'dedir.
- Metinde kodda olmayan davranış yazma: S25 gündemi, S21 günlük sıklık, S14 notu, S15 gizli tür, S16 ve S18 zorlamaları.
- Test `skip` etme, iddia zayıflatma, kırmızı testi silme.

DOĞRULA: Komutlar çalışma ağacı kökünde, Windows PowerShell'de. Her ağır komuttan önce makine yükü ölçülür. `W = frontend/Diten.Web.Tests/Diten.Web.Tests.csproj`, `R = $env:TEMP\mg-s13-p1`. Gerekli son kanıt E3, yalnız P2 sonunda ve tarayıcıda CT'nindir (paket satır 3315); bu prompt E2 üretir.
1. Kademe 1: `dotnet build W -c Debug` → 0 hata; uyarı sayısı tabana göre yazılır.
2. Kademe 2: `Push-Location frontend/Diten.Web; npx vitest run tests/page-help-ledger.test.js tests/page-help-rule-contract.test.js tests/help-panel-v2.test.js tests/items-help-labels.test.js tests/diten-tour-targets.test.js tests/meetings-page-help.test.js; Pop-Location` → 0 kırmızı (`meetings-page-help` tabanda henüz yoktur). `dotnet test W -c Debug --no-build --filter "FullyQualifiedName~PageHelpCatalogTests|FullyQualifiedName~MvpOnePageHelpTests" --results-directory R --logger "trx;LogFileName=web.trx"` → 0 kırmızı.
3. Kabul satırları, her biri için çıktı ya da test adı: S13-1 (anahtarlar, 7 dil, kümeler eşit); S13-2 (ledger testi yeşil, başlık 239 ya da kendi tabanından hesaplanan değer); S13-3 (`page-help-rule-contract` iki `related` satırı yeşil); S13-6 (rapora her kodun adımları ile ölçülen `yol:satır` tablosu, inceleyen için).
4. Sabotaj. Her biri elle; önce ve sonra `Get-FileHash -Algorithm SHA256 <dosya>` aynı değeri verir. Kırmızı test adını yaz, geri al, yeşil.
   - `PageHelpResource.ar.resx` içinden `Help.MEETINGS.Step3Title` sil → `page-help-rule-contract` kırmızı (paket satır 1647).
   - `page-help-ledger.md`'ye `| MEETINGS | Meetings |` satırını geri koy, başlığı da artır → `a page whose text is written is out of the ledger` kırmızı.
   - Başlıkta `239` → `240` → `the ledger's header names its row counts EXACTLY` kırmızı.
   - `PageHelpCatalog.cs` içinden `["MEETINGTYPES"] = [new("MEETINGS", …)]` satırını sil → `no reason text exists without a catalog row` kırmızı.
   - `Edit.cshtml`'den sayfa kodu satırını sil → `meetings-page-help` kırmızı.
5. Kapsam ölçütleri, çıktıları rapora: `git diff --stat <Expected HEAD>` yalnız İzinli yollar; `git ls-files --others --exclude-standard` yalnız İzinli yollar; `git diff <Expected HEAD> -- services gateway execution .antigravity frontend/Diten.Web/Resources/SharedResource.en.resx frontend/Diten.Web/wwwroot` boş; `git diff --check` temiz. Resx başına: `git diff --numstat <Expected HEAD> -- frontend/Diten.Web/Resources/PageHelpResource.*.resx` silme sütunu 0.

Durma koşulları:
- Worktree HEAD, dal ya da temizlik beklenenden farklı.
- `pack_approval.py check` çıkış 0 değil.
- Tabanda dört kodlu kırmızı dışında kırmızı, `npm ci` ya da `dotnet build` ortam yüzünden başarısız.
- İşçi tabanında yedi defter satırından biri eksik, ya da `Help.MEETING*` anahtarı zaten var (başka bir iş indi).
- Bir sayfanın gerçek davranışı paket tablosundaki adımla çelişiyor ve K-2'de değil: yazma, DUR, sor.
- Bir dilde kurumsal terim belirsiz: DUR, sor.
- İzinli yolların dışına çıkmak, korunan bir yola dokunmak ya da başka modülde düzeltme gerekiyor (XMC-001).
- 15 dakika boyunca işlemci yükü 80'in altına inmiyor.

Rapor formatı: SOP §22 yapılandırılmış rapor.
- Başlıklar: Agent Verdict · Branch / HEAD · Worktree status · Changed files · Golden/Contract flow · Sub-flows · Failure paths · Tests · Persistence evidence · Security/RBAC/Tenant evidence · Audit/Evidence · Observability · Migration/Rollback · Decisions · Blockers · Known gaps · Out-of-scope changes.
- Tests: taban ve son sayılar; yeni satırlar için dosya:satır; sabotajlarda kırmızı test adları ve özet değerleri.
- Decisions: metin tercihleri, sorulan terimler. Sahip ve CT kararları buraya yazılmaz, yalnız anılır.
- Known gaps, en az: tur ve S13-4, S13-5, S13-7, S13-8 P2'de ya da CT'de; `MEETINGEDIT → MEETINGDETAIL` kartı çizilmez (K-3); üç gizli sayfanın panel başlığı yedek metindir (K-4); `MEETINGTYPES` adım 4 S16 ve S18 indiğinde güncellenmelidir, paket bunu söylemez; tarayıcı ölçülmedi.
- Her iddia için yol:satır ya da komut çıktısı verilir. Ölçmediğini yaz.

Senin PASS'in kapanış değildir; kabul CT'nindir.
