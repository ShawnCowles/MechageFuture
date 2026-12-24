using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class Spaceport : ISettlementInfrastructure
{
    public string Name => "Spaceport";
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
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader(),
        new OrbitalTrader()
    ];
}
