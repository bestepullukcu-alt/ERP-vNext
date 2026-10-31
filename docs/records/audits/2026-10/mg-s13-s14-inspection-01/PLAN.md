# MG-MEET S13 ve S14 taslak planı (v0.1, dağıtım izni değil)

Modül: MOD-0357 Management Review & Cadence (Toplantılar). Kuyruk: `mg`. Ölçüm tabanı: `d53e32dce25725ce14ef3b2077e53cc5703dbe97`.
Paket yetkisi: `execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md` (§24.8, §24.9, §26 DL-13 ve DL-14).

## MG-MEET-S13-P1 (S13 P1) · Risk LOW · sinyal yok

**Kapsam:** Yedi toplantı sayfasının "?" panel metnini 7 dilde yazar, katalog satırlarını ve üç gizli sayfanın sayfa kodunu ekler, borç defterini 7 satır küçültür.

**Bağımlılık:** Paket tablosunda yok (§24.7). S28'den bağımsız. P2'den önce gelir.

**İzinli yollar:**
- `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx`
- `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`
- `frontend/Diten.Web/Views/Meetings/Create.cshtml`
- `frontend/Diten.Web/Views/Meetings/Edit.cshtml`
- `frontend/Diten.Web/Views/Meetings/Details.cshtml`
- `frontend/Diten.Web/tests/meetings-page-help.test.js` (yeni)
- `docs/roadmap/backlog/page-help-ledger.md`

**Korunan yollar:** `services/**`, `execution/**`, `.antigravity/**`, `AGENTS.md`, `.github/**`, `gateway/Diten.ApiGateway/ocelot.json`, `gateway/**`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `frontend/Diten.Web/Views/Shared/**`, `frontend/Diten.Web/Views/Archive/**`, `frontend/Diten.Web/Controllers/**`, `frontend/Diten.Web/Resources/SharedResource*.resx`, `frontend/Diten.Web/Resources/Views/**`, `frontend/Diten.Web/Services/Navigation/**`, `frontend/Diten.Web/wwwroot/assets/js/shared/**`, `frontend/Diten.Web/wwwroot/assets/js/Meetings/**`, `frontend/Diten.Web/wwwroot/assets/vendor/**`, `frontend/Diten.Web/wwwroot/assets/css/**`, `frontend/Diten.Web/Views/Meetings/MinutesEditor/**`, `frontend/Diten.Web/tests/page-help-ledger.test.js`, `frontend/Diten.Web/tests/page-help-rule-contract.test.js`, `frontend/Diten.Web/tests/help-panel-v2.test.js`, `frontend/Diten.Web/tests/diten-tour-targets.test.js`, `docs/records/**`, `tests/architecture/**`, `tests/known-failures.tsv`

## MG-MEET-S13-P2 (S13 P2) · Risk MEDIUM · sinyal yok

**Kapsam:** Liste ve ayrıntı sayfasında turu kaydeder ve işaretlerini koyar, tur metnini 7 dilde yazar, `create` hakkı olmayan okuyucudan "Yeni" düğmesini ve tur adımını kaldırır.

**Bağımlılık:** S13 P1'in commit'i. Paket tablosunda başka bağımlılık yok. S28'den bağımsız. Sonunda CT tarayıcıda ölçer (paket satır 3315).

