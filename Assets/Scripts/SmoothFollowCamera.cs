using UnityEngine;

public class SmoothFollowCamera : MonoBehaviour
{
    [Header("Target")]
    private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -10f);

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothTime = 0.18f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private bool lookAtTarget = true;

    [Header("Optional Framing")]
    [SerializeField] private float lookAheadDistance = 1.5f;
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float collisionRadius = 0.35f;

    private Vector3 currentVelocity;
    private Vector3 lastTargetPos;

    private void Awake()
    {
        // Find Player
        target = GameObject.FindGameObjectWithTag("Player").transform;

        if (target == null) return;
        lastTargetPos = target.position;
        transform.position = target.position + offset;
        if (lookAtTarget) transform.LookAt(target.position);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Adelanto ligero según el desplazamiento del jugador (útil en ruinas y pantanos)
        Vector3 targetDelta = target.position - lastTargetPos;
        lastTargetPos = target.position;
        Vector3 flatVel = new Vector3(targetDelta.x, 0f, targetDelta.z);
        Vector3 lookAhead = flatVel.sqrMagnitude > 0.0001f
            ? flatVel.normalized * lookAheadDistance
            : Vector3.zero;

        Vector3 desiredPos = target.position + offset + lookAhead;

        // Evita que la cámara se meta detrás de muros/islas en zonas cerradas
        if (collisionMask.value != 0)
        {
            Vector3 dir = desiredPos - target.position;
            float dist = dir.magnitude;
            if (dist > 0.001f && Physics.SphereCast(target.position, collisionRadius, dir.normalized, out RaycastHit hit, dist, collisionMask))
            {
                desiredPos = hit.point - dir.normalized * collisionRadius;
            }
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPos,
            ref currentVelocity,
            positionSmoothTime
        );

        if (lookAtTarget)
        {
            Vector3 lookPoint = target.position + Vector3.up * 1.2f;
            Quaternion targetRot = Quaternion.LookRotation(lookPoint - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }
}