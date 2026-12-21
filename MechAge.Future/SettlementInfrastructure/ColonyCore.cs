using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class ColonyCore : ISettlementInfrastructure
{
    public string Name => "Colony Core";
    public double Housing => 10;
    public double StockpileLimit => 1000;
    public int ConstructionDays => 1250;
    public double MineralConstructionCost => 500;
    public double AlloyConstructionCost => 500;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Maintainer(),
        new Maintainer(),
        new Farmer(),
        new Farmer(),
        new Guard(),
        new Guard(),
        new Miner(),
        new Miner(),
        new Miner(),
        new Miner()
    ];
}
