using UnityEngine;

// Анімація об'єкта: обертання і легке "підстрибування" моделі над основою.
// Вмикається і вимикається потрійним тапом.
public class TurntableAnimation : MonoBehaviour
{
    [SerializeField] Transform model;
    [SerializeField] float degreesPerSecond = 60f;
    [SerializeField] float bounceHeight = 0.02f;
    [SerializeField] float bounceSpeed = 3f;

    Vector3 modelStart;
    float time;

    void Awake()
    {
        modelStart = model.localPosition;
        enabled = false;
    }

    void OnDisable()
    {
        model.localPosition = modelStart;
    }

    void Update()
    {
        time += Time.deltaTime;
        model.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        model.localPosition = modelStart + Vector3.up * Mathf.Abs(Mathf.Sin(time * bounceSpeed)) * bounceHeight;
    }
}
