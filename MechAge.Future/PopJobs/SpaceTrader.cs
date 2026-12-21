namespace MechAge.Future.PopJobs;

public sealed class SpaceTrader : IPopJob
{
    public string Name => "Space Trader";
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
}
