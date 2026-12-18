using UnityEngine;

namespace CoinGame.Player
{
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _jumpHeight = 1.5f;
        [SerializeField] private float _gravity = 20f;

        [SerializeField] private CharacterController _controller1;
        [SerializeField] private PlayerInputReader _inputReader1;

        private CharacterController _controller;
        private PlayerInputReader _inputReader;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = _controller1;
            _inputReader = _inputReader1;
        }

        private void Update()
        {
            bool isGrounded = _controller.isGrounded;

            if (isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            if (isGrounded && _inputReader.JumpPressedThisFrame)
            {
                _verticalVelocity = Mathf.Sqrt(2f * _gravity * _jumpHeight);
            }

            _verticalVelocity -= _gravity * Time.deltaTime;

            Vector2 input = _inputReader.MoveInput;
            Vector3 direction = new Vector3(input.x, 0f, input.y);
            direction = Vector3.ClampMagnitude(direction, 1f);

            Vector3 velocity = direction * _moveSpeed;
            velocity.y = _verticalVelocity;

            CollisionFlags collisions = _controller.Move(velocity * Time.deltaTime);

            if ((collisions & CollisionFlags.Above) != 0 && _verticalVelocity > 0f)
            {
                _verticalVelocity = 0f;
            }
        }

        private void OnDisable()
        {
            _verticalVelocity = 0f;
        }
    }
}