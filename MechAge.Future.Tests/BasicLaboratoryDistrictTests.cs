using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class BasicLaboratoryDistrictTests
{
    [TestMethod]
    public void DistrictType_HasConfiguredConstructionRequirements()
    {
        var districtType = new BasicLaboratoryDistrictType();

        Assert.AreEqual(300, districtType.IndustryConstructionCost);
        Assert.AreEqual(200, districtType.ConstructionDays);
        Assert.AreEqual(0, districtType.TechnologyScoreRequirement);
        Assert.AreEqual(4, districtType.BuildPriority);
    }

    [TestMethod]
    public void DistrictType_CreatesBasicLaboratoryDistrict()
    {
        var district = new BasicLaboratoryDistrictType().CreateDistrict();

        Assert.IsInstanceOfType<BasicLaboratoryDistrict>(district);
    }

    [TestMethod]
    public void DistrictType_CanBeBuiltAnywhere()
    {
        var districtType = new BasicLaboratoryDistrictType();
        var ground = new Region { Name = "Ground", Size = 10 };
        var space = new Region { Name = "Orbit", Size = 10, Location = RegionLocation.Space };

        Assert.IsTrue(districtType.CanBeBuiltHere(ground));
        Assert.IsTrue(districtType.CanBeBuiltHere(space));
    }

    [TestMethod]
    public void DistrictType_ShouldBeBuiltWithAvailableWorkforceAndLowTechnologyProduction()
    {
        var districtType = new BasicLaboratoryDistrictType();
        var settlement = new SurfaceSettlement { Name = "Test Settlement", WorkforcePercent = 0.81 };

        Assert.IsTrue(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.8;
        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));

        settlement.WorkforcePercent = 0.81;
        settlement.Districts.Add(new BasicLaboratoryDistrict());
        var region = new Region { Name = "Test Region" };
        region.Settlement = settlement;
        settlement.SimulateDay([]);

        Assert.IsFalse(districtType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void District_ProducesTechnologyAndConsumesIndustry()
    {
        var district = new BasicLaboratoryDistrict();
        var settlement = new SurfaceSettlement { Name = "Test Settlement", WorkforcePercent = 0.8 };

        Assert.AreEqual("Basic Laboratory District", district.Name);
        Assert.AreEqual(500, district.StockpileLimit);
        Assert.AreEqual(250, district.WorkforceNeeded);
        Assert.AreEqual(0, district.Housing);
        Assert.AreEqual(1, district.GetConsumption(EconomicResource.Industry, settlement));
        Assert.AreEqual(1, district.GetIdealConsumption(EconomicResource.Industry, new Region { Name = "Test" }));
        Assert.AreEqual(0, district.GetConsumption(EconomicResource.Tech, settlement));
        Assert.AreEqual(8, district.GetProduction(EconomicResource.Tech, settlement));
        Assert.AreEqual(10, district.GetIdealProduction(EconomicResource.Tech, new Region { Name = "Test" }));
        Assert.AreEqual(0, district.GetProduction(EconomicResource.Industry, settlement));
    }
}
