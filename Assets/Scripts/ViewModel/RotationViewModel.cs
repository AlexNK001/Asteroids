using UniRx;
using UnityEngine;
using Zenject;

public class RotationViewModel : ITickable
{
    [Publisher(Keys.Rotation)] private readonly ReactiveProperty<string> _rotation = new();

    private readonly Ship _ship;

    public RotationViewModel(Ship ship)
    {
        _ship = ship;
        UpdateRotation();
    }

    public void Tick()
    {
        UpdateRotation();
    }

    private void UpdateRotation()
    {
        float angle = _ship.transform.eulerAngles.z;
        _rotation.Value = $"{angle:0}°";
    }
}
