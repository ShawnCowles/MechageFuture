using MechAge.Future.PopJobs;

namespace MechAge.Future.SettlementInfrastructure;

public abstract class InfrastructureType
{
    public abstract int Priority { get; }
    public virtual double PhysicsTechScoreRequirement { get; init; }
    public virtual double LifeTechScoreRequirement { get; init; }
    public virtual double EngineeringTechScoreRequirement { get; init; }
    public abstract IEnumerable<TradeResource> GetProducedResources(Region? region);
    public virtual bool CanBeBuiltHere(Region region) => true;

    public bool MeetsTechnologyRequirements(Faction? faction)
    {
        return (faction?.PhysicsTechScore ?? 0) >= PhysicsTechScoreRequirement
            && (faction?.LifeTechScore ?? 0) >= LifeTechScoreRequirement
            && (faction?.EngineeringTechScore ?? 0) >= EngineeringTechScoreRequirement;
    }

    public abstract bool ShouldBeBuilt(Settlement settlement);
    public abstract ISettlementInfrastructure CreateInfrastructure();

    public virtual bool ShouldBeBuilt(
        Settlement settlement,
        ISettlementInfrastructure? tradeInfrastructure)
    {
        return ShouldBeBuilt(settlement)
            || (tradeInfrastructure is not null && Matches(tradeInfrastructure));
    }

    internal bool ShouldBeBuilt(
        Settlement settlement,
        Region region,
        ISettlementInfrastructure? tradeInfrastructure,
        TradeNetwork tradeNetwork)
    {
        if (!ShouldBeBuilt(settlement, tradeInfrastructure))
        {
            return false;
        }

        var deficitResources = GetProducedResources(region)
            .Where(resource => InfrastructureTypeHelpers.HasResourceDeficit(settlement, resource))
            .ToArray();

        return deficitResources.Length == 0
            || deficitResources.Any(resource => !tradeNetwork.HasRoomForResource(settlement, resource)
                || !tradeNetwork.HasReachableHigherStockpilePercent(settlement, resource));
    }

    internal bool Matches(ISettlementInfrastructure infrastructure)
    {
        return CreateInfrastructure().GetType() == infrastructure.GetType();
    }
}
