public sealed class ScoreData
{
    public ScoreData(int score)
    {
        Score = score;
    }

    public int Score { get; private set; }

    public void SetScore(int value)
    {
        Score = value;
    }
}