using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI lapText;
    [SerializeField] private TextMeshProUGUI lapTimeText;
    [SerializeField] private TextMeshProUGUI bestLapText;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Legacy (optional)")]
    [SerializeField] private TextMeshProUGUI coinText;

    private BMWVehicleController vehicle;

    private void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            vehicle = player.GetComponent<BMWVehicleController>();
        }

        if (RaceManager.Instance != null)
        {
            RaceManager.Instance.OnLapCompleted += HandleLapCompleted;
            RaceManager.Instance.OnRaceFinished += HandleRaceFinished;
        }
    }

    private void OnDestroy()
    {
        if (RaceManager.Instance != null)
        {
            RaceManager.Instance.OnLapCompleted -= HandleLapCompleted;
            RaceManager.Instance.OnRaceFinished -= HandleRaceFinished;
        }
    }

    private void Update()
    {
        if (vehicle != null && speedText != null)
        {
            speedText.text = $"{Mathf.RoundToInt(vehicle.CurrentSpeedKmh)} KM/H";
        }

        if (RaceManager.Instance != null)
        {
            if (lapText != null)
            {
                lapText.text = RaceManager.Instance.RaceFinished
                    ? "FINISHED"
                    : $"LAP {Mathf.Min(RaceManager.Instance.CurrentLap, RaceManager.Instance.TotalLaps)}/{RaceManager.Instance.TotalLaps}";
            }

            if (lapTimeText != null)
            {
                lapTimeText.text = FormatTime(RaceManager.Instance.CurrentLapTime);
            }

            if (bestLapText != null)
            {
                bestLapText.text = RaceManager.Instance.BestLapTime < float.MaxValue
                    ? $"BEST {FormatTime(RaceManager.Instance.BestLapTime)}"
                    : "BEST --:--.--";
            }
        }

        if (GameManager.Instance != null && coinText != null)
        {
            coinText.gameObject.SetActive(false);
        }
    }

    private void HandleLapCompleted(int lapNumber)
    {
        if (statusText != null)
        {
            statusText.text = $"LAP {lapNumber} COMPLETE";
        }
    }

    private void HandleRaceFinished()
    {
        if (statusText != null)
        {
            statusText.text = "RACE COMPLETE";
        }
    }

    private static string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remaining = seconds - minutes * 60f;
        return $"{minutes:00}:{remaining:00.00}";
    }
}
