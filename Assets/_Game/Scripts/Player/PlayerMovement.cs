using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenKeys
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        public Transform visual, cameraTarget, view;
        public float walk = 3.5f, sneak = 2, jumpHeight = 1.2f;
        const float Gravity = -20;
        public static int Solid => LayerMask.GetMask("Environment", "Interactable");
        CharacterController body;
        float vertical;
        Vector3 outside;
        public bool Hidden { get; private set; }

        public void HideAt(Vector3 desk)
        {
            outside = transform.position;
            Hidden = true;
            body.enabled = false;
            visual.gameObject.SetActive(false);
            transform.position = desk;
            cameraTarget.localPosition = Vector3.up * 1.8f;
            vertical = 0;
        }

        public void LeaveDesk()
        {
            if (!Hidden) return;
            transform.position = outside;
            visual.gameObject.SetActive(true);
            Pose(Keyboard.current != null && Keyboard.current.ctrlKey.isPressed);
            body.enabled = true;
            Hidden = false;
        }
        public Vector3 AimPoint => cameraTarget.position;

        void Awake() => body = GetComponent<CharacterController>();

        void Pose(bool low)
        {
            float height = low ? .8f : 1.8f;
            if (body.height != height)
            {
                body.height = height;
                body.center = Vector3.up * (height / 2);
            }
            visual.localScale = new Vector3(1, height / 1.8f, 1);
            cameraTarget.localPosition = Vector3.up * height * .8f;
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null || Hidden || !GameManager.Current.Playing) return;
            bool active = GameManager.Current.CanAct;
            var p = transform.position;
            bool low = k.ctrlKey.isPressed || (body.height < 1 && Physics.CheckCapsule(
                p + Vector3.up * .42f, p + Vector3.up * 1.5f, .29f, Solid, QueryTriggerInteraction.Ignore));
            if (active) Pose(low);
            var move = Vector3.zero;
            if (active)
            {
                float x = k.dKey.ReadValue() - k.aKey.ReadValue();
                float z = k.wKey.ReadValue() - k.sKey.ReadValue();
                move = Quaternion.Euler(0, view.eulerAngles.y, 0) * new Vector3(x, 0, z).normalized;
                if (move.sqrMagnitude > 0) transform.forward = move;
            }
            if (body.isGrounded && vertical <= 0)
                vertical = active && !low && k.spaceKey.wasPressedThisFrame
                    ? Mathf.Sqrt(-2 * Gravity * jumpHeight) : -2;
            vertical += Gravity * Time.deltaTime;
            var flags = body.Move((move * (low ? sneak : walk) + Vector3.up * vertical) * Time.deltaTime);
            if ((flags & CollisionFlags.Above) != 0) vertical = 0;
        }

        public void Respawn(Vector3 point)
        {
            body.enabled = false;
            transform.SetPositionAndRotation(point, Quaternion.identity);
            Pose(false);
            vertical = 0;
            body.enabled = true;
            view.GetComponent<ThirdPersonCamera>().ResetView();
        }
    }
}
