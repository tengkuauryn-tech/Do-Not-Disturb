using System.Collections.Generic;
using UnityEngine;

public enum TipeEnding { EndingA, EndingB, EndingC, EndingD }

public class StatManager : MonoBehaviour
{
    public static StatManager Instance { get; private set; }

    [Header("UI Bridge Reference")]
    public StatusUIBridge uiBridge;

    [Header("Current Stat Values (0-100)")]
    public float energy = 55f; 
    public float focus = 55f;
    public float stress = 20f;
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

    // Sesuai tabel Rest Week 4: Task 0, Stress -10, Focus +5, Energy +25
    public void TerapkanRest()
    {
        if (PunyaFlag("week4_rest_used")) return;

        stress = Mathf.Clamp(stress - 10f, 0f, 100f);
        focus = Mathf.Clamp(focus + 5f, 0f, 100f);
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
        // 1. Burnout: Batas stres atau stamina terlampaui
        if (stress >= 70f || energy <= 0f) 
            return TipeEnding.EndingD;

        // 2. The Signal Mastery: Fokus & progres tugas tinggi, stres terkendali
        if (taskProgress >= 65f && focus >= 60f && stress <= 45f) 
            return TipeEnding.EndingA;

        // 3. Quiet Connection: Relasi Sagara kuat & kewajiban tugas aman
        if (relationship >= 45f && taskProgress >= 30f) 
            return TipeEnding.EndingB;
        
        // 4. Steady Survival (Ending Netral): Zona keseimbangan moderat
        return TipeEnding.EndingC;
    }
}