using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenKeys
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 4, sensitivity = .12f;
        float yaw, pitch = 18;
        public void ResetView() { yaw = 0; pitch = 18; }
        void LateUpdate()
        {
            if (!GameManager.Current.Playing || GameManager.Current.map.IsOpen) return;
            var delta = Mouse.current?.delta.ReadValue() ?? Vector2.zero;
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -10, 65);
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            var back = rotation * Vector3.back;
            float len = distance;
            if (Physics.SphereCast(target.position, .15f, back, out var hit, len,
                PlayerMovement.Solid, QueryTriggerInteraction.Ignore))
                len = Mathf.Max(.02f, hit.distance - .05f);
            transform.SetPositionAndRotation(target.position + back * len, rotation);
        }
    }
}
