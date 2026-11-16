using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ResponsiveBackground : MonoBehaviour
{
    [Header("Настройки")]
    public float referenceWidth = 1920f;
    public float referenceHeight = 1080f;

    private RectTransform rectTransform;
    private Image image;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        UpdateBackground();
    }

    private void Start()
    {
        UpdateBackground();
    }

    private void Update()
    {
        UpdateBackground();
    }

    private void UpdateBackground()
    {
        if (rectTransform == null || image == null)
            return;

        RectTransform parent = rectTransform.parent as RectTransform;

        if (parent == null)
            return;

        float width = parent.rect.width;
        float height = parent.rect.height;

        if (width <= 0 || height <= 0)
            return;

        // Соотношение экрана
        float screenAspect = width / height;

        // Соотношение исходного фона
        float imageAspect = referenceWidth / referenceHeight;

        float scale;

        if (screenAspect > imageAspect)
        {
            // Экран шире
            scale = width / referenceWidth;
        }
        else
        {
            // Экран выше/уже
            scale = height / referenceHeight;
        }

        rectTransform.sizeDelta =
            new Vector2(
                referenceWidth * scale,
                referenceHeight * scale
            );

        rectTransform.anchoredPosition = Vector2.zero;
    }
}