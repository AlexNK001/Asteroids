public sealed class WeaponConfig
{
    public WeaponConfig(int? maxLaserCharges = null, float? laserRechargeTime = null, float? laserFireDelay = null)
    {
        MaxLaserCharges = maxLaserCharges ?? 3;
        LaserRechargeTime = laserRechargeTime ?? 2f;
        LaserFireDelay = laserFireDelay ?? 0.1f;
    }

    public int MaxLaserCharges { get; }
    public float LaserRechargeTime { get; }
    public float LaserFireDelay { get; }
}
