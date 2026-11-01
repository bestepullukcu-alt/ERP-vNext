@[.antigravity/agents/orchestrator.md]
WP: MG-MEET-S14 · Prompt P1 v1.1
Repository: C:\dev\ERP-vNext · Branch: feature/mg/mod-0357-s14-flags · Expected HEAD: 0d23eb92166c988224e3382ee35c247b49f4e52a · Worktree: C:/dev/ERP-vNext/.claude/worktrees/mg-s14-01
Risk: HIGH · §9.1 sinyalleri: sözleşme
Görev sınıfı: ürün · Paket: execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Services/MeetingCapabilities.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/MeetingModels.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingTypeCommandHandlers.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/QueryHandlers/MeetingQueryHandlers.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/MeetingCapabilitiesTests.cs, frontend/Diten.Web/wwwroot/assets/js/Meetings/flag-notes.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/minutes-editor.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/types/index.js, frontend/Diten.Web/wwwroot/assets/js/Meetings/types/form.js, frontend/Diten.Web/Views/Meetings/Details.cshtml, frontend/Diten.Web/Views/Meetings/MinutesEditor/Index.cshtml, frontend/Diten.Web/Views/Meetings/MeetingTypes/Index.cshtml, frontend/Diten.Web/Views/Meetings/MeetingTypes/Create.cshtml, frontend/Diten.Web/Views/Meetings/MeetingTypes/Edit.cshtml, frontend/Diten.Web/Views/Meetings/MeetingTypes/_Form.cshtml, frontend/Diten.Web/Views/Meetings/MeetingTypes/_IndexL10n.cshtml, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.en.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.tr.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.fr.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.es.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.zh.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.ar.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.ru.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.en.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.tr.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.fr.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.es.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.zh.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.ar.resx, frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.ru.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.en.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.tr.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.fr.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.es.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.zh.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.ar.resx, frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.ru.resx, frontend/Diten.Web/tests/meetings-honest-flags.test.js
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingCommandHandlers.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Commands/**, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**, services/Diten.Platform/src/Diten.Platform.API/**, services/Diten.Platform/src/Diten.Platform.Domain/**, services/Diten.Platform/src/Diten.Platform.Infrastructure/**, services/Diten.AuthService/**, execution/**, .antigravity/**, AGENTS.md, .github/**, gateway/Diten.ApiGateway/ocelot.json, gateway/**, frontend/Diten.Web/Views/Shared/_Layout.cshtml, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/Archive/**, frontend/Diten.Web/Controllers/**, frontend/Diten.Web/Resources/SharedResource*.resx, frontend/Diten.Web/Resources/PageHelpResource*.resx, frontend/Diten.Web/Resources/Views/Meetings/Report/**, frontend/Diten.Web/Resources/Views/Meetings/Series/**, frontend/Diten.Web/wwwroot/assets/js/shared/**, frontend/Diten.Web/wwwroot/assets/js/Meetings/api.js, frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**, frontend/Diten.Web/wwwroot/assets/css/**, frontend/Diten.Web/Views/Meetings/MeetingTypes/_DataTable.cshtml, frontend/Diten.Web/Views/Meetings/_IndexL10n.cshtml, frontend/Diten.Web/Views/Meetings/MinutesEditor/_IndexL10n.cshtml, docs/**, tests/architecture/**, tests/known-failures.tsv
Kapsanan dilim: DL-14

> **v1.1. Sahibin «onayla» sözüyle dağıtılır; bu metin tek başına gönderme ya da PR izni değildir.**
> - Agent Lane: MG-S14-DEV-01 (DEV). Model · Effort (istenen): claude-sonnet-5-5 · high.
> - Parça S14 tek prompt, tek işçi dalı (DL-14). İşçi dalı yerel kalır, gönderilmez; modül sonunda tek PR'a katılır.
> - **Erişim güvenliği işçisiyle iki dosya kümesi ortaktır:** `MeetingModels.cs` ve `MeetingsIndex.*.resx`. K-8'e göre birleştirme çakışması küçük tutulur; birleştirme ve yeniden ölçüm CT'nindir, işçi öbür dala dokunmaz.
> - Satır numaraları d53e32dc'de ölçüldü; kod satırı kaymışsa işleyici adıyla bul, eşleme belirsizse DUR.
>
> **CT okumaları (paket yetkisi altında; paket değişmez):**
> - **K-R — risk.** Alanlar eklemelidir ve DTO'lar `Diten.Platform.Contracts`'ta değildir, ama `/lookups/types` modül dışında okunur (`WorkCenterNext/app.js:9758`) ve S16 ile S18 anahtar kümesine bağlıdır. CT `sözleşme` sinyalini sayar: HIGH, inceleme kaydıyla (S28 P2 ile aynı okuma).
> - **K-DT — `_DataTable.cshtml`.** Paket satır 1666 anar, ama rozet `types/index.js:148–150`'den çizilir; dosya değişmez ve korunur.
> - **K-0 — "draft" sözcüğü.** Paket §24.9 satır 1655 "draft / not approved" der. Paket düzenlenmez: özet değişir, onay düşer. Aynı paket bağlayıcı olanın onay satırı olduğunu söyler (satır 1147–1148). İşe başlarken `py -3 -I -B -X utf8 scripts/pack_approval.py check execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md` koşulur (d53e32dc: çıkış 0); çıkış 0 değilse kod yazılmaz, DUR.
> - **K-1 — adlar.** Paket dört anahtarı adlandırır (satır 1664), dönüş tipini adlandırmaz. Bu işte sabittir: `MeetingCapabilities` `public static class`, dört `public const bool` üye, `public static MeetingCapabilitiesDto Current`. S16 ve S18 yalnız kendi sabitlerini `true` yapar (paket satır 2273, 2439). DTO `MeetingCapabilitiesDto(bool AttendanceMandatoryEnforced, bool MandatoryAgendaEnforced, bool RetentionRuleActive, bool ESignatureConnected)`, `MeetingModels.cs` içinde, "Meeting type" bölümünde.
> - **K-2 — ayrıntı sayfası için bir alan daha şart.** S14-3 "a meeting whose type has `RequiresESignature = true`" der. Ölçüm: `MeetingDto` bu bayrağı taşımaz (`MeetingModels.cs:167–196`), lookup taşımaz (`:325`), tür uçları `types-manage` ister (`MeetingTypesController.cs:34, 42`), oysa not toplantıyı görebilen herkese gösterilir (paket satır 1686–1687). Paket alan adı vermez. Bu işte sabittir: `MeetingDto` son parametresi `bool MeetingTypeRequiresESignature = false`. Tür zaten yüklenir (`MeetingQueryHandlers.cs:59`); ek sorgu yok.
> - **K-3 — `MeetingCommandHandlers.cs` değişmez.** `MeetingDto` eşlemesi orada (`:28`) ve S28'in en yoğun dosyasıdır. Yeni iki alan yalnız `GetMeetingByIdHandler`'ın `dto with { … }` bloğunda (`MeetingQueryHandlers.cs:85–90`) atanır. Yazma yanıtlarında `capabilities` null kalır; ekran `MeetingsApi.get` okur (`form.js:400`, `minutes-editor.js:252`). Null, S14 "Failure paths" kuralına göre "not yet active" demektir. Aynı yanıtlarda `meetingTypeRequiresESignature` `false` döner; bugün ekran bunu okumaz, Known gaps'e yazılır.
> - **K-4 — güncelleme yanıtı.** `UpdateMeetingType` 200 ve gövdesiz döner (`MeetingTypeCommandHandlers.cs:92`). "Type endpoints" yalnız liste, tekil ve oluşturma için ölçülür; rapora yaz. Yanıt biçimi değişmez.
> - **K-5 — oluşturma formunda kaynak.** Yeni tür formunda okunacak tür yok; `MeetingTypeLookupItemDto` boş listede kaynak veremez. `types/form.js` oluşturma kipinde `MeetingsApi.lookupTypes()` ilk satırının `capabilities`'ini okur; yoksa not "not yet active" kalır. Ters yöne asla düşmez (paket satır 1685–1686). Yeni uç yok. Boşluk: S16 sonrası, hiç türü olmayan kiracıda ilk tür formu eski notu gösterir. Known gaps'e yazılır.
> - **K-6 — ekran metni.** Paket "What the user gets" cümleleri (satır 1658–1661) İngilizce kaynaktır. Parantez içi "(§22 D5)" ve "(MOD-0022)" belge atfıdır, ekrana yazılmaz: çalışan bunları bilmez, kural (`page-help` S13 K-5) iç kod yazmaz. Sahip aksini isterse bir sözcük değişir.
> - **K-7 — eski ipucu kalkar.** `RequiresESignatureHint` ("Recorded as a field only in this slice…", `MeetingTypesIndex.en.resx:14`) etki durumunu resx'e sabitler ve switch değişince değişmez; S14-1 ve S14-5'e aykırıdır, iş diliyle yazılmıştır. Anahtar 7 dilden, `_IndexL10n.cshtml:19`'dan ve `_Form.cshtml:120`'den kalkar. Başka kullanan yok (ölçüldü). `IsQualityRecordHint` kalır: etki değil, kimin işaretlediğini söyler.
> - **K-8 — çakışmayı küçült.** `MeetingModels.cs`'te ekleme yalnız "Meeting type" bölümü (`:289–325`) ve `MeetingDto` sonu (`:196`). S28 neden kodu bloğuna (`:55+`) dokunulmaz. `MeetingsIndex.*.resx` dosyalarına S28 P2 üç hata anahtarı ekler; S14 yeni anahtarı kendi konusunun yanına koyar: `MeetingType` satırının hemen altına. `Views/Meetings/_IndexL10n.cshtml` değişmez: S14 metni Razor'dan basılır (`@Localizer`), JS yalnız görünürlüğü açar; böylece S28 P2 ile o dosyada ortaklık kalmaz.
> - **K-9 — tarama kelime listesi.** S14-4 "a "compliant" claim about signatures" der. zh için çıplak `符合` listeye girmez: `MeetingsIndex.zh.resx:121` "符合此搜索" arama cümlesidir. Liste NASIL'da; d53e32dc'de sıfır eşleşme ölçüldü. `signed` / `verified` taraması görünüm ve betikte de sıfırdır.

Önce oku (sırayla):
1. execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md (§24.9 satır 1653–1694; §24.7 satır 1541; R1-D10 satır 1370; §26 DL-14 satır 4851; S16-6 satır 2291; S18-8 satır 2470; satır 3006)
2. AGENTS.md
3. execution/domains/management-governance/domain-config.md
4. docs/records/audits/2026-10/mg-meetings-discovery-01/RECORD.md
5. .antigravity/rules/multi-tenancy.md
6. .antigravity/rules/security-jwt.md
7. .antigravity/rules/permission-key-standard.md
8. .antigravity/rules/handler-design.md
9. .antigravity/rules/response-envelope.md
10. .antigravity/rules/api-conventions.md
11. .antigravity/rules/audit-trail-standard.md
12. .antigravity/rules/code-style.md
13. .antigravity/rules/git-safety.md
14. .antigravity/rules/docs-organization.md
15. .antigravity/rules/cross-module-change-consent.md
16. .antigravity/rules/localization-standard.md
17. .antigravity/rules/dynamic-localization-standard.md
18. .antigravity/rules/frontend-standards.md
19. .antigravity/rules/frontend-js-standard.md
20. .antigravity/rules/frontend-form-template.md
21. .antigravity/rules/frontend-details-template.md
22. .antigravity/rules/views-organization.md
23. .antigravity/rules/unauthorized-surface-standard.md
24. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/MeetingModels.cs
25. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/QueryHandlers/MeetingQueryHandlers.cs
26. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingTypeCommandHandlers.cs
27. services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingTypesController.cs
28. services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/MeetingQueryHandlerTests.cs
29. frontend/Diten.Web/Views/Meetings/MeetingTypes/_Form.cshtml
30. frontend/Diten.Web/Views/Meetings/MeetingTypes/_IndexL10n.cshtml
31. frontend/Diten.Web/Views/Meetings/Details.cshtml
32. frontend/Diten.Web/Views/Meetings/MinutesEditor/Index.cshtml
33. frontend/Diten.Web/wwwroot/assets/js/Meetings/types/index.js
34. frontend/Diten.Web/wwwroot/assets/js/Meetings/types/form.js
35. frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js
36. frontend/Diten.Web/wwwroot/assets/js/Meetings/minutes-editor.js
37. frontend/Diten.Web/tests/meetings-att-fix1.test.js
38. docs/guides/operations/control-tower-operating-card.md
39. tests/known-failures.tsv
40. frontend/Diten.Web/Views/Meetings/MeetingTypes/Index.cshtml
41. frontend/Diten.Web/Views/Meetings/MeetingTypes/Create.cshtml
42. frontend/Diten.Web/Views/Meetings/MeetingTypes/Edit.cshtml
43. frontend/Diten.Web/wwwroot/assets/js/Meetings/types/index.l10n.js
44. frontend/Diten.Web/wwwroot/assets/js/Meetings/api.js
45. frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js (yalnız :9758–9769)
46. services/Diten.Platform/src/Diten.Platform.Application/Properties/AssemblyInfo.cs
47. services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingCommandHandlers.cs (yalnız :28, değişmez)
48. frontend/Diten.Web/Controllers/MeetingsController.cs
49. frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.en.resx
50. frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.zh.resx
51. frontend/Diten.Web/tests/minutes-editor-lock.test.js
52. frontend/Diten.Web/tests/meetings-attendee-search.test.js

Sözleşme yüzeyleri:
- API: «S14-1 — The type endpoints and the type lookup return a `capabilities` object read from `MeetingCapabilities`.» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1671), «**Failure paths.** A response without `capabilities` (an older API) → the UI shows "not yet active". It never falls» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1685), «public sealed record MeetingTypeLookupItemDto(Guid Id, string Name, IReadOnlyList<string> AgendaTemplate);» (services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/MeetingModels.cs:325), «public static MeetingTypeDto ToDto(MeetingType type) => new(» (services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingTypeCommandHandlers.cs:13), «.Select(t => new MeetingTypeLookupItemDto(t.Id, t.Name, t.AgendaTemplate))» (services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/QueryHandlers/MeetingQueryHandlers.cs:400)
- İzin: «**L10n.** 7 languages: about 8 new keys. **Permissions:** no change. **Tenant isolation:** the capabilities are» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1692), «S14-6 — The three checkboxes stay editable by `types-manage`, so QA may pre-set flags. Saving them changes no» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1682), «[HasPermission(MeetingPermissions.TypesManage)]» (services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingTypesController.cs:34)
- Test: «S14-5 — Setting one switch to `true` in a test changes the rendered text without any other edit (one C#» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1680), «S14-4 — No Meetings resx string in any of the 7 languages contains `Part 11`, `21 CFR`, `Annex 11` or a» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1678), «S14-3 — The detail page and the minutes editor of a meeting whose type has `RequiresESignature = true` show» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1675)
- Sabotaj: «**Tests.** C# mapping test; JS state test; resx word scan. Sabotage: render the e-signature note from a hard-coded» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1689), «`false` in JS, then the switch test is red. Add "Part 11" to one resx, then the scan is red.» (execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md:1690), «sabotaj kanıtı olmayan guard, guard değildir» (AGENTS.md:34)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/mg-meetings-discovery-01/MOD-0357-management-review-cadence.txt@4105c8167f4a1822b1c592e1a79767f55e175b2e · sha256 f541fd3109e7518ea5987df5a2bb50cda64b804d4177c1ba12a96b65d6d1fbc6
Keşif kararı 1: parent — blueprint `MOD-0357 'Management Review & Cadence'` işin kendi modülüdür; yeni kimlik açılmaz.
Keşif kararı 2: parent — SoR `management review cycles; review instances; agendas; …` sahibi MOD-0357'dir; bu dilim aynı kaydın ekranını ve yanıtını değiştirir, yeni kayıt sahibi doğurmaz.
Keşif kararı 3: parent — kimlik kaydı satırı `MOD-0357 (planned)` işin kimliğidir; `planned` durumunun eşitlenmesi iş listesi 0.2 takibindedir ve bu işi engellemez.
Keşif kararı 4: parent — `MOD-0357-management-review-cadence.md` işin onaylı paketidir; 207 ref aynı dosyanın dallardaki kopyasıdır, ayrı bir iş değildir.
Keşif kararı 5: parent — gateway `meetings` → 5057 (Platform Service) modülün var olan rotasıdır; bu iş yeni rota ve port eklemez, `ocelot.json` değişmez.
Keşif kararı 6: parent — görev `MG-MEET-S28` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 7: parent — görev `MG-MEET-S13` aynı paketin başka dilimidir; kuyruk tek yazarlıdır, çakışma yok.
Keşif kararı 8: parent — görev `MG-MEET-S14` bu işin kendi kuyruk satırıdır.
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
- **Alan ve servis:** management-governance · Diten.Platform ve Diten.Web · `shell: tenant` · `golden_reference: compact`, `form_field_count: 11` (bu prompt liste ya da form kurmaz; var olanlara not ekler).
- **Dal:** işçi dalı; CT yazar. AGENTS §9 biçimi `feature/mg/mod-0357-…`.
- **Alt ajan zinciri (sırayla, aynı dalda):** backend-architect (anahtarlar, DTO) → l10n-agent (8 anahtar, 7 dil) → frontend-ui-ux (notlar, rozet) → testing-agent (koruma, sabotaj).
- **backend-architect girdileri:** servis `services/Diten.Platform/src/Diten.Platform.Application` (Features/Meetings) · varlık yok, alan yok, kalıcı veri yok · komut yok, sorgu yanıtı eklemeli · doğrulayıcı yok · `Response<T>` değişmez · izin değişmez.
- **l10n-agent girdileri:** kiracı modülü, 7 dil; sayfa kaynakları (NASIL tablosu); `SharedResource` değil. Metinlerin İngilizcesi pakette; çeviriyi uygulayan yazar, terimler aynı resx'lerden. Belirsizde sor, İngilizce bırakma.
- **frontend-ui-ux girdileri:** Alan ve modül Meetings · `compact` · `_LayoutTenantShell` · kolon ve süzgeç değişmez (`verify_datatable_page.py` istenmez: iskelet değişmez) · L10n anahtarları NASIL tablosunda.
- **testing-agent girdileri:** akış ve beklenti DOĞRULA'da; kiracı verisi yok, sabitler kiracısızdır (paket satır 1692–1693); test yerleri `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/` ve `frontend/Diten.Web/tests/`.
- **İzin anahtarları:** yeni anahtar yok. Var olan: `platform.meetings.read`, `.types-manage`.

NE: MOD-0357 Toplantılar, S14. Tür ekranı, toplantı ayrıntısı ve tutanak editörü hangi bayrağın bugün çalıştığını açıkça söyler; metin tek bir sunucu anahtar kümesinden gelir. İşler:
- `MeetingCapabilities`: dört anahtar, hepsi `false`.
- `capabilities` tür uçları, tür lookup'ı ve toplantı ayrıntısında; ayrıntıda `meetingTypeRequiresESignature` (K-2).
- Tür formunda üç onay kutusunun yanında not; tür listesinde işaretli ama etkin olmayan bayrakta "not active" rozeti.
- Ayrıntı ve tutanak sayfasında, türü e-imza isteyen toplantıda "E-signature: not yet active — these minutes are not signed".
- 8 yeni anahtar 7 dilde; eski `RequiresESignatureHint` kalkar (K-7).
- Testler: C# eşleme, JS durum, resx tarama, kaynak tarama.

Bu prompt'ta yok: bayrakların gerçek etkisi (S16, S18), saklama kuralı, e-imza bağlantısı, `Help.*` metni (S13), tür formu dışındaki formlar.

NEDEN:
- Paket §24.9, ön yükleme maddesi 4, iş listesi A4: bugün QA "E-imza gerekli" kutusunu işaretler, ekran imzalı izlenimi verir, imza yoktur. Sıra 3, bağımlılık yok.
- R1-D10 (satır 1370): ekran koddan sapamaz; etkiyi açan dilim yalnız sabiti değiştirir (S16-6, S18-8).
- Modül hiçbir yerde düzenleyici uyum iddia etmez (satır 1661).

NASIL:
- **Makine yükü.** Her `dotnet` ve `npm ci` komutundan önce ölç: `(Get-CimInstance Win32_Processor | Measure-Object -Property LoadPercentage -Average).Average`. 80'in üstündeyse 60 saniye bekle, yeniden ölç. Çözüm geneli `dotnet test` yok.
- **Ortam ön kontrolü (bir kez, test bütçesinden önce; SOP §20.3).**
  - `git status --short` boş; `git rev-parse HEAD` Expected HEAD; dal doğru.
  - `$env:DITEN_TEST_MONGOD = 'C:/Program Files/MongoDB/Server/7.0/bin/mongod.exe'` ve `Test-Path` bu yol için doğru. Docker yok. Testler kendi tek düğümlü replika kümesini başlatır.
  - `Test-Path frontend/Diten.Web/node_modules`. Yoksa `Push-Location frontend/Diten.Web; npm ci; Pop-Location`. Ölçüm (d53e32dc, bu klasör): yok, ilk koşuda `npm ci` gerekir. Başarısızsa DUR.
- **Taban çizgisi.** DOĞRULA 1, 2 ve 4'ü hiçbir dosya değişmeden koş; sonuçlar `R\base` altına yazılır, son koşu ezmesin. Kademe 2 kırmızıysa DUR. Mimari kademede bu makinede bilinen kırmızılar vardır (`python3` ortam eksikliği, başka modüller); sayı yazılmaz, o koşunun `py -3 -I -B -X utf8 scripts/known_failures.py fingerprint R\base\arch.trx --suite TenantArchitecture.ArchitectureTests` çıktısı `R\base\arch-fingerprint.txt`'e yazılır ve bu işin tabanıdır.
- **Bayt kuralı (d53e32dc, ölçüldü).** Bütün izinli dosyalar BOM'suz, LF, sonda yeni satırla. Korunur. Resx'lerde satır biçimi tek satırdır: `  <data name="X" xml:space="preserve"><value>…</value></data>`.
- **`MeetingCapabilities.cs`** (`Features/Meetings/Services/`, K-1).
  ```csharp
  public static class MeetingCapabilities
  {
      public const bool AttendanceMandatoryEnforced = false;
      public const bool MandatoryAgendaEnforced = false;
      public const bool RetentionRuleActive = false;
      public const bool ESignatureConnected = false;
      public static MeetingCapabilitiesDto Current { get; } = new(AttendanceMandatoryEnforced, MandatoryAgendaEnforced, RetentionRuleActive, ESignatureConnected);
  }
  ```
- **`MeetingModels.cs`** (K-1, K-2, K-8). Eklemeli, son parametre, varsayılanlı; var olan konumsal kurulumlar değişmez:
  - `MeetingTypeDto(…, int Version, MeetingCapabilitiesDto? Capabilities = null)`.
  - `MeetingTypeLookupItemDto(Guid Id, string Name, IReadOnlyList<string> AgendaTemplate, MeetingCapabilitiesDto? Capabilities = null)`.
  - `MeetingDto(…, string? OrganizerDisplayName = null, MeetingCapabilitiesDto? Capabilities = null, bool MeetingTypeRequiresESignature = false)`.
- **`MeetingTypeCommandHandlers.cs`.** `MeetingTypeMapping`: `ToDto(MeetingType type) => ToDto(type, MeetingCapabilities.Current);` ve `internal static MeetingTypeDto ToDto(MeetingType type, MeetingCapabilitiesDto capabilities)`. Test iki durumu buradan besler (S14-5); test projesi iç tiplere erişir (`Properties/AssemblyInfo.cs:3`).
- **`MeetingQueryHandlers.cs`.**
  - `:400` `new MeetingTypeLookupItemDto(t.Id, t.Name, t.AgendaTemplate, MeetingCapabilities.Current)`.
  - `:85–90` `with` bloğuna `Capabilities = MeetingCapabilities.Current,` ve `MeetingTypeRequiresESignature = type?.RequiresESignature ?? false,` (K-3). Tür yoksa `false`.
- **JSON adları.** Sunucu camelCase: `capabilities`, `attendanceMandatoryEnforced`, `mandatoryAgendaEnforced`, `retentionRuleActive`, `eSignatureConnected`, `meetingTypeRequiresESignature`. `eSignatureConnected` baştaki iki büyük harf yüzünden tuzaktır; C# testi gerçek `JsonSerializerOptions(JsonSerializerDefaults.Web)` ile adı ölçer.
- **Web vekili** geçirgendir (`Controllers/MeetingsController.cs` `ProxyAsync`); `ocelot.json` ve denetleyici değişmez.
- **Yeni anahtarlar (8; S14 L10n "about 8").** İngilizce kaynak paket satır 1658–1661 ve 1676; K-6.

  | Resx kümesi | Anahtar | İngilizce |
  |---|---|---|
  | `MeetingTypesIndex` | `FlagNoteAttendanceNotEnforced` | Attendance mandatory: not yet enforced. |
  | `MeetingTypesIndex` | `FlagNoteQualityAgendaAndRetention` | Quality record: recorded only — mandatory agenda items not yet enforced; the retention rule is not active. |
  | `MeetingTypesIndex` | `FlagNoteQualityRetentionOnly` | Quality record: recorded only — the retention rule is not active. |
  | `MeetingTypesIndex` | `FlagNoteQualityAgendaOnly` | Quality record: mandatory agenda items not yet enforced. |
  | `MeetingTypesIndex` | `FlagNoteESignatureNotActive` | E-signature required: not yet active — these minutes are not electronically signed; the e-signature service is not connected to minutes. |
  | `MeetingTypesIndex` | `FlagBadgeNotActive` | Not active |
  | `MeetingsIndex` | `ESignatureNoteNotSigned` | E-signature: not yet active — these minutes are not signed |
  | `MinutesEditorIndex` | `ESignatureNoteNotSigned` | E-signature: not yet active — these minutes are not signed |

  - Yalnız `MeetingTypes/_IndexL10n.cshtml` altı anahtarı alır: `Key = Localizer["Key"].Value,`. Yük camelCase'dir (`types/index.l10n.js:27`). `ESignatureNoteNotSigned` iki sayfada Razor ile basılır; `Views/Meetings/_IndexL10n.cshtml` ve `MinutesEditor/_IndexL10n.cshtml` değişmez.
  - `FlagNoteQualityAgendaOnly` bugün hiçbir yoldan görünmez (saklama S18'den önce açılmaz); dört durumun boşta kalmaması için vardır, JS testi ölçer.
- **`flag-notes.js`** (`wwwroot/assets/js/Meetings/`, yeni, saf). `window.MeetingFlagNotes`:
  - `noteKey('attendance'|'qualityRecord'|'eSignature', capabilities)` → camelCase l10n anahtarı ya da `null`.
    - `attendance`: `attendanceMandatoryEnforced === true` ise `null` (S16-6), değilse `flagNoteAttendanceNotEnforced`.
    - `eSignature`: `eSignatureConnected === true` ise `null`, değilse `flagNoteESignatureNotActive`.
    - `qualityRecord`: ikisi de `true` ise `null`; yalnız `mandatoryAgendaEnforced === true` ise `flagNoteQualityRetentionOnly` (S18-8); yalnız `retentionRuleActive === true` ise `flagNoteQualityAgendaOnly`; değilse `flagNoteQualityAgendaAndRetention`.
  - `isEffective(flag, capabilities)` → yukarıdaki `null` durumu.
  - `meetingSignatureNoteVisible(meeting)` → `meeting.meetingTypeRequiresESignature === true && meeting.capabilities?.eSignatureConnected !== true`.
  - `capabilities` yoksa ya da alan `true` değilse sonuç daima "etkin değil". Dosyada `false` ya da `true` etki değeri sabitlenmez.
- **Betik sırası.** `flag-notes.js`, sayfanın ana betiğinden hemen önce: `MeetingTypes/Index.cshtml:42`, `MeetingTypes/Create.cshtml:26`, `MeetingTypes/Edit.cshtml`, `Details.cshtml:145`, `MinutesEditor/Index.cshtml:88` (d53e32dc).
- **`_Form.cshtml`** (`MeetingTypes`).
  - `:114`, `:120` satır değişimi: `IsQualityRecordHint` kalır; `RequiresESignatureHint` satırı silinir (K-7).
  - Üç onay kutusunun her `form-check` bloğuna: `<div class="form-text" data-flag-note="qualityRecord" hidden></div>` (`attendance`, `eSignature` aynı).
  - Kutular `disabled` olmaz (S14-6).
- **`types/form.js`.** `initFormPage` içinde `applyFlagNotes(capabilities)`: her `[data-flag-note]` için `noteKey` → `t(key)`, `null`'da `hidden`. Düzenleme: `meetingType.capabilities` (`:130`). Oluşturma: K-5. `submitForm` yükü değişmez (`:158–165`).
- **`types/index.js`.**
  - `:23–25` `L` nesnesine `FlagBadgeNotActive: t('flagBadgeNotActive')`.
  - `:148–150` `boolBadge` yanına: `type === 'display'` ve değer `true` ve `isEffective` yanlış ise `<span class="badge bg-label-warning ms-1">${esc(L.FlagBadgeNotActive)}</span>`. Eşleme: `isQualityRecord` → `qualityRecord`, `requiresESignature` → `eSignature`, `attendanceMandatory` → `attendance`. `full.capabilities` okunur.
  - Süzgeç `:47–49` ham bayrağı kullanır, değişmez.
- **`Details.cshtml`.** `:48` `#meetingDetailsBody` açılışının hemen altına: `<div class="alert alert-warning d-none" id="dESignatureNote" role="note">@Localizer["ESignatureNoteNotSigned"]</div>`. **`form.js`** ayrıntı doldurma bölümünde (`:226` yakını): `document.getElementById('dESignatureNote')?.classList.toggle('d-none', !window.MeetingFlagNotes.meetingSignatureNoteVisible(meeting));`.
- **`MinutesEditor/Index.cshtml`.** `:48` `#minutesEditorBody` açılışının hemen altına aynı biçimde `id="mESignatureNote"`, `@EditorLocalizer["ESignatureNoteNotSigned"]`. **`minutes-editor.js`** `renderAll` (`:215–216`): aynı `toggle`, `currentMeeting` ile.
- **Testler.**
  - `MeetingCapabilitiesTests.cs` (`Meetings/`, yeni, S14-1, S14-5): `MeetingTypeMapping.ToDto(type, allTrue)` ve `allFalse` farklı DTO üretir; `GetMeetingTypeLookupHandler` ve `GetMeetingByIdHandler` `Capabilities`'i `Current`'tan alır (`MeetingQueryHandlerTests.cs:38` deseni); türü `RequiresESignature=true` iken `MeetingTypeRequiresESignature` `true`, tür yokken `false`; JSON adları (gerçek `JsonSerializerDefaults.Web`). `GetMeetingTypeListHandler`, `GetMeetingTypeByIdHandler` ve `CreateMeetingTypeHandler` satırları: üçü de bir argümanlı `ToDto(MeetingType)` üzerinden gider, `Capabilities == Current` ölçülür (K-4). `Current` satırı her alanı kendi sabitiyle karşılaştırır; dörde `false` sabitlemez, S16 ve S18 anahtar açınca kırılmasın.
  - `meetings-honest-flags.test.js` (yeni): gerçek `flag-notes.js`, `types/index.js`, resx ve görünümler okunur.
    - Durum: dört anahtarın iki durumu; `capabilities` yok → "not yet active" anahtarları; `true` → notun kalkması ya da S18 metnine dönmesi (S14-5).
    - Rozet: işaretli ve etkin değil → rozet; işaretsiz → yok; etkin → yok (S14-2).
    - Kaynak taraması (S14-1): `Views/Meetings/**` ve `wwwroot/assets/js/Meetings/**` içinde `/(attendanceMandatoryEnforced|mandatoryAgendaEnforced|retentionRuleActive|eSignatureConnected)\s*[:=]\s*(true|false)/` yok.
    - `signed` taraması (S14-3): aynı dosyalarda `/\b(signed|verified)\b/i` yok.
    - Resx taraması (S14-4): `Resources/Views/Meetings/**/*.resx` ve `PageHelpResource.*.resx` içindeki `Help.MEETING*`, `Tour.MEETING*`. Her dilde `Part 11`, `21 CFR`, `Annex 11`. Dil listesi: en `compliant|compliance` · tr `uyumlu|uyumluluk` · fr `conforme|conformité` · es `conforme|cumplimiento` · zh `合规|合規` · ar `متوافق|امتثال` · ru `соответствует|соответствие` (K-9).
    - 8 anahtar 7 dilde boş değil, `tr…ru` İngilizceyle aynı değil; `RequiresESignatureHint` hiçbir yerde yok; `_Form.cshtml`'de `disabled` yok (S14-6).
    - Çizim (S14-2, S14-3): gerçek `form.js`, `minutes-editor.js` ve `types/form.js` DOM'da `#dESignatureNote`, `#mESignatureNote` ve `[data-flag-note]` ile yüklenir (`minutes-editor-lock.test.js:83`, `meetings-attendee-search.test.js:400` deseni); her biri iki durumda beslenir. `meetingSignatureNoteVisible` türü imza istemezken `false` döner. Oluşturma kipinde kaynak `lookupTypes()` ilk satırıdır (K-5).
