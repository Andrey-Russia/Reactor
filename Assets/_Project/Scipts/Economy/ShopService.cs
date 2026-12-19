using CoinGame.Upgrades;
using UnityEngine;

namespace CoinGame.Economy
{
    public sealed class ShopService : MonoBehaviour
    {
        public int GetPrice(UpgradeDefinition upgrade)
        {
            int level = Inventory.Instance.GetLevel(upgrade.Type);

            return upgrade.BasePrice * (level + 1);
        }

        public bool TryBuy(UpgradeDefinition upgrade)
        {
            int level = Inventory.Instance.GetLevel(upgrade.Type);

            if (level >= upgrade.MaxLevel)
            {
                return false;
            }

            if (!WalletManager.Instance.TrySpend(GetPrice(upgrade)))
            {
                return false;
            }

            Inventory.Instance.Upgrade(upgrade.Type);

            return true;
        }
    }
}