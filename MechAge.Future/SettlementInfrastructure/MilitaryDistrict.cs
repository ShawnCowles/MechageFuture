using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class MilitaryDistrict : ISettlementInfrastructure
{
    public string Name => "Military District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1250;
    public double MineralConstructionCost => 500;
    public double AlloyConstructionCost => 500;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier(),
        new Soldier()
    ];
}
