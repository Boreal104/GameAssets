using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Fills a grid with random prefabs. For puzzle boards, block fields, tiles and maps.
    /// Right-click the component and choose Build to try it in the editor.
    /// </summary>
    [AddComponentMenu("Boreal/World/Grid Spawner")]
    public class GridSpawner : MonoBehaviour
    {
        public enum Plane { XY, XZ }

        public Spawner.PrefabList Prefabs = new Spawner.PrefabList();
        [Min(1)] public int Columns = 8;
        [Min(1)] public int Rows = 8;
        public Vector2 CellSize = Vector2.one;
        public Plane Layout = Plane.XZ;
        [Tooltip("Chance that a cell is filled.")]
        [Range(0f, 1f)] public float FillChance = 1f;
        [Tooltip("The same seed gives the same map. 0 is different every time.")]
        public int Seed;
        public bool BuildOnStart = true;

        readonly Dictionary<Vector2Int, GameObject> cells = new Dictionary<Vector2Int, GameObject>();

        void Start()
        {
            if (BuildOnStart) Build();
        }

        [ContextMenu("Build")]
        public void Build()
        {
            Clear();
            var random = Seed != 0 ? new System.Random(Seed) : new System.Random();
            for (int y = 0; y < Rows; y++)
                for (int x = 0; x < Columns; x++)
                {
                    if (random.NextDouble() >= FillChance) continue;
                    GameObject prefab = Prefabs.Pick((float)random.NextDouble());
                    if (prefab == null) continue;
                    var cell = new Vector2Int(x, y);
                    GameObject instance = Instantiate(prefab, transform);
                    instance.transform.localPosition = LocalPosition(cell);
                    cells[cell] = instance;
                }
        }

        [ContextMenu("Clear")]
        public void Clear()
        {
            foreach (GameObject instance in cells.Values)
            {
                if (instance == null) continue;
                if (Application.isPlaying) Destroy(instance);
                else DestroyImmediate(instance);
            }
            cells.Clear();
        }

        /// <summary>The object in a cell, or null.</summary>
        public GameObject Get(Vector2Int cell) => cells.TryGetValue(cell, out GameObject found) ? found : null;

        public Vector3 WorldPosition(Vector2Int cell) => transform.TransformPoint(LocalPosition(cell));

        /// <summary>The cell at a world position. It can be outside the grid, so check with Contains.</summary>
        public Vector2Int CellAt(Vector3 world)
        {
            Vector3 local = transform.InverseTransformPoint(world);
            float vertical = Layout == Plane.XY ? local.y : local.z;
            return new Vector2Int(
                Mathf.RoundToInt(local.x / CellSize.x + (Columns - 1) * 0.5f),
                Mathf.RoundToInt(vertical / CellSize.y + (Rows - 1) * 0.5f));
        }

        public bool Contains(Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < Columns && cell.y < Rows;

        Vector3 LocalPosition(Vector2Int cell)
        {
            float x = (cell.x - (Columns - 1) * 0.5f) * CellSize.x;
            float y = (cell.y - (Rows - 1) * 0.5f) * CellSize.y;
            return Layout == Plane.XY ? new Vector3(x, y, 0f) : new Vector3(x, 0f, y);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.cyan;
            var size = new Vector3(Columns * CellSize.x, Layout == Plane.XY ? Rows * CellSize.y : 0f,
                Layout == Plane.XZ ? Rows * CellSize.y : 0f);
            Gizmos.DrawWireCube(Vector3.zero, size);
        }
    }
}
