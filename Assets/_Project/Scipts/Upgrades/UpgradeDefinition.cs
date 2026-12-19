using UnityEngine;

namespace CoinGame.Upgrades
{
    [CreateAssetMenu(fileName = "Upgrade", menuName = "Coin Game/Upgrade")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        [SerializeField] private UpgradeType _type;
        [SerializeField] private string _displayName;
        [SerializeField] private int _basePrice = 5;
        [SerializeField] private int _maxLevel = 5;

        public UpgradeType Type => _type;
        public string DisplayName => _displayName;
        public int BasePrice => _basePrice;
        public int MaxLevel => _maxLevel;
    }
}