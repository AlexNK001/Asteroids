using System;
using Zenject;

public class PauseService : IDisposable
{
    private readonly SignalBus _signalBus;
    private Data _data;

    public PauseService(SignalBus signalBus, Data data)
    {
        _signalBus = signalBus;
        _data = data;
        Subscribe();
        _data.SetPlaying(true);//переделать
    }

    public void Dispose()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<PauseStateChangedSignal>(OnTogglePauseState);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<PauseStateChangedSignal>(OnTogglePauseState);
    }

    private void OnTogglePauseState()
    {
        bool newIsPlaying = !_data.IsPlaying;
        _data.SetPlaying(newIsPlaying);
        _signalBus.Fire(new PauseStateChanged(newIsPlaying));
    }
}