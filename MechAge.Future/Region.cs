namespace MechAge.Future;

public sealed class Region
{
    private Settlement? _settlement;

    public required string Name { get; init; }
    public int Size { get; init; }
    public double IceAbundance { get; init; }
    public double MineralsAbundance { get; init; }
    public Settlement? Settlement
    {
        get => _settlement;
        init
        {
            _settlement?.SetRegion(null);
            _settlement = value;
            _settlement?.SetRegion(this);
        }
    }
    public RegionLocation Location { get; init; } = RegionLocation.Ground;
}
