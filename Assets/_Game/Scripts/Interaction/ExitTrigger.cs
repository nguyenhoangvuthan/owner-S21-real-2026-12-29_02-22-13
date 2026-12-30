using UnityEngine;

namespace SevenKeys
{
    public class ExitTrigger : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<PlayerMovement>(out _) && !GetComponentInParent<ExitGate>().Available)
                GameManager.Current.Finish();
        }
    }
}
