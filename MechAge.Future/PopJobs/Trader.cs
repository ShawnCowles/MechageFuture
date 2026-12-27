using MechAge.Future;

namespace MechAge.Future.PopJobs;

public sealed class Trader : ITraderJob
{
    public string Name => "Trader";
    public int Priority => 3;
    public double DailyTradeCapacity => 40;
    public Pop? AssignedPop { get; set; }
    public double FoodConsumption => 0;
    public double ConsumerGoodsConsumption => 0;
    public double WaterConsumption => 0;
    public double MineralsConsumption => 0;
    public double AlloyConsumption => 0;
    public double FoodProduction => 0;
    public double ConsumerGoodsProduction => 0;
    public double WaterProduction => 0;
    public double MineralsProduction => 0;
    public double AlloyProduction => 0;
    public double AmenitiesProduction => 0;
    public double SecurityProduction => 0;

    public bool CanTradeBetween(Settlement source, Settlement destination, bool sameBody, bool samePlanet)
    {
        return destination.Region?.Location == RegionLocation.Ground && sameBody;
    }

    public bool CanTradeToRegion(Region destination, bool sameBody, bool samePlanet)
    {
        return destination.Location == RegionLocation.Ground && sameBody;
    }
}
