using UnityEngine;

namespace SevenKeys
{
    public class ExitGate : MonoBehaviour, IInteractable
    {
        public Transform visual;
        public bool Available { get; private set; } = true;
        public string Prompt => "E    /    Giải câu đố ở cổng";
        public float HoldSeconds => 0;
        public void Use() => GameManager.Current.OpenPuzzle(this);

        public void Unlock()
        {
            var game = GameManager.Current;
            if (!Available || game.State != GameManager.Phase.Puzzle || !game.Gems.Check()) return;
            Available = false;
            GetComponent<BoxCollider>().enabled = false;
            visual.localPosition = Vector3.up * 3.1f;
        }
    }
}
