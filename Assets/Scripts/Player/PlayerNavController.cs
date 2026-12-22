using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
[RequireComponent(typeof(PlayerStats))]
public class PlayerNavController : MonoBehaviour
{
    [Header("PlayerStats")]
    [SerializeField] private PlayerStats playerStats;

    // Navmesh movement options
    private Vector3 lastValidNavPos;
    private float sampleRadius = 1.5f;
    private float edgePadding = 0.15f;
    private int navMeshAreaMask = NavMesh.AllAreas;

    // Jump
    private bool isJumping;    
    private float verticalVelocity;
    private float verticalOffset;
    private float gravity = -20f;

    [Header("Input System")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference decoyAction;
    [SerializeField] private InputActionReference blockerAction;
    [SerializeField] private InputActionReference stealthAction;

    // Decoy
    public Transform activeDecoy;

    // Dynamic current Detection radius 
    public float CurrentDetectionRadius => playerStats.IsStealthActive ? playerStats.stealthDetectionRadius : playerStats.baseDetectionRadius;
    
    private void OnEnable()
    {
        moveAction?.action?.Enable();
        jumpAction?.action?.Enable();
        decoyAction?.action?.Enable();
        blockerAction?.action?.Enable();
        stealthAction?.action?.Enable();

        if (jumpAction != null) jumpAction.action.performed += OnJumpPerformed;
        if (decoyAction != null) decoyAction.action.performed += OnDecoyPerformed;
        if (blockerAction != null) blockerAction.action.performed += OnBlockerPerformed;
        if (stealthAction != null) stealthAction.action.performed += OnStealthPerformed;

        SnapToNavMesh(transform.position, snapTransform: true);
    }

    private void OnDisable()
    {
        if (jumpAction != null) jumpAction.action.performed -= OnJumpPerformed;
        if (decoyAction != null) decoyAction.action.performed -= OnDecoyPerformed;
        if (blockerAction != null) blockerAction.action.performed -= OnBlockerPerformed;
        if (stealthAction != null) stealthAction.action.performed -= OnStealthPerformed;

        moveAction?.action?.Disable();
        jumpAction?.action?.Disable();
        decoyAction?.action?.Disable();
        blockerAction?.action?.Disable();
        stealthAction?.action?.Disable();
    }

    private void Update()
    {
        // Get input vel
        Vector2 raw = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        Vector2 input = Vector2.ClampMagnitude(raw, 1f);

        Vector3 wishDir = transform.right * input.x + transform.forward * input.y;
        Vector3 currentNavPos = lastValidNavPos;
        Vector3 desiredPos = currentNavPos + wishDir * (playerStats.moveSpeed * Time.deltaTime);

        Vector3 nextNavPos = currentNavPos;

        if (wishDir.sqrMagnitude > 0.0001f)
        {
            // 1. Si hay borde o corte en el NavMesh, frena antes de caer
            if (NavMesh.Raycast(currentNavPos, desiredPos, out NavMeshHit edgeHit, navMeshAreaMask))
            {
                Vector3 toHit = edgeHit.position - currentNavPos;
                float safeDist = Mathf.Max(0f, toHit.magnitude - edgePadding);
                desiredPos = currentNavPos + toHit.normalized * safeDist;
            }

            // 2. Proyecta sobre la superficie navegable más cercana (rampas, escalones, islas)
            if (NavMesh.SamplePosition(desiredPos, out NavMeshHit sampleHit, sampleRadius, navMeshAreaMask))
            {
                nextNavPos = sampleHit.position;
                lastValidNavPos = nextNavPos;
            }
        }

        // 3. Salto opcional con reenganche al NavMesh al bajar
        if (isJumping)
        {
            verticalVelocity += gravity * Time.deltaTime;
            verticalOffset += verticalVelocity * Time.deltaTime;

            // Permite aterrizar en otra isla si hay NavMesh debajo
            if (verticalVelocity < 0f &&
                NavMesh.SamplePosition(transform.position, out NavMeshHit landHit, 0.6f, navMeshAreaMask) &&
                transform.position.y <= landHit.position.y + 0.05f)
            {
                nextNavPos = landHit.position;
                lastValidNavPos = nextNavPos;
                verticalOffset = 0f;
                verticalVelocity = 0f;
                isJumping = false;
            }
        }

        transform.position = nextNavPos + Vector3.up * verticalOffset;
    }

    // Apply Jump Action
    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (!playerStats.allowJump || isJumping) return;
        isJumping = true;
        verticalVelocity = Mathf.Sqrt(playerStats.jumpHeight * -2f * gravity);
    }

    // Apply Decoy Action (Señuelo)
    private void OnDecoyPerformed(InputAction.CallbackContext ctx)
    {
        if (playerStats.decoyPrefab == null) return;
        if (activeDecoy != null) Destroy(activeDecoy.gameObject);

        Vector3 spawnPos = lastValidNavPos + transform.forward * playerStats.placementDistance;
        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 2f, navMeshAreaMask))
            spawnPos = hit.position;

        activeDecoy = Instantiate(playerStats.decoyPrefab, spawnPos, Quaternion.identity).transform;
    }

    // Apply Blocker Action (Obstaculo)
    private void OnBlockerPerformed(InputAction.CallbackContext ctx)
    {
        if (playerStats.blockerPrefab == null) return;

        Vector3 origin = lastValidNavPos + Vector3.up * 1f + transform.forward * playerStats.placementDistance;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 5f, playerStats.placementMask))
        {
            Instantiate(playerStats.blockerPrefab, hit.point, Quaternion.identity);
        }
    }

    // Stealth Toggle
    private void OnStealthPerformed(InputAction.CallbackContext ctx) => playerStats.IsStealthActive = !playerStats.IsStealthActive;

    private void SnapToNavMesh(Vector3 origin, bool snapTransform)
    {
        if (NavMesh.SamplePosition(origin, out NavMeshHit hit, sampleRadius * 2f, navMeshAreaMask))
        {
            lastValidNavPos = hit.position;
            if (snapTransform) transform.position = hit.position;
        }
        else
        {
            lastValidNavPos = origin;
        }
    }
}