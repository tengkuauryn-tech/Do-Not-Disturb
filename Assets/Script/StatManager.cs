using System.Collections.Generic;
using UnityEngine;

public enum TipeEnding { EndingA, EndingB, EndingC, EndingD }

public class StatManager : MonoBehaviour
{
    public static StatManager Instance { get; private set; }

    [Header("UI Bridge Reference")]
    public StatusUIBridge uiBridge;

    [Header("Current Stat Values (0-100)")]
    public float energy = 70f; 
    public float focus = 50f;
    public float stress = 30f; // Diubah dari 20f ke 30f sesuai Balancing Final V5
    public float taskProgress = 0f;
    public float relationship = 0f;

    [Header("Catatan Perjalanan (Flags)")]
    public List<string> flagsPemain = new List<string>();

    private bool lastHudActiveState = false;

    private void Awake()
    {
        Instance = this;
        if (uiBridge == null)
            uiBridge = FindFirstObjectByType<StatusUIBridge>(FindObjectsInactive.Include);
    }

    private void Start()
    {
        RefreshUI();
    }

    private void Update()
    {
        // Otomatis refresh bar tepat saat StatusPanel berubah dari mati ke menyala (misal setelah Prolog / Continue)
        if (uiBridge != null)
        {
            bool isHudActive = uiBridge.gameObject.activeInHierarchy;
            if (isHudActive && !lastHudActiveState)
            {
                RefreshUI();
            }
            lastHudActiveState = isHudActive;
        }
    }

    // Fungsi menerima data dari ScriptableObject (ChoiceData)
    public void TerapkanPilihan(ChoiceData pilihan)
    {
        if (pilihan == null) return;

        energy = Mathf.Clamp(energy + pilihan.energy, 0f, 100f);
        focus = Mathf.Clamp(focus + pilihan.focus, 0f, 100f);
        stress = Mathf.Clamp(stress + pilihan.stress, 0f, 100f);
        taskProgress = Mathf.Clamp(taskProgress + pilihan.task, 0f, 100f);
        relationship = Mathf.Clamp(relationship + pilihan.relSagara, 0f, 100f);

        if (!string.IsNullOrEmpty(pilihan.setFlag) && !flagsPemain.Contains(pilihan.setFlag))
        {
            flagsPemain.Add(pilihan.setFlag);
        }

        RefreshUI();
    }

    // Fungsi opsional jika tombol Rest di Week 4 tidak memakai aset ChoiceData
    public void TerapkanRest()
    {
        if (PunyaFlag("week4_rest_used")) return;

        taskProgress = Mathf.Clamp(taskProgress - 5f, 0f, 100f);
        stress = Mathf.Clamp(stress - 5f, 0f, 100f);
        focus = Mathf.Clamp(focus + 3f, 0f, 100f);
        energy = Mathf.Clamp(energy + 25f, 0f, 100f);

        flagsPemain.Add("week4_rest_used");
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (uiBridge == null)
            uiBridge = FindFirstObjectByType<StatusUIBridge>(FindObjectsInactive.Include);

        if (uiBridge != null)
        {
            uiBridge.UpdateAllBars(energy, focus, stress, taskProgress, relationship);
        }
        else
        {
            Debug.LogWarning("[StatManager] Kabel UI Bridge di Inspector lepas atau belum dipasang!");
        }
    }

    public bool PunyaFlag(string namaFlag)
    {
        return flagsPemain.Contains(namaFlag);
    }

    public TipeEnding EvaluasiAkhirSemester()
    {
        // 1. Ending D (Bad Ending): Burnout / Kehabisan Tenaga
        if (stress >= 60f || energy <= 20f) 
            return TipeEnding.EndingD;

        // 2. Ending A (Good Ending): Akademik & Fokus Tinggi + Verifikasi Hoaks
        if (taskProgress >= 65f && focus >= 70f && stress <= 45f && PunyaFlag("hoax_investigated")) 
            return TipeEnding.EndingA;

        // 3. Ending B (Good Ending): Relasi Sagara Tinggi & Tugas Aman
        if (relationship >= 45f && taskProgress >= 40f && energy >= 25f) 
            return TipeEnding.EndingB;
        
        // 4. Ending C (Bad Ending - Fallback)
        return TipeEnding.EndingC;
    }
}