using TMPro;
using UnityEngine;

public class ShipRotationView : MonoBehaviour
{
    [SerializeField] private TMP_Text _rotation;

    [Subscriber(Keys.Rotation)]
    private void OnChangeRotation(string rotation)
    {
        _rotation.text = rotation;
    }
}
