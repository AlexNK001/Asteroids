public class ViewContainer
{
    public ScoreView ScoreView;
    public ShipSpeedView SpeedView;
    public UserInputView UserInputView;
    public UIPauseMenuView UIPauseMenuView;

    public object[] Get()
    {
        return new object[]
        {
            ScoreView,
            SpeedView,
            UserInputView,
            UIPauseMenuView
        };
    }
}