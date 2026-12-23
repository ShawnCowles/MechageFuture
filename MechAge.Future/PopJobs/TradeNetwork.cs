using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;

namespace MechAge.Future.PopJobs;

internal sealed class TradeNetwork
{
    private readonly Settlement[] _settlements;
    private readonly Dictionary<Settlement, CelestialBody> _bodyBySettlement;
    private readonly Dictionary<Settlement, Planet> _planetBySettlement;
    private readonly Dictionary<(Settlement Settlement, TradeResource Resource), double> _availableSurplus = [];
    private readonly Dictionary<(Settlement Settlement, TradeResource Resource), double> _unmetNeed = [];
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
        _availableGrowth = _settlements.ToDictionary(settlement => settlement, settlement => Math.Max(0, settlement.Growth));

        foreach (var settlement in _settlements)
        {
            foreach (var resource in Enum.GetValues<TradeResource>())
            {
                var stockpile = GetStockpile(settlement, resource);
                var difference = stockpile - Settlement.StartingStockpileAmount;
                _availableSurplus[(settlement, resource)] = Math.Max(0, difference);
                _unmetNeed[(settlement, resource)] = Math.Min(
                    Math.Max(0, -difference),
                    Math.Max(0, settlement.StockpileLimit - stockpile));
            }
        }
    }

    public static TradeNetwork Execute(IReadOnlyCollection<Planet> planets)
    {
        var network = new TradeNetwork(planets);
        foreach (var source in network._settlements)
        {
            foreach (var trader in source.Pops.Select(pop => pop.Job).OfType<ITraderJob>())
            {
                network.TradeFrom(source, trader);
            }
        }

        network.ApplyTransfers();
        return network;
    }

    internal bool HasUnmetNeed(Settlement settlement, TradeResource resource)
    {
        return _unmetNeed[(settlement, resource)] > 0;
    }

    internal bool HasUntradedReachableSurplus(Settlement destination, TradeResource resource)
    {
        ITraderJob[] traders = [new Trader(), new OrbitalTrader(), new SpaceTrader()];
        return _settlements.Any(source =>
            _availableSurplus[(source, resource)] > 0
            && traders.Any(trader => CanTradeBetween(source, destination, trader)));
    }

    internal void TradeFrom(Settlement source, ITraderJob trader)
    {
        Settlement? selectedDestination = null;
        TradeResource selectedResource = default;
        var selectedAmount = 0.0;
        var selectedGrowth = false;

        foreach (var resource in Enum.GetValues<TradeResource>())
        {
            var surplus = _availableSurplus[(source, resource)];
            if (surplus <= 0)
            {
                continue;
            }

            foreach (var destination in _settlements)
            {
                if (!CanTradeBetween(source, destination, trader))
                {
                    continue;
                }

                var need = _unmetNeed[(destination, resource)];
                var amount = Math.Min(trader.DailyTradeCapacity, Math.Min(surplus, need));
                if (amount > selectedAmount)
                {
                    selectedDestination = destination;
                    selectedResource = resource;
                    selectedAmount = amount;
                    selectedGrowth = false;
                }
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
            _availableSurplus[(source, selectedResource)] -= selectedAmount;
            _unmetNeed[(selectedDestination, selectedResource)] -= selectedAmount;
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
                    _availableSurplus[(source, resource)] > 0
                    && _settlements.Any(destination =>
                        _unmetNeed[(destination, resource)] > 0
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
