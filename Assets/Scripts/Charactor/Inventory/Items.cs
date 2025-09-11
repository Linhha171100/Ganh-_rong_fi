using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public enum ItemCategory { Equipment, Consumable, Material, EXP }
public enum EquipmentSlot { None, Hat, Shirt, Pants, Shoes, Tool }

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    [Header("Only Gameplay")]
    public TileBase tile;      // Tile để đặt xuống thế giới (nếu có)
    public ActionType Action; // Hành động khi sử dụng item

    public Vector2Int size = new Vector2Int(3, 3);  // Kích thước trong inventory (1x1, 1x2, 2x2...

    [Header("Thông tin cơ bản")]
    public string itemName;            // Tên vật phẩm
    public Sprite image;               // Icon hiển thị
    public GameObject prefab3D;        // Prefab 3D của vật phẩm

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