using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyNavBrain : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator visualAnimator;

    [Header("Detection & Decoy")]
    [SerializeField] private Transform eyesOffset;
    [SerializeField] private float decoyOverrideRadius = 25f;
    [SerializeField] private float repathInterval = 0.2f;

    [Header("NavMeshLink Traversal")]
    [SerializeField] private float linkMoveSpeed = 6f;
    [SerializeField] private float linkArcHeight = 1.5f;

    // Private Components
    private NavMeshAgent agent;
    private EnemyStats stats;
    private PlayerNavController playerController;
    private PlayerStats playerStats;

    private float repathTimer;
    private bool traversingLink;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        stats = GetComponent<EnemyStats>();

        // Find Player
        ResolvePlayerReferences();
    }

    private void ResolvePlayerReferences()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        // Get player components once it's found
        playerController = playerObj.GetComponent<PlayerNavController>();
        playerStats = playerObj.GetComponent<PlayerStats>();
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        if(playerController == null || playerStats == null) ResolvePlayerReferences();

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
        float decoyRadius = stats != null ? stats.decoyOverrideRadius : 25f;

        // 1. Señuelo tiene prioridad si está dentro del rango
        if (playerController != null && playerController.activeDecoy != null)
        {
            float distDecoy = Vector3.Distance(eyesOffset.position, playerController.activeDecoy.position);
            if (distDecoy <= decoyRadius)
            {
                agent.SetDestination(playerController.activeDecoy.position);
                return;
            }
        }

        // 2. Jugador (respetando Sigilo desde PlayerStats si existe)
        if (playerStats != null)
        {
            // Get detection Radius (based on stealth)
            float detectionRadius = playerStats.IsStealthActive
                ? playerStats.stealthDetectionRadius
                : playerStats.baseDetectionRadius;

            
            // Check player in distance
            float distPlayer = Vector3.Distance(eyesOffset.position, playerStats.transform.position);
            if (distPlayer <= detectionRadius)
            {
                agent.SetDestination(playerStats.transform.position);
            }
        }
        else if (playerController != null)
        {
            float distPlayer = Vector3.Distance(eyesOffset.position, playerController.transform.position);
            if (distPlayer <= playerController.CurrentDetectionRadius)
            {
                agent.SetDestination(playerController.transform.position);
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