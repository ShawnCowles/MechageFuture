namespace MechAge.Future.PopJobs;

public sealed class Artisan : IPopJob
{
    public string Name => "Artisan";
    public int Priority => 2;
    public Pop? AssignedPop { get; set; }
    public double FoodConsumption => 0;
    public double ConsumerGoodsConsumption => 0;
    public double WaterConsumption => 0;
    public double MineralsConsumption => 2;
    public double AlloyConsumption => 0;
    public double FoodProduction => 0;
    public double ConsumerGoodsProduction => 1;
    public double WaterProduction => 0;
    public double MineralsProduction => 0;
    public double AlloyProduction => 0;
    public double AmenitiesProduction => 0;
    public double SecurityProduction => 0;
}
