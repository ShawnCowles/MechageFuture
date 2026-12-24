using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;

namespace MechAge.Future.PopJobs;

internal sealed class TradeNetwork
{
    private readonly Settlement[] _settlements;
    private readonly Dictionary<Settlement, CelestialBody> _bodyBySettlement;
    private readonly Dictionary<Settlement, Planet> _planetBySettlement;
    private readonly Dictionary<Region, CelestialBody> _bodyByRegion;
    private readonly Dictionary<Region, Planet> _planetByRegion;
    private readonly Dictionary<(Settlement Settlement, TradeResource Resource), double> _projectedStockpiles = [];
    private readonly Dictionary<Settlement, double> _availableGrowth;
    private readonly List<(Settlement Source, Settlement Destination, TradeResource Resource, double Amount)> _plannedResourceTransfers = [];
    private readonly List<(Settlement Source, Settlement Destination, double Amount)> _plannedGrowthTransfers = [];

    private TradeNetwork(IReadOnlyCollection<Planet> planets)
    {
        var settlementsByBody = planets
            .SelectMany(planet => new (CelestialBody Body, Planet HostPlanet)[] { (Body: planet, HostPlanet: planet) }
                .Concat(planet.Moons.Select(moon => (Body: (CelestialBody)moon, HostPlanet: planet))))
            .SelectMany(entry => entry.Body.Regions
                .Where(region => region.Settlement is not null)
                .Select(region => (Settlement: region.Settlement!, entry.Body, entry.HostPlanet, Region: region)))
            .ToArray();

        _settlements = settlementsByBody.Select(entry => entry.Settlement).ToArray();
        _bodyBySettlement = settlementsByBody.ToDictionary(entry => entry.Settlement, entry => entry.Body);
        _planetBySettlement = settlementsByBody.ToDictionary(entry => entry.Settlement, entry => entry.HostPlanet);
        var regionsByBody = planets
            .SelectMany(planet => new (CelestialBody Body, Planet HostPlanet)[] { (Body: planet, HostPlanet: planet) }
                .Concat(planet.Moons.Select(moon => (Body: (CelestialBody)moon, HostPlanet: planet)))
                .SelectMany(entry => entry.Body.Regions.Select(region => (region, entry.Body, entry.HostPlanet))))
            .ToArray();
        _bodyByRegion = regionsByBody.ToDictionary(entry => entry.region, entry => entry.Body);
        _planetByRegion = regionsByBody.ToDictionary(entry => entry.region, entry => entry.HostPlanet);
        _availableGrowth = _settlements.ToDictionary(settlement => settlement, settlement => Math.Max(0, settlement.Growth));

        foreach (var settlement in _settlements)
        {
            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                _projectedStockpiles[(settlement, resource)] = GetStockpile(settlement, resource);
            }
        }
    }

    public static TradeNetwork Execute(IReadOnlyCollection<Planet> planets)
    {
        var network = new TradeNetwork(planets);
        foreach (var source in network._settlements)
        {
            var traders = source.Pops
                .Select(pop => pop.Job)
                .OfType<ITraderJob>()
                .OrderBy(trader => trader.Priority)
                .ToArray();
            foreach (var trader in traders)
            {
                network.TradeFrom(source, trader);
            }
        }

        network.ApplyTransfers();
        return network;
    }

    internal bool HasRoomForResource(Settlement settlement, TradeResource resource)
    {
        return settlement.StockpileLimit > 0
            && GetStockpilePercent(settlement, resource) < 1;
    }

    internal bool HasReachableHigherStockpilePercent(Settlement destination, TradeResource resource)
    {
        ITraderJob[] traders = [new Trader(), new OrbitalTrader(), new SpaceTrader()];
        return _settlements.Any(source =>
            GetStockpilePercent(source, resource) > GetStockpilePercent(destination, resource)
            && traders.Any(trader => CanTradeBetween(source, destination, trader)));
    }

    internal bool HasTraderAbleToReach(Faction faction, Region region)
    {
        if (!_bodyByRegion.TryGetValue(region, out var destinationBody)
            || !_planetByRegion.TryGetValue(region, out var destinationPlanet))
        {
            return false;
        }

        return _settlements
            .Where(source => ReferenceEquals(source.Faction, faction))
            .Any(source => source.Pops
                .Select(pop => pop.Job)
                .OfType<ITraderJob>()
                .Any(trader => trader.CanTradeToRegion(
                    region,
                    ReferenceEquals(_bodyBySettlement[source], destinationBody),
                    ReferenceEquals(_planetBySettlement[source], destinationPlanet))));
    }

    internal void TradeFrom(Settlement source, ITraderJob trader)
    {
        var idlePopIndex = source.Pops.FindIndex(pop => pop.Job is null);
        if (source.Crowding >= 1 && idlePopIndex >= 0)
        {
            var housing = source.Infrastructure.Sum(infrastructure => infrastructure.Housing);
            var projectedCrowding = housing == 0 ? 1 : (source.Pops.Count - 1) / housing;
            var hasEligibleDestination = _settlements.Any(destination =>
                CanTradeBetween(source, destination, trader)
                && destination.Crowding < projectedCrowding);

            if (hasEligibleDestination)
            {
                source.Pops.RemoveAt(idlePopIndex);
                source.Growth += 100;
                _availableGrowth[source] += 100;
            }
        }

        Settlement? selectedDestination = null;
        TradeResource selectedResource = default;
        var selectedAmount = 0.0;
        var selectedGrowth = false;
        var selectedPercentageDifference = 0.0;

        foreach (var resource in Enum.GetValues<TradeResource>())
        {
            var sourceLimit = source.StockpileLimit;
            if (sourceLimit <= 0 || _projectedStockpiles[(source, resource)] <= 0)
            {
                continue;
            }

            foreach (var destination in _settlements)
            {
                var destinationLimit = destination.StockpileLimit;
                if (!CanTradeBetween(source, destination, trader) || destinationLimit <= 0)
                {
                    continue;
                }

                var sourceAmount = _projectedStockpiles[(source, resource)];
                var destinationAmount = _projectedStockpiles[(destination, resource)];
                var percentageDifference = sourceAmount / sourceLimit - destinationAmount / destinationLimit;
                if (percentageDifference <= 0 || percentageDifference <= selectedPercentageDifference)
                {
                    continue;
                }

                var amountToEqualize = percentageDifference / (1 / sourceLimit + 1 / destinationLimit);
                var amount = Math.Min(
                    trader.DailyTradeCapacity,
                    Math.Min(sourceAmount, Math.Min(amountToEqualize, destinationLimit - destinationAmount)));
                if (amount <= 0)
                {
                    continue;
                }

                selectedDestination = destination;
                selectedResource = resource;
                selectedAmount = amount;
                selectedGrowth = false;
                selectedPercentageDifference = percentageDifference;
            }
        }

        var growthSurplus = _availableGrowth[source];
        if (growthSurplus > 0)
        {
            foreach (var destination in _settlements)
            {
                if (!CanTradeBetween(source, destination, trader)
                    || destination.Crowding >= source.Crowding)
                {
                    continue;
                }

                var amount = Math.Min(trader.DailyTradeCapacity, growthSurplus);
                if (amount > selectedAmount)
                {
                    selectedDestination = destination;
                    selectedAmount = amount;
                    selectedGrowth = true;
                    selectedPercentageDifference = 0;
                }

                break;
            }
        }

        if (selectedDestination is null)
        {
            return;
        }

        if (selectedGrowth)
        {
            _availableGrowth[source] -= selectedAmount;
            _plannedGrowthTransfers.Add((source, selectedDestination, selectedAmount));
        }
        else
        {
            _projectedStockpiles[(source, selectedResource)] -= selectedAmount;
            _projectedStockpiles[(selectedDestination, selectedResource)] += selectedAmount;
            _plannedResourceTransfers.Add((source, selectedDestination, selectedResource, selectedAmount));
        }
    }

    internal IReadOnlyDictionary<Settlement, ISettlementInfrastructure> FindTradeCapacityNeeds()
    {
        var needs = new Dictionary<Settlement, ISettlementInfrastructure>();
        var traderInfrastructureFactories = new Func<(ISettlementInfrastructure Infrastructure, ITraderJob Trader)>[]
        {
            () => (new TradeDistrict(), new Trader()),
            () => (new Spaceport(), new OrbitalTrader()),
            () => (new SpaceTradeDistrict(), new SpaceTrader())
        };

        foreach (var source in _settlements)
        {
            foreach (var createTraderInfrastructure in traderInfrastructureFactories)
            {
                var (infrastructure, trader) = createTraderInfrastructure();
                var hasReachableNeed = Enum.GetValues<TradeResource>().Any(resource =>
                    _settlements.Any(destination =>
                        GetStockpilePercent(source, resource) > GetStockpilePercent(destination, resource)
                        && CanTradeBetween(source, destination, trader)));
                if (hasReachableNeed)
                {
                    needs.Add(source, infrastructure);
                    break;
                }
            }
        }

        return needs;
    }

    private double GetStockpilePercent(Settlement settlement, TradeResource resource)
    {
        return settlement.StockpileLimit <= 0
            ? 0
            : _projectedStockpiles[(settlement, resource)] / settlement.StockpileLimit;
    }

    private bool CanTradeBetween(Settlement source, Settlement destination, ITraderJob trader)
    {
        return !ReferenceEquals(source, destination)
            && source.Faction is not null
            && ReferenceEquals(source.Faction, destination.Faction)
            && trader.CanTradeBetween(
                source,
                destination,
                ReferenceEquals(_bodyBySettlement[source], _bodyBySettlement[destination]),
                ReferenceEquals(_planetBySettlement[source], _planetBySettlement[destination]));
    }

    private void ApplyTransfers()
    {
        foreach (var transfer in _plannedResourceTransfers)
        {
            ChangeStockpile(transfer.Source, transfer.Resource, -transfer.Amount);
            ChangeStockpile(transfer.Destination, transfer.Resource, transfer.Amount);
        }

        foreach (var transfer in _plannedGrowthTransfers)
        {
            transfer.Source.Growth -= transfer.Amount;
            transfer.Destination.Growth += transfer.Amount;
        }
    }

    internal static double GetStockpile(Settlement settlement, TradeResource resource)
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

    internal static void ChangeStockpile(Settlement settlement, TradeResource resource, double amount)
    {
        var stockpile = Math.Min(GetStockpile(settlement, resource) + amount, settlement.StockpileLimit);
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
}
