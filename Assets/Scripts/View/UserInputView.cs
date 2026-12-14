using UniRx;
using UnityEngine;
using Zenject;

public class UserInputView : MonoBehaviour
{
    private SignalBus _signalBus;
    private InputKeys _inputConfig;

    [Publisher(Keys.Laser)] private readonly ReactiveProperty<bool> _isLaserEnabled = new();
    [Publisher(Keys.MoveForward)] private readonly ReactiveProperty<bool> _isMoveForward = new();
    [Publisher(Keys.MoveBack)] private readonly ReactiveProperty<bool> _isMoveBack = new();
    [Publisher(Keys.MoveLeft)] private readonly ReactiveProperty<bool> _isMoveLeft = new();
    [Publisher(Keys.MoveRight)] private readonly ReactiveProperty<bool> _isMoveRight = new();

    [Inject]
    private void Construct(SignalBus signalBus, InputKeys inputConfig)
    {
        _signalBus = signalBus;
        _inputConfig = inputConfig;
    }

    private void Update()
    {
        if (Input.GetKeyDown(_inputConfig.PauseKey))
        {
            _signalBus.Fire(new PauseStateChangedSignal());
        }

        _isLaserEnabled.Value = Input.GetKey(_inputConfig.LaserEnabledKey);
        _isMoveForward.Value = Input.GetKey(_inputConfig.MoveForwardKey);
        _isMoveBack.Value = Input.GetKey(_inputConfig.MoveBackwardKey);
        _isMoveLeft.Value = Input.GetKey(_inputConfig.MoveLeftKey);
        _isMoveRight.Value = Input.GetKey(_inputConfig.MoveRightKey);

        if (Input.GetKeyDown(_inputConfig.FireKey))
        {
            _signalBus.Fire(new RocketFiredSignal());
        }
    }

    public void RebindKey(InputKey key, KeyCode keyCode)
    {
        _inputConfig.SetKey(key, keyCode);
        new JsonReader().SaveInputConfig(_inputConfig);
    }
    
    [ContextMenu("Test Save")]
    private void TestSave()
    {
        _signalBus.Fire(new SaveSignal());
    }
}