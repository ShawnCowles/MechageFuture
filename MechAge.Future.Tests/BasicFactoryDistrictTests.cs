using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class BasicFactoryDistrictTests
{
    [TestMethod]
    public void DistrictType_HasConfiguredConstructionRequirements()
    {
        var districtType = new BasicFactoryDistrictType();

        Assert.AreEqual(200, districtType.IndustryConstructionCost);
        Assert.AreEqual(200, districtType.ConstructionDays);
        Assert.AreEqual(0, districtType.TechnologyScoreRequirement);
        Assert.AreEqual(2, districtType.BuildPriority);
    }

    [TestMethod]
    public void DistrictType_CreatesBasicFactoryDistrict()
    {
        var district = new BasicFactoryDistrictType().CreateDistrict();

        Assert.IsInstanceOfType<BasicFactoryDistrict>(district);
    }

    [TestMethod]
    public void DistrictType_CanBuildAnywhereWithMinerals()
    {
        var districtType = new BasicFactoryDistrictType();
        var ground = new Region { Name = "Ground", Size = 10, MineralsAbundance = 0.5 };
        var space = new Region { Name = "Orbit", Size = 10, Location = RegionLocation.Space, MineralsAbundance = 0.5 };
        var barren = new Region { Name = "Barren", Size = 10, MineralsAbundance = 0 };

        Assert.IsTrue(districtType.CanBeBuiltHere(ground));
        Assert.IsTrue(districtType.CanBeBuiltHere(space));
        Assert.IsFalse(districtType.CanBeBuiltHere(barren));
    }

    [TestMethod]
    public void DistrictType_ShouldBeBuiltWithAvailableWorkforceAndLowIndustryProduction()
    {
        var districtType = new BasicFactoryDistrictType();
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 1000 };

        settlement.WorkforcePercent = 0.81;
        Assert.IsTrue(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.8;
        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.81;
        var region = new Region { Name = "Test Region", MineralsAbundance = 0.2 };
        region.Settlement = settlement;
        settlement.Districts.Add(new BasicFactoryDistrict());
        settlement.SimulateDay([]);

        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void District_ProvidesIndustryAndConsumesIndustry()
    {
        var district = new BasicFactoryDistrict();
        var region = new Region { Name = "Test Region", MineralsAbundance = 0.5 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement" };
        region.Settlement = settlement;
        settlement.WorkforcePercent = 0.8;

        Assert.AreEqual("Basic Factory District", district.Name);
        Assert.AreEqual(1000, district.StockpileLimit);
        Assert.AreEqual(500, district.WorkforceNeeded);
        Assert.AreEqual(0, district.Housing);
        Assert.AreEqual(0, district.Squalor);
        Assert.AreEqual(0, district.Sickness);
        Assert.AreEqual(1, district.GetConsumption(EconomicResource.Industry, settlement));
        Assert.AreEqual(1, district.GetIdealConsumption(EconomicResource.Industry, region));
        Assert.AreEqual(0, district.GetConsumption(EconomicResource.Agriculture, settlement));
        Assert.AreEqual(4, district.GetProduction(EconomicResource.Industry, settlement));
        Assert.AreEqual(5, district.GetIdealProduction(EconomicResource.Industry, region));
        Assert.AreEqual(0, district.GetProduction(EconomicResource.Agriculture, settlement));
        Assert.AreEqual(0, district.GetIdealProduction(EconomicResource.Agriculture, region));
    }
}
