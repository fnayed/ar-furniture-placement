using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Жести для вибраного об'єкта:
//   тап — вибрати об'єкт; подвійний тап — наступний матеріал; потрійний — анімація;
//   один палець — перетягування по площині; два пальці — pinch (масштаб) або обертання навколо Y.
// Дотики по UI ігноруються. Pinch і обертання розрізняються за напрямком руху пальців (Vector2.Dot)
// і не змішуються до відпускання пальців.
public class GestureController : MonoBehaviour
{
    enum TwoFingerMode { Undecided, Pinch, Rotate }

    [SerializeField] Camera arCamera;
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] SelectionManager selection;
    [SerializeField] float dragThresholdPixels = 20f;
    [SerializeField] float gestureDecisionPixels = 12f;
    [SerializeField] float multiTapDelay = 0.3f;

    static readonly List<ARRaycastHit> planeHits = new List<ARRaycastHit>();

    bool touchStartedOverUI;
    bool dragging;
    bool touchStartedOnSelected;
    Vector2 touchStartPosition;
    TwoFingerMode twoFingerMode;
    Vector2 accumulatedRadial;
    int pendingTapCount;
    Coroutine pendingTap;

    void Update()
    {
        if (Input.touchCount == 1)
            HandleOneFinger(Input.GetTouch(0));
        else if (Input.touchCount == 2)
            HandleTwoFingers(Input.GetTouch(0), Input.GetTouch(1));
        else
            twoFingerMode = TwoFingerMode.Undecided;
    }

    void HandleOneFinger(Touch touch)
    {
        switch (touch.phase)
        {
            case TouchPhase.Began:
                touchStartedOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId);
                touchStartPosition = touch.position;
                dragging = false;
                var touched = ObjectUnder(touch.position);
                touchStartedOnSelected = touched != null && touched == selection.Selected;
                break;

            case TouchPhase.Moved:
                if (touchStartedOverUI || selection.Selected == null || selection.Selected.IsFollowingCamera)
                    return;
                if (!dragging && touchStartedOnSelected && (touch.position - touchStartPosition).magnitude > dragThresholdPixels)
                    dragging = true;
                if (dragging && raycastManager.Raycast(touch.position, planeHits, TrackableType.PlaneWithinPolygon))
                    selection.Selected.transform.position = planeHits[0].pose.position;
                break;

            case TouchPhase.Ended:
                if (!touchStartedOverUI && !dragging)
                    OnTap(touch);
                dragging = false;
                break;
        }
    }

    void OnTap(Touch touch)
    {
        var tapped = ObjectUnder(touch.position);
        if (tapped == null)
            return;
        selection.Select(tapped);

        // Чекаємо остаточний tapCount, щоб потрійний тап не спрацював спершу як подвійний
        pendingTapCount = touch.tapCount;
        if (pendingTap != null)
            StopCoroutine(pendingTap);
        pendingTap = StartCoroutine(ResolveTaps(tapped));
    }

    IEnumerator ResolveTaps(PlaceableObject target)
    {
        yield return new WaitForSeconds(multiTapDelay);
        if (pendingTapCount >= 3)
            target.ToggleAnimation();
        else if (pendingTapCount == 2)
            target.NextMaterial();
        pendingTap = null;
    }

    void HandleTwoFingers(Touch a, Touch b)
    {
        var target = selection.Selected;
        if (target == null)
            return;
        if (a.phase == TouchPhase.Began || b.phase == TouchPhase.Began)
        {
            touchStartedOverUI = EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(a.fingerId) || EventSystem.current.IsPointerOverGameObject(b.fingerId));
            twoFingerMode = TwoFingerMode.Undecided;
            accumulatedRadial = Vector2.zero;
            return;
        }
        if (touchStartedOverUI || (a.phase != TouchPhase.Moved && b.phase != TouchPhase.Moved))
            return;

        Vector2 prevA = a.position - a.deltaPosition, prevB = b.position - b.deltaPosition;
        Vector2 prevSeparation = prevB - prevA, separation = b.position - a.position;

        if (twoFingerMode == TwoFingerMode.Undecided)
        {
            // Рух пальців уздовж лінії між ними — pinch, поперек — обертання
            Vector2 relative = b.deltaPosition - a.deltaPosition;
            Vector2 direction = prevSeparation.normalized;
            float alongLine = Vector2.Dot(relative, direction);
            float acrossLine = Vector2.Dot(relative, new Vector2(-direction.y, direction.x));
            accumulatedRadial += new Vector2(Mathf.Abs(alongLine), Mathf.Abs(acrossLine));
            if (accumulatedRadial.magnitude < gestureDecisionPixels)
                return;
            twoFingerMode = accumulatedRadial.x > accumulatedRadial.y ? TwoFingerMode.Pinch : TwoFingerMode.Rotate;
        }

        if (twoFingerMode == TwoFingerMode.Pinch && prevSeparation.magnitude > 1f)
            target.ScaleBy(separation.magnitude / prevSeparation.magnitude);
        else if (twoFingerMode == TwoFingerMode.Rotate)
            target.RotateY(-Vector2.SignedAngle(prevSeparation, separation));
    }

    PlaceableObject ObjectUnder(Vector2 screenPosition)
    {
        var ray = arCamera.ScreenPointToRay(screenPosition);
        return Physics.Raycast(ray, out var hit, 30f) ? hit.collider.GetComponentInParent<PlaceableObject>() : null;
    }
}
