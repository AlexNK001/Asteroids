using System;
using UnityEngine;

public enum InputKey
{
    Pause,
    MoveForward,
    MoveBackward,
    MoveLeft,
    MoveRight,
    Fire,
    LaserEnabled
}

public class InputKeys
{
    public KeyCode PauseKey { get; set; }
    public KeyCode MoveForwardKey { get; set; }
    public KeyCode MoveBackwardKey { get; set; }
    public KeyCode MoveLeftKey { get; set; }
    public KeyCode MoveRightKey { get; set; }
    public KeyCode FireKey { get; set; }
    public KeyCode LaserEnabledKey { get; set; }

    public static InputKeys CreateDefault()
    {
        return new InputKeys
        {
            PauseKey = KeyCode.Escape,
            MoveForwardKey = KeyCode.W,
            MoveBackwardKey = KeyCode.S,
            MoveLeftKey = KeyCode.A,
            MoveRightKey = KeyCode.D,
            FireKey = KeyCode.Space,
            LaserEnabledKey = KeyCode.Mouse1
        };
    }

    public void SetKey(InputKey key, KeyCode keyCode)
    {
        switch (key)
        {
            case InputKey.Pause:
                PauseKey = keyCode;
                break;
            case InputKey.MoveForward:
                MoveForwardKey = keyCode;
                break;
            case InputKey.MoveBackward:
                MoveBackwardKey = keyCode;
                break;
            case InputKey.MoveLeft:
                MoveLeftKey = keyCode;
                break;
            case InputKey.MoveRight:
                MoveRightKey = keyCode;
                break;
            case InputKey.Fire:
                FireKey = keyCode;
                break;
            case InputKey.LaserEnabled:
                LaserEnabledKey = keyCode;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, null);
        }
    }
}
