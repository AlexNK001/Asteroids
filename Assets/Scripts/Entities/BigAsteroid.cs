using UnityEngine;

public class BigAsteroid : PhysicBody, IPositionProvider
{
    // [SerializeField] private BodyScriptableObject _body;
    // [SerializeField] private float _radius;
    // public override float Radius => _radius;
    // public override BodyType BodyType => BodyType.BigAsteroid;
    public Quaternion Rotation => transform.rotation;
}