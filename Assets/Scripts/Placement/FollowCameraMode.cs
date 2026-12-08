using TMPro;
using UnityEngine;

// Режим "перед камерою": вибраний об'єкт плавно слідує за телефоном з відступом.
// Повторне натискання повертає його на те місце площини, де він стояв.
public class FollowCameraMode : MonoBehaviour
{
    [SerializeField] SelectionManager selection;
    [SerializeField] Camera arCamera;
    [SerializeField] Vector3 offset = new Vector3(0f, -0.15f, 0.6f);
    [SerializeField] float smoothing = 6f;
    [SerializeField] TMP_Text buttonLabel;

    PlaceableObject followed;
    Pose poseOnPlane;

    public void Toggle()
    {
        if (followed != null)
        {
            followed.transform.SetPositionAndRotation(poseOnPlane.position, poseOnPlane.rotation);
            followed.IsFollowingCamera = false;
            followed = null;
        }
        else if (selection.Selected != null)
        {
            followed = selection.Selected;
            poseOnPlane = new Pose(followed.transform.position, followed.transform.rotation);
            followed.IsFollowingCamera = true;
        }
        buttonLabel.text = followed != null ? "На площину" : "Перед камерою";
    }

    void LateUpdate()
    {
        if (followed == null)
            return;
        var cam = arCamera.transform;
        var flatForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        var targetPosition = cam.position + flatForward * offset.z + Vector3.up * offset.y + cam.right * offset.x;
        var targetRotation = Quaternion.LookRotation(-flatForward, Vector3.up);
        float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        followed.transform.position = Vector3.Lerp(followed.transform.position, targetPosition, k);
        followed.transform.rotation = Quaternion.Slerp(followed.transform.rotation, targetRotation, k);
    }
}
