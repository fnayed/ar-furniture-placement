using TMPro;
using UnityEngine;

// Екран вибору об'єкта: картки з превʼю; після вибору повертає на екран камери.
public class ObjectSelectionScreen : MonoBehaviour
{
    [SerializeField] GameObject screen;
    [SerializeField] PlaceableCatalog catalog;
    [SerializeField] PlacementController placement;
    [SerializeField] TMP_Text selectedLabel;

    void Start()
    {
        screen.SetActive(false);
        selectedLabel.text = "Об'єкт не вибрано";
    }

    public void Open() => screen.SetActive(true);

    public void Close() => screen.SetActive(false);

    public void Choose(int index)
    {
        var entry = catalog.Get(index);
        placement.SetPrefabToPlace(entry.prefab);
        selectedLabel.text = "Обрано: " + entry.displayName;
        Close();
    }
}
