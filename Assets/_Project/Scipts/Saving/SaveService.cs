using CoinGame.Upgrades;
using UnityEngine;

namespace CoinGame.Saving
{
    public static class SaveService
    {
        private const string BalanceKey = "Wallet.Balance";

        public static int LoadBalance(int defaultBalance)
        {
            return PlayerPrefs.GetInt(BalanceKey, defaultBalance);
        }

        public static void SaveBalance(int balance)
        {
            PlayerPrefs.SetInt(BalanceKey, balance);
        }

        public static int LoadUpgradeLevel(UpgradeType type)
        {
            return PlayerPrefs.GetInt($"Upgrade.{type}", 0);
        }

        public static void SaveUpgradeLevel(UpgradeType type, int level)
        {
            PlayerPrefs.SetInt($"Upgrade.{type}", level);
            PlayerPrefs.Save();
        }
    }
}