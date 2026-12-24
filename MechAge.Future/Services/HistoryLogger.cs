using System.Collections.ObjectModel;

namespace MechAge.Future.Services;

public abstract record HistoricalEvent(long Day);

public sealed record InfrastructureConstructionStartedEvent(
    long Day,
    string SettlementName,
    string? FactionName,
    string InfrastructureType) : HistoricalEvent(Day);

public sealed record InfrastructureConstructionCompletedEvent(
    long Day,
    string SettlementName,
    string? FactionName,
    string InfrastructureType) : HistoricalEvent(Day);

public sealed record SettlementFoundedEvent(
    long Day,
    string SettlementName,
    string FactionName,
    string RegionName) : HistoricalEvent(Day);

public sealed class HistoryLogger
{
    private readonly List<HistoricalEvent> _events = [];
    private readonly ReadOnlyCollection<HistoricalEvent> _readOnlyEvents;

    public HistoryLogger()
    {
        _readOnlyEvents = _events.AsReadOnly();
    }

    public IReadOnlyList<HistoricalEvent> Events => _readOnlyEvents;
    public bool DebugPrint { get; set; }

    internal long CurrentDay { get; set; }

    internal void RecordSettlementFounded(string settlementName, string factionName, string regionName)
    {
        var foundedEvent = new SettlementFoundedEvent(CurrentDay, settlementName, factionName, regionName);
        _events.Add(foundedEvent);

        if (DebugPrint)
        {
            Console.WriteLine(
                $"Day {foundedEvent.Day}: {foundedEvent.FactionName} founded {foundedEvent.SettlementName} "
                + $"in {foundedEvent.RegionName}.");
        }
    }

    internal void RecordInfrastructureConstructionStarted(
        string settlementName,
        string? factionName,
        Type infrastructureType)
    {
        var constructionEvent = new InfrastructureConstructionStartedEvent(
            CurrentDay,
            settlementName,
            factionName,
            infrastructureType.Name);
        _events.Add(constructionEvent);

        if (DebugPrint)
        {
            Console.WriteLine(
                $"Day {constructionEvent.Day}: {constructionEvent.FactionName ?? "Unaffiliated"} started "
                + $"{constructionEvent.InfrastructureType} construction in {constructionEvent.SettlementName}.");
        }
    }

    internal void RecordInfrastructureConstructionCompleted(
        string settlementName,
        string? factionName,
        Type infrastructureType)
    {
        var constructionEvent = new InfrastructureConstructionCompletedEvent(
            CurrentDay,
            settlementName,
            factionName,
            infrastructureType.Name);
        _events.Add(constructionEvent);

        if (DebugPrint)
        {
            Console.WriteLine(
                $"Day {constructionEvent.Day}: {constructionEvent.FactionName ?? "Unaffiliated"} completed "
                + $"{constructionEvent.InfrastructureType} construction in {constructionEvent.SettlementName}.");
        }
    }
}
