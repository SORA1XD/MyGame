using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask groundMask;

    [Header("Grappling Hook")]
    [SerializeField] private GrapplingHook grapplingHook;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (grapplingHook == null)
            grapplingHook = GetComponent<GrapplingHook>();
    }

    private void Start()
    {
        transform.rotation = Quaternion.Euler(0f, 90f, 0f); // mirar hacia +X al inicio
    }

    private void Update()
    {
        if (GameInputs.Instance == null) return;

        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Movimiento solo si no está enganchado
        if (grapplingHook == null || !grapplingHook.IsGrappling)
        {
            Vector2 moveInput = GameInputs.Instance.MoveInput;
            Vector3 move = new Vector3(moveInput.x, 0f, 0f);
            controller.Move(move * moveSpeed * Time.deltaTime);

            // Rotación
            if (moveInput.x != 0)
            {
                Vector3 lookDirection = moveInput.x > 0 ? Vector3.right : Vector3.left;
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }

            // Salto
            if (GameInputs.Instance.JumpPressed && isGrounded)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            // Gravedad
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}