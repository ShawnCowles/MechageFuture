namespace MechAge.Future;

public sealed class Faction
{
    private readonly List<Settlement> _settlements = [];

    public required string Name { get; init; }
    public double RecyclingTechnology { get; set; } = 0.85;
    public double PhysicsTechPoints { get; set; }
    public double PhysicsTechScore => Math.Sqrt(PhysicsTechPoints);
    public double LifeTechPoints { get; set; }
    public double LifeTechScore => Math.Sqrt(LifeTechPoints);
    public double EngineeringTechPoints { get; set; }
    public double EngineeringTechScore => Math.Sqrt(EngineeringTechPoints);
    public IReadOnlyList<Settlement> Settlements => _settlements;
    public Dictionary<Faction, double> StandingWithFactions { get; } = [];

    public void DecayTechnologyPoints()
    {
        PhysicsTechPoints -= PhysicsTechPoints * 0.001;
        LifeTechPoints -= LifeTechPoints * 0.001;
        EngineeringTechPoints -= EngineeringTechPoints * 0.001;
    }

    public void AddSettlement(Settlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);

        if (ReferenceEquals(settlement.Faction, this))
        {
            return;
        }

        settlement.Faction?.RemoveSettlement(settlement);
        _settlements.Add(settlement);
        settlement.SetFaction(this);
    }

    public bool RemoveSettlement(Settlement settlement)
    {
        if (!_settlements.Remove(settlement))
        {
            return false;
        }

        settlement.SetFaction(null);
        return true;
    }
}
