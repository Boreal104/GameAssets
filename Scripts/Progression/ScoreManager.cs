using UnityEngine;

namespace Boreal
{
    /// <summary>Score with a saved high score: ScoreManager.Instance.Add(10).</summary>
    [AddComponentMenu("Boreal/Progression/Score Manager")]
    public class ScoreManager : Singleton<ScoreManager>
    {
        [Tooltip("Use another key for each game mode.")]
        public string SaveKey = "HighScore";
        [Tooltip("Points per second, for endless runners.")]
        public float PointsPerSecond;

        public WaveSpawner.IntEvent OnScoreChanged = new WaveSpawner.IntEvent();
        public WaveSpawner.IntEvent OnNewHighScore = new WaveSpawner.IntEvent();

        public int Score { get; private set; }
        public int HighScore { get; private set; }

        float fraction;

        protected override void Awake()
        {
            base.Awake();
            HighScore = PlayerPrefs.GetInt(SaveKey, 0);
        }

        void Start() => OnScoreChanged.Invoke(Score);

        void Update()
        {
            if (PointsPerSecond <= 0f) return;
            fraction += PointsPerSecond * Time.deltaTime;
            if (fraction < 1f) return;
            int whole = Mathf.FloorToInt(fraction);
            fraction -= whole;
            Add(whole);
        }

        public void Add(int points)
        {
            Score += points;
            OnScoreChanged.Invoke(Score);
        }

        public void ResetScore()
        {
            fraction = 0f;
            Score = 0;
            OnScoreChanged.Invoke(Score);
        }

        /// <summary>Call at game over. Returns true for a new high score.</summary>
        public bool Submit()
        {
            if (Score <= HighScore) return false;
            HighScore = Score;
            PlayerPrefs.SetInt(SaveKey, HighScore);
            PlayerPrefs.Save();
            OnNewHighScore.Invoke(HighScore);
            return true;
        }

        /// <summary>UnityEvent-friendly version of Submit.</summary>
        public void SubmitScore() => Submit();
    }
}
