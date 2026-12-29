using UnityEngine;

namespace Boreal
{
    /// <summary>Added automatically by Pool. You never need to add this yourself.</summary>
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    public class PooledObject : MonoBehaviour
    {
        public GameObject Prefab { get; internal set; }
        public bool IsSpawned { get; internal set; }

        /// <summary>Goes up on every spawn, so a reused object can be told apart from its earlier life.</summary>
        public int SpawnId { get; internal set; }
    }
}
