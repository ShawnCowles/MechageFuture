using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;
using MechAge.Future.Services;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class SettlementConstructionTests
{
    [TestMethod]
    public void TryStartDistrictConstruction_StartsOnlyOneDistrict()
    {
        var region = new Region { Name = "Test", Size = 10, MineralsAbundance = 0.5, IceAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 1000 };
        settlement.IndustryStockpile = 1000;
        settlement.WorkforcePercent = 1;
        region.Settlement = settlement;

        Assert.IsTrue(settlement.TryStartDistrictConstruction(new BasicHousingDistrictType()));
        Assert.IsNotNull(settlement.DistrictUnderConstruction);
        Assert.AreEqual(200, settlement.DistrictConstructionDaysRemaining);
        Assert.AreEqual(900, settlement.IndustryStockpile);

        Assert.IsFalse(settlement.TryStartDistrictConstruction(new BasicHousingDistrictType()));
        Assert.AreEqual(200, settlement.DistrictConstructionDaysRemaining);
    }

    [TestMethod]
    public void SimulateDay_ConsumesAgriculturePerPopulation()
    {
        var region = new Region { Name = "Test", Size = 10 };
        var settlement = new SurfaceSettlement
        {
            Name = "Test Settlement",
            Population = 500,
            AgricultureStockpile = 100
        };
        region.Settlement = settlement;

        settlement.SimulateDay([]);

        Assert.AreEqual(99, settlement.AgricultureStockpile);
        Assert.AreEqual(0.002, Settlement.AgricultureConsumptionPerPopulation);
    }

    [TestMethod]
    public void SimulateDay_ConsumesCommercePerPopulation()
    {
        var region = new Region { Name = "Test", Size = 10 };
        var settlement = new SurfaceSettlement
        {
            Name = "Test Settlement",
            Population = 500,
            CommerceStockpile = 100
        };
        region.Settlement = settlement;

        settlement.SimulateDay([]);

        Assert.AreEqual(99.5, settlement.CommerceStockpile);
        Assert.AreEqual(0.001, Settlement.CommerceConsumptionPerPopulation);
    }

    [TestMethod]
    public void SimulateDay_IncludesPopulationConsumptionInIdealNetProduction()
    {
        var region = new Region { Name = "Test", Size = 10, IceAbundance = 0.1 };
        var settlement = new SurfaceSettlement
        {
            Name = "Test Settlement",
            Population = 500
        };
        region.Settlement = settlement;

        settlement.SimulateDay([]);

        Assert.AreEqual(-1, settlement.IdealNetProduction[EconomicResource.Agriculture]);
        Assert.AreEqual(-0.5, settlement.IdealNetProduction[EconomicResource.Commerce]);
    }

    [TestMethod]
    public void TryStartDistrictConstruction_DoesNotExceedSettlementSize()
    {
        var region = new Region { Name = "Test", Size = 1, MineralsAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 1000 };
        settlement.IndustryStockpile = 1000;
        region.Settlement = settlement;
        settlement.Districts.Add(new BasicHousingDistrict());

        Assert.IsFalse(settlement.TryStartDistrictConstruction(new BasicHousingDistrictType()));
        Assert.IsNull(settlement.DistrictUnderConstruction);
    }

    [TestMethod]
    public void SimulateDay_CompletesDistrictAfterConstructionDays()
    {
        var region = new Region { Name = "Test", Size = 10, MineralsAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 100 };
        settlement.IndustryStockpile = 1000;
        settlement.WorkforcePercent = 1;
        region.Settlement = settlement;

        Assert.IsTrue(settlement.TryStartDistrictConstruction(new BasicHousingDistrictType()));

        for (var day = 0; day < 199; day++)
        {
            settlement.SimulateDay([]);
            Assert.IsNotNull(settlement.DistrictUnderConstruction);
        }

        settlement.SimulateDay([]);

        Assert.IsNull(settlement.DistrictUnderConstruction);
        Assert.AreEqual(0, settlement.DistrictConstructionDaysRemaining);
        Assert.AreEqual(1, settlement.Districts.Count);
        Assert.IsInstanceOfType<BasicHousingDistrict>(settlement.Districts[0]);
    }

    [TestMethod]
    public void DistrictConstruction_LogsStartAndCompletion()
    {
        var region = new Region { Name = "Test", Size = 10, MineralsAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 100 };
        var historyLogger = new HistoryLogger();
        settlement.HistoryLogger = historyLogger;
        settlement.IndustryStockpile = 1000;
        settlement.WorkforcePercent = 1;
        region.Settlement = settlement;

        Assert.IsTrue(settlement.TryStartDistrictConstruction(new BasicHousingDistrictType()));

        Assert.AreEqual(1, historyLogger.Events.Count);
        Assert.IsInstanceOfType<DistrictConstructionStartedEvent>(historyLogger.Events[0]);

        for (var day = 0; day < 200; day++)
        {
            settlement.SimulateDay([]);
        }

        Assert.AreEqual(2, historyLogger.Events.Count);
        Assert.IsInstanceOfType<DistrictConstructionStartedEvent>(historyLogger.Events[0]);
        Assert.IsInstanceOfType<DistrictConstructionCompletedEvent>(historyLogger.Events[1]);
        Assert.AreEqual("BasicHousingDistrictType", ((DistrictConstructionStartedEvent)historyLogger.Events[0]).DistrictType);
        Assert.AreEqual("BasicHousingDistrictType", ((DistrictConstructionCompletedEvent)historyLogger.Events[1]).DistrictType);
    }

    [TestMethod]
    public void TryStartDistrictConstruction_UsesLowestBuildPriorityFirst()
    {
        var region = new Region { Name = "Test", Size = 10, MineralsAbundance = 0.5, IceAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 100 };
        settlement.IndustryStockpile = 1000;
        settlement.Housing = 0;
        settlement.WorkforcePercent = 1;
        region.Settlement = settlement;
        settlement.DistrictTypes.Clear();

        settlement.DistrictTypes.Add(new LowPriorityHousingDistrictType());
        settlement.DistrictTypes.Add(new HighPriorityHousingDistrictType());

        Assert.IsTrue(settlement.TryStartDistrictConstruction());
        Assert.IsInstanceOfType<HighPriorityHousingDistrictType>(settlement.DistrictUnderConstruction);
    }

    private sealed class HighPriorityHousingDistrictType : BasicHousingDistrictType
    {
        public override int BuildPriority => 0;
    }

    private sealed class LowPriorityHousingDistrictType : BasicHousingDistrictType
    {
        public override int BuildPriority => 10;
    }
}
