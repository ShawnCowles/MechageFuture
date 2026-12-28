using MechAge.Future.CelestialBodies;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class RegionTests
{
    [TestMethod]
    public void SettlementSetter_MaintainsBidirectionalReference()
    {
        var region = new Region { Name = "Test Region", Size = 10 };
        var settlement = new SurfaceSettlement { Name = "Test Settlement" };

        region.Settlement = settlement;
        Assert.AreSame(settlement, region.Settlement);
        Assert.AreSame(region, settlement.Region);

        region.Settlement = null;
        Assert.IsNull(region.Settlement);
        Assert.IsNull(settlement.Region);
    }
}
