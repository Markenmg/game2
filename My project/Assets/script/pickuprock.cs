using UnityEngine;

public class PickupRock : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Rock picked up!");

            // Destroy the pickup rock when player touches it
            Destroy(gameObject);
        }
    }
}
