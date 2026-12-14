public sealed class HealthConfig
{
    public HealthConfig(int maxHealth, float invulnerabilityTime)
    {
        MaxHealth = maxHealth;
        InvulnerabilityTime = invulnerabilityTime;
    }

    public int MaxHealth { get; }
    public float InvulnerabilityTime { get; }
}