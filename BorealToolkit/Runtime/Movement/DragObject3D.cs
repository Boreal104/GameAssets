using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Pick up physics objects with the mouse or a finger and drag them at a fixed height.
    /// Put one of these in the scene, and put the objects on a layer selected in Draggable Layers.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Drag Object 3D")]
    public class DragObject3D : MonoBehaviour
    {
        public LayerMask DraggableLayers = ~0;
        [Min(0f)] public float FollowSpeed = 15f;
        [Min(0f)] public float MaxSpeed = 30f;
        [Tooltip("Lift the object this much while it is held.")]
        [Min(0f)] public float LiftHeight = 0.5f;

        public UnityEvent OnPickUp = new UnityEvent();
        public UnityEvent OnDrop = new UnityEvent();

        public Rigidbody Held { get; private set; }

        Camera view;
        Vector3 grabOffset;
        Vector3 goal;
        float height;
        bool hadGravity;

        void Awake() => view = Camera.main;

        void OnDisable() => Drop();

        void Update()
        {
            if (view == null) return;
            if (Held == null && GameInput.PointerDown && !GameInput.PointerOverUI) TryPickUp();
            if (Held == null) return;
            if (PointOnPlane(out Vector3 point)) goal = point + grabOffset;
            if (!GameInput.PointerHeld) Drop();
        }

        void TryPickUp()
        {
            Ray ray = view.ScreenPointToRay(GameInput.PointerPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, DraggableLayers) || hit.rigidbody == null) return;
            if (hit.rigidbody.isKinematic) return;
            Held = hit.rigidbody;
            hadGravity = Held.useGravity;
            Held.useGravity = false;
            height = Held.position.y + LiftHeight;
            goal = Held.position + Vector3.up * LiftHeight;
            grabOffset = PointOnPlane(out Vector3 point) ? goal - point : Vector3.zero;
            OnPickUp.Invoke();
        }

        public void Drop()
        {
            if (Held == null) return;
            Held.useGravity = hadGravity;
            Held = null;
            OnDrop.Invoke();
        }

        void FixedUpdate()
        {
            // Velocity instead of teleporting, so held objects still collide with others.
            if (Held != null)
                Held.SetVelocity(Vector3.ClampMagnitude((goal - Held.position) * FollowSpeed, MaxSpeed));
        }

        bool PointOnPlane(out Vector3 point)
        {
            Ray ray = view.ScreenPointToRay(GameInput.PointerPosition);
            bool found = new Plane(Vector3.up, new Vector3(0f, height, 0f)).Raycast(ray, out float distance);
            point = found ? ray.GetPoint(distance) : Vector3.zero;
            return found;
        }
    }
}