**İzinli yollar:**
- `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx`
- `frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour-catalog.js`
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/index.js`
- `frontend/Diten.Web/Views/Meetings/Index.cshtml`
- `frontend/Diten.Web/Views/Meetings/Details.cshtml`
- `frontend/Diten.Web/tests/diten-tour-targets.test.js`
- `frontend/Diten.Web/tests/meetings-tour.test.js` (yeni)

**Korunan yollar:** `services/**`, `execution/**`, `.antigravity/**`, `AGENTS.md`, `.github/**`, `gateway/Diten.ApiGateway/ocelot.json`, `gateway/**`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `frontend/Diten.Web/Views/Shared/**`, `frontend/Diten.Web/Views/Archive/**`, `frontend/Diten.Web/Controllers/**`, `frontend/Diten.Web/Resources/SharedResource*.resx`, `frontend/Diten.Web/Resources/Views/**`, `frontend/Diten.Web/Services/**`, `frontend/Diten.Web/wwwroot/assets/js/shared/diten-tour.js`, `frontend/Diten.Web/wwwroot/assets/js/shared/diten-help.js`, `frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js`, `frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js`, `frontend/Diten.Web/wwwroot/assets/js/Meetings/calendar.js`, `frontend/Diten.Web/wwwroot/assets/vendor/**`, `frontend/Diten.Web/wwwroot/assets/css/**`, `frontend/Diten.Web/Views/Meetings/_Filter.cshtml`, `frontend/Diten.Web/Views/Meetings/MinutesEditor/**`, `frontend/Diten.Web/tests/diten-tour.test.js`, `docs/**`, `tests/architecture/**`, `tests/known-failures.tsv`

## MG-MEET-S14-P1 (S14) · Risk MEDIUM · sinyal yok

**Kapsam:** Tek bir sunucu anahtar kümesinden (`MeetingCapabilities`) tür ekranı, toplantı ayrıntısı ve tutanak editöründe hangi bayrağın bugün etkin olmadığını 7 dilde gösterir; davranış değiştirmez.

**Bağımlılık:** Paket tablosunda yok (§24.7). S13'ten bağımsız. S16 ve S18 bu işe bağlıdır (yalnız anahtar açar). S28 ile aynı anda yürüyebilir; ortak dosyalar aşağıda.

**İzinli yollar:**
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Services/MeetingCapabilities.cs` (yeni)
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/MeetingModels.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingTypeCommandHandlers.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/QueryHandlers/MeetingQueryHandlers.cs`
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/MeetingCapabilitiesTests.cs` (yeni)
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/flag-notes.js` (yeni)
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/form.js`
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/minutes-editor.js`
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/types/index.js`
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/types/form.js`
- `frontend/Diten.Web/Views/Meetings/Details.cshtml`
- `frontend/Diten.Web/Views/Meetings/MinutesEditor/Index.cshtml`
- `frontend/Diten.Web/Views/Meetings/MeetingTypes/Index.cshtml`
- `frontend/Diten.Web/Views/Meetings/MeetingTypes/Create.cshtml`
- `frontend/Diten.Web/Views/Meetings/MeetingTypes/Edit.cshtml`
- `frontend/Diten.Web/Views/Meetings/MeetingTypes/_Form.cshtml`
- `frontend/Diten.Web/Views/Meetings/MeetingTypes/_IndexL10n.cshtml`
- `frontend/Diten.Web/Resources/Views/Meetings/MeetingsIndex.{en,tr,fr,es,zh,ar,ru}.resx`
- `frontend/Diten.Web/Resources/Views/Meetings/MeetingTypes/MeetingTypesIndex.{en,tr,fr,es,zh,ar,ru}.resx`
- `frontend/Diten.Web/Resources/Views/Meetings/MinutesEditor/MinutesEditorIndex.{en,tr,fr,es,zh,ar,ru}.resx`
- `frontend/Diten.Web/tests/meetings-honest-flags.test.js` (yeni)

**Korunan yollar:** `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingCommandHandlers.cs`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Commands/**`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**`, `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**`, `services/Diten.Platform/src/Diten.Platform.API/**`, `services/Diten.Platform/src/Diten.Platform.Domain/**`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/**`, `services/Diten.AuthService/**`, `execution/**`, `.antigravity/**`, `AGENTS.md`, `.github/**`, `gateway/Diten.ApiGateway/ocelot.json`, `gateway/**`, `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `frontend/Diten.Web/Views/Shared/**`, `frontend/Diten.Web/Views/Archive/**`, `frontend/Diten.Web/Controllers/**`, `frontend/Diten.Web/Resources/SharedResource*.resx`, `frontend/Diten.Web/Resources/PageHelpResource*.resx`, `frontend/Diten.Web/Resources/Views/Meetings/Report/**`, `frontend/Diten.Web/Resources/Views/Meetings/Series/**`, `frontend/Diten.Web/wwwroot/assets/js/shared/**`, `frontend/Diten.Web/wwwroot/assets/js/Meetings/api.js`, `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**`, `frontend/Diten.Web/wwwroot/assets/css/**`, `frontend/Diten.Web/Views/Meetings/MeetingTypes/_DataTable.cshtml`, `frontend/Diten.Web/Views/Meetings/_IndexL10n.cshtml`, `frontend/Diten.Web/Views/Meetings/MinutesEditor/_IndexL10n.cshtml`, `docs/**`, `tests/architecture/**`, `tests/known-failures.tsv`

## S28 izinli yollarıyla çakışma

| Prompt | S28 ile ortak dosya | S28 tarafı | Etki |
|---|---|---|---|
| S13 P1, S13 P2 | yok | — | S28'in `frontend/Diten.Web/**` ya da `docs/roadmap/**` koruması S28 işçisini bağlar; aynı dosyayı değiştirmez |
| S14 | `MeetingModels.cs` | P2 (neden kodları, `:55+`), P3, P4 (yalnız geçici sabotaj) | Farklı bloklar; K-8 |
| S14 | `MeetingsIndex.{7 dil}.resx` | P2 (üç hata anahtarı) | S14 `MeetingType` satırının altına ekler; K-8 |
| S14 | `tests/.../Meetings/**` deseni | P1–P4 | S14 yalnız yeni bir dosya ekler, var olanı değiştirmez |

S14, S28'in en yoğun dosyası `MeetingCommandHandlers.cs`'e bilerek dokunmaz (K-3).

S13 ile S14 arasında tek ortak dosya: `Views/Meetings/Details.cshtml`. S13 P1 ve P2 sayfa kodu ile işaret ekler, S14 not kutusu ile betik satırı ekler; satırlar ayrıdır.
