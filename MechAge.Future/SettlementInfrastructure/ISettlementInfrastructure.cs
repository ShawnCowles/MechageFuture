using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public interface ISettlementInfrastructure
{
    string Name { get; }
    double Housing { get; }
    double StockpileLimit { get; }
    IReadOnlyList<IPopJob> Jobs { get; }
    int ConstructionDays { get; }
    double MineralConstructionCost { get; }
    double AlloyConstructionCost { get; }
    double PhysicsTechBonus => 0;
    double LifeTechBonus => 0;
    double EngineeringTechBonus => 0;
    bool IsUnderConstruction { get; }
    int ConstructionDaysRemaining { get; }
}
