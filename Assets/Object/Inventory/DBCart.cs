// Assets/Object/Inventory/DBAccessory.cs
using UnityEngine;
using System.Collections.Generic;
using Game.Inventory;

// Data phụ kiện (quần, áo, tóc, mũ, v.v.)
[CreateAssetMenu(fileName = "DBCart", menuName = "Game/DB/DBCart")]
public class DBCart : ScriptableObject
{
    [System.Serializable]
    public class CartDefinition
    {
        [Header("Basic Info")]
        public string id;                    // Unique ID (e.g., "hat_001")
        public string displayName;           // Tên hiển thị

        [Header("Visual")]
        public GameObject prefab;           // Prefab của phụ kiện
        public Sprite thumbnail;            // Ảnh thumbnail

        [Header("Carts Settings")]
        public CartKind cartKind;           // Loại xe hàng (Generic, DrinkCart, etc.)
        public int maxStack;           // Số lượng tối đa có thể stack (1 cho xe hàng)

        [Header("Value Cart")]

        public int EXPCart;               // EXP của xe hàng
        public float priceCart;             // Giá mua của xe hàng

        public float TimeCart;              // Thời gian thu hoạch

        public float AfterMoneyCart;       // Tiền sau khi thu hoạch

        public int AfterEXPCart;          // EXP sau khi thu hoạch

    }

    [Header("Cart Definitions")]
    public List<CartDefinition> carts = new List<CartDefinition>();

    // Helper methods
    public CartDefinition GetCartById(string id)
    {
        return carts.Find(cart => cart.id == id);
    }

    public List<CartDefinition> GetCartsBySlot(CartKind slot)
    {
        return carts.FindAll(cart => cart.cartKind == slot);
    }

    
}
