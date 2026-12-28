using MechAge.Future.CelestialBodies;
using MechAge.Future.SettlementInfrastructure;
using MechAge.Future.Services;
using MechAge.Future.Settlements;

namespace MechAge.Future;

public sealed class World
{
    public List<Star> Stars { get; } = [];
    public List<Faction> Factions { get; } = [];
    public long Day { get; private set; }
    public HistoryLogger HistoryLogger { get; } = new();

    public void SimulateDay()
    {
        Day++;
        HistoryLogger.CurrentDay = Day;

        foreach (var star in Stars)
        {
            foreach(var planet in star.Planets)
            {
                var allSettlements = planet.Regions
                    .Concat(planet.Moons.SelectMany(moon => moon.Regions))
                    .Select(r => r.Settlement)
                    .Where(s => s is not null)
                    .ToArray();

                SimulateBody(planet, HistoryLogger);

                foreach (var moon in planet.Moons)
                {
                    SimulateBody(moon, HistoryLogger);
                }
            }

            // allocate trade

            // expand
            //foreach (var faction in Factions)
            //{
            //    TryFoundOrbitalOutpost(faction, star, tradeNetwork);
            //}
        }
    }

    private static void SimulateBody(CelestialBody body, HistoryLogger historyLogger)
    {
        var allSettlements = body.Regions
            .Select(region => region.Settlement)
            .Where(settlement => settlement is not null)
            .ToArray();

        foreach(var settlement in allSettlements)
        {
            settlement.HistoryLogger = historyLogger;
            settlement.SimulateDay(allSettlements.Where(s => s != settlement));
        }
    }
}
