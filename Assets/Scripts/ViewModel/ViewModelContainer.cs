using Zenject;

public class ViewModelContainer
{
    [Inject] private InputViewModel _inputViewModel;
    [Inject] private ScoreViewModel _scoreViewModel;
    [Inject] private ShipMovingViewModel _shipMovingViewModel;
    [Inject] private SpeedViewModel _speedViewModel;
    [Inject] private PositionViewModel _positionViewModel;
    [Inject] private RotationViewModel _rotationViewModel;
    [Inject] private LaserChargesViewModel _laserChargesViewModel;

    public object[] Get()
    {
        return new object[]
        {
            _inputViewModel,
            _scoreViewModel,
            _shipMovingViewModel,
            _speedViewModel,
            _positionViewModel,
            _rotationViewModel,
            _laserChargesViewModel
        };
    }
}