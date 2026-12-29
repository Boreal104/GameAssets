using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Counts how many of the objects you spawned still exist.
    /// Replaces calling FindGameObjectsWithTag every frame.
    /// </summary>
    public class AliveTracker
    {
        struct Entry
        {
            public GameObject Object;
            public PooledObject Pooled;
            public int SpawnId;

            public bool IsAlive => Object != null && Object.activeInHierarchy
                && (Pooled == null || Pooled.SpawnId == SpawnId);
        }

        readonly List<Entry> entries = new List<Entry>();

        public int Count
        {
            get
            {
                entries.RemoveAll(e => !e.IsAlive);
                return entries.Count;
            }
        }

        public void Add(GameObject instance)
        {
            if (instance == null) return;
            instance.TryGetComponent(out PooledObject pooled);
            entries.Add(new Entry { Object = instance, Pooled = pooled, SpawnId = pooled != null ? pooled.SpawnId : 0 });
        }

        public void DespawnAll()
        {
            foreach (Entry entry in entries)
                if (entry.IsAlive) Pool.Despawn(entry.Object);
            entries.Clear();
        }
    }
}
