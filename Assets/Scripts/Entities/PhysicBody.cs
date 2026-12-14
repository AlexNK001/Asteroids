using UnityEngine;

public abstract class PhysicBody : MonoBehaviour
{
    [SerializeField] protected BodyScriptableObject Body;
    public BodyType BodyType => Body.BodyType;
    public float Radius => Body.Radius;

    // [SerializeField] protected float Speed;
    // public abstract BodyType BodyType { get; }
    // public abstract float Radius { get; }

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
        Vector3 translation = LookDirection * (Body.Speed * Time.deltaTime);
        transform.Translate(translation, Space.World);
    }

    public virtual void Wrap(Vector2 position)
    {
        transform.position = position;
    }
}