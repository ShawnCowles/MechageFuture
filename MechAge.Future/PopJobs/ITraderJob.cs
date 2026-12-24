using MechAge.Future;

namespace MechAge.Future.PopJobs;

public interface ITraderJob : IPopJob
{
    int Priority { get; }
    double DailyTradeCapacity { get; }
    bool CanTradeBetween(Settlement source, Settlement destination, bool sameBody, bool samePlanet);
    bool CanTradeToRegion(Region destination, bool sameBody, bool samePlanet);
}
