using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Попап "Проскануйте простір…": видно, поки немає жодної площини, яка відстежується.
// Зникає, коли площину знайдено, і з'являється знову, якщо площини втрачено.
public class ScanPopup : MonoBehaviour
{
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] GameObject popup;

    public bool HasTrackedPlane { get; private set; }

    void Update()
    {
        HasTrackedPlane = false;
        foreach (var plane in planeManager.trackables)
        {
            if (plane.trackingState == TrackingState.Tracking)
            {
                HasTrackedPlane = true;
                break;
            }
        }
        if (popup.activeSelf == HasTrackedPlane)
            popup.SetActive(!HasTrackedPlane);
    }
}
