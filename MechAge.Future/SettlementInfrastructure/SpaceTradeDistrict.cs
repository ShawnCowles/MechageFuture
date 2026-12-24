using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class SpaceTradeDistrict : ISettlementInfrastructure
{
    public string Name => "Space Trade District";
    public double Housing => 10;
    public double StockpileLimit => 1000;
    public int ConstructionDays => 750;
    public double MineralConstructionCost => 300;
    public double AlloyConstructionCost => 300;
    public double PhysicsTechBonus => 0.01;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader(),
        new SpaceTrader()
    ];
}
