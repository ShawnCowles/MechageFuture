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

            SimulateTrading(star.Planets);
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
                .ToDictionary(resource => resource, resource => GetStockpile(settlement, resource));
            if (settlement.Pops.Count == 0)
            {
                continue;
            }

            var unrecycledWaterFraction = 1 - Math.Clamp(settlement.Faction?.RecyclingTechnology ?? 0, 0, 1);
            foreach (var pop in settlement.Pops)
            {
                settlement.FoodStockpile -= Pop.FoodConsumptionCubicMetersPerDay;
                settlement.WaterStockpile -= Pop.WaterConsumptionCubicMetersPerDay * unrecycledWaterFraction;
            }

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

                ChangeStockpile(settlement, TradeResource.Food, job.FoodProduction);
                ChangeStockpile(settlement, TradeResource.ConsumerGoods, job.ConsumerGoodsProduction);
                ChangeStockpile(settlement, TradeResource.Water, job.WaterProduction * region.IceAbundance);
                ChangeStockpile(settlement, TradeResource.Minerals, job.MineralsProduction * region.MineralsAbundance);
                ChangeStockpile(settlement, TradeResource.Alloy, job.AlloyProduction);
                totalAmenitiesProduction += job.AmenitiesProduction;
            }

            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                settlement.SetNetDailyProduction(
                    resource,
                    GetStockpile(settlement, resource) - startingStockpiles[resource]);
            }

            var happiness = Math.Clamp(totalAmenitiesProduction / settlement.Pops.Count, 0, 1);
            var housingCapacity = settlement.Infrastructure.Sum(infrastructure => infrastructure.Housing);
            var housingFactor = Math.Clamp(housingCapacity / settlement.Pops.Count, 0, 1);
            var growthIncrease = Math.Clamp(settlement.FoodStockpile / settlement.Pops.Count, 0, 1) * housingFactor;

            foreach (var pop in settlement.Pops)
            {
                pop.Happiness = 0.9 * pop.Happiness + 0.1 * happiness;
            }

            settlement.Growth += growthIncrease * settlement.Pops.Count;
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
        }

    }

    private static void SimulateTrading(IReadOnlyCollection<Planet> planets)
    {
        var settlementsByBody = planets
            .SelectMany(planet => new (CelestialBody Body, Planet HostPlanet)[] { (Body: planet, HostPlanet: planet) }
                .Concat(planet.Moons.Select(moon => (Body: (CelestialBody)moon, HostPlanet: planet))))
            .SelectMany(entry => entry.Body.Regions
                .Where(region => region.Settlement is not null)
                .Select(region => (Settlement: region.Settlement!, Body: entry.Body, HostPlanet: entry.HostPlanet)))
            .ToArray();
        var settlements = settlementsByBody.Select(entry => entry.Settlement).ToArray();
        var bodyBySettlement = settlementsByBody.ToDictionary(entry => entry.Settlement, entry => entry.Body);
        var planetBySettlement = settlementsByBody.ToDictionary(entry => entry.Settlement, entry => entry.HostPlanet);
        var regionBySettlement = settlementsByBody.ToDictionary(entry => entry.Settlement, entry => entry.Body.Regions
            .First(region => ReferenceEquals(region.Settlement, entry.Settlement)));
        var availableSurplus = new Dictionary<(Settlement Settlement, TradeResource Resource), double>();
        var unmetNeed = new Dictionary<(Settlement Settlement, TradeResource Resource), double>();
        var availableGrowth = settlements.ToDictionary(settlement => settlement, settlement => Math.Max(0, settlement.Growth));

        foreach (var settlement in settlements)
        {
            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                var stockpile = GetStockpile(settlement, resource);
                var difference = stockpile - Settlement.StartingStockpileAmount;
                availableSurplus[(settlement, resource)] = Math.Max(0, difference);
                unmetNeed[(settlement, resource)] = Math.Min(
                    Math.Max(0, -difference),
                    Math.Max(0, settlement.StockpileLimit - stockpile));
            }
        }

        var plannedTransfers = new List<(Settlement Source, Settlement Destination, TradeResource Resource, double Amount)>();
        var plannedGrowthTransfers = new List<(Settlement Source, Settlement Destination, double Amount)>();
        foreach (var source in settlements)
        {
            var traders = source.Pops
                .Select(pop => pop.Job)
                .Where(job => job is Trader or SpaceTrader);
            foreach (var trader in traders)
            {
                Settlement? selectedDestination = null;
                TradeResource selectedResource = default;
                var selectedAmount = 0.0;
                var selectedGrowth = false;

                foreach (var resource in Enum.GetValues<TradeResource>())
                {
                    var surplus = availableSurplus[(source, resource)];
                    if (surplus <= 0)
                    {
                        continue;
                    }

                    foreach (var destination in settlements)
                    {
                        if (ReferenceEquals(source, destination)
                            || source.Faction is null
                            || !ReferenceEquals(source.Faction, destination.Faction)
                            || (trader is Trader && regionBySettlement[destination].Location != RegionLocation.Ground)
                            || (!ReferenceEquals(bodyBySettlement[source], bodyBySettlement[destination])
                                && (trader is not SpaceTrader
                                    || !ReferenceEquals(planetBySettlement[source], planetBySettlement[destination]))))
                        {
                            continue;
                        }

                        var need = unmetNeed[(destination, resource)];
                        var amount = Math.Min(Trader.DailyTradeCapacity, Math.Min(surplus, need));
                        if (amount > selectedAmount)
                        {
                            selectedDestination = destination;
                            selectedResource = resource;
                            selectedAmount = amount;
                            selectedGrowth = false;
                        }
                    }
                }

                var growthSurplus = availableGrowth[source];
                if (growthSurplus > 0)
                {
                    foreach (var destination in settlements)
                    {
                        if (ReferenceEquals(source, destination)
                            || source.Faction is null
                            || !ReferenceEquals(source.Faction, destination.Faction)
                            || destination.Crowding >= source.Crowding
                            || (trader is Trader && regionBySettlement[destination].Location != RegionLocation.Ground)
                            || (!ReferenceEquals(bodyBySettlement[source], bodyBySettlement[destination])
                                && (trader is not SpaceTrader
                                    || !ReferenceEquals(planetBySettlement[source], planetBySettlement[destination]))))
                        {
                            continue;
                        }

                        var amount = Math.Min(Trader.DailyTradeCapacity, growthSurplus);
                        if (amount > selectedAmount)
                        {
                            selectedDestination = destination;
                            selectedAmount = amount;
                            selectedGrowth = true;
                        }

                        break;
                    }
                }

                if (selectedDestination is null)
                {
                    break;
                }

                if (selectedGrowth)
                {
                    availableGrowth[source] -= selectedAmount;
                    plannedGrowthTransfers.Add((source, selectedDestination, selectedAmount));
                }
                else
                {
                    availableSurplus[(source, selectedResource)] -= selectedAmount;
                    unmetNeed[(selectedDestination, selectedResource)] -= selectedAmount;
                    plannedTransfers.Add((source, selectedDestination, selectedResource, selectedAmount));
                }
            }
        }

        foreach (var transfer in plannedTransfers)
        {
            ChangeStockpile(transfer.Source, transfer.Resource, -transfer.Amount);
            ChangeStockpile(transfer.Destination, transfer.Resource, transfer.Amount);
        }

        foreach (var transfer in plannedGrowthTransfers)
        {
            transfer.Source.Growth -= transfer.Amount;
            transfer.Destination.Growth += transfer.Amount;
        }
    }

    private static double GetStockpile(Settlement settlement, TradeResource resource)
    {
        return resource switch
        {
            TradeResource.Food => settlement.FoodStockpile,
            TradeResource.ConsumerGoods => settlement.ConsumerGoodsStockpile,
            TradeResource.Water => settlement.WaterStockpile,
            TradeResource.Minerals => settlement.MineralsStockpile,
            TradeResource.Alloy => settlement.AlloyStockpile,
            _ => throw new ArgumentOutOfRangeException(nameof(resource), resource, null)
        };
    }

    private static void ChangeStockpile(Settlement settlement, TradeResource resource, double amount)
    {
        var stockpile = GetStockpile(settlement, resource) + amount;
        stockpile = Math.Min(stockpile, settlement.StockpileLimit);

        switch (resource)
        {
            case TradeResource.Food:
                settlement.FoodStockpile = stockpile;
                break;
            case TradeResource.ConsumerGoods:
                settlement.ConsumerGoodsStockpile = stockpile;
                break;
            case TradeResource.Water:
                settlement.WaterStockpile = stockpile;
                break;
            case TradeResource.Minerals:
                settlement.MineralsStockpile = stockpile;
                break;
            case TradeResource.Alloy:
                settlement.AlloyStockpile = stockpile;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(resource), resource, null);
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
