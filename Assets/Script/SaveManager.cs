using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    // Penanda sementara saat pindah dari Main Menu ke Gameplay
    public static bool isContinuingGame = false;

    private const string KEY_HAS_SAVE = "DND_HasSave";
    private const string KEY_SAVED_WEEK = "DND_SavedWeek";
    private const string KEY_ENERGY = "DND_Energy";
    private const string KEY_FOCUS = "DND_Focus";
    private const string KEY_STRESS = "DND_Stress";
    private const string KEY_TASK = "DND_Task";
    private const string KEY_REL = "DND_Relationship";
    private const string KEY_FLAGS = "DND_Flags";
    private const string KEY_IS_DISTANT = "DND_IsPathDistant";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(this); // Hanya hapus komponen SaveManager yang dobel, _StatManager tetap aman
        }
    }

    // Dipanggil setiap awal Week baru (Week 1 - 7)
    public void SaveProgressAtWeekStart(int weekNumber)
    {
        if (StatManager.Instance == null) return;

        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetInt(KEY_SAVED_WEEK, weekNumber);

        PlayerPrefs.SetFloat(KEY_ENERGY, StatManager.Instance.energy);
        PlayerPrefs.SetFloat(KEY_FOCUS, StatManager.Instance.focus);
        PlayerPrefs.SetFloat(KEY_STRESS, StatManager.Instance.stress);
        PlayerPrefs.SetFloat(KEY_TASK, StatManager.Instance.taskProgress);
        PlayerPrefs.SetFloat(KEY_REL, StatManager.Instance.relationship);

        string joinedFlags = string.Join(",", StatManager.Instance.flagsPemain);
        PlayerPrefs.SetString(KEY_FLAGS, joinedFlags);
        PlayerPrefs.SetInt(KEY_IS_DISTANT, Week2Manager.isPathDistant ? 1 : 0);

        PlayerPrefs.Save();
        Debug.Log($"[SaveManager] Autosave di awal Week {weekNumber}");
    }

    public bool HasSaveData()
    {
        return PlayerPrefs.GetInt(KEY_HAS_SAVE, 0) == 1;
    }

    public int GetSavedWeek()
    {
        return PlayerPrefs.GetInt(KEY_SAVED_WEEK, 1);
    }

    // Dipanggil otomatis oleh GameplayResumeLoader saat scene Gameplay terbuka via Continue
    public void ApplySavedDataToStatManager()
    {
        if (!HasSaveData() || StatManager.Instance == null) return;

        StatManager.Instance.energy = PlayerPrefs.GetFloat(KEY_ENERGY, 70f);
        StatManager.Instance.focus = PlayerPrefs.GetFloat(KEY_FOCUS, 50f);
        StatManager.Instance.stress = PlayerPrefs.GetFloat(KEY_STRESS, 30f); // Default Stress V5 = 30
        StatManager.Instance.taskProgress = PlayerPrefs.GetFloat(KEY_TASK, 0f);
        StatManager.Instance.relationship = PlayerPrefs.GetFloat(KEY_REL, 0f);

        StatManager.Instance.flagsPemain.Clear();
        string rawFlags = PlayerPrefs.GetString(KEY_FLAGS, "");
        if (!string.IsNullOrEmpty(rawFlags))
        {
            foreach (string f in rawFlags.Split(','))
            {
                if (!string.IsNullOrWhiteSpace(f))
                    StatManager.Instance.flagsPemain.Add(f.Trim());
            }
        }

        Week2Manager.isPathDistant = PlayerPrefs.GetInt(KEY_IS_DISTANT, 0) == 1;
        StatManager.Instance.RefreshUI();
    }

    public void ResetSaveData()
    {
        PlayerPrefs.DeleteKey(KEY_HAS_SAVE);
        PlayerPrefs.DeleteKey(KEY_SAVED_WEEK);
        PlayerPrefs.DeleteKey(KEY_ENERGY);
        PlayerPrefs.DeleteKey(KEY_FOCUS);
        PlayerPrefs.DeleteKey(KEY_STRESS);
        PlayerPrefs.DeleteKey(KEY_TASK);
        PlayerPrefs.DeleteKey(KEY_REL);
        PlayerPrefs.DeleteKey(KEY_FLAGS);
        PlayerPrefs.DeleteKey(KEY_IS_DISTANT);
        PlayerPrefs.Save();
        isContinuingGame = false;
    }
}