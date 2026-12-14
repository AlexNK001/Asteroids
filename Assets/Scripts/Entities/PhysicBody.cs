using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public abstract class PhysicBody : MonoBehaviour
{
    private EnemyConfig _enemyConfig;

    protected abstract BodyType BodyTypeKey { get; }
    public BodyType BodyType => BodyConfig.BodyType;
    public float Radius => BodyConfig.Radius;
    public float Speed => BodyConfig.Speed;

    private EnemyConfig BodyConfig => _enemyConfig ??
        throw new InvalidOperationException($"EnemyConfig для {GetType().Name} не задан");

    [Inject]
    private void Inject(Dictionary<BodyType, EnemyConfig> enemyConfigs)
    {
        BindEnemyConfig(enemyConfigs);
    }

    public void BindEnemyConfig(Dictionary<BodyType, EnemyConfig> enemyConfigs)
    {
        if (enemyConfigs == null)
            throw new ArgumentNullException(nameof(enemyConfigs));

        if (enemyConfigs.TryGetValue(BodyTypeKey, out var config) == false)
            throw new KeyNotFoundException($"EnemyConfig для {BodyTypeKey} не найден");

        _enemyConfig = config ?? throw new InvalidOperationException($"EnemyConfig для {BodyTypeKey} пуст");
    }

    public Vector3 Position => transform.position;
    public Vector2 LookDirection => transform.up;

    public void PlaceAt(IPositionProvider provider)
    {
        transform.position = provider.Position;
        transform.rotation = provider.Rotation;
    }

    public void LookAt(Vector2 direction)
    {
        var rotation = Quaternion.LookRotation(Vector3.forward, direction);
        transform.rotation = rotation;
    }

    public virtual void ApplyInertia()
    {
        Vector3 translation = LookDirection * (Speed * Time.deltaTime);
        transform.Translate(translation, Space.World);
    }

    public virtual void Wrap(Vector2 position)
    {
        transform.position = position;
    }
}