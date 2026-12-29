using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D instance;

    public TextMeshProUGUI levelText;
    public GameObject pausePanel;
    public GameObject failPanel;

    private bool isPaused = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
        if (levelText != null)
            levelText.text = "LEVEL " + (currentBuildIndex + 1);
    }

    void Update()
    {
        // Press Escape or P to toggle Pause
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (failPanel != null && failPanel.activeSelf) return;

        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void LevelFailed()
    {
        Time.timeScale = 0f;
        if (failPanel != null)
            failPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CompleteLevel()
    {
        Time.timeScale = 1f;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // All levels completed: loop back to Level 1
            SceneManager.LoadScene(0);
        }
    }
}
 