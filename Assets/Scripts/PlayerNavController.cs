using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerNavController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpHeight = 1.8f;
    [SerializeField] private float gravity = -20f;

    [Header("Stealth")]
    [SerializeField] private float baseDetectionRadius = 14f;
    [SerializeField] private float stealthDetectionRadius = 4f;

    [Header("Power-ups")]
    [SerializeField] private GameObject decoyPrefab;
    [SerializeField] private GameObject blockerPrefab;
    [SerializeField] private float placementDistance = 3f;
    [SerializeField] private LayerMask placementMask;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private bool stealthActive;
    private Transform activeDecoy;

    public float CurrentDetectionRadius => stealthActive ? stealthDetectionRadius : baseDetectionRadius;
    public Transform ActiveDecoy => activeDecoy;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        Move();
        HandlePowerUps();
    }

    private void Move()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move((move + verticalVelocity) * Time.deltaTime);
    }

    private void HandlePowerUps()
    {
        if (Input.GetKeyDown(KeyCode.Q)) SpawnDecoy();
        if (Input.GetKeyDown(KeyCode.E)) PlaceBlocker();
        if (Input.GetKeyDown(KeyCode.F)) stealthActive = !stealthActive;
    }

    private void SpawnDecoy()
    {
        if (decoyPrefab == null) return;
        if (activeDecoy != null) Destroy(activeDecoy.gameObject);

        Vector3 pos = transform.position + transform.forward * placementDistance;
        GameObject obj = Instantiate(decoyPrefab, pos, Quaternion.identity);
        activeDecoy = obj.transform;
    }

    private void PlaceBlocker()
    {
        if (blockerPrefab == null) return;

        Vector3 origin = transform.position + Vector3.up * 1f + transform.forward * placementDistance;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 5f, placementMask))
        {
            Instantiate(blockerPrefab, hit.point, Quaternion.identity);
        }
    }
}