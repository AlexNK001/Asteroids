public class RotationConfig
{
    public RotationConfig(float speedRotation, float angleBackwardMovement, float minRotationSpeed,
        float maxRotationSpeed)
    {
        SpeedRotation = speedRotation;
        AngleBackwardMovement = angleBackwardMovement;
        MinRotationSpeed = minRotationSpeed;
        MaxRotationSpeed = maxRotationSpeed;
    }

    public float SpeedRotation { get; } // = 90f;
    public float AngleBackwardMovement { get; } // = 90f;
    public float MinRotationSpeed { get; } // = 1f;
    public float MaxRotationSpeed { get; } // = 10f;
}