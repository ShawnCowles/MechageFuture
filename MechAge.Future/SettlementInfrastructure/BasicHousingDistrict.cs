using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public class BasicHousingDistrictType : DistrictType
{
    public override int BuildPriority => 1;
    public override double TechnologyScoreRequirement => 0;
    public override double IndustryConstructionCost => 100;
    public override int ConstructionDays => 200;

    public override double GetIdealNetResource(EconomicResource resource, Region region)
    {
        return 0;
    }

    public override bool CanBeBuiltHere(Region region)
    {
        return true;
    }

    public override bool ShouldBeBuilt(Settlement settlement)
    {
        return 0.9 * settlement.Housing < settlement.Population;
    }

    public override IDistrict CreateDistrict()
    {
        return new BasicHousingDistrict();
    }
}

public class BasicHousingDistrict : IDistrict
{
    public string Name => "Basic Housing District";
    public double StockpileLimit => 0;
    public double WorkforceNeeded => 0;
    public double Housing => 1000;
    public double Squalor => 0;
    public double Sickness => 0;

    public double GetConsumption(EconomicResource resource, Settlement settlement)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetIdealProduction(EconomicResource resource, Region region)
    {
        return 0;
    }

    public double GetIdealConsumption(EconomicResource resource, Region region)
    {
        return resource == EconomicResource.Industry ? 1 : 0;
    }

    public double GetProduction(EconomicResource resource, Settlement settlement)
    {
        return 0;
    }
}
