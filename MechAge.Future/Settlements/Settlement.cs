using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;
using MechAge.Future.CelestialBodies;

namespace MechAge.Future.Settlements;

public abstract class Settlement
{
    public const double BaseStockpileLimit = 1000;
    public const double AgricultureConsumptionPerPopulation = 0.002;
    public const double CommerceConsumptionPerPopulation = 0.001;

    public abstract int Size { get; }
    public Region? Region { get; set; }
    public required string Name { get; init; }
    public double Population { get; set; }
    public Faction? Faction { get; set; }
    public HistoryLogger? HistoryLogger { get; set; }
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
    public List<DistrictType> DistrictTypes { get; } =
    [
        new BasicHousingDistrictType(),
        new BasicHydroponicsDistrictType(),
        new BasicFactoryDistrictType(),
        new BasicShopsDistrictType(),
        new BasicLaboratoryDistrictType()
    ];
    public DistrictType? DistrictUnderConstruction { get; private set; }
    public int DistrictConstructionDaysRemaining { get; private set; }

    public void SimulateDay(IEnumerable<Settlement?> enumerable)
    {
        var netIndustry = Districts.Sum(d => d.GetProduction(EconomicResource.Industry, this) - d.GetConsumption(EconomicResource.Industry, this));
        var netAgriculture = Districts.Sum(d => d.GetProduction(EconomicResource.Agriculture, this) - d.GetConsumption(EconomicResource.Agriculture, this))
            - AgricultureConsumptionPerPopulation * Population;
        var netCommerce = Districts.Sum(d => d.GetProduction(EconomicResource.Commerce, this) - d.GetConsumption(EconomicResource.Commerce, this))
            - CommerceConsumptionPerPopulation * Population;
        var netTech = Districts.Sum(d => d.GetProduction(EconomicResource.Tech, this) - d.GetConsumption(EconomicResource.Tech, this));

        IndustryStockpile = Math.Clamp(IndustryStockpile + netIndustry, 0, StockpileLimit);
        AgricultureStockpile = Math.Clamp(AgricultureStockpile + netAgriculture, 0, StockpileLimit);
        CommerceStockpile = Math.Clamp(CommerceStockpile + netCommerce, 0, StockpileLimit);
        TechStockpile = Math.Clamp(TechStockpile + netTech, 0, StockpileLimit);

        _idealNetProduction[EconomicResource.Industry] = Districts.Sum(d => d.GetIdealProduction(EconomicResource.Industry, Region!) - d.GetIdealConsumption(EconomicResource.Industry, Region!));
        _idealNetProduction[EconomicResource.Agriculture] = Districts.Sum(d => d.GetIdealProduction(EconomicResource.Agriculture, Region!) - d.GetIdealConsumption(EconomicResource.Agriculture, Region!))
            - AgricultureConsumptionPerPopulation * Population;
        _idealNetProduction[EconomicResource.Commerce] = Districts.Sum(d => d.GetIdealProduction(EconomicResource.Commerce, Region!) - d.GetIdealConsumption(EconomicResource.Commerce, Region!))
            - CommerceConsumptionPerPopulation * Population;
        _idealNetProduction[EconomicResource.Tech] = Districts.Sum(d => d.GetIdealProduction(EconomicResource.Tech, Region!) - d.GetIdealConsumption(EconomicResource.Tech, Region!));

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

        if (Population > 0)
        {
            Squalor += Math.Max(Population - Housing, 0);
            if (Districts.Count > 0)
            {
                Squalor += 10 * industryShortage / Districts.Count;
            }
            Sickness += Squalor / 2;
            Discontent += Squalor + commerceShortage + Math.Max(Workforce - workforceNeeded, 0);
            Crime += Discontent / 2;
            Growth = 0.0001 * Population - 0.01 * Sickness;
            Population = Math.Max(Population + Growth, 0);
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

        if (!ProgressDistrictConstruction())
        {
            TryStartDistrictConstruction();
        }
    }

    public bool TryStartDistrictConstruction(DistrictType? districtType = null)
    {
        if (DistrictUnderConstruction is not null || Districts.Count >= Size || Region is null)
        {
            return false;
        }

        DistrictType? selectedType = districtType;
        if (selectedType is null)
        {
            selectedType = DistrictTypes
                .Where(type => type.CanBeBuiltHere(Region!) && type.ShouldBeBuilt(this))
                .OrderBy(type => type.BuildPriority)
                .ThenBy(type => DistrictTypes.IndexOf(type))
                .FirstOrDefault();
        }
        else if (!selectedType.CanBeBuiltHere(Region!)
            || !selectedType.ShouldBeBuilt(this))
        {
            return false;
        }

        if (selectedType is null || IndustryStockpile < selectedType.IndustryConstructionCost)
        {
            return false;
        }

        IndustryStockpile -= selectedType.IndustryConstructionCost;
        DistrictUnderConstruction = selectedType;
        DistrictConstructionDaysRemaining = selectedType.ConstructionDays;
        HistoryLogger?.RecordDistrictConstructionStarted(
            Name,
            Faction?.Name,
            selectedType.GetType());
        return true;
    }

    private bool ProgressDistrictConstruction()
    {
        if (DistrictUnderConstruction is null)
        {
            return false;
        }

        DistrictConstructionDaysRemaining--;
        if (DistrictConstructionDaysRemaining > 0)
        {
            return false;
        }

        var completedType = DistrictUnderConstruction;
        Districts.Add(completedType.CreateDistrict());
        DistrictUnderConstruction = null;
        DistrictConstructionDaysRemaining = 0;
        HistoryLogger?.RecordDistrictConstructionCompleted(
            Name,
            Faction?.Name,
            completedType.GetType());
        return true;
    }
}
