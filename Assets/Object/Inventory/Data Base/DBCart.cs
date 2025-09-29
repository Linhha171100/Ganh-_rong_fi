// Assets/Object/Inventory/DBCart.cs
using UnityEngine;
using System.Collections.Generic;
using Game.Inventory;

// Data xe hàng 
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
        public float priceCart;             // Giá mua của xe hàng
        public int EXPCart;                 // EXP gốc của xe hàng

        [Header("Calculated Values - Auto Updated")]
        public float TimeCart;              // Thời gian thu hoạch (calculated)
        public float AfterMoneyCart;        // Tiền sau khi thu hoạch (calculated)
        public int AfterEXPCart;            // EXP sau khi thu hoạch (calculated)
        
        // Public methods to access calculated values
        public void UpdateCalculatedValues(float time, float money, int exp)
        {
            TimeCart = time;
            AfterMoneyCart = money;
            AfterEXPCart = exp;
        }
        
        public float GetTimeCart() => TimeCart;
        public float GetAfterMoneyCart() => AfterMoneyCart;
        public int GetAfterEXPCart() => AfterEXPCart;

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
