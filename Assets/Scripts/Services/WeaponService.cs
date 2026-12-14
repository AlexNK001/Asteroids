using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UniRx;
using Zenject;

public sealed class WeaponService : IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly List<Rocket> _rockets = new();
    private readonly Queue<Laser> _lasers = new();
    private readonly Ship _ship;
    private readonly TimeSpan _laserDelay;

    private readonly InputViewModel _inputViewModel;
    private readonly CompositeDisposable _disposables = new();
    private readonly WeaponData _weaponData;
    private readonly GameFlowData _gameFlow;

    public WeaponService(SignalBus signalBus, Ship ship, InputViewModel inputViewModel, WeaponData weaponData, WeaponConfig config, GameFlowData gameFlow)
    {
        _signalBus = signalBus;
        _ship = ship;
        _inputViewModel = inputViewModel;
        _weaponData = weaponData;
        _gameFlow = gameFlow;
        Subscribe();
        _laserDelay = TimeSpan.FromSeconds(config.DelayBeforeLaser);
    }

    public void Dispose()
    {
        Unsubscribe();

        foreach (var rocket in _rockets)
        {
            rocket.Wrapped -= OnHandleWrappedRocket;
        }
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<CreatedSignal<Rocket>>(OnHandleRocket);
        _signalBus.Subscribe<ReleaseSignal<Rocket>>(OnHandleReleaseRocket);
        _signalBus.Subscribe<CreatedSignal<Laser>>(OnHandleLaser);
        _signalBus.Subscribe<ReleaseSignal<Laser>>(OnHandleReleaseLaser);
        _inputViewModel.IsLaserEnabled.Subscribe(SetIsLaserEnabled).AddTo(_disposables);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<CreatedSignal<Rocket>>(OnHandleRocket);
        _signalBus.Unsubscribe<ReleaseSignal<Rocket>>(OnHandleReleaseRocket);
        _signalBus.Unsubscribe<CreatedSignal<Laser>>(OnHandleLaser);
        _signalBus.Unsubscribe<ReleaseSignal<Laser>>(OnHandleReleaseLaser);
        _disposables.Dispose();
    }

    private void SetIsLaserEnabled(bool isLaserEnabled)
    {
        _weaponData.SetIsLaserEnabled(isLaserEnabled);

        if (_weaponData.IsLaserEnabled)
        {
            _ = StartLoopAsync();
        }
        else
        {
            if (_lasers.Count > 0)
            {
                foreach (var laser in _lasers)
                {
                    laser.transform.SetParent(null);
                }
            }
        }
    }

    private void OnHandleLaser(CreatedSignal<Laser> signal)
    {
        var laser = (Laser)signal.Body;
        laser.Wrapped += OnHandleWrappedLaser;
        _lasers.Enqueue(laser);
        laser.transform.SetParent(_ship.transform);
    }

    private void OnHandleReleaseLaser(ReleaseSignal<Laser> signal)
    {
        Laser laser = (Laser)signal.Body;

        if (_lasers.Contains(laser) == false)
        {
            return;
        }

        bool isFind = true;

        while (isFind && _lasers.Count > 0)
        {
            var a = _lasers.Dequeue();
            a.Wrapped -= OnHandleWrappedLaser;
            isFind = ReferenceEquals(a, laser) == false;

            if (isFind)
            {
                _signalBus.Fire(new ReleaseSignal<Laser>(a));
            }
        }
    }

    private void OnHandleWrappedLaser(PhysicBody body)
    {
        Laser laser = (Laser)body;
        _signalBus.Fire(new ReleaseSignal<Laser>(laser));
    }

    private async UniTask StartLoopAsync()
    {
        await Pausable.WaitWhilePaused(_gameFlow);

        while (_weaponData.IsLaserEnabled)
        {
            _signalBus.Fire(new LaserFiredSignal());
            await Pausable.Delay(_laserDelay, _gameFlow);
        }
    }

    private void OnHandleRocket(CreatedSignal<Rocket> signal)
    {
        Rocket rocket = (Rocket)signal.Body;
        _rockets.Add(rocket);
        rocket.Wrapped += OnHandleWrappedRocket;
    }

    private void OnHandleReleaseRocket(ReleaseSignal<Rocket> signal)
    {
        FreedRocket(signal.Body);
    }

    private void OnHandleWrappedRocket(PhysicBody body)
    {
        FreedRocket(body);
        _signalBus.Fire(new ReleaseSignal<Rocket>(body));
    }

    private void FreedRocket(PhysicBody body)
    {
        Rocket rocket = (Rocket)body;
        rocket.Wrapped -= OnHandleWrappedRocket;
        _rockets.Remove(rocket);
    }
}