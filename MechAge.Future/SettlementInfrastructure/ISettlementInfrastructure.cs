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
    bool IsUnderConstruction { get; }
    int ConstructionDaysRemaining { get; }
}
