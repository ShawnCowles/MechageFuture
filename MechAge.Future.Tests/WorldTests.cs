using MechAge.Future.CelestialBodies;
using MechAge.Future.PopJobs;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;

namespace MechAge.Future.Tests;

[TestClass]
public sealed class WorldTests
{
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
    public void Settlement_CrowdingIsPopCountDividedByTotalHousing()
    {
        var settlement = new SurfaceSettlement { Name = "Crowded Colony" };
        settlement.Infrastructure.Add(new ColonyCore());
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
    public void Spaceport_ProvidesOrbitalTraderJobs()
    {
        var spaceport = new Spaceport();

        Assert.AreEqual("Spaceport", spaceport.Name);
        Assert.AreEqual(0, spaceport.Housing);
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
        settlement.Infrastructure.Add(new ColonyCore());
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
        settlement.Infrastructure.Add(new ColonyCore());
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
    public void SimulateDay_WhenGrowthReachesNegativeOneHundred_RemovesPopAndResetsGrowth()
    {
        var settlement = new SurfaceSettlement { Name = "Declining Colony" };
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
    public void SimulateDay_WithTrader_TransfersGrowthToLessCrowdedSettlement()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement { Name = "Crowded Source" };
        var destination = new SurfaceSettlement { Name = "Less Crowded Destination" };
        source.Infrastructure.Add(new ColonyCore());
        destination.Infrastructure.Add(new ColonyCore());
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
    public void SimulateDay_WithTrader_DoesNotTransferGrowthToMoreCrowdedSettlement()
    {
        var faction = new Faction { Name = "Alliance" };
        var source = new SurfaceSettlement { Name = "Less Crowded Source" };
        var destination = new SurfaceSettlement { Name = "Crowded Destination" };
        source.Infrastructure.Add(new ColonyCore());
        destination.Infrastructure.Add(new ColonyCore());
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
    public void SimulateDay_WithHighCrowdingAndIdlePop_StartsUrbanDistrictConstruction()
    {
        var settlement = new SurfaceSettlement { Name = "Crowded Colony", MineralsStockpile = 2000 };
        settlement.Infrastructure.Add(new ColonyCore());
        for (var i = 0; i < 11; i++)
        {
            settlement.Pops.Add(new Pop());
        }

        var planet = new Planet { Name = "Crowded World" };
        planet.Regions.Add(new Region { Name = "Crowded Region", Size = 3, Settlement = settlement });
        var star = new Star { Name = "Crowded Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(2, settlement.Infrastructure.Count);
        Assert.IsInstanceOfType<InfrastructureUnderConstruction>(settlement.Infrastructure[1]);
        Assert.IsInstanceOfType<UrbanDistrict>(
            ((InfrastructureUnderConstruction)settlement.Infrastructure[1]).Infrastructure);
    }

    [TestMethod]
    public void SimulateDay_WithFoodShortfallAndIdlePop_StartsHydroponicsConstruction()
    {
        var settlement = new SurfaceSettlement
        {
            Name = "Food Shortage Colony",
            FoodStockpile = 0
        };
        settlement.Infrastructure.Add(new ColonyCore());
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

        Assert.AreEqual(2, settlement.Infrastructure.Count);
        Assert.IsInstanceOfType<InfrastructureUnderConstruction>(settlement.Infrastructure[1]);
        Assert.IsInstanceOfType<HydroponicsDistrict>(
            ((InfrastructureUnderConstruction)settlement.Infrastructure[1]).Infrastructure);
        var constructionEvent = Assert.IsInstanceOfType<InfrastructureConstructionStartedEvent>(
            world.HistoryLogger.Events.Single());
        Assert.AreEqual(1, constructionEvent.Day);
        Assert.AreEqual("Food Shortage Colony", constructionEvent.SettlementName);
        Assert.AreEqual("Food Shortage Alliance", constructionEvent.FactionName);
        Assert.AreEqual(nameof(HydroponicsDistrict), constructionEvent.InfrastructureType);
    }

    [TestMethod]
    public void SimulateDay_WithUntradedSurplusAndIdlePop_StartsTradeDistrictConstruction()
    {
        var faction = new Faction { Name = "Trading Alliance", RecyclingTechnology = 1 };
        var source = new SurfaceSettlement { Name = "Surplus Colony" };
        var hydroponics = new HydroponicsDistrict();
        source.Infrastructure.Add(hydroponics);
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Infrastructure.Add(new ColonyCore());
        source.Infrastructure.Add(new ColonyCore());
        for (var i = 0; i < hydroponics.Jobs.Count; i++)
        {
            source.Pops.Add(new Pop { Job = hydroponics.Jobs[i] });
        }

        source.Pops.Add(new Pop());
        faction.AddSettlement(source);
        var destination = CreateTradingSettlement("Needy Colony", 900);
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Trading World" };
        planet.Regions.Add(new Region { Name = "Surplus Region", Size = 5, Settlement = source });
        planet.Regions.Add(new Region { Name = "Needy Region", Size = 1, Settlement = destination });
        var star = new Star { Name = "Trading Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(5, source.Infrastructure.Count);
        Assert.IsInstanceOfType<InfrastructureUnderConstruction>(source.Infrastructure[4]);
        Assert.IsInstanceOfType<TradeDistrict>(
            ((InfrastructureUnderConstruction)source.Infrastructure[4]).Infrastructure);
    }

    [TestMethod]
    public void SimulateDay_WhenConsumerGoodsCanBeImported_DoesNotBuildFactory()
    {
        var faction = new Faction { Name = "Import Alliance", RecyclingTechnology = 1 };
        var source = new SurfaceSettlement
        {
            Name = "Consumer Goods Supplier",
            ConsumerGoodsStockpile = 1010
        };
        source.Infrastructure.Add(new HighCapacityStorage());
        source.Pops.Add(new Pop { Job = new Trader() });
        faction.AddSettlement(source);

        var destination = new SurfaceSettlement
        {
            Name = "Consumer Goods Importer",
            ConsumerGoodsStockpile = 995
        };
        var colonyCore = new ColonyCore();
        destination.Infrastructure.Add(colonyCore);
        destination.Pops.Add(new Pop { Job = colonyCore.Jobs[2] });
        destination.Pops.Add(new Pop { Job = colonyCore.Jobs[0] });
        destination.Pops.Add(new Pop());
        faction.AddSettlement(destination);

        var planet = new Planet { Name = "Import World" };
        planet.Regions.Add(new Region { Name = "Supplier Region", Size = 3, Settlement = source });
        planet.Regions.Add(new Region { Name = "Importer Region", Size = 3, Settlement = destination });
        var star = new Star { Name = "Import Star" };
        star.Planets.Add(planet);
        var world = new World();
        world.Stars.Add(star);

        world.SimulateDay();

        Assert.AreEqual(1000, destination.ConsumerGoodsStockpile, 0.000001);
        Assert.AreEqual(1, destination.Infrastructure.Count);
        Assert.IsFalse(destination.Infrastructure.Any(infrastructure =>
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
