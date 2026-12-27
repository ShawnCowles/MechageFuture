using MechAge.Future.CelestialBodies;
using MechAge.Future.PopJobs;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;

namespace MechAge.Future;

public sealed class World
{
    private static readonly InfrastructureType[] InfrastructureTypes =
    [
        new TechnologyDistrictType(),
        new GovernmentDistrictType(),
        new HydroponicsDistrictType(),
        new FactoryDistrictType(),
        new ExtractionDistrictType(),
        new FoundryDistrictType(),
        new CommercialDistrictType(),
        new MilitaryDistrictType(),
        new TradeDistrictType(),
        new SpaceportType(),
        new SpaceTradeDistrictType()
    ];
    public Dictionary<Faction, IReadOnlyDictionary<TradeResource, double>> FactionNetResourceProduction { get; private set; } = new();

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

            FactionNetResourceProduction = Factions.ToDictionary(
                faction => faction,
                faction => (IReadOnlyDictionary<TradeResource, double>)CalculateFactionNetResourceProduction(faction));

            foreach (var settlement in settlements)
            {
                tradeCapacityNeeds.TryGetValue(settlement, out var tradeInfrastructure);
                TryBuildInfrastructure(settlement, tradeInfrastructure, tradeNetwork, FactionNetResourceProduction);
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

    private static Dictionary<TradeResource, double> CalculateFactionNetResourceProduction(Faction faction)
    {
        var netProduction = Enum.GetValues<TradeResource>()
            .ToDictionary(resource => resource, _ => 0.0);

        foreach (var settlement in faction.Settlements)
        {
            var settlementNetProduction = settlement.CalculateNetResourceProduction();
            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                netProduction[resource] += settlementNetProduction[resource];
            }
        }

        return netProduction;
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
            settlement.AssignJobs();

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

            var amenitiesHappiness = settlement.Pops.Count == 0
                ? 1
                : Math.Clamp(totalAmenitiesProduction / settlement.Pops.Count, 0, 1);
            var consumerGoodsHappiness = consumerGoodsRequired == 0
                ? 1
                : consumerGoodsConsumed / consumerGoodsRequired;
            var happiness = 0.5 * amenitiesHappiness + 0.5 * consumerGoodsHappiness;
            var housingFactor = Math.Clamp(1 - settlement.Crowding, 0, 1);
            var growthIncrease = settlement.Pops.Count == 0
                ? 0
                : Math.Clamp(settlement.FoodStockpile / settlement.Pops.Count, 0, 1) * housingFactor;

            foreach (var pop in settlement.Pops)
            {
                pop.Happiness = 0.9 * pop.Happiness + 0.1 * happiness;
            }

            settlement.Growth += growthIncrease * settlement.Pops.Count * Pop.IdealGrowthPerDay;
            var populationChanged = false;
            while (settlement.Growth >= 100)
            {
                settlement.Growth -= 100;
                settlement.Pops.Add(new Pop());
                populationChanged = true;
            }

            while (settlement.Growth <= -100 && settlement.Pops.Count > 0)
            {
                settlement.Growth += 100;
                var popToRemove = settlement.Pops[^1];
                popToRemove.Job = null;
                settlement.Pops.RemoveAt(settlement.Pops.Count - 1);
                populationChanged = true;
            }

            if (populationChanged)
            {
                settlement.AssignJobs();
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

    private static void TryBuildInfrastructure(
        Settlement settlement,
        ISettlementInfrastructure? tradeInfrastructure,
        TradeNetwork tradeNetwork,
        Dictionary<Faction, IReadOnlyDictionary<TradeResource, double>> factionNetResourceProduction)
    {
        if (settlement.Infrastructure.Count >= settlement.Size
            || settlement.Crowding < 0.9
            || settlement.Infrastructure.Any(infrastructure => infrastructure.IsUnderConstruction))
        {
            return;
        }

        if (settlement.Region is not { } region)
        {
            return;
        }

        var infrastructureToBuild = InfrastructureTypes
            .OrderBy(t => t.Priority)
            .Where(t => t.MeetsTechnologyRequirements(settlement.Faction))
            .Where(t => t.CanBeBuiltHere(region))
            .Where(t => t.ShouldBeBuilt(settlement, region, tradeInfrastructure, tradeNetwork))
            .FirstOrDefault();

        if(infrastructureToBuild != null)
        {
            settlement.TryConstruct(infrastructureToBuild.CreateInfrastructure());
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
