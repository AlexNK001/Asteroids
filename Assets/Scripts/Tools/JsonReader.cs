using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

public sealed class JsonReader
{
    private const string Filename = "config.json";

    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        Converters = { new StringEnumConverter() }
    };

    public void WriteDefault()
    {
        var speed = new SpeedConfig(
            accelerationForward: 4.0f,
            decelerationBackward: 2.0f,
            speedDropOppositeMovement: 15.0f,
            frictionDrag: 1.0f,
            maxSpeed: 10.0f,
            minSpeed: 1.0f);

        var rotation = new RotationConfig(
            speedRotation: 90f,
            angleBackwardMovement: 90f,
            minRotationSpeed: 1f,
            maxRotationSpeed: 10f);

        var fieldBoundary = new FieldBoundaryConfig(
            top: 13.0f,
            bottom: -13.0f,
            right: 23.0f,
            left: -23.0f);

        var price = new PriceConfig(
            smallAsteroid: 100,
            bigAsteroid: 200,
            ufo: 300);

        var health = new HealthConfig(
            maxHealth: 3, 
            invulnerabilityTime: 3f);
        
        var weapon = new WeaponConfig(
            maxLaserCharges: 3,
            laserRechargeTime: 2f,
            laserFireDelay: 0.1f);

        var enemyConfigs = new Dictionary<BodyType, EnemyConfig>
        {
            { BodyType.BigAsteroid, new EnemyConfig(BodyType.BigAsteroid, speed: 1f, radius: 1.5f) },
            { BodyType.SmallAsteroid, new EnemyConfig(BodyType.SmallAsteroid, speed: 3f, radius: 0.5f) },
            { BodyType.Ufo, new EnemyConfig(BodyType.Ufo, speed: 3f, radius: 1f) },
            { BodyType.Rocket, new EnemyConfig(BodyType.Rocket, speed: 4f, radius: 1f) },
            { BodyType.Laser, new EnemyConfig(BodyType.Laser, speed: 15f, radius: 1f) },
            { BodyType.Ship, new EnemyConfig(BodyType.Ship, speed: 1f, radius: 2f) }
        };

        var config = new Config(speed, rotation, fieldBoundary, price, health, weapon, enemyConfigs,
            InputKeys.CreateDefault());

        Save(config);
    }

    public void Save(Config config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        string json = JsonConvert.SerializeObject(config, Formatting.Indented, SerializerSettings);
        string path = Path.Combine(Application.persistentDataPath, Filename);
        File.WriteAllText(path, json);
    }

    public void SaveInputConfig(InputKeys inputConfig)
    {
        if (inputConfig == null)
            throw new ArgumentNullException(nameof(inputConfig));

        Config config = Read() ?? ReadFromResources();
        if (config == null)
            return;

        Save(new Config(config.Speed, config.Rotation, config.FieldBoundary, config.Price, config.Health,
            config.Weapon, config.EnemyConfigs, inputConfig));
    }
    
    public Config ReadFromResources()
    {
        TextAsset textAsset = Resources.Load<TextAsset>("config");
        if (textAsset == null)
        {
            Debug.LogError("config.json не найден в Resources");
            return null;
        }
        return JsonConvert.DeserializeObject<Config>(textAsset.text, SerializerSettings);
    }

    public Config Read()
    {
        string path = Path.Combine(Application.persistentDataPath, Filename);
        Config data = null;

        Debug.Log(path);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonConvert.DeserializeObject<Config>(json, SerializerSettings);
        }

        return data;
    }
}