- **Test planı dondurma (SOP §20.3).** Seçenek (b): ilk hatada dur. Yedek kapsam yok. Eklemeli parametreler var olan testleri kırmamalı; kırarsa DUR.
- **Teslim.** Push ve PR yok. Bu prompt sahibin onayıyla dağıtılırsa aşağıdaki commit adımı commit onayıdır:
  1. DOĞRULA 1–6 temiz, sabotajlar geri alınmış.
  2. İşçi dalında tek yerel commit. Yalnız İzinli yollar, açık yolla `git add`. Önce `git diff --cached --name-only`, `git diff --cached --stat`, `git diff --cached --check` çıktılarını rapora koy; tam içeriği `git diff --cached` ile gözden geçir.
  3. Mesaj: `feat(mg): MOD-0357 S14 — honest display of the type flags from one MeetingCapabilities switch set`.
  4. CT'ye bildir ve dur (git-safety §7).
- **Satır sonu.** Rapor LF. Yorum ve günlük metinleri İngilizce.

YAPMA:
- Paket, `gateway/Diten.ApiGateway/ocelot.json`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, Archive ve `.antigravity/**` değişmez.
- `main`'e commit ya da push yok. Yalnız açık yolla stage (`git add -A` ve `git add .` yok). Yıkıcı git yok: `reset --hard`, `clean`, `git checkout -- <yol>`, force push, `stash`. Sabotaj geri alma elle yapılır.
- Port, kimlik ya da izin uydurma. K-1 ve K-2 dışındaki yeni sözleşme adı gerekiyorsa DUR.
- Başka modülde düzeltme gerekirse dokunma: DUR ve sor (XMC-001). MOD-0022 e-imza servisine bağlanma, hiçbir şey çağırma.
- `MeetingCommandHandlers.cs`'e dokunma (K-3). `MeetingReasonCodes` bloğuna dokunma (K-8).
- Bayraklara davranış ekleme: yayımlama, gündem, saklama değişmez (S14-6). Yeni komut yok, `IAuditableCommand` yok, `tests/architecture/audit-ledger/**` değişmez. Yeni uç, yeni izin, yeni kalıcı alan yok.
- Herhangi bir görünüm ya da betikte etki durumu sabitleme. "Etkin" yedeğine düşme: `capabilities` yoksa daima "not yet active".
- "signed", "verified" rozeti, `Part 11`, `21 CFR`, `Annex 11`, uyum iddiası yazma.
- Kaynak dosyalarda `§`, `MOD-`, `BL-` ekran metni yazma (K-6).
- Test `skip` etme, iddia zayıflatma, kırmızı testi silme.

