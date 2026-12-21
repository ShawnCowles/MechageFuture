namespace MechAge.Future.CelestialBodies;

public sealed class Planet : CelestialBody
{
    public List<Moon> Moons { get; } = [];
}
