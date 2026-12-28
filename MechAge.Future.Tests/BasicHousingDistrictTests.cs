using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class BasicHousingDistrictTests
{
    [TestMethod]
    public void DistrictType_HasConfiguredConstructionRequirements()
    {
        var districtType = new BasicHousingDistrictType();

        Assert.AreEqual(100, districtType.IndustryConstructionCost);
        Assert.AreEqual(200, districtType.ConstructionDays);
        Assert.AreEqual(0, districtType.TechnologyScoreRequirement);
        Assert.AreEqual(1, districtType.BuildPriority);
    }

    [TestMethod]
    public void DistrictType_CreatesBasicHousingDistrict()
    {
        var district = new BasicHousingDistrictType().CreateDistrict();

        Assert.IsInstanceOfType<BasicHousingDistrict>(district);
    }

    [TestMethod]
    public void DistrictType_CanBeBuiltAnywhere()
    {
        var districtType = new BasicHousingDistrictType();
        var ground = new Region { Name = "Ground", Size = 10, Location = RegionLocation.Ground };
        var space = new Region { Name = "Orbit", Size = 10, Location = RegionLocation.Space };

        Assert.IsTrue(districtType.CanBeBuiltHere(ground));
        Assert.IsTrue(districtType.CanBeBuiltHere(space));
    }

    [TestMethod]
    public void DistrictType_ShouldBeBuiltWhen90PercentOfHousingIsBelowPopulation()
    {
        var districtType = new BasicHousingDistrictType();
        var settlement = new SurfaceSettlement { Name = "Test Settlement", Population = 1000 };

        settlement.Housing = 1111;
        Assert.IsTrue(districtType.ShouldBeBuilt(settlement));

        settlement.Housing = 1112;
        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void District_ProvidesHousingAndConsumesIndustry()
    {
        var district = new BasicHousingDistrict();
        var settlement = new SurfaceSettlement { Name = "Test Settlement" };

        Assert.AreEqual("Basic Housing District", district.Name);
        Assert.AreEqual(0, district.StockpileLimit);
        Assert.AreEqual(0, district.WorkforceNeeded);
        Assert.AreEqual(1000, district.Housing);
        Assert.AreEqual(0, district.Squalor);
        Assert.AreEqual(0, district.Sickness);
        Assert.AreEqual(1, district.GetConsumption(EconomicResource.Industry, settlement));
        Assert.AreEqual(1, district.GetIdealConsumption(EconomicResource.Industry, new Region { Name = "Test" }));
        Assert.AreEqual(0, district.GetConsumption(EconomicResource.Agriculture, settlement));
        Assert.AreEqual(0, district.GetProduction(EconomicResource.Industry, settlement));
        Assert.AreEqual(0, district.GetIdealProduction(EconomicResource.Industry, new Region { Name = "Test" }));
    }
}
