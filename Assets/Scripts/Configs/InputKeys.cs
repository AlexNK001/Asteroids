using UnityEngine;

public class InputKeys
{
    public KeyCode PauseKey { get; } = KeyCode.Escape;
    public KeyCode MoveForwardKey { get; } = KeyCode.W;
    public KeyCode MoveBackwardKey { get; } = KeyCode.S;
    public KeyCode MoveLeftKey { get; } = KeyCode.A;
    public KeyCode MoveRightKey { get; } = KeyCode.D;
    public KeyCode FireKey { get; } = KeyCode.Space;
    public KeyCode LaserEnabledKey { get; } = KeyCode.Mouse1;
}