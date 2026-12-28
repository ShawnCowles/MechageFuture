using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class BasicShopsDistrictTests
{
    [TestMethod]
    public void DistrictType_HasConfiguredConstructionRequirements()
    {
        var districtType = new BasicShopsDistrictType();

        Assert.AreEqual(200, districtType.IndustryConstructionCost);
        Assert.AreEqual(200, districtType.ConstructionDays);
        Assert.AreEqual(0, districtType.TechnologyScoreRequirement);
        Assert.AreEqual(3, districtType.BuildPriority);
    }

    [TestMethod]
    public void DistrictType_CreatesBasicShopsDistrict()
    {
        var district = new BasicShopsDistrictType().CreateDistrict();

        Assert.IsInstanceOfType<BasicShopsDistrict>(district);
    }

    [TestMethod]
    public void DistrictType_CanBeBuiltAnywhere()
    {
        var districtType = new BasicShopsDistrictType();
        var ground = new Region { Name = "Ground", Size = 10 };
        var space = new Region { Name = "Orbit", Size = 10, Location = RegionLocation.Space };

        Assert.IsTrue(districtType.CanBeBuiltHere(ground));
        Assert.IsTrue(districtType.CanBeBuiltHere(space));
    }

    [TestMethod]
    public void DistrictType_ShouldBeBuiltWhenNetCommerceProductionIsBelowOneAndWorkforceIsAvailable()
    {
        var districtType = new BasicShopsDistrictType();
        var settlement = new SurfaceSettlement { Name = "Test Settlement", WorkforcePercent = 0.81 };

        Assert.IsTrue(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.8;
        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.81;
        settlement.Districts.Add(new BasicShopsDistrict());
        var region = new Region { Name = "Test Region" };
        region.Settlement = settlement;
        settlement.SimulateDay([]);

        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void District_ProducesCommerceAndConsumesIndustry()
    {
        var district = new BasicShopsDistrict();
        var settlement = new SurfaceSettlement { Name = "Test Settlement" };
        settlement.WorkforcePercent = 0.8;

        Assert.AreEqual("Basic Shops District", district.Name);
        Assert.AreEqual(500, district.StockpileLimit);
        Assert.AreEqual(250, district.WorkforceNeeded);
        Assert.AreEqual(0, district.Housing);
        Assert.AreEqual(1, district.GetConsumption(EconomicResource.Industry, settlement));
        Assert.AreEqual(1, district.GetIdealConsumption(EconomicResource.Industry, new Region { Name = "Test" }));
        Assert.AreEqual(0, district.GetConsumption(EconomicResource.Commerce, settlement));
        Assert.AreEqual(8, district.GetProduction(EconomicResource.Commerce, settlement));
        Assert.AreEqual(10, district.GetIdealProduction(EconomicResource.Commerce, new Region { Name = "Test" }));
        Assert.AreEqual(0, district.GetProduction(EconomicResource.Industry, settlement));
    }
}
