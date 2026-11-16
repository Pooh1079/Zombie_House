using System.Collections.Generic;
using UnityEngine;

public class TurretUnlockManager : MonoBehaviour
{
    public static TurretUnlockManager Instance;

    private const string SAVE_KEY =
        "UNLOCKED_TURRETS_V1";

    private HashSet<string> unlockedTurrets =
        new HashSet<string>();

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadUnlockedTurrets();
    }

    private void LoadUnlockedTurrets()
    {
        unlockedTurrets.Clear();

        string saved =
            PlayerPrefs.GetString(
                SAVE_KEY,
                ""
            );

        if (string.IsNullOrEmpty(saved))
            return;

        string[] ids =
            saved.Split('|');

        foreach (string id in ids)
        {
            if (
                !string.IsNullOrEmpty(id)
            )
            {
                unlockedTurrets.Add(id);
            }
        }

        Debug.Log(
            "TURRETS: загружено открытых = " +
            unlockedTurrets.Count
        );
    }

    private void SaveUnlockedTurrets()
    {
        string saved =
            string.Join(
                "|",
                unlockedTurrets
            );

        PlayerPrefs.SetString(
            SAVE_KEY,
            saved
        );

        PlayerPrefs.Save();
    }

    public bool IsUnlocked(
        TurretData turret
    )
    {
        if (turret == null)
            return false;

        return IsUnlocked(
            turret.turretID
        );
    }

    public bool IsUnlocked(
        string turretID
    )
    {
        if (string.IsNullOrEmpty(turretID))
            return false;

        return unlockedTurrets.Contains(
            turretID
        );
    }

    public bool UnlockTurret(
        TurretData turret
    )
    {
        if (turret == null)
            return false;

        return UnlockTurret(
            turret.turretID
        );
    }

    public bool UnlockTurret(
        string turretID
    )
    {
        if (string.IsNullOrEmpty(turretID))
            return false;

        if (
            unlockedTurrets.Contains(
                turretID
            )
        )
        {
            return false;
        }

        unlockedTurrets.Add(
            turretID
        );

        SaveUnlockedTurrets();

        Debug.Log(
            "TURRET UNLOCKED: " +
            turretID
        );

        return true;
    }

    public List<string> GetUnlockedTurretIDs()
    {
        return new List<string>(
            unlockedTurrets
        );
    }
}