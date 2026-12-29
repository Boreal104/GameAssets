using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Fighting game combos such as "D DR R P". Directions come from GameInput.Move.
    /// Call Press("P") or Press("K") from attack buttons.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Combo Input")]
    public class ComboInput : MonoBehaviour
    {
        [Serializable]
        public class Combo
        {
            public string Name = "Hadoken";
            [Tooltip("Moves separated by spaces. Directions: U D L R UL UR DL DR. The rest are your own button names.")]
            public string Sequence = "D DR R P";
            [Tooltip("Also accept the sequence with left and right swapped.")]
            public bool Mirrored = true;
            [Tooltip("Energy taken from the Meter, when one is assigned.")]
            [Min(0f)] public float Cost;
            public UnityEvent OnPerformed = new UnityEvent();
        }

        [Serializable] public class MoveEvent : UnityEvent<string> { }

        public List<Combo> Combos = new List<Combo>();
        [Tooltip("The sequence is forgotten after this long without a new move.")]
        [Min(0.05f)] public float TimeWindow = 0.8f;
        [Min(1)] public int MaxHistory = 8;
        [Range(0.1f, 1f)] public float StickThreshold = 0.5f;
        [Tooltip("Optional mana or energy.")]
        public Meter Meter;

        [Tooltip("Sends a button press that did not finish a combo. Use it for normal attacks.")]
        public MoveEvent OnSingleMove = new MoveEvent();

        readonly List<string> history = new List<string>();
        float lastMoveTime;
        string lastDirection = "";

        void Update()
        {
            string direction = ToDirection(GameInput.Move, StickThreshold);
            if (direction == lastDirection) return;
            lastDirection = direction;
            if (direction != "") Remember(direction);
        }

        public void Press(string button)
        {
            Remember(button);
            Combo best = null;
            foreach (Combo combo in Combos)
                if (Matches(history, combo.Sequence, combo.Mirrored) && (best == null || combo.Sequence.Length > best.Sequence.Length))
                    best = combo;

            if (best != null && (Meter == null || Meter.TrySpend(best.Cost)))
            {
                history.Clear();
                best.OnPerformed.Invoke();
                return;
            }
            OnSingleMove.Invoke(button);
        }

        void Remember(string move)
        {
            if (Time.time - lastMoveTime > TimeWindow) history.Clear();
            lastMoveTime = Time.time;
            history.Add(move);
            if (history.Count > MaxHistory) history.RemoveAt(0);
        }

        /// <summary>True when the history ends with the sequence.</summary>
        public static bool Matches(IList<string> history, string sequence, bool mirrored)
        {
            string[] moves = sequence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (moves.Length == 0 || moves.Length > history.Count) return false;
            return EndsWith(history, moves, false) || (mirrored && EndsWith(history, moves, true));
        }

        static bool EndsWith(IList<string> history, string[] moves, bool mirror)
        {
            int start = history.Count - moves.Length;
            for (int i = 0; i < moves.Length; i++)
                if (history[start + i] != (mirror ? Mirror(moves[i]) : moves[i])) return false;
            return true;
        }

        static string Mirror(string move)
        {
            switch (move)
            {
                case "L": return "R";
                case "R": return "L";
                case "UL": return "UR";
                case "UR": return "UL";
                case "DL": return "DR";
                case "DR": return "DL";
                default: return move;
            }
        }

        public static string ToDirection(Vector2 stick, float threshold)
        {
            string vertical = stick.y > threshold ? "U" : stick.y < -threshold ? "D" : "";
            string horizontal = stick.x > threshold ? "R" : stick.x < -threshold ? "L" : "";
            return vertical + horizontal;
        }
    }
}
