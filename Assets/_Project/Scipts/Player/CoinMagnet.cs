using CoinGame.Coins;
using CoinGame.Economy;
using CoinGame.Upgrades;
using UnityEngine;
using System;

namespace CoinGame.Player
{
    public sealed class CoinMagnet : MonoBehaviour
    {
        [SerializeField] private LayerMask _coinLayer;
        [SerializeField] private float _radiusPerLevel = 2f;
        [SerializeField] private float _attractionSpeed = 8f;

        private Inventory _inventory;
        private float _radius;
        private Vector3 Center => transform.TransformPoint(Vector3.up);

        public float Radius => _radius;

        public event Action<float> RadiusChanged;


        private void Start()
        {
            _inventory = Inventory.Instance;
            _inventory.UpgradeChanged += OnUpgradeChanged;

            RefreshRadius();
        }

        private void OnDestroy()
        {
            _inventory.UpgradeChanged -= OnUpgradeChanged;
        }

        private void FixedUpdate()
        {
            if (_radius <= 0f)
            {
                return;
            }

            Collider[] colliders = Physics.OverlapSphere(Center, _radius, _coinLayer, QueryTriggerInteraction.Collide);

            foreach (Collider other in colliders)
            {
                if (other.TryGetComponent(out Coin coin))
                {
                    coin.Attract(Center, _attractionSpeed);
                }
            }
        }

        private void OnUpgradeChanged(UpgradeType type)
        {
            RefreshRadius();
        }

        private void RefreshRadius()
        {
            _radius = _inventory.GetLevel(UpgradeType.MagnetRadius) * _radiusPerLevel;

            RadiusChanged?.Invoke(_radius);
        }

        private void OnDrawGizmosSelected()
        {
            float radius = Application.isPlaying ? _radius : _radiusPerLevel;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(Center, radius);
        }
    }
}