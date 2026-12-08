using UnityEngine;

// Об'єкт, який можна розмістити: варіанти матеріалу (подвійний тап), анімація (потрійний тап),
// маркер виділення, межі масштабу для pinch.
public class PlaceableObject : MonoBehaviour
{
    [SerializeField] Renderer[] recolorRenderers;
    [SerializeField] Material[] materialVariants;
    [SerializeField] TurntableAnimation turntable;
    [SerializeField] GameObject selectionMarker;
    [SerializeField] float minScale = 0.2f;
    [SerializeField] float maxScale = 3f;

    int materialIndex;
    Vector3 baseScale;

    public bool IsFollowingCamera { get; set; }

    void Awake()
    {
        baseScale = transform.localScale;
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        selectionMarker.SetActive(selected);
    }

    public void NextMaterial()
    {
        materialIndex = (materialIndex + 1) % materialVariants.Length;
        foreach (var r in recolorRenderers)
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                mats[i] = materialVariants[materialIndex];
            r.sharedMaterials = mats;
        }
    }

    public void ToggleAnimation()
    {
        turntable.enabled = !turntable.enabled;
    }

    // Множник масштабу відносно початкового розміру обмежено [minScale; maxScale]
    public void ScaleBy(float factor)
    {
        float current = transform.localScale.x / baseScale.x;
        float next = Mathf.Clamp(current * factor, minScale, maxScale);
        transform.localScale = baseScale * next;
    }

    public void RotateY(float degrees)
    {
        transform.Rotate(0f, degrees, 0f, Space.World);
    }
}
