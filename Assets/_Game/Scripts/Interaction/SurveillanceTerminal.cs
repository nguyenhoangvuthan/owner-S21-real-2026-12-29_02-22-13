using UnityEngine;

namespace SevenKeys
{
    public class SurveillanceTerminal : MonoBehaviour, IInteractable
    {
        public bool Available => !GameManager.Current.Online;
        public string Prompt => "E    /    Đồng bộ đồng hồ";
        public float HoldSeconds => 0;
        public void Use() => GameManager.Current.Sync();
    }
}
