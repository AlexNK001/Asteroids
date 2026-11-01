using UnityEngine;
using Zenject;

public class UserInput : MonoBehaviour
{
    private Ship _ship;

    private float _speed;
    private Vector2 _velocity;
    private bool _isOppositeMovement;

    private SignalBus _signalBus;
    private InputKeys _keys;
    private SpeedConfig _speedConfig;
    private RotationConfig _rotationConfig;

    [Inject]
    private void Construct(SignalBus signalBus, Ship ship, InputKeys keys, SpeedConfig speed, RotationConfig rotation)
    {
        _signalBus = signalBus;
        _ship = ship;
        _keys = keys;
        _speedConfig = speed;
        _rotationConfig = rotation;
        _velocity = Vector2.up;
    }

    private void Update()
    {
        if (Input.GetKeyDown(_keys.PauseKey))
        {
            _signalBus.Fire(new PauseStateChangedSignal());
        }

        if (Input.GetKey(_keys.MoveForwardKey))
        {
            if (_isOppositeMovement)
            {
                _speed -= _speedConfig.SpeedDropOppositeMovement * Time.deltaTime;
            }
            else
            {
                _speed += _speedConfig.AccelerationForward * Time.deltaTime;
            }
        }
        else if (Input.GetKey(_keys.MoveBackwardKey))
        {
            _speed -= _speedConfig.DecelerationBackward * Time.deltaTime;
        }
        else
        {
            _speed -= _speedConfig.FrictionDrag * Time.deltaTime;
        }

        _speed = Mathf.Clamp(_speed, _speedConfig.MinSpeed, _speedConfig.MaxSpeed);
        _ship.SetSpeed(_speed);

        if (Input.GetKey(_keys.MoveLeftKey))
        {
            var rotationSpeed = _rotationConfig.SpeedRotation;
            var deltaTime = Time.deltaTime;

            _ship.transform.Rotate(Vector3.forward, rotationSpeed * deltaTime);
            _velocity = Quaternion.AngleAxis(rotationSpeed * deltaTime, Vector3.forward) * _velocity;
        }
        else if (Input.GetKey(_keys.MoveRightKey))
        {
            var rotationSpeed = _rotationConfig.SpeedRotation;
            var deltaTime = Time.deltaTime;

            _ship.transform.Rotate(Vector3.back, rotationSpeed * deltaTime);
            _velocity = Quaternion.AngleAxis(rotationSpeed * deltaTime, Vector3.back) * _velocity;
        }

        if (Input.GetKey(_keys.MoveForwardKey))
        {
            float reverseSpeedFactor = Mathf.InverseLerp(
                _speedConfig.MaxSpeed,
                _speedConfig.MinSpeed,
                _speed);

            float rotationSpeed = Mathf.Lerp(
                _rotationConfig.MinRotationSpeed,
                _rotationConfig.MaxRotationSpeed,
                reverseSpeedFactor);

            float maxDistanceDelta = rotationSpeed * Time.deltaTime;

            Vector2 direction = Vector2.MoveTowards(
                _ship.LookDirection,
                _velocity,
                maxDistanceDelta);

            float angle = Vector2.Angle(_velocity, direction);

            _isOppositeMovement = angle > _rotationConfig.AngleBackwardMovement;
            bool isLittleSpeed = _speed < _speedConfig.MinSpeed + 0.1f; //??

            if (isLittleSpeed && _isOppositeMovement)
            {
                _ship.LookBack();
            }

            if (_isOppositeMovement == false)
            {
                _ship.LookAt(direction);
            }
        }

        if (Input.GetKeyDown(_keys.FireKey))
        {
            _signalBus.Fire(new RocketFiredSignal());
        }

        float normalizedSpeed = Mathf.InverseLerp(
            _speedConfig.MinSpeed,
            _speedConfig.MaxSpeed,
            _speed);

        _signalBus.Fire(new ShipSpeedChangedSignal(_speed, normalizedSpeed));
    }
}