using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>Time limit, move limit, or both. Whichever ends first fires its event.</summary>
    [AddComponentMenu("Boreal/Progression/Countdown Timer")]
    public class CountdownTimer : MonoBehaviour
    {
        [Tooltip("0 means no time limit.")]
        [Min(0f)] public float Seconds = 60f;
        [Tooltip("0 means no move limit. Call UseMove for every move.")]
        [Min(0)] public int Moves;
        public bool RunOnEnable = true;
        [Tooltip("Keep counting while the game is paused.")]
        public bool Unscaled;

        public TMPro.TMP_Text TimeText;
        public TMPro.TMP_Text MovesText;

        public UnityEvent OnTimeUp = new UnityEvent();
        public UnityEvent OnOutOfMoves = new UnityEvent();

        public float TimeLeft { get; private set; }
        public int MovesLeft { get; private set; }
        public bool Running { get; private set; }

        int shownSeconds;

        void OnEnable()
        {
            if (RunOnEnable) Restart();
        }

        public void Restart()
        {
            TimeLeft = Seconds;
            MovesLeft = Moves;
            Running = true;
            shownSeconds = -1;
            Show();
        }

        public void Stop() => Running = false;

        public void AddTime(float seconds) => TimeLeft = Mathf.Max(0f, TimeLeft + seconds);

        void Update()
        {
            if (!Running || Seconds <= 0f) return;
            TimeLeft = Mathf.Max(0f, TimeLeft - (Unscaled ? Time.unscaledDeltaTime : Time.deltaTime));
            Show();
            if (TimeLeft > 0f) return;
            Running = false;
            OnTimeUp.Invoke();
        }

        public void UseMove()
        {
            if (!Running || Moves <= 0) return;
            MovesLeft--;
            Show();
            if (MovesLeft > 0) return;
            Running = false;
            OnOutOfMoves.Invoke();
        }

        void Show()
        {
            if (MovesText != null && Moves > 0) MovesText.text = MovesLeft.ToString();
            int seconds = Mathf.CeilToInt(TimeLeft); // 0:00 only appears when time is really up
            if (TimeText == null || seconds == shownSeconds) return;
            shownSeconds = seconds;
            TimeText.text = BorealExtensions.FormatTime(seconds);
        }
    }
}
