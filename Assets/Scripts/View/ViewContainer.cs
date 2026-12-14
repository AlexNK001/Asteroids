public class ViewContainer
{
    public ScoreView ScoreView;
    public ShipSpeedView SpeedView;
    public UserInputView UserInputView;
    public UIPauseMenuView UIPauseMenuView;
    public ShipPositionView ShipPositionView;
    public ShipRotationView ShipRotationView;
    public LaserChargesView LaserChargesView;

    public object[] Get()
    {
        return new object[]
        {
            ScoreView,
            SpeedView,
            UserInputView,
            UIPauseMenuView,
            ShipPositionView,
            ShipRotationView,
            LaserChargesView
        };
    }
}