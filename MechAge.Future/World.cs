using MechAge.Future.CelestialBodies;
using MechAge.Future.PopJobs;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;

namespace MechAge.Future;

public sealed class World
{
    public List<Star> Stars { get; } = [];
    public List<Faction> Factions { get; } = [];
    public long Day { get; private set; }
    public HistoryLogger HistoryLogger { get; } = new();

    public void SimulateDay()
    {
        HistoryLogger.CurrentDay = Day + 1;
        var knownSettlements = Factions
            .SelectMany(faction => faction.Settlements)
            .Concat(Stars
                .SelectMany(star => star.Planets)
                .SelectMany(planet => new CelestialBody[] { planet }.Concat(planet.Moons))
                .SelectMany(body => body.Regions)
                .Select(region => region.Settlement)
                .Where(settlement => settlement is not null)
                .Cast<Settlement>())
                    .Distinct();
            foreach (var settlement in knownSettlements)
            {
                settlement.SetHistoryLogger(HistoryLogger);
            }

            foreach (var star in Stars)
        {
            var bodies = star.Planets
                .SelectMany(planet => new CelestialBody[] { planet }.Concat(planet.Moons))
                .ToArray();

            foreach (var body in bodies)
            {
                SimulateBody(body);
            }

            var tradeNetwork = TradeNetwork.Execute(star.Planets);
            var tradeCapacityNeeds = tradeNetwork.FindTradeCapacityNeeds();
            var settlements = star.Planets
                .SelectMany(planet => new CelestialBody[] { planet }.Concat(planet.Moons))
                .SelectMany(body => body.Regions)
                .Select(region => region.Settlement)
                .Where(settlement => settlement is not null)
                .Cast<Settlement>()
                .Distinct();

            foreach (var settlement in settlements)
            {
                tradeCapacityNeeds.TryGetValue(settlement, out var tradeInfrastructure);
                TryBuildInfrastructure(settlement, tradeInfrastructure, tradeNetwork);
            }

            foreach (var faction in Factions)
            {
                TryFoundOrbitalOutpost(faction, star, tradeNetwork);
            }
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

            if (settlement.AdvanceConstruction())
            {
                AssignIdlePopsToJobs(settlement);
            }

            settlement.ResetNetDailyProduction();
            settlement.ResetDailyResourceShortfalls();
            var startingStockpiles = Enum.GetValues<TradeResource>()
                .ToDictionary(resource => resource, resource => TradeNetwork.GetStockpile(settlement, resource));
            
            var unrecycledWaterFraction = 1 - Math.Clamp(settlement.Faction?.RecyclingTechnology ?? 0, 0, 1);
            var foodRequired = settlement.Pops.Count * Pop.FoodConsumptionCubicMetersPerDay;
            var consumerGoodsRequired = settlement.Pops.Count * Pop.ConsumerGoodsConsumptionPerDay;
            var waterRequired = settlement.Pops.Count
                * Pop.WaterConsumptionCubicMetersPerDay
                * unrecycledWaterFraction;
            var foodConsumed = Math.Min(Math.Max(0, settlement.FoodStockpile), foodRequired);
            var consumerGoodsConsumed = Math.Min(Math.Max(0, settlement.ConsumerGoodsStockpile), consumerGoodsRequired);
            var waterConsumed = Math.Min(Math.Max(0, settlement.WaterStockpile), waterRequired);
            settlement.FoodStockpile = Math.Max(0, settlement.FoodStockpile - foodConsumed);
            settlement.ConsumerGoodsStockpile = Math.Max(0, settlement.ConsumerGoodsStockpile - consumerGoodsConsumed);
            settlement.WaterStockpile = Math.Max(0, settlement.WaterStockpile - waterConsumed);
            if (consumerGoodsConsumed < consumerGoodsRequired)
            {
                settlement.RecordDailyResourceShortfall(TradeResource.ConsumerGoods);
            }
            if (foodConsumed < foodRequired)
            {
                settlement.RecordDailyResourceShortfall(TradeResource.Food);
            }

            if (waterConsumed < waterRequired)
            {
                settlement.RecordDailyResourceShortfall(TradeResource.Water);
            }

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
                    RecordJobInputShortfalls(settlement, job, unrecycledWaterFraction);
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

            var amenitiesHappiness = Math.Clamp(totalAmenitiesProduction / settlement.Pops.Count, 0, 1);
            var consumerGoodsHappiness = consumerGoodsRequired == 0
                ? 1
                : consumerGoodsConsumed / consumerGoodsRequired;
            var happiness = 0.5 * amenitiesHappiness + 0.5 * consumerGoodsHappiness;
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

    private void TryFoundOrbitalOutpost(Faction faction, Star star, TradeNetwork tradeNetwork)
    {
        if (faction.Settlements.Count == 0
            || faction.PhysicsTechScore < 1
            || faction.EngineeringTechScore < 1
            || faction.Settlements.Any(settlement => settlement.Crowding <= 0.9)
            || faction.Settlements.Any(settlement => settlement.Infrastructure.Count < settlement.Size))
        {
            return;
        }

        var region = star.Planets
            .SelectMany(planet => new CelestialBody[] { planet }.Concat(planet.Moons))
            .SelectMany(body => body.Regions)
            .FirstOrDefault(region => region.Settlement is null
                && region.Location == RegionLocation.Space
                && tradeNetwork.HasTraderAbleToReach(faction, region));
        if (region is null)
        {
            return;
        }

        var outpost = new OrbitalOutpost
        {
            Name = $"{region.Name} Outpost",
            FoodStockpile = 0,
            ConsumerGoodsStockpile = 0,
            WaterStockpile = 0,
            MineralsStockpile = 0,
            AlloyStockpile = 0
        };
        region.Settlement = outpost;
        faction.AddSettlement(outpost);
        outpost.SetHistoryLogger(HistoryLogger);
        HistoryLogger.RecordSettlementFounded(outpost.Name, faction.Name, region.Name);
    }

    private static void AssignIdlePopsToJobs(Settlement settlement)
    {
        var availableJobs = settlement.Infrastructure
            .Where(infrastructure => !infrastructure.IsUnderConstruction)
            .SelectMany(infrastructure => infrastructure.Jobs)
            .Where(job => job.AssignedPop is null)
            .GetEnumerator();

        foreach (var pop in settlement.Pops.Where(pop => pop.Job is null))
        {
            if (!availableJobs.MoveNext())
            {
                break;
            }

            pop.Job = availableJobs.Current;
        }
    }

    private static void TryBuildInfrastructure(
        Settlement settlement,
        ISettlementInfrastructure? tradeInfrastructure,
        TradeNetwork tradeNetwork)
    {
        var idlePopulation = settlement.Pops.Count(pop => pop.Job is null);
        var activeConstructionCount = settlement.Infrastructure.Count(infrastructure => infrastructure.IsUnderConstruction);
        var isEmptySettlement = settlement.Pops.Count == 0 && settlement.Infrastructure.Count == 0;
        if (settlement.Infrastructure.Count >= settlement.Size
            || (!isEmptySettlement && idlePopulation <= activeConstructionCount))
        {
            return;
        }

        var technologyDistrictUnderConstruction = settlement.Infrastructure
            .OfType<InfrastructureUnderConstruction>()
            .Any(construction => construction.Infrastructure is TechnologyDistrict);
        if (!isEmptySettlement
            && settlement.Crowding > 0.9
            && settlement.DailyResourceShortfalls.Count == 0
            && !technologyDistrictUnderConstruction
            && settlement.TryConstruct(new TechnologyDistrict()))
        {
            return;
        }

        var governmentDistrictUnderConstruction = settlement.Infrastructure
            .OfType<InfrastructureUnderConstruction>()
            .Any(construction => construction.Infrastructure is GovernmentDistrict);
        if ((isEmptySettlement || settlement.Crowding > 0.9)
            && !governmentDistrictUnderConstruction
            && settlement.TryConstruct(new GovernmentDistrict()))
        {
            return;
        }

        foreach (var resource in Enum.GetValues<TradeResource>()
            .Where(resource => (settlement.NetDailyProduction[resource] < 0
                    || settlement.DailyResourceShortfalls.Contains(resource))
                && tradeNetwork.HasRoomForResource(settlement, resource)
                && !tradeNetwork.HasReachableHigherStockpilePercent(settlement, resource))
            .OrderBy(resource => settlement.NetDailyProduction[resource]))
        {
            ISettlementInfrastructure? infrastructure = resource switch
            {
                TradeResource.Food => new HydroponicsDistrict(),
                TradeResource.ConsumerGoods => new FactoryDistrict(),
                TradeResource.Water when settlement.Region?.IceAbundance > 0 => new ExtractionDistrict(),
                TradeResource.Minerals when settlement.Region?.MineralsAbundance > 0 => new ExtractionDistrict(),
                TradeResource.Alloy => new FoundryDistrict(),
                _ => null
            };

            if (infrastructure is not null && settlement.TryConstruct(infrastructure))
            {
                return;
            }
        }

        if (tradeInfrastructure is not null)
        {
            settlement.TryConstruct(tradeInfrastructure);
        }
    }

    private static void RecordJobInputShortfalls(
        Settlement settlement,
        IPopJob job,
        double unrecycledWaterFraction)
    {
        if (settlement.FoodStockpile < job.FoodConsumption)
        {
            settlement.RecordDailyResourceShortfall(TradeResource.Food);
        }

        if (settlement.ConsumerGoodsStockpile < job.ConsumerGoodsConsumption)
        {
            settlement.RecordDailyResourceShortfall(TradeResource.ConsumerGoods);
        }

        if (settlement.WaterStockpile < job.WaterConsumption * unrecycledWaterFraction)
        {
            settlement.RecordDailyResourceShortfall(TradeResource.Water);
        }

        if (settlement.MineralsStockpile < job.MineralsConsumption)
        {
            settlement.RecordDailyResourceShortfall(TradeResource.Minerals);
        }

        if (settlement.AlloyStockpile < job.AlloyConsumption)
        {
            settlement.RecordDailyResourceShortfall(TradeResource.Alloy);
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
