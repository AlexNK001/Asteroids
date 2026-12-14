using UniRx;
using UnityEngine;
using Zenject;

public class UserInputView : MonoBehaviour
{
    private SignalBus _signalBus;
    private InputKeys _keys;

    [Publisher(Keys.Laser)] private readonly ReactiveProperty<bool> _isLaserEnabled = new();
    [Publisher(Keys.MoveForward)] private readonly ReactiveProperty<bool> _isMoveForward = new();
    [Publisher(Keys.MoveBack)] private readonly ReactiveProperty<bool> _isMoveBack = new();
    [Publisher(Keys.MoveLeft)] private readonly ReactiveProperty<bool> _isMoveLeft = new();
    [Publisher(Keys.MoveRight)] private readonly ReactiveProperty<bool> _isMoveRight = new();

    [Inject]
    private void Construct(SignalBus signalBus, InputKeys keys)
    {
        _signalBus = signalBus;
        _keys = keys;
    }

    private void Update()
    {
        if (Input.GetKeyDown(_keys.PauseKey))
        {
            _signalBus.Fire(new PauseStateChangedSignal());
        }

        _isLaserEnabled.Value = Input.GetKey(_keys.LaserEnabledKey);
        _isMoveForward.Value = Input.GetKey(_keys.MoveForwardKey);
        _isMoveBack.Value = Input.GetKey(_keys.MoveBackwardKey);
        _isMoveLeft.Value = Input.GetKey(_keys.MoveLeftKey);
        _isMoveRight.Value = Input.GetKey(_keys.MoveRightKey);

        if (Input.GetKeyDown(_keys.FireKey))
        {
            _signalBus.Fire(new RocketFiredSignal());
        }
    }
    
    [ContextMenu("Test Save")]
    private void TestSave()
    {
        _signalBus.Fire(new SaveSignal());
    }
}