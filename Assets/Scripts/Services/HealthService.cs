using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class HealthService : IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly ShipData _shipData;
    private readonly HealthConfig _healthConfig;
    private readonly GameFlowData _gameFlow;

    public HealthService(SignalBus signalBus, ShipData shipData, HealthConfig healthConfig, GameFlowData gameFlow)
    {
        _shipData = shipData;
        _healthConfig = healthConfig;
        _gameFlow = gameFlow;
        _signalBus = signalBus;
        Subscribe();
    }

    public void Dispose()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<ShipTakeDamagedSignal>(OnTakeDamage);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<ShipTakeDamagedSignal>(OnTakeDamage);
    }

    private async UniTask GrantInvulnerability()
    {
        _shipData.SetIsInvulnerability(true);
        TimeSpan delay = TimeSpan.FromSeconds(_healthConfig.InvulnerabilityTime);
        await Pausable.Delay(delay, _gameFlow);
        _shipData.SetIsInvulnerability(false);
    }

    private void OnTakeDamage()
    {
        if (_shipData.IsInvulnerability == false)
        {
            int health = _shipData.CurrentHealth;
            health--;
            _shipData.SetCurrentHealth(health);
            GrantInvulnerability().Forget();
        }

        if (_shipData.CurrentHealth <= 0)
        {
            Debug.Log("death"); //
            _signalBus.Fire(new ShipDeadSignal());
        }
    }
}

public interface IService : IInitializable, IDisposable { }

public sealed class FirstService : IService
{
    private readonly SecondService _secondService;
    private readonly ThirdService _thirdService;
    public event Action FirstAction;

    public FirstService(SecondService secondService, ThirdService thirdService)
    {
        _secondService = secondService;
        _thirdService = thirdService;
    }

    public void Initialize()
    {
        _secondService.SecondAction += OnFoo;
        _thirdService.ThirdAction += OnFoo;
    }

    public void Dispose()
    {
        _secondService.SecondAction -= OnFoo;
        _thirdService.ThirdAction -= OnFoo;
    }

    private void OnFoo() { }

    private void OnFirstAction()
    {
        FirstAction?.Invoke();
    }
}

public sealed class SecondService : IService
{
    private readonly FirstService _firstService;
    private readonly ThirdService _thirdService;
    public event Action SecondAction;

    public SecondService(FirstService firstService, ThirdService thirdService)
    {
        _firstService = firstService;
        _thirdService = thirdService;
    }

    public void Initialize()
    {
        _firstService.FirstAction += OnFoo;
        _thirdService.ThirdAction += OnFoo;
    }

    public void Dispose()
    {
        _firstService.FirstAction -= OnFoo;
        _thirdService.ThirdAction -= OnFoo;
    }

    private void OnFoo() { }

    private void OnSecondAction()
    {
        SecondAction?.Invoke();
    }
}

public sealed class ThirdService : IService
{
    private readonly FirstService _firstService;
    private readonly SecondService _secondService;
    public event Action ThirdAction;

    public ThirdService(FirstService firstService, SecondService secondService)
    {
        _firstService = firstService;
        _secondService = secondService;
    }

    public void Initialize()
    {
        _firstService.FirstAction += OnFoo;
        _secondService.SecondAction += OnFoo;
    }

    public void Dispose()
    {
        _firstService.FirstAction -= OnFoo;
        _secondService.SecondAction -= OnFoo;
    }

    private void OnFoo() { }

    private void OnThirdAction()
    {
        ThirdAction?.Invoke();
    }
}

public sealed class ServiceStorage
{
    public void CreateServices()
    {
        FirstService first = null;
        SecondService second = null;
        ThirdService third = null;

        first = new FirstService(second, third);
        second = new SecondService(first, third);
        third = new ThirdService(first, second);

        first.Initialize();
        second.Initialize();
        third.Initialize();
    }
}

public abstract class CustomMediator<T>
{
    private Action<T> OnReceive;

    public IDisposable Subscribe(Action<T> onReceive)
    {
        OnReceive += onReceive;
        return new ActionDisposable<T>(OnReceive, onReceive);
    }

    public void Receive(T value)
    {
        OnReceive?.Invoke(value);
    }
}

public class ActionDisposable<T> : IDisposable
{
    private Action<T> _publisher;
    private Action<T> _subscriber;
    
    public ActionDisposable(Action<T> publisher, Action<T> subscriber)
    {
        _publisher = publisher;
        _subscriber = subscriber;
    }

    public void Dispose()
    {
        _publisher -= _subscriber;
        _subscriber = null;
    }
}

public class ScoreMediator : CustomMediator<int> { }