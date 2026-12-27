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

    internal void AssignJobs()
    {
        var jobs = Infrastructure
            .Where(infrastructure => !infrastructure.IsUnderConstruction)
            .SelectMany(infrastructure => infrastructure.Jobs)
            .ToArray();
        var vacancies = new PriorityQueue<IPopJob, (int Priority, int Order)>();
        var order = 0;
        foreach (var job in jobs.Where(job => job.AssignedPop is null))
        {
            vacancies.Enqueue(job, (job.Priority, order++));
        }

        if (vacancies.Count == 0)
        {
            return;
        }

        var availableJobs = jobs.ToHashSet();
        var unemployed = new Queue<Pop>(Pops.Where(pop => pop.Job is null));
        var employed = new Queue<Pop>(Pops.Where(pop => pop.Job is not null)
            .OrderByDescending(pop => pop.Job!.Priority));
        while (vacancies.TryDequeue(out var job, out _))
        {
            Pop pop;
            if (unemployed.TryDequeue(out var idlePop))
            {
                pop = idlePop;
            }
            else if (employed.TryPeek(out var employedPop) && employedPop.Job!.Priority > job.Priority)
            {
                pop = employed.Dequeue();
            }
            else
            {
                break;
            }

            var previousJob = pop.Job;
            pop.Job = job;
            if (previousJob is not null && availableJobs.Contains(previousJob))
            {
                vacancies.Enqueue(previousJob, (previousJob.Priority, order++));
            }
        }
    }

    internal Dictionary<TradeResource, double> CalculateNetResourceProduction()
    {
        var netProduction = Enum.GetValues<TradeResource>()
            .ToDictionary(resource => resource, _ => 0.0);
        var unrecycledWaterFraction = 1 - Math.Clamp(Faction?.RecyclingTechnology ?? 0, 0, 1);

        var popCount = Pops.Count;
        netProduction[TradeResource.Food] -= popCount * Pop.FoodConsumptionCubicMetersPerDay;
        netProduction[TradeResource.ConsumerGoods] -= popCount * Pop.ConsumerGoodsConsumptionPerDay;
        netProduction[TradeResource.Water] -= popCount
            * Pop.WaterConsumptionCubicMetersPerDay
            * unrecycledWaterFraction;

        foreach (var job in Infrastructure
            .SelectMany(infrastructure => infrastructure is InfrastructureUnderConstruction construction
                ? construction.Infrastructure.Jobs
                : infrastructure.Jobs))
        {
            netProduction[TradeResource.Food] += job.FoodProduction - job.FoodConsumption;
            netProduction[TradeResource.ConsumerGoods] +=
                job.ConsumerGoodsProduction - job.ConsumerGoodsConsumption;
            netProduction[TradeResource.Water] += job.WaterProduction * (Region?.IceAbundance ?? 0)
                - job.WaterConsumption * unrecycledWaterFraction;
            netProduction[TradeResource.Minerals] +=
                job.MineralsProduction * (Region?.MineralsAbundance ?? 0) - job.MineralsConsumption;
            netProduction[TradeResource.Alloy] += job.AlloyProduction - job.AlloyConsumption;
        }

        return netProduction;
    }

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
