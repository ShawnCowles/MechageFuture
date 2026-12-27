using MechAge.Future;

namespace MechAge.Future.PopJobs;

public sealed class Farmer : IPopJob
{
    public const int PeopleRepresented = 100;
    public const double DailyFoodProductionCubicMeters = 1;
    public const double DailyWaterConsumptionCubicMeters = 5;

    public string Name => "Farmer";
    public int Priority => 1;
    public Pop? AssignedPop { get; set; }
    public double FoodConsumption => 0;
    public double ConsumerGoodsConsumption => 0;
    public double WaterConsumption => DailyWaterConsumptionCubicMeters;
    public double MineralsConsumption => 0;
    public double AlloyConsumption => 0;
    public double FoodProduction => DailyFoodProductionCubicMeters;
    public double ConsumerGoodsProduction => 0;
    public double WaterProduction => 0;
    public double MineralsProduction => 0;
    public double AlloyProduction => 0;
    public double AmenitiesProduction => 0;
    public double SecurityProduction => 0;
}
