using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.CollectItem();
            Destroy(gameObject);
        }
    }
}