using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HorizontalScrollBuilder : MonoBehaviour
{
    [Header("Настройки")]
    public float viewportWidth = 1000f;
    public float viewportHeight = 300f;
    public float spacing = 20f;
    public float sidePadding = 20f;

    [Header("Режим: префабы")]
    public List<GameObject> bannerPrefabs = new List<GameObject>();

    [Header("Режим: объекты из сцены")]
    public List<GameObject> bannersInScene = new List<GameObject>();

    [Header("Опции")]
    public bool usePrefabs = true;

    private ScrollRect scrollRect;
    private RectTransform content;
    private GameObject scrollRoot;
    private readonly List<GameObject> spawnedBanners = new List<GameObject>();

    private void Start()
    {
        Build();
    }

    private void OnDestroy()
    {
        DestroyScroll();
    }

    public void Build()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("[HorizontalScroll] Canvas не найден!");
            return;
        }

        // --- ScrollView ---
        scrollRoot = new GameObject("HorizontalScroll",
            typeof(RectTransform), typeof(ScrollRect));
        scrollRoot.transform.SetParent(canvas.transform, false);

        RectTransform scrollRT = scrollRoot.GetComponent<RectTransform>();
        scrollRT.anchorMin = new Vector2(0.5f, 0.5f);
        scrollRT.anchorMax = new Vector2(0.5f, 0.5f);
        scrollRT.pivot = new Vector2(0.5f, 0.5f);
        scrollRT.sizeDelta = new Vector2(viewportWidth, viewportHeight);
        scrollRT.anchoredPosition = Vector2.zero;

        scrollRect = scrollRoot.GetComponent<ScrollRect>();
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;
        scrollRect.scrollSensitivity = 60f;

        // --- Viewport ---
        GameObject viewportGO = new GameObject("Viewport",
            typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        viewportGO.transform.SetParent(scrollRoot.transform, false);

        RectTransform vpRT = viewportGO.GetComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero;
        vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = Vector2.zero;
        vpRT.offsetMax = Vector2.zero;

        Image vpImage = viewportGO.GetComponent<Image>();
        vpImage.color = new Color(0f, 0f, 0f, 0.001f);
        vpImage.raycastTarget = true;

        scrollRect.viewport = vpRT;

        // --- Content ---
        GameObject contentGO = new GameObject("Content",
            typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        contentGO.transform.SetParent(viewportGO.transform, false);

        content = contentGO.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(0f, 1f);
        content.pivot = new Vector2(0f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0f, viewportHeight);

        HorizontalLayoutGroup hlg = contentGO.GetComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.spacing = spacing;
        hlg.padding = new RectOffset((int)sidePadding, (int)sidePadding, 0, 0);
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        ContentSizeFitter fitter = contentGO.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

        scrollRect.content = content;

        Populate();

        Debug.Log($"[HorizontalScroll] Готово. Баннеров: {spawnedBanners.Count}");
    }

    private void Populate()
    {
        if (usePrefabs)
        {
            foreach (GameObject prefab in bannerPrefabs)
            {
                if (prefab == null) continue;
                GameObject instance = Instantiate(prefab, content);
                spawnedBanners.Add(instance);
            }
        }
        else
        {
            foreach (GameObject banner in bannersInScene)
            {
                if (banner == null) continue;
                banner.transform.SetParent(content, false);
                spawnedBanners.Add(banner);
            }
        }
    }

    public GameObject AddBanner(GameObject prefab)
    {
        if (content == null || prefab == null) return null;
        GameObject instance = Instantiate(prefab, content);
        spawnedBanners.Add(instance);
        return instance;
    }

    public GameObject AddBannerFromScene(GameObject banner)
    {
        if (content == null || banner == null) return null;
        banner.transform.SetParent(content, false);
        spawnedBanners.Add(banner);
        return banner;
    }

    public void ClearBanners()
    {
        foreach (GameObject b in spawnedBanners)
            if (b != null) Destroy(b);
        spawnedBanners.Clear();
    }

    private void DestroyScroll()
    {
        if (scrollRoot != null)
        {
            Destroy(scrollRoot);
            scrollRoot = null;
        }

        spawnedBanners.Clear();
        content = null;
        scrollRect = null;
    }
}