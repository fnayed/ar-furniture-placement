using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Індикатор розміщення: щокадровий raycast з центра екрана на площини.
// Якщо камера не дивиться на площину — індикатор ховається.
public class PlacementIndicator : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] Camera arCamera;
    [SerializeField] GameObject indicator;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    public bool HasPose { get; private set; }
    public Pose CurrentPose { get; private set; }

    void Update()
    {
        var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        HasPose = raycastManager.Raycast(center, hits, TrackableType.PlaneWithinPolygon);
        if (HasPose)
        {
            // Повертаємо індикатор "обличчям" до користувача, щоб об'єкт ставився так само
            var pose = hits[0].pose;
            var toCamera = arCamera.transform.position - pose.position;
            toCamera.y = 0f;
            var rotation = toCamera.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(toCamera.normalized, Vector3.up) : pose.rotation;
            CurrentPose = new Pose(pose.position, rotation);
            indicator.transform.SetPositionAndRotation(CurrentPose.position, CurrentPose.rotation);
        }
        if (indicator.activeSelf != HasPose)
            indicator.SetActive(HasPose);
    }
}
