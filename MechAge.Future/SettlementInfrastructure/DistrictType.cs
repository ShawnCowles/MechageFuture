using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public abstract class DistrictType
{
    public abstract int BuildPriority { get; }
    public abstract double TechnologyScoreRequirement { get; }
    public abstract double IndustryConstructionCost { get; }
    public abstract int ConstructionDays { get; }

    public abstract double GetIdealNetResource(EconomicResource resource, Region region);
    public abstract bool CanBeBuiltHere(Region region);
    public abstract bool ShouldBeBuilt(Settlement settlement);
    public abstract IDistrict CreateDistrict();
}
