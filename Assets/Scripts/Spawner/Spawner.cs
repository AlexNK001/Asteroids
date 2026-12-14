using System.Collections.Generic;
using UnityEngine;
using Zenject;

public sealed class Spawner : MonoBehaviour
{
    [SerializeField] private SpawnPoint _rocketSpawnPoint;
    [SerializeField] private SpawnPoint[] _points;

    private Pool<SmallAsteroid> _smallAsteroidPool;
    private Pool<BigAsteroid> _bigAsteroidPool;
    private Pool<Ufo> _ufoPool;
    private Pool<Rocket> _rocketPool;
    private Pool<Laser> _laserPool;

    private SignalBus _signalBus;
    private Dictionary<BodyType, EnemyConfig> _enemyConfigs;

    [Inject]
    public void Construct(SignalBus signalBus, PoolContainer pools, Dictionary<BodyType, EnemyConfig> enemyConfigs)
    {
        _signalBus = signalBus;
        _enemyConfigs = enemyConfigs;

        _smallAsteroidPool = pools.SmallAsteroidPool;
        _bigAsteroidPool = pools.BigAsteroidPool;
        _ufoPool = pools.UfoPool;
        _rocketPool = pools.RocketPool;
        _laserPool = pools.LaserPool;

        Subscribe();
    }

    private void Start()
    {
        SpawnInitialObjects();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void SpawnInitialObjects()
    {
        if (_points == null) return;

        foreach (var point in _points)
        {
            if (point == null) continue;

            switch (point.SpawnObjet)
            {
                case BodyType.Rocket:
                    var rocket = Create(point, _rocketPool);
                    _signalBus.Fire(new CreatedSignal<Rocket>(rocket));
                    break;

                case BodyType.Laser:
                    break;

                case BodyType.SmallAsteroid:
                    break;

                case BodyType.BigAsteroid:
                    var bigAsteroid = Create(point, _bigAsteroidPool);
                    _signalBus.Fire(new CreatedSignal<BigAsteroid>(bigAsteroid));
                    break;

                case BodyType.Ufo:
                    var ufo = Create(point, _ufoPool);
                    _signalBus.Fire(new CreatedSignal<Ufo>(ufo));
                    break;

                default:
                    Debug.LogWarning($"Неизвестный тип точки спавна: {point.GetType().Name}", point);
                    break;
            }
        }
    }

    private void OnRelease<T>(ReleaseSignal<T> signal) where T : PhysicBody
    {
        switch (signal.Body)
        {
            case Rocket rocket:
                _rocketPool.Release(rocket);
                break;

            case SmallAsteroid smallAsteroid:
                _smallAsteroidPool.Release(smallAsteroid);
                break;

            case BigAsteroid bigAsteroid:
                _bigAsteroidPool.Release(bigAsteroid);
                CreateSmallAsteroid(bigAsteroid);
                break;

            case Ufo ufo:
                _ufoPool.Release(ufo);
                break;

            case Laser laser:
                _laserPool.Release(laser);
                break;

            default:
                Debug.LogError($"Нет пула для объекта типа {signal.Body?.GetType().Name}");
                break;
        }
    }

    private void CreateSmallAsteroid(BigAsteroid bigAsteroid)
    {
        float angle = 60f;
        int count = 3;
        float step = angle / count;
        float startAngle = angle / 2;

        for (int i = 0; i < count; i++)
        {
            var sa = Create(bigAsteroid, _smallAsteroidPool);
            sa.transform.RotateAround(sa.Position, Vector3.forward, startAngle);
            startAngle-=step;
            _signalBus.Fire(new CreatedSignal<SmallAsteroid>(sa));
        }
    }

    private void OnSpawnRocket()
    {
        var rocket = Create(_rocketSpawnPoint, _rocketPool);
        _signalBus.Fire(new CreatedSignal<Rocket>(rocket));
    }

    private void OnSpawnLaser()
    {
        var laser = Create(_rocketSpawnPoint, _laserPool);
        _signalBus.Fire(new CreatedSignal<Laser>(laser));
    }

    private T Create<T>(IPositionProvider point, Pool<T> pool) where T : PhysicBody
    {
        var spawnedObject = pool.Get();
        spawnedObject.BindEnemyConfig(_enemyConfigs);
        spawnedObject.PlaceAt(point);
        return spawnedObject;
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<RocketFiredSignal>(OnSpawnRocket);
        _signalBus.Subscribe<LaserFiredSignal>(OnSpawnLaser);

        _signalBus.Subscribe<ReleaseSignal<Ship>>(OnRelease);
        _signalBus.Subscribe<ReleaseSignal<BigAsteroid>>(OnRelease);
        _signalBus.Subscribe<ReleaseSignal<SmallAsteroid>>(OnRelease);
        _signalBus.Subscribe<ReleaseSignal<Rocket>>(OnRelease);
        _signalBus.Subscribe<ReleaseSignal<Ufo>>(OnRelease);
        _signalBus.Subscribe<ReleaseSignal<Laser>>(OnRelease);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<RocketFiredSignal>(OnSpawnRocket);
        _signalBus.Unsubscribe<LaserFiredSignal>(OnSpawnLaser);

        _signalBus.Unsubscribe<ReleaseSignal<Ship>>(OnRelease);
        _signalBus.Unsubscribe<ReleaseSignal<BigAsteroid>>(OnRelease);
        _signalBus.Unsubscribe<ReleaseSignal<SmallAsteroid>>(OnRelease);
        _signalBus.Unsubscribe<ReleaseSignal<Rocket>>(OnRelease);
        _signalBus.Unsubscribe<ReleaseSignal<Ufo>>(OnRelease);
        _signalBus.Unsubscribe<ReleaseSignal<Laser>>(OnRelease);
    }
}