DOĞRULA: Komutlar çalışma ağacı kökünde, Windows PowerShell'de. Her ağır komuttan önce makine yükü ölçülür. `T = services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj`, `Web = frontend/Diten.Web/Diten.Web.csproj`, `R = $env:TEMP\mg-s14-p1`. Gerekli son kanıt E3; çalışan ekran ölçümü CT kabul adımındadır; bu prompt E2 üretir.
1. Kademe 1: `dotnet build T -c Debug` ve `dotnet build Web -c Debug` → 0 hata; uyarı sayısı tabana göre yazılır.
2. Kademe 2: `dotnet test T -c Debug --no-build --filter "FullyQualifiedName~Diten.Platform.Application.Tests.Meetings" --results-directory R --logger "trx;LogFileName=meetings.trx"`, sonra `py -3 -I -B -X utf8 scripts/known_failures.py check R\meetings.trx --suite Diten.Platform.Application.Tests` → çıkış 0, 0 kırmızı. `Push-Location frontend/Diten.Web; npx vitest run tests/meetings-honest-flags.test.js tests/meetings-att-fix1.test.js tests/meetings-att-fix2.test.js tests/meetings-reason-code-bridge.test.js tests/meetings-follow-up.test.js tests/wcn-review-meeting-flow.test.js tests/minutes-editor-lock.test.js tests/meetings-attendee-search.test.js tests/meetings-unknown-user-fallback.test.js; Pop-Location` → 0 kırmızı. Çıkış 1 ya da 2 ise DUR.
3. Kabul satırları, her biri için test adı ya da çıktı: S14-1 (uçlar: liste, tekil, oluşturma, lookup; K-4), S14-2, S14-3, S14-4, S14-5, S14-6.
4. Kademe 3 (mimari): `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests -c Debug --results-directory R --logger "trx;LogFileName=arch.trx"`, sonra aynı `fingerprint` komutu `R\arch.trx` için → çıktı `R\base\arch-fingerprint.txt` ile birebir aynı. `known_failures.py check` çıkışı 1 yalnız bu durumda kabul edilir; çıkış 2 ya da fark DUR.
5. Sabotaj. Her biri elle, yalnız İzinli yollarda; önce ve sonra `Get-FileHash -Algorithm SHA256 <dosya>` aynı değeri verir. Kırmızı test adını yaz, geri al, yeşil. C# sabotajında önce ve geri alınca `dotnet build T -c Debug` koş: `--no-build` eski ikiliyi çalıştırır.
   - Bir argümanlı `ToDto(MeetingType)` `Capabilities`'i null bıraksın → tür ucu satırı kırmızı.
   - `form.js` içindeki not çizim satırını sil → çizim satırı kırmızı.
   - `flag-notes.js`'te e-imza notunu sabit `false` ile çiz (`eSignatureConnected` okuma) → `meetings-honest-flags` durum satırı kırmızı (paket satır 1689–1690).
   - `MeetingTypesIndex.fr.resx`'te bir değere `Part 11` ekle → resx taraması kırmızı (paket satır 1690).
   - `types/index.js`'e `eSignatureConnected: false` yaz → kaynak taraması kırmızı.
   - `MeetingTypeMapping.ToDto` içinde `capabilities`'i yok say, `Current` geç → C# iki durum satırı kırmızı.
   - `MeetingQueryHandlers.cs`'te `MeetingTypeRequiresESignature` atamasını sil → C# satırı kırmızı.
   - `types/form.js`'te `applyFlagNotes` çağrısını sil → tür formu çizim satırı kırmızı.
   - `types/index.js`'te rozet koşulunu kaldır → rozet satırı kırmızı (S14-2).
   - `minutes-editor.js`'te not `toggle` satırını sil → editör çizim satırı kırmızı.
   - `MeetingQueryHandlers.cs` lookup satırında `MeetingCapabilities.Current`'ı çıkar → C# lookup satırı kırmızı.
