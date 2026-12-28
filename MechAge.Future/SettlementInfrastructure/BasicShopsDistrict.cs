using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public class BasicShopsDistrictType : DistrictType
{
    public override int BuildPriority => 3;
    public override double TechnologyScoreRequirement => 0;
    public override double IndustryConstructionCost => 200;
    public override int ConstructionDays => 200;

    public override double GetIdealNetResource(EconomicResource resource, Region region)
    {
        if (resource == EconomicResource.Commerce)
        {
            return BasicShopsDistrict.BaseCommerceProduction;
        }

        return 0;
    }

    public override bool CanBeBuiltHere(Region region)
    {
        return true;
    }

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return settlement.WorkforcePercent > 0.8
            && settlement.IdealNetProduction[EconomicResource.Commerce] < 1;
    }

    public override IDistrict CreateDistrict()
    {
        return new BasicShopsDistrict();
    }
}

public class BasicShopsDistrict : IDistrict
{
    public const int BaseCommerceProduction = 10;

    public string Name => "Basic Shops District";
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
        return resource == EconomicResource.Commerce ? BaseCommerceProduction : 0;
    }

    public double GetIdealConsumption(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetProduction(EconomicResource resource, Settlement settlement)
    {
        if (resource == EconomicResource.Commerce)
        {
            return BaseCommerceProduction * settlement.WorkforcePercent;
        }

        return 0;
    }
}
