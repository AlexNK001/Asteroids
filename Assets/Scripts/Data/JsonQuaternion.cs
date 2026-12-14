using Newtonsoft.Json;
using UnityEngine;

public class JsonQuaternion
{
    [JsonProperty("X")] private readonly float _x;
    [JsonProperty("Y")] private readonly float _y;
    [JsonProperty("Z")] private readonly float _z;
    [JsonProperty("W")] private readonly float _w;

    public JsonQuaternion(float x, float y, float z, float w)
    {
        _x = x;
        _y = y;
        _z = z;
        _w = w;
    }

    public Quaternion ToQuaternion()
    {
        return new Quaternion(_x, _y, _z, _w);
    }
}