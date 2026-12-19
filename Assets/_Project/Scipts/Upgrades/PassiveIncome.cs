using CoinGame.Economy;
using UnityEngine;

namespace CoinGame.Upgrades
{
    public sealed class PassiveIncome : MonoBehaviour
    {
        [SerializeField] private float _interval = 5f;

        private WalletManager _wallet;
        private Inventory _inventory;
        private float _timer;

        private void Start()
        {
            _wallet = WalletManager.Instance;
            _inventory = Inventory.Instance;
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _interval)
            {
                _timer = 0f;

                _wallet.Add(_inventory.GetLevel(UpgradeType.PassiveIncome));
            }
        }
    }
}