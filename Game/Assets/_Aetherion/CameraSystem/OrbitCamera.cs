using UnityEngine;
using UnityEngine.InputSystem;

namespace Aetherion.CameraSystem
{
    public sealed class OrbitCamera : MonoBehaviour
    {
        public Transform Target;
        [SerializeField] private float distance = 5f;
        [SerializeField] private float height = 1.5f;
        [SerializeField] private float sensitivity = 0.15f;
        [SerializeField] private LayerMask obstacleMask = ~0;
        private float pitch = 20f;
        public float Yaw { get; private set; }

        private void Start() { Yaw = transform.eulerAngles.y; Capture(true); }
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Capture(false);
            if (Mouse.current == null) return;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame) Capture(true);
                return;
            }
            Vector2 delta = Mouse.current.delta.ReadValue() * sensitivity;
            Yaw = Mathf.Repeat(Yaw + delta.x, 360f);
            pitch = Mathf.Clamp(pitch - delta.y, -25f, 70f);
        }
        private void LateUpdate()
        {
            if (Target == null) return;
            Vector3 pivot = Target.position + Vector3.up * height;
            Quaternion rotation = Quaternion.Euler(pitch, Yaw, 0f);
            Vector3 back = rotation * Vector3.back;
            float actual = distance;
            if (Physics.SphereCast(pivot, 0.2f, back, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
                actual = Mathf.Max(0.1f, hit.distance - 0.1f);
            transform.SetPositionAndRotation(pivot + back * actual, rotation);
        }
        private static void Capture(bool capture)
        {
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }
        private void OnDisable() => Capture(false);
    }
}
