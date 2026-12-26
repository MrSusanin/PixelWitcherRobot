using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelWitcher.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 3f;
        public float runSpeed = 6f;
        public float jumpHeight = 1.2f;
        public float gravity = -9.81f;
        public Transform cameraTransform;

        private CharacterController _cc;
        private Vector3 _velocity;
        private bool _isGrounded;

        private void Awake() => _cc = GetComponent<CharacterController>();

        public void Move(Vector2 input, bool run)
        {
            Vector3 forward = cameraTransform ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform ? cameraTransform.right : transform.right;
            forward.y = 0; right.y = 0;
            forward.Normalize(); right.Normalize();

            Vector3 move = forward * input.y + right * input.x;
            float speed = run ? runSpeed : walkSpeed;
            _cc.Move(move * speed * Time.deltaTime);

            _isGrounded = _cc.isGrounded;
            if (_isGrounded && _velocity.y < 0) _velocity.y = -2f;

            if (input != Vector2.zero)
                transform.forward = Vector3.Slerp(transform.forward, move, 0.15f);
        }

        public void Jump()
        {
            if (_isGrounded)
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void Update()
        {
            _velocity.y += gravity * Time.deltaTime;
            _cc.Move(_velocity * Time.deltaTime);
        }
    }
}