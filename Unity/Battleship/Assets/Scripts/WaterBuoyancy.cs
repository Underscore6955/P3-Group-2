using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WaterBuoyancy : MonoBehaviour
{
    [SerializeField] Transform[] floatPoints;
    [SerializeField] Renderer waterRenderer;
    [SerializeField, Min(0f)] float springStrength = 30f;
    [SerializeField, Range(0f, 2f)] float dampingRatio = 1f;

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

    void Start()
    {
        Material waterMaterial = waterRenderer.sharedMaterial;
        float waveAmplitude = waterMaterial.GetFloat(WaveAmplitudeId);
        float waveFrequency = waterMaterial.GetFloat(WaveFrequencyId);
        float waveSpeed = waterMaterial.GetFloat(WaveSpeedId);
        float heightOffset = 0f;

        foreach (Transform point in floatPoints)
            heightOffset += GetWaterSurfaceHeight(point.position, waveAmplitude, waveFrequency, waveSpeed) - point.position.y;

        body.position += Vector3.up * (heightOffset / floatPoints.Length);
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
            if (depth <= 0f) continue;

            float verticalForce = depth * springStrength -
                body.GetPointVelocity(point.position).y * dampingPerPoint;

            body.AddForceAtPosition(
                Vector3.up * verticalForce,
                point.position,
                ForceMode.Force
            );
        }
    }

    float GetWaterSurfaceHeight(Vector3 worldPosition, float waveAmplitude, float waveFrequency, float waveSpeed)
    {
        Transform waterTransform = waterRenderer.transform;
        Vector3 shaderPosition = waterTransform.InverseTransformPoint(worldPosition);
        float originalWaterY = waterTransform.TransformPoint(Vector3.zero).y;
        float waveOffset = waveAmplitude *
            Mathf.Sin(worldPosition.x * waveFrequency - Time.time * waveSpeed);

        return waterTransform.TransformPoint(new Vector3(
            shaderPosition.x,
            waveOffset - originalWaterY,
            shaderPosition.z
        )).y;
    }
}
