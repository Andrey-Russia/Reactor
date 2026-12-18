using System;
using CoinGame.Core;
using UnityEngine;

namespace CoinGame.Economy
{
    public sealed class WalletManager : Singleton<WalletManager>
    {
        [SerializeField] private int _balance;

        public int Balance => _balance;

        public event Action<int> BalanceChanged;

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _balance += amount;
            BalanceChanged?.Invoke(_balance);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || amount > _balance)
            {
                return false;
            }

            _balance -= amount;
            BalanceChanged?.Invoke(_balance);

            return true;
        }
    }
}