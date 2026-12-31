using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D instance;

    public TextMeshProUGUI levelText;
    public GameObject pausePanel;
    public GameObject failPanel;

    public AudioClip dieSound;
    public AudioClip restartSound;
    public float restartDelay = 0.25f;

    private AudioSource audioSource;
    private bool isPaused = false;
    private bool isRestarting = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        audioSource = GetComponent<AudioSource>();
        AudioListener.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    void Start()
    {
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
        if (levelText != null)
            levelText.text = "LEVEL " + currentBuildIndex;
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
        if (audioSource != null && dieSound != null)
            audioSource.PlayOneShot(dieSound);

        Time.timeScale = 0f;
        if (failPanel != null)
            failPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        if (isRestarting) return;
        StartCoroutine(RestartAfterSound());
    }

    IEnumerator RestartAfterSound()
    {
        isRestarting = true;

        if (audioSource != null && restartSound !=null)
        {
            audioSource.PlayOneShot(restartSound);
            yield return new WaitForSecondsRealtime(restartDelay);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CompleteLevel()
    {
        Time.timeScale = 1f;
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentIndex + 1;

        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (nextSceneIndex > unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", nextSceneIndex);
            PlayerPrefs.Save();
        }

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale =1f;
        SceneManager.LoadScene(0);
    }
}
 