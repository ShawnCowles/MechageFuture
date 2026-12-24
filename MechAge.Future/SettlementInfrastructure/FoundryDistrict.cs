using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class FoundryDistrict : ISettlementInfrastructure
{
    public string Name => "Foundry District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1200;
    public double MineralConstructionCost => 600;
    public double AlloyConstructionCost => 400;
    public double EngineeringTechBonus => 0.01;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith(),
        new Smith()
    ];
}
