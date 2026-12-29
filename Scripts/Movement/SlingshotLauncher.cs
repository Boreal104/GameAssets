using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Drag anywhere, release, and the object is launched. Used for knife flipping, golf and slingshot games.
    /// Works with Rigidbody or Rigidbody2D. Movement stays on the XY plane.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Slingshot Launcher")]
    public class SlingshotLauncher : MonoBehaviour
    {
        [Tooltip("On: the object flies along the drag, like a flick. Off: it flies the opposite way, like a slingshot.")]
        public bool LaunchTowardsDrag = true;
        [Tooltip("Speed for each world unit dragged.")]
        [Min(0f)] public float Power = 3f;
        [Min(0f)] public float MinDrag = 0.5f;
        [Min(0f)] public float MaxDrag = 5f;
        [Tooltip("Spin for each world unit dragged sideways, in degrees per second.")]
        public float Spin = 90f;
        [Tooltip("Must it be nearly still before it can be launched again?")]
        public bool OnlyWhenStill = true;
        [Min(0f)] public float StillSpeed = 0.1f;
        [Tooltip("Optional. Shows the drag line.")]
        public LineRenderer Line;

        public UnityEvent OnLaunch = new UnityEvent();

        Rigidbody body;
        Rigidbody2D body2D;
        Camera view;
        Vector3 dragStart;
        bool dragging;

        void Awake()
        {
            TryGetComponent(out body);
            TryGetComponent(out body2D);
            view = Camera.main;
            if (body == null && body2D == null)
                Debug.LogWarning("SlingshotLauncher needs a Rigidbody or a Rigidbody2D.", this);
            ShowLine(false);
        }

        void OnDisable()
        {
            dragging = false;
            ShowLine(false);
        }

        void Update()
        {
            if (view == null || Time.timeScale == 0f) return;

            if (GameInput.PointerDown && !GameInput.PointerOverUI && CanLaunch())
            {
                dragStart = PointerWorld();
                dragging = true;
                ShowLine(true);
            }
            if (!dragging) return;

            Vector3 drag = Vector3.ClampMagnitude(PointerWorld() - dragStart, MaxDrag);
            if (Line != null)
            {
                Line.SetPosition(0, dragStart);
                Line.SetPosition(1, dragStart + drag);
            }
            if (!GameInput.PointerUp) return;

            dragging = false;
            ShowLine(false);
            if (drag.magnitude >= MinDrag) Launch(LaunchTowardsDrag ? drag : -drag);
        }

        public void Launch(Vector2 direction)
        {
            Vector2 velocity = direction * Power;
            float spin = -direction.x * Spin;
            if (body != null)
            {
                body.SetVelocity(velocity);
                body.angularVelocity = new Vector3(0f, 0f, spin * Mathf.Deg2Rad);
            }
            if (body2D != null)
            {
                body2D.SetVelocity(velocity);
                body2D.angularVelocity = spin;
            }
            OnLaunch.Invoke();
        }

        bool CanLaunch()
        {
            if (!OnlyWhenStill) return true;
            float speed = body != null ? body.GetVelocity().magnitude : body2D != null ? body2D.GetVelocity().magnitude : 0f;
            return speed <= StillSpeed;
        }

        Vector3 PointerWorld()
        {
            Vector3 screen = GameInput.PointerPosition;
            screen.z = Mathf.Abs(view.transform.position.z - transform.position.z);
            Vector3 world = view.ScreenToWorldPoint(screen);
            world.z = transform.position.z;
            return world;
        }

        void ShowLine(bool visible)
        {
            if (Line == null) return;
            Line.positionCount = 2;
            Line.useWorldSpace = true;
            Line.enabled = visible;
        }
    }
}
