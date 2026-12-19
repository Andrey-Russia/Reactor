using UnityEngine;

namespace CoinGame.Coins
{
    public sealed class Coin : MonoBehaviour
    {
        private Rigidbody _rigidbody;
        private bool _isCollected;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        public void Attract(Vector3 target, float speed)
        {
            Vector3 nextPosition = Vector3.MoveTowards(_rigidbody.position, target, speed * Time.fixedDeltaTime);

            _rigidbody.MovePosition(nextPosition);
        }

        public bool TryCollect()
        {
            if (_isCollected)
            {
                return false;
            }

            _isCollected = true;
            Destroy(gameObject);

            return true;
        }
    }
}