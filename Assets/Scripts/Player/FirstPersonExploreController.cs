using UnityEngine;

/// <summary>
/// First-person movement foundation for exploring the village environment.
/// This controller intentionally contains movement and camera look only.
/// It has no weapon, damage, or combat functionality.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class FirstPersonExploreController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MobileArenaInput inputSource;
    [SerializeField] private Transform playerCamera;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5.2f;
    [SerializeField] private float jumpHeight = 1.15f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float rotationSmoothness = 18f;

    [Header("Camera")]
    [SerializeField] private float lookSensitivity = 1.0f;
    [SerializeField] private float minPitch = -78f;
    [SerializeField] private float maxPitch = 78f;

    private CharacterController character;
    private float verticalVelocity;
    private float pitch;

    public void Initialize(MobileArenaInput input, Transform cameraTransform)
    {
        inputSource = input;
        playerCamera = cameraTransform;
        pitch = 0f;
    }

    private void Awake()
    {
        character = GetComponent<CharacterController>();
        lookSensitivity = PlayerPrefs.GetFloat("SA_LookSensitivity", lookSensitivity);
        if (playerCamera != null)
            pitch = playerCamera.localEulerAngles.x;
    }

    private void Update()
    {
        if (inputSource == null || playerCamera == null)
            return;

        UpdateLook();
        UpdateMovement();
    }

    private void UpdateLook()
    {
        Vector2 look = inputSource.Look * lookSensitivity;
        Quaternion targetYaw = transform.rotation * Quaternion.Euler(0f, look.x, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetYaw,
            1f - Mathf.Exp(-rotationSmoothness * Time.deltaTime));

        pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateMovement()
    {
        Vector2 moveInput = Vector2.ClampMagnitude(inputSource.Move, 1f);
        Vector3 wishDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        wishDirection.y = 0f;
        wishDirection = Vector3.ClampMagnitude(wishDirection, 1f);

        if (character.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (character.isGrounded && inputSource.JumpPressed)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = wishDirection * walkSpeed;
        velocity.y = verticalVelocity;
        character.Move(velocity * Time.deltaTime);
    }
}
