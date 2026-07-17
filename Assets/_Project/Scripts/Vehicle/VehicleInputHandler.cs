using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Central driver-input layer for the BMW vehicle. Gathers keyboard, gamepad and
/// on-screen touch input, smooths it, and forwards throttle / steer / brake to the
/// <see cref="BMWVehicleController"/>.
///
/// Works with any project "Active Input Handling" setting: the new Input System is
/// used when available and the legacy Input Manager is used as a fallback.
/// </summary>
[RequireComponent(typeof(BMWVehicleController))]
public class VehicleInputHandler : MonoBehaviour
{
    [Header("Touch Controls")]
    [Tooltip("Allow the on-screen steer buttons to turn the car.")]
    [SerializeField] private bool enableTouchSteering = true;
    [Tooltip("Multiplier applied to on-screen steering input.")]
    [SerializeField] private float touchSteerSensitivity = 1.4f;

    [Header("Response Tuning")]
    [Tooltip("How quickly steering reaches the requested direction (units/second).")]
    [SerializeField] private float steerResponse = 4.5f;
    [Tooltip("How quickly the throttle ramps toward the requested value (units/second).")]
    [SerializeField] private float throttleResponse = 5f;
    [Tooltip("How quickly the brake ramps toward the requested value (units/second).")]
    [SerializeField] private float brakeResponse = 8f;

    private BMWVehicleController vehicle;

    // Smoothed values sent to the vehicle each frame.
    private float throttle;
    private float steer;
    private float brake;

    // On-screen button state.
    private bool touchAccelerate;
    private bool touchBrake;
    private bool touchSteerLeft;
    private bool touchSteerRight;

    private void Awake()
    {
        vehicle = GetComponent<BMWVehicleController>();
    }

    private void Update()
    {
        if (vehicle == null) return;

        float targetThrottle = Mathf.Clamp01(ReadThrottle());
        float targetSteer = Mathf.Clamp(ReadSteer(), -1f, 1f);
        float targetBrake = Mathf.Clamp01(ReadBrake());

        throttle = Mathf.MoveTowards(throttle, targetThrottle, throttleResponse * Time.deltaTime);
        steer = Mathf.MoveTowards(steer, targetSteer, steerResponse * Time.deltaTime);
        brake = Mathf.MoveTowards(brake, targetBrake, brakeResponse * Time.deltaTime);

        vehicle.SetDriveInput(throttle, steer, brake);
    }

    private float ReadThrottle()
    {
        float value = touchAccelerate ? 1f : 0f;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed))
        {
            value = 1f;
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            value = Mathf.Max(value, gamepad.rightTrigger.ReadValue());
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            value = 1f;
        }
#endif

        return value;
    }

    private float ReadBrake()
    {
        float value = touchBrake ? 1f : 0f;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null &&
            (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed || keyboard.spaceKey.isPressed))
        {
            value = 1f;
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            value = Mathf.Max(value, gamepad.leftTrigger.ReadValue());
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.Space))
        {
            value = 1f;
        }
#endif

        return value;
    }

    private float ReadSteer()
    {
        float value = 0f;

        if (enableTouchSteering)
        {
            if (touchSteerLeft) value -= touchSteerSensitivity;
            if (touchSteerRight) value += touchSteerSensitivity;
        }

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) value -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) value += 1f;
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            value += gamepad.leftStick.x.ReadValue();
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) value -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) value += 1f;
#endif

        return value;
    }

    // --- Hooks for the on-screen touch buttons (wired up in DriveRushSetupMenu). ---

    public void OnAccelerate(bool pressed) => touchAccelerate = pressed;

    public void OnBrake(bool pressed) => touchBrake = pressed;

    public void OnSteerLeft(bool pressed) => touchSteerLeft = pressed;

    public void OnSteerRight(bool pressed) => touchSteerRight = pressed;
}
