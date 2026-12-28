using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public class BasicFactoryDistrictType : DistrictType
{
    public override int BuildPriority => 2;
    public override double TechnologyScoreRequirement => 0;
    public override double IndustryConstructionCost => 200;
    public override int ConstructionDays => 200;

    public override double GetIdealNetResource(EconomicResource resource, Region region)
    {
        if (resource == EconomicResource.Industry)
        {
            return BasicFactoryDistrict.BaseIndustryProduction * region.MineralsAbundance;
        }

        return 0;
    }

    public override bool CanBeBuiltHere(Region region)
    {
        return region.MineralsAbundance > 0;
    }

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return settlement.WorkforcePercent > 0.8
            && settlement.IdealNetProduction[EconomicResource.Industry] < 1;
    }

    public override IDistrict CreateDistrict()
    {
        return new BasicFactoryDistrict();
    }
}

public class BasicFactoryDistrict : IDistrict
{
    public const int BaseIndustryProduction = 10;

    public string Name => "Basic Factory District";
    public double StockpileLimit => 1000;
    public double WorkforceNeeded => 500;
    public double Housing => 0;
    public double Squalor => 0;
    public double Sickness => 0;

    public double GetConsumption(EconomicResource resource, Settlement settlement)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetIdealProduction(EconomicResource resource, Region region)
    {
        if (resource == EconomicResource.Industry)
        {
            return BaseIndustryProduction * region.MineralsAbundance;
        }

        return 0;
    }

    public double GetIdealConsumption(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetProduction(EconomicResource resource, Settlement settlement)
    {
        if (resource == EconomicResource.Industry)
        {
            return BaseIndustryProduction
                * settlement.Region!.MineralsAbundance
                * settlement.WorkforcePercent;
        }

        return 0;
    }
}
