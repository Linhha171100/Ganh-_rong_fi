using UnityEngine;
using UnityEngine.TextCore.Text;

public class Demo : MonoBehaviour
{
    public InventoryManager inventoryManager;

    public CharacterItems[] ItemToPickup;

    public void PickUpItem(int id)
    {
        bool result = inventoryManager.AddItem(ItemToPickup[id]);
        if (result == true)
        {
            Debug.Log("Item picked up successfully.");
        }
        else
        {
            Debug.Log("Failed to pick up item.");
        }
    }
}
