using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Boreal
{
    /// <summary>Small helpers that were rewritten in many projects.</summary>
    public static class BorealExtensions
    {
        /// <summary>Fisher-Yates shuffle, in place.</summary>
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static T RandomItem<T>(this IList<T> list) =>
            list == null || list.Count == 0 ? default : list[Random.Range(0, list.Count)];

        public static bool Contains(this LayerMask mask, int layer) => (mask.value & (1 << layer)) != 0;

        public static void SetLayerRecursively(this GameObject root, int layer)
        {
            root.layer = layer;
            foreach (Transform child in root.transform) child.gameObject.SetLayerRecursively(layer);
        }

        /// <summary>World bounds of all renderers on the object and its children.</summary>
        public static Bounds GetRendererBounds(this GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.zero);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        public static Vector3 RandomPoint(this Bounds bounds) => new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z));

        /// <summary>Converts 0..360 to -180..180, which is what you need before clamping an angle.</summary>
        public static float WrapAngle(float angle)
        {
            angle %= 360f;
            if (angle > 180f) return angle - 360f;
            if (angle < -180f) return angle + 360f;
            return angle;
        }

        /// <summary>Lerp factor that gives the same smoothing at any frame rate.</summary>
        public static float Damp(float speed, float deltaTime) => 1f - Mathf.Exp(-speed * deltaTime);

        /// <summary>75 gives 01:15, and 3675 gives 01:01:15.</summary>
        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int h = total / 3600, m = total % 3600 / 60, s = total % 60;
            return h > 0 ? $"{h:00}:{m:00}:{s:00}" : $"{m:00}:{s:00}";
        }

        /// <summary>950 gives 950, 1500 gives 1.5K, and 2000000 gives 2M.</summary>
        public static string FormatShort(long value)
        {
            string[] suffixes = { "", "K", "M", "B", "T" };
            double number = value;
            int i = 0;
            while (System.Math.Abs(number) >= 1000d && i < suffixes.Length - 1)
            {
                number /= 1000d;
                i++;
            }
            number = System.Math.Truncate(number * 10d) / 10d;
            return number.ToString("0.#", CultureInfo.InvariantCulture) + suffixes[i];
        }
    }
}
