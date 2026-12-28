using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Settlements;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class PostImpactWorldTests
{
    [TestMethod]
    public void Constructor_InitializesWorldHierarchy()
    {
        var world = new PostImpactWorld();

        Assert.IsNotNull(world.World);
        Assert.AreEqual("Sun", world.Sun.Name);
        Assert.AreEqual("Earth", world.Earth.Name);
        Assert.AreEqual("Moon", world.Moon.Name);
        Assert.AreEqual("Mars", world.Mars.Name);
        Assert.AreEqual("Van Zandt", world.VanZandt.Name);

        Assert.AreEqual(1, world.World.Stars.Count);
        Assert.AreSame(world.Sun, world.World.Stars[0]);
        Assert.AreEqual(2, world.Sun.Planets.Count);
        Assert.AreSame(world.Earth, world.Sun.Planets[0]);
        Assert.AreSame(world.Mars, world.Sun.Planets[1]);
        Assert.AreEqual(1, world.Earth.Moons.Count);
        Assert.AreSame(world.Moon, world.Earth.Moons[0]);
        Assert.AreEqual(1, world.World.Factions.Count);
        Assert.AreSame(world.VanZandt, world.World.Factions[0]);
    }

    [TestMethod]
    public void Constructor_InitializesAllMoonRegions()
    {
        var world = new PostImpactWorld();

        Assert.AreEqual(20, world.Moon.Regions.Count);

        var schrodinger = world.Moon.Regions.Single(region => region.Name == "Schrodinger Basin");
        Assert.AreEqual(60, schrodinger.Size);
        Assert.AreEqual(0.87, schrodinger.IceAbundance);
        Assert.AreEqual(0.76, schrodinger.MineralsAbundance);
        Assert.AreEqual(RegionLocation.Ground, schrodinger.Location);

        var orbitRegions = world.Moon.Regions.Where(region => region.Location == RegionLocation.Space).ToArray();
        Assert.AreEqual(11, orbitRegions.Length);
        Assert.IsTrue(orbitRegions.All(region => region.Size == 160));
    }

    [TestMethod]
    public void Constructor_AssignsSchrodingerSettlementToVanZandt()
    {
        var world = new PostImpactWorld();
        var schrodinger = world.Moon.Regions.Single(region => region.Name == "Schrodinger Basin");

        Assert.IsNotNull(schrodinger.Settlement);
        Assert.AreSame(schrodinger, schrodinger.Settlement.Region);
        Assert.IsInstanceOfType<SurfaceSettlement>(schrodinger.Settlement);
        Assert.AreEqual("Schrodinger Basin", schrodinger.Settlement.Name);
        Assert.AreEqual(1000, schrodinger.Settlement.Population);
        Assert.AreEqual(3, schrodinger.Settlement.Districts.Count);
        Assert.IsInstanceOfType<BasicHydroponicsDistrict>(schrodinger.Settlement.Districts[0]);
        Assert.AreSame(world.VanZandt, schrodinger.Settlement.Faction);
        Assert.AreEqual(1, world.VanZandt.Settlements.Count);
        Assert.AreSame(schrodinger.Settlement, world.VanZandt.Settlements[0]);
    }
}
