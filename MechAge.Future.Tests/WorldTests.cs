using MechAge.Future.CelestialBodies;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class WorldTests
{
    [TestMethod]
    public void SimulateDay_AdvancesDayAndSettlement()
    {
        var world = new PostImpactWorld();
        var schrodinger = world.Moon.Regions.Single(region => region.Name == "Schrodinger Basin");
        var settlement = schrodinger.Settlement!;

        world.World.SimulateDay();

        Assert.AreEqual(1, world.World.Day);
        Assert.AreNotEqual(500, settlement.Population);
        Assert.IsGreaterThan(0, settlement.WorkforcePercent);
    }
}
