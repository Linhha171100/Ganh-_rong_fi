using UnityEngine;

public class ItemsPickup : MonoBehaviour
{
    public Item item; // Vật phẩm được nhặt

    void Pickup()
    {
        // Logic để thêm vật phẩm vào inventory
        Debug.Log("Picked up: " + item.itemName);
        Destroy(this.gameObject); // Xóa vật phẩm khỏi thế giới sau khi nhặt
    }
}
