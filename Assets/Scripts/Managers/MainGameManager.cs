using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainGameManager : MonoBehaviour
{
    [Header("Enemy Manager")]
    [SerializeField] private EnemyManager enemyManager;

    public GameState CurrentState { get; private set; } = GameState.Playing;

   // Singletone
    public static MainGameManager mainGameManager { get; private set; }

    private void Awake()
    {
        if (mainGameManager != null && mainGameManager != this)
        {
            Destroy(gameObject);
            return;
        }
        mainGameManager = this;
    }

    private void OnEnable()
    {
        if (enemyManager != null) enemyManager.OnAllWavesCleared += HandleVictory;
    }

    private void OnDisable()
    {
        if (enemyManager != null) enemyManager.OnAllWavesCleared -= HandleVictory;
    }

    private void Start()
    {
        SetState(GameState.Playing);
        if (enemyManager != null)
            enemyManager.StartWaves();
    }

    // Handler for Game states
    public void TriggerGameOver()
    {
        if (CurrentState != GameState.Playing) return;
        SetState(GameState.GameOver);
    }

    private void HandleVictory()
    {
        if (CurrentState != GameState.Playing) return;
        SetState(GameState.Victory);
    }

    // Scene manager
    public void RestartLevel()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
    }
}