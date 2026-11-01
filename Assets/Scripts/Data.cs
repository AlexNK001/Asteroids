using UnityEngine;

public class Data
{
    public Data()
    {
        IsPlaying = true;
    }
    
    public bool IsPlaying { get; private set; }
    
    public void SetPlaying(bool value)
    {
        Debug.Log($"Data {IsPlaying.ToString()} is playing.");
        IsPlaying = value;
    }
}