using UnityEngine;

// Зберігає вибраний об'єкт: жести діють тільки на нього, він виділений маркером.
public class SelectionManager : MonoBehaviour
{
    public PlaceableObject Selected { get; private set; }

    public void Select(PlaceableObject target)
    {
        if (Selected == target)
            return;
        if (Selected != null)
            Selected.SetSelected(false);
        Selected = target;
        if (Selected != null)
            Selected.SetSelected(true);
    }
}
