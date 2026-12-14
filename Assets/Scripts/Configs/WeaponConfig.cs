public sealed class WeaponConfig
{
    public WeaponConfig(float delayBeforeLaser)
    {
        DelayBeforeLaser = delayBeforeLaser;
    }
    
    public float DelayBeforeLaser { get; }
}