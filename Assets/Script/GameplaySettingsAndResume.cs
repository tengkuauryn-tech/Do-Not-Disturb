using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;

[DefaultExecutionOrder(-50)]
public class GameplaySettingsAndResume : MonoBehaviour
{
    public static GameplaySettingsAndResume Instance;

    [System.Serializable]
    public struct SoundItem
    {
        public string soundName;
        public AudioClip clip;
    }

    [Header("UI Panels & Buttons")]
    public GameObject settingsPanel;
    public Button openSettingsButton;
    public Button closeSettingsButton;
    public Button exitToMainMenuButton;

    [Header("Audio Sliders & Channels")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public AudioSource bgmSource;
    public AudioSource ambienceSource;
    public AudioSource sfxSource;

    [Header("Audio Mixing Balance")]
    [Range(0.05f, 1f)] public float bgmMaxMultiplier = 0.22f;
    [Range(0.05f, 1f)] public float ambienceMaxMultiplier = 0.15f;

    [Header("Library Semua SFX")]
    public List<SoundItem> sfxLibrary = new List<SoundItem>();

    [Header("Scene Navigation & Resume")]
    public string mainMenuSceneName = "MainMenu";
    public GameObject statusPanel;
    public Image blackOverlay;
    public PrologManager prologManager;
    public Week1Manager week1Manager;
    public Week2Manager week2Manager;
    public Week3Manager week3Manager;
    public Week4Manager week4Manager;
    public Week5Manager week5Manager;
    public Week6Manager week6Manager;
    public Week7Manager week7Manager;

    private const string BGM_KEY = "DND_BGM_Volume";
    private const string SFX_KEY = "DND_SFX_Volume";

    private bool isInGameplayWeeks = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (sfxSource != null) sfxSource.spatialBlend = 0f;

        if (SaveManager.isContinuingGame)
        {
            int targetWeek = (SaveManager.Instance != null && SaveManager.Instance.HasSaveData())
                ? SaveManager.Instance.GetSavedWeek()
                : 1;

            if (targetWeek >= 2)
            {
                DisableEarlyManagers();
            }
        }
    }

    private void Start()
    {
        float savedBgm = PlayerPrefs.GetFloat(BGM_KEY, 1f);
        float savedSfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        if (bgmSlider != null)
        {
            bgmSlider.value = savedBgm;
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfx;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        SetBGMVolume(savedBgm);
        SetSFXVolume(savedSfx);

        if (openSettingsButton != null)
        {
            openSettingsButton.onClick.RemoveAllListeners();
            openSettingsButton.onClick.AddListener(OpenSettings);
        }
        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.RemoveAllListeners();
            closeSettingsButton.onClick.AddListener(CloseSettings);
        }
        if (exitToMainMenuButton != null)
        {
            exitToMainMenuButton.onClick.RemoveAllListeners();
            exitToMainMenuButton.onClick.AddListener(BackToMainMenu);
        }

        // --- CEK CONTINUE GAME ---
        if (SaveManager.isContinuingGame)
        {
            if (SaveManager.Instance != null && SaveManager.Instance.HasSaveData())
            {
                SaveManager.Instance.ApplySavedDataToStatManager();
                int targetWeek = SaveManager.Instance.GetSavedWeek();
                Debug.Log($"[Resume] Berhasil Continue langsung ke Week {targetWeek}");

                if (targetWeek == 1)
                {
                    SetGameplayHudActive(false);
                    return;
                }

                DisableEarlyManagers();
                PrepareGlobalDialogForResume();

                if (blackOverlay != null)
                {
                    blackOverlay.color = new Color(0f, 0f, 0f, 0f);
                    blackOverlay.gameObject.SetActive(false);
                }

                SetGameplayHudActive(false);

                switch (targetWeek)
                {
                    case 2:
                        if (week2Manager != null) { week2Manager.enabled = true; week2Manager.StartWeek2(); }
                        break;
                    case 3:
                        if (week3Manager != null) { week3Manager.enabled = true; week3Manager.StartWeek3(); }
                        break;
                    case 4:
                        if (week4Manager != null) { week4Manager.enabled = true; week4Manager.StartWeek4(); }
                        break;
                    case 5:
                        if (week5Manager != null) { week5Manager.enabled = true; week5Manager.StartWeek5(); }
                        break;
                    case 6:
                        if (week6Manager != null) { week6Manager.enabled = true; week6Manager.StartWeek6(); }
                        break;
                    case 7:
                        if (week7Manager != null) { week7Manager.enabled = true; week7Manager.StartWeek7Auto(); }
                        break;
                }
            }
            else
            {
                SetGameplayHudActive(false);
                return;
            }

            SaveManager.isContinuingGame = false;
            return;
        }

        SetGameplayHudActive(false);
    }

