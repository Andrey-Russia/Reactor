using CoinGame.Coins;
using CoinGame.Economy;
using UnityEngine;
using CoinGame.Upgrades;

namespace CoinGame.Player
{
    public sealed class CoinCollector : MonoBehaviour
    {
        private WalletManager _wallet;
        private Inventory _inventory;

        private void Start()
        {
            _wallet = WalletManager.Instance;
            _inventory = Inventory.Instance;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Coin coin))
            {
                Collect(coin);
            }
        }

        public void Collect(Coin coin)
        {
            if (coin.TryCollect())
            {
                int reward = 1 + _inventory.GetLevel(UpgradeType.CoinValue);
                _wallet.Add(reward);
            }
        }
    }
}