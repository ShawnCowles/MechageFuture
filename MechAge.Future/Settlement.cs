using MechAge.Future.PopJobs;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;

namespace MechAge.Future;

public abstract class Settlement
{
    public const double StartingStockpileAmount = 1000;
    public const double BaseStockpileLimit = 1000;

    public abstract int Size { get; }
    public Region? Region { get; private set; }
    public double Growth { get; internal set; }
    public required string Name { get; init; }
    public Faction? Faction { get; private set; }
    public double FoodStockpile { get; set; } = StartingStockpileAmount;
    public double ConsumerGoodsStockpile { get; set; } = StartingStockpileAmount;
    public double WaterStockpile { get; set; } = StartingStockpileAmount;
    public double MineralsStockpile { get; set; } = StartingStockpileAmount;
    public double AlloyStockpile { get; set; } = StartingStockpileAmount;
    public double StockpileLimit => BaseStockpileLimit + Infrastructure.Sum(infrastructure => infrastructure.StockpileLimit);
    public double Crowding
    {
        get
        {
            var housing = Infrastructure.Sum(infrastructure => infrastructure.Housing);
            return housing == 0 ? 1 : Pops.Count / housing;
        }
    }
    public IReadOnlyDictionary<TradeResource, double> NetDailyProduction => _netDailyProduction;
    public List<ISettlementInfrastructure> Infrastructure { get; } = [];
    public List<Pop> Pops { get; } = [];

    private readonly Dictionary<TradeResource, double> _netDailyProduction =
        Enum.GetValues<TradeResource>().ToDictionary(resource => resource, _ => 0.0);
    private readonly HashSet<TradeResource> _dailyResourceShortfalls = [];
    private HistoryLogger? _historyLogger;

    internal IReadOnlySet<TradeResource> DailyResourceShortfalls => _dailyResourceShortfalls;

    public bool TryConstruct(ISettlementInfrastructure infrastructure)
    {
        ArgumentNullException.ThrowIfNull(infrastructure);

        if (infrastructure.IsUnderConstruction)
        {
            return false;
        }

        if (MineralsStockpile < infrastructure.MineralConstructionCost
            || AlloyStockpile < infrastructure.AlloyConstructionCost)
        {
            return false;
        }

        MineralsStockpile -= infrastructure.MineralConstructionCost;
        AlloyStockpile -= infrastructure.AlloyConstructionCost;
        Infrastructure.Add(new InfrastructureUnderConstruction(infrastructure));
        _historyLogger?.RecordInfrastructureConstructionStarted(
            Name,
            Faction?.Name,
            infrastructure.GetType());
        return true;
    }

    internal bool AdvanceConstruction()
    {
        var completedConstruction = false;
        for (var i = Infrastructure.Count - 1; i >= 0; i--)
        {
            if (Infrastructure[i] is InfrastructureUnderConstruction construction
                && construction.AdvanceConstruction())
            {
                Infrastructure[i] = construction.Infrastructure;
                _historyLogger?.RecordInfrastructureConstructionCompleted(
                    Name,
                    Faction?.Name,
                    construction.Infrastructure.GetType());
                completedConstruction = true;
            }
        }

        return completedConstruction;
    }

    internal void ResetNetDailyProduction()
    {
        foreach (var resource in Enum.GetValues<TradeResource>())
        {
            _netDailyProduction[resource] = 0;
        }
    }

    internal void ResetDailyResourceShortfalls()
    {
        _dailyResourceShortfalls.Clear();
    }

    internal void RecordDailyResourceShortfall(TradeResource resource)
    {
        _dailyResourceShortfalls.Add(resource);
    }

    internal void SetNetDailyProduction(TradeResource resource, double amount)
    {
        _netDailyProduction[resource] = amount;
    }

    internal void SetFaction(Faction? faction)
    {
        Faction = faction;
    }

    internal void SetHistoryLogger(HistoryLogger historyLogger)
    {
        _historyLogger = historyLogger;
    }

    internal void SetRegion(Region? region)
    {
        Region = region;
    }
}
