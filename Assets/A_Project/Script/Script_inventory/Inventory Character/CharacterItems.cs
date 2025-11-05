using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character/AccessoryItems")]
public class CharacterItems : ScriptableObject
{

    [Header("Basic Info")]
    public string id;                    // Unique ID (e.g., "hat_001")
    public string displayName;           // Tên hiển thị
    public Sprite image;            // Ảnh thumbnail

    [Header("Accessory Settings")]

    public AccessoryType AccessoryType; // Vị trí phụ kiện (quần, áo, tóc, etc.)
    public int maxStack = 1;
    public bool stackable = true; // Mặc định là có thể stack

    [Header("Character Stats Bonus")]
    public int healthBonus;       // Tăng sức khỏe
    public int intelligenceBonus; // Tăng thông minh  
    public int beautyBonus;       // Tăng sắc đẹp

    [Header("Special document settings")]

    public bool isSpecialDocument; // Có phải là tài liệu đặc biệt không
    public string documentID;      // ID của tài liệu đặc biệt

    }
public enum AccessoryType
{
    Hat,
    Shirt,
    Pants,
    Shoes,
    Accessory, // Vòng cổ, nhẫn, v.v.
    Weapon, // Vũ khí/Công cụ
    Hair,// Tóc
    SpecialDocument // Tài liệu đặc biệt
}
