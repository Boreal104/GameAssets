using UnityEngine;
using UnityEngine.SceneManagement;

namespace Boreal
{
    /// <summary>
    /// Ends the level: measures the time, saves stars and opens the next level.
    /// Add a trigger collider for a finish line, or call Finish from any event.
    /// </summary>
    [AddComponentMenu("Boreal/Progression/Level Finish")]
    public class LevelFinish : MonoBehaviour
    {
        public LevelList Levels;
        public string PlayerTag = "Player";

        [Tooltip("Sends 1 to 3 stars. Use it to open your win screen.")]
        public WaveSpawner.IntEvent OnFinished = new WaveSpawner.IntEvent();

        public float Seconds { get; private set; }
        public bool IsFinished { get; private set; }

        void Update()
        {
            if (!IsFinished) Seconds += Time.deltaTime;
        }

        void OnTriggerEnter(Collider other) => Check(other.gameObject, other.attachedRigidbody);
        void OnTriggerEnter2D(Collider2D other) => Check(other.gameObject, other.attachedRigidbody);

        void Check(GameObject other, Component body)
        {
            if (other.CompareTag(PlayerTag) || (body != null && body.CompareTag(PlayerTag))) Finish();
        }

        public void Finish()
        {
            if (IsFinished) return;
            IsFinished = true;
            string scene = SceneManager.GetActiveScene().name;
            int index = Levels != null ? Levels.IndexOf(scene) : -1;
            int stars = index >= 0 ? Levels.StarsFor(index, Seconds) : 3;
            LevelProgress.Complete(scene, stars, Seconds);
            OnFinished.Invoke(stars);
        }

        /// <summary>Loads the next level in the list. Does nothing after the last one.</summary>
        public void LoadNext()
        {
            if (Levels == null) return;
            int next = Levels.IndexOf(SceneManager.GetActiveScene().name) + 1;
            if (next > 0 && next < Levels.Count) SceneLoader.Load(Levels.Levels[next].Scene);
        }
    }
}
