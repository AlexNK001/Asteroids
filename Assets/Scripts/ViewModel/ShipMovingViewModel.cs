public class ShipMovingViewModel
{
    public bool IsMoveForward { get; private set; }
    public bool IsMoveBack { get; private set; }
    public bool IsRotationLeft { get; private set; }
    public bool IsRotationRight { get; private set; }

    [Subscriber(Keys.MoveForward)]
    private void SetMoveForward(bool isMoveForward)
    {
        IsMoveForward = isMoveForward;
    }

    [Subscriber(Keys.MoveBack)]
    private void SetMoveBack(bool isMoveBack)
    {
        IsMoveBack = isMoveBack;
    }

    [Subscriber(Keys.MoveLeft)]
    private void SetMoveLeft(bool isMoveLeft)
    {
        IsRotationLeft = isMoveLeft;
    }

    [Subscriber(Keys.MoveRight)]
    private void SetMoveRight(bool isMoveRight)
    {
        IsRotationRight = isMoveRight;
    }
}