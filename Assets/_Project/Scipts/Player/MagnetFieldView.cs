using UnityEngine;

namespace CoinGame.Player
{
    public sealed class MagnetFieldView : MonoBehaviour
    {
        [SerializeField] private CoinMagnet _magnet;
        [SerializeField] private Transform _fieldVisual;

        private void OnEnable()
        {
            _magnet.RadiusChanged += UpdateRadius;
            UpdateRadius(_magnet.Radius);
        }

        private void OnDisable()
        {
            _magnet.RadiusChanged -= UpdateRadius;
        }

        private void UpdateRadius(float radius)
        {
            _fieldVisual.localScale = Vector3.one * (radius * 2f);
        }
    }
}