using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.SettlementInfrastructure;

public interface IDistrict
{
    string Name { get; }
    double StockpileLimit { get; }
    double WorkforceNeeded { get; }


    double Housing { get; }
    double Squalor { get; }
    double Sickness { get; }

    double GetProduction(EconomicResource resource, Settlement settlement);
    double GetConsumption(EconomicResource resource, Settlement settlement);
    double GetIdealProduction(EconomicResource resource, Region region);
    double GetIdealConsumption(EconomicResource resource, Region region);
}
