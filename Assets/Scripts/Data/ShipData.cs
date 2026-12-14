public sealed class ShipData
{
    public ShipData(int currentHealth, bool isInvulnerability)
    {
        CurrentHealth = currentHealth;
        IsInvulnerability = isInvulnerability;
    }

    public int CurrentHealth { get; private set; }
    public bool IsInvulnerability { get; private set; }

    public void SetCurrentHealth(int value)
    {
        CurrentHealth = value;
    }

    public void SetIsInvulnerability(bool value)
    {
        IsInvulnerability = value;
    }
}