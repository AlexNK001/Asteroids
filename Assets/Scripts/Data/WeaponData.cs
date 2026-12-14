public sealed class WeaponData
{
    public WeaponData(bool isLaserEnabled)
    {
        IsLaserEnabled = isLaserEnabled;
    }

    public bool IsLaserEnabled { get; private set; }

    public void SetIsLaserEnabled(bool value)
    {
        IsLaserEnabled = value;
    }
}