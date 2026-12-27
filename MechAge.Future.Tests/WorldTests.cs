using MechAge.Future.CelestialBodies;
using MechAge.Future.PopJobs;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class WorldTests
{
    [TestMethod]
    public void PostImpactWorld_CreatesSunEarthMoonAndMarsSystem()
    {
        var postImpactWorld = new PostImpactWorld();

        Assert.AreEqual(1, postImpactWorld.World.Stars.Count);
        Assert.AreSame(postImpactWorld.Sun, postImpactWorld.World.Stars[0]);
        Assert.AreEqual("Sun", postImpactWorld.Sun.Name);
        Assert.AreEqual(2, postImpactWorld.Sun.Planets.Count);
        Assert.AreSame(postImpactWorld.Earth, postImpactWorld.Sun.Planets[0]);
        Assert.AreSame(postImpactWorld.Mars, postImpactWorld.Sun.Planets[1]);
        Assert.AreEqual("Moon", postImpactWorld.Earth.Moons.Single().Name);
        Assert.AreSame(postImpactWorld.Moon, postImpactWorld.Earth.Moons.Single());
        Assert.AreEqual(20, postImpactWorld.Moon.Regions.Count);
        Assert.AreEqual(9, postImpactWorld.Moon.Regions.Count(region => region.Location == RegionLocation.Ground));
        Assert.IsTrue(postImpactWorld.Moon.Regions
            .Where(region => region.Location == RegionLocation.Ground)
            .All(region => region.Size is >= 40 and <= 60
                && region.IceAbundance is >= 0 and <= 1
                && region.MineralsAbundance is >= 0 and <= 1));
        var spaceRegions = postImpactWorld.Moon.Regions
            .Where(region => region.Location == RegionLocation.Space)
            .ToArray();
        Assert.AreEqual(11, spaceRegions.Length);
        Assert.IsTrue(spaceRegions.All(region => region.Size == 160));
        Assert.AreEqual("Van Zandt", postImpactWorld.VanZandt.Name);
        Assert.AreSame(postImpactWorld.VanZandt, postImpactWorld.World.Factions.Single());
        var settlement = postImpactWorld.VanZandt.Settlements.Single();
        Assert.AreSame(settlement, postImpactWorld.Moon.Regions
            .Single(region => region.Name == "Schrodinger Basin").Settlement);
        Assert.IsInstanceOfType<SurfaceSettlement>(settlement);
        Assert.AreEqual(20, settlement.Pops.Count);
        Assert.IsTrue(settlement.Pops.All(pop => pop.Job is not null));
        Assert.AreEqual(10, settlement.Pops.Count(pop => pop.Job is Miner));
        Assert.AreEqual(10, settlement.Pops.Count(pop => pop.Job is Farmer));
        CollectionAssert.AreEqual(
            new[] { typeof(ExtractionDistrict), typeof(HydroponicsDistrict) },
            settlement.Infrastructure.Select(infrastructure => infrastructure.GetType()).ToArray());
    }

    [TestMethod]
    public void JobPriorities_FollowInfrastructurePriorityOrder()
    {
        IPopJob[] jobs =
        [
            new Miner(), new Farmer(), new Artisan(), new Trader(), new OrbitalTrader(),
            new SpaceTrader(), new Smith(), new Guard(), new Shopkeeper(), new Soldier(), new Researcher()
        ];

        CollectionAssert.AreEqual(Enumerable.Range(0, 11).ToArray(), jobs.Select(job => job.Priority).ToArray());
    }

    [TestMethod]
    public void SimulateDay_AssignsUnemployedPopsToLowestPriorityJobsFirst()
    {
        var miner = new Miner();
        var farmer = new Farmer();
        var guard = new Guard();
        var first = new Pop();
        var second = new Pop();
        var settlement = new SurfaceSettlement { Name = "Job Seekers" };
        settlement.Infrastructure.Add(new JobTestInfrastructure(guard, farmer, miner));
        settlement.Pops.Add(first);
        settlement.Pops.Add(second);
        var world = CreateJobTestWorld(settlement);

        world.SimulateDay();

        Assert.AreSame(miner, first.Job);
        Assert.AreSame(farmer, second.Job);
        Assert.AreSame(first, miner.AssignedPop);
        Assert.AreSame(second, farmer.AssignedPop);
        Assert.IsNull(guard.AssignedPop);
    }

    [TestMethod]
    public void SimulateDay_UnemployedPopFillsVacancyBeforeEmployedPopSwitches()
    {
        var miner = new Miner();
        var researcher = new Researcher();
        var employed = new Pop { Job = researcher };
        var unemployed = new Pop();
        var settlement = new SurfaceSettlement { Name = "Job Seekers" };
        settlement.Infrastructure.Add(new JobTestInfrastructure(researcher, miner));
        settlement.Pops.Add(employed);
        settlement.Pops.Add(unemployed);
        var world = CreateJobTestWorld(settlement);

        world.SimulateDay();

        Assert.AreSame(miner, unemployed.Job);
        Assert.AreSame(researcher, employed.Job);
    }

    [TestMethod]
    public void SimulateDay_OnConstructionCompletion_WorkersSwitchToBetterJobs()
    {
        var miner = new Miner();
        var researcher = new Researcher();
        var guard = new Guard();
        var researcherPop = new Pop { Job = researcher };
        var guardPop = new Pop { Job = guard };
        var settlement = new SurfaceSettlement { Name = "Construction Jobs" };
        settlement.Infrastructure.Add(new JobTestInfrastructure(researcher, guard));
        settlement.Infrastructure.Add(new InfrastructureUnderConstruction(new JobTestInfrastructure(miner)));
        settlement.Pops.Add(guardPop);
        settlement.Pops.Add(researcherPop);
        var world = CreateJobTestWorld(settlement);

        world.SimulateDay();

        Assert.AreSame(researcher, researcherPop.Job);
        Assert.IsNull(miner.AssignedPop);

        world.SimulateDay();

        Assert.AreSame(miner, researcherPop.Job);
        Assert.AreSame(researcherPop, miner.AssignedPop);
        Assert.IsNull(researcher.AssignedPop);
        Assert.AreSame(guard, guardPop.Job);
    }

    [TestMethod]
    public void SimulateDay_DoesNotSwitchToEqualOrWorsePriorityJobs()
    {
        var occupied = new Guard();
        var equalVacancy = new Guard();
        var worseVacancy = new Researcher();
        var pop = new Pop { Job = occupied };
        var settlement = new SurfaceSettlement { Name = "Stable Jobs" };
        settlement.Infrastructure.Add(new JobTestInfrastructure(equalVacancy, worseVacancy, occupied));
        settlement.Pops.Add(pop);
        var world = CreateJobTestWorld(settlement);

        world.SimulateDay();
        world.SimulateDay();

        Assert.AreSame(occupied, pop.Job);
        Assert.AreSame(pop, occupied.AssignedPop);
        Assert.IsNull(equalVacancy.AssignedPop);
        Assert.IsNull(worseVacancy.AssignedPop);
    }

    [TestMethod]
    public void SimulateDay_NewPopTakesLowestPriorityAvailableJob()
    {
        var miner = new Miner();
        var farmer = new Farmer();
        var guard = new Guard();
        var settlement = new SurfaceSettlement { Name = "Growing Workforce" };
        settlement.Infrastructure.Add(new JobTestInfrastructure(guard, farmer, miner));
        settlement.Pops.Add(new Pop { Job = miner });
        var world = CreateJobTestWorld(settlement);

        for (var day = 0; day < 556; day++)
        {
            world.SimulateDay();
        }

        Assert.AreEqual(2, settlement.Pops.Count);
        Assert.AreSame(farmer, settlement.Pops[1].Job);
        Assert.AreSame(settlement.Pops[1], farmer.AssignedPop);
        Assert.IsNull(guard.AssignedPop);
    }

    [TestMethod]
    public void InfrastructureTypes_CreateEachBuildableInfrastructureInPriorityOrder()
    {
        InfrastructureType[] infrastructureTypes =
        [
            new ExtractionDistrictType(),
            new HydroponicsDistrictType(),
            new FactoryDistrictType(),
            new TradeDistrictType(),
            new SpaceportType(),
            new SpaceTradeDistrictType(),
            new FoundryDistrictType(),
            new GovernmentDistrictType(),
            new CommercialDistrictType(),
            new MilitaryDistrictType(),
            new TechnologyDistrictType()
        ];
        var expectedInfrastructureTypes = new[]
        {
            typeof(ExtractionDistrict),
            typeof(HydroponicsDistrict),
            typeof(FactoryDistrict),
            typeof(TradeDistrict),
            typeof(Spaceport),
            typeof(SpaceTradeDistrict),
            typeof(FoundryDistrict),
            typeof(GovernmentDistrict),
            typeof(CommercialDistrict),
            typeof(MilitaryDistrict),
            typeof(TechnologyDistrict)
        };

        CollectionAssert.AreEqual(
            expectedInfrastructureTypes,
            infrastructureTypes.Select(type => type.CreateInfrastructure().GetType()).ToArray());
        var region = new Region { Name = "Resource Region", IceAbundance = 1, MineralsAbundance = 1 };
        var expectedProducedResources = new TradeResource[][]
        {
            [TradeResource.Water, TradeResource.Minerals],
            [TradeResource.Food],
            [TradeResource.ConsumerGoods],
            [],
            [],
            [],
            [TradeResource.Alloy],
            [],
            [],
            [],
            []
        };
        for (var i = 0; i < infrastructureTypes.Length; i++)
        {
            CollectionAssert.AreEqual(
                expectedProducedResources[i],
                infrastructureTypes[i].GetProducedResources(region).ToArray());
        }
        Assert.IsTrue(infrastructureTypes
            .Zip(infrastructureTypes.Skip(1), (first, second) => first.Priority < second.Priority)
            .All(isIncreasing => isIncreasing));
    }

    [TestMethod]
    public void FoundryDistrictType_TreatsZeroAndNegativeAlloyProductionAsDeficits()
    {
        var zero = new SurfaceSettlement { Name = "Zero Production" };
        var positive = new SurfaceSettlement { Name = "Positive Production", AlloyStockpile = 500 };
        var negative = new SurfaceSettlement { Name = "Negative Production" };
        var foundryDistrict = new FoundryDistrict();
        var militaryDistrict = new MilitaryDistrict();
        positive.Infrastructure.Add(foundryDistrict);
        negative.Infrastructure.Add(militaryDistrict);
        zero.Pops.Add(new Pop());
        positive.Pops.Add(new Pop { Job = foundryDistrict.Jobs[0] });
        negative.Pops.Add(new Pop { Job = militaryDistrict.Jobs[0] });

        var planet = new Planet { Name = "Production World" };
        planet.Regions.Add(new Region { Name = "Zero Region", Settlement = zero });
        planet.Regions.Add(new Region { Name = "Positive Region", Settlement = positive });
        planet.Regions.Add(new Region { Name = "Negative Region", Settlement = negative });
        var star = new Star { Name = "Production Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(0, zero.NetDailyProduction[TradeResource.Alloy], 0.000001);
        Assert.AreEqual(1, positive.NetDailyProduction[TradeResource.Alloy], 0.000001);
        Assert.AreEqual(-2, negative.NetDailyProduction[TradeResource.Alloy], 0.000001);
        var foundry = new FoundryDistrictType();
        Assert.IsTrue(foundry.ShouldBeBuilt(zero));
        Assert.IsTrue(foundry.ShouldBeBuilt(negative));
        Assert.IsFalse(foundry.ShouldBeBuilt(positive));
    }

    [TestMethod]
    [DataRow(false, 49, false)]
    [DataRow(false, 50, true)]
    [DataRow(false, 51, true)]
    [DataRow(true, 49, false)]
    [DataRow(true, 50, true)]
    [DataRow(true, 51, true)]
    public void HydroponicsDistrictType_UsesAllProjectedJobSlots(bool underConstruction, int population, bool expectedDeficit)
    {
        var settlement = new SurfaceSettlement { Name = "Projected Food" };
        var hydroponics = new HydroponicsDistrict();
        settlement.Infrastructure.Add(underConstruction
            ? new InfrastructureUnderConstruction(hydroponics)
            : hydroponics);
        for (var i = 0; i < population; i++)
        {
            settlement.Pops.Add(new Pop());
        }

        Assert.AreEqual(0, settlement.NetDailyProduction[TradeResource.Food], 0.000001);
        Assert.AreEqual(expectedDeficit, new HydroponicsDistrictType().ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void HydroponicsDistrictType_TreatsActualShortfallAsDeficitDespitePositiveProjection()
    {
        var settlement = new SurfaceSettlement { Name = "Food Shortfall", FoodStockpile = 0 };
        settlement.Infrastructure.Add(new HydroponicsDistrict());
        settlement.Pops.Add(new Pop());
        var planet = new Planet { Name = "Shortfall World" };
        planet.Regions.Add(new Region { Name = "Shortfall Region", Settlement = settlement });
        var star = new Star { Name = "Shortfall Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        var hydroponicsType = new HydroponicsDistrictType();
        Assert.IsFalse(hydroponicsType.ShouldBeBuilt(settlement));

        world.SimulateDay();

        Assert.IsTrue(hydroponicsType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void FoundryDistrictType_UsesProjectedDeficitWhenActualProductionIsPositive()
    {
        var settlement = new SurfaceSettlement { Name = "Freelance Smith", AlloyStockpile = 500 };
        settlement.Pops.Add(new Pop { Job = new Smith() });
        var planet = new Planet { Name = "Production World" };
        planet.Regions.Add(new Region { Name = "Production Region", Settlement = settlement });
        var star = new Star { Name = "Production Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1, settlement.NetDailyProduction[TradeResource.Alloy], 0.000001);
        Assert.IsTrue(new FoundryDistrictType().ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void ExtractionDistrictType_AccountsForAbundanceAndRecyclingInProjection()
    {
        var settlement = new SurfaceSettlement { Name = "Extraction Projection" };
        settlement.Infrastructure.Add(new ExtractionDistrict());
        settlement.Infrastructure.Add(new HydroponicsDistrict());
        _ = new Region
        {
            Name = "Resource Region",
            IceAbundance = 0.1,
            MineralsAbundance = 0.1,
            Settlement = settlement
        };
        var faction = new Faction { Name = "Recycling Faction", RecyclingTechnology = 0.9 };
        faction.AddSettlement(settlement);
        var extraction = new ExtractionDistrictType();

        Assert.IsFalse(extraction.ShouldBeBuilt(settlement));
        faction.RecyclingTechnology = 0;
        Assert.IsTrue(extraction.ShouldBeBuilt(settlement));
        faction.RemoveSettlement(settlement);
        Assert.IsTrue(extraction.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void InfrastructureType_RequiresConfiguredTechnologyScores()
    {
        var infrastructureType = new TechnologyDistrictType
        {
            PhysicsTechScoreRequirement = 1,
            LifeTechScoreRequirement = 2,
            EngineeringTechScoreRequirement = 3
        };
        var faction = new Faction
        {
            Name = "Technology Faction",
            PhysicsTechPoints = 1,
            LifeTechPoints = 4,
            EngineeringTechPoints = 9
        };

        Assert.IsTrue(infrastructureType.MeetsTechnologyRequirements(faction));

        faction.EngineeringTechPoints = 8.99;

        Assert.IsFalse(infrastructureType.MeetsTechnologyRequirements(faction));
        Assert.IsFalse(infrastructureType.MeetsTechnologyRequirements(null));
    }

    [TestMethod]
    public void InfrastructureTypes_RestrictConstructionByRegionLocation()
    {
        var surfaceRegion = new Region { Name = "Surface Region", Location = RegionLocation.Ground };
        var spaceRegion = new Region { Name = "Space Region", Location = RegionLocation.Space };
        InfrastructureType[] surfaceOnlyTypes = [
            new ExtractionDistrictType(),
            new TradeDistrictType(),
            new SpaceportType()
        ];

        Assert.IsTrue(surfaceOnlyTypes.All(type => type.CanBeBuiltHere(surfaceRegion)));
        Assert.IsFalse(surfaceOnlyTypes.Any(type => type.CanBeBuiltHere(spaceRegion)));
        Assert.IsTrue(new SpaceTradeDistrictType().CanBeBuiltHere(spaceRegion));
        Assert.IsFalse(new SpaceTradeDistrictType().CanBeBuiltHere(surfaceRegion));
    }

    [TestMethod]
    public void ExtractionDistrictType_ReportsResourcesAvailableInRegion()
    {
        var extractionType = new ExtractionDistrictType();
        var iceRegion = new Region { Name = "Ice Region", IceAbundance = 1 };
        var mineralRegion = new Region { Name = "Mineral Region", MineralsAbundance = 1 };
        var barrenRegion = new Region { Name = "Barren Region" };

        CollectionAssert.AreEqual(
            new[] { TradeResource.Water },
            extractionType.GetProducedResources(iceRegion).ToArray());
        CollectionAssert.AreEqual(
            new[] { TradeResource.Minerals },
            extractionType.GetProducedResources(mineralRegion).ToArray());
        CollectionAssert.AreEqual(
            Array.Empty<TradeResource>(),
            extractionType.GetProducedResources(barrenRegion).ToArray());
    }

    [TestMethod]
    public void SimulateDay_CalculatesFactionNetResourceProductionFromAllJobsAndPopConsumption()
    {
        var faction = new Faction { Name = "Production Faction" };
        var settlement = new SurfaceSettlement { Name = "Mining Colony" };
        settlement.Infrastructure.Add(new ExtractionDistrict());
        settlement.Infrastructure.Add(new InfrastructureUnderConstruction(new HydroponicsDistrict()));
        settlement.Pops.Add(new Pop());
        settlement.Pops.Add(new Pop());
        faction.AddSettlement(settlement);

        var region = new Region
        {
            Name = "Resource Region",
            Size = 3,
            IceAbundance = 0.5,
            MineralsAbundance = 2,
            Settlement = settlement
        };
        var planet = new Planet { Name = "Production World" };
        planet.Regions.Add(region);
        var star = new Star { Name = "Production Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Factions.Add(faction);
        world.Stars.Add(star);

        world.SimulateDay();

        var factionProduction = world.FactionNetResourceProduction[faction];
        Assert.AreEqual(9.6, factionProduction[TradeResource.Food], 0.000001);
        Assert.AreEqual(-0.2, factionProduction[TradeResource.ConsumerGoods], 0.000001);
        Assert.AreEqual(42.41, factionProduction[TradeResource.Water], 0.000001);
        Assert.AreEqual(200, factionProduction[TradeResource.Minerals], 0.000001);
        Assert.AreEqual(0, factionProduction[TradeResource.Alloy], 0.000001);
    }

    [TestMethod]
    public void SurfaceSettlement_InheritsSettlementBehavior()
    {
        var settlement = new SurfaceSettlement { Name = "Surface" };

        Assert.IsInstanceOfType<Settlement>(settlement);
        Assert.IsInstanceOfType<SurfaceSettlement>(settlement);
    }

    [TestMethod]
    public void OrbitalOutpost_HasSizeThree()
    {
        var outpost = new OrbitalOutpost { Name = "Orbital" };

        Assert.AreEqual(3, outpost.Size);
        Assert.IsInstanceOfType<Settlement>(outpost);
    }

    [TestMethod]
    public void SurfaceSettlement_SizeMatchesRegionSize()
    {
        var settlement = new SurfaceSettlement { Name = "Surface" };
        var region = new Region
        {
            Name = "Region",
            Size = 42,
            Settlement = settlement
        };

        Assert.AreEqual(region.Size, settlement.Size);
        Assert.AreSame(region, settlement.Region);
    }

    [TestMethod]
    public void SettlementInfrastructure_ProvidesTenHousingPerCompletedInfrastructure()
    {
        ISettlementInfrastructure[] infrastructure =
        [
            new GovernmentDistrict(),
            new CommercialDistrict(),
            new ExtractionDistrict(),
            new HydroponicsDistrict(),
            new FactoryDistrict(),
            new TradeDistrict(),
            new Spaceport(),
            new SpaceTradeDistrict(),
            new TechnologyDistrict(),
            new FoundryDistrict(),
            new MilitaryDistrict()
        ];

        Assert.IsTrue(infrastructure.All(item => item.Housing == 10));
    }

    [TestMethod]
    public void CommercialDistrict_ProvidesTenShopkeeperJobs()
    {
        var district = new CommercialDistrict();

        Assert.AreEqual(10, district.Housing);
        Assert.AreEqual(10, district.Jobs.Count);
        Assert.IsTrue(district.Jobs.All(job => job is Shopkeeper));
    }

    [TestMethod]
    public void GovernmentDistrict_ProvidesTenGuardJobs()
    {
        var district = new GovernmentDistrict();

        Assert.AreEqual(10, district.Jobs.Count);
        Assert.IsTrue(district.Jobs.All(job => job is Guard));
    }

    [TestMethod]
    public void Settlement_CrowdingIsPopCountDividedByTotalHousing()
    {
        var settlement = new SurfaceSettlement { Name = "Crowded Colony" };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Pops.Add(new Pop());
        settlement.Pops.Add(new Pop());
        settlement.Pops.Add(new Pop());

        Assert.AreEqual(0.3, settlement.Crowding, 0.000001);
    }

    [TestMethod]
    public void Settlement_CrowdingIsOneWhenThereIsNoHousing()
    {
        var settlement = new SurfaceSettlement { Name = "No Housing Colony" };

        Assert.AreEqual(1, settlement.Crowding);
    }

    [TestMethod]
    public void Settlement_HasBaseStockpileLimitPlusInfrastructureStorage()
    {
        var settlement = new SurfaceSettlement { Name = "Storage Colony" };

        Assert.AreEqual(1000, settlement.StockpileLimit);

        settlement.Infrastructure.Add(new GovernmentDistrict());

        Assert.AreEqual(1200, settlement.StockpileLimit);
    }

    [TestMethod]
    public void Spaceport_ProvidesOrbitalTraderJobs()
    {
        var spaceport = new Spaceport();

        Assert.AreEqual("Spaceport", spaceport.Name);
        Assert.AreEqual(10, spaceport.Housing);
        Assert.AreEqual(1000, spaceport.StockpileLimit);
        Assert.AreEqual(750, spaceport.ConstructionDays);
        Assert.AreEqual(300, spaceport.MineralConstructionCost);
        Assert.AreEqual(300, spaceport.AlloyConstructionCost);
        Assert.AreEqual(10, spaceport.Jobs.Count);
        Assert.IsTrue(spaceport.Jobs.All(job => job is OrbitalTrader));
    }

    [TestMethod]
    public void Region_DefaultsToGroundLocation()
    {
        var region = new Region { Name = "Surface" };

        Assert.AreEqual(RegionLocation.Ground, region.Location);
    }

    [TestMethod]
    public void Region_CanBeLocatedInSpace()
    {
        var region = new Region
        {
            Name = "Orbital",
            Location = RegionLocation.Space
        };

        Assert.AreEqual(RegionLocation.Space, region.Location);
    }

    [TestMethod]
    public void SimulateDay_CreatesPopWhenSettlementGrowthReachesOneHundred()
    {
        var settlement = new SurfaceSettlement { Name = "Growing Colony" };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Pops.Add(new Pop());

        var planet = new Planet { Name = "Growth World" };
        planet.Regions.Add(new Region
        {
            Name = "Colony Region",
            Settlement = settlement
        });
        var star = new Star { Name = "Growth Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        for (var day = 0; day < 555; day++)
        {
            world.SimulateDay();
        }

        Assert.AreEqual(555 * Pop.IdealGrowthPerDay * 0.9, settlement.Growth, 0.000001);
        Assert.AreEqual(1, settlement.Pops.Count);

        world.SimulateDay();

        Assert.AreEqual(556 * Pop.IdealGrowthPerDay * 0.9 - 100, settlement.Growth, 0.000001);
        Assert.AreEqual(2, settlement.Pops.Count);
    }

    [TestMethod]
    public void SimulateDay_WithInsufficientFoodAndWater_KeepsStockpilesNonnegativeAndReducesGrowth()
    {
        var settlement = new SurfaceSettlement { Name = "Shortage Colony" };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Pops.Add(new Pop());
        var faction = new Faction { Name = "Shortage Alliance" };
        faction.AddSettlement(settlement);

        var planet = new Planet { Name = "Shortage World" };
        planet.Regions.Add(new Region { Name = "Shortage Region", Settlement = settlement });
        var star = new Star { Name = "Shortage Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        for (var day = 0; day < 10; day++)
        {
            world.SimulateDay();
        }

        settlement.FoodStockpile = 0.1;
        settlement.WaterStockpile = 0.02;
        world.SimulateDay();

        Assert.AreEqual(0, settlement.FoodStockpile, 0.000001);
        Assert.AreEqual(0, settlement.WaterStockpile, 0.000001);
        var growthBeforeShortage = 10 * Pop.IdealGrowthPerDay * 0.9;
        var foodShortfall = Pop.FoodConsumptionCubicMetersPerDay - 0.1;
        var waterShortfall = Pop.WaterConsumptionCubicMetersPerDay * (1 - faction.RecyclingTechnology) - 0.02;
        Assert.AreEqual(growthBeforeShortage - foodShortfall - waterShortfall, settlement.Growth, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_ConsumesConsumerGoodsForUnemployedPopsAndClampsAtZero()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Consumer Goods Shortage Colony",
            ConsumerGoodsStockpile = 0.1
        };
        settlement.Pops.Add(new Pop());
        settlement.Pops.Add(new Pop());

        var planet = new Planet { Name = "Consumer Goods World" };
        planet.Regions.Add(new Region { Name = "Consumer Goods Region", Settlement = settlement });
        var star = new Star { Name = "Consumer Goods Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(0, settlement.ConsumerGoodsStockpile, 0.000001);
        Assert.AreEqual(-0.1, settlement.NetDailyProduction[TradeResource.ConsumerGoods], 0.000001);
        Assert.AreEqual(0.025, settlement.Pops[0].Happiness, 0.000001);
        Assert.AreEqual(0.025, settlement.Pops[1].Happiness, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_HappinessAveragesAmenitiesAndConsumerGoodsSupply()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Partially Supplied Colony",
            ConsumerGoodsStockpile = 0.05
        };
        settlement.Pops.Add(new Pop { Job = new AmenityTestJob() });

        var planet = new Planet { Name = "Amenity World" };
        planet.Regions.Add(new Region { Name = "Amenity Region", Settlement = settlement });
        var star = new Star { Name = "Amenity Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(0, settlement.ConsumerGoodsStockpile, 0.000001);
        Assert.AreEqual(0.075, settlement.Pops[0].Happiness, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WhenGrowthReachesNegativeOneHundred_RemovesPopAndResetsGrowth()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Declining Colony",
            FoodStockpile = 0,
            WaterStockpile = 0
        };
        var pop = new Pop { Job = new Researcher() };
        settlement.Pops.Add(pop);

        var planet = new Planet { Name = "Declining World" };
        planet.Regions.Add(new Region { Name = "Declining Region", Settlement = settlement });
        var star = new Star { Name = "Declining Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        for (var day = 0; day < 201; day++)
        {
            world.SimulateDay();
        }

        Assert.AreEqual(0, settlement.Pops.Count);
        Assert.AreEqual(0, settlement.Growth, 0.000001);
        Assert.IsNull(pop.Job);
    }

    [TestMethod]
    public void SimulateDay_WithoutStars_IncrementsDay()
    {
        var world = new World();

        world.SimulateDay();

        Assert.AreEqual(1, world.Day);
    }

    [TestMethod]
    public void SimulateDay_WithFarmer_UpdatesStockpilesAndNetProduction()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Farm",
            FoodStockpile = 100,
            WaterStockpile = 100
        };
        settlement.Infrastructure.Add(new HydroponicsDistrict());
        var faction = new Faction { Name = "Agrarian Alliance" };
        faction.AddSettlement(settlement);

        var pop = new Pop
        {
            Job = new Farmer()
        };
        settlement.Pops.Add(pop);

        var planet = new Planet { Name = "Agriculture" };
        planet.Regions.Add(new Region
        {
            Name = "Fields",
            Settlement = settlement,
            IceAbundance = 1,
            MineralsAbundance = 1
        });

        var star = new Star { Name = "Local" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(100.8, settlement.FoodStockpile, 0.000001);
        Assert.AreEqual(99.205, settlement.WaterStockpile, 0.000001);
        Assert.AreEqual(0.8, settlement.NetDailyProduction[TradeResource.Food], 0.000001);
        Assert.AreEqual(-0.795, settlement.NetDailyProduction[TradeResource.Water], 0.000001);
    }

    [TestMethod]
    public void TryConstruct_FactoryDistrict_DeductsCostAndStartsInactive()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Industrial",
            MineralsStockpile = 1000,
            AlloyStockpile = 1000
        };

        var constructed = settlement.TryConstruct(new FactoryDistrict());

        Assert.IsTrue(constructed);
        Assert.AreEqual(200, settlement.MineralsStockpile);
        Assert.AreEqual(800, settlement.AlloyStockpile);
        Assert.AreEqual(1, settlement.Infrastructure.Count);
        Assert.IsTrue(settlement.Infrastructure[0].IsUnderConstruction);
        Assert.AreEqual(0, settlement.Infrastructure[0].Housing);
        Assert.AreEqual(0, settlement.Infrastructure[0].Jobs.Count);
        Assert.AreEqual(1100, settlement.Infrastructure[0].ConstructionDaysRemaining);
    }

    [TestMethod]
    public void SimulateDay_CompletesFactoryDistrictAfterConstructionDays()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Industrial",
            MineralsStockpile = 1000,
            AlloyStockpile = 1000
        };
        Assert.IsTrue(settlement.TryConstruct(new FactoryDistrict()));

        var planet = new Planet { Name = "Industry" };
        planet.Regions.Add(new Region
        {
            Name = "District",
            Settlement = settlement
        });
        var star = new Star { Name = "Sun" };
        star.Planets.Add(planet);
        var world = new World { };
        world.Stars.Add(star);

        for (var day = 0; day < 1100; day++)
        {
            world.SimulateDay();
        }

        Assert.IsFalse(settlement.Infrastructure[0].IsUnderConstruction);
        Assert.IsInstanceOfType<FactoryDistrict>(settlement.Infrastructure[0]);
        Assert.AreEqual(10, settlement.Infrastructure[0].Jobs.Count);
        var constructionEvent = Assert.IsInstanceOfType<InfrastructureConstructionCompletedEvent>(
            world.HistoryLogger.Events.Single());
        Assert.AreEqual(1100, constructionEvent.Day);
        Assert.AreEqual("Industrial", constructionEvent.SettlementName);
        Assert.IsNull(constructionEvent.FactionName);
        Assert.AreEqual(nameof(FactoryDistrict), constructionEvent.InfrastructureType);
    }

    [TestMethod]
    public void TryConstruct_WithoutEnoughResources_DoesNotStartConstruction()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Poor",
            MineralsStockpile = 799,
            AlloyStockpile = 200
        };

        var constructed = settlement.TryConstruct(new FactoryDistrict());

        Assert.IsFalse(constructed);
        Assert.AreEqual(799, settlement.MineralsStockpile);
        Assert.AreEqual(200, settlement.AlloyStockpile);
        Assert.AreEqual(0, settlement.Infrastructure.Count);
    }

    [TestMethod]
    public void SimulateDay_WithTrader_TransfersSurplusToNeedySettlement()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = CreateTradingSettlement("Source", 1005.2);
        var destination = CreateTradingSettlement("Destination", 995);
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        var trader = new Trader();
        var sourcePop = new Pop { Job = trader };
        source.Pops.Add(sourcePop);

        var sourceRegion = new Region
        {
            Name = "Source Region",
            Settlement = source
        };
        var destinationRegion = new Region
        {
            Name = "Destination Region",
            Settlement = destination
        };
        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(sourceRegion);
        planet.Regions.Add(destinationRegion);

        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1000, source.FoodStockpile, 0.000001);
        Assert.AreEqual(1000, destination.FoodStockpile, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithTrader_EqualizesStockpilePercentAcrossDifferentStorageLimits()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement
        {
            Name = "Higher Capacity Source",
            ConsumerGoodsStockpile = 2000
        };
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Pops.Add(new Pop { Job = new Trader() });
        var destination = new SurfaceSettlement
        {
            Name = "Lower Capacity Destination",
            ConsumerGoodsStockpile = 950
        };
        destination.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region { Name = "Source Region", Settlement = source });
        planet.Regions.Add(new Region { Name = "Destination Region", Settlement = destination });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        var initialPercentageDifference = Math.Abs(
            source.ConsumerGoodsStockpile / source.StockpileLimit
            - destination.ConsumerGoodsStockpile / destination.StockpileLimit);

        world.SimulateDay();

        var sourceStockpilePercent = source.ConsumerGoodsStockpile / source.StockpileLimit;
        var destinationStockpilePercent = destination.ConsumerGoodsStockpile / destination.StockpileLimit;
        Assert.IsTrue(Math.Abs(sourceStockpilePercent - destinationStockpilePercent) < initialPercentageDifference);
    }

    [TestMethod]
    public void SimulateDay_WithTrader_TransfersGrowthToLessCrowdedSettlement()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement { Name = "Crowded Source" };
        var destination = new SurfaceSettlement { Name = "Less Crowded Destination" };
        source.Infrastructure.Add(new GovernmentDistrict());
        destination.Infrastructure.Add(new GovernmentDistrict());
        source.Pops.Add(new Pop { Job = new Trader() });
        source.Pops.Add(new Pop());
        destination.Pops.Add(new Pop());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region { Name = "Source Region", Settlement = source });
        planet.Regions.Add(new Region { Name = "Destination Region", Settlement = destination });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        var sourceGrowth = 2 * Pop.IdealGrowthPerDay * (1 - 2.0 / 10);
        var destinationGrowth = Pop.IdealGrowthPerDay * (1 - 1.0 / 10);
        Assert.AreEqual(0, source.Growth, 0.000001);
        Assert.AreEqual(sourceGrowth + destinationGrowth, destination.Growth, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithFullyCrowdedSourceAndIdlePop_ConvertsPopToTradeableGrowth()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement { Name = "Crowded Source" };
        var destination = new SurfaceSettlement { Name = "Less Crowded Destination" };
        source.Infrastructure.Add(new GovernmentDistrict());
        destination.Infrastructure.Add(new GovernmentDistrict());
        source.Pops.Add(new Pop { Job = new Trader() });
        for (var i = 1; i < 12; i++)
        {
            source.Pops.Add(new Pop());
        }

        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region { Name = "Source Region", Settlement = source });
        planet.Regions.Add(new Region { Name = "Destination Region", Settlement = destination });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(11, source.Pops.Count);
        Assert.AreEqual(60, source.Growth, 0.000001);
        Assert.AreEqual(40, destination.Growth, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithTrader_DoesNotTransferGrowthToMoreCrowdedSettlement()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement { Name = "Less Crowded Source" };
        var destination = new SurfaceSettlement { Name = "Crowded Destination" };
        source.Infrastructure.Add(new GovernmentDistrict());
        destination.Infrastructure.Add(new GovernmentDistrict());
        source.Pops.Add(new Pop { Job = new Trader() });
        destination.Pops.Add(new Pop());
        destination.Pops.Add(new Pop());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region { Name = "Source Region", Settlement = source });
        planet.Regions.Add(new Region { Name = "Destination Region", Settlement = destination });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        var sourceGrowth = Pop.IdealGrowthPerDay * (1 - 1.0 / 10);
        var destinationGrowth = 2 * Pop.IdealGrowthPerDay * (1 - 2.0 / 10);
        Assert.AreEqual(sourceGrowth, source.Growth, 0.000001);
        Assert.AreEqual(destinationGrowth, destination.Growth, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithTrader_DoesNotTransferToSpaceRegion()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = CreateTradingSettlement("Source", 1005.2);
        var destination = new OrbitalOutpost
        {
            Name = "Orbital Destination",
            FoodStockpile = 995
        };
        destination.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        source.Pops.Add(new Pop { Job = new Trader() });

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region
        {
            Name = "Source Region",
            Settlement = source
        });
        planet.Regions.Add(new Region
        {
            Name = "Orbital Region",
            Location = RegionLocation.Space,
            Settlement = destination
        });

        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1005, source.FoodStockpile, 0.000001);
        Assert.AreEqual(995, destination.FoodStockpile, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithOrbitalTrader_TransfersBetweenSurfaceAndSpaceRegionsOnSameBody()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = CreateTradingSettlement("Surface Source", 1005.2);
        var destination = new OrbitalOutpost
        {
            Name = "Orbital Destination",
            FoodStockpile = 995
        };
        destination.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);
        source.Pops.Add(new Pop { Job = new OrbitalTrader() });

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region { Name = "Surface Region", Settlement = source });
        planet.Regions.Add(new Region
        {
            Name = "Orbital Region",
            Location = RegionLocation.Space,
            Settlement = destination
        });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1000, source.FoodStockpile, 0.000001);
        Assert.AreEqual(1000, destination.FoodStockpile, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithOrbitalTrader_DoesNotTransferToGroundRegion()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new OrbitalOutpost
        {
            Name = "Orbital Source",
            FoodStockpile = 1005.2
        };
        source.Infrastructure.Add(new HighCapacityStorage());
        var destination = CreateTradingSettlement("Surface Destination", 995);
        faction.AddSettlement(source);
        faction.AddSettlement(destination);
        source.Pops.Add(new Pop { Job = new OrbitalTrader() });

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region
        {
            Name = "Orbital Region",
            Location = RegionLocation.Space,
            Settlement = source
        });
        planet.Regions.Add(new Region { Name = "Surface Region", Settlement = destination });
        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1005, source.FoodStockpile, 0.000001);
        Assert.AreEqual(995, destination.FoodStockpile, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_TradesWaterFromProducingSurfaceSettlementThroughSpaceportToOrbitalSettlement()
    {
        var faction = new Faction { Name = "Water Alliance", RecyclingTechnology = 1 };
        var producer = new SurfaceSettlement
        {
            Name = "Water Producer",
            WaterStockpile = 1000
        };
        var extraction = new ExtractionDistrict();
        producer.Infrastructure.Add(extraction);
        producer.Infrastructure.Add(new TradeDistrict());
        foreach (var job in extraction.Jobs)
        {
            producer.Pops.Add(new Pop { Job = job });
        }
        producer.Pops.Add(new Pop { Job = new Trader() });
        faction.AddSettlement(producer);

        var relay = new SurfaceSettlement
        {
            Name = "Orbital Relay",
            WaterStockpile = 0,
            FoodStockpile = 2800,
            ConsumerGoodsStockpile = 2800,
            MineralsStockpile = 2800,
            AlloyStockpile = 2800
        };
        relay.Infrastructure.Add(new HighCapacityStorage());
        relay.Infrastructure.Add(new Spaceport());
        relay.Pops.Add(new Pop { Job = new OrbitalTrader() });
        faction.AddSettlement(relay);

        var orbital = new OrbitalOutpost
        {
            Name = "Water Outpost",
            WaterStockpile = 0,
            FoodStockpile = 2400,
            ConsumerGoodsStockpile = 2400,
            MineralsStockpile = 2400,
            AlloyStockpile = 2400
        };
        orbital.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(orbital);

        var planet = new Planet { Name = "Water System" };
        planet.Regions.Add(new Region
        {
            Name = "Producer Region",
            IceAbundance = 1,
            Settlement = producer
        });
        planet.Regions.Add(new Region { Name = "Relay Region", Settlement = relay });
        planet.Regions.Add(new Region
        {
            Name = "Orbital Region",
            Location = RegionLocation.Space,
            Settlement = orbital
        });
        var star = new Star { Name = "Water Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        for (var day = 0; day < 5; day++)
        {
            world.SimulateDay();
        }

        Assert.AreEqual(100, producer.NetDailyProduction[TradeResource.Water], 0.000001);
        Assert.AreEqual(0, relay.NetDailyProduction[TradeResource.Water], 0.000001);
        Assert.IsTrue(relay.WaterStockpile > 0);
        Assert.AreEqual(0, orbital.NetDailyProduction[TradeResource.Water], 0.000001);
        Assert.IsTrue(orbital.WaterStockpile > 0);
    }

    [TestMethod]
    public void SimulateDay_WithSpaceTrader_TransfersToSpaceRegion()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = CreateTradingSettlement("Source", 1005.2);
        var destination = new OrbitalOutpost
        {
            Name = "Orbital Destination",
            FoodStockpile = 995
        };
        destination.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(source);
        faction.AddSettlement(destination);

        source.Pops.Add(new Pop { Job = new SpaceTrader() });

        var planet = new Planet { Name = "Trade World" };
        planet.Regions.Add(new Region
        {
            Name = "Source Region",
            Settlement = source
        });
        planet.Regions.Add(new Region
        {
            Name = "Orbital Region",
            Location = RegionLocation.Space,
            Settlement = destination
        });

        var star = new Star { Name = "Trade Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1000, source.FoodStockpile, 0.000001);
        Assert.AreEqual(1000, destination.FoodStockpile, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithCrowdedFactionAndReachableSpaceRegion_FoundsOrbitalOutpost()
    {
        var faction = new Faction
        {
            Name = "Expansion Alliance",
            PhysicsTechPoints = 1,
            EngineeringTechPoints = 1
        };
        var source = new SurfaceSettlement { Name = "Crowded Colony" };
        source.Infrastructure.Add(new GovernmentDistrict());
        for (var i = 0; i < 11; i++)
        {
            source.Pops.Add(new Pop());
        }

        source.Pops[0].Job = new OrbitalTrader();
        faction.AddSettlement(source);
        var planet = new Planet { Name = "Expansion World" };
        var occupiedGroundRegion = new Region
        {
            Name = "Available Surface",
            Size = 1
        };
        var orbitalRegion = new Region
        {
            Name = "Available Orbit",
            Location = RegionLocation.Space
        };
        planet.Regions.Add(new Region { Name = "Crowded Region", Size = 1, Settlement = source });
        planet.Regions.Add(occupiedGroundRegion);
        planet.Regions.Add(orbitalRegion);
        var star = new Star { Name = "Expansion Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        world.Factions.Add(faction);

        world.SimulateDay();

        var outpost = Assert.IsInstanceOfType<OrbitalOutpost>(orbitalRegion.Settlement);
        Assert.AreSame(faction, outpost.Faction);
        Assert.AreEqual("Available Orbit Outpost", outpost.Name);
        Assert.AreEqual(0, outpost.FoodStockpile);
        Assert.AreEqual(0, outpost.ConsumerGoodsStockpile);
        Assert.AreEqual(0, outpost.WaterStockpile);
        Assert.AreEqual(0, outpost.MineralsStockpile);
        Assert.AreEqual(0, outpost.AlloyStockpile);
        var foundedEvent = Assert.IsInstanceOfType<SettlementFoundedEvent>(world.HistoryLogger.Events.Single());
        Assert.AreEqual(1, foundedEvent.Day);
        Assert.AreEqual("Expansion Alliance", foundedEvent.FactionName);
        Assert.AreEqual("Available Orbit", foundedEvent.RegionName);
    }

    [TestMethod]
    public void SimulateDay_DoesNotFoundOrbitalOutpostWithoutRequiredTechnology()
    {
        var faction = new Faction { Name = "Unready Alliance", PhysicsTechPoints = 1 };
        var source = new SurfaceSettlement { Name = "Crowded Colony" };
        source.Infrastructure.Add(new GovernmentDistrict());
        for (var i = 0; i < 11; i++)
        {
            source.Pops.Add(new Pop());
        }

        source.Pops[0].Job = new OrbitalTrader();
        faction.AddSettlement(source);
        var planet = new Planet { Name = "Expansion World" };
        var orbitalRegion = new Region { Name = "Available Orbit", Location = RegionLocation.Space };
        planet.Regions.Add(new Region { Name = "Crowded Region", Size = 1, Settlement = source });
        planet.Regions.Add(orbitalRegion);
        var star = new Star { Name = "Expansion Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        world.Factions.Add(faction);

        world.SimulateDay();

        Assert.IsNull(orbitalRegion.Settlement);
        Assert.AreEqual(0, world.HistoryLogger.Events.Count);
    }

    [TestMethod]
    public void SimulateDay_DoesNotFoundOrbitalOutpostWithoutReachableTrader()
    {
        var faction = new Faction
        {
            Name = "Unconnected Alliance",
            PhysicsTechPoints = 1,
            EngineeringTechPoints = 1
        };
        var source = new SurfaceSettlement { Name = "Crowded Colony" };
        source.Infrastructure.Add(new GovernmentDistrict());
        for (var i = 0; i < 11; i++)
        {
            source.Pops.Add(new Pop());
        }

        source.Pops[0].Job = new Trader();
        faction.AddSettlement(source);
        var planet = new Planet { Name = "Expansion World" };
        var orbitalRegion = new Region { Name = "Available Orbit", Location = RegionLocation.Space };
        planet.Regions.Add(new Region { Name = "Crowded Region", Size = 1, Settlement = source });
        planet.Regions.Add(orbitalRegion);
        var star = new Star { Name = "Expansion Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        world.Factions.Add(faction);

        world.SimulateDay();

        Assert.IsNull(orbitalRegion.Settlement);
        Assert.AreEqual(0, world.HistoryLogger.Events.Count);
    }

    [TestMethod]
    public void GovernmentDistrictType_OnlyBuildsWhenGuardJobsAreInsufficientForPopulation()
    {
        var settlement = new SurfaceSettlement { Name = "Guard Coverage Colony" };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        for (var i = 0; i < 10; i++)
        {
            settlement.Pops.Add(new Pop());
        }

        var governmentDistrictType = new GovernmentDistrictType();
        Assert.IsFalse(governmentDistrictType.ShouldBeBuilt(settlement));

        for (var i = 0; i < 91; i++)
        {
            settlement.Pops.Add(new Pop());
        }

        Assert.IsTrue(governmentDistrictType.ShouldBeBuilt(settlement));

        settlement.Infrastructure.Add(
            new InfrastructureUnderConstruction(new GovernmentDistrict()));

        Assert.IsFalse(governmentDistrictType.ShouldBeBuilt(settlement));
    }

    [TestMethod]
    public void SimulateDay_WithInfrastructureUnderConstruction_DoesNotStartAnotherProject()
    {
        var settlement = new SurfaceSettlement { Name = "Building Colony" };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Infrastructure.Add(new InfrastructureUnderConstruction(new HydroponicsDistrict()));
        for (var i = 0; i < 10; i++)
        {
            settlement.Pops.Add(new Pop());
        }

        var planet = new Planet { Name = "Building World" };
        planet.Regions.Add(new Region { Name = "Building Region", Size = 5, Settlement = settlement });
        var star = new Star { Name = "Building Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(2, settlement.Infrastructure.Count);
        Assert.IsTrue(settlement.Infrastructure.Any(infrastructure => infrastructure.IsUnderConstruction));
    }

    [TestMethod]
    public void SimulateDay_WithHighCrowdingAndNoResourceShortfalls_StartsTechnologyDistrictConstruction()
    {
        var settlement = new SurfaceSettlement { Name = "Crowded Colony", MineralsStockpile = 1000, AlloyStockpile = 500 };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Infrastructure.Add(new HydroponicsDistrict());
        settlement.Infrastructure.Add(new FactoryDistrict());
        settlement.Infrastructure.Add(new FoundryDistrict());
        foreach (var job in settlement.Infrastructure.SelectMany(infrastructure => infrastructure.Jobs))
        {
            settlement.Pops.Add(new Pop { Job = job });
        }

        var planet = new Planet { Name = "Crowded World" };
        planet.Regions.Add(new Region
        {
            Name = "Crowded Region",
            Size = 5,
            Settlement = settlement
        });
        var star = new Star { Name = "Crowded Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(5, settlement.Infrastructure.Count);
        Assert.IsInstanceOfType<InfrastructureUnderConstruction>(settlement.Infrastructure[4]);
        Assert.IsInstanceOfType<TechnologyDistrict>(
            ((InfrastructureUnderConstruction)settlement.Infrastructure[4]).Infrastructure);
    }

    [TestMethod]
    public void SimulateDay_WithEmptySettlement_DoesNotBuildGovernmentDistrict()
    {
        var settlement = new SurfaceSettlement { Name = "Empty Colony" };
        var region = new Region { Name = "Empty Region", Size = 1, Settlement = settlement };
        var planet = new Planet { Name = "Empty World" };
        planet.Regions.Add(region);
        var star = new Star { Name = "Empty Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(0, settlement.Pops.Count);
        Assert.AreEqual(1, settlement.Infrastructure.Count);
        var construction = Assert.IsInstanceOfType<InfrastructureUnderConstruction>(settlement.Infrastructure[0]);
        Assert.IsInstanceOfType<HydroponicsDistrict>(construction.Infrastructure);
    }

    [TestMethod]
    public void SimulateDay_WithFoodShortfallAndCrowdingBelowThreshold_DoesNotBuildHydroponics()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Food Shortage Colony",
            FoodStockpile = 0
        };
        settlement.Infrastructure.Add(new GovernmentDistrict());
        settlement.Pops.Add(new Pop());
        settlement.MineralsStockpile = 1000;
        settlement.AlloyStockpile = 1000;
        var faction = new Faction { Name = "Food Shortage Alliance" };
        faction.AddSettlement(settlement);

        var planet = new Planet { Name = "Food Shortage World" };
        planet.Regions.Add(new Region { Name = "Food Shortage Region", Size = 2, Settlement = settlement });
        var star = new Star { Name = "Food Shortage Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1, settlement.Infrastructure.Count);
        Assert.AreEqual(0, world.HistoryLogger.Events.Count);
    }

    [TestMethod]
    public void SimulateDay_WithTradeNeedAndCrowdingBelowThreshold_DoesNotBuildTradeDistrict()
    {
        var faction = new Faction { Name = "Trading Alliance", RecyclingTechnology = 1 };
        var source = new SurfaceSettlement { Name = "Surplus Colony" };
        var hydroponics = new HydroponicsDistrict();
        source.Infrastructure.Add(hydroponics);
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Infrastructure.Add(new GovernmentDistrict());
        source.Infrastructure.Add(new GovernmentDistrict());
        for (var i = 0; i < hydroponics.Jobs.Count; i++)
        {
            source.Pops.Add(new Pop { Job = hydroponics.Jobs[i] });
        }

        source.Pops.Add(new Pop { Job = new Artisan() });
        source.Pops.Add(new Pop { Job = new Artisan() });
        source.Pops.Add(new Pop());
        faction.AddSettlement(source);
        var destination = CreateTradingSettlement("Needy Colony", 900);
        destination.Infrastructure.Add(new HighCapacityStorage());
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trading World" };
        planet.Regions.Add(new Region { Name = "Surplus Region", Size = 5, Settlement = source });
        planet.Regions.Add(new Region { Name = "Needy Region", Size = 1, Settlement = destination });
        var star = new Star { Name = "Trading Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(4, source.Infrastructure.Count);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void SimulateDay_WithConsumerGoodsDeficit_BuildsFactoryOnlyWhenSupplyIsUnreachable(bool canImport)
    {
        var faction = new Faction { Name = "Import Alliance", RecyclingTechnology = 1 };
        var source = new SurfaceSettlement
        {
            Name = "Consumer Goods Supplier",
            ConsumerGoodsStockpile = 1010
        };
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Pops.Add(new Pop { Job = new Trader() });
        if (canImport)
        {
            faction.AddSettlement(source);
        }

        var destination = new SurfaceSettlement
        {
            Name = "Consumer Goods Importer",
            ConsumerGoodsStockpile = 995
        };
        destination.Infrastructure.Add(new HighCapacityStorage());
        destination.Infrastructure.Add(new Spaceport());
        var hydroponics = new HydroponicsDistrict();
        destination.Infrastructure.Add(hydroponics);
        destination.Pops.Add(new Pop { Job = hydroponics.Jobs[0] });
        destination.Pops.Add(new Pop { Job = hydroponics.Jobs[1] });
        destination.Pops.Add(new Pop { Job = new Shopkeeper() });
        for (var i = 0; i < 15; i++)
        {
            destination.Pops.Add(new Pop());
        }
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Import World" };
        planet.Regions.Add(new Region { Name = "Supplier Region", Size = 3, Settlement = source });
        planet.Regions.Add(new Region { Name = "Importer Region", Size = 4, Settlement = destination });
        var star = new Star { Name = "Import Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.IsTrue(destination.Crowding >= 0.9);
        Assert.IsTrue(destination.NetDailyProduction[TradeResource.ConsumerGoods] < 0);
        Assert.AreEqual(canImport, destination.ConsumerGoodsStockpile > 1000);
        Assert.AreEqual(!canImport, destination.Infrastructure.Any(infrastructure =>
            infrastructure is FactoryDistrict
            || infrastructure is InfrastructureUnderConstruction
            {
                Infrastructure: FactoryDistrict
            }));
    }

    [TestMethod]
    public void SimulateDay_DecaysFactionTechnologyPoints()
    {
        var faction = new Faction
        {
            Name = "Decay Alliance",
            PhysicsTechPoints = 100,
            LifeTechPoints = 200,
            EngineeringTechPoints = 300
        };
        var world = new World();
        world.Factions.Add(faction);

        world.SimulateDay();

        Assert.AreEqual(99.9, faction.PhysicsTechPoints, 0.000001);
        Assert.AreEqual(199.8, faction.LifeTechPoints, 0.000001);
        Assert.AreEqual(299.7, faction.EngineeringTechPoints, 0.000001);
    }

    [TestMethod]
    public void SimulateDay_WithResearcher_AppliesSettlementTechnologyBonuses()
    {
        var settlement = new SurfaceSettlement { Name = "Research Station" };
        settlement.Infrastructure.Add(new TechnologyBonusInfrastructure
        {
            PhysicsTechBonus = 1,
            LifeTechBonus = 2,
            EngineeringTechBonus = 3
        });
        settlement.Pops.Add(new Pop { Job = new Researcher() });
        var faction = new Faction { Name = "Research Alliance" };
        faction.AddSettlement(settlement);

        var planet = new Planet { Name = "Research World" };
        planet.Regions.Add(new Region { Name = "Research Region", Settlement = settlement });
        var star = new Star { Name = "Research Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        world.Factions.Add(faction);

        world.SimulateDay();

        Assert.AreEqual(0.0001998, faction.PhysicsTechPoints, 0.000000001);
        Assert.AreEqual(0.0002997, faction.LifeTechPoints, 0.000000001);
        Assert.AreEqual(0.0003996, faction.EngineeringTechPoints, 0.000000001);
    }

    private static World CreateJobTestWorld(Settlement settlement)
    {
        var planet = new Planet { Name = "Job World" };
        planet.Regions.Add(new Region { Name = "Job Region", Settlement = settlement });
        var star = new Star { Name = "Job Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);
        return world;
    }

    private static Settlement CreateTradingSettlement(string name, double foodStockpile)
    {
        var settlement = new SurfaceSettlement
        {
            Name = name,
            FoodStockpile = foodStockpile
        };
        settlement.Infrastructure.Add(new HighCapacityStorage());
        return settlement;
    }

    private sealed class AmenityTestJob : IPopJob
    {
        public string Name => "Amenity Test Job";
        public int Priority => 0;
        public Pop? AssignedPop { get; set; }
        public double FoodConsumption => 0;
        public double ConsumerGoodsConsumption => 0;
        public double WaterConsumption => 0;
        public double MineralsConsumption => 0;
        public double AlloyConsumption => 0;
        public double FoodProduction => 0;
        public double ConsumerGoodsProduction => 0;
        public double WaterProduction => 0;
        public double MineralsProduction => 0;
        public double AlloyProduction => 0;
        public double AmenitiesProduction => 10;
        public double SecurityProduction => 0;
    }

    private sealed class JobTestInfrastructure(params IPopJob[] jobs) : ISettlementInfrastructure
    {
        public string Name => "Test Jobs";
        public double Housing => 10;
        public double StockpileLimit => 0;
        public IReadOnlyList<IPopJob> Jobs { get; } = jobs;
        public int ConstructionDays => 2;
        public double MineralConstructionCost => 0;
        public double AlloyConstructionCost => 0;
        public bool IsUnderConstruction => false;
        public int ConstructionDaysRemaining => 0;
    }

    private sealed class TechnologyBonusInfrastructure : ISettlementInfrastructure
    {
        public string Name => "Technology Bonus Test Infrastructure";
        public double Housing => 0;
        public double StockpileLimit => 0;
        public IReadOnlyList<IPopJob> Jobs => [];
        public int ConstructionDays => 0;
        public double MineralConstructionCost => 0;
        public double AlloyConstructionCost => 0;
        public double PhysicsTechBonus { get; init; }
        public double LifeTechBonus { get; init; }
        public double EngineeringTechBonus { get; init; }
        public bool IsUnderConstruction => false;
        public int ConstructionDaysRemaining => 0;
    }

    private sealed class HighCapacityStorage : ISettlementInfrastructure
    {
        public string Name => "High-Capacity Test Storage";
        public double Housing => 0;
        public double StockpileLimit => 5000;
        public IReadOnlyList<IPopJob> Jobs => [];
        public int ConstructionDays => 0;
        public double MineralConstructionCost => 0;
        public double AlloyConstructionCost => 0;
        public bool IsUnderConstruction => false;
        public int ConstructionDaysRemaining => 0;
    }
}