    private void DisableEarlyManagers()
    {
        if (prologManager != null)
        {
            prologManager.StopAllCoroutines();
            if (prologManager.week1TitleText != null) prologManager.week1TitleText.gameObject.SetActive(false);
            if (prologManager.prologSection != null) prologManager.prologSection.SetActive(false);
            prologManager.enabled = false;
        }

        if (week1Manager != null)
        {
            week1Manager.StopAllCoroutines();
            week1Manager.enabled = false;
        }
    }

    private void PrepareGlobalDialogForResume()
    {
        GameObject dialogBox = null;
        if (week6Manager != null && week6Manager.dialogBoxObject != null)
            dialogBox = week6Manager.dialogBoxObject;
        else if (week3Manager != null && week3Manager.dialogBoxObject != null)
            dialogBox = week3Manager.dialogBoxObject;

        if (dialogBox != null)
        {
            // Pastikan parent GLOBAL UI nyala
            Transform p = dialogBox.transform.parent;
            while (p != null)
            {
                if (!p.gameObject.activeSelf) p.gameObject.SetActive(true);
                p = p.parent;
            }

            // Kembalikan CanvasGroup alpha = 1 agar saat Week 6/7 memanggil SetActive(true), dialog langsung terlihat
            CanvasGroup cg = dialogBox.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }

            dialogBox.SetActive(false);
        }

        if (week3Manager != null && week3Manager.invisibleTapButton != null)
        {
            week3Manager.invisibleTapButton.gameObject.SetActive(false);
        }
    }

    public void SetGameplayHudActive(bool active)
    {
        isInGameplayWeeks = active;
        if (statusPanel != null && statusPanel.activeSelf != active)
            statusPanel.SetActive(active);
        if (openSettingsButton != null && openSettingsButton.gameObject.activeSelf != active)
            openSettingsButton.gameObject.SetActive(active);
    }

    public void SetBGMVolume(float volume)
    {
        if (bgmSource != null) bgmSource.volume = volume * bgmMaxMultiplier;
        if (ambienceSource != null) ambienceSource.volume = volume * ambienceMaxMultiplier;
        PlayerPrefs.SetFloat(BGM_KEY, volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null) sfxSource.volume = volume;
        PlayerPrefs.SetFloat(SFX_KEY, volume);
        PlayerPrefs.Save();
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null) bgmSource.Stop();
    }

    public void PlayAmbience(AudioClip clip)
    {
        if (ambienceSource == null) return;
        if (clip == null) { ambienceSource.Stop(); ambienceSource.clip = null; return; }
        if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;
        ambienceSource.clip = clip;
        ambienceSource.loop = true;
        ambienceSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, 1.3f);
        }
    }

    public void PlaySFXByName(string soundName)
    {
        if (string.IsNullOrEmpty(soundName) || sfxSource == null) return;
        string cleanName = soundName.Trim().ToLower();

        foreach (var item in sfxLibrary)
        {
            if (!string.IsNullOrEmpty(item.soundName) && item.soundName.Trim().ToLower() == cleanName)
            {
                if (item.clip != null)
                {
                    sfxSource.Stop();
                    sfxSource.clip = item.clip;
                    sfxSource.loop = false;
                    sfxSource.Play();
                }
                return;
            }
        }
    }

    public void StopSFX()
    {
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    public void OpenSettings() { if (settingsPanel != null) settingsPanel.SetActive(true); }
    public void CloseSettings() { if (settingsPanel != null) settingsPanel.SetActive(false); }

    public void BackToMainMenu()
    {
        StopSFX();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}