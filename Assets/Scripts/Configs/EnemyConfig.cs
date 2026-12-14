public sealed class EnemyConfig
{
    public EnemyConfig(BodyType bodyType, float speed, float radius)
    {
        BodyType = bodyType;
        Speed = speed;
        Radius = radius;
    }

    public BodyType BodyType { get; }
    public float Speed { get; }
    public float Radius { get; }
}
