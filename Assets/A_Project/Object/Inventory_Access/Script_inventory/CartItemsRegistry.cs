using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character/CartItemsRegistry")]
public class CartItemsRegistry : ScriptableObject
{
    public List<CartItems> items = new List<CartItems>();

    public CartItems GetById(string id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].id == id) return items[i];
        }
        return null;
    }
}


