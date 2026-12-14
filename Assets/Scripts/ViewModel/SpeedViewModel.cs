using System;
using UniRx;
using UnityEngine;

public class SpeedViewModel : IDisposable
{
    [Publisher(Keys.Speed)] private readonly ReactiveProperty<string> _speed = new();
    [Publisher(Keys.NormalizedSpeed)] private readonly ReactiveProperty<float> _normalizedSpeed = new();

    private readonly SpeedConfig _speedConfig;
    private readonly IDisposable _disposable;

    public SpeedViewModel(SpeedConfig speedConfig, VelocityData velocityData)
    {
        _speedConfig = speedConfig;
        _disposable = velocityData.Speed.Subscribe(OnShowSpeed);
    }

    private void OnShowSpeed(float value)
    {
        string speed = value.ToString("0.0");
        _speed.Value = speed;
        
        float normalizedSpeed = Mathf.InverseLerp(_speedConfig.MinSpeed, _speedConfig.MaxSpeed, value);
        _normalizedSpeed.Value = normalizedSpeed;
    }

    public void Dispose()
    {
        _disposable.Dispose();
    }
}