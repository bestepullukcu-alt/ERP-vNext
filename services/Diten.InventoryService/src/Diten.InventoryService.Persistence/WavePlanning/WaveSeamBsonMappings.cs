using Diten.InventoryService.Domain.Warehouse.Entities;
using MongoDB.Bson.Serialization;

namespace Diten.InventoryService.Persistence.WavePlanning;

/// <summary>
/// MOD-0180 seam storage rule (pack §5.1 X-1, X-2; AC-18): the two members MOD-0180 added to MOD-0178's documents —
/// <see cref="OutboundShipment.PickIssuance"/> and <see cref="WarehouseTask.WaveRef"/> — are NOT stored while they are null, so an outbound
/// and a pick task of a warehouse that is not wave managed are the documents they were before the seam, member for member. Every other
/// member keeps the service's representation (<c>InventoryBsonMappings</c> conventions, applied by <c>AutoMap</c>). Registered once per
/// process, before the first use of the two classes (a second host in the same test process is a no-op).
/// </summary>
public static class WaveSeamBsonMappings
{
    public static void Register()
    {
        BsonClassMap.TryRegisterClassMap<OutboundShipment>(map =>
        {
            map.AutoMap();
            map.GetMemberMap(x => x.PickIssuance).SetIgnoreIfNull(true);
        });
        BsonClassMap.TryRegisterClassMap<WarehouseTask>(map =>
        {
            map.AutoMap();
            map.GetMemberMap(x => x.WaveRef).SetIgnoreIfNull(true);
        });
    }
}
