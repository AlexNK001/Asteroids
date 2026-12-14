using UnityEngine;
using UnityEngine.Events;

public class Rocket : PhysicBody
{
    protected override BodyType BodyTypeKey => BodyType.Rocket;

    public event UnityAction<PhysicBody> Wrapped;

    public override void Wrap(Vector2 position)
    {
        Wrapped?.Invoke(this);
    }
}
