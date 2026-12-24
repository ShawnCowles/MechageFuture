using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class CommercialDistrict : ISettlementInfrastructure
{
    public string Name => "Commercial District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1000;
    public double MineralConstructionCost => 1000;
    public double AlloyConstructionCost => 0;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper(),
        new Shopkeeper()
    ];
}
