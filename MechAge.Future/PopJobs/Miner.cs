using MechAge.Future;

namespace MechAge.Future.PopJobs;

public sealed class Miner : IPopJob
{
    public const int PeopleRepresented = 100;
    public const double DailyResourceProductionCubicMeters = 10;

    public string Name => "Miner";
    public int Priority => 0;
    public Pop? AssignedPop { get; set; }
    public double FoodConsumption => 0;
    public double ConsumerGoodsConsumption => 0;
    public double WaterConsumption => 0;
    public double MineralsConsumption => 0;
    public double AlloyConsumption => 0;
    public double FoodProduction => 0;
    public double ConsumerGoodsProduction => 0;
    public double WaterProduction => DailyResourceProductionCubicMeters;
    public double MineralsProduction => DailyResourceProductionCubicMeters;
    public double AlloyProduction => 0;
    public double AmenitiesProduction => 0;
    public double SecurityProduction => 0;
}
