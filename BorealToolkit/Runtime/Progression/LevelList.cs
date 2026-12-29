using System;
using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// The levels of your game in order. Create it with Assets > Create > Boreal > Level List,
    /// and add every scene to the Build Settings too.
    /// </summary>
    [CreateAssetMenu(menuName = "Boreal/Level List", fileName = "Level List")]
    public class LevelList : ScriptableObject
    {
        [Serializable]
        public class Level
        {
            [Tooltip("Exact scene name.")]
            public string Scene;
            public string Title;
            public Sprite Picture;
            [Tooltip("Finish within these seconds for 3 stars and 2 stars. 0 turns a limit off.")]
            public float ThreeStarTime;
            public float TwoStarTime;
        }

        public List<Level> Levels = new List<Level>();

        public int Count => Levels.Count;

        /// <summary>Position in the list, or -1.</summary>
        public int IndexOf(string scene) => Levels.FindIndex(level => level.Scene == scene);

        /// <summary>Finishing always gives at least one star.</summary>
        public int StarsFor(int index, float seconds)
        {
            Level level = Levels[index];
            if (level.ThreeStarTime <= 0f || seconds <= level.ThreeStarTime) return 3;
            if (level.TwoStarTime <= 0f || seconds <= level.TwoStarTime) return 2;
            return 1;
        }
    }
}
