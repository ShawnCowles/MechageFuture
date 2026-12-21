namespace MechAge.Future;

public sealed class Region
{
    public required string Name { get; init; }
    public int Size { get; init; }
    public double IceAbundance { get; init; }
    public double MineralsAbundance { get; init; }
    public Settlement? Settlement { get; init; }
    public RegionLocation Location { get; init; } = RegionLocation.Ground;
}
