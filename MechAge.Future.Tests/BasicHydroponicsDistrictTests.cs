using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class BasicHydroponicsDistrictTests
{
    [TestMethod]
    public void DistrictType_CanBuildInAnyRegionTypeWithIce()
    {
        var districtType = new BasicHydroponicsDistrictType();
        var ground = new Region
        {
            Name = "Ground",
            Size = 10,
            Location = RegionLocation.Ground,
            IceAbundance = 0.5
        };
        var space = new Region
        {
            Name = "Orbit",
            Size = 10,
            Location = RegionLocation.Space,
            IceAbundance = 0.5
        };
        var withoutIce = new Region
        {
            Name = "Dry Orbit",
            Size = 10,
            Location = RegionLocation.Space,
            IceAbundance = 0
        };

        Assert.IsTrue(districtType.CanBeBuiltHere(ground));
        Assert.IsTrue(districtType.CanBeBuiltHere(space));
        Assert.IsFalse(districtType.CanBeBuiltHere(withoutIce));
    }
}
