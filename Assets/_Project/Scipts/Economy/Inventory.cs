using System;
using System.Collections.Generic;
using CoinGame.Core;
using CoinGame.Saving;
using CoinGame.Upgrades;

namespace CoinGame.Economy
{
    public sealed class Inventory : Singleton<Inventory>
    {
        private readonly Dictionary<UpgradeType, int> _levels = new();

        public event Action<UpgradeType> UpgradeChanged;

        protected override void Awake()
        {
            base.Awake();

            if (Instance != this)
            {
                return;
            }

            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                _levels[type] = SaveService.LoadUpgradeLevel(type);
            }
        }

        public int GetLevel(UpgradeType type)
        {
            return _levels[type];
        }

        public void Upgrade(UpgradeType type)
        {
            _levels[type]++;

            SaveService.SaveUpgradeLevel(type, _levels[type]);
            UpgradeChanged?.Invoke(type);
        }
    }
}