using System;
using System.IO;
using UnityEngine;

namespace Core.Saves
{
    public static class SavesManager
    {
        private static string Path => Application.persistentDataPath;

        public static void Save(SaveObject data, string path) =>
            File.WriteAllText(Path + path, JsonUtility.ToJson(data));

        public static T Load<T>(string path) where T : SaveObject
        {
            if (!File.Exists(Path + path)) return null;

            try
            {
                return JsonUtility.FromJson<T>(File.ReadAllText(Path + path));
            }
            catch (ArgumentException)
            {
                // Old binary saves are not valid JSON. Treat them as missing.
                return null;
            }
        }
    }
}
