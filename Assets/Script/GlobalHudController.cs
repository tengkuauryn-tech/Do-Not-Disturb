using UnityEngine;
using UnityEngine.UI;

public class GlobalHudController : MonoBehaviour
{
    private GameObject statusPanel;
    private GameObject btnSettings;
    private Image blackOverlay;
    private GameObject prologObj;
    private GameObject week7Obj;

    private void Awake()
    {
        // Cari otomatis berdasarkan nama persis di Hierarchy kamu!
        Transform tStatus = transform.Find("StatusPanel");
        if (tStatus != null) statusPanel = tStatus.gameObject;

        Transform tBtn = transform.Find("Btn_OpenSettings");
        if (tBtn != null) btnSettings = tBtn.gameObject;

        GameObject bo = GameObject.Find("BlackOverlay");
        if (bo != null) blackOverlay = bo.GetComponent<Image>();

        prologObj = GameObject.Find("PROLOG");
        week7Obj = GameObject.Find("WEEK7");
    }

    private void LateUpdate()
    {
        // Sembunyikan HUD jika:
        // 1. Sedang di PROLOG atau WEEK7
        // 2. Atau BlackOverlay sedang aktif menutupi layar (transisi antar Week)
        bool inProlog = prologObj != null && prologObj.activeInHierarchy;
        bool inWeek7 = week7Obj != null && week7Obj.activeInHierarchy;
        bool isTransitionBlack = blackOverlay != null && blackOverlay.gameObject.activeInHierarchy && blackOverlay.color.a > 0.1f;

        bool shouldShowHud = !inProlog && !inWeek7 && !isTransitionBlack;

        if (statusPanel != null && statusPanel.activeSelf != shouldShowHud)
        {
            statusPanel.SetActive(shouldShowHud);
            if (shouldShowHud && StatManager.Instance != null)
            StatManager.Instance.RefreshUI();
            };

        if (btnSettings != null && btnSettings.activeSelf != shouldShowHud)
            btnSettings.SetActive(shouldShowHud);
    }
}