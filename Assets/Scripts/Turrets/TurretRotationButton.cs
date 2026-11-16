using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretRotationButton : MonoBehaviour
{
    private Turret turret;

    private Canvas canvas;
    private Button button;

    public void Initialize(
        Turret targetTurret,
        float size
    )
    {
        turret =
            targetTurret;

        // =====================================================
        // CANVAS
        // =====================================================

        GameObject canvasObject =
            new GameObject(
                "RotationButtonCanvas"
            );

        canvasObject.transform.SetParent(
            transform,
            false
        );

        canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode =
            RenderMode.WorldSpace;

        canvasObject.AddComponent<
            CanvasScaler
        >();

        canvasObject.AddComponent<
            GraphicRaycaster
        >();

        RectTransform canvasRect =
            canvas.GetComponent<
                RectTransform
            >();

        canvasRect.sizeDelta =
            new Vector2(
                size,
                size
            );

        canvasRect.localScale =
            new Vector3(
                0.01f,
                0.01f,
                0.01f
            );

        // =====================================================
        // BUTTON
        // =====================================================

        GameObject buttonObject =
            new GameObject(
                "RotateButton"
            );

        buttonObject.transform.SetParent(
            canvasObject.transform,
            false
        );

        button =
            buttonObject.AddComponent<
                Button
            >();

        Image image =
            buttonObject.AddComponent<
                Image
            >();

        image.color =
            new Color(
                1f,
                1f,
                1f,
                0.9f
            );

        RectTransform buttonRect =
            buttonObject.GetComponent<
                RectTransform
            >();

        buttonRect.anchorMin =
            Vector2.zero;

        buttonRect.anchorMax =
            Vector2.one;

        buttonRect.offsetMin =
            Vector2.zero;

        buttonRect.offsetMax =
            Vector2.zero;

        // =====================================================
        // TEXT
        // =====================================================

        GameObject textObject =
            new GameObject(
                "RotateText"
            );

        textObject.transform.SetParent(
            buttonObject.transform,
            false
        );

        TextMeshProUGUI text =
            textObject.AddComponent<
                TextMeshProUGUI
            >();

        text.text = "↻";

        text.fontSize = 34f;

        text.alignment =
            TextAlignmentOptions.Center;

        text.color =
            Color.black;

        RectTransform textRect =
            text.GetComponent<
                RectTransform
            >();

        textRect.anchorMin =
            Vector2.zero;

        textRect.anchorMax =
            Vector2.one;

        textRect.offsetMin =
            Vector2.zero;

        textRect.offsetMax =
            Vector2.zero;

        // =====================================================
        // CLICK
        // =====================================================

        button.onClick.AddListener(
            RotateTurret
        );
    }

    private void RotateTurret()
    {
        if (turret == null)
            return;

        turret.RotateManual();
    }

    private void LateUpdate()
    {
        if (Camera.main == null)
            return;

        if (canvas == null)
            return;

        canvas.transform.rotation =
            Camera.main.transform.rotation;
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(
                RotateTurret
            );
        }
    }
}