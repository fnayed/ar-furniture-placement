using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Кнопка "Показати/сховати площини": ховає вже знайдені площини і нові, що з'являться.
public class PlaneVisibilityToggle : MonoBehaviour
{
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] TMP_Text buttonLabel;

    bool planesVisible = true;

    void OnEnable() => planeManager.trackablesChanged.AddListener(OnPlanesChanged);

    void OnDisable() => planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);

    public void Toggle()
    {
        planesVisible = !planesVisible;
        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(planesVisible);
        buttonLabel.text = planesVisible ? "Сховати площини" : "Показати площини";
    }

    void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        foreach (var plane in args.added)
            plane.gameObject.SetActive(planesVisible);
    }
}
