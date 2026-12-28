using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public class BasicLaboratoryDistrictType : DistrictType
{
    public override int BuildPriority => 4;
    public override double TechnologyScoreRequirement => 0;
    public override double IndustryConstructionCost => 300;
    public override int ConstructionDays => 200;

    public override double GetIdealNetResource(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Tech
            ? BasicLaboratoryDistrict.BaseTechnologyProduction
            : 0;
    }

    public override bool CanBeBuiltHere(Region region)
    {
        return true;
    }

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return settlement.WorkforcePercent > 0.8
            && settlement.IdealNetProduction[EconomicResource.Tech] < 1;
    }

    public override IDistrict CreateDistrict()
    {
        return new BasicLaboratoryDistrict();
    }
}

public class BasicLaboratoryDistrict : IDistrict
{
    public const int BaseTechnologyProduction = 10;

    public string Name => "Basic Laboratory District";
    public double StockpileLimit => 500;
    public double WorkforceNeeded => 250;
    public double Housing => 0;
    public double Squalor => 0;
    public double Sickness => 0;

    public double GetConsumption(EconomicResource resource, Settlement settlement)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetIdealProduction(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Tech ? BaseTechnologyProduction : 0;
    }

    public double GetIdealConsumption(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetProduction(EconomicResource resource, Settlement settlement)
    {
        if (resource == EconomicResource.Tech)
        {
            return BaseTechnologyProduction * settlement.WorkforcePercent;
        }

        return 0;
    }
}
