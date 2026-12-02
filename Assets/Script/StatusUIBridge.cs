using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusUIBridge : MonoBehaviour
{
    [Header("Week Label")]
    public TMP_Text weekText; // Seret teks "WEEK 1" di atas kotak task ke sini

    [Header("UI Sliders")]
    public Slider energySlider;
    public Slider focusSlider;
    public Slider stressSlider;
    public Slider relationSlider;
    public Slider taskProgressSlider; // Seret Slider Task Progress ke sini (jika pakai komponen Slider)

    [Header("Task Fill Image (Alternatif jika pakai Image Filled, bukan Slider)")]
    public Image taskProgressFillImage;

    [Header("Slider Texts")]
    public TMP_Text energyText;
    public TMP_Text focusText;
    public TMP_Text stressText;
    public TMP_Text relationText;

    [Header("Task Progress Text")]
    public TMP_Text taskProgressText;

    private int lastDisplayedWeek = -1;

    private void Update()
    {
        // Otomatis deteksi perubahan Week yang sedang berjalan dan update tulisan "WEEK X"
        int currentWeek = DetectCurrentWeek();
        if (currentWeek != lastDisplayedWeek && weekText != null)
        {
            lastDisplayedWeek = currentWeek;
            weekText.text = "WEEK " + currentWeek;
        }
    }

    private int DetectCurrentWeek()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.HasSaveData())
        {
            int saved = SaveManager.Instance.GetSavedWeek();
            if (saved >= 1 && saved <= 7) return saved;
        }
        return 1;
    }

    public void UpdateAllBars(float energy, float focus, float stress, float taskProgress, float relationship)
    {
        // 1. Update posisi bar menggunakan fungsi aman milikmu
        AturBarAman(energySlider, energy);
        AturBarAman(focusSlider, focus);
        AturBarAman(stressSlider, stress);
        AturBarAman(relationSlider, relationship);
        AturBarAman(taskProgressSlider, taskProgress);

        // Jika Task Progress memakai Image (Filled Horizontal) bukan Slider:
        if (taskProgressFillImage != null)
        {
            taskProgressFillImage.type = Image.Type.Filled;
            taskProgressFillImage.fillMethod = Image.FillMethod.Horizontal;
            taskProgressFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            taskProgressFillImage.fillAmount = Mathf.Clamp01(taskProgress / 100f);
        }

        // 2. Update teks persentase di dalam bar
        if (energyText != null) energyText.text = Mathf.RoundToInt(energy) + "%";
        if (focusText != null) focusText.text = Mathf.RoundToInt(focus) + "%";
        if (stressText != null) stressText.text = Mathf.RoundToInt(stress) + "%";
        if (relationText != null) relationText.text = Mathf.RoundToInt(relationship) + "%";

        // 3. Update task mingguan & teks Week
        if (taskProgressText != null)
        {
            taskProgressText.text = Mathf.RoundToInt(taskProgress) + "%";
        }

        if (weekText != null)
        {
            int currentWeek = DetectCurrentWeek();
            lastDisplayedWeek = currentWeek;
            weekText.text = "WEEK " + currentWeek;
        }
    }

    private void AturBarAman(Slider slider, float nilai)
    {
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = nilai;

            // Memastikan area fill ikut merentang pas mengikuti ukuran slider
            if (slider.fillRect != null)
            {
                RectTransform rect = slider.fillRect.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 0);
                rect.anchorMax = new Vector2(1, 1);
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;
            }
        }
    }
}