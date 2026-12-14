using UnityEngine;
using UnityEngine.Events;

public class Laser : PhysicBody
{
    public event UnityAction<PhysicBody> Wrapped;
    // public override BodyType BodyType => BodyType.Laser;
    // public override float Radius { get; }

    // public override void ApplyInertia()
    // {
    //     Vector3 translation = LookDirection * (Speed * Time.deltaTime);
    //     transform.Translate(translation, Space.World);
    // }

    public override void Wrap(Vector2 position)
    {
        Wrapped?.Invoke(this);
    }
}