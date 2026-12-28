using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;
using MechAge.Future.CelestialBodies;
using System.Threading.Tasks.Dataflow;

namespace MechAge.Future.Settlements;

public abstract class Settlement
{
    public const double BaseStockpileLimit = 1000;

    public abstract int Size { get; }
    public Region? Region { get; set; }
    public required string Name { get; init; }
    public double Population { get; set; }
    public Faction? Faction { get; set; }
    public double IndustryStockpile { get; set; }
    public double AgricultureStockpile { get; set; }
    public double CommerceStockpile { get; set; }
    public double TechStockpile { get; set; }
    public double TechnologyLevel { get; set; }

    public double StockpileLimit => BaseStockpileLimit + Districts.Sum(d => d.StockpileLimit);


    public double Housing { get; set; }
    public double Squalor { get; set; }
    public double Sickness { get; set; }
    public double Crime { get; set; }
    public double Discontent { get; set; }
    public double Growth { get; set; }
    public double Workforce { get; private set; }
    public double WorkforcePercent { get; set; }
    public IReadOnlyDictionary<EconomicResource, double> IdealNetProduction => _idealNetProduction;
    private readonly Dictionary<EconomicResource, double> _idealNetProduction = Enum.GetValues<EconomicResource>().ToDictionary(r => r, _ => 0.0);
    public List<IDistrict> Districts { get; } = [];

    public void SimulateDay(IEnumerable<Settlement?> enumerable)
    {
        var netIndustry = Districts.Sum(d => d.GetProduction(EconomicResource.Industry, this) - d.GetConsumption(EconomicResource.Industry, this));
        var netAgriculture = Districts.Sum(d => d.GetProduction(EconomicResource.Agriculture, this) - d.GetConsumption(EconomicResource.Agriculture, this));
        var netCommerce = Districts.Sum(d => d.GetProduction(EconomicResource.Commerce, this) - d.GetConsumption(EconomicResource.Commerce, this));
        var netTech = Districts.Sum(d => d.GetProduction(EconomicResource.Tech, this) - d.GetConsumption(EconomicResource.Tech, this));

        IndustryStockpile = Math.Clamp(IndustryStockpile + netIndustry, 0, StockpileLimit);
        AgricultureStockpile = Math.Clamp(AgricultureStockpile + netAgriculture, 0, StockpileLimit);
        CommerceStockpile = Math.Clamp(CommerceStockpile + netCommerce, 0, StockpileLimit);
        TechStockpile = Math.Clamp(TechStockpile + netTech, 0, StockpileLimit);

        foreach (var resource in Enum.GetValues<EconomicResource>())
        {
            _idealNetProduction[resource] = Districts.Sum(d => d.GetIdealProduction(resource, Region!));
        }

        var industryShortage = Math.Max(0, -netIndustry);
        var agricultureShortage = Math.Max(0, -netAgriculture);
        var commerceShortage = Math.Max(0, -netCommerce);
        var techShortage = Math.Max(0, -netTech);

        Housing = Districts.Sum(d => d.Housing);
        Squalor = Districts.Sum(d => d.Squalor);
        Sickness = Districts.Sum(d => d.Sickness);
        Discontent = 0;
        Crime = 0;
        Growth = 0;
        Workforce = 0;
        var workforceNeeded = Districts.Sum(d => d.WorkforceNeeded);

        Console.WriteLine(workforceNeeded);

        if (Population > 0)
        {
            Squalor += Math.Max(Population - Housing, 0) + 10 * industryShortage / Districts.Count;
            Sickness += Squalor / 2;
            Discontent += Squalor + commerceShortage + Math.Max(Workforce - workforceNeeded, 0);
            Crime += Discontent / 2;
            Growth = 0.0001 * (0.5 - Sickness/Population) * Population;
            Population += Growth;
            Workforce = 0.8f * (Population - Sickness);
        }

        if(workforceNeeded > 0)
        {
            WorkforcePercent = Math.Clamp(Workforce / workforceNeeded, 0, 1);
        }
        else
        {
            WorkforcePercent = 1;
        }
    }
}
