using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestsPanel : MonoBehaviour
{
    public static QuestsPanel Instance;

    [Header("UI")]
    public GameObject panelRoot;
    public Transform questsContainer;
    public GameObject questCardPrefab;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI titleText;
    public Button closeButton;

    private bool subscribed = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Hide);
        }
        StartCoroutine(SubscribeRoutine());
        Hide();
    }

    private IEnumerator SubscribeRoutine()
    {
        int safety = 100;
        while (QuestManager.Instance == null && safety-- > 0) yield return null;
        if (QuestManager.Instance != null && !subscribed)
        {
            QuestManager.Instance.OnQuestsChanged += Refresh;
            subscribed = true;
        }
    }

    private void OnDestroy()
    {
        if (subscribed && QuestManager.Instance != null)
            QuestManager.Instance.OnQuestsChanged -= Refresh;
    }

    public void Show()
    {
        if (QuestManager.Instance != null) QuestManager.Instance.ForceCheckReset();
        if (panelRoot != null) panelRoot.SetActive(true);
        Refresh();
    }

    public void Hide()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Toggle()
    {
        if (panelRoot == null) return;
        if (panelRoot.activeSelf) Hide(); else Show();
    }

    public void Refresh()
    {
        if (questsContainer == null || questCardPrefab == null) return;
        if (QuestManager.Instance == null) return;

        for (int i = questsContainer.childCount - 1; i >= 0; i--)
            Destroy(questsContainer.GetChild(i).gameObject);

        List<QuestData> list = QuestManager.Instance.quests;
        for (int i = 0; i < list.Count; i++)
        {
            GameObject card = Instantiate(questCardPrefab, questsContainer);
            QuestCard qc = card.GetComponent<QuestCard>();
            if (qc != null) qc.Setup(list[i]);
        }
        UpdateTimer();
    }

    private void Update()
    {
        if (panelRoot != null && panelRoot.activeSelf) UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (timerText == null || QuestManager.Instance == null) return;
        timerText.text = "До обновления: " + QuestManager.Instance.GetTimeUntilReset();
    }
}