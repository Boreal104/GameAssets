using TMPro;
using UnityEngine;

namespace Boreal
{
    /// <summary>Shows a Wallet currency and counts up smoothly.</summary>
    [AddComponentMenu("Boreal/UI/Currency Label")]
    [RequireComponent(typeof(TMP_Text))]
    public class CurrencyLabel : MonoBehaviour
    {
        public string Currency = "Coins";
        [Tooltip("{0} is the amount.")]
        public string Format = "{0}";
        [Tooltip("Show 1.5K instead of 1500.")]
        public bool ShortNumbers = true;
        [Min(0f)] public float CountTime = 0.4f;

        TMP_Text label;
        int shown;

        void Awake() => label = GetComponent<TMP_Text>();

        void OnEnable()
        {
            Wallet.Changed += HandleChange;
            Show(Wallet.Get(Currency));
        }

        void OnDisable() => Wallet.Changed -= HandleChange;

        void HandleChange(string currency, int amount)
        {
            if (currency != Currency) return;
            int from = shown;
            StopAllCoroutines();
            StartCoroutine(Ease.Run(CountTime, EaseType.OutQuad,
                t => Show((int)System.Math.Round(from + ((double)amount - from) * t))));
        }

        void Show(int amount)
        {
            shown = amount;
            label.text = string.Format(Format, ShortNumbers ? BorealExtensions.FormatShort(amount) : amount.ToString());
        }
    }
}
