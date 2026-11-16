using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string Path(string key)
    {
        return System.IO.Path.Combine(Application.persistentDataPath, key + ".json");
    }

    public static void Save<T>(string key, T data)
    {
        try
        {
            string path = Path(key);
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json);
            Debug.Log($"[SAVE] {key} сохранён в {path}. Размер: {json.Length} байт.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SAVE] Ошибка {key}: {e}");
        }
    }

    public static T Load<T>(string key, T defaultValue = default)
    {
        try
        {
            string path = Path(key);
            if (!File.Exists(path))
            {
                Debug.Log($"[SAVE] {key} не найден.");
                return defaultValue;
            }

            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            Debug.Log($"[SAVE] {key} загружен.");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SAVE] Ошибка {key}: {e}");
            return defaultValue;
        }
    }

    public static bool Exists(string key)
    {
        return File.Exists(Path(key));
    }

    public static void Delete(string key)
    {
        try
        {
            string path = Path(key);
            if (File.Exists(path)) File.Delete(path);
        }
        catch { }
    }
}