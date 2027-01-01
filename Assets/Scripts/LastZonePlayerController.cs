using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LastZonePlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float sprintMultiplier = 1.35f;
    [SerializeField] private float jumpHeight = 1.25f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float rotationSpeed = 14f;

    private CharacterController controller;
    private Transform cameraTransform;
    private LastZonePlayerVitals vitals;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        vitals = GetComponent<LastZonePlayerVitals>();
    }

    public void SetCamera(Transform cameraTarget)
    {
        cameraTransform = cameraTarget;
    }

    private void Update()
    {
        if (vitals != null && vitals.IsEliminated)
        {
            if (controller.enabled) controller.enabled = false;
            return;
        }

        Vector2 moveInput = Application.isMobilePlatform
            ? LastZoneTouchControls.MoveInput
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 inputDirection = Vector3.ClampMagnitude(
            forward * moveInput.y + right * moveInput.x, 1f);
        float speed = moveSpeed;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!Application.isMobilePlatform && Input.GetKey(KeyCode.LeftShift))
            speed *= sprintMultiplier;
#endif
        Vector3 movement = inputDirection * speed;

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        bool jumpRequested = Application.isMobilePlatform
            ? LastZoneTouchControls.ConsumeJump()
            : Input.GetButtonDown("Jump");

        if (controller.isGrounded && jumpRequested)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        movement.y = verticalSpeed;
        controller.Move(movement * Time.deltaTime);

        if (inputDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(inputDirection), rotationSpeed * Time.deltaTime);
    }
}
