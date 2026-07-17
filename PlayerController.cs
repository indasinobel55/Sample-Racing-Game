using UnityEngine;

/// <summary>
/// Legacy infinite-runner controller. Use BMWVehicleController for the racing sample.
/// </summary>
[System.Obsolete("Use BMWVehicleController for the high-end racing build.")]
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float initialForwardSpeed = 15f;
    [SerializeField] private float maxForwardSpeed = 40f;
    [SerializeField] private float speedIncreaseRate = 0.1f; // Speed increases per second
    [SerializeField] private float laneChangeSpeed = 12f;
    [SerializeField] private float maxHorizontalOffset = 6f; // Limits how far left/right the car can go

    [Header("Visual Juice")]
    [SerializeField] private Transform carModel;
    [SerializeField] private float maxTiltAngle = 15f;
    [SerializeField] private float tiltSpeed = 10f;

    private Rigidbody rb;
    private float currentForwardSpeed;
    private float horizontalInput;

    public float CurrentSpeed => currentForwardSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Ensure physics doesn't interfere with rotations we want to control manually
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = true;
    }

    private void Start()
    {
        currentForwardSpeed = initialForwardSpeed;
    }

    private void Update()
    {
        // Gather Input (Works for PC out-of-the-box)
#if UNITY_STANDALONE || UNITY_EDITOR
        horizontalInput = Input.GetAxisRaw("Horizontal");
#endif

        // Gradually increase forward speed over time
        if (currentForwardSpeed < maxForwardSpeed)
        {
            currentForwardSpeed += speedIncreaseRate * Time.deltaTime;
        }

        // Simple visual tilt for juicy driving feedback
        ApplyVisualTilt();
    }

    private void FixedUpdate()
    {
        // Calculate movement
        Vector3 currentPosition = rb.position;

        // Forward movement
        float forwardMovement = currentForwardSpeed * Time.fixedDeltaTime;

        // Lateral (Horizontal) movement
        float lateralMovement = horizontalInput * laneChangeSpeed * Time.fixedDeltaTime;
        float targetX = Mathf.Clamp(currentPosition.x + lateralMovement, -maxHorizontalOffset, maxHorizontalOffset);

        // Apply position via Rigidbody to maintain smooth collisions
        Vector3 targetPosition = new Vector3(targetX, currentPosition.y, currentPosition.z + forwardMovement);
        rb.MovePosition(targetPosition);
    }

    /// <summary>
    /// Public method to feed input from Mobile UI Buttons or Touch Joysticks.
    /// </summary>
    public void SetHorizontalInput(float input)
    {
        horizontalInput = Mathf.Clamp(input, -1f, 1f);
    }

    private void ApplyVisualTilt()
    {
        if (carModel == null) return;

        // Tilt the model on the Z-axis based on horizontal movement direction
        float targetTilt = -horizontalInput * maxTiltAngle;
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetTilt);
        carModel.localRotation = Quaternion.Slerp(carModel.localRotation, targetRotation, tiltSpeed * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
        // If we hit an object tagged "Obstacle", restart the level!
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("CRASH! Game Over!");

            // Reload the current scene to restart
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}