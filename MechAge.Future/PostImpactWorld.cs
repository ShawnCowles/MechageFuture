using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;

namespace MechAge.Future;

public sealed class PostImpactWorld
{
    public World World { get; }
    public Star Sun { get; }
    public Planet Earth { get; }
    public Moon Moon { get; }
    public Planet Mars { get; }
    public Faction VanZandt { get; }

    public PostImpactWorld()
    {
        World = new World();
        Sun = new Star
        {
            Name = "Sun",
            MassKg = 1.98847e30,
            SpectralType = "G2V"
        };
        Earth = new Planet
        {
            Name = "Earth",
            MassKg = 5.9722e24,
            MeanRadiusM = 6371e3,
            SemiMajorAxisM = 149597870700,
            OrbitalPeriodSeconds = 365.256363004 * 24 * 60 * 60
        };
        Moon = new Moon
        {
            Name = "Moon",
            MassKg = 7.342e22,
            MeanRadiusM = 1737.4e3,
            SemiMajorAxisM = 384400e3,
            OrbitalPeriodSeconds = 27.321661 * 24 * 60 * 60
        };
        Moon.Regions.AddRange(
        [
            new Region { Name = "Lunar Mare", Size = 52, IceAbundance = 0.15, MineralsAbundance = 0.72 },
            new Region { Name = "Tycho Highlands", Size = 46, IceAbundance = 0.35, MineralsAbundance = 0.88 },
            new Region { Name = "South Pole Basin", Size = 58, IceAbundance = 0.95, MineralsAbundance = 0.64 },
            new Region { Name = "Oceanus Procellarum", Size = 54, IceAbundance = 0.22, MineralsAbundance = 0.81 },
            new Region { Name = "Aristarchus Plateau", Size = 43, IceAbundance = 0.08, MineralsAbundance = 0.93 },
            new Region { Name = "Mare Tranquillitatis", Size = 49, IceAbundance = 0.31, MineralsAbundance = 0.57 },
            new Region { Name = "Schrodinger Basin", Size = 60, IceAbundance = 0.87, MineralsAbundance = 0.76 },
            new Region { Name = "Mare Imbrium", Size = 41, IceAbundance = 0.18, MineralsAbundance = 0.69 },
            new Region { Name = "Aitken Ridge", Size = 57, IceAbundance = 0.73, MineralsAbundance = 0.99 },
            new Region { Name = "Lunar Orbit 01", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 02", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 03", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 04", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 05", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 06", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 07", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 08", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 09", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 10", Size = 160, Location = RegionLocation.Space },
            new Region { Name = "Lunar Orbit 11", Size = 160, Location = RegionLocation.Space }
        ]);
        Earth.Moons.Add(Moon);
        VanZandt = new Faction { Name = "Van Zandt" };
        World.Factions.Add(VanZandt);
        var schrodingerBasin = Moon.Regions.Single(region => region.Name == "Schrodinger Basin");
        var settlement = new SurfaceSettlement { Name = "Schrodinger Basin" };
        settlement.Infrastructure.Add(new ExtractionDistrict());
        settlement.Infrastructure.Add(new HydroponicsDistrict());
        for (var i = 0; i < 20; i++)
        {
            settlement.Pops.Add(new Pop());
        }
        settlement.AssignJobs();

        schrodingerBasin.Settlement = settlement;
        VanZandt.AddSettlement(settlement);

        Mars = new Planet
        {
            Name = "Mars",
            MassKg = 6.4171e23,
            MeanRadiusM = 3389.5e3,
            SemiMajorAxisM = 1.523679 * 149597870700,
            OrbitalPeriodSeconds = 686.98 * 24 * 60 * 60
        };

        Sun.Planets.Add(Earth);
        Sun.Planets.Add(Mars);
        World.Stars.Add(Sun);
    }
}
