using System;
using System.IO;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Saves any [Serializable] class as JSON in Application.persistentDataPath.
    /// SaveSystem.Save("progress", data);
    /// var data = SaveSystem.Load&lt;MyData&gt;("progress");
    /// </summary>
    public static class SaveSystem
    {
        static string PathFor(string name) => Path.Combine(Application.persistentDataPath, name + ".json");

        public static bool Exists(string name) => File.Exists(PathFor(name));

        public static void Save<T>(string name, T data) where T : class
        {
            string path = PathFor(name);
            string temp = path + ".tmp";
            try
            {
                // Write to a second file first, so a crash cannot leave a half-written save.
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: could not save '{name}'. {e.Message}");
            }
        }

        /// <summary>Returns a new T when there is no save, or when the save cannot be read.</summary>
        public static T Load<T>(string name) where T : class, new()
        {
            string path = PathFor(name);
            // The .tmp file is only left behind if the game stopped between the delete and the move.
            if (!File.Exists(path) && File.Exists(path + ".tmp")) path += ".tmp";
            if (!File.Exists(path)) return new T();
            try
            {
                return JsonUtility.FromJson<T>(File.ReadAllText(path)) ?? new T();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"SaveSystem: could not read '{name}', using defaults. {e.Message}");
                return new T();
            }
        }

        public static void Delete(string name)
        {
            File.Delete(PathFor(name));
            File.Delete(PathFor(name) + ".tmp");
        }
    }
}
