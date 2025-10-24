using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "UserCartInventoryDatabase", menuName = "Game/DB/UserCartInventoryDatabase")]
public class UserCartInventoryDatabase : ScriptableObject
{
    [System.Serializable]
    public class UserCartItem
    {
        public string cartId;
        public int quantity;
        public System.DateTime lastUpdated;

        public UserCartItem(string id, int qty = 1)
        {
            cartId = id;
            quantity = qty;
            lastUpdated = System.DateTime.Now;
        }
    }

    [Header("User Cart Inventory")]
    public List<UserCartItem> userCarts = new List<UserCartItem>();

    // Thêm xe hàng vào kho
    public void AddCart(string cartId, int quantity = 1)
    {
        var cart = userCarts.Find(c => c.cartId == cartId);
        if (cart != null)
        {
            cart.quantity += quantity;
            cart.lastUpdated = System.DateTime.Now;
        }
        else
        {
            userCarts.Add(new UserCartItem(cartId, quantity));
        }
    }

    // Xóa xe hàng khỏi kho
    public bool RemoveCart(string cartId, int quantity = 1)
    {
        var cart = userCarts.Find(c => c.cartId == cartId);
        if (cart != null && cart.quantity >= quantity)
        {
            cart.quantity -= quantity;
            cart.lastUpdated = System.DateTime.Now;
            if (cart.quantity <= 0)
                userCarts.Remove(cart);
            return true;
        }
        return false;
    }

    // Lấy số lượng xe hàng theo id
    public int GetCartQuantity(string cartId)
    {
        var cart = userCarts.Find(c => c.cartId == cartId);
        return cart != null ? cart.quantity : 0;
    }

    // Kiểm tra có đủ xe hàng không
    public bool HasCart(string cartId, int requiredQuantity = 1)
    {
        return GetCartQuantity(cartId) >= requiredQuantity;
    }

    // Xóa toàn bộ kho xe hàng
    public void ClearAllCarts()
    {
        userCarts.Clear();
    }
}