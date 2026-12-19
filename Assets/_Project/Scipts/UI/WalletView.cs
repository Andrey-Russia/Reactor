using CoinGame.Economy;
using TMPro;
using UnityEngine;

namespace CoinGame.UI
{
    public sealed class WalletView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _balanceText;

        private WalletManager _wallet;

        private void Start()
        {
            _wallet = WalletManager.Instance;

            _wallet.BalanceChanged += UpdateBalance;
            UpdateBalance(_wallet.Balance);
        }

        private void OnDestroy()
        {
            _wallet.BalanceChanged -= UpdateBalance;
        }

        private void UpdateBalance(int balance)
        {
            _balanceText.text = $"Coins: {balance}";
        }
    }
}