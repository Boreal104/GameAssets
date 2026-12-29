using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Mana, stamina, boost, shield time or radiation: a value that fills or drains over time.
    /// Connect OnChanged to a StatBar.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Meter")]
    public class Meter : MonoBehaviour
    {
        [Min(0.01f)] public float Max = 100f;
        [Min(0f)] public float StartValue = 100f;
        [Tooltip("Change per second. Negative values drain it.")]
        public float ChangePerSecond = 5f;
        [Tooltip("Wait this long after spending before it refills.")]
        [Min(0f)] public float RefillDelay = 0.5f;

        [Tooltip("Sends the value from 0 to 1.")]
        public Health.FloatEvent OnChanged = new Health.FloatEvent();
        public UnityEngine.Events.UnityEvent OnEmpty = new UnityEngine.Events.UnityEvent();

        public float Current { get; private set; }
        public float Normalized => Current / Max;

        float refillAt;

        void OnEnable()
        {
            Current = Mathf.Clamp(StartValue, 0f, Max);
            OnChanged.Invoke(Normalized);
        }

        void Update()
        {
            if (ChangePerSecond > 0f && Time.time < refillAt) return;
            if (ChangePerSecond != 0f) Add(ChangePerSecond * Time.deltaTime);
        }

        public void Add(float amount)
        {
            float before = Current;
            Current = Mathf.Clamp(Current + amount, 0f, Max);
            if (Mathf.Approximately(before, Current)) return;
            OnChanged.Invoke(Normalized);
            if (Current <= 0f) OnEmpty.Invoke();
        }

        /// <summary>Takes the amount only when there is enough.</summary>
        public bool TrySpend(float amount)
        {
            if (Current < amount) return false;
            if (amount <= 0f) return true;
            refillAt = Time.time + RefillDelay;
            Add(-amount);
            return true;
        }
    }
}
