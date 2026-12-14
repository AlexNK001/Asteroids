using Newtonsoft.Json;
using UnityEngine;

public sealed class EntityTransformSubData
{
    [JsonProperty("Position")] private readonly JsonVector3 _position;
    [JsonProperty("Rotation")] private readonly JsonQuaternion _rotation;
    [JsonProperty("Scale")] private readonly JsonVector3 _scale;

    [JsonConstructor]
    public EntityTransformSubData(JsonVector3 position, JsonQuaternion rotation, JsonVector3 scale)
    {
        _position = position;
        _rotation = rotation;
        _scale = scale;
    }

    public EntityTransformSubData(Transform transform)
    {
        var positionX = transform.position.x;
        var positionY = transform.position.y;
        var positionZ = transform.position.z;

        _position = new JsonVector3(positionX, positionY, positionZ);

        var rotationX = transform.rotation.x;
        var rotationY = transform.rotation.y;
        var rotationZ = transform.rotation.z;
        var rotationW = transform.rotation.w;

        _rotation = new JsonQuaternion(rotationX, rotationY, rotationZ, rotationW);

        var scaleX = transform.localScale.x;
        var scaleY = transform.localScale.y;
        var scaleZ = transform.localScale.z;

        _scale = new JsonVector3(scaleX, scaleY, scaleZ);
    }

    public void PlaceAt(Transform transform)
    {
        transform.position = _position.ToVector3();
        transform.rotation = _rotation.ToQuaternion();
        transform.localScale = _scale.ToVector3();
    }
}