using System;
using CoinGame.Core;
using CoinGame.Saving;
using UnityEngine;

namespace CoinGame.Economy
{
    public sealed class WalletManager : Singleton<WalletManager>
    {
        [SerializeField] private int _balance;

        public int Balance => _balance;

        public event Action<int> BalanceChanged;

        protected override void Awake()
        {
            base.Awake();

            if (Instance != this)
            {
                return;
            }

            _balance = SaveService.LoadBalance(_balance);
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _balance += amount;

            SaveService.SaveBalance(_balance);
            BalanceChanged?.Invoke(_balance);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || amount > _balance)
            {
                return false;
            }

            _balance -= amount;

            SaveService.SaveBalance(_balance);
            BalanceChanged?.Invoke(_balance);

            return true;
        }
    }
}