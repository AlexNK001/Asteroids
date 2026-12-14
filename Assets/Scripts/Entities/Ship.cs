using UnityEngine;
using Zenject;

public class Ship : PhysicBody
{
    protected override BodyType BodyTypeKey => BodyType.Ship;

    private SpeedConfig _speedConfig;
    private RotationConfig _rotationConfig;
    private ShipMovingViewModel _shipMovingViewModel;
    private ShipData _shipData;

    private VelocityData _velocityData;

    [Inject]
    private void Construct(SpeedConfig speed, RotationConfig rotation, ShipMovingViewModel shipMovingViewModel,
        VelocityData velocityData, ShipData shipData)
    {
        _speedConfig = speed;
        _rotationConfig = rotation;
        _shipMovingViewModel = shipMovingViewModel;
        _velocityData = velocityData;
        _shipData = shipData;
    }

    private void Update()
    {
        if (_shipData.IsInvulnerability)
        {
            return;
        }

        if (_shipMovingViewModel.IsMoveForward)
        {
            MoveForward();
        }
        else if (_shipMovingViewModel.IsMoveBack)
        {
            MoveBack();
        }
        else
        {
            Friction();
        }

        if (_shipMovingViewModel.IsRotationLeft)
        {
            LeftRotation();
        }
        else if (_shipMovingViewModel.IsRotationRight)
        {
            RightRotation();
        }

        if (_shipMovingViewModel.IsMoveForward)
        {
            RotationInMotion();
        }
    }

    public override void ApplyInertia()
    {
        transform.Translate(_velocityData.Velocity * Time.deltaTime, Space.World);
    }

    private void Friction()
    {
        float drag = _speedConfig.FrictionDrag * Time.deltaTime;
        _velocityData.Set(Vector2.MoveTowards(_velocityData.Velocity, Vector2.zero, drag));
    }

    private void MoveBack()
    {
        float drop = _speedConfig.DecelerationBackward * Time.deltaTime;
        _velocityData.Set(Vector2.MoveTowards(_velocityData.Velocity, Vector2.zero, drop));
    }

    private void MoveForward()
    {
        float alongNose = Vector2.Dot(_velocityData.Velocity, LookDirection);

        if (alongNose < 0f)
        {
            _velocityData.Add(LookDirection * (_speedConfig.SpeedDropOppositeMovement * Time.deltaTime));
        }
        else
        {
            _velocityData.Add(LookDirection * (_speedConfig.AccelerationForward * Time.deltaTime));
        }

        ClampSpeed();
    }

    private void ClampSpeed()
    {
        float clamped2 = Mathf.Clamp(_velocityData.Velocity.magnitude, _speedConfig.MinSpeed, _speedConfig.MaxSpeed);

        if (Mathf.Approximately(_velocityData.Velocity.magnitude, clamped2) == false)
        {
            _velocityData.Set(_velocityData.Velocity.normalized * clamped2);
        }
    }

    private void LeftRotation()
    {
        var rotationSpeed = _rotationConfig.SpeedRotation;
        var deltaTime = Time.deltaTime;

        transform.Rotate(Vector3.forward, rotationSpeed * deltaTime);
    }

    private void RightRotation()
    {
        var rotationSpeed = _rotationConfig.SpeedRotation;
        var deltaTime = Time.deltaTime;

        transform.Rotate(Vector3.back, rotationSpeed * deltaTime);
    }

    private void RotationInMotion()
    {
        float speedFactor2 =
            Mathf.InverseLerp(_speedConfig.MaxSpeed, _speedConfig.MinSpeed, _velocityData.Velocity.magnitude);

        float rotationSpeed =
            Mathf.Lerp(_rotationConfig.MinRotationSpeed, _rotationConfig.MaxRotationSpeed, speedFactor2);

        float maxDelta = rotationSpeed * Time.deltaTime;

        float currentAngle = Mathf.Atan2(LookDirection.y, LookDirection.x) * Mathf.Rad2Deg;

        float targetAngle2 = Mathf.Atan2(_velocityData.Y, _velocityData.X) * Mathf.Rad2Deg;
        float newAngle2 = Mathf.MoveTowardsAngle(currentAngle, targetAngle2, maxDelta);

        var direction = new Vector2(Mathf.Cos(newAngle2 * Mathf.Deg2Rad), Mathf.Sin(newAngle2 * Mathf.Deg2Rad));
        transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
    }
}