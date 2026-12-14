using UnityEngine;
using UnityEngine.Events;

public class Laser : PhysicBody
{
    protected override BodyType BodyTypeKey => BodyType.Laser;

    public event UnityAction<PhysicBody> Wrapped;

    public override void Wrap(Vector2 position)
    {
        Wrapped?.Invoke(this);
    }
}
