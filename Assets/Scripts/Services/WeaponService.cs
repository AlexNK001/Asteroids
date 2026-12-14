using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using Zenject;

public sealed class WeaponService : IDisposable, ITickable
{
    private readonly SignalBus _signalBus;
    private readonly List<Rocket> _rockets = new();
    private readonly Queue<Laser> _lasers = new();
    private readonly Ship _ship;
    private readonly TimeSpan _laserDelay;
    private readonly WeaponConfig _weaponConfig;

    private readonly InputViewModel _inputViewModel;
    private readonly CompositeDisposable _disposables = new();
    private readonly WeaponData _weaponData;
    private readonly GameFlowData _gameFlow;

    private CancellationTokenSource _laserLoopCts;

    public WeaponService(SignalBus signalBus, Ship ship, InputViewModel inputViewModel, WeaponData weaponData, WeaponConfig config, GameFlowData gameFlow)
    {
        _signalBus = signalBus;
        _ship = ship;
        _inputViewModel = inputViewModel;
        _weaponData = weaponData;
        _weaponConfig = config;
        _gameFlow = gameFlow;
        Subscribe();
        _laserDelay = TimeSpan.FromSeconds(config.LaserFireDelay);

        if (_weaponData.CurrentLaserCharges <= 0)
        {
            _weaponData.SetLaserCharges(_weaponConfig.MaxLaserCharges);
        }
        else if (_weaponData.CurrentLaserCharges > _weaponConfig.MaxLaserCharges)
        {
            _weaponData.SetLaserCharges(_weaponConfig.MaxLaserCharges);
        }
    }

    public void Dispose()
    {
        Unsubscribe();
        StopLaserLoop();

        foreach (var rocket in _rockets)
        {
            rocket.Wrapped -= OnHandleWrappedRocket;
        }
    }

    public void Tick()
    {
        if (_gameFlow.IsPlaying == false)
            return;

        int maxCharges = _weaponConfig.MaxLaserCharges;

        if (maxCharges <= 0 || _weaponData.CurrentLaserCharges >= maxCharges)
        {
            _weaponData.SetRechargeTimer(0f);
            return;
        }

        if (_weaponConfig.LaserRechargeTime <= 0f)
        {
            _weaponData.SetLaserCharges(maxCharges);
            _weaponData.SetRechargeTimer(0f);
            return;
        }

        _weaponData.TickRecharge(Time.deltaTime);

        while (_weaponData.LaserRechargeTimer >= _weaponConfig.LaserRechargeTime &&
               _weaponData.CurrentLaserCharges < maxCharges)
        {
            _weaponData.AddLaserCharge();
            _weaponData.SetRechargeTimer(_weaponData.LaserRechargeTimer - _weaponConfig.LaserRechargeTime);
        }

        if (_weaponData.CurrentLaserCharges >= maxCharges)
        {
            _weaponData.SetRechargeTimer(0f);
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
            StopLaserLoop();

            _laserLoopCts = new CancellationTokenSource();
            _ = StartLoopAsync(_laserLoopCts.Token);
        }
        else
        {
            StopLaserLoop();

            if (_lasers.Count > 0)
            {
                var lasers = _lasers.ToArray();
                _lasers.Clear();

                foreach (var laser in lasers)
                {
                    laser.Wrapped -= OnHandleWrappedLaser;
                    _signalBus.Fire(new ReleaseSignal<Laser>(laser));
                    laser.transform.SetParent(null);
                }
            }
        }
    }

    private void StopLaserLoop()
    {
        if (_laserLoopCts == null)
            return;

        _laserLoopCts.Cancel();
        _laserLoopCts.Dispose();
        _laserLoopCts = null;
    }

    private void OnHandleLaser(CreatedSignal<Laser> signal)
    {
        var laser = signal.Body;
        laser.Wrapped += OnHandleWrappedLaser;
        _lasers.Enqueue(laser);
        laser.transform.SetParent(_ship.transform);
    }

    private void OnHandleReleaseLaser(ReleaseSignal<Laser> signal)
    {
        Laser laser = signal.Body;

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

    private async UniTask StartLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Pausable.WaitWhilePaused(_gameFlow, cancellationToken);

            while (_weaponData.IsLaserEnabled && cancellationToken.IsCancellationRequested == false)
            {
                if (_weaponData.CurrentLaserCharges <= 0)
                {
                    await UniTask.WaitUntil(
                        () => _weaponData.CurrentLaserCharges > 0 || _weaponData.IsLaserEnabled == false,
                        PlayerLoopTiming.Update,
                        cancellationToken);
                    continue;
                }

                _weaponData.SetLaserCharges(_weaponData.CurrentLaserCharges - 1);
                _signalBus.Fire(new LaserFiredSignal());
                await Pausable.Delay(_laserDelay, _gameFlow, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void OnHandleRocket(CreatedSignal<Rocket> signal)
    {
        Rocket rocket = signal.Body;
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
        _signalBus.Fire(new ReleaseSignal<Rocket>((Rocket)body));
    }

    private void FreedRocket(PhysicBody body)
    {
        Rocket rocket = (Rocket)body;
        rocket.Wrapped -= OnHandleWrappedRocket;
        _rockets.Remove(rocket);
    }
}