using UnityEngine;
using UnityEngine.Events;

public class Rocket : PhysicBody
{
    // [SerializeField] private float _radius = 3f;
    public event UnityAction<PhysicBody> Wrapped;
    // public override float Radius => _radius;
    // public override BodyType BodyType => BodyType.Rocket;

    public override void Wrap(Vector2 position)
    {
        Wrapped?.Invoke(this);
    }
}
