using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Виводить поточний стан AR-сесії (ARSession.state) у текстове поле.
public class SessionStatusText : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    ARSessionState lastState = (ARSessionState)(-1);

    void Update()
    {
        if (ARSession.state == lastState)
            return;
        lastState = ARSession.state;
        label.text = "Сесія: " + Describe(lastState);
    }

    static string Describe(ARSessionState state)
    {
        switch (state)
        {
            case ARSessionState.Unsupported: return "AR не підтримується";
            case ARSessionState.CheckingAvailability: return "перевірка підтримки";
            case ARSessionState.NeedsInstall: return "потрібно встановити ARCore";
            case ARSessionState.Installing: return "встановлення ARCore";
            case ARSessionState.Ready: return "готова";
            case ARSessionState.SessionInitializing: return "ініціалізація";
            case ARSessionState.SessionTracking: return "відстеження";
            default: return "немає";
        }
    }
}
