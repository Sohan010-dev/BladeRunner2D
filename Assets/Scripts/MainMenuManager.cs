using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject levelsPanel;
    public GameObject settingsPanel;

    public Slider volumeSlider;
    public Slider menuMusicSlider;
    public Slider uiSoundSlider;
    public AudioSource menuMusicSource;
    public AudioSource uiSoundSource;
    public AudioClip buttonClickClip;
    public float sceneLoadDelay = 0.12f;
    public Button[] levelButtons;
    private bool isLoadingScene = false; 

    void Start()
    {
        Time.timeScale = 1f;

        float savedVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        AudioListener.volume = savedVolume;
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        float savedMenuVolume = PlayerPrefs.GetFloat("MenuMusicVolume", 1f);
        if (menuMusicSource != null)
        {
            menuMusicSource.ignoreListenerVolume = true;
            menuMusicSource.volume = savedMenuVolume;
            menuMusicSource.loop = true;

            if (!menuMusicSource.isPlaying && menuMusicSource.clip != null)
                menuMusicSource.Play();
        }
        if(menuMusicSlider != null)
        {
            menuMusicSlider.value =savedMenuVolume;
            menuMusicSlider.onValueChanged.AddListener(SetMenuMusicVolume);
        }

        float savedUIVolume = PlayerPrefs.GetFloat("UISoundVolume", 1f);
        if (uiSoundSource != null)
        {
            uiSoundSource.ignoreListenerVolume = true;
            uiSoundSource.volume = savedUIVolume;
        }
        if (uiSoundSlider != null)
        {
            uiSoundSlider.value = savedUIVolume;
            uiSoundSlider.onValueChanged.AddListener(SetUISoundVolume);
        }

        // 2. Load unlocked levels (Level 1 is always unlocked by default)
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = levelNumber <= unlockedLevel;

            levelButtons[i].interactable = isUnlocked;

            // Optional: dim locked buttons so they clearly look locked
            Image btnImage = levelButtons[i].GetComponent<Image>();
            if (btnImage != null)
            {
                Color c = btnImage.color;
                c.a = isUnlocked ? 1f : 0.4f;
                btnImage.color = c;
            }
        }

        ShowMainPanel();
    }

    public void PlayButtonClick()
    {
        if (uiSoundSource != null && buttonClickClip != null)
            uiSoundSource.PlayOneShot(buttonClickClip);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
    }


    public void SetMenuMusicVolume(float value)
    {
        if (menuMusicSource != null)
            menuMusicSource.volume = value;

        PlayerPrefs.SetFloat("MenuMusicVolume", value);
        PlayerPrefs.Save();
    }

    public void SetUISoundVolume(float value)
    {
        if (uiSoundSource != null)
            uiSoundSource.volume = value;

        PlayerPrefs.SetFloat("UISoundVolume", value);
        PlayerPrefs.Save();
    }

    public void ShowMainPanel()
    {
        mainPanel.SetActive(true);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void ShowLevelsPanel()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void ShowSettingsPanel()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void PlayLatestUnlockedLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        int maxLevelIndex = SceneManager.sceneCountInBuildSettings - 1;
        int sceneToLoad = Mathf.Clamp(unlockedLevel, 1, maxLevelIndex);
        SceneManager.LoadScene(sceneToLoad);
    }

    public void LoadLevel(int buildIndex)
    {
        StopMenuMusic();
        SceneManager.LoadScene(buildIndex);
    }

    IEnumerator PlayClickAndLoadScene(int buildIndex)
    {
        isLoadingScene = true;
        PlayButtonClick();
        yield return new WaitForSecondsRealtime(sceneLoadDelay);
        StopMenuMusic();
        SceneManager.LoadScene(buildIndex);
    }

    private void StopMenuMusic()
    {
        if (menuMusicSource != null && menuMusicSource.isPlaying)
            menuMusicSource.Stop();
    }

    public void QuitGame()
    {
        StopMenuMusic();
        Debug.Log("Quit button clicked!");

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}