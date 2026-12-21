using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyNavBrain : MonoBehaviour
{
    [Header("References")]
    private PlayerNavController player;
    [SerializeField] private Animator visualAnimator; // Opcional hasta tener el FBX

    [Header("Detection & Decoy")]
    [SerializeField] private float decoyOverrideRadius = 25f;
    [SerializeField] private float repathInterval = 0.2f;

    [Header("NavMeshLink Traversal")]
    [SerializeField] private float linkMoveSpeed = 6f;
    [SerializeField] private float linkArcHeight = 1.5f;

    private NavMeshAgent agent;
    private float repathTimer;
    private bool traversingLink;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // Find Player
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerNavController>();
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        if (agent.isOnOffMeshLink && !traversingLink)
        {
            StartCoroutine(TraverseLink());
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = repathInterval;
            UpdateDestination();
        }

        if (visualAnimator != null)
        {
            visualAnimator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    private void UpdateDestination()
    {
        // 1. Señuelo tiene prioridad si está dentro del rango
        if (player != null && player.ActiveDecoy != null)
        {
            float distDecoy = Vector3.Distance(transform.position, player.ActiveDecoy.position);
            if (distDecoy <= decoyOverrideRadius)
            {
                agent.SetDestination(player.ActiveDecoy.position);
                return;
            }
        }

        // 2. Jugador (respetando Sigilo vía CurrentDetectionRadius)
        if (player != null)
        {
            float distPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distPlayer <= player.CurrentDetectionRadius)
            {
                agent.SetDestination(player.transform.position);
            }
        }
    }

    private IEnumerator TraverseLink()
    {
        traversingLink = true;
        OffMeshLinkData data = agent.currentOffMeshLinkData;

        Vector3 startPos = agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * agent.baseOffset;

        float distance = Vector3.Distance(startPos, endPos);
        float duration = Mathf.Max(0.15f, distance / Mathf.Max(0.1f, linkMoveSpeed));
        float elapsed = 0f;

        if (visualAnimator != null) visualAnimator.SetTrigger("Jump");

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 pos = Vector3.Lerp(startPos, endPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * linkArcHeight;
            agent.transform.position = pos;
            yield return null;
        }

        agent.transform.position = endPos;
        agent.CompleteOffMeshLink();
        traversingLink = false;
    }
}