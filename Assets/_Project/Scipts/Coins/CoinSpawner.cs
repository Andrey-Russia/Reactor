using UnityEngine;
using CoinGame.Economy;
using CoinGame.Upgrades;

namespace CoinGame.Coins
{
    public sealed class CoinSpawner : MonoBehaviour
    {
        [SerializeField] private CoinFactory _factory;
        [SerializeField] private Transform[] _spawnPoints;
        [SerializeField] private float _spawnInterval = 2f;

        private Coin[] _spawnedCoins;
        private float _timer;

        private Inventory _inventory;

        private void Start()
        {
            _spawnedCoins = new Coin[_spawnPoints.Length];
            _inventory = Inventory.Instance;
            SpawnCoin();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float interval = _spawnInterval / (1f + _inventory.GetLevel(UpgradeType.SpawnRate));

            if (_timer >= interval)
            {
                _timer = 0f;
                SpawnCoin();
            }
        }

        private void SpawnCoin()
        {
            int startIndex = Random.Range(0, _spawnPoints.Length);

            for (int offset = 0; offset < _spawnPoints.Length; offset++)
            {
                int index = (startIndex + offset) % _spawnPoints.Length;

                if (_spawnedCoins[index] != null)
                {
                    continue;
                }

                _spawnedCoins[index] =
                    _factory.Create(_spawnPoints[index].position);

                return;
            }
        }
    }
}