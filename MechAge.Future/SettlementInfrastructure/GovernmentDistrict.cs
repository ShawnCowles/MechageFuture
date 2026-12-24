using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class GovernmentDistrict : ISettlementInfrastructure
{
    public string Name => "Government District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1000;
    public double MineralConstructionCost => 1000;
    public double AlloyConstructionCost => 0;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard(),
        new Guard()
    ];
}
