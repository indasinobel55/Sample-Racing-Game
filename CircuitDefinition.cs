using UnityEngine;

[CreateAssetMenu(fileName = "CircuitDefinition", menuName = "DriveRush/Circuit Definition")]
public class CircuitDefinition : ScriptableObject
{
    [Header("Track Info")]
    public string trackName = "Coastal Circuit";
    public int recommendedLaps = 3;

    [Header("Layout")]
    public Vector3[] centerlinePoints =
    {
        new(0f, 0f, 0f),
        new(0f, 0f, 80f),
        new(35f, 0f, 120f),
        new(80f, 0f, 110f),
        new(110f, 0f, 70f),
        new(100f, 0f, 20f),
        new(60f, 0f, -20f),
        new(10f, 0f, -10f)
    };

    [Header("Dimensions")]
    public float roadWidth = 12f;
    public float segmentLength = 10f;
    public float barrierHeight = 1.2f;
}
