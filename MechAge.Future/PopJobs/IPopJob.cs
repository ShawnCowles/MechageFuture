using MechAge.Future;

namespace MechAge.Future.PopJobs;

public interface IPopJob
{
    string Name { get; }
    int Priority { get; }
    Pop? AssignedPop { get; set; }
    double FoodConsumption { get; }
    double ConsumerGoodsConsumption { get; }
    double WaterConsumption { get; }
    double MineralsConsumption { get; }
    double AlloyConsumption { get; }
    double FoodProduction { get; }
    double ConsumerGoodsProduction { get; }
    double WaterProduction { get; }
    double MineralsProduction { get; }
    double AlloyProduction { get; }
    double AmenitiesProduction { get; }
    double SecurityProduction { get; }
    double PhysicsTechPointsProduction => 0;
    double LifeTechPointsProduction => 0;
    double EngineeringTechPointsProduction => 0;
}
