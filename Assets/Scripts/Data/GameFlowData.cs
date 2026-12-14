public sealed class GameFlowData
{
    public GameFlowData(bool isPlaying)
    {
        IsPlaying = isPlaying;
    }

    public bool IsPlaying { get; private set; }

    public void SetPlaying(bool value)
    {
        IsPlaying = value;
    }
}