using System;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Survival waves in a ring around the player. Every wave has more and stronger enemies.
    /// </summary>
    [AddComponentMenu("Boreal/Spawning/Wave Spawner")]
    public class WaveSpawner : MonoBehaviour
    {
        [Serializable] public class IntEvent : UnityEvent<int> { }

        public Spawner.PrefabList Enemies = new Spawner.PrefabList();
        [Tooltip("Enemies appear around this object. Finds the Player tag when empty.")]
        public Transform Center;
        public float MinDistance = 12f;
        public float MaxDistance = 18f;
        [Tooltip("Side-view and top-down 2D: spawn on the X/Y plane.")]
        public bool Is2D;
        [Tooltip("3D only: place enemies on this ground. Nothing means the height of the center.")]
        public LayerMask GroundLayers;

        [Header("Waves")]
        public bool StartAutomatically = true;
        [Tooltip("0 means endless.")]
        [Min(0)] public int WaveCount;
        [Min(1)] public int FirstWaveSize = 5;
        [Min(0)] public int ExtraPerWave = 2;
        [Min(0f)] public float SpawnInterval = 0.5f;
        [Min(0f)] public float TimeBetweenWaves = 5f;
        [Tooltip("0.15 makes ChaseEnemy 15% stronger every wave.")]
        [Min(0f)] public float StrengthPerWave = 0.15f;

        public IntEvent OnWaveStarted = new IntEvent();
        public IntEvent OnWaveCleared = new IntEvent();
        public UnityEvent OnAllWavesCleared = new UnityEvent();

        /// <summary>1 during the first wave.</summary>
        public int Wave { get; private set; }
        public int EnemiesLeft => alive.Count + leftToSpawn;
        public bool Running { get; private set; }

        readonly AliveTracker alive = new AliveTracker();
        int leftToSpawn;
        float timer;
        bool waiting;

        void Start()
        {
            if (Center == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                Center = player != null ? player.transform : transform;
            }
            if (StartAutomatically) Begin();
        }

        public void Begin()
        {
            alive.DespawnAll();
            Wave = 0;
            Running = true;
            StartWave();
        }

        public void Stop()
        {
            Running = false;
            leftToSpawn = 0;
        }

        void Update()
        {
            if (!Running || Center == null) return;
            timer -= Time.deltaTime;

            if (waiting)
            {
                if (timer <= 0f) StartWave();
                return;
            }
            if (leftToSpawn > 0)
            {
                if (timer > 0f) return;
                timer = SpawnInterval;
                leftToSpawn--;
                SpawnEnemy();
                return;
            }
            if (alive.Count > 0) return;

            OnWaveCleared.Invoke(Wave);
            if (WaveCount > 0 && Wave >= WaveCount)
            {
                Running = false;
                OnAllWavesCleared.Invoke();
                return;
            }
            waiting = true;
            timer = TimeBetweenWaves;
        }

        void StartWave()
        {
            waiting = false;
            Wave++;
            leftToSpawn = FirstWaveSize + ExtraPerWave * (Wave - 1);
            timer = 0f;
            OnWaveStarted.Invoke(Wave);
        }

        void SpawnEnemy()
        {
            GameObject prefab = Enemies.Pick();
            if (prefab == null) return;
            GameObject enemy = Pool.Spawn(prefab, PickPosition(), Quaternion.identity);
            alive.Add(enemy);
            if (enemy.TryGetComponent(out ChaseEnemy chase)) chase.SetStrength(1f + StrengthPerWave * (Wave - 1));
        }

        Vector3 PickPosition()
        {
            float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            float distance = UnityEngine.Random.Range(MinDistance, MaxDistance);
            float x = Mathf.Cos(angle) * distance, y = Mathf.Sin(angle) * distance;
            if (Is2D) return Center.position + new Vector3(x, y, 0f);

            Vector3 position = Center.position + new Vector3(x, 0f, y);
            if (GroundLayers.value != 0 &&
                Physics.Raycast(position + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 200f, GroundLayers))
                position = hit.point;
            return position;
        }
    }
}
