using System;
using System.IO;
using UnityEngine;

namespace Core.Saves
{
    public static class SavesManager
    {
        private static string Path => Application.persistentDataPath;

        /// <summary>
        ///     Writes through a temporary file so a crash or a full disk cannot leave
        ///     a half-written save. The previous file is kept as a <c>.bak</c> copy.
        /// </summary>
        public static void Save(SaveObject data, string path)
        {
            var fullPath = Path + path;
            var tempPath = fullPath + ".tmp";
            var backupPath = fullPath + ".bak";

            try
            {
                File.WriteAllText(tempPath, JsonUtility.ToJson(data));

                if (File.Exists(backupPath)) File.Delete(backupPath);

                if (File.Exists(fullPath))
                    File.Replace(tempPath, fullPath, backupPath);
                else
                    File.Move(tempPath, fullPath);
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to write save '{path}': {exception.Message}");

                try
                {
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                }
                catch (Exception cleanupException)
                {
                    Debug.LogWarning(
                        $"Could not clean up '{tempPath}': {cleanupException.Message}");
                }
            }
        }

        public static T Load<T>(string path) where T : SaveObject
        {
            var fullPath = Path + path;
            if (!File.Exists(fullPath)) return null;

            try
            {
                var data = JsonUtility.FromJson<T>(File.ReadAllText(fullPath));

                if (data != null) return data;

                Debug.LogWarning($"Save '{path}' is empty.");
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not read save '{path}': {exception.Message}");
            }

            return null;
        }
    }
}
