using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WaterBuoyancy : MonoBehaviour
{
    const float GizmoForceScale = 0.15f;

    [SerializeField] Transform[] floatPoints;
    [SerializeField] Renderer waterRenderer;
    [SerializeField, Min(0f)] float springStrength = 30f;
    [SerializeField, Range(0f, 2f)] float dampingRatio = 1f;
    [SerializeField, Min(0f), Tooltip("Distance above the water where float points respond to the surface.")]
    float surfaceDampingDistance = 1.5f;

    [ContextMenu("Collect Float Points")]
    void CollectFloatPoints()
    {
        var list = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in transform)
            list.Add(child);
        floatPoints = list.ToArray();
    }

    static readonly int WaveAmplitudeId = Shader.PropertyToID("_Wave_Amplitude");
    static readonly int WaveFrequencyId = Shader.PropertyToID("_Wave_Frequency");
    static readonly int WaveSpeedId = Shader.PropertyToID("_Wave_Speed");

    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();

        if (waterRenderer == null)
        {
            Debug.LogError("Assign the water renderer to WaterBuoyancy.", this);
            enabled = false;
            return;
        }

        Material waterMaterial = waterRenderer.sharedMaterial;
        if (waterMaterial == null ||
            !waterMaterial.HasProperty(WaveAmplitudeId) ||
            !waterMaterial.HasProperty(WaveFrequencyId) ||
            !waterMaterial.HasProperty(WaveSpeedId))
        {
            Debug.LogError("The water renderer must use a material with _Wave_Amplitude, _Wave_Frequency, and _Wave_Speed properties.", this);
            enabled = false;
            return;
        }

        if (floatPoints == null || floatPoints.Length == 0)
        {
            Debug.LogError("Add at least one float point to WaterBuoyancy.", this);
            enabled = false;
            return;
        }

        foreach (Transform point in floatPoints)
        {
            if (point == null)
            {
                Debug.LogError("Assign every float point on WaterBuoyancy.", this);
                enabled = false;
                return;
            }
        }
    }

    void FixedUpdate()
    {
        Material waterMaterial = waterRenderer.sharedMaterial;
        float waveAmplitude = waterMaterial.GetFloat(WaveAmplitudeId);
        float waveFrequency = waterMaterial.GetFloat(WaveFrequencyId);
        float waveSpeed = waterMaterial.GetFloat(WaveSpeedId);
        float dampingPerPoint = 2f * dampingRatio *
            Mathf.Sqrt(springStrength * body.mass / floatPoints.Length);

        foreach (Transform point in floatPoints)
        {
            float surfaceY = GetWaterSurfaceHeight(point.position, waveAmplitude, waveFrequency, waveSpeed);

            float depth = surfaceY - point.position.y;
            if (depth < -surfaceDampingDistance) continue;

            float verticalForce = GetVerticalForce(
                point.position,
                surfaceY,
                dampingPerPoint,
                body,
                waveAmplitude,
                waveFrequency,
                waveSpeed
            );

            body.AddForceAtPosition(
                Vector3.up * verticalForce,
                point.position,
                ForceMode.Force
            );
        }
    }

    void OnDrawGizmos()
    {
        if (floatPoints == null)
            return;

        foreach (Transform point in floatPoints)
        {
            if (point == null)
                continue;

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(point.position, 0.28f);
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(point.position, 0.34f);
        }

        if (waterRenderer == null)
            return;

        Material waterMaterial = waterRenderer.sharedMaterial;
        if (waterMaterial == null ||
            !waterMaterial.HasProperty(WaveAmplitudeId) ||
            !waterMaterial.HasProperty(WaveFrequencyId) ||
            !waterMaterial.HasProperty(WaveSpeedId))
            return;

        float waveAmplitude = waterMaterial.GetFloat(WaveAmplitudeId);
        float waveFrequency = waterMaterial.GetFloat(WaveFrequencyId);
        float waveSpeed = waterMaterial.GetFloat(WaveSpeedId);
        Rigidbody currentBody = body != null ? body : GetComponent<Rigidbody>();
        float dampingPerPoint = currentBody != null && floatPoints.Length > 0
            ? 2f * dampingRatio * Mathf.Sqrt(springStrength * currentBody.mass / floatPoints.Length)
            : 0f;

        foreach (Transform point in floatPoints)
        {
            if (point == null)
                continue;

            float surfaceY = GetWaterSurfaceHeight(point.position, waveAmplitude, waveFrequency, waveSpeed);
            if (surfaceY - point.position.y < -surfaceDampingDistance)
                continue;

            float verticalForce = GetVerticalForce(
                point.position,
                surfaceY,
                dampingPerPoint,
                currentBody,
                waveAmplitude,
                waveFrequency,
                waveSpeed
            );
            Vector3 force = Vector3.up * verticalForce;
            if (force.sqrMagnitude <= 0f)
                continue;

            Vector3 direction = force.normalized;
            Vector3 end = point.position + direction * Mathf.Clamp(force.magnitude * GizmoForceScale, 0.5f, 4f);
            Gizmos.color = new Color(1f, 0.35f, 0f);
            Gizmos.DrawLine(point.position, end);
            Gizmos.DrawLine(end, end - direction * 0.35f + Vector3.right * 0.18f);
            Gizmos.DrawLine(end, end - direction * 0.35f - Vector3.right * 0.18f);
        }
    }

    float GetVerticalForce(
        Vector3 pointPosition,
        float surfaceY,
        float dampingPerPoint,
        Rigidbody currentBody,
        float waveAmplitude,
        float waveFrequency,
        float waveSpeed)
    {
        float depth = surfaceY - pointPosition.y;
        Vector3 pointVelocity = currentBody != null ? currentBody.GetPointVelocity(pointPosition) : Vector3.zero;
        Transform waterTransform = waterRenderer.transform;
        Vector3 localPoint = waterTransform.InverseTransformPoint(pointPosition);
        Vector3 basePosition = waterTransform.TransformPoint(new Vector3(localPoint.x, 0f, localPoint.z));
        float wavePhase = (basePosition.x + basePosition.z) * waveFrequency - Time.time * waveSpeed;
        float verticalScale = waterTransform.TransformVector(Vector3.up).y;
        float surfaceVelocity = verticalScale * waveAmplitude * Mathf.Cos(wavePhase) *
            (waveFrequency * (pointVelocity.x + pointVelocity.z) - waveSpeed);
        float relativeVerticalVelocity = pointVelocity.y - surfaceVelocity;
        float dampingWeight = depth >= 0f || surfaceDampingDistance <= 0f
            ? 1f
            : Mathf.Clamp01(1f + depth / surfaceDampingDistance);
        float buoyancyForce = depth * springStrength * dampingWeight;

        return buoyancyForce - relativeVerticalVelocity * dampingPerPoint * dampingWeight;
    }

    float GetWaterSurfaceHeight(Vector3 worldPosition, float waveAmplitude, float waveFrequency, float waveSpeed)
    {
        Transform waterTransform = waterRenderer.transform;
        Vector3 localPosition = waterTransform.InverseTransformPoint(worldPosition);
        Vector3 basePosition = waterTransform.TransformPoint(new Vector3(localPosition.x, 0f, localPosition.z));
        float waveOffset = waveAmplitude *
            Mathf.Sin((basePosition.x + basePosition.z) * waveFrequency - Time.time * waveSpeed);

        return waterTransform.TransformPoint(new Vector3(localPosition.x, waveOffset, localPosition.z)).y;
    }
}
