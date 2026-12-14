using UnityEngine;
using Zenject;

public class Ufo : PhysicBody
{
    private Ship _ship;

    protected override BodyType BodyTypeKey => BodyType.Ufo;

    [Inject]
    public void Construct(Ship ship)
    {
        _ship = ship;
    }

    public override void ApplyInertia()
    {
        if (_ship == null)
        {
            base.ApplyInertia();
            return;
        }

        Vector2 direction = _ship.Position - transform.position;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        LookAt(direction);
        base.ApplyInertia();
    }
}
