using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Диалог подтверждения покупки кейса: "Купить кейс 'X' за N$? Да / Нет"
/// Если на сцене нет — CaseShopManager создаст автоматически.
/// </summary>
public class CasePurchaseDialog : MonoBehaviour
{
    private GameObject panelRoot;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI priceText;
    private Button yesButton;
    private Button noButton;
    private Canvas canvas;

    private Action onYes;
    private Action onNo;

    public void BuildUI()
    {
        // Найти или создать Canvas
        canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject cgo = new GameObject("DialogCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);

            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                new GameObject("EventSystem",
                    typeof(UnityEngine.EventSystems.EventSystem),
                    typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }
        }

        // Затемнение
        panelRoot = new GameObject("PurchaseDialogRoot",
            typeof(RectTransform), typeof(Image));
        panelRoot.transform.SetParent(canvas.transform, false);
        panelRoot.transform.SetAsLastSibling();

        RectTransform rootRT = panelRoot.GetComponent<RectTransform>();
        rootRT.anchorMin = Vector2.zero;
        rootRT.anchorMax = Vector2.one;
        rootRT.offsetMin = Vector2.zero;
        rootRT.offsetMax = Vector2.zero;

        Image dim = panelRoot.GetComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.7f);
        dim.raycastTarget = true;

        // Окно
        GameObject window = new GameObject("Window",
            typeof(RectTransform), typeof(Image));
        window.transform.SetParent(panelRoot.transform, false);

        RectTransform winRT = window.GetComponent<RectTransform>();
        winRT.anchorMin = new Vector2(0.5f, 0.5f);
        winRT.anchorMax = new Vector2(0.5f, 0.5f);
        winRT.pivot = new Vector2(0.5f, 0.5f);
        winRT.sizeDelta = new Vector2(600f, 360f);
        winRT.anchoredPosition = Vector2.zero;

        Image winImg = window.GetComponent<Image>();
        winImg.color = new Color(0.15f, 0.15f, 0.2f, 0.98f);

        // Заголовок
        GameObject titleGO = new GameObject("Title",
            typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGO.transform.SetParent(window.transform, false);

        RectTransform titleRT = titleGO.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0f, 1f);
        titleRT.anchorMax = new Vector2(1f, 1f);
        titleRT.pivot = new Vector2(0.5f, 1f);
        titleRT.sizeDelta = new Vector2(-40f, 100f);
        titleRT.anchoredPosition = new Vector2(0f, -20f);

        titleText = titleGO.GetComponent<TextMeshProUGUI>();
        titleText.text = "Купить кейс?";
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.fontSize = 36;
        titleText.color = Color.white;
        titleText.raycastTarget = false;

        // Цена
        GameObject priceGO = new GameObject("PriceText",
            typeof(RectTransform), typeof(TextMeshProUGUI));
        priceGO.transform.SetParent(window.transform, false);

        RectTransform priceRT = priceGO.GetComponent<RectTransform>();
        priceRT.anchorMin = new Vector2(0f, 1f);
        priceRT.anchorMax = new Vector2(1f, 1f);
        priceRT.pivot = new Vector2(0.5f, 1f);
        priceRT.sizeDelta = new Vector2(-40f, 80f);
        priceRT.anchoredPosition = new Vector2(0f, -120f);

        priceText = priceGO.GetComponent<TextMeshProUGUI>();
        priceText.text = "100$";
        priceText.alignment = TextAlignmentOptions.Center;
        priceText.fontSize = 40;
        priceText.color = new Color(1f, 0.85f, 0.2f);
        priceText.raycastTarget = false;

        // Кнопки
        yesButton = CreateButton(window.transform, "YES", "ДА",
            new Color(0.2f, 0.7f, 0.3f),
            new Vector2(-150f, -120f));
        noButton = CreateButton(window.transform, "NO", "НЕТ",
            new Color(0.7f, 0.2f, 0.2f),
            new Vector2(150f, -120f));

        yesButton.onClick.AddListener(OnYes);
        noButton.onClick.AddListener(OnNo);

        panelRoot.SetActive(false);
    }

    private Button CreateButton(Transform parent, string name, string label, Color color, Vector2 offset)
    {
        GameObject go = new GameObject(name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(240f, 100f);
        rt.anchoredPosition = offset;

        Image img = go.GetComponent<Image>();
        img.color = color;

        Button btn = go.GetComponent<Button>();

        GameObject labelGO = new GameObject("Label",
            typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(go.transform, false);

        RectTransform labelRT = labelGO.GetComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.offsetMin = Vector2.zero;
        labelRT.offsetMax = Vector2.zero;

        TextMeshProUGUI t = labelGO.GetComponent<TextMeshProUGUI>();
        t.text = label;
        t.alignment = TextAlignmentOptions.Center;
        t.fontSize = 40;
        t.color = Color.white;
        t.raycastTarget = false;

        return btn;
    }

    public void Show(CaseData data, Action onYes, Action onNo)
    {
        if (panelRoot == null)
            BuildUI();

        this.onYes = onYes;
        this.onNo = onNo;

        if (titleText != null && data != null)
            titleText.text = "Купить кейс?\n" + data.caseName;

        if (priceText != null && data != null)
            priceText.text = data.price.ToString() + "$";

        panelRoot.SetActive(true);
    }

    private void OnYes()
    {
        panelRoot.SetActive(false);
        var cb = onYes;
        onYes = null;
        onNo = null;
        cb?.Invoke();
    }

    private void OnNo()
    {
        panelRoot.SetActive(false);
        var cb = onNo;
        onYes = null;
        onNo = null;
        cb?.Invoke();
    }
}