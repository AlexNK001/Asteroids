using UnityEngine;
using UniRx;

public sealed class VelocityData
{
    public VelocityData(float x, float y)
    {
        X = x;
        Y = y;
    }

    public float X { get; private set; }
    public float Y { get; private set; }
    public ReactiveProperty<float> Speed = new();
    public Vector2 Velocity => new (X, Y);

    public void Set(Vector2 velocity)
    {
        X = velocity.x;
        Y = velocity.y;
        Speed.Value = velocity.magnitude;
    }

    public void Add(Vector2 velocity)
    {
        X += velocity.x;
        Y += velocity.y;
        Speed.Value += velocity.magnitude;
    }
}