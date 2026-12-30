using UnityEngine;

namespace SevenKeys
{
    [RequireComponent(typeof(BoxCollider))]
    public class HidingDesk : MonoBehaviour, IInteractable
    {
        public bool Available => true;
        public string Prompt => "E    /    Trốn trong bàn";
        public float HoldSeconds => 0;

        public void Use()
        {
            var game = GameManager.Current;
            if (game.CanAct) game.player.HideAt(transform.position);
        }
    }
}
