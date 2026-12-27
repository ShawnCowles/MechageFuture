namespace MechAge.Future.PopJobs;

public sealed class Researcher : IPopJob
{
    public string Name => "Researcher";
    public int Priority => 10;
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
    public double PhysicsTechPointsProduction => 0.0001;
    public double LifeTechPointsProduction => 0.0001;
    public double EngineeringTechPointsProduction => 0.0001;
}
