# Taşınabilir kaynak dayanakları · ZIP-02

Ali’nin ZIP-01 incelemesinde f19600f40 commit’ine erişememesi üzerine kaynaklar ZIP-02 içine bağımsız okunabilir görüntüler olarak eklendi. Bu commit CT’nin yerel geçmişidir; origin’de yayımlandığı iddia edilmez. Ali’nin diskte incelediği kodla bayt eşitliği ölçülmedi.

`SOURCE-MANIFEST.json`, her görüntünün ZIP içindeki adını, özgün repo yolunu, kaynak commit’ini, Git blob kimliğini, bayt/satır sayısını ve SHA-256 değerini verir. Görüntüler ZIP’in `sources/` klasöründedir; repo çalışma ağacına uygulanacak patch veya yeni kod değildir. Görüntüyü okumak için yerel CT commit’ine ya da remote dala erişmek gerekmez. İlgili Git commit bilgisi yalnız kaynak kökenini kaydeder. Alıcı, kendi dosyasının özetini manifestteki görüntüyle karşılaştırabilir; farklıysa hangi dayanağın farklı olduğunu bildirmelidir.

Kaynak baytları Git’teki özgün hâliyle korunur; checkout CRLF/LF dönüşümü yapılmaz. Satır numaraları UTF-8 metnin fiziksel satırlarıdır. Yeni taslaklardaki P/F ve repo yolu atıfları bu manifest ile ZIP üyelerine çözülür. ZIP’te kaynak görüntülerinin bulunması derleme, test, kabul, sözleşme imzası veya bu kodun çalıştırılmasına izin değildir. Sır, ortam ayarı, veritabanı, hasta verisi veya çalışma zamanı dökümü alınmadı.

| ZIP üyesi | Özgün repo yolu |
|---|---|
| `sources/01-AGENTS.md` | `AGENTS.md` |
| `sources/02-audit-trail-standard.md` | `.antigravity/rules/audit-trail-standard.md` |
| `sources/03-docs-organization.md` | `.antigravity/rules/docs-organization.md` |
| `sources/04-MOD-0230-case-intake-triage.md` | `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md` |
| `sources/05-SafetyCaseIntake.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/SafetyCaseIntake.cs` |
| `sources/06-PvgIntakeStatus.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeStatus.cs` |
| `sources/07-PvgTriageOutcome.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgTriageOutcome.cs` |
| `sources/08-PvgIntakeOptionSets.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeOptionSets.cs` |
| `sources/09-PvgIntakeFieldDefinition.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeFieldDefinition.cs` |
| `sources/10-PvgFieldSensitivity.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgFieldSensitivity.cs` |
| `sources/11-PvgIntakeField.cs` | `services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeField.cs` |
| `sources/12-PvgAuditIntent.cs` | `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgAuditIntent.cs` |
| `sources/13-PvgIntakeDraftApplicationService.cs` | `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs` |
| `sources/14-PvgIntakeDraftValidator.cs` | `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftValidator.cs` |
| `sources/15-PvgCaseIntakeTriageEndpoints.cs` | `services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs` |
| `sources/16-PvgMongoIntakeDraftStore.cs` | `services/Diten.PvgService/src/Diten.PvgService.Persistence/PvgMongoIntakeDraftStore.cs` |
| `sources/17-PvgIntakeDraftDocument.cs` | `services/Diten.PvgService/src/Diten.PvgService.Persistence/PvgIntakeDraftDocument.cs` |
| `sources/18-CentralAuditRecorder.cs` | `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditRecorder.cs` |
| `sources/19-PlatformCentralAuditClient.cs` | `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/PlatformCentralAuditClient.cs` |
| `sources/20-ICentralAuditScope.cs` | `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/ICentralAuditScope.cs` |
| `sources/21-AuditEnums.cs` | `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs` |
| `sources/22-AuditService.cs` | `services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/AuditService.cs` |
| `sources/23-AuditCorrelation.cs` | `services/Diten.Platform/src/Diten.Platform.Application/Contracts/Audit/AuditCorrelation.cs` |
| `sources/24-AuditActorTypeResolver.cs` | `services/Diten.Platform/src/Diten.Platform.Application/Contracts/Audit/AuditActorTypeResolver.cs` |
| `sources/25-MOD-0021-FU03-central-audit-forwarder-extensions.md` | `execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md` |
| `sources/26-2026-12-08-3dc65ab1.md` | `docs/records/reviews/MOD-0021-FU03/2026-12-08-3dc65ab1.md` |
