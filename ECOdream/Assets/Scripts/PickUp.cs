using Unity.VisualScripting;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] PlayerInventory playerInventory;

    void Start()
    {
        if (playerInventory == null)
            playerInventory = GameObject.FindWithTag("Player").GetComponent<PlayerInventory>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickable"))
        {
            playerInventory.inventoryCounter++;
            Destroy(other.gameObject);
        }
    }

}
