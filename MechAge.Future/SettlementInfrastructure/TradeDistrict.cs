using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class TradeDistrict : ISettlementInfrastructure
{
    public string Name => "Trade District";
    public double Housing => 10;
    public double StockpileLimit => 1000;
    public int ConstructionDays => 1750;
    public double MineralConstructionCost => 700;
    public double AlloyConstructionCost => 700;
    public double PhysicsTechBonus => 0.01;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader(),
        new Trader()
    ];
}
