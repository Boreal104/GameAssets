using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Drop-in replacement for Instantiate/Destroy that reuses objects.
    /// Reset per-spawn state in OnEnable, because Awake and Start only run once per object.
    /// </summary>
    public static class Pool
    {
        static readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => pools.Clear();

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null) return null;

            GameObject instance = null;
            if (pools.TryGetValue(prefab, out Stack<GameObject> stack))
                while (stack.Count > 0 && instance == null)
                    instance = stack.Pop(); // entries turn null when their scene is unloaded

            if (instance == null)
            {
                instance = Object.Instantiate(prefab, position, rotation, parent);
                if (!instance.TryGetComponent(out PooledObject created)) created = instance.AddComponent<PooledObject>();
                created.Prefab = prefab;
                created.IsSpawned = true;
                created.SpawnId++;
                return instance;
            }

            PooledObject pooled = instance.GetComponent<PooledObject>();
            pooled.IsSpawned = true;
            pooled.SpawnId++;
            instance.transform.SetParent(parent);
            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
            return instance;
        }

        /// <summary>Returns the object to its pool, or destroys it when it was not spawned by Pool.</summary>
        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;
            if (!instance.TryGetComponent(out PooledObject pooled) || pooled.Prefab == null)
            {
                Object.Destroy(instance);
                return;
            }
            if (!pooled.IsSpawned) return;

            pooled.IsSpawned = false;
            instance.SetActive(false);
            if (!pools.TryGetValue(pooled.Prefab, out Stack<GameObject> stack))
                pools[pooled.Prefab] = stack = new Stack<GameObject>();
            stack.Push(instance);
        }

        /// <summary>Creates objects ahead of time to avoid a hitch in the middle of the game.</summary>
        public static void Prewarm(GameObject prefab, int count)
        {
            var created = new List<GameObject>(count);
            for (int i = 0; i < count; i++) created.Add(Spawn(prefab, Vector3.zero, Quaternion.identity));
            foreach (GameObject instance in created) Despawn(instance);
        }
    }
}
