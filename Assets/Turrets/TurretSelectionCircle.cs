
using UnityEngine;

public class TurretSelectionCircle : MonoBehaviour
{
    [Header("Circle")]
    public float radius = 0.8f;

    [Header("Dashed Line")]
    public int segments = 32;
    public int visibleSegments = 4;

    [Header("Appearance")]
    public float lineWidth = 0.035f;
    public Color circleColor = Color.green;

    [Header("Sorting")]
    public string sortingLayerName = "Default";
    public int sortingOrder = 20;

    private GameObject circleObject;

    private void Awake()
    {
        CreateCircle();
        HideCircle();
    }

    private void CreateCircle()
    {
        if (circleObject != null)
            return;

        circleObject = new GameObject("Selection Circle");

        circleObject.transform.SetParent(transform);
        circleObject.transform.localPosition = Vector3.zero;
        circleObject.transform.localRotation = Quaternion.identity;
        circleObject.transform.localScale = Vector3.one;

        CreateDashedCircle();
    }

    private void CreateDashedCircle()
    {
        int safeSegments = Mathf.Max(8, segments);
        int safeVisibleSegments = Mathf.Clamp(
            visibleSegments,
            1,
            safeSegments - 1
        );

        float step = 360f / safeSegments;

        for (int i = 0; i < safeSegments; i++)
        {
            int next = (i + 1) % safeSegments;

            // Пропускаем часть сегментов,
            // чтобы получилась пунктирная линия.
            if (i % 2 != 0)
                continue;

            GameObject part =
                new GameObject("Dash_" + i);

            part.transform.SetParent(circleObject.transform);
            part.transform.localPosition = Vector3.zero;
            part.transform.localRotation =
                Quaternion.identity;
            part.transform.localScale =
                Vector3.one;

            LineRenderer line =
                part.AddComponent<LineRenderer>();

            line.useWorldSpace = false;

            line.positionCount = 2;

            line.startWidth = lineWidth;
            line.endWidth = lineWidth;

            line.startColor = circleColor;
            line.endColor = circleColor;

            line.sortingLayerName =
                sortingLayerName;

            line.sortingOrder =
                sortingOrder;

            line.material =
                CreateMaterial();

            float angle1 =
                step * i * Mathf.Deg2Rad;

            float angle2 =
                step * (i + 1) * Mathf.Deg2Rad;

            Vector3 point1 =
                new Vector3(
                    Mathf.Cos(angle1) * radius,
                    Mathf.Sin(angle1) * radius,
                    0f
                );

            Vector3 point2 =
                new Vector3(
                    Mathf.Cos(angle2) * radius,
                    Mathf.Sin(angle2) * radius,
                    0f
                );

            line.SetPosition(0, point1);
            line.SetPosition(1, point2);
        }
    }

    private Material CreateMaterial()
    {
        Shader shader =
            Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        Material material =
            new Material(shader);

        material.color = circleColor;

        return material;
    }

    public void ShowCircle()
    {
        if (circleObject == null)
            CreateCircle();

        circleObject.SetActive(true);
    }

    public void HideCircle()
    {
        if (circleObject != null)
            circleObject.SetActive(false);
    }

    public bool IsVisible()
    {
        return circleObject != null &&
               circleObject.activeSelf;
    }

    private void OnDestroy()
    {
        if (circleObject != null)
        {
            Destroy(circleObject);
        }
    }
}
