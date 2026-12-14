using TMPro;
using UnityEngine;

public class LaserChargesView : MonoBehaviour
{
    [SerializeField] private TMP_Text _laserCharges;

    [Subscriber(Keys.LaserCharges)]
    private void OnChangeLaserCharges(string laserCharges)
    {
        _laserCharges.text = laserCharges;
    }
}
