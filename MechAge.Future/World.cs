using MechAge.Future.CelestialBodies;
using MechAge.Future.PopJobs;

namespace MechAge.Future;

public sealed class World
{
    public List<Star> Stars { get; } = [];
    public List<Faction> Factions { get; } = [];
    public long Day { get; private set; }

    public void SimulateDay()
    {
        foreach (var star in Stars)
        {
            var bodies = star.Planets
                .SelectMany(planet => new CelestialBody[] { planet }.Concat(planet.Moons))
                .ToArray();

            foreach (var body in bodies)
            {
                SimulateBody(body);
            }

            TradeNetwork.Execute(star.Planets);
        }

        foreach (var faction in Factions)
        {
            faction.DecayTechnologyPoints();
        }

        Day++;
    }

    private static void SimulateBody(CelestialBody body)
    {
        foreach (var region in body.Regions)
        {
            var settlement = region.Settlement;
            if (settlement is null)
            {
                continue;
            }

            settlement.AdvanceConstruction();
            settlement.ResetNetDailyProduction();
            var startingStockpiles = Enum.GetValues<TradeResource>()
                .ToDictionary(resource => resource, resource => TradeNetwork.GetStockpile(settlement, resource));
            if (settlement.Pops.Count == 0)
            {
                continue;
            }

            var unrecycledWaterFraction = 1 - Math.Clamp(settlement.Faction?.RecyclingTechnology ?? 0, 0, 1);
            var foodRequired = settlement.Pops.Count * Pop.FoodConsumptionCubicMetersPerDay;
            var waterRequired = settlement.Pops.Count
                * Pop.WaterConsumptionCubicMetersPerDay
                * unrecycledWaterFraction;
            var foodConsumed = Math.Min(Math.Max(0, settlement.FoodStockpile), foodRequired);
            var waterConsumed = Math.Min(Math.Max(0, settlement.WaterStockpile), waterRequired);
            settlement.FoodStockpile = Math.Max(0, settlement.FoodStockpile - foodConsumed);
            settlement.WaterStockpile = Math.Max(0, settlement.WaterStockpile - waterConsumed);
            settlement.Growth -= (foodRequired - foodConsumed) + (waterRequired - waterConsumed);

            var totalAmenitiesProduction = 0.0;
            foreach (var pop in settlement.Pops)
            {
                var job = pop.Job;
                if (job is null)
                {
                    continue;
                }

                if (!HasRequiredInputs(settlement, job))
                {
                    continue;
                }

                settlement.FoodStockpile -= job.FoodConsumption;
                settlement.ConsumerGoodsStockpile -= job.ConsumerGoodsConsumption;
                settlement.WaterStockpile -= job.WaterConsumption * unrecycledWaterFraction;
                settlement.MineralsStockpile -= job.MineralsConsumption;
                settlement.AlloyStockpile -= job.AlloyConsumption;

                TradeNetwork.ChangeStockpile(settlement, TradeResource.Food, job.FoodProduction);
                TradeNetwork.ChangeStockpile(settlement, TradeResource.ConsumerGoods, job.ConsumerGoodsProduction);
                TradeNetwork.ChangeStockpile(settlement, TradeResource.Water, job.WaterProduction * region.IceAbundance);
                TradeNetwork.ChangeStockpile(settlement, TradeResource.Minerals, job.MineralsProduction * region.MineralsAbundance);
                TradeNetwork.ChangeStockpile(settlement, TradeResource.Alloy, job.AlloyProduction);
                if (settlement.Faction is not null)
                {
                    settlement.Faction.PhysicsTechPoints += job.PhysicsTechPointsProduction
                        * (1 + settlement.Infrastructure.Sum(infrastructure => infrastructure.PhysicsTechBonus));
                    settlement.Faction.LifeTechPoints += job.LifeTechPointsProduction
                        * (1 + settlement.Infrastructure.Sum(infrastructure => infrastructure.LifeTechBonus));
                    settlement.Faction.EngineeringTechPoints += job.EngineeringTechPointsProduction
                        * (1 + settlement.Infrastructure.Sum(infrastructure => infrastructure.EngineeringTechBonus));
                }
                totalAmenitiesProduction += job.AmenitiesProduction;
            }

            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                settlement.SetNetDailyProduction(
                    resource,
                    TradeNetwork.GetStockpile(settlement, resource) - startingStockpiles[resource]);
            }

            var happiness = Math.Clamp(totalAmenitiesProduction / settlement.Pops.Count, 0, 1);
            var housingFactor = Math.Clamp(1 - settlement.Crowding, 0, 1);
            var growthIncrease = Math.Clamp(settlement.FoodStockpile / settlement.Pops.Count, 0, 1) * housingFactor;

            foreach (var pop in settlement.Pops)
            {
                pop.Happiness = 0.9 * pop.Happiness + 0.1 * happiness;
            }

            settlement.Growth += growthIncrease * settlement.Pops.Count * Pop.IdealGrowthPerDay;
            while (settlement.Growth >= 100)
            {
                settlement.Growth -= 100;
                var newPop = new Pop();
                var availableJob = settlement.Infrastructure
                    .SelectMany(infrastructure => infrastructure.Jobs)
                    .FirstOrDefault(job => job.AssignedPop is null);
                if (availableJob is not null)
                {
                    newPop.Job = availableJob;
                }

                settlement.Pops.Add(newPop);
            }

            while (settlement.Growth <= -100 && settlement.Pops.Count > 0)
            {
                settlement.Growth += 100;
                var popToRemove = settlement.Pops[^1];
                popToRemove.Job = null;
                settlement.Pops.RemoveAt(settlement.Pops.Count - 1);
            }
        }

    }

    private static bool HasRequiredInputs(Settlement settlement, IPopJob job)
    {
        return settlement.FoodStockpile >= job.FoodConsumption
            && settlement.ConsumerGoodsStockpile >= job.ConsumerGoodsConsumption
            && settlement.WaterStockpile >= job.WaterConsumption
            && settlement.MineralsStockpile >= job.MineralsConsumption
            && settlement.AlloyStockpile >= job.AlloyConsumption;
    }
}
