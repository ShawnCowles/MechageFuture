using MechAge.Future.SettlementInfrastructure;

namespace MechAge.Future;

public sealed class FutureMechWorld
{
    public World World { get; }
    public Faction NorthernFederation { get; }
    public Faction Maezul { get; }
    public Faction Empire { get; }

    public FutureMechWorld()
    {
        var world = new MechAge.Future.World();
        var northernFederation = new MechAge.Future.Faction
        {
            Name = "NorthernFederation",
            EngineeringTechPoints = 0.5,
            LifeTechPoints = 0.0,
            PhysicsTechPoints = 0.1
        };
        world.Factions.Add(northernFederation);
        var maezul = new MechAge.Future.Faction
        {
            Name = "Maezul",
            EngineeringTechPoints = 0.3,
            LifeTechPoints = 0.0,
            PhysicsTechPoints = 0.3
        };
        world.Factions.Add(maezul);
        var empire = new MechAge.Future.Faction
        {
            Name = "Empire",
            EngineeringTechPoints = 0.0,
            LifeTechPoints = 0.0,
            PhysicsTechPoints = 0.0
        };
        world.Factions.Add(empire);
        var yonder = new MechAge.Future.CelestialBodies.Star
        {
            Name = "Yonder",
            MassKg = 1.98847e30
        };
        yonder.Planets.Add(new MechAge.Future.CelestialBodies.Planet
        {
            Name = "Messenger",
            MassKg = 3.3011e23,
            MeanRadiusM = 2439.7e3,
            SemiMajorAxisM = 0.4 * 149597870700,
            OrbitalPeriodSeconds = 87.969 * 24 * 60 * 60
        });
        yonder.Planets.Add(new MechAge.Future.CelestialBodies.Planet
        {
            Name = "Dawn",
            MassKg = 4.8675e24,
            MeanRadiusM = 6051.8e3,
            SemiMajorAxisM = 0.723 * 149597870700,
            OrbitalPeriodSeconds = 224.701 * 24 * 60 * 60
        });
        var matron = new MechAge.Future.CelestialBodies.Planet
        {
            Name = "Matron",
            MassKg = 1.8982e27,
            MeanRadiusM = 69911e3,
            SemiMajorAxisM = 1.524 * 149597870700,
            OrbitalPeriodSeconds = 686.98 * 24 * 60 * 60
        };
        var ember = new MechAge.Future.CelestialBodies.Moon
        {
            Name = "Ember",
            MassKg = 8.9319e22,
            MeanRadiusM = 1821.6e3,
            SemiMajorAxisM = 421700e3,
            OrbitalPeriodSeconds = 1.769137786 * 24 * 60 * 60
        };
        ember.Regions.AddRange(
        [
            new MechAge.Future.Region { Name = "Flaming Plateau", Size = 34, IceAbundance = 0, MineralsAbundance = 0.63 },
            new MechAge.Future.Region { Name = "Ashen Vale", Size = 48, IceAbundance = 0, MineralsAbundance = 0.84 },
            new MechAge.Future.Region { Name = "Obsidian Reach", Size = 23, IceAbundance = 0, MineralsAbundance = 0.97 },
            new MechAge.Future.Region { Name = "Cinder Highlands", Size = 57, IceAbundance = 0, MineralsAbundance = 0.71 },
            new MechAge.Future.Region { Name = "Searing Basin", Size = 38, IceAbundance = 0, MineralsAbundance = 0.58 },
            new MechAge.Future.Region { Name = "Basalt Crown", Size = 25, IceAbundance = 0, MineralsAbundance = 0.89 },
            new MechAge.Future.Region { Name = "Charred Expanse", Size = 46, IceAbundance = 0, MineralsAbundance = 0.76 },
            new MechAge.Future.Region { Name = "Emberfall Gorge", Size = 31, IceAbundance = 0, MineralsAbundance = 0.55 },
            new MechAge.Future.Region { Name = "Scoria Fields", Size = 53, IceAbundance = 0, MineralsAbundance = 0.92 },
            new MechAge.Future.Region { Name = "Ember Orbit 01", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 02", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 03", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 04", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 05", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 06", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 07", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 08", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 09", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 10", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Ember Orbit 11", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space }
        ]);
        matron.Moons.Add(ember);
        var cradle = new MechAge.Future.CelestialBodies.Moon
        {
            Name = "Cradle",
            MassKg = 4.7998e22,
            MeanRadiusM = 1560.8e3,
            SemiMajorAxisM = 671100e3,
            OrbitalPeriodSeconds = 3.551181 * 24 * 60 * 60
        };
        cradle.Regions.AddRange(
        [
            new MechAge.Future.Region { Name = "Camina", Size = 60, MineralsAbundance = 0.33, IceAbundance = 1.00, Settlement = CreateSettlement("Camina", empire, 6, 25, 10, 0, 10, 1, 1, 0, 1, commercialDistrictCount: 6) },
            new MechAge.Future.Region { Name = "Cupra", Size = 20, MineralsAbundance = 1.00, IceAbundance = 0.00, Settlement = CreateSettlement("Cupra", empire, 2, 11, 0, 0, 5, 0, 0, 0, 0, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Vina", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Vina", empire, 1, 0, 2, 2, 1, 0, 2, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Newfoundry", Size = 35, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Newfoundry", empire, 4, 0, 10, 10, 1, 0, 0, 4, 1, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Loom", Size = 15, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Loom", empire, 2, 0, 2, 5, 1, 0, 0, 2, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Newgrain", Size = 22, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Newgrain", empire, 2, 0, 8, 4, 1, 0, 0, 4, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Igna", Size = 40, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Igna", empire, 4, 0, 12, 10, 2, 0, 1, 5, 2, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Cervia", Size = 20, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Cervia", empire, 2, 0, 0, 5, 2, 0, 3, 5, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Ferra", Size = 15, MineralsAbundance = 0.67, IceAbundance = 0.00, Settlement = CreateSettlement("Ferra", empire, 2, 8, 0, 0, 3, 0, 0, 0, 0, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Pallu", Size = 15, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Pallu", empire, 2, 0, 0, 6, 1, 0, 3, 0, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Fotia", Size = 40, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Fotia", empire, 4, 0, 12, 13, 1, 0, 0, 4, 2, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Nero", Size = 15, MineralsAbundance = 0.00, IceAbundance = 0.33, Settlement = CreateSettlement("Nero", empire, 2, 0, 3, 2, 1, 0, 3, 1, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Pani", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Pani", empire, 1, 0, 2, 5, 1, 0, 0, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Sunrest", Size = 40, MineralsAbundance = 0.67, IceAbundance = 0.00, Settlement = CreateSettlement("Sunrest", northernFederation, 4, 10, 10, 8, 1, 1, 0, 0, 2, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Tristold", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Tristold", northernFederation, 1, 0, 2, 4, 1, 0, 0, 1, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Newfont", Size = 15, MineralsAbundance = 0.00, IceAbundance = 0.33, Settlement = CreateSettlement("Newfont", northernFederation, 2, 6, 2, 0, 1, 0, 1, 0, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Northold", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Northold", northernFederation, 1, 0, 2, 4, 1, 0, 0, 1, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Chana", Size = 35, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Chana", empire, 4, 0, 10, 10, 2, 0, 0, 3, 2, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Noyea", Size = 15, MineralsAbundance = 0.13, IceAbundance = 0.33, Settlement = CreateSettlement("Noyea", empire, 2, 0, 3, 2, 1, 0, 4, 0, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Martea", Size = 15, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Martea", empire, 2, 0, 3, 3, 1, 0, 0, 3, 1, commercialDistrictCount: 2) },
            new MechAge.Future.Region { Name = "Huila", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Huila", empire, 1, 0, 2, 5, 1, 0, 0, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Feroburg", Size = 40, MineralsAbundance = 0.67, IceAbundance = 0.00, Settlement = CreateSettlement("Feroburg", northernFederation, 4, 10, 12, 3, 3, 0, 2, 0, 2, commercialDistrictCount: 4) },
            new MechAge.Future.Region { Name = "Pescaton", Size = 10, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Pescaton", northernFederation, 1, 0, 5, 0, 1, 0, 2, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Froston", Size = 7, MineralsAbundance = 0.00, IceAbundance = 0.67, Settlement = CreateSettlement("Froston", northernFederation, 1, 4, 0, 0, 1, 0, 0, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Egeburg", Size = 32, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Egeburg", northernFederation, 3, 0, 6, 11, 1, 0, 3, 4, 1, commercialDistrictCount: 3) },
            new MechAge.Future.Region { Name = "Midton", Size = 7, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Midton", northernFederation, 1, 0, 0, 2, 1, 0, 0, 2, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Petton", Size = 11, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Petton", northernFederation, 1, 0, 3, 2, 1, 0, 1, 2, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Souton", Size = 9, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Souton", northernFederation, 1, 0, 0, 2, 1, 0, 2, 2, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Burgton", Size = 13, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Burgton", northernFederation, 1, 0, 0, 6, 1, 0, 2, 2, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Alhadaad", Size = 30, MineralsAbundance = 0.67, IceAbundance = 0.00, Settlement = CreateSettlement("Alhadaad", maezul, 3, 9, 5, 6, 2, 1, 0, 0, 1, commercialDistrictCount: 3) },
            new MechAge.Future.Region { Name = "Alharis", Size = 13, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Alharis", maezul, 1, 0, 3, 4, 1, 0, 1, 2, 1, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Alnssaj", Size = 7, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Alnssaj", maezul, 1, 0, 0, 3, 1, 0, 1, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Alsayaad", Size = 30, MineralsAbundance = 0.00, IceAbundance = 1.00, Settlement = CreateSettlement("Alsayaad", maezul, 3, 3, 7, 6, 1, 0, 3, 2, 1, commercialDistrictCount: 3) },
            new MechAge.Future.Region { Name = "Almawqid", Size = 9, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Almawqid", maezul, 1, 0, 0, 1, 1, 0, 2, 3, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Almazarie", Size = 12, MineralsAbundance = 0.00, IceAbundance = 0.00, Settlement = CreateSettlement("Almazarie", maezul, 1, 0, 6, 1, 1, 0, 2, 0, 0, commercialDistrictCount: 1) },
            new MechAge.Future.Region { Name = "Cradle Orbit 01", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 02", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 03", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 04", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 05", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 06", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 07", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 08", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 09", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 10", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 11", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 12", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 13", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 14", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 15", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 16", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 17", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 18", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 19", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 20", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cradle Orbit 21", Size = 160, MineralsAbundance = 0.00, IceAbundance = 0.00, Location = MechAge.Future.RegionLocation.Space }
        ]);
        
        matron.Moons.Add(cradle);
        var cinder = new MechAge.Future.CelestialBodies.Moon
        {
            Name = "Cinder",
            MassKg = 1.3452e23,
            MeanRadiusM = 2574.73e3,
            SemiMajorAxisM = 1070400e3,
            OrbitalPeriodSeconds = 7.15455296 * 24 * 60 * 60
        };
        cinder.Regions.AddRange(
        [
            new MechAge.Future.Region { Name = "Veil of Rime", Size = 33, IceAbundance = 0.91, MineralsAbundance = 0.12 },
            new MechAge.Future.Region { Name = "Whispering Glacier", Size = 50, IceAbundance = 0.78, MineralsAbundance = 0.05 },
            new MechAge.Future.Region { Name = "Clouded Hollow", Size = 23, IceAbundance = 0.97, MineralsAbundance = 0.24 },
            new MechAge.Future.Region { Name = "Pale Shroud", Size = 57, IceAbundance = 0.84, MineralsAbundance = 0.09 },
            new MechAge.Future.Region { Name = "Silent Frost", Size = 38, IceAbundance = 0.73, MineralsAbundance = 0.17 },
            new MechAge.Future.Region { Name = "Lost Snowfield", Size = 26, IceAbundance = 0.89, MineralsAbundance = 0.03 },
            new MechAge.Future.Region { Name = "Mirage of Ice", Size = 47, IceAbundance = 0.81, MineralsAbundance = 0.14 },
            new MechAge.Future.Region { Name = "Moonmist Basin", Size = 28, IceAbundance = 0.94, MineralsAbundance = 0.08 },
            new MechAge.Future.Region { Name = "Shivering Expanse", Size = 54, IceAbundance = 0.76, MineralsAbundance = 0.19 },
            new MechAge.Future.Region { Name = "Obscured Glacier", Size = 41, IceAbundance = 0.88, MineralsAbundance = 0.27 },
            new MechAge.Future.Region { Name = "Frostbound Veil", Size = 21, IceAbundance = 0.69, MineralsAbundance = 0.11 },
            new MechAge.Future.Region { Name = "Penumbral Icefields", Size = 59, IceAbundance = 0.99, MineralsAbundance = 0.06 },
            new MechAge.Future.Region { Name = "The Hidden Crevasse", Size = 36, IceAbundance = 0.82, MineralsAbundance = 0.22 },
            new MechAge.Future.Region { Name = "Ghostlight Shelf", Size = 27, IceAbundance = 0.93, MineralsAbundance = 0.04 },
            new MechAge.Future.Region { Name = "Cloudveil Plateau", Size = 48, IceAbundance = 0.71, MineralsAbundance = 0.15 },
            new MechAge.Future.Region { Name = "Rime of the Unknown", Size = 36, IceAbundance = 0.86, MineralsAbundance = 0.29 },
            new MechAge.Future.Region { Name = "Frozen Echoes", Size = 30, IceAbundance = 0.96, MineralsAbundance = 0.10 },
            new MechAge.Future.Region { Name = "Mistfall Glacier", Size = 55, IceAbundance = 0.79, MineralsAbundance = 0.18 },
            new MechAge.Future.Region { Name = "Secret Snowdrift", Size = 24, IceAbundance = 0.90, MineralsAbundance = 0.02 },
            new MechAge.Future.Region { Name = "Veiled Ice Crown", Size = 45, IceAbundance = 0.67, MineralsAbundance = 0.25 },
            new MechAge.Future.Region { Name = "Wraithcloud Basin", Size = 32, IceAbundance = 0.85, MineralsAbundance = 0.13 },
            new MechAge.Future.Region { Name = "The Blue Silence", Size = 58, IceAbundance = 0.98, MineralsAbundance = 0.07 },
            new MechAge.Future.Region { Name = "Uncharted Frost", Size = 25, IceAbundance = 0.74, MineralsAbundance = 0.20 },
            new MechAge.Future.Region { Name = "Shrouded Icefall", Size = 43, IceAbundance = 0.92, MineralsAbundance = 0.28 },
            new MechAge.Future.Region { Name = "Winter's Secret", Size = 30, IceAbundance = 0.80, MineralsAbundance = 0.09 },
            new MechAge.Future.Region { Name = "Pale Cloud Reach", Size = 52, IceAbundance = 0.95, MineralsAbundance = 0.16 },
            new MechAge.Future.Region { Name = "Frostworn Labyrinth", Size = 22, IceAbundance = 0.63, MineralsAbundance = 0.05 },
            new MechAge.Future.Region { Name = "Crystal Hush", Size = 39, IceAbundance = 0.87, MineralsAbundance = 0.23 },
            new MechAge.Future.Region { Name = "The Vanishing Floe", Size = 52, IceAbundance = 0.77, MineralsAbundance = 0.12 },
            new MechAge.Future.Region { Name = "Mistbound Crater", Size = 28, IceAbundance = 0.91, MineralsAbundance = 0.30 },
            new MechAge.Future.Region { Name = "Shadows on Snow", Size = 48, IceAbundance = 0.70, MineralsAbundance = 0.08 },
            new MechAge.Future.Region { Name = "Everfrost Maze", Size = 35, IceAbundance = 0.83, MineralsAbundance = 0.17 },
            new MechAge.Future.Region { Name = "Clouded Ice Spire", Size = 56, IceAbundance = 0.99, MineralsAbundance = 0.04 },
            new MechAge.Future.Region { Name = "The White Enigma", Size = 20, IceAbundance = 0.75, MineralsAbundance = 0.21 },
            new MechAge.Future.Region { Name = "Rimeglass Vale", Size = 42, IceAbundance = 0.88, MineralsAbundance = 0.11 },
            new MechAge.Future.Region { Name = "Phantom Snowfields", Size = 31, IceAbundance = 0.94, MineralsAbundance = 0.26 },
            new MechAge.Future.Region { Name = "Last Light Glacier", Size = 50, IceAbundance = 0.68, MineralsAbundance = 0.14 },
            new MechAge.Future.Region { Name = "Cinder Orbit 01", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 02", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 03", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 04", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 05", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 06", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 07", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 08", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 09", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 10", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 11", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 12", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 13", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 14", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 15", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Cinder Orbit 16", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space }
        ]);
        matron.Moons.Add(cinder);
        var spark = new MechAge.Future.CelestialBodies.Moon
        {
            Name = "Spark",
            MassKg = 1.0759e23,
            MeanRadiusM = 2410.3e3,
            SemiMajorAxisM = 1882700e3,
            OrbitalPeriodSeconds = 16.6890184 * 24 * 60 * 60
        };
        spark.Regions.AddRange(
        [
            new MechAge.Future.Region { Name = "Glacier Crown", Size = 34, IceAbundance = 0.91, MineralsAbundance = 0.12 },
            new MechAge.Future.Region { Name = "Frostwind Basin", Size = 49, IceAbundance = 0.78, MineralsAbundance = 0.05 },
            new MechAge.Future.Region { Name = "Blue Ice Shelf", Size = 22, IceAbundance = 0.97, MineralsAbundance = 0.18 },
            new MechAge.Future.Region { Name = "Rimebound Highlands", Size = 56, IceAbundance = 0.84, MineralsAbundance = 0.09 },
            new MechAge.Future.Region { Name = "Crystal Snowfields", Size = 39, IceAbundance = 0.73, MineralsAbundance = 0.16 },
            new MechAge.Future.Region { Name = "Hoarfrost Reach", Size = 27, IceAbundance = 0.89, MineralsAbundance = 0.03 },
            new MechAge.Future.Region { Name = "Winterglass Vale", Size = 46, IceAbundance = 0.81, MineralsAbundance = 0.14 },
            new MechAge.Future.Region { Name = "Permafrost Expanse", Size = 29, IceAbundance = 0.94, MineralsAbundance = 0.08 },
            new MechAge.Future.Region { Name = "Aurora Glacier", Size = 54, IceAbundance = 0.76, MineralsAbundance = 0.19 },
            new MechAge.Future.Region { Name = "Spark Orbit 01", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 02", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 03", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 04", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 05", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 06", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 07", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 08", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 09", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 10", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 11", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 12", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space },
            new MechAge.Future.Region { Name = "Spark Orbit 13", Size = 160, IceAbundance = 0, MineralsAbundance = 0, Location = MechAge.Future.RegionLocation.Space }
        ]);
        matron.Moons.Add(spark);
        yonder.Planets.Add(matron);
        yonder.Planets.Add(new MechAge.Future.CelestialBodies.Planet
        {
            Name = "Prodigal",
            MassKg = 5.6834e26,
            MeanRadiusM = 58232e3,
            SemiMajorAxisM = 5.204 * 149597870700,
            OrbitalPeriodSeconds = 11.862 * 365.256363004 * 24 * 60 * 60
        });
        world.Stars.Add(yonder);
        
        foreach (var settlement in northernFederation.Settlements.Concat(empire.Settlements).Concat(maezul.Settlements))
        {
            var housingCapacity = (int)settlement.Infrastructure.Sum(infrastructure => infrastructure.Housing);
            for (var i = 0; i < housingCapacity; i++)
            {
                settlement.Pops.Add(new MechAge.Future.Pop());
            }

            settlement.AssignJobs();
        }
        World = world;
        NorthernFederation = northernFederation;
        Maezul = maezul;
        Empire = empire;
    }

    private static MechAge.Future.SurfaceSettlement CreateSettlement(
            string name,
            MechAge.Future.Faction faction,
            int governmentDistrictCount,
            int extractionDistrictCount,
            int hydroponicsDistrictCount,
            int factoryDistrictCount,
            int tradeDistrictCount,
            int spaceportCount,
            int technologyDistrictCount,
            int foundryDistrictCount,
            int militaryDistrictCount,
            int commercialDistrictCount = 0)
        {
            var settlement = new MechAge.Future.SurfaceSettlement { Name = name };
            faction.AddSettlement(settlement);
            for (var i = 0; i < governmentDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new GovernmentDistrict());
            }
            for (var i = 0; i < extractionDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new ExtractionDistrict());
            }
            for (var i = 0; i < hydroponicsDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new HydroponicsDistrict());
            }
            for (var i = 0; i < factoryDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new FactoryDistrict());
            }
            for (var i = 0; i < commercialDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new CommercialDistrict());
            }
            for (var i = 0; i < tradeDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new TradeDistrict());
            }
            for (var i = 0; i < spaceportCount; i++)
            {
                settlement.Infrastructure.Add(new Spaceport());
            }
            for (var i = 0; i < technologyDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new TechnologyDistrict());
            }
            for (var i = 0; i < foundryDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new FoundryDistrict());
            }
            for (var i = 0; i < militaryDistrictCount; i++)
            {
                settlement.Infrastructure.Add(new MilitaryDistrict());
            }
            return settlement;
    }
}
