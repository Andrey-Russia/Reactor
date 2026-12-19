using CoinGame.Economy;
using CoinGame.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CoinGame.UI
{
    public sealed class UpgradeShopItemView : MonoBehaviour
    {
        [SerializeField] private UpgradeDefinition _upgrade;
        [SerializeField] private ShopService _shop;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Button _buyButton;

        private WalletManager _wallet;
        private Inventory _inventory;

        private void Start()
        {
            _wallet = WalletManager.Instance;
            _inventory = Inventory.Instance;

            _wallet.BalanceChanged += OnBalanceChanged;
            _inventory.UpgradeChanged += OnUpgradeChanged;

            Refresh();
        }

        private void OnDestroy()
        {
            _wallet.BalanceChanged -= OnBalanceChanged;
            _inventory.UpgradeChanged -= OnUpgradeChanged;
        }

        public void Buy()
        {
            _shop.TryBuy(_upgrade);
        }

        private void OnBalanceChanged(int balance)
        {
            Refresh();
        }

        private void OnUpgradeChanged(UpgradeType type)
        {
            Refresh();
        }

        private void Refresh()
        {
            int level = _inventory.GetLevel(_upgrade.Type);
            int price = _shop.GetPrice(_upgrade);
            bool isMaxLevel = level >= _upgrade.MaxLevel;

            string priceText = isMaxLevel ? "MAX" : $"{price} coins";

            _label.text = $"{_upgrade.DisplayName} | Lv {level} | {priceText}";

            _buyButton.interactable = !isMaxLevel && _wallet.Balance >= price;
        }
    }
}