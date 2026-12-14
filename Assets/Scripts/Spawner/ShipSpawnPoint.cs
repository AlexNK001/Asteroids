using UnityEngine;
using Zenject;

public class ShipSpawnPoint : SpawnPoint
{
    [SerializeField] private Ship _ship;
    private SignalBus _signalBus;
    private bool _isSent;

    [Inject]
    void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void Start()
    {
        if (_isSent)
            return;

        _isSent = true;
        _signalBus.Fire(new CreatedSignal<Ship>(_ship));
    }

    private void OnDestroy()
    {
        _isSent = false;
    }
}
