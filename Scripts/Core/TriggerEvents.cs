using System;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Fires events when something touches this object. Handles 2D and 3D, triggers and collisions.
    /// Use it for finish lines, portals, shops and kill zones without writing a script.
    /// </summary>
    [AddComponentMenu("Boreal/Core/Trigger Events")]
    public class TriggerEvents : MonoBehaviour
    {
        [Serializable] public class ObjectEvent : UnityEvent<GameObject> { }

        [Tooltip("Only react to this tag. Leave empty to react to everything.")]
        public string RequiredTag = "Player";
        public LayerMask Layers = ~0;
        [Tooltip("React only to the first touch.")]
        public bool OnlyOnce;

        public ObjectEvent OnEnter = new ObjectEvent();
        public ObjectEvent OnExit = new ObjectEvent();

        bool used;

        void OnEnable() => used = false;

        void OnTriggerEnter(Collider other) => Enter(other.gameObject);
        void OnTriggerExit(Collider other) => Exit(other.gameObject);
        void OnCollisionEnter(Collision other) => Enter(other.gameObject);
        void OnCollisionExit(Collision other) => Exit(other.gameObject);
        void OnTriggerEnter2D(Collider2D other) => Enter(other.gameObject);
        void OnTriggerExit2D(Collider2D other) => Exit(other.gameObject);
        void OnCollisionEnter2D(Collision2D other) => Enter(other.gameObject);
        void OnCollisionExit2D(Collision2D other) => Exit(other.gameObject);

        void Enter(GameObject other)
        {
            if (!enabled || (OnlyOnce && used) || !Matches(other)) return;
            used = true;
            OnEnter.Invoke(other);
        }

        void Exit(GameObject other)
        {
            if (enabled && Matches(other)) OnExit.Invoke(other);
        }

        bool Matches(GameObject other) =>
            Layers.Contains(other.layer) && (string.IsNullOrEmpty(RequiredTag) || other.CompareTag(RequiredTag));
    }
}
