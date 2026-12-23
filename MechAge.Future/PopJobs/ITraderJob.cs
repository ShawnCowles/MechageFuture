using MechAge.Future;

namespace MechAge.Future.PopJobs;

public interface ITraderJob : IPopJob
{
    double DailyTradeCapacity { get; }
    bool CanTradeBetween(Settlement source, Settlement destination, bool sameBody, bool samePlanet);
}
