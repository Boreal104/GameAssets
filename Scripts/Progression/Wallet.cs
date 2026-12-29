using System;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Saved currencies: Wallet.Add("Coins", 5). Wallet.TrySpend("Gems", 10).
    /// Stored in PlayerPrefs, so players can edit it. Do not use it for real-money items without a server.
    /// </summary>
    public static class Wallet
    {
        const string Prefix = "Wallet.";

        /// <summary>Currency name and new amount.</summary>
        public static event Action<string, int> Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => Changed = null;

        public static int Get(string currency) => PlayerPrefs.GetInt(Prefix + currency, 0);

        public static void Add(string currency, int amount)
        {
            if (amount > 0) Set(currency, (int)Math.Min(int.MaxValue, (long)Get(currency) + amount));
        }

        /// <summary>Takes the amount only when there is enough.</summary>
        public static bool TrySpend(string currency, int amount)
        {
            int current = Get(currency);
            if (amount < 0 || current < amount) return false;
            Set(currency, current - amount);
            return true;
        }

        public static void Set(string currency, int amount)
        {
            amount = Math.Max(0, amount);
            PlayerPrefs.SetInt(Prefix + currency, amount);
            Changed?.Invoke(currency, amount);
        }
    }
}
