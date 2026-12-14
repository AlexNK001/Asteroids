using UniRx;

public class InputViewModel
{
    private readonly ReactiveProperty<bool> _isLaserEnabled = new();

    public IReadOnlyReactiveProperty<bool> IsLaserEnabled => _isLaserEnabled;

    [Subscriber(Keys.Laser)]
    private void SetIsLaserEnabled(bool isLaserEnabled)
    {
        _isLaserEnabled.Value = isLaserEnabled;
    }
}