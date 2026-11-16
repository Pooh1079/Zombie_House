using System.Collections;
using UnityEngine;

public class BuildTurretSlots : MonoBehaviour
{
    [Header("Exactly 6 slots")]
    public BuildTurretSlot[] slots =
        new BuildTurretSlot[6];

    private Coroutine refreshRoutine;

    // =========================================================
    // ENABLE
    // =========================================================

    private void OnEnable()
    {
        if (refreshRoutine != null)
        {
            StopCoroutine(
                refreshRoutine
            );
        }

        refreshRoutine =
            StartCoroutine(
                RefreshWhenReady()
            );
    }

    // =========================================================
    // WAIT FOR INVENTORY
    // =========================================================

    private IEnumerator RefreshWhenReady()
    {
        for (int i = 0; i < 30; i++)
        {
            if (
                InventoryManager.Instance != null &&
                InventoryManager.Instance.DataLoaded
            )
            {
                Refresh();

                yield break;
            }

            yield return null;
        }

        Refresh();
    }

    // =========================================================
    // REFRESH
    // =========================================================

    public void Refresh()
    {
        if (slots == null)
            return;

        for (
            int i = 0;
            i < slots.Length;
            i++
        )
        {
            if (slots[i] == null)
                continue;

            TurretData turret = null;

            if (InventoryManager.Instance != null)
            {
                turret =
                    InventoryManager.Instance
                        .GetSelectedTurret(i);
            }

            if (turret != null)
            {
                slots[i].Setup(
                    turret
                );
            }
            else
            {
                slots[i].ClearSlot();
            }
        }
    }
}