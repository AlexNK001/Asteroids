using UniRx;
using UnityEngine;
using Zenject;

public class PositionViewModel : ITickable
{
    [Publisher(Keys.Position)] private readonly ReactiveProperty<string> _position = new();

    private readonly Ship _ship;

    public PositionViewModel(Ship ship)
    {
        _ship = ship;
        UpdatePosition();
    }

    public void Tick()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        Vector3 position = _ship.Position;
        _position.Value = $"{position.x:0.0}, {position.y:0.0}";
    }
}
