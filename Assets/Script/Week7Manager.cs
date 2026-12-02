using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Week7Manager : MonoBehaviour
{
    [Header("Main & Global UI (Sama Kayak Week 5 & 6)")]
    public GameObject week7Section;
    public GameObject dialogBoxObject;
    public TMP_Text dialogueText;
    public Button invisibleTapButton;
    public Sprite dialogBoxKiranaSprite;
    public Sprite dialogBoxSagaraSprite;
    public Image blackOverlay;
    public TMP_Text weekTitleText;

    [Header("Audio Week 7 & Endings")]
    public AudioClip endingABgmClip;
    public AudioClip endingBBgmClip;
    public AudioClip endingBAmbienceClip;
    public AudioClip endingCBgmClip;
    public AudioClip endingCAmbienceClip;
    public AudioClip endingDBgmClip;

    [Header("Ending Groups (Parent Empty Object)")]
    public GameObject endingAGroup;
    public GameObject endingBGroup;
    public GameObject endingCGroup;
    public GameObject endingDGroup;

    [Header("Ending A Visuals")]
    public GameObject kamarKosSoreA;
    public GameObject laptopNilaiA;

    [Header("Ending B Visuals")]
    public GameObject kiranaSagaraB;
    public GameObject peganganTanganB;

    [Header("Ending C Visuals")]
    public GameObject hpMatiC;
    public GameObject notifDikitC;
    public GameObject notifBanyakC;
    public GameObject laptopNilaiC;
    public GameObject kamarC;

    [Header("Ending D Visuals")]
    public GameObject hpMatiD;
    public GameObject notifEmail1D;
    public GameObject notifEmail2D;
    public GameObject taraTelpD;
    public GameObject mejaKosongD;
    public GameObject pegangHpD;
    public GameObject kamarGelapD;

    [Header("End of Game Settings")]
    public float endingDisplayDuration = 3.5f;

    [Header("Testing di Inspector (Bisa diubah buat test langsung)")]
    public string defaultEndingTest = "A";

    private bool userTapped, isTyping;

    void Start()
    {
        if (week7Section != null && week7Section.activeInHierarchy)
            StartWeek7(defaultEndingTest);
    }

    public void StartWeek7Auto()
    {
        if (SaveManager.Instance != null) SaveManager.Instance.SaveProgressAtWeekStart(7);
        if (StatManager.Instance == null)
        {
            Debug.LogWarning("[Week7Manager] StatManager.Instance tidak ditemukan! Menggunakan defaultEndingTest.");
            StartWeek7(defaultEndingTest);
            return;
        }

        TipeEnding hasil = StatManager.Instance.EvaluasiAkhirSemester();
        Debug.Log($"[Week7Manager] Hasil Evaluasi Akhir: {hasil} | Task:{StatManager.Instance.taskProgress}, Focus:{StatManager.Instance.focus}, Stress:{StatManager.Instance.stress}, Energy:{StatManager.Instance.energy}, Rel:{StatManager.Instance.relationship}");

        switch (hasil)
        {
            case TipeEnding.EndingA: StartWeek7("A"); break;
            case TipeEnding.EndingB: StartWeek7("B"); break;
            case TipeEnding.EndingD: StartWeek7("D"); break;
            default:                 StartWeek7("C"); break;
        }
    }

    public void StartWeek7(string endingType)
    {
        if (GameplaySettingsAndResume.Instance != null) GameplaySettingsAndResume.Instance.SetGameplayHudActive(false);
        if (week7Section != null) week7Section.SetActive(true);

        Week6Manager w6 = FindFirstObjectByType<Week6Manager>(FindObjectsInactive.Include);
        if (w6 != null) { if (w6.week6Section != null) w6.week6Section.SetActive(false); w6.enabled = false; }

        ResetAllEndings();
        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);

        if (invisibleTapButton != null)
        {
            invisibleTapButton.gameObject.SetActive(false);
            invisibleTapButton.onClick.RemoveAllListeners();
            invisibleTapButton.onClick.AddListener(OnUserTap);
        }

        StopAllCoroutines();
        StartCoroutine(RunWeek7Sequence(endingType.ToUpper().Trim()));
    }

    public void PlayEndingA() => StartWeek7("A");
    public void PlayEndingB() => StartWeek7("B");
    public void PlayEndingC() => StartWeek7("C");
    public void PlayEndingD() => StartWeek7("D");

    IEnumerator RunWeek7Sequence(string type)
    {
        if (blackOverlay != null)
        {
            blackOverlay.gameObject.SetActive(true);
            blackOverlay.transform.SetAsLastSibling();
            blackOverlay.color = new Color(0, 0, 0, 1f);
        }
        if (weekTitleText != null)
        {
            weekTitleText.gameObject.SetActive(true);
            weekTitleText.transform.SetAsLastSibling();
            weekTitleText.text = "Week 7 - Semester Complete";
            weekTitleText.color = new Color(1, 1, 1, 0f);

            for (float t = 0; t < 0.8f; t += Time.deltaTime)
            {
                weekTitleText.color = new Color(1, 1, 1, t / 0.8f);
                yield return null;
            }
            weekTitleText.color = new Color(1, 1, 1, 1f);
        }

        yield return new WaitForSeconds(2.0f);

        if (weekTitleText != null)
        {
            for (float t = 0; t < 0.6f; t += Time.deltaTime)
            {
                weekTitleText.color = new Color(1, 1, 1, 1f - (t / 0.6f));
                yield return null;
            }
            weekTitleText.gameObject.SetActive(false);
        }

        switch (type)
        {
            case "B": yield return StartCoroutine(SequenceEndingB()); break;
            case "C": yield return StartCoroutine(SequenceEndingC()); break;
            case "D": yield return StartCoroutine(SequenceEndingD()); break;
            default:  yield return StartCoroutine(SequenceEndingA()); break;
        }
    }

    IEnumerator SequenceEndingA()
    {
        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.PlayBGM(endingABgmClip);
            GameplaySettingsAndResume.Instance.PlayAmbience(null);
        }

        if (endingAGroup != null) endingAGroup.SetActive(true);
        if (kamarKosSoreA != null) kamarKosSoreA.SetActive(true);
        if (laptopNilaiA != null) laptopNilaiA.SetActive(false);

        yield return StartCoroutine(FadeBlack(1f, 0f, 1.0f));
        yield return new WaitForSeconds(1.8f);

        yield return StartCoroutine(FadeBlack(0f, 1f, 0.9f));
        if (kamarKosSoreA != null) kamarKosSoreA.SetActive(false);
        if (laptopNilaiA != null) laptopNilaiA.SetActive(true);
        yield return StartCoroutine(FadeBlack(1f, 0f, 0.9f));

        yield return StartCoroutine(PlayDialog("Akhirnya lika liku ini udah kelar.", "Kirana"));
        yield return StartCoroutine(PlayDialog("Bedanya, sekarang aku ngerti mana yang harus dibaca, mana yang harus diverifikasi, dan mana yang didiemin.", "Kirana"));

        GameplaySettingsAndResume.Instance?.PlaySFXByName("best_ending");
        yield return StartCoroutine(ShowEndingTitleAndReturnToMenu(
            "ENDING A — MASTER OF PRIORITY",
            "Tidak semua sinyal harus langsung direspons—prioritas dan verifikasi adalah kunci mengendalikan keadaan."
        ));
    }

    IEnumerator SequenceEndingB()
    {
        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.PlayBGM(endingBBgmClip);
            GameplaySettingsAndResume.Instance.PlayAmbience(endingBAmbienceClip);
        }

        if (endingBGroup != null) endingBGroup.SetActive(true);
        if (kiranaSagaraB != null) kiranaSagaraB.SetActive(true);
        if (peganganTanganB != null) peganganTanganB.SetActive(false);

        yield return StartCoroutine(FadeBlack(1f, 0f, 1.0f));

        yield return StartCoroutine(PlayDialog("Makasih ya... udah nemenin aku selama satu semester ini, jujur rasanya jadi gampang kalo punya temen sefrekuensi.", "Sagara"));
        yield return StartCoroutine(PlayDialog("E..eh sama sama sagara.", "Kirana"));
        yield return StartCoroutine(PlayDialog("..aku juga ngerasa gampang kalo sama kamu.", "Kirana"));

        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        if (peganganTanganB != null)
        {
            GameplaySettingsAndResume.Instance?.PlaySFXByName("gesekan_tangan");
            yield return StartCoroutine(FadeUI(peganganTanganB, 0f, 1f, 1.4f));
        }

        yield return new WaitForSeconds(2.0f);
        yield return StartCoroutine(ShowEndingTitleAndReturnToMenu(
            "ENDING B — CLEAR SIGNAL, CLEAR HEART",
            "Kejelasan bukan hanya soal menyaring informasi, tapi juga keberanian untuk terbuka pada orang yang tepat."
        ));
    }

    IEnumerator SequenceEndingC()
    {
        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.PlayBGM(endingCBgmClip);
            GameplaySettingsAndResume.Instance.PlayAmbience(endingCAmbienceClip);
        }

        if (endingCGroup != null) endingCGroup.SetActive(true);
        if (hpMatiC != null) hpMatiC.SetActive(true);
        if (notifDikitC != null) notifDikitC.SetActive(false);
        if (notifBanyakC != null) notifBanyakC.SetActive(false);
        if (laptopNilaiC != null) laptopNilaiC.SetActive(false);
        if (kamarC != null) kamarC.SetActive(false);

        yield return StartCoroutine(FadeBlack(1f, 0f, 0.9f));

        yield return StartCoroutine(PlayDialog("Haruskah aku menyalakan kembali hp ku", "Kirana"));
        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        if (hpMatiC != null) hpMatiC.SetActive(false);
        if (notifDikitC != null) notifDikitC.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("notif_c");
        yield return StartCoroutine(VibrateObject(notifDikitC, 0.45f, 15f));
        yield return new WaitForSeconds(0.6f);

        if (notifDikitC != null) notifDikitC.SetActive(false);
        if (notifBanyakC != null) notifBanyakC.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("notif_c");
        yield return StartCoroutine(VibrateIntense(notifBanyakC, 0.95f, 24f));
        yield return new WaitForSeconds(0.8f);

        if (laptopNilaiC != null)
        {
            GameplaySettingsAndResume.Instance?.PlaySFXByName("detak_jantung");
            yield return StartCoroutine(FadeUI(laptopNilaiC, 0f, 1f, 1.0f));
        }
        if (notifBanyakC != null) notifBanyakC.SetActive(false);

        yield return StartCoroutine(PlayDialog("Bodoh... bodoh.", "Kirana"));
        yield return StartCoroutine(PlayDialog("Hasilnya? Tugas ancur, sekarang bingung.", "Kirana"));

        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        yield return StartCoroutine(FadeBlack(0f, 1f, 1.0f));
        if (laptopNilaiC != null) laptopNilaiC.SetActive(false);
        if (kamarC != null) kamarC.SetActive(true);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("barang_berantakan");
        yield return StartCoroutine(FadeBlack(1f, 0f, 1.0f));
        GameplaySettingsAndResume.Instance?.PlaySFXByName("nafas_berat");

        yield return new WaitForSeconds(1.8f);
        yield return StartCoroutine(ShowEndingTitleAndReturnToMenu(
            "ENDING C — DROWNED IN NOISE",
            "Tenggelam dalam kebisingan tanpa menyaring kebenaran hanya akan membuatmu lelah di arah yang salah."
        ));
    }

    IEnumerator SequenceEndingD()
    {
        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.PlayBGM(endingDBgmClip);
            GameplaySettingsAndResume.Instance.PlayAmbience(null);
        }

        if (endingDGroup != null) endingDGroup.SetActive(true);
        if (hpMatiD != null) hpMatiD.SetActive(true);
        if (notifEmail1D != null) notifEmail1D.SetActive(false);
        if (notifEmail2D != null) notifEmail2D.SetActive(false);
        if (taraTelpD != null) taraTelpD.SetActive(false);
        if (mejaKosongD != null) mejaKosongD.SetActive(false);
        if (pegangHpD != null) pegangHpD.SetActive(false);
        if (kamarGelapD != null) kamarGelapD.SetActive(false);

        yield return StartCoroutine(FadeBlack(1f, 0f, 0.9f));

        yield return new WaitForSeconds(0.6f);
        yield return StartCoroutine(VibrateObject(hpMatiD, 0.45f, 15f));
        yield return new WaitForSeconds(0.5f);

        if (hpMatiD != null) hpMatiD.SetActive(false);
        if (notifEmail1D != null) notifEmail1D.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("notif week 3,6, 7D");
        yield return StartCoroutine(VibrateObject(notifEmail1D, 0.45f, 15f));
        yield return new WaitForSeconds(0.6f);

        if (notifEmail1D != null) notifEmail1D.SetActive(false);
        if (notifEmail2D != null) notifEmail2D.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("notif week 3,6, 7D");
        yield return StartCoroutine(VibrateObject(notifEmail2D, 0.5f, 17f));
        yield return new WaitForSeconds(0.6f);

        if (notifEmail2D != null) notifEmail2D.SetActive(false);
        if (taraTelpD != null) taraTelpD.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("suara_telpon");
        yield return StartCoroutine(VibrateObject(taraTelpD, 0.6f, 18f));
        yield return new WaitForSeconds(0.7f);

        if (taraTelpD != null) taraTelpD.SetActive(false);
        if (mejaKosongD != null) mejaKosongD.SetActive(true);
        yield return new WaitForSeconds(0.7f);

        if (pegangHpD != null)
            yield return StartCoroutine(FadeUI(pegangHpD, 0f, 1f, 1.0f));

        yield return StartCoroutine(PlayDialog("HP-ku akhirnya berdering lagi malam ini...", "Kirana"));
        yield return StartCoroutine(PlayDialog("...tapi bahkan untuk mengangkatnya pun, aku sudah nggak punya tenaga.", "Kirana"));

        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        yield return StartCoroutine(FadeBlack(0f, 1f, 1.0f));
        if (mejaKosongD != null) mejaKosongD.SetActive(false);
        if (pegangHpD != null) pegangHpD.SetActive(false);
        if (kamarGelapD != null) kamarGelapD.SetActive(true);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("barang_berantakan");
        yield return StartCoroutine(FadeBlack(1f, 0f, 1.0f));
        GameplaySettingsAndResume.Instance?.PlaySFXByName("nafas_berat");

        yield return new WaitForSeconds(1.8f);
        yield return StartCoroutine(ShowEndingTitleAndReturnToMenu(
            "ENDING D — DO NOT DISTURB (PERMANENT)",
            "Mode 'Do Not Disturb' adalah jeda untuk memulihkan diri, bukan pelarian permanen dari kenyataan."
        ));
    }

    void ResetAllEndings()
    {
        GameObject[] groups = { endingAGroup, endingBGroup, endingCGroup, endingDGroup };
        foreach (var g in groups) if (g != null) g.SetActive(false);
    }

    IEnumerator ShowEndingTitleAndReturnToMenu(string title, string moralMessage)
    {
        if (dialogBoxObject != null) dialogBoxObject.SetActive(false);
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        yield return StartCoroutine(FadeBlack(0f, 1f, 1.2f));

        if (weekTitleText != null)
        {
            weekTitleText.transform.SetAsLastSibling();
            weekTitleText.text = $"{title}\n\n<size=65%><color=#D9D9D9>\"{moralMessage}\"</color></size>";
            weekTitleText.color = new Color(1, 1, 1, 0f);
            weekTitleText.gameObject.SetActive(true);

            for (float t = 0; t < 1.0f; t += Time.deltaTime)
            {
                weekTitleText.color = new Color(1, 1, 1, t / 1.0f);
                yield return null;
            }
            weekTitleText.color = new Color(1, 1, 1, 1f);
        }

        yield return new WaitForSeconds(endingDisplayDuration);

        if (weekTitleText != null)
        {
            for (float t = 0; t < 0.8f; t += Time.deltaTime)
            {
                weekTitleText.color = new Color(1, 1, 1, 1f - (t / 0.8f));
                yield return null;
            }
            weekTitleText.gameObject.SetActive(false);
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ResetSaveData();
        }

        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.BackToMainMenu();
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }

    IEnumerator VibrateObject(GameObject target, float duration, float strength)
    {
        if (target == null) yield break;
        Vector3 originalPos = target.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            target.transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * strength;
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.transform.localPosition = originalPos;
    }

    IEnumerator VibrateIntense(GameObject target, float duration, float maxStrength)
    {
        if (target == null) yield break;
        Vector3 originalPos = target.transform.localPosition;
        Quaternion originalRot = target.transform.localRotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float currentStrength = Mathf.Lerp(maxStrength * 0.6f, maxStrength, Mathf.Sin(progress * Mathf.PI));
            target.transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * currentStrength;
            target.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-1.8f, 1.8f));
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.transform.localPosition = originalPos;
        target.transform.localRotation = originalRot;
    }

    IEnumerator FadeUI(GameObject target, float startA, float endA, float dur)
    {
        if (target == null) yield break;
        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null) cg = target.AddComponent<CanvasGroup>();
        cg.alpha = startA;
        target.SetActive(true);
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            cg.alpha = Mathf.Lerp(startA, endA, t / dur);
            yield return null;
        }
        cg.alpha = endA;
        if (endA <= 0f) target.SetActive(false);
    }

    IEnumerator FadeBlack(float startA, float endA, float dur)
    {
        if (blackOverlay == null) yield break;
        blackOverlay.transform.SetAsLastSibling();
        blackOverlay.gameObject.SetActive(true);
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            blackOverlay.color = new Color(0, 0, 0, Mathf.Lerp(startA, endA, t / dur));
            yield return null;
        }
        blackOverlay.color = new Color(0, 0, 0, endA);
        if (endA <= 0f) blackOverlay.gameObject.SetActive(false);
    }

    IEnumerator PlayDialog(string text, string speaker = "Kirana")
    {
        if (invisibleTapButton != null) { invisibleTapButton.gameObject.SetActive(true); invisibleTapButton.transform.SetAsLastSibling(); }
        if (dialogBoxObject != null)
        {
            Image boxImg = dialogBoxObject.GetComponent<Image>();
            if (boxImg != null)
            {
                if (speaker == "Sagara" && dialogBoxSagaraSprite != null) boxImg.sprite = dialogBoxSagaraSprite;
                else if (dialogBoxKiranaSprite != null) boxImg.sprite = dialogBoxKiranaSprite;
            }
            dialogBoxObject.transform.SetAsLastSibling();
            dialogBoxObject.SetActive(true);
        }

        dialogueText.text = "";
        userTapped = false;
        isTyping = true;

        foreach (char c in text)
        {
            if (!isTyping) break;
            dialogueText.text += c;
            int spd = PlayerPrefs.GetInt("TextSpeed", 1); yield return new WaitForSeconds(spd == 0 ? 0.06f : spd == 2 ? 0.01f : 0.04f);
        }

        dialogueText.text = text;
        isTyping = false;
        userTapped = false;
        while (!userTapped) yield return null;
    }

    public void OnUserTap()
    {
        if (isTyping) isTyping = false;
        else { GameplaySettingsAndResume.Instance?.StopSFX(); userTapped = true; }
    }
}