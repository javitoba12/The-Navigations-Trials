using UnityEngine;
using UnityEngine.AI;

public class EnemyStats : MonoBehaviour
{
    [Header("Enemy Stats")]

    [Header("Detection & Decoy")]
    public float decoyOverrideRadius = 25f;
    public float repathInterval = 0.2f;

    [Header("NavMeshLink Config")]
    public float linkMoveSpeed = 6f;
    public float linkArcHeight = 1.5f;

    [Header("Combat / Lifecycle")]
    public int maxHealth = 10;
    public float fallKillY = -5f;

    private float currentHealth;
    private bool isDead;
    private EnemyManager ownerManager;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Initialize(EnemyManager manager)
    {
        ownerManager = manager;
    }

    private void Update()
    {
        if (!isDead && transform.position.y < fallKillY)
        {
            Die();
        }
    }

    // Damage dealer
    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (ownerManager != null)
            ownerManager.UnregisterEnemy(gameObject);

        Destroy(gameObject);
    }
}