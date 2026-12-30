using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenKeys
{
    public class PlayerInteraction : MonoBehaviour
    {
        public float range = 1.8f;
        readonly Collider[] hits = new Collider[12];
        IInteractable focus;
        float held;
        bool started;
        public string Prompt => focus?.Prompt ?? "";
        public float Progress => focus != null && focus.HoldSeconds > 0 ? held / focus.HoldSeconds : 0;

        IInteractable Nearest()
        {
            var origin = transform.position + Vector3.up * .5f;
            int count = Physics.OverlapSphereNonAlloc(origin, range, hits,
                LayerMask.GetMask("Interactable"), QueryTriggerInteraction.Ignore);
            float best = range * range;
            IInteractable result = null;
            for (int i = 0; i < count; i++)
            {
                var item = hits[i].GetComponent<IInteractable>();
                if (item == null || !item.Available) continue;
                var point = hits[i].ClosestPoint(origin);
                float d = (point - origin).sqrMagnitude;
                if (d > best || Physics.Linecast(origin, point, LayerMask.GetMask("Environment"))) continue;
                result = item;
                best = d;
            }
            return result;
        }

        public void Cancel() { held = 0; started = false; focus = null; }

        void LateUpdate()
        {
            var game = GameManager.Current;
            if (game.Playing && game.player.Hidden && !game.map.IsOpen &&
                Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                game.player.LeaveDesk();
                Cancel();
                return;
            }
            if (!game.CanAct || Keyboard.current == null) { Cancel(); return; }
            var next = Nearest();
            if (next != focus) { Cancel(); focus = next; }
            if (focus == null) return;
            var e = Keyboard.current.eKey;
            if (e.wasPressedThisFrame) started = true;
            if (!started) return;
            if (focus.HoldSeconds > 0)
            {
                if (!e.isPressed) { held = 0; started = false; return; }
                held += Time.deltaTime;
                if (held < focus.HoldSeconds) return;
            }
            focus.Use();
            Cancel();
        }
    }
}
