using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("=== UI REFERENCES ===")]
    public Text scoreText;
    public Text timerText;
    public Text finalTimeText;
    public Text finalScoreText;

    [Header("=== UI PANELS ===")]
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject controlsPanel;

    [Header("=== BUTTONS ===")]
    public Button restartButton;
    public Button mainMenuButton;
    public Button quitButton;
    public Button resumeButton;

    [Header("=== SETTINGS ===")]
    public bool showControlsOnStart = true;
    public float controlsHideDelay = 5f;

    // Ссылки
    private GameManager gameManager;

    void Start()
    {
        InitializeReferences();
        SetupButtons();
        InitializeUI();
    }

    void InitializeReferences()
    {
        gameManager = FindObjectOfType<GameManager>();

        // Автоматическое нахождение ссылок если не установлены
        if (scoreText == null)
            scoreText = GameObject.Find("ScoreText")?.GetComponent<Text>();
    }

    void SetupButtons()
    {
        // Кнопка рестарта
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        // Кнопка главного меню
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(LoadMainMenu);
        }

        // Кнопка выхода
        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }

        // Кнопка продолжения
        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(ResumeGame);
        }
    }

    void InitializeUI()
    {
        // Скрываем панели
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        // Настройка панели управления
        if (controlsPanel != null && showControlsOnStart)
        {
            controlsPanel.SetActive(true);
            StartCoroutine(HideControlsAfterDelay());
        }
    }

    void Update()
    {
        HandleInput();
        UpdateGameUI();
    }

    void HandleInput()
    {
        // Пауза по клавише Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // Переключение панели управления по H
        if (Input.GetKeyDown(KeyCode.H) && controlsPanel != null)
        {
            controlsPanel.SetActive(!controlsPanel.activeSelf);
        }
    }

    void UpdateGameUI()
    {
        if (gameManager != null)
        {
            // Обновление счета
            if (scoreText != null)
            {
                scoreText.text = $"Монеты: {gameManager.CurrentScore}/{gameManager.TotalCoins}";
            }

            // Обновление таймера
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(gameManager.GameTime / 60);
                int seconds = Mathf.FloorToInt(gameManager.GameTime % 60);
                timerText.text = $"Время: {minutes:00}:{seconds:00}";
            }
        }
    }

    public void ShowWinPanel()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);

            // Обновляем финальную статистику
            if (finalTimeText != null && gameManager != null)
            {
                int minutes = Mathf.FloorToInt(gameManager.GameTime / 60);
                int seconds = Mathf.FloorToInt(gameManager.GameTime % 60);
                finalTimeText.text = $"Время: {minutes:00}:{seconds:00}";
            }

            if (finalScoreText != null && gameManager != null)
            {
                finalScoreText.text = $"Собрано: {gameManager.CurrentScore}/{gameManager.TotalCoins}";
            }
        }
    }

    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    void TogglePause()
    {
        bool isPaused = !pausePanel.activeSelf;

        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }

        Time.timeScale = isPaused ? 0f : 1f;

        // Блокировка/разблокировка курсора
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    IEnumerator HideControlsAfterDelay()
    {
        yield return new WaitForSeconds(controlsHideDelay);
        if (controlsPanel != null)
            controlsPanel.SetActive(false);
    }

    // === КНОПКИ ===
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        // SceneManager.LoadScene("MainMenu");
        Debug.Log("Загрузка главного меню...");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}