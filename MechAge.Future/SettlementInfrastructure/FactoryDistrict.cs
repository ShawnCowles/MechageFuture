using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class FactoryDistrict : ISettlementInfrastructure
{
    public string Name => "Factory District";
    public double Housing => 10;
    public double StockpileLimit => 200;
    public int ConstructionDays => 1100;
    public double MineralConstructionCost => 800;
    public double AlloyConstructionCost => 200;
    public double EngineeringTechBonus => 0.01;
    public bool IsUnderConstruction => false;
    public int ConstructionDaysRemaining => 0;
    public IReadOnlyList<IPopJob> Jobs { get; } =
    [
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan(),
        new Artisan()
    ];
}
