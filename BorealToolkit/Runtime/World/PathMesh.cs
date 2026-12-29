using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Builds a road, river or track through its child objects. Add children as points and move them.
    /// The curve goes through every point. Updates in the editor.
    /// </summary>
    [AddComponentMenu("Boreal/World/Path Mesh")]
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class PathMesh : MonoBehaviour
    {
        [Min(0.01f)] public float Width = 4f;
        [Tooltip("Pieces between two points. More is smoother.")]
        [Range(1, 50)] public int Smoothness = 10;
        public bool Closed;
        [Tooltip("The texture repeats after this many meters.")]
        [Min(0.01f)] public float TextureLength = 4f;
        [Tooltip("Update a MeshCollider on this object too.")]
        public bool UpdateCollider = true;

        Mesh mesh;
        int builtFrom;

        void OnEnable() => Rebuild();

        void OnDisable()
        {
            if (mesh == null) return;
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }

        void Update()
        {
            if (Hash() != builtFrom) Rebuild();
        }

        int Hash()
        {
            unchecked
            {
                int hash = Smoothness * 31 + (Closed ? 1 : 0) + (UpdateCollider ? 2 : 0);
                hash = hash * 31 + Width.GetHashCode();
                hash = hash * 31 + TextureLength.GetHashCode();
                foreach (Transform child in transform) hash = hash * 31 + child.localPosition.GetHashCode();
                return hash;
            }
        }

        public void Rebuild()
        {
            builtFrom = Hash();
            var points = new List<Vector3>();
            foreach (Transform child in transform) points.Add(child.localPosition);

            if (mesh == null) mesh = new Mesh { name = "Path", hideFlags = HideFlags.DontSave };
            mesh.Clear();
            List<Vector3> path = Smooth(points, Smoothness, Closed);
            if (path.Count >= 2) Fill(path);
            GetComponent<MeshFilter>().sharedMesh = mesh;
            if (UpdateCollider && TryGetComponent(out MeshCollider meshCollider))
            {
                meshCollider.sharedMesh = null; // setting the same mesh again does not refresh it
                if (path.Count >= 2) meshCollider.sharedMesh = mesh;
            }
        }

        void Fill(List<Vector3> path)
        {
            int count = path.Count;
            var vertices = new Vector3[count * 2];
            var uvs = new Vector2[count * 2];
            var triangles = new int[(count - 1) * 6];
            float distance = 0f;
            for (int i = 0; i < count; i++)
            {
                Vector3 before = path[i > 0 ? i - 1 : Closed ? count - 2 : 0];
                Vector3 after = path[i < count - 1 ? i + 1 : Closed ? 1 : count - 1];
                Vector3 side = Vector3.Cross(Vector3.up, after - before).normalized * (Width * 0.5f);
                if (i > 0) distance += Vector3.Distance(path[i - 1], path[i]);
                vertices[i * 2] = path[i] - side;
                vertices[i * 2 + 1] = path[i] + side;
                uvs[i * 2] = new Vector2(0f, distance / TextureLength);
                uvs[i * 2 + 1] = new Vector2(1f, distance / TextureLength);
                if (i == count - 1) break;
                int v = i * 2, t = i * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 2;
                triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }
            if (vertices.Length > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        /// <summary>Catmull-Rom curve that touches every point. Also useful for moving things along the road.</summary>
        public static List<Vector3> Smooth(IList<Vector3> points, int steps, bool closed)
        {
            var result = new List<Vector3>();
            int count = points.Count;
            if (count < 2) return result;
            if (count < 3) closed = false;
            int segments = closed ? count : count - 1;
            for (int s = 0; s < segments; s++)
            {
                Vector3 a = At(points, s - 1, closed), b = At(points, s, closed);
                Vector3 c = At(points, s + 1, closed), d = At(points, s + 2, closed);
                for (int i = 0; i < steps; i++)
                {
                    float t = i / (float)steps;
                    result.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t)
                        + (3f * b - a - 3f * c + d) * (t * t * t)));
                }
            }
            result.Add(closed ? points[0] : points[count - 1]);
            return result;
        }

        static Vector3 At(IList<Vector3> points, int index, bool closed)
        {
            int count = points.Count;
            return points[closed ? (index + count) % count : Mathf.Clamp(index, 0, count - 1)];
        }
    }
}
