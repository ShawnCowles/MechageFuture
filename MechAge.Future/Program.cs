var worldSetup = new MechAge.Future.PostImpactWorld();
var world = worldSetup.World;
world.HistoryLogger.DebugPrint = true;

var faction = worldSetup.VanZandt;

// start with 500 pops, no districts, see what happens
// then setup van zant with housing and agriculture districts and see how it grows


var simulationTime = 100;
for (var day = 0; day < simulationTime; day++)
{
    world.SimulateDay();

    if (day % 1 == 0)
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
                $"WorkforcePercent={settlement.WorkforcePercent:P2}");
            Console.WriteLine(
                $"Ind={settlement.IndustryStockpile:F2}, " +
                $"Agri={settlement.AgricultureStockpile:F2}, " +
                $"Com={settlement.CommerceStockpile:F2}, " +
                $"Tech={settlement.TechStockpile:F2}");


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