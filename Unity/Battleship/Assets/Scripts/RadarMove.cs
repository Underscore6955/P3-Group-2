using UnityEngine;
using UnityEngine.InputSystem;

public class RadarMove : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField, Min(0.01f)] private float moveDuration = 1f;

    private bool movingToPointB;
    private bool isMoving;
    private float elapsed;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;

    private void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Assign both Point A and Point B on RadarMove.", this);
            enabled = false;
            return;
        }

        SetTransform(pointA);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            movingToPointB = !movingToPointB;
            startPosition = transform.position;
            startRotation = transform.rotation;
            startScale = transform.localScale;
            elapsed = 0f;
            isMoving = true;
        }

        if (!isMoving)
        {
            return;
        }

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / Mathf.Max(moveDuration, 0.01f));
        Transform destination = movingToPointB ? pointB : pointA;

        transform.position = Vector3.Lerp(startPosition, destination.position, progress);
        transform.rotation = Quaternion.Slerp(startRotation, destination.rotation, progress);
        transform.localScale = Vector3.Lerp(startScale, destination.localScale, progress);

        if (progress >= 1f)
        {
            isMoving = false;
        }
    }

    private void SetTransform(Transform target)
    {
        transform.position = target.position;
        transform.rotation = target.rotation;
        transform.localScale = target.localScale;
    }
}
