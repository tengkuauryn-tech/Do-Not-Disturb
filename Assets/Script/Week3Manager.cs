using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Week3Manager : MonoBehaviour
{
    [Header("Main Containers")]
    public GameObject week3Section; 

    [Header("Visual Layers (Urutan Adegan)")]
    public GameObject bgKamar;      
    public GameObject bgLaptop;     
    public GameObject bgNotifHP;    
    public GameObject phoneUI;      

    [Header("Phone UI Elements (Header HP)")]
    public TMP_Text contactNameText;          
    public Image profilePicImage;             
    public Sprite taraProfileSprite;          
    public Sprite sagaraProfileSprite;        

    [Header("Chat Spawner (Prefabs & Container)")]
    public Transform chatContainer;           
    public GameObject leftBubblePrefab;      
    public GameObject rightBubblePrefab;     

    [Header("Dialogue System (GLOBAL UI)")]
    public GameObject dialogBoxObject;     
    public TMP_Text dialogueText;          
    public Button invisibleTapButton;      
    public Sprite dialogBoxKiranaSprite;   

    [Header("Choice Panel & Buttons (Array 4 Elemen)")]
    public CanvasGroup choicePanelWeek3;       
    public CanvasGroup[] optionCanvasGroups;   // Size: 4 (0: DND, 1: Tombol A, 2: Tombol B, 3: Tombol C)
    public float delayBeforeFirstButton = 0.2f;
    public float delayBetweenButtons = 0.15f;
    public float buttonFadeDuration = 0.3f;

    [Header("DND Mechanic Controls (Sprite Swap)")]
    public Button dndToggleButton;
    public Image dndToggleImage;          
    public Sprite dndOffSprite;          
    public Sprite dndOnSprite;            
    public GameObject dndStatusIcon;      
    [HideInInspector] public bool isDndActive = false;

    [Header("Option C & Interlude Assets")]
    public Image blackOverlay;            
    public TMP_Text weekTitleText;

    [Header("Audio Week 3")]
    public AudioClip week3BgmClip;
    public AudioClip week3AmbienceClip;
    public AudioClip messageSFX;
    public AudioClip beepSFX;

    private Image dialogBoxImageComponent;
    private bool userTapped = false;
    private bool isTyping = false;
    private string fullChatTextHolder = "";

    void Awake()
    {
        if (dialogBoxObject != null)
        {
            dialogBoxImageComponent = dialogBoxObject.GetComponent<Image>();
        }
        ResetChoicePanel();
    }

    // Default showTitleCard = true (agar saat Continue / Load Save tetap muncul judul Week 3)
    public void StartWeek3(bool showTitleCard = true)
    {
        if (GameplaySettingsAndResume.Instance != null) GameplaySettingsAndResume.Instance.SetGameplayHudActive(false);
        if (SaveManager.Instance != null) SaveManager.Instance.SaveProgressAtWeekStart(3);

        if (GameplaySettingsAndResume.Instance != null)
        {
            GameplaySettingsAndResume.Instance.PlayBGM(week3BgmClip);
            GameplaySettingsAndResume.Instance.PlayAmbience(week3AmbienceClip);
        }

        if (week3Section != null) week3Section.SetActive(true);

        Week1Manager w1 = FindFirstObjectByType<Week1Manager>(FindObjectsInactive.Include);
        if (w1 != null) { w1.StopAllCoroutines(); w1.enabled = false; }

        Week2Manager w2 = FindFirstObjectByType<Week2Manager>(FindObjectsInactive.Include);
        if (w2 != null) { w2.StopAllCoroutines(); w2.enabled = false; }

        HideDialogBoxInstant();
        if (dialogueText != null) dialogueText.text = "";
        if (invisibleTapButton != null)
        {
            invisibleTapButton.onClick.RemoveAllListeners();
            invisibleTapButton.onClick.AddListener(OnUserTap);
            invisibleTapButton.gameObject.SetActive(false);
        }

        isDndActive = false;
        if (dndToggleButton != null) dndToggleButton.interactable = true;
        if (dndToggleImage != null && dndOffSprite != null) 
        {
            dndToggleImage.sprite = dndOffSprite;
            Color c = dndToggleImage.color;
            c.a = 0.4f; 
            dndToggleImage.color = c;
        }
        if (dndStatusIcon != null) dndStatusIcon.SetActive(false);

        if (bgKamar) bgKamar.SetActive(true);
        if (bgLaptop) bgLaptop.SetActive(false);
        if (bgNotifHP) bgNotifHP.SetActive(false);
        
        if (phoneUI) 
        {
            phoneUI.SetActive(false);
            CanvasGroup cg = phoneUI.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 1f; 
        }
        
        ResetChoicePanel();

        if (weekTitleText == null)
        {
            Week2Manager w2Fallback = FindFirstObjectByType<Week2Manager>(FindObjectsInactive.Include);
            if (w2Fallback != null && w2Fallback.interludeText != null)
                weekTitleText = w2Fallback.interludeText;
        }

        StopAllCoroutines();
        StartCoroutine(RunWeek3Sequence(showTitleCard));
    }

    IEnumerator RunWeek3Sequence(bool showTitleCard)
    {
        userTapped = false;
        isTyping = false;
        HideDialogBoxInstant();

        if (showTitleCard)
        {
            // Jalur Continue / Load Save: tampilkan blackOverlay & judul Week 3
            if (blackOverlay != null)
            {
                blackOverlay.gameObject.SetActive(true);
                blackOverlay.color = new Color(0f, 0f, 0f, 1f);
                blackOverlay.transform.SetAsLastSibling();
            }
            if (weekTitleText != null)
            {
                if (weekTitleText.transform.parent != null)
                    weekTitleText.transform.parent.gameObject.SetActive(true);
                weekTitleText.gameObject.SetActive(true);
                weekTitleText.text = "Week 3 - Mid-Semester Pressure";
                weekTitleText.color = new Color(1f, 1f, 1f, 1f);
                weekTitleText.transform.SetAsLastSibling();
            }

            yield return new WaitForSeconds(1.8f);

            if (weekTitleText != null)
            {
                for (float t = 0; t < 0.4f; t += Time.deltaTime)
                {
                    weekTitleText.color = new Color(1f, 1f, 1f, 1f - (t / 0.4f));
                    yield return null;
                }
                weekTitleText.gameObject.SetActive(false);
            }
        }
        else
        {
            // Jalur transisi dari Week 2: title card sudah tampil sebelumnya
            if (weekTitleText != null)
            {
                weekTitleText.color = new Color(1f, 1f, 1f, 0f);
                weekTitleText.gameObject.SetActive(false);
            }
        }

        if (GameplaySettingsAndResume.Instance != null)
            GameplaySettingsAndResume.Instance.SetGameplayHudActive(true);

        if (blackOverlay != null && blackOverlay.gameObject.activeSelf && blackOverlay.color.a > 0.01f)
        {
            yield return StartCoroutine(FadeImageAlpha(blackOverlay, blackOverlay.color.a, 0f, 0.5f));
        }
        if (blackOverlay != null) blackOverlay.gameObject.SetActive(false);

        if (bgKamar) bgKamar.SetActive(true);
        yield return new WaitForSeconds(0.4f); 
        
        yield return StartCoroutine(PlayDialog("Kirana", "Udah tiga minggu aja ya kuliah."));
        HideDialogBoxInstant();
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.6f); 

        if (bgKamar) bgKamar.SetActive(false);
        if (bgLaptop) bgLaptop.SetActive(true);
        
        yield return new WaitForSeconds(1.2f);
        yield return StartCoroutine(PlayDialog("Kirana", "Ga kerasa..."));
        HideDialogBoxInstant();
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(1.0f); 

        if (bgLaptop) bgLaptop.SetActive(false);
        if (bgNotifHP) 
        {
            bgNotifHP.SetActive(true);
            GameplaySettingsAndResume.Instance?.PlaySFXByName("notif week 3,6, 7D");
            yield return StartCoroutine(ShakeEffect(bgNotifHP, 0.4f, 15f)); 
        }
        
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(PlayDialog("Kirana", "Berisik banget.. Ada notifikasi apalagi sih?"));
        HideDialogBoxInstant();
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(0.5f);

        if (bgNotifHP) bgNotifHP.SetActive(false);
        if (bgLaptop) bgLaptop.SetActive(true); 

        SetPhoneHeader("Tara", taraProfileSprite);

        if (phoneUI) 
        {
            GameplaySettingsAndResume.Instance?.PlaySFXByName("buka_chat");
            yield return StartCoroutine(FadeInUI(phoneUI, 0.7f));
        }
        
        yield return new WaitForSeconds(0.8f);

        if (chatContainer != null)
        {
            foreach (Transform child in chatContainer) Destroy(child.gameObject);
        }

        yield return StartCoroutine(SpawnAndTypeChat("Kir bagian makalah bab 2 bisa bantu selesain ga buat malem ini?", false));

        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(false);

        SetupDynamicChoices();
    }

    private void SetupDynamicChoices()
    {
        if (choicePanelWeek3 != null)
        {
            choicePanelWeek3.gameObject.SetActive(true);
            choicePanelWeek3.alpha = 1f;
            SetCanvasGroupInteractable(choicePanelWeek3, true);
        }

        if (optionCanvasGroups != null && optionCanvasGroups.Length >= 4)
        {
            if (optionCanvasGroups[0] != null)
            {
                optionCanvasGroups[0].gameObject.SetActive(true);
                optionCanvasGroups[0].alpha = 0f;
                SetCanvasGroupInteractable(optionCanvasGroups[0], false);
            }

            Button btn1 = optionCanvasGroups[1] != null ? optionCanvasGroups[1].GetComponent<Button>() : null;
            Button btn2 = optionCanvasGroups[2] != null ? optionCanvasGroups[2].GetComponent<Button>() : null;
            Button btn3 = optionCanvasGroups[3] != null ? optionCanvasGroups[3].GetComponent<Button>() : null;

            bool isDistant = Week2Manager.isPathDistant ||
                             (StatManager.Instance != null && StatManager.Instance.PunyaFlag("path_distant"));

            if (isDistant)
            {
                SetButtonContent(btn1, "A. Ambil alih tugas Tara", OnSelectOption3A);
                SetButtonContent(btn2, "B. Abaikan pesan & tidur", OnSelectOption3C);
                if (optionCanvasGroups[3] != null) optionCanvasGroups[3].gameObject.SetActive(false);
            }
            else
            {
                SetButtonContent(btn1, "A. Ambil alih tugas Tara", OnSelectOption3A);
                SetButtonContent(btn2, "B. Minta bantuan Sagara", OnSelectOption3B);
                SetButtonContent(btn3, "C. Abaikan pesan & tidur", OnSelectOption3C);

                if (optionCanvasGroups[3] != null)
                {
                    optionCanvasGroups[3].gameObject.SetActive(true);
                    optionCanvasGroups[3].alpha = 0f;
                    SetCanvasGroupInteractable(optionCanvasGroups[3], false);
                }
            }

            StartCoroutine(AnimateButtonsStaggered(optionCanvasGroups));
        }
    }

    private void SetButtonContent(Button btn, string label, UnityEngine.Events.UnityAction action)
    {
        if (btn == null) return;

        btn.gameObject.SetActive(true);
        CanvasGroup cg = btn.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }

        TMP_Text txt = btn.GetComponentInChildren<TMP_Text>();
        if (txt != null) txt.text = label;

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

    IEnumerator AnimateButtonsStaggered(CanvasGroup[] targetButtons)
    {
        yield return new WaitForSeconds(delayBeforeFirstButton);
        if (targetButtons == null) yield break;

        foreach (CanvasGroup cg in targetButtons)
        {
            if (cg != null && cg.gameObject.activeSelf)
            {
                float t = 0f;
                while (t < buttonFadeDuration)
                {
                    t += Time.deltaTime;
                    cg.alpha = Mathf.Lerp(0f, 1f, t / buttonFadeDuration);
                    yield return null;
                }
                cg.alpha = 1f;
                SetCanvasGroupInteractable(cg, true);
                yield return new WaitForSeconds(delayBetweenButtons);
            }
        }
    }

    public void OnSelectOption3A()
    {
        ResetChoicePanel();
        StopAllCoroutines();
        StartCoroutine(RunOptionASequence());
    }

    IEnumerator RunOptionASequence()
    {
        yield return StartCoroutine(SpawnAndTypeChat("Oke nanti aku bantuin tar.", true));
        PlaySFX(messageSFX);
        yield return new WaitForSeconds(0.5f);

        SetPhoneHeader("Tara", taraProfileSprite);
        yield return StartCoroutine(SpawnAndTypeChat("MAKASIHHHH YAA", false));
        PlaySFX(messageSFX);
        yield return new WaitForSeconds(1.0f);

        yield return StartCoroutine(TransitionToWeek4());
    }

    public void OnSelectOption3B()
    {
        ResetChoicePanel();
        StopAllCoroutines();
        StartCoroutine(RunOptionBSequence());
    }

    IEnumerator RunOptionBSequence()
    {
        SetPhoneHeader("Sagara", sagaraProfileSprite);
        if (chatContainer != null)
        {
            foreach (Transform child in chatContainer) Destroy(child.gameObject);
        }

        yield return StartCoroutine(SpawnAndTypeChat("Haloo sagara, kamu masih online?", true));
        PlaySFX(messageSFX);
        yield return new WaitForSeconds(0.4f);

        yield return StartCoroutine(SpawnAndTypeChat("Umm bisa bantuin tugas kelompok gaa?", true));
        PlaySFX(messageSFX);
        yield return new WaitForSeconds(0.6f);

        yield return StartCoroutine(SpawnAndTypeChat("Amann kok, aku bisa bantuin.", false));
        PlaySFX(messageSFX);
        yield return new WaitForSeconds(1.0f);

        yield return StartCoroutine(TransitionToWeek4());
    }

    public void OnSelectOption3C()
    {
        ResetChoicePanel();
        StopAllCoroutines();
        StartCoroutine(RunOptionCSequence());
    }

    IEnumerator RunOptionCSequence()
    {
        if (phoneUI != null) phoneUI.SetActive(false);
        if (bgLaptop != null) bgLaptop.SetActive(false);
        if (bgKamar != null) bgKamar.SetActive(true);
        GameplaySettingsAndResume.Instance?.PlaySFXByName("taruh_hp");

        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(PlayDialog("Kirana", "Besok aja lah."));
        HideDialogBoxInstant();

        yield return new WaitForSeconds(0.4f);

        yield return StartCoroutine(TransitionToWeek4());
    }

    public void ToggleDNDState()
    {
        if (isDndActive) return;
        HideDialogBoxInstant();
        isDndActive = true;
        if (dndToggleButton != null) dndToggleButton.interactable = false;

        if (dndToggleImage != null && dndOnSprite != null) 
        {
            dndToggleImage.sprite = dndOnSprite; 
            Color c = dndToggleImage.color;
            c.a = 1f; 
            dndToggleImage.color = c;
        }
        if (dndStatusIcon != null) dndStatusIcon.SetActive(true);

        PlaySFX(beepSFX);
        
        StopAllCoroutines();
        StartCoroutine(RunDNDSequence());
    }

    IEnumerator RunDNDSequence()
    {
        Coroutine fadeChoice = null;
        Coroutine fadePhone = null;

        if (choicePanelWeek3 != null) fadeChoice = StartCoroutine(FadeOutUI(choicePanelWeek3.gameObject, 0.5f));
        if (phoneUI != null) fadePhone = StartCoroutine(FadeOutUI(phoneUI, 0.5f));

        if (fadeChoice != null) yield return fadeChoice;
        if (fadePhone != null) yield return fadePhone;

        ResetChoicePanel();

        if (bgNotifHP != null) bgNotifHP.SetActive(false);
        if (bgKamar != null) bgKamar.SetActive(false);
        if (bgLaptop != null) bgLaptop.SetActive(true);

        yield return new WaitForSeconds(0.6f);

        yield return StartCoroutine(PlayDialog("Kirana", "Aduh berisik, orang lagi belajar juga..."));
        HideDialogBoxInstant();

        yield return StartCoroutine(TransitionToWeek4());
    }

    IEnumerator TransitionToWeek4()
    {
        HideDialogBoxInstant();

        if (blackOverlay != null)
        {
            blackOverlay.gameObject.SetActive(true);
            blackOverlay.transform.SetAsLastSibling();
            yield return StartCoroutine(FadeImageAlpha(blackOverlay, blackOverlay.color.a, 1f, 0.8f));
        }
        else
        {
            yield return new WaitForSeconds(0.8f);
        }

        if (GameplaySettingsAndResume.Instance != null)
            GameplaySettingsAndResume.Instance.SetGameplayHudActive(false);

        Week4Manager w4 = FindFirstObjectByType<Week4Manager>(FindObjectsInactive.Include);
        if (w4 != null)
        {
            w4.enabled = true;
            w4.StartWeek4();
        }

        if (week3Section != null) week3Section.SetActive(false);
        this.enabled = false;
    }

    private void HideDialogBoxInstant()
    {
        if (dialogBoxObject != null)
        {
            CanvasGroup cg = dialogBoxObject.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }
            dialogBoxObject.SetActive(false);
        }
    }

    IEnumerator SpawnAndTypeChat(string message, bool isFromPlayer)
    {
        if (chatContainer == null) yield break;
        
        GameObject prefab = isFromPlayer ? rightBubblePrefab : leftBubblePrefab;
        if (prefab != null)
        {
            GameObject bubble = Instantiate(prefab, chatContainer, false); 
            TMP_Text textComp = bubble.GetComponentInChildren<TMP_Text>();
            
            if (textComp != null)
            {
                fullChatTextHolder = message;
                textComp.text = ""; 
                isTyping = true;
                EnsureTapButtonActive();

                RectTransform bubbleRect = bubble.GetComponent<RectTransform>();
                RectTransform containerRect = chatContainer.GetComponent<RectTransform>();

                foreach (char c in message)
                {
                    if (!isTyping) break; 
                    textComp.text += c;
                    
                    Canvas.ForceUpdateCanvases();
                    if (bubbleRect != null) LayoutRebuilder.ForceRebuildLayoutImmediate(bubbleRect);
                    if (containerRect != null) LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);

                    int spd = PlayerPrefs.GetInt("TextSpeed", 1); yield return new WaitForSeconds(spd == 0 ? 0.06f : spd == 2 ? 0.01f : 0.03f); 
                }

                textComp.text = fullChatTextHolder;
                isTyping = false;

                Canvas.ForceUpdateCanvases();
                if (bubbleRect != null) LayoutRebuilder.ForceRebuildLayoutImmediate(bubbleRect);
                if (containerRect != null) LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);
                GameplaySettingsAndResume.Instance?.PlaySFXByName("kirim_chat");
            }
        }
        yield return new WaitForSeconds(0.3f);
    }

    IEnumerator ShakeEffect(GameObject target, float duration, float magnitude)
    {
        Vector3 originalPos = target.transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            target.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.transform.localPosition = originalPos; 
    }

    IEnumerator FadeInUI(GameObject target, float duration)
    {
        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null) cg = target.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        target.SetActive(true);

        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(elapsed / duration); 
            yield return null;
        }
        cg.alpha = 1f;
    }

    IEnumerator FadeOutUI(GameObject target, float duration)
    {
        if (target == null) yield break;

        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null) cg = target.AddComponent<CanvasGroup>();

        float startAlpha = cg.alpha;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
            yield return null;
        }

        cg.alpha = 0f;
        target.SetActive(false);
    }

    private IEnumerator FadeImageAlpha(Image img, float startAlpha, float endAlpha, float duration)
    {
        if (img == null) yield break;
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float a = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            img.color = new Color(img.color.r, img.color.g, img.color.b, a);
            yield return null;
        }
        img.color = new Color(img.color.r, img.color.g, img.color.b, endAlpha);
    }

    private void ResetChoicePanel()
    {
        if (choicePanelWeek3 != null)
        {
            choicePanelWeek3.alpha = 0f; 
            choicePanelWeek3.gameObject.SetActive(false);
        }

        if (optionCanvasGroups != null)
        {
            foreach (CanvasGroup cg in optionCanvasGroups)
            {
                if (cg != null)
                {
                    cg.alpha = 0f;
                    cg.gameObject.SetActive(false);
                }
            }
        }
    }

    private void SetCanvasGroupInteractable(CanvasGroup cg, bool state)
    {
        if (cg != null)
        {
            cg.interactable = state;
            cg.blocksRaycasts = state;
        }
    }

    private void SetPhoneHeader(string nameText, Sprite profileSprite)
    {
        if (contactNameText != null) contactNameText.text = nameText;
        if (profilePicImage != null && profileSprite != null) profilePicImage.sprite = profileSprite;
    }

    private void EnsureTapButtonActive()
    {
        if (invisibleTapButton != null) invisibleTapButton.gameObject.SetActive(true);
    }

    public void OnUserTap()
    {
        if (isTyping)
        {
            isTyping = false;
        }
        else
        {
            GameplaySettingsAndResume.Instance?.StopSFX();
            userTapped = true;
        }
    }

    IEnumerator PlayDialog(string speaker, string text)
    {
        if (dialogBoxObject != null)
        {
            dialogBoxObject.SetActive(true);
            if (dialogBoxImageComponent != null && dialogBoxKiranaSprite != null)
                dialogBoxImageComponent.sprite = dialogBoxKiranaSprite;

            CanvasGroup cg = dialogBoxObject.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }
        }

        if (dialogueText != null) dialogueText.text = "";

        EnsureTapButtonActive();
        userTapped = false;
        isTyping = true;

        foreach (char c in text)
        {
            if (!isTyping) break;
            if (dialogueText != null) dialogueText.text += c;
            int spd = PlayerPrefs.GetInt("TextSpeed", 1); yield return new WaitForSeconds(spd == 0 ? 0.06f : spd == 2 ? 0.01f : 0.04f);
        }

        if (dialogueText != null) dialogueText.text = text;
        isTyping = false;

        while (!userTapped) yield return null;
        userTapped = false;
    }

    private void PlaySFX(AudioClip clip)
    {
        if (GameplaySettingsAndResume.Instance != null && clip != null)
            GameplaySettingsAndResume.Instance.PlaySFX(clip);
    }
}