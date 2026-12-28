namespace MechAge.Future.Settlements;

public sealed class SurfaceSettlement : Settlement
{
    public override int Size => Region?.Size ?? 0;
}
