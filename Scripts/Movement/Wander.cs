using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Animals, fish and crowds: walk to a random point near the start, wait, then repeat.
    /// Moves the transform directly, so it suits background characters rather than physics enemies.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Wander")]
    public class Wander : MonoBehaviour
    {
        public enum MovePlane { XZ, XY }

        public MovePlane Plane = MovePlane.XZ;
        [Tooltip("Size of the area around the start position.")]
        public Vector2 AreaSize = new Vector2(20f, 20f);
        public Vector2 SpeedRange = new Vector2(1.5f, 3f);
        public Vector2 WaitRange = new Vector2(1f, 4f);
        [Min(0f)] public float TurnSpeed = 5f;
        [Tooltip("Stop early when something on these layers is in the way.")]
        public LayerMask Obstacles;
        [Min(0f)] public float ObstacleDistance = 1f;

        Vector3 home;
        Vector3 goal;
        float speed;
        float waitTimer;

        void OnEnable()
        {
            home = transform.position;
            StartWaiting();
        }

        void Update()
        {
            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0f) PickGoal();
                return;
            }

            Vector3 toGoal = goal - transform.position;
            if (toGoal.sqrMagnitude < 0.01f || Blocked(toGoal.normalized))
            {
                StartWaiting();
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
            Quaternion wanted = Plane == MovePlane.XZ
                ? Quaternion.LookRotation(toGoal)
                : Quaternion.Euler(0f, toGoal.x < 0f ? 180f : 0f, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, wanted, BorealExtensions.Damp(TurnSpeed, Time.deltaTime));
        }

        void StartWaiting() => waitTimer = Mathf.Max(0.01f, Random.Range(WaitRange.x, WaitRange.y));

        void PickGoal()
        {
            float a = Random.Range(-0.5f, 0.5f) * AreaSize.x;
            float b = Random.Range(-0.5f, 0.5f) * AreaSize.y;
            goal = home + (Plane == MovePlane.XZ ? new Vector3(a, 0f, b) : new Vector3(a, b, 0f));
            speed = Random.Range(SpeedRange.x, SpeedRange.y);
        }

        bool Blocked(Vector3 direction)
        {
            if (Obstacles.value == 0) return false;
            return Plane == MovePlane.XZ
                ? Physics.Raycast(transform.position, direction, ObstacleDistance, Obstacles, QueryTriggerInteraction.Ignore)
                : Physics2D.Raycast(transform.position, direction, ObstacleDistance, Obstacles);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 size = Plane == MovePlane.XZ ? new Vector3(AreaSize.x, 0f, AreaSize.y) : (Vector3)AreaSize;
            Gizmos.DrawWireCube(Application.isPlaying ? home : transform.position, size);
        }
    }
}
