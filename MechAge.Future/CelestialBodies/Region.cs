using MechAge.Future.Settlements;

namespace MechAge.Future.CelestialBodies;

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
        set
        {
            _settlement?.Region = null;
            _settlement = value;
            _settlement?.Region = this;
        }
    }
    public RegionLocation Location { get; init; } = RegionLocation.Ground;
}
