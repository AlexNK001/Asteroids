using System;
using System.Collections.Generic;
using Zenject;

public sealed class ScoreService : IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly Dictionary<BodyType, int> _rewards;
    private readonly ScoreData _data;

    public ScoreService(SignalBus signalBus, PriceConfig config, ScoreData data)
    {
        _signalBus = signalBus;
        _data = data;
        Subscribe();
        
        _rewards = new Dictionary<BodyType, int>
        {
            { BodyType.SmallAsteroid, config.SmallAsteroid },
            { BodyType.BigAsteroid, config.BigAsteroid },
            { BodyType.Ufo, config.Ufo }
        };
    }

    public void Dispose()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<EnemyDefeatedSignal>(OnAdd);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<EnemyDefeatedSignal>(OnAdd);
    }

    private void OnAdd(EnemyDefeatedSignal defeatedSignal)
    {
        int reward = _rewards[defeatedSignal.Enemy.BodyType];
        int score = reward + _data.Score;
        _data.SetScore(score);
        var signal = new ScoreChangedSignal(score);
        _signalBus.Fire(signal);
    }
}