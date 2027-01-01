using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LastZonePlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpHeight = 1.3f;
    [SerializeField] private float gravity = -20f;
    private CharacterController controller;
    private Transform cameraTransform;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void SetCamera(Transform cameraTarget)
    {
        cameraTransform = cameraTarget;
    }

    private void Update()
    {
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
        Vector3 movement = inputDirection * moveSpeed;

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
                transform.rotation, Quaternion.LookRotation(inputDirection), 12f * Time.deltaTime);
    }
}
