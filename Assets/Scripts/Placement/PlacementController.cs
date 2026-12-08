using UnityEngine;
using UnityEngine.UI;

// Розміщення через індикатор і кнопку "Розмістити".
// Кнопка неактивна, поки не знайдено площину або не вибрано об'єкт.
public class PlacementController : MonoBehaviour
{
    [SerializeField] PlacementIndicator indicator;
    [SerializeField] ScanPopup scanPopup;
    [SerializeField] Button placeButton;
    [SerializeField] SelectionManager selection;

    PlaceableObject prefabToPlace;

    public void SetPrefabToPlace(PlaceableObject prefab)
    {
        prefabToPlace = prefab;
    }

    void Update()
    {
        placeButton.interactable = prefabToPlace != null && scanPopup.HasTrackedPlane && indicator.HasPose;
    }

    public void Place()
    {
        if (!placeButton.interactable)
            return;
        var pose = indicator.CurrentPose;
        var placed = Instantiate(prefabToPlace, pose.position, pose.rotation);
        selection.Select(placed);
    }
}
