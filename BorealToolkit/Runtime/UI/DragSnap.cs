using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Puzzle piece for UI: drag it, snap it to a grid, rotate it and mirror it.
    /// The board's lower left corner is the start of the grid. Connect OnMoved to CountdownTimer.UseMove for a move limit.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Drag Snap")]
    public class DragSnap : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Tooltip("The area with the grid.")]
        public RectTransform Board;
        [Tooltip("Size of one cell in canvas units.")]
        [Min(1f)] public float CellSize = 100f;
        [Tooltip("Go back to the last place when dropped outside the board.")]
        public bool ReturnWhenOutside = true;

        public UnityEvent OnMoved = new UnityEvent();

        /// <summary>The last piece that was touched. Buttons can use RotateSelected and MirrorSelected.</summary>
        public static DragSnap Selected { get; private set; }

        RectTransform rect;
        Vector3 startPosition, grabOffset;

        void Awake() => rect = (RectTransform)transform;

        void OnDestroy()
        {
            if (Selected == this) Selected = null;
        }

        public void OnBeginDrag(PointerEventData data)
        {
            Selected = this;
            startPosition = rect.position;
            rect.SetAsLastSibling();
            grabOffset = ToWorld(data, out Vector3 world) ? rect.position - world : Vector3.zero;
        }

        public void OnDrag(PointerEventData data)
        {
            if (ToWorld(data, out Vector3 world)) rect.position = world + grabOffset;
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (IsOnBoard()) Snap();
            else if (ReturnWhenOutside) rect.position = startPosition;
            if ((rect.position - startPosition).sqrMagnitude > 0.0001f) OnMoved.Invoke();
        }

        public void Rotate()
        {
            rect.Rotate(0f, 0f, -90f, Space.Self);
            if (IsOnBoard()) Snap();
        }

        public void Mirror()
        {
            Vector3 scale = rect.localScale;
            rect.localScale = new Vector3(-scale.x, scale.y, scale.z);
        }

        public void RotateSelected()
        {
            if (Selected != null) Selected.Rotate();
        }

        public void MirrorSelected()
        {
            if (Selected != null) Selected.Mirror();
        }

        bool ToWorld(PointerEventData data, out Vector3 world) =>
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)rect.parent, data.position, data.pressEventCamera, out world);

        bool IsOnBoard() => Board != null && Board.rect.Contains(BoundsOnBoard().center);

        Bounds BoundsOnBoard()
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            var bounds = new Bounds(Board.InverseTransformPoint(corners[0]), Vector3.zero);
            for (int i = 1; i < 4; i++) bounds.Encapsulate(Board.InverseTransformPoint(corners[i]));
            return bounds;
        }

        /// <summary>Lines up the piece's lower left corner with the nearest cell, at any rotation.</summary>
        void Snap()
        {
            Vector2 corner = BoundsOnBoard().min;
            Vector2 origin = Board.rect.min;
            var target = new Vector2(SnapValue(corner.x, origin.x, CellSize), SnapValue(corner.y, origin.y, CellSize));
            rect.position += Board.TransformVector(target - corner);
        }

        public static float SnapValue(float value, float origin, float cell) =>
            origin + Mathf.Round((value - origin) / cell) * cell;
    }
}
