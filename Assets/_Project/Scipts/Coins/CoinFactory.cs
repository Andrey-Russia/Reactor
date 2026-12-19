using UnityEngine;

namespace CoinGame.Coins
{
    public sealed class CoinFactory : MonoBehaviour
    {
        [SerializeField] private Coin _coinPrefab;

        public Coin Create(Vector3 position)
        {
            return Instantiate(_coinPrefab, position,Quaternion.identity);
        }
    }
}