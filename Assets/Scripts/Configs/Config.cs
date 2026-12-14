using System;
using System.Collections.Generic;

public sealed class Config
{
    public Config(SpeedConfig speed, RotationConfig rotation, FieldBoundaryConfig fieldBoundary, PriceConfig price,
        HealthConfig health, WeaponConfig weapon, Dictionary<BodyType, EnemyConfig> enemyConfigs, InputKeys inputConfig)
    {
        Speed = speed ?? throw new ArgumentNullException(nameof(speed));
        Rotation = rotation ?? throw new ArgumentNullException(nameof(rotation));
        FieldBoundary = fieldBoundary ?? throw new ArgumentNullException(nameof(fieldBoundary));
        Price = price ?? throw new ArgumentNullException(nameof(price));
        Health = health;
        Weapon = weapon;
        EnemyConfigs = enemyConfigs ?? new Dictionary<BodyType, EnemyConfig>();
        InputConfig = inputConfig ?? InputKeys.CreateDefault();
    }

    public SpeedConfig Speed { get; }
    public RotationConfig Rotation { get; }
    public HealthConfig Health { get; }
    public WeaponConfig Weapon { get; }

    public FieldBoundaryConfig FieldBoundary { get; }
    public PriceConfig Price { get; }
    public Dictionary<BodyType, EnemyConfig> EnemyConfigs { get; }
    public InputKeys InputConfig { get; }
}