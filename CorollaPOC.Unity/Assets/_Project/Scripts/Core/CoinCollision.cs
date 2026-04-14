using UnityEngine;

namespace _Project.Scripts.Core
{
    public class CoinCollision : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("[PoC] Coin Collected! Firing event to Flutter...");
                
                SendToFlutter.Send("CoinCollected");
                
                gameObject.SetActive(false);
            }
        }
    }
}