var worldSetup = new MechAge.Future.PostImpactWorld();
var world = worldSetup.World;
world.HistoryLogger.DebugPrint = true;

var faction = worldSetup.VanZandt;

var simulationTime = 1000000;
for (var day = 0; day < simulationTime; day++)
{
    world.SimulateDay();

    if (day % 1000 == 0)
    {
        Console.WriteLine($"Day {day:N0}/{simulationTime:N0}");

        foreach (var settlement in faction.Settlements)
        {
            Console.WriteLine($"{settlement.Name}: " +
                $"Pops={settlement.Pops.Count}/{settlement.Infrastructure.Sum(infrastructure => infrastructure.Housing)}, " +
                $"Unemployment={settlement.Pops.Count(pop => pop.Job == null)}, " +
                $"Infrastructure={settlement.Infrastructure.Count}/{settlement.Size}, " +
                $"Food={settlement.FoodStockpile:F2} " +
                $"Growth={settlement.Growth:F2} ");
            Console.WriteLine(
                $"{settlement.Name}: Food={settlement.FoodStockpile:F2}, "
                + $"ConsumerGoods={settlement.ConsumerGoodsStockpile:F2}, "
                + $"Water={settlement.WaterStockpile:F2}, "
                + $"Minerals={settlement.MineralsStockpile:F2}, "
                + $"Alloy={settlement.AlloyStockpile:F2}, "
                + $"Pops={settlement.Pops.Count}");
        }
    }

    //Console.WriteLine($"{day}, {northernFederation.EngineeringTechScore:F1}, {empire.EngineeringTechScore:F1}, {maezul.EngineeringTechScore:F1}");
}

//}

//Console.WriteLine("Technology scores:");

//    Console.WriteLine(
//        $"{faction.Name}: Physics={faction.PhysicsTechScore:F2}, "
//        + $"Life={faction.LifeTechScore:F2}, Engineering={faction.EngineeringTechScore:F2}");

Console.WriteLine("Done");
Console.ReadKey();