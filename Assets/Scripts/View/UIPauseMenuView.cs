using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class UIPauseMenuView : MonoBehaviour
{
    [PublisherButton(Keys.Restart)] 
    [SerializeField] private Button _restart;

    [PublisherButton(Keys.Continue)]
    [SerializeField] private Button _pause;

    private SignalBus _signalBus;
    private GameFlowData _gameFlowData;

    [Inject]
    private void Construct(SignalBus signalBus, GameFlowData gameFlowData)
    {
        _signalBus = signalBus;
        _gameFlowData = gameFlowData;
    }

    [SubscriberButton(Keys.Restart)]
    private void OnClickedRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    [SubscriberButton(Keys.Continue)]
    private void OnClickedContinue()
    {
        if (_gameFlowData.IsPlaying)
        {
            return;
        }

        _signalBus.Fire(new PauseStateChangedSignal());
    }
}