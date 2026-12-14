using System;
using UniRx;
using Zenject;

public class ScoreViewModel : IDisposable
{
    [Publisher(Keys.Score)] private readonly ReactiveProperty<string> _score = new();
    private readonly SignalBus _signalBus;

    public ScoreViewModel(SignalBus signalBus)
    {
        _signalBus = signalBus;
        Subscribe();
    }

    public void Dispose()
    {
        Unsubscribe();
    }
    
    private void Subscribe()
    {
        _signalBus.Subscribe<ScoreChangedSignal>(OnHandleScoreChange);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<ScoreChangedSignal>(OnHandleScoreChange);
    }

    private void OnHandleScoreChange(ScoreChangedSignal signal)
    {
        _score.Value = signal.Score.ToString();
    }
}