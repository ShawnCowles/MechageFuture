using MechAge.Future;

namespace MechAge.Future.PopJobs;

public sealed class Shopkeeper : IPopJob
{
    public string Name => "Shopkeeper";
    public int Priority => 8;
    public Pop? AssignedPop { get; set; }
    public double FoodConsumption => 0;
    public double ConsumerGoodsConsumption => 1;
    public double WaterConsumption => 0;
    public double MineralsConsumption => 0;
    public double AlloyConsumption => 0;
    public double FoodProduction => 0;
    public double ConsumerGoodsProduction => 0;
    public double WaterProduction => 0;
    public double MineralsProduction => 0;
    public double AlloyProduction => 0;
    public double AmenitiesProduction => 10;
    public double SecurityProduction => 0;
}
