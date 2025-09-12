using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public enum ItemCategory { Equipment, Consumable, Material, EXP }
public enum EquipmentSlot { None, Hat, Shirt, Pants, Shoes, Tool }

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{

    [Header("Thông tin cơ bản")]
    public int id;                   // ID duy nhất của vật phẩm
    public string itemName;            // Tên vật phẩm
    public Sprite image;               // Icon hiển thị

    public ItemCategory TypeCategory;  // Loại item

    [Header("Thuộc tính Xếp chồng")]
    public bool stackable;         // Có thể chồng nhiều cái không
    public int maxStack = 1;       // Số lượng tối đa trong 1 ô

    [Header("Nếu là trang bị")]
    public EquipmentSlot equipmentSlot; // Slot trang bị (mũ, áo, công cụ...)

    [TextArea]
    public string description;     // Mô tả item
}



public class ActionType
{
}