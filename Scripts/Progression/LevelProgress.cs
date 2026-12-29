using System;
using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Remembers finished levels, stars and best times by scene name,
    /// so you can add or reorder levels later without breaking saves.
    /// </summary>
    public static class LevelProgress
    {
        const string SaveName = "level-progress";

        [Serializable]
        public class Record
        {
            public string Scene;
            public int Stars;
            public float BestTime;
        }

        [Serializable]
        class Data
        {
            public List<Record> Records = new List<Record>();
        }

        static Data data;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => data = null;

        static Data Current => data ?? (data = SaveSystem.Load<Data>(SaveName));

        /// <summary>The saved result, or null when the level was never finished.</summary>
        public static Record Find(string scene) => Current.Records.Find(r => r.Scene == scene);

        public static bool IsFinished(string scene) => Find(scene) != null;

        /// <summary>The first level is open. Every other level opens when the one before it is finished.</summary>
        public static bool IsUnlocked(LevelList list, int index) =>
            index == 0 || (index > 0 && index < list.Count && IsFinished(list.Levels[index - 1].Scene));

        /// <summary>Saves the result and keeps the best stars and time.</summary>
        public static void Complete(string scene, int stars, float seconds)
        {
            Record record = Find(scene);
            if (record == null)
            {
                record = new Record { Scene = scene, Stars = stars, BestTime = seconds };
                Current.Records.Add(record);
            }
            else
            {
                record.Stars = Mathf.Max(record.Stars, stars);
                record.BestTime = Mathf.Min(record.BestTime, seconds);
            }
            SaveSystem.Save(SaveName, Current);
        }

        public static void ResetAll()
        {
            data = new Data();
            SaveSystem.Delete(SaveName);
        }
    }
}
