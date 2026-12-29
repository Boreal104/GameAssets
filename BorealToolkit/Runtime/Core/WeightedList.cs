using System;
using System.Collections.Generic;

namespace Boreal
{
    /// <summary>
    /// Random pick with chances, editable in the Inspector. A weight of 4 is picked
    /// twice as often as a weight of 2. A weight of 0 is never picked,
    /// unless every weight is 0. Then all items have the same chance.
    /// </summary>
    [Serializable]
    public class WeightedList<T>
    {
        [Serializable]
        public class Entry
        {
            public T Item;
            public float Weight = 1f;
        }

        public List<Entry> Entries = new List<Entry>();

        public int Count => Entries.Count;

        public void Add(T item, float weight = 1f) => Entries.Add(new Entry { Item = item, Weight = weight });

        public T Pick() => Pick(UnityEngine.Random.value);

        /// <summary>roll goes from 0 to 1. Pass your own value for seeded or repeatable results.</summary>
        public T Pick(float roll)
        {
            float total = 0f;
            foreach (Entry entry in Entries) total += Math.Max(0f, entry.Weight);
            // Unity fills the first item added in the Inspector with zeros, so 0 everywhere must still work.
            if (total <= 0f) return Entries.Count == 0 ? default : Entries[Math.Min(Entries.Count - 1, (int)(roll * Entries.Count))].Item;

            float target = roll * total;
            T last = default;
            foreach (Entry entry in Entries)
            {
                if (entry.Weight <= 0f) continue;
                last = entry.Item;
                target -= entry.Weight;
                if (target < 0f) return entry.Item;
            }
            return last;
        }
    }
}
