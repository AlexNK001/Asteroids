using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public sealed class JsonReader
{
    private const string Filename = "config.json";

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
            delayBeforeLaser: 0.1f);

        var config = new Config(speed, rotation, fieldBoundary, price, health, weapon);

        string json = JsonConvert.SerializeObject(config, Formatting.Indented);
        string path = Path.Combine(Application.persistentDataPath, Filename);
        File.WriteAllText(path, json);
    }

    public Config Read()
    {
        string path = Path.Combine(Application.persistentDataPath, Filename);
        Config data = null;

        // Debug.Log(path); //
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonConvert.DeserializeObject<Config>(json);
        }

        return data;
    }
}