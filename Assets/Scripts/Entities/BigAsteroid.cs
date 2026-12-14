using UnityEngine;

public class BigAsteroid : PhysicBody, IPositionProvider
{
    protected override BodyType BodyTypeKey => BodyType.BigAsteroid;

    public Quaternion Rotation => transform.rotation;
}
