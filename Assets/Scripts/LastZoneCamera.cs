using UnityEngine;

public class LastZoneCamera : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float touchLookSensitivity = 0.12f;
    private Transform target;
    private float yaw;

    public void SetTarget(Transform player)
    {
        target = player;
        yaw = player.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (Application.isMobilePlatform)
        {
            yaw += LastZoneTouchControls.ConsumeLookDelta().x * touchLookSensitivity;
        }
        else if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * 3f;
        }

        Quaternion rotation = Quaternion.Euler(12f, yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position),
            followSpeed * Time.deltaTime);
    }
}
