using UnityEngine;
using System.IO;

namespace DefaultNamespace.Saving
{
    public static class SaveSystem
    {
        private static string savePath = Application.persistentDataPath + "/savefile.json";

        public static void SaveGame(SaveData data)
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
            Debug.Log("Game saved at: " + savePath);
        }

        public static SaveData LoadGame()
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);
                var data = JsonUtility.FromJson<SaveData>(json);
                Debug.Log("Game loaded from: " + savePath);
                return data;
            }
            else
            {
                Debug.LogWarning("Save file not found!");
                return new SaveData();
            }
        }

        public static bool HasSave()
        {
            return File.Exists(savePath);
        }
    }
}