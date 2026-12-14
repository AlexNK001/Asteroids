using UnityEngine;
using Zenject;

public class ShipSpawnPoint : SpawnPoint
{
    [SerializeField] private Ship _ship;
    private SignalBus _signalBus;

    [Inject]
    void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void Start()
    {
        _signalBus.Fire(new CreatedSignal<Ship>(_ship));
    }

    private void OnDestroy()
    {
        _signalBus.Fire(new ReleaseSignal<Ship>(_ship));
    }
}