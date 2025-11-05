using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character/MaterialItems")]
public class MaterialItems : ScriptableObject
{
    [Header("Basic Info")]
    public string id;                    // Unique ID
    public string displayName;           // Tên hiển thị
    public Sprite image;                 // Ảnh thumbnail

    [Header("Stack Settings")]
    public int maxStack = 99;
    public bool stackable = true;

    [Header("Pricing")]
    public int buyPrice;                 // Giá mua
    public int sellPrice;                // Giá bán
}


