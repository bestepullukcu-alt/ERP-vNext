# Denetim defteri - Diten.SafetyStockService

AUD-001 gecici `c` yolu, Ali'nin MOD-0191 bes komut karari. Bu yerel iz Platform merkezi denetim gunlugu degildir. `BL-501 bekliyor` (merkezi ekip, MVP'ler sonrasi); baglandiginda yerel iz korunur. Iz gorunurlugu bekliyor (dilim: policy ekrani).

## İzler

| iz | yol | tür | belirteç |
|---|---|---|---|
| safety-stock-policy-izi | c | yazıcı | IPolicyMutationStore.ExecuteAsync |
| safety-stock-manuel-miktar-izi | c | yazıcı | IManualQuantityStore.ExecuteAsync |

`PolicyMutationCommand` islemleri: Create, Revise, Submit, Approve, Reject. Her biri `MongoPolicyMutationStore.ExecuteAsync` icinde policy/revision ve `PolicyAuditAppender.AppendAsync` kaydini ayni Mongo transaction'ina yazar. Audit ekleme hatasinda transaction geri alinir (`PolicyMutationMongoTests.AuditWriteFailure_RollsBackEachCommand`). Yerel audit guncelleme veya silme arayuzu sunmaz.

`ManualQuantityCommand` islemleri: Create, Submit, Approve. `ManualQuantityMongoStore.ExecuteAsync` miktar ve audit kaydini ayni Mongo transaction'ina yazar. Audit hatasinda miktar, durum ve policy surum kilidi geri alinir (`ManualQuantityMongoTests.AuditFailure_RollsBackQuantityAndPolicyLock`). Gerekceli yerel iz gorunurlugu bekliyor (dilim: manuel miktar ekrani). BL-501 bekliyor; merkezi audit gelince bu yerel iz korunur.

MOD-0191 DL-2 (c yolu — gecici, BL-501 bekliyor): `ActivateManualQuantityCommand` ve `MigrateApprovedQuantitiesCommand` ayni `safety-stock-manuel-miktar-izi` izine `IManualQuantityStore.ExecuteAsync` uzerinden yazar. Etkinlestirme `safety-stock.manual-quantity-activated` satirini miktar durumu, surum ve policy surum kilidiyle ayni Mongo transaction'ina yazar; ayni anahtar + ayni icerik ikinci satir yazmaz (`ManualQuantityActivationMongoTests.AC_S22_SameKeySameBody_ReplaysWithoutASecondRow_SameKeyOtherBody_Conflicts`), iz hatasinda is etkisi sifirdir (`ManualQuantityActivationMongoTests.AC_S22_TrailRowFailure_LeavesZeroBusinessEffect`). K1 gecisi seri basina tek transaction'da `safety-stock.manual-quantity-activated-by-migration` satirini (aktor `system:migration-k1`) yazar; iz hatasinda seri geri alinir ve askiya alinir (`ManualQuantityMigrationMongoTests.AC_S22_MigrationTrailRowFailure_RollsTheSeriesBack`). Askiya alinan seri `safety-stock.migration-k1-series-held` satirini aski belgesiyle ayni transaction'da yazar; yazilamazsa gecis `Completed` olmaz (`ManualQuantityMigrationMongoTests.AC_S17e_WhenTheHoldCannotBeWritten_TheMarkerStaysRunning_AndReadsStayUnavailable`).

## İstisnalar

| komut | sınıf | gerekçe |
|---|---|---|

## Dolaylı

| komut | iz | üzerinden |
|---|---|---|

## Bilinen borç

BL-501 baglantisi bekliyor; kabul edilmis yerel iz silinmez.

## K2 borcu

Yok.

## Yazan sorgular

Yok.
