using MechAge.Future.Settlements;

namespace MechAge.Future;

public sealed class Faction
{
    private readonly List<Settlement> _settlements = [];

    public required string Name { get; init; }
    public IReadOnlyList<Settlement> Settlements => _settlements;
    public Dictionary<Faction, double> StandingWithFactions { get; } = [];

    public void AddSettlement(Settlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);

        if (ReferenceEquals(settlement.Faction, this))
        {
            return;
        }

        settlement.Faction?.RemoveSettlement(settlement);
        _settlements.Add(settlement);
        settlement.Faction = this;
    }

    public bool RemoveSettlement(Settlement settlement)
    {
        if (!_settlements.Remove(settlement))
        {
            return false;
        }

        settlement.Faction = null;
        return true;
    }
}
