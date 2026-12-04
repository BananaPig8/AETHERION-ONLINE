using UnityEngine;
using UnityEngine.InputSystem;
using Aetherion.CameraSystem;

namespace Aetherion.Characters
{
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class LocalPlayerInput : MonoBehaviour
    {
        public OrbitCamera View;
        private PlayerMotor motor;
        private void Awake() => motor = GetComponent<PlayerMotor>();
        private void Update()
        {
            Keyboard k = Keyboard.current;
            if (k == null || View == null) return;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                motor.Step(Vector2.zero, false, false, View.Yaw, Time.deltaTime);
                return;
            }
            Vector2 move = new Vector2((k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f),
                (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f));
            motor.Step(move, k.leftShiftKey.isPressed, k.spaceKey.wasPressedThisFrame, View.Yaw, Time.deltaTime);
        }
    }
}
