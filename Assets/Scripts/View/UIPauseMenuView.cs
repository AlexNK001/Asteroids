using UnityEngine;
using UnityEngine.UI;

public class UIPauseMenuView : MonoBehaviour
{
    [PublisherButton(Keys.Restart)] 
    [SerializeField] private Button _restart;

    [PublisherButton(Keys.Continue)]
    [SerializeField] private Button _pause;


    [SubscriberButton(Keys.Restart)]
    private void OnClickedRestart()
    {
        Debug.Log("OnClickedRestart");
    }

    [SubscriberButton(Keys.Continue)]
    private void OnClickedContinue()
    {
        Debug.Log("OnClickedContinue");
    }
}