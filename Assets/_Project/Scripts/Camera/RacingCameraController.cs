using UnityEngine;

/// <summary>
/// Cinematic chase camera tuned for circuit racing.
/// </summary>
public class RacingCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new(0f, 3.2f, -7.5f);
    [SerializeField] private float followSmooth = 0.12f;
    [SerializeField] private float lookAheadDistance = 4f;
    [SerializeField] private float speedShakeAmount = 0.04f;

    private Vector3 velocity;
    private BMWVehicleController vehicle;

    private void LateUpdate()
    {
        if (target == null) return;

        if (vehicle == null)
        {
            vehicle = target.GetComponent<BMWVehicleController>();
        }

        Vector3 desiredPosition = target.TransformPoint(offset);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, followSmooth);

        Vector3 lookTarget = target.position + target.forward * lookAheadDistance + Vector3.up * 1.2f;
        Quaternion lookRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);

        if (vehicle != null && speedShakeAmount > 0f)
        {
            float shake = Mathf.Clamp01(vehicle.CurrentSpeedKmh / 180f) * speedShakeAmount;
            transform.position += Random.insideUnitSphere * shake;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        vehicle = newTarget != null ? newTarget.GetComponent<BMWVehicleController>() : null;
    }
}
