using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class FactionTests
{
    [TestMethod]
    public void AddSettlement_MovesItBetweenFactions()
    {
        var settlement = new OrbitalOutpost { Name = "Test Outpost" };
        var first = new Faction { Name = "First" };
        var second = new Faction { Name = "Second" };

        first.AddSettlement(settlement);
        Assert.AreSame(first, settlement.Faction);
        Assert.AreEqual(1, first.Settlements.Count);

        second.AddSettlement(settlement);
        Assert.AreSame(second, settlement.Faction);
        Assert.AreEqual(0, first.Settlements.Count);
        Assert.AreEqual(1, second.Settlements.Count);
        Assert.AreSame(settlement, second.Settlements[0]);
    }

    [TestMethod]
    public void RemoveSettlement_ClearsItsFaction()
    {
        var settlement = new SurfaceSettlement { Name = "Test Settlement" };
        var faction = new Faction { Name = "Test Faction" };
        faction.AddSettlement(settlement);

        Assert.IsTrue(faction.RemoveSettlement(settlement));
        Assert.IsNull(settlement.Faction);
        Assert.AreEqual(0, faction.Settlements.Count);
        Assert.IsFalse(faction.RemoveSettlement(settlement));
    }
}