6. Kapsam ölçütleri, çıktıları rapora: `git diff --stat <Expected HEAD>` yalnız İzinli yollar; `git ls-files --others --exclude-standard` yalnız İzinli yollar; `git diff <Expected HEAD> -- services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingCommandHandlers.cs services/Diten.Platform/src/Diten.Platform.API gateway execution .antigravity docs tests/architecture` boş; `git diff --check` temiz.

**CT kabul adımı (işçi koşmaz; DL-14 E3 kanıtı):** çalışan ortamda tür formu, tür listesi, `RequiresESignature = true` türünde bir toplantının ayrıntısı ve tutanak editörü; `en`, `tr`, `ar`. `GET /Meetings/api/types` ve `/lookups/types` yanıtında `capabilities` görülür.

Durma koşulları:
- Worktree HEAD, dal ya da temizlik beklenenden farklı.
- `pack_approval.py check` çıkış 0 değil.
- Taban kırmızı, Mongo başlamıyor, `npm ci` ya da `dotnet restore` başarısız.
- Eklemeli alan bir sözleşme testini ya da JSON anlık görüntüsünü kırıyor: DUR, sor; `sözleşme` sinyali o zaman yeniden değerlendirilir.
- S28 ya da başka bir iş tabanı değiştirdi ve K-8 konumları artık yok: DUR, CT yeniden ölçer.
- `MeetingTypeLookup` başka bir modülde işlenirken yeni alanla kırılıyor (`WorkCenterNext/app.js:9758`).
- İzinli yolların dışına çıkmak, paket kuralıyla çözülemeyen bir seçim ya da başka modülde düzeltme gerekiyor (XMC-001).
- Bir dilde terim belirsiz: DUR, sor.
- Kademe 2'de `known_failures.py` çıkış 1 ya da 2; kademe 3'te çıkış 2 ya da taban parmak iziyle fark. Kayıt dosyasına dokunma.
- 15 dakika boyunca işlemci yükü 80'in altına inmiyor.

