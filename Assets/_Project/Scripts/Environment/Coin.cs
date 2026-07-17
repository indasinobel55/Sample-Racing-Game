using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private float magnetSpeed = 15f;
    [SerializeField] private float magnetRange = 5f;

    private Transform playerTransform;
    private bool isBeingCollected = false;

    private void OnEnable()
    {
        isBeingCollected = false;
        if (playerTransform == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }
    }

    private void Update()
    {
        // 1. Rotate the coin in-place so it looks dynamic
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);

        if (playerTransform == null) return;

        // 2. Simple Magnet Logic: if player gets close, the coin smoothly flies to them
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        if (distanceToPlayer < magnetRange)
        {
            isBeingCollected = true;
        }

        if (isBeingCollected)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position + Vector3.up * 0.5f, magnetSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        // Add score to GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCoin();
        }

        // Deactivate coin (returns it to the pool gracefully)
        gameObject.SetActive(false);
    }
}