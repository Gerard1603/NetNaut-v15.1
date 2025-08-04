using UnityEngine;
using System;

public class PrefabMover : MonoBehaviour
{
    private Vector3 offset;
    [HideInInspector] public bool isDragging = false;
    public event Action OnDrag;
    public event Action OnStopDrag;
    public bool locked;

    // Define boundaries
    public static float minX = -4f;
    public static float maxX = 6f;
    public static float minY = -3f;
    public static float maxY = 3f;

    public void TryStartDragging(RaycastHit2D hit)
    {
        if (hit.collider != null && hit.transform == transform)
        {
            Vector3 inputPosition = hit.point;
            offset = transform.position - inputPosition;
            isDragging = true;
            OnDrag?.Invoke();
        }
    }

    public void MoveObject(Vector3 inputPosition)
    {
        if (!isDragging || locked) return;

        // Calculate the new position with offset
        Vector3 targetPosition = inputPosition + offset;

        // Clamp the target position within the boundaries
        float clampedX = Mathf.Clamp(targetPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(targetPosition.y, minY, maxY);

        // Set the object's position
        transform.position = new Vector3(clampedX, clampedY, targetPosition.z);
    }

    public void StopDragging()
    {
        if (isDragging)
        {
            isDragging = false;
            OnStopDrag?.Invoke();
        }
    }
}
