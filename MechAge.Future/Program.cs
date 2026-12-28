var worldSetup = new MechAge.Future.PostImpactWorld();
var world = worldSetup.World;
world.HistoryLogger.DebugPrint = true;

var faction = worldSetup.VanZandt;

var simulationTime = 100000;
for (var day = 0; day < simulationTime; day++)
{
    world.SimulateDay();

    if (day % 1000 == 0)
    {
        Console.WriteLine($"Day {day:N0}/{simulationTime:N0}");

        foreach (var settlement in faction.Settlements)
        {
            Console.WriteLine($"{settlement.Name}: " +
                $"Pop={settlement.Population:F2}, " +
                $"Housing={settlement.Housing}, " +
                $"Squalor={settlement.Squalor:F2}, " +
                $"Sickness={settlement.Sickness:F2}, " +
                $"Crime={settlement.Crime:F2}, " +
                $"Discontent={settlement.Discontent:F2}, " +
                $"Growth={settlement.Growth:F2}, " +
                $"Workforce={settlement.Workforce:F2}, " +
                $"WorkforcePercent={settlement.WorkforcePercent:P2}, " +
                $"Districts={settlement.Districts.Count}/{settlement.Size}");
            Console.WriteLine(
                $"Ind={settlement.IndustryStockpile:F2} ({settlement.IdealNetProduction[MechAge.Future.EconomicResource.Industry]:F2}), " +
                $"Agri={settlement.AgricultureStockpile:F2} ({settlement.IdealNetProduction[MechAge.Future.EconomicResource.Agriculture]:F2}), " +
                $"Com={settlement.CommerceStockpile:F2} ({settlement.IdealNetProduction[MechAge.Future.EconomicResource.Commerce]:F2}), " +
                $"Tech={settlement.TechStockpile:F2} ({settlement.IdealNetProduction[MechAge.Future.EconomicResource.Tech]:F2})");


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