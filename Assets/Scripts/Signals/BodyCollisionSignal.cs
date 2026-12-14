public class BodyCollisionSignal
{
    public BodyCollisionSignal(PhysicBody body1, PhysicBody body2)
    {
        Body1 = body1;
        Body2 = body2;
    }

    public PhysicBody Body1 { get; }
    public PhysicBody Body2 { get; }
}