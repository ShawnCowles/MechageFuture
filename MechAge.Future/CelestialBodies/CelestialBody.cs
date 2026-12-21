using MechAge.Future;

namespace MechAge.Future.CelestialBodies;

public abstract class CelestialBody
{
    public required string Name { get; init; }
    public double? MassKg { get; init; }
    public double? MeanRadiusM { get; init; }
    public double? SemiMajorAxisM { get; init; }
    public double? OrbitalPeriodSeconds { get; init; }
    public List<Region> Regions { get; } = [];
}
