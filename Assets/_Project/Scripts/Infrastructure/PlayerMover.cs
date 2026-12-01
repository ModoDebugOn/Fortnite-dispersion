using UnityEngine;

namespace Spread.Infrastructure
{
    /// <summary>Walking and jumping. Walls and trees stop the player.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] private float speed = 6f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = 20f;
        [SerializeField] private Vector2 limitsX = new Vector2(-80f, 80f);
        [SerializeField] private Vector2 limitsZ = new Vector2(-30f, 110f);

        private CharacterController _body;
        private Vector3 _start;
        private float _verticalSpeed;

        public bool Airborne => !_body.isGrounded;

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _start = transform.position;
        }

        public void ResetPosition()
        {
            // The controller has to be off to teleport.
            _body.enabled = false;
            transform.position = _start;
            _body.enabled = true;
            _verticalSpeed = 0f;
        }

        /// <param name="move">x to the right, y forward, relative to where we look.</param>
        public void Move(Vector2 move, bool jump, float yaw, float deltaTime)
        {
            Vector3 velocity = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * speed;

            if (_body.isGrounded)
                _verticalSpeed = jump ? Mathf.Sqrt(2f * gravity * jumpHeight) : -2f;
            _verticalSpeed -= gravity * deltaTime;
            velocity.y = _verticalSpeed;

            _body.Move(velocity * deltaTime);

            Vector3 position = transform.position;
            float x = Mathf.Clamp(position.x, limitsX.x, limitsX.y);
            float z = Mathf.Clamp(position.z, limitsZ.x, limitsZ.y);
            if (x != position.x || z != position.z) _body.Move(new Vector3(x - position.x, 0f, z - position.z));
        }
    }
}
