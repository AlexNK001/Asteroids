using UniRx;
using Zenject;

public class LaserChargesViewModel : ITickable
{
    [Publisher(Keys.LaserCharges)] private readonly ReactiveProperty<string> _laserCharges = new();

    private readonly WeaponData _weaponData;
    private readonly WeaponConfig _weaponConfig;

    public LaserChargesViewModel(WeaponData weaponData, WeaponConfig weaponConfig)
    {
        _weaponData = weaponData;
        _weaponConfig = weaponConfig;
        UpdateCharges();
    }

    public void Tick()
    {
        UpdateCharges();
    }

    private void UpdateCharges()
    {
        _laserCharges.Value = $"{_weaponData.CurrentLaserCharges}/{_weaponConfig.MaxLaserCharges}";
    }
}
