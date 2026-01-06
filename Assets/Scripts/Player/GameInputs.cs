using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputs : MonoBehaviour
{
    public static GameInputs Instance { get; private set; }

    private InputSystem_Actions inputActions;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool GrapplePressed { get; private set; }

    // Acción para Grapple
    public System.Action<InputAction.CallbackContext> OnGrapple;

    public InputSystem_Actions InputActions => inputActions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        inputActions = new InputSystem_Actions();
        inputActions.Player.Enable();

        // Movimiento
        inputActions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        // Salto
        inputActions.Player.Jump.started += ctx => JumpPressed = true;
        inputActions.Player.Jump.canceled += ctx => JumpPressed = false;

        // Grapple
        inputActions.Player.Grapple.started += ctx => GrapplePressed = true;
        inputActions.Player.Grapple.canceled += ctx => GrapplePressed = false;


    }
}