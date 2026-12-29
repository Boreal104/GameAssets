using System;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Spawns random prefabs in an area, faster and faster if you want.
    /// For enemies, bombs, pickups, obstacles and platforms.
    /// </summary>
    [AddComponentMenu("Boreal/Spawning/Spawner")]
    public class Spawner : MonoBehaviour
    {
        [Serializable] public class PrefabList : WeightedList<GameObject> { }

        [Tooltip("What to spawn. Higher weights appear more often.")]
        public PrefabList Prefabs = new PrefabList();

        [Header("Where")]
        [Tooltip("Size of the box around this object.")]
        public Vector3 AreaSize = new Vector3(10f, 0f, 0f);
        [Tooltip("Optional exact positions, used instead of the box.")]
        public Transform[] Points;
        public bool RandomYRotation;
        [Tooltip("Skip places that are already taken. 0 turns the check off.")]
        [Min(0f)] public float FreeRadius;
        public LayerMask BlockingLayers = ~0;
        public bool Is2D;

        [Header("When")]
        public bool RunOnEnable = true;
        [Tooltip("Random seconds between spawns, from X to Y.")]
        public Vector2 Interval = new Vector2(1f, 2f);
        [Tooltip("The interval shrinks to this share over Ramp Time. 1 means no change.")]
        [Range(0.05f, 1f)] public float FinalIntervalScale = 1f;
        [Min(0f)] public float RampTime = 60f;
        [Tooltip("Limit of objects alive at the same time. 0 means no limit.")]
        [Min(0)] public int MaxAlive = 20;
        [Tooltip("Stop after this many. 0 means endless.")]
        [Min(0)] public int TotalLimit;

        public TriggerEvents.ObjectEvent OnSpawned = new TriggerEvents.ObjectEvent();

        public int AliveCount => alive.Count;
        public bool Running { get; private set; }

        readonly AliveTracker alive = new AliveTracker();
        float timer, runTime;
        int spawned;

        void OnEnable()
        {
            if (RunOnEnable) Begin();
        }

        void OnDisable() => Stop();

        public void Begin()
        {
            Running = true;
            runTime = 0f;
            spawned = 0;
            timer = NextInterval();
        }

        public void Stop() => Running = false;

        public void Clear() => alive.DespawnAll();

        void Update()
        {
            if (!Running) return;
            runTime += Time.deltaTime;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = NextInterval();
            if (MaxAlive > 0 && alive.Count >= MaxAlive) return;
            if (SpawnOne() != null && TotalLimit > 0 && ++spawned >= TotalLimit) Stop();
        }

        float NextInterval()
        {
            float progress = RampTime > 0f ? Mathf.Clamp01(runTime / RampTime) : 1f;
            return UnityEngine.Random.Range(Interval.x, Interval.y) * Mathf.Lerp(1f, FinalIntervalScale, progress);
        }

        /// <summary>Spawns right now. Returns null when no free place was found.</summary>
        public GameObject SpawnOne()
        {
            GameObject prefab = Prefabs.Pick();
            if (prefab == null) return null;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector3 position = PickPosition();
                if (!IsFree(position)) continue;
                Quaternion rotation = RandomYRotation
                    ? Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f)
                    : prefab.transform.rotation;
                GameObject instance = Pool.Spawn(prefab, position, rotation);
                alive.Add(instance);
                OnSpawned.Invoke(instance);
                return instance;
            }
            return null;
        }

        Vector3 PickPosition()
        {
            if (Points != null && Points.Length > 0)
            {
                Transform point = Points.RandomItem();
                if (point != null) return point.position;
            }
            Vector3 local = new Bounds(Vector3.zero, AreaSize).RandomPoint();
            return transform.position + transform.rotation * local;
        }

        bool IsFree(Vector3 position)
        {
            if (FreeRadius <= 0f) return true;
            return Is2D
                ? Physics2D.OverlapCircle(position, FreeRadius, BlockingLayers) == null
                : !Physics.CheckSphere(position, FreeRadius, BlockingLayers);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, AreaSize);
        }
    }
}
