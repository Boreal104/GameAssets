using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// One upgrade in a shop, such as speed, size or capacity. Saves its level and pays with the Wallet.
    /// Connect a button to Buy and read Value in your game, or use On Value Changed.
    /// </summary>
    [AddComponentMenu("Boreal/Progression/Upgrade Track")]
    public class UpgradeTrack : MonoBehaviour
    {
        [Tooltip("Must be different for every upgrade.")]
        public string SaveKey = "Upgrade.Speed";
        public string Currency = "Coins";
        [Min(0)] public int MaxLevel = 10;

        [Header("Price")]
        [Min(0)] public int FirstPrice = 50;
        [Min(1f)] public float PriceGrowth = 1.5f;

        [Header("Value")]
        public float StartValue = 5f;
        public float ValuePerLevel = 0.5f;

        [Header("Optional texts")]
        public TMPro.TMP_Text PriceText;
        public TMPro.TMP_Text LevelText;
        public UnityEngine.UI.Button BuyButton;

        public Health.FloatEvent OnValueChanged = new Health.FloatEvent();

        public int Level => PlayerPrefs.GetInt(SaveKey, 0);
        public bool IsMaxed => Level >= MaxLevel;
        public int Price => PlayerExperience.CostOf(Level + 1, FirstPrice, PriceGrowth);
        public float Value => StartValue + ValuePerLevel * Level;

        void OnEnable()
        {
            Wallet.Changed += HandleWallet;
            Refresh();
            OnValueChanged.Invoke(Value);
        }

        void OnDisable() => Wallet.Changed -= HandleWallet;

        void HandleWallet(string currency, int amount)
        {
            if (currency == Currency) Refresh();
        }

        public void Buy() => TryBuy();

        public bool TryBuy()
        {
            if (IsMaxed || !Wallet.TrySpend(Currency, Price)) return false;
            PlayerPrefs.SetInt(SaveKey, Level + 1);
            PlayerPrefs.Save();
            Refresh();
            OnValueChanged.Invoke(Value);
            return true;
        }

        void Refresh()
        {
            if (PriceText != null) PriceText.text = IsMaxed ? "MAX" : BorealExtensions.FormatShort(Price);
            if (LevelText != null) LevelText.text = Level.ToString();
            if (BuyButton != null) BuyButton.interactable = !IsMaxed && Wallet.Get(Currency) >= Price;
        }
    }
}
