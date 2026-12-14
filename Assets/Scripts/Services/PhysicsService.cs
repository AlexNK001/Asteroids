using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PhysicsService : IDisposable, ITickable, IFixedTickable
{
    private readonly SignalBus _signalBus;
    private readonly FieldBoundaryConfig _config;

    private readonly BodiesData _bodies;
    private readonly List<(PhysicBody, PhysicBody)> _overlapBodies = new();
    private readonly GameFlowData _data; 

    [Inject]
    public PhysicsService(SignalBus signalBus, FieldBoundaryConfig config, GameFlowData data, BodiesData bodies)
    {
        _signalBus = signalBus;
        _config = config;
        _data = data;
        _bodies = bodies;
        Subscribe();
    }

    public void Dispose()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _signalBus.Subscribe<CreatedSignal<Ship>>(OnAdd);
        _signalBus.Subscribe<CreatedSignal<BigAsteroid>>(OnAdd);
        _signalBus.Subscribe<CreatedSignal<SmallAsteroid>>(OnAdd);
        _signalBus.Subscribe<CreatedSignal<Rocket>>(OnAdd);
        _signalBus.Subscribe<CreatedSignal<Ufo>>(OnAdd);
        _signalBus.Subscribe<CreatedSignal<Laser>>(OnAdd);

        _signalBus.Subscribe<ReleaseSignal<Ship>>(OnRemove);
        _signalBus.Subscribe<ReleaseSignal<BigAsteroid>>(OnRemove);
        _signalBus.Subscribe<ReleaseSignal<SmallAsteroid>>(OnRemove);
        _signalBus.Subscribe<ReleaseSignal<Rocket>>(OnRemove);
        _signalBus.Subscribe<ReleaseSignal<Ufo>>(OnRemove);
        _signalBus.Subscribe<ReleaseSignal<Laser>>(OnRemove);
    }

    private void Unsubscribe()
    {
        _signalBus.Unsubscribe<CreatedSignal<Ship>>(OnAdd);
        _signalBus.Unsubscribe<CreatedSignal<BigAsteroid>>(OnAdd);
        _signalBus.Unsubscribe<CreatedSignal<SmallAsteroid>>(OnAdd);
        _signalBus.Unsubscribe<CreatedSignal<Rocket>>(OnAdd);
        _signalBus.Unsubscribe<CreatedSignal<Ufo>>(OnAdd);
        _signalBus.Unsubscribe<CreatedSignal<Laser>>(OnAdd);

        _signalBus.Unsubscribe<ReleaseSignal<Ship>>(OnRemove);
        _signalBus.Unsubscribe<ReleaseSignal<BigAsteroid>>(OnRemove);
        _signalBus.Unsubscribe<ReleaseSignal<SmallAsteroid>>(OnRemove);
        _signalBus.Unsubscribe<ReleaseSignal<Rocket>>(OnRemove);
        _signalBus.Unsubscribe<ReleaseSignal<Ufo>>(OnRemove);
        _signalBus.Unsubscribe<ReleaseSignal<Laser>>(OnRemove);
    }

    private void OnAdd<T>(CreatedSignal<T> signal) where T : PhysicBody
    {
        var body = signal.Body;

        for (int i = 0; i < _bodies.Count; i++)
        {
            if (ReferenceEquals(_bodies[i], body))
            {
                Debug.LogWarning($"Объект {typeof(T).Name} уже добавлен в BodiesData", body);
                return;
            }
        }

        _bodies.Add(body);
    }

    private void OnRemove<T>(ReleaseSignal<T> signal) where T : PhysicBody
    {
        var body = signal.Body;
        _bodies.Remove(body);

        for (int i = _overlapBodies.Count - 1; i >= 0; i--)
        {
            var bodyPair = _overlapBodies[i];

            if (ReferenceEquals(body, bodyPair.Item1) || ReferenceEquals(body, bodyPair.Item2))
            {
                _overlapBodies.RemoveAt(i);
            }
        }
    }

    private bool HasOverlap(PhysicBody first, PhysicBody second)
    {
        float distance = Vector2.Distance(first.Position, second.Position);
        return distance < first.Radius + second.Radius;
    }

    private void WrapWithinBoundaries(PhysicBody cell)
    {
        Vector2 position = cell.Position;

        if (position.y > _config.Top)
        {
            position.y = _config.Bottom;
        }
        else if (position.y < _config.Bottom)
        {
            position.y = _config.Top;
        }
        else if (position.x > _config.Right)
        {
            position.x = _config.Left;
        }
        else if (position.x < _config.Left)
        {
            position.x = _config.Right;
        }
        else
        {
            return;
        }

        cell.Wrap(position);
    }

    public void Tick()
    {
        if (_data.IsPlaying == false)
            return;

        for (var index = 0; index < _bodies.Count; index++)
        {
            var element = _bodies[index];
            element.ApplyInertia();
        }
    }

    public void FixedTick()
    {
        if (_data.IsPlaying == false)
            return;

        for (int i = 0; i < _bodies.Count; i++)
        {
            WrapWithinBoundaries(_bodies[i]);
        }

        for (int i = 0; i < _bodies.Count; i++)
        {
            PhysicBody first = _bodies[i];

            for (int j = i + 1; j < _bodies.Count; j++)
            {
                PhysicBody second = _bodies[j];

                if (_overlapBodies.Contains((first, second)) == false && HasOverlap(first, second))
                {
                    _signalBus.Fire(new BodyCollisionSignal(first, second));
                    _overlapBodies.Add((first, second));
                }
            }
        }

        for (int i = _overlapBodies.Count - 1; i >= 0; i--)
        {
            var bodyPair = _overlapBodies[i];

            if (HasOverlap(bodyPair.Item1, bodyPair.Item2) == false)
            {
                _overlapBodies.RemoveAt(i);
            }
        }
    }
}