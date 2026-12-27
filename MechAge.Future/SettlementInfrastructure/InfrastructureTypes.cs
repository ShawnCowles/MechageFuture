using MechAge.Future.PopJobs;
using System.Net.Http.Headers;

namespace MechAge.Future.SettlementInfrastructure;

public sealed class TechnologyDistrictType : InfrastructureType
{
    public override int Priority => 10;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return settlement.Pops.Count > 0
            && settlement.Crowding > 0.9
            && settlement.DailyResourceShortfalls.Count == 0
            && !InfrastructureTypeHelpers.IsUnderConstruction<TechnologyDistrict>(settlement);
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new TechnologyDistrict();
}

public sealed class GovernmentDistrictType : InfrastructureType
{
    public override int Priority => 7;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        var guardJobCount = settlement.Infrastructure
            .SelectMany(infrastructure => infrastructure is InfrastructureUnderConstruction construction
                ? construction.Infrastructure.Jobs
                : infrastructure.Jobs)
            .Count(job => job is Guard);
        var requiredGuardJobCount = settlement.Pops.Count / 10.0;

        return settlement.Crowding > 0.9
            && guardJobCount < requiredGuardJobCount;
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new GovernmentDistrict();
}

public sealed class HydroponicsDistrictType : InfrastructureType
{
    public override int Priority => 1;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [TradeResource.Food];

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return InfrastructureTypeHelpers.HasResourceDeficit(settlement, TradeResource.Food);
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new HydroponicsDistrict();
}

public sealed class FactoryDistrictType : InfrastructureType
{
    public override int Priority => 2;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [TradeResource.ConsumerGoods];

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return InfrastructureTypeHelpers.HasResourceDeficit(settlement, TradeResource.ConsumerGoods);
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new FactoryDistrict();
}

public sealed class ExtractionDistrictType : InfrastructureType
{
    public override int Priority => 0;
    public override bool CanBeBuiltHere(Region region) => region.Location == RegionLocation.Ground;

    public override IEnumerable<TradeResource> GetProducedResources(Region? region)
    {
        if (region?.IceAbundance > 0)
        {
            yield return TradeResource.Water;
        }

        if (region?.MineralsAbundance > 0)
        {
            yield return TradeResource.Minerals;
        }
    }

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return (settlement.Region?.IceAbundance > 0
                && InfrastructureTypeHelpers.HasResourceDeficit(settlement, TradeResource.Water))
            || (settlement.Region?.MineralsAbundance > 0
                && InfrastructureTypeHelpers.HasResourceDeficit(settlement, TradeResource.Minerals));
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new ExtractionDistrict();
}

public sealed class FoundryDistrictType : InfrastructureType
{
    public override int Priority => 6;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [TradeResource.Alloy];

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return InfrastructureTypeHelpers.HasResourceDeficit(settlement, TradeResource.Alloy);
    }

    public override ISettlementInfrastructure CreateInfrastructure() => new FoundryDistrict();
}

public sealed class CommercialDistrictType : InfrastructureType
{
    public override int Priority => 8;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

public override bool ShouldBeBuilt(Settlement settlement) => false;
    public override ISettlementInfrastructure CreateInfrastructure() => new CommercialDistrict();
}

public sealed class MilitaryDistrictType : InfrastructureType
{
    public override int Priority => 9;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

public override bool ShouldBeBuilt(Settlement settlement) => false;
    public override ISettlementInfrastructure CreateInfrastructure() => new MilitaryDistrict();
}

public sealed class TradeDistrictType : InfrastructureType
{
    public override int Priority => 3;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

public override bool CanBeBuiltHere(Region region) => region.Location == RegionLocation.Ground;
    public override bool ShouldBeBuilt(Settlement settlement) => false;
    public override ISettlementInfrastructure CreateInfrastructure() => new TradeDistrict();
}

public sealed class SpaceportType : InfrastructureType
{
    public override int Priority => 4;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

public override bool CanBeBuiltHere(Region region) => region.Location == RegionLocation.Ground;
    public override bool ShouldBeBuilt(Settlement settlement) => !settlement.Infrastructure.Any(x => x is Spaceport);
    public override ISettlementInfrastructure CreateInfrastructure() => new Spaceport();
}

public sealed class SpaceTradeDistrictType : InfrastructureType
{
    public override int Priority => 5;
    public override IEnumerable<TradeResource> GetProducedResources(Region? region) => [];

public override bool CanBeBuiltHere(Region region) => region.Location == RegionLocation.Space;
    public override bool ShouldBeBuilt(Settlement settlement) => false;
    public override ISettlementInfrastructure CreateInfrastructure() => new SpaceTradeDistrict();
}

internal static class InfrastructureTypeHelpers
{
    internal static bool HasResourceDeficit(Settlement settlement, TradeResource resource)
    {
        return settlement.CalculateNetResourceProduction()[resource] <= 0
            || settlement.DailyResourceShortfalls.Contains(resource);
    }

    internal static bool IsUnderConstruction<TInfrastructure>(Settlement settlement)
        where TInfrastructure : class, ISettlementInfrastructure
    {
        return settlement.Infrastructure
            .OfType<InfrastructureUnderConstruction>()
            .Any(construction => construction.Infrastructure is TInfrastructure);
    }
}
