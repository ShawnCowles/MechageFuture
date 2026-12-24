using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class HydroponicsDistrict : ISettlementInfrastructure
{
    public string Name => "Hydroponics District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1050;
    public double MineralConstructionCost => 900;
    public double AlloyConstructionCost => 100;
    public double LifeTechBonus => 0.01;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer(),
        new Farmer()
    ];
}
