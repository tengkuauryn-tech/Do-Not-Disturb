using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject panelCredit;
    public GameObject panelSettings;

    [Header("Tombol Continue (Opsional)")]
    public Button continueButton;

    private void Start()
    {
        Time.timeScale = 1f;
        SaveManager.isContinuingGame = false;

        if (panelCredit != null) panelCredit.SetActive(false);
        if (panelSettings != null) panelSettings.SetActive(false);

        if (continueButton != null)
        {
            bool hasSave = SaveManager.Instance != null
                ? SaveManager.Instance.HasSaveData()
                : PlayerPrefs.GetInt("DND_HasSave", 0) == 1;

            continueButton.interactable = hasSave;
        }
    }

    // ================= BAGIAN CREDIT =================
    public void OpenCredits()
    {
        if (panelCredit != null) panelCredit.SetActive(true);
    }

    public void CloseCredits()
    {
        if (panelCredit != null) panelCredit.SetActive(false);
    }

    // ================= BAGIAN SETTINGS =================
    public void OpenSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(true);
    }

    public void CloseSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(false);
    }

    // ================= BAGIAN GAMEPLAY =================
    public void PlayGame()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ResetSaveData();
        }
        else
        {
            PlayerPrefs.DeleteKey("DND_HasSave");
            PlayerPrefs.DeleteKey("DND_SavedWeek");
            PlayerPrefs.Save();
            SaveManager.isContinuingGame = false;
        }

        SceneManager.LoadScene("Gameplay");
    }

    public void ContinueGame()
    {
        bool hasSave = SaveManager.Instance != null
            ? SaveManager.Instance.HasSaveData()
            : PlayerPrefs.GetInt("DND_HasSave", 0) == 1;

        if (!hasSave)
        {
            Debug.Log("[MainMenuManager] Belum ada data permainan yang tersimpan!");
            return;
        }

        SaveManager.isContinuingGame = true;
        SceneManager.LoadScene("Gameplay");
    }
}