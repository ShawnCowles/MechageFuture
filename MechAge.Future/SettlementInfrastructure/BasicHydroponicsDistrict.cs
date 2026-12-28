using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure
{
    public class BasicHydroponicsDistrictType : DistrictType
    {
        public override int BuildPriority => 0;
        public override double TechnologyScoreRequirement => 0;
        public override double IndustryConstructionCost => 200;
        public override int ConstructionDays => 200;

        public override double GetIdealNetResource(EconomicResource resource, Region region)
        {
            if (resource == EconomicResource.Agriculture)
            {
                return BasicHydroponicsDistrict.BASE_AGRI_PRODUCTION * region.IceAbundance;
            }

            return 0;
        }

        public override bool CanBeBuiltHere(Region region)
        {
            return region.IceAbundance > 0;
        }

        public override bool ShouldBeBuilt(Settlement settlement)
        {
            return settlement.WorkforcePercent > 0.8 && settlement.IdealNetProduction[EconomicResource.Agriculture] < 1;
        }

        public override IDistrict CreateDistrict()
        {
            return new BasicHydroponicsDistrict();
        }
    }

    public class BasicHydroponicsDistrict : IDistrict
    {
        public const int BASE_AGRI_PRODUCTION = 10;
        public string Name => "Basic Hydroponics District";
        public double StockpileLimit => 1000;
        public double WorkforceNeeded => 500;
        public double Housing => 0;
        public double Squalor => 0;
        public double Sickness => 0;

        public double GetConsumption(EconomicResource resource, Settlement settlement)
        {
            if (resource == EconomicResource.Industry)
            {
                return 1;
            }

            return 0;
        }

        public double GetIdealProduction(EconomicResource resource, Region region)
        {
            if (resource == EconomicResource.Agriculture)
            {
                return BASE_AGRI_PRODUCTION * region.IceAbundance;
            }

            return 0;
        }

        public double GetIdealConsumption(EconomicResource resource, Region region)
        {
            return resource == EconomicResource.Industry ? 1 : 0;
        }

        public double GetProduction(EconomicResource resource, Settlement settlement)
        {
            if (resource == EconomicResource.Agriculture)
            {
                return BASE_AGRI_PRODUCTION * settlement.Region.IceAbundance * settlement.WorkforcePercent;
            }

            return 0;
        }
    }
}
