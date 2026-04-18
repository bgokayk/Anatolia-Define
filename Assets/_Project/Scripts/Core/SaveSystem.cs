using System;
using System.IO;
using UnityEngine;

namespace Define.Core
{
    /// <summary>
    /// JSON tabanli save system. Application.persistentDataPath altinda save.json olarak yazilir.
    /// Su an placeholder implementasyon — gelecekte InventorySystem, kazi alani durumu,
    /// dukkan stok, personel vs. serialize edilecek.
    /// </summary>
    public static class SaveSystem
    {
        private const string FILE_NAME = "save.json";

        [Serializable]
        public class SaveData
        {
            public int money;
            public int currentDay;
            public float currentHour;
            public string currentRegion = "Catalhoyuk";
            public int version = 1;
        }

        private static string SavePath => Path.Combine(Application.persistentDataPath, FILE_NAME);

        public static void Save(SaveData data)
        {
            if (data == null) return;
            try
            {
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                File.WriteAllText(SavePath, json);
                Debug.Log($"[SaveSystem] Saved to {SavePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Save failed: {ex.Message}");
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                    return null;
                string json = File.ReadAllText(SavePath);
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Load failed: {ex.Message}");
                return null;
            }
        }

        public static bool HasSave() => File.Exists(SavePath);

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Delete failed: {ex.Message}");
            }
        }
    }
}
