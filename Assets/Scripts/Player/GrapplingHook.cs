using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

[RequireComponent(typeof(CharacterController))]
public class GrapplingHook : MonoBehaviour
{
    [Header("Hook Settings")]
    public float maxDistance = 15f;
    public float hookSpeed = 15f;
    public LayerMask grappleLayer;
    public Transform hookOrigin;
    public LineRenderer lineRenderer;
    public GameObject hookPrefab;
    public float playerWeight = 10f;
    public float jumpHeight = 2f; // salto normal del player

    [Header("Swing Settings")]
    public float swingGravity = -9.81f;
    public float swingSpeed = 8f;

    [Header("Swing Momentum")]
    public float swingAcceleration = 20f;
    public float swingDamping = 0.98f;

    [Header("Swing Jump")]
    public float swingJumpMultiplier = 1.5f;

    private CharacterController controller;
    private GameObject currentHookInstance;
    private Vector3 hookDirection;
    private bool isGrappling = false;
    private bool playerTravelsToGrapplePoint = false;
    private Vector3 grapplePoint;
    private Vector3 velocity;
    private bool isHookButtonHeld = false;
    private Transform grappleTarget;
    private bool isSwinging = false;
    private Vector3 swingPoint;
    private float ropeLength;
    private float swingVelocityX = 0f;

    public bool IsGrappling => isGrappling;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.enabled = false;
        }

        if (hookOrigin == null)
            hookOrigin = transform;
    }

    private void Update()
    {
        if (GameInputs.Instance == null) return;

        // Input: mantener presionado para lanzar, soltar para cortar
        if (GameInputs.Instance.GrapplePressed)
        {
            if (!isHookButtonHeld)
            {
                isHookButtonHeld = true;
                LaunchHook();
            }
        }
        else
        {
            if (isHookButtonHeld)
            {
                isHookButtonHeld = false;
                StopGrapple();
            }
        }

        // Movimiento del gancho mientras viaja
        if (currentHookInstance != null && !isGrappling)
        {
            currentHookInstance.transform.position += hookDirection * hookSpeed * Time.deltaTime;
            float rayDistance = hookSpeed * Time.deltaTime + 0.05f;

            if (Physics.Raycast(currentHookInstance.transform.position, hookDirection, out RaycastHit hit, rayDistance, grappleLayer))
            {
                grapplePoint = hit.point;
                isGrappling = true;
                lineRenderer.enabled = true;

                // Determinar si es enemigo o swing point
                Enemy ew = hit.collider.GetComponent<Enemy>();
                if (ew != null)
                {
                    if (playerWeight > ew.weight)
                    {
                        ew.StartBeingPulled(transform);
                        playerTravelsToGrapplePoint = false;
                        grappleTarget = ew.transform;
                        isSwinging = false;
                    }
                    else
                    {
                        playerTravelsToGrapplePoint = true;
                        grappleTarget = null;
                        isSwinging = false;
                    }
                }
                else if (hit.collider.CompareTag("SwingPoint"))
                {
                    isSwinging = true;
                    swingPoint = hit.point;
                    ropeLength = Vector3.Distance(transform.position, swingPoint);
                    isGrappling = true;
                    playerTravelsToGrapplePoint = false;
                    grappleTarget = null;
                }
                else
                {
                    playerTravelsToGrapplePoint = true;
                    grappleTarget = null;
                    isSwinging = false;
                }

                Destroy(currentHookInstance);
            }
            else if (Vector3.Distance(hookOrigin.position, currentHookInstance.transform.position) > maxDistance)
            {
                Destroy(currentHookInstance);
            }
        }

        // Movimiento mientras player viaja al punto
        if (isGrappling && playerTravelsToGrapplePoint)
        {
            Vector2 input = GameInputs.Instance.MoveInput;
            Vector3 horizontalMove = transform.right * input.x * swingSpeed * Time.deltaTime;
            horizontalMove.z = 0;

            velocity.y += swingGravity * Time.deltaTime;

            Vector3 toGrapple = grapplePoint - transform.position;
            toGrapple.z = 0;
            float distanceThisFrame = hookSpeed * Time.deltaTime;

            if (toGrapple.magnitude <= distanceThisFrame)
            {
                controller.Move(toGrapple + horizontalMove);
                StopGrapple();

                Vector3 pos = transform.position;
                pos.z = 0;
                transform.position = pos;
            }
            else
            {
                controller.Move(toGrapple.normalized * distanceThisFrame + horizontalMove + velocity * Time.deltaTime);
            }

            lineRenderer.SetPosition(0, hookOrigin.position);
            lineRenderer.SetPosition(1, grappleTarget != null ? grappleTarget.position : grapplePoint);

            if (toGrapple.magnitude < 0.5f)
                playerTravelsToGrapplePoint = false;
        }
        // Movimiento tipo péndulo
        else if (isSwinging)
        {
            Vector2 input = GameInputs.Instance.MoveInput;

            // Saltar desde el swing
            if (GameInputs.Instance.JumpPressed)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * swingGravity);
                velocity.x = swingVelocityX * swingJumpMultiplier;
                StopGrapple();
            }

            Vector3 dir = transform.position - swingPoint;
            dir.z = 0;
            dir = dir.normalized * ropeLength;

            // Gravedad
            velocity.y += swingGravity * Time.deltaTime;

            // Momentum horizontal
            swingVelocityX += input.x * swingAcceleration * Time.deltaTime;
            swingVelocityX *= swingDamping;

            dir.x += swingVelocityX * Time.deltaTime;

            Vector3 newPos = swingPoint + dir;
            newPos.z = 0;

            controller.Move(newPos - transform.position + velocity * Time.deltaTime);

            lineRenderer.SetPosition(0, hookOrigin.position);
            lineRenderer.SetPosition(1, swingPoint);
        }
        else
        {
            velocity = Vector3.zero;
        }
    }

    private void LaunchHook()
    {
        if (currentHookInstance != null) return;

        if (hookPrefab != null)
        {
            currentHookInstance = Instantiate(hookPrefab, hookOrigin.position, Quaternion.identity);

            Vector3 dir = Vector3.right;
            Vector2 input = GameInputs.Instance.MoveInput;
            if (input.sqrMagnitude > 0.1f)
                dir = new Vector3(input.x, input.y, 0f).normalized;
            else
                dir = transform.forward;

            hookDirection = dir;
        }
        else
        {
            Debug.LogWarning("hookPrefab no está asignado");
        }
    }

    public void StopGrapple()
    {
        isGrappling = false;
        playerTravelsToGrapplePoint = false;
        isSwinging = false;
        grappleTarget = null;
        swingVelocityX = 0f;
        lineRenderer.enabled = false;

        foreach (var e in Enemy.AllEnemies)
            e.StopBeingPulled();

        if (currentHookInstance != null)
        {
            Destroy(currentHookInstance);
            currentHookInstance = null;
        }

        velocity = Vector3.zero;
    }
}
