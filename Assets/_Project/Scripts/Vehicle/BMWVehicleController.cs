using UnityEngine;

/// <summary>
/// Wheel-collider vehicle tuned for a rear-wheel-drive BMW feel.
/// Assign your imported BMW mesh under Car Body and wheel meshes under Wheel Visuals.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BMWVehicleController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeftWheel;
    [SerializeField] private WheelCollider frontRightWheel;
    [SerializeField] private WheelCollider rearLeftWheel;
    [SerializeField] private WheelCollider rearRightWheel;

    [Header("Visual Wheels")]
    [SerializeField] private Transform frontLeftVisual;
    [SerializeField] private Transform frontRightVisual;
    [SerializeField] private Transform rearLeftVisual;
    [SerializeField] private Transform rearRightVisual;

    [Header("Drive (BMW RWD)")]
    [SerializeField] private float motorTorque = 2200f;
    [SerializeField] private float brakeTorque = 3200f;
    [SerializeField] private float maxSteerAngle = 32f;
    [SerializeField] private float maxSpeedKmh = 240f;
    [SerializeField] private AnimationCurve torqueCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.35f);

    [Header("Handling")]
    [SerializeField] private float downforce = 80f;
    [SerializeField] private float antiRoll = 9000f;
    [SerializeField] private float steerSpeed = 6f;
    [SerializeField] private Transform centerOfMass;

    private Rigidbody rb;
    private float steerInput;
    private float throttleInput;
    private float brakeInput;
    private float currentSteerAngle;

    public float CurrentSpeedKmh => rb != null ? rb.linearVelocity.magnitude * 3.6f : 0f;
    public float ThrottleInput => throttleInput;
    public float SteerInput => steerInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1450f;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.8f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (centerOfMass != null)
        {
            rb.centerOfMass = centerOfMass.localPosition;
        }
        else
        {
            rb.centerOfMass = new Vector3(0f, -0.35f, 0.1f);
        }

        ConfigureWheel(frontLeftWheel, 0.38f, true);
        ConfigureWheel(frontRightWheel, 0.38f, true);
        ConfigureWheel(rearLeftWheel, 0.4f, false);
        ConfigureWheel(rearRightWheel, 0.4f, false);
    }

    private void FixedUpdate()
    {
        ApplyDownforce();
        ApplyAntiRoll(frontLeftWheel, frontRightWheel);
        ApplyAntiRoll(rearLeftWheel, rearRightWheel);

        currentSteerAngle = Mathf.Lerp(
            currentSteerAngle,
            steerInput * maxSteerAngle,
            steerSpeed * Time.fixedDeltaTime
        );

        frontLeftWheel.steerAngle = currentSteerAngle;
        frontRightWheel.steerAngle = currentSteerAngle;

        float speedRatio = Mathf.Clamp01(CurrentSpeedKmh / maxSpeedKmh);
        float torqueMultiplier = torqueCurve.Evaluate(speedRatio);
        float appliedTorque = throttleInput * motorTorque * torqueMultiplier;

        rearLeftWheel.motorTorque = appliedTorque;
        rearRightWheel.motorTorque = appliedTorque;

        float brake = brakeInput * brakeTorque;
        frontLeftWheel.brakeTorque = brake;
        frontRightWheel.brakeTorque = brake;
        rearLeftWheel.brakeTorque = brake;
        rearRightWheel.brakeTorque = brake;

        if (Mathf.Approximately(throttleInput, 0f) && CurrentSpeedKmh > 2f)
        {
            const float coastBrake = 120f;
            frontLeftWheel.brakeTorque = coastBrake;
            frontRightWheel.brakeTorque = coastBrake;
            rearLeftWheel.brakeTorque = coastBrake;
            rearRightWheel.brakeTorque = coastBrake;
        }

        UpdateWheelVisual(frontLeftWheel, frontLeftVisual);
        UpdateWheelVisual(frontRightWheel, frontRightVisual);
        UpdateWheelVisual(rearLeftWheel, rearLeftVisual);
        UpdateWheelVisual(rearRightWheel, rearRightVisual);
    }

    public void SetDriveInput(float throttle, float steer, float brake)
    {
        throttleInput = Mathf.Clamp01(throttle);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
        brakeInput = Mathf.Clamp01(brake);
    }

    private static void ConfigureWheel(WheelCollider wheel, float radius, bool isFront)
    {
        if (wheel == null) return;

        wheel.radius = radius;
        wheel.suspensionDistance = 0.22f;
        wheel.forceAppPointDistance = 0f;

        JointSpring spring = wheel.suspensionSpring;
        spring.spring = isFront ? 42000f : 38000f;
        spring.damper = 4800f;
        spring.targetPosition = 0.45f;
        wheel.suspensionSpring = spring;

        WheelFrictionCurve forward = wheel.forwardFriction;
        forward.extremumSlip = 0.35f;
        forward.extremumValue = 1.2f;
        forward.asymptoteSlip = 0.85f;
        forward.asymptoteValue = 0.85f;
        forward.stiffness = isFront ? 1.6f : 1.35f;
        wheel.forwardFriction = forward;

        WheelFrictionCurve sideways = wheel.sidewaysFriction;
        sideways.extremumSlip = 0.28f;
        sideways.extremumValue = 1.15f;
        sideways.asymptoteSlip = 0.65f;
        sideways.asymptoteValue = 0.9f;
        sideways.stiffness = isFront ? 1.7f : 1.25f;
        wheel.sidewaysFriction = sideways;
    }

    private void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude, ForceMode.Force);
    }

    private void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        if (left == null || right == null) return;

        float travelLeft = GetWheelTravel(left);
        float travelRight = GetWheelTravel(right);
        float antiRollForce = (travelLeft - travelRight) * antiRoll;

        if (left.isGrounded)
        {
            rb.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
        }

        if (right.isGrounded)
        {
            rb.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
        }
    }

    private static float GetWheelTravel(WheelCollider wheel)
    {
        if (wheel.GetGroundHit(out WheelHit hit))
        {
            return (-wheel.transform.InverseTransformPoint(hit.point).y - wheel.radius) / wheel.suspensionDistance;
        }

        return 1f;
    }

    private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
    {
        if (wheel == null || visual == null) return;

        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.SetPositionAndRotation(position, rotation);
    }
}
