using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Health playerHealth;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private bool isFinalRoom = false;

    private bool gameOverShown = false;
    private bool victoryShown = false;
    private bool isPaused = false;

    void Start()
    {
        // Знаходимо гравця в сцені автоматично
        if (playerHealth == null)
        {
            PlayerMovement playerObj = FindFirstObjectByType<PlayerMovement>();
            if (playerObj != null)
                playerHealth = playerObj.GetComponent<Health>();
        }

        // Якщо це фінальна кімната — слухаємо коли всі вороги мертві
        if (isFinalRoom && enemySpawner != null)
            enemySpawner.OnWaveCompleted += ShowVictory;
    }

    void OnDestroy()
    {
        if (enemySpawner != null)
            enemySpawner.OnWaveCompleted -= ShowVictory;
    }

    void Update()
    {
        if (gameOverShown || victoryShown) return;

        // Смерть гравця
        if (playerHealth == null || playerHealth.currentHP <= 0)
        {
            ShowGameOver();
            return;
        }

        // Esc — пауза
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();
    }

    void ShowGameOver()
    {
        gameOverShown = true;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void ShowVictory()
    {
        victoryShown = true;
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
        Time.timeScale = 0f;
        Debug.Log("ПЕРЕМОГА!");
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        if (isPaused) TogglePause();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        GameState.Reset(); // скидаємо HP при рестарті
        SceneManager.LoadScene("Room1");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        GameState.Reset();
        SceneManager.LoadScene("MainMenu");
    }
}