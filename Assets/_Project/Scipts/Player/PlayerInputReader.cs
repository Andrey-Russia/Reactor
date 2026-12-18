using UnityEngine;
using UnityEngine.InputSystem;

namespace CoinGame.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;

        public Vector2 MoveInput => _moveAction.action.ReadValue<Vector2>();

        public bool JumpPressedThisFrame => _jumpAction.action.WasPressedThisFrame();

        private void OnEnable()
        {
            _moveAction.action.Enable();
            _jumpAction.action.Enable();
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();
            _jumpAction.action.Disable();
        }
    }
}