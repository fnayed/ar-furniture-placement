using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Light Estimation: яскравість і колір реального освітлення (ARCore) впливають на всі розміщені об'єкти
// через головне світло сцени та ambient. Значення виводяться в Debug-панель (вмикається кнопкою).
public class LightEstimationController : MonoBehaviour
{
    [SerializeField] ARCameraManager cameraManager;
    [SerializeField] Light mainLight;
    [SerializeField] GameObject debugPanel;
    [SerializeField] TMP_Text debugText;
    [SerializeField] float intensityMultiplier = 2f;

    void OnEnable() => cameraManager.frameReceived += OnFrameReceived;

    void OnDisable() => cameraManager.frameReceived -= OnFrameReceived;

    void Start() => debugPanel.SetActive(false);

    public void ToggleDebug() => debugPanel.SetActive(!debugPanel.activeSelf);

    void OnFrameReceived(ARCameraFrameEventArgs args)
    {
        var estimate = args.lightEstimation;
        string brightnessText = "—", colorText = "—";

        if (estimate.averageBrightness.HasValue)
        {
            float brightness = estimate.averageBrightness.Value;
            mainLight.intensity = brightness * intensityMultiplier;
            RenderSettings.ambientIntensity = brightness;
            brightnessText = brightness.ToString("0.00");
        }

        if (estimate.colorCorrection.HasValue)
        {
            Color color = estimate.colorCorrection.Value;
            mainLight.color = color;
            RenderSettings.ambientLight = color * 0.6f;
            colorText = $"R {color.r:0.00}  G {color.g:0.00}  B {color.b:0.00}";
        }

        if (debugPanel.activeSelf)
            debugText.text = $"Ambient Intensity: {brightnessText}\nAmbient Color: {colorText}\nСвітло сцени: {mainLight.intensity:0.00}";
    }
}
