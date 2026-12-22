using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Main Player Stats")]
    public float moveSpeed = 7f;

    //
    [Header("Jump")]
    public bool allowJump = true;
    public float jumpHeight = 1.8f;

    //
    [Header("Stealth")]
    public bool IsStealthActive;
    public float baseDetectionRadius = 14f;
    public float stealthDetectionRadius = 4f;

    //
    [Header("Decoy Powerup")]
    public GameObject decoyPrefab;

    [Header("Blocker Powerup")]
    public GameObject blockerPrefab;

    [Header("Prefab Placement options")]
    public float placementDistance = 3f;
    public LayerMask placementMask;
}