using System;

public sealed class WeaponData
{
    public WeaponData(bool isLaserEnabled, int currentLaserCharges = 0, float laserRechargeTimer = 0f)
    {
        IsLaserEnabled = isLaserEnabled;
        CurrentLaserCharges = currentLaserCharges;
        LaserRechargeTimer = laserRechargeTimer;
    }

    public bool IsLaserEnabled { get; private set; }
    public int CurrentLaserCharges { get; private set; }
    public float LaserRechargeTimer { get; private set; }

    public void SetIsLaserEnabled(bool value)
    {
        IsLaserEnabled = value;
    }

    public void SetLaserCharges(int value)
    {
        CurrentLaserCharges = Math.Max(0, value);
    }

    public void AddLaserCharge()
    {
        CurrentLaserCharges++;
    }

    public void SetRechargeTimer(float value)
    {
        LaserRechargeTimer = Math.Max(0f, value);
    }

    public void TickRecharge(float deltaTime)
    {
        LaserRechargeTimer += Math.Max(0f, deltaTime);
    }
}
