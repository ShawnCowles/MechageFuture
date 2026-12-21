namespace MechAge.Future.CelestialBodies;

public sealed class Star
{
    public required string Name { get; init; }
    public double? MassKg { get; init; }
    public string? SpectralType { get; init; }
    public List<Planet> Planets { get; } = [];
}
