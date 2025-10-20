using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("=== GAME SETTINGS ===")]
    public int totalCoins = 10;
    public float gameTime = 0f;

    [Header("=== REFERENCES ===")]
    public UIManager uiManager;
    public PlayerController player;

    // Свойства
    public int CurrentScore { get; private set; }
    public float GameTime => gameTime;
    public int TotalCoins => totalCoins;

    // События
    public System.Action<int> OnScoreChanged;
    public System.Action OnGameWin;
    public System.Action OnGameOver;

    private bool isGameActive = true;

    void Start()
    {
        InitializeGame();
        FindReferences();
    }

    void InitializeGame()
    {
        CurrentScore = 0;
        gameTime = 0f;
        isGameActive = true;

        // Настройка курсора
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void FindReferences()
    {
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();

        if (player == null)
            player = FindObjectOfType<PlayerController>();

        // Находим все монеты на сцене
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
    }

    void Update()
    {
        if (!isGameActive) return;

        UpdateGameTime();
        CheckWinCondition();
    }

    void UpdateGameTime()
    {
        gameTime += Time.deltaTime;
    }

    public void AddScore(int points)
    {
        CurrentScore += points;
        CurrentScore = Mathf.Clamp(CurrentScore, 0, totalCoins);

        OnScoreChanged?.Invoke(CurrentScore);

        Debug.Log($"Score updated: {CurrentScore}");
    }

    void CheckWinCondition()
    {
        if (CurrentScore >= totalCoins)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log("Game Won! Time: " + gameTime);

        OnGameWin?.Invoke();

        if (uiManager != null)
            uiManager.ShowWinPanel();

        // Разблокируем курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void GameOver()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log("Game Over");

        OnGameOver?.Invoke();

        if (uiManager != null)
            uiManager.ShowGameOverPanel();

        // Разблокируем курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}