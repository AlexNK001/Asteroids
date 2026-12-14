using Newtonsoft.Json;
using UnityEngine;

public class JsonVector3
{
    [JsonProperty("X")] private readonly float _x;
    [JsonProperty("Y")] private readonly float _y;
    [JsonProperty("Z")] private readonly float _z;

    public JsonVector3(float x, float y, float z)
    {
        _x = x;
        _y = y;
        _z = z;
    }

    public Vector3 ToVector3()
    {
        return new Vector3(_x, _y, _z);
    }
}