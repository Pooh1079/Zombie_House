using UnityEngine;

public class BuildCell : MonoBehaviour
{
    public bool blocked;

    [HideInInspector] public int gridX;
    [HideInInspector] public int gridY;

    void OnMouseDown()
    {
        if (BuildSystem.Instance == null) return;
        if (!BuildSystem.Instance.building) return;
        if (blocked) return;

        BuildSystem.Instance.PlaceTurret(transform.position);

        blocked = true;
        SetBlocked(true);
    }

    // ⚠️ ВОЗВРАЩАЕМ МЕТОД
    public void SetBlocked(bool value)
    {
        blocked = value;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        if (blocked)
            sr.color = new Color(1f, 0f, 0f, 0.45f);  // красный
        else
            sr.color = new Color(0f, 1f, 0f, 0.35f);  // зелёный
    }
}