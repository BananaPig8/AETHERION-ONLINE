using UnityEngine;

namespace Aetherion.Characters
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public enum MotionState { Idle, Walking, Sprinting, Airborne }
        [SerializeField, Min(0.1f)] private float walkSpeed = 4f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 7f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.4f;
        [SerializeField, Min(0.1f)] private float gravity = 22f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 720f;
        private CharacterController controller;
        private float verticalSpeed;
        public MotionState State { get; private set; }

        private void Awake() => controller = GetComponent<CharacterController>();

        public void Step(Vector2 input, bool sprint, bool jump, float cameraYaw, float dt)
        {
            if (dt <= 0f || controller == null || !controller.enabled) return;
            Vector2 move = Vector2.ClampMagnitude(input, 1f);
            Vector3 direction = Quaternion.Euler(0f, cameraYaw, 0f) * new Vector3(move.x, 0f, move.y);
            bool moving = direction.sqrMagnitude > 0.0001f;
            if (moving)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * dt);
            if (controller.isGrounded)
            {
                if (verticalSpeed < 0f) verticalSpeed = -2f;
                if (jump) verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
            }
            verticalSpeed -= gravity * dt;
            float speed = sprint ? sprintSpeed : walkSpeed;
            CollisionFlags flags = controller.Move((direction * speed + Vector3.up * verticalSpeed) * dt);
            if ((flags & CollisionFlags.Above) != 0 && verticalSpeed > 0f) verticalSpeed = 0f;
            State = !controller.isGrounded ? MotionState.Airborne :
                !moving ? MotionState.Idle : sprint ? MotionState.Sprinting : MotionState.Walking;
        }
    }
}
