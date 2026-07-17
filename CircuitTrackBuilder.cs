using UnityEngine;

/// <summary>
/// Builds a closed circuit from a CircuitDefinition at runtime or in the editor.
/// </summary>
public class CircuitTrackBuilder : MonoBehaviour
{
    [SerializeField] private CircuitDefinition circuit;
    [SerializeField] private Material roadMaterial;
    [SerializeField] private Material grassMaterial;
    [SerializeField] private Material barrierMaterial;
    [SerializeField] private Material startLineMaterial;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private int checkpointCount = 4;

    public CircuitDefinition Circuit => circuit;
    public Transform SpawnPoint => spawnPoint;

    public void BuildTrack()
    {
        if (circuit == null || circuit.centerlinePoints.Length < 3)
        {
            Debug.LogError("CircuitTrackBuilder requires a CircuitDefinition with at least 3 points.");
            return;
        }

        ClearChildren();

        CreateGround();
        CreateRoadMesh();
        CreateBarriers();
        CreateCheckpoints();
        CreateEnvironmentLighting();
        PositionSpawnPoint();
    }

    private void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(transform.GetChild(i).gameObject);
        }
    }

    private void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "GrassField";
        ground.transform.SetParent(transform, false);
        ground.transform.localScale = new Vector3(30f, 1f, 30f);
        ApplyMaterial(ground, grassMaterial, new Color(0.18f, 0.42f, 0.16f));
    }

    private void CreateRoadMesh()
    {
        Vector3[] points = circuit.centerlinePoints;
        GameObject roadRoot = new GameObject("RoadSurface");
        roadRoot.transform.SetParent(transform, false);

        for (int i = 0; i < points.Length; i++)
        {
            Vector3 current = points[i];
            Vector3 next = points[(i + 1) % points.Length];
            Vector3 direction = (next - current).normalized;
            if (direction.sqrMagnitude < 0.001f) continue;

            float length = Vector3.Distance(current, next);
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / circuit.segmentLength));

            for (int s = 0; s < segments; s++)
            {
                float t = s / (float)segments;
                Vector3 segmentCenter = Vector3.Lerp(current, next, t + 0.5f / segments);
                CreateRoadSegment(roadRoot.transform, segmentCenter, direction, circuit.segmentLength, i == 0 && s == 0);
            }
        }
    }

    private void CreateRoadSegment(Transform parent, Vector3 center, Vector3 forward, float length, bool isStartSegment)
    {
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = isStartSegment ? "StartLineSegment" : "RoadSegment";
        segment.transform.SetParent(parent, false);
        segment.transform.position = center + Vector3.up * 0.05f;
        segment.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        segment.transform.localScale = new Vector3(circuit.roadWidth, 0.12f, length);

        ApplyMaterial(segment, isStartSegment ? startLineMaterial : roadMaterial, isStartSegment ? Color.white : new Color(0.12f, 0.12f, 0.13f));
    }

    private void CreateBarriers()
    {
        Vector3[] points = circuit.centerlinePoints;
        GameObject barrierRoot = new GameObject("Barriers");
        barrierRoot.transform.SetParent(transform, false);

        for (int i = 0; i < points.Length; i++)
        {
            Vector3 current = points[i];
            Vector3 next = points[(i + 1) % points.Length];
            Vector3 direction = (next - current).normalized;
            if (direction.sqrMagnitude < 0.001f) continue;

            Vector3 right = Vector3.Cross(Vector3.up, direction).normalized;
            float length = Vector3.Distance(current, next);
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / circuit.segmentLength));

            for (int s = 0; s < segments; s++)
            {
                float t = s / (float)segments;
                Vector3 segmentCenter = Vector3.Lerp(current, next, t + 0.5f / segments);
                CreateBarrier(barrierRoot.transform, segmentCenter + right * (circuit.roadWidth * 0.5f + 0.4f), direction);
                CreateBarrier(barrierRoot.transform, segmentCenter - right * (circuit.roadWidth * 0.5f + 0.4f), direction);
            }
        }
    }

    private void CreateBarrier(Transform parent, Vector3 position, Vector3 forward)
    {
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.name = "Barrier";
        barrier.transform.SetParent(parent, false);
        barrier.transform.position = position + Vector3.up * circuit.barrierHeight * 0.5f;
        barrier.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        barrier.transform.localScale = new Vector3(0.5f, circuit.barrierHeight, circuit.segmentLength * 0.95f);
        ApplyMaterial(barrier, barrierMaterial, new Color(0.85f, 0.12f, 0.1f));
    }

    private void CreateCheckpoints()
    {
        Vector3[] points = circuit.centerlinePoints;
        int count = Mathf.Min(checkpointCount, points.Length);
        GameObject checkpointRoot = new GameObject("Checkpoints");
        checkpointRoot.transform.SetParent(transform, false);

        for (int i = 0; i < count; i++)
        {
            int pointIndex = Mathf.RoundToInt(i / (float)count * points.Length) % points.Length;
            Vector3 current = points[pointIndex];
            Vector3 next = points[(pointIndex + 1) % points.Length];
            Vector3 forward = (next - current).normalized;

            GameObject checkpoint = new GameObject($"Checkpoint_{i}");
            checkpoint.transform.SetParent(checkpointRoot.transform, false);
            checkpoint.transform.position = current + Vector3.up * 1.5f;
            checkpoint.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);

            BoxCollider trigger = checkpoint.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(circuit.roadWidth, 3f, 2f);

            TrackCheckpoint trackCheckpoint = checkpoint.AddComponent<TrackCheckpoint>();
            trackCheckpoint.Setup(i, count, i == 0);
        }
    }

    private void CreateEnvironmentLighting()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0015f;
        RenderSettings.fogColor = new Color(0.62f, 0.74f, 0.88f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.68f, 0.85f);
        RenderSettings.ambientEquatorColor = new Color(0.35f, 0.38f, 0.32f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.14f, 0.1f);
    }

    private void PositionSpawnPoint()
    {
        if (spawnPoint == null)
        {
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(transform, false);
            spawnPoint = spawn.transform;
        }

        Vector3 start = circuit.centerlinePoints[0];
        Vector3 next = circuit.centerlinePoints[1];
        spawnPoint.position = start + Vector3.up * 0.5f;
        spawnPoint.rotation = Quaternion.LookRotation((next - start).normalized, Vector3.up);
    }

    private static void ApplyMaterial(GameObject obj, Material material, Color fallbackColor)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer == null) return;

        if (material != null)
        {
            renderer.sharedMaterial = material;
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return;

        Material runtimeMaterial = new Material(shader);
        runtimeMaterial.color = fallbackColor;
        renderer.sharedMaterial = runtimeMaterial;
    }

    private static void DestroyImmediateSafe(UnityEngine.Object obj)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            DestroyImmediate(obj);
            return;
        }
#endif
        Destroy(obj);
    }
}
