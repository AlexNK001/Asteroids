using TMPro;
using UnityEngine;

public class ShipPositionView : MonoBehaviour
{
    [SerializeField] private TMP_Text _position;

    [Subscriber(Keys.Position)]
    private void OnChangePosition(string position)
    {
        _position.text = position;
    }
}
