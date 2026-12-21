namespace MechAge.Future.SettlementInfrastructure;

public sealed class InfrastructureUnderConstruction : ISettlementInfrastructure
{
    public InfrastructureUnderConstruction(ISettlementInfrastructure infrastructure)
    {
        ArgumentNullException.ThrowIfNull(infrastructure);

        if (infrastructure.IsUnderConstruction)
        {
            throw new ArgumentException("Infrastructure is already under construction.", nameof(infrastructure));
        }

        Infrastructure = infrastructure;
        ConstructionDaysRemaining = infrastructure.ConstructionDays;
    }

    public ISettlementInfrastructure Infrastructure { get; }
    public string Name => Infrastructure.Name;
    public double Housing => 0;
    public double StockpileLimit => 0;
    public IReadOnlyList<PopJobs.IPopJob> Jobs => [];
    public int ConstructionDays => Infrastructure.ConstructionDays;
    public double MineralConstructionCost => Infrastructure.MineralConstructionCost;
    public double AlloyConstructionCost => Infrastructure.AlloyConstructionCost;
    public bool IsUnderConstruction => ConstructionDaysRemaining > 0;
    public int ConstructionDaysRemaining { get; private set; }

    internal bool AdvanceConstruction()
    {
        if (ConstructionDaysRemaining <= 0)
        {
            return true;
        }

        ConstructionDaysRemaining--;
        return ConstructionDaysRemaining == 0;
    }
}
