using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Race")]
    [SerializeField] private bool autoStartRaceOnPlay = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (autoStartRaceOnPlay && RaceManager.Instance != null)
        {
            // Race begins when the player crosses the first checkpoint.
        }
    }

    public void AddCoin()
    {
        // Legacy support for the old infinite-runner coin pickups.
    }

    public void RestartRace()
    {
        if (RaceManager.Instance != null)
        {
            RaceManager.Instance.RestartRace();
        }
    }
}