Rapor formatı: SOP §22 yapılandırılmış rapor.
- Başlıklar: Agent Verdict · Branch / HEAD · Worktree status · Changed files · Golden/Contract flow · Sub-flows · Failure paths · Tests · Persistence evidence · Security/RBAC/Tenant evidence · Audit/Evidence · Observability · Migration/Rollback · Decisions · Blockers · Known gaps · Out-of-scope changes.
- Tests: taban ve son sayılar; yeni satırlar için dosya:satır; sabotajlarda kırmızı test adları ve özet değerleri; TRX yolları; `known_failures.py` çıktıları.
- Decisions: metin tercihleri, sorulan terimler. Sahip ve CT kararları buraya yazılmaz, yalnız anılır.
- Known gaps, en az: yazma yanıtlarında `capabilities` null (K-3); güncelleme gövdesiz (K-4); ilk tür formu S16 sonrası (K-5); `Help.MEETINGTYPES.Step4` S16 ve S18 ile güncellenmeli; S16 ve S18 kendi anahtarını açar; çalışan ekran CT'de; mimari kademedeki taban kırmızıları bu işin değil; yazma yanıtında `meetingTypeRequiresESignature` `false` döner (K-3).
- Her iddia için yol:satır ya da komut çıktısı verilir. Ölçmediğini yaz.

Senin PASS'in kapanış değildir; kabul CT'nindir.
