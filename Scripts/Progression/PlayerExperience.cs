using UnityEngine;

namespace Boreal
{
    /// <summary>XP and levels. Extra XP carries over, and one big reward can give several levels.</summary>
    [AddComponentMenu("Boreal/Progression/Player Experience")]
    public class PlayerExperience : MonoBehaviour
    {
        [Tooltip("XP needed to go from level 1 to level 2.")]
        [Min(1)] public int FirstLevelCost = 100;
        [Tooltip("Each level costs this many times more than the one before.")]
        [Min(1f)] public float CostGrowth = 1.25f;
        [Tooltip("0 means no limit.")]
        [Min(0)] public int MaxLevel;
        [Tooltip("Leave empty to start fresh every run.")]
        public string SaveKey = "";

        [Tooltip("Sends progress to the next level from 0 to 1. Connect a StatBar.")]
        public Health.FloatEvent OnProgress = new Health.FloatEvent();
        public WaveSpawner.IntEvent OnLevelUp = new WaveSpawner.IntEvent();

        public int Level { get; private set; } = 1;
        public int Current { get; private set; }
        public int NextLevelCost => CostOf(Level, FirstLevelCost, CostGrowth);
        public bool IsMaxLevel => MaxLevel > 0 && Level >= MaxLevel;

        void Start()
        {
            if (SaveKey != "")
            {
                Level = Mathf.Max(1, PlayerPrefs.GetInt(SaveKey + ".Level", 1));
                Current = PlayerPrefs.GetInt(SaveKey + ".XP", 0);
            }
            SendProgress();
        }

        public void Add(int amount)
        {
            if (amount <= 0 || IsMaxLevel) return;
            Current += amount;
            while (!IsMaxLevel && Current >= NextLevelCost)
            {
                Current -= NextLevelCost;
                Level++;
                OnLevelUp.Invoke(Level);
            }
            if (IsMaxLevel) Current = 0;
            if (SaveKey != "")
            {
                PlayerPrefs.SetInt(SaveKey + ".Level", Level);
                PlayerPrefs.SetInt(SaveKey + ".XP", Current);
            }
            SendProgress();
        }

        void SendProgress() => OnProgress.Invoke(IsMaxLevel ? 1f : (float)Current / NextLevelCost);

        public static int CostOf(int level, int firstCost, float growth) =>
            (int)System.Math.Min(int.MaxValue, System.Math.Round(firstCost * System.Math.Pow(growth, level - 1)));
    }
}
