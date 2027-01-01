using UnityEngine;

public class LastZoneCamera : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float touchLookSensitivity = 0.12f;
    [SerializeField] private float minimumPitch = -8f;
    [SerializeField] private float maximumPitch = 38f;

    private Transform target;
    private float yaw;
    private float pitch = 12f;

    public void SetTarget(Transform player)
    {
        target = player;
        if (player != null) yaw = player.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (Application.isMobilePlatform)
        {
            Vector2 look = LastZoneTouchControls.ConsumeLookDelta();
            yaw += look.x * touchLookSensitivity;
            pitch = Mathf.Clamp(pitch - look.y * touchLookSensitivity, minimumPitch, maximumPitch);
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        else if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * 3f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2f, minimumPitch, maximumPitch);
        }
#endif

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        Vector3 lookTarget = target.position + Vector3.up * 1.2f;
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(lookTarget - transform.position),
            followSpeed * Time.deltaTime);
    }
}
