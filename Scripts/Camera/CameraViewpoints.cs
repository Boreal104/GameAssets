using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Moves the camera between fixed views, like a 3D main menu that zooms in on a table or a shelf.
    /// Create empty objects as views, then call GoTo(index) and GoBack() from buttons.
    /// </summary>
    [AddComponentMenu("Boreal/Camera/Camera Viewpoints")]
    public class CameraViewpoints : MonoBehaviour
    {
        [Tooltip("Empty objects placed and rotated the way the camera should look.")]
        public Transform[] Views;
        [Min(0.01f)] public float Duration = 1f;
        public EaseType EaseType = EaseType.InOutQuad;

        public UnityEvent OnArrived = new UnityEvent();

        public bool IsMoving { get; private set; }

        Vector3 homePosition;
        Quaternion homeRotation;

        void Awake()
        {
            homePosition = transform.position;
            homeRotation = transform.rotation;
        }

        void OnDisable() => IsMoving = false;

        public void GoTo(int index)
        {
            if (index < 0 || index >= Views.Length || Views[index] == null)
            {
                Debug.LogWarning($"CameraViewpoints: there is no view {index}.", this);
                return;
            }
            MoveTo(Views[index].position, Views[index].rotation);
        }

        /// <summary>Return to where the camera was when the scene started.</summary>
        public void GoBack() => MoveTo(homePosition, homeRotation);

        public void MoveTo(Vector3 position, Quaternion rotation)
        {
            if (!IsMoving) StartCoroutine(Move(position, rotation));
        }

        IEnumerator Move(Vector3 position, Quaternion rotation)
        {
            IsMoving = true;
            Vector3 startPosition = transform.position;
            Quaternion startRotation = transform.rotation;
            yield return Ease.Run(Duration, EaseType, t =>
            {
                transform.position = Vector3.LerpUnclamped(startPosition, position, t);
                transform.rotation = Quaternion.SlerpUnclamped(startRotation, rotation, t);
            });
            IsMoving = false;
            OnArrived.Invoke();
        }
    }
}
