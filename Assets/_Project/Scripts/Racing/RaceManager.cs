using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance { get; private set; }

    [Header("Race Rules")]
    [SerializeField] private int totalLaps = 3;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float wrongWayGraceSeconds = 2f;

    public int TotalLaps => totalLaps;
    public int CurrentLap { get; private set; } = 1;
    public float CurrentLapTime { get; private set; }
    public float BestLapTime { get; private set; } = float.MaxValue;
    public float RaceTime { get; private set; }
    public bool RaceStarted { get; private set; }
    public bool RaceFinished { get; private set; }

    public event Action<int> OnLapCompleted;
    public event Action OnRaceFinished;

    private int nextCheckpointIndex;
    private float wrongWayTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (!RaceStarted || RaceFinished) return;

        CurrentLapTime += Time.deltaTime;
        RaceTime += Time.deltaTime;
    }

    public void StartRace()
    {
        if (RaceStarted) return;

        RaceStarted = true;
        CurrentLap = 1;
        CurrentLapTime = 0f;
        RaceTime = 0f;
        nextCheckpointIndex = 0;
    }

    public void RegisterCheckpoint(int checkpointIndex, int totalCheckpoints)
    {
        if (RaceFinished) return;

        if (!RaceStarted)
        {
            StartRace();
        }

        if (checkpointIndex != nextCheckpointIndex)
        {
            wrongWayTimer += Time.deltaTime;
            if (wrongWayTimer >= wrongWayGraceSeconds)
            {
                Debug.Log("Wrong way — follow the checkpoint arrows.");
            }

            return;
        }

        wrongWayTimer = 0f;
        nextCheckpointIndex++;

        if (nextCheckpointIndex >= totalCheckpoints)
        {
            CompleteLap();
        }
    }

    private void CompleteLap()
    {
        if (CurrentLapTime < BestLapTime)
        {
            BestLapTime = CurrentLapTime;
        }

        OnLapCompleted?.Invoke(CurrentLap);
        CurrentLapTime = 0f;
        nextCheckpointIndex = 0;
        CurrentLap++;

        if (CurrentLap > totalLaps)
        {
            FinishRace();
        }
    }

    private void FinishRace()
    {
        RaceFinished = true;
        OnRaceFinished?.Invoke();
    }

    public void RestartRace()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public Vector3 GetSpawnPosition()
    {
        return spawnPoint != null ? spawnPoint.position : Vector3.zero;
    }

    public Quaternion GetSpawnRotation()
    {
        return spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
    }
}
