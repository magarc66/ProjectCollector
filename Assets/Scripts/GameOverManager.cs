using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public ScoreManager scoreManager;

    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text finalHighScoreText;

    public AudioSource backgroundMusic;

    private bool gameOverShown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        }

        if (scoreManager == null)
        {
            scoreManager = FindFirstObjectByType<ScoreManager>();

        }

        gameOverPanel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOverShown && playerHealth != null && playerHealth.IsDefeated)
        {
            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        gameOverShown = true;

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        finalScoreText.text = "SCORE: " + scoreManager.CurrentScore.ToString("D6");

        finalHighScoreText.text = "HI: " + scoreManager.HighScore.ToString("D6");

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Game Over screen displayed!");

    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }

}
