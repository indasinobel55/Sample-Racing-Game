using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TrackCheckpoint : MonoBehaviour
{
    [SerializeField] private int checkpointIndex;
    [SerializeField] private int totalCheckpoints = 4;
    [SerializeField] private bool isStartFinishLine;

    public void Setup(int index, int total, bool startFinishLine)
    {
        checkpointIndex = index;
        totalCheckpoints = total;
        isStartFinishLine = startFinishLine;
    }

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (RaceManager.Instance == null) return;

        RaceManager.Instance.RegisterCheckpoint(checkpointIndex, totalCheckpoints);

        if (isStartFinishLine && checkpointIndex == 0)
        {
            // Start line also kicks off the race on first pass.
            RaceManager.Instance.StartRace();
        }
    }
}
